using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;

public interface IHidPPBatteryVoltageV2Feature : IHidPPFeature
{
    /// <summary>
    /// Subscribes to link events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>Subscribing while the device is connected schedules the callback immediately.</remarks>
    Task<IDisposable> SubscribeToLinkEventsAsync(Action<HidPPLinkEvent> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to battery events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Subscribing while the device is connected schedules the callback immediately.
    /// Battery state isn't reported while the device is disconnected.
    /// </remarks>
    Task<IDisposable> SubscribeToBatteryEventsAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken = default);
}
