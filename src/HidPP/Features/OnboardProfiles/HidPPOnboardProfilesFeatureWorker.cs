using Kwerty.DviZe.Bits;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.OnboardProfiles;

internal sealed class HidPPOnboardProfilesFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPOnboardProfilesFeature, IHidPPOnboardProfilesFeatureCommon
{
    readonly byte fxnSetOnboardMode = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnGetOnboardMode = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);

    public async Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetOnboardMode);
            var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);

            var mode = (LogitechProfileMode)response.Arguments[0]; // 1 = Onboard, 2 = Host.

            if (mode != LogitechProfileMode.Onboard
                && mode != LogitechProfileMode.Host)
            {
                throw new LogitechException(); // Bad firmware, not observed.
            }

            return mode;
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }

    public async Task SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken = default)
    {
        if (mode != LogitechProfileMode.Onboard
            && mode != LogitechProfileMode.Host)
        {
            throw new ArgumentOutOfRangeException(nameof(mode));
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetOnboardMode, argumentCount: 1);
            command.Arguments[0] = (byte)mode; // 1 = Onboard, 2 = Host.

            _ = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }
}
