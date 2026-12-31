using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.ReceiverNotifications;

// ReceiverNotifications (0x1895) is how a HID++ 2.0 receiver notifies software of its paired devices.
// The feature debuted in 2026 with the PRO X3 Superstrike and its receiver (PID 0xC54F).
// Historically, every receiver spoke HID++ 1.0 and managed its notifications through registers (see HidPPDevice.PairingSubscription).
// This feature delivers the same functionality, in much the same way, with a couple of minor improvements (see Subscription).
internal sealed partial class HidPPReceiverNotificationsFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPReceiverNotificationsFeature
{
    const byte fxnDeviceDisconnectedEvent = 0x00;
    const byte fxnDeviceConnectedEvent = 0x10;
    readonly byte fxnFakeDeviceArrival = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly byte fxnGetHidppReporting = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);
    readonly byte fxnSetHidppReporting = NibbleHelper.CombineNibbles(0x4, options.SoftwareId);
    readonly Runner<Subscription> subscriptionRunner = new(loggerFactory);

    protected override async Task OnStoppingAsync()
    {
        await subscriptionRunner.DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeToPairingEventsAsync(Action<HidPPPairingEvent> callback, CancellationToken cancellationToken = default)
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
