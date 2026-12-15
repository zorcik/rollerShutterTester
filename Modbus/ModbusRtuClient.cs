using System.IO.Ports;

namespace RollerShutter_tester.Modbus;

public sealed class ModbusRtuClient : IModbusClient
{
    private readonly string _portName;
    private readonly int _baudRate;
    private readonly int _timeoutMs;
    private readonly SemaphoreSlim _ioLock = new(1, 1);
    private SerialPort? _serialPort;
    private CancellationTokenSource? _disconnectCts;

    public ModbusRtuClient(string portName, int baudRate = 9600, int timeoutMs = 2500)
    {
        _portName = portName;
        _baudRate = baudRate;
        _timeoutMs = timeoutMs;
    }

    public bool IsConnected => _serialPort is { IsOpen: true };
    public string ConnectionDescription => $"COM {_portName} @ {_baudRate} 8N1 (Modbus RTU)";

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        Disconnect();

        var port = new SerialPort(_portName, _baudRate, Parity.None, 8, StopBits.One)
        {
            ReadTimeout = _timeoutMs,
            WriteTimeout = _timeoutMs,
            Handshake = Handshake.None,
            DtrEnable = false,
            RtsEnable = false
        };

        port.Open();
        port.DiscardInBuffer();
        port.DiscardOutBuffer();
        _serialPort = port;
        _disconnectCts = new CancellationTokenSource();
        return Task.CompletedTask;
    }

    public void Disconnect()
    {
        var cts = Interlocked.Exchange(ref _disconnectCts, null);
        if (cts is not null)
        {
            try { cts.Cancel(); } catch { }
            cts.Dispose();
        }

        var port = Interlocked.Exchange(ref _serialPort, null);
        if (port is null) return;

        bool lockTaken = false;
        try
        {
            lockTaken = _ioLock.Wait(300);
            if (port.IsOpen) port.Close();
        }
        catch
        {
            // Ignore close errors
        }
        finally
        {
            try { port.Dispose(); } catch { }
            if (lockTaken) _ioLock.Release();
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

        byte[] request = BuildRtuFrame(slaveAddress, 0x03, startAddress, count);
        int expectedNormalLength = 5 + count * 2; // addr(1) + fc(1) + byteCount(1) + data(2*count) + crc(2)

        byte[] response = await TransactAsync(request, expectedNormalLength, cancellationToken).ConfigureAwait(false);

        if (response[0] != slaveAddress)
            throw new IOException($"Niezgodny adres slave w odpowiedzi (oczekiwano {slaveAddress}, otrzymano {response[0]}).");

        if ((response[1] & 0x80) != 0)
            throw new ModbusProtocolException((byte)(response[1] & 0x7F), response[2]);

        if (response[1] != 0x03)
            throw new IOException($"Nieoczekiwany kod funkcji: 0x{response[1]:X2}.");

        byte byteCount = response[2];
        if (byteCount != count * 2)
            throw new IOException($"Nieoczekiwana liczba bajtów danych: {byteCount} (oczekiwano {count * 2}).");

        ushort[] values = new ushort[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = (ushort)((response[3 + i * 2] << 8) | response[4 + i * 2]);
        }
        return values;
    }

    public async Task WriteSingleRegisterAsync(
        byte slaveAddress,
        ushort registerAddress,
        ushort value,
        CancellationToken cancellationToken = default)
    {
        byte[] request = BuildRtuFrame(slaveAddress, 0x06, registerAddress, value);
        byte[] response = await TransactAsync(request, 8, cancellationToken).ConfigureAwait(false);

        if (response[0] != slaveAddress)
            throw new IOException($"Niezgodny adres slave w odpowiedzi (oczekiwano {slaveAddress}, otrzymano {response[0]}).");

        if ((response[1] & 0x80) != 0)
            throw new ModbusProtocolException((byte)(response[1] & 0x7F), response[2]);

        if (response[1] != 0x06)
            throw new IOException($"Nieoczekiwany kod funkcji: 0x{response[1]:X2}.");
    }

    private static byte[] BuildRtuFrame(byte slaveAddress, byte functionCode, ushort param1, ushort param2)
    {
        byte[] frame = new byte[8];
        frame[0] = slaveAddress;
        frame[1] = functionCode;
        frame[2] = (byte)(param1 >> 8);
        frame[3] = (byte)(param1 & 0xFF);
        frame[4] = (byte)(param2 >> 8);
        frame[5] = (byte)(param2 & 0xFF);
        ushort crc = ModbusCrc.Compute(frame.AsSpan(0, 6));
        frame[6] = (byte)(crc & 0xFF);
        frame[7] = (byte)(crc >> 8);
        return frame;
    }

    private async Task<byte[]> TransactAsync(byte[] request, int expectedNormalLength, CancellationToken cancellationToken)
    {
        var disconnectToken = _disconnectCts?.Token ?? CancellationToken.None;
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, disconnectToken);
        var ct = linkedCts.Token;

        await _ioLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var port = _serialPort;
            if (port is null || !port.IsOpen)
                throw new InvalidOperationException("Port COM nie jest otwarty.");

            port.DiscardInBuffer();
            port.Write(request, 0, request.Length);

            // Read header (address + function code) first to distinguish normal vs 5-byte exception response
            byte[] buffer = new byte[Math.Max(expectedNormalLength, 5)];
            int offset = 0;

            await ReadExactAsync(port, buffer, offset, 2, ct).ConfigureAwait(false);
            offset = 2;

            int targetLength = (buffer[1] & 0x80) != 0 ? 5 : expectedNormalLength;
            await ReadExactAsync(port, buffer, offset, targetLength - offset, ct).ConfigureAwait(false);

            byte[] frame = buffer[..targetLength];
            if (!ModbusCrc.Verify(frame))
                throw new IOException("Błąd sumy kontrolnej CRC-16 w odpowiedzi Modbus RTU.");

            return frame;
        }
        finally
        {
            _ioLock.Release();
        }
    }

    private async Task ReadExactAsync(SerialPort port, byte[] buffer, int offset, int count, CancellationToken ct)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(_timeoutMs);
        int remaining = count;
        int pos = offset;

        while (remaining > 0)
        {
            ct.ThrowIfCancellationRequested();

            if (!port.IsOpen)
                throw new OperationCanceledException("Port COM został zamknięty.", ct);

            int available = port.BytesToRead;
            if (available > 0)
            {
                int toRead = Math.Min(remaining, available);
                int read = port.Read(buffer, pos, toRead);
                if (read > 0)
                {
                    pos += read;
                    remaining -= read;
                    continue;
                }
            }

            if (DateTime.UtcNow >= deadline)
                throw new TimeoutException($"Przekroczono czas oczekiwania na odpowiedź Modbus RTU ({_timeoutMs} ms).");

            await Task.Delay(5, ct).ConfigureAwait(false);
        }
    }

    public void Dispose()
    {
        Disconnect();
        _ioLock.Dispose();
    }
}
