using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG402Mouse : LogitechStandardRgbDevice
{
    // Possible limitation: the DPI indicator may stop showing DPI changes while the library controls the lighting.

    internal LogitechG402Mouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
    ]);
}
