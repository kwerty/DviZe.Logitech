using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;

public interface IHidPPSubdevicesFeature : IHidPPFeature
{
    /// <summary>
    /// Subscribes to subdevice connection events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Subscribing while subdevices are connected schedules a callback for each.
    /// Take extra care to ensure your callback does not throw, as an unhandled exception ends the background task.
    /// Prefer a single subscription, as each one makes the device announce its subdevices again.
    /// </remarks>
    Task<IDisposable> SubscribeAsync(Action<HidPPSubdeviceEvent> callback, CancellationToken cancellationToken = default);
}
