using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG933Headset : LogitechStandardRgbDevice
{
    internal LogitechG933Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4038, 4019, 4005, 3994, 3983, 3975, 3964, 3953, 3946, 3938,
        3929, 3922, 3913, 3902, 3890, 3877, 3865, 3855, 3848, 3840,
        3832, 3825, 3819, 3811, 3806, 3801, 3793, 3787, 3781, 3773,
        3765, 3759, 3753, 3746, 3738, 3731, 3725, 3719, 3714, 3707,
        3702, 3696, 3692, 3686, 3683, 3679, 3673, 3670, 3666, 3661,
        3658, 3655, 3652, 3649, 3646, 3642, 3640, 3637, 3635, 3633,
        3629, 3627, 3625, 3622, 3620, 3619, 3618, 3615, 3614, 3611,
        3609, 3606, 3604, 3601, 3598, 3596, 3592, 3591, 3590, 3590,
        3590, 3590, 3590, 3590, 3590, 3590, 3590, 3586, 3580, 3577,
        3570, 3569, 3567, 3561, 3553, 3542, 3514, 3478, 3421, 3341,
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
