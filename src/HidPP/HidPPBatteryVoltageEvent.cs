namespace Kwerty.DviZe.Logitech.HidPP;

public readonly struct HidPPBatteryVoltageEvent(HidPPBatteryVoltageState state)
{
    public HidPPBatteryVoltageState State => state;
}
