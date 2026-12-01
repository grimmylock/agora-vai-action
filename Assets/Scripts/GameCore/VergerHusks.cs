// 2026-12-02 (Yan, on the Verger: "he used a radio to call reinforcements in my fight but I'm not sure he should; since he's the end boss of the husk extermination thing he could call husks over to distract the players
// during the fight, maybe 5 husks and +5 for each player in co-op"): at each share of his health in Def.HuskWaves (the Verger: 75 % and 35 %) he stops and calls the husks (a bark, a log line), and 5 per player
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

        public static int Call(Boss.Fight f)
        {
            var h = f.Unit; var players = Player.All.Where(q => q.IsAlive()).ToList(); if (players.Count == 0) return 0;
            int want = CountFor(Player.All.Count), alive = EncounterState.Enemies.Count(e => Husk.Is(e) && e.IsAlive()); int n = Mathf.Max(0, want - alive);
            var occupied = new System.Collections.Generic.HashSet<(int, int)>(EncounterState.Enemies.Where(e => e.IsAlive()).Select(e => (e.X, e.Y))); foreach (var q in Player.All) occupied.Add((q.X, q.Y));
            int placed = 0;
            for (int i = 0; i < n * 6 && placed < n; i++)
            {
                var t = players[Random.Range(0, players.Count)]; float ang = Random.value * Mathf.PI * 2f, r = Random.Range(8f, 14f);
                var (x, y) = TerrainMap.FindNearestEnterable(t.X + Mathf.RoundToInt(Mathf.Cos(ang) * r), t.Y + Mathf.RoundToInt(Mathf.Sin(ang) * r));
                if (occupied.Contains((x, y)) || players.Any(q => CombatantUtil.Distance(q, new HumanEnemy("", x, y, Husk.Faction, "Rookie", null, null)) < 5)) continue;
                var hk = Husk.Make(f.Def.HuskTier, placed == 0); hk.X = x; hk.Y = y; hk.IsAggroed = true; Rt.SetOffset(hk, 0f, 0f); EncounterState.Enemies.Add(hk); occupied.Add((x, y)); placed++;
            }
            Banter.Say(h, "THE BELL CALLS THEM. COME.", 1);
            GameLog.Event(placed > 0 ? $"The Verger calls: {placed} husks drag themselves toward you." : "The Verger calls, but nothing answers.");
            f.NextMoveAt = Time.time + 1.6f; return placed;
        }
    }
}
