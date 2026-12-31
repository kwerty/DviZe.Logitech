using Kwerty.DviZe.Common;
using System;

namespace Kwerty.DviZe.Logitech;

/// <summary>
/// An effect's speed, as a percentage or a period.
/// </summary>
public readonly struct LogitechRgbEffectSpeed
{
    readonly double? percent;
    readonly int? periodMs;

    LogitechRgbEffectSpeed(double? percent, int? periodMs)
    {
        this.percent = percent;
        this.periodMs = periodMs;
    }

    /// <summary>
    /// Creates a speed relative to the effect's typical range.
    /// </summary>
    /// <param name="percent">Valid values are 0 (slowest) to 1 (fastest).</param>
    public static LogitechRgbEffectSpeed FromPercent(double percent)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(percent, 0, 1.0, nameof(percent));

        return new LogitechRgbEffectSpeed(percent, periodMs: null);
    }

    /// <summary>
    /// Creates a speed from a fixed period, rounded to the nearest millisecond.
    /// </summary>
    /// <param name="period">Must not exceed 65535ms.</param>
    public static LogitechRgbEffectSpeed FromPeriod(TimeSpan period)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(period.TotalMilliseconds, 0, ushort.MaxValue, nameof(period));

        var periodMs = Math.Max(1, (int)Math.RoundAway(period.TotalMilliseconds)); // 0 is sent as 1ms, the fastest.
        return new LogitechRgbEffectSpeed(percent: null, periodMs);
    }

    public static implicit operator LogitechRgbEffectSpeed(double percent) => FromPercent(percent);

    public static implicit operator LogitechRgbEffectSpeed(TimeSpan period) => FromPeriod(period);

    public override string ToString()
    {
        return periodMs.HasValue ? $"Period: {periodMs.Value}ms"
            : percent.HasValue ? $"Percent: {percent.Value:P}"
            : "Default";
    }

    internal int GetPeriodMs(int slow, int fast)
    {
        if (periodMs.HasValue)
        {
            return periodMs.Value;
        }

        return (int)Math.RoundAway(double.Lerp(slow, fast, percent ?? 0.5)); // Default to 50%.
    }
}
