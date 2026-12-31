namespace Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;

public readonly struct HidPPSubdeviceEvent(int deviceIndex, HidPPSubdeviceEventType eventType)
{
    public int DeviceIndex => deviceIndex;

    public HidPPSubdeviceEventType EventType => eventType;
}
