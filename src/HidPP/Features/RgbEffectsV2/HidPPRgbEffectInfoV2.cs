namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

public sealed class HidPPRgbEffectInfoV2
{
    internal readonly HidPPRgbClusterInfo cluster;
    internal readonly byte effectIndex;

    internal HidPPRgbEffectInfoV2(HidPPRgbClusterInfo cluster, HidPPRgbEffect effectId, byte effectIndex, int basePeriodMs, int capabilities)
    {
        this.cluster = cluster;
        EffectId = effectId;
        this.effectIndex = effectIndex;
        BasePeriodMs = basePeriodMs;
        Capabilities = capabilities;
    }

    /// <summary>
    /// The effect's identifier.
    /// </summary>
    /// <remarks>May be an ID the enum doesn't name, as a cast of the raw value.</remarks>
    public HidPPRgbEffect EffectId { get; }

    public int BasePeriodMs { get; }

    /// <summary>
    /// A bitfield representing the settings the effect honors.
    /// It can be decoded with <see cref="HidPPRgbEffectsUtils.DecodeCapabilities"/>.
    /// </summary>
    /// <remarks>Some devices are known to misreport effect capabilities.</remarks>
    public int Capabilities { get; }
}
