using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG302Mouse : LogitechStandardRgbDevice
{
    internal LogitechG302Mouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
    ]);
}
