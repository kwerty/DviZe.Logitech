using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG535Headset : LogitechStandardDevice
{
    internal LogitechG535Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4145, 4136, 4126, 4118, 4108, 4100, 4093, 4087, 4078, 4071,
        4065, 4058, 4057, 4049, 4040, 4027, 4013, 4000, 3990, 3981,
        3974, 3970, 3963, 3960, 3955, 3954, 3950, 3947, 3940, 3935,
        3929, 3924, 3918, 3909, 3907, 3901, 3894, 3885, 3879, 3871,
        3863, 3856, 3849, 3845, 3839, 3835, 3829, 3825, 3822, 3819,
        3814, 3812, 3809, 3806, 3802, 3799, 3796, 3794, 3791, 3789,
        3786, 3784, 3783, 3780, 3777, 3776, 3773, 3771, 3769, 3767,
        3764, 3761, 3758, 3756, 3753, 3750, 3745, 3743, 3738, 3737,
        3730, 3728, 3723, 3717, 3714, 3708, 3702, 3691, 3688, 3687,
        3684, 3684, 3681, 3678, 3671, 3648, 3605, 3562, 3491, 3391,
    ]);
}
