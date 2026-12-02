// 2026-12-02 (Yan: "temporary health and focus refill, invulnerable during execution animations, build the human prototype"; references: RE4 Remake, RE Requiem,
// Space Marine 2, John Wick gun-fu - ArtSource/EXECUTION_IDEAS.md): executing a human enemy who is OPEN.
// - Open means: staggered by a perfect parry (Stagger below, called from Boss.Stagger), surrendered, prone or downed. Bosses and what CoopScale.IsBoss calls a boss are never executed here (they have Boss.TryFinish).
// - E next to an open human (InteractionEngine; the "E Execute" chip in InteractionPrompts): the executor closes in, is locked and untouchable (Rt.Untouchable) for Seconds,
//   the victim is held; at StrikeAt the deathblow lands (the "finisher" effect: blood, shake, hit-stop) and the human dies like any other kill (Weapon.OnTargetKilled).
// - Reward: temporary HP (TempHp, the same pool a stim gives: Player.ApplyTemporaryHP) and Focus refilled to FocusRefill.
// - "Untouchable" also holds against bleeding and anomalies: Player.TakeDamage returns while Active. If the executor dies mid-way Execution.Abort frees the victim (PlayerController), and a claim on a victim lapses by itself.
// - Code only (rule 10: people are unit sprites, never generated): the poses are the melee swing pose and the held weapon's own; a gun is a point-blank shot to the head.
// Per player (Rt.Of / Player.All style: each executor has its own state), time-based (Time.time), so frame rate changes nothing. Co-op: the host simulates; a client sees the melee swing and the
// death through the existing sync, but not the "finisher" burst (NetWorld only carries shot/melee/strike/reload/impact/px effects) - not synced yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Execution
    {
        /// <summary>How long a perfect parry leaves a human open for the E (the parry's own hold is 1 s; this gives time to press).</summary>
        public const float StaggerWindow = 1.6f;
        /// <summary>Tiles (middle to middle) the executor may start from; he closes in to CloseTo.</summary>
        public const float Reach = 1.7f, CloseTo = 0.85f;
        /// <summary>The whole animation (executor locked and untouchable), the moment of the blow, and a short grace after it.</summary>
        public const float Seconds = 0.95f, StrikeAt = 0.5f, Grace = 0.2f;
        /// <summary>The reward (Yan): temporary HP on the HP x10 scale (a quarter of 1000), and Focus refilled to this much.</summary>
        public const int TempHp = 250;
        public static float FocusRefill = Rt.FocusMax;

        class Exec { public HumanEnemy Victim; public float Start; public bool Struck; public bool Armed, Bare; }
        static readonly Dictionary<Player, Exec> Doing = new Dictionary<Player, Exec>();
        static readonly Dictionary<HumanEnemy, float> OpenUntil = new Dictionary<HumanEnemy, float>();
        static readonly Dictionary<HumanEnemy, float> Taken = new Dictionary<HumanEnemy, float>();   // victim -> when the claim lapses (so a lost sequence never leaves him untouchable for ever)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { Doing.Clear(); OpenUntil.Clear(); Taken.Clear(); }

        /// <summary>A perfect parry (Boss.Stagger) or any other stagger: this human is open for `seconds` and does nothing meanwhile.</summary>
        public static void Stagger(HumanEnemy h, float seconds)
        {
            if (h == null || !h.IsAlive()) return;
            OpenUntil[h] = Time.time + seconds;
            RtAi.Hold(h, seconds); RtAi.Pin(h, seconds);
            CombatFx.Push("stagger", h, null, null).Now = true;
        }
        static bool IsTaken(HumanEnemy h) => Taken.TryGetValue(h, out var until) && Time.time < until;
        public static bool IsStaggered(HumanEnemy h) => h != null && OpenUntil.TryGetValue(h, out var t) && Time.time < t;

        /// <summary>Open to an execution: staggered, surrendered, prone or downed; alive; not a boss; not already being executed.</summary>
        public static bool IsOpen(HumanEnemy h) =>
            h != null && h.IsAlive() && !IsTaken(h) && !CoopScale.IsBoss(h)
            && (IsStaggered(h) || h.Morale == "Surrendered" || h.StatusEffects.Prone || Body.Down(h));

        public static bool CanExecute(Player p, HumanEnemy h)
        {
            if (p == null || !p.IsAlive() || Body.Down(p) || Active(p) || !IsOpen(h)) return false;
            var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h);
            return (hx - px) * (hx - px) + (hy - py) * (hy - py) <= Reach * Reach;
        }

        /// <summary>The nearest open human this player can execute now, or null (the prompt and the E key both ask).</summary>
        public static HumanEnemy Target(Player p)
        {
            if (p == null || !Rt.On) return null;
            HumanEnemy best = null; float bd = float.MaxValue; var (px, py) = Ballistics.Pos(p);
            foreach (var e in EncounterState.Enemies)
            {
                if (!(e is HumanEnemy h) || !CanExecute(p, h)) continue;
                var (hx, hy) = Ballistics.Pos(h); float d = (hx - px) * (hx - px) + (hy - py) * (hy - py);
                if (d < bd) { bd = d; best = h; }
            }
            return best;
        }

        /// <summary>E: start it. False when there is nobody open in reach.</summary>
        public static bool TryStart(Player p)
        {
            var h = Target(p); if (h == null) return false;
            var s = Rt.Of(p); var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h);
            float dx = hx - px, dy = hy - py, d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d > CloseTo && d > 0.001f) Rt.MoveBy(p, dx / d * (d - CloseTo), dy / d * (d - CloseTo));   // lunges in
            s.AimAt = (hx, hy);                                                                            // faces him
            Doing[p] = new Exec { Victim = h, Start = Time.time, Armed = CombatRules.IsMelee(p.EquippedWeapon), Bare = p.EquippedWeapon == null };
            Prune(); Taken[h] = Time.time + Seconds + Grace + 0.5f; OpenUntil[h] = Time.time + Seconds + 1f;
            RtAi.Hold(h, Seconds + 1f); RtAi.Pin(h, Seconds + 1f);
            h.StatusEffects.Prone = false;                                                                 // grabbed upright (a prone one stays down)
            if (p.EquippedWeapon != null) { var wind = CombatFx.Push("melee", p, h, p.EquippedWeapon); wind.Now = true; }                    // the swing pose (synced to friends)
            Boss.HitStop(0.06f);
            return true;
        }

        static void Prune()
        {
            float now = Time.time; List<HumanEnemy> gone = null;
            foreach (var kv in OpenUntil) if (now > kv.Value + 5f || !kv.Key.IsAlive()) (gone ?? (gone = new List<HumanEnemy>())).Add(kv.Key);
            if (gone != null) foreach (var g in gone) { OpenUntil.Remove(g); Taken.Remove(g); }
        }

        /// <summary>Locked and untouchable from the start until Grace after the animation ends.</summary>
        public static bool Active(Player p) => p != null && Doing.TryGetValue(p, out var e) && Time.time < e.Start + Seconds + Grace;

        /// <summary>Rt.PlayerTick, every frame: runs the sequence for this player.</summary>
        public static void Tick(Player p)
        {
            if (!Doing.TryGetValue(p, out var e)) return;
            float t = Time.time - e.Start;
            if (!e.Struck)
            {
                if (e.Victim == null || !e.Victim.IsAlive() || !EncounterState.Enemies.Contains(e.Victim)) { End(p, e); return; }   // someone else got him first, or the map changed                       // someone else got him first
                if (t >= StrikeAt) Strike(p, e);
            }
            if (t >= Seconds + Grace) End(p, e);
        }

        static void Strike(Player p, Exec e)
        {
            e.Struck = true; var v = e.Victim;
            if (p.EquippedWeapon != null) { var blow = CombatFx.Push("melee", p, v, p.EquippedWeapon); blow.Now = true; }                  // the blow's swing pose (synced to friends)
            var fx = CombatFx.Push("finisher", p, v, p.EquippedWeapon); fx.Now = true; fx.Hit = true; fx.Killed = true;   // blood, shake, the deathblow's sound
            v.Hp = 0; Weapon.OnTargetKilled(p, v);
            Boss.HitStop(0.22f);
            p.ApplyTemporaryHP(TempHp);
            Rt.AddFocus(p, FocusRefill);
            GameLog.Event(e.Bare ? $"You break {v.Name}. Temporary health, Focus refilled." : e.Armed ? $"You cut {v.Name} down. Temporary health, Focus refilled." : $"A point-blank shot ends {v.Name}. Temporary health, Focus refilled.");
        }

        static void End(Player p, Exec e) { Doing.Remove(p); if (e.Victim != null) Taken.Remove(e.Victim); }
        /// <summary>The executor died or left (Rt.PlayerTick no longer runs for the dead): let go of the victim.</summary>
        public static void Abort(Player p) { if (p != null && Doing.TryGetValue(p, out var e)) End(p, e); }
    }
}
