using System.Net.Sockets;

namespace RollerShutter_tester.Modbus;

public sealed class ModbusTcpClient : IModbusClient
{
    private readonly string _host;
    private readonly int _port;
    private readonly bool _rtuOverTcp;
    private readonly int _timeoutMs;
    private readonly SemaphoreSlim _ioLock = new(1, 1);
    private TcpClient? _tcpClient;
    private NetworkStream? _stream;
    private CancellationTokenSource? _disconnectCts;
    private ushort _transactionId;

    public ModbusTcpClient(string host, int port = 502, bool rtuOverTcp = false, int timeoutMs = 2500)
    {
        _host = host;
        _port = port;
        _rtuOverTcp = rtuOverTcp;
        _timeoutMs = timeoutMs;
    }

    public bool IsConnected => _tcpClient is { Connected: true } && _stream is not null;

    public string ConnectionDescription => _rtuOverTcp
        ? $"TCP {_host}:{_port} (RTU over TCP)"
        : $"TCP {_host}:{_port} (Modbus TCP/IP)";

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        Disconnect();

        var client = new TcpClient
        {
            NoDelay = true,
            ReceiveTimeout = _timeoutMs,
            SendTimeout = _timeoutMs
        };

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_timeoutMs);

        try
        {
            await client.ConnectAsync(_host, _port, timeoutCts.Token).ConfigureAwait(false);
            _tcpClient = client;
            _stream = client.GetStream();
            _disconnectCts = new CancellationTokenSource();
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public void Disconnect()
    {
        var cts = Interlocked.Exchange(ref _disconnectCts, null);
        if (cts is not null)
        {
            try { cts.Cancel(); } catch { }
            cts.Dispose();
        }

        try
        {
            _stream?.Dispose();
        }
        catch
        {
            // Ignore dispose errors
        }
        finally
        {
            _stream = null;
        }

        try
        {
            _tcpClient?.Close();
            _tcpClient?.Dispose();
        }
        catch
        {
            // Ignore dispose errors
        }
        finally
        {
            _tcpClient = null;
        }
    }

    public async Task<ushort[]> ReadHoldingRegistersAsync(
        byte slaveAddress,
        ushort startAddress,
        ushort count,
        CancellationToken cancellationToken = default)
    {
        if (count == 0 || count > 125)
            throw new ArgumentOutOfRangeException(nameof(count), "Liczba rejestrów musi być w zakresie 1..125.");

        byte[] pdu =
        [
            0x03,
            (byte)(startAddress >> 8),
            (byte)(startAddress & 0xFF),
            (byte)(count >> 8),
            (byte)(count & 0xFF)
        ];

        byte[] responsePdu = _rtuOverTcp
            ? await TransactRtuOverTcpAsync(slaveAddress, pdu, 5 + count * 2, cancellationToken).ConfigureAwait(false)
            : await TransactModbusTcpAsync(slaveAddress, pdu, cancellationToken).ConfigureAwait(false);

        if ((responsePdu[0] & 0x80) != 0)
            throw new ModbusProtocolException((byte)(responsePdu[0] & 0x7F), responsePdu[1]);

        if (responsePdu[0] != 0x03)
            throw new IOException($"Nieoczekiwany kod funkcji: 0x{responsePdu[0]:X2}.");

        byte byteCount = responsePdu[1];
        if (byteCount != count * 2 || responsePdu.Length < 2 + byteCount)
            throw new IOException($"Nieoczekiwana liczba bajtów danych: {byteCount} (oczekiwano {count * 2}).");

        ushort[] values = new ushort[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = (ushort)((responsePdu[2 + i * 2] << 8) | responsePdu[3 + i * 2]);
        }
        return values;
    }

    public async Task WriteSingleRegisterAsync(
        byte slaveAddress,
        ushort registerAddress,
        ushort value,
        CancellationToken cancellationToken = default)
    {
        byte[] pdu =
        [
            0x06,
            (byte)(registerAddress >> 8),
            (byte)(registerAddress & 0xFF),
            (byte)(value >> 8),
            (byte)(value & 0xFF)
        ];

        byte[] responsePdu = _rtuOverTcp
            ? await TransactRtuOverTcpAsync(slaveAddress, pdu, 8, cancellationToken).ConfigureAwait(false)
            : await TransactModbusTcpAsync(slaveAddress, pdu, cancellationToken).ConfigureAwait(false);

        if ((responsePdu[0] & 0x80) != 0)
            throw new ModbusProtocolException((byte)(responsePdu[0] & 0x7F), responsePdu[1]);

        if (responsePdu[0] != 0x06)
            throw new IOException($"Nieoczekiwany kod funkcji: 0x{responsePdu[0]:X2}.");
    }

    private async Task<byte[]> TransactModbusTcpAsync(byte unitId, byte[] pdu, CancellationToken cancellationToken)
    {
        var disconnectToken = _disconnectCts?.Token ?? CancellationToken.None;
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, disconnectToken);
        var ct = linkedCts.Token;

        await _ioLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var stream = _stream ?? throw new InvalidOperationException("Brak połączenia TCP.");
            ushort txId = ++_transactionId;
            ushort length = (ushort)(1 + pdu.Length);

            byte[] frame = new byte[7 + pdu.Length];
            frame[0] = (byte)(txId >> 8);
            frame[1] = (byte)(txId & 0xFF);
            frame[2] = 0x00; // Protocol ID = 0 (Modbus)
            frame[3] = 0x00;
            frame[4] = (byte)(length >> 8);
            frame[5] = (byte)(length & 0xFF);
            frame[6] = unitId;
            Buffer.BlockCopy(pdu, 0, frame, 7, pdu.Length);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(_timeoutMs);

            await stream.WriteAsync(frame, timeoutCts.Token).ConfigureAwait(false);

            // Read 7-byte MBAP header
            byte[] header = new byte[7];
            await ReadExactAsync(stream, header, 0, 7, timeoutCts.Token).ConfigureAwait(false);

            ushort rxTxId = (ushort)((header[0] << 8) | header[1]);
            ushort rxProto = (ushort)((header[2] << 8) | header[3]);
            ushort rxLen = (ushort)((header[4] << 8) | header[5]);

            if (rxProto != 0)
                throw new IOException($"Nieprawidłowy Protocol ID w nagłówku MBAP: 0x{rxProto:X4}.");

            if (rxTxId != txId)
                throw new IOException($"Niezgodny Transaction ID (oczekiwano {txId}, otrzymano {rxTxId}).");

            if (rxLen < 2 || rxLen > 256)
                throw new IOException($"Nieprawidłowa długość ramki MBAP: {rxLen}.");

            int pduLength = rxLen - 1;
            byte[] responsePdu = new byte[pduLength];
            await ReadExactAsync(stream, responsePdu, 0, pduLength, timeoutCts.Token).ConfigureAwait(false);
            return responsePdu;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"Przekroczono czas oczekiwania na odpowiedź Modbus TCP ({_timeoutMs} ms).");
        }
        finally
        {
            _ioLock.Release();
        }
    }

    private async Task<byte[]> TransactRtuOverTcpAsync(
        byte slaveAddress,
        byte[] pdu,
        int expectedNormalLength,
        CancellationToken cancellationToken)
    {
        var disconnectToken = _disconnectCts?.Token ?? CancellationToken.None;
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, disconnectToken);
        var ct = linkedCts.Token;

        await _ioLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var stream = _stream ?? throw new InvalidOperationException("Brak połączenia TCP.");

            byte[] frame = new byte[1 + pdu.Length + 2];
            frame[0] = slaveAddress;
            Buffer.BlockCopy(pdu, 0, frame, 1, pdu.Length);
            ushort crc = ModbusCrc.Compute(frame.AsSpan(0, 1 + pdu.Length));
            frame[^2] = (byte)(crc & 0xFF);
            frame[^1] = (byte)(crc >> 8);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(_timeoutMs);

            await stream.WriteAsync(frame, timeoutCts.Token).ConfigureAwait(false);

            byte[] buffer = new byte[Math.Max(expectedNormalLength, 5)];
            await ReadExactAsync(stream, buffer, 0, 2, timeoutCts.Token).ConfigureAwait(false);

            int targetLength = (buffer[1] & 0x80) != 0 ? 5 : expectedNormalLength;
            await ReadExactAsync(stream, buffer, 2, targetLength - 2, timeoutCts.Token).ConfigureAwait(false);

            byte[] response = buffer[..targetLength];
            if (!ModbusCrc.Verify(response))
                throw new IOException("Błąd sumy kontrolnej CRC-16 w odpowiedzi RTU over TCP.");

            if (response[0] != slaveAddress)
                throw new IOException($"Niezgodny adres slave (oczekiwano {slaveAddress}, otrzymano {response[0]}).");

            // Strip address(1) and CRC(2) to return PDU
            return response[1..^2];
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"Przekroczono czas oczekiwania na odpowiedź RTU over TCP ({_timeoutMs} ms).");
        }
        finally
        {
            _ioLock.Release();
        }
    }

    private static async Task ReadExactAsync(
        NetworkStream stream,
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        int remaining = count;
        int pos = offset;
        while (remaining > 0)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(pos, remaining), cancellationToken).ConfigureAwait(false);
            if (read == 0)
                throw new IOException("Połączenie TCP zostało zamknięte przez zdalny host.");
            pos += read;
            remaining -= read;
        }
    }

    public void Dispose()
    {
        Disconnect();
        _ioLock.Dispose();
    }
}
