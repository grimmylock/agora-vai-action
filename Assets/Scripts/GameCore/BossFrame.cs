// THE BOSS FRAME (2026-12-15, boss remake step 1: BRIEF_BULLET_KIT.md, BOSS_REMAKE_ASSESSMENT_2026-12-15.md section 5 D).
// The brain's director (BrainBoss.Tick/Pick/Refill/Fits/Gap/OnDamaged) made reusable, for every remade mutant boss. BrainBoss.cs is untouched.
//  - rooted: put back on its spot every frame; it relocates only by a hop between authored Anchors, with a tell (HopOut), then it lands (HopIn)
//  - a shuffled bag that grows with each phase (BagByPhase[phase] is added on each refill from that phase on): every move once before any repeats
//  - Gap between volleys shrinks per phase; two moves at once from TwinFrom, never two Heavy ones
//  - cracks at 75/50/25 %: hit-stop, eyes-shut wind-up (PulseWind), then the cover pulse (a BulletKit Pulse event, so clients wear the same cover)
//  - no Open windows, no damage gating: it can always be shot. At 1 HP it holds (Drained) and OnDrained runs the boss's own ending
// The boss supplies Act (what a move does on release: call Emit, then Done or Again) and its tells (Wind, Heavy). Host only; clients see a mirror
// (IsMirror) the snapshot fills (NetWorld.WriteBullets: phase, winding, hop, drained, the move) so the art can show the tells.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public sealed class BossFrame
    {
        public static BossFrame Current;                          // one rooted boss fight at a time

        public sealed class Move { public Player Target; public string Kind; public float WindUntil, DoneAt, A; public int Count, Dir; public bool Finished; }

        public Mutant Unit; public int MaxHp; public byte Look; public float EmitDy = -1f, EmitDx;   // where bullets come from: the unit's spot + EmitDy (tile space, y down) and EmitDx tiles toward where it faces
        public byte CoverWear = BulletKit.PulseCover; public System.Func<BossFrame, int> PickAnchor;   // a boss may wear cover faster, and choose where it hops
        public bool FaceLeft, FaceTarget, RotateTargets, Swivel; int _rot;                          // a side-on boss (art drawn facing right): FaceTarget turns it to its target when a volley begins, never mid-move; the mirror gets FaceLeft from the snapshot
        public int Phase; public bool Started, Drained, IsMirror;
        public float Next, PulseAt = -1f, HopUntil = -1f, LandUntil = -1f, WakeReach = 9f;
        public int HomeX, HomeY, At = -1;
        public (int x, int y)[] Anchors;
        public string[][] BagByPhase = { new string[0] };
        public float GapBase = 2.2f, GapStep = 0.3f, PulseWind = 1.1f, HopOut = 0.7f, HopIn = 0.5f; public int TwinFrom = 2;
        public System.Func<string, bool> Heavy = k => k == "laser" || k == "hop";
        public System.Func<string, bool> Solo = k => k == "hop";   // goes alone (never twinned): a hop, the Orderly's rail saw (it moves him)
        public System.Func<string, float> Wind = k => 0.65f;
        public System.Action<BossFrame, Move, Player, float> Act;
        public System.Action<BossFrame, Move, Player> Telegraph;      // host: a move has just begun its wind-up (a boss that marks the floor for it does it here)
        public System.Action<BossFrame> OnDrained, OnStart;
        public System.Func<BossFrame, Player, float, bool> Roam;      // opt-in walking (the Orderly): called every frame while no move is on; it walks the unit and returns true once it is in position to attack. Null = rooted
        public bool Moving, MMoving;                                  // walking now (the picture shows it; the mirror gets it from the snapshot)
        public bool MovingNow => IsMirror ? MMoving : Moving;
        public readonly List<Move> Moves = new List<Move>();
        public readonly List<string> Bag = new List<string>();
        static readonly List<Player> _buf = new List<Player>();

        // mirror state (clients); the host computes it
        public bool MWinding; public string MDoing = "";
        public bool Winding => IsMirror ? MWinding : !Drained && (PulseAt >= 0f || HopUntil >= 0f || AnyWinding());
        public string Doing => IsMirror ? MDoing : Moves.Count > 0 ? Moves[0].Kind : "";
        public bool HoppingOut => HopUntil >= 0f; public bool Landing => LandUntil >= 0f;
        bool AnyWinding() { float now = Time.time; for (int i = 0; i < Moves.Count; i++) if (now < Moves[i].WindUntil) return true; return false; }

        /// <summary>How fast a walking frame boss's body is drawn catching up with its tile steps (0 = the usual mutant speed): Rt.Glide, host and client mirror alike.</summary>
        public static float SpeedOf(ICombatant u) => Current != null && Current.Unit == u && u is Mutant m && m.Db == OrderlyFrame.Def ? (Current.Phase >= 2 ? OrderlyFrame.RunSpeed : OrderlyFrame.WalkSpeed) : 0f;

        public static BossFrame Begin(Mutant unit, int maxHp)
        {
            BulletKit.Reset(); Hazards.Reset();
            return Current = new BossFrame { Unit = unit, MaxHp = maxHp, HomeX = unit.X, HomeY = unit.Y };
        }
        public static void Reset() { Current = null; }
        /// <summary>Is this unit a frame boss's body (host or client mirror)? The one place the world's walkers, AI and sprites ask, as for BrainBoss.Is.</summary>
        public static bool Is(ICombatant u) => u != null && Current != null && Current.Unit == u;

        public (float x, float y) Emitter() { var (x, y) = Ballistics.Pos(Unit); return (x + (FaceLeft ? -EmitDx : EmitDx), y + EmitDy); }
        /// <summary>The art key of a frame boss's body (host or mirror): the view scales it by this.</summary>
        public static string ArtKeyOf(ICombatant u) => !Is(u) ? null : ((Mutant)u).Db == MotherHollow.Def ? MotherHollow.ArtKey : ((Mutant)u).Db == OrderlyFrame.Def ? OrderlyFrame.ArtKey : SpecimenGrown.ArtKey;
        int PhaseOf(int hp) => hp > MaxHp * 3 / 4 ? 0 : hp > MaxHp / 2 ? 1 : hp > MaxHp / 4 ? 2 : 3;
        float Gap => GapBase - GapStep * Phase;

        // ---------------- damage (Boss.OnDamaged) ----------------

        public static void OnDamaged(ICombatant u)
        {
            var f = Current; if (f == null || f.IsMirror || f.Unit != u) return;
            f.Unit.IsAggroed = true; if (!f.Started) f.Start();
            if (f.Drained) { u.Hp = System.Math.Max(1, u.Hp); return; }
            if (u.Hp <= 1) { u.Hp = 1; f.Drained = true; f.Moves.Clear(); f.PulseAt = f.HopUntil = f.LandUntil = -1f; BulletKit.Reset(); Hazards.Reset(); Boss.HitStop(0.4f); f.OnDrained?.Invoke(f); return; }
            int ph = f.PhaseOf(u.Hp); if (ph <= f.Phase) return;
            f.Phase = ph; f.Moves.Clear(); f.Bag.Clear(); f.PulseAt = Time.time + f.PulseWind;
            Boss.HitStop(0.25f); CombatFx.Push("stagger", u, null, null).Now = true;
        }

        void Start() { Started = true; Next = Time.time + 1.2f; Unit.IsAggroed = true; EncounterState.InCombat = true; OnStart?.Invoke(this); }

        // ---------------- the loop (host, Rt.WorldTick) ----------------

        public static void Tick(float dt)
        {
            var f = Current; if (f == null || f.IsMirror || Net.Client) return;
            if (!EncounterState.Enemies.Contains(f.Unit)) { Current = null; return; }
            float now = Time.time; var players = Hazards.Standing(_buf);
            if (!f.Started)
            {
                bool near = false; for (int i = 0; i < players.Count; i++) near |= CombatantUtil.Distance(players[i], f.Unit) <= f.WakeReach;
                if (near) f.Start(); else return;
            }
            if (f.Drained) return;
            if (f.HopUntil >= 0f) { if (now < f.HopUntil) return; f.Land(now); }
            if (f.Roam != null) { f.HomeX = f.Unit.X; f.HomeY = f.Unit.Y; }                       // a walker: its spot is wherever it stands (it stands still while a move is on)
            else if (f.Unit.X != f.HomeX || f.Unit.Y != f.HomeY) { f.Unit.X = f.HomeX; f.Unit.Y = f.HomeY; }   // rooted: nothing walks it off its spot
            if (f.LandUntil >= 0f) { if (now < f.LandUntil) return; f.LandUntil = -1f; }
            if (f.PulseAt >= 0f)
            {
                if (now < f.PulseAt) return;
                f.PulseAt = -1f; f.Next = now + 1.6f; if (OrderlyRoach.On) return; var (cx, cy) = f.Emitter();          // (the live Orderly only screams: his blows are saws, OrderlySaws.cs)
                BulletKit.Emit(Pat.Pulse, cx, cy, 0f, cx, cy, f.CoverWear, f.Look); CombatFx.Push("pulse", f.Unit, null, null).Now = true; return;
            }
            if (players.Count == 0) return;
            Player target = players[0]; for (int i = 1; i < players.Count; i++) if (CombatantUtil.Distance(players[i], f.Unit) < CombatantUtil.Distance(target, f.Unit)) target = players[i];
            for (int i = 0; i < f.Moves.Count; i++) { var m = f.Moves[i]; if (now >= m.DoneAt) f.Release(m, m.Target != null && players.Contains(m.Target) ? m.Target : target, now); }
            f.Moves.RemoveAll(m => m.Finished);
            if (f.Swivel && f.Moves.Count == 0) f.FaceLeft = Ballistics.Pos(target).x < Ballistics.Pos(f.Unit).x;   // between moves he swivels to the nearest player, so flanking him is never free
            bool inPos = f.Roam == null || f.Moves.Count > 0 || f.Roam(f, target, now); f.Moving = f.Roam != null && !inPos;      // (it walks in the gaps and stops where it can attack)
            if (f.Moves.Count > 0 || now < f.Next || BeamsUp() || !inPos) return;
            for (int i = 0; i < (f.Phase >= f.TwinFrom ? 2 : 1); i++)
            {
                var k = f.Pick(); if (k == null) break;
                float w = now + f.Wind(k); var mv = new Move { Kind = k, WindUntil = w, DoneAt = w, Target = f.RotateTargets ? players[f._rot++ % players.Count] : target }; f.Moves.Add(mv); f.Telegraph?.Invoke(f, mv, mv.Target);
                if (f.Solo(k)) break;                                                          // a solo move goes alone
            }
            if (f.FaceTarget) f.FaceLeft = Ballistics.Pos(f.Moves[0].Target ?? target).x < Ballistics.Pos(f.Unit).x;
            CombatFx.Push("charge", f.Unit, target, null).Now = true;
        }

        static bool BeamsUp() { for (int i = 0; i < Hazards.All.Count; i++) if (Hazards.All[i].Kind == "beam") return true; return false; }

        void Release(Move m, Player target, float now)
        {
            if (m.Kind == "hop") { Hop(now); Done(m, now); return; }
            if (m.Count == 0) CombatFx.Push("release", Unit, target, null).Now = true;
            Act?.Invoke(this, m, target, now);
            if (!m.Finished && now >= m.DoneAt) Done(m, now);                                  // an Act that forgot to finish doesn't spin
        }

        /// <summary>The move is over; the next volley waits Gap.</summary>
        public void Done(Move m, float now) { m.Finished = true; m.Count = System.Math.Max(1, m.Count); Next = System.Math.Max(Next, now + Gap); }
        /// <summary>Fire the move again after `wait` (a volley of volleys); false once it has gone `times` times (then call Done).</summary>
        public bool Again(Move m, float now, float wait, int times) { if (++m.Count >= times) return false; m.DoneAt = now + wait; return true; }

        /// <summary>Start a pattern from the boss's emitter at the target (its spot now).</summary>
        public PatternEvent Emit(Pat p, Player target, float angle = float.NaN)
        {
            var (cx, cy) = Emitter(); var (tx, ty) = Ballistics.Pos(target);
            if (float.IsNaN(angle)) angle = p == Pat.Laser ? Mathf.Atan2(ty - cy, tx - cx) * Mathf.Rad2Deg + 90f : p == Pat.Curtain ? 90f * Random.Range(0, 4) : Random.value * 360f;   // a laser starts off to your side and comes round
            return BulletKit.Emit(p, cx, cy, angle, tx, ty, Phase, Look);
        }

        // ---------------- relocation: only between authored anchors, with a tell ----------------

        void Hop(float now)
        {
            if (Anchors == null || Anchors.Length < 2) return;
            int to = PickAnchor != null ? PickAnchor(this) : (At + 1 + Random.Range(0, Anchors.Length - 1)) % Anchors.Length; if (to == At) to = (to + 1) % Anchors.Length;
            At = to; HopUntil = now + HopOut;                                                  // the tell: it gathers, then goes
        }
        void Land(float now) { HopUntil = -1f; var a = Anchors[At]; HomeX = a.x; HomeY = a.y; Unit.X = a.x; Unit.Y = a.y; Rt.SetOffset(Unit, 0f, 0f); LandUntil = now + HopIn; }

        // ---------------- the bag (the brain's Pick/Refill/Fits) ----------------

        string Pick()
        {
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = Bag.Count - 1; i >= 0; i--) if (Fits(Bag[i])) { var k = Bag[i]; Bag.RemoveAt(i); return k; }
                if (Bag.Count > 0) return null;                                                // only clashing moves left: this volley is a single
                Refill();
            }
            return null;
        }
        bool Fits(string k)
        {
            if (Solo(k)) return Moves.Count == 0;                                          // a hop goes alone
            for (int i = 0; i < Moves.Count; i++) if (Moves[i].Kind == k || Heavy(Moves[i].Kind) && Heavy(k)) return false;
            return !(Heavy(k) && BeamsUp());
        }
        void Refill()
        {
            for (int p = 0; p <= Phase && p < BagByPhase.Length; p++) Bag.AddRange(BagByPhase[p]);
            if (Anchors == null || Anchors.Length < 2) Bag.RemoveAll(k => k == "hop");
            for (int i = Bag.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (Bag[i], Bag[j]) = (Bag[j], Bag[i]); }
        }
    }
}
