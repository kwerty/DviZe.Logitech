using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Resilience;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPDeviceSession : Worker
{
    readonly byte fxnPing;
    readonly HidPPDeviceContext deviceContext;
    readonly IReadOnlyDictionary<LogitechDeviceIndex, LogitechDeviceQuirks> quirks;
    readonly HidPPOptions options;
    readonly IDelayGenerator retryDelayGenerator;
    readonly ILogger logger;
    readonly HidPPDeviceLogState defaultLogState;
    readonly List<HidContext> hidContexts;
    readonly ConcurrentDictionary<LogitechDeviceIndex, IndexContext> indexContexts = [];
    readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
    Action<HidPPCommand> callbacks;

    public HidPPDeviceSession(HidPPDeviceContext deviceContext, IReadOnlyDictionary<LogitechDeviceIndex, LogitechDeviceQuirks> quirks, HidPPOptions options, ILoggerFactory loggerFactory)
    {
        fxnPing = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
        this.deviceContext = deviceContext;
        this.quirks = quirks;
        this.options = options;
        retryDelayGenerator = options.DeviceBusyRetryPolicy;
        logger = loggerFactory.CreateLogger<HidPPDeviceSession>();
        defaultLogState = new HidPPDeviceLogState
        {
            DeviceInstanceId = deviceContext.InstanceId,
            HidProductId = deviceContext.HidProductId,
            HidContainerId = deviceContext.HidContainerId,
        };
        hidContexts = deviceContext.HidDevices
            .Select(x => new HidContext(hidDevice: x.Value, usage: x.Key))
            .OrderBy(x => x.usage.ReportId) // Important: Orders by protocol, then size.
            .ToList();
    }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        try
        {
            try
            {
                await Parallel.ForEachAsync(hidContexts, startingContext.CancellationToken, async (ctx, ct) =>
                {
                    ctx.stream = await ctx.hidDevice.GetStreamAsync(options.HidHandleOptions, ct).ConfigureAwait(false);
                }).ConfigureAwait(false);
            }
            catch
            {
                foreach (var hidContext in hidContexts)
                {
                    hidContext.stream?.Dispose();
                }
                throw;
            }
        }
        catch (HidException ex)
        {
            throw new LogitechException(innerException: ex);
        }

        foreach (var hidContext in hidContexts.Where(c => !c.usage.isWriteOnly))
        {
            hidContext.backgroundTask = startingContext.Completed.ContinueWith(_ => ReadStreamAsync(hidContext),
                CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
        }

        logger.LogDebug(defaultLogState, static (_, _) => "Session started.");
    }

    protected override async Task OnStoppingAsync()
    {
        await Parallel.ForEachAsync(hidContexts, static async (ctx, _) =>
        {
            await ctx.backgroundTask.ConfigureAwait(false);
            ctx.stream.Dispose();
        }).ConfigureAwait(false);

        logger.LogDebug(defaultLogState, static (_, _) => "Session stopped.");
    }

    async Task ReadStreamAsync(HidContext hidContext)
    {
        try
        {
            var buffer = new byte[hidContext.hidDevice.InputReportSize];

            while (true)
            {
                await hidContext.stream.ReadExactlyAsync(buffer, Context.StoppingToken).ConfigureAwait(false);

                if (buffer[0] != hidContext.usage.ReportId)
                {
                    continue; // Bad firmware, not observed.
                }

                var deviceIndex = LogitechDeviceIndex.FromWireValue(buffer[1]);
                var featureIndex = new HidPPFeatureIndex(hidContext.usage.protocol, buffer[2]);
                var hasVlpPartInfo = hidContext.usage.protocol == HidPPProtocol.Vlp
                    && buffer[2] != HidPPConstants.ModernError; // VLP errors have no parts.

                HidPPCommand command;
                if (hasVlpPartInfo)
                {
                    var vlpPartInfo = HidPPVlpPartInfo.FromWireValue(buffer[4]);
                    command = new HidPPCommand(deviceIndex, featureIndex, functionIndex: buffer[3], arguments: buffer[5..], vlpPartInfo);
                }
                else
                {
                    command = new HidPPCommand(deviceIndex, featureIndex, functionIndex: buffer[3], arguments: buffer[4..]);
                }

                if (logger.IsEnabled(LogLevel.Debug))
                {
                    var logState = new HidPPDeviceLogState.DataTransferred
                    {
                        DeviceInstanceId = deviceContext.InstanceId,
                        HidProductId = deviceContext.HidProductId,
                        HidContainerId = deviceContext.HidContainerId,
                        Usage = hidContext.usage,
                        WasSent = false,
                        DeviceIndex = (int)command.DeviceIndex,
                        FeatureIndex = (int)command.FeatureIndex,
                        FunctionIndex = command.FunctionIndex,
                        VlpPartInfo = (byte?)command.VlpPartInfo,
                        Payload = command.Arguments,
                        RawHidReport = buffer.ToArray(), // Must be a copy, as buffer is reused.
                    };
                    logger.LogDebug(logState, static (s, _) => $"<-- {Convert.ToHexString(s.RawHidReport.Span)}");
                }

                // When plugged in or connected over bluetooth, some devices use device index 0 where the spec has 0xFF.
                // Some take requests at 0xFF but respond at 0 (the MX Revolution). Others refuse 0xFF and take requests
                // only at 0, responding there too (the G500). Reindexing what arrives at 0 is a complete fix for the
                // former, but the latter also requires LogitechDeviceQuirks.DeviceItselfAtIndexZero to send its
                // requests at 0. Correcting the index in the session means the rest of the library sees a device that
                // follows the spec.
                if (command.FeatureIndex.Protocol == HidPPProtocol.Standard
                    && (byte)command.DeviceIndex == 0)
                {
                    command = new HidPPCommand(LogitechDeviceIndex.Root, command.FeatureIndex, command.FunctionIndex, command.Arguments);
                }

                lock (Context.LockObj)
                {
                    var callbacks = this.callbacks;
                    if (callbacks != null)
                    {
                        _ = Task.CompletedTask.ContinueWith(_ => callbacks.Invoke(command),
                            CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                    }
                }
            }
        }
        catch (IOException)
        {
            Context.TryStop();
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogCritical(defaultLogState, ex, static (_, _) => "Unhandled exception in background task.");
        }
    }

    public IDisposable SubscribeToEvents(Func<HidPPCommand, bool> predicate, Action<HidPPCommand> callback)
    {
        ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));

        return SubscribeToCommands(cmd =>
        {
            return NibbleHelper.GetLowNibble(cmd.FunctionIndex) == 0 // Software id, 0 = Event.
                && predicate(cmd);
        }, callback);
    }

    public IDisposable SubscribeToCommands(Func<HidPPCommand, bool> predicate, Action<HidPPCommand> callback)
    {
        ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        return SubscribeToCommandsCore(cmd =>
        {
            if (predicate(cmd))
            {
                callback(cmd);
            }
        });
    }

    IDisposable SubscribeToCommandsCore(Action<HidPPCommand> callback)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        lock (Context.LockObj)
        {
            callbacks += callback;
        }

        return Disposable.FromCallback(() =>
        {
            lock (Context.LockObj)
            {
                callbacks -= callback;
            }
        });
    }

    public async Task<Scope> EnterExclusiveScopeAsync(LogitechDeviceIndex deviceIndex, CancellationToken cancellationToken)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        try
        {
            var indexContext = indexContexts.GetOrAdd(deviceIndex, static _ => new IndexContext());
            await indexContext.semaphore.WaitAsync(linkedCts.Token).ConfigureAwait(false);
            return new Scope(this, indexContext);
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
    }

    public Task<HidPPCommand> SendCommandAsync(HidPPCommand command, CancellationToken cancellationToken)
        => SendCommandAsync(command, noResponseExpected: false, cancellationToken);

    public async Task<HidPPCommand> SendCommandAsync(HidPPCommand command, bool noResponseExpected, CancellationToken cancellationToken)
    {
        // noResponseExpected: This should only be used when the device is not expected to respond,
        // as errors will be missed, and it necessitates a resync before any future commands can be sent.

        using var scope = await EnterExclusiveScopeAsync(command.DeviceIndex, cancellationToken).ConfigureAwait(false);
        return await scope.SendCommandAsync(command, noResponseExpected, cancellationToken).ConfigureAwait(false);
    }

    // All public SendCommandAsync methods pass through here, including those on the scope.
    async Task<HidPPCommand> SendCommandAsync(HidPPCommand command, Scope scope, bool noResponseExpected, CancellationToken cancellationToken)
    {
        await ResyncIfNeededAsync(command.DeviceIndex, scope, cancellationToken).ConfigureAwait(false);

        if (command.FeatureIndex.Protocol == HidPPProtocol.Standard)
        {
            // Select the smallest usage the command fits in (hidContexts is sorted by protocol, then size).
            var requiredReportSize = command.Arguments.Length + 4;
            var hidContext = hidContexts.FirstOrDefault(x => x.usage.protocol == HidPPProtocol.Standard && x.hidDevice.OutputReportSize >= requiredReportSize)
                ?? throw new NotSupportedException();

            return await SendCommandAsyncCore(command, hidContext, scope, predicate: null, ignoreResponse: false, noResponseExpected, cancellationToken).ConfigureAwait(false);
        }
        else if (command.FeatureIndex.Protocol == HidPPProtocol.Vlp)
        {
            // Prefer NormalVlp, unless the command would have to be split.
            var requiredReportSize = command.Arguments.Length + 5;
            var hidContext = hidContexts.FirstOrDefault(x => x.usage == HidPPUsage.NormalVlp);
            if (hidContext == null
                || hidContext.hidDevice.OutputReportSize < requiredReportSize)
            {
                hidContext = hidContexts.FirstOrDefault(x => x.usage == HidPPUsage.ExtendedVlp)
                    ?? throw new NotSupportedException();
            }

            var partSize = hidContext.hidDevice.OutputReportSize - 5;

            var ct = cancellationToken;

            var partsSent = 0;
            while (true)
            {
                var remaining = command.Arguments.AsSpan(partsSent * partSize);
                var isLastPart = remaining.Length <= partSize;

                var vlpPartInfo = new HidPPVlpPartInfo(WrapVlpPartNumber(partsSent), isFirstPart: partsSent == 0, isLastPart, isAckSet: true); // GHUB always sets it.
                var partArgs = remaining[..Math.Min(remaining.Length, partSize)].ToArray();
                var part = new HidPPCommand(command.DeviceIndex, command.FeatureIndex, command.FunctionIndex, partArgs, vlpPartInfo);

                var response = await SendCommandAsyncCore(part, hidContext, scope, predicate: null, ignoreResponse: false, noResponseExpected && isLastPart, ct).ConfigureAwait(false);
                ct = CancellationToken.None;

                if (isLastPart)
                {
                    return response;
                }

                partsSent++;
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    async Task ResyncIfNeededAsync(LogitechDeviceIndex deviceIndex, Scope scope, CancellationToken cancellationToken)
    {
        // A command timing out does not necessarily mean its response won't arrive, just that the device is slower to
        // respond than usual. If a late response were to arrive after the next command was sent, it could be
        // misinterpreted as the response to that command. To avoid this, a timeout marks the device as needing a resync,
        // which is performed here, before anything else is sent. The device is pinged with a unique id, and since devices
        // typically process commands in order, a response indicates that it has moved on from the command that timed out.
        // An additional 500ms delay allows for any response still in transit, or received but not yet processed.
        //
        // The ping is always sent over HID++, even if the command that timed out was VLP. A device is expected to process
        // commands one at a time, whichever protocol they arrive over, so a response to any ping, regardless of protocol,
        // should mean it has moved on from the command that timed out. If however it turns out that devices have a
        // separate queue for each protocol, then a separate flag and ping for each may be needed.
        // Not tested on hardware (the MX Creative Keypad, the only device known to support VLP at present).

        if (scope.indexContext.isResyncNeeded)
        {
            var pingCommand = new HidPPCommand(deviceIndex, HidPPConstants.RootFeatureIndex, fxnPing, argumentCount: 3);
            // Unused arguments: bytes 0-1.
            pingCommand.Arguments[2] = ++scope.indexContext.prevPingId;

            // Select the smallest HID++ usage (hidContexts is sorted by protocol, then size).
            // Assumes every device has at least one.
            var hidContext = hidContexts.First();

            try
            {
                _ = await SendCommandAsyncCore(pingCommand, hidContext, scope, response => response.Arguments[2] == pingCommand.Arguments[2], ignoreResponse: false, noResponseExpected: false, cancellationToken).ConfigureAwait(false);
            }
            catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidSubId)
            {
                // Legacy devices respond with an error.
            }

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500), linkedCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
                throw new LogitechException();
            }

            scope.indexContext.isResyncNeeded = false;
        }
    }

    async Task<HidPPCommand> SendCommandAsyncCore(HidPPCommand command, HidContext hidContext, Scope scope, Func<HidPPCommand, bool> predicate, bool ignoreResponse, bool noResponseExpected, CancellationToken cancellationToken)
    {
        // Where the caller's cancellation token may be honored:
        // - Before writing: yes, as nothing is sent yet.
        // - Writing, or waiting for the response: no, as the command could succeed with the caller told it was canceled.
        // - Waiting to retry a busy command: yes, as the device refused the command, so it's as if nothing was sent.

        ObjectDisposedException.ThrowIf(scope.disposed, scope);

        var effectiveCommand = command;

        // When plugged in or connected over bluetooth, some devices take requests at device index 0 where the spec
        // has 0xFF (the G500). For these devices LogitechDeviceQuirks.DeviceItselfAtIndexZero is used to reindex
        // requests to 0.
        if (command.FeatureIndex.Protocol == HidPPProtocol.Standard
            && command.DeviceIndex == LogitechDeviceIndex.Root
            && quirks.GetValueOrDefault(LogitechDeviceIndex.Root).HasFlag(LogitechDeviceQuirks.DeviceItselfAtIndexZero))
        {
            effectiveCommand = new HidPPCommand(LogitechDeviceIndex.FromWireValue(0), command.FeatureIndex, command.FunctionIndex, command.Arguments);
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        try
        {
            linkedCts.Token.ThrowIfCancellationRequested();

            var attempt = 0;
            while (true)
            {
                var buffer = new byte[hidContext.hidDevice.OutputReportSize];
                buffer[0] = (byte)hidContext.usage;
                buffer[1] = (byte)effectiveCommand.DeviceIndex;
                buffer[2] = (byte)effectiveCommand.FeatureIndex;
                buffer[3] = effectiveCommand.FunctionIndex;

                int payloadIdx;
                if (effectiveCommand.FeatureIndex.Protocol == HidPPProtocol.Standard)
                {
                    payloadIdx = 4;
                }
                else if (effectiveCommand.FeatureIndex.Protocol == HidPPProtocol.Vlp)
                {
                    buffer[4] = (byte)effectiveCommand.VlpPartInfo.Value;
                    payloadIdx = 5;
                }
                else
                {
                    throw new NotImplementedException();
                }

                effectiveCommand.Arguments.CopyTo(buffer, payloadIdx);

                if (logger.IsEnabled(LogLevel.Debug))
                {
                    var logState = new HidPPDeviceLogState.DataTransferred
                    {
                        DeviceInstanceId = deviceContext.InstanceId,
                        HidProductId = deviceContext.HidProductId,
                        HidContainerId = deviceContext.HidContainerId,
                        Usage = hidContext.usage,
                        WasSent = true,
                        DeviceIndex = (int)effectiveCommand.DeviceIndex,
                        FeatureIndex = (int)effectiveCommand.FeatureIndex,
                        FunctionIndex = effectiveCommand.FunctionIndex,
                        VlpPartInfo = (byte?)effectiveCommand.VlpPartInfo,
                        Payload = buffer.AsMemory(payloadIdx),
                        RawHidReport = buffer,
                    };
                    logger.LogDebug(logState, static (s, _) => $"--> {Convert.ToHexString(s.RawHidReport.Span)}");
                }

                var payload = new List<byte>();
                var partsReceived = 0;
                var responseSource = new TaskCompletionSource<HidPPCommand>(TaskCreationOptions.RunContinuationsAsynchronously);
                using var commandRegistration = SubscribeToCommandsCore(candidate =>
                {
                    if (responseSource.Task.IsCompleted
                        || candidate.FeatureIndex.Protocol != command.FeatureIndex.Protocol
                        || candidate.DeviceIndex != command.DeviceIndex)
                    {
                        return;
                    }

                    if (candidate.FeatureIndex == command.FeatureIndex
                        && candidate.FunctionIndex == command.FunctionIndex)
                    {
                        if (predicate != null
                            && !predicate(candidate))
                        {
                            return;
                        }

                        if (candidate.VlpPartInfo.HasValue)
                        {
                            // The device should count up from the command's part number as it sends each part.
                            var expectedPartNumber = WrapVlpPartNumber(command.VlpPartInfo.Value.PartNumber + partsReceived);
                            if (candidate.VlpPartInfo.Value.PartNumber != expectedPartNumber)
                            {
                                return;
                            }

                            payload.AddRange(candidate.Arguments);
                            partsReceived++;

                            if (candidate.VlpPartInfo.Value.IsLastPart)
                            {
                                var response = new HidPPCommand(candidate.DeviceIndex, candidate.FeatureIndex, candidate.FunctionIndex, payload.ToArray());
                                responseSource.SetResult(response);
                            }
                        }
                        else
                        {
                            responseSource.SetResult(candidate);
                        }
                    }
                    else if (candidate.IsError(out var error)
                        && candidate.FunctionIndex == (byte)command.FeatureIndex
                        && candidate.Arguments[0] == command.FunctionIndex)
                    {
                        responseSource.SetException(new HidPPDeviceErrorException(error));
                    }
                });

                using var timeoutCts = new CancellationTokenSource(options.DeviceResponseTimeout);
                using var linkedTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, timeoutCts.Token);

                try
                {
                    await hidContext.stream.WriteAsync(buffer, linkedTimeoutCts.Token).ConfigureAwait(false);

                    if (ignoreResponse)
                    {
                        return default;
                    }

                    if (noResponseExpected)
                    {
                        // If a response does arrive, a resync stops the next command from picking it up.
                        scope.indexContext.isResyncNeeded = true;
                        return default;
                    }

                    if (quirks.GetValueOrDefault(LogitechDeviceIndex.Root).HasFlag(LogitechDeviceQuirks.RespondsOnNextTurn))
                    {
                        var pingCommand = new HidPPCommand(command.DeviceIndex, HidPPConstants.RootFeatureIndex, fxnPing, argumentCount: 3);
                        _ = await SendCommandAsyncCore(pingCommand, hidContexts.First(), scope, predicate: null, ignoreResponse: true, noResponseExpected: false, CancellationToken.None).ConfigureAwait(false);
                    }

                    return await responseSource.Task.WaitAsync(linkedTimeoutCts.Token).ConfigureAwait(false);
                }
                catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.Busy)
                {
                    if (retryDelayGenerator.TryNext(++attempt, out var delay))
                    {
                        logger.LogDebug(defaultLogState, (_, _) => $"Device busy. Retrying in {delay.TotalMilliseconds}ms.");
                        await Task.Delay(delay, linkedCts.Token).ConfigureAwait(false); // Back to linkedCts, retry delay not subject to timeout.
                        continue;
                    }

                    throw;
                }
                catch (IOException ex)
                {
                    Context.TryStop();
                    throw new LogitechException(innerException: ex);
                }
                catch (OperationCanceledException) when (timeoutCts.Token.IsCancellationRequested)
                {
                    scope.indexContext.isResyncNeeded = true;
                    throw new HidPPTimeoutException($"Response not received within {options.DeviceResponseTimeout.TotalMilliseconds}ms.");
                }
            }
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
    }

    static int WrapVlpPartNumber(int vlpPartNumber)
    {
        return vlpPartNumber % 16; // Part numbers cycle through 0 to 15.
    }

    public sealed class Scope : IDisposable
    {
        readonly HidPPDeviceSession session;
        internal readonly IndexContext indexContext;
        internal bool disposed;

        internal Scope(HidPPDeviceSession session, IndexContext indexContext)
        {
            this.session = session;
            this.indexContext = indexContext;
        }

        public Task<HidPPCommand> SendCommandAsync(HidPPCommand command, CancellationToken cancellationToken)
            => session.SendCommandAsync(command, scope: this, noResponseExpected: false, cancellationToken);

        public Task<HidPPCommand> SendCommandAsync(HidPPCommand command, bool noResponseExpected, CancellationToken cancellationToken)
            => session.SendCommandAsync(command, scope: this, noResponseExpected, cancellationToken);

        public void Dispose()
        {
            if (!Interlocked.Exchange(ref disposed, true))
            {
                indexContext.semaphore.Release();
            }
        }
    }

    sealed class HidContext(IHidDevice hidDevice, HidPPUsage usage)
    {
        public IHidDevice hidDevice = hidDevice;
        public HidPPUsage usage = usage;
        public Stream stream;
        public Task backgroundTask = Task.CompletedTask; // Write-only usages have nothing to run.
    }

    internal sealed class IndexContext
    {
        public readonly SemaphoreSlim semaphore = new(1);
        public bool isResyncNeeded;
        public byte prevPingId;
    }
}
