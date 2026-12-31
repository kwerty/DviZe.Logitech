using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPBatteryVoltageFeatureCommon : IHidPPFeature
{
    Task<IDisposable> SubscribeAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken);
}
