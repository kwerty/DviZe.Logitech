using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechYetiXMicrophone : LogitechStandardRgbDevice
{
    internal LogitechYetiXMicrophone(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.LeftSide, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.RightSide, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.RightSide, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Zone1, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone1, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Zone2, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone2, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Zone3, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone3, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Zone4, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone4, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Zone5, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone6, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Zone7, LogitechRgbEffectType.FixedColor),
    ]);
}
