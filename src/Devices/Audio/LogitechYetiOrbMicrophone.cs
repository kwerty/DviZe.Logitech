using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechYetiOrbMicrophone : LogitechStandardRgbDevice
{
    internal LogitechYetiOrbMicrophone(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.IdleState, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.IdleState, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.IdleState, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.IdleState, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.InUseState, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.InUseState, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.InUseState, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.InUseState, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.MutedState, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.MutedState, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.MutedState, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.MutedState, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.SoftMutedState, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.SoftMutedState, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.SoftMutedState, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.SoftMutedState, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
    ]);
}
