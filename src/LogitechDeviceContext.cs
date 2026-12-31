using Kwerty.DviZe.Logitech.HidPP;
using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech;

internal sealed class LogitechDeviceContext
{
    public ILogitechDevice Parent { get; init; }

    public required LogitechEnumeratorSession Session { get; init; }

    public required LogitechDeviceDescriptor Descriptor { get; init; }

    public required int InstanceId { get; init; }

    public required IHidPPDevice HidPPDevice { get; init; }

    public required int? HidPPDeviceIndex { get; init; }

    public required IReadOnlyList<IHidPPFeature> SharedFeatures { get; init; }
}
