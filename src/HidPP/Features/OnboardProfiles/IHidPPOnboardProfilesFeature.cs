using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.OnboardProfiles;

public interface IHidPPOnboardProfilesFeature : IHidPPFeature
{
    /// <summary>
    /// Gets the device's profile mode.
    /// </summary>
    Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the device's profile mode.
    /// </summary>
    Task SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken = default);
}
