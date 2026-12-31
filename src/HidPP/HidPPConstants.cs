namespace Kwerty.DviZe.Logitech.HidPP;

internal static class HidPPConstants
{
    public const int LogitechHidVendorId = 0x046D;
    public const byte RootDeviceIndex = 0xFF;

    public const int ModernUsagePage = 0xFF43;
    public const byte ModernError = 0xFF;
    public static readonly HidPPFeatureIndex RootFeatureIndex = new(HidPPProtocol.Standard, 0x00);
    public static readonly HidPPFeatureIndex VlpRootFeatureIndex = new(HidPPProtocol.Vlp, 0x00);

    public const int LegacyUsagePage = 0xFF00;
    public const byte LegacyError = 0x8F;
    public const byte LegacyEnableNotificationsRegister = 0x00;
    public const byte LegacyConnectionStateRegister = 0x02;
    public const byte LegacyPairingInformationRegister = 0xB5;
    public static readonly HidPPFeatureIndex LegacyDeviceDisconnectedNotification = new(HidPPProtocol.Standard, 0x40);
    public static readonly HidPPFeatureIndex LegacyDeviceConnectedNotification = new(HidPPProtocol.Standard, 0x41);
    public static readonly HidPPFeatureIndex LegacySetRegisterFeature = new(HidPPProtocol.Standard, 0x80);
    public static readonly HidPPFeatureIndex LegacyGetRegisterFeature = new(HidPPProtocol.Standard, 0x81);
    public static readonly HidPPFeatureIndex LegacySetLongRegisterFeature = new(HidPPProtocol.Standard, 0x82);
    public static readonly HidPPFeatureIndex LegacyGetLongRegisterFeature = new(HidPPProtocol.Standard, 0x83);
}
