namespace Kwerty.DviZe.Logitech;

public readonly struct LogitechDeviceIdleEvent(bool isIdle)
{
    public bool IsIdle => isIdle;
}
