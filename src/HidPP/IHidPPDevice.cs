using Kwerty.DviZe.Hid;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

public interface IHidPPDevice
{
    /// <summary>
    /// A unique ID for the device.
    /// </summary>
    /// <remarks>Each mount gets a new one.</remarks>
    int InstanceId { get; }

    /// <summary>
    /// The underlying HID product ID.
    /// </summary>
    int HidProductId { get; }

    /// <summary>
    /// The underlying HID container ID.
    /// </summary>
    /// <remarks>See <see cref="IHidDevice.PlatformContainerId"/>.</remarks>
    string HidContainerId { get; }

    /// <summary>
    /// The underlying HID devices, by usage.
    /// </summary>
    IReadOnlyDictionary<HidPPUsage, IHidDevice> HidDevices { get; }

    /// <summary>
    /// A task that completes when the device is dismounted.
    /// </summary>
    Task Dismounted { get; }

    /// <summary>
    /// Sets the device's quirks that require special handling.
    /// </summary>
    void SetQuirkHandling(LogitechDeviceQuirks quirks)
        => SetQuirkHandling(deviceIndex: null, quirks);

    /// <summary>
    /// Sets the device's quirks that require special handling.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    void SetQuirkHandling(int? deviceIndex, LogitechDeviceQuirks quirks);

    /// <summary>
    /// Pings the device.
    /// </summary>
    Task PingAsync(CancellationToken cancellationToken = default)
        => PingAsync(deviceIndex: null, cancellationToken);

    /// <summary>
    /// Pings the device.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    Task PingAsync(int? deviceIndex, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the device's HID++ version.
    /// </summary>
    Task<Version> GetProtocolVersionAsync(CancellationToken cancellationToken = default)
        => GetProtocolVersionAsync(deviceIndex: null, cancellationToken);

    /// <summary>
    /// Gets the device's HID++ version.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    Task<Version> GetProtocolVersionAsync(int? deviceIndex, CancellationToken cancellationToken = default);

    /// <summary>
    /// Whether the device is a HID++ 1.0 receiver.
    /// </summary>
    Task<bool> IsReceiverAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the number of devices paired with a HID++ 1.0 receiver.
    /// </summary>
    /// <remarks>Throws <see cref="NotSupportedException"/> if the device isn't a HID++ 1.0 receiver.</remarks>
    Task<int> GetPairedDeviceCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes to a HID++ 1.0 receiver's pairing events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>
    /// Throws <see cref="NotSupportedException"/> if the device isn't a HID++ 1.0 receiver.
    /// Subscribing schedules the callback for each currently paired device.
    /// Take extra care to ensure your callback does not throw, as an unhandled exception ends the background task.
    /// Prefer a single subscription, as each one makes the receiver announce its devices again.
    /// </remarks>
    Task<IDisposable> SubscribeToPairingEventsAsync(Action<HidPPPairingEvent> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Whether the device supports <typeparamref name="TFeature"/>.
    /// </summary>
    Task<bool> IsFeatureSupportedAsync<TFeature>(CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
        => IsFeatureSupportedAsync<TFeature>(deviceIndex: null, cancellationToken);

    /// <summary>
    /// Whether the device supports <typeparamref name="TFeature"/>.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    Task<bool> IsFeatureSupportedAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature;

    /// <summary>
    /// Creates a new instance of <typeparamref name="TFeature"/>.
    /// </summary>
    /// <returns>The feature, or null if the device doesn't support it. Dispose it once it's no longer needed.</returns>
    /// <remarks>Holding more than one instance of a feature for the same device is undefined behavior.</remarks>
    Task<TFeature> GetFeatureAsync<TFeature>(CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
        => GetFeatureAsync<TFeature>(deviceIndex: null, cancellationToken);

    /// <summary>
    /// Creates a new instance of <typeparamref name="TFeature"/>.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    /// <returns>The feature, or null if the device doesn't support it. Dispose it once it's no longer needed.</returns>
    /// <remarks>Holding more than one instance of a feature for the same device is undefined behavior.</remarks>
    Task<TFeature> GetFeatureAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature;

    /// <summary>
    /// Creates a new instance of <typeparamref name="TFeature"/>.
    /// </summary>
    /// <returns>The feature. Dispose it once it's no longer needed.</returns>
    /// <remarks>
    /// Throws <see cref="NotSupportedException"/> if the device doesn't support the feature.
    /// Holding more than one instance of a feature for the same device is undefined behavior.
    /// </remarks>
    Task<TFeature> GetRequiredFeatureAsync<TFeature>(CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature
        => GetRequiredFeatureAsync<TFeature>(deviceIndex: null, cancellationToken);

    /// <summary>
    /// Creates a new instance of <typeparamref name="TFeature"/>.
    /// </summary>
    /// <param name="deviceIndex">Valid values are 1 to 254, or null for the device itself.</param>
    /// <returns>The feature. Dispose it once it's no longer needed.</returns>
    /// <remarks>
    /// Throws <see cref="NotSupportedException"/> if the device doesn't support the feature.
    /// Holding more than one instance of a feature for the same device is undefined behavior.
    /// </remarks>
    Task<TFeature> GetRequiredFeatureAsync<TFeature>(int? deviceIndex, CancellationToken cancellationToken = default) where TFeature : class, IHidPPFeature;
}
