using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatusV2;

public interface IHidPPBatteryStatusV2Feature : IHidPPFeature
{
    bool IsBatteryRechargeable { get; }

    /// <summary>
    /// Subscribes to battery events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>Subscribing schedules the callback immediately.</remarks>
    Task<IDisposable> SubscribeAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken = default);
}
