using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

internal sealed partial class HidPPRgbEffectsV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPRgbEffectsV2Feature, IHidPPRgbEffectsFeatureCommon
{
    const byte fxnEffectSyncEvent = 0x00;
    const byte fxnUserActivityEvent = 0x10;
    readonly byte fxnGetInfo = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnSetRgbClusterEffect = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnManageSwControl = NibbleHelper.CombineNibbles(0x5, options.SoftwareId);
    readonly byte fxnSetEffectSyncCorrection = NibbleHelper.CombineNibbles(0x6, options.SoftwareId);
    readonly byte fxnManageRgbPowerModeConfig = NibbleHelper.CombineNibbles(0x7, options.SoftwareId);
    readonly byte fxnManageRgbPowerMode = NibbleHelper.CombineNibbles(0x8, options.SoftwareId);
    readonly List<HidPPRgbClusterInfo> clusters = [];
    readonly Runner<LightingSession> lightingSessionRunner = new(new RunnerOptions { MaxConcurrentWorkers = 1 }, loggerFactory);
    Dictionary<byte, LogitechRgbEffectZone> locationsByIndex;
    Dictionary<LogitechRgbEffectZone, byte> indexesByLocation;
    Dictionary<(LogitechRgbEffectZone Location, HidPPRgbEffect EffectId), HidPPRgbEffectInfoV2> effects;

    public IReadOnlyList<HidPPRgbClusterInfo> Clusters => clusters;

    public bool IsEffectSyncSupported { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            byte clusterCount;
            byte multiclusterEffectsCount;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo, argumentCount: 3);
                command.Arguments[0] = 0xFF; // rgbClusterIndex: 0xFF = All clusters.
                command.Arguments[1] = 0xFF; // rgbClusterEffectIndex: 0xFF = All effects.
                command.Arguments[2] = 0x00; // typeOfInfo: 0x00 = GeneralInfo.

                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                clusterCount = response.Arguments[2];
                // Unused argument: bytes 3-4, nvCapabilities.
                IsEffectSyncSupported = !response.Arguments[6].IsBitSet(4); // extCapabilities (LSB): bit 4 = No effect sync correction or events.
                multiclusterEffectsCount = response.Arguments[7];
            }

            for (byte clusterIndex = 0; clusterIndex < clusterCount; clusterIndex++)
            {
                ushort location;
                byte effectsCount;
                bool isEepromSupported;
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo, argumentCount: 3);
                    command.Arguments[0] = clusterIndex;
                    command.Arguments[1] = 0xFF; // rgbClusterEffectIndex: 0xFF = All effects.
                    command.Arguments[2] = 0x00; // typeOfInfo: 0x00 = GeneralInfo.

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                    location = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(2, 2));
                    effectsCount = response.Arguments[4];
                    // Unused argument: byte 5, displayPersistencyCapabilities.
                    isEepromSupported = response.Arguments[6].IsBitSet(0); // effectPersistencyCapabilities: bit 0 = EEPROM.
                }

                var cluster = new HidPPRgbClusterInfo((LogitechRgbEffectZone)location, clusterIndex, isEepromSupported);
                clusters.Add(cluster);

                for (byte effectIndex = 0; effectIndex < effectsCount; effectIndex++)
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo, argumentCount: 4);
                    command.Arguments[0] = clusterIndex;
                    command.Arguments[1] = effectIndex;
                    command.Arguments[2] = 0x00; // typeOfInfo: 0x00 = GeneralInfo.
                    // Unused argument: byte 3, param1.

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                    var effectId = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(2, 2));
                    var effectCapabilities = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(4, 2));
                    var basePeriodMs = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(6, 2));

                    var effectInfo = new HidPPRgbEffectInfoV2(cluster, (HidPPRgbEffect)effectId, effectIndex, basePeriodMs, effectCapabilities);
                    cluster.effects.Add(effectInfo);
                }
            }

            // Cluster index 0xFF is the All pseudo-cluster, whose effects play on every cluster.
            // There is no fxn to query its persistence, so EEPROM support is presumed absent.
            if (multiclusterEffectsCount > 0)
            {
                var allCluster = new HidPPRgbClusterInfo(LogitechRgbEffectZone.All, clusterIndex: 0xFF, isEepromSupported: false);
                clusters.Add(allCluster);

                for (byte effectIndex = 0; effectIndex < multiclusterEffectsCount; effectIndex++)
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo, argumentCount: 4);
                    command.Arguments[0] = 0xFF; // rgbClusterIndex: 0xFF = Multi-cluster effects.
                    command.Arguments[1] = effectIndex;
                    command.Arguments[2] = 0x00; // typeOfInfo: 0x00 = GeneralInfo.
                    // Unused argument: byte 3, param1.

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                    var effectId = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(2, 2));
                    var effectCapabilities = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(4, 2));
                    var basePeriodMs = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(6, 2));

                    var effectInfo = new HidPPRgbEffectInfoV2(allCluster, (HidPPRgbEffect)effectId, effectIndex, basePeriodMs, effectCapabilities);
                    allCluster.effects.Add(effectInfo);
                }
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }

        locationsByIndex = clusters.ToDictionary(c => c.clusterIndex, c => c.Location);
        indexesByLocation = clusters.ToDictionary(c => c.Location, c => c.clusterIndex);
        effects = clusters.SelectMany(c => c.Effects).ToDictionary(e => (e.cluster.Location, e.EffectId));
    }

    protected override async Task OnStoppingAsync()
    {
        await lightingSessionRunner.DisposeAsync().ConfigureAwait(false);
    }

    bool IHidPPRgbEffectsFeatureCommon.IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType)
    {
        return effects.ContainsKey((zone, MapEffectType(effectType)));
    }

    public async Task<IHidPPLightingSessionV2> GetLightingSessionAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var lightingSession = new LightingSession(this);

        try
        {
            await lightingSessionRunner.StartWorkerAsync(lightingSession, cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        return lightingSession;
    }

    async Task<IHidPPLightingSessionCommon> IHidPPRgbEffectsFeatureCommon.GetLightingSessionAsync(CancellationToken cancellationToken)
    {
        return (IHidPPLightingSessionCommon)await GetLightingSessionAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<LogitechDeviceIdleTimeouts> GetIdleTimeoutsAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnManageRgbPowerModeConfig, argumentCount: 6);
            command.Arguments[0] = 0x00; // getOrSet: 0x00 = Get.
            // Unused arguments: bytes 1-5, for Set only.

            var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            var idleSeconds = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(3, 2)); // rgbNoActTimeoutToPSave: 0xFFFF = Infinite.
            var sleepSeconds = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(5, 2)); // rgbNoActTimeoutToOff: 0xFFFF = Infinite.

            return new LogitechDeviceIdleTimeouts(
                idleTimeout: idleSeconds != 0xFFFF ? TimeSpan.FromSeconds(idleSeconds) : null,
                sleepTimeout: sleepSeconds != 0xFFFF ? TimeSpan.FromSeconds(sleepSeconds) : null);
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }

    public async Task SetIdleTimeoutsAsync(LogitechDeviceIdleTimeouts idleTimeouts, CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var idleSeconds = idleTimeouts.IdleTimeout.HasValue ? (int)Math.RoundAway(idleTimeouts.IdleTimeout.Value.TotalSeconds) : 0xFFFF;
        var sleepSeconds = idleTimeouts.SleepTimeout.HasValue ? (int)Math.RoundAway(idleTimeouts.SleepTimeout.Value.TotalSeconds) : 0xFFFF;

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnManageRgbPowerModeConfig, argumentCount: 7);
            command.Arguments[0] = 0x01; // getOrSet: 0x01 = Set.
            // Unused argument: bytes 1-2, rgbPowerModeFlags. The spec defines none.
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(3, 2), (ushort)idleSeconds); // rgbNoActTimeoutToPSave: 0xFFFF = Infinite.
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(5, 2), (ushort)sleepSeconds); // rgbNoActTimeoutToOff: 0xFFFF = Infinite.

            _ = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }

    async Task ManageSwControlAsync(HidPPDeviceSession session, int swControlFlags, int eventsNotificationFlags, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnManageSwControl, argumentCount: 3);
        command.Arguments[0] = 0x01; // getOrSet: 0x01 = Set.
        command.Arguments[1] = (byte)swControlFlags; // swControlFlags: Bit 0 = All clusters, bit 1 = Power modes.
        command.Arguments[2] = (byte)eventsNotificationFlags; // eventsNotificationFlags: Bit 0 = Effect sync, bit 1 = User activity, bit 2 = No user activity timeout.

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    static HidPPRgbEffect MapEffectType(LogitechRgbEffectType effectType)
    {
        switch (effectType)
        {
            case LogitechRgbEffectType.SignatureImmerse:
            case LogitechRgbEffectType.SignaturePulsarPoint:
            case LogitechRgbEffectType.SignatureG3:
            case LogitechRgbEffectType.SignatureKitt:
            case LogitechRgbEffectType.SignatureNeon:
            case LogitechRgbEffectType.SignatureOuterSpace:
                return HidPPRgbEffect.SignatureAlgorithmicActive;

            default:
                return (HidPPRgbEffect)effectType;
        }
    }

    static LogitechRgbEffectZone SwapPrimaryAndLogo(LogitechRgbEffectZone zone) => zone switch
    {
        LogitechRgbEffectZone.Primary => LogitechRgbEffectZone.Logo,
        LogitechRgbEffectZone.Logo => LogitechRgbEffectZone.Primary,
        _ => zone,
    };
}
