using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG502ProteusSpectrumMouse : LogitechStandardRgbDevice
{
    internal LogitechG502ProteusSpectrumMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
    ]);
}
