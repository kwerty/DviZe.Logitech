using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logitech.HidPP.Features;
using Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.Devices;

public partial class LogitechStandardRgbDevice : LogitechStandardDevice, ILogitechRgbDevice
{
    readonly OnDemand<LightingSession> lightingSessionOnDemand;
    private protected IHidPPRgbEffectsFeatureCommon rgbEffectsFeature;
    private protected IHidPPPerKeyLightingFeatureCommon perKeyLightingFeature;

    internal LogitechStandardRgbDevice(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
        var lightingSessionOptions = new OnDemandOptions
        {
            RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart,
            ReleasePolicy = options.LightingSessionReleasePolicy,
        };
        lightingSessionOnDemand = new OnDemand<LightingSession>(lightingSessionOptions, CreateLightingSession, loggerFactory);
    }

    public bool IsLightingMonochrome => deviceContext.Descriptor.IsLightingMonochrome;

    public bool IsPowerSavingSupported => deviceContext.Descriptor.IsRgbPowerSavingSupported;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        await base.OnStartingAsync(startingContext).ConfigureAwait(false);
        if (startingContext.Completed.IsFaulted)
        {
            return;
        }

        try
        {
            if (deviceContext.Descriptor.RgbEffectTable == null)
            {
                throw new NotImplementedException("Misconfigured descriptor. Lighting requires an RgbEffectTable.");
            }

            rgbEffectsFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPRgbEffectsFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false)
                ?? throw new NotImplementedException("Misconfigured descriptor. Lighting requires LedControl (0x1300), RgbEffects (0x8070) or RgbEffectsV2 (0x8071).");

            foreach (var row in deviceContext.Descriptor.RgbEffectTable.rows.Values)
            {
                if (!rgbEffectsFeature.IsEffectSupported(row.Zone, row.EffectType))
                {
                    throw new NotImplementedException($"Misconfigured descriptor. {row.Zone} zone doesn't support {row.EffectType}.");
                }
            }

            if (deviceContext.Descriptor.IsRgbPowerSavingSupported
                && rgbEffectsFeature is not IHidPPRgbEffectsV2Feature)
            {
                throw new NotImplementedException("Misconfigured descriptor. RGB power saving requires RgbEffectsV2 (0x8071).");
            }

            if (deviceContext.Descriptor.IsPerKeyLightingSupported)
            {
                perKeyLightingFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPPerKeyLightingFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false)
                    ?? throw new NotImplementedException("Misconfigured descriptor. Per-key lighting requires PerKeyLighting (0x8080) or PerKeyLightingV2 (0x8081).");
            }
        }
        catch (Exception ex)
        {
            startingContext.Complete(ex);
            await (perKeyLightingFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await (rgbEffectsFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await base.OnStoppingAsync().ConfigureAwait(false);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        await lightingSessionOnDemand.DisposeAsync().ConfigureAwait(false);
        await (perKeyLightingFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        await rgbEffectsFeature.DisposeAsync().ConfigureAwait(false);
        await base.OnStoppingAsync().ConfigureAwait(false);
    }

    public bool IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType)
        => deviceContext.Descriptor.RgbEffectTable.TryGetRow(zone, effectType, out _);

    public bool IsEffectIntensitySupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType)
    {
        return deviceContext.Descriptor.RgbEffectTable.TryGetRow(zone, effectType, out var row)
            && row.IsIntensityFixed == false;
    }

    public async Task SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(effect, nameof(effect));

        if (!IsEffectSupported(zone, effect.EffectType))
        {
            throw new NotSupportedException();
        }

        if (IsLightingMonochrome)
        {
            effect = effect.ToMonochrome();
        }

        var ct = cancellationToken;

        var lease = await GetLightingSessionAsync(ct).ConfigureAwait(false);
        try
        {
            if (lease.MayHaveStartedWorker)
            {
                ct = CancellationToken.None;
            }

            await lease.Worker.SetEffectAsyncCore(zone, effect, ct).ConfigureAwait(false);
        }
        finally
        {
            lease.Releaser.Dispose();
        }
    }

    public async Task SleepAsync(CancellationToken cancellationToken = default)
    {
        if (!IsPowerSavingSupported)
        {
            throw new NotSupportedException();
        }

        var ct = cancellationToken;

        var lease = await GetLightingSessionAsync(ct).ConfigureAwait(false);
        try
        {
            if (lease.MayHaveStartedWorker)
            {
                ct = CancellationToken.None;
            }

            await lease.Worker.SleepAsyncCore(ct).ConfigureAwait(false);
        }
        finally
        {
            lease.Releaser.Dispose();
        }
    }

    public async Task<IDisposable> SubscribeToIdleEventsAsync(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        if (!IsPowerSavingSupported)
        {
            throw new NotSupportedException();
        }

        IDisposable subscription;

        var ct = cancellationToken;

        var lease = await GetLightingSessionAsync(ct).ConfigureAwait(false);
        try
        {
            if (lease.MayHaveStartedWorker)
            {
                ct = CancellationToken.None;
            }

            subscription = await lease.Worker.SubscribeToIdleEventsAsyncCore(callback, ct).ConfigureAwait(false);
        }
        catch
        {
            lease.Releaser.Dispose();
            throw;
        }

        return Disposable.FromCallback(() =>
        {
            subscription.Dispose();
            lease.Releaser.Dispose();
        });
    }

    private protected async Task<OnDemandLease<LightingSession>> GetLightingSessionAsync(CancellationToken cancellationToken)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        try
        {
            return await lightingSessionOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
    }

    LightingSession CreateLightingSession() => new(this);
}
