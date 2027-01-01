// Boss 1 (Yan, 2026-10-29: parry on a "dedicated key ... default F"; "perfect parries stagger him for a second, normal parries just
// block the damage"): the parry, for every player, against any melee hit (a human's swing - a boss's or a Raider's knife).
// - Press the key with a melee weapon in hand: the guard is up for Window seconds. A hit landing in the first Perfect seconds is a
//   PERFECT parry (no damage, the attacker staggers, a hit-stop, sparks, Focus); later in the window it's BLOCKED (no damage).
// - A Cooldown after each press: spamming it doesn't work. The Serrated Trench Knife's window is half as long again (ACTION_DESIGN).
// - Some boss moves can't be parried at all (Unparryable, the red glint): dodge those.
// - Yan: "the parry works even without a melee in hand, it insta-draws it": with a gun out, the key pulls your best melee weapon from
//   the pack into your hand in the same instant (no melee weapon at all: no parry).
// - A perfect parry is a moment (Yan: "maybe time slows down for the second as well? a slow-down effect on the screen, maybe a
//   little zoom-in and something on the edges"): the hit-stop, then a second of slow motion, the camera leaning in, a cold edge
//   round the screen (Boss.ParryMoment, HudView.Boss.cs).
// 2026-11-17 (Yan: "do both"): mutants' bites, claws, swipes and slams go through Parry.Try too (Mutant.Attack); a spit, a thrown rock, a psi blast and a charge's body-slam can't be parried (dodge them). A perfect parry cuts the
//   strike short and pins the mutant for StaggerSeconds. 2026-12-07 (Yan): F parries with the weapon in the MELEE slot
//   (Player.MeleeWeapon) and never equips it: the guard is drawn on the slotted blade for a moment (Rt.State.ParryWeapon -> Execution.ShownWeapon)
//   and the gun in hand stays equipped. A melee weapon already in hand is used as is; no melee slotted = a bare-handed parry (same windows, no weapon).
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class Parry
    {
        public const float Window = 0.45f, Perfect = 0.2f, Cooldown = 0.7f, StaggerSeconds = 1.0f, PerfectFocus = 10f;   // Yan: "parries are probably too hard" (windows were 0.35 / 0.12; the cooldown stays longer than the window, so mashing never holds a guard up)
        public enum Result { None, Blocked, Perfect }

        /// <summary>Set by a boss while it lands a move that can't be parried.</summary>
        public const float BlockExposure = 1.1f, PerfectExposure = 1.2f, ExposeSeconds = 5f, SecondWindSeconds = 6f;
        static readonly System.Collections.Generic.Dictionary<ICombatant, (float mult, float until)> Exposed = new System.Collections.Generic.Dictionary<ICombatant, (float, float)>();
        static void Expose(ICombatant by, float mult, float until) { if (by == null) return; if (Exposed.TryGetValue(by, out var e) && e.until > Time.time && e.mult > mult) mult = e.mult; Exposed[by] = (mult, until); }
        /// <summary>x1.1 / x1.2 on the damage an enemy takes for 5 s after you parried it (Boss.DamageScale: every gun and melee hit asks).</summary>
        public static float ExposedMult(ICombatant u) => u != null && Exposed.TryGetValue(u, out var e) && Time.time < e.until ? e.mult : 1f;
        public static void ResetExposed() => Exposed.Clear();
        public static bool Unparryable; public static int Count;      // Count: parries that took (a caller compares before and after a swing)

        /// <summary>The weapon the guard is made with: a melee weapon in hand, else the slotted one, else null (bare hands).</summary>
        public static Weapon Guarding(Player p) => p.EquippedWeapon != null && CombatRules.IsMelee(p.EquippedWeapon) ? p.EquippedWeapon : p.MeleeWeapon;
        public static float Long(Player p) => Guarding(p)?.Db?.Name == "Serrated Trench Knife" ? 1.5f : 1f;

        public static bool CanParry(Player p) => p != null && !Body.Down(p);

        /// <summary>The best melee weapon in the pack (the heaviest hitter), or null.</summary>
        public static InventoryItem MeleeInPack(Player p) =>
            p.Inventory.Items.Where(i => i.Type == "weapon" && i.Category == "melee" && i.Key != null && GameData.WeaponDatabase.Categories["melee"].ContainsKey(i.Key))
                .OrderByDescending(i => GameData.WeaponDatabase.Categories["melee"][i.Key].BaseDamage).FirstOrDefault();

        /// <summary>The parry key, pressed (Rt.PlayerTick).</summary>
        public static void Press(Player p)
        {
            var s = Rt.Of(p); float now = Time.time;
            s.GrabAt = now; if (VergerPhase2.MashInput(p) || VergerHook.MashInput(p) || GrinderGrind.HoldsNow(p, out _)) return;                      // Boss 3: any press counts against the eel's bite; holding its jaws, the key is the mash
            if (now < s.ParryReady || s.Diving || p == null || Body.Down(p)) return;
            var gw = Guarding(p); s.ParryWeapon = gw != null && gw != p.EquippedWeapon ? gw : null;   // a gun in hand: the slotted blade is only drawn for the guard
            s.ParryAt = now; s.ParryReady = now + Cooldown;
            Melee.ChargeOf(p).GuardAt = Melee.T;                                   // Melee 2d: the guard pose
            var anim = CombatFx.Push("melee", p, null, gw); anim.Now = true;   // the guard comes up (the swing pose)
        }

        /// <summary>The slotted blade shown in the hand while the guard is up (TacticalGridView via Execution.ShownWeapon), else null.</summary>
        public static Weapon Drawn(Player p) { var s = Rt.Of(p); return s.ParryWeapon != null && Time.time - s.ParryAt < HeldPoseMath.GuardTime + 0.1f ? s.ParryWeapon : null; }

        /// <summary>A melee hit is about to land on p (Melee.Strike): parried, blocked or not.</summary>
        public static Result Try(Player p, ICombatant by)
        {
            var s = Rt.Of(p); float since = Time.time - s.ParryAt;
            if (Unparryable || !CanParry(p) || since < 0f || since > Window * Long(p)) return Result.None;
            s.ParryAt = -99f;                                                      // one parry, one hit
            s.ParryReady = Time.time;                                              // Visor 4: one that lands frees the key - deflections chain through a combo (only a whiff costs the cooldown)
            bool perfect = since <= Perfect * Long(p); Count++;
            Expose(by, perfect ? PerfectExposure : BlockExposure, Time.time + ExposeSeconds); if (perfect) s.SecondWindUntil = Time.time + SecondWindSeconds;     // 2026-11-23 (Yan): a parry leaves the enemy open (+10% damage 5 s, a perfect one +20%) and a perfect one buys a second wind (bleed and toxic pause 6 s)
            var fx = CombatFx.Push("parry", p, by, Guarding(p)); fx.Now = true; fx.Hit = perfect;
            if (perfect)
            {
                bool broke = Boss.Stagger(by, StaggerSeconds);
                Execution.OnPerfectParry(p, by);                                   // 2026-12-02: a human under half his HP is executed on the spot (Yan: auto for perfect parries)
                Rt.AddFocus(p, PerfectFocus);
                if (broke)
                {
                    Melee.ChargeOf(by).BrokenAt = Melee.T;                         // Melee 2d (Yan): his arm is knocked up, guard broken
                    Boss.ParryMoment();
                    GameLog.Write(Boss.Is(by) ? "PERFECT PARRY - he's open!" : "Perfect parry!");
                }
                else { Boss.HitStop(0.08f); GameLog.Write($"Perfect parry ({Boss.GuardDamage(Boss.Of(by))}/{Boss.Of(by).Def.ParriesToStagger})."); }   // a boss: not yet
            }
            else { Boss.HitStop(0.05f); GameLog.Write("Blocked."); }
            return perfect ? Result.Perfect : Result.Blocked;
        }
    }
}
