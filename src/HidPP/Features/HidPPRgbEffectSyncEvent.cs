namespace Kwerty.DviZe.Logitech.HidPP.Features;

public readonly struct HidPPRgbEffectSyncEvent(LogitechRgbEffectZone zone, int elapsedMs, long timestamp)
{
    public LogitechRgbEffectZone Zone => zone;

    /// <summary>
    /// How far into its current period the zone's effect is, in milliseconds.
    /// </summary>
    public int ElapsedMs => elapsedMs;

    /// <summary>
    /// When the report was received, as a high-resolution <see cref="System.Diagnostics.Stopwatch"/> timestamp.
    /// </summary>
    public long Timestamp => timestamp;
}
