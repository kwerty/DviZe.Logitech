using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

public sealed class HidPPRgbZoneInfo
{
    internal readonly byte zoneIndex;
    internal readonly List<HidPPRgbEffectInfo> effects = [];

    internal HidPPRgbZoneInfo(LogitechRgbEffectZone location, byte zoneIndex)
    {
        Location = location;
        this.zoneIndex = zoneIndex;
    }

    /// <summary>
    /// The zone's location.
    /// </summary>
    /// <remarks>May be a location the enum doesn't name, as a cast of the raw value.</remarks>
    public LogitechRgbEffectZone Location { get; }

    /// <summary>
    /// The effects the zone supports.
    /// </summary>
    public IReadOnlyList<HidPPRgbEffectInfo> Effects => effects;
}
