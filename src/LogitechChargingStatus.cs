using System;

namespace Kwerty.DviZe.Logitech;

public sealed record LogitechChargingStatus
{
    LogitechChargingStatus()
    {
    }

    internal static LogitechChargingStatus CreateDischarging()
        => new() { IsDischarging = true };

    internal static LogitechChargingStatus CreateCharging(bool isChargingAlmostComplete = false, bool isFastCharge = false,
        bool isSlowCharge = false, bool isChargingWirelessly = false)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(isFastCharge && isSlowCharge, true, nameof(isFastCharge));
        return new()
        {
            IsCharging = true,
            IsChargingAlmostComplete = isChargingAlmostComplete,
            IsFastCharge = isFastCharge,
            IsSlowCharge = isSlowCharge,
            IsChargingWirelessly = isChargingWirelessly,
        };
    }

    internal static LogitechChargingStatus CreateChargingComplete()
        => new() { IsChargingComplete = true };

    internal static LogitechChargingStatus CreateChargingStopped(LogitechChargingStoppedReason chargingStoppedReason)
        => new() { IsChargingStopped = true, ChargingStoppedReason = chargingStoppedReason };

    internal static LogitechChargingStatus CreateError(int errorCode)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(errorCode, nameof(errorCode));
        return new() { IsError = true, ErrorCode = errorCode };
    }

    public bool IsDischarging { get; private init; }

    public bool IsCharging { get; private init; }

    public bool IsChargingAlmostComplete { get; private init; }

    public bool IsFastCharge { get; private init; }

    public bool IsSlowCharge { get; private init; }

    /// <summary>
    /// Whether the device is charging wirelessly.
    /// </summary>
    /// <remarks>Not reported by all devices.</remarks>
    public bool IsChargingWirelessly { get; private init; }

    public bool IsChargingComplete { get; private init; }

    public bool IsChargingStopped { get; private init; }

    public LogitechChargingStoppedReason? ChargingStoppedReason { get; private init; }

    public bool IsError { get; private init; }

    public int? ErrorCode { get; private init; }

    public override string ToString()
    {
        return IsDischarging ? "Discharging"
            : IsChargingAlmostComplete ? "Charging (Almost Complete)"
            : IsFastCharge ? "Charging (Fast Charge)"
            : IsSlowCharge ? "Charging (Slow Charge)"
            : IsChargingWirelessly ? "Charging (Wirelessly)"
            : IsCharging ? "Charging"
            : IsChargingComplete ? "Charging Complete"
            : ChargingStoppedReason == LogitechChargingStoppedReason.Unspecified ? "Charging Stopped (Unspecified)"
            : ChargingStoppedReason == LogitechChargingStoppedReason.BatteryRemoved ? "Charging Stopped (Battery Removed)"
            : IsError ? $"Error (Code 0x{ErrorCode:X8})"
            : throw new NotImplementedException();
    }
}
