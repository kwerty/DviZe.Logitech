using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPDisableKeysFeatureCommon : IHidPPFeature
{
    bool CanDisableKey(LogitechKey key, LogitechKeyboardLayout layout);

    Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, LogitechKeyboardLayout layout, CancellationToken cancellationToken);
}
