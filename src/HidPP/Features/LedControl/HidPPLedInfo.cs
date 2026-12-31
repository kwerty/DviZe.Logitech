using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

public sealed class HidPPLedInfo
{
    internal readonly byte ledIndex;

    internal HidPPLedInfo(HidPPLed ledType, byte ledIndex, int physicalCount, IReadOnlySet<HidPPLedMode> modes)
    {
        LedType = ledType;
        this.ledIndex = ledIndex;
        PhysicalCount = physicalCount;
        Modes = modes;
    }

    /// <summary>
    /// The LED's type (eg.. Logo, Dpi).
    /// </summary>
    /// <remarks>May be a type the enum doesn't name, as a cast of the raw value.</remarks>
    public HidPPLed LedType { get; }

    /// <summary>
    /// The number of physical LEDs (eg.. a DPI indicator's segments).
    /// </summary>
    public int PhysicalCount { get; }

    /// <summary>
    /// The modes the LED supports.
    /// </summary>
    /// <remarks>May contain modes the enum doesn't name, as casts of the raw values.</remarks>
    public IReadOnlySet<HidPPLedMode> Modes { get; }
}
