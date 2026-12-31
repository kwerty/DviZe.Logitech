namespace Kwerty.DviZe.Logitech.HidPP;

public enum HidPPDeviceError
{
    // Legacy error codes.
    None = 0x00,
    InvalidSubId = 0x01,
    InvalidAddress = 0x02,
    InvalidValue = 0x03,
    ConnectFail = 0x04,
    TooManyDevices = 0x05,
    AlreadyExists = 0x06,
    Busy = 0x07,
    UnknownDevice = 0x08,
    ResourceError = 0x09,
    RequestUnavailable = 0x0A,
    InvalidParamValue = 0x0B,
    WrongPinCode = 0x0C,

    // Modern error codes are prefixed with 0xFF.
    // Codes 0x00 (NoError) and 0x08 (Busy) are not included since they are duplicates of legacy values.
    // HidPPCommand.MapModernErrorCode maps those codes to their legacy counterparts.
    Unknown = 0xFF00 | 0x01,
    InvalidArgument = 0xFF00 | 0x02,
    OutOfRange = 0xFF00 | 0x03,
    HWError = 0xFF00 | 0x04,
    NotAllowed = 0xFF00 | 0x05,
    InvalidFeatureIndex = 0xFF00 | 0x06,
    InvalidFunctionIndex = 0xFF00 | 0x07,
    Unsupported = 0xFF00 | 0x09,
}
