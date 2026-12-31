using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

public interface IHidPPEnumerator : IAsyncDisposable
{
    /// <summary>
    /// Subscribes to device events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>The callback is invoked once for each currently mounted device, and again any time a device is mounted or dismounted.</remarks>
    Task<IDisposable> SubscribeAsync(Action<HidPPEvent> callback, CancellationToken cancellationToken = default);
}
