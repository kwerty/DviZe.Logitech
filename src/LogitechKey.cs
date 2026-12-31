using Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;
using System.Runtime.CompilerServices;

namespace Kwerty.DviZe.Logitech;

public sealed class LogitechKey
{
    internal readonly HidUsage? hidUsage;
    internal readonly HidPPPerKeyLightingZone? perKeyLightingZone;
    internal readonly int? perKeyLightingV2Zone;
    internal readonly int? controlId;

    internal LogitechKey(HidUsage? hidUsage = null, HidPPPerKeyLightingZone? perKeyLightingZone = null, int? perKeyLightingV2Zone = null, int? controlId = null, [CallerMemberName] string name = null)
    {
        this.hidUsage = hidUsage;
        this.perKeyLightingZone = perKeyLightingZone;
        this.perKeyLightingV2Zone = perKeyLightingV2Zone;
        this.controlId = controlId;
        Name = name;
    }

    public string Name { get; }

    public override string ToString() => Name;

    // Keys are named according to their HID usage names, stripped of any "Keyboard" prefix,
    // in Pascal case, and with "and X" dropped (eg.. "Keypad 1 and End" becomes "Keypad1").
    // Symbols are spelled out (eg.. ";" becomes "Semicolon") and digits are prefixed with "Digit".
    // A key named any other way has its HID name in a comment beside it.

    // keyId: Same as usage for keyboard/consumer key types, otherwise a Logitech-defined constant.
    // perKeyLightingV2Zone: (usage - 3) for keyboard keys up to 101, (usage - 36) for International1-5, (usage - 120) for modifiers, otherwise a Logitech-defined constant.
    // controlId: A Logitech-defined constant; not all keys have one.

    public static readonly LogitechKey A = new(new HidUsage(HidUsage.KeyboardPage, 4), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 4), perKeyLightingV2Zone: 1, controlId: 290);
    public static readonly LogitechKey B = new(new HidUsage(HidUsage.KeyboardPage, 5), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 5), perKeyLightingV2Zone: 2, controlId: 291);
    public static readonly LogitechKey C = new(new HidUsage(HidUsage.KeyboardPage, 6), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 6), perKeyLightingV2Zone: 3, controlId: 292);
    public static readonly LogitechKey D = new(new HidUsage(HidUsage.KeyboardPage, 7), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 7), perKeyLightingV2Zone: 4, controlId: 293);
    public static readonly LogitechKey E = new(new HidUsage(HidUsage.KeyboardPage, 8), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 8), perKeyLightingV2Zone: 5, controlId: 294);
    public static readonly LogitechKey F = new(new HidUsage(HidUsage.KeyboardPage, 9), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 9), perKeyLightingV2Zone: 6, controlId: 295);
    public static readonly LogitechKey G = new(new HidUsage(HidUsage.KeyboardPage, 10), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 10), perKeyLightingV2Zone: 7, controlId: 296);
    public static readonly LogitechKey H = new(new HidUsage(HidUsage.KeyboardPage, 11), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 11), perKeyLightingV2Zone: 8, controlId: 297);
    public static readonly LogitechKey I = new(new HidUsage(HidUsage.KeyboardPage, 12), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 12), perKeyLightingV2Zone: 9, controlId: 298);
    public static readonly LogitechKey J = new(new HidUsage(HidUsage.KeyboardPage, 13), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 13), perKeyLightingV2Zone: 10, controlId: 299);
    public static readonly LogitechKey K = new(new HidUsage(HidUsage.KeyboardPage, 14), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 14), perKeyLightingV2Zone: 11, controlId: 300);
    public static readonly LogitechKey L = new(new HidUsage(HidUsage.KeyboardPage, 15), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 15), perKeyLightingV2Zone: 12, controlId: 301);
    public static readonly LogitechKey M = new(new HidUsage(HidUsage.KeyboardPage, 16), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 16), perKeyLightingV2Zone: 13, controlId: 302);
    public static readonly LogitechKey N = new(new HidUsage(HidUsage.KeyboardPage, 17), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 17), perKeyLightingV2Zone: 14, controlId: 303);
    public static readonly LogitechKey O = new(new HidUsage(HidUsage.KeyboardPage, 18), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 18), perKeyLightingV2Zone: 15, controlId: 304);
    public static readonly LogitechKey P = new(new HidUsage(HidUsage.KeyboardPage, 19), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 19), perKeyLightingV2Zone: 16, controlId: 305);
    public static readonly LogitechKey Q = new(new HidUsage(HidUsage.KeyboardPage, 20), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 20), perKeyLightingV2Zone: 17, controlId: 306);
    public static readonly LogitechKey R = new(new HidUsage(HidUsage.KeyboardPage, 21), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 21), perKeyLightingV2Zone: 18, controlId: 307);
    public static readonly LogitechKey S = new(new HidUsage(HidUsage.KeyboardPage, 22), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 22), perKeyLightingV2Zone: 19, controlId: 308);
    public static readonly LogitechKey T = new(new HidUsage(HidUsage.KeyboardPage, 23), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 23), perKeyLightingV2Zone: 20, controlId: 309);
    public static readonly LogitechKey U = new(new HidUsage(HidUsage.KeyboardPage, 24), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 24), perKeyLightingV2Zone: 21, controlId: 310);
    public static readonly LogitechKey V = new(new HidUsage(HidUsage.KeyboardPage, 25), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 25), perKeyLightingV2Zone: 22, controlId: 311);
    public static readonly LogitechKey W = new(new HidUsage(HidUsage.KeyboardPage, 26), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 26), perKeyLightingV2Zone: 23, controlId: 312);
    public static readonly LogitechKey X = new(new HidUsage(HidUsage.KeyboardPage, 27), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 27), perKeyLightingV2Zone: 24, controlId: 313);
    public static readonly LogitechKey Y = new(new HidUsage(HidUsage.KeyboardPage, 28), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 28), perKeyLightingV2Zone: 25, controlId: 314);
    public static readonly LogitechKey Z = new(new HidUsage(HidUsage.KeyboardPage, 29), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 29), perKeyLightingV2Zone: 26, controlId: 315);
    public static readonly LogitechKey Digit1 = new(new HidUsage(HidUsage.KeyboardPage, 30), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 30), perKeyLightingV2Zone: 27, controlId: 323);
    public static readonly LogitechKey Digit2 = new(new HidUsage(HidUsage.KeyboardPage, 31), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 31), perKeyLightingV2Zone: 28, controlId: 324);
    public static readonly LogitechKey Digit3 = new(new HidUsage(HidUsage.KeyboardPage, 32), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 32), perKeyLightingV2Zone: 29, controlId: 325);
    public static readonly LogitechKey Digit4 = new(new HidUsage(HidUsage.KeyboardPage, 33), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 33), perKeyLightingV2Zone: 30, controlId: 326);
    public static readonly LogitechKey Digit5 = new(new HidUsage(HidUsage.KeyboardPage, 34), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 34), perKeyLightingV2Zone: 31, controlId: 327);
    public static readonly LogitechKey Digit6 = new(new HidUsage(HidUsage.KeyboardPage, 35), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 35), perKeyLightingV2Zone: 32, controlId: 328);
    public static readonly LogitechKey Digit7 = new(new HidUsage(HidUsage.KeyboardPage, 36), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 36), perKeyLightingV2Zone: 33, controlId: 329);
    public static readonly LogitechKey Digit8 = new(new HidUsage(HidUsage.KeyboardPage, 37), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 37), perKeyLightingV2Zone: 34, controlId: 330);
    public static readonly LogitechKey Digit9 = new(new HidUsage(HidUsage.KeyboardPage, 38), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 38), perKeyLightingV2Zone: 35, controlId: 331);
    public static readonly LogitechKey Digit0 = new(new HidUsage(HidUsage.KeyboardPage, 39), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 39), perKeyLightingV2Zone: 36, controlId: 322);
    public static readonly LogitechKey Enter = new(new HidUsage(HidUsage.KeyboardPage, 40), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 40), perKeyLightingV2Zone: 37, controlId: 341); // HID usage name: "Return (ENTER)".
    public static readonly LogitechKey Escape = new(new HidUsage(HidUsage.KeyboardPage, 41), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 41), perKeyLightingV2Zone: 38, controlId: 332);
    public static readonly LogitechKey Backspace = new(new HidUsage(HidUsage.KeyboardPage, 42), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 42), perKeyLightingV2Zone: 39, controlId: 342); // HID usage name: "DELETE (Backspace)".
    public static readonly LogitechKey Tab = new(new HidUsage(HidUsage.KeyboardPage, 43), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 43), perKeyLightingV2Zone: 40, controlId: 268);
    public static readonly LogitechKey Space = new(new HidUsage(HidUsage.KeyboardPage, 44), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 44), perKeyLightingV2Zone: 41, controlId: 353); // HID usage name: "Spacebar".
    public static readonly LogitechKey Minus = new(new HidUsage(HidUsage.KeyboardPage, 45), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 45), perKeyLightingV2Zone: 42, controlId: 344);
    public static readonly LogitechKey Equal = new(new HidUsage(HidUsage.KeyboardPage, 46), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 46), perKeyLightingV2Zone: 43, controlId: 339);
    public static readonly LogitechKey LeftBracket = new(new HidUsage(HidUsage.KeyboardPage, 47), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 47), perKeyLightingV2Zone: 44, controlId: 346);
    public static readonly LogitechKey RightBracket = new(new HidUsage(HidUsage.KeyboardPage, 48), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 48), perKeyLightingV2Zone: 45, controlId: 347);
    public static readonly LogitechKey Backslash = new(new HidUsage(HidUsage.KeyboardPage, 49), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 49), perKeyLightingV2Zone: 46, controlId: 286);
    public static readonly LogitechKey NonUsHash = new(new HidUsage(HidUsage.KeyboardPage, 50), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 50), perKeyLightingV2Zone: 47, controlId: 361);
    public static readonly LogitechKey Semicolon = new(new HidUsage(HidUsage.KeyboardPage, 51), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 51), perKeyLightingV2Zone: 48, controlId: 348);
    public static readonly LogitechKey Apostrophe = new(new HidUsage(HidUsage.KeyboardPage, 52), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 52), perKeyLightingV2Zone: 49, controlId: 349);
    public static readonly LogitechKey Tilde = new(new HidUsage(HidUsage.KeyboardPage, 53), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 53), perKeyLightingV2Zone: 50, controlId: 267); // HID usage name: "Grave Accent and Tilde".
    public static readonly LogitechKey Comma = new(new HidUsage(HidUsage.KeyboardPage, 54), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 54), perKeyLightingV2Zone: 51, controlId: 352);
    public static readonly LogitechKey Period = new(new HidUsage(HidUsage.KeyboardPage, 55), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 55), perKeyLightingV2Zone: 52, controlId: 351);
    public static readonly LogitechKey Slash = new(new HidUsage(HidUsage.KeyboardPage, 56), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 56), perKeyLightingV2Zone: 53, controlId: 350);
    public static readonly LogitechKey CapsLock = new(new HidUsage(HidUsage.KeyboardPage, 57), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 57), perKeyLightingV2Zone: 54, controlId: 269);
    public static readonly LogitechKey F1 = new(new HidUsage(HidUsage.KeyboardPage, 58), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 58), perKeyLightingV2Zone: 55, controlId: 246);
    public static readonly LogitechKey F2 = new(new HidUsage(HidUsage.KeyboardPage, 59), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 59), perKeyLightingV2Zone: 56, controlId: 239);
    public static readonly LogitechKey F3 = new(new HidUsage(HidUsage.KeyboardPage, 60), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 60), perKeyLightingV2Zone: 57, controlId: 240);
    public static readonly LogitechKey F4 = new(new HidUsage(HidUsage.KeyboardPage, 61), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 61), perKeyLightingV2Zone: 58, controlId: 241);
    public static readonly LogitechKey F5 = new(new HidUsage(HidUsage.KeyboardPage, 62), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 62), perKeyLightingV2Zone: 59, controlId: 242);
    public static readonly LogitechKey F6 = new(new HidUsage(HidUsage.KeyboardPage, 63), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 63), perKeyLightingV2Zone: 60, controlId: 243);
    public static readonly LogitechKey F7 = new(new HidUsage(HidUsage.KeyboardPage, 64), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 64), perKeyLightingV2Zone: 61, controlId: 244);
    public static readonly LogitechKey F8 = new(new HidUsage(HidUsage.KeyboardPage, 65), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 65), perKeyLightingV2Zone: 62, controlId: 245);
    public static readonly LogitechKey F9 = new(new HidUsage(HidUsage.KeyboardPage, 66), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 66), perKeyLightingV2Zone: 63, controlId: 333);
    public static readonly LogitechKey F10 = new(new HidUsage(HidUsage.KeyboardPage, 67), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 67), perKeyLightingV2Zone: 64, controlId: 334);
    public static readonly LogitechKey F11 = new(new HidUsage(HidUsage.KeyboardPage, 68), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 68), perKeyLightingV2Zone: 65, controlId: 335);
    public static readonly LogitechKey F12 = new(new HidUsage(HidUsage.KeyboardPage, 69), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 69), perKeyLightingV2Zone: 66, controlId: 336);
    public static readonly LogitechKey PrintScreen = new(new HidUsage(HidUsage.KeyboardPage, 70), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 70), perKeyLightingV2Zone: 67, controlId: 76);
    public static readonly LogitechKey ScrollLock = new(new HidUsage(HidUsage.KeyboardPage, 71), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 71), perKeyLightingV2Zone: 68, controlId: 78);
    public static readonly LogitechKey Pause = new(new HidUsage(HidUsage.KeyboardPage, 72), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 72), perKeyLightingV2Zone: 69, controlId: 77);
    public static readonly LogitechKey Insert = new(new HidUsage(HidUsage.KeyboardPage, 73), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 73), perKeyLightingV2Zone: 70, controlId: 278);
    public static readonly LogitechKey Home = new(new HidUsage(HidUsage.KeyboardPage, 74), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 74), perKeyLightingV2Zone: 71, controlId: 280);
    public static readonly LogitechKey PageUp = new(new HidUsage(HidUsage.KeyboardPage, 75), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 75), perKeyLightingV2Zone: 72, controlId: 282);
    public static readonly LogitechKey Delete = new(new HidUsage(HidUsage.KeyboardPage, 76), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 76), perKeyLightingV2Zone: 73, controlId: 279); // HID usage name: "Delete Forward".
    public static readonly LogitechKey End = new(new HidUsage(HidUsage.KeyboardPage, 77), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 77), perKeyLightingV2Zone: 74, controlId: 281);
    public static readonly LogitechKey PageDown = new(new HidUsage(HidUsage.KeyboardPage, 78), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 78), perKeyLightingV2Zone: 75, controlId: 283);
    public static readonly LogitechKey RightArrow = new(new HidUsage(HidUsage.KeyboardPage, 79), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 79), perKeyLightingV2Zone: 76, controlId: 235);
    public static readonly LogitechKey LeftArrow = new(new HidUsage(HidUsage.KeyboardPage, 80), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 80), perKeyLightingV2Zone: 77, controlId: 236);
    public static readonly LogitechKey DownArrow = new(new HidUsage(HidUsage.KeyboardPage, 81), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 81), perKeyLightingV2Zone: 78, controlId: 338);
    public static readonly LogitechKey UpArrow = new(new HidUsage(HidUsage.KeyboardPage, 82), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 82), perKeyLightingV2Zone: 79, controlId: 337);
    public static readonly LogitechKey KeypadNumLock = new(new HidUsage(HidUsage.KeyboardPage, 83), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 83), perKeyLightingV2Zone: 80, controlId: 363);
    public static readonly LogitechKey KeypadDivide = new(new HidUsage(HidUsage.KeyboardPage, 84), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 84), perKeyLightingV2Zone: 81, controlId: 364);
    public static readonly LogitechKey KeypadMultiply = new(new HidUsage(HidUsage.KeyboardPage, 85), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 85), perKeyLightingV2Zone: 82, controlId: 365);
    public static readonly LogitechKey KeypadSubtract = new(new HidUsage(HidUsage.KeyboardPage, 86), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 86), perKeyLightingV2Zone: 83, controlId: 366);
    public static readonly LogitechKey KeypadAdd = new(new HidUsage(HidUsage.KeyboardPage, 87), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 87), perKeyLightingV2Zone: 84, controlId: 367);
    public static readonly LogitechKey KeypadEnter = new(new HidUsage(HidUsage.KeyboardPage, 88), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 88), perKeyLightingV2Zone: 85, controlId: 368);
    public static readonly LogitechKey Keypad1 = new(new HidUsage(HidUsage.KeyboardPage, 89), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 89), perKeyLightingV2Zone: 86, controlId: 369);
    public static readonly LogitechKey Keypad2 = new(new HidUsage(HidUsage.KeyboardPage, 90), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 90), perKeyLightingV2Zone: 87, controlId: 370);
    public static readonly LogitechKey Keypad3 = new(new HidUsage(HidUsage.KeyboardPage, 91), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 91), perKeyLightingV2Zone: 88, controlId: 371);
    public static readonly LogitechKey Keypad4 = new(new HidUsage(HidUsage.KeyboardPage, 92), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 92), perKeyLightingV2Zone: 89, controlId: 372);
    public static readonly LogitechKey Keypad5 = new(new HidUsage(HidUsage.KeyboardPage, 93), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 93), perKeyLightingV2Zone: 90, controlId: 373);
    public static readonly LogitechKey Keypad6 = new(new HidUsage(HidUsage.KeyboardPage, 94), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 94), perKeyLightingV2Zone: 91, controlId: 374);
    public static readonly LogitechKey Keypad7 = new(new HidUsage(HidUsage.KeyboardPage, 95), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 95), perKeyLightingV2Zone: 92, controlId: 375);
    public static readonly LogitechKey Keypad8 = new(new HidUsage(HidUsage.KeyboardPage, 96), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 96), perKeyLightingV2Zone: 93, controlId: 376);
    public static readonly LogitechKey Keypad9 = new(new HidUsage(HidUsage.KeyboardPage, 97), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 97), perKeyLightingV2Zone: 94, controlId: 377);
    public static readonly LogitechKey Keypad0 = new(new HidUsage(HidUsage.KeyboardPage, 98), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 98), perKeyLightingV2Zone: 95, controlId: 378);
    public static readonly LogitechKey KeypadPeriod = new(new HidUsage(HidUsage.KeyboardPage, 99), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 99), perKeyLightingV2Zone: 96, controlId: 379);
    public static readonly LogitechKey NonUsBackslash = new(new HidUsage(HidUsage.KeyboardPage, 100), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 100), perKeyLightingV2Zone: 97, controlId: 362);
    public static readonly LogitechKey Application = new(new HidUsage(HidUsage.KeyboardPage, 101), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 101), perKeyLightingV2Zone: 98, controlId: 79);

    public static readonly LogitechKey International1 = new(new HidUsage(HidUsage.KeyboardPage, 135), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 135), perKeyLightingV2Zone: 99, controlId: 380);
    public static readonly LogitechKey International2 = new(new HidUsage(HidUsage.KeyboardPage, 136), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 136), perKeyLightingV2Zone: 100, controlId: 381);
    public static readonly LogitechKey International3 = new(new HidUsage(HidUsage.KeyboardPage, 137), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 137), perKeyLightingV2Zone: 101, controlId: 382);
    public static readonly LogitechKey International4 = new(new HidUsage(HidUsage.KeyboardPage, 138), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 138), perKeyLightingV2Zone: 102, controlId: 383);
    public static readonly LogitechKey International5 = new(new HidUsage(HidUsage.KeyboardPage, 139), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 139), perKeyLightingV2Zone: 103, controlId: 384);

    public static readonly LogitechKey LeftControl = new(new HidUsage(HidUsage.KeyboardPage, 224), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 224), perKeyLightingV2Zone: 104, controlId: 271);
    public static readonly LogitechKey LeftShift = new(new HidUsage(HidUsage.KeyboardPage, 225), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 225), perKeyLightingV2Zone: 105, controlId: 270);
    public static readonly LogitechKey LeftAlt = new(new HidUsage(HidUsage.KeyboardPage, 226), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 226), perKeyLightingV2Zone: 106, controlId: 395);
    public static readonly LogitechKey LeftGui = new(new HidUsage(HidUsage.KeyboardPage, 227), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 227), perKeyLightingV2Zone: 107, controlId: 396);
    public static readonly LogitechKey RightControl = new(new HidUsage(HidUsage.KeyboardPage, 228), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 228), perKeyLightingV2Zone: 108, controlId: 276);
    public static readonly LogitechKey RightShift = new(new HidUsage(HidUsage.KeyboardPage, 229), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 229), perKeyLightingV2Zone: 109, controlId: 277);
    public static readonly LogitechKey RightAlt = new(new HidUsage(HidUsage.KeyboardPage, 230), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 230), perKeyLightingV2Zone: 110, controlId: 397);
    public static readonly LogitechKey RightGui = new(new HidUsage(HidUsage.KeyboardPage, 231), new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 231), perKeyLightingV2Zone: 111);
    public static readonly LogitechKey Function = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 231), perKeyLightingV2Zone: 111, controlId: 52); // Same zones as RightGui. A layout never holds both.

    public static readonly LogitechKey ScanNextTrack = new(new HidUsage(HidUsage.ConsumerPage, 181), new HidPPPerKeyLightingZone(HidPPKeyType.Consumer, keyId: 181), perKeyLightingV2Zone: 157, controlId: 230);
    public static readonly LogitechKey ScanPreviousTrack = new(new HidUsage(HidUsage.ConsumerPage, 182), new HidPPPerKeyLightingZone(HidPPKeyType.Consumer, keyId: 182), perKeyLightingV2Zone: 158, controlId: 228);
    public static readonly LogitechKey Stop = new(new HidUsage(HidUsage.ConsumerPage, 183), new HidPPPerKeyLightingZone(HidPPKeyType.Consumer, keyId: 183), perKeyLightingV2Zone: 159);
    public static readonly LogitechKey PlayPause = new(new HidUsage(HidUsage.ConsumerPage, 205), new HidPPPerKeyLightingZone(HidPPKeyType.Consumer, keyId: 205), perKeyLightingV2Zone: 155, controlId: 229);
    public static readonly LogitechKey Mute = new(new HidUsage(HidUsage.ConsumerPage, 226), new HidPPPerKeyLightingZone(HidPPKeyType.Consumer, keyId: 226), perKeyLightingV2Zone: 156, controlId: 231);

    public static readonly LogitechKey G1 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 1), perKeyLightingV2Zone: 180, controlId: 399);
    public static readonly LogitechKey G2 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 2), perKeyLightingV2Zone: 181, controlId: 400);
    public static readonly LogitechKey G3 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 3), perKeyLightingV2Zone: 182, controlId: 401);
    public static readonly LogitechKey G4 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 4), perKeyLightingV2Zone: 183, controlId: 402);
    public static readonly LogitechKey G5 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 5), perKeyLightingV2Zone: 184, controlId: 403);
    public static readonly LogitechKey G6 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 6), perKeyLightingV2Zone: 185, controlId: 404);
    public static readonly LogitechKey G7 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 7), perKeyLightingV2Zone: 186, controlId: 405);
    public static readonly LogitechKey G8 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 8), perKeyLightingV2Zone: 187, controlId: 406);
    public static readonly LogitechKey G9 = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.GKeys, keyId: 9), perKeyLightingV2Zone: 188, controlId: 407);

    public static readonly LogitechKey Logo = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Branding, keyId: 1), perKeyLightingV2Zone: 210);
    public static readonly LogitechKey Nameplate = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Branding, keyId: 2), perKeyLightingV2Zone: 211);

    public static readonly LogitechKey BrightnessIndicator = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Indicators, keyId: 1), perKeyLightingV2Zone: 153);
    public static readonly LogitechKey GameModeIndicator = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Indicators, keyId: 2), perKeyLightingV2Zone: 154);
    public static readonly LogitechKey CapsLockIndicator = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Indicators, keyId: 3), perKeyLightingV2Zone: 150);
    public static readonly LogitechKey ScrollLockIndicator = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Indicators, keyId: 4), perKeyLightingV2Zone: 151);
    public static readonly LogitechKey NumLockIndicator = new(perKeyLightingZone: new HidPPPerKeyLightingZone(HidPPKeyType.Indicators, keyId: 5), perKeyLightingV2Zone: 152);

    internal readonly record struct HidUsage(int UsagePage, int Usage)
    {
        public const int KeyboardPage = 7;
        public const int ConsumerPage = 12;
    }
}
