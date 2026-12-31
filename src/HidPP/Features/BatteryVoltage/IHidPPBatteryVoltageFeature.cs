using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltage;

public interface IHidPPBatteryVoltageFeature : IHidPPFeature
{
    /// <summary>
    /// Subscribes to battery events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>Subscribing schedules the callback immediately.</remarks>
    Task<IDisposable> SubscribeAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken = default);
}
