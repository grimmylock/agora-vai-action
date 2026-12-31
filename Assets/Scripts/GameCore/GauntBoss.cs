// The Elder Gaunt as a boss (Tier 3 beat 4 "The Door Under the Dock", STORY_GAUNT_LAB.md; Yan, 2026-11-19: "three phases is fine: it calls hordes at 75% and 40% ... and the arena has cover pillars" - boulders now).
// A module on the ordinary Elder Gaunt (Gaunt.ElderDef: the HP is not touched; the mutant AI walks it to you and claws). While this fight runs the Elder's own recurring call (Gaunt.Tick) is off and these moves replace it.
// 2026-12-22, the new fight (Yan: "get that elder gaunt brainstorm thread ... build a new gaunt fight using those"). Out for good (Yan, 12-21): ice, the scream that stuns, any blink across the arena.
//  Any phase, THE CALL (Yan, 2026-12-27, in place of the hordes and packs): mini-gaunts claw up (at most once a minute, none left alive); he walks to the middle and, until they die (20 s at most), throws long rakes and floor bursts.
//  Phase 1 (100-75 %): claw combos (2) + BONE RAKE (three fanned lanes of shards that burst up one after the other, a boulder stops them).
//  Phase 2 (75-40 %): combos of 3 whose claws leave an ECHO (a second swipe a second later where you stood) + the rake + BOULDER CHARGE (a marked lane at the farthest player; the first boulder in it bursts, and so does whoever hides behind).
//  At 40 %: the roar, a quarter faster.
//  Phase 3 (below 40 %): combos of 4 + the charge goes THROUGH every boulder until the cavern wall, where he crashes and kneels (CrashSeconds: the damage window) + the DOUBLE RING when you are close (inside, then outside).
//  A charge that meets a wall crashes in either phase. Death: the call cuts off - every mutant in the cavern is held for three seconds and then loses its target (it scatters).
// All of it is Hazards (blows count armour: HurtPhys; hounds are hit too), poses are cut from his own strips (ElderClips.Moves). Damage numbers are first guesses.
// Co-op: the host runs it. The marks ride the hazard snapshot, poses and facing Gaunt.NetPose, combos MutantAttack.NetState, broken boulders DoorAnim's tile log, bursts the px events, the bar reads the mirror (Shown). Rakes pick a random
//  player in sight, charges go for the farthest one, one more mini-gaunt for each extra living player.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class GauntBoss
    {
        public static Mutant Current;                       // the Elder while the fight is on (host)
        public const float SlamRadius = 3.8f, SlamNear = 4.5f;
        public const float RakeTele = 1.1f, RakeSeconds = 0.55f, RakeLen = 11f, RakeFan = 28f, RakeWidth = 0.8f, RakeFar = 13f, RakeNear = 4f, RakeLock = 0.6f;      // (28 degrees and never under 4 tiles: there is always a gap a body fits in)
        public const float ChargeTele = 1.1f, ChargeSpeed = 15f, ChargeWidth = 1.8f, ChargeNear = 4f, ChargeMax = 45f, ChargePast = 3f, RockBurst = 1.9f, CrashSeconds = 1.8f, SmashSeconds = 0.8f;
        public const float PoundTele = 1.2f, RingGap = 0.8f, RingWidth = 2.6f, EchoDelay = 1f, EchoRadius = 1.2f, EchoReach = 2.6f, BurrowTele = 1.3f, BurrowRadius = 1.6f;
        public const int SlamDamage = 200, RingDamage = 140, RakeDamage = 150, EchoDamage = 130, ChargeDamage = 280, BurstDamage = 120, BurrowDamage = 90;
        // the call: tune here. First one FirstCall s into the fight, then at most one a CallEvery s and only with no mini left alive; he holds the middle until they die, CallHold s at most
        public const float FirstCall = 30f, CallEvery = 60f, CallHold = 20f, CallBreath = 1.2f, CallRakeLen = 20f, MiniHitShare = 0.5f;
        public const int MiniHp = 1000, MiniSolo = 2, MiniPerExtra = 1;
        static int _phase; static float _next, _nextRake, _nextCharge, _nextSlam, _moveEnd;
        static readonly List<Player> _st = new List<Player>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { if (_charge != null && _charge.Running) Rt.ReleaseSlide(Current); Current = null; _phase = 0; _charge = null; _calling = false; _moveEnd = 0f; Minis.Clear(); }

        public static bool Owns(Mutant m) => m != null && m == Current;
        public static int Phase => _phase;
        public static float Fraction => FractionOf(Current);
        public static float FractionOf(Mutant m) => m == null ? 0f : Mathf.Clamp01(m.Hp / (float)Mathf.Max(1, m.MaxHp));
        /// <summary>The Elder whose bar shows: the host's fight, or on a client the mirror of it (aggroed: he is not while the door scene plays).</summary>
        public static Mutant Shown { get { if (Current != null || !Net.Client) return Current; foreach (var u in EncounterState.Enemies) if (u is Mutant m && Gaunt.IsElder(m) && m.IsAlive() && m.IsAggroed) return m; return null; } }
        public static int PhaseOf(Mutant m) => Owns(m) ? _phase : FractionOf(m) <= 0.40f ? 2 : FractionOf(m) <= 0.75f ? 1 : 0;

        /// <summary>Seconds until the next marked blow of the Elder's own (rake, charge, both rings, an echo) for the beat counter; red: step out or dive, no parry.</summary>
        public static bool NextBeat(out float inSec)
        {
            inSec = float.MaxValue; if (Current == null) return false; float now = Time.time;
            foreach (var h in Hazards.All) if (h.Owner == Current && !h.Harmless && h.Kind != "burrow" && h.TautAt >= now) inSec = Mathf.Min(inSec, h.TautAt - now);
            return inSec < float.MaxValue;
        }
        /// <summary>Degrees the drawing tips, back (+) as he winds up and forward (-) into the hit (host and client: it reads the pose). The times are the ones in ElderClips.Moves.</summary>
        public static float Lean(Mutant m)
        {
            if (!Gaunt.IsElder(m)) return 0f; var pose = Gaunt.Pose(m); if (pose == null) return 0f; float t = Gaunt.PoseMs(m);
            switch (pose)
            {
                case "run": return -14f;
                case "rake": return t < 1100f ? 7f * Mathf.Clamp01(t / 700f) : t < 1320f ? -10f : 0f;
                case "crouch": return 6f * Mathf.Clamp01(t / 600f);
                case "pound": case "press": return t >= 1200f && t < 1380f || t >= 2000f && t < 2200f ? -8f : t >= 540f && t < 1140f || t >= 1500f && t < 1940f ? 5f : 0f;
                case "crash": return t < 220f ? -16f : t < 1290f ? -6f : 0f;
                case "smash": return t < 240f ? -10f : 0f;
                default: return 0f;
            }
        }
        public static bool Enraged(Mutant m) => Owns(m) && _phase >= 2;
        /// <summary>Down on one knee after running into the wall.</summary>
        public static bool Crashed => Current != null && Gaunt.Pose(Current) == "crash";

        /// <summary>Which combo the Elder plays next to you: 2 hits, then 3 below 75 % health, then 4 (claw, claw, lunge, slam) below 40 %.</summary>
        public static string ComboKind(Mutant m) => !Owns(m) ? "combo2" : _phase >= 2 ? "combo4" : _phase == 1 ? "combo3" : "combo2";
        public static void SlamAt(Mutant e) => Slam(e);

        public static void Begin(Mutant elder)
        {
            if (Current == elder) return;
            Reset(); Current = elder; float now = Time.time, up = ElderClips.Seconds("rise");
            _next = now + up + 1f; _nextRake = 0f; _nextCharge = 0f; _nextSlam = now + 9f; _nextCall = now + FirstCall;
            var a = (TerrainMap.Landmarks ?? new List<LandmarkInstance>()).FirstOrDefault(l => l.Name == Tier3Annex.Arena); _mid = TerrainMap.FindNearestEnterable(a?.X ?? elder.X, a?.Y ?? elder.Y);
            Gaunt.ForcePose(elder, "rise", up); RtAi.Hold(elder, up);       // it stands up from its bone pile
        }

        public static void Tick(float dt)
        {
            var e = Current; if (e == null) return;
            if (Net.Mode == Net.Role.Client) return;
            if (!e.IsAlive()) { OnDeath(e); return; }
            float now = Time.time; float hpf = Fraction; var target = Rt.TargetOf(e, Player.Current);
            if (_charge != null) TickCharge(e, now);
            if (_charge == null && now >= _moveEnd && !MutantAttack.Playing(e))   // a phase waits for the move (or claw combo) in progress
            {
                if (_phase < 1 && hpf <= 0.75f) _phase = 1;
                else if (_phase < 2 && hpf <= 0.40f) { _phase = 2; Gaunt.Haste(e, 99999f, 1.25f, target); Gaunt.ForcePose(e, "roar", ElderClips.Seconds("roar")); GameLog.Event("The Elder throws back its head. Something in it breaks. It is faster now: it is going to hunt."); }
            }
            Minis.RemoveAll(m => !m.IsAlive());
            if (_calling && (Minis.Count == 0 && now >= _nextBlast || now >= _callUntil)) { _calling = false; _next = Mathf.Max(_next, now + 0.6f); }
            if (!_calling && Minis.Count == 0 && now >= _nextCall && _charge == null && now >= _moveEnd && !Gaunt.Busy(e) && !MutantAttack.Playing(e)) Call(e, now);
            if (_calling)
            {   // from the middle (or, if he cannot get there in 6 s, from where he is)
                if (now >= _nextBlast && now >= _moveEnd && !Gaunt.Busy(e) && !MutantAttack.Playing(e) && !e.StatusEffects.Prone && ((e.X, e.Y) == _mid || now >= _callUntil - CallHold + 6f)) { Blast(e, now); _nextBlast = _moveEnd + CallBreath; }
                return;
            }
            if (_charge != null || now < _next || now < _moveEnd || Gaunt.Busy(e) || MutantAttack.Playing(e) || e.StatusEffects.Prone) return;     // one thing at a time: never inside a claw combo
            Hazards.Standing(_st); if (_st.Count == 0) return;
            if (_phase >= 2 && now >= _nextSlam && _st.Any(p => CombatantUtil.Distance(e, p) <= SlamNear)) { DoubleRing(e, now); return; }
            if (_phase >= 1 && now >= _nextCharge)
            {
                var far = Farthest(e); if (CombatantUtil.Distance(e, far) >= ChargeNear) { StartCharge(e, far, now); return; }
            }
            if (_phase < 2 && now >= _nextRake)
            {
                for (int k = _st.Count - 1; k >= 0; k--) { int d = CombatantUtil.Distance(e, _st[k]); if (d < RakeNear || d > RakeFar || !Sees(e, _st[k])) _st.RemoveAt(k); }
                if (_st.Count > 0) Rake(e, _st[_st.Count == 1 ? 0 : Random.Range(0, _st.Count)], now);
            }
        }

        static bool Sees(Mutant e, Player p) => GameServices.Grid == null || GameServices.Grid.CheckLineOfSight(e.X, e.Y, p.X, p.Y);
        static Player Farthest(Mutant e) { Player far = null; foreach (var p in _st) if (far == null || CombatantUtil.Distance(e, p) > CombatantUtil.Distance(e, far)) far = p; return far; }
        static void Done(float now, float seconds, float breath) { _moveEnd = now + seconds; _next = _moveEnd + breath; }
        static System.Action<Hazard, Player> Blow(int dmg, float down, string say) => (h, p) => { Hazards.HurtPhys(p, dmg, say); if (down > 0f) Rt.Knockdown(p, down); };
        static bool Rock(int x, int y) => TerrainMap.GetTile(x, y) is TerrainTile t && t.Type == TileType.HardCover && t.Look == "rock";
        static float AngleTo(Mutant e, Player p) { var (ex, ey) = Ballistics.Pos(e); var (px, py) = Ballistics.Pos(p); return Mathf.Atan2(py - ey, px - ex); }

        /// <summary>How far a line from (x, y) runs before something stops it (`max` at most). `rocks`: boulders do not stop it. Out: whether it was stopped, and the tile that did.</summary>
        static float Reach(float x, float y, float ang, float max, bool rocks, out bool stopped, out int bx, out int by)
        {
            float cx = Mathf.Cos(ang), cy = Mathf.Sin(ang); stopped = false; bx = by = 0;
            for (float d = 0f; d <= max; d += 0.1f)
            {
                int tx = Mathf.FloorToInt(x + cx * d), ty = Mathf.FloorToInt(y + cy * d);
                if (TerrainMap.CanEnterTile(tx, ty) && (rocks || TerrainMap.GetTile(tx, ty).Type != TileType.HardCover)) continue;      // (CanEnterTile lets cover through: it is what a walker may vault)
                stopped = true; bx = tx; by = ty; return Mathf.Max(0f, d - 0.1f);
            }
            return max;
        }

        // ---------------------------------------------------------------- Bone Rake: he drags a claw through the ground; three lanes of shards burst outward from it
        static void Rake(Mutant e, Player t, float now, float reach = RakeLen)
        {
            float ang = AngleTo(e, t);
            for (int k = -1; k <= 1; k++)
            {
                int side = k; var z = Hazards.Add(HazardShape.Line, "rake", "bone", now, RakeTele, RakeSeconds, RakeDamage, e); z.Width = RakeWidth; z.Once = true; z.Sweep = 1.2f; z.Hit = Blow(RakeDamage, 0f, "Bone shards tear through you");
                z.Upd = (h, n) =>
                {
                    if (n >= h.TautAt - RakeLock && n > h.Born) return;                         // it stops following you before it goes off
                    if (side == -1 && t.IsAlive()) ang = AngleTo(e, t);
                    float a = ang + side * RakeFan * Mathf.Deg2Rad; var (ex, ey) = Ballistics.Pos(e); float len = Reach(ex, ey, a, reach, false, out _, out _, out _);      // a boulder or a wall stops the shards
                    h.Ax = ex; h.Ay = ey; h.Bx = ex + Mathf.Cos(a) * len; h.By = ey + Mathf.Sin(a) * len;
                };
                z.Upd(z, now);
            }
            Gaunt.ForcePose(e, "rake", ElderClips.Seconds("rake"), t.X < e.X); Done(now, ElderClips.Seconds("rake"), 0.8f); _nextRake = now + (_phase == 0 ? 6f : 9f);
            CombatFx.SoundAt("claw", e.X, e.Y, 0.8f, 1f);
        }

        // ---------------------------------------------------------------- the charge: he really runs the lane (tile, offset, hit shape and drawing together), nobody is moved to its end
        class Charge { public Hazard Lane, Burst; public bool Running, Wall, Rock; public int Rx, Ry; public float Dx, Dy; }
        static Charge _charge;
        static void StartCharge(Mutant e, Player t, float now)
        {
            bool through = _phase >= 2; var c = _charge = new Charge(); float ang = AngleTo(e, t);
            var z = c.Lane = Hazards.Add(HazardShape.Line, "charge", "bone", now, ChargeTele, 1f, ChargeDamage, e); z.Width = ChargeWidth; z.Once = true; z.Sweep = 1.4f; z.Hit = Blow(ChargeDamage, 0.8f, "The Elder runs you down");
            z.Upd = (h, n) =>
            {
                if (n >= h.TautAt - Hazards.AimLock && n > h.Born) return;
                if (t.IsAlive()) ang = AngleTo(e, t);
                var (ex, ey) = Ballistics.Pos(e); var (px, py) = Ballistics.Pos(t); float dist = Mathf.Sqrt((px - ex) * (px - ex) + (py - ey) * (py - ey));
                float len = Reach(ex, ey, ang, through ? ChargeMax : dist + ChargePast, through, out bool stopped, out c.Rx, out c.Ry);
                c.Rock = stopped && Rock(c.Rx, c.Ry); c.Wall = stopped && !c.Rock; c.Dx = Mathf.Cos(ang); c.Dy = Mathf.Sin(ang);
                h.Ax = ex; h.Ay = ey; h.Bx = ex + c.Dx * len; h.By = ey + c.Dy * len; h.SlackAt = h.TautAt + Mathf.Max(0.1f, len / ChargeSpeed); h.GoneAt = h.SlackAt + Hazards.Recovery;
            };
            z.Upd(z, now);
            if (!through)                                                    // the boulder it would hit: whoever leans on it is caught by the pieces
            {
                var b = c.Burst = Hazards.Add(HazardShape.Disc, "burrow", "bone", now, ChargeTele, 0.25f, BurstDamage, e); b.Once = true; b.Hit = Blow(BurstDamage, 0.4f, "The boulder bursts over you");
                b.Upd = (h, n) => { h.R = c.Rock ? RockBurst : 0f; h.Ax = c.Rx + 0.5f; h.Ay = c.Ry + 0.5f; if (!c.Rock) { h.Damage = 0; h.Hit = null; } else if (h.Hit == null) { h.Damage = BurstDamage; h.Hit = Blow(BurstDamage, 0.4f, "The boulder bursts over you"); } h.TautAt = z.SlackAt; h.SlackAt = h.TautAt + 0.25f; h.GoneAt = h.SlackAt + Hazards.Recovery; };
                b.Upd(b, now);
            }
            Gaunt.ForcePose(e, "crouch", ChargeTele + 0.2f, t.X < e.X); _nextCharge = now + (through ? 13f : 10f); _next = float.MaxValue;
            GameLog.Event(through ? "The Elder drops low. It is going to run straight through everything." : "The Elder drops low and stares at the rock you are behind.");
        }
        // 2026-12-25: into a wall his feet stop short of the lane's end, or the rock cuts off his head (the drawing reaches ~2 tiles ahead of his feet; going north the wall is behind the drawing, so less is needed). The lane, its hits and its timing are unchanged.
        public const float CrashStandSide = 2.5f, CrashStandUp = 1.5f, CrashStandDown = 1f;
        static float BodyAt(Charge c, Hazard z, float front)
        {
            if (!c.Wall) return front;
            float len = Mathf.Sqrt((z.Bx - z.Ax) * (z.Bx - z.Ax) + (z.By - z.Ay) * (z.By - z.Ay)); if (len < 0.01f) return 0f;
            float stand = CrashStandSide * Mathf.Abs(c.Dx) + (c.Dy < 0f ? CrashStandUp : CrashStandDown) * Mathf.Abs(c.Dy);
            return front * Mathf.Max(0f, len - stand) / len;
        }
        static void TickCharge(Mutant e, float now)
        {
            var c = _charge; var z = c.Lane; if (now < z.TautAt) return;
            if (!c.Running) { c.Running = true; Gaunt.ForcePose(e, "run", z.SlackAt - now + 0.2f, c.Dx < 0f); CombatFx.SoundAt("gaunt_scream", e.X, e.Y, 0.6f, 1.2f); }
            float d = z.FrontAt(now), body = BodyAt(c, z, d), x = z.Ax + c.Dx * body, y = z.Ay + c.Dy * body;
            for (float k = Mathf.Max(0f, d - 3f); k <= d + 0.6f; k += 0.2f) { int rx = Mathf.FloorToInt(z.Ax + c.Dx * k), ry = Mathf.FloorToInt(z.Ay + c.Dy * k); if (Rock(rx, ry) && !(c.Rock && now < z.SlackAt)) Break(rx, ry); }     // through them (phase 3)
            e.X = Mathf.FloorToInt(x); e.Y = Mathf.FloorToInt(y); Rt.SetOffset(e, x - e.X - 0.5f, y - e.Y - 0.5f); Rt.SetSlide(e, 0f, 0f);
            if (now < z.SlackAt) return;
            Rt.ReleaseSlide(e); _charge = null; if (c.Rock) Break(c.Rx, c.Ry);
            string pose = c.Wall ? "crash" : "smash"; float s = c.Wall ? CrashSeconds : SmashSeconds; Gaunt.ForcePose(e, pose, s, c.Dx < 0f); Done(now, s, 0.6f);
            if (c.Wall) { CombatFx.PxAt("gaunt_rock", Mathf.FloorToInt(z.Bx + c.Dx * 0.6f), Mathf.FloorToInt(z.By + c.Dy * 0.6f)); Shake(0.3f); GameLog.Event("The Elder runs into the cavern wall and drops to one knee. Now."); }
            Boom(e.X, e.Y, 0.5f);
        }
        static void Break(int x, int y) { if (!Rock(x, y)) return; TerrainMap.SetTileType(x, y, TileType.Difficult, "rubble"); CombatFx.PxAt("gaunt_rock", x, y); Boom(x, y, 0.4f); }

        // ---------------------------------------------------------------- the double ring: get out, then get back in (or dive)
        static void DoubleRing(Mutant e, float now)
        {
            var (ex, ey) = Ballistics.Pos(e);
            var a = Hazards.Add(HazardShape.Disc, "disc", "bone", now, PoundTele, 0.2f, SlamDamage, e); a.R = SlamRadius; a.Hit = Blow(SlamDamage, 0.6f, "The slam catches you");
            var b = Hazards.Add(HazardShape.Ring, "ring", "bone", now, PoundTele + RingGap, 0.2f, RingDamage, e); b.R = SlamRadius + RingWidth * 0.5f; b.Width = RingWidth; b.Hit = Blow(RingDamage, 0.5f, "The second ring catches you");
            foreach (var z in new[] { a, b }) { z.Ax = ex; z.Ay = ey; z.Sight = true; z.Once = true; bool boom = false; z.Upd = (h, n) => { if (!boom && n >= h.TautAt) { boom = true; if (h.Shape == HazardShape.Ring) Debris(h.Ax, h.Ay, h.R); Pound(e); } }; }
            Gaunt.ForcePose(e, "pound", ElderClips.Seconds("pound")); Done(now, ElderClips.Seconds("pound"), 0.6f); _nextSlam = now + 9f;
            GameLog.Event("The Elder raises both fists over its head.");
        }
        // the second ring lands out there, not under him: rock bursts round it (before Pound, so a full snapshot drops these first and keeps its sound and shake)
        static void Debris(float ax, float ay, float r)
        {
            for (int i = 0; i < 5; i++) { float a = i * Mathf.PI * 2f / 5f + 0.4f; int x = Mathf.FloorToInt(ax + Mathf.Cos(a) * r), y = Mathf.FloorToInt(ay + Mathf.Sin(a) * r); if (TerrainMap.CanEnterTile(x, y)) CombatFx.PxAt("gaunt_rock", x, y); }
        }
        static void Shake(float amp) { foreach (var q in Player.All) { var fx = CombatFx.Push("camshake", q, null); fx.Seconds = amp; fx.Now = true; } }
        static void Pound(Mutant e) { CombatFx.PxAt("gaunt_pound", e.X, e.Y); Shake(0.2f); Boom(e.X, e.Y, 0.5f); }
        /// <summary>Today's bang; the live Elder has the sound of what he does instead (LiveElder.Floor.cs).</summary>
        static void Boom(int x, int y, float loud) { if (!LiveElder.On) CombatFx.SoundAt("explosion", x, y, loud, 1f); else CombatFx.SoundAt("hz_slam_rock", x, y, loud * 1.4f, 0.9f); }
        /// <summary>The 4-hit combo's own last blow (MutantAttack): one ring, the size of the first; ComboMarks lays the marker for it ahead of the blow.</summary>
        static void Slam(Mutant e)
        {
            Pound(e);
            foreach (var p in Player.All.Where(p => p.IsAlive()))
            {
                if (!Reaches(e, p, SlamRadius) || Rt.Untouchable(p)) continue;
                Hazards.HurtPhys(p, SlamDamage, "The slam catches you"); Rt.Knockdown(p, 0.6f);
            }
        }

        // ---------------------------------------------------------------- the call (Yan, 2026-12-27): no hordes, no Prowlers: mini-gaunts, and while they live he holds the middle and strikes from there
        static bool _calling; static float _callUntil, _nextCall, _nextBlast; static bool _blastTurn; static (int x, int y) _mid;
        public static readonly List<Mutant> Minis = new List<Mutant>();
        public static bool Calling => _calling;
        public static (int x, int y) Middle => _mid;
        public static bool IsMini(Mutant m) => Current != null && Minis.Contains(m);
        /// <summary>The spot the Elder walks to and holds while his call lasts (RtAi.TickMutant), or null.</summary>
        public static (int x, int y)? Rally(Mutant m) => _calling && m == Current ? _mid : ((int x, int y)?)null;

        static void Call(Mutant e, float now)
        {
            _calling = true; _nextCall = now + CallEvery; _callUntil = now + CallHold; _blastTurn = false;
            float up = ElderClips.Seconds("scream"); _nextBlast = now + up; Gaunt.ForcePose(e, "scream", up); Done(now, up, 0f);       // the clip with the pointing arm (no stun, no cone)
            int n = MiniSolo + MiniPerExtra * (CoopScale.Living - 1); Hazards.Standing(_st);
            var def = GameData.MutantDatabase.Get("tier3", Gaunt.Name);
            for (int k = 0; k < 200 && Minis.Count < n; k++)
            {
                float a = k * 2.399f, r = 3f + k % 5; int x = _mid.x + Mathf.RoundToInt(Mathf.Cos(a) * r), y = _mid.y + Mathf.RoundToInt(Mathf.Sin(a) * r);
                if (!TerrainMap.CanEnterTile(x, y) || TerrainMap.UnitAt(x, y, null) != null || k < 150 && _st.Any(p => CombatantUtil.Distance(p, x, y) < 5)) continue;
                var m = Tier3Annex.Make("tier3:" + Gaunt.Name, x, y); m.MaxHp = MiniHp; m.Hp = MiniHp; m.IsAggroed = true; EncounterState.Enemies.Add(m); Minis.Add(m); Gaunt.Rise(m);       // it claws its way up: you see it before it can act
            }
            GameLog.Event("The Elder points at the floor. Small ones claw their way up, and it walks to the middle of the cavern.");
            CombatFx.SoundAt("gaunt_scream", e.X, e.Y, 0.8f, 1f);
        }

        /// <summary>What he throws from the middle: a long rake at someone he can see, then the floor splitting under everyone, in turn.</summary>
        static void Blast(Mutant e, float now)
        {
            Hazards.Standing(_st); if (_st.Count == 0) return;
            if (now >= _nextSlam && _st.Any(p => CombatantUtil.Distance(e, p) <= SlamNear)) { DoubleRing(e, now); return; }
            _blastTurn = !_blastTurn;
            if (_blastTurn)
            {
                for (int k = _st.Count - 1; k >= 0; k--) if (CombatantUtil.Distance(e, _st[k]) < RakeNear || !Sees(e, _st[k])) _st.RemoveAt(k);
                if (_st.Count > 0) { Rake(e, _st[_st.Count == 1 ? 0 : Random.Range(0, _st.Count)], now, CallRakeLen); return; }
                Hazards.Standing(_st);
            }
            foreach (var p in _st)
            {
                var (px, py) = Ballistics.Pos(p); var z = Hazards.Add(HazardShape.Disc, "burrow", "bone", now, BurrowTele, 0.25f, BurrowDamage, e); z.R = BurrowRadius; z.Ax = px; z.Ay = py; z.Once = true; z.Hit = Blow(BurrowDamage, 0.4f, "The ground bursts open under you");
                bool boom = false; z.Upd = (h, n) => { if (!boom && n >= h.TautAt) { boom = true; CombatFx.PxAt("gaunt_rock", Mathf.FloorToInt(h.Ax), Mathf.FloorToInt(h.Ay)); Boom(Mathf.FloorToInt(h.Ax), Mathf.FloorToInt(h.Ay), 0.4f); } };
            }
            Gaunt.ForcePose(e, "press", ElderClips.Seconds("press")); Done(now, ElderClips.Seconds("press"), 0f);          // (2026-12-31: a pose of its own; today's sprite still shows the pound's pictures for it)
        }

        // 2026-12-11 (combo blows had no floor mark): the Elder's claws hit inside a disc of ClawReach round it, the combo's slam inside SlamRadius, and ComboMarks draws exactly those discs (bone, harmless: the blow itself
        // still comes from MutantAttack.ComboHit at the clip's contact time) so the mark is the hit area. Host-made, drawn on clients through the hazard snapshot.
        public const float ClawReach = 1.5f, ComboLead = 0.2f, ClawTele = 0.7f, SlamTele = 0.9f;
        static bool Reaches(Mutant e, Player p, float reach) { var (ex, ey) = Ballistics.Pos(e); var (px, py) = Ballistics.Pos(p); float dx = px - ex, dy = py - ey, r = reach + Hazards.HalfFoot; return dx * dx + dy * dy <= r * r; }
        /// <summary>Every standing player inside the claw disc (co-op: all of them, not only its target).</summary>
        public static void Claw(Mutant e, System.Action<Player> hit) { Echo(e); foreach (var p in Player.All.ToArray()) if (p != null && p.IsAlive() && !Body.Down(p) && !Rt.Untouchable(p) && Reaches(e, p, ClawReach)) hit(p); }
        /// <summary>Phase 2: every claw is followed a second later by its echo, at the spot where the nearest player stood when it landed (never farther than the arm: EchoReach). It teaches you not to stop where you just dodged to.</summary>
        static void Echo(Mutant e)
        {
            if (!Owns(e) || _phase != 1 || Net.Mode == Net.Role.Client) return; var (ex, ey) = Ballistics.Pos(e); float best = 16f, tx = 0f, ty = 0f;
            foreach (var p in Hazards.Standing(_st)) { var (px, py) = Ballistics.Pos(p); float d2 = (px - ex) * (px - ex) + (py - ey) * (py - ey); if (d2 < best) { best = d2; tx = px - ex; ty = py - ey; } }
            if (best >= 16f) return; float d = Mathf.Sqrt(best), k = d > EchoReach ? EchoReach / d : 1f;
            var z = Hazards.Add(HazardShape.Disc, "echo", "bone", Time.time, EchoDelay, 0.15f, EchoDamage, e); z.R = EchoRadius; z.Ax = ex + tx * k; z.Ay = ey + ty * k; z.Once = true; z.Hit = Blow(EchoDamage, 0f, "The claw's echo rakes you");
        }
        /// <summary>Called every frame of a combo: puts the next blow's disc down `ClawTele` / `SlamTele` seconds ahead of its contact (the first at once: the combo starts ComboLead early).</summary>
        public static void ComboMarks(Mutant e, float start, int[] contacts, bool slamLast, ref int made, float now)
        {
            while (made < contacts.Length)
            {
                bool slam = slamLast && made == contacts.Length - 1; float at = start + contacts[made] / 1000f, tele = slam ? SlamTele : ClawTele;
                if (made > 0 && now < at - tele) return;
                var z = Hazards.Add(HazardShape.Disc, "disc", "bone", now, at - now, 0.2f, 0, e); z.R = slam ? SlamRadius : ClawReach; z.Sight = true;
                z.Upd = (h, n) => { var (ex, ey) = Ballistics.Pos(e); h.Ax = ex; h.Ay = ey; }; z.Upd(z, now); made++;
            }
        }

        /// <summary>The call cuts off for good: every mutant in the cavern is held for three seconds and then loses its target.</summary>
        static void OnDeath(Mutant e)
        {
            Reset(); Hazards.ClearOwner(e);
            int n = 0;
            foreach (var m in EncounterState.Enemies.OfType<Mutant>().Where(m => !(m is HumanEnemy) && m != e && m.IsAlive())) { RtAi.Hold(m, 3f); RtAi.Pin(m, 3f); m.IsAggroed = false; n++; }
            if (n > 0) GameLog.Event("The scream cuts off mid-breath. Everything it was driving drops, shudders, and scatters into the dark.");
        }
    }
}
