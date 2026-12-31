using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public interface ILogitechEnumerator : IAsyncDisposable
{
    /// <summary>
    /// Subscribes to device events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>The callback is invoked once for each currently mounted device, and again any time a device is mounted or dismounted.</remarks>
    Task<IDisposable> SubscribeAsync(Action<LogitechEvent<ILogitechDevice>> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to device events of the given type.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>The callback is invoked once for each currently mounted device, filter permitting.</remarks>
    Task<IDisposable> SubscribeAsync(LogitechEventType filter, Action<LogitechEvent<ILogitechDevice>> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to <typeparamref name="TDevice"/> events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>The callback is invoked once for each currently mounted <typeparamref name="TDevice"/>, and again any time one is mounted or dismounted.</remarks>
    Task<IDisposable> SubscribeAsync<TDevice>(Action<LogitechEvent<TDevice>> callback, CancellationToken cancellationToken = default) where TDevice : class, ILogitechDevice;

    /// <summary>
    /// Subscribes to <typeparamref name="TDevice"/> events of the given type.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>The callback is invoked once for each currently mounted <typeparamref name="TDevice"/>, filter permitting.</remarks>
    Task<IDisposable> SubscribeAsync<TDevice>(LogitechEventType filter, Action<LogitechEvent<TDevice>> callback, CancellationToken cancellationToken = default) where TDevice : class, ILogitechDevice;
}
