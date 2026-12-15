// 2026-12-15 (Yan's Calm Voice fight, step 1; story/CALM_VOICE_BOSS_NOTES.md): the Last Gate is a laboratory (ZoneLayoutRecipes.ReactorCore) with a corridor out of each side. A machine gun stands at each corridor mouth
// (Emplacement floor guns, E to man them) and during the fight hordes are called out of the two caves at the corridors' far ends. Horde size grows with the living players (PerCavePerPlayer each cave).
// Yan: "Solo the boss retreats during horde sections, 2 players or more the boss stays during horde calls." The retreat is a withdrawal (Boss.Withdraw: untouchable, does nothing) for SoloRetreat seconds.
// Co-op (built in): all of it runs on the host; the mutants reach clients as mirrors, the withdrawal rides the boss's breather flag, the guns are driven by a joined player's E (PlayerController) and their input; no wire byte of its own.
// ponytail (NOT built): the Giant Door's other-self and the creeping corruption (steps 3-4), the duel's rework (step 2), a visible gate on the caves, the gun's art (you hold a normal LMG, no tripod), every number is a guess.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class CalmArena
    {
        public const string Centre = "Calm Arena", GunW = "Gun West", GunE = "Gun East", HordeW = "Horde West", HordeE = "Horde East", Door = "Giant Door";
        public const float FirstCall = 15f, EveryCall = 45f, SoloRetreat = 25f; public const int PerCavePerPlayer = 3;
        static readonly string[] Pool = { "BlindMaw", "BlindMaw", "BlindMaw", "PallidProwler", "PallidProwler", "PallidProwler", "VeilProwler", "VeilProwler", "DreadProwler", "DreadProwler" };   // Tier 1-4's pack mutants, weighted to the small ones
        static List<Emplacement.Gun> _guns = new List<Emplacement.Gun>(); static object _forMap; static float _next = -1f; static int _calls;
        public static int Calls => _calls;

        public static void Reset() { _guns = new List<Emplacement.Gun>(); _forMap = null; _next = -1f; _calls = 0; }

        static LandmarkInstance Lm(string name) => TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == name);
        /// <summary>The Reactor Core is loaded (it has the arena).</summary>
        public static bool On => Tier7Story.OnReactor && Lm(Centre) != null;

        /// <summary>The two floor guns, built from their landmarks the first time after a map loads (Emplacement.All).</summary>
        public static IEnumerable<Emplacement.Gun> Guns
        {
            get
            {
                if (!On) return Enumerable.Empty<Emplacement.Gun>();
                if (!ReferenceEquals(_forMap, TerrainMap.Landmarks)) { _forMap = TerrainMap.Landmarks; _guns = new[] { GunW, GunE }.Select(Lm).Where(l => l != null).Select(l => new Emplacement.Gun { Tx = l.X, NookY = l.Y, StepsY = l.Y, Floor = true }).ToList(); }
                return _guns;
            }
        }

        /// <summary>Every frame on the host (Rt.WorldTick): while the Calm Voice fights, a horde call after FirstCall seconds and every EveryCall seconds.</summary>
        public static void Tick(float dt)
        {
            if (Net.Client) return;
            var f = CalmVoiceBoss.Current;
            if (f == null || f.Mirror || f.Broken || f.Finished || f.Gone || !On) { _next = -1f; if (f == null) _calls = 0; return; }
            float now = Time.time;
            if (_next < 0f) _next = now + FirstCall;
            if (now < _next) return;
            _next = now + EveryCall; Call(f, now);
        }

        /// <summary>A horde is called out of both caves; alone, he steps out of the way meanwhile.</summary>
        public static void Call(Boss.Fight f, float now)
        {
            int alive = Mathf.Max(1, Player.All.Count(p => p.IsAlive())); _calls++;
            Spawn(HordeW, PerCavePerPlayer * alive); Spawn(HordeE, PerCavePerPlayer * alive);
            GameLog.Event("Grates grind open down both corridors. Something is coming.");
            if (alive == 1) { Boss.Withdraw(f, SoloRetreat, now); Banter.Say(f.Unit, "Let them come first.", 3); }
        }

        static void Spawn(string cave, int n)
        {
            var l = Lm(cave); if (l == null) return;
            var list = new List<Mutant>();
            for (int i = 0; i < n; i++)
            {
                string key = Pool[Random.Range(0, Pool.Length)]; MutantDef d = null;
                foreach (var t in MutantDatabase.Tiers.Values) if (t.TryGetValue(key, out d)) break;
                if (d != null) list.Add(EncounterGeneration.CreateMutantFromDb(d, 0, 0));
            }
            if (list.Count == 0) return;
            int k = 0;                                                                                                   // shortcut: straight into the world (no squad), so a save in the middle of a call does not keep them; upgrade if Yan wants a save mid-fight
            foreach (var m in list) { var (fx, fy) = TerrainMap.FindNearestEnterable(l.X + (k % 4) * 2 - 3, l.Y + (k / 4) * 2 - 2, 8); m.X = fx; m.Y = fy; m.IsAggroed = true; EncounterState.Enemies.Add(m); Rt.SetOffset(m, 0f, 0f); k++; }
        }
    }
}
