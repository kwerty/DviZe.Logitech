namespace Kwerty.DviZe.Logitech;

// Receivers number device types differently. HidPPPairingUtils.MapDeviceType converts a receiver's type to the
// matching one here, and passes a type with no match through as a cast of the raw value.
public enum LogitechDeviceType
{
    Unknown = 0,

    // NameAndType's (0x0005) device types.
    // Offset by 0xFF00 to keep them clear of receivers' raw values.
    Keyboard = 0xFF00 | 0,
    RemoteControl = 0xFF00 | 1,
    Numpad = 0xFF00 | 2,
    Mouse = 0xFF00 | 3,
    Touchpad = 0xFF00 | 4,
    Trackball = 0xFF00 | 5,
    Presenter = 0xFF00 | 6,
    Receiver = 0xFF00 | 7,
    Headset = 0xFF00 | 8,
    Webcam = 0xFF00 | 9,
    RacingWheel = 0xFF00 | 10,
    Joystick = 0xFF00 | 11,
    Gamepad = 0xFF00 | 12,
    Dock = 0xFF00 | 13,
    Speaker = 0xFF00 | 14,
    Microphone = 0xFF00 | 15,
    IlluminationLight = 0xFF00 | 16,
    ProgrammableController = 0xFF00 | 17,
    RacingPedals = 0xFF00 | 18,
    Adapter = 0xFF00 | 19,

    // Our own types.
    // Offset by 0xFFFF00 to keep them clear of NameAndType's.
    Dongle = 0xFFFF00 | 0,
    ChargePad = 0xFFFF00 | 1,
    RacingShifter = 0xFFFF00 | 2,
    RacingWheelDrive = 0xFFFF00 | 3,
    RacingWheelRim = 0xFFFF00 | 4,
    RacingAdapter = 0xFFFF00 | 5,
}
