namespace Kwerty.DviZe.Logitech;

public readonly struct LogitechEvent<TDevice>(TDevice device, LogitechEventType eventType) where TDevice : class, ILogitechDevice
{
    public TDevice Device => device;

    public LogitechEventType EventType => eventType;
}
