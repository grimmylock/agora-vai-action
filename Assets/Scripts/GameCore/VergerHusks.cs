// 2026-12-02 (Yan, on the Verger: "he used a radio to call reinforcements in my fight but I'm not sure he should; since he's the end boss of the husk extermination thing he could call husks over to distract the players
// during the fight, maybe 5 husks and +5 for each player in co-op"; then: "the husks spawn out of nowhere around the player instead of coming through the doors, and they're way too aggressive and accurate, lower their hp to 500 and make them more zombie like"): at each share of his health in Def.HuskWaves (the Verger: 75 % and 35 %) he stops and calls the husks (a bark, a log line), and 5 per player
// (5 solo, 10 for two ...) walk in from 8-14 tiles out, aggroed, to pull you off him. A boss never radios for backup any more (TurnLoop.RadioForHelp skips bosses). Never more husks alive at once than a wave.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class VergerHusks
    {
        public const int PerPlayer = 5;
        public static int CountFor(int players) => PerPlayer * Mathf.Max(1, players);

        /// <summary>From Boss.Tick when he is free to pick a move: true if he spends this beat calling a wave.</summary>
        public static bool Tick(Boss.Fight f)
        {
            var d = f.Def; if (d.HuskWaves == null || f.Waves >= d.HuskWaves.Length) return false;
            var h = f.Unit; if (h.Hp > d.Hp * d.HuskWaves[f.Waves]) return false;
            f.Waves++; Call(f); return true;
        }

        /// <summary>Where a wave comes in: every door tile and map exit within 45 tiles of him that is at least 9 tiles from every player, the ones nobody can see first (nothing pops up in front of you). Empty if the map has none.</summary>
        public static System.Collections.Generic.List<(int x, int y)> Entrances(HumanEnemy boss, System.Collections.Generic.List<Player> players)
        {
            var all = new System.Collections.Generic.List<(int x, int y)>();
            for (int y = boss.Y - 45; y <= boss.Y + 45; y++) for (int x = boss.X - 45; x <= boss.X + 45; x++) { var t = TerrainMap.GetTile(x, y); if (t != null && t.Type == TileType.Door) all.Add((x, y)); }
            if (TerrainMap.Exits != null) foreach (var e in TerrainMap.Exits) if (System.Math.Abs(e.X - boss.X) <= 45 && System.Math.Abs(e.Y - boss.Y) <= 45) all.Add((e.X, e.Y));
            all = all.Where(d => players.All(q => CombatantUtil.Distance(q, d.x, d.y) >= 9)).OrderBy(d => Random.value).ToList();
            var hidden = all.Where(d => !Vision.Sees(d.x, d.y)).ToList();
            return hidden.Count > 0 ? hidden : all;
        }

        public static int Call(Boss.Fight f)
        {
            var h = f.Unit; var players = Player.All.Where(q => q.IsAlive()).ToList(); if (players.Count == 0) return 0;
            int want = CountFor(Player.All.Count), alive = EncounterState.Enemies.Count(e => Husk.Is(e) && e.IsAlive()); int n = Mathf.Max(0, want - alive);
            var occupied = new System.Collections.Generic.HashSet<(int, int)>(EncounterState.Enemies.Where(e => e.IsAlive()).Select(e => (e.X, e.Y))); foreach (var q in Player.All) occupied.Add((q.X, q.Y));
            int placed = 0;
            var doors = Entrances(h, players);                                       // the doors (and the map's exits) they come through, out of everyone's sight first
            for (int i = 0; i < n * 8 && placed < n; i++)
            {
                int x, y;
                if (doors.Count > 0) { var d = doors[i % doors.Count]; (x, y) = TerrainMap.FindNearestEnterable(d.x + Random.Range(-1, 2), d.y + Random.Range(-1, 2)); }
                else { var t = players[Random.Range(0, players.Count)]; float ang = Random.value * Mathf.PI * 2f, r = Random.Range(12f, 16f); (x, y) = TerrainMap.FindNearestEnterable(t.X + Mathf.RoundToInt(Mathf.Cos(ang) * r), t.Y + Mathf.RoundToInt(Mathf.Sin(ang) * r)); }
                if (doors.Count > 0 && CombatantUtil.Distance(new HumanEnemy("", x, y, Husk.Faction, "Rookie", null, null), doors[i % doors.Count].x, doors[i % doors.Count].y) > 4) continue;   // (no walkable ground beside that door: not there)
                if (occupied.Contains((x, y)) || players.Any(q => CombatantUtil.Distance(q, new HumanEnemy("", x, y, Husk.Faction, "Rookie", null, null)) < 8)) continue;
                var hk = Husk.Make(f.Def.HuskTier, placed == 0); Husk.Shamble(hk); hk.X = x; hk.Y = y; hk.IsAggroed = true; Rt.SetOffset(hk, 0f, 0f); EncounterState.Enemies.Add(hk); occupied.Add((x, y)); placed++;
            }
            Banter.Say(h, "THE BELL CALLS THEM. COME.", 1);
            var mc = Melee.ChargeOf(h); mc.Move = 0; mc.From = -1f; mc.Red = false; mc.SwingFrom = Time.time; f.CallUntil = Time.time + 1.2f;      // the scythe raised while he calls
            CombatFx.SoundAt("boss_sting", h.X, h.Y, 0.7f, 0.5f);
            GameLog.Event(placed > 0 ? $"The Verger calls: {placed} husks come dragging in through the doors." : "The Verger calls, but nothing answers.");
            f.NextMoveAt = Time.time + 1.6f; return placed;
        }
    }
}
