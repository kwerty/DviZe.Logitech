using Kwerty.DviZe.Hid;
using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPDeviceContext
{
    public required int InstanceId { get; init; }

    public required int HidProductId { get; init; }

    public required string HidContainerId { get; init; }

    public required IReadOnlyDictionary<HidPPUsage, IHidDevice> HidDevices { get; init; }
}
