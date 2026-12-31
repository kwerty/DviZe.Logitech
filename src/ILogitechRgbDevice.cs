using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public interface ILogitechRgbDevice : ILogitechDevice
{
    bool IsLightingMonochrome { get; }

    /// <summary>
    /// Whether sleep is supported and idle events are reported.
    /// </summary>
    /// <remarks>Mostly supported by wireless devices.</remarks>
    bool IsPowerSavingSupported { get; }

    /// <summary>
    /// Whether the effect is supported on the zone.
    /// </summary>
    bool IsEffectSupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType);

    /// <summary>
    /// Whether the zone honors the effect's intensity.
    /// </summary>
    bool IsEffectIntensitySupported(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType);

    /// <summary>
    /// Sets the effect on the zone.
    /// </summary>
    /// <remarks>
    /// Where supported, effects are automatically synchronized across zones and devices.
    /// Effects on the <see cref="LogitechRgbEffectZone.All"/> zone are typically not synchronized.
    /// <para>Takes control of the device's lighting (see <see cref="LogitechOptions.LightingSessionReleasePolicy"/>).</para>
    /// </remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect, CancellationToken cancellationToken = default);

    /// <summary>
    /// Puts the device to sleep.
    /// </summary>
    /// <remarks>
    /// The next lighting operation wakes the device.
    /// If a key press or click wakes it sooner, the device may show its own lighting.
    /// Subscribe to idle events (see <see cref="SubscribeToIdleEventsAsync"/>) to be notified when that happens.
    /// <para>Takes control of the device's lighting (see <see cref="LogitechOptions.LightingSessionReleasePolicy"/>).</para>
    /// </remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task SleepAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to idle events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Subscribing while the device is idle schedules the callback immediately.
    /// <para>Takes control of the device's lighting (see <see cref="LogitechOptions.LightingSessionReleasePolicy"/>).</para>
    /// </remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task<IDisposable> SubscribeToIdleEventsAsync(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken = default);
}
