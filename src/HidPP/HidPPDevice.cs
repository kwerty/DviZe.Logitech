using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed partial class HidPPDevice : Worker, IHidPPDevice
{
    readonly byte fxnGetFeature;
    readonly byte fxnProtocolVersion;
    readonly HidPPDeviceContext deviceContext;
    readonly HidPPOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly ILogger logger;
    readonly HidPPDeviceLogState defaultLogState;
    readonly bool isVlpSupported;
    readonly ConcurrentDictionary<LogitechDeviceIndex, LogitechDeviceQuirks> quirks = [];
    readonly OnDemand<HidPPDeviceSession> sessionOnDemand;
    readonly Runner<HidPPFeatureWorker> featureRunner;
    readonly Runner<PairingSubscription> subscriptionRunner;

    public HidPPDevice(HidPPDeviceContext deviceContext, HidPPOptions options, ILoggerFactory loggerFactory)
    {
        fxnGetFeature = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
        fxnProtocolVersion = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
        this.deviceContext = deviceContext;
        this.options = options;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.CreateLogger<HidPPDevice>();
        defaultLogState = new HidPPDeviceLogState
        {
            DeviceInstanceId = deviceContext.InstanceId,
            HidProductId = deviceContext.HidProductId,
            HidContainerId = deviceContext.HidContainerId,
        };
        isVlpSupported = deviceContext.HidDevices.Keys.Any(x => x.protocol == HidPPProtocol.Vlp);
        var sessionOnDemandOptions = new OnDemandOptions
        {
            RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart,
            ReleasePolicy = options.DeviceSessionReleasePolicy,
        };
        sessionOnDemand = new OnDemand<HidPPDeviceSession>(sessionOnDemandOptions, CreateSession, loggerFactory);
        featureRunner = new Runner<HidPPFeatureWorker>(loggerFactory);
        subscriptionRunner = new Runner<PairingSubscription>(loggerFactory);
    }

    internal bool TryStop() => Context.TryStop();

    public int InstanceId => deviceContext.InstanceId;

    public int HidProductId => deviceContext.HidProductId;

    public string HidContainerId => deviceContext.HidContainerId;

    public IReadOnlyDictionary<HidPPUsage, IHidDevice> HidDevices => deviceContext.HidDevices;

    public Task Dismounted => Context.Stopped;

    protected override Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var logState = new HidPPDeviceLogState.DeviceMounted
        {
            DeviceInstanceId = deviceContext.InstanceId,
            HidProductId = deviceContext.HidProductId,
            HidContainerId = deviceContext.HidContainerId,
            HidDeviceIds = deviceContext.HidDevices.ToDictionary(x => x.Key.ToString(), x => x.Value.PlatformDeviceId),
        };
        logger.LogDebug(logState, static (_, _) => "Device mounted.");
        return Task.CompletedTask;
    }

    protected override async Task OnStoppingAsync()
    {
        await subscriptionRunner.DisposeAsync().ConfigureAwait(false);
        await featureRunner.DisposeAsync().ConfigureAwait(false);
        await sessionOnDemand.DisposeAsync().ConfigureAwait(false);

        logger.LogDebug(defaultLogState, static (_, _) => "Device dismounted.");
    }

    public void SetQuirkHandling(int? deviceIndex, LogitechDeviceQuirks quirks)
    {
        this.quirks[new LogitechDeviceIndex(deviceIndex)] = quirks;
    }

    public async Task PingAsync(int? deviceIndex, CancellationToken cancellationToken = default)
    {
        var (session, sessionReleaser) = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(new(deviceIndex), HidPPConstants.RootFeatureIndex, fxnProtocolVersion);
            _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
        }
        catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidSubId)
        {
            return; // Legacy devices respond with an error, which is treated as a successful ping.
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public async Task<Version> GetProtocolVersionAsync(int? deviceIndex, CancellationToken cancellationToken = default)
    {
        var (session, sessionReleaser) = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(new(deviceIndex), HidPPConstants.RootFeatureIndex, fxnProtocolVersion);
            var response = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
            return new Version(response.Arguments[0], response.Arguments[1]);
        }
        catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidSubId)
        {
            return new Version(1, 0); // Legacy devices respond with an error, which is treated as version 1.0.
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public async Task<bool> IsReceiverAsync(CancellationToken cancellationToken = default)
    {
        var count = await GetPairedDeviceCountAsyncCore(cancellationToken).ConfigureAwait(false);
        return count.HasValue;
    }

    public async Task<int> GetPairedDeviceCountAsync(CancellationToken cancellationToken = default)
    {
        var count = await GetPairedDeviceCountAsyncCore(cancellationToken).ConfigureAwait(false);
        return count ?? throw new NotSupportedException();
    }

    async Task<int?> GetPairedDeviceCountAsyncCore(CancellationToken cancellationToken)
    {
        // This operation uses the legacy GetRegister feature, which does not include the SoftwareId in the low nibble
        // of HidPPCommand.FunctionIndex. As a result, there's no way to determine whether a response is intended for us,
        // versus other software. This is acceptable here, because both would carry the same value.

        var (session, sessionReleaser) = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(LogitechDeviceIndex.Root, HidPPConstants.LegacyGetRegisterFeature, HidPPConstants.LegacyConnectionStateRegister);
            var response = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
            return response.Arguments[1];
        }
        catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidAddress // Device is not a receiver (legacy error).
            || ex.Error == HidPPDeviceError.InvalidFeatureIndex) // Device is not a receiver (modern error).
        {
            return null;
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public async Task<IDisposable> SubscribeToPairingEventsAsync(Action<HidPPPairingEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        try
        {
            var worker = new PairingSubscription(this, callback);
            await subscriptionRunner.StartWorkerAsync(worker, cancellationToken).ConfigureAwait(false);
            return worker;
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
    }

    public async Task<bool> IsFeatureSupportedAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
    {
        var featureDescriptors = HidPPFeatureDescriptor.Resolve<TFeature>();

        var (session, sessionReleaser) = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        using (sessionReleaser)
        {
            foreach (var featureDescriptor in featureDescriptors)
            {
                var featureInfo = await GetFeatureInfoAsync(session, new(deviceIndex), featureDescriptor, cancellationToken).ConfigureAwait(false);
                if (featureInfo.isSupported)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public async Task<TFeature> GetFeatureAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
    {
        // Newest first, eg.. for IHidPPRgbEffectsFeatureCommon, RgbEffects (0x8070) is tried before LedControl (0x1300).
        var featureDescriptors = HidPPFeatureDescriptor.Resolve<TFeature>()
            .OrderByDescending(x => x.FeatureId)
            .ToList();

        var (session, sessionReleaser) = await GetSessionAsync(cancellationToken).ConfigureAwait(false);
        using (sessionReleaser)
        {
            foreach (var featureDescriptor in featureDescriptors)
            {
                var featureInfo = await GetFeatureInfoAsync(session, new(deviceIndex), featureDescriptor, cancellationToken).ConfigureAwait(false);
                if (featureInfo.isSupported)
                {
                    return await GetFeatureAsyncCore(new(deviceIndex), featureDescriptor, featureInfo, cancellationToken).ConfigureAwait(false);
                }
            }

            return null;
        }
    }

    public async Task<TFeature> GetRequiredFeatureAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
    {
        return await GetFeatureAsync<TFeature>(deviceIndex, cancellationToken).ConfigureAwait(false)
            ?? throw new NotSupportedException();
    }

    async Task<FeatureInfo> GetFeatureInfoAsync(HidPPDeviceSession session, LogitechDeviceIndex deviceIndex, IHidPPFeatureDescriptor<IHidPPFeature> featureDescriptor, CancellationToken cancellationToken)
    {
        byte featureIndex;
        HidPPFeatureFlags featureFlags;
        byte featureVersion;
        int? maxVlpMessageSize = null;

        if (featureDescriptor.Protocol == HidPPProtocol.Standard)
        {
            try
            {
                var command = new HidPPCommand(deviceIndex, HidPPConstants.RootFeatureIndex, fxnGetFeature, argumentCount: 2);
                BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), featureDescriptor.FeatureId);

                var response = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
                featureIndex = response.Arguments[0];
                featureFlags = (HidPPFeatureFlags)response.Arguments[1];
                featureVersion = response.Arguments[2];
            }
            catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidSubId)
            {
                return new FeatureInfo { isSupported = false }; // Legacy device.
            }
        }
        else if (featureDescriptor.Protocol == HidPPProtocol.Vlp)
        {
            if (!isVlpSupported)
            {
                return new FeatureInfo { isSupported = false };
            }

            var command = new HidPPCommand(deviceIndex, HidPPConstants.VlpRootFeatureIndex, fxnGetFeature, argumentCount: 2);
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments, featureDescriptor.FeatureId);

            var response = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);

            // Unused argument: bytes 0-1, FeatureId.
            featureIndex = response.Arguments[2];
            featureFlags = (HidPPFeatureFlags)response.Arguments[3];
            featureVersion = response.Arguments[4];
            maxVlpMessageSize = BinaryPrimitives.ReadInt32BigEndian(response.Arguments.AsSpan(5, 4));
        }
        else
        {
            throw new NotImplementedException();
        }

        if (featureIndex == 0)
        {
            return new FeatureInfo { isSupported = false };
        }

        if (featureVersion < featureDescriptor.MinVersion
            || featureVersion > featureDescriptor.MaxVersion)
        {
            return new FeatureInfo { isSupported = false };
        }

        return new FeatureInfo
        {
            isSupported = true,
            featureIndex = new HidPPFeatureIndex(featureDescriptor.Protocol, featureIndex),
            featureFlags = featureFlags,
            featureVersion = featureVersion,
            maxVlpMessageSize = maxVlpMessageSize,
        };
    }

    // Loading a feature takes two calls, GetFeatureInfoAsync then GetFeatureAsyncCore. Hold one session lease across both,
    // otherwise the session could be needlessly torn down in between (eg.. with a ReleaseImmediately policy).
    async Task<TFeature> GetFeatureAsyncCore<TFeature>(LogitechDeviceIndex deviceIndex, IHidPPFeatureDescriptor<TFeature> featureDescriptor, FeatureInfo featureInfo, CancellationToken cancellationToken) where TFeature : class, IHidPPFeature
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var featureContext = new HidPPFeatureContext
        {
            Device = this,
            DeviceIndex = deviceIndex,
            DeviceQuirks = quirks.GetValueOrDefault(deviceIndex),
            Descriptor = featureDescriptor,
            FeatureIndex = featureInfo.featureIndex,
            FeatureFlags = featureInfo.featureFlags,
            FeatureVersion = featureInfo.featureVersion,
            MaxVlpMessageSize = featureInfo.maxVlpMessageSize,
        };

        var feature = featureDescriptor.CreateInstance(featureContext, options, loggerFactory);
        if (feature is not HidPPFeatureWorker featureWorker)
        {
            throw new NotImplementedException();
        }

        try
        {
            await featureRunner.StartWorkerAsync(featureWorker, cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        return feature;
    }

    internal async Task<WorkerLease<HidPPDeviceSession>> GetSessionAsync(CancellationToken cancellationToken)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        try
        {
            return await sessionOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
    }

    HidPPDeviceSession CreateSession() => new(deviceContext, quirks, options, loggerFactory);

    struct FeatureInfo
    {
        public bool isSupported;
        public HidPPFeatureIndex featureIndex;
        public HidPPFeatureFlags featureFlags;
        public byte featureVersion;
        public int? maxVlpMessageSize;
    }
}
