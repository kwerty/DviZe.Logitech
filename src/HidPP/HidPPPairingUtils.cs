namespace Kwerty.DviZe.Logitech.HidPP;

internal static class HidPPPairingUtils
{
    // Converts the device type a receiver reports to the matching LogitechDeviceType,
    // or passes one with no match through as a cast of the raw value.
    public static LogitechDeviceType MapDeviceType(int deviceType)
    {
        return deviceType switch
        {
            0x00 => LogitechDeviceType.Unknown,
            0x01 => LogitechDeviceType.Keyboard,
            0x02 => LogitechDeviceType.Mouse,
            0x03 => LogitechDeviceType.Numpad,
            0x04 => LogitechDeviceType.Presenter,
            0x08 => LogitechDeviceType.Trackball,
            0x09 => LogitechDeviceType.Touchpad,
            _ => (LogitechDeviceType)deviceType,
        };
    }
}
