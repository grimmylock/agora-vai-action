// New (Batch 22): combat feedback. The rules resolve instantly (a whole enemy turn happens in one
// frame), so Weapon.Fire / Weapon.Reload / Mutant.Attack only *record* what happened here, and
// TacticalGridView plays the queue back a beat apart (muzzle flash, tracer, recoil, casings, hit
// flash, reload animation). Nothing in the rules reads this back.
//
// How each gun *feels* (WeaponFeel) is derived from its stats so every weapon differs without a
// 55-row table to keep in sync: category baseline, scaled by how hard it hits for its class
// (BaseDamage vs the class's typical damage), High Recoil x1.4, suppressed = no flash and a faint
// tracer, reload style from how it's fed. Overrides below for the odd ones out; tune there.
using System.Collections.Generic;
using GameData;
using UnityEngine;

namespace GameCore
{
    public class FxEvent
    {
        public string Kind;            // "shot" | "melee" | "strike" (mutant claw/bite/psi) | "reload" | "impact" (a thrown weapon lands, RT 7a)
        public ICombatant Actor, Target;
        public Weapon Weapon;
        public int Rounds = 1;
        public bool Hit, Jammed, NoLos, Psi;
        public bool CoverHit, Through;          // Batch 105: the round hit the cover at (CoverX, CoverY) / went through it
        public int CoverX, CoverY;
        public Material CoverMat;               // read before the hit can break it
        public string Part;            // 2026-12-02: the part a round hit ("Head" | "Torso" | "Arm" | "Legs"; null for melee and psi): the blood sprays from that height
        public bool HeadOff;           // 2026-12-02: the kill takes the head off and only the head (an execution's `headOff`: UnitMotionView.Kill gib 3)
        public bool Killed;            // this hit killed the target (Batch 24: the view starts the ragdoll then)
        public int Overkill;           // damage past the target's remaining HP; big overkill = gibs
        public int FromX, FromY, ToX, ToY;
        // Real-time fork: a round resolved now (Gunplay) plays at once, not queued a beat apart behind the turn's other events;
        // it ends exactly where the round stopped (tile space, y down). Pellet = a shotgun's extra pellet: tracer only.
        public bool Now, Pellet;
        public float Lift;             // a round that landed on a body: tiles above (EndX, -EndY) where it is DRAWN landing (without it a shot at a tall boss burst at its feet)
        public bool AtEel;             // aimed at the eel: the gun stays on the crosshair (its round is aimed at the part's footing)
        public bool Flying, Landed;    // RT 8: the trigger pull (flash, kick, no tracer) / where a flying round came down (impact only)
        public float Delay, EndX = -1f, EndY = -1f;
        public string Px;              // RT fx 4: kind "px" plays this pixelfx strip (Sprites/Fx/px_<Px>) at (FromX, FromY) - see CombatFx.PxAt
        public float Seconds;          // (RT 6h: < 0 = the reload stopped; Rounds = the hand's trips, one per round)          // RT 6d: a reload's real length (0 = the gun's own animation length)
    }

    public static class CombatFx
    {
        public static readonly List<FxEvent> Pending = new List<FxEvent>();
        /// <summary>Every tile a unit steps onto (TacticalGridSystem.AttemptMove), so the view can walk
        /// the real route instead of sliding through walls when a whole move resolves in one frame.</summary>
        public static readonly List<(ICombatant unit, int x, int y)> Steps = new List<(ICombatant, int, int)>();

        public static void Step(ICombatant unit, int x, int y)
        {
            if (Steps.Count >= 256) Steps.RemoveAt(0);
            Steps.Add((unit, x, y));
        }
        // ponytail: nothing drains the queue without a view (tests, headless); cap it instead.
        private const int Cap = 64;

        /// <summary>Real-time fork: queue an event built by the caller (Gunplay).</summary>
        public static void Add(FxEvent e) { if (Pending.Count >= Cap) Pending.RemoveAt(0); Pending.Add(e); NetWorld.TapFx(e); }

        /// <summary>RT 6d: a real-time reload starts - the animation runs as long as the reload timer. jam (RT 6f): clearing a jam.</summary>
        public static void Reload(ICombatant u, Weapon w, float seconds, bool jam = false, int rounds = 0) { var e = Push("reload", u, null, w); e.Now = true; e.Seconds = seconds; e.Jammed = jam; e.Rounds = rounds; }

        /// <summary>RT fx 4: a ready-made pixelfx strip (ArtSource/fx/export_strips.py) played once at a tile, at half-pixels like the gun effects:
        /// "small_explosion", "smoke_bomb", "parry", "blunt_hit", "acid_splash", "splash", "ripples", "whirlpool", "thunderclap".</summary>
        public static void PxAt(string name, int x, int y)
        {
            var e = Push("px", null, null); e.Px = name; e.FromX = x; e.FromY = y; e.Now = true;
        }

        /// <summary>2026-12-04 (the Pallid Elder): a px event with an AIM point (tile space, y down): the view draws it from the caster's mouth, a stream turned to the aim or a projectile flying there
        /// (CombatFxView.PxAimed). (x, y) is the caster's tile; it rides the net like every px event (EndX/EndY are already in the snapshot).</summary>
        public static void PxAt(string name, int x, int y, float toX, float toY)
        {
            var e = Push("px", null, null); e.Px = name; e.FromX = x; e.FromY = y; e.EndX = toX; e.EndY = toY; e.Now = true;
        }

        /// <summary>A world sound the friends hear too (a px event named "sfx:..."; the view plays it, volume and pitch ride in Seconds and EndY).</summary>
        public static void SoundAt(string name, int x, int y, float vol = 1f, float pitch = 1f)
        {
            var e = Push("px", null, null); e.Px = "sfx:" + name; e.FromX = x; e.FromY = y; e.Seconds = vol; e.EndY = pitch; e.Now = true;
        }

        public static FxEvent Push(string kind, ICombatant actor, ICombatant target, Weapon weapon = null)
        {
            var e = new FxEvent { Kind = kind, Actor = actor, Target = target, Weapon = weapon };
            if (actor != null) { e.FromX = actor.X; e.FromY = actor.Y; }
            if (target != null) { e.ToX = target.X; e.ToY = target.Y; }
            if (Pending.Count >= Cap) Pending.RemoveAt(0);
            Pending.Add(e); NetWorld.TapFx(e);                                         // co-op: the friends see it too (NetWorld)
            return e;
        }
    }

    public class WeaponFeel
    {
        public float Kick;         // character px the gun jumps back per shot
        public float Climb;        // degrees the muzzle climbs per shot
        public float Recover;      // seconds to settle back
        public float Hold;         // seconds the gun stays at full recoil before it settles (hard hitters with a slow rate of fire)
        public int Flash;          // 0 = suppressed (smoke puff only), 1 small .. 4 huge
        public float Shake;        // camera shake in tiles when the player fires
        public float Tracer = 1f;  // tracer opacity
        public string Reload;      // "mag" | "cylinder" | "tube" | "break" | "belt" | "none"
        public float ReloadTime;   // seconds of reload animation
        public string Casing;      // per-shot ejection: "brass", "shell" or null (kept in the gun)
        public string CaseKind;    // 2026-11-16: which drawn case / round it is (CaseKindOf: pistol, magnum, rifle, rifle_steel, rifleL, heavy, shell12; null = none), ArtSource/ammo/ammo.py
        public bool Rail;

        // category: kick, climb, recover, flash, shake, typical damage
        private static readonly Dictionary<string, float[]> Base = new Dictionary<string, float[]>
        {
            ["sidearm"] = new[] { 1f, 10f, 0.14f, 1f, 0f, 150f },
            ["smg"]     = new[] { 0.5f, 3f, 0.08f, 1f, 0f, 130f },
            ["shotgun"] = new[] { 2f, 12f, 0.25f, 3f, 0.06f, 310f },
            ["assault"] = new[] { 1f, 5f, 0.12f, 2f, 0.02f, 240f },
            ["sniper"]  = new[] { 2f, 14f, 0.35f, 2f, 0.05f, 380f },
            ["heavy"]   = new[] { 1f, 4f, 0.10f, 2f, 0.03f, 250f },
        };

        // Odd ones out, by WeaponDatabase key. Runs after the derived values.
        private static readonly Dictionary<string, System.Action<WeaponFeel>> Overrides = new Dictionary<string, System.Action<WeaponFeel>>
        {
            ["G7RailPrototype"] = f => { f.Rail = true; f.Flash = 0; f.Casing = null; f.Kick *= 0.5f; f.Climb *= 0.5f; f.Shake = 0.1f; },
            ["FrontierLeverRifle"] = f => { f.Reload = "tube"; f.ReloadTime = 1.6f; },   // loads through the side gate, round by round
            ["Nightwalker4570"] = f => { f.Reload = "tube"; },                              // RT 6h: a lever too
            ["M91Trekhlineyka"] = f => { f.Reload = "tube"; },                              // RT 6h: bolt open, round by round (ponytail: stripper clips later)
            ["SKNKarabin"] = f => { f.Reload = "tube"; },
            ["Tambour12"] = f => { f.Casing = null; },   // a drum shotgun: the shells stay in the drum
            ["Karusel5"] = f => { f.Reload = "tube"; f.ReloadTime = 1.4f; f.Casing = null; },   // a revolver carbine: the shells go in round by round through a loading gate, the spent ones stay in the cylinder (the revolver pose would hold a long gun straight up)
            ["HaldenAM50Sledge"] = f => { f.Flash = 4; f.Shake = 0.15f; },
            ["RK12Kuvalda"] = f => { f.Shake = 0.08f; f.Kick *= 1.7f; f.Climb *= 1.8f; f.Hold = 0.12f; f.Recover *= 1.3f; },   // Yan, 2026-11-16: hits hard, long gap between shots: the gun goes up fast and stays up a moment
            ["TrintaEDoze"] = f => { f.Shake = 0.1f; f.Kick *= 1.6f; f.Climb *= 1.8f; f.Hold = 0.14f; f.Recover *= 1.3f; },   // the joke is the kick: up it goes
            ["SperlingS96"] = f => { f.Reload = "clip"; f.ReloadTime = 1.7f; },                    // Yan, 2026-11-16: the S-96 is loaded from the top with a stripper clip
            ["SteppeEagle"] = f => { f.Kick *= 1.5f; f.Climb *= 1.7f; f.Hold = 0.10f; f.Recover *= 1.2f; },
        };

        /// <summary>The drawn case/round class of an ammunition type (Sprites/Ammo/ammo_case_*.png, ammo_round_*.png).</summary>
        public static string CaseKindOf(string ammo)
        {
            switch (ammo)
            {
                case "12g": return "shell12";
                case "9x19mm": case "9x18mm": case ".45 ACP": case ".32 ACP": case "9x21mm": case "5.7x28mm": case "4.6x30mm": return "pistol";
                case ".357 Mag": case ".44 Mag": case ".45-70 Govt": return "magnum";
                case "5.56x45mm": case "9x39mm": return "rifle";
                case "5.45x39mm": case "7.62x39mm": return "rifle_steel";
                case "7.62x51mm": case "7.62x54mmR": return "rifleL";
                case "12.7x55mm": case ".50 BMG": return "heavy";
                default: return null;                                                            // a battery cell and the like throw nothing
            }
        }

        private static readonly Dictionary<WeaponDef, WeaponFeel> Cache = new Dictionary<WeaponDef, WeaponFeel>();

        public static WeaponFeel For(WeaponDef db)
        {
            if (db == null) return new WeaponFeel { Reload = "none" };
            if (Cache.TryGetValue(db, out var hit)) return hit;
            var (cat, key) = WeaponArt.Identify(db);
            var f = new WeaponFeel();
            if (!Base.TryGetValue(cat, out var b)) { f.Reload = "none"; return Cache[db] = f; }   // melee

            float p = Mathf.Clamp(db.BaseDamage / b[5], 0.6f, 2.5f) * (db.HighRecoil ? 1.4f : 1f);
            f.Kick = b[0] * p;
            f.Climb = b[1] * p;
            f.Recover = b[2] * Mathf.Sqrt(p);
            f.Flash = Mathf.Clamp(Mathf.RoundToInt(b[3] * Mathf.Min(p, 1.5f)), 1, 4);
            f.Shake = b[4] * p;
            if (db.InnateSuppressor) { f.Flash = 0; f.Tracer = 0.35f; f.Shake *= 0.5f; }

            int cap = db.MagCapacity ?? db.CylinderCapacity ?? 1;
            float extra = 0.4f * (db.ReloadExtra ?? 0);
            if (db.CylinderCapacity.HasValue) { f.Reload = "cylinder"; f.ReloadTime = 0.5f + 0.12f * cap + extra; f.Casing = null; }
            else if (db.ActionType == "Break") { f.Reload = "break"; f.ReloadTime = 0.8f + extra; f.Casing = null; }
            else if (cat == "shotgun" && !db.MagFed) { f.Reload = "tube"; f.ReloadTime = 0.4f + 0.15f * cap + extra; f.Casing = "shell"; }
            else if (cat == "heavy") { f.Reload = "belt"; f.ReloadTime = 2f + extra; f.Casing = "brass"; }
            else { f.Reload = "mag"; f.ReloadTime = (cat == "sidearm" ? 0.7f : cat == "sniper" ? 1.2f : 1f) + extra; f.Casing = cat == "shotgun" ? "shell" : "brass"; }

            f.CaseKind = CaseKindOf(db.AmmoType);
            if (key != null && Overrides.TryGetValue(key, out var o)) o(f);
            return Cache[db] = f;
        }
    }
}
