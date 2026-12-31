using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

internal class LogitechEnumeratorSession(IHidPPEnumerator hidPPEnumerator, LogitechOptions options, ILoggerFactory loggerFactory) : Worker
{
    readonly LogitechOptions options = options;
    readonly ILoggerFactory loggerFactory = loggerFactory;
    readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
    readonly Dictionary<IHidPPDevice, DeviceBinding> deviceBindings = [];
    readonly List<ILogitechDevice> devices = [];
    readonly List<LogitechSubscription> subscriptions = [];
    readonly Runner<DeviceBinding> deviceRunner = new(loggerFactory);
    IDisposable hidPPSubscription;

    public CancellationToken StoppingToken => Context.StoppingToken;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        hidPPSubscription = await hidPPEnumerator.SubscribeAsync(HandleHidPPEvent, startingContext.CancellationToken).ConfigureAwait(false);
    }

    protected override async Task OnStoppingAsync()
    {
        await deviceRunner.DisposeAsync().ConfigureAwait(false);
        hidPPSubscription.Dispose();
    }

    public void AddDevice(ILogitechDevice device)
    {
        lock (devices)
        {
            devices.Add(device);

            foreach (var subscription in subscriptions)
            {
                if (subscription.IsEligible(LogitechEventType.DeviceMounted)
                    && subscription.IsEligible(device))
                {
                    _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, LogitechEventType.DeviceMounted),
                        CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                }
            }
        }
    }

    public void RemoveDevice(ILogitechDevice device)
    {
        lock (devices)
        {
            devices.Remove(device);

            foreach (var subscription in subscriptions)
            {
                if (subscription.IsEligible(LogitechEventType.DeviceDismounted)
                    && subscription.IsEligible(device))
                {
                    _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, LogitechEventType.DeviceDismounted),
                        CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                }
            }
        }
    }

    public void AddSubscription(LogitechSubscription subscription)
    {
        lock (devices)
        {
            if (subscription.IsEligible(LogitechEventType.DeviceMounted))
            {
                foreach (var device in devices)
                {
                    if (subscription.IsEligible(device))
                    {
                        _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, LogitechEventType.DeviceMounted),
                            CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                    }
                }
            }

            subscriptions.Add(subscription);
        }
    }

    public void RemoveSubscription(LogitechSubscription subscription)
    {
        lock (devices)
        {
            subscriptions.Remove(subscription);
        }
    }

    void HandleHidPPEvent(HidPPEvent evt)
    {
        lock (Context.LockObj)
        {
            if (Context.StoppingToken.IsCancellationRequested)
            {
                return;
            }

            if (evt.EventType == HidPPEventType.DeviceMounted)
            {
                var deviceBinding = new DeviceBinding(this, evt.Device);
                _ = deviceRunner.StartWorkerAsync(deviceBinding, CancellationToken.None); // Starts synchronously.
                deviceBindings.Add(evt.Device, deviceBinding);
            }
            else if (evt.EventType == HidPPEventType.DeviceDismounted)
            {
                if (deviceBindings.Remove(evt.Device, out var deviceBinding))
                {
                    deviceBinding.TryStop();
                }
            }
        }
    }

    sealed class DeviceBinding(LogitechEnumeratorSession session, IHidPPDevice hidPPDevice)
        : LogitechDeviceBinding(parent: null, session, hidPPDevice, hidPPDeviceIndex: null, session.options, session.loggerFactory)
    {
        protected override Task<IReadOnlyList<LogitechDeviceDescriptor>> GetCandidateDescriptorsAsync()
            => Task.FromResult(LogitechDeviceDescriptor.ResolveByHidOrBluetoothPid(hidPPDevice.HidProductId));
    }
}
