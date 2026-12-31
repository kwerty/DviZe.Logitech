using Kwerty.DviZe.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech;

internal abstract class LogitechBrightnessCurve
{
    public abstract int CalculateBrightness(double percent, int minBrightness, int maxBrightness);

    public static readonly LogitechBrightnessCurve Continuous = new ContinuousImpl();

    public static LogitechBrightnessCurve FromFixedValues(params IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values, nameof(values));
        ArgumentOutOfRangeException.ThrowIfZero(values.Count, nameof(values));

        return new FixedValuesImpl(values);
    }

    sealed class ContinuousImpl : LogitechBrightnessCurve
    {
        public override int CalculateBrightness(double percent, int minBrightness, int maxBrightness)
        {
            return (int)Math.RoundAway(double.Lerp(minBrightness, maxBrightness, percent));
        }
    }

    sealed class FixedValuesImpl(IReadOnlyList<int> values) : LogitechBrightnessCurve
    {
        readonly int curveMin = values.Min();
        readonly int curveMax = values.Max();

        public override int CalculateBrightness(double percent, int minBrightness, int maxBrightness)
        {
            var target = double.Lerp(curveMin, curveMax, percent);

            return values.OrderBy(v => Math.Abs(v - target))
                .ThenByDescending(v => v)
                .First();
        }
    }
}
