namespace Kwerty.DviZe.Logitech;

public readonly struct LogitechBatteryEvent(LogitechBatteryState state)
{
    public LogitechBatteryState State => state;
}
