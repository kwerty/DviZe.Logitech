using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG733Headset : LogitechStandardRgbDevice
{
    internal LogitechG733Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve0AB5 = new(
    [
        4166, 4157, 4148, 4138, 4130, 4123, 4113, 4105, 4098, 4087,
        4080, 4073, 4067, 4060, 4055, 4052, 4042, 4033, 4016, 4006,
        3996, 3985, 3980, 3972, 3970, 3965, 3963, 3957, 3952, 3947,
        3940, 3935, 3928, 3924, 3916, 3911, 3904, 3896, 3886, 3879,
        3869, 3862, 3853, 3848, 3842, 3836, 3832, 3829, 3823, 3819,
        3815, 3812, 3809, 3804, 3802, 3797, 3794, 3791, 3787, 3786,
        3783, 3779, 3777, 3774, 3773, 3769, 3767, 3766, 3763, 3760,
        3758, 3756, 3753, 3750, 3745, 3741, 3737, 3734, 3731, 3727,
        3721, 3715, 3710, 3704, 3699, 3691, 3681, 3678, 3677, 3675,
        3674, 3671, 3668, 3661, 3643, 3602, 3556, 3516, 3444, 3381,
    ]);

    internal static readonly LogitechBatteryCurve BatteryCurve0AFE = new(
    [
        3868, 3862, 3859, 3855, 3852, 3847, 3845, 3842, 3840, 3836,
        3835, 3832, 3830, 3827, 3825, 3823, 3822, 3819, 3816, 3815,
        3813, 3812, 3809, 3807, 3806, 3804, 3802, 3800, 3799, 3797,
        3796, 3794, 3793, 3791, 3790, 3789, 3787, 3786, 3786, 3783,
        3783, 3781, 3780, 3779, 3777, 3776, 3774, 3773, 3769, 3767,
        3766, 3763, 3760, 3758, 3756, 3754, 3753, 3750, 3748, 3746,
        3743, 3741, 3740, 3738, 3737, 3735, 3733, 3731, 3728, 3725,
        3722, 3720, 3715, 3712, 3710, 3707, 3702, 3698, 3694, 3691,
        3687, 3685, 3684, 3684, 3684, 3682, 3681, 3681, 3681, 3678,
        3677, 3674, 3664, 3651, 3632, 3613, 3579, 3552, 3520, 3483,
    ]);

    internal static readonly LogitechBatteryCurve BatteryCurve0B1F = new(
    [
        4095, 4085, 4076, 4072, 4065, 4060, 4058, 4051, 4042, 4031,
        4014, 4004, 3995, 3988, 3980, 3975, 3972, 3970, 3966, 3963,
        3959, 3951, 3947, 3942, 3937, 3929, 3923, 3919, 3913, 3904,
        3896, 3888, 3876, 3869, 3863, 3858, 3851, 3847, 3843, 3838,
        3834, 3831, 3828, 3823, 3820, 3818, 3813, 3811, 3808, 3806,
        3802, 3800, 3798, 3795, 3792, 3790, 3787, 3785, 3784, 3781,
        3779, 3777, 3775, 3772, 3770, 3768, 3764, 3761, 3758, 3755,
        3750, 3747, 3743, 3738, 3735, 3733, 3732, 3728, 3725, 3721,
        3717, 3711, 3707, 3703, 3694, 3688, 3685, 3684, 3683, 3682,
        3681, 3678, 3676, 3670, 3644, 3613, 3577, 3508, 3447, 3366,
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
