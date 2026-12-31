namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;

public readonly struct HidPPLinkEvent(bool isConnected)
{
    public bool IsConnected => isConnected;
}
