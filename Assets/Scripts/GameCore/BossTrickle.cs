// 2026-12-11 (Yan: "a constant presence of husks to keep the other players occupied while the Verger focuses one of them" - yes; melee humans for the Scrap King - yes; Spool - no): while two or more players
// are alive, a duel boss lets one add in through a door every few seconds, up to 3 alive per player beyond the first. The Verger's are husks (500 HP, a club); the King's are Raiders with a club. Alone, nothing
// changes (the Verger keeps his two waves). They are ordinary units, so the enemy mirrors carry them to a co-op client; the host alone spawns them. Not built: steering them at the players the boss is NOT hunting
// (they go for the nearest player like any enemy).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using GameData;

namespace GameCore
{
    public static class BossTrickle
    {
        public const float Every = 8f; public const int PerExtraPlayer = 3;
        static readonly HashSet<HumanEnemy> Adds = new HashSet<HumanEnemy>();
        public static void Reset() => Adds.Clear();
        public static int Cap(int players) => players < 2 ? 0 : PerExtraPlayer * (players - 1);
        static int CapFor(Boss.Fight f, int players) => f.Def == ArrayCommander.Def ? 3 + PerExtraPlayer * (players - 1) : Cap(players);   // after the peak even a lone player gets a trickle
        static bool Wants(Boss.Fight f) => f.Def == Boss.Verger || f.Def == Boss.King || f.Def == ArrayCommander.Def && ArrayCommander.Peaked(f);       // the Commander's door-fed Fanatics start when the song peaks

        /// <summary>Rt.TargetOf: a trickle add goes for the nearest player the boss is NOT hunting (the boss hunts the nearest one to him), so they keep the others busy; null for anyone else, or when only one player stands.</summary>
        public static Player Aim(ICombatant e)
        {
            if (!(e is HumanEnemy a) || Adds.Count == 0 || !Adds.Contains(a)) return null;
            Boss.Fight bf = null; for (int i = 0; i < Boss.Fights.Count; i++) { var f = Boss.Fights[i]; if (Wants(f) && !f.Gone && !f.Mirror) { bf = f; break; } }
            if (bf == null) return null;
            Player hunted = null; int hd = int.MaxValue, n = 0; foreach (var q in Player.All) { if (!q.IsAlive() || Body.Down(q)) continue; n++; int d = CombatantUtil.Distance(bf.Unit, q); if (d < hd) { hd = d; hunted = q; } }
            if (n < 2) return null;
            Player best = null; int bd = int.MaxValue; foreach (var q in Player.All) { if (!q.IsAlive() || Body.Down(q) || q == hunted) continue; int d = CombatantUtil.Distance(a, q); if (d < bd) { bd = d; best = q; } }
            return best;
        }
        public static int Alive() { int n = 0; foreach (var a in Adds) if (a.IsAlive()) n++; return n; }

        /// <summary>Boss.TickAll for every fight: one timer compare when nothing is due.</summary>
        public static void Tick(Boss.Fight f)
        {
            if (f.Mirror || Net.Client || !Wants(f) || f.Gone || f.Finished || f.Broken || f.Stalking) return;
            float now = Time.time; if (now < f.TrickleAt) return; f.TrickleAt = now + Every;
            if (now < f.BreatherUntil || now < f.ChangeUntil || now < f.StaggerUntil) return;
            var players = Player.All.Where(q => q.IsAlive()).ToList(); int cap = CapFor(f, players.Count); if (cap == 0) return;
            Adds.RemoveWhere(a => !a.IsAlive());
            int husks = f.Def == Boss.Verger ? EncounterState.Enemies.Count(e => Husk.Is(e) && e.IsAlive()) : Adds.Count; if (husks >= cap) return;
            var doors = VergerHusks.Entrances(f.Unit, players); int x = 0, y = 0; bool ok = false;
            var occupied = new HashSet<(int, int)>(EncounterState.Enemies.Where(e => e.IsAlive()).Select(e => (e.X, e.Y))); foreach (var q in Player.All) occupied.Add((q.X, q.Y));
            for (int i = 0; i < 8 && !ok; i++)
            {
                if (doors.Count > 0) { var d = doors[i % doors.Count]; (x, y) = TerrainMap.FindNearestEnterable(d.x + Random.Range(-1, 2), d.y + Random.Range(-1, 2)); if (System.Math.Max(System.Math.Abs(x - d.x), System.Math.Abs(y - d.y)) > 4) continue; }
                else { var t = players[Random.Range(0, players.Count)]; float ang = Random.value * Mathf.PI * 2f, r = Random.Range(12f, 16f); (x, y) = TerrainMap.FindNearestEnterable(t.X + Mathf.RoundToInt(Mathf.Cos(ang) * r), t.Y + Mathf.RoundToInt(Mathf.Sin(ang) * r)); }
                if (occupied.Contains((x, y)) || players.Any(q => System.Math.Max(System.Math.Abs(q.X - x), System.Math.Abs(q.Y - y)) < 8)) continue; ok = true;
            }
            if (!ok) return;
            HumanEnemy a;
            if (f.Def == Boss.Verger) { a = Husk.Make(f.Def.HuskTier, false); Husk.Shamble(a); }
            else if (f.Def == ArrayCommander.Def)
            {
                var (w, _) = EncounterGeneration.PickFactionLoadout("Obelisk", "Expert", 5, false);
                a = new HumanEnemy("Fanatic", 0, 0, "Obelisk", "Expert", w, ArmorDatabase.Get("tier5", "ArraySuit"));
            }
            else
            {
                var (_, armor) = EncounterGeneration.PickFactionLoadout("Raiders", "Experienced", 2, false);
                a = new HumanEnemy("Scrap raider", 0, 0, "Raiders", "Experienced", null, armor);
                if (WeaponDatabase.Categories["melee"].TryGetValue("Hammer", out var wd)) a.EquipWeaponFromDb(wd);
            }
            a.X = x; a.Y = y; a.IsAggroed = true; Rt.SetOffset(a, 0f, 0f); EncounterState.Enemies.Add(a); Adds.Add(a);
        }
    }
}
