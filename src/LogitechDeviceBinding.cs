using Kwerty.DviZe.Common;
using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Resilience;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

internal abstract class LogitechDeviceBinding : Worker
{
    static int prevInstanceId;
    readonly ILogitechDevice parent;
    readonly int instanceId;
    readonly LogitechEnumeratorSession session;
    protected readonly IHidPPDevice hidPPDevice;
    readonly int? hidPPDeviceIndex;
    readonly LogitechOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly IDelayGenerator retryDelayGenerator;
    readonly ILogger logger;
    IDisposable turn;
    IHidPPUnitAndModelFeature unitAndModelFeature;
    LogitechDeviceDescriptor descriptor;
    Worker device;
    WorkerContext<Worker> workerContext;
    Task mountTask;
    volatile bool didMount;

    protected LogitechDeviceBinding(ILogitechDevice parent, LogitechEnumeratorSession session, IHidPPDevice hidPPDevice, int? hidPPDeviceIndex,
        LogitechOptions options, ILoggerFactory loggerFactory)
    {
        this.parent = parent;
        instanceId = Interlocked.Increment(ref prevInstanceId);
        this.session = session;
        this.hidPPDevice = hidPPDevice;
        this.hidPPDeviceIndex = hidPPDeviceIndex;
        this.options = options;
        this.loggerFactory = loggerFactory;
        retryDelayGenerator = options.DeviceMountingRetryPolicy;
        logger = loggerFactory.CreateLogger(GetType());
    }

    public bool TryStop() => Context.TryStop();

    protected sealed override Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        mountTask = startingContext.Completed.ContinueWith(_ => MountAsync(),
            CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();

        return Task.CompletedTask;
    }

    async Task MountAsync()
    {
        try
        {
            // A device that drops off and comes back can briefly have two bindings simultaneously. Plugged in or over
            // bluetooth that's harmless, as each connection has a HID handle of its own. But behind a receiver or accessory
            // hub, a device is effectively just an index on a shared transport, so a new binding must wait its turn
            // behind the old one at the same index.
            turn = await TakeTurnAsync().ConfigureAwait(false);

            var attempt = 0;
            while (true)
            {
                try
                {
                    descriptor ??= await IdentifyAsync().ConfigureAwait(false);

                    var deviceContext = new LogitechDeviceContext
                    {
                        Parent = parent,
                        Session = session,
                        Descriptor = descriptor,
                        InstanceId = instanceId,
                        HidPPDevice = hidPPDevice,
                        HidPPDeviceIndex = hidPPDeviceIndex,
                        SharedFeatures = GetSharedFeatures(),
                    };

                    device = descriptor.CreateInstance(deviceContext, options, loggerFactory);

                    workerContext = new WorkerContext<Worker>(device, loggerFactory);

                    await workerContext.StartAsync(Context.StoppingToken).ConfigureAwait(false);
                    break;
                }
                catch (LogitechException ex) when (ex.InnerException is HidAccessConflictException
                    || ex.InnerException is IOException // This would usually indicate a device is being dismounted, but it may be recoverable.
                    || ex is HidPPDeviceErrorException { Error: HidPPDeviceError.ConnectFail }
                    || ex is HidPPDeviceErrorException { Error: HidPPDeviceError.Busy }
                    || ex is HidPPDeviceErrorException { Error: HidPPDeviceError.ResourceError }
                    || ex is HidPPTimeoutException)
                {
                    if (retryDelayGenerator.TryNext(++attempt, out var delay))
                    {
                        logger.LogWarning(GetLogState(), ex, (_, _) => $"Device mounting failed. Retrying in {delay.TotalMilliseconds}ms.");
                        await Task.Delay(delay, Context.StoppingToken).ConfigureAwait(false);
                        continue;
                    }

                    throw;
                }
            }

            if (device is ILogitechDevice d)
            {
                session.AddDevice(d);
            }

            logger.LogDebug(GetLogState(), static (_, _) => "Device mounted.");

            didMount = true;
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            logger.LogDebug(GetLogState(), static (_, _) => "Device mounting canceled.");
        }
        catch (LogitechException ex)
        {
            logger.LogWarning(GetLogState(), ex, static (_, _) => "Device mounting failed.");
        }
        catch (Exception ex)
        {
            logger.LogCritical(GetLogState(), ex, static (_, _) => "Unhandled exception while mounting device.");
        }
        finally
        {
            if (!didMount)
            {
                await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
                turn?.Dispose();
            }
        }
    }

    protected sealed override async Task OnStoppingAsync()
    {
        await mountTask.ConfigureAwait(false);

        if (didMount)
        {
            await workerContext.DisposeAsync().ConfigureAwait(false);

            if (device is ILogitechDevice d)
            {
                session.RemoveDevice(d);
            }

            await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);

            logger.LogDebug(GetLogState(), static (_, _) => "Device dismounted.");

            turn.Dispose();
        }
    }

    protected virtual Task<IDisposable> TakeTurnAsync() => Task.FromResult(Disposable.Null);

    async Task<LogitechDeviceDescriptor> IdentifyAsync()
    {
        var candidates = await GetCandidateDescriptorsAsync().ConfigureAwait(false);
        if (candidates.Count == 0)
        {
            return LogitechDeviceDescriptor.Default;
        }

        if (candidates.Any(d => d.ExtendedModelIds.Count > 0))
        {
            var unitAndModelFeature = await GetUnitAndModelFeatureAsync().ConfigureAwait(false)
                ?? throw new NotImplementedException("Misconfigured descriptor. Matching by ExtendedModelId requires UnitAndModel (0x0003).");

            var derivative = candidates.FirstOrDefault(d => d.ExtendedModelIds.Contains(unitAndModelFeature.ExtendedModelId));
            if (derivative != null)
            {
                return derivative;
            }
        }

        return candidates.FirstOrDefault(d => d.ExtendedModelIds.Count == 0)
            ?? throw new NotImplementedException("Misconfigured descriptor. No descriptor matches the device's ExtendedModelId.");
    }

    protected abstract Task<IReadOnlyList<LogitechDeviceDescriptor>> GetCandidateDescriptorsAsync();

    protected virtual IReadOnlyList<IHidPPFeature> GetSharedFeatures() => unitAndModelFeature != null ? [unitAndModelFeature] : [];

    // Must only be called while mounting.
    protected async Task<IHidPPUnitAndModelFeature> GetUnitAndModelFeatureAsync()
    {
        return unitAndModelFeature ??= await hidPPDevice.GetFeatureAsync<IHidPPUnitAndModelFeature>(hidPPDeviceIndex, Context.StoppingToken).ConfigureAwait(false);
    }

    LogitechDeviceLogState GetLogState() => new()
    {
        DeviceName = descriptor?.DeviceName,
        DeviceInstanceId = instanceId,
        HidPPDeviceInstanceId = hidPPDevice.InstanceId,
        HidPPDeviceIndex = hidPPDeviceIndex,
        HidProductId = hidPPDevice.HidProductId,
        HidContainerId = hidPPDevice.HidContainerId,
    };
}
