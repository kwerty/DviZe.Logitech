using Kwerty.DviZe.Bits;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.OnboardProfilesV2;

internal sealed class HidPPOnboardProfilesV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPOnboardProfilesV2Feature, IHidPPOnboardProfilesFeatureCommon
{
    readonly byte fxnGetSetMode = NibbleHelper.CombineNibbles(0x6, options.SoftwareId);

    public async Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetSetMode, argumentCount: 1);
            command.Arguments[0] = 0x00; // Get the mode.

            var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);

            return response.Arguments[0].IsBitSet(0) // Bit 0 = The mode (1 = Onboard).
                ? LogitechProfileMode.Onboard
                : LogitechProfileMode.Host;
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

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetSetMode, argumentCount: 1);

            // Bit 0 = Set the mode, bit 1 = The mode (1 = Onboard).
            // GHUB repeats them in bits 2 and 3 for reasons unknown.
            var isOnboard = mode == LogitechProfileMode.Onboard;
            command.Arguments[0] = byte.FromBits(true, isOnboard, true, isOnboard);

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
