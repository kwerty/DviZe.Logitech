using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

/// <summary>
/// A USB receiver that pairs with wireless devices.
/// </summary>
public interface ILogitechReceiver : ILogitechDevice
{
    bool ILogitechDevice.IsBatteryReportingSupported => false;

    Task<IDisposable> ILogitechDevice.SubscribeToBatteryEventsAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken) => Task.FromException<IDisposable>(new NotSupportedException());

    Task<LogitechProfileMode> ILogitechDevice.GetProfileModeAsync(CancellationToken cancellationToken) => Task.FromResult(LogitechProfileMode.Fixed);

    Task ILogitechDevice.SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken) => Task.FromException(new NotSupportedException());
}
