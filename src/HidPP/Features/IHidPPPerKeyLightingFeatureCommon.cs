using Kwerty.DviZe.Color;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPPerKeyLightingFeatureCommon : IHidPPFeature
{
    Task SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, LogitechKeyboardLayout layout, CancellationToken cancellationToken);
}
