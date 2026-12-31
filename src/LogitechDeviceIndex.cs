using Kwerty.DviZe.Logitech.HidPP;
using System;

namespace Kwerty.DviZe.Logitech;

internal readonly record struct LogitechDeviceIndex
{
    readonly int? deviceIndex;

    public LogitechDeviceIndex(int? deviceIndex)
    {
        if (deviceIndex.HasValue
            && (deviceIndex.Value <= 0
                || deviceIndex.Value >= HidPPConstants.RootDeviceIndex))
        {
            throw new ArgumentOutOfRangeException(nameof(deviceIndex));
        }

        this.deviceIndex = deviceIndex;
    }

    LogitechDeviceIndex(byte deviceIndex)
    {
        this.deviceIndex = deviceIndex != HidPPConstants.RootDeviceIndex ? deviceIndex : null;
    }

    public static LogitechDeviceIndex FromWireValue(byte deviceIndex) => new(deviceIndex);

    public static readonly LogitechDeviceIndex Root = new(deviceIndex: null);

    public static explicit operator int?(LogitechDeviceIndex logitechDeviceIndex) => logitechDeviceIndex.deviceIndex;

    public static explicit operator byte(LogitechDeviceIndex logitechDeviceIndex)
        => (byte)(logitechDeviceIndex.deviceIndex ?? HidPPConstants.RootDeviceIndex);
}
