using Kwerty.DviZe.Logitech.HidPP;
using System;
using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.Logging;

public class HidPPDeviceLogState : HidPPLogState
{
    /// <summary>
    /// A unique ID for the device.
    /// </summary>
    /// <remarks>Each mount gets a new one.</remarks>
    public required int DeviceInstanceId { get; init; }

    /// <summary>
    /// The underlying HID product ID.
    /// </summary>
    public required int HidProductId { get; init; }

    /// <summary>
    /// The underlying HID container ID.
    /// </summary>
    public required string HidContainerId { get; init; }

    public sealed class DeviceMounted : HidPPDeviceLogState
    {
        /// <summary>
        /// The underlying HID device IDs, by usage name.
        /// </summary>
        public required IReadOnlyDictionary<string, string> HidDeviceIds { get; init; }
    }

    public sealed class DataTransferred : HidPPDeviceLogState
    {
        public required HidPPUsage Usage { get; init; }

        public required bool WasSent { get; init; }

        public bool WasReceived => !WasSent;

        public required int DeviceIndex { get; init; }

        public required int FeatureIndex { get; init; }

        public required int FunctionIndex { get; init; }

        public required int? VlpPartInfo { get; init; }

        public required ReadOnlyMemory<byte> Payload { get; init; }

        public required ReadOnlyMemory<byte> RawHidReport { get; init; }
    }
}
