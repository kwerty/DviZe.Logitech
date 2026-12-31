using Kwerty.DviZe.Color;
using System;

namespace Kwerty.DviZe.Logitech;

internal static class LogitechLightingUtils
{
    public static DviZeColor ScaleRgbByAlpha(DviZeColor color)
    {
        return DviZeColor.Composite(DviZeColor.Black, color);
    }

    public static DviZeColor ToMonochromeColor(DviZeColor color)
    {
        var strongest = Math.Max(color.R, Math.Max(color.G, color.B));
        return new(strongest, strongest, strongest, color.A);
    }
}
