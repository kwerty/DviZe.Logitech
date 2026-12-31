using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPLightingSessionCommon : IAsyncDisposable
{
    Task SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect, CancellationToken cancellationToken);

    Task SetPowerModeAsync(HidPPRgbPowerMode powerMode, CancellationToken cancellationToken) => throw new NotSupportedException();

    Task<IDisposable> SubscribeToIdleEventsAsync(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken) => throw new NotSupportedException();

    // Unlike the other default method implementations, this one is called unconditionally, so it must not throw.
    Task<IDisposable> SubscribeToEffectSyncEventsAsync(Action<HidPPRgbEffectSyncEvent> callback, CancellationToken cancellationToken) => Task.FromResult(Disposable.Null);

    Task CorrectEffectDriftAsync(LogitechRgbEffectZone zone, int correctionMs, CancellationToken cancellationToken) => throw new NotSupportedException();
}
