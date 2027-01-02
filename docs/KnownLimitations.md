# Known Limitations

What DviZe.Logitech can't do, and things to look out for.

## Feature support

Logitech devices have a lot of features, and which ones this library supports mostly comes down to what I needed for myself. That's mainly battery reporting and RGB lighting, with a particular focus on RGB keyboards. See [Supported devices](SupportedDevices.md) for what's covered as it stands.

Features are modular, and all of the heavy lifting is done for you, so if you'd like to implement a feature yourself, it's mostly just a matter of knowing which commands to send. The nuance is in getting the API right: coming up with a cohesive design that has clear boundaries, and abstracting away the differences between generations of devices. These things take time and consideration, and personally, I'd rather ship nothing than something half-baked.

## Windows only, for now 😉

This library is platform agnostic, but it relies on [DviZe.Hid.Win](https://github.com/kwerty/DviZe.Hid.Win) to talk to devices. Bringing it to Linux or macOS comes down to implementing two interfaces, `IHidEnumerator` and `IHidDevice`. A daunting task for some, but it might be right up your alley.

## RGB devices lose their lighting after a power cycle

Not every device does this, but if your app targets multiple devices, it's best to assume they all do, and reapply lighting when:

- **The device mounts.** A device that was unplugged or switched off mounts again when it comes back, so you're probably doing this already.
- **The device wakes from sleep.** This only concerns devices you put to sleep with `SleepAsync`. Use `SubscribeToIdleEventsAsync` to know when one is no longer idle.
- **The PC returns from sleep or hibernation.** Devices may have been power cycled in the meantime, but as far as the OS is concerned, they were connected the whole time. On Windows, `SystemEvents.PowerModeChanged` tells you when the PC returns.

## Setting a device's lighting makes your app responsible for power saving

Your app takes control of a device's lighting with its first lighting operation, or when it subscribes to idle events, and by default keeps it until the device dismounts. On wireless devices with power saving, saving power is then up to your app.

`SubscribeToIdleEventsAsync` tells you when the device goes idle. While it's idle, dim the lighting by setting darker colors, or put the device to sleep with `SleepAsync`. If your app does neither, the lighting stays on and drains the battery faster.

[`LogitechOptions.LightingSessionReleasePolicy`](../src/LogitechOptions.cs) lets you give control back sooner, after a period with no lighting operations.

## Some old mice hand over their DPI LED too

The G502 Proteus Core (and possibly one or two other mice) uses a very old lighting feature, where taking control of its logo LED means taking control of the DPI LED too. Unfortunately, keeping it in step with the current DPI would mean taking over the mouse's DPI entirely, button presses and all, which itself requires [switching the device to host mode](#a-devices-onboard-profile-can-override-your-app). At that point, it's no longer something a lighting abstraction should reasonably be expected to cover.

## A device's onboard profile can override your app

Many gaming devices store a profile, and in onboard mode, it can occasionally get in your app's way. For example, the G915 TKL's F keys keep working even if you disable them.

You can switch to host mode with `SetProfileModeAsync`, but the library leaves that to you, as the profile's DPI and button assignments stop applying too.

## Devices refuse commands that come too fast

A device needs time to process each command, and responds with [`Busy`](../src/HidPP/HidPPDeviceError.cs) if it's still working on the last one. The library retries twice (assuming the default [`HidPPOptions.DeviceBusyRetryPolicy`](../src/HidPP/HidPPOptions.cs)), then gives up and throws [`HidPPDeviceErrorException`](../src/HidPP/HidPPException.cs) if the device is still busy.

You're only likely to run up against this if you're running your own lighting animations without throttling. The library leaves that to you, as only your app knows which frames it can skip.

## Other software can interfere with your app

The HID++ protocol lets multiple programs share control of a device, each with its own ID (see [`HidPPOptions.SoftwareId`](../src/HidPP/HidPPOptions.cs)), but nothing stops them from stomping on each other's changes.

Logitech's own software, such as GHUB and Options+, expects to have the device all to itself, so avoid running it alongside your app.

The same goes for Windows 11 Dynamic Lighting, which is on by default. You can turn it off under *Settings > Personalization > Dynamic Lighting*.

## No support for Centurion audio devices

Centurion is a separate protocol from HID++, and audio devices that use it, such as the A50 and PRO X 2 Lightspeed headsets, are [not supported](SupportedDevices.md#not-supported).

## No support for old 27 MHz receivers

These early receivers can't reliably tell us when a device goes out of range, which makes them hard to work with. Logitech's own software stopped supporting them a long time ago.

## No battery reporting on some older wireless devices

A few, such as the M570 and Performance MX, report their battery through an older version of HID++, which the library doesn't read.

## Some racing wheels must first be switched to PC mode by GHUB

The G29, G920 and G923 connect in console mode, and have to be switched to PC mode before the library recognizes them. GHUB does this each time one is connected, but the library doesn't, as most of them can't be switched without a dedicated driver.
