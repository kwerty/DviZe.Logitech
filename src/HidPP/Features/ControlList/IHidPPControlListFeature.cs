using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.ControlList;

public interface IHidPPControlListFeature : IHidPPFeature
{
    /// <summary>
    /// Each key or button's index on the device, by control ID.
    /// </summary>
    IReadOnlyDictionary<int, int> ControlIndexes { get; }
}
