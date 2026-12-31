using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

/// <summary>
/// A USB dongle that connects to a headset.
/// </summary>
public interface ILogitechDongle : ILogitechDevice
{
    string ILogitechDevice.SerialNumber => null;

    bool ILogitechDevice.IsBatteryReportingSupported => false;

    Task<IDisposable> ILogitechDevice.SubscribeToBatteryEventsAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken) => Task.FromException<IDisposable>(new NotSupportedException());

    Task<LogitechProfileMode> ILogitechDevice.GetProfileModeAsync(CancellationToken cancellationToken) => Task.FromResult(LogitechProfileMode.Fixed);

    Task ILogitechDevice.SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken) => Task.FromException(new NotSupportedException());
}
