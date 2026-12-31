using Kwerty.DviZe.Workers;
using System;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

internal sealed class LogitechSubscriptionWorker(LogitechSubscription subscription, IWorkerProvider<LogitechEnumeratorSession> sessionProvider) : Worker, IDisposable
{
    LogitechEnumeratorSession session;
    IDisposable sessionReleaser;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        (session, sessionReleaser) = await sessionProvider.LeaseAsync(startingContext.CancellationToken).ConfigureAwait(false);
        session.AddSubscription(subscription);
        startingContext.Complete();
        session.StoppingToken.Register(() => Context.TryStop());
    }

    protected override Task OnStoppingAsync()
    {
        session.RemoveSubscription(subscription);
        sessionReleaser.Dispose();
        return Task.CompletedTask;
    }

    void IDisposable.Dispose() => Context.TryStop();
}
