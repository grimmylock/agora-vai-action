// 2026-12-02 (Yan: "temporary health and focus refill, invulnerable during execution animations, build the human prototype", then his three executions): executing a human enemy.
// Kinds (poses and timing in ExecPose.cs):
//  - Slash  (a blade in hand) and Crush (a blunt weapon): AUTOMATIC on a perfect parry of a human who is under half his HP (Parry.Try -> OnPerfectParry). Slash: the blade crosses the neck, blood runs down, he falls.
//    Crush: a swing at the knee drops him, an overhead blow ends it.
//  - Steal (StealBlade / StealBlunt): the executor has NO melee weapon equipped (so he cannot parry) and a human's melee swing is about to hit him: on a PERFECT parry (F, 2026-12-11; InterceptCooldown between catches) he
//    catches the arm instead (Melee.Strike -> TryIntercept), wrenches the weapon away and uses it: into the chest (blade) or over the head (blunt). The weapon is only shown in his hands, it stays his victim's loot.
//  - Generic (E on a surrendered, prone or downed human, or one staggered under half HP): the first prototype's plain sequence.
// While it plays the executor is LOCKED (Rt.PlayerTick) and UNTOUCHABLE (Rt.Untouchable, Player.TakeDamage), the victim is held; reward on the kill: temporary HP (Player.ApplyTemporaryHP) and Focus refilled.
// Code only (rule 10: people are unit sprites): the poses are scripted on the existing melee frames and body-pose sprites, the views read ShownWeapon and Counterpart here.
// Per player and on the clock (Time.time), so frame rate changes nothing. Co-op: the host simulates, a joined player's E starts it (PlayerController); friends see the melee swings and the death through the
// existing sync, not the scripted poses or the finisher burst (NetWorld carries shot/melee/strike/reload/impact/px effects only) - not synced yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Execution
    {
        /// <summary>How long a perfect parry leaves a human open for the E (the parry's own hold is 1 s; this gives time to press).</summary>
        public const float StaggerWindow = 1.6f;
        /// <summary>Tiles (middle to middle) the executor may start an E from; he closes in to CloseTo over LungeSeconds.</summary>
        public const float Reach = 1.7f, CloseTo = 0.85f, LungeSeconds = 0.15f;
        /// <summary>The generic sequence: whole length, the moment of the blow; and a short grace (still untouchable) after any execution.</summary>
        public const float Seconds = 0.95f, StrikeAt = 0.5f, Grace = 0.2f;
        /// <summary>An automatic execution needs the target under this share of his HP (Yan).</summary>
        public const float HpShare = 0.5f;
        /// <summary>Steal: the chance that a human's melee hit on an unarmed player is intercepted, and the pause between two (Yan did not give numbers: tunable).</summary>
        public const float InterceptCooldown = 10f;
        /// <summary>The reward (Yan): temporary HP on the HP x10 scale, and Focus refilled to this much.</summary>
        public const int TempHp = 250;
        public static float FocusRefill = Rt.FocusMax;
        public const string Generic = "generic";

        class Exec
        {
            public Player P; public HumanEnemy Victim; public string Kind; public float Start, LastT, NextGush, StartX, StartY, TargetX, TargetY; public bool Lunges;
            public bool HasHome; public float HomeX, HomeY, Ux, Uy;       // where he stood when the slide in ended, and the unit vector toward the victim (the executor's choreography is relative to them)
            public float VUx, FaceX, FaceY; public bool Slipped, Arrived; public int EvNext;   // EvNext: the next of the kind's events (ExecPose.EventsOf) still to fire       // the victim's own body path (ExecPose.VictimMove): VUx = +-1, the direction from the executor toward him along his row; Slipped = Rt.SetSlide is holding him
            public bool Net, Cut, Dead, Armed, Bare, Contacted; public Weapon Held;      // Held: the weapon the victim carries (a steal shows it in the executor's hands)
        }
        static readonly Dictionary<Player, Exec> Doing = new Dictionary<Player, Exec>();
        static readonly Dictionary<HumanEnemy, Exec> OfVictim = new Dictionary<HumanEnemy, Exec>();
        static readonly Dictionary<HumanEnemy, float> OpenUntil = new Dictionary<HumanEnemy, float>();
        static readonly Dictionary<HumanEnemy, float> Taken = new Dictionary<HumanEnemy, float>();   // victim -> when the claim lapses (so a lost sequence never leaves him untouchable for ever)
        static readonly Dictionary<Player, float> NextIntercept = new Dictionary<Player, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { Doing.Clear(); OfVictim.Clear(); OpenUntil.Clear(); Taken.Clear(); NextIntercept.Clear(); }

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
        public static bool UnderHalf(HumanEnemy h) => h != null && h.MaxHp > 0 && h.Hp < h.MaxHp * HpShare;

        /// <summary>Open to the E: surrendered, prone or downed, or staggered with under half his HP (a healthy staggered one is only a window for free hits); alive; not a boss; not already taken.</summary>
        public static bool IsOpen(HumanEnemy h) =>
            h != null && h.IsAlive() && !IsTaken(h) && !CoopScale.IsBoss(h)
            && ((IsStaggered(h) && UnderHalf(h)) || h.Morale == "Surrendered" || h.StatusEffects.Prone || Body.Down(h));

        // ---- 2026-12-02 (Yan: "enemies get into this executable state when below like 20% hp ... using the dodge key near them plays the animation and executes them instead of the jump/dodge"; no incoming attack needed, Space for now, the other
        // enemies just watch, every weapon will have its animation): a human under DodgeShare of his HP within DodgeReach and in sight is a dodge-execution target; Space (Rt.PlayerTick, after the vault) starts the animation the routes pick for the
        // class of the weapon in the executor's hands (and the victim's); everyone else within WatchRadius stops acting for its length (RtAi.Hold / Pin).
        public const float DodgeShare = 0.2f, DodgeReach = 3f, WatchRadius = 16f;
        public static bool Wounded(HumanEnemy h) => h != null && h.MaxHp > 0 && h.Hp < h.MaxHp * DodgeShare;
        /// <summary>The wounded human Space would execute: the one nearest the crosshair (or, with none, nearest to him) within reach and sight, or null.</summary>
        public static HumanEnemy DodgeTarget(Player p, (float x, float y)? mouse)
        {
            if (p == null || !Rt.On || !p.IsAlive() || Body.Down(p) || Active(p)) return null;
            HumanEnemy best = null; float bd = float.MaxValue; var (px, py) = Ballistics.Pos(p); var grid = GameServices.RequireGrid();
            foreach (var e in EncounterState.Enemies)
            {
                if (!(e is HumanEnemy h) || !h.IsAlive() || IsTaken(h) || CoopScale.IsBoss(h) || !Wounded(h)) continue;
                var (hx, hy) = Ballistics.Pos(h); float d2 = (hx - px) * (hx - px) + (hy - py) * (hy - py); if (d2 > DodgeReach * DodgeReach) continue;
                if (!grid.CheckLineOfSight(p.X, p.Y, h.X, h.Y)) continue;
                float key = mouse.HasValue ? (hx - mouse.Value.x) * (hx - mouse.Value.x) + (hy - mouse.Value.y) * (hy - mouse.Value.y) : d2;
                if (key < bd) { bd = key; best = h; }
            }
            return best;
        }
        /// <summary>Space: the dodge-execution if there is a target (returns true: the dive is not taken).</summary>
        public static bool TryDodgeKill(Player p, (float x, float y)? mouse)
        {
            var h = DodgeTarget(p, mouse); if (h == null) return false;
            string kind = ExecPose.Route(ExecPose.ClassOf(p.EquippedWeapon), ExecPose.VictimClassOf(h.EquippedWeapon));
            return Begin(p, h, kind == "generic" ? Generic : kind, true);
        }

        public static bool CanExecute(Player p, HumanEnemy h)
        {
            if (p == null || !p.IsAlive() || Body.Down(p) || Active(p) || !IsOpen(h) || EnemyAI.FriendlyToPlayer(h)) return false;   // 2026-12-06: never a friendly person (a villager knocked prone used to take the E that was meant to talk to him)
            var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h);
            return (hx - px) * (hx - px) + (hy - py) * (hy - py) <= Reach * Reach;
        }

        /// <summary>The nearest open human this player can execute with E now, or null (the prompt and the E key both ask).</summary>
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

        /// <summary>E: the generic execution. False when there is nobody open in reach.</summary>
        public static bool TryStart(Player p)
        {
            var h = Target(p); if (h == null) return false;
            return Begin(p, h, Generic);
        }

        /// <summary>Parry.Try, on a PERFECT parry of `by`: a human under half his HP is executed on the spot with the blade or the blunt weapon in hand (Yan: auto for perfect parries under 50 %).</summary>
        public static bool OnPerfectParry(Player p, ICombatant by)
        {
            if (!Rt.On || !(by is HumanEnemy h) || !h.IsAlive() || CoopScale.IsBoss(h) || IsTaken(h) || Active(p) || Body.Down(p) || !UnderHalf(h) || !CombatRules.IsMelee(p.EquippedWeapon)) return false;
            var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h);
            if ((hx - px) * (hx - px) + (hy - py) * (hy - py) > Reach * Reach) return false;
            return Begin(p, h, Melee.For(p.EquippedWeapon).Blade ? ExecPose.Slash : ExecPose.Crush);
        }

        /// <summary>Melee.Strike, before a human's blow lands on a player: with no melee weapon in hand (so no parry) he may catch the arm instead and turn the weapon on its owner. True = the blow is spent.</summary>
        public static bool TryIntercept(Player p, ICombatant by, Weapon w)
        {
            if (!Rt.On || !(by is HumanEnemy h) || w == null || !CombatRules.IsMelee(w) || !h.IsAlive() || CoopScale.IsBoss(h) || IsTaken(h)) return false;
            if (p == null || !p.IsAlive() || Body.Down(p) || Active(p) || CombatRules.IsMelee(p.EquippedWeapon)) return false;
            { var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h); if ((hx - px) * (hx - px) + (hy - py) * (hy - py) > Reach * Reach) return false; }   // a thrown weapon from afar is not caught
            if (NextIntercept.TryGetValue(p, out var next) && Time.time < next) return false;
            var s = Rt.Of(p); float since = Time.time - s.ParryAt;   // 2026-12-11 (Yan: "arm-catch needs a parry"): no dice, a PERFECT parry (F) does it
            if (Parry.Unparryable || since < 0f || since > Parry.Perfect * Parry.Long(p)) return false;
            s.ParryAt = -99f; s.ParryReady = Time.time; Parry.Count++;
            NextIntercept[p] = Time.time + InterceptCooldown;
            return Begin(p, h, !Melee.For(w).Blade ? ExecPose.StealBlunt : Melee.Pointed(w) ? ExecPose.StealBlade : ExecPose.StealChop);   // a knife is stabbed in; an axe has no point and is chopped in; a club comes down over the head
        }

        static int _customNext;
        /// <summary>2026-12-02 (dev key F3, editor / development builds): plays the next animation made in the editor (ExecPose.CustomKinds: the kinds in executions.json that the game does not trigger itself) on the nearest living human within 9 tiles, ignoring the usual conditions.</summary>
        public static bool PlayCustom(Player p)
        {
            var kinds = ExecPose.CustomKinds(); if (kinds.Count == 0) { GameLog.Write("[DEV] no custom execution in executions.json (the editor's New button makes one)"); return false; }
            return PlayKind(p, kinds[_customNext++ % kinds.Count]);
        }
        /// <summary>Plays one named kind of the data on the nearest living human within 9 tiles (dev key F3 cycles through them; the harness plays one by name).</summary>
        public static bool PlayKind(Player p, string kind)
        {
            if (p == null || Active(p) || !Rt.On || !ExecPose.Known(kind)) return false;
            HumanEnemy best = null; float bd = 81f; var (px, py) = Ballistics.Pos(p);
            foreach (var e in EncounterState.Enemies) if (e is HumanEnemy h && h.IsAlive() && !CoopScale.IsBoss(h) && !IsTaken(h)) { var (hx, hy) = Ballistics.Pos(h); float d = (hx - px) * (hx - px) + (hy - py) * (hy - py); if (d < bd) { bd = d; best = h; } }
            if (best == null) { GameLog.Write("[DEV] no human enemy within 9 tiles (Testing Ground spawns one)"); return false; }
            bool ok = Begin(p, best, kind); GameLog.Write($"[DEV] execution '{kind}' on {best.Name}"); return ok;
        }

        static bool Begin(Player p, HumanEnemy h, string kind, bool watch = false)
        {
            var s = Rt.Of(p); var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(h);
            float dx = hx - px, dy = hy - py, d = Mathf.Sqrt(dx * dx + dy * dy);
            s.AimAt = (hx, hy);                                                                            // faces him
            Prune();
            // He ends up BESIDE the victim, in his row, on the side he came from (the poses and the hands are authored side on; a victim straight above or below would put the anchors outside the cell)
            float side = Mathf.Abs(px - hx) > 0.1f ? Mathf.Sign(px - hx) : -1f, tx = hx + side * CloseTo, ty = hy;
            var e = new Exec { P = p, Victim = h, Kind = kind, Start = Time.time, LastT = 0f, Held = h.EquippedWeapon, Armed = CombatRules.IsMelee(p.EquippedWeapon), Bare = p.EquippedWeapon == null,
                StartX = px, StartY = py, TargetX = tx, TargetY = ty, VUx = -side, FaceX = px - hx, FaceY = py - hy, Lunges = (tx - px) * (tx - px) + (ty - py) * (ty - py) > 0.0004f };
            Doing[p] = e; OfVictim[h] = e;
            float total = TotalOf(kind);
            Taken[h] = Time.time + total + Grace + 0.5f; OpenUntil[h] = Time.time + total + 1f;
            RtAi.Hold(h, total + 1f); RtAi.Pin(h, total + 1f);
            h.StatusEffects.Prone = kind == Generic ? false : h.StatusEffects.Prone;
            if (ExecPose.Known(kind))                                                                      // scripted poses on both units' melee frames (HeldPoseMath.MeleeFrame)
            {
                var c = Melee.ChargeOf(p); c.ScriptKind = kind; c.ScriptVictim = false; c.ScriptAt = Melee.T;
                var v = Melee.ChargeOf(h); v.ScriptKind = kind; v.ScriptVictim = true; v.ScriptAt = Melee.T;
            }
            else if (p.EquippedWeapon != null) { var wind = CombatFx.Push("melee", p, h, p.EquippedWeapon); wind.Now = true; }   // the plain swing pose (synced to friends)
            Relate(p, Doing[p]);
            if (watch) foreach (var other in EncounterState.Enemies)                                           // the others watch: no shots, no steps for as long as it plays (bosses carry on)
            {
                if (!(other is Mutant om) || other == h || !other.IsAlive() || CoopScale.IsBoss(other)) continue;
                var (ox, oy) = Ballistics.Pos(other); if ((ox - px) * (ox - px) + (oy - py) * (oy - py) > WatchRadius * WatchRadius) continue;
                RtAi.Hold(om, total + 0.3f); RtAi.Pin(om, total + 0.3f);
            }
            Boss.HitStop(0.06f);
            return true;
        }

        // ------------------------------------------------------------------ co-op (2026-12-03, rule 9): the host plays the execution; a client gets (kind, who, whom, how long ago, which way the victim faces) in the snapshot and plays the same scripted poses from them
        // (the pose, the limbs, the held gun, the facing are all a function of the kind and the age; the bodies' paths arrive as ordinary positions and offsets). Not synced: the blood the events spray (Blood.Hit), the victim's pass-through separation.
        public static List<string> NetKinds() { var l = new List<string> { ExecPose.Slash, ExecPose.Crush, ExecPose.StealBlade, ExecPose.StealChop, ExecPose.StealBlunt }; var c = ExecPose.CustomKinds(); c.Sort(System.StringComparer.Ordinal); l.AddRange(c); return l; }
        /// <summary>Host: the scripted executions running now (at most 2 are sent): executor, victim, kind, age in seconds, and the unit vector (tile space) from the victim toward where the executor stood.</summary>
        public static List<(Player p, HumanEnemy v, string kind, float age, float fx, float fy)> NetList()
        {
            var r = new List<(Player, HumanEnemy, string, float, float, float)>();
            foreach (var kv in Doing) { var e = kv.Value; if (e.Net || e.Victim == null || !ExecPose.Known(e.Kind) || Time.time >= e.Start + TotalOf(e.Kind) + 0.3f) continue; float l = Mathf.Max(0.001f, Mathf.Sqrt(e.FaceX * e.FaceX + e.FaceY * e.FaceY)); r.Add((kv.Key, e.Victim, e.Kind, Time.time - e.Start, e.FaceX / l, e.FaceY / l)); }
            return r;
        }
        /// <summary>Client: this execution is playing on the host. The first time it is seen (or when its clock drifts) the scripted poses start on both units' melee frames at the same age; every snapshot after that only keeps it alive.</summary>
        public static void NetMirror(Player p, HumanEnemy v, string kind, float age, float fx, float fy)
        {
            if (p == null || v == null || !ExecPose.Known(kind)) return; float start = Time.time - age;
            if (Doing.TryGetValue(p, out var old) && old.Net && old.Kind == kind && old.Victim == v && Mathf.Abs(old.Start - start) < 0.3f) return;
            var e = new Exec { P = p, Victim = v, Kind = kind, Start = start, Net = true, FaceX = fx, FaceY = fy, Held = v.EquippedWeapon, Cut = age >= CutOf(kind) }; Doing[p] = e; OfVictim[v] = e; var evs0 = ExecPose.EventsOf(kind); while (e.EvNext < evs0.Length && evs0[e.EvNext].T < age) e.EvNext++;
            var c = Melee.ChargeOf(p); c.ScriptKind = kind; c.ScriptVictim = false; c.ScriptAt = Melee.T - age;
            var vc = Melee.ChargeOf(v); vc.ScriptKind = kind; vc.ScriptVictim = true; vc.ScriptAt = Melee.T - age;
            Relate(p, e);
        }
        /// <summary>Client: the blood an execution sprays is made from the same moments as on the host (the gore burst, the knee, the gush) - blood is drawn from the view's own drops and stains, so nothing travels. The shot's and the finisher's blood already come with their effects.</summary>
        static void NetBlood(Player p, Exec e)
        {
            if (e.Victim == null) return; float t = Time.time - e.Start; var evs = ExecPose.EventsOf(e.Kind);
            while (e.EvNext < evs.Length && t >= evs[e.EvNext].T) { if (evs[e.EvNext].Kind == "gore") GoreBurst(p, e); e.EvNext++; }
            if (t >= DeathOf(e.Kind)) return;
            if (!e.Cut && t >= CutOf(e.Kind)) { e.Cut = true; if (e.Kind == ExecPose.Crush) KneeBlood(p, e); }
            if (ExecPose.Gushing(e.Kind, t) && Time.time >= e.NextGush) { Gush(p, e); e.NextGush = Time.time + 0.1f; }
        }
        /// <summary>Client, every snapshot: keep the hands anchored to the other unit and drop the executions that have run their length.</summary>
        public static void NetTick()
        {
            List<Player> done = null;
            foreach (var kv in Doing)
            {
                var e = kv.Value; if (!e.Net) continue; if (Time.time >= e.Start + TotalOf(e.Kind) + 0.3f) { (done ?? (done = new List<Player>())).Add(kv.Key); continue; }
                Relate(kv.Key, e); NetBlood(kv.Key, e);
            }
            if (done != null) foreach (var p in done) { var e = Doing[p]; Doing.Remove(p); if (e.Victim != null) { OfVictim.Remove(e.Victim); var vc = Melee.ChargeOf(e.Victim); if (vc.ScriptKind == e.Kind) vc.ScriptKind = null; } var c = Melee.ChargeOf(p); if (c.ScriptKind == e.Kind) c.ScriptKind = null; }
        }

        static float CutOf(string kind) => kind == Generic ? StrikeAt : ExecPose.Timing(kind).Cut;
        static float DeathOf(string kind) => kind == Generic ? StrikeAt : ExecPose.Timing(kind).Death;
        static float TotalOf(string kind) => kind == Generic ? Seconds : ExecPose.Timing(kind).Total;

        static void Prune()
        {
            float now = Time.time; List<HumanEnemy> gone = null;
            foreach (var kv in OpenUntil) if (now > kv.Value + 5f || !kv.Key.IsAlive()) (gone ?? (gone = new List<HumanEnemy>())).Add(kv.Key);
            if (gone != null) foreach (var g in gone) { OpenUntil.Remove(g); Taken.Remove(g); OfVictim.Remove(g); }
        }

        /// <summary>Locked and untouchable from the start until Grace after the animation ends.</summary>
        public static bool Active(Player p) => p != null && Doing.TryGetValue(p, out var e) && Time.time < e.Start + TotalOf(e.Kind) + Grace;
        /// <summary>This player's execution lets him walk through `u` (the victim of a kind with passThrough): Rt.Separate leaves them overlapped.</summary>
        public static bool PassesThrough(Player p, ICombatant u) => p != null && Doing.TryGetValue(p, out var e) && e.Victim == u && ExecPose.PassThrough(e.Kind) && Time.time < e.Start + TotalOf(e.Kind) + Grace;
        /// <summary>The kind this player is playing now (for the views and the tests), or null.</summary>
        public static string KindOf(Player p) => Active(p) ? Doing[p].Kind : null;

        /// <summary>Rt.PlayerTick, every frame: runs the sequence for this player.</summary>
        public static void Tick(Player p)
        {
            if (!Doing.TryGetValue(p, out var e)) return;
            float t = Time.time - e.Start;
            if (!e.Dead)
            {
                if (e.Victim == null || !e.Victim.IsAlive() || !EncounterState.Enemies.Contains(e.Victim)) { End(p, e); return; }   // someone else got him first, or the map changed
                Lunge(p, e, t); Choreograph(p, e, t); Slip(e, t); Relate(p, e); FireEvents(p, e, t);
                if (!e.Contacted && ExecPose.ContactAt(e.Kind) >= 0f && t >= ExecPose.ContactAt(e.Kind)) { e.Contacted = true; Boss.HitStop(0.07f); }   // the hands close on his wrist
                if (!e.Cut && t >= CutOf(e.Kind)) DoCut(p, e);
                if (ExecPose.Gushing(e.Kind, t) && Time.time >= e.NextGush) { Gush(p, e); e.NextGush = Time.time + 0.1f; }
                if (t >= DeathOf(e.Kind)) Strike(p, e);
            }
            if (t >= TotalOf(e.Kind) + Grace) End(p, e);
            e.LastT = t;
        }

        /// <summary>The executor's feet (ExecPose.Move): from where the slide in ended he coils back, bursts through, slides past or steps in, as the kind asks. Absolute targets each frame, so a step a wall or a body refused is
        /// made up the next frame; a step is never more than 0.4 tiles.</summary>
        static void Choreograph(Player p, Exec e, float t)
        {
            if (!ExecPose.Known(e.Kind) || t < LungeSeconds || (e.Lunges && !e.Arrived)) return;          // (after the slide in)
            var (px, py) = Ballistics.Pos(p);
            if (!e.HasHome)
            {
                var (hx, hy) = Ballistics.Pos(e.Victim); float dx = hx - px, dy = hy - py, d = Mathf.Sqrt(dx * dx + dy * dy);
                e.HomeX = px; e.HomeY = py; e.Ux = d > 0.001f ? dx / d : 1f; e.Uy = d > 0.001f ? dy / d : 0f; e.HasHome = true;
            }
            var (along, side) = ExecPose.Move(e.Kind, t);
            if (p.EquippedWeapon != null && !CombatRules.IsMelee(p.EquippedWeapon)) { var (gc, gk) = WeaponArt.Identify(p.EquippedWeapon.Db); along += ExecPose.ReachDelta(e.Kind, t, gc, gk); }   // a longer or shorter gun: stand so its muzzle is where the authored gun's was
            float vx = -e.Uy, vy = e.Ux;                                                                   // to the right of the line toward him (tile space, y down)
            float tx = e.HomeX + e.Ux * along + vx * side, ty = e.HomeY + e.Uy * along + vy * side, mx = tx - px, my = ty - py, m = Mathf.Sqrt(mx * mx + my * my);
            if (m > 0.4f) { mx *= 0.4f / m; my *= 0.4f / m; }
            if (m > 0.001f) Rt.MoveBy(p, mx, my, ExecPose.PassThrough(e.Kind) ? e.Victim : null);
        }

        /// <summary>2026-12-02 (Yan: "add a muzzle flash and screen shake on the shot"): the kind's events in time order. "shot": the executor's real gun (if he holds one) fires at the victim's head through the normal shot effect (CombatFx "shot", Now: muzzle flash,
        /// sound, casing, recoil, tracer, the gun's own shake) and blood sprays from the head; no ammo is spent. "shake": the camera shakes (`camshake`, amp in tiles; CombatFxView). "hitstop": the game freezes for amp seconds.</summary>
        static void FireEvents(Player p, Exec e, float t)
        {
            var evs = ExecPose.EventsOf(e.Kind);
            while (e.EvNext < evs.Length && t >= evs[e.EvNext].T)
            {
                var ev = evs[e.EvNext++];
                if (ev.Kind == "shot")
                {
                    var w = p.EquippedWeapon; if (w == null || CombatRules.IsMelee(w)) continue;
                    string part = ev.Part ?? "Head"; var fx = CombatFx.Push("shot", p, e.Victim, w); fx.Now = true; fx.Hit = true; fx.Part = part;       // (`part` in the event: a burst into the torso before the head shot)
                    var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(e.Victim); float dx = hx - px, dy = hy - py, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
                    Blood.Hit(e.Victim, hx, hy, dx / d, dy / d, 120, false, Blood.HeightOf(part), w, part);
                }
                else if (ev.Kind == "vshot")                                                           // 2026-12-03 (Yan: victim side): the victim's own gun fires at where the executor stood - a miss (no Hit, no blood, no ammo)
                {
                    var vw = e.Victim.EquippedWeapon; if (vw == null || CombatRules.IsMelee(vw)) continue;
                    var fx = CombatFx.Push("shot", e.Victim, p, vw); fx.Now = true; fx.Hit = false;
                    var (vx, vy) = Ballistics.Pos(e.Victim); float lx, ly;                                      // 2026-12-03: he fires at where the executor WAS 0.15 s ago (the data aims his gun there: tools aim_victims.py) and the round carries on past it
                    if (e.HasHome) { var (al, sd) = ExecPose.Move(e.Kind, Mathf.Max(0f, t - 0.15f)); lx = e.HomeX + e.Ux * al - e.Uy * sd; ly = e.HomeY + e.Uy * al + e.Ux * sd; } else (lx, ly) = Ballistics.Pos(p);
                    ly += ev.Amp;   // the data's miss (tiles, + = down the screen): a wounded man shoots wide of where you were
                    float mdx = lx - vx, mdy = ly - vy, md = Mathf.Max(0.3f, Mathf.Sqrt(mdx * mdx + mdy * mdy)); fx.EndX = vx + mdx / md * (md + 4f); fx.EndY = vy + mdy / md * (md + 4f);
                }
                else if (ev.Kind == "gore") GoreBurst(p, e);                                           // the head goes: a heavy burst from the head, up and back, and the blood keeps coming (gushLen)
                else if (ev.Kind == "shake") { var fx = CombatFx.Push("camshake", p, null); fx.Seconds = ev.Amp; fx.Now = true; }
                else if (ev.Kind == "hitstop") Boss.HitStop(ev.Amp);
            }
        }

        /// <summary>2026-12-02 (Yan: "make both bodies movable"): the victim's body path from the data (ExecPose.VictimMove, tiles along his row away from the executor and to the right of that): Rt.SetSlide carries him - hitbox and every view follow like a
        /// walking body - at most 1.2 tiles each way. Settle puts him down where it ended when the execution is over.</summary>
        static void Slip(Exec e, float t)
        {
            if (e.Victim == null || !ExecPose.VictimMoves(e.Kind)) return;
            var (a, s) = ExecPose.VictimMove(e.Kind, t); a = Mathf.Clamp(a, -1.2f, 1.2f); s = Mathf.Clamp(s, -1.2f, 1.2f);
            Rt.SetSlide(e.Victim, e.VUx * a, e.VUx * s); e.Slipped = true;
        }
        static void Settle(Exec e)
        {
            if (!e.Slipped || e.Victim == null) return; e.Slipped = false;
            var (fx, fy) = Rt.Offset(e.Victim); Rt.SetOffset(e.Victim, Mathf.Clamp(fx, -0.48f, 0.48f), Mathf.Clamp(fy, -0.48f, 0.48f)); Rt.ReleaseSlide(e.Victim);   // stays where the path left him (inside his tile)
        }

        /// <summary>The scripted hands anchor to the other unit: tell the executor's pose how far (in character px, toward the victim) and how much higher/lower the victim's cell is.</summary>
        static void Relate(Player p, Exec e)
        {
            if (!ExecPose.Known(e.Kind)) return;
            var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(e.Victim);
            var c = Melee.ChargeOf(p); c.ScriptRelX = Mathf.Abs(hx - px) * 16f; c.ScriptRelY = (hy - py) * 16f;
            var v = Melee.ChargeOf(e.Victim); v.ScriptRelX = c.ScriptRelX; v.ScriptRelY = c.ScriptRelY;
        }

        /// <summary>The executor slides to his spot beside the victim over LungeSeconds (a slide, not a jump): absolute targets, a step never more than 0.4 tiles.</summary>
        static void Lunge(Player p, Exec e, float t)
        {
            var (hx, hy) = Ballistics.Pos(e.Victim); Rt.Of(p).AimAt = (hx, hy);
            if (!e.Lunges || e.Arrived) return;                   // 2026-12-02: only the slide in: once he stands on his spot Choreograph walks him (before this Lunge pulled him back to the spot every frame, so no path could take him more than 0.4 tiles from it)
            // An L, not a straight line: sideways first, then along (a straight path to a spot beside a victim who is above or below cuts through his 0.8-tile body gap and Rt.Crowds refuses the step)
            float f = Mathf.Clamp01(t / LungeSeconds), fx = Mathf.Clamp01(f * 2f), fy = Mathf.Clamp01(f * 2f - 1f); fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            var (px, py) = Ballistics.Pos(p); float mx = e.StartX + (e.TargetX - e.StartX) * fx - px, my = e.StartY + (e.TargetY - e.StartY) * fy - py, m = Mathf.Sqrt(mx * mx + my * my);
            if (m > 0.4f) { mx *= 0.4f / m; my *= 0.4f / m; }
            if (m > 0.001f) Rt.MoveBy(p, mx, my);
            if (t >= LungeSeconds && (m < 0.03f || t >= LungeSeconds + 0.3f)) e.Arrived = true;   // (or he could not get there: do not fight the walk)
        }

        /// <summary>For the view's aim point: a victim of a kind with `victimTurns: false` keeps facing the way he faced at the start (tile-space vector toward where the executor stood); null = face the other one as usual.</summary>
        public static bool FacingFixed(ICombatant u, out float dx, out float dy)
        {
            dx = dy = 0f; if (!(u is HumanEnemy h) || !OfVictim.TryGetValue(h, out var e) || !ExecPose.VictimKeepsFacing(e.Kind) || Time.time >= e.Start + TotalOf(e.Kind) + 0.3f) return false;
            dx = e.FaceX; dy = e.FaceY; return true;
        }

        /// <summary>For the views: the other party of an execution this unit is in (the victim for the executor, the executor for the victim), so both FACE each other - the crosshair and the nearest player are not who they face.</summary>
        public static ICombatant Counterpart(ICombatant u)
        {
            if (u is Player p && Doing.TryGetValue(p, out var e) && ExecPose.Known(e.Kind) && Time.time < e.Start + TotalOf(e.Kind) + 0.3f) return e.Victim;
            if (u is HumanEnemy h && OfVictim.TryGetValue(h, out var ev) && ExecPose.Known(ev.Kind) && Time.time < ev.Start + TotalOf(ev.Kind) + 0.3f) return ev.P;
            return null;
        }

        static void GoreBurst(Player p, Exec e)
        {
            var (px, py) = Ballistics.Pos(p); var (hx, hy) = Ballistics.Pos(e.Victim); float dx = hx - px, dy = hy - py, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
            for (int k = 0; k < 3; k++) Blood.Hit(e.Victim, hx, hy, dx / d + Random.Range(-0.5f, 0.5f), dy / d + Random.Range(-0.5f, 0.5f), 450, true, 0.95f, p.EquippedWeapon, "Head");
        }

        /// <summary>The blow crosses its target: a slash starts its gush, a crush splashes at the knee, a steal changes hands.</summary>
        static void DoCut(Player p, Exec e)
        {
            e.Cut = true; Boss.HitStop(0.08f);
            var (x, y) = Ballistics.Pos(e.Victim);
            if (e.Kind == ExecPose.Crush) KneeBlood(p, e);
            if (e.Kind == ExecPose.Slash) { var blow = CombatFx.Push("melee", p, e.Victim, p.EquippedWeapon); blow.Now = true; }
        }

        static void KneeBlood(Player p, Exec e) { var (x, y) = Ballistics.Pos(e.Victim); Blood.Hit(e.Victim, x, y, 0f, 1f, 80, false, 0.25f, p.EquippedWeapon, "Legs"); }

        static void Gush(Player p, Exec e)
        {
            var (x, y) = Ballistics.Pos(e.Victim);
            Blood.Hit(e.Victim, x, y, Random.Range(-0.25f, 0.25f), 1f, 30, false, 0.85f, p.EquippedWeapon, "Head");   // down the front of him (small and not too often: the shared drop cap is 220)
        }

        static void Strike(Player p, Exec e)
        {
            e.Dead = true; var v = e.Victim;
            var fx = CombatFx.Push("finisher", p, v, ExecPose.IsSteal(e.Kind) ? e.Held : p.EquippedWeapon); fx.Now = true; fx.Hit = true; fx.Killed = true;   // blood, shake, the deathblow's sound; the ragdoll falls away from the blow
            if (ExecPose.HeadOff(e.Kind)) { fx.HeadOff = true; fx.Part = "Head"; fx.Overkill = 200; }   // headOff: only the head comes off (and a lot of blood)
            v.Hp = 0; Weapon.OnTargetKilled(p, v);
            Boss.HitStop(0.22f);
            p.ApplyTemporaryHP(TempHp);
            Rt.AddFocus(p, FocusRefill);
            string how = e.Kind == ExecPose.Slash ? $"You open {v.Name}'s throat." : e.Kind == ExecPose.Crush ? $"You break {v.Name} at the knee and finish him." : e.Kind == ExecPose.StealBlade ? $"You wrench the knife from {v.Name} and put it in him." : e.Kind == ExecPose.StealChop ? $"You tear the axe from {v.Name} and bury it in his neck."
                : e.Kind == ExecPose.StealBlunt ? $"You tear the weapon from {v.Name} and bring it down on his head." : e.Bare ? $"You break {v.Name}." : e.Armed ? $"You cut {v.Name} down." : $"A point-blank shot ends {v.Name}.";
            GameLog.Event(how + " Temporary health, Focus refilled.");
        }

        static void End(Player p, Exec e)
        {
            Settle(e); Doing.Remove(p); if (e.Victim != null) { Taken.Remove(e.Victim); OfVictim.Remove(e.Victim); var vc = Melee.ChargeOf(e.Victim); if (vc.ScriptKind == e.Kind) vc.ScriptKind = null; }
            var c = Melee.ChargeOf(p); if (c.ScriptKind == e.Kind) c.ScriptKind = null;
        }
        /// <summary>The executor died or left (Rt.PlayerTick no longer runs for the dead): let go of the victim.</summary>
        public static void Abort(Player p) { if (p != null && Doing.TryGetValue(p, out var e)) End(p, e); }

        // ---- what the views ask ----
        /// <summary>The weapon to draw in this unit's hands: a steal puts the victim's weapon in the executor's hands (hidden until it is wrenched free, ExecPose.Beat.HideWeapon) and leaves the victim's hands empty from then on.</summary>
        public static Weapon ShownWeapon(ICombatant u, Weapon real)
        {
            if (u is Player pp && Parry.Drawn(pp) is Weapon pw) return pw;                       // 2026-12-07: F parries with the slotted blade, the gun stays equipped
            if (u is Player p && Doing.TryGetValue(p, out var e) && ExecPose.IsSteal(e.Kind) && Time.time < e.Start + TotalOf(e.Kind) + 0.3f) return e.Held ?? real;
            if (u is HumanEnemy h && OfVictim.TryGetValue(h, out var ev) && ExecPose.IsSteal(ev.Kind) && ExecPose.WeaponWithExecutor(ev.Kind, Time.time - ev.Start)) return null;
            return real;
        }


        /// <summary>A stab or a chop leaves the weapon IN the victim: once he has been struck (his ragdoll is about to start) the view asks who struck him, to carry the executor's weapon over onto the falling body.</summary>
        public static bool EmbedOf(ICombatant victim, out Player executor)
        {
            executor = null;
            if (!(victim is HumanEnemy h) || !OfVictim.TryGetValue(h, out var e) || !e.Dead || !ExecPose.Embeds(e.Kind)) return false;
            executor = e.P; return true;
        }
    }
}
