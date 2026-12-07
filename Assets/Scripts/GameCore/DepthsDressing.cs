// 2026-11-30 (Yan: "add some scripted husk placements, a few per room is ok"): the Depths' redone levels (ArtSource/plans/depths_v2_*.txt) mark their rooms with the plan letter 'X' (a husk post; read straight from the plan: landmark names are unique, so they cannot hold many); the first time you stand on that level, a few Husks (the story's pale people, `Husk.Make`) are put round each post. They are the facility's own: they lurk (not aggroed) until
// they notice you like any enemy. Once per level per world (a Story flag), so killing them leaves the level quiet. Dead scientists (Yan: 'bodies wearing scientific armour, like the one in the eel's arena, not a random art-style prop'): the plan letter 'B' marks one; the first time you stand on the level a HumanEnemy corpse (Hp 0) in a Lab Coat lies there, built exactly like the drowned crewman on the eel's slab (`EelBoss.SpawnSump`), so it is drawn by the unit sprites, lies like a corpse and is lootable.
// Reads the level's plan from TierDungeons.LabPlans (or `PlanOverride`, for the harness): harmless on the old Depths plans, which have no X or B.
using System.Linq;
using UnityEngine;
using GameData;

namespace GameCore
{
    public static class DepthsDressing
    {
        public static System.Func<string, string[]> PlanOverride;   // harness: the redone plans before they replace the live ones
        static readonly string[] Names = { "Dead researcher", "Dead technician", "Dead lab assistant", "Dead pump engineer" };
        static readonly string[] Levels = { "sub_station_depths_1", "sub_station_depths_2", "sub_station_depths_3" };

        /// <summary>Per game minute (TurnLoop.TickAwareness). Cheap: one string compare off the Depths.</summary>
        public static void Tick()
        {
            string z = TerrainMap.ZoneId; if (z == null || System.Array.IndexOf(Levels, z) < 0) return;
            var rows = PlanOverride?.Invoke(z) ?? (TierDungeons.LabPlans.TryGetValue(z, out var lp) ? lp : null); if (rows == null) return;
            var bodies = new System.Collections.Generic.List<(int x, int y)>(); var posts = new System.Collections.Generic.List<(int x, int y)>();
            for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) { if (rows[y][x] == 'B') bodies.Add((x, y)); else if (rows[y][x] == 'X') posts.Add((x, y)); }
            string bflag = "depths_bodies_" + z;
            if (bodies.Count > 0 && !Story.Has(bflag))
            {
                Story.Set(bflag); var coat = ArmorDatabase.Tiers.Values.SelectMany(t => t.Values).FirstOrDefault(a => a.Name == "Lab Coat"); int k = 0;
                foreach (var l in bodies)
                    EncounterState.Enemies.Add(new HumanEnemy(Names[(l.x + l.y + k++) % Names.Length], l.x, l.y, "Surveyors", "Rookie", null, coat) { Hp = 0 });
            }
            string flag = "depths_husks_" + z; if (posts.Count == 0 || Story.Has(flag)) return;
            Story.Set(flag);
            int extra = Mathf.Max(0, Player.All.Count - 1);                                       // co-op: one more husk per extra player in a room
            foreach (var p in posts)
            {
                int n = 2 + (Mathf.Abs(p.x * 31 + p.y * 17) % 2) + extra;                          // 2 or 3 a post, decided by where it is (same on every run)
                int placed = 0;
                for (int r = 0; r <= 4 && placed < n; r++)
                    for (int oy = -r; oy <= r && placed < n; oy++) for (int ox = -r; ox <= r && placed < n; ox++)
                    {
                        if (System.Math.Max(System.Math.Abs(ox), System.Math.Abs(oy)) != r) continue;
                        int x = p.x + ox, y = p.y + oy;
                        if (!TerrainMap.CanEnterTile(x, y) || EncounterState.Enemies.Any(e => e.X == x && e.Y == y) || Player.All.Any(q => q.X == x && q.Y == y)) continue;
                        var h = Husk.Make(3, placed == 0); h.X = x; h.Y = y; Rt.SetOffset(h, 0f, 0f); EncounterState.Enemies.Add(h); placed++;
                    }
            }
        }
    }
}
