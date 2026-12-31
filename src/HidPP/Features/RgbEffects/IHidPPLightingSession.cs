using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

public interface IHidPPLightingSession : IAsyncDisposable
{
    /// <summary>
    /// Sets the given effect on the given zone.
    /// </summary>
    /// <param name="parameters">Up to 10 effect parameters.</param>
    /// <param name="persistence">EEPROM isn't supported by all devices. A device without it may respond to the request
    /// with an error, honor it only in part, or acknowledge it but persist nothing. Frequent EEPROM writes may cause
    /// wear.</param>
    /// <remarks>Throws <see cref="NotSupportedException"/> if the effect is not reported on the zone by the device.</remarks>
    Task SetEffectAsync(LogitechRgbEffectZone zone, HidPPRgbEffect effect, ReadOnlyMemory<byte> parameters,
        HidPPRgbEffectPersistence persistence = HidPPRgbEffectPersistence.Ram, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to effect sync events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>Answer with <see cref="CorrectEffectDriftAsync"/> to keep effects in step across zones and devices.</remarks>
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
