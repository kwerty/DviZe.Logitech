using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.ReceiverNotifications;

public interface IHidPPReceiverNotificationsFeature : IHidPPFeature
{
    /// <summary>
    /// Subscribes to the receiver's pairing events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Subscribing schedules the callback for each currently paired device.
    /// Take extra care to ensure your callback does not throw, as an unhandled exception ends the background task.
    /// Prefer a single subscription, as each one makes the receiver announce its devices again.
    /// </remarks>
    Task<IDisposable> SubscribeToPairingEventsAsync(Action<HidPPPairingEvent> callback, CancellationToken cancellationToken = default);
}
