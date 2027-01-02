# Supported Devices

These are the devices DviZe.Logitech can enumerate and communicate with, whether plugged in, on bluetooth or behind a receiver.

Supported features vary by device:

- 🔋 **Battery reporting:** battery level and charging events. Where a device only reports a voltage, a model-specific discharge curve turns it into a percentage.
- **RGB lighting:** the device's built-in effects, including Logitech's signature effects, with full support for effect synchronization across different devices.
- **Power saving:** put your device to sleep 💤 when it's inactive, and be notified when it wakes back up.
- **Per-key lighting:** on keyboards, full control over the color of every single key.
- **Keyboard layouts:** a 2D matrix of the keys, matched to the physical layout of each model and region, enabling animations that sweep, spread or draw.
- **Disabling keys:** hardware-level key blocking, for keyboards with Game Mode and some office keyboards.

All Logitech devices use the same HID vendor ID, `0x046D`.

## Receivers

The library handles communication with the receiver on your behalf, so a wireless mouse or keyboard shows up just like a wired one. Pretty much every Logitech receiver is covered.

| Device | HID++ | USB PID
| :-- | :-: | :--
| Lightspeed Receiver | 1.0 | `0xC539`, `0xC53A`, `0xC53D`, `0xC53F`, `0xC541`, `0xC543`, `0xC545`, `0xC547`, `0xC54D`
| Lightspeed Receiver | 2.0 | `0xC54F`
| Bolt Receiver | 1.0 | `0xC548`
| Nano Receiver | 1.0 | `0xC52F`, `0xC534`
| Unifying Receiver | 1.0 | `0xC52B`, `0xC53B`, `0xC53E`, `0xC540`

## Keyboards

RGB keyboards are the primary focus of this project, so their lighting support is comprehensive.

| Device | RGB Effects | Per-key Lighting | Intl. Support\* | USB PID | Wireless PID | Bluetooth PID | Class
| :-- | :-: | :-: | :-: | :-: | :-: | :-: | :-:
| Alto Keys K75M | · | · | · | · | · | `0xB396` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechAltoKeysK75mKeyboard">](../src/Devices/Keyboards/LogitechAltoKeysK75mKeyboard.cs)
| Alto Keys K98M | · | · | · | · | · | `0xB38E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechAltoKeysK98mKeyboard">](../src/Devices/Keyboards/LogitechAltoKeysK98mKeyboard.cs)
| Alto Keys K98M Plus | · | · | · | `0xC36D`<br>`0xC378` | · | `0xB3A1`<br>`0xB3AC` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechAltoKeysK98mPlusKeyboard">](../src/Devices/Keyboards/LogitechAltoKeysK98mPlusKeyboard.cs)
| Alto Keys K98S Plus | · | · | · | `0xC367` | · | `0xB3A0` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechAltoKeysK98sPlusKeyboard">](../src/Devices/Keyboards/LogitechAltoKeysK98sPlusKeyboard.cs)
| Casa Keys | · | · | · | · | · | `0xB371` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechCasaKeysKeyboard">](../src/Devices/Keyboards/LogitechCasaKeysKeyboard.cs)
| Craft | · | · | · | · | `0x4066` | `0xB350` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechCraftKeyboard">](../src/Devices/Keyboards/LogitechCraftKeyboard.cs)
| Ergo K860 | · | · | · | · | `0x4088` | `0xB359` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechErgoK860Keyboard">](../src/Devices/Keyboards/LogitechErgoK860Keyboard.cs)
| Ergo K860 for Business | · | · | · | · | · | `0xB364` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechErgoK860Keyboard">](../src/Devices/Keyboards/LogitechErgoK860Keyboard.cs)
| Flip Folio | · | · | · | · | · | `0xB398`<br>`0xB399` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechFlipFolioKeyboard">](../src/Devices/Keyboards/LogitechFlipFolioKeyboard.cs)
| G213 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | · | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC336` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG213Keyboard">](../src/Devices/Keyboards/LogitechG213Keyboard.cs)
| G310 | Monochrome | · | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC32D` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG310Keyboard">](../src/Devices/Keyboards/LogitechG310Keyboard.cs)
| G316 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | US only | `0xC366` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG316Keyboard">](../src/Devices/Keyboards/LogitechG316Keyboard.cs)
| G316 X\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | US only | `0xC361` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG316XKeyboard">](../src/Devices/Keyboards/LogitechG316XKeyboard.cs)
| G316 X 75\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC36A` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG316X75Keyboard">](../src/Devices/Keyboards/LogitechG316X75Keyboard.cs)
| G316 X 98\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC36B` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG316X98Keyboard">](../src/Devices/Keyboards/LogitechG316X98Keyboard.cs)
| G316 X Rapid Arena Edition\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | US only | `0xC375` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG316XRapidArenaEditionKeyboard">](../src/Devices/Keyboards/LogitechG316XRapidArenaEditionKeyboard.cs)
| G410 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC330` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG410Keyboard">](../src/Devices/Keyboards/LogitechG410Keyboard.cs)
| G413 | Monochrome | · | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33A` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG413Keyboard">](../src/Devices/Keyboards/LogitechG413Keyboard.cs)
| G512 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33C` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG513Keyboard">](../src/Devices/Keyboards/LogitechG513Keyboard.cs)
| G512 SE | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC342` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG512SeKeyboard">](../src/Devices/Keyboards/LogitechG512SeKeyboard.cs)
| G512 X 75\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC35F` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG512X75Keyboard">](../src/Devices/Keyboards/LogitechG512X75Keyboard.cs)
| G512 X 98\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC360` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG512X98Keyboard">](../src/Devices/Keyboards/LogitechG512X98Keyboard.cs)
| G513 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33C` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG513Keyboard">](../src/Devices/Keyboards/LogitechG513Keyboard.cs)
| G515 Lightspeed TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC355` | `0x40B4` | `0xB389` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG515LightspeedTklKeyboard">](../src/Devices/Keyboards/LogitechG515LightspeedTklKeyboard.cs)
| G515 Rapid TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC363` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG515RapidTklKeyboard">](../src/Devices/Keyboards/LogitechG515RapidTklKeyboard.cs)
| G515 TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC358` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG515TklKeyboard">](../src/Devices/Keyboards/LogitechG515TklKeyboard.cs)
| G517 Lightspeed TKL<br><sub>G517</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | · | US only | `0xC35A` | `0x40B9` | `0xB390` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG517LightspeedTklKeyboard">](../src/Devices/Keyboards/LogitechG517LightspeedTklKeyboard.cs)
| G610 | Monochrome | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC333`<br>`0xC338` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG610Keyboard">](../src/Devices/Keyboards/LogitechG610Keyboard.cs)
| G613 | · | · | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | · | `0x4065` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG613Keyboard">](../src/Devices/Keyboards/LogitechG613Keyboard.cs)
| G713\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC348` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG713Keyboard">](../src/Devices/Keyboards/LogitechG713Keyboard.cs)
| G715\*\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC347` | `0x40A2` | `0xB368` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG715Keyboard">](../src/Devices/Keyboards/LogitechG715Keyboard.cs)
| G810 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC331`<br>`0xC337` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG810Keyboard">](../src/Devices/Keyboards/LogitechG810Keyboard.cs)
| G813 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33F` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG815Keyboard">](../src/Devices/Keyboards/LogitechG815Keyboard.cs)
| G815 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33F` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG815Keyboard">](../src/Devices/Keyboards/LogitechG815Keyboard.cs)
| G910 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC32B`<br>`0xC335` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG910Keyboard">](../src/Devices/Keyboards/LogitechG910Keyboard.cs)
| G913 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33E` | `0x407C` | `0xB354` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915Keyboard">](../src/Devices/Keyboards/LogitechG915Keyboard.cs)
| G913 TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC343` | `0x408E` | `0xB35F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915TklKeyboard">](../src/Devices/Keyboards/LogitechG915TklKeyboard.cs)
| G915 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC33E` | `0x407C` | `0xB354` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915Keyboard">](../src/Devices/Keyboards/LogitechG915Keyboard.cs)
| G915 TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC343` | `0x408E` | `0xB35F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915TklKeyboard">](../src/Devices/Keyboards/LogitechG915TklKeyboard.cs)
| G915 X | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC359` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915XKeyboard">](../src/Devices/Keyboards/LogitechG915XKeyboard.cs)
| G915 X Lightspeed | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC356` | `0x40B5` | `0xB38A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915XLightspeedKeyboard">](../src/Devices/Keyboards/LogitechG915XLightspeedKeyboard.cs)
| G915 X Lightspeed TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC357` | `0x40B6` | `0xB38B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG915XLightspeedTklKeyboard">](../src/Devices/Keyboards/LogitechG915XLightspeedTklKeyboard.cs)
| K330 | · | · | · | · | `0x4016` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK330Keyboard">](../src/Devices/Keyboards/LogitechK330Keyboard.cs)
| K370 for Business | · | · | · | · | · | `0xB37F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK370ForBusinessKeyboard">](../src/Devices/Keyboards/LogitechK370ForBusinessKeyboard.cs)
| K370s<br><sub>K375s</sub> | · | · | · | · | `0x4061` | `0xB34C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK370sKeyboard">](../src/Devices/Keyboards/LogitechK370sKeyboard.cs)
| K380 | · | · | · | · | · | `0xB342` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK380Keyboard">](../src/Devices/Keyboards/LogitechK380Keyboard.cs)
| K380 for Mac | · | · | · | · | · | `0xB362` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK380ForMacKeyboard">](../src/Devices/Keyboards/LogitechK380ForMacKeyboard.cs)
| K400 | · | · | · | · | `0x4024` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechStandardKeyboard">](../src/Devices/LogitechStandardKeyboard.cs)
| K400 Plus | · | · | · | · | `0x404D` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK400PlusKeyboard">](../src/Devices/Keyboards/LogitechK400PlusKeyboard.cs)
| K400 Professional | · | · | · | · | `0x4068` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK400ProfessionalKeyboard">](../src/Devices/Keyboards/LogitechK400ProfessionalKeyboard.cs)
| K470 | · | · | · | · | `0x4075` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK470Keyboard">](../src/Devices/Keyboards/LogitechK470Keyboard.cs)
| K480 | · | · | · | · | · | `0xB330`<br>`0xB33C`<br>`0xB33D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK480Keyboard">](../src/Devices/Keyboards/LogitechK480Keyboard.cs)
| K540<br><sub>K545</sub> | · | · | · | · | `0x4076` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK540Keyboard">](../src/Devices/Keyboards/LogitechK540Keyboard.cs)
| K540e | · | · | · | · | `0x4077` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK540eKeyboard">](../src/Devices/Keyboards/LogitechK540eKeyboard.cs)
| K580<br><sub>K585</sub> | · | · | · | · | `0x4089` | `0xB35A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK580Keyboard">](../src/Devices/Keyboards/LogitechK580Keyboard.cs)
| K600 TV | · | · | · | · | `0x4078` | `0xB353` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK600TvKeyboard">](../src/Devices/Keyboards/LogitechK600TvKeyboard.cs)
| K750 | · | · | · | · | `0x400F` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK750Keyboard">](../src/Devices/Keyboards/LogitechK750Keyboard.cs)
| K780 | · | · | · | · | `0x405B` | `0xB33B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK780Keyboard">](../src/Devices/Keyboards/LogitechK780Keyboard.cs)
| K800 | · | · | · | · | `0x2010` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK800Keyboard">](../src/Devices/Keyboards/LogitechK800Keyboard.cs)
| K800 Gen 2 | · | · | · | · | `0x406E` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK800Gen2Keyboard">](../src/Devices/Keyboards/LogitechK800Gen2Keyboard.cs)
| K828 Mechanical Illuminated | · | · | · | `0xC36C` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK828MechanicalIlluminatedKeyboard">](../src/Devices/Keyboards/LogitechK828MechanicalIlluminatedKeyboard.cs)
| K830 | · | · | · | · | `0x4032`<br>`0x404C` | `0xB335` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK830Keyboard">](../src/Devices/Keyboards/LogitechK830Keyboard.cs)
| K840 | · | · | · | `0xC33B` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK840Keyboard">](../src/Devices/Keyboards/LogitechK840Keyboard.cs)
| K850 | · | · | · | · | `0x4062` | `0xB34D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechK850Keyboard">](../src/Devices/Keyboards/LogitechK850Keyboard.cs)
| Keys-To-Go 2 | · | · | · | · | · | `0xB38C`<br>`0xB38D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechKeysToGo2Keyboard">](../src/Devices/Keyboards/LogitechKeysToGo2Keyboard.cs)
| MX Keys | · | · | · | · | `0x408A` | `0xB35B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysKeyboard">](../src/Devices/Keyboards/LogitechMxKeysKeyboard.cs)
| MX Keys for Business | · | · | · | · | · | `0xB363` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysKeyboard">](../src/Devices/Keyboards/LogitechMxKeysKeyboard.cs)
| MX Keys for Mac | · | · | · | · | `0x4092` | `0xB361` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysForMacKeyboard">](../src/Devices/Keyboards/LogitechMxKeysForMacKeyboard.cs)
| MX Keys Mini | · | · | · | · | · | `0xB369` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysMiniKeyboard">](../src/Devices/Keyboards/LogitechMxKeysMiniKeyboard.cs)
| MX Keys Mini for Business | · | · | · | · | · | `0xB36E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysMiniKeyboard">](../src/Devices/Keyboards/LogitechMxKeysMiniKeyboard.cs)
| MX Keys Mini for Mac | · | · | · | · | · | `0xB36A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysMiniForMacKeyboard">](../src/Devices/Keyboards/LogitechMxKeysMiniForMacKeyboard.cs)
| MX Keys S | · | · | · | · | · | `0xB378` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysSKeyboard">](../src/Devices/Keyboards/LogitechMxKeysSKeyboard.cs)
| MX Keys S for Business | · | · | · | · | · | `0xB380` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysSKeyboard">](../src/Devices/Keyboards/LogitechMxKeysSKeyboard.cs)
| MX Keys S for Mac | · | · | · | · | · | `0xB37C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxKeysSForMacKeyboard">](../src/Devices/Keyboards/LogitechMxKeysSForMacKeyboard.cs)
| MX Mechanical | · | · | · | · | · | `0xB366` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMechanicalKeyboard">](../src/Devices/Keyboards/LogitechMxMechanicalKeyboard.cs)
| MX Mechanical Mini | · | · | · | · | · | `0xB367` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMechanicalMiniKeyboard">](../src/Devices/Keyboards/LogitechMxMechanicalMiniKeyboard.cs)
| MX Mechanical Mini for Mac | · | · | · | · | · | `0xB36D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMechanicalMiniForMacKeyboard">](../src/Devices/Keyboards/LogitechMxMechanicalMiniForMacKeyboard.cs)
| Pebble Keys 2 K380s | · | · | · | · | · | `0xB377` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPebbleKeys2K380sKeyboard">](../src/Devices/Keyboards/LogitechPebbleKeys2K380sKeyboard.cs)
| Pebble Keys 2 K390 for Mac | · | · | · | · | · | `0xB379` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPebbleKeys2K390ForMacKeyboard">](../src/Devices/Keyboards/LogitechPebbleKeys2K390ForMacKeyboard.cs)
| POP Icon Keys | · | · | · | · | · | `0xB38F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPopIconKeysKeyboard">](../src/Devices/Keyboards/LogitechPopIconKeysKeyboard.cs)
| POP Keys | · | · | · | · | · | `0xB365` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPopKeysKeyboard">](../src/Devices/Keyboards/LogitechPopKeysKeyboard.cs)
| Pop-Up Keys for Business | · | · | · | · | · | `0xB374` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPopUpKeysForBusinessKeyboard">](../src/Devices/Keyboards/LogitechPopUpKeysForBusinessKeyboard.cs)
| PRO Keyboard<br><sub>PRO K/DA, PRO LOL</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC339` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProKeyboard">](../src/Devices/Keyboards/LogitechProKeyboard.cs)
| PRO X 60 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC351` | `0x40AF` | `0xB37B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProX60Keyboard">](../src/Devices/Keyboards/LogitechProX60Keyboard.cs)
| PRO X TKL | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC352` | `0x40B0` | `0xB382` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXTklKeyboard">](../src/Devices/Keyboards/LogitechProXTklKeyboard.cs)
| PRO X TKL Rapid | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC35B` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXTklRapidKeyboard">](../src/Devices/Keyboards/LogitechProXTklRapidKeyboard.cs)
| PRO X2 Rapid | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC364` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProX2RapidKeyboard">](../src/Devices/Keyboards/LogitechProX2RapidKeyboard.cs)
| Signature Comfort Plus K880 | · | · | · | · | · | `0xB39C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureComfortPlusK880Keyboard">](../src/Devices/Keyboards/LogitechSignatureComfortPlusK880Keyboard.cs)
| Signature Comfort Plus K880 for Business | · | · | · | · | · | `0xB39D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureComfortPlusK880Keyboard">](../src/Devices/Keyboards/LogitechSignatureComfortPlusK880Keyboard.cs)
| Signature K650 | · | · | · | · | · | `0xB36F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureK650Keyboard">](../src/Devices/Keyboards/LogitechSignatureK650Keyboard.cs)
| Signature K650 for Business | · | · | · | · | · | `0xB370` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureK650Keyboard">](../src/Devices/Keyboards/LogitechSignatureK650Keyboard.cs)
| Signature K855 | · | · | · | · | · | `0xB372` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureK855Keyboard">](../src/Devices/Keyboards/LogitechSignatureK855Keyboard.cs)
| Signature K865 | · | · | · | · | · | `0xB381` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureK865Keyboard">](../src/Devices/Keyboards/LogitechSignatureK865Keyboard.cs)
| Signature Mechanical K848 | · | · | · | `0xC362` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureMechanicalK848Keyboard">](../src/Devices/Keyboards/LogitechSignatureMechanicalK848Keyboard.cs)
| Signature Mechanical K868 | · | · | · | `0xC35E` | · | `0xB39A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureMechanicalK868Keyboard">](../src/Devices/Keyboards/LogitechSignatureMechanicalK868Keyboard.cs)
| Signature Mechanical K868S | · | · | · | `0xC36F` | · | `0xB3A4` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureMechanicalK868sKeyboard">](../src/Devices/Keyboards/LogitechSignatureMechanicalK868sKeyboard.cs)
| Signature Slim K950 | · | · | · | · | · | `0xB386` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimK950Keyboard">](../src/Devices/Keyboards/LogitechSignatureSlimK950Keyboard.cs)
| Signature Slim K950 for Business<br><sub>Signature Slim K950 for Business Copilot Edition</sub> | · | · | · | · | · | `0xB388`<br>`0xB395` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimK950Keyboard">](../src/Devices/Keyboards/LogitechSignatureSlimK950Keyboard.cs)
| Signature Slim Solar+ K980 | · | · | · | · | · | `0xB391` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimSolarK980Keyboard">](../src/Devices/Keyboards/LogitechSignatureSlimSolarK980Keyboard.cs)
| Signature Slim Solar+ K980 for Business | · | · | · | · | · | `0xB394` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimSolarK980Keyboard">](../src/Devices/Keyboards/LogitechSignatureSlimSolarK980Keyboard.cs)
| Signature Slim Solar+ K980 for Mac | · | · | · | · | · | `0xB392` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimSolarK980ForMacKeyboard">](../src/Devices/Keyboards/LogitechSignatureSlimSolarK980ForMacKeyboard.cs)
| Signature Slim Wired K620 for Business | · | · | · | `0xC35D` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureSlimWiredK620ForBusinessKeyboard">](../src/Devices/Keyboards/LogitechSignatureSlimWiredK620ForBusinessKeyboard.cs)
| Wave Keys<br><sub>Wave Keys MK 670 Combo</sub> | · | · | · | · | · | `0xB383` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechWaveKeysKeyboard">](../src/Devices/Keyboards/LogitechWaveKeysKeyboard.cs)
| Wave Keys for Business | · | · | · | · | · | `0xB384` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechWaveKeysKeyboard">](../src/Devices/Keyboards/LogitechWaveKeysKeyboard.cs)
| Wave Keys for Mac | · | · | · | · | · | `0xB385` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechWaveKeysForMacKeyboard">](../src/Devices/Keyboards/LogitechWaveKeysForMacKeyboard.cs)

\* A checkmark under *Intl. Support* means all of the keyboard's regional layouts are covered.\
\*\* A handful of keyboards have an additional LED strip which may be left dark when per-key lighting is applied.

## Mice, trackballs and touchpads

| Type | Device | RGB Lighting | USB PID | Wireless PID | Bluetooth PID | Class
| :-- | :-- | :-: | :-: | :-: | :-: | :-:
| Mouse | G102 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC084` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG102Mouse">](../src/Devices/Mice/LogitechG102Mouse.cs)
| Mouse | G102 Lightsync\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC092`<br>`0xC09D` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG203LightsyncMouse">](../src/Devices/Mice/LogitechG203LightsyncMouse.cs)
| Mouse | G103 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC084` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG102Mouse">](../src/Devices/Mice/LogitechG102Mouse.cs)
| Mouse | G203 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC084` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG102Mouse">](../src/Devices/Mice/LogitechG102Mouse.cs)
| Mouse | G203 Lightsync\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC092`<br>`0xC09D` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG203LightsyncMouse">](../src/Devices/Mice/LogitechG203LightsyncMouse.cs)
| Mouse | G302 | Monochrome | `0xC07F` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG302Mouse">](../src/Devices/Mice/LogitechG302Mouse.cs)
| Mouse | G303 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC080` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG303Mouse">](../src/Devices/Mice/LogitechG303Mouse.cs)
| Mouse | G303 Shroud Edition | · | `0xC097` | `0x409E` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG303ShroudEditionMouse">](../src/Devices/Mice/LogitechG303ShroudEditionMouse.cs)
| Mouse | G304<br><sub>G304 K/DA, G304 SE</sub> | · | · | `0x4074` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG305Mouse">](../src/Devices/Mice/LogitechG305Mouse.cs)
| Mouse | G304 X Lightspeed | · | `0xC0A7` | `0x40BC` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG304XLightspeedMouse">](../src/Devices/Mice/LogitechG304XLightspeedMouse.cs)
| Mouse | G304 X Superlight | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC0A4` | `0x40BB` | `0xB046` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG305XSuperlightMouse">](../src/Devices/Mice/LogitechG305XSuperlightMouse.cs)
| Mouse | G305<br><sub>G305 K/DA, G305 SE</sub> | · | · | `0x4074` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG305Mouse">](../src/Devices/Mice/LogitechG305Mouse.cs)
| Mouse | G305 X Lightspeed | · | `0xC0A7` | `0x40BC` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG304XLightspeedMouse">](../src/Devices/Mice/LogitechG304XLightspeedMouse.cs)
| Mouse | G305 X Superlight | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC0A4` | `0x40BB` | `0xB046` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG305XSuperlightMouse">](../src/Devices/Mice/LogitechG305XSuperlightMouse.cs)
| Mouse | G309 Lightspeed<br><sub>G309</sub> | · | · | `0x40B1` | `0xB03C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG309LightspeedMouse">](../src/Devices/Mice/LogitechG309LightspeedMouse.cs)
| Mouse | G402 | Monochrome | `0xC07E` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG402Mouse">](../src/Devices/Mice/LogitechG402Mouse.cs)
| Mouse | G403 Hero | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC08F` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG403HeroMouse">](../src/Devices/Mice/LogitechG403HeroMouse.cs)
| Mouse | G403 Prodigy | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC083` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG403ProdigyMouse">](../src/Devices/Mice/LogitechG403ProdigyMouse.cs)
| Mouse | G403 Prodigy Wireless | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC082` | `0x405D` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG403ProdigyWirelessMouse">](../src/Devices/Mice/LogitechG403ProdigyWirelessMouse.cs)
| Mouse | G500 | · | `0xC068` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechStandardDevice">](../src/Devices/LogitechStandardDevice.cs)
| Mouse | G502 Hero<br><sub>G502 Hero LOL, G502 Hero K/DA</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC08B` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502HeroMouse">](../src/Devices/Mice/LogitechG502HeroMouse.cs)
| Mouse | G502 Lightspeed | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC08D` | `0x407F` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502LightspeedMouse">](../src/Devices/Mice/LogitechG502LightspeedMouse.cs)
| Mouse | G502 Proteus Core | Monochrome | `0xC07D` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502ProteusCoreMouse">](../src/Devices/Mice/LogitechG502ProteusCoreMouse.cs)
| Mouse | G502 Proteus Spectrum | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC332` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502ProteusSpectrumMouse">](../src/Devices/Mice/LogitechG502ProteusSpectrumMouse.cs)
| Mouse | G502 X | · | `0xC099` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502XMouse">](../src/Devices/Mice/LogitechG502XMouse.cs)
| Mouse | G502 X Lightspeed | · | `0xC098` | `0x409F` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502XLightspeedMouse">](../src/Devices/Mice/LogitechG502XLightspeedMouse.cs)
| Mouse | G502 X Plus\*<br><sub>G502 X Plus 10 Year Edition, G502 X Plus Millennium Falcon</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC095`<br>`0xC09E` | `0x4099`<br>`0x40B2` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG502XPlusMouse">](../src/Devices/Mice/LogitechG502XPlusMouse.cs)
| Mouse | G603 | · | · | `0x406C` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG603Mouse">](../src/Devices/Mice/LogitechG603Mouse.cs)
| Mouse | G604 Lightspeed | · | · | `0x4085` | `0xB024` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG604LightspeedMouse">](../src/Devices/Mice/LogitechG604LightspeedMouse.cs)
| Mouse | G703 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC087` | `0x4070` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG703Mouse">](../src/Devices/Mice/LogitechG703Mouse.cs)
| Mouse | G703 Lightspeed | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC090` | `0x4086` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG703LightspeedMouse">](../src/Devices/Mice/LogitechG703LightspeedMouse.cs)
| Mouse | G705\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC096` | `0x409D` | `0xB02E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG705Mouse">](../src/Devices/Mice/LogitechG705Mouse.cs)
| Mouse | G900 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC081` | `0x4053` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG900Mouse">](../src/Devices/Mice/LogitechG900Mouse.cs)
| Mouse | G903 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC086` | `0x4067` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG903Mouse">](../src/Devices/Mice/LogitechG903Mouse.cs)
| Mouse | G903 Lightspeed | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC091` | `0x4087` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG903LightspeedMouse">](../src/Devices/Mice/LogitechG903LightspeedMouse.cs)
| Mouse | Lift<br><sub>Lift Left, Lift for Mac</sub> | · | · | · | `0xB031` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechLiftMouse">](../src/Devices/Mice/LogitechLiftMouse.cs)
| Mouse | Lift for Business<br><sub>Lift for Business Left</sub> | · | · | · | `0xB033` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechLiftMouse">](../src/Devices/Mice/LogitechLiftMouse.cs)
| Mouse | M185<br><sub>M225, M235, M310, M220</sub> | · | · | `0x4008`<br>`0x4055`<br>`0x4091` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM185Mouse">](../src/Devices/Mice/LogitechM185Mouse.cs)
| Mouse | M187 | · | · | `0x4019` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM187Mouse">](../src/Devices/Mice/LogitechM187Mouse.cs)
| Mouse | M187 Gen 2<br><sub>M185</sub> | · | · | `0x4054` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM187Gen2Mouse">](../src/Devices/Mice/LogitechM187Gen2Mouse.cs)
| Mouse | M240 Silent | · | · | · | `0xB03A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM240SilentMouse">](../src/Devices/Mice/LogitechM240SilentMouse.cs)
| Mouse | M240 Silent for Business | · | · | · | `0xB03B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM240SilentMouse">](../src/Devices/Mice/LogitechM240SilentMouse.cs)
| Mouse | M275<br><sub>M280, M320, M330, M331</sub> | · | · | `0x4040`<br>`0x4057`<br>`0x4058` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM275Mouse">](../src/Devices/Mice/LogitechM275Mouse.cs)
| Mouse | M310 | · | · | `0x1024` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM310Mouse">](../src/Devices/Mice/LogitechM310Mouse.cs)
| Mouse | M315<br><sub>M235</sub> | · | · | `0x4009` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM315Mouse">](../src/Devices/Mice/LogitechM315Mouse.cs)
| Mouse | M325 | · | · | `0x400A`<br>`0x4094` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM325Mouse">](../src/Devices/Mice/LogitechM325Mouse.cs)
| Mouse | M335 | · | · | `0x4050` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM335Mouse">](../src/Devices/Mice/LogitechM335Mouse.cs)
| Mouse | M336<br><sub>M337, M535</sub> | · | · | · | `0xB014`<br>`0xB016` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM336Mouse">](../src/Devices/Mice/LogitechM336Mouse.cs)
| Mouse | M500s | · | `0xC093` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM500sMouse">](../src/Devices/Mice/LogitechM500sMouse.cs)
| Mouse | M505 | · | · | `0x101D` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM505Mouse">](../src/Devices/Mice/LogitechM505Mouse.cs)
| Mouse | M510 | · | · | `0x1025` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM510Mouse">](../src/Devices/Mice/LogitechM510Mouse.cs)
| Mouse | M510 Gen 2 | · | · | `0x4051` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM510Gen2Mouse">](../src/Devices/Mice/LogitechM510Gen2Mouse.cs)
| Mouse | M545<br><sub>M546</sub> | · | · | `0x4052` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM545Mouse">](../src/Devices/Mice/LogitechM545Mouse.cs)
| Mouse | M585<br><sub>M590</sub> | · | · | `0x406B` | `0xB01B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM585Mouse">](../src/Devices/Mice/LogitechM585Mouse.cs)
| Mouse | M705 | · | · | `0x101B` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM705Mouse">](../src/Devices/Mice/LogitechM705Mouse.cs)
| Mouse | M705 Gen 2 | · | · | `0x406D` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM705Gen2Mouse">](../src/Devices/Mice/LogitechM705Gen2Mouse.cs)
| Mouse | M720 Triathlon | · | · | `0x405E` | `0xB015` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM720TriathlonMouse">](../src/Devices/Mice/LogitechM720TriathlonMouse.cs)
| Mouse | Mobi Fold | · | · | · | `0xB045` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMobiFoldMouse">](../src/Devices/Mice/LogitechMobiFoldMouse.cs)
| Mouse | Mobi Fold for Business | · | · | · | `0xB047` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMobiFoldMouse">](../src/Devices/Mice/LogitechMobiFoldMouse.cs)
| Mouse | MX Anywhere | · | · | `0x1017` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhereMouse">](../src/Devices/Mice/LogitechMxAnywhereMouse.cs)
| Mouse | MX Anywhere 2 | · | · | `0x404A`<br>`0x4063`<br>`0x4072` | `0xB013`<br>`0xB018`<br>`0xB01F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere2Mouse">](../src/Devices/Mice/LogitechMxAnywhere2Mouse.cs)
| Mouse | MX Anywhere 2S | · | · | `0x406A` | `0xB01A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere2sMouse">](../src/Devices/Mice/LogitechMxAnywhere2sMouse.cs)
| Mouse | MX Anywhere 3<br><sub>MX Anywhere 3 for Mac</sub> | · | · | `0x4090` | `0xB025` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere3Mouse">](../src/Devices/Mice/LogitechMxAnywhere3Mouse.cs)
| Mouse | MX Anywhere 3 for Business | · | · | · | `0xB02D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere3Mouse">](../src/Devices/Mice/LogitechMxAnywhere3Mouse.cs)
| Mouse | MX Anywhere 3S | · | · | · | `0xB037` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere3sMouse">](../src/Devices/Mice/LogitechMxAnywhere3sMouse.cs)
| Mouse | MX Anywhere 3S for Business | · | · | · | `0xB038` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxAnywhere3sMouse">](../src/Devices/Mice/LogitechMxAnywhere3sMouse.cs)
| Mouse | MX Master | · | · | `0x4041`<br>`0x4060`<br>`0x4071` | `0xB012`<br>`0xB017`<br>`0xB01E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMasterMouse">](../src/Devices/Mice/LogitechMxMasterMouse.cs)
| Mouse | MX Master 2S | · | · | `0x4069` | `0xB019` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster2sMouse">](../src/Devices/Mice/LogitechMxMaster2sMouse.cs)
| Mouse | MX Master 3<br><sub>MX Master 3 for Mac</sub> | · | · | `0x4082` | `0xB023` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster3Mouse">](../src/Devices/Mice/LogitechMxMaster3Mouse.cs)
| Mouse | MX Master 3 for Business | · | · | · | `0xB028` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster3Mouse">](../src/Devices/Mice/LogitechMxMaster3Mouse.cs)
| Mouse | MX Master 3S<br><sub>MX Master 3S for Mac</sub> | · | · | · | `0xB034`<br>`0xB043` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster3sMouse">](../src/Devices/Mice/LogitechMxMaster3sMouse.cs)
| Mouse | MX Master 3S for Business | · | · | · | `0xB035`<br>`0xB044` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster3sMouse">](../src/Devices/Mice/LogitechMxMaster3sMouse.cs)
| Mouse | MX Master 4 | · | · | · | `0xB042` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster4Mouse">](../src/Devices/Mice/LogitechMxMaster4Mouse.cs)
| Mouse | MX Master 4 for Business | · | · | · | `0xB048` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxMaster4Mouse">](../src/Devices/Mice/LogitechMxMaster4Mouse.cs)
| Mouse | MX Vertical | · | `0xC08A` | `0x407B` | `0xB020` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxVerticalMouse">](../src/Devices/Mice/LogitechMxVerticalMouse.cs)
| Mouse | MX518 | · | `0xC08E` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMx518Mouse">](../src/Devices/Mice/LogitechMx518Mouse.cs)
| Mouse | Pebble Mouse 2 M350s | · | · | · | `0xB036` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPebbleMouse2M350sMouse">](../src/Devices/Mice/LogitechPebbleMouse2M350sMouse.cs)
| Mouse | Pebble Up | · | · | · | `0xB04C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPebbleUpMouse">](../src/Devices/Mice/LogitechPebbleUpMouse.cs)
| Mouse | Performance MX | · | · | `0x101A` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPerformanceMxMouse">](../src/Devices/Mice/LogitechPerformanceMxMouse.cs)
| Mouse | POP Mouse | · | · | · | `0xB030`<br>`0xB05A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPopMouse">](../src/Devices/Mice/LogitechPopMouse.cs)
| Mouse | PRO 2 Lightspeed | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC09A` | `0x40A8` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPro2LightspeedMouse">](../src/Devices/Mice/LogitechPro2LightspeedMouse.cs)
| Mouse | PRO Gaming Mouse | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC085` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProGamingMouse">](../src/Devices/Mice/LogitechProGamingMouse.cs)
| Mouse | PRO Hero | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC08C` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProHeroMouse">](../src/Devices/Mice/LogitechProHeroMouse.cs)
| Mouse | PRO Wireless<br><sub>PRO Wireless LOL</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC088` | `0x4079` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProWirelessMouse">](../src/Devices/Mice/LogitechProWirelessMouse.cs)
| Mouse | PRO X Superlight | · | `0xC094` | `0x4093` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXSuperlightMouse">](../src/Devices/Mice/LogitechProXSuperlightMouse.cs)
| Mouse | PRO X Superlight 2<br><sub>PRO X Superlight 2 SE</sub> | · | `0xC09B` | `0x40A9` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXSuperlight2Mouse">](../src/Devices/Mice/LogitechProXSuperlight2Mouse.cs)
| Mouse | PRO X Superlight 2 DEX<br><sub>PRO X Superlight 2 DEX SE</sub> | · | `0xC0A0` | `0x40B8` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXSuperlight2DexMouse">](../src/Devices/Mice/LogitechProXSuperlight2DexMouse.cs)
| Mouse | PRO X Superlight 2c<br><sub>PRO X Superlight 2c SE</sub> | · | `0xC09F` | `0x40B7` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXSuperlight2cMouse">](../src/Devices/Mice/LogitechProXSuperlight2cMouse.cs)
| Mouse | PRO X1 Superstrike | · | `0xC0B7` | `0x40CD` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProX1SuperstrikeMouse">](../src/Devices/Mice/LogitechProX1SuperstrikeMouse.cs)
| Mouse | PRO X2 Superstrike | · | `0xC0A8` | `0x40BD` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProX2SuperstrikeMouse">](../src/Devices/Mice/LogitechProX2SuperstrikeMouse.cs)
| Mouse | PRO X3 Superstrike | · | `0xC0A9` | `0x40BE` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProX3SuperstrikeMouse">](../src/Devices/Mice/LogitechProX3SuperstrikeMouse.cs)
| Mouse | Signature Comfort M840 L | · | · | · | `0xB049`<br>`0xB05B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureComfortPlusM850LMouse">](../src/Devices/Mice/LogitechSignatureComfortPlusM850LMouse.cs)
| Mouse | Signature Comfort Plus M850 L | · | · | · | `0xB049`<br>`0xB05B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureComfortPlusM850LMouse">](../src/Devices/Mice/LogitechSignatureComfortPlusM850LMouse.cs)
| Mouse | Signature Comfort Plus M850 L for Business | · | · | · | `0xB04B`<br>`0xB05C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureComfortPlusM850LMouse">](../src/Devices/Mice/LogitechSignatureComfortPlusM850LMouse.cs)
| Mouse | Signature M550<br><sub>Signature M550 L</sub> | · | · | · | `0xB02B`<br>`0xB057` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureM550Mouse">](../src/Devices/Mice/LogitechSignatureM550Mouse.cs)
| Mouse | Signature M650<br><sub>Signature M650 L, Signature M650 L Left-Handed</sub> | · | · | · | `0xB02A`<br>`0xB055` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureM650Mouse">](../src/Devices/Mice/LogitechSignatureM650Mouse.cs)
| Mouse | Signature M650 for Business<br><sub>Signature M650 L for Business</sub> | · | · | · | `0xB032`<br>`0xB056` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureM650Mouse">](../src/Devices/Mice/LogitechSignatureM650Mouse.cs)
| Mouse | Signature Plus M750<br><sub>Signature Plus M750 L, Signature AI Edition M750</sub> | · | · | · | `0xB02C`<br>`0xB040`<br>`0xB058` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignaturePlusM750Mouse">](../src/Devices/Mice/LogitechSignaturePlusM750Mouse.cs)
| Mouse | Signature Plus M750 for Business<br><sub>Signature Plus M750 L for Business</sub> | · | · | · | `0xB03D`<br>`0xB059` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignaturePlusM750Mouse">](../src/Devices/Mice/LogitechSignaturePlusM750Mouse.cs)
| Mouse | Signature Wired M520 for Business<br><sub>Signature Wired M520 L for Business</sub> | · | `0xC0A2` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSignatureWiredM520ForBusinessMouse">](../src/Devices/Mice/LogitechSignatureWiredM520ForBusinessMouse.cs)
| Trackball | Ergo M575 | · | · | `0x4096` | `0xB027` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechErgoM575Trackball">](../src/Devices/Mice/LogitechErgoM575Trackball.cs)
| Trackball | Ergo M575 for Business | · | · | · | `0xB02F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechErgoM575Trackball">](../src/Devices/Mice/LogitechErgoM575Trackball.cs)
| Trackball | Ergo M575S | · | · | `0x4096` | `0xB027`<br>`0xB041` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechErgoM575Trackball">](../src/Devices/Mice/LogitechErgoM575Trackball.cs)
| Trackball | M570 | · | · | `0x1028` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechM570Trackball">](../src/Devices/Mice/LogitechM570Trackball.cs)
| Trackball | MX Ergo | · | · | `0x406F` | `0xB01D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxErgoTrackball">](../src/Devices/Mice/LogitechMxErgoTrackball.cs)
| Trackball | MX Ergo S<br><sub>MX Ergo S Plus</sub> | · | · | · | `0xB03E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxErgoSTrackball">](../src/Devices/Mice/LogitechMxErgoSTrackball.cs)
| Touchpad | Casa Touch | · | · | · | `0xBB00` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechCasaTouchTouchpad">](../src/Devices/Mice/LogitechCasaTouchTouchpad.cs)
| Touchpad | Pop-Up Touch for Business | · | · | · | `0xBB01` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPopUpTouchForBusinessTouchpad">](../src/Devices/Mice/LogitechPopUpTouchForBusinessTouchpad.cs)

\* Some mice support the per-key lighting feature for controlling individual LEDs, but this is not implemented.

## Headsets and audio

Battery reporting and RGB lighting work like on any other device, but there's nothing audio-specific (no equalizer, sidetone or microphone settings).

Wireless headsets are listed by the PID of their dongle.

If your audio device is not on this list, see [Not supported](#not-supported).

| Type | Device | RGB Lighting | USB PID | Class
| :-- | :-- | :-: | :-- | :-:
| Headset | G431 | · | `0x0A9B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG431Headset">](../src/Devices/Audio/LogitechG431Headset.cs)
| Headset | G432 | · | `0x0A9C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG432Headset">](../src/Devices/Audio/LogitechG432Headset.cs)
| Headset | G433 | · | `0x0A6D` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG433Headset">](../src/Devices/Audio/LogitechG433Headset.cs)
| Headset | G533 | · | `0x0A66` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG533Headset">](../src/Devices/Audio/LogitechG533Headset.cs)
| Headset | G535 | · | `0x0AC4` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG535Headset">](../src/Devices/Audio/LogitechG535Headset.cs)
| Headset | G633 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A5C` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG633Headset">](../src/Devices/Audio/LogitechG633Headset.cs)
| Headset | G633s | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A89` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG635Headset">](../src/Devices/Audio/LogitechG635Headset.cs)
| Headset | G635 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A89` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG635Headset">](../src/Devices/Audio/LogitechG635Headset.cs)
| Headset | G733<br><sub>G733 K/DA</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0AB5`, `0x0AFE`, `0x0B1F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG733Headset">](../src/Devices/Audio/LogitechG733Headset.cs)
| Headset | G933 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A5B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG933Headset">](../src/Devices/Audio/LogitechG933Headset.cs)
| Headset | G933s | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A87` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG935Headset">](../src/Devices/Audio/LogitechG935Headset.cs)
| Headset | G935 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A87` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG935Headset">](../src/Devices/Audio/LogitechG935Headset.cs)
| Headset | PRO Gaming Headset | · | `0x0AA7` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProGamingHeadset">](../src/Devices/Audio/LogitechProGamingHeadset.cs)
| Headset | PRO X<br><sub>PRO X LOL, PRO X SE, PRO X SE Arena Edition</sub> | · | `0x0AAA`, `0x0B4E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXHeadset">](../src/Devices/Audio/LogitechProXHeadset.cs)
| Headset | PRO X Wireless | · | `0x0ABA` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProXWirelessHeadset">](../src/Devices/Audio/LogitechProXWirelessHeadset.cs)
| Speaker | G560 | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0A78` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG560Speaker">](../src/Devices/Audio/LogitechG560Speaker.cs)
| Microphone | Yeti GX\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0AFC` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechYetiGxMicrophone">](../src/Devices/Audio/LogitechYetiGxMicrophone.cs)
| Microphone | Yeti Nano | · | `0x0AB1`, `0x0ACF` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechYetiNanoMicrophone">](../src/Devices/Audio/LogitechYetiNanoMicrophone.cs)
| Microphone | Yeti Orb | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0AD5` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechYetiOrbMicrophone">](../src/Devices/Audio/LogitechYetiOrbMicrophone.cs)
| Microphone | Yeti X<br><sub>Yeti X WoW Edition</sub> | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0x0AAF`, `0x0AC6`, `0x0AD1`, `0x0AD2` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechYetiXMicrophone">](../src/Devices/Audio/LogitechYetiXMicrophone.cs)

\* Supports the per-key lighting feature for controlling individual LEDs, but this is not implemented.

## Racing wheels

The library knows a racing wheel when it sees one, accessories included (no small feat btw), but that's about it. Actually doing something with them would be a project in and of itself. For you though, not me 😂

| Device | USB PID | Class
| :-- | :-- | :-:
| G29\* | `0xC24F` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG29Wheel">](../src/Devices/Racing/LogitechG29Wheel.cs)
| G920\* | `0xC262` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG920Wheel">](../src/Devices/Racing/LogitechG920Wheel.cs)
| G923\*<br><sub>PlayStation and Xbox versions</sub> | `0xC266`, `0xC26E` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechG923Wheel">](../src/Devices/Racing/LogitechG923Wheel.cs)
| PRO Racing Wheel | `0xC268`, `0xC272` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProRacingWheel">](../src/Devices/Racing/LogitechProRacingWheel.cs)
| RS50<br><sub>RS50 - McLaren Racing</sub> | `0xC276` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRs50Wheel">](../src/Devices/Racing/LogitechRs50Wheel.cs)

\* Only recognized in [PC mode](KnownLimitations.md#some-racing-wheels-must-first-be-switched-to-pc-mode-by-ghub).

### Racing accessories

The PRO Racing Wheel and RS50 act like a receiver: each accessory shows up as a device of its own. Those with a USB PID can also plug straight into a PC.

| Type | Device | USB PID | Class
| :-- | :-- | :-: | :-:
| Wheel Drive | PRO Wheel Drive | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProWheelDrive">](../src/Devices/Racing/LogitechProWheelDrive.cs)
| Wheel Drive | RS50 Drive | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRs50Drive">](../src/Devices/Racing/LogitechRs50Drive.cs)
| Wheel Rim | PRO Rim<br><sub>PlayStation, Xbox and PC versions</sub> | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProRim">](../src/Devices/Racing/LogitechProRim.cs)
| Wheel Rim | RS Rim<br><sub>PlayStation, Xbox and PC versions, and McLaren Racing editions</sub> | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRsRim">](../src/Devices/Racing/LogitechRsRim.cs)
| Pedals | PRO Racing Pedals | `0xC26A` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechProRacingPedals">](../src/Devices/Racing/LogitechProRacingPedals.cs)
| Pedals | RS Pedals<br><sub>RS Pedals - McLaren Racing</sub> | `0xC277` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRsPedals">](../src/Devices/Racing/LogitechRsPedals.cs)
| Shifter | RS H-Shifter | `0xC26B` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRsHShifter">](../src/Devices/Racing/LogitechRsHShifter.cs)
| Shifter | RS Shifter & Handbrake | `0xC278` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRsShifterHandbrake">](../src/Devices/Racing/LogitechRsShifterHandbrake.cs)
| Adapter | Racing Adapter | `0xC273` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechRacingAdapter">](../src/Devices/Racing/LogitechRacingAdapter.cs)

## Other devices

These don't get any device-specific functionality. The machinery is in place for you to add it though, even the obscure bits like VLP, the protocol behind the MX Creative Keypad's screens.

| Type | Device | RGB Lighting | USB PID | Wireless PID | Bluetooth PID | Class
| :-- | :-- | :-: | :-: | :-: | :-: | :-:
| Charge Pad | Powerplay | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | · | `0x405F` | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechPowerplayChargePad">](../src/Devices/Other/LogitechPowerplayChargePad.cs)
| Illumination Light | Litra Beam\* | · | `0xC901`<br>`0xC902` | · | `0xB901` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechLitraBeamLight">](../src/Devices/Other/LogitechLitraBeamLight.cs)
| Illumination Light | Litra Beam LX\* | <picture><img src="assets/tick.svg" align="absmiddle" alt="Yes"></picture> | `0xC903`<br>`0xC904` | · | `0xB903` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechLitraBeamLxLight">](../src/Devices/Other/LogitechLitraBeamLxLight.cs)
| Illumination Light | Litra Glow\* | · | `0xC900` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechLitraGlowLight">](../src/Devices/Other/LogitechLitraGlowLight.cs)
| Presenter | R500 | · | · | `0x407A` | `0xB505` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechR500Presenter">](../src/Devices/Other/LogitechR500Presenter.cs)
| Presenter | R500s | · | · | `0x407A` | `0xB505` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechR500Presenter">](../src/Devices/Other/LogitechR500Presenter.cs)
| Presenter | Spotlight | · | · | `0x405C` | `0xB503` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSpotlightPresenter">](../src/Devices/Other/LogitechSpotlightPresenter.cs)
| Presenter | Spotlight 2 | · | · | · | `0xB506` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechSpotlight2Presenter">](../src/Devices/Other/LogitechSpotlight2Presenter.cs)
| Programmable Controller | MX Creative Dialpad | · | · | · | `0xBC00` | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxCreativeDialpad">](../src/Devices/Other/LogitechMxCreativeDialpad.cs)
| Programmable Controller | MX Creative Keypad | · | `0xC354` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxCreativeKeypad">](../src/Devices/Other/LogitechMxCreativeKeypad.cs)
| Programmable Controller | MX Keypad | · | `0xC354` | · | · | [<img src="assets/link.svg" align="absmiddle" alt="LogitechMxCreativeKeypad">](../src/Devices/Other/LogitechMxCreativeKeypad.cs)

\* Support for controlling the main illumination light is not implemented. Neither is the per-key lighting feature for controlling individual LEDs on the Litra Beam LX.

## Not supported

Even if your device isn't listed, as long as it speaks HID++, it should still show up as a [`LogitechStandardDevice`](../src/Devices/LogitechStandardDevice.cs).

Devices on other protocols, such as Centurion, are not supported. At the time of writing, these include:

| Device | Protocol | USB PID
| :-- | :-- | :--
| A20 X headset | Centurion | `0x0B2E`, `0x0B35`
| A50 headset | Centurion | `0x0B1A`, `0x0B1C`
| A50 X headset | Centurion | `0x0B09`, `0x0B0B`
| G FITS earbuds | Centurion | `0x0A7B`
| G325 headset | Centurion | `0x0B21`
| G430 headset | Standard USB audio | `0x0A4D`
| G435 headset | Standard USB audio | `0x0ACB`, `0x0ADF`
| G522 headset | Centurion | `0x0B18`, `0x0B19`
| G735 headset | Centurion | `0x0AD8`
| PRO X 2 Lightspeed headset | Centurion | `0x0AF7`
| PRO X3 Lightspeed headset | Centurion | `0x0B45`
| Yeti microphone | Standard USB audio | `0x0AB7`
| Yeti 2 microphone | Centurion | `0x0B3A`, `0x0B40`, `0x0B47`
