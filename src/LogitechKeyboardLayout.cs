using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech;

public sealed class LogitechKeyboardLayout
{
    readonly LogitechKey[,] matrix;
    readonly HashSet<LogitechKey> keySet;
    readonly Dictionary<LogitechKey, HidPPPerKeyLightingZone> perKeyLightingZones;
    readonly Dictionary<LogitechKey, int> perKeyLightingV2Zones;
    readonly Dictionary<LogitechKey, int> controlIds;
    readonly IReadOnlyDictionary<int, int> controlIndexes; // Keyed by control ID.

    internal LogitechKeyboardLayout(LogitechKeyboardRegion region, LogitechKey[,] matrix)
    {
        Region = region;
        this.matrix = matrix;
        Keys = matrix.OfType<LogitechKey>().ToList();
        keySet = Keys.ToHashSet();

        perKeyLightingZones = Keys
            .Where(key => key.perKeyLightingZone.HasValue)
            .ToDictionary(key => key, key => key.perKeyLightingZone.Value);

        perKeyLightingV2Zones = Keys
            .Where(key => key.perKeyLightingV2Zone.HasValue)
            .ToDictionary(key => key, key => key.perKeyLightingV2Zone.Value);

        controlIds = Keys
            .Where(key => key.controlId.HasValue)
            .ToDictionary(key => key, key => key.controlId.Value);

        controlIndexes = new Dictionary<int, int>(); // Set by WithControlIndexes at runtime.
    }

    LogitechKeyboardLayout(LogitechKeyboardLayout layout, LogitechKeyboardRegion region, IReadOnlyDictionary<int, int> controlIndexes = null)
    {
        Region = region;
        matrix = layout.matrix;
        Keys = layout.Keys;
        keySet = layout.keySet;
        perKeyLightingZones = layout.perKeyLightingZones.ToDictionary();
        perKeyLightingV2Zones = layout.perKeyLightingV2Zones.ToDictionary();
        controlIds = layout.controlIds.ToDictionary();
        this.controlIndexes = controlIndexes ?? layout.controlIndexes;
    }

    public LogitechKeyboardRegion Region { get; }

    public int RowCount => matrix.GetLength(0);

    public int ColumnCount => matrix.GetLength(1);

    /// <summary>
    /// The key at the given row and column.
    /// </summary>
    /// <remarks>Null where there's a gap.</remarks>
    public LogitechKey this[int row, int column] => matrix[row, column];

    public IReadOnlyList<LogitechKey> Keys { get; }

    internal bool HasKey(LogitechKey key)
        => keySet.Contains(key);

    internal bool TryGetPerKeyLightingZone(LogitechKey key, out HidPPPerKeyLightingZone zone)
        => perKeyLightingZones.TryGetValue(key, out zone);

    internal bool TryGetPerKeyLightingV2Zone(LogitechKey key, out int zone)
        => perKeyLightingV2Zones.TryGetValue(key, out zone);

    internal bool TryGetControlIndex(LogitechKey key, out int index)
    {
        if (!controlIds.TryGetValue(key, out var controlId))
        {
            index = 0;
            return false;
        }

        return controlIndexes.TryGetValue(controlId, out index);
    }

    internal LogitechKeyboardLayout DesignatedAs(LogitechKeyboardRegion region)
    {
        if (region == Region)
        {
            return this;
        }

        return new LogitechKeyboardLayout(this, region);
    }

    internal LogitechKeyboardLayout WithRemappedPerKeyLightingZone(LogitechKey key, HidPPPerKeyLightingZone zone)
    {
        if (!HasKey(key))
        {
            throw new ArgumentOutOfRangeException(nameof(key));
        }

        var layout = new LogitechKeyboardLayout(this, Region);
        layout.perKeyLightingZones[key] = zone;
        return layout;
    }

    internal LogitechKeyboardLayout WithRemappedPerKeyLightingV2Zone(LogitechKey key, int zone)
    {
        if (!HasKey(key))
        {
            throw new ArgumentOutOfRangeException(nameof(key));
        }

        ArgumentOutOfRangeException.ThrowIfOutOfRange(zone, 1, 254, nameof(zone)); // Per the spec.

        var layout = new LogitechKeyboardLayout(this, Region);
        layout.perKeyLightingV2Zones[key] = zone;
        return layout;
    }

    internal LogitechKeyboardLayout WithRemappedControlId(LogitechKey key, int controlId)
    {
        if (!HasKey(key))
        {
            throw new ArgumentOutOfRangeException(nameof(key));
        }

        ArgumentOutOfRangeException.ThrowIfOutOfRange(controlId, 1, ushort.MaxValue, nameof(controlId));

        var layout = new LogitechKeyboardLayout(this, Region);
        layout.controlIds[key] = controlId;
        return layout;
    }

    internal LogitechKeyboardLayout WithControlIndexes(IReadOnlyDictionary<int, int> controlIndexes)
        => new LogitechKeyboardLayout(this, Region, controlIndexes);
}
