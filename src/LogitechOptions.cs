using Kwerty.DviZe.Resilience;
using Kwerty.DviZe.Workers;
using System;

namespace Kwerty.DviZe.Logitech;

public sealed class LogitechOptions
{
    /// <summary>
    /// When to stop tracking devices after the last subscription ends.
    /// </summary>
    public OnDemandReleasePolicy EnumeratorSessionReleasePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = OnDemandReleasePolicy.Default;

    /// <summary>
    /// Retry policy applied when a device fails to mount.
    /// </summary>
    public RetryPolicy DeviceMountingRetryPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = new(baseDelay: TimeSpan.FromSeconds(5), backoffType: RetryPolicyBackoffType.Exponential, maxDelay: TimeSpan.FromSeconds(30)); // 5s, 10s, 20s, 30s repeating.

    /// <summary>
    /// When control of a device's lighting, taken by its first lighting operation or idle-event subscription, is given
    /// back to the device, whose own lighting and power saving then return. By default it's kept until the device is
    /// dismounted (<see cref="OnDemandReleasePolicyType.NeverRelease"/>).
    /// </summary>
    /// <remarks>
    /// Use <see cref="OnDemandReleasePolicyType.ReleaseAfterDelay"/> to give control back after a period with no lighting
    /// operations or idle-event subscriptions. <see cref="OnDemandReleasePolicyType.ReleaseImmediately"/> isn't
    /// supported.
    /// </remarks>
    public OnDemandReleasePolicy LightingSessionReleasePolicy
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            ArgumentOutOfRangeException.ThrowIfEqual(value.Type, OnDemandReleasePolicyType.ReleaseImmediately, nameof(value));
            field = value;
        }
    } = new(OnDemandReleasePolicyType.NeverRelease);

    /// <summary>
    /// The clock that looping effects are synchronized to, on devices that support it.
    /// </summary>
    public LogitechClock RgbEffectClock
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = LogitechClock.Default;

    /// <summary>
    /// For devices that support power saving (<see cref="ILogitechRgbDevice.IsPowerSavingSupported"/>), how long a device
    /// must go without activity to be considered idle, and how long it must then stay idle for its lighting to sleep.
    /// </summary>
    public LogitechDeviceIdleTimeouts DeviceIdleTimeouts { get; init; } = new(idleTimeout: TimeSpan.FromSeconds(60), sleepTimeout: TimeSpan.FromSeconds(300));

    public static readonly LogitechOptions Default = new();
}
