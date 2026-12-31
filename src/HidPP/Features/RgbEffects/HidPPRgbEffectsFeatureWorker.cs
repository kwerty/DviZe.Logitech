using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

internal sealed partial class HidPPRgbEffectsFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPRgbEffectsFeature, IHidPPRgbEffectsFeatureCommon
{
    const byte fxnSyncEffectEvent = 0x00;
    readonly byte fxnGetInfo = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnGetZoneInfo = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnGetZoneEffectInfo = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly byte fxnSetZoneEffect = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);
    readonly byte fxnSetSwControl = NibbleHelper.CombineNibbles(0x8, options.SoftwareId);
    readonly byte fxnSynchronizeEffect = NibbleHelper.CombineNibbles(0xD, options.SoftwareId);
    readonly List<HidPPRgbZoneInfo> zones = [];
    readonly Runner<LightingSession> lightingSessionRunner = new(new RunnerOptions { MaxConcurrentWorkers = 1 }, loggerFactory);
    Dictionary<byte, LogitechRgbEffectZone> locationsByIndex;
    Dictionary<LogitechRgbEffectZone, byte> indexesByLocation;
    Dictionary<(LogitechRgbEffectZone Location, HidPPRgbEffect EffectId), HidPPRgbEffectInfo> effects;

    public IReadOnlyList<HidPPRgbZoneInfo> Zones => zones;

    public bool IsEffectSyncSupported { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            byte zoneCount;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo);

                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                zoneCount = response.Arguments[0];
                // Unused argument: bytes 1-2, nvCapabilities.

                IsEffectSyncSupported = featureContext.FeatureVersion switch
                {
                    0 => false, // Effect sync came in v1.
                    < 6 => true, // v1 to v5 define no bit for it, so support is assumed.
                    _ => !response.Arguments[4].IsBitSet(4), // extCapabilities (LSB): bit 4 = No effect sync correction or events.
                };
            }

            for (byte zoneIndex = 0; zoneIndex < zoneCount; zoneIndex++)
            {
                ushort location;
                byte effectsCount;
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetZoneInfo, [zoneIndex]);

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                    location = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(1, 2));
                    effectsCount = response.Arguments[3];
                }

                var zone = new HidPPRgbZoneInfo((LogitechRgbEffectZone)location, zoneIndex);
                zones.Add(zone);

                for (byte effectIndex = 0; effectIndex < effectsCount; effectIndex++)
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetZoneEffectInfo, argumentCount: 4);
                    command.Arguments[0] = zoneIndex;
                    command.Arguments[1] = effectIndex;
                    // Unused arguments: bytes 2-3, reserved.

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                    var effectId = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(2, 2));
                    var effectCapabilities = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(4, 2));
                    var basePeriodMs = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(6, 2));

                    var effectInfo = new HidPPRgbEffectInfo(zone, (HidPPRgbEffect)effectId, effectIndex, basePeriodMs, effectCapabilities);
                    zone.effects.Add(effectInfo);
                }
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }

        locationsByIndex = zones.ToDictionary(z => z.zoneIndex, z => z.Location);
        indexesByLocation = zones.ToDictionary(z => z.Location, z => z.zoneIndex);
        effects = zones.SelectMany(z => z.Effects).ToDictionary(e => (e.zone.Location, e.EffectId));
    }

    protected override async Task OnStoppingAsync()
    {
        await lightingSessionRunner.DisposeAsync().ConfigureAwait(false);
    }

    bool IHidPPRgbEffectsFeatureCommon.IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType)
    {
        return effects.ContainsKey((zone, (HidPPRgbEffect)effectType));
    }

    public async Task<IHidPPLightingSession> GetLightingSessionAsync(CancellationToken cancellationToken = default)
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

    async Task SetSwControlAsync(HidPPDeviceSession session, bool swControlEnabled, bool syncEventsEnabled, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetSwControl, argumentCount: 2);
        command.Arguments[0] = Convert.ToByte(swControlEnabled); // swControl: 0x00 = Disabled, 0x01 = Enabled.
        command.Arguments[1] = Convert.ToByte(syncEventsEnabled); // syncEvents: 0x00 = Disabled, 0x01 = Enabled.

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }
}
