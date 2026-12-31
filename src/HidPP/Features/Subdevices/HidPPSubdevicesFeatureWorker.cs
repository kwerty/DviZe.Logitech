using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;

internal sealed partial class HidPPSubdevicesFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPSubdevicesFeature
{
    const byte fxnSubdeviceEvent = 0x00;
    readonly byte fxnDiscover = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly Runner<Subscription> subscriptionRunner = new(loggerFactory);

    protected override async Task OnStoppingAsync()
    {
        await subscriptionRunner.DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeAsync(Action<HidPPSubdeviceEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var subscription = new Subscription(this, callback);

        try
        {
            await subscriptionRunner.StartWorkerAsync(subscription, cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        return subscription;
    }
}
