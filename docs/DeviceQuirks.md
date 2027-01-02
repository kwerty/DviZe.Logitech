# Device Quirks

[`LogitechDeviceQuirks`](../src/LogitechDeviceQuirks.cs) are firmware faults that DviZe.Logitech handles for you.

Quirks are specified per device in [`LogitechDeviceDescriptor`](../src/LogitechDeviceDescriptor.cs), and are applied automatically for every [`ILogitechDevice`](../src/ILogitechDevice.cs).

When working at the low level with [`IHidPPDevice`](../src/HidPP/IHidPPDevice.cs), quirks should be set when the device mounts via `SetQuirkHandling`.

Some quirks are unconfirmed. If you own one of these devices and feel like testing it, that would be much appreciated 🙏

## BogusPairingNotifications

These receivers may send erroneous pairing notifications.

The library double-checks with the receiver before mounting a device.

| Device | USB PID | Remarks
| :-- | :-- | :--
| Nano Receiver | `0xC52F`, `0xC534` | Unconfirmed.

## DeviceItselfAtIndexZero

When plugged in or connected over bluetooth, these devices are reached at device index `0x00` rather than `0xFF`.

The library translates between the two indexes when sending and receiving commands.

| Device | USB PID | Remarks
| :-- | :-- | :--
| G500 | `0xC068` | Unconfirmed.<br>Reported in [Solaar #3139](https://github.com/pwr-Solaar/Solaar/issues/3139).

## EffectSyncPrimaryAndLogoSwapped

Effect sync events and corrections on these keyboards have the Primary and Logo zones the wrong way around, which prevents them from ever synchronizing.

The library swaps them back, both in the events it receives and the corrections it sends.

| Device | USB PID | Wireless PID | Bluetooth PID | Remarks
| :-- | :-: | :-: | :-: | :--
| G915 | `0xC33E` | `0x407C` | `0xB354` | Unconfirmed.<br>The G915 and G913 share PIDs, so both models are presumed to have the same quirk.
| G915 TKL | `0xC343` | `0x408E` | `0xB35F` | Trivial to reproduce.<br>The G915 TKL and G913 TKL share PIDs, so both models are presumed to have the same quirk.

## RespondsOnNextTurn

These devices may start responding one command behind, manifesting in repeated timeouts despite a generous [`HidPPOptions.DeviceResponseTimeout`](../src/HidPP/HidPPOptions.cs).

The library sends a ping after every command, so the device gets stuck on that instead. This works great and eliminates the timeouts, but in rare cases, a response can get lost. When that happens, the library retries the command. There's no way to know whether the device acted on the original, so it could end up acting on both. The pings also slow commands down a little, but you're only likely to notice if you're running your own lighting animations.

| Device | USB PID | Remarks
| :-- | :-- | :--
| G203 Lightsync | `0xC092`, `0xC09D` | Trivial to reproduce by moving the mouse vigorously while sending it commands.<br>The G203 Lightsync and G102 Lightsync share PIDs, so both models are presumed to have the same quirk.
| PRO X2 Rapid | `0xC364` | Suspected only, so not applied by default.
| Unifying Receiver | `0xC52B` | Unable to reproduce on the Nordic variant (firmware 12.01 and 12.11), may only affect the Texas Instruments variant.
