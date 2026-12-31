namespace Kwerty.DviZe.Logitech.HidPP;

public enum HidPPPairingEventType
{
    DevicePaired,
    DeviceUnpaired,

    /// <summary>
    /// A paired device connected to the receiver.
    /// </summary>
    DeviceConnected,

    /// <summary>
    /// A paired device disconnected from the receiver.
    /// </summary>
    DeviceDisconnected,
}
