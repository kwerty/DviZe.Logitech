using Kwerty.DviZe.Common;
using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Resilience;
using Kwerty.DviZe.Workers;
using System;
using System.Threading;

namespace Kwerty.DviZe.Logitech.HidPP;

public sealed class HidPPOptions
{
    /// <summary>
    /// When to stop tracking devices after the last subscription ends.
    /// </summary>
    public OnDemandReleasePolicy EnumeratorSessionReleasePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = OnDemandReleasePolicy.Default;

    public HidHandleOptions HidHandleOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = new(HidAccessMode.ReadWrite);

    /// <summary>
    /// The device session release policy.
    /// </summary>
    /// <remarks>Short delays are not recommended, as starting a session is expensive and requires new HID handles.</remarks>
    public OnDemandReleasePolicy DeviceSessionReleasePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = new(OnDemandReleasePolicyType.ReleaseAfterDelay, TimeSpan.FromSeconds(30));

    public TimeSpan DeviceResponseTimeout
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, TimeSpan.Zero, nameof(value));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, TimeSpan.MaxTimerDelay, nameof(value));
            field = value;
        }
    } = TimeSpan.FromSeconds(3);

    public RetryPolicy DeviceBusyRetryPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = new(baseDelay: TimeSpan.FromMilliseconds(500), maxRetries: 2, backoffType: RetryPolicyBackoffType.Exponential);

    /// <summary>
    /// How often BatteryVoltage (0x1001) and BatteryVoltageV2 (0x1F20) poll the device,
    /// a workaround for devices that do not send voltage events reliably.
    /// </summary>
    /// <remarks>Use <see cref="Timeout.InfiniteTimeSpan"/> to disable.</remarks>
    public TimeSpan BatteryVoltagePollingInterval
    {
        get;
        init
        {
            if (value != Timeout.InfiniteTimeSpan)
            {
                ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, TimeSpan.Zero, nameof(value));
                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, TimeSpan.MaxTimerDelay, nameof(value));
            }

            field = value;
        }
    } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Uniquely identifies the software when communicating with devices. Must be in the range 1-15.
    /// </summary>
    public byte SoftwareId
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(value, 0x1, 0xF, nameof(value)); // Must fit in a nibble.
            field = value;
        }
    } = 6;

    public static readonly HidPPOptions Default = new();
}
