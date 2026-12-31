namespace Kwerty.DviZe.Logitech;

public sealed record LogitechBatteryState
{
    internal LogitechBatteryState(LogitechChargingStatus chargingStatus, LogitechBatteryLevel? level, double? levelPercent)
    {
        ChargingStatus = chargingStatus;
        Level = level;
        LevelPercent = levelPercent;
    }

    public LogitechChargingStatus ChargingStatus { get; }

    /// <summary>
    /// The battery's level.
    /// </summary>
    /// <remarks>At most one of <see cref="Level"/> or <see cref="LevelPercent"/> will be populated.</remarks>
    public LogitechBatteryLevel? Level { get; }

    /// <summary>
    /// The battery's level as a percentage (0 to 1).
    /// </summary>
    /// <remarks>At most one of <see cref="Level"/> or <see cref="LevelPercent"/> will be populated.</remarks>
    public double? LevelPercent { get; }
}
