using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG903LightspeedMouse : LogitechStandardRgbDevice
{
    internal LogitechG903LightspeedMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4163, 4143, 4131, 4121, 4110, 4100, 4090, 4080, 4072, 4062,
        4053, 4044, 4035, 4026, 4019, 4010, 4001, 3991, 3982, 3973,
        3964, 3957, 3949, 3941, 3934, 3926, 3919, 3912, 3904, 3897,
        3891, 3883, 3876, 3869, 3862, 3856, 3850, 3844, 3838, 3832,
        3826, 3821, 3816, 3811, 3806, 3801, 3796, 3792, 3788, 3783,
        3779, 3776, 3772, 3768, 3764, 3761, 3758, 3754, 3752, 3748,
        3745, 3743, 3740, 3738, 3736, 3734, 3731, 3729, 3727, 3724,
        3722, 3719, 3717, 3714, 3711, 3707, 3704, 3700, 3697, 3692,
        3688, 3683, 3678, 3673, 3666, 3661, 3655, 3651, 3646, 3643,
        3638, 3633, 3625, 3614, 3595, 3569, 3526, 3464, 3374, 3214,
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
