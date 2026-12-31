namespace Kwerty.DviZe.Logitech.Logging;

public class HidPPFeatureLogState : HidPPLogState
{
    public required int FeatureId { get; init; }

    public required string FeatureName { get; init; }

    /// <summary>
    /// A unique ID for the device.
    /// </summary>
    /// <remarks>Each mount gets a new one.</remarks>
    public required int DeviceInstanceId { get; init; }

    public required int? DeviceIndex { get; init; }

    /// <summary>
    /// The underlying HID product ID.
    /// </summary>
    public required int HidProductId { get; init; }

    /// <summary>
    /// The underlying HID container ID.
    /// </summary>
    public required string HidContainerId { get; init; }
}
