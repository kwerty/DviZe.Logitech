using System;

namespace Kwerty.DviZe.Logitech;

[Flags]
public enum LogitechDeviceQuirks
{
    None = 0,

    /// <summary>
    /// The device, when plugged in or connected over bluetooth, is reached at device index 0 rather than 0xFF.
    /// </summary>
    DeviceItselfAtIndexZero = 1 << 0,

    /// <summary>
    /// The device, in its effect sync events and corrections, has the Primary and Logo zones the wrong way around.
    /// </summary>
    EffectSyncPrimaryAndLogoSwapped = 1 << 1,

    /// <summary>
    /// The device may start responding one command behind. A discarded ping after each send keeps things moving.
    /// </summary>
    /// <remarks>Where the device is a receiver, its paired devices are covered too.</remarks>
    RespondsOnNextTurn = 1 << 2,

    /// <summary>
    /// The receiver's pairing notifications can't be trusted on their own.
    /// </summary>
    BogusPairingNotifications = 1 << 3,
}
