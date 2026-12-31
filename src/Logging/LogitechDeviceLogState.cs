namespace Kwerty.DviZe.Logitech.Logging;

public class LogitechDeviceLogState : LogitechLogState
{
    /// <summary>
    /// The device's name.
    /// </summary>
    /// <remarks>Null until the device is identified.</remarks>
    public required string DeviceName { get; init; }

    /// <summary>
    /// A unique ID for the device.
    /// </summary>
    /// <remarks>Each mount gets a new one.</remarks>
    public required int DeviceInstanceId { get; init; }

    /// <summary>
    /// The underlying HID++ device's instance ID.
    /// </summary>
    public required int HidPPDeviceInstanceId { get; init; }

    /// <summary>
    /// The device's index on the underlying HID++ device.
    /// </summary>
    public required int? HidPPDeviceIndex { get; init; }

    /// <summary>
    /// The underlying HID product ID.
    /// </summary>
    public required int HidProductId { get; init; }

    /// <summary>
    /// The underlying HID container ID.
    /// </summary>
    public required string HidContainerId { get; init; }
}
