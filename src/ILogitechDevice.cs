using Kwerty.DviZe.Logitech.HidPP;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public interface ILogitechDevice
{
    /// <summary>
    /// The <see cref="ILogitechReceiver"/>, <see cref="ILogitechDongle"/>
    /// or <see cref="ILogitechAccessoryHub"/> this device is reached through.
    /// </summary>
    /// <remarks>Null for a device plugged into the PC or on bluetooth.</remarks>
    ILogitechDevice Parent { get; }

    string Name { get; }

    /// <summary>
    /// A unique ID for the device.
    /// </summary>
    /// <remarks>Each mount gets a new one.</remarks>
    int InstanceId { get; }

    LogitechDeviceType DeviceType { get; }

    /// <summary>
    /// The device's serial number.
    /// </summary>
    /// <remarks>Null where the device doesn't report one.</remarks>
    string SerialNumber { get; }

    /// <summary>
    /// The underlying HID++ device.
    /// </summary>
    /// <remarks>
    /// Provided as an escape hatch only.
    /// Accessing the HID++ device and its features directly may cause undefined behavior.
    /// </remarks>
    IHidPPDevice HidPPDevice { get; }

    /// <summary>
    /// This device's index on the underlying HID++ device.
    /// </summary>
    int? HidPPDeviceIndex { get; }

    bool IsBatteryReportingSupported { get; }

    /// <summary>
    /// Subscribes to battery events.
    /// </summary>
    /// <returns>An <see cref="IDisposable"/> which ends the subscription when disposed.</returns>
    /// <remarks>Subscribing schedules the callback immediately with the current battery state.</remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task<IDisposable> SubscribeToBatteryEventsAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the device's profile mode.
    /// </summary>
    /// <exception cref="LogitechException" />
    Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the device's profile mode.
    /// </summary>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken = default);
}
