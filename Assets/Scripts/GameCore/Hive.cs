// 2026-12-17 (Yan: the Orderly's finale becomes the hive; ORDERLY_SWARM_PLAN.md, HIVE_PLAN.md): the Autopsy Theatre after the hive door has shut. Five HATCHERIES sit along the north wall, each a rooted
// Mutant ("Hatchery", MutantDatabase.Wards, so it rides the normal enemy mirror in co-op). A live hatchery keeps hatching real Orderlies (the same mutants the swarm breaks off, counted in Swarm.Real so the
// flame burns them too); the torch is the answer (Swarm.Scorch burns the hatcheries as well); every hatchery that dies refuels the torch a little and speeds up the rest. All five dead = the Orderly is done.
// No queen (Yan, 2026-12-17: "lets try without one for now"). Host only (a client sees the mutants, never ticks them).
// shortcut: fixed positions along the wall (not read from the growth's mounds), a code-drawn sac (ArtSource/make_hatchery.py), no death scene.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Hive
    {
        public const string Name = "Hatchery";
        public const int PerPlayerCap = 8; public const float SlowEvery = 3f, FastEvery = 1f, FuelBack = 40f, FuelPerSec = 2f, HatcheryHp = 8000f;
        // 2026-12-18 (Yan): split over two walls (3 north, 2 south); FIRE only (the torch's 800 dps = about 10 s, a molotov pool is slower), bullets are undone every frame; ONE hatch every 3 s that falls to one a second as they die; plenty of fuel in here (2/s, +40 per sac, a full tank at the door; an empty tank fills back to Swarm.Reserve with the trigger up).
        static readonly int[] Xs = { 161, 169, 177, 166, 174 }, Ys = { 7, 7, 7, 31, 31 };
        static readonly Dictionary<Mutant, int> FireHp = new Dictionary<Mutant, int>();
        public static readonly List<Mutant> Sacs = new List<Mutant>(); public static bool Active; static float _next, _last; static int _dead;
        // ---- its pictures (2026-12-31, ArtSource/blender/hive): the hatchery's own tile says whole, burning or burnt; the host sets it, the tile log carries it to friends, late ones too (DoorAnim.Log), and it is saved with the map
        static readonly string[] Pieces = { "n0", "n1", "n2", "s0", "s1" }; static readonly float[] BurnUntil = new float[5]; static readonly string[] _state = new string[5]; static readonly Dictionary<Mutant, int> No = new Dictionary<Mutant, int>();
        public static string StateOf(string piece)
        {
            int k = System.Array.IndexOf(Pieces, piece); var look = k < 0 ? null : TerrainMap.GetTile(Xs[k], Ys[k])?.Look; return look != null && look.EndsWith("_burnt", System.StringComparison.Ordinal) ? "burnt" : look != null && look.EndsWith("_burning", System.StringComparison.Ordinal) ? "burning" : "whole";
        }
        static void SetState(int k, string state) { if ((object)_state[k] == state) return; _state[k] = state; string look = "hive_" + Pieces[k] + "_" + state; if (TerrainMap.ZoneId == OrderlyBoss.MorgueZone && TerrainMap.GetTile(Xs[k], Ys[k]).Look != look) TerrainMap.SetTileType(Xs[k], Ys[k], TileType.HardCover, look); }
        /// <summary>That hatchery's state changed (here or at the host): all its pictures are drawn again.</summary>
        public static void Redraw(string look) { var q = look.Split('_'); foreach (var (x, y, _, l) in TierDungeons.TheatrePieces) if (l.StartsWith("hivepart_" + q[1] + "_", System.StringComparison.Ordinal)) TerrainMap.DirtyTiles.Add((x, y)); }
        /// <summary>A tile the modelled resin fills over the knee: nobody walks, climbs or vaults it, a round below head height stops in it, nothing but fire marks it. The low growth round it is only a picture.</summary>
        public static bool Resin(TerrainTile t) => t != null && t.Type == TileType.HardCover && t.Look != null && (t.Look == "resin" || t.Look.StartsWith("hive", System.StringComparison.Ordinal) || t.Look.StartsWith("duct_", System.StringComparison.Ordinal));      // (a duct on the wall behind it keeps its own picture)
        public static bool Is(Mutant m) => m != null && m.Name == Name;

        public static void Reset() { for (int k = 0; k < Sacs.Count; k++) EncounterState.Enemies.Remove(Sacs[k]); Sacs.Clear(); FireHp.Clear(); No.Clear(); System.Array.Clear(_state, 0, 5); Active = false; _dead = 0; }
        /// <summary>Fire damage (the torch, a molotov pool): the only thing that hurts a hatchery. Called by Swarm.Burn.</summary>
        public static void Burned(Mutant m, int dmg) { if (!FireHp.TryGetValue(m, out var hp)) hp = m.Hp; hp = Mathf.Max(0, hp - dmg); FireHp[m] = hp; m.Hp = hp; if (No.TryGetValue(m, out int k)) BurnUntil[k] = Time.time + 1.2f; }

        public static void Start()
        {
            Reset(); if (!GameData.MutantDatabase.Wards.TryGetValue(Name, out var def)) return;
            for (int k = 0; k < Xs.Length; k++) { var m = new Mutant(Name, Xs[k], Ys[k], def) { IsAggroed = true }; m.X = Xs[k]; m.Y = Ys[k]; m.Hp = (int)HatcheryHp; Rt.SetOffset(m, 0f, 0f); EncounterState.Enemies.Add(m); Sacs.Add(m); No[m] = k; BurnUntil[k] = 0f; SetState(k, "whole"); FireHp[m] = m.Hp; }
            if (!Net.Client) Swarm.Resupply(true);
            Active = true; _last = Time.time; _next = Time.time + 4f; Boss.NameCard("THE HIVE", "Five hatcheries on two walls"); Sfx.Play("boss_sting", null, 1f, 0f);
            GameLog.Event("The hive door slams behind you. Along the north and south walls, five amber sacs swell and split, and something small and grey climbs out of each.");
        }

        public static void Tick(float now)
        {
            if (!Active || Net.Client || TerrainMap.ZoneId != OrderlyBoss.MorgueZone) return;
            foreach (var kv in No) SetState(kv.Value, !Sacs.Contains(kv.Key) || !kv.Key.IsAlive() ? "burnt" : now < BurnUntil[kv.Value] ? "burning" : "whole");
            float dt = Mathf.Min(0.2f, now - _last); _last = now; Swarm.PassTorch(); for (int p = 0; p < Player.All.Count; p++) Swarm.FillReserve(Player.All[p], now, dt);
            for (int k = 0; k < Sacs.Count; k++) if (FireHp.TryGetValue(Sacs[k], out var fh) && Sacs[k].Hp > 0 && Sacs[k].Hp < fh) Sacs[k].Hp = fh;   // a bullet does nothing: only fire counts
            for (int k = Sacs.Count - 1; k >= 0; k--)
                if (!Sacs[k].IsAlive() || !EncounterState.Enemies.Contains(Sacs[k]))
                {
                    Sacs.RemoveAt(k); _dead++; foreach (var p in new List<Player>(Swarm.Fuel.Keys)) Swarm.Fuel[p] = Mathf.Min(Swarm.FuelMax, Swarm.Fuel[p] + FuelBack);
                    GameLog.Event(Sacs.Count > 0 ? "A hatchery bursts, and the gas in the room catches the torch's heat. The rest of them shudder and hatch faster." : "The last hatchery bursts. The room goes quiet, and the grey things stop where they stand.");
                }
            if (Sacs.Count == 0) { End(); return; }
            int alive = 0; for (int p = 0; p < Player.All.Count; p++) if (Player.All[p].IsAlive()) alive++;
            if (alive == 0 || now < _next || Swarm.Real.Count >= PerPlayerCap * alive || !GameData.MutantDatabase.Wards.TryGetValue("Orderly", out var def)) return;
            var sac = Sacs[Random.Range(0, Sacs.Count)]; var (bx, by) = TerrainMap.FindNearestEnterable(sac.X, sac.Y + (sac.Y < 19 ? 2 : -2));
            var o = new Mutant(def.Name, bx, by, def) { IsAggroed = true }; EncounterState.Enemies.Add(o); Swarm.Real.Add(o);
            _next = now + Mathf.Lerp(SlowEvery, FastEvery, _dead / (float)(Xs.Length - 1));                // 3 s a hatch with all five alive, 1 s with one left
        }

        static void End()
        {
            foreach (var k in No.Values) SetState(k, "burnt");
            Active = false; for (int k = 0; k < Swarm.Real.Count; k++) EncounterState.Enemies.Remove(Swarm.Real[k]); Swarm.Real.Clear(); Swarm.Stop(); Story.Set(OrderlyBoss.Done);
            foreach (var p in Player.All) p.AddItem(new InventoryItem { Id = "orderly_tag", Name = OrderlyBoss.Trophy, Type = "misc", Qty = 1, WeightKg = 0.1f, Price = 4200 });
            Story.Journal("The Orderly: the Hospital Morgue was a nest. The hatcheries on the Theatre's wall are burnt out, and the grey things that tended them are still. A ward name tag lies in the ash.");
            TurnLoop.CheckCombatEnd();
        }
    }
}
