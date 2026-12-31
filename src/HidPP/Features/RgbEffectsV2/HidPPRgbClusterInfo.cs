using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

public sealed class HidPPRgbClusterInfo
{
    internal readonly byte clusterIndex;
    internal readonly List<HidPPRgbEffectInfoV2> effects = [];

    internal HidPPRgbClusterInfo(LogitechRgbEffectZone location, byte clusterIndex, bool isEepromSupported)
    {
        Location = location;
        this.clusterIndex = clusterIndex;
        IsEepromSupported = isEepromSupported;
    }

    /// <summary>
    /// The cluster's location.
    /// </summary>
    /// <remarks>May be a location the enum doesn't name, as a cast of the raw value.</remarks>
    public LogitechRgbEffectZone Location { get; }

    /// <summary>
    /// Whether the cluster can persist effects to EEPROM.
    /// </summary>
    public bool IsEepromSupported { get; }

    /// <summary>
    /// The effects the cluster supports.
    /// </summary>
    public IReadOnlyList<HidPPRgbEffectInfoV2> Effects => effects;
}
