namespace Kwerty.DviZe.Logitech.HidPP;

public readonly struct HidPPPairingEvent(int deviceIndex, LogitechDeviceType deviceType, int wirelessProductId, HidPPPairingEventType eventType)
{
    public int DeviceIndex => deviceIndex;

    public LogitechDeviceType DeviceType => deviceType;

    public int WirelessProductId => wirelessProductId;

    public HidPPPairingEventType EventType => eventType;
}
