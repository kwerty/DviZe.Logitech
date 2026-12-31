using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechG403ProdigyWirelessMouse : LogitechStandardRgbDevice
{
    internal LogitechG403ProdigyWirelessMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4177, 4169, 4161, 4155, 4142, 4135, 4122, 4116, 4104, 4098,
        4092, 4079, 4073, 4063, 4060, 4053, 4047, 4031, 4022, 4013,
        3997, 3991, 3981, 3977, 3969, 3966, 3959, 3955, 3948, 3944,
        3935, 3931, 3922, 3918, 3909, 3905, 3895, 3891, 3881, 3876,
        3865, 3860, 3851, 3847, 3839, 3832, 3829, 3823, 3820, 3815,
        3812, 3808, 3805, 3801, 3799, 3795, 3791, 3789, 3785, 3784,
        3780, 3779, 3776, 3774, 3771, 3768, 3767, 3763, 3762, 3759,
        3758, 3755, 3753, 3751, 3748, 3746, 3741, 3739, 3735, 3731,
        3729, 3724, 3722, 3715, 3708, 3705, 3698, 3693, 3683, 3681,
        3678, 3676, 3675, 3671, 3662, 3650, 3601, 3569, 3484, 3343,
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
