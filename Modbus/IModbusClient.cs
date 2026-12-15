namespace RollerShutter_tester.Modbus;

public sealed class ModbusProtocolException : Exception
{
    public byte FunctionCode { get; }
    public byte ExceptionCode { get; }

    public ModbusProtocolException(byte functionCode, byte exceptionCode)
        : base($"Wyjątek Modbus (FC=0x{functionCode:X2}, kod=0x{exceptionCode:X2}: {DescribeCode(exceptionCode)})")
    {
        FunctionCode = functionCode;
        ExceptionCode = exceptionCode;
    }

    private static string DescribeCode(byte code) => code switch
    {
        0x01 => "Illegal Function",
        0x02 => "Illegal Data Address",
        0x03 => "Illegal Data Value",
        0x04 => "Slave Device Failure",
        0x05 => "Acknowledge",
        0x06 => "Slave Device Busy",
        _ => "Unknown"
    };
}

public static class RollerShutterRegisters
{
    public const ushort HrCommand = 0;
    public const ushort HrState = 1;
    public const ushort HrTargetPos = 2;
    public const ushort HrCurrentPos = 3;
    public const ushort HrAddress = 4;
    public const ushort HrUpTime = 5;
    public const ushort HrDownTime = 6;
    public const ushort HrAcsUpPp = 7;
    public const ushort HrAcsDownPp = 8;
    public const ushort HrAcsStatus = 9;

    public const ushort CmdStop = 0;
    public const ushort CmdOpen = 2;
    public const ushort CmdClose = 4;
    public const ushort CmdCalibrate = 6;
}

public sealed record RollerShutterTelemetry(
    ushort State,
    ushort CurrentPosition,
    ushort ModbusAddress,
    ushort UpTimeUnits100Ms,
    ushort DownTimeUnits100Ms,
    bool HasAcsRegisters,
    ushort AcsUpPp,
    ushort AcsDownPp,
    ushort AcsStatus)
{
    public bool AcsInstalled => HasAcsRegisters && (AcsStatus & 0x01) != 0;
    public bool AcsCurrentFlowing => HasAcsRegisters && (AcsStatus & 0x02) != 0;
    public bool AcsStartupGrace => HasAcsRegisters && (AcsStatus & 0x04) != 0;
    public bool AcsEndStopReached => HasAcsRegisters && (AcsStatus & 0x08) != 0;

    public string StateName => State switch
    {
        0 => "STOP (0)",
        1 => "OTWIERANIE (1)",
        2 => "OTWARTA (2)",
        3 => "ZAMYKANIE (3)",
        4 => "ZAMKNIĘTA (4)",
        5 => "KALIBRACJA (5)",
        _ => $"NIEZNANY ({State})"
    };
}

public interface IModbusClient : IDisposable
{
    bool IsConnected { get; }
    string ConnectionDescription { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);
    void Disconnect();

    Task<ushort[]> ReadHoldingRegistersAsync(
        byte slaveAddress,
        ushort startAddress,
        ushort count,
        CancellationToken cancellationToken = default);

    Task WriteSingleRegisterAsync(
        byte slaveAddress,
        ushort registerAddress,
        ushort value,
        CancellationToken cancellationToken = default);
}

internal static class ModbusCrc
{
    public static ushort Compute(ReadOnlySpan<byte> data)
    {
        ushort crc = 0xFFFF;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];
            for (int bit = 0; bit < 8; bit++)
            {
                if ((crc & 0x0001) != 0)
                {
                    crc >>= 1;
                    crc ^= 0xA001;
                }
                else
                {
                    crc >>= 1;
                }
            }
        }
        return crc;
    }

    public static bool Verify(ReadOnlySpan<byte> frame)
    {
        if (frame.Length < 4) return false;
        ushort expected = Compute(frame[..^2]);
        ushort actual = (ushort)(frame[^2] | (frame[^1] << 8));
        return expected == actual;
    }
}
