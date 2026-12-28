// 2026-12-07 (Yan: "the red corridor lights should be actual lights coming from one of those emergency lamps that spins as well"): the rotating emergency beacons of the Taken corridor.
// Plain C# (the harness checks it); the views read it: Unity2D/Light2DRig.cs makes a spinning, shadow-casting red spot light per beacon when the 2D lights are on (F6),
// TacticalGridView.BeaconProps draws the lamp (code-drawn, always) and, with the 2D lights off, a cheap sweeping red beam quad instead of the light.
// Co-op: nothing new on the wire. The host knows the alarm (Tier2Story.AlarmOn); a client derives it from the cutscene it already mirrors (taken_door past DoorReader.Red) and keeps it for the map.
using System.Collections.Generic;

namespace GameCore
{
    public static class Beacon
    {
        public const float Turn = 3.4f;                                   // radians a second: a lap in under two seconds, like a real rotating lamp
        public static float Angle(float t, int i) => t * Turn + i * 1.7f; // each lamp starts at its own angle so they do not sweep in step
        public static string ClientZone;                                  // a client: the map where the alarm was seen to start

        public static bool Active
        {
            get
            {
                string z = TerrainMap.ZoneId;
                if (Tier2Story.AlarmOn) return true;                      // host and solo
                if (!Net.Client) return false;
                if (Cine.Active && Cine.CurId == "taken_door" && Cine.Elapsed >= DoorReader.Red) ClientZone = z;
                return ClientZone != null && ClientZone == z;
            }
        }

        static object _tiles; static List<(int x, int y)> _spots = new List<(int, int)>();
        /// <summary>Where the beacons hang: every second ceiling lamp of the corridor (the same cells on every machine, so a client needs nothing from the host).</summary>
        public static IReadOnlyList<(int x, int y)> Spots
        {
            get { if (!ReferenceEquals(_tiles, TerrainMap.Tiles)) { _tiles = TerrainMap.Tiles; _spots = Tier2Story.BeaconSpots(); } return _spots; }
        }
        // The tripod work lights (Yan's reference photo, 2026-12-07: a yellow portable LED lamp on a telescoping tripod): they stand along the corridor's north wall, dark until the alarm, then they come on (white-yellow cones, alternate ones facing east and west).
        static object _ltiles; static bool _lrock; static List<(int x, int y)> _lamps = new List<(int, int)>();
        public static IReadOnlyList<(int x, int y)> LampSpots
        {
            get { if (!ReferenceEquals(_ltiles, TerrainMap.Tiles) || _lrock != WorldArt.RockOn) { _ltiles = TerrainMap.Tiles; _lrock = WorldArt.RockOn; _lamps = Tier2Story.LampSpots(); _lampSet.Clear(); foreach (var l in _lamps) _lampSet.Add(l); } return _lamps; }
        }
        static readonly HashSet<(int, int)> _lampSet = new HashSet<(int, int)>();
        /// <summary>A tripod stands here: walking is blocked (TerrainMap.CanEnterTile, so A* routes round it too). Only on the Taken corridor map.</summary>
        public static bool LampAt(int x, int y) { if (TerrainMap.ZoneId != Tier2Story.Maze) return false; var _ = LampSpots; return _lampSet.Contains((x, y)); }
        /// <summary>The Blender map: a wall lamp hangs at each ceiling light's column, so the beacons sit two tiles along from them.</summary>
        public static float SkinShift => WorldArt.SkinOn ? 2f : 0f;
        /// <summary>The Blender map mixes two floodlight designs down the corridor, both ways round (same on every machine).</summary>
        public static int LampVariant(int i) => i / 2 % 2;
        public static float LampFacing(int i) => i % 2 == 0 ? 0f : 3.14159265f;      // radians, world angle (y up): east, west, east...
        public static void Reset() { _tiles = null; _ltiles = null; ClientZone = null; }
    }
}
