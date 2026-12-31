using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPBatteryStatusFeatureCommon : IHidPPFeature
{
    Task<IDisposable> SubscribeAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken);
}
