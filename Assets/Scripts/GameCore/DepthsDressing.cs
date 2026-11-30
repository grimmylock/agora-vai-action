// 2026-11-30 (Yan: "add some scripted husk placements, a few per room is ok"): the Depths' redone levels (ArtSource/plans/depths_v2_*.txt) mark their rooms with the plan letter 'X', a landmark
// "Husk Post"; the first time you stand on that level, a few Husks (the story's pale people, `Husk.Make`) are put round each post. They are the facility's own: they lurk (not aggroed) until
// they notice you like any enemy. Once per level per world (a Story flag), so killing them leaves the level quiet. Dead scientists are plain props in the plan (letters Θ and Λ), no code.
// Only runs on levels whose map has "Husk Post" landmarks: harmless on the old Depths plans.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class DepthsDressing
    {
        public const string Post = "Husk Post";
        static readonly string[] Levels = { "sub_station_depths_1", "sub_station_depths_2", "sub_station_depths_3" };

        /// <summary>Per game minute (TurnLoop.TickAwareness). Cheap: one string compare off the Depths.</summary>
        public static void Tick()
        {
            string z = TerrainMap.ZoneId; if (z == null || System.Array.IndexOf(Levels, z) < 0) return;
            string flag = "depths_husks_" + z; if (Story.Has(flag)) return;
            var posts = TerrainMap.Landmarks.Where(l => l.Name == Post).ToList(); if (posts.Count == 0) return;
            Story.Set(flag);
            int extra = Mathf.Max(0, Player.All.Count - 1);                                       // co-op: one more husk per extra player in a room
            foreach (var p in posts)
            {
                int n = 2 + (Mathf.Abs(p.X * 31 + p.Y * 17) % 2) + extra;                          // 2 or 3 a post, decided by where it is (same on every run)
                int placed = 0;
                for (int r = 0; r <= 4 && placed < n; r++)
                    for (int oy = -r; oy <= r && placed < n; oy++) for (int ox = -r; ox <= r && placed < n; ox++)
                    {
                        if (System.Math.Max(System.Math.Abs(ox), System.Math.Abs(oy)) != r) continue;
                        int x = p.X + ox, y = p.Y + oy;
                        if (!TerrainMap.CanEnterTile(x, y) || EncounterState.Enemies.Any(e => e.X == x && e.Y == y) || Player.All.Any(q => q.X == x && q.Y == y)) continue;
                        var h = Husk.Make(3, placed == 0); h.X = x; h.Y = y; Rt.SetOffset(h, 0f, 0f); EncounterState.Enemies.Add(h); placed++;
                    }
            }
        }
    }
}
