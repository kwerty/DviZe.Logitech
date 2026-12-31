using Kwerty.DviZe.Logitech.HidPP;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech;

internal sealed class LogitechBatteryCurve
{
    readonly IReadOnlyList<int> voltages;

    public LogitechBatteryCurve(IReadOnlyList<int> voltages)
    {
        ArgumentNullException.ThrowIfNull(voltages, nameof(voltages));

        if (voltages.Count != 100
            || voltages.Zip(voltages.Skip(1)).Any(pair => pair.Second > pair.First))
        {
            throw new ArgumentException("Expected 100 voltages, running from highest (100%) to lowest (1%).", nameof(voltages));
        }

        this.voltages = voltages;
    }

    /// <summary>
    /// Calculates a battery level percentage according to the curve.
    /// </summary>
    public double? CalculateLevelPercent(HidPPBatteryVoltageState state)
    {
        if (state.ChargingStatus.IsChargingComplete)
        {
            return 1.0;
        }

        // Voltage readings are only trusted while discharging or slow charging, as regular charging skews them.
        if (!state.ChargingStatus.IsDischarging
            && !state.ChargingStatus.IsSlowCharge)
        {
            return null;
        }

        for (var i = 0; i < 100; i++)
        {
            if (state.Voltage >= voltages[i])
            {
                return (100 - i) / (double)100;
            }
        }

        return 0;
    }
}
