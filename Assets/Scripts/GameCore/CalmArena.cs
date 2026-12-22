// 2026-12-15 (Yan's Calm Voice fight, step 1; story/CALM_VOICE_BOSS_NOTES.md): the Last Gate is a laboratory (ZoneLayoutRecipes.ReactorCore) with a corridor out of each side. A machine gun stands at each corridor mouth
// (Emplacement floor guns, E to man them) and during the fight hordes are called out of the two caves at the corridors' far ends. Horde size grows with the living players (PerCavePerPlayer each cave).
// Yan: "Solo the boss retreats during horde sections, 2 players or more the boss stays during horde calls." The retreat is a withdrawal (Boss.Withdraw: untouchable, does nothing) until the called horde is dead, SoloRetreat seconds at most.
// Co-op (built in): all of it runs on the host; the mutants reach clients as mirrors, the withdrawal rides the boss's Extra (NetExtra / FromNet), the guns are driven by a joined player's E (PlayerController) and their input.
// 2026-12-19 (step 3, "the cheap giant", co-op built in): the creeping corruption (slowing violet patches on the floor from the first blow, MaxBlots at most) and, once he reaches his second phase, the giant skinless
// other-self at the Giant Door: every GiantEvery s a FIST (a disc on up to 3 different players), an ARM (a lane from the door to a player) or the FACE (a cone from the door), all Hazards-kit markers (so they ride the hazard block to
// every client; the harness checks the round trip). No sprite yet (the markers are the giant), no camera zoom. ponytail (NOT built): the giant's art and face/arm animation, the camera zoom, a visible gate on the caves, the gun's art (normal LMG), every number is a guess.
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
        static readonly List<Mutant> _horde = new List<Mutant>();   // the last call's mutants
        public static int Calls => _calls;

        public const float GiantEvery = 7f, GiantTele = 1.7f, FistR = 3.0f, ArmWidth = 2.4f, FaceReach = 20f, FaceSpan = 46f, BlotEvery = 12f, BlotLife = 70f, BlotR = 2.2f;
        public const int MaxBlots = 8, FistDamage = 120, ArmDamage = 100, FaceDamage = 80;
        static float _giantNext = -1f, _blotNext = -1f; static int _giantN; static bool _giantSaid;
        public static int GiantAttacks => _giantN;

        public static void Reset() { _guns = new List<Emplacement.Gun>(); _forMap = null; _next = -1f; _calls = 0; _horde.Clear(); _giantNext = _blotNext = -1f; _giantN = 0; _giantSaid = false; }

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
            float now = Time.time; Corrupt(f, now); if (f.Phase >= 2) Giant(f, now);
            if (Boss.Away(f.Unit) && HordeDead()) { Boss.Return(f, now); Banter.Say(f.Unit, "Enough. My turn.", 3); }
            if (_next < 0f) _next = now + FirstCall;
            if (now < _next) return;
            _next = now + EveryCall; Call(f, now);
        }

        /// <summary>The creeping corruption: a violet patch every BlotEvery s (at most MaxBlots at once), anywhere within the room; it slows whoever stands in it. Harmless to look at, a pest to cross.</summary>
        static void Corrupt(Boss.Fight f, float now)
        {
            if (_blotNext < 0f) { _blotNext = now + 4f; return; }
            if (now < _blotNext) return; _blotNext = now + BlotEvery;
            var c = Lm(Centre); if (c == null) return;
            int alive = 0; foreach (var h in Hazards.All) if (h.Owner == f && h.Slow > 0f && now < h.GoneAt) alive++;
            if (alive >= MaxBlots) return;
            var (bx, by) = TerrainMap.FindNearestEnterable(c.X + Random.Range(-14, 15), c.Y + Random.Range(-8, 9), 6);
            var z = Hazards.Add(HazardShape.Disc, "disc", "web", now, Hazards.MinTele, BlotLife, 0, f); z.R = BlotR; z.Ax = bx + 0.5f; z.Ay = by + 0.5f; z.Slow = 1.2f; z.Hit = (zz, pp) => { };   // 2026-12-22: "web" (violet), not "ember": red is for what hurts, and this only slows
            if (alive == 0) GameLog.Event("Violet blotches seep up through the floor. They drag at your feet.");
        }

        /// <summary>Phase 2: the other-self's attacks through the Giant Door, one every GiantEvery s (fist, arm, face in turn); the fist goes for up to 3 different players, which is the co-op distraction.</summary>
        static void Giant(Boss.Fight f, float now)
        {
            var door = Lm(Door); if (door == null) return;
            if (!_giantSaid) { _giantSaid = true; _giantNext = now + 3f; GameLog.Event("Something huge pushes through the Giant Door: a red, skinless thing, wearing his face."); }
            if (now < _giantNext) return; _giantNext = now + GiantEvery;
            var alive = Hazards.Standing(new List<Player>()); if (alive.Count == 0) return;
            float dx0 = door.X + 0.5f, dy0 = door.Y + 0.5f; int kind = _giantN++ % 3;
            if (kind == 0)
            {
                foreach (var t in alive.OrderBy(_ => Random.value).Take(3)) { var (tx, ty) = Ballistics.Pos(t); var z = Hazards.Add(HazardShape.Disc, "disc", "ember", now, GiantTele, 0.35f, 0, f); z.R = FistR; z.Once = true; z.Ax = tx; z.Ay = ty; z.Hit = (zz, pp) => Hazards.HurtPhys(pp, FistDamage, "The giant's fist"); }
            }
            else
            {
                var t = alive[Random.Range(0, alive.Count)]; var (tx, ty) = Ballistics.Pos(t); float ang = Mathf.Atan2(ty - dy0, tx - dx0);
                if (kind == 1) { var z = Hazards.Add(HazardShape.Line, "lane", "ember", now, GiantTele, 0.4f, 0, f); z.Width = ArmWidth; z.Once = true; z.Ax = dx0; z.Ay = dy0; z.Bx = dx0 + Mathf.Cos(ang) * 30f; z.By = dy0 + Mathf.Sin(ang) * 30f; z.Hit = (zz, pp) => Hazards.HurtPhys(pp, ArmDamage, "The giant's arm"); }
                else { var z = Hazards.Add(HazardShape.Cone, "cone", "ember", now, GiantTele + 0.3f, 0.5f, 0, f); z.R = FaceReach; z.Span = FaceSpan; z.Angle = ang * Mathf.Rad2Deg; z.Once = true; z.Ax = dx0; z.Ay = dy0; z.Hit = (zz, pp) => Hazards.HurtPhys(pp, FaceDamage, "The giant's scream"); }
            }
        }

        /// <summary>A horde is called out of both caves; alone, he steps out of the way meanwhile.</summary>
        public static void Call(Boss.Fight f, float now)
        {
            int alive = Mathf.Max(1, Player.All.Count(p => p.IsAlive())); _calls++; _horde.Clear();
            Spawn(HordeW, PerCavePerPlayer * alive); Spawn(HordeE, PerCavePerPlayer * alive);
            GameLog.Event("Grates grind open down both corridors. Something is coming.");
            if (alive == 1) { Boss.Withdraw(f, SoloRetreat, now); Banter.Say(f.Unit, "Let them come first.", 3); }
        }

        static bool HordeDead() { for (int i = 0; i < _horde.Count; i++) if (_horde[i].IsAlive() && EncounterState.Enemies.Contains(_horde[i])) return false; return true; }
        /// <summary>The boss block's Extra: he is withdrawn (a client's mirror swats too, and does not kneel as if resting).</summary>
        public static ushort NetExtra(Boss.Fight f) => f != null && f.Def == CalmVoiceBoss.Def && Boss.Away(f.Unit) ? (ushort)1 : (ushort)0;
        public static void FromNet(Boss.Fight f, ushort x) { if (f == null || f.Def != CalmVoiceBoss.Def) return; f.AwayUntil = (x & 1) != 0 ? Time.time + 0.4f : -1f; }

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
            foreach (var m in list) { var (fx, fy) = TerrainMap.FindNearestEnterable(l.X + (k % 4) * 2 - 3, l.Y + (k / 4) * 2 - 2, 8); m.X = fx; m.Y = fy; m.IsAggroed = true; EncounterState.Enemies.Add(m); _horde.Add(m); Rt.SetOffset(m, 0f, 0f); k++; }
        }
    }
}
