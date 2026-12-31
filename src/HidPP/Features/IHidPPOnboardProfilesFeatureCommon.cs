using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

internal interface IHidPPOnboardProfilesFeatureCommon : IHidPPFeature
{
    Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken);

    Task SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken);
}
