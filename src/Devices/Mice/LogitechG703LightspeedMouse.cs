using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG703LightspeedMouse : LogitechStandardRgbDevice
{
    internal LogitechG703LightspeedMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4164, 4151, 4139, 4128, 4118, 4108, 4100, 4091, 4080, 4073,
        4065, 4055, 4048, 4040, 4032, 4022, 4016, 4008, 4001, 3991,
        3986, 3980, 3972, 3965, 3958, 3951, 3944, 3938, 3931, 3925,
        3918, 3912, 3905, 3898, 3892, 3886, 3879, 3873, 3868, 3861,
        3855, 3850, 3845, 3838, 3835, 3829, 3825, 3820, 3816, 3812,
        3809, 3806, 3800, 3797, 3793, 3790, 3787, 3784, 3780, 3779,
        3776, 3773, 3770, 3767, 3764, 3763, 3760, 3756, 3753, 3751,
        3748, 3744, 3741, 3737, 3734, 3730, 3727, 3723, 3720, 3717,
        3714, 3710, 3707, 3702, 3697, 3694, 3689, 3684, 3677, 3671,
        3666, 3662, 3658, 3654, 3646, 3633, 3608, 3579, 3537, 3493,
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
