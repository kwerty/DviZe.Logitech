using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

public interface IHidPPLightingSessionV2 : IAsyncDisposable
{
    /// <summary>
    /// Sets the given effect on the given zone.
    /// </summary>
    /// <param name="parameters">Up to 10 effect parameters.</param>
    /// <param name="powerMode">The power mode which the effect targets, Full Power or Power Save. If the
    /// device is already in that mode, the effect is lit at once, otherwise the device may defer it until the
    /// next mode switch or disregard it.</param>
    /// <param name="persistence">EEPROM isn't supported by all devices. A device without it may respond to the request
    /// with an error, honor it only in part, or acknowledge it but persist nothing. Frequent EEPROM writes may cause
    /// wear.</param>
    /// <remarks>Throws <see cref="NotSupportedException"/> if the effect is not reported on the zone by the device.</remarks>
    Task SetEffectAsync(LogitechRgbEffectZone zone, HidPPRgbEffect effect, ReadOnlyMemory<byte> parameters,
        HidPPRgbPowerMode powerMode = HidPPRgbPowerMode.FullPower,
        HidPPRgbEffectPersistence persistence = HidPPRgbEffectPersistence.Ram,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Prevents the firmware from switching between power modes until the session ends.
    /// </summary>
    /// <remarks>No-op if power mode control is already claimed.</remarks>
    Task ClaimPowerModeControlAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the device's power mode.
    /// </summary>
    /// <remarks>Power mode control is claimed automatically for this session.</remarks>
    Task SetPowerModeAsync(HidPPRgbPowerMode powerMode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to idle events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Subscribing while the device is idle schedules the callback immediately.
    /// Power mode control is claimed automatically for this session.
    /// </remarks>
    Task<IDisposable> SubscribeToIdleEventsAsync(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to effect sync events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Answer with <see cref="CorrectEffectDriftAsync"/> to keep effects in step across zones and devices.
    /// Power mode control is claimed automatically for this session.
    /// </remarks>
    Task<IDisposable> SubscribeToEffectSyncEventsAsync(Action<HidPPRgbEffectSyncEvent> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Corrects the timing of the given zone's effect by speeding it up or slowing it down.
    /// </summary>
    /// <param name="correctionMs">The correction in milliseconds. A positive value speeds the effect up, a negative one
    /// slows it down.</param>
    /// <remarks>
    /// On some devices, effects may fall out of sync unless every zone is playing an effect with the same timing.
    /// Throws <see cref="NotSupportedException"/> if the zone is not reported by the device.
    /// </remarks>
    Task CorrectEffectDriftAsync(LogitechRgbEffectZone zone, int correctionMs, CancellationToken cancellationToken = default);
}
