namespace Kwerty.DviZe.Logitech;

// OnboardProfiles (0x8100) modes.
public enum LogitechProfileMode
{
    /// <summary>
    /// The device doesn't support profile modes.
    /// </summary>
    Fixed = -1, // Not a wire value.

    /// <summary>
    /// The device manages its own profiles.
    /// </summary>
    Onboard = 1,

    /// <summary>
    /// Software is responsible for most of the device's settings, eg.. a mouse's DPI and button assignments.
    /// </summary>
    Host = 2,
}
