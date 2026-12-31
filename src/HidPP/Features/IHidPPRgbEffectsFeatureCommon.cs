using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPRgbEffectsFeatureCommon : IHidPPFeature
{
    bool IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType);

    Task<IHidPPLightingSessionCommon> GetLightingSessionAsync(CancellationToken cancellationToken);

    Task SetIdleTimeoutsAsync(LogitechDeviceIdleTimeouts idleTimeouts, CancellationToken cancellationToken) => throw new NotSupportedException();
}
