using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public sealed class LogitechEnumerator : ILogitechEnumerator, IAsyncDisposable
{
    readonly IHidPPEnumerator hidPPEnumerator;
    readonly LogitechOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly OnDemand<LogitechEnumeratorSession> sessionOnDemand;
    readonly Runner<LogitechSubscriptionWorker> subscriptionRunner;

    public LogitechEnumerator(IHidPPEnumerator hidPPEnumerator, ILoggerFactory loggerFactory)
        : this(hidPPEnumerator, LogitechOptions.Default, loggerFactory)
    {
    }

    public LogitechEnumerator(IHidPPEnumerator hidPPEnumerator, LogitechOptions options, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(hidPPEnumerator, nameof(hidPPEnumerator));
        ArgumentNullException.ThrowIfNull(options, nameof(options));
        ArgumentNullException.ThrowIfNull(loggerFactory, nameof(loggerFactory));

        this.hidPPEnumerator = hidPPEnumerator;
        this.options = options;
        this.loggerFactory = loggerFactory;
        var sessionOnDemandOptions = new OnDemandOptions
        {
            RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart,
            ReleasePolicy = options.EnumeratorSessionReleasePolicy,
        };
        sessionOnDemand = new OnDemand<LogitechEnumeratorSession>(sessionOnDemandOptions, CreateSession, loggerFactory);
        subscriptionRunner = new Runner<LogitechSubscriptionWorker>(loggerFactory);
    }

    public Task<IDisposable> SubscribeAsync(Action<LogitechEvent<ILogitechDevice>> callback, CancellationToken cancellationToken = default)
        => SubscribeAsyncCore(filter: null, callback, cancellationToken);

    public Task<IDisposable> SubscribeAsync(LogitechEventType filter, Action<LogitechEvent<ILogitechDevice>> callback, CancellationToken cancellationToken = default)
        => SubscribeAsyncCore(filter, callback, cancellationToken);

    public Task<IDisposable> SubscribeAsync<TDevice>(Action<LogitechEvent<TDevice>> callback, CancellationToken cancellationToken = default) where TDevice : class, ILogitechDevice
        => SubscribeAsyncCore(filter: null, callback, cancellationToken);

    public Task<IDisposable> SubscribeAsync<TDevice>(LogitechEventType filter, Action<LogitechEvent<TDevice>> callback, CancellationToken cancellationToken = default) where TDevice : class, ILogitechDevice
        => SubscribeAsyncCore(filter, callback, cancellationToken);

    async Task<IDisposable> SubscribeAsyncCore<TDevice>(LogitechEventType? filter, Action<LogitechEvent<TDevice>> callback, CancellationToken cancellationToken) where TDevice : class, ILogitechDevice
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        var worker = new LogitechSubscriptionWorker(new LogitechSubscription<TDevice>(filter, callback), sessionOnDemand);
        await subscriptionRunner.StartWorkerAsync(worker, cancellationToken).ConfigureAwait(false);
        return worker;
    }

    public async ValueTask DisposeAsync()
    {
        await subscriptionRunner.DisposeAsync().ConfigureAwait(false);
        await sessionOnDemand.DisposeAsync().ConfigureAwait(false);
    }

    LogitechEnumeratorSession CreateSession() => new(hidPPEnumerator, options, loggerFactory);
}
