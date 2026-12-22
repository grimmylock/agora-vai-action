// Ported from database.js: MAP_LAYOUTS
//
// Authored terrain for the tactical grid, keyed by MacroMapDatabase zone id. If a zone has no
// entry here, the game falls back to random obstacle scatter on the default GameConstants
// GridWidth/GridHeight - nothing needs an authored layout to keep working.
//
// Each entry defines its own size (Tiles is [rows][cols], rows = height, cols = width) - grid
// size is per-zone now, not a fixed constant (see TerrainMap.Width/Height). Heights is an
// optional parallel [rows][cols] array of per-tile elevation (real physical elevation used for
// climb cost / line-of-sight / high-ground accuracy - see TacticalGridSystem); a zone with no
// Heights array is flat ground level (0) everywhere.
//
// Valid Tiles strings: any GameCore.TileType name ("Empty", "Solid", "ScatterCover", "HardCover",
// "Difficult", "Door", "DoorOpen", "Barrel").
//
// All 28 non-safe zones below are generated from compact per-zone recipes (ZoneLayoutRecipes.cs)
// via the small procedural canvas in ZoneLayoutBuilder.cs, rather than hand-typed as literal
// string grids - these maps run into the thousands of cells each, so a recipe of named
// rectangle/blob/line/scatter stamps (mirroring each zone's landmark list in 06_Zone_Map.md) is
// the only reasonable way to author 28 of them. "scavengers_hub" is a Safe Zone and never gets a
// hostile population (see ZoneTravel.EnterZone / SquadManager.EnsureZonePopulated), so it has no
// layout here - it falls back to a small empty procedural map, which is fine for a hub with no
// combat.
using System.Collections.Generic;

namespace GameData
{
    public class MapLayout
    {
        public string[][] Tiles;
        public int[][] Heights; // optional; null = flat (height 0 everywhere)
        public string[][] Looks;   // optional art keys (TerrainTile.Look); null = renderer default
        public string[][] Grounds; // optional GroundType names (null entries = zone theme floor)
        public Dictionary<string, (int x, int y)> Anchors; // landmark name -> tile (see TerrainMap.SpawnLandmarks)
        // Tier maps (one big map per tier, see TierMaps.cs): which region (an old zone id) each cell belongs to,
        // and cells the dresser must leave as authored (roads, yards, village streets). Both null on ordinary maps.
        public string[][] Regions;
        public bool[][] Keep;
        public bool FullSize;      // authored at final scale: no MapUpscaler pass
    }

    /// <summary>The map layouts by id, each built on first use (the build is seconds for the tier maps). Reads like a dictionary; enumerating builds them all.</summary>
    public class MapLayoutSet : IEnumerable<KeyValuePair<string, MapLayout>>
    {
        readonly Dictionary<string, MapLayout> _built = new Dictionary<string, MapLayout>();
        readonly Dictionary<string, System.Func<MapLayout>> _make = new Dictionary<string, System.Func<MapLayout>>();
        public void Add(string id, System.Func<MapLayout> make) { _make[id] = make; _built.Remove(id); }
        public IEnumerable<string> Keys { get { foreach (var k in _make.Keys) yield return k; foreach (var k in _built.Keys) if (!_make.ContainsKey(k)) yield return k; } }
        public bool ContainsKey(string id) => id != null && (_built.ContainsKey(id) || _make.ContainsKey(id));
        public bool TryGetValue(string id, out MapLayout layout)
        {
            layout = null;
            if (id == null) return false;
            if (_built.TryGetValue(id, out layout)) return true;
            if (!_make.TryGetValue(id, out var make)) return false;
            layout = _built[id] = make(); _make.Remove(id);
            return true;
        }
        public MapLayout this[string id]
        {
            get { if (TryGetValue(id, out var l)) return l; throw new KeyNotFoundException(id); }
            set { _make.Remove(id); _built[id] = value; }
        }
        public IEnumerator<KeyValuePair<string, MapLayout>> GetEnumerator() { foreach (var k in new List<string>(Keys)) yield return new KeyValuePair<string, MapLayout>(k, this[k]); }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class MapLayoutDatabase
    {
        public static readonly MapLayoutSet All = GameCore.ZoneLayoutRecipes.BuildAll();
    }
}
