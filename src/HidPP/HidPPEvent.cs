namespace Kwerty.DviZe.Logitech.HidPP;

public readonly struct HidPPEvent(IHidPPDevice device, HidPPEventType eventType)
{
    public IHidPPDevice Device => device;

    public HidPPEventType EventType => eventType;
}
