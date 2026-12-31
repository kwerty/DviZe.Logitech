namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

public enum HidPPLedMode
{
    Off = 0x0001,
    On = 0x0002,
    Blink = 0x0004,
    Travel = 0x0008,
    RampUp = 0x0010,
    RampDown = 0x0020,
    Heartbeat = 0x0040,
    Breathing = 0x0080,
}
