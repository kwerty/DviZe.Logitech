using Kwerty.DviZe.Logitech.Devices;
using Kwerty.DviZe.Logitech.Devices.Audio;
using Kwerty.DviZe.Logitech.Devices.Keyboards;
using Kwerty.DviZe.Logitech.Devices.Mice;
using Kwerty.DviZe.Logitech.Devices.Other;
using Kwerty.DviZe.Logitech.Devices.Racing;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech;

internal abstract class LogitechDeviceDescriptor
{
    public required string DeviceName
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    }

    public LogitechDeviceType DeviceType { get; init; }

    public IReadOnlyList<int> HidProductIds
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    public IReadOnlyList<int> WirelessProductIds
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    public IReadOnlyList<int> BluetoothProductIds
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    /// <summary>
    /// The PIDs the device reports when plugged into an accessory hub (eg.. a wheel).
    /// </summary>
    public IReadOnlyList<int> AccessoryProductIds
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    /// <summary>
    /// The firmware names this accessory is recognized by when it has no accessory PID.
    /// </summary>
    public IReadOnlyList<string> AccessoryFirmwareNames
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    /// <summary>
    /// The extended models the device reports through UnitAndModel (0x0003) where it shares its PIDs with another
    /// device. Empty for the device the PIDs belong to, which takes any extended model not listed.
    /// </summary>
    public IReadOnlyList<int> ExtendedModelIds
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    /// <summary>
    /// The devices a dongle mounts at its own address while they're connected, known before they connect. They hold
    /// no PIDs, as the dongle's are theirs, so they're found through their dongle alone.
    /// </summary>
    public IReadOnlyList<LogitechDeviceDescriptor> Children
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = [];

    /// <summary>
    /// Defines how battery voltages are converted to percentages.
    /// </summary>
    public LogitechBatteryCurve BatteryCurve { get; init; }

    /// <summary>
    /// Defines how brightness percentages are converted to the device's own levels.
    /// </summary>
    public LogitechBrightnessCurve BrightnessCurve
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(value));
            field = value;
        }
    } = LogitechBrightnessCurve.Continuous;

    public bool IsLightingMonochrome { get; init; }

    /// <summary>
    /// The effects supported by each zone.
    /// </summary>
    public LogitechRgbEffectTable RgbEffectTable { get; init; }

    /// <summary>
    /// Whether the device's lighting can be put to sleep and the device reports going idle. Requires RgbEffectsV2 (0x8071).
    /// </summary>
    public bool IsRgbPowerSavingSupported { get; init; }

    /// <summary>
    /// Whether the keys can be lit individually.
    /// </summary>
    public bool IsPerKeyLightingSupported { get; init; }

    public Func<LogitechKeyboardRegion?, int?, LogitechKeyboardLayout> KeyboardLayoutFactory { get; init; }

    /// <summary>
    /// Faults that require special handling.
    /// </summary>
    public LogitechDeviceQuirks Quirks { get; init; }

    public abstract Worker CreateInstance(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory);

    public static readonly LogitechDeviceDescriptor Default = new Descriptor<LogitechStandardDevice>
    {
        DeviceName = "Standard device",
        DeviceType = LogitechDeviceType.Unknown,
        Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
    };

    static readonly List<LogitechDeviceDescriptor> descriptors = [];

    static LogitechDeviceDescriptor()
    {
        descriptors.Add(new Descriptor<LogitechStandardReceiver>
        {
            DeviceName = "Unifying Receiver",
            DeviceType = LogitechDeviceType.Receiver,
            HidProductIds = [0xC53B, 0xC53E, 0xC540],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        // This PID gets its own descriptor because RespondsOnNextTurn applies to it alone.
        descriptors.Add(new Descriptor<LogitechStandardReceiver>
        {
            DeviceName = "Unifying Receiver",
            DeviceType = LogitechDeviceType.Receiver,
            HidProductIds = [0xC52B],
            Quirks = LogitechDeviceQuirks.RespondsOnNextTurn, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardReceiver>
        {
            DeviceName = "Nano Receiver",
            DeviceType = LogitechDeviceType.Receiver,
            HidProductIds = [0xC52F, 0xC534],
            Quirks = LogitechDeviceQuirks.BogusPairingNotifications, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardReceiver>
        {
            DeviceName = "Lightspeed Receiver",
            DeviceType = LogitechDeviceType.Receiver,
            HidProductIds = [0xC539, 0xC53A, 0xC53D, 0xC53F, 0xC541, 0xC543, 0xC545, 0xC547, 0xC54D, 0xC54F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardReceiver>
        {
            DeviceName = "Bolt Receiver",
            DeviceType = LogitechDeviceType.Receiver,
            HidProductIds = [0xC548],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechAltoKeysK75mKeyboard>
        {
            DeviceName = "Alto Keys K75M",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB396],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechAltoKeysK98mKeyboard>
        {
            DeviceName = "Alto Keys K98M",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB38E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechAltoKeysK98mPlusKeyboard>
        {
            DeviceName = "Alto Keys K98M Plus",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC36D, 0xC378],
            BluetoothProductIds = [0xB3A1, 0xB3AC],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechAltoKeysK98sPlusKeyboard>
        {
            DeviceName = "Alto Keys K98S Plus",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC367],
            BluetoothProductIds = [0xB3A0],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechCasaKeysKeyboard>
        {
            DeviceName = "Casa Keys",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB371],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechCasaTouchTouchpad>
        {
            DeviceName = "Casa Touch",
            DeviceType = LogitechDeviceType.Touchpad,
            BluetoothProductIds = [0xBB00],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechCraftKeyboard>
        {
            DeviceName = "Craft",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4066],
            BluetoothProductIds = [0xB350],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoK860Keyboard>
        {
            DeviceName = "Ergo K860",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4088],
            BluetoothProductIds = [0xB359],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoK860Keyboard>
        {
            DeviceName = "Ergo K860 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB364],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoM575Trackball>
        {
            DeviceName = "Ergo M575",
            DeviceType = LogitechDeviceType.Trackball,
            WirelessProductIds = [0x4096],
            BluetoothProductIds = [0xB027],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoM575Trackball> // Derivative of Ergo M575.
        {
            DeviceName = "Ergo M575S",
            DeviceType = LogitechDeviceType.Trackball,
            WirelessProductIds = [0x4096],
            BluetoothProductIds = [0xB027],
            ExtendedModelIds = [3],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoM575Trackball>
        {
            DeviceName = "Ergo M575S",
            DeviceType = LogitechDeviceType.Trackball,
            BluetoothProductIds = [0xB041],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechErgoM575Trackball>
        {
            DeviceName = "Ergo M575 for Business",
            DeviceType = LogitechDeviceType.Trackball,
            BluetoothProductIds = [0xB02F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechFlipFolioKeyboard>
        {
            DeviceName = "Flip Folio",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB398, 0xB399],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG102Mouse>
        {
            DeviceName = "G102",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC084],
            RgbEffectTable = LogitechG102Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG102Mouse> // Derivative of G102.
        {
            DeviceName = "G203",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC084],
            ExtendedModelIds = [2, 3],
            RgbEffectTable = LogitechG102Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG102Mouse> // Derivative of G102.
        {
            DeviceName = "G103",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC084],
            ExtendedModelIds = [4],
            RgbEffectTable = LogitechG102Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG203LightsyncMouse>
        {
            DeviceName = "G203 Lightsync",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC092, 0xC09D],
            RgbEffectTable = LogitechG203LightsyncMouse.RgbEffectTable,
            Quirks = LogitechDeviceQuirks.RespondsOnNextTurn, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG203LightsyncMouse> // Derivative of G203 Lightsync.
        {
            DeviceName = "G102 Lightsync",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC092],
            ExtendedModelIds = [1, 3, 5, 6, 7, 9],
            RgbEffectTable = LogitechG203LightsyncMouse.RgbEffectTable,
            Quirks = LogitechDeviceQuirks.RespondsOnNextTurn, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG203LightsyncMouse> // Derivative of G203 Lightsync.
        {
            DeviceName = "G102 Lightsync",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC09D],
            ExtendedModelIds = [1, 3, 5, 9],
            RgbEffectTable = LogitechG203LightsyncMouse.RgbEffectTable,
            Quirks = LogitechDeviceQuirks.RespondsOnNextTurn, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG213Keyboard>
        {
            DeviceName = "G213",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC336],
            RgbEffectTable = LogitechG213Keyboard.RgbEffectTable,
            KeyboardLayoutFactory = LogitechG213Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG29Wheel>
        {
            DeviceName = "G29",
            DeviceType = LogitechDeviceType.RacingWheel,
            HidProductIds = [0xC24F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG302Mouse>
        {
            DeviceName = "G302",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC07F],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG302Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG303Mouse>
        {
            DeviceName = "G303",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC080],
            RgbEffectTable = LogitechG303Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG303ShroudEditionMouse>
        {
            DeviceName = "G303 Shroud Edition",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC097],
            WirelessProductIds = [0x409E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG304XLightspeedMouse>
        {
            DeviceName = "G304 X Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A7],
            WirelessProductIds = [0x40BC],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG304XLightspeedMouse> // Derivative of G304 X Lightspeed.
        {
            DeviceName = "G305 X Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A7],
            WirelessProductIds = [0x40BC],
            ExtendedModelIds = [5, 6, 7],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG305Mouse> // Also matches G305 K/DA and G305 SE.
        {
            DeviceName = "G305",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4074],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG305Mouse> // Derivative of G305. Also matches G304 K/DA and G304 SE.
        {
            DeviceName = "G304",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4074],
            ExtendedModelIds = [1, 3, 5, 7, 8, 11, 13, 15, 17, 19],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG305XSuperlightMouse>
        {
            DeviceName = "G305 X Superlight",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A4],
            WirelessProductIds = [0x40BB],
            BluetoothProductIds = [0xB046],
            RgbEffectTable = LogitechG305XSuperlightMouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG305XSuperlightMouse> // Derivative of G305 X Superlight.
        {
            DeviceName = "G304 X Superlight",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A4],
            WirelessProductIds = [0x40BB],
            BluetoothProductIds = [0xB046],
            ExtendedModelIds = [32, 33, 34],
            RgbEffectTable = LogitechG305XSuperlightMouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG309LightspeedMouse> // Also matches G309.
        {
            DeviceName = "G309 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x40B1],
            BluetoothProductIds = [0xB03C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG310Keyboard>
        {
            DeviceName = "G310",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC32D],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG310Keyboard.RgbEffectTable,
            KeyboardLayoutFactory = LogitechG310Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG316Keyboard>
        {
            DeviceName = "G316",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC366],
            RgbEffectTable = LogitechG316Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG316Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG316X75Keyboard>
        {
            DeviceName = "G316 X 75",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC36A],
            RgbEffectTable = LogitechG316X75Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG316X75Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG316X98Keyboard>
        {
            DeviceName = "G316 X 98",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC36B],
            RgbEffectTable = LogitechG316X98Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG316X98Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG316XKeyboard>
        {
            DeviceName = "G316 X",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC361],
            RgbEffectTable = LogitechG316XKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG316XKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG316XRapidArenaEditionKeyboard>
        {
            DeviceName = "G316 X Rapid Arena Edition",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC375],
            RgbEffectTable = LogitechG316XRapidArenaEditionKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG316XRapidArenaEditionKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG402Mouse>
        {
            DeviceName = "G402",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC07E],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG402Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG403HeroMouse>
        {
            DeviceName = "G403 Hero",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08F],
            RgbEffectTable = LogitechG403HeroMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG403ProdigyMouse>
        {
            DeviceName = "G403 Prodigy",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC083],
            RgbEffectTable = LogitechG403ProdigyMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG403ProdigyWirelessMouse>
        {
            DeviceName = "G403 Prodigy Wireless",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC082],
            WirelessProductIds = [0x405D],
            BatteryCurve = LogitechG403ProdigyWirelessMouse.BatteryCurve,
            RgbEffectTable = LogitechG403ProdigyWirelessMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG410Keyboard>
        {
            DeviceName = "G410",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC330],
            RgbEffectTable = LogitechG410Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG410Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG413Keyboard>
        {
            DeviceName = "G413",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33A],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG413Keyboard.RgbEffectTable,
            KeyboardLayoutFactory = LogitechG413Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG431Headset>
        {
            DeviceName = "G431",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A9B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG432Headset>
        {
            DeviceName = "G432",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A9C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG433Headset>
        {
            DeviceName = "G433",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A6D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502HeroMouse> // Also matches G502 Hero LOL and G502 Hero K/DA.
        {
            DeviceName = "G502 Hero",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08B],
            RgbEffectTable = LogitechG502HeroMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502LightspeedMouse>
        {
            DeviceName = "G502 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08D],
            WirelessProductIds = [0x407F],
            BatteryCurve = LogitechG502LightspeedMouse.BatteryCurve,
            RgbEffectTable = LogitechG502LightspeedMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502ProteusCoreMouse>
        {
            DeviceName = "G502 Proteus Core",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC07D],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG502ProteusCoreMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502ProteusSpectrumMouse>
        {
            DeviceName = "G502 Proteus Spectrum",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC332],
            RgbEffectTable = LogitechG502ProteusSpectrumMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502XLightspeedMouse>
        {
            DeviceName = "G502 X Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC098],
            WirelessProductIds = [0x409F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502XMouse>
        {
            DeviceName = "G502 X",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC099],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG502XPlusMouse>
        {
            DeviceName = "G502 X Plus",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds =
            [
                0xC095, // G502 X Plus/G502 X Plus 10 Year Edition.
                0xC09E, // G502 X Plus Millennium Falcon.
            ],
            WirelessProductIds =
            [
                0x4099, // G502 X Plus/G502 X Plus 10 Year Edition.
                0x40B2, // G502 X Plus Millennium Falcon.
            ],
            RgbEffectTable = LogitechG502XPlusMouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG512SeKeyboard>
        {
            DeviceName = "G512 SE",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC342],
            RgbEffectTable = LogitechG512SeKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG512SeKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG512X75Keyboard>
        {
            DeviceName = "G512 X 75",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC35F],
            RgbEffectTable = LogitechG512X75Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG512X75Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG512X98Keyboard>
        {
            DeviceName = "G512 X 98",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC360],
            RgbEffectTable = LogitechG512X98Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG512X98Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG513Keyboard>
        {
            DeviceName = "G513",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33C],
            RgbEffectTable = LogitechG513Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG513Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG513Keyboard> // Derivative of G513.
        {
            DeviceName = "G512",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33C],
            ExtendedModelIds = [3, 4, 6, 8, 10],
            RgbEffectTable = LogitechG513Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG513Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG515LightspeedTklKeyboard>
        {
            DeviceName = "G515 Lightspeed TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC355],
            WirelessProductIds = [0x40B4],
            BluetoothProductIds = [0xB389],
            RgbEffectTable = LogitechG515LightspeedTklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG515LightspeedTklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG515RapidTklKeyboard>
        {
            DeviceName = "G515 Rapid TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC363],
            RgbEffectTable = LogitechG515RapidTklKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG515RapidTklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG515TklKeyboard>
        {
            DeviceName = "G515 TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC358],
            RgbEffectTable = LogitechG515TklKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG515TklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG517LightspeedTklKeyboard> // Also matches G517.
        {
            DeviceName = "G517 Lightspeed TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC35A],
            WirelessProductIds = [0x40B9],
            BluetoothProductIds = [0xB390],
            RgbEffectTable = LogitechG517LightspeedTklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            KeyboardLayoutFactory = LogitechG517LightspeedTklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G533 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0A66],
            Children =
            [
                new Descriptor<LogitechG533Headset>
                {
                    DeviceName = "G533",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG533Headset.BatteryCurve,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G535 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0AC4],
            Children =
            [
                new Descriptor<LogitechG535Headset>
                {
                    DeviceName = "G535",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG535Headset.BatteryCurve,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG560Speaker>
        {
            DeviceName = "G560",
            DeviceType = LogitechDeviceType.Speaker,
            HidProductIds = [0x0A78],
            BrightnessCurve = LogitechBrightnessCurve.FromFixedValues(0, 25, 50, 100),
            RgbEffectTable = LogitechG560Speaker.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG603Mouse>
        {
            DeviceName = "G603",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x406C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG604LightspeedMouse>
        {
            DeviceName = "G604 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4085],
            BluetoothProductIds = [0xB024],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG610Keyboard>
        {
            DeviceName = "G610",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC333, 0xC338],
            IsLightingMonochrome = true,
            RgbEffectTable = LogitechG610Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG610Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG613Keyboard>
        {
            DeviceName = "G613",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4065],
            KeyboardLayoutFactory = LogitechG613Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG633Headset>
        {
            DeviceName = "G633",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A5C],
            RgbEffectTable = LogitechG633Headset.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG635Headset>
        {
            DeviceName = "G635",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A89],
            RgbEffectTable = LogitechG635Headset.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG635Headset> // Derivative of G635.
        {
            DeviceName = "G633s",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0A89],
            ExtendedModelIds = [1],
            RgbEffectTable = LogitechG635Headset.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG703LightspeedMouse>
        {
            DeviceName = "G703 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC090],
            WirelessProductIds = [0x4086],
            BatteryCurve = LogitechG703LightspeedMouse.BatteryCurve,
            RgbEffectTable = LogitechG703LightspeedMouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG703Mouse>
        {
            DeviceName = "G703",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC087],
            WirelessProductIds = [0x4070],
            BatteryCurve = LogitechG703Mouse.BatteryCurve,
            RgbEffectTable = LogitechG703Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG705Mouse>
        {
            DeviceName = "G705",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC096],
            WirelessProductIds = [0x409D],
            BluetoothProductIds = [0xB02E],
            RgbEffectTable = LogitechG705Mouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG713Keyboard>
        {
            DeviceName = "G713",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC348],
            RgbEffectTable = LogitechG713Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG713Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG715Keyboard>
        {
            DeviceName = "G715",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC347],
            WirelessProductIds = [0x40A2],
            BluetoothProductIds = [0xB368],
            RgbEffectTable = LogitechG715Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG715Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G733 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0AB5],
            Children =
            [
                new Descriptor<LogitechG733Headset> // Also matches G733 K/DA.
                {
                    DeviceName = "G733",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG733Headset.BatteryCurve0AB5,
                    RgbEffectTable = LogitechG733Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G733 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0AFE],
            Children =
            [
                new Descriptor<LogitechG733Headset> // Also matches G733 K/DA.
                {
                    DeviceName = "G733",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG733Headset.BatteryCurve0AFE,
                    RgbEffectTable = LogitechG733Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G733 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0B1F],
            Children =
            [
                new Descriptor<LogitechG733Headset> // Also matches G733 K/DA.
                {
                    DeviceName = "G733",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG733Headset.BatteryCurve0B1F,
                    RgbEffectTable = LogitechG733Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG810Keyboard>
        {
            DeviceName = "G810",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC331, 0xC337],
            RgbEffectTable = LogitechG810Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG810Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG815Keyboard>
        {
            DeviceName = "G815",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33F],
            RgbEffectTable = LogitechG815Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG815Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG815Keyboard> // Derivative of G815.
        {
            DeviceName = "G813",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33F],
            ExtendedModelIds = [3, 4, 5, 7],
            RgbEffectTable = LogitechG815Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG815Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG900Mouse>
        {
            DeviceName = "G900",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC081],
            WirelessProductIds = [0x4053],
            BatteryCurve = LogitechG900Mouse.BatteryCurve,
            RgbEffectTable = LogitechG900Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG903LightspeedMouse>
        {
            DeviceName = "G903 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC091],
            WirelessProductIds = [0x4087],
            BatteryCurve = LogitechG903LightspeedMouse.BatteryCurve,
            RgbEffectTable = LogitechG903LightspeedMouse.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG903Mouse>
        {
            DeviceName = "G903",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC086],
            WirelessProductIds = [0x4067],
            BatteryCurve = LogitechG903Mouse.BatteryCurve,
            RgbEffectTable = LogitechG903Mouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG910Keyboard>
        {
            DeviceName = "G910",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC32B, 0xC335],
            RgbEffectTable = LogitechG910Keyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG910Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915Keyboard>
        {
            DeviceName = "G915",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33E],
            WirelessProductIds = [0x407C],
            BluetoothProductIds = [0xB354],
            BatteryCurve = LogitechG915Keyboard.BatteryCurve,
            RgbEffectTable = LogitechG915Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915Keyboard.CreateKeyboardLayout,
            Quirks = LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915Keyboard> // Derivative of G915.
        {
            DeviceName = "G913",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33E],
            WirelessProductIds = [0x407C],
            BluetoothProductIds = [0xB354],
            ExtendedModelIds = [3, 4, 5],
            BatteryCurve = LogitechG915Keyboard.BatteryCurve,
            RgbEffectTable = LogitechG915Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915Keyboard.CreateKeyboardLayout,
            Quirks = LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915TklKeyboard>
        {
            DeviceName = "G915 TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC343],
            WirelessProductIds = [0x408E],
            BluetoothProductIds = [0xB35F],
            BatteryCurve = LogitechG915TklKeyboard.BatteryCurve,
            BrightnessCurve = LogitechBrightnessCurve.FromFixedValues(0, 10, 25, 50, 100),
            RgbEffectTable = LogitechG915TklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915TklKeyboard.CreateKeyboardLayout,
            Quirks = LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915TklKeyboard> // Derivative of G915 TKL.
        {
            DeviceName = "G913 TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC343],
            WirelessProductIds = [0x408E],
            BluetoothProductIds = [0xB35F],
            ExtendedModelIds = [3, 4, 5, 7, 10, 11],
            BatteryCurve = LogitechG915TklKeyboard.BatteryCurve,
            BrightnessCurve = LogitechBrightnessCurve.FromFixedValues(0, 10, 25, 50, 100),
            RgbEffectTable = LogitechG915TklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915TklKeyboard.CreateKeyboardLayout,
            Quirks = LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915XKeyboard>
        {
            DeviceName = "G915 X",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC359],
            RgbEffectTable = LogitechG915XKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915XKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915XLightspeedKeyboard>
        {
            DeviceName = "G915 X Lightspeed",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC356],
            WirelessProductIds = [0x40B5],
            BluetoothProductIds = [0xB38A],
            RgbEffectTable = LogitechG915XLightspeedKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915XLightspeedKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG915XLightspeedTklKeyboard>
        {
            DeviceName = "G915 X Lightspeed TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC357],
            WirelessProductIds = [0x40B6],
            BluetoothProductIds = [0xB38B],
            RgbEffectTable = LogitechG915XLightspeedTklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechG915XLightspeedTklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG920Wheel>
        {
            DeviceName = "G920",
            DeviceType = LogitechDeviceType.RacingWheel,
            HidProductIds = [0xC262],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechG923Wheel>
        {
            DeviceName = "G923",
            DeviceType = LogitechDeviceType.RacingWheel,
            HidProductIds =
            [
                0xC266, // G923 Racing Wheel for PlayStation 4 and PC.
                0xC26E, // G923 Racing Wheel for Xbox One and PC.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G933 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0A5B],
            Children =
            [
                new Descriptor<LogitechG933Headset>
                {
                    DeviceName = "G933",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG933Headset.BatteryCurve,
                    RgbEffectTable = LogitechG933Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "G935 Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0A87],
            Children =
            [
                new Descriptor<LogitechG935Headset>
                {
                    DeviceName = "G935",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechG935Headset.BatteryCurve,
                    RgbEffectTable = LogitechG935Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
                new Descriptor<LogitechG935Headset> // Derivative of G935.
                {
                    DeviceName = "G933s",
                    DeviceType = LogitechDeviceType.Headset,
                    ExtendedModelIds = [1],
                    BatteryCurve = LogitechG935Headset.BatteryCurve,
                    RgbEffectTable = LogitechG935Headset.RgbEffectTable,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK330Keyboard>
        {
            DeviceName = "K330",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4016],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK370ForBusinessKeyboard>
        {
            DeviceName = "K370 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB37F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK370sKeyboard> // Also matches K375s.
        {
            DeviceName = "K370s",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4061],
            BluetoothProductIds = [0xB34C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK380ForMacKeyboard>
        {
            DeviceName = "K380 for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB362],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK380Keyboard>
        {
            DeviceName = "K380",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB342],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK400PlusKeyboard>
        {
            DeviceName = "K400 Plus",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x404D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK400ProfessionalKeyboard>
        {
            DeviceName = "K400 Professional",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4068],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK470Keyboard>
        {
            DeviceName = "K470",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4075],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK480Keyboard>
        {
            DeviceName = "K480",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB330, 0xB33C, 0xB33D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK540Keyboard> // Also matches K545.
        {
            DeviceName = "K540",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4076],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK540eKeyboard>
        {
            DeviceName = "K540e",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4077],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK580Keyboard> // Also matches K585.
        {
            DeviceName = "K580",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4089],
            BluetoothProductIds = [0xB35A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK600TvKeyboard>
        {
            DeviceName = "K600 TV",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4078],
            BluetoothProductIds = [0xB353],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK750Keyboard>
        {
            DeviceName = "K750",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x400F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK780Keyboard>
        {
            DeviceName = "K780",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x405B],
            BluetoothProductIds = [0xB33B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK800Gen2Keyboard>
        {
            DeviceName = "K800 Gen 2",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x406E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK800Keyboard>
        {
            DeviceName = "K800",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x2010],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK828MechanicalIlluminatedKeyboard>
        {
            DeviceName = "K828 Mechanical Illuminated",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC36C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK830Keyboard>
        {
            DeviceName = "K830",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4032, 0x404C],
            BluetoothProductIds = [0xB335],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK840Keyboard>
        {
            DeviceName = "K840",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC33B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechK850Keyboard>
        {
            DeviceName = "K850",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4062],
            BluetoothProductIds = [0xB34D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechKeysToGo2Keyboard>
        {
            DeviceName = "Keys-To-Go 2",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB38C, 0xB38D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechLiftMouse> // Also matches Lift Left and Lift for Mac.
        {
            DeviceName = "Lift",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB031],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechLiftMouse> // Also matches Lift for Business Left.
        {
            DeviceName = "Lift for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB033],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechLitraBeamLight>
        {
            DeviceName = "Litra Beam",
            DeviceType = LogitechDeviceType.IlluminationLight,
            HidProductIds = [0xC901, 0xC902],
            BluetoothProductIds = [0xB901],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechLitraBeamLxLight>
        {
            DeviceName = "Litra Beam LX",
            DeviceType = LogitechDeviceType.IlluminationLight,
            HidProductIds = [0xC903, 0xC904],
            BluetoothProductIds = [0xB903],
            RgbEffectTable = LogitechLitraBeamLxLight.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechLitraGlowLight>
        {
            DeviceName = "Litra Glow",
            DeviceType = LogitechDeviceType.IlluminationLight,
            HidProductIds = [0xC900],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM185Mouse>
        {
            DeviceName = "M185",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds =
            [
                0x4008, // M185/M225.
                0x4055, // M185/M235/M310.
                0x4091, // M185/M220.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM187Gen2Mouse> // Also matches M185.
        {
            DeviceName = "M187 Gen 2",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4054],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM187Mouse>
        {
            DeviceName = "M187",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4019],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM240SilentMouse>
        {
            DeviceName = "M240 Silent",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB03A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM240SilentMouse>
        {
            DeviceName = "M240 Silent for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB03B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM275Mouse> // Also matches M280, M320, M330 and M331.
        {
            DeviceName = "M275",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4040, 0x4057, 0x4058],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM310Mouse>
        {
            DeviceName = "M310",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x1024],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM315Mouse> // Also matches M235.
        {
            DeviceName = "M315",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4009],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM325Mouse>
        {
            DeviceName = "M325",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x400A, 0x4094],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM335Mouse>
        {
            DeviceName = "M335",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4050],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM336Mouse> // Also matches M337 and M535.
        {
            DeviceName = "M336",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB014, 0xB016],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM500sMouse>
        {
            DeviceName = "M500s",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC093],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM505Mouse>
        {
            DeviceName = "M505",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x101D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM510Gen2Mouse>
        {
            DeviceName = "M510 Gen 2",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4051],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM510Mouse>
        {
            DeviceName = "M510",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x1025],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM545Mouse> // Also matches M546.
        {
            DeviceName = "M545",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4052],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM570Trackball>
        {
            DeviceName = "M570",
            DeviceType = LogitechDeviceType.Trackball,
            WirelessProductIds = [0x1028],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM585Mouse> // Also matches M590.
        {
            DeviceName = "M585",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x406B],
            BluetoothProductIds = [0xB01B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM705Gen2Mouse>
        {
            DeviceName = "M705 Gen 2",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x406D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM705Mouse>
        {
            DeviceName = "M705",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x101B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechM720TriathlonMouse>
        {
            DeviceName = "M720 Triathlon",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x405E],
            BluetoothProductIds = [0xB015],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMobiFoldMouse>
        {
            DeviceName = "Mobi Fold",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB045],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMobiFoldMouse>
        {
            DeviceName = "Mobi Fold for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB047],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMx518Mouse>
        {
            DeviceName = "MX518",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere2Mouse>
        {
            DeviceName = "MX Anywhere 2",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x404A, 0x4063, 0x4072],
            BluetoothProductIds = [0xB013, 0xB018, 0xB01F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere2sMouse>
        {
            DeviceName = "MX Anywhere 2S",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x406A],
            BluetoothProductIds = [0xB01A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere3Mouse> // Also matches MX Anywhere 3 for Mac.
        {
            DeviceName = "MX Anywhere 3",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4090],
            BluetoothProductIds = [0xB025],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere3Mouse>
        {
            DeviceName = "MX Anywhere 3 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB02D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere3sMouse>
        {
            DeviceName = "MX Anywhere 3S",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB037],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhere3sMouse>
        {
            DeviceName = "MX Anywhere 3S for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB038],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxAnywhereMouse>
        {
            DeviceName = "MX Anywhere",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x1017],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxCreativeDialpad>
        {
            DeviceName = "MX Creative Dialpad",
            DeviceType = LogitechDeviceType.ProgrammableController,
            BluetoothProductIds = [0xBC00],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxCreativeKeypad>
        {
            DeviceName = "MX Creative Keypad",
            DeviceType = LogitechDeviceType.ProgrammableController,
            HidProductIds = [0xC354],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxCreativeKeypad> // Derivative of MX Creative Keypad.
        {
            DeviceName = "MX Keypad",
            DeviceType = LogitechDeviceType.ProgrammableController,
            HidProductIds = [0xC354],
            ExtendedModelIds = [2, 3],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxErgoSTrackball> // Also matches MX Ergo S Plus.
        {
            DeviceName = "MX Ergo S",
            DeviceType = LogitechDeviceType.Trackball,
            BluetoothProductIds = [0xB03E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxErgoTrackball>
        {
            DeviceName = "MX Ergo",
            DeviceType = LogitechDeviceType.Trackball,
            WirelessProductIds = [0x406F],
            BluetoothProductIds = [0xB01D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysForMacKeyboard>
        {
            DeviceName = "MX Keys for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4092],
            BluetoothProductIds = [0xB361],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysKeyboard>
        {
            DeviceName = "MX Keys",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x408A],
            BluetoothProductIds = [0xB35B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysKeyboard>
        {
            DeviceName = "MX Keys for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB363],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysMiniForMacKeyboard>
        {
            DeviceName = "MX Keys Mini for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB36A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysMiniKeyboard>
        {
            DeviceName = "MX Keys Mini",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB369],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysMiniKeyboard>
        {
            DeviceName = "MX Keys Mini for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB36E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysSForMacKeyboard>
        {
            DeviceName = "MX Keys S for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB37C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysSKeyboard>
        {
            DeviceName = "MX Keys S",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB378],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxKeysSKeyboard>
        {
            DeviceName = "MX Keys S for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB380],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster2sMouse>
        {
            DeviceName = "MX Master 2S",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4069],
            BluetoothProductIds = [0xB019],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster3Mouse> // Also matches MX Master 3 for Mac.
        {
            DeviceName = "MX Master 3",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4082],
            BluetoothProductIds = [0xB023],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster3Mouse>
        {
            DeviceName = "MX Master 3 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB028],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster3sMouse> // Also matches MX Master 3S for Mac.
        {
            DeviceName = "MX Master 3S",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB034, 0xB043],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster3sMouse>
        {
            DeviceName = "MX Master 3S for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB035, 0xB044],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster4Mouse>
        {
            DeviceName = "MX Master 4",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB042],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMaster4Mouse>
        {
            DeviceName = "MX Master 4 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB048],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMasterMouse>
        {
            DeviceName = "MX Master",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x4041, 0x4060, 0x4071],
            BluetoothProductIds = [0xB012, 0xB017, 0xB01E],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMechanicalKeyboard>
        {
            DeviceName = "MX Mechanical",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB366],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMechanicalMiniForMacKeyboard>
        {
            DeviceName = "MX Mechanical Mini for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB36D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxMechanicalMiniKeyboard>
        {
            DeviceName = "MX Mechanical Mini",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB367],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechMxVerticalMouse>
        {
            DeviceName = "MX Vertical",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08A],
            WirelessProductIds = [0x407B],
            BluetoothProductIds = [0xB020],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPebbleKeys2K380sKeyboard>
        {
            DeviceName = "Pebble Keys 2 K380s",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB377],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPebbleKeys2K390ForMacKeyboard>
        {
            DeviceName = "Pebble Keys 2 K390 for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB379],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPebbleMouse2M350sMouse>
        {
            DeviceName = "Pebble Mouse 2 M350s",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB036],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPebbleUpMouse>
        {
            DeviceName = "Pebble Up",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB04C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPerformanceMxMouse>
        {
            DeviceName = "Performance MX",
            DeviceType = LogitechDeviceType.Mouse,
            WirelessProductIds = [0x101A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPopIconKeysKeyboard>
        {
            DeviceName = "POP Icon Keys",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB38F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPopKeysKeyboard>
        {
            DeviceName = "POP Keys",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB365],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPopMouse>
        {
            DeviceName = "POP Mouse",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB030, 0xB05A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPopUpKeysForBusinessKeyboard>
        {
            DeviceName = "Pop-Up Keys for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB374],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPopUpTouchForBusinessTouchpad>
        {
            DeviceName = "Pop-Up Touch for Business",
            DeviceType = LogitechDeviceType.Touchpad,
            BluetoothProductIds = [0xBB01],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPowerplayChargePad>
        {
            DeviceName = "Powerplay",
            DeviceType = LogitechDeviceType.ChargePad,
            WirelessProductIds = [0x405F],
            RgbEffectTable = LogitechPowerplayChargePad.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechPro2LightspeedMouse>
        {
            DeviceName = "PRO 2 Lightspeed",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC09A],
            WirelessProductIds = [0x40A8],
            RgbEffectTable = LogitechPro2LightspeedMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProGamingHeadset>
        {
            DeviceName = "PRO Gaming Headset",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds = [0x0AA7],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProGamingMouse>
        {
            DeviceName = "PRO Gaming Mouse",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC085],
            RgbEffectTable = LogitechProGamingMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProHeroMouse>
        {
            DeviceName = "PRO Hero",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC08C],
            RgbEffectTable = LogitechProHeroMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProKeyboard> // Also matches PRO K/DA and PRO LOL.
        {
            DeviceName = "PRO Keyboard",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC339],
            RgbEffectTable = LogitechProKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechProKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProRacingPedals>
        {
            DeviceName = "PRO Racing Pedals",
            DeviceType = LogitechDeviceType.RacingPedals,
            HidProductIds = [0xC26A],
            AccessoryFirmwareNames = ["BOT89", "MPO06"],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProRacingWheel>
        {
            DeviceName = "PRO Racing Wheel",
            DeviceType = LogitechDeviceType.RacingWheel,
            HidProductIds = [0xC268, 0xC272],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProRim>
        {
            DeviceName = "PRO Rim",
            DeviceType = LogitechDeviceType.RacingWheelRim,
            AccessoryFirmwareNames =
            [
                "MPO07", // PRO PlayStation Rim.
                "MPO10", // PRO Xbox Rim.
                "MPO12", // PRO PC Rim.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProWheelDrive>
        {
            DeviceName = "PRO Wheel Drive",
            DeviceType = LogitechDeviceType.RacingWheelDrive,
            AccessoryFirmwareNames = ["CC13"],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProWirelessMouse> // Also matches PRO Wireless LOL.
        {
            DeviceName = "PRO Wireless",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC088],
            WirelessProductIds = [0x4079],
            BatteryCurve = LogitechProWirelessMouse.BatteryCurve,
            RgbEffectTable = LogitechProWirelessMouse.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProX1SuperstrikeMouse>
        {
            DeviceName = "PRO X1 Superstrike",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0B7],
            WirelessProductIds = [0x40CD],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProX2RapidKeyboard>
        {
            DeviceName = "PRO X2 Rapid",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC364],
            RgbEffectTable = LogitechProX2RapidKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechProX2RapidKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProX2SuperstrikeMouse>
        {
            DeviceName = "PRO X2 Superstrike",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A8],
            WirelessProductIds = [0x40BD],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProX3SuperstrikeMouse>
        {
            DeviceName = "PRO X3 Superstrike",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A9],
            WirelessProductIds = [0x40BE],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProX60Keyboard>
        {
            DeviceName = "PRO X 60",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC351],
            WirelessProductIds = [0x40AF],
            BluetoothProductIds = [0xB37B],
            RgbEffectTable = LogitechProX60Keyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechProX60Keyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXHeadset>
        {
            DeviceName = "PRO X",
            DeviceType = LogitechDeviceType.Headset,
            HidProductIds =
            [
                0x0AAA, // PRO X/PRO X LOL/PRO X SE.
                0x0B4E, // PRO X SE Arena Edition.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXSuperlight2DexMouse> // Also matches PRO X Superlight 2 DEX SE.
        {
            DeviceName = "PRO X Superlight 2 DEX",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A0],
            WirelessProductIds = [0x40B8],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXSuperlight2Mouse> // Also matches PRO X Superlight 2 SE.
        {
            DeviceName = "PRO X Superlight 2",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC09B],
            WirelessProductIds = [0x40A9],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXSuperlight2cMouse> // Also matches PRO X Superlight 2c SE.
        {
            DeviceName = "PRO X Superlight 2c",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC09F],
            WirelessProductIds = [0x40B7],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXSuperlightMouse>
        {
            DeviceName = "PRO X Superlight",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC094],
            WirelessProductIds = [0x4093],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXTklKeyboard>
        {
            DeviceName = "PRO X TKL",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC352],
            WirelessProductIds = [0x40B0],
            BluetoothProductIds = [0xB382],
            RgbEffectTable = LogitechProXTklKeyboard.RgbEffectTable,
            IsRgbPowerSavingSupported = true,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechProXTklKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechProXTklRapidKeyboard>
        {
            DeviceName = "PRO X TKL Rapid",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC35B],
            RgbEffectTable = LogitechProXTklRapidKeyboard.RgbEffectTable,
            IsPerKeyLightingSupported = true,
            KeyboardLayoutFactory = LogitechProXTklRapidKeyboard.CreateKeyboardLayout,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDongle>
        {
            DeviceName = "PRO X Wireless Dongle",
            DeviceType = LogitechDeviceType.Dongle,
            HidProductIds = [0x0ABA],
            Children =
            [
                new Descriptor<LogitechProXWirelessHeadset>
                {
                    DeviceName = "PRO X Wireless",
                    DeviceType = LogitechDeviceType.Headset,
                    BatteryCurve = LogitechProXWirelessHeadset.BatteryCurve,
                    Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
                },
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechR500Presenter>
        {
            DeviceName = "R500",
            DeviceType = LogitechDeviceType.Presenter,
            WirelessProductIds = [0x407A],
            BluetoothProductIds = [0xB505],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechR500Presenter> // Derivative of R500.
        {
            DeviceName = "R500s",
            DeviceType = LogitechDeviceType.Presenter,
            WirelessProductIds = [0x407A],
            BluetoothProductIds = [0xB505],
            ExtendedModelIds = [2, 3],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRacingAdapter>
        {
            DeviceName = "Racing Adapter",
            DeviceType = LogitechDeviceType.RacingAdapter,
            HidProductIds = [0xC273],
            AccessoryFirmwareNames = ["BL180", "MPO11"],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRs50Drive>
        {
            DeviceName = "RS50 Drive",
            DeviceType = LogitechDeviceType.RacingWheelDrive,
            AccessoryProductIds = [0x0004],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRs50Wheel> // Also matches RS50 - McLaren Racing.
        {
            DeviceName = "RS50",
            DeviceType = LogitechDeviceType.RacingWheel,
            HidProductIds = [0xC276],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRsHShifter>
        {
            DeviceName = "RS H-Shifter",
            DeviceType = LogitechDeviceType.RacingShifter,
            HidProductIds = [0xC26B],
            AccessoryProductIds = [0x000C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRsPedals> // Also matches RS Pedals - McLaren Racing.
        {
            DeviceName = "RS Pedals",
            DeviceType = LogitechDeviceType.RacingPedals,
            HidProductIds = [0xC277],
            AccessoryProductIds = [0x000B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRsRim>
        {
            DeviceName = "RS Rim",
            DeviceType = LogitechDeviceType.RacingWheelRim,
            AccessoryProductIds =
            [
                0x0001, // RS PlayStation Rim/RS PlayStation Rim - McLaren Racing.
                0x0002, // RS Xbox Rim.
                0x0003, // RS PC Rim/RS PC Rim - McLaren Racing.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechRsShifterHandbrake>
        {
            DeviceName = "RS Shifter & Handbrake",
            DeviceType = LogitechDeviceType.RacingShifter,
            HidProductIds = [0xC278],
            AccessoryProductIds = [0x0005],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureComfortPlusK880Keyboard>
        {
            DeviceName = "Signature Comfort Plus K880",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB39C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureComfortPlusK880Keyboard>
        {
            DeviceName = "Signature Comfort Plus K880 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB39D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureComfortPlusM850LMouse>
        {
            DeviceName = "Signature Comfort Plus M850 L",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB049, 0xB05B],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureComfortPlusM850LMouse> // Derivative of Signature Comfort Plus M850 L.
        {
            DeviceName = "Signature Comfort M840 L",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB049, 0xB05B],
            ExtendedModelIds = [10, 11, 12],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureComfortPlusM850LMouse>
        {
            DeviceName = "Signature Comfort Plus M850 L for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB04B, 0xB05C],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureK650Keyboard>
        {
            DeviceName = "Signature K650",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB36F],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureK650Keyboard>
        {
            DeviceName = "Signature K650 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB370],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureK855Keyboard>
        {
            DeviceName = "Signature K855",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB372],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureK865Keyboard>
        {
            DeviceName = "Signature K865",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB381],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureM550Mouse> // Also matches Signature M550 L.
        {
            DeviceName = "Signature M550",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB02B, 0xB057],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureM650Mouse> // Also matches Signature M650 L and Signature M650 L Left-Handed.
        {
            DeviceName = "Signature M650",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB02A, 0xB055],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureM650Mouse> // Also matches Signature M650 L for Business.
        {
            DeviceName = "Signature M650 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB032, 0xB056],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureMechanicalK848Keyboard>
        {
            DeviceName = "Signature Mechanical K848",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC362],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureMechanicalK868Keyboard>
        {
            DeviceName = "Signature Mechanical K868",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC35E],
            BluetoothProductIds = [0xB39A],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureMechanicalK868sKeyboard>
        {
            DeviceName = "Signature Mechanical K868S",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC36F],
            BluetoothProductIds = [0xB3A4],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignaturePlusM750Mouse>
        {
            DeviceName = "Signature Plus M750",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds =
            [
                0xB02C, // Signature Plus M750/Signature Plus M750 L.
                0xB040, // Signature AI Edition M750.
                0xB058, // Signature Plus M750/Signature Plus M750 L.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignaturePlusM750Mouse> // Also matches Signature Plus M750 L for Business.
        {
            DeviceName = "Signature Plus M750 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            BluetoothProductIds = [0xB03D, 0xB059],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimK950Keyboard>
        {
            DeviceName = "Signature Slim K950",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB386],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimK950Keyboard>
        {
            DeviceName = "Signature Slim K950 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds =
            [
                0xB388, // Signature Slim K950 for Business.
                0xB395, // Signature Slim K950 for Business Copilot Edition.
            ],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimSolarK980ForMacKeyboard>
        {
            DeviceName = "Signature Slim Solar+ K980 for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB392],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimSolarK980Keyboard>
        {
            DeviceName = "Signature Slim Solar+ K980",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB391],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimSolarK980Keyboard>
        {
            DeviceName = "Signature Slim Solar+ K980 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB394],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureSlimWiredK620ForBusinessKeyboard>
        {
            DeviceName = "Signature Slim Wired K620 for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            HidProductIds = [0xC35D],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSignatureWiredM520ForBusinessMouse> // Also matches Signature Wired M520 L for Business.
        {
            DeviceName = "Signature Wired M520 for Business",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC0A2],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSpotlight2Presenter>
        {
            DeviceName = "Spotlight 2",
            DeviceType = LogitechDeviceType.Presenter,
            BluetoothProductIds = [0xB506],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechSpotlightPresenter>
        {
            DeviceName = "Spotlight",
            DeviceType = LogitechDeviceType.Presenter,
            WirelessProductIds = [0x405C],
            BluetoothProductIds = [0xB503],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechWaveKeysForMacKeyboard>
        {
            DeviceName = "Wave Keys for Mac",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB385],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechWaveKeysKeyboard> // Also matches Wave Keys MK 670 Combo.
        {
            DeviceName = "Wave Keys",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB383],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechWaveKeysKeyboard>
        {
            DeviceName = "Wave Keys for Business",
            DeviceType = LogitechDeviceType.Keyboard,
            BluetoothProductIds = [0xB384],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechYetiGxMicrophone>
        {
            DeviceName = "Yeti GX",
            DeviceType = LogitechDeviceType.Microphone,
            HidProductIds = [0x0AFC],
            RgbEffectTable = LogitechYetiGxMicrophone.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechYetiNanoMicrophone>
        {
            DeviceName = "Yeti Nano",
            DeviceType = LogitechDeviceType.Microphone,
            HidProductIds = [0x0AB1, 0x0ACF],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechYetiOrbMicrophone>
        {
            DeviceName = "Yeti Orb",
            DeviceType = LogitechDeviceType.Microphone,
            HidProductIds = [0x0AD5],
            RgbEffectTable = LogitechYetiOrbMicrophone.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechYetiXMicrophone>
        {
            DeviceName = "Yeti X",
            DeviceType = LogitechDeviceType.Microphone,
            HidProductIds =
            [
                0x0AAF, // Yeti X.
                0x0AC6, // Yeti X WoW Edition.
                0x0AD1, // Yeti X.
                0x0AD2, // Yeti X WoW Edition.
            ],
            RgbEffectTable = LogitechYetiXMicrophone.RgbEffectTable,
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        // Own a device which isn't listed above? Create a descriptor for it below.

        descriptors.Add(new Descriptor<LogitechStandardKeyboard>
        {
            DeviceName = "K400",
            DeviceType = LogitechDeviceType.Keyboard,
            WirelessProductIds = [0x4024],
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });

        descriptors.Add(new Descriptor<LogitechStandardDevice>
        {
            DeviceName = "G500",
            DeviceType = LogitechDeviceType.Mouse,
            HidProductIds = [0xC068],
            Quirks = LogitechDeviceQuirks.DeviceItselfAtIndexZero, // Model specific; don't copy this line.
            Factory = static (ctx, opts, loggerFactory) => new(ctx, opts, loggerFactory),
        });
    }

    public static IReadOnlyList<LogitechDeviceDescriptor> ResolveByHidOrBluetoothPid(int pid)
        => descriptors.Where(d => d.HidProductIds.Contains(pid) || d.BluetoothProductIds.Contains(pid)).ToList();

    // Devices behind Bolt receivers don't have a dedicated wireless PID, they use their bluetooth one.
    public static IReadOnlyList<LogitechDeviceDescriptor> ResolveByWirelessOrBluetoothPid(int pid)
        => descriptors.Where(d => d.WirelessProductIds.Contains(pid) || d.BluetoothProductIds.Contains(pid)).ToList();

    public static IReadOnlyList<LogitechDeviceDescriptor> ResolveByAccessoryPid(int pid)
        => descriptors.Where(d => d.AccessoryProductIds.Contains(pid)).ToList();

    public static IReadOnlyList<LogitechDeviceDescriptor> ResolveByAccessoryFirmwareName(string name)
        => descriptors.Where(d => d.AccessoryFirmwareNames.Contains(name)).ToList();

    sealed class Descriptor<TDevice> : LogitechDeviceDescriptor where TDevice : Worker
    {
        public required Func<LogitechDeviceContext, LogitechOptions, ILoggerFactory, TDevice> Factory
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value, nameof(value));
                field = value;
            }
        }

        public override Worker CreateInstance(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        {
            return Factory.Invoke(deviceContext, options, loggerFactory)
                ?? throw new InvalidOperationException("Factory returned null.");
        }
    }
}
