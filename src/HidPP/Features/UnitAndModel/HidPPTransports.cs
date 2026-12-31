using System;

namespace Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;

[Flags]
public enum HidPPTransports
{
    Bt = 1 << 0,
    Btle = 1 << 1,
    Wireless = 1 << 2, // eQuad.
    Usb = 1 << 3,
    Accessory = 1 << 4,
}
