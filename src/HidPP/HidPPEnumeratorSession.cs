using Kwerty.DviZe.Hid;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPEnumeratorSession(IHidEnumerator hidEnumerator, HidPPOptions options, ILoggerFactory loggerFactory) : Worker
{
    static int prevInstanceId;
    readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
    readonly Dictionary<string, HidGrouping> groupings = [];
    readonly List<HidPPDevice> devices = [];
    readonly List<HidPPSubscription> subscriptions = [];
    readonly Runner<HidPPDevice> deviceRunner = new(loggerFactory);
    IDisposable hidSubscription;

    public CancellationToken StoppingToken => Context.StoppingToken;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        hidSubscription = await hidEnumerator.SubscribeAsync(HandleHidEvent, startingContext.CancellationToken).ConfigureAwait(false);
    }

    protected override async Task OnStoppingAsync()
    {
        await deviceRunner.DisposeAsync().ConfigureAwait(false);
        hidSubscription.Dispose();
    }

    public void AddSubscription(HidPPSubscription subscription)
    {
        lock (devices)
        {
            foreach (var device in devices)
            {
                _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, HidPPEventType.DeviceMounted),
                    CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
            }

            subscriptions.Add(subscription);
        }
    }

    public void RemoveSubscription(HidPPSubscription subscription)
    {
        lock (devices)
        {
            subscriptions.Remove(subscription);
        }
    }

    void AddDevice(HidPPDevice device)
    {
        lock (devices)
        {
            devices.Add(device);

            foreach (var subscription in subscriptions)
            {
                _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, HidPPEventType.DeviceMounted),
                    CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
            }
        }
    }

    void RemoveDevice(HidPPDevice device)
    {
        lock (devices)
        {
            devices.Remove(device);

            foreach (var subscription in subscriptions)
            {
                _ = Task.CompletedTask.ContinueWith(_ => subscription.InvokeCallback(device, HidPPEventType.DeviceDismounted),
                    CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
            }
        }
    }

    void HandleHidEvent(HidEvent evt)
    {
        if (evt.Device.VendorId != HidPPConstants.LogitechHidVendorId)
        {
            return;
        }

        if (evt.Device.UsagePage != HidPPConstants.LegacyUsagePage
            && evt.Device.UsagePage != HidPPConstants.ModernUsagePage)
        {
            return;
        }

        var usage = HidPPUsage.All.FirstOrDefault(u => (evt.Device.Usage & u.hidUsage) != 0);
        if (usage == null)
        {
            return;
        }

        if (usage.fixedReportSize.HasValue
            && (evt.Device.InputReportSize != usage.fixedReportSize
                || evt.Device.OutputReportSize != usage.fixedReportSize))
        {
            return; // Bad firmware, or an ancient unsupported device.
        }

        List<HidPPUsage> requiredUsages = [HidPPUsage.Short, HidPPUsage.Long];
        if (evt.Device.UsagePage == HidPPConstants.ModernUsagePage)
        {
            if ((evt.Device.Usage & 0b00000111_00000000) == 0)
            {
                return; // Bad firmware, not observed.
            }

            // The high byte lists all the device's usages, so whichever of its HID devices arrives first says what to expect.
            var usageHighByte = evt.Device.Usage >> 8;
            requiredUsages = HidPPUsage.All.Where(u => (usageHighByte & u.hidUsage) != 0).ToList();
        }

        if (!requiredUsages.Contains(usage))
        {
            return;
        }

        lock (Context.LockObj)
        {
            if (Context.StoppingToken.IsCancellationRequested)
            {
                return;
            }

            if (evt.EventType == HidEventType.DeviceMounted)
            {
                if (!groupings.TryGetValue(evt.Device.PlatformContainerId, out var grouping))
                {
                    grouping = new HidGrouping(evt.Device.ProductId, evt.Device.PlatformContainerId);
                    groupings.Add(evt.Device.PlatformContainerId, grouping);
                }

                grouping.hidDevices.Add(usage, evt.Device);

                if (grouping.hidDevices.Count == requiredUsages.Count)
                {
                    var deviceContext = new HidPPDeviceContext
                    {
                        InstanceId = Interlocked.Increment(ref prevInstanceId),
                        HidProductId = grouping.hidProductId,
                        HidContainerId = grouping.hidContainerId,
                        HidDevices = grouping.hidDevices.ToDictionary(), // Take a copy, leaving the grouping free to mutate.
                    };
                    var device = new HidPPDevice(deviceContext, options, loggerFactory);
                    _ = deviceRunner.StartWorkerAsync(device, CancellationToken.None); // Starts synchronously.

                    grouping.isGroupingComplete = true;
                    grouping.hidPPDevice = device;

                    AddDevice(device);
                }
            }
            else if (evt.EventType == HidEventType.DeviceDismounted)
            {
                if (groupings.TryGetValue(evt.Device.PlatformContainerId, out var grouping)
                    && grouping.hidDevices.Remove(usage))
                {
                    if (grouping.isGroupingComplete)
                    {
                        grouping.hidPPDevice.TryStop();

                        RemoveDevice(grouping.hidPPDevice);

                        grouping.hidPPDevice = null;
                        grouping.isGroupingComplete = false;
                    }

                    if (grouping.hidDevices.Count == 0)
                    {
                        groupings.Remove(grouping.hidContainerId);
                    }
                }
            }
        }
    }

    sealed class HidGrouping(int hidProductId, string hidContainerId)
    {
        public int hidProductId = hidProductId;
        public string hidContainerId = hidContainerId;
        public Dictionary<HidPPUsage, IHidDevice> hidDevices = [];
        public bool isGroupingComplete;
        public HidPPDevice hidPPDevice;
    }
}
