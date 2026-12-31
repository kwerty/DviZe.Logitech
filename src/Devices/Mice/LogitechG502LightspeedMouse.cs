using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG502LightspeedMouse : LogitechStandardRgbDevice
{
    internal LogitechG502LightspeedMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4164, 4151, 4139, 4128, 4118, 4108, 4100, 4091, 4081, 4073,
        4065, 4057, 4048, 4040, 4032, 4025, 4016, 4008, 4001, 3993,
        3986, 3980, 3972, 3965, 3960, 3952, 3945, 3938, 3931, 3925,
        3918, 3912, 3905, 3898, 3892, 3886, 3879, 3873, 3868, 3861,
        3855, 3850, 3845, 3839, 3835, 3830, 3825, 3822, 3817, 3813,
        3809, 3806, 3802, 3797, 3794, 3791, 3789, 3784, 3781, 3779,
        3776, 3773, 3770, 3767, 3764, 3763, 3760, 3757, 3754, 3751,
        3748, 3745, 3741, 3738, 3734, 3731, 3727, 3724, 3721, 3717,
        3714, 3711, 3707, 3704, 3698, 3694, 3689, 3685, 3678, 3671,
        3668, 3662, 3659, 3654, 3648, 3638, 3615, 3589, 3549, 3500,
    ]);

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
