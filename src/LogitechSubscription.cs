using System;

namespace Kwerty.DviZe.Logitech;

internal abstract class LogitechSubscription
{
    public abstract bool IsEligible(ILogitechDevice device);

    public abstract bool IsEligible(LogitechEventType eventType);

    public abstract void InvokeCallback(ILogitechDevice device, LogitechEventType eventType);
}

internal sealed class LogitechSubscription<TDevice>(LogitechEventType? filter, Action<LogitechEvent<TDevice>> callback)
    : LogitechSubscription where TDevice : class, ILogitechDevice
{
    public override bool IsEligible(ILogitechDevice device)
    {
        return device is TDevice;
    }

    public override bool IsEligible(LogitechEventType eventType)
    {
        return !filter.HasValue
            || filter.Value == eventType;
    }

    public override void InvokeCallback(ILogitechDevice device, LogitechEventType eventType)
    {
        if (device is TDevice d)
        {
            callback.Invoke(new LogitechEvent<TDevice>(d, eventType));
        }
    }
}
