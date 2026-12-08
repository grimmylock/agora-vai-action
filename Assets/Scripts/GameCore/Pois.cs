// 2026-12-08 World stage 1 (plans/WORLD_SCALE_AND_POPULATION_PLAN.md B2 a+b): points of interest squads can live in.
// A POI is a named landmark (a camp, a post) or an enterable building (solid walls with a door, found by flood fill). Each has a
// capacity: how many squads may claim it. A claiming squad lives there until its task runs out (Posts.NextStop): by day
// it stands at the spot (buildings: outside the door), at night it shelters inside. Host-only: clients just mirror the units.
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public class Poi
    {
        public string Name, Kind;                 // Kind: "landmark" | "building"
        public int X, Y;                          // the day spot (a landmark, or the tile outside a building's door)
        public int InX = -1, InY = -1, Cap = 1;   // the night spot inside a building (-1: none), squads that may claim it
        public int MinX, MinY, MaxX, MaxY;        // a building's footprint
    }

    public static class Pois
    {
        static List<Poi> _all; static string _zone;
        static readonly HashSet<string> Built = new HashSet<string> { "wall", "plaster", "stucco", "concrete", "hull", "metal", "plank", "driftwood" };

        public static void Clear() { _all = null; }
        public static List<Poi> All { get { if (_all == null || _zone != TerrainMap.ZoneId) { _zone = TerrainMap.ZoneId; _all = Build(); } return _all; } }

        /// <summary>Is the tile inside a building POI's footprint (the harness counts squads sheltering)?</summary>
        public static bool Inside(int x, int y) => All.Any(p => p.InX >= 0 && x > p.MinX && x < p.MaxX && y > p.MinY && y < p.MaxY);

        static List<Poi> Build()
        {
            var list = new List<Poi>(); int W = TerrainMap.Width, H = TerrainMap.Height; if (W == 0 || H == 0) return list;
            var seen = new bool[W * H];
            for (int y0 = 0; y0 < H; y0++) for (int x0 = 0; x0 < W; x0++)
            {
                if (seen[y0 * W + x0] || !IsWall(x0, y0)) continue;
                var st = new Stack<(int, int)>(); st.Push((x0, y0)); seen[y0 * W + x0] = true;
                int minx = x0, maxx = x0, miny = y0, maxy = y0; (int x, int y)? door = null;
                while (st.Count > 0)
                {
                    var (x, y) = st.Pop(); minx = System.Math.Min(minx, x); maxx = System.Math.Max(maxx, x); miny = System.Math.Min(miny, y); maxy = System.Math.Max(maxy, y);
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                        if (door == null && TerrainMap.GetTile(nx, ny).Type == TileType.Door) door = (nx, ny);
                        if (!seen[ny * W + nx] && IsWall(nx, ny)) { seen[ny * W + nx] = true; st.Push((nx, ny)); }
                    }
                }
                int w = maxx - minx + 1, h = maxy - miny + 1; if (w < 4 || h < 4 || door == null) continue;
                var poi = Building(door.Value, minx, miny, maxx, maxy); if (poi != null) list.Add(poi);
            }
            if (TerrainMap.Landmarks != null)
                foreach (var l in TerrainMap.Landmarks)
                {
                    if (l.Name.StartsWith("arrive:") || l.Name.StartsWith("stash:")) continue;
                    var b = list.FirstOrDefault(o => o.InX >= 0 && l.X >= o.MinX - 3 && l.X <= o.MaxX + 3 && l.Y >= o.MinY - 3 && l.Y <= o.MaxY + 3 && o.Name.StartsWith("building"));
                    if (b != null) b.Name = l.Name;   // "Bunkhouse" is the building next to it: one place, not two
                    else list.Add(new Poi { Name = l.Name, Kind = "landmark", X = l.X, Y = l.Y, Cap = 2 });
                }
            return list;
        }

        static bool IsWall(int x, int y) { var t = TerrainMap.GetTile(x, y); return t.Type == TileType.Solid && Built.Contains(t.Look ?? ""); }

        // the tile outside the door and the open floor nearest the middle that the inside of the door reaches (null: no room behind it)
        static Poi Building((int x, int y) door, int minx, int miny, int maxx, int maxy)
        {
            bool Room(int x, int y) => x > minx && x < maxx && y > miny && y < maxy && TerrainMap.CanEnterTile(x, y) && TerrainMap.GetTile(x, y).Type != TileType.Door;
            (int x, int y)? outside = null, start = null;
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int nx = door.x + dx, ny = door.y + dy;
                if (Room(nx, ny)) start ??= (nx, ny);
                else if ((nx <= minx || nx >= maxx || ny <= miny || ny >= maxy) && TerrainMap.CanEnterTile(nx, ny) && TerrainMap.GetTile(nx, ny).Type != TileType.Door) outside ??= (nx, ny);
            }
            if (start == null || outside == null) return null;
            var q = new Queue<(int x, int y)>(); var got = new HashSet<(int, int)> { start.Value }; q.Enqueue(start.Value);
            while (q.Count > 0 && got.Count < 400)
            {
                var (x, y) = q.Dequeue();
                foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { var n = (x + dx, y + dy); if (Room(n.Item1, n.Item2) && got.Add(n)) q.Enqueue(n); }
            }
            if (got.Count < 4) return null;   // a closet
            int cx = (minx + maxx) / 2, cy = (miny + maxy) / 2; var spot = got.OrderBy(t => System.Math.Abs(t.Item1 - cx) + System.Math.Abs(t.Item2 - cy)).First();
            return new Poi { Name = $"building {cx},{cy}", Kind = "building", X = outside.Value.x, Y = outside.Value.y, InX = spot.Item1, InY = spot.Item2, Cap = got.Count >= 60 ? 2 : 1, MinX = minx, MinY = miny, MaxX = maxx, MaxY = maxy };
        }
    }
}
