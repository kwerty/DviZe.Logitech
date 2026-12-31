using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechProXWirelessHeadset : LogitechStandardDevice
{
    internal LogitechProXWirelessHeadset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4093, 4081, 4071, 4060, 4049, 4041, 4034, 4025, 4013, 3998,
        3987, 3977, 3968, 3961, 3954, 3947, 3939, 3932, 3925, 3919,
        3911, 3904, 3896, 3888, 3881, 3872, 3865, 3856, 3848, 3842,
        3835, 3827, 3822, 3816, 3812, 3806, 3802, 3797, 3793, 3790,
        3786, 3783, 3779, 3776, 3773, 3769, 3767, 3764, 3761, 3760,
        3756, 3754, 3753, 3750, 3747, 3745, 3743, 3741, 3740, 3737,
        3734, 3733, 3730, 3727, 3722, 3720, 3717, 3714, 3711, 3708,
        3704, 3700, 3697, 3692, 3688, 3684, 3679, 3674, 3668, 3662,
        3659, 3658, 3655, 3652, 3648, 3638, 3622, 3603, 3582, 3560,
        3537, 3514, 3490, 3464, 3438, 3414, 3385, 3362, 3335, 3304,
    ]);
}
