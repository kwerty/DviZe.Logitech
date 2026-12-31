using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG533Headset : LogitechStandardDevice
{
    internal LogitechG533Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4007, 3994, 3984, 3974, 3968, 3881, 3881, 3881, 3881, 3881,
        3881, 3881, 3881, 3881, 3881, 3881, 3881, 3881, 3878, 3875,
        3870, 3863, 3856, 3847, 3838, 3832, 3832, 3824, 3819, 3814,
        3809, 3804, 3799, 3796, 3791, 3789, 3786, 3783, 3779, 3776,
        3773, 3770, 3767, 3764, 3761, 3760, 3756, 3754, 3751, 3750,
        3747, 3745, 3743, 3740, 3740, 3737, 3735, 3733, 3730, 3728,
        3727, 3725, 3724, 3721, 3720, 3718, 3717, 3714, 3711, 3708,
        3707, 3704, 3699, 3697, 3695, 3692, 3691, 3687, 3684, 3681,
        3675, 3671, 3666, 3664, 3661, 3654, 3648, 3645, 3643, 3641,
        3641, 3638, 3635, 3629, 3618, 3589, 3550, 3506, 3447, 3373,
    ]);
}
