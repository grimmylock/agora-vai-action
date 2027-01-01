// Real-time fork, batch 1 (ACTION_DESIGN.md): the game runs on the clock instead of turns.
//  - You: WASD moves you freely inside and across tiles (walls collide), Shift sprints on stamina, Ctrl crouches (the old
//    sneak), right mouse aims (slower, steadier, the camera looks further), left mouse fires (held for automatics), R reloads
//    over the gun's reload time (again: clears a jam). Your tile still drives the rules underneath (X/Y, exits, anomalies).
//  - Enemies (bridge until RT batch 4): each one in a fight takes an old-style turn every ~3 s (EnemyAI.TakeTurn): it moves
//    and its gunfire becomes real rounds (Weapon.Fire -> Gunplay.NpcShoot). Melee and mutant strikes still use the old rolls.
//  - Every 6 s of fighting counts as a round for upkeep: bleeding, status effects, radio calls, the fight ending.
//  - The world clock always runs (exploring and fighting alike): a game minute every 1/4.2 s, as Batch 67's exploring clock.
// Rt.On is false in the offline harness (its fight probes stay turn-based) and true in the game (PlayerController.Awake).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameCore
{
    public static class Rt
    {
        public static bool On, Paused;

        // ---- where each unit stands inside its tile (tile space, y down; within +-0.5) ----
        static readonly Dictionary<ICombatant, (float x, float y)> Off = new Dictionary<ICombatant, (float, float)>();
        public static (float x, float y) Offset(ICombatant u)
        {
            var (sx, sy) = u != null && Slide.TryGetValue(u, out var sl) ? sl : (0f, 0f);
            if (u != null && Feet.TryGetValue(u, out var ft)) { sx += ft.X; sy += ft.Y; }
            if (u != null && Off.TryGetValue(u, out var o)) return (o.x + sx, o.y + sy);
            if (u == null || u is Player) return (0f, 0f);
            int h = CombatantUtil.StableId(u) * 73856093;             // NPCs: the fixed spot of Batch 114 (RT 7z-d: stable, not GetHashCode)
            return (((h & 255) / 255f - 0.5f) * 0.55f + sx, -(((h >> 8) & 255) / 255f - 0.5f) * 0.4f + sy);
        }
        public static void SetOffset(ICombatant u, float x, float y) => Off[u] = (x, y);
        // 2026-12-26: a duel boss's footwork (DuelStep: the Visor springs back and comes in again with every stab), on top of where he stands: part of Offset, so rounds, blades and the picture all agree. Kept out of the
        // glide (which would smooth it away). The host sets it each frame; a friend's copy gets it 20 times a second and eases toward it (EaseStep). Air = how high a leap has him, for a friend's picture only.
        class Footwork { public float X, Y, Air, ToX, ToY, ToAir, Speed; public bool Net; }
        static readonly Dictionary<ICombatant, Footwork> Feet = new Dictionary<ICombatant, Footwork>();
        public static (float x, float y) Step(ICombatant u) => u != null && Feet.TryGetValue(u, out var s) ? (s.X, s.Y) : (0f, 0f);
        public static float StepAir(ICombatant u) => u != null && Feet.TryGetValue(u, out var s) ? s.Air : 0f;
        /// <summary>How fast the footwork moves him now (tiles a second).</summary>
        public static float StepSpeed(ICombatant u) => u != null && Feet.TryGetValue(u, out var s) ? s.Speed : 0f;
        public static void SetStep(ICombatant u, float x, float y, float dt)
        {
            if (u == null) return; if (!Feet.TryGetValue(u, out var s)) { if (x == 0f && y == 0f) return; Feet[u] = s = new Footwork(); }
            s.Speed = dt > 1e-5f ? Mathf.Sqrt((x - s.X) * (x - s.X) + (y - s.Y) * (y - s.Y)) / dt : 0f; s.X = x; s.Y = y; s.Net = false;
        }
        public static void SetStepNet(ICombatant u, float x, float y, float air) { if (u == null) return; if (!Feet.TryGetValue(u, out var s)) { if (x == 0f && y == 0f && air == 0f) return; Feet[u] = s = new Footwork(); } s.ToX = x; s.ToY = y; s.ToAir = air; s.Net = true; }
        public static void EaseStep(ICombatant u, float dt)
        {
            if (!Feet.TryGetValue(u, out var s) || !s.Net || dt <= 0f) return; float k = 1f - Mathf.Exp(-dt / 0.03f), x = s.X, y = s.Y;
            s.X += (s.ToX - s.X) * k; s.Y += (s.ToY - s.Y) * k; s.Air += (s.ToAir - s.Air) * k; s.Speed = Mathf.Sqrt((s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y)) / dt;
        }
        // the first real-time playtest ("some of my shots seem to pass straight through them"): an NPC's tile changes in one jump
        // and its sprite used to walk over after it, so the body you shot at was up to a tile behind its hitbox. Now the jump is
        // undone as a slide that runs out at its walking speed (Glide), and everyone is drawn where the rounds see them.
        static readonly Dictionary<ICombatant, (float x, float y)> Was = new Dictionary<ICombatant, (float, float)>();
        static readonly Dictionary<ICombatant, (float x, float y)> Slide = new Dictionary<ICombatant, (float, float)>();
        public static bool Free(ICombatant u) => On && u != null;     // drawn where it really is, no tile-to-tile walk
        /// <summary>Is this body still sliding to catch up with a tile jump (Glide)? That is what 'walking' looks like on screen, for NPCs and for co-op mirrors alike.</summary>
        /// <summary>2026-12-11: put a unit on a tile with no slide: a teleport, not a rush (the Visor's smoke step).</summary>
        public static void Teleport(ICombatant u, int x, int y) { if (u == null) return; u.X = x; u.Y = y; SetOffset(u, 0f, 0f); Feet.Remove(u); Slide[u] = (0f, 0f); Was[u] = (x + 0.5f, y + 0.5f); }
        public static bool Sliding(ICombatant u) => u != null && (Slide.TryGetValue(u, out var sl) && (sl.x != 0f || sl.y != 0f) || WalkedAt.TryGetValue(u, out var wt) && Time.time - wt < 0.1f);   // (a free walk counts as moving: MutantWalk plays its strip)

        // ---- free walking for NPCs (Yan, 2026-12-19: "can't they move 'freely' like human npcs?" - first the hound, then the mutants): a body walks anywhere inside the tiles like a player (Offset),
        // one axis at a time so walls, cover and bodies stop that axis (as MoveBy); its tile (X, Y) is wherever its middle is. Held from the glide while it does (the glide would ease every small move into a lag).
        static readonly Dictionary<ICombatant, float> WalkedAt = new Dictionary<ICombatant, float>();
        public static (float x, float y) Centre(ICombatant c) { var (ox, oy) = Offset(c); return (c.X + 0.5f + ox, c.Y + 0.5f + oy); }
        static bool OpenFor(ICombatant u, int x, int y) => x == u.X && y == u.Y || TerrainMap.CanEnterTile(x, y) && TerrainMap.UnitAt(x, y, u) == null && !LiveGaunt.Blocked(u, x, y);
        /// <summary>Moves its middle by (nx, ny) * len; true if it got anywhere. Stuck: back to tile steps (released to the glide).</summary>
        public static bool WalkFree(Mutant u, float nx, float ny, float len)
        {
            var (x, y) = Centre(u); bool moved = false;
            if (LiveGaunt.Climbs && LiveGaunt.Begin(u, Mathf.FloorToInt(x + nx * 0.45f), Mathf.FloorToInt(y + ny * 0.45f))) return true;          // onto low cover: it climbs (LiveGaunt.Cover.cs)
            SetSlide(u, 0f, 0f);   // a glide still running is folded into where it stands (SetOffset below), and held
            float x2 = x + nx * len; int tx = Mathf.FloorToInt(x2);
            bool free = !WorldArt.Curved || WorldArt.RockOn || WorldArt.SolidAt(x, y);                  // a round tank corner stops a body's middle too (never one already in it)
            if (Mathf.Abs(nx * len) > 1e-4f && OpenFor(u, tx, u.Y) && (free || !WorldArt.SolidAt(x2, y))) { x = x2; u.X = tx; moved = true; }
            float y2 = y + ny * len; int ty = Mathf.FloorToInt(y2);
            if (Mathf.Abs(ny * len) > 1e-4f && OpenFor(u, u.X, ty) && (free || !WorldArt.SolidAt(x, y2))) { y = y2; u.Y = ty; moved = true; }
            SetOffset(u, x - u.X - 0.5f, y - u.Y - 0.5f);
            if (moved) WalkedAt[u] = Time.time; else ReleaseSlide(u);
            return moved;
        }
        /// <summary>Puts its middle there (its tile is set by the caller), without a glide: a walk in small steps.</summary>
        public static void PutFree(Mutant u, float x, float y) { SetSlide(u, 0f, 0f); SetOffset(u, x - u.X - 0.5f, y - u.Y - 0.5f); WalkedAt[u] = Time.time; }
        /// <summary>A straight line to tile (tx, ty) from where it stands. No while a tile step is still sliding in (it is drawn on another tile than it holds): walking free then would drag it
        /// back to that tile and undo the step, every step, for good - the Hulk flickering behind the morgue's doorway (Yan, 2026-12-27).</summary>
        public static bool ClearWalk(Mutant u, int tx, int ty)
        {
            var (ux, uy) = Centre(u);
            return Mathf.FloorToInt(ux) == u.X && Mathf.FloorToInt(uy) == u.Y && GameServices.Grid != null && GameServices.Grid.CheckLineOfSight(u.X, u.Y, tx, ty) && !(LiveGaunt.Climbs && LiveGaunt.Walled(u, tx, ty));
        }
        /// <summary>Walks toward `t` at `speed` tiles a second this frame when it has a clear line to it, stopping `stop` tiles from its middle; true if it walked.</summary>
        public static bool WalkFreeTo(Mutant u, ICombatant t, float speed, float stop)
        {
            if (t == null) return false;
            var (gx, gy) = Centre(t); return WalkFreeTo(u, gx, gy, t.X, t.Y, speed, stop);
        }
        /// <summary>The same toward a point (gx, gy) in tile (tx, ty): a tile goal's middle.</summary>
        public static bool WalkFreeTo(Mutant u, float gx, float gy, int tx, int ty, float speed, float stop)
        {
            var (ux, uy) = Centre(u); float dx = gx - ux, dy = gy - uy, d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d <= stop || !ClearWalk(u, tx, ty)) return false;
            if (!WalkFree(u, dx / d, dy / d, Mathf.Min(speed * Time.deltaTime, d - stop))) return false;
            if (Mathf.Abs(dx) > 0.05f) u.FaceToward(tx, u.Y);
            return true;
        }

        // 2026-11-12: a pounce carries the body across by the animation's own travel curve (MutantAttack), so Glide leaves a held body alone and only follows where its tile is
        static readonly HashSet<ICombatant> Held = new HashSet<ICombatant>();
        public static void HoldSlide(ICombatant u) { if (u != null) Held.Add(u); }
        public static void SetSlide(ICombatant u, float x, float y) { if (u != null) { Held.Add(u); Slide[u] = (x, y); } }
        public static void ReleaseSlide(ICombatant u) { if (u != null) { Held.Remove(u); Slide[u] = (0f, 0f); var (rox, roy) = Offset(u); var (fx, fy) = Step(u); Was[u] = (u.X + 0.5f + rox - fx, u.Y + 0.5f + roy - fy); } }   // 2026-11-22 (Yan: the Veil "teleports" after its lunge): remember where it stands NOW instead of forgetting, so a step taken in the same frame still glides
        /// <summary>Knocked down: sprawled for `seconds` like after a dive (can't move, a low target).</summary>
        public static void Knockdown(Player p, float seconds) { if (p == null) return; var s = Of(p); s.DiveUntil = -1f; s.RollUntil = -1f; s.ProneUntil = Mathf.Max(s.ProneUntil, Time.time + seconds); }

        /// <summary>A knock-back: slides the body (dx, dy) tiles over `seconds`, fast at first and easing out, stopped by walls and friends like walking (MoveBy). Yan, 2026-11-16: the eel "teleports the player around instead of knocking him back".</summary>
        public static void Shove(Player p, float dx, float dy, float seconds = 0.35f)
        {
            if (p == null || (dx == 0f && dy == 0f)) return;
            var s = Of(p); s.ShoveX = dx; s.ShoveY = dy; s.ShoveFrom = Time.time; s.ShoveLen = Mathf.Max(0.05f, seconds);
        }
        static void ShoveTick(Player p, State s)
        {
            if (s.ShoveFrom < 0f) return;
            float u0 = Mathf.Clamp01((Time.time - Time.deltaTime - s.ShoveFrom) / s.ShoveLen), u1 = Mathf.Clamp01((Time.time - s.ShoveFrom) / s.ShoveLen);
            float e0 = 1f - (1f - u0) * (1f - u0), e1 = 1f - (1f - u1) * (1f - u1), d = e1 - e0;      // ease-out: the share of the slide done this frame
            if (d > 0f) MoveBy(p, s.ShoveX * d, s.ShoveY * d);
            if (u1 >= 1f) s.ShoveFrom = -1f;
        }

        public static void Glide(float dt)
        {
            foreach (var e in EncounterState.Enemies)
            {
                EaseStep(e, dt); var (stx, sty) = Step(e);
                if (Held.Contains(e)) { var (hx, hy) = Slide.TryGetValue(e, out var hs) ? hs : (0f, 0f); hx += stx; hy += sty; var (hox, hoy) = Offset(e); Was[e] = (e.X + 0.5f + hox - hx, e.Y + 0.5f + hoy - hy); continue; }
                // Melee 2e (Yan: "characters teleporting around"): the spot inside the tile too (a step into reach before a swing),
                // not only the tile - every jump of where he stands slides
                var (sx, sy) = Slide.TryGetValue(e, out var sl) ? sl : (0f, 0f);
                var (ox, oy) = Offset(e); float bx = e.X + 0.5f + ox - sx - stx, by = e.Y + 0.5f + oy - sy - sty;
                if (!Was.TryGetValue(e, out var w)) { Was[e] = (bx, by); continue; }
                if (Mathf.Abs(w.x - bx) + Mathf.Abs(w.y - by) > 0.001f)
                {
                    float jx = w.x - bx, jy = w.y - by;
                    float far = e is HumanEnemy && Boss.Of(e) != null || BossFrame.Is(e) ? 30f : 2.5f;                       // 2026-12-02 (Yan: Mother Hollow teleports on her leap, the Verger on his dash): a boss's rush is up to 9 tiles, the old 2.5 limit made every long lunge a snap
                    if (Mathf.Abs(jx) <= far && Mathf.Abs(jy) <= far) { sx += jx; sy += jy; } else { sx = 0f; sy = 0f; }   // a jump far off is a teleport
                    Was[e] = (bx, by);
                }
                float len = Mathf.Sqrt(sx * sx + sy * sy), fs = Hound.Is(e) ? Hound.PaceOf(e) : BossFrame.SpeedOf(e), spd = fs > 0f ? fs : RtAi.Speed(e), rush = BossFrame.Is(e) ? Mathf.Max(RushTimeBoss, len / 14f) : e is HumanEnemy && Boss.Of(e) != null ? RushTimeBoss : RushTime;   // (a walking frame boss glides at its own pace; its rail saw is a dash of up to 14 tiles a second, never a snap)
                if (Hound.Is(e)) { float keep = Mathf.Exp(-HoundEase * spd * dt); if (len * keep < 0.005f || !e.IsAlive()) { sx = 0f; sy = 0f; } else { sx *= keep; sy *= keep; } Slide[e] = (sx, sy); continue; }   // Yan, 2026-12-19: the hound "following horizontal and vertical lines": an eased glide always heading for where it is now rounds off the zigzag of its tile steps
                float step = Mathf.Max(spd * 1.15f, len > 1.2f ? len / rush : 0f) * dt;   // a lunge rushes (game time: bullet time slows it too)
                if (LiveMutants.CalmPace(e, sx, sy) is float calm && calm > 0f) step = calm * dt;   // 2026-12-29: the new Prowler and Gaunt stroll at a walk when nothing is up
                if (len <= step || !e.IsAlive()) { sx = 0f; sy = 0f; } else { sx *= (len - step) / len; sy *= (len - step) / len; }
                Slide[e] = (sx, sy);
            }
        }

        // ---- tuning (tiles a second; stamina points) ----
        public const float Walk = 2.6f, Sprint = 4.4f, Crouch = 1.3f, AimSlow = 0.65f;
        public const float StaminaMax = 100f, SprintDrain = 18f, StaminaRegen = 14f;
        public const float Radius = 0.22f;
        public const float NpcTurnSeconds = 3f, RoundSeconds = 6f;
        public const float HoundEase = 2.5f;   // a hound's glide closes this many times its pace of the gap a second (it trails its tile by ~0.4 tile while walking)
        public const float RushTimeBoss = 0.32f;                      // 2026-11-22: a boss's lunge is drawn as a rush you can see (3 tiles in a third of a second), not a snap
        public const float RushTime = 0.12f;                          // Glide: a jump of more than 1.2 tiles (a lunge) closes in about this long   // a human enemy re-thinks its plan every ~3 s (RtAi acts in between)

        // Co-op groundwork (Yan: "if we decided to build for it from the start why are we building NOT for it?" - ACTION_DESIGN
        // "Co-op"): everything that belongs to one player's body and hands lives on that player, not in globals. The local player
        // is Me (Player.Current); a joined player (Player.Join) gets its own State and is driven by its own Input packets.
        public class State
        {
            public bool Slow;                                         // RT 9: this player has bullet time on (its own key, drains Focus)
            public float LoadingUntil = -1f;                           // 2026-12-22: a joined friend is loading a map (their last input said so): nothing touches the body until then
            public float SlowUntil = -1f;                              // the Mind Weaver's residue: x0.55 walking speed until then
            public float Stamina = StaminaMax, StaminaRest, Focus, DiveUntil = -1f, ProneUntil = -1f, RollUntil = -1f, PinnedUntil = -1f, DiveX, DiveY;
            public float VaultFrom = -1f, VaultLen, VaultX, VaultY, VaultDist, UseDone, UseFrom;
            public float ScreenReach = Vision.MaxRadius;              // 2026-11-19 (Yan: "enemies are still shooting a lot at me from veeeeery far away, I had to zoom all the way out"): how far this player's SCREEN shows (half the view's width plus how far the camera looks ahead); nobody fair-shoots from past it
            public float LookReach = Vision.MaxRadius;                // how far this player sees where they look (Vision, for fair shots)
            public int FireMode, BurstLeft;                           // 0 auto, 1 3-round burst, 2 semi (Gunplay.HasModes guns only); the rounds of the burst still to fire
            public bool Aiming;
            public bool ShieldCarry, Shielded; public float ShieldHp = -1f;   // riot shield (Shield.cs): carried / raised now / durability (-1 = full)
            public float ShoveX, ShoveY, ShoveFrom = -1f, ShoveLen;   // a knock-back in progress: the total offset, when it began, how long it takes (Rt.Shove)
            public int Moving;                                        // 0 still, 1 walking, 2 sprinting
            public Vector3 Look;                                      // camera look-ahead (world), eased by TacticalGridView
            public float PullEdge = 30f;                              // how far from the player the view's edge may be pulled toward the cursor (tiles): the gun's reach, scopes stretch it (PullEdgeOf); TacticalGridView clamps the pull to it
            public string UsingId;
            public float Reviving;                                    // seconds E has been held over a downed friend
            public (float x, float y)? AimAt;                         // RT 7z: where this player's crosshair is (tile space) - friends' guns point there
            public bool ReloadOffhand;                                // RT 7z-c: R was pressed while the right-hand gun reloaded: the left one is next
            public bool Dead;                                         // co-op: the dead penalty has been taken (Death.Tick)
            public float ThrowReadyAt;                                // a grenade can leave the hand again at this time
            public Weapon ParryWeapon; public float ParryAt = -99f, ParryReady;                  // Boss 1: when the parry key went down, when it can again
            public float BleedSince = -1f, ToxicSince = -1f, SecondWindUntil = -99f;   // 2026-11-23: when the bleeding / toxic bleed began (they clot by themselves), and the perfect parry's pause on both
            public float ThrewAt = -99f, ReachedAt = -99f, ReachDeg = float.NaN, WireActT, WireActDeg = float.NaN, WireActAt; public Act WireAct;   // ActOf
            public float FiredAt = -99f;                              // 2026-11-23: when the trigger last went down (the held weapon leaves its carry pose for a moment: HeldWeaponView.Carry)
            public float GrabAt = -99f;                               // Boss 3: when the parry key last went down, weapon or not (the eel's bite is parried bare-handed)
            public bool Diving => DiveUntil >= 0f;
            public bool RollQueued;                                   // 2026-12-15: Space pressed in the dive's last RollWindow, the Roll Out perk turns the landing into a roll
            public bool Rolling => Time.time < RollUntil;
            public bool DiveRight => DiveX >= 0f;                     // the view tilts the body into the dive
            public bool Vaulting => VaultFrom >= 0f;
            /// <summary>The hop's height now (tiles), for the view - 0 when on their feet.</summary>
            public float VaultLift => Vaulting ? VaultHeight * Mathf.Sin(Mathf.PI * Mathf.Clamp01((Time.time - VaultFrom) / VaultLen)) : 0f;
        }
        static readonly Dictionary<Player, State> States = new Dictionary<Player, State>();
        public static State Of(Player p) { if (p == null) return new State(); if (!States.TryGetValue(p, out var s)) States[p] = s = new State(); return s; }
        public static State Me => Of(Player.Current);

        /// <summary>What a player's hands are busy with, for the drawing only (SuitAct). The first ones are sent to the friends (the host's snapshot, 4 bytes a player); from Toss on they are worked out on each machine.</summary>
        public enum Act : byte { None, Medkit, Bandage, Syringe, Ration, Revive, Interact, Throw, Frag, Flash, Smoke, Molotov, Vault, Toss, Climb, Surrender, Fall, Rise, Crawl }
        public const float InteractTime = 0.5f, ThrowTime = 0.4f;
        /// <summary>The act, how far through it (0 .. 1), and which way (degrees, up the screen = 90; NaN = where he aims).</summary>
        public static (Act act, float t, float deg) ActOf(Player p)
        {
            var s = Of(p); float now = Time.time;
            if (Net.Mode == Net.Role.Client)
            {
                float len = s.WireAct == Act.Revive ? ReviveSeconds : s.WireAct == Act.Interact ? InteractTime : s.WireAct == Act.Throw ? ThrowTime : s.WireAct == Act.Vault ? VaultTime : SuitAct.Using(s.WireAct) ? SuitAct.UseTime(s.WireAct) : 0f;      // 20 snapshots a second: it runs on between two
                return (s.WireAct, len > 0f ? Mathf.Clamp01(s.WireActT + (now - s.WireActAt) / len) : s.WireActT, s.WireActDeg);
            }
            if (s.Vaulting) return (Act.Vault, Mathf.Clamp01((now - s.VaultFrom) / s.VaultLen), Mathf.Atan2(-s.VaultY, s.VaultX) * Mathf.Rad2Deg);
            if (s.UsingId != null)
                return (HeldPoseMath.UseKindOf(s.UsingId) switch { "medkit" => Act.Medkit, "bandage" => Act.Bandage, "syringe" => Act.Syringe, _ => Act.Ration }, s.UseDone > s.UseFrom ? Mathf.Clamp01((now - s.UseFrom) / (s.UseDone - s.UseFrom)) : 0f, float.NaN);
            if (s.Reviving > 0f) { var o = DownedNear(p); return (Act.Revive, Mathf.Clamp01(s.Reviving / ReviveSeconds), o != null ? DegTo(p, Ballistics.Pos(o)) : float.NaN); }
            if (now - s.ThrewAt < ThrowTime) return (Act.Throw, (now - s.ThrewAt) / ThrowTime, float.NaN);
            if (p == Player.Current && CorpseLootUI.IsOpen) return (Act.Interact, now - s.ReachedAt < InteractTime * 0.5f ? (now - s.ReachedAt) / InteractTime : 0.5f, s.ReachDeg);      // he keeps rummaging while the window is open
            if (now - s.ReachedAt < InteractTime) return (Act.Interact, (now - s.ReachedAt) / InteractTime, s.ReachDeg);
            if (p.ArmedThrowable != null) return (p.ArmedThrowable switch { "molotov" => Act.Molotov, "flashbang" => Act.Flash, "smokeGrenade" => Act.Smoke, _ => Act.Frag }, 0f, float.NaN);
            return (Act.None, 0f, float.NaN);
        }
        static float DegTo(ICombatant p, (float x, float y) at) { var (px, py) = Ballistics.Pos(p); float dx = at.x - px, dy = py - at.y; return dx * dx + dy * dy < 0.04f ? float.NaN : Mathf.Atan2(dy, dx) * Mathf.Rad2Deg; }
        /// <summary>E picked something up, searched or worked something at (x, y): he bends and reaches there.</summary>
        public static void Reach(Player p, float x, float y) { var s = Of(p); s.ReachedAt = Time.time; s.ReachDeg = DegTo(p, (x + 0.5f, y + 0.5f)); }

        /// <summary>One frame of one player's controls - read from the keyboard and mouse for the local player (Read), or sent
        /// by a joined player. Everything Rt does with a player goes through this, never the devices directly.</summary>
        public struct Input
        {
            public float X, Y;                                        // move, -1..1 each (y down)
            public bool Mode;                                         // the fire-mode key pressed (X): auto / burst / semi on the modern guns
            public bool Sneak, Sprint, Aim, Fire, FireDown, Jump, Reload, Use;   // held / held / held / held / pressed / pressed / pressed / held (E)
            public bool Fire2Down;                                    // RT 7z-c: right mouse pressed - a Gunslinger's left-hand gun
            public ushort ArmorIx; public byte Phys, Anom;             // 2026-12-15 co-op: the worn armor (index+1, 0 = none) and its real Phys/Anom DR (x200), so the host applies the friend's own armor
            public bool Parry;                                        // Boss 1: the parry key pressed (F by default, Keybinds)
            public bool Throw;                                        // 2026-11-18: the throw key pressed (T by default, Keybinds): take out a grenade / the next kind / put it away
            public byte PickSeq, Pick1;                               // 2026-12-07: a joined friend's answer in a talk box (TalkBox): the page and option+1 (0 = none)
            public bool Skip;                                         // 2026-12-07: ESC held (skips a cutscene when everyone holds, Cine.cs)
            public bool BulletTime;                                   // RT 9: the bullet-time key pressed (V by default, Keybinds)
            public (float x, float y)? Mouse;                         // the crosshair, tile space
            public bool Loading;                                      // 2026-12-22: this machine is building a map (TacticalGridView.Loading): the host keeps its body untouchable meanwhile
            public int Quick;                                          // quick slot key pressed, 1-6 (0 = none): uses Player.QuickId(Quick-1)
            public bool Ping; public byte Order;                       // 2026-12-18: the middle mouse button pressed (a ping at the crosshair), the squad wheel's pick (Squad.Attack/Defend/Ignore, 0 = none)
            public KitGun[] Kit;                                       // a joined friend's weapons: hand, second pistol, melee slot (null = not sent)
            public byte[] Stock; public bool Dark; public byte Item;   // with Kit: their consumables (Net.ItemWire, count pairs), flashlight off; Item = the consumable they just used (0 = none)
            public byte[] Sheet;                                       // with Kit: who their character is (Net.SheetOf), sent when it changes
            public int Ack; public byte[] Cmds;                        // with Kit: the last gift taken, what they did with a body or the ground (NetLoot.cs)
        }
        /// <summary>Co-op: one carried weapon as a friend reports it (NetWorld.WeaponWire, ammo load, Optics.WireFit, rounds loaded and in reserve).</summary>
        public struct KitGun { public ushort Gun, Mag, Reserve; public byte Load, Fit, Cond, Ups; }   // Cond/Ups: wear and technician upgrades (Net.CondWire/UpsWire)
        public static Input Read(Keyboard k, Mouse m) => new Input
        {
            X = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0),
            Y = (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0) - (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0),
            Sneak = k.leftCtrlKey.isPressed, Sprint = k.leftShiftKey.isPressed, Jump = k.spaceKey.wasPressedThisFrame, Reload = k.rKey.wasPressedThisFrame, Use = k.eKey.isPressed,
            Aim = m != null && m.rightButton.isPressed, Fire = m != null && m.leftButton.isPressed, FireDown = m != null && m.leftButton.wasPressedThisFrame,
            Fire2Down = m != null && m.rightButton.wasPressedThisFrame,
            Parry = Keybinds.Pressed(k, Keybinds.Parry), Throw = Keybinds.Pressed(k, Keybinds.Throw),
            BulletTime = Keybinds.Pressed(k, Keybinds.Slow),
            Mode = k.xKey.wasPressedThisFrame,
            Quick = GameState.Current.ModalOpen ? 0 : k.digit1Key.wasPressedThisFrame ? 1 : k.digit2Key.wasPressedThisFrame ? 2 : k.digit3Key.wasPressedThisFrame ? 3 : k.digit4Key.wasPressedThisFrame ? 4 : k.digit5Key.wasPressedThisFrame ? 5 : k.digit6Key.wasPressedThisFrame ? 6 : 0,
            Mouse = MouseTile(m),
            Ping = m != null && m.middleButton.wasPressedThisFrame, Order = SquadWheel.TakeOrder(),
        };
        static float _round;

        /// <summary>The last Input each joined player sent (the network layer fills it; the harness too). Ticked with the local one.</summary>
        public static readonly Dictionary<Player, Input> Remote = new Dictionary<Player, Input>();

        /// <summary>Co-op: who an enemy fights - the nearest living player it has a line of sight to, else the nearest living one.
        /// `fallback` (the local player) when nobody else qualifies.</summary>
        public static Player TargetOf(Mutant e, Player fallback)
        {
            if (Gaunt.Marked(e) is Player marked) return marked;                  // a mutant the Gaunt drove at someone hunts that player
            if (BossTrickle.Aim(e) is Player keepBusy) return keepBusy;           // 2026-12-11: the boss's adds go for the players he is not hunting
            if (VisorFocus.Of(e) is Player focus) return focus;                    // 2026-12-11: the Visor hunts one chosen player at a time (co-op)
            Player best = null; int bd = int.MaxValue; bool bestSees = false;
            var grid = GameServices.Grid;
            foreach (var p in Player.All)
            {
                if (!p.IsAlive()) continue;
                int d = CombatantUtil.Distance(e, p);
                bool sees = grid != null && grid.CheckLineOfSight(e.X, e.Y, p.X, p.Y);
                if (best == null || sees && !bestSees || sees == bestSees && d < bd) { best = p; bd = d; bestSees = sees; }
            }
            return best ?? fallback;
        }
        /// <summary>Co-op (Yan, 2026-11-17: "enemy squads divide attention between coop players, 50% to the closest player and the rest divides between the rest of players"): who an enemy in a fight is on right now.
        /// Each enemy re-draws every 4-8 s (and when its target dies or is out of sight range): half the draws go to the player `TargetOf` names (the closest, one it can see first), the other half is shared evenly
        /// by the other living players within sight range of the map (Vision.MaxRadius); alone, or with nobody else near, it is always the closest. A mutant the Gaunt drove keeps its mark.</summary>
        public static Player AttentionOf(Mutant e, Player fallback)
        {
            var closest = TargetOf(e, fallback);
            if (Player.All.Count < 2 || Gaunt.Marked(e) != null) return closest;
            float now = Time.time;
            if (Attention.TryGetValue(e, out var a) && now < a.until && a.who != null && a.who.IsAlive() && CombatantUtil.Distance(e, a.who) <= Vision.MaxRadius + 10) return a.who;
            var others = new List<Player>();
            foreach (var p in Player.All) if (p != closest && p.IsAlive() && CombatantUtil.Distance(e, p) <= Vision.MaxRadius) others.Add(p);
            var pick = others.Count == 0 || Random.value < 0.5f ? closest : others[Random.Range(0, others.Count)];
            Attention[e] = (pick, now + Random.Range(4f, 8f));
            return pick;
        }
        static readonly Dictionary<Mutant, (Player who, float until)> Attention = new Dictionary<Mutant, (Player, float)>();

        static readonly Dictionary<ICombatant, float> NextTurn = new Dictionary<ICombatant, float>();

        /// <summary>2026-11-24 (static-state audit, STATICAUDIT=1): a New Game or a Load in the same session must start the real-time world from nothing - the minds of the old enemies, the round timer, the old players' states - but a joined friend's input stays (co-op joins before the world is built).</summary>
        public static void ResetWorld() { var keep = new List<KeyValuePair<Player, Input>>(Remote); Reset(); foreach (var kv in keep) Remote[kv.Key] = kv.Value; }
        public static void Reset() { Blood.Reset(); RtAi.Reset(); Execution.Reset(); Paused = false; Time.timeScale = 1f;   // (a restart from a screen that had stopped the clock, the perk pick over the death screen, must not leave it stopped)
             States.Clear(); Remote.Clear(); SlowMo = false; Body.Reset(); Off.Clear(); Feet.Clear(); Was.Clear(); Slide.Clear(); NextTurn.Clear(); Attention.Clear(); Explosions.Reset(); NpcFights.Reset(); Gunplay.Reset(); Melee.Reset(); Boss.Reset(); BrainBoss.Reset(); WeaverBoss.Reset(); ResetBossState(); _round = 0f; }
        /// <summary>A New Game / Load / harness reset must not keep what a creature boss remembers from the last fight (2026-12-07, boss audit: only Boss, Brain and Weaver were cleared; the rest relied on entering a zone).</summary>
        static void ResetBossState() { MotherHollow.OnEnterZone(null); SingerBoss.OnEnterZone(null); FerrymanBoss.OnEnterZone(null); ExcavatorBoss.OnEnterZone(null); OrderlyBoss.OnEnterZone(null); SpecimenGrown.OnEnterZone(null); ChoirBoss.Reset(); GauntBoss.Reset(); BossFrame.Reset(); BulletKit.Reset(); }

        /// <summary>Move a unit by (dx, dy) tiles, sliding along walls. Crossing into the next tile is a real step for the
        /// rules (Player.Move: doors, anomalies, exits), so the tile underneath always matches where the body is.</summary>
        public static void MoveBy(Player p, float dx, float dy, ICombatant through = null)   // through (an execution's dodge that goes THROUGH the victim): walls and every other body still stop him, that one does not
        {
            var (ox, oy) = Offset(p);
            float x = p.X + 0.5f + ox, y = p.Y + 0.5f + oy;
            if (dx != 0f && Clear(p, x + dx, y) && !Crowds(p, x, y, x + dx, y, through)) x += dx; else if (dx != 0f) LabLocks.Nag(Mathf.FloorToInt(x + dx + (dx > 0f ? Radius : -Radius)), Mathf.FloorToInt(y));   // Boss 2: bumping a locked door says why
            if (dy != 0f && Clear(p, x, y + dy) && !Crowds(p, x, y, x, y + dy, through)) y += dy; else if (dy != 0f) LabLocks.Nag(Mathf.FloorToInt(x), Mathf.FloorToInt(y + dy + (dy > 0f ? Radius : -Radius)));
            int tx = Mathf.FloorToInt(x), ty = Mathf.FloorToInt(y);
            if (tx != p.X || ty != p.Y)
            {
                int bx = p.X, by = p.Y;
                TerrainMap.Through = through; PlayerController.StepFree(p, tx - p.X, ty - p.Y); TerrainMap.Through = null;
                if (p.X == bx && p.Y == by) return;                       // refused: someone stands there
                if (p.X != tx || p.Y != ty) { SetOffset(p, 0f, 0f); return; }   // thrown elsewhere (an anomaly) or a new map (an exit)
            }
            SetOffset(p, x - (p.X + 0.5f), y - (p.Y + 0.5f));
        }

        // Yan (2026-10-29): "add the minimum distance between bodies so that they don't overlap, but dead bodies can be walked
        // over". The living (and not downed) keep BodyGap tiles between their middles: you can't walk closer, and one that steps in
        // on you (an NPC walks tile to tile) pushes you back out. ponytail: only players move to keep it - NPCs stand on tile middles,
        // one to a tile, so two of them never overlap.
        public const float BodyGap = 0.8f, PushSpeed = 4f;
        static IEnumerable<ICombatant> Bodies(Player p) =>
            EncounterState.Enemies.Cast<ICombatant>().Concat(Player.All).Where(u => u != p && u.IsAlive() && !Body.Down(u));
        /// <summary>Would moving from (x0, y0) to (x1, y1) take p closer to a body already inside the gap?</summary>
        static bool Crowds(Player p, float x0, float y0, float x1, float y1, ICombatant through = null)
        {
            foreach (var u in Bodies(p))
            {
                if (u == through) continue;
                var (ux, uy) = Ballistics.Pos(u);
                float d1 = (x1 - ux) * (x1 - ux) + (y1 - uy) * (y1 - uy);
                if (d1 < BodyGap * BodyGap && d1 < (x0 - ux) * (x0 - ux) + (y0 - uy) * (y0 - uy)) return true;
            }
            return false;
        }
        /// <summary>Pushed back out of anyone standing too close.</summary>
        static void Separate(Player p, float dt)
        {
            var (px, py) = Ballistics.Pos(p);
            foreach (var u in Bodies(p))
            {
                if (Execution.PassesThrough(p, u)) continue;                            // his dodge goes through the victim: do not push him back out
                var (ux, uy) = Ballistics.Pos(u);
                float dx = px - ux, dy = py - uy, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d >= BodyGap) continue;
                if (d < 0.01f) { dx = 1f; dy = 0f; d = 1f; }
                float push = Mathf.Min(BodyGap - d, PushSpeed * dt);
                MoveBy(p, dx / d * push, dy / d * push);
                return;
            }
        }

        /// <summary>The body's circle fits: every tile it overlaps is walkable - and, unless you're vaulting, not low cover
        /// (Yan: "i can walk right through cover like the sandbags"). The tile you're in never blocks (you can always step off).</summary>
        static bool Clear(Player p, float x, float y)
        {
            bool vaulting = Of(p).Vaulting;
            for (int i = 0; i < 4; i++)
            {
                int tx = Mathf.FloorToInt(x + (i % 2 == 0 ? -Radius : Radius)), ty = Mathf.FloorToInt(y + (i < 2 ? -Radius : Radius));
                if (!TerrainMap.CanEnterTile(tx, ty) && !WorldArt.CutAway(x + (i % 2 == 0 ? -Radius : Radius), y + (i < 2 ? -Radius : Radius))) return false;
                if (WorldArt.Curved && WorldArt.SolidAt(x + (i % 2 == 0 ? -Radius : Radius) * 0.6f, y + (i < 2 ? -Radius : Radius) * 0.6f)) { var (ox, oy) = Offset(p); if (!WorldArt.SolidAt(p.X + 0.5f + ox, p.Y + 0.5f + oy)) return false; }   // the curved rock and tank corners of the Blender version (and never trapped: one already inside may walk out)
                if (!vaulting && Ledge(tx, ty) && (tx != p.X || ty != p.Y) && !EasingOffLedge(p, x, y, tx, ty)) return false;
            }
            return true;
        }

        /// <summary>2026-11-26 (Yan: "when vaulting an obstacle the character gets stuck and can't move"): a hop can land with the body's edge still inside the cover tile's reach; then every small step, even straight away from it,
        /// still overlapped the ledge and was refused for good. A step that does not take the body closer to that ledge tile's middle is allowed.</summary>
        static bool EasingOffLedge(Player p, float x, float y, int tx, int ty)
        {
            var (ox, oy) = Offset(p); float cx = p.X + 0.5f + ox, cy = p.Y + 0.5f + oy, mx = tx + 0.5f, my = ty + 0.5f;
            return (x - mx) * (x - mx) + (y - my) * (y - my) >= (cx - mx) * (cx - mx) + (cy - my) * (cy - my) - 1e-5f;
        }

        // ---- vaulting: Space at low cover hops you over it (no Focus, no landing on your face like a dive) ----
        public const float VaultTime = 0.45f, VaultHeight = 0.35f;     // seconds; tiles the body rises at the top of the hop
        public static bool Ledge(int x, int y) { var t = TerrainMap.GetTile(x, y).Type; return t == TileType.HardCover || t == TileType.ScatterCover; }

        /// <summary>Low cover within reach the way you're going (the keys, else the mouse) with floor beyond it: hop over.</summary>
        internal static void TickVault(Player p, float dt)
        {
            var s = Of(p);
            MoveBy(p, s.VaultX * s.VaultDist / s.VaultLen * dt, s.VaultY * s.VaultDist / s.VaultLen * dt);
            if (Time.time - s.VaultFrom >= s.VaultLen) s.VaultFrom = -1f;
        }

        internal static bool TryVault(Player p, float ix, float iy, (float x, float y)? mouse)
        {
            var (px, py) = Ballistics.Pos(p);
            float dx = ix, dy = iy;
            if (dx == 0f && dy == 0f && mouse.HasValue) { dx = mouse.Value.x - px; dy = mouse.Value.y - py; }
            float l = Mathf.Sqrt(dx * dx + dy * dy);
            if (l < 0.01f) return false;
            dx /= l; dy /= l;
            for (float d = 0.5f; d <= 1.2f; d += 0.1f)                   // cover just ahead...
            {
                int cx = Mathf.FloorToInt(px + dx * d), cy = Mathf.FloorToInt(py + dy * d);
                if ((cx, cy) == (p.X, p.Y) || !Ledge(cx, cy) || Hive.Resin(TerrainMap.GetTile(cx, cy))) continue;
                for (float e = d + 0.6f; e <= d + 1.6f; e += 0.1f)       // ...and open floor past it
                {
                    float ex = px + dx * e, ey = py + dy * e;
                    int fx = Mathf.FloorToInt(ex), fy = Mathf.FloorToInt(ey);
                    if (!TerrainMap.CanEnterTile(fx, fy)) return false;
                    if (Ledge(fx, fy) || TerrainMap.UnitAt(fx, fy, p) != null) continue;
                    if (Ledge(Mathf.FloorToInt(ex - dx * Radius * 1.5f), Mathf.FloorToInt(ey - dy * Radius * 1.5f))) continue;   // land with the whole body clear of the cover
                    var s = Of(p);
                    s.VaultX = dx; s.VaultY = dy; s.VaultDist = e;
                    s.VaultLen = CombatantUtil.HasPerk(p, "Vault") ? VaultTime * 0.7f : VaultTime;
                    s.VaultFrom = Time.time;
                    Sfx.Play("swing", TacticalGridView.GridToWorld(p.X, p.Y), 0.6f, 0.05f, 0.8f);
                    return true;
                }
                return false;
            }
            return false;
        }

        public const float ReviveSeconds = 3f;

        /// <summary>A friend within arm's reach you can get up: downed, or (out of combat) dead. Null if none.</summary>
        public static Player DownedNear(Player p)
        {
            var (px, py) = Ballistics.Pos(p);
            foreach (var o in Player.All)
            {
                if (o == p || (o.IsAlive() ? !Body.Down(o) : EncounterState.InCombat || TurnLoop.AllDead)) continue;
                var (ox, oy) = Ballistics.Pos(o);
                if ((ox - px) * (ox - px) + (oy - py) * (oy - py) <= 1.5f * 1.5f) return o;
            }
            return null;
        }

        /// <summary>One player's controls, once a frame.</summary>
        public static void PlayerTick(Player p, Input i)
        {
            float dt = Time.deltaTime;
            var s = Of(p);
            if (i.Quick > 0 && p.QuickId(i.Quick - 1) is string qid) p.UseConsumable(qid);     // keys 1-6, per player (a joined player sends it in the packet)
            if (Net.ItemId(i.Item) is string used) p.UseConsumable(used);                      // a friend's key 1-6 or pack USE
            Execution.Tick(p);                                                                 // 2026-12-02: an execution runs (Execution.cs)
            if (Execution.Active(p)) { i.X = i.Y = 0f; i.Fire = i.FireDown = i.Fire2Down = i.Jump = i.Sprint = i.Aim = i.Use = i.Parry = i.BulletTime = i.Reload = i.Throw = false; }   // locked in it (and untouchable: Rt.Untouchable)
            if (GrinderGrind.HoldsNow(p, out _)) { i.X = i.Y = 0f; i.Fire = i.FireDown = i.Fire2Down = i.Jump = i.Sprint = i.Aim = i.Use = i.BulletTime = i.Reload = i.Throw = false; }   // 2027-01-01: both hands on the blade, the parry key is the mash
            if (s.Rolling) i.Fire = i.FireDown = i.Fire2Down = i.Aim = false;                  // 2026-12-16 (Yan: the floating hands): gun and hands are children of the body (HeldWeapon.cs Child) and spin with it, so the muzzle points off the aim: nothing fires for the roll's 0.3 s
            if (Swarm.PlayerTick(p, i, dt)) i.Fire = i.FireDown = i.Fire2Down = false;   // 2026-12-17: the flamethrower takes the trigger (Swarm.cs)
            ShoveTick(p, s); if (i.Fire || i.FireDown || i.Fire2Down) s.FiredAt = Time.time;
            if (i.Parry) Parry.Press(p);                                                       // Boss 1
            TickThrow(p, s, ref i);                                                            // grenades, flashbangs and smokes: T takes one out, left click throws it

            // ---- reviving: hold E over a downed friend (Yan: "downed players can be revived by holding E over them for a few seconds") ----
            bool down = Body.Down(p);
            var friend = down ? null : DownedNear(p);
            if (friend != null && i.Use)
            {
                if ((s.Reviving += dt) >= ReviveSeconds)
                {
                    s.Reviving = 0f;
                    if (friend.IsAlive()) { Body.GetUp(friend); GameLog.Write("You get your friend back on their feet."); }
                    else Death.Revive(friend);                        // dead, out of combat (Death)
                }
                i.X = i.Y = 0f;                                       // you kneel there while you do it
            }
            else s.Reviving = 0f;

            // ---- moving ----
            if (Emplacement.IsMounted(p)) { i.X = i.Y = 0f; i.Jump = false; i.Sprint = false; }   // on the Barrier's machine gun: you stay put
            float ix = i.X, iy = i.Y;
            if (i.Mouse.HasValue) s.AimAt = i.Mouse;
            p.Sneaking = down || i.Sneak;
            s.Aiming = !down && i.Aim && !p.Gunslinging;              // RT 7z-c: with two pistols the right button is the left gun
            Shield.Tick(p, s, down);
            bool wantSprint = i.Sprint && !p.Sneaking && !s.Aiming && !Body.LegHurt(p) && s.UsingId == null && (ix != 0 || iy != 0);
            bool sprint = wantSprint && s.Stamina > 1f;
            if (sprint) { s.Stamina = Mathf.Max(0f, s.Stamina - SprintDrain * dt); s.StaminaRest = 0.8f; }
            else if ((s.StaminaRest -= dt) <= 0f) s.Stamina = Mathf.Min(StaminaMax, s.Stamina + StaminaRegen * dt);
            float speed = sprint ? Sprint : p.Sneaking ? Crouch : Walk;
            if (s.Aiming) speed *= AimSlow;
            if (s.Shielded) speed *= Shield.Slow;
            if (Time.time < s.SlowUntil) speed *= 0.55f;               // sticky thread (WeaverBoss residue)
            speed *= p.MoveScale;                                       // heavy armor -10% (Yan); artifacts and armor mods nudge it
            if (Body.LegHurt(p)) speed *= 0.6f;                       // RT batch 2: a broken or fractured leg limps
            if (s.UsingId != null) speed *= 0.5f;                     // patching yourself up
            if (down) speed = Crawl;
            if (p.StatusEffects.Prone) speed = 0f;
            if (Time.time < s.ProneUntil) speed = 0f;                 // RT batch 3: sprawled after a dive
            float l = Mathf.Sqrt(ix * ix + iy * iy);
            s.Moving = l > 0f && speed > 0f ? (sprint ? 2 : 1) : 0;
            if (i.BulletTime && !down) ToggleSlow(p);
            if (s.Slow && (s.Focus -= SlowDrain * Time.unscaledDeltaTime) <= 0f) { s.Focus = 0f; s.Slow = false; UpdateSlow(); }
            if (!down && i.Jump && !s.Diving && !s.Vaulting && Time.time >= s.ProneUntil && s.UsingId == null && !TryVault(p, ix, iy, i.Mouse) && !Execution.TryDodgeKill(p, i.Mouse))
                TryDive(p, ix, iy, i.Mouse);                          // Space at low cover vaults it; anywhere else it dives
            if (!down && i.Jump && s.Diving && s.DiveUntil - Time.time <= RollWindow && s.Stamina >= RollStamina && CanRoll(p)) s.RollQueued = true;
            if (s.Vaulting) { s.Moving = 0; TickVault(p, dt); }
            else if (s.Rolling) { s.Moving = 0; MoveBy(p, s.DiveX * RollSpeed * dt, s.DiveY * RollSpeed * dt); }
            else if (s.Diving)
            {
                s.Moving = 0;
                var (bx, by) = Ballistics.Pos(p);
                float k = DiveSpeedAt(DiveTime - (s.DiveUntil - Time.time));   // RT 7z: slow in the crouch, fast in the air, a skid on landing
                MoveBy(p, s.DiveX * DiveSpeed * k * dt, s.DiveY * DiveSpeed * k * dt);
                var (ax, ay) = Ballistics.Pos(p);
                bool blocked = dt > 0f && Mathf.Abs(ax - bx) + Mathf.Abs(ay - by) < DiveSpeedFloor * dt;
                if (Time.time >= s.DiveUntil || blocked) Land(p);
            }
            else if (s.Moving > 0) MoveBy(p, ix / l * speed * dt, iy / l * speed * dt);
            if (!down) Separate(p, dt);

            // ---- down: bleeding out (faster while crawling); only a stim (belt keys) gets you up ----
            if (down)
            {
                if (s.Diving) Land(p);
                if (Body.TickDown(p, s.Moving > 0, dt)) { GameLog.Write("You bled out."); p.Hp = 0; TurnLoop.CheckCombatEnd(); return; }
                TickUse(p);
                return;
            }
            TickUse(p);

            // ---- aiming and firing ----
            var w = p.EquippedWeapon;
            var aim = Gunplay.AimOf(p);
            var hd = Gunplay.For(w);
            Gunplay.Tick(hd, aim, s.Aiming || s.Diving, s.Moving, (SlowMo ? Time.unscaledDeltaTime : dt) * Optics.SteadyMul(w));   // in bullet time your aim keeps real-time speed
            var mw = i.Mouse;
            TickReload(p, w, aim, Time.time);
            if (i.Reload && w != null && aim.ReloadUntil < 0f && s.UsingId == null && !CombatRules.IsMelee(w)
                && (w.IsJammed || w.CurrentMagazine < w.MagCapacity))
            {
                if (!w.IsJammed && w.RoundsAvailable() <= 0) { if (Time.time >= _noAmmoMsgAt) { _noAmmoMsgAt = Time.time + 1.5f; GameLog.Write($"No {Ammo.Label(Ammo.Key(w.Db, w.CurrentAmmoType))} left to reload."); } }   // no animation without rounds
                else StartReload(p, w, aim, Time.time);
            }
            if (w != null && CombatRules.IsMelee(w))                                         // RT 7e: hold to charge a swing; right mouse to throw
            {
                if (s.UsingId == null) Melee.PlayerInput(p, w, i.Fire, i.Aim, mw);
                goto camera;
            }
            if (i.Mode) CycleFireMode(p, w, s);
            int fmode = Gunplay.HasModes(w) ? s.FireMode : 0; bool trigger;
            if (fmode == 1) { if (w.CurrentMagazine <= 0 || aim.ReloadUntil >= 0f) s.BurstLeft = 0; else if (i.FireDown && s.BurstLeft <= 0) s.BurstLeft = Gunplay.BurstRounds; trigger = s.BurstLeft > 0; }   // a burst runs to its end once pulled
            else { s.BurstLeft = 0; trigger = fmode == 2 ? i.FireDown : hd.Auto || Gunplay.Fans(w, s.Aiming) ? i.Fire : i.FireDown; }
            if (trigger && aim.Loading > 0 && (i.FireDown || !Gunplay.Fans(w, s.Aiming))) StopLoading(p, w, aim);   // RT 6h: a tube or lever fires what's in; a revolver closes first
            if (trigger && s.UsingId != null) { s.UsingId = null; GameLog.Write("You stop to shoot."); }
            if (trigger && !s.Shielded && w != null && mw.HasValue && aim.ReloadUntil < 0f && Time.time >= aim.NextShot)
            {
                PlayerFire(p, w, hd, aim, mw.Value);
                if (fmode == 1 && s.BurstLeft > 0 && --s.BurstLeft == 0) aim.NextShot += Gunplay.BurstGap * (SlowMo ? SlowScale : 1f);   // the pause between bursts
            }
            if (p.Gunslinging) TickOffhand(p, i, s, mw, dt, aim);

            camera:
            Lean(p, s, mw);
        }

        /// <summary>The camera looks toward the mouse; further when aiming, further still with a long gun. A co-op client calls it for itself.</summary>
        public static void Lean(Player p, State s, (float x, float y)? mw)
        {
            if (!mw.HasValue) return;
            var w = p.EquippedWeapon; var (px, py) = Ballistics.Pos(p);
            float reach = s.Aiming ? Optics.Reach(w, CombatRules.Category(w?.Db) == "sniper" ? 0.75f : 0.5f) : 0.25f;   // a scope leans the camera further (Optics.cs)
            s.Look = new Vector3((mw.Value.x - px) * reach, -(mw.Value.y - py) * reach, 0f);
            s.PullEdge = PullEdgeOf(w);
        }

        // ---- thrown grenades (2026-11-18, Yan: "let the player throw grenades, flashbangs and smokes too") ----
        public const float ThrowRange = 14f, ThrowCooldown = 0.8f;
        static readonly string[] Throwables = { "fragGrenade", "flashbang", "smokeGrenade", "molotov" };
        static int Have(Player p, string id) => p.Inventory.Items.Where(it => it.Id == id && it.Type == "consumable").Sum(it => it.Qty);

        /// <summary>Where a grenade thrown at the cursor lands: along the line from the player, at most ThrowRange tiles, stopping short of a wall (the preview circle in TacticalGridView uses the same).</summary>
        public static (int x, int y) ThrowLanding(Player p, (float x, float y) mouse)
        {
            var (px, py) = Ballistics.Pos(p); float dx = mouse.x - px, dy = mouse.y - py, len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.5f) { dx = 1f; dy = 0f; len = 0.5f; }
            float reach = Mathf.Min(len, ThrowRange), ux = dx / len, uy = dy / len, at = 0f;
            for (float t = 0.25f; t <= reach; t += 0.25f)                                       // it stops short of a wall
            {
                int tx = Mathf.FloorToInt(px + ux * t), ty = Mathf.FloorToInt(py + uy * t);
                if (TerrainMap.BlocksSight(tx, ty)) break;
                at = t;
            }
            return (Mathf.Clamp(Mathf.FloorToInt(px + ux * at), 0, TerrainMap.Width - 1), Mathf.Clamp(Mathf.FloorToInt(py + uy * at), 0, TerrainMap.Height - 1));
        }

        /// <summary>T: take out the first grenade kind you carry (frag, flashbang, smoke), the next kind on a second press, nothing after the last. While one is out the left button throws it at the cursor (at most ThrowRange tiles,
        /// stopping short of a wall) instead of firing; the right button or a dive puts it away. The throw itself is Explosions.Throw: it flies, then the fuse. Co-op: per player, from the Input packet.</summary>
        static void TickThrow(Player p, State s, ref Input i)
        {
            if (i.Throw)
            {
                int at = p.ArmedThrowable == null ? -1 : System.Array.IndexOf(Throwables, p.ArmedThrowable), next = -1;
                for (int k = at + 1; k < Throwables.Length; k++) if (Have(p, Throwables[k]) > 0) { next = k; break; }
                if (next < 0) { if (p.ArmedThrowable != null) GameLog.Write("You put the grenade away."); else GameLog.Write("You have nothing to throw."); p.ArmedThrowable = null; }
                else { p.ArmedThrowable = Throwables[next]; GameLog.Write($"{GameData.ConsumableDatabase.All[p.ArmedThrowable].Name} ready - left click to throw, right click to put it away, T for the next kind."); }
            }
            if (p.ArmedThrowable == null) return;
            if (Body.Down(p) || s.Diving || Have(p, p.ArmedThrowable) <= 0) { p.ArmedThrowable = null; return; }
            if (i.Fire2Down) { p.ArmedThrowable = null; GameLog.Write("You put the grenade away."); i.Fire2Down = false; i.Aim = false; return; }
            bool go = i.FireDown && i.Mouse.HasValue && Time.time >= s.ThrowReadyAt && s.UsingId == null;
            i.FireDown = false; i.Fire = false;                                                // no shooting with a grenade in the hand
            if (!go) return;
            var def = GameData.ConsumableDatabase.All[p.ArmedThrowable];
            var (lx, ly) = ThrowLanding(p, i.Mouse.Value);
            if (!p.RemoveItem(def.Id, 1)) { p.ArmedThrowable = null; return; }
            s.ThrowReadyAt = Time.time + ThrowCooldown;
            Explosions.Throw(p, def, lx, ly); s.ThrewAt = Time.time;
            if (Have(p, def.Id) <= 0) p.ArmedThrowable = null;
        }

        /// <summary>2026-11-17 (Yan: pull the camera toward the cursor like Zero Sievert, the pull based on the gun's max range so nobody tries to shoot what is out of range): how far from the player the edge of the view may reach
        /// toward the cursor, in tiles = the gun's reach (a scope stretches it, Optics.PullMul), never past what the player can see (Vision.MaxRadius). Melee and fists: a short pull.</summary>
        public static float PullEdgeOf(Weapon w)
        {
            if (w?.Db == null || CombatRules.IsMelee(w)) return Vision.MaxRadius;   // 2026-11-18: was 12, which with a view 12 tiles wide to each side cancelled the pull sideways with a melee weapon (Yan: it snapped back to the centre); a blade has no range to limit the view by
            return System.Math.Min(Gunplay.For(w).Reach * Optics.PullMul(w), Vision.MaxRadius);
        }

        /// <summary>X: the next fire mode (auto, burst, semi) on a gun with a selector; the old designs say they only have the one.</summary>
        static void CycleFireMode(Player p, Weapon w, State s)
        {
            if (w == null || CombatRules.IsMelee(w)) return;
            if (!Gunplay.HasModes(w)) { GameLog.Write($"{w.Name} only fires {(Gunplay.For(w).Auto ? "full auto" : "single shots")}."); return; }
            s.FireMode = (s.FireMode + 1) % 3; s.BurstLeft = 0; Sfx.Play("ui_click");
            GameLog.Write($"{w.Name}: {(s.FireMode == 0 ? "full auto" : s.FireMode == 1 ? $"{Gunplay.BurstRounds}-round burst" : "single shots")}.");
        }

        // ---- RT 7z-c: Gunslinger (ACTION_DESIGN "Perks": "Dual pistols, one per mouse button"; Yan: "do 1, build gunslinger for real").
        //      With the perk and a pistol in each hand: left button = the right-hand gun, right button = the left-hand gun, each on
        //      its own rate of fire, kick, magazine and jams. No steadied aim (the right button is a trigger now), but a dive steadies
        //      both; each gun spreads a quarter wider than alone. R reloads the right-hand gun, then the left. ----
        public const float GunslingerSpread = 1.25f;

        static void TickOffhand(Player p, Input i, State s, (float x, float y)? mw, float dt, Gunplay.Aim mainAim)
        {
            var off = p.OffhandWeapon;
            var aim2 = Gunplay.OffAimOf(p);
            var hd2 = Gunplay.For(off);
            Gunplay.Tick(hd2, aim2, s.Diving, s.Moving, SlowMo ? Time.unscaledDeltaTime : dt);
            if (aim2.ReloadUntil >= 0f && Time.time >= aim2.ReloadUntil)
            {
                aim2.ReloadUntil = -1f;
                if (off.IsJammed) off.ClearJam(); else off.Reload();
                CombatFx.Reload(p, off, -1f);
            }
            bool wants = i.Reload || s.ReloadOffhand;
            if (wants && mainAim.ReloadUntil < 0f && aim2.ReloadUntil < 0f && (off.IsJammed || off.CurrentMagazine < off.MagCapacity))
            {
                float t = off.IsJammed ? 0.8f : Gunplay.ReloadSeconds(off) * (CombatantUtil.HasPerk(p, "QuickHands") ? 0.6f : 1f) * (Body.ArmsHurt(p) > 0 ? 1.5f : 1f);
                aim2.ReloadUntil = Time.time + t; s.ReloadOffhand = false;
                CombatFx.Reload(p, off, t, off.IsJammed, off.MagCapacity - off.CurrentMagazine);
                GameLog.Write(off.IsJammed ? "Clearing the left gun..." : "Reloading the left gun...");
            }
            else if (i.Reload && mainAim.ReloadUntil >= 0f) s.ReloadOffhand = true;   // after the right-hand gun
            if (i.Fire2Down && mw.HasValue && aim2.ReloadUntil < 0f && Time.time >= aim2.NextShot) PlayerFire(p, off, hd2, aim2, mw.Value);
        }

        /// <summary>R: clear the jam, swap the magazine, or (RT 6h) start loading round by round.</summary>
        static float _noAmmoMsgAt;
        public static void StartReload(Player p, Weapon w, Gunplay.Aim aim, float now)
        {
            float speed = (CombatantUtil.HasPerk(p, "QuickHands") ? 0.6f : 1f) * (Body.ArmsHurt(p) > 0 ? 1.5f : 1f);
            if (!w.IsJammed && Gunplay.ByRound(w))
            {
                int n = w.MagCapacity - w.CurrentMagazine;
                float open = Gunplay.Revolver(w) ? Gunplay.CylinderOpen * speed : 0f, per = Gunplay.PerRound(w) * speed;
                aim.Loading = n; aim.ReloadUntil = now + open + per;
                CombatFx.Reload(p, w, open + n * per, false, n);
                GameLog.Write("Loading...");
                return;
            }
            float t = w.IsJammed ? 0.8f : Gunplay.ReloadSeconds(w) * speed;
            aim.ReloadUntil = now + t;
            CombatFx.Reload(p, w, t, w.IsJammed, w.MagCapacity - w.CurrentMagazine);   // rounds: the spent shells a break-action dumps
            GameLog.Write(w.IsJammed ? "Clearing the jam..." : "Reloading...");
        }

        /// <summary>Per frame: a reload's timer ran out - the jam clears, the magazine is in, or one more round goes in.</summary>
        public static void TickReload(Player p, Weapon w, Gunplay.Aim aim, float now)
        {
            if (aim.ReloadUntil < 0f || now < aim.ReloadUntil) return;
            aim.ReloadUntil = -1f;
            if (w == null) { aim.Loading = 0; return; }
            if (aim.Loading <= 0) { if (w.IsJammed) w.ClearJam(); else p.ReloadWeapon(); return; }
            bool more = w.Reload(1) && --aim.Loading > 0 && w.CurrentMagazine < w.MagCapacity;
            Sfx.Play("reload_shell", TacticalGridView.GridToWorld(p.X, p.Y), 0.6f);
            if (more) aim.ReloadUntil = now + Gunplay.PerRound(w) * (CombatantUtil.HasPerk(p, "QuickHands") ? 0.6f : 1f) * (Body.ArmsHurt(p) > 0 ? 1.5f : 1f);
            else { aim.Loading = 0; CombatFx.Reload(p, w, -1f); }
        }

        /// <summary>The trigger during a round-by-round reload: a tube, lever or bolt stops and fires what's in; a revolver
        /// finishes the round in hand and snaps shut (no firing until then).</summary>
        public static void StopLoading(Player p, Weapon w, Gunplay.Aim aim)
        {
            if (Gunplay.Revolver(w)) { aim.Loading = 1; return; }
            aim.Loading = 0; aim.ReloadUntil = -1f;
            CombatFx.Reload(p, w, -1f);
        }

        static void PlayerFire(Player p, Weapon w, Handling hd, Gunplay.Aim aim, (float x, float y) at)
        {
            aim.NextShot = Gunplay.Next(aim.NextShot, 60f / (hd.Rpm * Gunplay.HipRate(w, Of(p).Aiming)) * (SlowMo ? SlowScale : 1f));   // RT 7z-g: bullet time never slows a player's trigger (enemies stay slowed)
            if (CombatRules.IsMelee(w)) { Melee.PlayerAttack(p, w, at, Of(p).Aiming); return; }   // RT 7a: swing, or aim and throw
            if (w.CurrentMagazine <= 0) { Sfx.Play("dryfire", TacticalGridView.GridToWorld(p.X, p.Y)); return; }
            w.CurrentMagazine--;
            var (px, py) = Ballistics.Pos(p);
            float dx = at.x - px, dy = at.y - py, len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.05f) return;
            var over = UnitUnder(at.x, at.y); bool assisted = false;
            if (over == null) { over = UnitUnder(at.x, at.y, AssistFor(w)); assisted = over != null; }   // not on a sprite, but in his direction: that is him
            float h = assisted ? System.Math.Max(0.55f, 0.4f * Ballistics.BodyTop(over)) : Ballistics.AimHeight(over, at.y);   // (an assisted aim takes the chest)
            int mx = Mathf.FloorToInt(at.x), my = Mathf.FloorToInt(at.y);
            if (over == null && TerrainMap.CoverAcAt(mx, my) > 0 && !TerrainMap.BlocksSight(mx, my)) h = 0.3f;   // a barrel, sandbags, a desk: shoot the thing itself
            // the crosshair is over a body: aim at that body's footprint, at the height of the pixel under it
            if (over != null) { var (ux, uy) = Ballistics.Pos(over); dx = at.x - px; dy = uy - py; len = Mathf.Sqrt(dx * dx + dy * dy); }   // 2026-11-23 (Yan: "did you fix the aim assist changing the player's aim by itself?"): the round keeps the crosshair's own side-to-side position (it used to be pulled to the middle of the body's footprint, which moved a shot at an arm or a head toward the centre); only the depth (the footprint's row) comes from the body
            if (len < 0.05f) return;
            // Yan, 2026-11-13 (eel fight): "the aim keeps snapping toward its base in the water". The round is aimed at the part's footing on the ground (that is what the hit test reads), but the part is drawn Z tiles
            // up, so the gun and the round went to the water. The round now RISES to the part's height over that distance (Up), and the gun stays on the crosshair (FxEvent.AtEel).
            Gunplay.AimUp = 0f;
            bool eel = LiveHits.Of(over) && LiveHits.Aimed(over, at.x, at.y, out float efx, out float efy, out float ehigh); if (eel) { LiveHits.Aimed(over, at.x, at.y, out efx, out efy, out ehigh); dx = at.x - px; dy = efy - py; len = Mathf.Max(0.3f, Mathf.Sqrt(dx * dx + dy * dy)); h = Mathf.Min(0.45f, ehigh); Gunplay.AimUp = (ehigh - h) * Ballistics.BodyTiles / len; }
            bool ambush = over is Mutant u && !u.IsAggroed;
            if (!EncounterState.InCombat) Contact.ShotFrom(p);
            float spread = Gunplay.Spread(hd, aim, Of(p).Moving, p.Sneaking);
            spread *= Optics.SpreadMul(w, aim.Steady);                                       // 2026-11-16: a sight or a laser on this gun (Optics.cs), per player
            // RT batch 2: broken arms sway, a concussion blurs; RT batch 4: their near misses pin you. RT 7z-d: halved like the rest of
            // your spread (Gunplay.PlayerSpread) - left whole in RT 7z, a pin alone tripled a steady pistol's spread
            spread += (2.5f * Body.ArmsHurt(p) + (Body.Concussed(p) ? 2f : 0f)) * Gunplay.PlayerSpread;
            if (!Of(p).Diving && (p.StatusEffects.Suppressed || Time.time < Of(p).PinnedUntil)) spread += 2f * Gunplay.PlayerSpread;   // RT 8 (Yan): no pinning mid-dive
            if (p.Gunslinging) spread *= GunslingerSpread;                                  // RT 7z-c: a gun in each hand
            bool tower = Emplacement.IsMounted(p); if (tower) spread *= Emplacement.SteadyMul;   // 2026-11-19 (Yan: "the height system makes the shots miss too much"): a gun on a tower's mount does not sway like one in your hands
            Gunplay.AimAtEel = eel; Gunplay.AimOnBody = over != null; Gunplay.AimDist = over != null ? len : 0f; Gunplay.AimUnit = over; Gunplay.AimFeetAdj = over != null ? Ballistics.Feet(over) - Ballistics.FeetBelow : 0f; try { Gunplay.Shoot(p, w, dx / len, dy / len, h, spread, ambush); } finally { Gunplay.AimAtEel = false; Gunplay.AimUp = 0f; Gunplay.AimOnBody = true; Gunplay.AimDist = 0f; Gunplay.AimUnit = null; Gunplay.AimFeetAdj = 0f; }
            if (!tower) aim.Bloom = System.Math.Min(Gunplay.PlayerMaxBloom, aim.Bloom + hd.Kick);   // (a mounted gun does not bloom)   // RT 6d: kick tops out (task #36: lower for the player)
            if (EncounterState.Enemies.Any(e => e.IsAlive() && e.IsAggroed)) EncounterState.InCombat = true;
            TurnLoop.CheckCombatEnd();
        }

        // ---- RT batch 3: the dive and bullet time (Yan: "you jump and get the slowmo but when it ends you're prone for a tiny
        //      moment, immobilizing you and making it risky"). Space dives the way you're moving (or toward the mouse): airborne
        //      ~0.55 s of game time, time runs at 30% meanwhile, you can aim and fire (the aim steadies at real-time speed).
        //      Landing: prone 0.6 s (Tumbler: 0.35) - no moving, but you can still shoot. Costs 40 Focus, so no chaining.
        //      Focus fills from kills (+25), hits (+4) and enemy rounds that just miss you (+6, Cold Blood x2). ----
        //      RT 9 (Yan, 2026-11-03: "unbinding bullet time from the dodge, having it be a separate key ... and use the dodge for
        //      mechanics like those, having it be invulnerable"): the dive costs stamina (DiveStamina) and nothing hits you while
        //      it lasts (Untouchable: rounds pass, blades miss, blasts skip you); the landing is still prone and open. Bullet time is
        //      its own key (V, Keybinds.Slow): on/off, drains Focus (SlowDrain a real second), stops when it runs dry.
        public const int SlowReach = 40;
        public const float DiveStamina = 30f, SlowDrain = 25f, SlowMin = 10f;
        public const float DiveSpeed = 4.5f, DiveTime = 0.55f, ProneTime = 0.6f, SlowScale = 0.3f, FocusMax = 100f;
        // 2026-12-15 (Yan: more room for creative boss attacks without being unfair): Roll Out, unlocked at Professional. Space in the
        // last RollWindow of the dive turns the landing into a RollTime roll along the dive: no prone, you can fire, the first RollIFrames are untouchable (Yan, 2026-12-16: "it should give invulnerability otherwise it's useless"; short, and RollStamina keeps it from chaining). Too early or without the stamina it does nothing; boss knockdowns still floor you.
        public const float RollWindow = 0.3f, RollTime = 0.3f, RollStamina = 15f, RollSpeed = 3.5f, RollIFrames = 0.15f;
        public static bool CanRoll(Player p) => CombatRules.RankIndex(p.Rank) >= 2;   // Yan: unlocks by itself at the third rank tier (Professional)
        const float DiveSpeedFloor = 1f;                              // moved slower than this (tiles/s): hit a wall, land now
        public static bool SlowMo;                                    // ponytail: one time scale for everyone - step 4 makes it per fight

        // ---- RT 7z, the dive's look (Yan: "maybe the character lowers himself to build momentum before jumping, today he kinda just
        //      turns sideways and there's no sense of momentum or height"). The same 0.55 s, in four beats: a crouch that loads the
        //      legs (squashed, leaning in, barely moving), the launch and the arc (stretched, rising to 0.45 tiles and down, turning
        //      flat; the shadow stays on the ground and shrinks), the belly landing (squashed flat, skidding), then the get-up at the
        //      end of the prone time. The distance covered is unchanged (DiveSpeedAt averages to 1). ----
        public const float DiveCrouch = 0.1f, DiveLanding = 0.08f, DiveHeight = 0.45f, GetUpTime = 0.2f;
        const float CrouchPace = 0.3f, SkidPace = 0.6f;
        static float AirPace => (DiveTime - CrouchPace * DiveCrouch - SkidPace * DiveLanding) / (DiveTime - DiveCrouch - DiveLanding);

        /// <summary>The dive's speed (x DiveSpeed) `t` seconds into it.</summary>
        public static float DiveSpeedAt(float t) => t < DiveCrouch ? CrouchPace : t < DiveTime - DiveLanding ? AirPace : SkidPace;

        public struct Pose { public bool Active; public float Lift, Tilt, SquashX, SquashY, Shadow; }

        /// <summary>How a player's body is drawn right now: height off the ground (tiles), turn (degrees; + = to the left), squash
        /// along and across the body, and the ground shadow's size. RT 7z-d (Yan: "we need an animation for diving upward and
        /// downward as well, right now the character dives and always turns right or left"): the body leans into the dive's own
        /// direction - its sideways share turns it (head first), its up/down share lays it out along the screen, foreshortened
        /// (a body flat on its belly, seen from above and head-on, is short); diagonals mix the two.</summary>
        public static Pose PoseOf(Player p)
        {
            var s = Of(p); float now = Time.time;
            var o = new Pose { SquashX = 1f, SquashY = 1f, Shadow = 1f };
            float lean = 0f;                                                 // 0 upright .. 90 flat out
            if (s.Rolling)                                                   // the roll: low, squashed, one full turn along the dive
            {
                float u = 1f - (s.RollUntil - now) / RollTime, sgn = s.DiveX >= 0f ? -1f : 1f;
                return new Pose { Active = true, Tilt = sgn * (90f + 270f * Mathf.Clamp01(u)), SquashX = 1.1f, SquashY = 0.8f, Shadow = 0.9f };
            }
            if (s.Diving)
            {
                o.Active = true;
                float t = Mathf.Clamp(DiveTime - (s.DiveUntil - now), 0f, DiveTime), air = DiveTime - DiveCrouch - DiveLanding;
                if (t < DiveCrouch)                                          // loading the legs
                {
                    float k = t / DiveCrouch;
                    lean = 20f * k; o.SquashY = 1f - 0.28f * k; o.SquashX = 1f + 0.14f * k;
                }
                else if (t < DiveTime - DiveLanding)                         // launch and arc
                {
                    float u = (t - DiveCrouch) / air, pop = Mathf.Max(0f, 1f - u / 0.35f);
                    o.Lift = DiveHeight * Mathf.Sin(Mathf.PI * u);
                    lean = 20f + 70f * Mathf.Min(1f, u * 1.8f);
                    o.SquashY = 1f + 0.14f * pop; o.SquashX = 1f - 0.1f * pop;
                }
                else                                                         // belly landing
                {
                    float k = (t - (DiveTime - DiveLanding)) / DiveLanding;
                    lean = 90f; o.SquashY = 0.8f + 0.2f * k; o.SquashX = 1.12f - 0.12f * k;
                }
                o.Shadow = 1f - 0.45f * o.Lift / DiveHeight;
            }
            else if (now < s.ProneUntil)                                     // sprawled, then pushing back up
            {
                o.Active = true;
                lean = 90f * Mathf.Clamp01((s.ProneUntil - now) / GetUpTime);
            }
            float l = Mathf.Sqrt(s.DiveX * s.DiveX + s.DiveY * s.DiveY), v = l > 0.01f ? Mathf.Abs(s.DiveY) / l : 0f;
            // lying flat, the head points where the dive goes: right -90, up 0, down 180 (degrees, + = counter-clockwise)
            float full = l > 0.01f ? -Mathf.Atan2(s.DiveX, -s.DiveY) * Mathf.Rad2Deg : (s.DiveRight ? -90f : 90f);
            float ramp = Mathf.Abs(full) <= 90f ? lean / 90f : Mathf.Clamp01((lean - 20f) / 70f);   // a dive toward you turns in the air, not in the crouch
            o.Tilt = full * ramp;
            // up or down the screen (Yan, RT 7z-e: "dodging up doesn't [look great] ... the character squishes himself and un-squishes
            // after, what if you try playing a trick on the camera by making the character a little bigger during the dodge so it
            // seems he's closer to the camera"): no foreshortening - he grows with his height instead; side dives are unchanged
            float grow = 1f + DiveGrow * (o.Lift / DiveHeight) * v;
            o.SquashX *= grow; o.SquashY *= grow;
            return o;
        }
        public const float DiveGrow = 0.3f;
        public static bool Low(ICombatant u) => On && u is Player p && (Of(p).Diving || Of(p).Rolling || Time.time < Of(p).ProneUntil);   // airborne or sprawled: a low target

        public static void AddFocus(Player p, float f)
        {
            if (!On || p == null) return;
            var s = Of(p); s.Focus = Mathf.Min(FocusMax, s.Focus + f);
        }

        static bool TryDive(Player p, float ix, float iy, (float x, float y)? mouse)
        {
            var s = Of(p);
            if (s.Stamina < DiveStamina) { GameLog.Write("Too winded to dive."); return false; }
            float dx = ix, dy = iy;
            if (dx == 0f && dy == 0f && mouse.HasValue) { var (px, py) = Ballistics.Pos(p); dx = mouse.Value.x - px; dy = mouse.Value.y - py; }
            float l = Mathf.Sqrt(dx * dx + dy * dy);
            if (l < 0.01f) return false;
            s.DiveX = dx / l; s.DiveY = dy / l;
            s.Stamina -= DiveStamina; s.StaminaRest = 0.8f;
            s.DiveUntil = Time.time + DiveTime; s.RollQueued = false; s.RollUntil = -1f;
            Sfx.Play("swing", TacticalGridView.GridToWorld(p.X, p.Y), 1f, 0.05f, 0.6f);
            return true;
        }

        static void Land(Player p)
        {
            var s = Of(p);
            s.DiveUntil = -1f;
            Sfx.Play("hit_dirt", TacticalGridView.GridToWorld(p.X, p.Y), 0.8f, 0.1f, 0.7f);   // RT 7z: the body hits the ground
            if (s.RollQueued && s.Stamina >= RollStamina) { s.RollQueued = false; s.Stamina -= RollStamina; s.StaminaRest = 0.8f; s.RollUntil = Time.time + RollTime; return; }
            s.RollQueued = false;
            s.ProneUntil = Time.time + (CombatantUtil.HasPerk(p, "Tumbler") ? 0.35f : ProneTime);
            Sfx.Play("hit_dirt", TacticalGridView.GridToWorld(p.X, p.Y), 0.8f);
        }

        /// <summary>RT 9: nothing touches a diving player (rounds, blades, blasts); the prone landing is fair game.</summary>
        public static bool Untouchable(ICombatant u) => On && u is Player p && (Of(p).LoadingUntil > Time.time || Of(p).Diving || Of(p).Rolling && Of(p).RollUntil - Time.time > RollTime - RollIFrames || Execution.Active(p));   // 2026-12-02: nothing touches you while you execute either (Execution.cs)

        static void ToggleSlow(Player p)
        {
            var s = Of(p);
            if (!s.Slow && s.Focus < SlowMin) { GameLog.Write($"Not enough Focus for bullet time ({Mathf.FloorToInt(s.Focus)}/{SlowMin:0})."); return; }
            s.Slow = !s.Slow;
            if (s.Slow) Sfx.Play("swing", TacticalGridView.GridToWorld(p.X, p.Y), 0.8f, 0.05f, 0.5f);
            UpdateSlow();
        }

        // co-op step 4 (ACTION_DESIGN: "bullet time slows everyone within ~40 tiles / in the same fight"): Unity has one clock, so a
        // player's bullet time counts only when every living player is within 40 tiles of them; a friend far off keeps full speed
        static void UpdateSlow() =>
            SetSlow(Player.All.Any(p => p.IsAlive() && Of(p).Slow && Player.All.All(o => o == p || !o.IsAlive() || CombatantUtil.Distance(o, p) <= SlowReach)));

        public static void SetSlow(bool on) { SlowMo = on; if (!Paused) Time.timeScale = on ? SlowScale : 1f; }

        // ---- using an item takes time (RT batch 2): you move at half pace, firing cancels it ----
        public const float Crawl = 0.6f;
        public static bool Applying;                                  // true while the finished use runs Player.UseConsumable for real

        public static float UseSeconds(GameData.ConsumableDef d) =>
            d.CureFracture ? 4f : d.CureBleeding ? 3f : d.HealingPermanent > 0 && d.HungerRestore == null ? 4f : d.HealingTemp > 0 ? 1.5f : 2.5f;

        public static void BeginUse(Player p, GameData.ConsumableDef d)
        {
            var s = Of(p);
            if (s.UsingId != null) { GameLog.Write("Already busy."); return; }
            if (Body.Down(p) && !(d.HealingTemp > 0)) { GameLog.Write("You're down - only a stim gets you up."); return; }
            if (d.Throwable != null || d.RepairKit) { Applying = true; try { p.UseConsumable(d.Id); } finally { Applying = false; } return; }
            s.UsingId = d.Id; s.UseFrom = Time.time; s.UseDone = Time.time + UseSeconds(d);
            GameLog.Write($"Using {d.Name}...");
        }

        static void TickUse(Player p)
        {
            var s = Of(p);
            if (s.UsingId == null || Time.time < s.UseDone) return;
            string id = s.UsingId; s.UsingId = null;
            Applying = true;
            try { p.UseConsumable(id); } finally { Applying = false; }
        }

        /// <summary>The living unit whose sprite the point (tile space) is over, if any - the nearest one.</summary>
        /// <summary>2026-11-19 (Yan: "the crosshair needs to be in the general direction of the enemy for it to count as aiming at him, putting the mouse directly over the enemy sprite is very hard, should matter when aiming through scopes"):
        /// how far (tiles) from a body's middle the crosshair still counts as aiming at it when it is not over the sprite itself: wider through a scope, where the picture is magnified and the cursor travels far.</summary>
        public const float AssistRadius = 0f, ScopeAssistRadius = 0f;   // 2026-11-22 (Yan: "the aim assist thing is messing up the actual aiming, I aim for the head and the aim snaps to the hitbox"): off. The round goes where the crosshair is; a body is hit only under its own sprite.
        public static float AssistFor(Weapon w) => Optics.Scoped(w) ? ScopeAssistRadius : AssistRadius;

        /// <summary>The body the crosshair is on - or, with `assist` > 0 and nothing under it, the nearest living, visible body whose middle is within `assist` tiles (a big body: that much plus a third of its height).</summary>
        public static ICombatant UnitUnder(float x, float y, float assist)
        {
            var hit = UnitUnder(x, y); if (hit != null || assist <= 0f) return hit;
            ICombatant best = null; float bd = float.MaxValue;
            foreach (var u in Gunplay.Bodies())
            {
                if (u is Player || !u.IsAlive() || !Vision.Shows(u)) continue;
                var (ux, uy) = Ballistics.Pos(u);
                float tall = u is Mutant mm && !(u is HumanEnemy) ? Ballistics.MutantHeight(mm) : Ballistics.BodyTiles;
                float cy = uy + Ballistics.Feet(u) - 0.5f * tall;                                   // the middle of the body, not its feet
                float d = Mathf.Sqrt((x - ux) * (x - ux) + (y - cy) * (y - cy));
                if (d <= assist + 0.33f * (tall - 1f) && d < bd) { bd = d; best = u; }
            }
            return best;
        }

        public static ICombatant UnitUnder(float x, float y)
        {
            ICombatant best = null; float bd = float.MaxValue;   // (was 9: a point on the far upper corner of a 5-tile boss is more than 9 |dx|+|dy| from its feet and read as no body)
            foreach (var u in Gunplay.Bodies())
            {
                if (u is Player || !u.IsAlive() || !Vision.Shows(u) && !LiveEel.Hits(u) || OrderlyRoach.Hides(u)) continue;     // (the eel: by its whole body)
                if (LiveHits.Of(u)) { if (LiveHits.Aimed(u, x, y, out float efx, out _, out _) && System.Math.Abs(x - efx) < bd) { bd = System.Math.Abs(x - efx); best = u; } continue; }
                var (ux, uy) = Ballistics.Pos(u);
                bool mut = u is Mutant mm && !(u is HumanEnemy);
                // the crosshair is over the SPRITE's own pixels' reach (HitProfiles: the width of the row of the sprite at that height); a body without a silhouette (the bosses) keeps the old box
                if (Ballistics.OutlineKey(u) is string okey)                                  // 2026-11-22: a mutant or creature boss is under the crosshair where its drawn OUTLINE is
                {
                    float oh = uy + Ballistics.Feet(u) - y; var oruns = Ballistics.BodyRunsAt(u, okey, oh); var oatk = Ballistics.AttackRunsNow(u, okey, oh); if (oruns == null && oatk == null) continue;
                    bool ofl = Ballistics.OutlineFlipped(u), onit = false;
                    for (int op = 0; op < 2 && !onit; op++) { var orr = op == 0 ? oruns : oatk; for (int oi = 0; orr != null && oi + 1 < orr.Length && !onit; oi += 2) { float ra = ofl ? -orr[oi + 1] : orr[oi], rb = ofl ? -orr[oi] : orr[oi + 1]; onit = x - ux >= ra && x - ux <= rb; } }
                    if (!onit) continue;
                    float od = System.Math.Abs(x - ux) + System.Math.Abs(y - uy); if (od < bd) { bd = od; best = u; }
                    continue;
                }
                if (Ballistics.HumanSuit(u) is string hsu)                                    // 2026-11-23: a human is under the crosshair where his suit's outline is (his pose's, plus the swing's while he strikes)
                {
                    float hh = uy + Ballistics.FeetBelow - y; var hr = Ballistics.HumanRuns(u, hsu, hh, false); var hsw = Melee.Swinging(u) ? Ballistics.HumanRuns(u, hsu, hh, true) : null; if (hr == null && hsw == null) continue;
                    bool hon = false; for (int hp2 = 0; hp2 < 2 && !hon; hp2++) { var hrr = hp2 == 0 ? hr : hsw; for (int hi2 = 0; hrr != null && hi2 + 1 < hrr.Length && !hon; hi2 += 2) hon = x - ux >= hrr[hi2] && x - ux <= hrr[hi2 + 1]; }
                    if (!hon) continue; float hd2 = System.Math.Abs(x - ux) + System.Math.Abs(y - uy); if (hd2 < bd) { bd = hd2; best = u; }
                    continue;
                }
                string pkey = u is HumanEnemy hbu && BossArt.HitKey(hbu) is string bku ? bku : mut ? ((Mutant)u).Db?.Name : "human";   // 2026-11-22 (Yan: the Ferryman's and the worm's hitbox was only the middle of the sprite): a creature boss is under the crosshair on ITS silhouette, not a man's
                float a = GameData.HitProfiles.Half(pkey, uy + Ballistics.Feet(u) - y);
                float ccx = mut ? GameData.HitProfiles.CentreOf(pkey, uy + Ballistics.Feet(u) - y) * (UnitSprites.Flipped((Mutant)u) ? -1f : 1f) : 0f;
                if (a < 0f)
                {
                    if (!mut || GameData.HitProfiles.All.ContainsKey(((Mutant)u).Db?.Name ?? "")) continue;
                    float tall = Ballistics.MutantSize((Mutant)u);
                    if (System.Math.Abs(x - ux) > 0.45f * tall || y > uy + Ballistics.FeetBelow || y < uy + Ballistics.FeetBelow - tall) continue;
                }
                else if (System.Math.Abs(x - (ux + ccx)) > a) continue;
                float d = System.Math.Abs(x - ux) + System.Math.Abs(y - uy);
                if (d < bd) { bd = d; best = u; }
            }
            return best;
        }

        public static (float x, float y)? MouseTile(Mouse m)
        {
            if (PlayerController.TestAt is Vector3 ta) return (ta.x, -ta.y); if (m == null || Camera.main == null || GameState.Current.ModalOpen) return null;
            var w = Camera.main.ScreenToWorldPoint(m.position.ReadValue());
            return (w.x, -w.y);
        }

        /// <summary>The world, once a frame: enemies in a fight act on their own timers, rounds tick over.</summary>
        public static void WorldTick(Player local)
        {
            var p = local;
            float now = Time.time;
            var grid = GameServices.Grid;
            if (grid == null) return;
            Death.Tick();                                                          // co-op: the dead penalty, once
            Swarm.RunTick(Time.deltaTime); Hive.Tick(Time.time); FirePools.Tick(Time.time); Swarm.Tick(Time.deltaTime);                                           // 2026-12-17: the swarm prototype (a client runs the same sim for the look)
            if (TestingGround.Here) TestingGround.Tick();                         // dummies and damage numbers
            Survival.Tick(local);                                                  // Survival: the waves
            Melee.Tick(Time.deltaTime);                                            // RT 7a: thrown weapons fly, stuck blades come out
            Boss.TickAll();                                                        // Boss 1: the hit-stop, a looted boss's smoke
            LiveSpecimen.Solid(); BrainBoss.Tick(Time.deltaTime); Growths.Tick(Time.deltaTime);                                        // Boss 2: the vat's orbs, props and pull
            WeaverBoss.Tick(Time.deltaTime);                                       // Tier 5: the Mind Weaver's threads
            Hazards.Tick(Time.deltaTime);                                          // 2026-12-07: the hazard kit (the Pallid Elder's lines, rings and lanes)
            BossFrame.Tick(Time.deltaTime); BulletKit.Tick(Time.deltaTime);       // 2026-12-15: the boss remake's director and bullets (host and client)
            EelArena.Tick(Time.deltaTime);                                         // the redone eel (2026-11-30)
            Tier2Story.Tick(Time.deltaTime);                                       // Tier 2 beat 1 "Taken"
            CathedralJob.Tick(Time.deltaTime);                                     // the cathedral job: the bell, the waves, the Verger at the end
            MarshalBoss.Tick(Time.deltaTime); ArrayCommander.Tick(Time.deltaTime);                                   // Tier 5: the Array Commander in the Control Bunker
            SpoolBoss.Tick(Time.deltaTime);                                        // Boss 4: Spool in the Dog Kennels
            MotherHollow.Tick(Time.deltaTime);                                     // 2026-11-21: the den mother in the Secret Cave
            SingerBoss.Tick(Time.deltaTime);                                       // 2026-11-21: the Gallery Choir in the Valley Mine
            FerrymanBoss.Tick(Time.deltaTime);                                     // 2026-11-21: the lantern-head on the Stranded Ferry
            SpecimenGrown.Tick(Time.deltaTime);                                    // 2026-11-21: the escaped brain on the Crystal Pool
            ExcavatorBoss.Tick(Time.deltaTime);                                    // 2026-11-21: the husk-driven rig in the Quarry Basin
            OrderlyFrame.Tick(Time.deltaTime); OrderlyBoss.Tick(Time.deltaTime);                                      // 2026-11-21: the giant in the Hospital Morgue
            // (ChoirBoss.Tick retired 2026-11-20: the Choir is the cathedral job now, MISSION_CHOIR.md)
            Tier2Poi.Tick();                                                      // Tier 2 points of interest: papers + crews
            CrownJob.Tick(Time.deltaTime);                                         // Tier 2 "The Crown": the waves at the Nest, then the King
            Tier3Annex.TickRt(Time.deltaTime);                                     // Tier 3 beat 4 "The Door Under the Dock"
            Emplacement.Tick(Time.deltaTime); CalmArena.Tick(Time.deltaTime);                                      // Tier 4: the Barrier's machine guns
            Tier5Story.TickRt(Time.deltaTime); Tier6Story.TickRt(Time.deltaTime); Tier7Story.TickRt(Time.deltaTime);
            Tier4Story.TickRt(Time.deltaTime);                                     // Tier 4: the siege of the Barrier
            Preacher.Tick(Time.deltaTime);                                         // Tier 4: the Preacher's pulse
            StoryBarks.Tick();                                                     // the story's people and Pavel's small talk
            GreyRobes.Tick(Time.deltaTime);                                        // Tier 1: "those" on the marsh roads
            Tier1Story.TickRt(Time.deltaTime);                                     // Tier 1: the night defence of Bonfire Village
            Gaunt.Tick();                                                          // the Gaunt: its call, and the ones it drove when it falls
            Gunplay.Fly(Time.deltaTime);                                           // RT 8: bullets fly
            Explosions.Tick();                                                     // thrown grenades: in the air, then the fuse
            Mutant.ChaseSearches = 2; Pathfinding.NewFrame(); LiveGaunt.TickCrossings(Time.deltaTime);
            Hound.TickAll();                                                       // 2026-12-18: hounds that were away come back
            using (Perf.Sec("rt.enemies")) foreach (var e in EncounterState.Enemies.ToList())
            {
                if (Hound.Is(e)) { using (Perf.Sec("rt.hound")) Hound.Tick(e); continue; }   // 2026-12-18: a hound runs its own frame (and limps off when downed)
                if (!e.IsAlive()) { NextTurn.Remove(e); continue; }
                if (Boss.Of(e) is Boss.Fight bf) { Boss.Tick(bf, TargetOf(e, local)); continue; }   // Boss 1: a boss runs his own moves
                if (BrainBoss.Is(e) || WeaverBoss.Is(e) || BossFrame.Is(e) || EelArena.Is(e) || SpecimenGrown.IsEye(e) || Growths.Is(e) || SingerBoss.IsLamp(e) || GrinderBody.IsProxy(e) || MotherHollow.Charging(e)) continue;   // (the grown Specimen's eye: SpecimenGrown.TickEye moves it)                  // Boss 2/3: their own Tick runs them
                bool fighting = e.IsAggroed && EncounterState.IsActive(e) || Companion.Is(e) && (EncounterState.InCombat || Squad.FocusOf(local) != null || Squad.ModeOf(local) == Squad.Attack);   // 2026-12-18: a pinged foe or 'attack on sight' sends your partner in outside a fight too
                if (!fighting) { NextTurn.Remove(e); if (!e.IsAggroed && !Companion.Is(e) && !TestingGround.IsDummy(e)) { using (Perf.Sec("rt.foe")) NpcFights.Real(e, grid); } continue; }   // squads fighting each other (NpcFights.Real) run here every frame
                p = Companion.Is(e) ? local : AttentionOf(e, local);             // co-op: half the enemies fight the player nearest them, the rest are shared among the others (AttentionOf)
                var cfoe = Companion.Is(e) ? null : Companion.FoeOf(e);   // 2026-12-19: going for a partner or a hound: it fights that one every frame
                if (cfoe != null) { using (Perf.Sec("rt.ai.vsally")) { if (e is HumanEnemy fh) RtAi.TickSquadFight(fh, cfoe); else RtAi.TickMutantSquadFight(e, cfoe); } }
                else if (e is HumanEnemy rh && !Companion.Is(e)) { using (Perf.Sec("rt.ai.human")) RtAi.Tick(rh, p); }   // RT batch 4: walks and shoots every frame; thinks below
                else if (!(e is HumanEnemy)) { using (Perf.Sec("rt.ai.mutant")) RtAi.TickMutant(e, p); }              // RT batch 5: mutants too
                if (!NextTurn.TryGetValue(e, out var at)) { NextTurn[e] = now + Random.Range(0.5f, 1.3f); continue; }   // reaction time
                if (now < at) continue;
                NextTurn[e] = now + (e is HumanEnemy ? NpcTurnSeconds : 2f) * Random.Range(0.85f, 1.15f);   // mutants re-decide faster
                try
                {
                    if (Companion.Is(e)) { Companion.Act(p, grid, true); continue; }
                    if (Companion.TakesFire(e, p, grid)) continue;
                    using (Perf.Sec("rt.think")) EnemyAI.TakeTurn(e, p);
                }
                catch (System.Exception ex) { Debug.LogException(ex); }
                if (!p.IsAlive()) TurnLoop.CheckCombatEnd();
                else Perks.TryAdrenaline(p);
                if (TurnLoop.AllDead) return;
            }
            if (!EncounterState.InCombat) { _round = 0f; return; }
            if ((_round += Time.deltaTime) < RoundSeconds) return;
            _round = 0f;
            EnemyAI.BeginEnemyRound(local);                                 // ponytail: morale and radio still read the local player
            foreach (var pl in Player.All.ToList())                         // every player's upkeep: bleeding, effects, anomalies
            {
                pl.Upkeep();
                AnomalyEngine.ProcessTurnStart(pl);
                if (pl.IsAlive()) Contact.EndRound(pl);
            }
            TurnLoop.CheckCombatEnd();
            if (EncounterState.InCombat) TurnLoop.RadioForHelp();
        }
    }
}
