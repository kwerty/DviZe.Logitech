using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

public sealed class HidPPEnumerator : IHidPPEnumerator
{
    readonly IHidEnumerator hidEnumerator;
    readonly HidPPOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly OnDemand<HidPPEnumeratorSession> sessionOnDemand;
    readonly Runner<HidPPSubscriptionWorker> subscriptionRunner;

    public HidPPEnumerator(IHidEnumerator hidEnumerator, ILoggerFactory loggerFactory)
        : this(hidEnumerator, HidPPOptions.Default, loggerFactory)
    {
    }

    public HidPPEnumerator(IHidEnumerator hidEnumerator, HidPPOptions options, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(hidEnumerator, nameof(hidEnumerator));
        ArgumentNullException.ThrowIfNull(options, nameof(options));
        ArgumentNullException.ThrowIfNull(loggerFactory, nameof(loggerFactory));

        this.hidEnumerator = hidEnumerator;
        this.options = options;
        this.loggerFactory = loggerFactory;

        var sessionOnDemandOptions = new OnDemandOptions
        {
            RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart,
            ReleasePolicy = options.EnumeratorSessionReleasePolicy,
        };
        sessionOnDemand = new OnDemand<HidPPEnumeratorSession>(sessionOnDemandOptions, CreateSession, loggerFactory);
        subscriptionRunner = new Runner<HidPPSubscriptionWorker>(loggerFactory);
    }

    public async Task<IDisposable> SubscribeAsync(Action<HidPPEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        var worker = new HidPPSubscriptionWorker(new HidPPSubscription(callback), sessionOnDemand);
        await subscriptionRunner.StartWorkerAsync(worker, cancellationToken).ConfigureAwait(false);
        return worker;
    }

    public async ValueTask DisposeAsync()
    {
        await subscriptionRunner.DisposeAsync().ConfigureAwait(false);
        await sessionOnDemand.DisposeAsync().ConfigureAwait(false);
    }

    HidPPEnumeratorSession CreateSession() => new(hidEnumerator, options, loggerFactory);
}
