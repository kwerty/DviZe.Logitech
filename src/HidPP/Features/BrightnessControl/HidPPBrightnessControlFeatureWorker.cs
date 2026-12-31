using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BrightnessControl;

internal sealed class HidPPBrightnessControlFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPBrightnessControlFeature
{
    readonly byte fxnGetInfo = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnGetBrightness = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnSetBrightness = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly byte fxnGetIllumination = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);
    readonly byte fxnSetIllumination = NibbleHelper.CombineNibbles(0x4, options.SoftwareId);

    public int MinBrightness { get; private set; }

    public int MaxBrightness { get; private set; }

    public bool IsIlluminationSupported { get; private set; }

    public bool MayPersist { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo);
            var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

            MaxBrightness = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(0, 2));
            // Unused argument: byte 2, steps (LSB).
            IsIlluminationSupported = response.Arguments[3].IsBitSet(2);
            MayPersist = featureContext.FeatureVersion == 0 || !response.Arguments[3].IsBitSet(3); // capabilities: bit 3 = transient (v1 onwards).
            MinBrightness = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(4, 2));
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public async Task<int> GetBrightnessAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetBrightness);
            var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            return BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(0, 2));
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

    public async Task SetBrightnessAsync(int brightness, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(brightness, MinBrightness, MaxBrightness, nameof(brightness));

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetBrightness, argumentCount: 2);
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), (ushort)brightness);
            await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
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

    public async Task<bool> IsIlluminationEnabledAsync(CancellationToken cancellationToken = default)
    {
        if (!IsIlluminationSupported)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetIllumination);
            var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            return response.Arguments[0].IsBitSet(0);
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

    public async Task SetIlluminationEnabledAsync(bool enabled, CancellationToken cancellationToken = default)
    {
        if (!IsIlluminationSupported)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetIllumination, [Convert.ToByte(enabled)]);
            await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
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
