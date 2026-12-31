namespace Kwerty.DviZe.Logitech.HidPP;

public sealed record HidPPBatteryVoltageState
{
    internal HidPPBatteryVoltageState(LogitechChargingStatus chargingStatus, int voltage)
    {
        ChargingStatus = chargingStatus;
        Voltage = voltage;
    }

    public LogitechChargingStatus ChargingStatus { get; }

    /// <summary>
    /// Voltage expressed in millivolts (mV).
    /// </summary>
    public int Voltage { get; }
}
