using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

internal sealed partial class HidPPLedControlFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPLedControlFeature, IHidPPRgbEffectsFeatureCommon
{
    readonly byte fxnGetLedCount = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnGetLedInfo = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnSetSwControl = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);
    readonly byte fxnSetLedState = NibbleHelper.CombineNibbles(0x5, options.SoftwareId);
    readonly List<HidPPLedInfo> leds = [];
    readonly Runner<LightingSession> lightingSessionRunner = new(new RunnerOptions { MaxConcurrentWorkers = 1 }, loggerFactory);
    Dictionary<HidPPLed, HidPPLedInfo> ledsByType;
    Dictionary<(LogitechRgbEffectZone Zone, LogitechRgbEffectType EffectType), HidPPLedInfo> ledsByEffect;

    public IReadOnlyList<HidPPLedInfo> Leds => leds;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            byte ledCount;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetLedCount);

                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                ledCount = response.Arguments[0];
            }

            for (byte ledIndex = 0; ledIndex < ledCount; ledIndex++)
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetLedInfo, [ledIndex]);

                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                var ledType = response.Arguments[1];
                var physicalCount = response.Arguments[2];
                var modeCapabilities = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(3, 2));

                // modeCapabilities is a bitfield of the LED's supported modes (eg.. bit 2 = Blink, bit 7 = Breathing).
                var modes = new HashSet<HidPPLedMode>();
                for (var bit = 0; bit < 16; bit++)
                {
                    if (modeCapabilities.IsBitSet(bit))
                    {
                        modes.Add((HidPPLedMode)(1 << bit));
                    }
                }

                leds.Add(new HidPPLedInfo((HidPPLed)ledType, ledIndex, physicalCount, modes));
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }

        ledsByType = leds.ToDictionary(l => l.LedType);

        // LedControl (0x1300) has no effects, only LED modes.
        // However, Breathing mode can be used to emulate three effects (see LightingSession.SetEffectAsync).
        ledsByEffect = [];
        foreach (var ledInfo in leds)
        {
            // ledInfo.Modes isn't checked for Breathing, as GHUB doesn't bother.

            LogitechRgbEffectZone zone;
            switch (ledInfo.LedType)
            {
                case HidPPLed.Logo:
                    zone = LogitechRgbEffectZone.Logo;
                    break;

                case HidPPLed.Cosmetic:
                    zone = LogitechRgbEffectZone.Cosmetic;
                    break;

                default:
                    continue; // No GHUB zone maps to an indicator LED (Battery, Dpi, Profile).
            }

            ledsByEffect.Add((zone, LogitechRgbEffectType.Unlit), ledInfo);
            ledsByEffect.Add((zone, LogitechRgbEffectType.FixedColor), ledInfo);
            ledsByEffect.Add((zone, LogitechRgbEffectType.Breathing), ledInfo);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        await lightingSessionRunner.DisposeAsync().ConfigureAwait(false);
    }

    bool IHidPPRgbEffectsFeatureCommon.IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType)
    {
        return ledsByEffect.ContainsKey((zone, effectType));
    }

    public async Task<IHidPPLedLightingSession> GetLightingSessionAsync(CancellationToken cancellationToken = default)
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

    async Task SetSwControlAsync(HidPPDeviceSession session, bool swControlEnabled, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetSwControl, argumentCount: 1);
        command.Arguments[0] = Convert.ToByte(swControlEnabled); // 0 = Firmware, 1 = Software.

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }
}
