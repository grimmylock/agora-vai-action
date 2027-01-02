// Tier 5 boss: the Mind Weaver in the Coil Hall (design: BOSS_MIND_WEAVER.md, Yan's answers 2026-12-06). A dodge boss like the brain in the vat
// (BrainBoss.cs: same Fight/Move/bag/phase loop) whose "bullets" are THREADS: line segments that TELEGRAPH (dashed) -> go TAUT (hurt) -> go SLACK.
// The dive (Rt.Untouchable) passes through a taut thread. Only a MELEE swing cuts a cuttable thread (Yan: "melee only for now").
// BUILT: the thread core, phase 1 (lash, fan, sweep, cradle), phase 2 (loom, snare, PULL cord, PUPPETS, RESIDUE), the 70/40 % cracks, the phase 3 web with heart strands (strung with a warning), the co-op mirror (NetWorld.WriteWeaver/ApplyWeaver).
// 2026-12-15: lashes/sweeps stop at web strands (Reach), her end is built (hang 3 s, snap + fade DeathFor, cache + Ru, weaver_done), HP -1/3. NOT BUILT: cradle/loom tied to the web, the real story entry, tuned HP.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class WeaverBoss
    {
        static readonly List<Player> _standBuf = new List<Player>();
        public const string Zone = "lattice_foundry_lower", Name = "Mind Weaver", Title = "THE MIND WEAVER", DoneFlag = "weaver_done";
        public const int HomeX = 36, HomeY = 23, MaxHp = 214600 * 2 / 3;       // 2026-12-15 (Yan: "lower hp by 1/3"): was the Excavator's 214600 as a placeholder
        public const float DeathFor = 3f; public const int CacheTier = 5, DeathRu = 1000;
        public const float Wake = 12f, StillFor = 3f, TeleFor = 0.9f, LashTaut = 0.35f, TautGap = 0.6f, HalfFoot = 0.3f;
        public const float PullSpeed = 1.8f, PullFor = 3.5f, ResidueLife = 9f, ResidueSlow = 1.5f, ResummonGap = 40f; public const int ResidueDamage = 40, ResidueCap = 10, SpindleDamage = 220;
        public const float HeartWindow = 3f, HeartCooldown = 25f, WebStep = 5.5f, ReStringEvery = 20f; public const int WebDamage = 80, WebHp = 4, HeartHp = 6;
        public const int LashDamage = 120, FanDamage = 100, SweepDamage = 140, NetDamage = 110, LoomDamage = 100, SnareDamage = 160;
        public const float Hall0X = 23f, Hall1X = 49f, Hall0Y = 13f, Hall1Y = 34f;     // the Coil Hall's floor (lattice_foundry_lower_v2.py; 2026-12-11: 2 tiles wider on every side)
        public const float Sc = 2f / 3f;                                             // her sprite is drawn at 2/3 (Yan 2026-12-11; UnitSprites.WeaverFrame, HitProfiles key 'Mind Weaver' at 48 px a tile): every hand and crown offset below scales with it

        public static readonly MutantDef Def = new MutantDef { Name = Name, Tier = 5, Hp = MaxHp, PhysDR = 0.2f, AnomDR = 0.5f, Ap = 0, Mp = 0,
            Ac = 10, AttackDamage = 0, Behavior = "boss", PsiBlast = true, PanicThreshold = 0f };

        public class Group { public int Hp; public bool Cut; }
        public class Thread
        {
            public string Kind; public float Ax, Ay, Bx, By, Born, TautAt, SlackAt, GoneAt, Width = 0.22f; public int Damage; public bool Once; public Group Cuttable;
            public System.Action<Thread, float> Upd; public readonly Dictionary<Player, float> HitAt = new Dictionary<Player, float>(); public bool Snapped;   // Snapped: the snap spark at its end has played
            public bool Residue;                                      // a loom/cradle thread that turns into a slow, sticky line when it goes slack (phase 2+)
            public string StateAt(float now) => Kind == "residue" ? "residue" : now < TautAt ? "telegraph" : now < SlackAt ? "taut" : "slack";
        }
        public class Move { public string Kind; public float WindUntil, DoneAt; public int Count; public bool Finished; }
        public class Fight
        {
            public Mutant Unit; public int HomeX, HomeY; public bool Started, Drained, Gone; public float IntroUntil = -1f; public float Side = 1f, NextWeb = -1f, HeartCool = -1f; public readonly List<(float ax, float ay, float bx, float by, bool heart)> WebDefs = new List<(float, float, float, float, bool)>(); public readonly List<Thread> WebThreads = new List<Thread>(); public int Phase; public float Next, StageAt, CrackAt = -1f, DyingAt = -1f, NextBurst;
            public float OpenUntil = -1f, NextPuppets = -1f, ActAt = -1f; public readonly List<Move> Moves = new List<Move>(); public readonly List<string> Bag = new List<string>();
            public float Px = -1f, Py, Fx, Fy, Tx, Ty, GlideAt = -9f, NextGlide, NextRake;          // the live one (LiveWeaver.On): where she hangs, the way she is pulling herself along, when she may move or claw again
            public string Doing => Moves.Count > 0 ? Moves[0].Kind : null;
        }
        public static Fight Current;
        public static readonly List<Thread> Threads = new List<Thread>();
        public class Hook { public Player P; public Thread T; public Group G; public float Until; }
        public class Puppet { public HumanEnemy H; public Group Cord; public Thread String; }
        public static readonly List<Hook> Hooks = new List<Hook>();
        public static readonly List<Puppet> Puppets = new List<Puppet>();
        public static bool Stunned(ICombatant u) => false;   // (2026-12-10: puppets no longer stand stunned: a cut string drops them back to a body; kept for RtAi and the frame dump)
        /// <summary>2 for the 0.8 s after her pull cord is cut (she staggers: Boss.DamageScale).</summary>
        public static float DamageMult(ICombatant u) => Is(u) && Time.time < Current.OpenUntil ? 2f : 1f;
        public static bool Is(ICombatant u) => Current != null && !Current.Gone && Current.Unit == u;
        public static bool Hinted { get => _hinted; } static bool _hinted;
        public static void Reset() { _hinted = false; Current = null; Threads.Clear(); Hooks.Clear(); Puppets.Clear(); SnareShut.Clear(); Bodies.Clear(); Raising.Clear(); }
        /// <summary>Boss fx pass (2026-12-10): when each snare will have closed, and where, so its burst plays then (skipped if it was cut first).</summary>
        static readonly List<(float at, Group g, int x, int y)> SnareShut = new List<(float, Group, int, int)>();
        /// <summary>The floor point under her raised hand on the side she is throwing to (the sprite's arms reach ~2.6 tiles out and ~3.8 tiles above her base).</summary>
        public static (float x, float y) Hand(Fight f) { var (x, y) = Ballistics.Pos(f.Unit); return (x + HandDx * f.Side, y - 0.4f * Sc); }
        public const float HandDx = 2.6f * Sc, HandUp = 3.8f * Sc;                    // the raised hand's reach out and up from her base
        // ---------------- her art: Yan's six cast frames (UnitSprites.WeaverFrame) ----------------
        /// <summary>The cell of the sheet to draw: 0..5 = cast frames 1..6. Idle: frame 6 (arms open), breathing into frame 1 now and then; a wind-up eases 1 -> 2 -> 3 over the wind-up;
        /// the release is the lash (4, then 5) and comes back through 6; a crack flinches on frame 2 (the head tilt); hanging at 0 HP: frame 1 (arms up, limp on her own threads).</summary>
        public static int NetArt = -1;                                              // on a client: the host's art frame (the dormant fight there does not tick)
        public static int ArtFrame
        {
            get
            {
                var f = Current; if (f == null) return 5; if (Net.Client && NetArt >= 0) return NetArt; float now = Time.time;
                if (f.DyingAt >= 0f) return now - f.DyingAt < DeathFor * 0.5f ? 0 : 1;      // hangs, then sags with her head tilted
                if (f.Drained) return 0;
                if (now < f.OpenUntil) return 1;                                                  // a heart strand or her pull cord was cut: she sags, open
                if (f.CrackAt >= 0f && now - f.CrackAt < 0.6f) return 1;
                float since = now - f.ActAt;
                if (f.ActAt >= 0f && since < 0.45f) return since < 0.15f ? 3 : 4;
                float wind = -1f; for (int i = 0; i < f.Moves.Count; i++) wind = Mathf.Max(wind, f.Moves[i].WindUntil);   // (W9: read by the view every frame, no LINQ)
                if (f.Moves.Count > 0 && now < wind) { var m = f.Moves[0]; float len = 0.8f, u = Mathf.Clamp01(1f - (m.WindUntil - now) / len); return u < 0.34f ? 0 : u < 0.67f ? 1 : 2; }
                if (f.ActAt >= 0f && since < 0.9f) return 5;
                return f.Started && (int)(now / 1.6f) % 4 == 3 ? 0 : 5;
            }
        }
        /// <summary>Rough spot W4 (Yan): while a heart strand's cooldown runs, cutting another one does nothing, so the others are drawn dim. On a client HeartCool is rebuilt from the synced open window (NetWorld.ApplyWeaver).</summary>
        /// <summary>1 while she stands, falling to 0 over DeathFor once her strands have snapped (the view multiplies her alpha by it; a client starts the same clock when the host's Dying flag first arrives).</summary>
        public static float DeathFade() { var f = Current; return f == null || f.DyingAt < 0f ? 1f : 1f - Mathf.Clamp01((Time.time - f.DyingAt) / DeathFor); }
        public static bool HeartsCooling(Fight f) => f != null && f.HeartCool > Time.time;
        public static bool Winding(Fight f) => f != null && !f.Drained && f.Moves.Any(m => Time.time < m.WindUntil);
        static int PhaseOf(int hp) => hp > MaxHp * 7 / 10 ? 0 : hp > MaxHp * 4 / 10 ? 1 : 2;     // 70 % and 40 %

        // ---------------- spawning, damage, the end ----------------

        // (CombatFx.SoundAt, not Sfx.Play: these run on the host only, and a joined friend hears them as fx events)
        static void Sound(string name, float x, float y, float vol = 1f) => CombatFx.SoundAt(name, Mathf.RoundToInt(x), Mathf.RoundToInt(y), vol);
        static void Shake(Player p, float amp = 0.3f) { var fx = CombatFx.Push("camshake", p, null); fx.Seconds = amp; fx.Now = true; }   // big blows only; one per player, on their own screen
        public const int ChestUp = 3;   // her ribs are this many tiles above the tile her tail stands on: bursts on HER go there, not at the floor
        static void ShakeAll() { foreach (var p in Player.All) Shake(p); }

        public static Fight Spawn(int x, int y)
        {
            Reset();
            var m = new Mutant(Name, x, y, Def) { Hp = MaxHp };
            EncounterState.Enemies.Add(m);
            return Current = new Fight { Unit = m, HomeX = x, HomeY = y };
        }

        /// <summary>From Boss.OnDamaged: the cracks at 70 and 40 %, and no death at 0 (the end stage instead).</summary>
        public static void OnDamaged(ICombatant u)
        {
            if (!Is(u)) return;
            var f = Current; f.Unit.IsAggroed = true;
            if (!f.Started) Start(f);
            if (f.Drained) { u.Hp = System.Math.Max(1, u.Hp); return; }
            if (u.Hp <= 1)
            {
                u.Hp = 1; f.Drained = true; f.Moves.Clear(); f.StageAt = Time.time; Hazards.ClearOwner(f); Threads.Clear(); Hooks.Clear(); SnareShut.Clear(); DropPuppets(true);
                Boss.HitStop(0.4f); CombatFx.Push("stagger", u, null, null).Now = true; CombatFx.PxAt("weaver_snap2", u.X, u.Y - ChestUp); Sound("weaver_snap", u.X, u.Y);
                GameLog.Event($"Every thread in the hall goes slack at once. The {Name} hangs from her own strands.");
                return;
            }
            int ph = System.Math.Min(PhaseOf(u.Hp), f.Phase + 1);         // rough spot W5: one crack per hit, so a huge hit cannot skip the 70 % crack
            if (ph <= f.Phase) return;
            f.Phase = ph; f.Moves.Clear(); f.Bag.Clear(); Hazards.ClearOwner(f); Threads.Clear(); Hooks.Clear(); SnareShut.Clear(); DropPuppets(false);
            if (ph >= 2) BuildWeb(f, Time.time);
            f.CrackAt = Time.time; f.Next = Time.time + 1.6f;
            Boss.HitStop(0.25f); CombatFx.Push("stagger", u, null, null).Now = true; CombatFx.PxAt("weaver_snap2", f.Unit.X, f.Unit.Y - ChestUp);   // (boss fx pass: the crack bursts)
             Sound("weaver_crack", f.Unit.X, f.Unit.Y); ShakeAll();
            GameLog.Event(ph == 1 ? "The threads shiver and shrink back into her hands. She spins a finer net." : "She pulls the whole hall tight. The threads sing.");
        }

        static void Start(Fight f)
        {
            f.Started = true; f.Next = Time.time + 1.4f; f.Unit.IsAggroed = true; EncounterState.InCombat = true;
            Boss.Splash(Title, "Cut what holds you"); Sound("mv_weaver_alert", f.Unit.X, f.Unit.Y);
            GameLog.Event("Something in the hall draws a breath, and every coil hums.");
        }

        /// <summary>After the 3 s she hangs (Drained): the strands snap one by one, the camera holds on her, she fades out over DeathFor (2026-12-15, Yan: finish her; she dies).</summary>
        static void StartDeath(Fight f, float now)
        {
            f.DyingAt = now; f.NextBurst = now; Boss.HitStop(0.3f); Story.Cutscene(f.Unit.X + 0.5f, f.Unit.Y - 2f, DeathFor + 0.4f);
            Sound("weaver_crack", f.Unit.X, f.Unit.Y); Sound("mv_weaver_die", f.Unit.X, f.Unit.Y); ShakeAll();
            GameLog.Event("Her strands snap one by one, and the hum goes out of the coils. She comes down.");
        }
        static void TickDeath(Fight f, float now)
        {
            if (now >= f.NextBurst) { f.NextBurst = now + 0.3f; CombatFx.PxAt(Random.value < 0.5f ? "weaver_snap2" : "weaver_cut", f.Unit.X + Random.Range(-3, 4), f.Unit.Y - Random.Range(0, 5)); Sound("weaver_snap", f.Unit.X, f.Unit.Y, 0.6f); }
            if (now - f.DyingAt >= DeathFor) OnDefeated(f);
        }

        /// <summary>Her end: she is gone for good (weaver_done), every player is paid, and a cache lies where she hung.</summary>
        static void OnDefeated(Fight f)
        {
            f.Gone = true; EncounterState.Enemies.Remove(f.Unit); Threads.Clear(); Hooks.Clear(); DropPuppets(true);
            Story.Set(DoneFlag);
            foreach (var p in Player.All) p.Ru += DeathRu;
            var (cx, cy) = TerrainMap.FindNearestEnterable(f.HomeX, f.HomeY + 2); Stashes.Hoard(cx, cy, "Weaver's Cache", CacheTier, "What the coils were feeding: spools of bright wire, a power cell and the things she had taken from the dead.");
            GameLog.Event("The coils go dark. Under where she hung, a bundle of her wire and what she kept.");
            Story.Journal("The Coil Hall: the Mind Weaver is down. Every thread in the hall has gone slack.");
        }

        // ---------------- the loop ----------------

        /// <summary>ZoneTravel / StorySystem, on arrival anywhere: a fight left half-done starts over (full HP) the next time the hall is entered.</summary>
        public static void OnEnterZone(string zoneId) { Reset(); }

        /// <summary>Is this floor point inside the Coil Hall (its three doorways included)?</summary>
        public static bool InHall(float x, float y) => x >= Hall0X - 3f && x <= Hall1X + 2f && y >= Hall0Y - 2f && y <= Hall1Y + 3f;

        /// <summary>The real game flow (2026-12-07): she hangs over the Cell Synthesizer in the middle of the Coil Hall (lattice_foundry_lower). The first player through any of its three doors
        /// wakes the scene: a short camera hold on her, the name card when the fight starts. The key chain (badge, fuse, bus switch) already guards the doors; once weaver_done is set she stays gone.</summary>
        static void WakeInHall()
        {
            if (Net.Client || TerrainMap.ZoneId != Zone || Story.Has(DoneFlag) || Player.Current == null) return;
            if (Current != null && !Current.Gone) return;
            if (!Player.All.Any(p => p.IsAlive() && InHall(p.X, p.Y))) return;
            var f = Spawn(HomeX, HomeY); Rt.SetOffset(f.Unit, 0f, 0f); LayBodies(f);
            f.IntroUntil = Time.time + 2.6f;
            GameLog.Event("Copper coils hum in the dark, and something hangs among them, wrapped in its own thread. Every strand in the hall is pulled toward its hands.");
            Story.Cutscene(HomeX + 0.5f, HomeY - 1.5f, 2.4f);
        }

        public static void Tick(float dt)
        {
            var f = Current; if (Net.Client) return;                                       // a joined friend only draws what the host sent (NetWorld.ApplyWeaver)
            if (f == null || f.Gone) WakeInHall();
            f = Current;
            if (f == null || f.Gone || !EncounterState.Enemies.Contains(f.Unit)) { Threads.Clear(); return; }
            float now = Time.time;
            var players = Hazards.Standing(_standBuf);   // (review E5: reused buffer, no LINQ per frame)
            if (!f.Started)
            {
                if (Time.time < f.IntroUntil) return;                                      // the camera is still on her
                if (players.Any(p => CombatantUtil.Distance(p, f.Unit) <= Wake || InHall(p.X, p.Y))) Start(f); else return;
            }
            if (LiveWeaver.On) Hang(f, players, now);
            else if (f.Unit.X != f.HomeX || f.Unit.Y != f.HomeY) { f.Unit.X = f.HomeX; f.Unit.Y = f.HomeY; Rt.SetOffset(f.Unit, 0f, 0f); }
            for (int i = 0; i < Threads.Count; i++)
            {
                var t = Threads[i]; t.Upd?.Invoke(t, now);
                if (!_hinted && t.Cuttable != null && t.Kind != "residue" && t.Kind != "cord" && t.StateAt(now) == "taut") { _hinted = true; GameLog.Event("The glowing cyan threads can be cut: swing a blade through them. A bullet only parts the grey sticky leftovers."); }   // 2026-12-19: one-time hint
                if (t.Cuttable != null && t.Cuttable.Cut && t.Kind == "heart" && now >= f.HeartCool) { f.OpenUntil = now + HeartWindow; f.HeartCool = now + HeartCooldown; f.Unit.IsAggroed = true; CombatFx.Push("stagger", f.Unit, null, null).Now = true; CombatFx.PxAt("weaver_rune", f.Unit.X, f.Unit.Y - ChestUp); GameLog.Event("A strand to her hands parts. She sags, open."); }
                if (t.Cuttable != null && t.Cuttable.Cut) { t.TautAt = t.SlackAt = now; t.GoneAt = t.Kind == "residue" ? now : now + 0.5f; t.Cuttable = null; t.Upd = null; }   // cut: it goes slack and falls
                if (t.Residue && t.Kind != "residue" && now >= t.SlackAt && now < t.GoneAt) Leave(t, now);
                if (now >= t.GoneAt) Threads.RemoveAt(i--);
            }
            if (f.Phase >= 2 && f.NextWeb >= 0f && now >= f.NextWeb && !f.Drained) Rewire(f, now);
            TickPuppets(f, now); TickHooks(f, players, now);
            Snaps(now); HitPlayers(players, now);
            for (int i = 0; i < SnareShut.Count; i++) if (now >= SnareShut[i].at) { var sn = SnareShut[i]; SnareShut.RemoveAt(i--); if (!sn.g.Cut && !f.Drained) CombatFx.PxAt("weaver_snap2", sn.x, sn.y); }   // the loop shut: a violet burst where it closed
            if (f.Drained) { if (f.DyingAt >= 0f) TickDeath(f, now); else if (now - f.StageAt >= StillFor) StartDeath(f, now); return; }
            if (players.Count == 0) return;
            Player target = null; int td = int.MaxValue; for (int i = 0; i < players.Count; i++) { int d = CombatantUtil.Distance(players[i], f.Unit); if (d < td) { td = d; target = players[i]; } }   // (W9: no LINQ per frame)
            for (int i = 0; i < f.Moves.Count; i++) if (now >= f.Moves[i].DoneAt && !f.Moves[i].Finished) Act(f, f.Moves[i], target, players, now);   // (before the Next check: the first move's Done sets Next, which must not hold back the second of the same volley)
            f.Moves.RemoveAll(m => m.Finished);
            if (LiveWeaver.On && Claw(f, players, now)) return;
            if (now < f.Next || LiveWeaver.On && now < f.GlideAt + GlideFor) return;
            if (f.Moves.Count > 0 || Busy(now)) return;   // a volley runs out before the next
            for (int i = 0; i < (f.Phase >= 1 ? 2 : 1); i++)
            {
                var k = Pick(f); if (k == null) break;
                float w = now + (k == "sweep" || k == "snare" || k == "puppets" ? 0.85f : k == "pull" ? 0.8f : k == "cradle" || k == "loom" ? 0.8f : 0.65f);
                f.Moves.Add(new Move { Kind = k, WindUntil = w, DoneAt = w });
            }
            CombatFx.Push("charge", f.Unit, target, null).Now = true;
            if (target != null) f.Side = Ballistics.Pos(target).x >= Ballistics.Pos(f.Unit).x ? 1f : -1f;
            Sound("weaver_hum", f.Unit.X, f.Unit.Y, 0.8f);
            var (cx0, cy0) = Hand(f); CombatFx.PxAt("weaver_charge", Mathf.RoundToInt(cx0), Mathf.RoundToInt(cy0 - HandUp));   // pixelfx: light gathers at her hand
        }

        // ---------------- the live one's own (2027-01-02): she does not hang in one place, and nobody is safe under her ----------------
        public const float GlideFor = 1.7f, ClawReach = 2.9f, ClawRadius = 1.3f, ClawTele = 0.8f, ClawEvery = 4.5f, ClawOpen = 2f; public const int ClawDamage = 130; static readonly (int x, int y)[] Places = { (0, 0), (-7, -3), (7, -3), (-6, 5), (6, 5) };
        public static void Put(Fight f, float x, float y) { int tx = Mathf.FloorToInt(x), ty = Mathf.FloorToInt(y); f.Px = x; f.Py = y; f.Unit.X = tx; f.Unit.Y = ty; Rt.SetOffset(f.Unit, x - tx - 0.5f, y - ty - 0.5f); }
        /// <summary>Between two attacks she pulls herself along her own threads to another place in the hall, away from who is near. Once the whole hall hangs from her hands (phase 3) she stays in the middle of it.</summary>
        static void Hang(Fight f, List<Player> players, float now)
        {
            float cx = f.HomeX + 0.5f, cy = f.HomeY + 0.5f; if (f.Px < 0f) Put(f, cx, cy); float k = (now - f.GlideAt) / GlideFor; if (k < 1.02f) { k = Mathf.Clamp01(k); k = k * k * (3f - 2f * k); Put(f, Mathf.Lerp(f.Fx, f.Tx, k), Mathf.Lerp(f.Fy, f.Ty, k)); return; } Put(f, f.Px, f.Py); if (f.Drained) return;
            if (f.Phase >= 2) { if (Mathf.Abs(f.Px - cx) + Mathf.Abs(f.Py - cy) > 0.1f) Glide(f, cx, cy, now); return; } if (f.Moves.Count > 0 || Busy(now) || now < f.NextGlide || now > f.Next - GlideFor - 0.3f || players.Count == 0) return;
            float best = -1f, bx = cx, by = cy; for (int i = 0; i < Places.Length; i++) { float x = cx + Places[i].x, y = cy + Places[i].y, far = 99f; if (Mathf.Abs(x - f.Px) + Mathf.Abs(y - f.Py) < 1f) continue; for (int j = 0; j < players.Count; j++) { var (px, py) = Ballistics.Pos(players[j]); far = Mathf.Min(far, Mathf.Sqrt((px - x) * (px - x) + (py - y) * (py - y))); } if (far < 4.5f) continue; float score = Random.value - 0.03f * Mathf.Abs(far - 8f); if (best < 0f || score > best) { best = Mathf.Max(0f, score); bx = x; by = y; } }
            f.NextGlide = now + 9f; if (best >= 0f) { Glide(f, bx, by, now); Sound("weaver_hum", bx, by, 0.5f); }
        }
        static void Glide(Fight f, float x, float y, float now) { f.Fx = f.Px; f.Fy = f.Py; f.Tx = x; f.Ty = y; f.GlideAt = now; }
        /// <summary>Somebody stands under her: she draws an arm back and rakes the floor there. A parry turns it (a perfect one leaves her open ClawOpen seconds).</summary>
        static bool Claw(Fight f, List<Player> players, float now)
        {
            if (now < f.NextRake || f.Moves.Count > 0 || Busy(now) || now < f.GlideAt + GlideFor) return false; Player q = null; float bd = ClawReach; for (int i = 0; i < players.Count; i++) { var (px, py) = Ballistics.Pos(players[i]); float d = Mathf.Sqrt((px - f.Px) * (px - f.Px) + (py - f.Py) * (py - f.Py)); if (d < bd) { bd = d; q = players[i]; } } if (q == null) return false;
            var h = Hazards.Add(HazardShape.Disc, "rake", "bone", now, ClawTele, 0.15f, 0, f); h.R = ClawRadius; h.Once = true; f.NextRake = now + ClawEvery; f.Next = Mathf.Max(f.Next, now + ClawTele + 1.2f); f.NextGlide = Mathf.Max(f.NextGlide, now + ClawTele + 0.6f); f.Side = Ballistics.Pos(q).x >= f.Px ? 1f : -1f;
            h.Upd = (z, n) => { if (n >= z.TautAt - Hazards.AimLock) return; var (px, py) = Ballistics.Pos(q); float dx = px - f.Px, dy = py - f.Py, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), k = Mathf.Min(1f, ClawReach / d); z.Ax = f.Px + dx * k; z.Ay = f.Py + dy * k; }; h.Upd(h, now);
            h.Hit = (z, p) => { var got = Parry.Try(p, f.Unit); if (got == Parry.Result.Perfect) { f.OpenUntil = Time.time + ClawOpen; GameLog.Event("You turn her claws aside. She reels, open."); return; } if (got != Parry.Result.None) return; Hazards.HurtPhys(p, ClawDamage, "Her claws rake you"); Shake(p, 0.35f); var (px, py) = Ballistics.Pos(p); float dx = px - f.Px, dy = py - f.Py, d = Mathf.Max(0.3f, Mathf.Sqrt(dx * dx + dy * dy)); Rt.Shove(p, dx / d * 1.6f, dy / d * 1.6f, 0.25f); };
            Sound("weaver_throw", f.Px, f.Py, 0.8f); return true;
        }
        static bool Busy(float now) { for (int i = 0; i < Threads.Count; i++) { var t = Threads[i]; if (t.StateAt(now) != "slack" && t.Kind != "residue" && t.Kind != "cord" && t.Kind != "web" && t.Kind != "heart") return true; } return false; }
        static bool Heavy(string k) => k == "loom" || k == "snare" || k == "pull";
        static bool Fits(Fight f, string k) => f.Moves.All(m => m.Kind != k && !(Heavy(m.Kind) && Heavy(k)));
        static string Pick(Fight f)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = f.Bag.Count - 1; i >= 0; i--) if (Fits(f, f.Bag[i])) { var k = f.Bag[i]; f.Bag.RemoveAt(i); return k; }
                if (f.Bag.Count > 0) return null;
                f.Bag.AddRange(new[] { "lash", "fan", "sweep", "cradle" });
                if (f.Phase >= 1) f.Bag.AddRange(new[] { "loom", "snare", "pull", "puppets" });
                for (int i = f.Bag.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (f.Bag[i], f.Bag[j]) = (f.Bag[j], f.Bag[i]); }
            }
            return null;
        }
        static float Gap(Fight f) => 7.2f - 0.8f * f.Phase;     // 2026-12-22 (Yan: still waaay too often, double): was 3.6 - 0.4 per phase (2026-12-11, was 2.2 - 0.3)
        static void Done(Fight f, Move mv, float now) { mv.Finished = true; f.Next = System.Math.Max(f.Next, now + Gap(f)); }

        static void Act(Fight f, Move mv, Player target, List<Player> players, float now)
        {
            if (mv.Count == 0 && target != null) f.Side = Ballistics.Pos(target).x >= Ballistics.Pos(f.Unit).x ? 1f : -1f;
            var (hx, hy) = Hand(f);
            CombatFx.Push("release", f.Unit, target, null).Now = true; Sound("weaver_throw", f.Unit.X, f.Unit.Y); f.ActAt = now;   // every volley, the second fan / net too
            switch (mv.Kind)
            {
                case "lash": Lash(f, hx, hy, target, 0f, LashDamage, now); Done(f, mv, now); break;
                case "fan":
                    int n = f.Phase >= 2 ? 5 : 3;
                    for (int k = 0; k < n; k++) Lash(f, hx, hy, target, (k - (n - 1) / 2f) * 14f, FanDamage, now);
                    if (f.Phase >= 1 && ++mv.Count < 2) { mv.DoneAt = now + 0.5f; return; }
                    Done(f, mv, now); break;
                case "sweep": Sweep(f, hx, hy, target, now, 1f); if (f.Phase >= 2) Sweep(f, hx, hy, target, now + 1.0f, -1f); Done(f, mv, now); break;
                case "cradle":
                    foreach (var p in players.OrderBy(p => CombatantUtil.Distance(p, f.Unit)).Take(Mathf.Min(players.Count, 2))) Cradle(f, p, now);
                    if (f.Phase >= 2 && ++mv.Count < 2) { mv.DoneAt = now + 1.6f; return; }
                    Done(f, mv, now); break;
                case "loom": Loom(f, now); Done(f, mv, now); break;
                case "pull": Pull(f, hx, hy, target, now); Done(f, mv, now); break;
                case "puppets": Summon(f, now); Done(f, mv, now); break;
                case "snare": foreach (var p in players) Snare(f, p, now); Done(f, mv, now); break;
                default: Done(f, mv, now); break;
            }
        }

        // ---------------- thread helpers ----------------

        /// <summary>How far a ray from (x,y) at `deg` runs before a wall or a coil (the brain laser's stepping loop).</summary>
        public static float WallLen(float x, float y, float deg, float max = 30f)
        {
            float r = deg * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r), len = 0f;
            for (; len < max; len += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x + dx * len), Mathf.FloorToInt(y + dy * len)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
            return len;
        }
        /// <summary>Phase 3: an uncut web strand stops her lashes (it is cover, ironically) so a lane you cut is also her firing line. Ignores the heart strands and any strand within 1 tile of the hand.</summary>
        public static float Reach(float x, float y, float deg, float max = 30f)
        {
            float len = WallLen(x, y, deg, max), r = deg * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r);
            for (int i = 0; i < Threads.Count; i++)
            {
                var t = Threads[i]; if (t.Kind != "web" || t.Cuttable == null || t.Cuttable.Cut) continue;
                float ex = t.Bx - t.Ax, ey = t.By - t.Ay, den = dx * ey - dy * ex; if (Mathf.Abs(den) < 1e-5f) continue;
                float u = ((t.Ax - x) * dy - (t.Ay - y) * dx) / den, d = ((t.Ax - x) * ey - (t.Ay - y) * ex) / den;   // u along the strand, d along the ray
                if (u >= 0f && u <= 1f && d > 1f && d < len) len = d;
            }
            return len;
        }
        static void Aim(Thread t, float x, float y, float deg, float len) { float r = deg * Mathf.Deg2Rad; t.Ax = x; t.Ay = y; t.Bx = x + Mathf.Cos(r) * len; t.By = y + Mathf.Sin(r) * len; }
        static Thread Add(string kind, float now, float tele, float taut, int dmg) { tele = Mathf.Max(Hazards.MinTele, tele); var t = new Thread { Kind = kind, Born = now, TautAt = now + tele, SlackAt = now + tele + taut, GoneAt = now + tele + taut + 0.8f, Damage = dmg }; Threads.Add(t); return t; }

        /// <summary>One line from her hand through where `p` stands. It follows you until Hazards.AimLock before it goes taut, then it is fixed.</summary>
        static void Lash(Fight f, float hx, float hy, Player p, float off, int dmg, float now)
        {
            var t = Add("lash", now, TeleFor, LashTaut, dmg);
            t.Upd = (th, n) => { if (n < th.TautAt - Hazards.AimLock) { var (px, py) = Ballistics.Pos(p); float a = Mathf.Atan2(py - hy, px - hx) * Mathf.Rad2Deg + off; Aim(th, hx, hy, a, Reach(hx, hy, a)); } };
            var (qx, qy) = Ballistics.Pos(p); float a0 = Mathf.Atan2(qy - hy, qx - hx) * Mathf.Rad2Deg + off; Aim(t, hx, hy, a0, Reach(hx, hy, a0));
        }

        /// <summary>One thread pivoting round her hand over 110 degrees at 70 degrees a second; the two end lines glow during the telegraph.</summary>
        static void Sweep(Fight f, float hx, float hy, Player p, float now, float dir)
        {
            var (px, py) = Ballistics.Pos(p); float mid = Mathf.Atan2(py - hy, px - hx) * Mathf.Rad2Deg, a0 = mid - dir * 55f, span = 110f; const float turn = 70f;
            float taut = span / turn; var t = Add("sweep", now, 1.0f, taut, SweepDamage); t.Once = true;
            t.Upd = (th, n) => { float a = a0 + dir * Mathf.Clamp(n - th.TautAt, 0f, taut) * turn; Aim(th, hx, hy, a, Reach(hx, hy, a)); };
            t.Upd(t, now);
            for (int e = 0; e < 2; e++)                                    // the end lines, telegraph only (harmless: Damage 0)
            {
                var g = Add("ghost", now, 1.0f, 0f, 0); float a = a0 + dir * span * e; Aim(g, hx, hy, a, Reach(hx, hy, a)); g.SlackAt = g.TautAt; g.GoneAt = g.TautAt;
            }
        }

        /// <summary>Six anchors on a ring round a spot a few tiles off you, tied into a star (each to the second next), snapping taut and closing from r 9 to 3.6 over 1.4 s.
        /// With 7 anchors (phase 2) it is a 7/3 star. The spot is offset so the safe middle is not simply where you stand: run to a cell.</summary>
        static void Cradle(Fight f, Player p, float now)
        {
            var (px, py) = Ballistics.Pos(p); float off = Random.value * 360f, offR = Mathf.Deg2Rad * off;
            float cx = Mathf.Clamp(px + Mathf.Cos(offR) * 3.5f, Hall0X + 2f, Hall1X - 2f), cy = Mathf.Clamp(py + Mathf.Sin(offR) * 3.5f, Hall0Y + 2f, Hall1Y - 2f);
            int n = f.Phase >= 1 ? 7 : 6, step = n == 7 ? 3 : 2; float a0 = Random.value * 360f; var lens = new float[n]; var angs = new float[n];
            for (int k = 0; k < n; k++) { angs[k] = a0 + k * 360f / n; lens[k] = Mathf.Min(9f, WallLen(cx, cy, angs[k], 9f) - 0.4f); }
            float closeFor = 1.4f;
            for (int k = 0; k < n; k++)
            {
                int ia = k, ib = (k + step) % n; var t = Add("cradle", now, 1.1f, closeFor, NetDamage); t.Residue = f.Phase >= 1;
                t.Upd = (th, nw) =>
                {
                    float s = nw < th.TautAt ? 1f : Mathf.Lerp(1f, 0.4f, Mathf.Clamp01((nw - th.TautAt) / closeFor)); float ra = angs[ia] * Mathf.Deg2Rad, rb = angs[ib] * Mathf.Deg2Rad;
                    th.Ax = cx + Mathf.Cos(ra) * lens[ia] * s; th.Ay = cy + Mathf.Sin(ra) * lens[ia] * s; th.Bx = cx + Mathf.Cos(rb) * lens[ib] * s; th.By = cy + Mathf.Sin(rb) * lens[ib] * s;
                };
                t.Upd(t, now);
            }
            GameLog.Event("Threads tie themselves into a net. There are gaps in it.");
        }

        /// <summary>Eight lines across the hall (2.2 tiles apart), all dashed for 1.1 s, then plucked one row at a time, 0.25 s apart, each taut 0.3 s.</summary>
        static void Loom(Fight f, float now)
        {
            bool down = Random.value < 0.5f;
            for (int k = 0; k < 9; k++)
            {
                float y = Hall0Y + 1.2f + 2.4f * k; int order = down ? k : 8 - k; var t = Add("loom", now, 1.1f + 0.25f * order, 0.3f, LoomDamage); t.Residue = f.Phase >= 1;
                float lx = 36f, l = WallLen(lx, y, 180f, 14f), r = WallLen(lx, y, 0f, 14f); t.Ax = lx - l; t.Bx = lx + r; t.Ay = t.By = y; t.Born = now; t.Width = 0.2f;
                t.GoneAt = t.SlackAt + 0.4f;
            }
            GameLog.Event("The floor strings itself with lines. They are plucked one by one.");
        }

        /// <summary>A loop of 12 segments, radius 4, drops round the player and tightens to 0 over 2.2 s. Dive out through it, or cut it with a melee swing (3 hits).</summary>
        static void Snare(Fight f, Player p, float now)
        {
            var (px, py) = Ballistics.Pos(p); var g = new Group { Hp = 3 }; const int n = 12; float closeFor = 2.2f;
            for (int k = 0; k < n; k++)
            {
                int ka = k, kb = (k + 1) % n; var t = Add("snare", now, 0.9f, closeFor, SnareDamage); t.Cuttable = g; t.Width = 0.18f;
                t.Upd = (th, nw) =>
                {
                    float r = nw < th.TautAt ? 4f : Mathf.Lerp(4f, 0.3f, Mathf.Clamp01((nw - th.TautAt) / closeFor)); float a = ka * 30f * Mathf.Deg2Rad, b = kb * 30f * Mathf.Deg2Rad;
                    th.Ax = px + Mathf.Cos(a) * r; th.Ay = py + Mathf.Sin(a) * r; th.Bx = px + Mathf.Cos(b) * r; th.By = py + Mathf.Sin(b) * r;
                };
                t.Upd(t, now);
            }
            CombatFx.PxAt("weaver_rune", p.X, p.Y); SnareShut.Add((now + Mathf.Max(Hazards.MinTele, 0.9f) + closeFor, g, p.X, p.Y));
            GameLog.Event("A loop of thread falls round you and starts to tighten. Cut it or dive out.");
        }

        // ---------------- residue, the pull cord, puppets ----------------

        /// <summary>A loom or cradle thread that has gone slack stays as a grey sticky line for 9 s: slows you (x0.55 for 1.5 s) and nicks you 40 once a second; one melee hit cuts it; at most 10 at once.</summary>
        static void Leave(Thread t, float now)
        {
            t.Kind = "residue"; t.Damage = ResidueDamage; t.Width = 0.15f; t.Upd = null; t.Once = false; t.Cuttable = new Group { Hp = 1 }; t.SlackAt = now; t.GoneAt = now + ResidueLife; t.HitAt.Clear();
            var all = Threads.Where(o => o.Kind == "residue").OrderBy(o => o.GoneAt).ToList(); for (int i = 0; i < all.Count - ResidueCap; i++) all[i].GoneAt = now;
        }

        static void Stick(Thread t, List<Player> players, float now)
        {
            foreach (var p in players)
            {
                if (Rt.Untouchable(p)) continue;
                var (px, py) = Ballistics.Pos(p); if (SegDist(px, py, t.Ax, t.Ay, t.Bx, t.By) > t.Width + HalfFoot) continue;
                Rt.Of(p).SlowUntil = now + ResidueSlow;
                if (!t.HitAt.TryGetValue(p, out var at) || now - at >= 1f) { t.HitAt[p] = now; BrainBoss.Hurt(p, t.Damage, "A sticky thread clings to you"); }
            }
        }

        /// <summary>The pull cord: a thin line from her hand through where you stand (warning 0.8 s). If it is taut and you are on it (not diving) you are hooked and dragged to her at 1.8 tiles a second
        /// (the brain's pull is 1.3); at 1.6 tiles you are slammed into the spindle (220). Cut the cord with a melee swing (3 hits): you fall free and she staggers for 0.8 s (x2 damage).</summary>
        static void Pull(Fight f, float hx, float hy, Player p, float now)
        {
            var t = Add("pull", now, 0.8f, 0.25f, 0); t.Width = 0.12f;
            t.Upd = (th, n) => { if (n < th.TautAt - Hazards.AimLock) { var (px, py) = Ballistics.Pos(p); float a = Mathf.Atan2(py - hy, px - hx) * Mathf.Rad2Deg; Aim(th, hx, hy, a, Reach(hx, hy, a)); } };
            t.Upd(t, now);
            GameLog.Event("A single thin cord is drawn back, humming. It has a hook.");
        }

        static bool Hooked(Thread t, Player p) { for (int i = 0; i < Hooks.Count; i++) if ((t != null && Hooks[i].T == t) || (p != null && Hooks[i].P == p)) return true; return false; }
        static void TickHooks(Fight f, List<Player> players, float now)
        {
            var (hx, hy) = Hand(f);
            for (int ti = 0; ti < Threads.Count; ti++)                                                           // (W9: loops, no LINQ per frame)
            {
                var t = Threads[ti]; if (t.Kind != "pull" || t.StateAt(now) != "taut" || Hooked(t, null)) continue;
                foreach (var p in players)
                {
                    if (Rt.Untouchable(p) || Hooked(null, p)) continue;
                    var (px, py) = Ballistics.Pos(p); if (SegDist(px, py, t.Ax, t.Ay, t.Bx, t.By) > t.Width + HalfFoot) continue;
                    var g = new Group { Hp = 3 }; t.Cuttable = g; t.Upd = null; t.SlackAt = now + PullFor; t.GoneAt = now + PullFor + 0.6f; t.Width = 0.14f;
                    Hooks.Add(new Hook { P = p, T = t, G = g, Until = now + PullFor }); Sound("weaver_taut", p.X, p.Y); GameLog.Event("The hook sinks in. The cord starts to reel you in. Cut it.");
                    break;
                }
            }
            for (int i = 0; i < Hooks.Count; i++)
            {
                var h = Hooks[i]; var p = h.P; var (px, py) = Ballistics.Pos(p); float dx = hx - px, dy = hy - py, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
                bool cut = h.G.Cut || h.T.Cuttable == null, caught = d < 1.6f;
                if (cut || caught || now >= h.Until || !p.IsAlive() || Rt.Untouchable(p))
                {
                    if (h.G.Cut) { f.OpenUntil = now + 0.8f; f.Unit.IsAggroed = true; CombatFx.Push("stagger", f.Unit, null, null).Now = true; CombatFx.PxAt("weaver_snap2", f.Unit.X, f.Unit.Y - ChestUp); GameLog.Event("The cord parts. She reels, open."); }
                    if (caught && !Rt.Untouchable(p)) { BrainBoss.Hurt(p, SpindleDamage, "You are caught in her spindle"); Sound("weaver_crack", hx, hy); Shake(p); CombatFx.PxAt("weaver_arc", Mathf.RoundToInt(hx), Mathf.RoundToInt(hy)); Rt.MoveBy(p, -dx / d * 2.5f, -dy / d * 2.5f); }
                    h.T.SlackAt = now; h.T.TautAt = Mathf.Min(h.T.TautAt, now); h.T.GoneAt = now + 0.5f; h.T.Cuttable = null; Hooks.RemoveAt(i--); continue;
                }
                Rt.MoveBy(p, dx / d * PullSpeed * Time.deltaTime, dy / d * PullSpeed * Time.deltaTime);
                h.T.Ax = hx; h.T.Ay = hy; h.T.Bx = px; h.T.By = py;
            }
        }

        // ---------------- the puppets: the hall's dead husks on her strings (Yan, 2026-12-10) ----------------
        // "The arena is littered with dead husk bodies ... she connects a thread to them and puppets them around." Yan's answers: the strings come from both (she flings threads up from her hands,
        // they fall from the ceiling onto the bodies), a cut string drops the husk back to a body she can string up again, bodies cannot be destroyed, 8 bodies.
        // The bodies are ordinary Husk units with Hp 0 (CLAUDE.md rule 10: people are units, never generated props), so they lie as corpses and come back to life when strung.
        public const int BodyCount = 8; public const float CeilingUp = 6f, StringTele = 0.9f;
        public static readonly List<HumanEnemy> Bodies = new List<HumanEnemy>();
        static readonly List<(float at, HumanEnemy h)> Raising = new List<(float, HumanEnemy)>();

        /// <summary>Lay the dead husks round the hall (host; once per fight, before she wakes). They carry nothing to loot.</summary>
        public static void LayBodies(Fight f)
        {
            if (Net.Client || Bodies.Count > 0) return;
            var used = new HashSet<(int, int)>();
            for (int k = 0; k < BodyCount; k++)
            {
                float a = (k + 0.5f) * Mathf.PI * 2f / BodyCount; int tx = Mathf.RoundToInt(f.HomeX + Mathf.Cos(a) * 9f), ty = Mathf.RoundToInt(f.HomeY + Mathf.Sin(a) * 8f);
                var (x, y) = TerrainMap.FindNearestEnterable(tx, ty); if (!used.Add((x, y))) continue;
                var h = Husk.Make(5); h.X = x; h.Y = y; h.Hp = 0; h.Inventory.Items.Clear(); Rt.SetOffset(h, 0f, 0f); EncounterState.Enemies.Add(h); Bodies.Add(h);
            }
        }

        /// <summary>The move: she flings threads up from her hand; one falls from the ceiling onto each chosen body (a warning, StringTele s); when it goes taut the body is hauled up as a 500 HP puppet.
        /// 2 bodies in phase 2, 3 in phase 3 (+1 with three or more players, at most 4), the ones nearest a player; not while puppets are up and not more often than every 40 s.</summary>
        static void Summon(Fight f, float now)
        {
            if (Puppets.Count > 0 || Raising.Count > 0 || now < f.NextPuppets) return;
            int n = Mathf.Min(4, (f.Phase >= 2 ? 3 : 2) + (Player.All.Count >= 3 ? 1 : 0));
            var lying = new List<HumanEnemy>(); foreach (var b in Bodies) if (!b.IsAlive() && EncounterState.Enemies.Contains(b)) lying.Add(b);
            lying.Sort((p, q) => NearestPlayer(p).CompareTo(NearestPlayer(q)));
            var (hx, hy) = Hand(f); int picked = 0;
            for (int i = 0; i < lying.Count && picked < n; i++, picked++)
            {
                var b = lying[i]; var (bx, by) = Ballistics.Pos(b);
                var up = Add("ghost", now, StringTele, 0f, 0); up.Ax = hx; up.Ay = hy - HandUp; up.Bx = bx; up.By = by - CeilingUp; up.SlackAt = up.GoneAt = up.TautAt;     // flung up from her hand toward the ceiling over the body
                var down = Add("ghost", now, StringTele, 0f, 0); down.Ax = bx; down.Ay = by - CeilingUp; down.Bx = bx; down.By = by - 0.6f; down.SlackAt = down.GoneAt = down.TautAt;   // and falling onto it
                Raising.Add((down.TautAt, b));
            }
            f.NextPuppets = now + ResummonGap; GameLog.Event(picked > 0 ? "Threads fall from the dark onto the dead. They twitch." : "She reaches for the dead, but none are left lying.");
        }
        static float NearestPlayer(HumanEnemy b) { float best = float.MaxValue; foreach (var p in Player.All) if (p.IsAlive()) best = Mathf.Min(best, CombatantUtil.Distance(p, b)); return best; }

        /// <summary>A string caught a body: it stands up on it, a puppet. The string hangs from the ceiling to its head and follows it; a melee swing (3 hits) cuts it.</summary>
        static void Raise(Fight f, HumanEnemy b, float now)
        {
            if (b.IsAlive() || !EncounterState.Enemies.Contains(b)) return;
            Husk.Shamble(b); b.IsAggroed = true; Rt.SetOffset(b, 0f, 0f); CombatFx.PxAt("weaver_hit2", b.X, b.Y); Sound("weaver_taut", b.X, b.Y, 0.7f);
            var g = new Group { Hp = 3 }; var pu = new Puppet { H = b, Cord = g }; Puppets.Add(pu);
            var cord = Add("cord", now, 0f, 9999f, 0); cord.TautAt = now; cord.Cuttable = g; cord.Width = 0.12f; cord.GoneAt = now + 9999f + 1f; cord.Snapped = true;   // taut at once: it is what lifts him; it never hurts (it hangs, it does not cross the floor)
            cord.Upd = (th, nw) => { var (qx, qy) = Ballistics.Pos(b); th.Ax = qx; th.Ay = qy - CeilingUp; th.Bx = qx; th.By = qy - 0.6f; if (!b.IsAlive() || !EncounterState.Enemies.Contains(b)) th.GoneAt = nw; };
            cord.Upd(cord, now); pu.String = cord;
        }

        static void TickPuppets(Fight f, float now)
        {
            for (int i = 0; i < Raising.Count; i++) if (now >= Raising[i].at) { var r = Raising[i]; Raising.RemoveAt(i--); if (!f.Drained) Raise(f, r.h, now); }
            for (int i = 0; i < Puppets.Count; i++)
            {
                var pu = Puppets[i];
                if (pu.Cord.Cut && pu.H.IsAlive()) { Collapse(pu.H); GameLog.Event("The string parts. The husk drops where it stood, dead again."); }
                if (!pu.H.IsAlive()) { if (pu.String != null) pu.String.GoneAt = now; Puppets.RemoveAt(i--); }   // dead again either way: a body she can string up later
            }
        }
        /// <summary>Back to a body without a kill (no loot, no credit): the string let go.</summary>
        static void Collapse(HumanEnemy h) { h.Hp = 0; h.Inventory.Items.Clear(); CombatFx.Push("stagger", h, null, null).Now = true; }

        /// <summary>Her strings go (a crack, the end): every puppet drops back to a body; `remove` (the fight is over) also clears the bodies off the floor.</summary>
        static void DropPuppets(bool remove)
        {
            foreach (var pu in Puppets) { pu.Cord.Cut = true; if (pu.H.IsAlive()) Collapse(pu.H); if (pu.String != null) pu.String.GoneAt = Time.time; }
            Puppets.Clear(); Raising.Clear();
            if (remove) { foreach (var b in Bodies) { b.Hp = 0; EncounterState.Enemies.Remove(b); } Bodies.Clear(); }
        }

        // ---------------- collision and cutting ----------------

        /// <summary>Distance from (px,py) to the segment A-B (the laser's `off` test with two ends).</summary>
        public static float SegDist(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy, t = l2 < 1e-6f ? 0f : Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / l2);
            float cx = ax + t * dx - px, cy = ay + t * dy - py; return Mathf.Sqrt(cx * cx + cy * cy);
        }

        /// <summary>The frame a thread goes taut it cracks a violet spark where it ends (a lash or sweep where it meets the wall, a loom row at both ends, a net at its anchors, the pull cord at its hook).</summary>
        static float _tautSoundAt = -9f;

        /// <summary>Phase 3: the whole hall is strung with a web (design section 6): 14 diagonal strands wall to wall forming ~4 tile pockets, taut but not killing (80 and a slow on touch, melee cuts a strand in 4 hits) and
        /// three glowing "heart" strands from her hands that open her for 3 s of double damage when cut (25 s apart). Every 20 s up to three cut strands are re-strung. Her lashes, fans, sweeps and the pull cord stop at an uncut strand (Reach); cradle and loom are not tied to it.</summary>
        static void BuildWeb(Fight f, float now)
        {
            f.WebDefs.Clear(); f.WebThreads.Clear();
            float x0 = Hall0X + 0.6f, x1 = Hall1X - 0.6f, y0 = Hall0Y + 0.6f, y1 = Hall1Y - 0.6f;
            for (int sign = -1; sign <= 1; sign += 2)                                                       // one family of lines x - y = c, the other x + y = c
            {
                float lo = sign < 0 ? x0 - y1 : x0 + y0, hi = sign < 0 ? x1 - y0 : x1 + y1;
                for (float c = lo + WebStep * 0.5f; c < hi; c += WebStep)
                {
                    var pts = new List<(float x, float y)>();
                    for (int e = 0; e < 4; e++)                                                             // where the line meets each edge of the hall
                    {
                        float x = e == 0 ? x0 : e == 1 ? x1 : float.NaN, y = e == 2 ? y0 : e == 3 ? y1 : float.NaN;
                        if (e < 2) y = sign < 0 ? x - c : c - x; else x = sign < 0 ? c + y : c - y;
                        if (x >= x0 - 0.01f && x <= x1 + 0.01f && y >= y0 - 0.01f && y <= y1 + 0.01f) pts.Add((x, y));
                    }
                    pts = pts.Distinct().ToList(); if (pts.Count >= 2) f.WebDefs.Add((pts[0].x, pts[0].y, pts[1].x, pts[1].y, false));
                }
            }
            float hx = f.HomeX + 0.5f, hy = f.HomeY + 0.5f;                                                          // (she is, or is on her way, home for it) the three heart strands: from her two hands and her crown to the wall
            f.WebDefs.Add((hx - HandDx, hy - 0.4f * Sc, x0, y0 + 1f, true)); f.WebDefs.Add((hx + HandDx, hy - 0.4f * Sc, x1, y0 + 1f, true)); f.WebDefs.Add((hx, hy - 0.4f * Sc, hx, y1, true));
            foreach (var d in f.WebDefs) f.WebThreads.Add(SpinWeb(d, now));
            f.NextWeb = now + ReStringEvery; f.HeartCool = -1f;
            GameLog.Event("She pulls the whole hall tight. A web hangs in the air, floor to ceiling. Cut a way through, and cut the three bright strands that run to her hands.");
        }
        // rough spot W1: a strand warns (dashed) TeleFor s before it bites
        static Thread SpinWeb((float ax, float ay, float bx, float by, bool heart) d, float now)
        {
            var t = new Thread { Kind = d.heart ? "heart" : "web", Ax = d.ax, Ay = d.ay, Bx = d.bx, By = d.by, Born = now, TautAt = now + TeleFor, SlackAt = float.MaxValue, GoneAt = float.MaxValue, Width = 0.14f, Damage = d.heart ? 0 : WebDamage, Snapped = true,
                Cuttable = new Group { Hp = d.heart ? HeartHp : WebHp } };
            Threads.Add(t); return t;
        }
        /// <summary>Every 20 s up to three cut strands (hearts first) are strung again, so the lanes you carved close.</summary>
        static void Rewire(Fight f, float now)
        {
            f.NextWeb = now + ReStringEvery; int left = 3;
            var missing = Enumerable.Range(0, f.WebDefs.Count).Where(i => f.WebThreads[i] == null || f.WebThreads[i].Cuttable == null || !Threads.Contains(f.WebThreads[i]) || f.WebThreads[i].StateAt(now) == "slack").OrderByDescending(i => f.WebDefs[i].heart).ToList();
            var standing = Hazards.Standing(_standBuf);
            foreach (int i in missing)
            {
                if (left <= 0) break; var d = f.WebDefs[i]; bool onSomeone = false;                         // rough spot W1: never string a strand across where someone stands
                for (int k = 0; k < standing.Count && !onSomeone; k++) { var (px, py) = Ballistics.Pos(standing[k]); onSomeone = SegDist(px, py, d.ax, d.ay, d.bx, d.by) < 0.14f + HalfFoot + 0.5f; }
                if (onSomeone) continue; left--; f.WebThreads[i] = SpinWeb(d, now);
            }
            if (missing.Count > 0) { f.ActAt = now; Sound("weaver_hum", f.Unit.X, f.Unit.Y, 0.8f); GameLog.Event("Strands creep back across the hall."); }
        }
        static void Snaps(float now)
        {
            int sparks = 0; Thread twang = null;
            foreach (var t in Threads)
            {
                if (t.Snapped || t.Kind == "residue" || t.Kind == "ghost" || t.StateAt(now) != "taut") continue;
                t.Snapped = true; if (t.Kind == "cord" || sparks >= 8) continue; sparks++;
                CombatFx.PxAt("weaver_hit2", Mathf.RoundToInt(t.Bx), Mathf.RoundToInt(t.By));
                twang = t;
                if (t.Kind == "loom" || t.Kind == "cradle") CombatFx.PxAt("weaver_hit2", Mathf.RoundToInt(t.Ax), Mathf.RoundToInt(t.Ay));
            }
            if (twang != null && now - _tautSoundAt > 0.15f) { _tautSoundAt = now; Sound("weaver_taut", twang.Bx, twang.By, 0.9f); }   // one twang per volley, not per thread
        }

        static void HitPlayers(List<Player> players, float now)
        {
            foreach (var t in Threads)
            {
                if (t.Kind == "residue") { Stick(t, players, now); continue; }
                if (t.Kind == "web" && t.Cuttable != null && now < t.TautAt) continue;
                if (t.Kind == "web" && t.Cuttable != null && now >= t.TautAt)                               // the web: touching a strand slows you, and hurts (not while diving; not while it is still being strung)
                {
                    foreach (var p in players)
                    {
                        if (Rt.Untouchable(p)) continue;
                        var (wx, wy) = Ballistics.Pos(p); if (SegDist(wx, wy, t.Ax, t.Ay, t.Bx, t.By) > t.Width + HalfFoot) continue;
                        Rt.Of(p).SlowUntil = Mathf.Max(Rt.Of(p).SlowUntil, now + 1.0f);
                        if (t.HitAt.TryGetValue(p, out var wat) && now - wat < TautGap * 1.5f) continue;
                        t.HitAt[p] = now; BrainBoss.Hurt(p, t.Damage, "You are caught in the web"); CombatFx.PxAt("weaver_hit2", p.X, p.Y);
                    }
                    continue;
                }
                if (t.Damage <= 0 || t.StateAt(now) != "taut") continue;
                foreach (var p in players)
                {
                    if (Rt.Untouchable(p)) continue;
                    if (t.HitAt.TryGetValue(p, out var at) && (t.Once || now - at < TautGap)) continue;
                    var (px, py) = Ballistics.Pos(p);
                    if (SegDist(px, py, t.Ax, t.Ay, t.Bx, t.By) > t.Width + HalfFoot) continue;
                    if (Threads.Any(o => o != t && o.HitAt.TryGetValue(p, out var oa) && now - oa < 0.15f && o.Kind == t.Kind)) { t.HitAt[p] = now; continue; }   // two lines of one net cross you at once: one hit
                    t.HitAt[p] = now;
                    BrainBoss.Hurt(p, t.Damage, t.Kind == "snare" ? "The loop closes on you" : "A taut thread cuts across you"); CombatFx.PxAt("weaver_hit2", p.X, p.Y);
                }
            }
        }

        /// <summary>2026-12-19 (review: guns had no say): a player's round that crosses a grey sticky leftover (residue) takes its one hit off, so it parts. Everything else needs a blade.</summary>
        public static bool CutByShot(ICombatant by, float ex, float ey)
        {
            if (Current == null || Current.Gone || !(by is Player) || Net.Client) return false;
            var (sx, sy) = Ballistics.Pos(by); float vx = ex - sx, vy = ey - sy, vl = Mathf.Max(0.01f, vx * vx + vy * vy), now = Time.time; bool any = false;
            foreach (var t in Threads)
            {
                if (t.Kind != "residue" || t.Cuttable == null || t.Cuttable.Cut || now >= t.GoneAt) continue;
                float len = Mathf.Sqrt((t.Bx - t.Ax) * (t.Bx - t.Ax) + (t.By - t.Ay) * (t.By - t.Ay)); int steps = Mathf.Max(1, Mathf.CeilToInt(len / 0.25f));
                for (int i = 0; i <= steps; i++)
                {
                    float x = Mathf.Lerp(t.Ax, t.Bx, i / (float)steps), y = Mathf.Lerp(t.Ay, t.By, i / (float)steps), u = Mathf.Clamp01(((x - sx) * vx + (y - sy) * vy) / vl), dx = sx + vx * u - x, dy = sy + vy * u - y;
                    if (dx * dx + dy * dy > 0.3f * 0.3f) continue;
                    if (--t.Cuttable.Hp <= 0) { t.Cuttable.Cut = true; Sound("weaver_snap", x, y, 0.7f); CombatFx.PxAt("weaver_cut", Mathf.RoundToInt(x), Mathf.RoundToInt(y)); }
                    any = true; break;
                }
            }
            return any;
        }

        /// <summary>Called by Melee.Swing for a player's swing: a cuttable thread with a point inside the swing's reach and arc loses one hit. Returns true if anything was hit.</summary>
        public static bool CutByMelee(ICombatant by, float px, float py, float dx, float dy, float reach, float arcDeg)
        {
            if (Current == null || Current.Gone || !(by is Player) || Net.Client) return false;     // the host resolves every cut
            bool any = false; float now = Time.time; var done = new HashSet<Group>();
            foreach (var t in Threads)
            {
                if (t.Cuttable == null || t.Cuttable.Cut || done.Contains(t.Cuttable) || t.StateAt(now) == "slack") continue;
                float len = Mathf.Sqrt((t.Bx - t.Ax) * (t.Bx - t.Ax) + (t.By - t.Ay) * (t.By - t.Ay)); int steps = Mathf.Max(1, Mathf.CeilToInt(len / 0.25f)); bool hit = false;
                for (int i = 0; i <= steps && !hit; i++)
                {
                    float x = Mathf.Lerp(t.Ax, t.Bx, i / (float)steps) - px, y = Mathf.Lerp(t.Ay, t.By, i / (float)steps) - py, d = Mathf.Sqrt(x * x + y * y);
                    if (d > reach + 0.3f) continue;
                    if (d < 0.4f || (x * dx + y * dy) / d >= Mathf.Cos(arcDeg * 0.5f * Mathf.Deg2Rad)) hit = true;
                }
                if (!hit) continue;
                done.Add(t.Cuttable); any = true;
                if (--t.Cuttable.Hp <= 0) { t.Cuttable.Cut = true; GameLog.Event("The thread parts."); Sound("weaver_snap", t.Ax, t.Ay); CombatFx.PxAt("weaver_cut", Mathf.RoundToInt(t.Ax), Mathf.RoundToInt(t.Ay)); }
                else CombatFx.PxAt("weaver_hit2", Mathf.RoundToInt((t.Ax + t.Bx) / 2f), Mathf.RoundToInt((t.Ay + t.By) / 2f));
            }
            return any;
        }
    }
}
