using Kwerty.DviZe.Workers;
using System;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPSubscriptionWorker(HidPPSubscription subscription, IWorkerProvider<HidPPEnumeratorSession> sessionProvider)
    : Worker, IDisposable
{
    HidPPEnumeratorSession session;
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
