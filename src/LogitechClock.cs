using System;
using System.Diagnostics;

namespace Kwerty.DviZe.Logitech;

public abstract class LogitechClock
{
    LogitechClock()
    {
    }

    /// <summary>
    /// Gets how far into its period an effect should be according to this clock, or null if the effect isn't synced.
    /// </summary>
    public TimeSpan? GetElapsed(LogitechRgbEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect, nameof(effect));

        return effect.SyncPeriodMs.HasValue
            ? TimeSpan.FromMilliseconds(GetElapsedMs(effect.SyncPeriodMs.Value, Stopwatch.GetTimestamp()))
            : null;
    }

    internal abstract int GetElapsedMs(int periodMs, long timestamp);

    public static readonly LogitechClock Default = new DefaultImpl();

    sealed class DefaultImpl : LogitechClock
    {
        internal override int GetElapsedMs(int periodMs, long timestamp)
        {
            // Stopwatch reads the machine's clock, which GHUB's effects are synchronized to as well.
            return (int)(Stopwatch.GetElapsedTime(0, timestamp).TotalMilliseconds % periodMs);
        }
    }
}
