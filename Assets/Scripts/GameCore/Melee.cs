// RT 7a: melee in real time (Yan, ACTION_DESIGN.md "Melee"; the Tactical Hatchet is the test run).
// - Click swings: the nearest enemy inside the weapon's reach and arc in front of you takes the hit; the crosshair's height on
//   them picks the part, as with guns. Blades make the target bleed, blunt weapons concuss.
// - Aim (right mouse) and click throws: the weapon flies (travel time, spin, max range) and hits through the same body rules.
//   A blade sticks in wood, tin, brush or cloth cover (E pulls it out) or in a body; stone, concrete and steel bounce it onto
//   the floor; blunt weapons never stick. A human pulls a blade out after a few seconds (2.5 s doing nothing else) and drops it;
//   on a mutant it falls off as it moves; on a corpse it goes into the loot (mutants: onto the floor).
// - Whatever lies on the floor is an ordinary ground item (walk onto it, E); with empty hands you equip it at once.
// Positions are in tile space (x right, y down; a unit stands at X + 0.5 + offset), like Ballistics.
// ponytail: Bull Rush, parry, takedowns and the Flying Steel perk come next (ACTION_DESIGN.md); NPCs don't throw yet.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Melee
    {
        public class Stats
        {
            public float Swing = 0.5f;          // seconds between swings
            public float Reach = 1.3f;          // tiles from your middle
            public float ThrowSpeed = 12f;      // tiles a second
            public float ThrowRange = 8f;       // tiles
            public float WindUp;                // seconds before a throw leaves the hand (two-handed weapons: 1)
            public bool Blade = true, TwoHanded;
            public bool Bleeds;                 // RT 7v: blunt but cuts (barbed wire): bleeding as well as the concussion
            public float StuckX = float.NaN, StuckY;   // RT 7d: where the buried blade's cut line is on weapon_<Key>_stuck.png
        }

        // per weapon (by name); the rest get stats from their weight: the smaller, the faster it swings and flies
        public static readonly Dictionary<string, Stats> Table = new Dictionary<string, Stats>
        {
            ["Verger's Scythe"] = new Stats { Swing = 0.9f, Reach = 2.1f, ThrowSpeed = 9f, ThrowRange = 6f, Blade = true, Bleeds = true, TwoHanded = true, WindUp = 1f },   // 2026-11-20: a war scythe: the longest reach in the game, it cuts and bleeds
            ["The Grinder's Maw"] = new Stats { Swing = 1.0f, Reach = 3.0f, Blade = false },   // 2026-11-21: a boom arm's reach
            ["The Orderly's Saw"] = new Stats { Swing = 0.7f, Reach = 2.3f, Blade = true, Bleeds = true },   // 2026-11-21: long saw-blade arms
            ["The Specimen's Legs"] = new Stats { Swing = 0.5f, Reach = 2.3f, Blade = true, Bleeds = true },   // 2026-11-21: long spinal legs that whip
            ["The Ferryman's Hook"] = new Stats { Swing = 0.7f, Reach = 2.5f, Blade = true, Bleeds = false },   // 2026-11-21: long drowned arms
            ["The Choir's Hands"] = new Stats { Swing = 0.7f, Reach = 2.2f, Blade = false },   // 2026-11-21: the Singer's hands slam the floor in front of the wall
            ["Mother's Jaws"] = new Stats { Swing = 0.6f, Reach = 2.0f, Blade = true, Bleeds = true },   // 2026-11-21: Mother Hollow: a long neck, a wide jaw
            ["Beast Claws"] = new Stats { Swing = 0.6f, Reach = 1.9f, Blade = true, Bleeds = true },   // the brawler form: long arms, heavy blows (Heavy style: slam, wide sweep, rising)
            ["Tactical Hatchet"] = new Stats { Swing = 0.65f, Reach = 1.35f, ThrowSpeed = 13f, ThrowRange = 9f, StuckX = 23.5f, StuckY = 8.5f },
        };
        // RT 7v (Yan): no blade = concussive and never sticks; from 1 kg a weapon takes both hands (the bats, the fire axe, the sledge) (a throw winds up for a second)
        public static readonly HashSet<string> Blunt = new HashSet<string> { "Wooden Baseball Bat", "Hammer", "Sledgehammer", "Barbed Wire Bat" };
        public const float TwoHandedKg = 1.0f;
        public static Stats For(Weapon w)
        {
            if (w?.Db != null && Table.TryGetValue(w.Db.Name, out var s)) return s;
            if (w?.Db != null && Cache.TryGetValue(w.Db.Name, out s)) return s;
            float kg = w?.Db?.WeightKg ?? 0.6f;
            string name = w?.Db?.Name ?? "";
            s = new Stats { Swing = 0.3f + 0.3f * kg, Reach = BaseReach[(int)HeldPoseMath.StyleOf(w?.Db != null ? KeyOf(w) : null)], ThrowSpeed = Mathf.Max(8f, 17f - 6f * kg), ThrowRange = Mathf.Max(5f, 11f - 4f * kg),
                Blade = !Blunt.Contains(name), Bleeds = name == "Barbed Wire Bat", TwoHanded = kg >= TwoHandedKg, WindUp = kg >= TwoHandedKg ? 1f : 0f };
            if (w?.Db != null) Cache[name] = s;
            return s;
        }
        static readonly Dictionary<string, Stats> Cache = new Dictionary<string, Stats>();
        /// <summary>A knife has a point; an axe, hatchet or machete is a blade with an edge and no point (a stab with it does not work: it is chopped in instead).</summary>
        public static bool Pointed(Weapon w) => w?.Db != null && HeldPoseMath.StyleOf(KeyOf(w)) == HeldPoseMath.Style.Knife;
        static string KeyOf(Weapon w) => WeaponDatabase.Categories["melee"].FirstOrDefault(kv => kv.Value.Name == w.Db.Name).Key;

        // Melee 2c (Yan chose "option 1": each swing its own hit shape, each weapon its own reach). Reach in tiles from your middle,
        // per kind of weapon (Tactical Hatchet: its own, Table); per move: reach x, arc (degrees in front), every body in it or only
        // the nearest, damage x. Same order as HeldPoseMath.Moves.
        static readonly float[] BaseReach = { 1.3f, 1.45f, 1.75f, 1.3f, 1.75f, 1.75f };    // knife, one-handed, two-handed, the Visor, the Verger, the King
        public static readonly (float reach, float arc, bool all, float dmg)[][] Shapes =
        {
            new[] { (1.2f, 40f, false, 1.1f), (1f, 100f, false, 1f), (1f, 100f, false, 1f) },        // stab: long, narrow; the slashes
            new[] { (1f, 70f, false, 1.15f), (0.95f, 150f, true, 0.85f) },                           // chop: narrow, harder; sweep: wide, all
            new[] { (1f, 60f, false, 1.25f), (1f, 160f, true, 0.85f), (1.05f, 90f, false, 1f), (1f, 360f, true, 1f) },     // slam; wide sweep; rising swing; whirl (all round)
            // the Visor (damage stays his Boss.Move.Mult: x1): backhand, rising, ice-pick, thrust (long), spin (all round him), execution
            new[] { (1f, 120f, false, 1f), (1f, 100f, false, 1f), (1f, 70f, false, 1f), (1.25f, 40f, false, 1f), (1f, 360f, true, 1f), (1.1f, 80f, false, 1f), (1.15f, 40f, false, 1f), (1f, 110f, false, 1f), (1f, 80f, false, 1f) },   // + jab (short, narrow), cross, feint
            // 2026-11-21 the Verger (damage stays his Boss.Move.Mult): reap (narrow), sweep (wide, all), rising, hook (long, narrow), danse (all round him), ankle reap (wide, all), backhand (wide, all), impale (long)
            new[] { (1f, 60f, false, 1f), (1f, 160f, true, 1f), (1f, 90f, false, 1f), (1.15f, 40f, false, 1f), (0.95f, 360f, true, 1f), (1.05f, 170f, true, 1f), (1f, 160f, true, 1f), (1.1f, 50f, false, 1f), (1f, 360f, true, 1f), (0.1f, 10f, false, 0f), (0.1f, 10f, false, 0f), (1.3f, 30f, false, 1f), (0.9f, 110f, false, 1f), (1.05f, 150f, false, 1f), (1.1f, 50f, false, 1f), (1.1f, 50f, false, 1f) },      // + whirl (all round him), throw and catch (no blow of their own: the scythe flies and comes home), thrust (long, narrow), shoulder bash (short, wide), reverse slash (a rising arc)
            // 2026-12-15 the King: slam, wide sweep, rising (as the heavy set); ground pound, scrap throw, hammer spin do their damage as hazards (KingHammer), so these three only matter if a swing ever lands
            new[] { (1f, 60f, false, 1.25f), (1f, 160f, true, 0.85f), (1.05f, 90f, false, 1f), (1f, 360f, true, 1f), (1f, 60f, false, 1f), (1f, 360f, true, 1f) },
        };
        public const float VergerReach = 0.8f;   // 2026-12-25: his hands stay by his body in the new poses (DuelPose), so his blows stop where the drawn blade does (2.9 -> 2.35 tiles, to your middle); a player's scythe and the Verger with his old moves are unchanged
        public static (float reach, float arc, bool all, float dmg) Shape(Weapon w, int move, ICombatant by = null)
        {
            var st = HeldPoseMath.StyleOf(by != null && ChargeOf(by).PoseKey != null ? ChargeOf(by).PoseKey : w?.Db != null ? KeyOf(w) : null); var row = Shapes[(int)st];
            var m = row[((move % row.Length) + row.Length) % row.Length];
            return (For(w).Reach * m.reach * WeaponArt.Scale(w?.Db != null ? KeyOf(w) : null) * (by is HumanEnemy && st == HeldPoseMath.Style.Verger && ChargeOf(by).NewPoses ? VergerReach : 1f), m.arc, m.all, m.dmg);       // 2026-11-23: the weapon is drawn bigger in the hand (WeaponArt.HandScale), so it reaches as far as it looks
        }
        /// <summary>RT 7v: how long a blunt hit leaves a human dazed: the heavier, the longer (4 s for a 1 kg bat, 8 for the sledge).</summary>
        public static float ConcussSeconds(Weapon w) => Mathf.Clamp(3f + (w?.Db?.WeightKg ?? 1f) * 1.25f, 3f, 8f);

        public const float PullAfter = 2.5f, PullTime = 2.5f, FallsOff = 3f;
        public const float ThrowHeight = 0.45f;                    // chest high unless the crosshair is on a body

        public class Flying { public Weapon W; public InventoryItem Item; public ICombatant By; public float X, Y, Dx, Dy, Left, Speed, H, Deg, Spin; public bool Blade; public bool Owned; }   // Owned: moved by its owner (the Verger's boomerang scythe, VergerScythe.cs), not by Melee.Tick
        public class Lodged { public InventoryItem Item; public int X, Y; public float Wx, Wy, Deg; }          // in cover: E pulls it out
        public class Stuck { public InventoryItem Item; public ICombatant In; public float Since, Deg, Side; public bool Pulling; }   // Side: +1 = thrown from the left
        public class Lying { public GroundItem G; public float Wx, Wy, Deg; }                                // on the floor (a ground item)
        public static readonly List<Flying> Air = new List<Flying>();
        public static readonly List<Lodged> InCover = new List<Lodged>();
        public static readonly List<Stuck> InBodies = new List<Stuck>();
        public static readonly List<Lying> OnFloor = new List<Lying>();
        static readonly Dictionary<Player, (float at, Weapon w, float dx, float dy, float h, float power)> Winding = new Dictionary<Player, (float, Weapon, float, float, float, float)>();

        // RT 7e (Yan: "left click swings it, holding left click charges the swing for higher damage and can be held indefinitely,
        // right click 'aims' the throw and starts charging it, letting go throws it"; and a throw wind-up "like lifting it over the
        // player's head"). Per combatant: when each button went down, when the last swing started (for its pose), when it threw.
        public class Charge
        {
            public float SwingFrom = -1f, ThrowFrom = -1f, SwungAt = -99f, ThrewAt = -99f;
            public int Move;                                    // Melee 2: which swing of the weapon's string this one is
            public float From = -1f;                            // how far into the last swing this one began (-1: from the stance)
            public bool Queued;                                 // clicked before the last swing let go: it starts the moment it can
            public float GuardAt = -99f, BrokenAt = -99f;
            public float FeintAt = -99f;                        // 2026-12-02: when his last held blow (a feint) began: the arm flicks (HeldPoseMath.ApplyFeint)
            public float OpenFrom = -99f, OpenUntil = -99f;     // Visor 5: a boss's opening - his weapon sinks, he breathes
            public float OpenK(float now) => now < OpenFrom || now >= OpenUntil ? 0f : Mathf.Min(1f, Mathf.Min((now - OpenFrom) / 0.2f, (OpenUntil - now) / 0.15f));
            public string ScriptKind; public bool ScriptVictim; public float ScriptAt = -99f, ScriptRelX = ExecPose.RelX, ScriptRelY;   // 2026-12-02: an execution is playing (ExecPose): its scripted pose replaces the swing until it ends
            public ExecPose.Beat? Script(float now)
            {
                if (ScriptKind == null || now < ScriptAt) return null;
                float t = now - ScriptAt; if (t > ExecPose.Timing(ScriptKind).Total + 0.3f) { ScriptKind = null; return null; }
                return ExecPose.Sample(ScriptKind, ScriptVictim, t, out var b, ScriptRelX, ScriptRelY) ? b : (ExecPose.Beat?)null;
            }
            public bool Red;                                    // Melee 4: this swing can't be parried (a boss's red move): its smear is red
            public string PoseKey;
            public bool NewPoses;                               // 2026-12-26: drawn by DuelPose (the Testing Ground's "test with new moves" bosses); Boss.Fight.NewMoves, DuelNet
            public float Pace = 1f;                             // Visor 4: how fast his swings play (0.5 = half speed: a strike you can see coming)
            public float Since(float now) => (now - SwungAt) * Pace;                              // Visor 2: a boss's own pose and shape set (HeldPoseMath.VisorPoses), else his weapon's       // Melee 2d: the parry guard went up; his guard was broken by a perfect parry
            public void Next(float now)
            {
                bool combo = now - SwungAt < HeldPoseMath.SwingLength + ComboGap;
                Move = combo ? Move + 1 : 0; From = combo ? now - SwungAt : -1f;
            }
        }
        public const float PlayerReachSlack = 0.35f, PlayerArcSlack = 35f, PlayerBodyHalf = 0.4f;   // the player's swings only (NPC and boss swings stay as authored: parry timing)
        public const float ComboGap = 0.4f;                    // click again within this of the last swing ending: the next move
        static readonly Dictionary<ICombatant, Charge> Charges = new Dictionary<ICombatant, Charge>();
        /// <summary>2026-11-23: a blow of his is under way (the body shows a lunge, lean or stagger pose): the hit outline of a human widens to those poses.</summary>
        internal static void Lock(ICombatant u, float seconds) { float t = T + seconds; if (!NextSwing.TryGetValue(u, out var ns) || ns < t) NextSwing[u] = t; }
        public static bool Swinging(ICombatant u) => u != null && Charges.TryGetValue(u, out var c) && T - c.SwungAt < HeldPoseMath.SwingLength + 0.2f && T >= c.SwungAt;
        public static Charge ChargeOf(ICombatant u) { if (!Charges.TryGetValue(u, out var c)) Charges[u] = c = new Charge(); return c; }
        public const float FullSwingCharge = 1f, MaxSwingBonus = 0.75f;   // held a second past the wind-up: x1.75 damage
        public const float FullThrowCharge = 0.6f, MinThrowHold = 0.2f;  // a throw charged 0.6 s flies full speed and range
        public const float ThrowWhip = 0.06f;                              // it leaves the hand this far into the whip forward
        static readonly Dictionary<ICombatant, float> NextSwing = new Dictionary<ICombatant, float>();
        // RT 7c: a swing lands at the chop, after the wind-up (HeldPoseMath.Chop), not on the click
        static readonly List<(float at, ICombatant by, Weapon w, float dx, float dy, float h, float mult)> Pending = new List<(float, ICombatant, Weapon, float, float, float, float)>();
        public static float HitDelay => HeldPoseMath.WindUp + HeldPoseMath.ChopTime;
        public static void Reset() { Air.Clear(); InCover.Clear(); InBodies.Clear(); OnFloor.Clear(); Winding.Clear(); NextSwing.Clear(); Pending.Clear(); Charges.Clear(); }

        public static float Now = -1f;                             // the harness sets it; the game uses Time.time
        public static float T => Now >= 0f ? Now : Time.time;

        /// <summary>A human busy pulling a blade out of himself does nothing else (RtAi.Tick asks).</summary>
        public static bool Busy(ICombatant u) => InBodies.Any(s => s.In == u && s.Pulling);

        // ---------------- the player ----------------

        /// <summary>RT 7e: the mouse buttons with a melee weapon, every frame. Left: press winds up, release swings (held past the
        /// wind-up it charges, up to x1.75 damage). Right: press lifts it over your head and charges the throw, release throws it
        /// (let go before MinThrowHold - or a two-handed weapon's wind-up - and you just lower it). at = the crosshair, tile space.</summary>
        public static void PlayerInput(Player p, Weapon w, bool left, bool right, (float x, float y)? at)
        {
            var c = ChargeOf(p); float now = T;
            if (Winding.ContainsKey(p)) return;                                           // mid-throw
            bool locked = NextSwing.TryGetValue(p, out var ns) && now < ns;
            if (left && locked && c.SwingFrom < 0f) c.Queued = true;                     // Melee 2: a click during the follow-through isn't lost
            if ((left || c.Queued) && c.SwingFrom < 0f && c.ThrowFrom < 0f && !locked) { c.Next(now); c.SwingFrom = now; c.Queued = false; }
            if (!left && c.SwingFrom >= 0f)
            {
                float held = now - c.SwingFrom; c.SwingFrom = -1f;
                float wind = Mathf.Min(held, HeldPoseMath.WindUp);
                float charge = Mathf.Clamp01((held - HeldPoseMath.WindUp) / FullSwingCharge);
                c.SwungAt = now - wind;                                                   // the pose carries on from where the wind-up is
                if (at.HasValue) Release(p, w, at.Value, HeldPoseMath.WindUp - wind + HeldPoseMath.ChopTime, 1f + MaxSwingBonus * charge);
            }
            if (right && c.ThrowFrom < 0f && c.SwingFrom < 0f) { c.ThrowFrom = now; c.Queued = false; }
            if (!right && c.ThrowFrom >= 0f)
            {
                float held = now - c.ThrowFrom; c.ThrowFrom = -1f;
                if (held < Mathf.Max(MinThrowHold, For(w).WindUp) || !at.HasValue) return;  // not wound up: lowered, no throw
                var (dx, dy, h) = Aim(p, at.Value);
                if (dx == 0f && dy == 0f) return;
                c.ThrewAt = now;
                Winding[p] = (now + ThrowWhip, w, dx, dy, h, Mathf.Clamp01(held / FullThrowCharge));
            }
        }

        static (float dx, float dy, float h) Aim(ICombatant by, (float x, float y) at)
        {
            var (px, py) = Ballistics.Pos(by);
            var over = Rt.UnitUnder(at.x, at.y);
            var (tx, ty) = over != null && !LiveHits.Of(over) ? Ballistics.Pos(over) : at;                       // over a body: at its footprint, as guns aim
            float dx = tx - px, dy = ty - py, len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.05f) return (0f, 0f, 0f);
            return (dx / len, dy / len, over != null ? Ballistics.AimHeight(over, at.y) : ThrowHeight);
        }

        /// <summary>The swing leaves the wind-up: the hit lands `delay` s later (at the chop), `mult` x damage.</summary>
        static void Release(Player p, Weapon w, (float x, float y) at, float delay, float mult)
        {
            var (dx, dy, h) = Aim(p, at);
            if (dx == 0f && dy == 0f) return;
            float now = T;
            NextSwing[p] = now + Mathf.Max(delay + HeldPoseMath.Follow, For(w).Swing - HeldPoseMath.WindUp);   // RT 7w: heavy ones recover slower; Melee 2: the next swing may cut the recovery
            var anim = CombatFx.Push("melee", p, null, w); anim.Now = true;                  // the whoosh
            anim.ToX = p.X + Mathf.RoundToInt(dx * 2f); anim.ToY = p.Y + Mathf.RoundToInt(dy * 2f);
            Pending.Add((now + delay, p, w, dx, dy, h, mult));
            if (mult > 1.05f) GameLog.Write($"A charged swing (x{mult:0.00}).");
        }

        /// <summary>RT 7a (kept for tests and NPCs): click with a melee weapon - aiming throws it, otherwise it swings.</summary>
        public static void PlayerAttack(Player p, Weapon w, (float x, float y) at, bool aiming)
        {
            var st = For(w);
            float now = T;
            if (Winding.ContainsKey(p) || NextSwing.TryGetValue(p, out var t) && now < t) return;
            var (dx, dy, h) = Aim(p, at);
            if (dx == 0f && dy == 0f) return;
            if (aiming)
            {
                if (st.WindUp > 0f) { Winding[p] = (now + st.WindUp, w, dx, dy, h, 1f); GameLog.Write($"You wind up the {w.Name}..."); }
                else Throw(p, w, dx, dy, h);
                return;
            }
            NextSwing[p] = now + Mathf.Max(st.Swing, HeldPoseMath.SwingLength);
            var anim = CombatFx.Push("melee", p, null, w); anim.Now = true;                      // the wind-up starts now
            anim.ToX = p.X + Mathf.RoundToInt(dx * 2f); anim.ToY = p.Y + Mathf.RoundToInt(dy * 2f);
            Pending.Add((now + HitDelay, p, w, dx, dy, h, 1f));
            ChargeOf(p).Next(now); ChargeOf(p).SwungAt = now;
        }

        /// <summary>One swing: the nearest enemy within reach and inside the arc in front takes it.</summary>
        public static ICombatant Swing(ICombatant by, Weapon w, float dx, float dy, float h, float mult = 1f)
        {
            var sh = Shape(w, ChargeOf(by).Move, by);                                         // Melee 2c: this swing's shape
            var (px, py) = Ballistics.Pos(by);
            if (by is Player) WeaverBoss.CutByMelee(by, px, py, dx, dy, sh.reach, sh.arc);       // Tier 5: a swing cuts the Mind Weaver's cuttable threads (melee only, Yan 2026-12-06)
            if (by is Player && Stalagmites.Here) { int si = Stalagmites.At(px + dx * sh.reach * 0.6f, py + dy * sh.reach * 0.6f, sh.reach * 0.6f + 0.5f); if (si >= 0) Stalagmites.Hurt(Stalagmites.All[si].X, Stalagmites.All[si].Y, Mathf.RoundToInt(w.BaseDamage * 0.45f * mult), by, true); }
            var inside = new List<(ICombatant u, float d)>();
            foreach (var u in Gunplay.Targets(by))
            {
                if (u == null || u == by || !u.IsAlive() || Body.Down(u) || Rt.Untouchable(u)) continue;   // 2026-12-22: a swing passes a diver, it does not stop at them and spare the friend behind
                var (ux, uy) = Ballistics.PosNear(u, px, py);
                float ex = ux - px, ey = uy - py, d = Mathf.Sqrt(ex * ex + ey * ey);
                float slack = by is Player ? PlayerReachSlack : 0f;                           // 2026-11-19 (Yan: "melee ... attacks barely land"): YOUR swing counts the reach to the enemy's edge, not its middle, and forgives a little aim (the swing flies where you pointed when you started it; they keep moving)
                if (d > sh.reach + slack || d < 0.01f) continue;
                float fwd = ex * dx + ey * dy;
                bool inArc = fwd / d >= Mathf.Cos((sh.arc + (by is Player ? PlayerArcSlack : 0f)) * 0.5f * Mathf.Deg2Rad);
                if (!inArc && !(by is Player && fwd > 0f && Mathf.Abs(ex * dy - ey * dx) < PlayerBodyHalf)) continue;   // outside the arc (and not a body whose width crosses the swing's line)
                inside.Add((u, d));
            }
            //                                     // Eel: any part of the body that is out of the water can be cut (not only the base unit in the pool's centre)
            if (inside.Count == 0) return null;
            inside.Sort((a, b) => a.d.CompareTo(b.d));
            for (int i = 1; sh.all && i < inside.Count; i++) Land(by, w, inside[i].u, px, py, h, sh.reach, mult * sh.dmg, null);   // a sweep takes everyone in it
            Land(by, w, inside[0].u, px, py, h, sh.reach, mult * sh.dmg, null);
            return inside[0].u;
        }

        /// <summary>One landed hit of `by` on `target` (not through the player-only Swing): the impact fx, the body part, the damage and wounds. For scripted duels between two NPCs (CrownJob).</summary>
        internal static void HitUnit(ICombatant by, Weapon w, ICombatant target, float mult) { var (px, py) = Ballistics.Pos(by); Land(by, w, target, px, py, 0.45f, 1.8f, mult); }

        static void Land(ICombatant by, Weapon w, ICombatant best, float px, float py, float h, float reach, float mult, string forcePart = null)
        {
            var fx = CombatFx.Push("impact", by, best, w); fx.Now = true;                       // blood, the flash, the knock-back
            if (forcePart != null) { fx.Hit = true; Strike(by, w, best, forcePart, 0f, fx, mult); return; }   // the eel's body: the part the swing reached
            // the body part: a line straight at them at the crosshair's height
            var (bx, by2) = Ballistics.PosNear(best, px, py);
            float ox = bx - px, oy = by2 - py, ol = Mathf.Max(0.01f, Mathf.Sqrt(ox * ox + oy * oy));
            var hit = Ballistics.Trace(by, px, py, ox / ol, oy / ol, reach + 0.3f, h, new[] { best });
            if (hit.Unit == null) { hit.Unit = best; hit.Part = "Torso"; }
            fx.Hit = true;
            Strike(by, w, hit.Unit, hit.Part, hit.Side, fx, mult);
        }

        /// <summary>Melee 2c: an NPC's swing (Yan: a fight with parries, so it has to be readable): it winds up like yours and lands
        /// at the end of the strike - step out of its shape or parry on the beat. Each swing is the next move of his weapon's string.</summary>
        public static void NpcSwing(ICombatant by, Weapon w, ICombatant target)
        {
            float now = T; var c = ChargeOf(by);
            c.Move++; c.From = -1f; c.SwungAt = now;
            if (by is HumanEnemy he && target is Player tp && CombatantUtil.IsAdjacent(he, tp)) Boss.StepIn(he, tp, 0.8f * Shape(w, c.Move, by).reach);   // from next to you, the swing comes with a step into reach
            var (ox, oy) = Ballistics.Pos(by); var (tx, ty) = Ballistics.Pos(target);
            float dx = tx - ox, dy = ty - oy, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= len; dy /= len;
            Pending.Add((now + HitDelay, by, w, dx, dy, 0.45f, 1f));
        }
        /// <summary>A joined friend's machine: an ordinary man on the host just swung (the "melee" event). Pose only; a boss's poses come with his fight.</summary>
        public static void NetSwing(ICombatant by, int move) { if (!(by is HumanEnemy) || Boss.Is(by)) return; var c = ChargeOf(by); c.Move = move; c.From = -1f; c.SwungAt = T; }
        /// <summary>2026-12-11: every pending NPC swing and how long until it lands (BossBeatsView draws the rhythm mark; reused list, no allocation).</summary>
        public static void NpcBeats(List<(ICombatant by, float inSec)> into) { into.Clear(); float now = T; for (int i = 0; i < Pending.Count; i++) { var q = Pending[i]; if (!(q.by is Player) && q.at >= now) into.Add((q.by, q.at - now)); } }
        /// <summary>Melee 2c: how long until a pending NPC swing from `by` lands (the bot in the duel sim reads it like a player reads
        /// the wind-up), or -1.</summary>
        public static float LandsIn(ICombatant by) { float now = T, best = -1f; foreach (var q in Pending) if (q.by == by && (best < 0f || q.at - now < best)) best = q.at - now; return best; }

        /// <summary>Damage from a swing or a throw that lands: the old armor math, limb health, bleeding or a concussion.</summary>
        public const float PlayerMeleeScale = 2f;   // 2026-11-23 (Yan: "double all melees damages, they feel weak since you have to parry half the time"): the player's melee (and thrown blades) x 2
        public static void Strike(ICombatant by, Weapon w, ICombatant target, string part, float side, FxEvent fx = null, float mult = 1f)
        {
            if (Rt.Untouchable(target)) { if (fx != null) fx.Hit = false; return; }   // RT 9: dived clear
            if (by is Player) VisorFocus.Shot(target, by);                                   // 2026-12-11: a blade in the back of the Visor (a player he is not hunting) brings him round behind them too
            if (Boss.GuardBlocks(by, target)) { if (fx != null) fx.Hit = false; return; }   // 2026-12-11: a human boss's guard
            if (target is Player ip && Execution.TryIntercept(ip, by, w)) { if (fx != null) fx.Hit = false; return; }   // 2026-12-02: no melee weapon in hand: he may catch the arm and use the weapon on its owner (Execution.cs)
            if (target is Player tp && Parry.Try(tp, by) != Parry.Result.None) { if (fx != null) fx.Hit = false; return; }   // Boss 1: parried or blocked
            var st = For(w);
            float raw = (w.BaseDamage + (w.Upgrades.Contains("Reinforced") ? 30 : 0)) * Ballistics.PartMult(part ?? "Torso") * mult;
            if (target is Mutant tm0 && !tm0.IsAggroed) raw *= 1.3f;                      // they never saw it coming
            if (ItemCondition.IsDamaged(w.Condition)) raw *= 0.75f;
            if (by is Player) raw *= CombatRules.PlayerDamage * PlayerMeleeScale;
            raw *= CombatRules.Lethality * Boss.DamageScale(target);                       // 2026-11-20: the Verger takes a tenth while he changes
            float dr = part == "Head" ? HeadGear.Of(HeadGear.ArmorOf(target)).dr : target.PhysDR * CombatRules.ArmorScale(target);
            int dmg = CombatRules.PhysicalDamage(raw, "Standard", dr, w.Db?.IgnorePhysDRPercent ?? 0f);
            int before = target.Hp;
            target.Hp = System.Math.Max(0, target.Hp - dmg);
            if (target is Player rp) CrownJob.Reprisal(by, rp, dmg);                      // the Crown of Scrap: a tenth of it goes back
            Boss.OnDamaged(target);                                                       // Boss 1: a boss at 0 breaks, he doesn't die
            if (fx != null) { fx.Killed = !target.IsAlive(); fx.Overkill = dmg - before; }   // the view plays blood, the fall, gibs
            GameLog.Write(Ballistics.OnePart(target) ? $"{(by is Player ? "You hit" : by.Name + " hits")} {target.Name} for {dmg}." : $"{(by is Player ? "You hit" : by.Name + " hits")} {(target is Player ? "you" : target.Name)} in the {(part ?? "body").ToLowerInvariant()} for {dmg}.");
            TestingGround.Note(target, dmg, Ballistics.OnePart(target) ? null : part ?? "Torso");
            if (target is Mutant tm && !TestingGround.IsDummy(tm) && !EnemyAI.SparedHit(by, tm)) { tm.IsAggroed = true; }
            if (by is Player && target is HumanEnemy he && !TestingGround.IsDummy(he) && !EnemyAI.SparedHit(by, he)) foreach (var o in EnemyAI.Squad(he)) if (o.IsAlive()) o.IsAggroed = true;
            if (target.IsAlive())
            {
                Body.Hit(target, part ?? "Torso", side, dmg, "Standard");
                if ((st.Blade || st.Bleeds) && !target.StatusEffects.Bleeding) { target.StatusEffects.Bleeding = true; GameLog.Write($"{(target is Player ? "You are" : target.Name + " is")} bleeding."); }
                if (!st.Blade) Body.Concuss(target, ConcussSeconds(w));
            }
            if (by is Player bf) Rt.AddFocus(bf, target.IsAlive() ? 4f : 25f);
            if (!target.IsAlive()) Weapon.OnTargetKilled(by, target);
        }

        /// <summary>Let go of the weapon: it leaves your hands and flies.</summary>
        public static void Throw(Player p, Weapon w, float dx, float dy, float h, float power = 1f)
        {
            var st = For(w);
            var (px, py) = Ballistics.Pos(p);
            float k = 0.6f + 0.4f * Mathf.Clamp01(power);                                        // RT 7e: a half-charged throw is slower and shorter
            Air.Add(new Flying { W = w, Item = ItemOf(w), By = p, X = px, Y = py, Dx = dx, Dy = dy, H = h, Left = st.ThrowRange * k,
                Speed = st.ThrowSpeed * k, Blade = st.Blade, Deg = Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg, Spin = dx >= 0f ? -900f : 900f });
            if (p.EquippedWeapon == w) { p.EquippedWeapon = null; p.EquippedWeaponCategory = null; p.EquippedWeaponKey = null; }
            if (Net.Guest(p)) Net.GuestThrew(p, w);
            GameLog.Write($"You throw the {w.Name}.");
            CombatFx.SoundAt("swing", p.X, p.Y);
            if (!EncounterState.InCombat) Contact.ShotFrom(p);
        }

        internal static InventoryItem ItemOf(Weapon w)
        {
            var (cat, key) = WeaponArt.Identify(w.Db);
            var def = ShopDatabase.Items.FirstOrDefault(i => i.Type == "weapon" && i.Category == cat && i.Key == key);
            return new InventoryItem { Id = def?.Id ?? $"weapon_{cat}_{key}", Name = w.Db?.Name ?? w.Name, WeightKg = w.Db?.WeightKg ?? 0.6f, Qty = 1,
                Type = "weapon", Price = def?.Price, Category = cat, Key = key, Condition = w.Condition,
                Upgrades = w.Upgrades != null && w.Upgrades.Count > 0 ? Upgrades.Join(w.Upgrades) : null };
        }

        // ---------------- every frame ----------------

        public static void Tick(float dt)
        {
            float now = T;
            for (int i = Pending.Count - 1; i >= 0; i--)
            {
                var q = Pending[i];
                if (now < q.at) continue;
                Pending.RemoveAt(i);
                if (q.by.IsAlive() && (!(q.by is Player pp) || pp.EquippedWeapon == q.w)) Swing(q.by, q.w, q.dx, q.dy, q.h, q.mult);
            }
            foreach (var kv in Winding.ToList())
                if (now >= kv.Value.at) { Winding.Remove(kv.Key); if (kv.Key.EquippedWeapon == kv.Value.w) Throw(kv.Key, kv.Value.w, kv.Value.dx, kv.Value.dy, kv.Value.h, kv.Value.power); }

            for (int i = Air.Count - 1; i >= 0; i--)
            {
                var f = Air[i]; if (f.Owned) { f.Deg += f.Spin * dt; continue; }
                float step = Mathf.Min(f.Speed * dt, f.Left);
                var hit = Ballistics.Trace(f.By, f.X - f.Dx * 0.1f, f.Y - f.Dy * 0.1f, f.Dx, f.Dy, step + 0.1f, f.H, Gunplay.Targets(f.By).Where(u => u != f.By));   // from a bit back: Trace skips bodies under 0.05 from the start
                f.Deg += f.Spin * dt;
                if (hit.Unit != null)
                {
                    Air.RemoveAt(i);
                    var fx = CombatFx.Push("impact", f.By, hit.Unit, f.W); fx.Now = true; fx.Hit = true;   // blood, as for a round
                    Strike(f.By, f.W, hit.Unit, hit.Part, hit.Side, fx);
                    if (f.Blade && hit.Unit.IsAlive()) InBodies.Add(new Stuck { Item = f.Item, In = hit.Unit, Since = now, Deg = f.Deg, Side = f.Dx >= 0f ? 1f : -1f });
                    else if (f.Blade && hit.Unit is HumanEnemy dead) dead.Inventory.Items.Add(f.Item);                  // in the corpse: loot it back
                    else { var (ux, uy) = Ballistics.Pos(hit.Unit); Drop(f.Item, ux, uy, f.Deg); }
                    continue;
                }
                if (hit.Wall || hit.Cover)
                {
                    Air.RemoveAt(i);
                    var mat = hit.CoverX >= 0 ? Materials.At(hit.CoverX, hit.CoverY) : Material.Concrete;
                    if (f.Blade && hit.CoverX >= 0 && Materials.Pierced(mat))
                    {
                        InCover.Add(new Lodged { Item = f.Item, X = hit.CoverX, Y = hit.CoverY, Wx = hit.EndX, Wy = hit.EndY, Deg = f.Deg });
                        CombatFx.SoundAt("hit_wood", hit.CoverX, hit.CoverY);
                    }
                    else
                    {
                        Drop(f.Item, hit.EndX - f.Dx * 0.6f, hit.EndY - f.Dy * 0.6f, f.Deg);                                  // bounced back onto the floor
                        CombatFx.SoundAt(mat == Material.Wood ? "hit_wood" : mat == Material.Tin ? "hit_tin" : "hit_concrete", hit.CoverX >= 0 ? hit.CoverX : (int)hit.EndX, hit.CoverY >= 0 ? hit.CoverY : (int)hit.EndY);
                    }
                    continue;
                }
                f.X += f.Dx * step; f.Y += f.Dy * step; f.Left -= step;
                if (f.Left <= 0.001f) { Air.RemoveAt(i); Drop(f.Item, f.X, f.Y, f.Deg); }
            }

            for (int i = InBodies.Count - 1; i >= 0; i--)
            {
                var s = InBodies[i];
                var (ux, uy) = Ballistics.Pos(s.In);
                if (!s.In.IsAlive())
                {
                    InBodies.RemoveAt(i);
                    if (s.In is HumanEnemy dead) dead.Inventory.Items.Add(s.Item); else Drop(s.Item, ux, uy, s.Deg);
                    continue;
                }
                if (!(s.In is HumanEnemy))                                                         // a mutant shakes it off running
                {
                    if (now >= s.Since + FallsOff) { InBodies.RemoveAt(i); Drop(s.Item, ux, uy + 0.3f, s.Deg); }
                    continue;
                }
                if (!s.Pulling && now >= s.Since + PullAfter) { s.Pulling = true; GameLog.Write($"{s.In.Name} wrenches the {s.Item.Name} out."); }
                if (s.Pulling && now >= s.Since + PullAfter + PullTime) { InBodies.RemoveAt(i); Drop(s.Item, ux + 0.3f, uy + 0.3f, 90f); }
            }

            OnFloor.RemoveAll(l => !TerrainMap.GroundItems.Contains(l.G));                          // picked up
        }

        /// <summary>A joined friend: a weapon in the air moves on between the host's snapshots (nothing is hit here).</summary>
        public static void NetTick(float dt) { for (int i = 0; i < Air.Count; i++) { var f = Air[i]; if (f.Owned) continue; f.X += f.Dx * f.Speed * dt; f.Y += f.Dy * f.Speed * dt; f.Deg += f.Spin * dt; } }

        /// <summary>Onto the floor as an ordinary ground item (tile under the point), drawn where it fell.</summary>
        public static void Drop(InventoryItem item, float x, float y, float deg)
        {
            int tx = Mathf.Clamp(Mathf.FloorToInt(x), 0, TerrainMap.Width - 1), ty = Mathf.Clamp(Mathf.FloorToInt(y), 0, TerrainMap.Height - 1);
            if (!Open(tx, ty))                                                                    // never inside a wall or cover
                foreach (var (ax, ay) in new[] { (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, 1), (1, -1), (-1, -1) })
                    if (Open(tx + ax, ty + ay)) { tx += ax; ty += ay; x = tx + 0.5f; y = ty + 0.5f; break; }
            var g = new GroundItem { X = tx, Y = ty, Item = item };
            TerrainMap.GroundItems.Add(g);
            OnFloor.Add(new Lying { G = g, Wx = x, Wy = y, Deg = (Mathf.Cos(deg * Mathf.Deg2Rad) >= 0f ? 0f : 180f) + 15f });   // lying flat, a little askew
        }

        /// <summary>RT 7d: how a blade sits in a body - the cut line of its "stuck" sprite on the chest, a little toward the thrower,
        /// the edge in and the handle up and back toward them. (degrees, flip the sprite left-right, offset from the body's middle
        /// in character px, x right / y down).</summary>
        public static (float deg, bool flipX, float ox, float oy) StuckPose(float side) =>
            side >= 0f ? (140f, true, -0.5f, -0.5f) : (-140f, false, 0.5f, -0.5f);

        static bool Open(int x, int y) => x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height
            && !TileRules.BlocksMovement(TerrainMap.GetTile(x, y).Type) && TerrainMap.CoverAcAt(x, y) == 0;

        /// <summary>E next to a blade stuck in cover: pull it out (Flying Steel will make this quicker).</summary>
        public static bool PullLodged(Player p)
        {
            var l = InCover.FirstOrDefault(c => System.Math.Max(System.Math.Abs(c.X - p.X), System.Math.Abs(c.Y - p.Y)) <= 1);
            if (l == null) return false;
            InCover.Remove(l);
            p.AddItem(l.Item);
            GameLog.Write($"You pull the {l.Item.Name} out.");
            CombatFx.SoundAt("pickup", p.X, p.Y);
            EquipIfEmptyHanded(p, l.Item);
            return true;
        }

        /// <summary>Picked a weapon up with nothing in your hands: it goes straight into them.</summary>
        public static void EquipIfEmptyHanded(Player p, InventoryItem item)
        {
            if (p.EquippedWeapon == null && item?.Type == "weapon" && p.Inventory.Items.Any(i => i.Id == item.Id)) p.EquipWeaponFromInventory(item.Id);
        }
    }
}
