// 2026-12-31 (Yan: "2 more bosses ... the EEL and the Pallid Elder. Apply the same as we did in the elder gaunt fight"): the Pallid Elder as a model posed every frame: four stilts, a neck of three bones, a sac of acid under the throat, a jaw.
// View only, like LiveElder.cs: MotherHollow.cs keeps the fight. It reads what he winds up (BossFrame: the host's, or a friend's mirror of it) and the bullets that leave him (BulletKit: the same on every machine), so the head snaps with every
// volley, follows the jet as it sweeps, and nothing more has to be sent. Every move has a wind-up that can be told by the body alone:
//  spit: the neck drawn back into an S | dribble: the head down at the floor, weaving | hose: legs spread, sunk, the sac blown up | slick: up on his hind legs | drool: the neck half up, the head rolling | retch: curled up, the head between his forelegs
//  downpour: sat down, the head thrown back over his spine | howl: tall and stiff, the muzzle at the roof | crossfire: one forefoot lifted high, then stamped | the wave: on his toes, all of him drawn up, then down with everything | the leap: folded flat
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LivePallidElder
    {
        /// <summary>The live Pallid Elder instead of today's sprite: a Testing Ground choice, off by default; the host's goes to a friend (Net.EncodeSnapshot).</summary>
        public static bool On;
        static LiveRig _rig; static bool _tried; const float Unit = 32f, Sin = 0.5f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _rig = null; _tried = false; Forget(); }
        public static void Forget() { _b = null; ForgetFx(); }
        static LiveRig Get() { if (_rig == null && !_tried) { _tried = true; _rig = LiveRig.Load("pallid_elder"); } return _rig; }

        // ---- what the body can do. Places in pixels of today's sprite (x forward, y to his left, z up), angles in radians, + = nose down ----
        /// <summary>Hips: the waist moved; Bow, Tip, Turn: the pelvis; Bend, Lean, Twist: the chest against it; N0-N2: each bone of the neck against the one before; Nod: the head against the floor (0 as at rest); Side: head and neck to his left; Tilt; Jaw 0 as at rest to 1 wide; Sac 0 to 1 full; Tail up; Fr, Fl, Hr, Hl: each foot moved from where it stands; Heel: all heels up.</summary>
        internal struct Act
        {
            public P Hips, Fr, Fl, Hr, Hl; public float Bow, Tip, Turn, Bend, Lean, Twist, N0, N1, N2, Nod, Side, Tilt, Jaw, Sac, Tail, Heel;
            static P L(P a, P b, float t) => a + (b - a) * t;
            public static Act Mix(in Act a, in Act b, float t) { t = Mathf.Clamp01(t); return new Act { Hips = L(a.Hips, b.Hips, t), Fr = L(a.Fr, b.Fr, t), Fl = L(a.Fl, b.Fl, t), Hr = L(a.Hr, b.Hr, t), Hl = L(a.Hl, b.Hl, t), Bow = Mathf.Lerp(a.Bow, b.Bow, t), Tip = Mathf.Lerp(a.Tip, b.Tip, t), Turn = Mathf.Lerp(a.Turn, b.Turn, t), Bend = Mathf.Lerp(a.Bend, b.Bend, t), Lean = Mathf.Lerp(a.Lean, b.Lean, t), Twist = Mathf.Lerp(a.Twist, b.Twist, t), N0 = Mathf.Lerp(a.N0, b.N0, t), N1 = Mathf.Lerp(a.N1, b.N1, t), N2 = Mathf.Lerp(a.N2, b.N2, t), Nod = Mathf.Lerp(a.Nod, b.Nod, t), Side = Mathf.Lerp(a.Side, b.Side, t), Tilt = Mathf.Lerp(a.Tilt, b.Tilt, t), Jaw = Mathf.Lerp(a.Jaw, b.Jaw, t), Sac = Mathf.Lerp(a.Sac, b.Sac, t), Tail = Mathf.Lerp(a.Tail, b.Tail, t), Heel = Mathf.Lerp(a.Heel, b.Heel, t) }; }
        }
        static P V(float x, float y, float z) => new P(x, y, z);
        internal static Act Stand => new Act { N0 = -0.10f, N1 = 0.06f, N2 = 0.10f, Jaw = -0.55f };
        internal static readonly string[] Names = { "stand", "spit", "dribble", "hose", "slick", "drool", "retch", "downpour", "brood", "crossfire", "wave", "hop" };
        /// <summary>A move at its fullest wind-up.</summary>
        internal static Act Wound(string move)
        {
            var a = Stand; switch (move)
            {
                case "spit": a.Hips = V(-11f, 0f, -7f); a.Bend = -0.10f; a.N0 = -1.15f; a.N1 = 0.55f; a.N2 = 0.85f; a.Nod = 0.25f; a.Jaw = -0.5f; a.Sac = 0.8f; a.Tail = 0.4f; break;
                case "dribble": a.Hips = V(-3f, 0f, -13f); a.Bow = 0.10f; a.Bend = 0.16f; a.N0 = 0.75f; a.N1 = 0.10f; a.N2 = -0.55f; a.Nod = -0.10f; a.Side = -0.6f; a.Tilt = 0.35f; a.Jaw = 0.15f; a.Sac = 0.5f; break;
                case "hose": a.Hips = V(-9f, 0f, -19f); a.Bend = 0.04f; a.N0 = -0.55f; a.N1 = 0.65f; a.N2 = 0.35f; a.Nod = 0.30f; a.Jaw = -0.55f; a.Sac = 1.5f; a.Fr = V(9f, -9f, 0f); a.Fl = V(9f, 9f, 0f); a.Hr = V(-5f, -7f, 0f); a.Hl = V(-5f, 7f, 0f); a.Tail = 0.9f; break;
                case "slick": a.Hips = V(-13f, 0f, 1f); a.Bow = -0.62f; a.Bend = -0.18f; a.N0 = 0.55f; a.N1 = 0.55f; a.N2 = 0.45f; a.Nod = 0.55f; a.Jaw = -0.5f; a.Sac = 1.1f; a.Fr = V(6f, 2f, 30f); a.Fl = V(-1f, -2f, 23f); a.Tail = -0.4f; a.Heel = 0.05f; break;
                case "drool": a.Hips = V(0f, 0f, 2f); a.N0 = -0.62f; a.N1 = -0.10f; a.N2 = -0.05f; a.Nod = -0.45f; a.Side = -0.5f; a.Tilt = -0.9f; a.Jaw = 0.5f; a.Sac = 0.9f; break;
                case "retch": a.Hips = V(-2f, 0f, -9f); a.Bow = 0.20f; a.Bend = 0.45f; a.N0 = 1.05f; a.N1 = 0.95f; a.N2 = 0.60f; a.Nod = 2.25f; a.Jaw = -0.5f; a.Sac = 1.2f; a.Fr = V(-4f, -5f, 0f); a.Fl = V(-4f, 5f, 0f); a.Hr = V(8f, -2f, 0f); a.Hl = V(8f, 2f, 0f); a.Tail = -0.7f; break;
                case "downpour": a.Hips = V(-6f, 0f, -20f); a.Bow = -0.50f; a.Bend = -0.12f; a.N0 = -1.25f; a.N1 = -0.70f; a.N2 = -0.30f; a.Nod = -2.0f; a.Jaw = 0.1f; a.Sac = 1.1f; a.Hr = V(10f, -5f, 0f); a.Hl = V(10f, 5f, 0f); a.Tail = 0.2f; break;
                case "brood": a.Hips = V(1f, 0f, 3f); a.Bow = -0.14f; a.Bend = -0.12f; a.N0 = -1.05f; a.N1 = -0.35f; a.N2 = -0.12f; a.Nod = -1.15f; a.Jaw = -0.1f; a.Sac = 0.3f; a.Heel = 0.12f; break;
                case "crossfire": a.Hips = V(-6f, 2f, -3f); a.Bow = -0.18f; a.Lean = 0.10f; a.N0 = 0.35f; a.N1 = 0.25f; a.N2 = -0.15f; a.Nod = 0.15f; a.Side = 0.5f; a.Tilt = 0.55f; a.Jaw = -0.55f; a.Fr = V(13f, 0f, 27f); break;
                case "wave": a.Hips = V(-3f, 0f, 1f); a.Bow = -0.16f; a.Bend = -0.24f; a.N0 = -1.25f; a.N1 = 0.55f; a.N2 = 1.00f; a.Nod = 0.55f; a.Jaw = -0.6f; a.Sac = 1.7f; a.Heel = 0.22f; a.Tail = 1.0f; break;
                case "hop": a.Hips = V(-6f, 0f, -30f); a.Bow = -0.05f; a.Bend = 0.08f; a.N0 = 0.28f; a.N1 = 0.05f; a.N2 = -0.10f; a.Nod = 0.02f; a.Jaw = -0.6f; a.Tail = 0.8f; a.Hr = V(9f, -3f, 0f); a.Hl = V(9f, 3f, 0f); break;
            }
            return a;
        }
        /// <summary>The same move as it lets go.</summary>
        internal static Act Loosed(string move)
        {
            var a = Stand; switch (move)
            {
                case "spit": a.Hips = V(8f, 0f, -4f); a.Bend = 0.05f; a.N0 = 0.02f; a.N1 = 0.02f; a.N2 = 0.02f; a.Nod = -0.16f; a.Jaw = 0.75f; a.Sac = 0.15f; a.Tail = -0.2f; break;
                case "dribble": a.Hips = V(2f, 0f, -14f); a.Bow = 0.10f; a.Bend = 0.16f; a.N0 = 0.55f; a.N1 = 0f; a.N2 = -0.45f; a.Nod = -0.25f; a.Jaw = 0.65f; a.Sac = 0.35f; break;
                case "hose": a.Hips = V(1f, 0f, -15f); a.N0 = 0.06f; a.N1 = 0.02f; a.N2 = -0.04f; a.Nod = -0.18f; a.Jaw = 0.95f; a.Sac = 0.7f; a.Fr = V(9f, -9f, 0f); a.Fl = V(9f, 9f, 0f); a.Hr = V(-5f, -7f, 0f); a.Hl = V(-5f, 7f, 0f); a.Tail = 0.7f; break;
                case "slick": a.Hips = V(-7f, 0f, 5f); a.Bow = -0.66f; a.Bend = -0.16f; a.N0 = -0.20f; a.N1 = -0.10f; a.N2 = 0f; a.Nod = -0.95f; a.Jaw = 0.95f; a.Sac = 0.3f; a.Fr = V(10f, 2f, 33f); a.Fl = V(4f, -2f, 27f); break;
                case "drool": a.Hips = V(0f, 0f, 2f); a.N0 = -0.70f; a.N1 = -0.14f; a.N2 = -0.05f; a.Nod = -0.75f; a.Jaw = 0.85f; a.Sac = 0.5f; break;
                case "retch": a.Hips = V(4f, 0f, 1f); a.Bend = -0.08f; a.N0 = -0.12f; a.N1 = -0.02f; a.N2 = 0f; a.Nod = -0.30f; a.Jaw = 1.1f; a.Sac = 0.1f; a.Fr = V(-4f, -7f, 0f); a.Fl = V(-4f, 7f, 0f); a.Tail = 0.6f; break;
                case "downpour": a.Hips = V(-3f, 0f, -17f); a.Bow = -0.52f; a.Bend = -0.14f; a.N0 = -0.62f; a.N1 = -0.14f; a.N2 = 0f; a.Nod = -1.3f; a.Jaw = 1.0f; a.Sac = 0.2f; a.Hr = V(10f, -5f, 0f); a.Hl = V(10f, 5f, 0f); break;
                case "brood": a.Hips = V(2f, 0f, 5f); a.Bow = -0.18f; a.Bend = -0.16f; a.N0 = -1.10f; a.N1 = -0.30f; a.N2 = -0.05f; a.Nod = -1.45f; a.Jaw = 1.1f; a.Heel = 0.15f; break;
                case "crossfire": a.Hips = V(4f, -1f, -10f); a.Bow = 0.10f; a.Bend = 0.10f; a.N0 = 0.55f; a.N1 = 0.10f; a.N2 = -0.35f; a.Nod = 0.05f; a.Side = 0.25f; a.Tilt = 0.4f; a.Jaw = 0.2f; a.Fr = V(9f, 0f, 0f); break;
                case "wave": a.Hips = V(5f, 0f, -25f); a.Bow = 0.06f; a.Bend = 0.10f; a.N0 = 0.12f; a.N1 = -0.02f; a.N2 = -0.22f; a.Nod = -0.34f; a.Jaw = 1.0f; a.Fr = V(9f, -9f, 0f); a.Fl = V(9f, 9f, 0f); break;
            }
            return a;
        }
        static Act Air => new Act { Hips = V(0f, 0f, 0f), Bow = -0.05f, N0 = 0.02f, N1 = -0.02f, N2 = 0f, Nod = -0.12f, Jaw = 0.1f, Tail = 1.1f, Fr = V(22f, 2f, 16f), Fl = V(26f, -2f, 12f), Hr = V(-14f, 0f, 14f), Hl = V(-18f, 0f, 10f), Heel = 0.9f };
        static Act Landed => new Act { Hips = V(5f, 0f, -26f), Bow = 0.12f, Bend = 0.10f, N0 = 0.40f, N1 = 0.05f, N2 = -0.30f, Nod = 0.05f, Jaw = 0.2f, Tail = -0.5f, Fr = V(8f, -8f, 0f), Fl = V(8f, 8f, 0f) };
        static Act Flinch => new Act { Hips = V(-9f, 0f, 1f), Bow = -0.12f, N0 = -0.95f, N1 = -0.35f, N2 = 0.15f, Nod = -0.55f, Tilt = 0.7f, Side = 0.35f, Jaw = 0.9f, Tail = 0.8f };
        /// <summary>His end, by seconds: he screams, the hind legs go, he paws at the floor, the chest comes down (MotherHollow.ChestDown), the neck is thrown out and lies.</summary>
        static Act Dying(float s)
        {
            var scream = Flinch; scream.N0 = -1.0f; scream.Nod = -1.1f; scream.Jaw = 1.15f; var knees = new Act { Hips = V(-8f, 2f, -30f), Bow = -0.45f, Tip = 0.10f, Bend = 0.1f, N0 = -0.35f, N1 = -0.25f, N2 = 0.2f, Nod = -0.35f, Side = -0.3f, Jaw = 0.6f, Hr = V(16f, -9f, 0f), Hl = V(13f, 8f, 0f), Fr = V(5f, -6f, 0f), Fl = V(9f, 7f, 0f), Tail = -0.3f };
            var down = new Act { Hips = V(-2f, 3f, -43f), Bow = 0.02f, Tip = 0.26f, Bend = 0.04f, Lean = 0.16f, N0 = 0.10f, N1 = 0.02f, N2 = -0.08f, Nod = 0.05f, Side = -0.25f, Tilt = 0.55f, Jaw = 0.5f, Hr = V(18f, -13f, 0f), Hl = V(6f, 15f, 0f), Fr = V(20f, -12f, 0f), Fl = V(25f, 13f, 0f), Tail = -0.9f }; var rest = down; rest.Hips.z = -45f; rest.Jaw = 0.25f; rest.Tilt = 0.95f; rest.Nod = 0.12f;
            float down_ = MotherHollow.ChestDown; if (s < 0.22f) return Act.Mix(Stand, scream, LiveGaunt.Ease(s / 0.16f)); if (s < 0.62f) return Act.Mix(scream, knees, LiveGaunt.Ease((s - 0.22f) / 0.36f)); if (s < down_) { float u = (s - 0.62f) / (down_ - 0.62f); return Act.Mix(knees, down, u * u); } if (s < down_ + 0.16f) { var hop = down; hop.Hips.z += 4f * Mathf.Sin((s - down_) / 0.16f * Mathf.PI); hop.N0 -= 0.25f * Mathf.Sin((s - down_) / 0.16f * Mathf.PI); return hop; } return Act.Mix(down, rest, (s - down_ - 0.16f) / 0.9f);
        }

        // ---- the skeleton ----
        static readonly M[] Turns = new M[26]; static readonly P[] To = new P[26], Vs = new P[2048], Ns = new P[2048]; internal static float Short;
        /// <summary>foot: where each ball of a foot stands (units, from his place on the floor, turned with him), lift included; yaw: which way each points against his body.</summary>
        static void Pose(LiveRig g, in Act a, P[] foot, float[] yaw, float heelUp, float[] lifted, bool skin = true)
        {
            float K = g.K; var J = g.J; var hips = M.Sz(a.Turn) * M.Sx(a.Tip) * M.Sy(a.Bow); var chest = hips * M.Sz(a.Twist) * M.Sx(a.Lean) * M.Sy(a.Bend); var w = J[0] + a.Hips * K; Turns[1] = hips; To[1] = w; Turns[0] = chest; To[0] = w;
            var t = chest; var at = chest * (J[2] - J[0]) + w; float side = a.Side * 0.28f; for (int i = 0; i < 3; i++) { t = t * M.Sz(side) * M.Sy(i == 0 ? a.N0 : i == 1 ? a.N1 : a.N2); Turns[2 + i] = t; To[2 + i] = at; at = t * (J[3 + i] - J[2 + i]) + at; }
            var head = M.Sz(a.Turn + a.Twist + a.Side) * M.Sy(a.Nod) * M.Sx(a.Tilt); Turns[5] = head; To[5] = at; Turns[6] = head * M.Sy(0.62f * a.Jaw); To[6] = head * (J[6] - J[5]) + at;
            t = hips; at = hips * (J[7] - J[1]) + w; for (int i = 0; i < 3; i++) { t = t * M.Sy(-a.Tail * (i == 0 ? 0.5f : -0.12f)) * M.Sz(0.10f * Mathf.Sin(_sway - i * 0.9f)); Turns[7 + i] = t; To[7 + i] = at; if (i < 2) at = t * (J[8 + i] - J[7 + i]) + at; }
            for (int k = 0; k < 4; k++) { int b = 10 + k * 4; bool front = k < 2; var top = (front ? chest : hips) * (J[b] - J[0]) + w; float out_ = k % 2 == 0 ? -1f : 1f, heel = heelUp + a.Heel * (front ? 0.5f : 1f) + lifted[k] * (front ? 0.5f : 0.8f); Short = Mathf.Max(Short, g.Leg(b, top, foot[k], front ? heel : heel * 0.6f, M.Sz(yaw[k]), new P(front ? -1f : 1f, out_ * 0.35f, front ? 0.1f : 0.15f), Turns, To)); }
            if (skin) g.Skin(Turns, To, Vs, Ns, 2.2f * K * a.Sac);
        }

        // ---- how he is now ----
        struct Foot { public bool Up; public float X, Y, Yaw, FromX, FromY, FromYaw, T, Long; }
        sealed class Body
        {
            public Mutant Of; public float At = -9f, X, Y, Yaw, Turn, Life, WindAt = -9f, WindLong = 0.6f, LooseAt = -9f, LastShot = -9f, ShotWay = float.NaN, HurtAt = -9f, LandAt = -9f, AirAt = -9f, Died = -9f, Look, Lift, Fire, Drip; public int Phase; public bool Set, Winds, Aloft, Dead, Coils, Drips, Jumped; public string Mark_; public string Kind = ""; public Act Now, From; public float Blend = 1f; public string Shown_; public readonly Foot[] Feet = new Foot[4];
            public readonly P[] Spot = new P[4], Set_ = new P[4]; public readonly float[] Hop = new float[4]; public readonly float[] Way = new float[4], Lifted = new float[4];
        }
        static Body _b; static float _sway;
        static P Home(LiveRig g, int k) { var j = g.J[10 + k * 4 + 3]; return new P(j.x, j.y * 1.06f, 0f); }
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        /// <summary>The bullets that leave his mouth: when the last one did, which way it went, and until when more will. They are the same on every machine.</summary>
        static void Shots(Body b, float now)
        {
            b.Fire = 0f; for (int i = 0; i < BulletKit.Count; i++) { ref var q = ref BulletKit.Pool[i]; if (q.Look != MotherHollow.Acid || q.Kind == BulletKit.Drop || q.Kind == BulletKit.Stone) continue; float dx = q.Ox * Unit - b.X, dy = -q.Oy * Unit / Sin - b.Y; if (dx * dx + dy * dy * 0.25f > 200f * 200f) continue; if (q.Born > now) b.Fire = Mathf.Max(b.Fire, q.Born - now); else if (q.Born > b.LastShot) { b.LastShot = q.Born; b.ShotWay = Mathf.Atan2(-Mathf.Sin(q.Ang * Mathf.Deg2Rad) / Sin, Mathf.Cos(q.Ang * Mathf.Deg2Rad)); } }
        }
        static Body Tick(Mutant m, LiveRig g, float now)
        {
            var b = _b; if (b == null || b.Of != m) { if (b == null || now - b.At > 5f) ForgetFx(); b = _b = new Body { Of = m }; } if (b.Set && now == b.At) return b;
            var f = MotherHollow.Shown; var (cx, cy) = Rt.Centre(m); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At; bool has = LiveMutants.Prey(m, cx, cy, out float px, out float py); float tx = px * Unit, ty = -py * Unit / Sin;
            if (!b.Set || dt < 0f || dt > 0.4f) { b.Set = true; b.X = x; b.Y = y; b.Phase = f?.Phase ?? 0; b.Yaw = has ? Mathf.Atan2(ty - y, tx - x) : 0f; b.Turn = 0f; dt = 0f; for (int k = 0; k < 4; k++) { var h = LiveGaunt.Turned(Home(g, k), b.Yaw); b.Feet[k] = new Foot { X = x + h.x, Y = y + h.y, Yaw = b.Yaw }; } b.Now = b.From = Stand; b.Blend = 1f; }
            float jx = x - b.X, jy = (y - b.Y) * Sin; if (dt > 0f && !b.Jumped && !b.Aloft && jx * jx + jy * jy > 32f * 32f) { b.Jumped = true; x = b.X; y = b.Y; } else b.Jumped = false;          // (the leap: his place has jumped, the slide that carries him there starts with the next picture)
            b.At = now; b.Life += dt; b.X = x; b.Y = y; b.Lift = MotherHollow.LiftOf(m); bool dead = f == null || f.Unit != m || f.Drained; if (dead && !b.Dead) { if (b.Aloft || b.Lift > 0.06f) Ground(b, g); b.Dead = true; b.Died = now; b.From = b.Now; b.Blend = 0f; } if (!dead) b.Dead = false;
            // ---- what he does: winds something up, lets it go for as long as shots leave him, or waits ----
            bool aloft = b.Lift > 0.06f && !b.Dead; if (aloft && !b.Aloft) { b.AirAt = now; for (int k = 0; k < 4; k++) b.Feet[k].Up = false; } if (!aloft && b.Aloft) { b.LandAt = now; Ground(b, g); } b.Aloft = aloft; string show = null; float u = 0f, r = 0f; if (!b.Dead && f != null)
            {
                Shots(b, now); bool coils = f.HoppingOut, winds = f.Winding && !coils; if (winds && !b.Winds) { b.WindAt = now; b.Kind = f.Doing == "" ? "wave" : f.Doing; b.WindLong = f.Doing == "" ? f.PulseWind : MotherHollow.WindOf(f.Doing); b.LooseAt = -9f; b.ShotWay = float.NaN; } if (!winds && b.Winds) b.LooseAt = now; b.Winds = winds; if (coils && !b.Coils) b.WindAt = now; b.Coils = coils; if (f.Phase > b.Phase) b.HurtAt = now; b.Phase = f.Phase;
                float hold = b.Kind == "brood" ? 0.9f : b.Kind == "wave" ? 0.7f : b.Kind == "retch" || b.Kind == "crossfire" ? 0.5f : 0.22f; if (aloft) show = "air"; else if (now - b.LandAt < 0.42f) { show = "land"; r = now - b.LandAt; } else if (coils) { show = "hop"; u = (now - b.WindAt) / Mathf.Max(0.1f, f.HopOut); } else if (now - b.HurtAt < 0.34f) { show = "hurt"; r = now - b.HurtAt; } else if (winds) { show = b.Kind; u = (now - b.WindAt) / b.WindLong; } else if (b.LooseAt > 0f && (now - b.LooseAt < hold || b.Fire > 0f && b.Fire < 0.8f || now - b.LastShot < 0.22f)) { show = "!" + b.Kind; r = now - b.LooseAt; }
            }
            if (show != b.Shown_) { b.From = b.Now; b.Blend = 0f; b.Shown_ = show; }
            // ---- which way: at you, with the whole body, slowly; while the jet runs, after the jet ----
            float want = b.Yaw, top = 2.4f; if (!b.Dead && has) want = Mathf.Atan2(ty - y, tx - x); bool jet = show == "!hose" && !float.IsNaN(b.ShotWay); if (jet) want = b.ShotWay; else if (show != null && show[0] == '!' || aloft || b.Dead) top = 0f; else if (show == "hop") top = 3f;
            if (aloft && f != null) { var (ox, oy) = Rt.Offset(m); if (ox * ox + oy * oy > 0.05f) { want = Mathf.Atan2(oy / Sin, -ox); top = 5f; } }          // he leaps the way he goes
            float off = LiveGaunt.Wrap(want - b.Yaw); b.Turn += (Mathf.Clamp(off * 4f, -top, top) - b.Turn) * Soft(dt, 0.10f); b.Yaw = LiveGaunt.Wrap(b.Yaw + b.Turn * dt); float see = b.Dead ? 0f : Mathf.Clamp(LiveGaunt.Wrap(want - b.Yaw), -1.1f, 1.1f); b.Look += (see - b.Look) * Soft(dt, jet ? 0.03f : 0.12f);
            // ---- the pose ----
            Act to; float shake = 0f; if (b.Dead) to = Dying(now - b.Died); else if (show == null) to = Stand; else if (show == "air") to = Air; else if (show == "land") to = Act.Mix(Landed, Stand, LiveGaunt.Ease((r - 0.10f) / 0.32f)); else if (show == "hurt") to = Act.Mix(Flinch, Stand, LiveGaunt.Ease((r - 0.14f) / 0.2f)); else if (show[0] != '!') { to = Wound(show); shake = Mathf.Clamp01((u - 0.55f) / 0.3f) * (show == "hop" ? 0.5f : 1f); if (show == "crossfire" && u > 0.93f) to = Act.Mix(to, Loosed(show), (u - 0.93f) / 0.07f); }
            else
            {
                string k = show.Substring(1); to = Loosed(k); if (k == "spit") { float back = Mathf.Clamp01((now - b.LastShot - 0.10f) / 0.22f); if (b.Fire > 0f) to = Act.Mix(to, Wound(k), 0.7f * back); } else if (k == "dribble") to.Side = 0.55f * Mathf.Sin((now - b.LooseAt) * 9f); else if (k == "hose") { to.Hips.x += 1.4f * Mathf.Sin(now * 71f); to.Nod += 0.03f * Mathf.Sin(now * 53f); } else if (k == "drool") { to.Side = 0.6f * Mathf.Sin(r * 7f - 1f); to.Tilt = 0.8f * Mathf.Cos(r * 7f - 1f); to.N0 += 0.18f * Mathf.Cos(r * 7f); } else if (k == "slick") { float back = Mathf.Clamp01((now - b.LastShot - 0.08f) / 0.14f); if (b.Fire > 0f) to = Act.Mix(to, Wound(k), 0.35f * back); }
                else if (k == "brood") { to.Nod += 0.05f * Mathf.Sin(now * 44f); to.Jaw += 0.10f * Mathf.Sin(now * 37f); }
            }
            float quick = show == null ? 0.42f : show == "air" ? 0.10f : show == "land" ? 0.06f : show == "hurt" ? 0.08f : show[0] == '!' ? show == "!wave" ? 0.09f : 0.08f : show == "hop" ? 0.34f : Mathf.Max(0.22f, b.WindLong * 0.62f); if (b.Dead) quick = 0.12f;
            to.Side += b.Look * (show == null ? 0.9f : jet ? 1f : show == "spit" || show == "hose" ? 0.6f : 0.25f); if (!b.Dead) { to.Hips.z += 0.7f * Mathf.Sin(b.Life * 2.3f); to.Bend += 0.018f * Mathf.Sin(b.Life * 2.3f + 0.7f); to.N0 += 0.05f * Mathf.Sin(b.Life * 1.3f); to.N2 += 0.05f * Mathf.Sin(b.Life * 1.7f + 1f); to.Side += (show == null ? 0.14f : 0f) * Mathf.Sin(b.Life * 0.9f); to.Sac += 0.12f * Mathf.Sin(b.Life * 3.1f); }
            b.Blend = Mathf.MoveTowards(b.Blend, 1f, dt / quick); b.Now = b.Blend >= 1f ? to : Act.Mix(b.From, to, LiveGaunt.Ease(b.Blend)); if (shake > 0f) { b.Now.Nod += 0.045f * shake * Mathf.Sin(now * 61f); b.Now.Side += 0.03f * shake * Mathf.Sin(now * 47f); b.Now.Hips.y += 0.5f * shake * Mathf.Sin(now * 55f); }
            Walk(b, g, dt, show != null && show[0] == '!'); _sway = b.Life * 1.8f; Effects(b, g, now, dt, show, u, r); return b;
        }
        /// <summary>Puts all four feet under him where he has come down.</summary>
        static void Ground(Body b, LiveRig g) { for (int k = 0; k < 4; k++) { var h = LiveGaunt.Turned(Home(g, k), b.Yaw); b.Feet[k] = new Foot { X = b.X + h.x, Y = b.Y + h.y, Yaw = b.Yaw }; } }
        /// <summary>He never walks, he turns: each foot that is left behind steps after him, the far one first, never two on the same side at once.</summary>
        static void Walk(Body b, LiveRig g, float dt, bool planted)
        {
            int up = 0; for (int k = 0; k < 4; k++) if (b.Feet[k].Up) up++; int worst = -1; float far = 11f; if (!b.Aloft && !b.Dead) for (int k = 0; k < 4; k++) { if (b.Feet[k].Up) continue; var h = LiveGaunt.Turned(Home(g, k), b.Yaw); float ex = b.X + h.x - b.Feet[k].X, ey = b.Y + h.y - b.Feet[k].Y, d = Mathf.Sqrt(ex * ex + ey * ey) + 18f * Mathf.Abs(LiveGaunt.Wrap(b.Yaw - b.Feet[k].Yaw)); if (d > far) { far = d; worst = k; } }
            if (worst >= 0 && up < (far > 26f ? 2 : 1) && !(planted && far < 40f)) { ref var f = ref b.Feet[worst]; f.Up = true; f.T = 0f; f.Long = far > 26f ? 0.20f : 0.28f; f.FromX = f.X; f.FromY = f.Y; f.FromYaw = f.Yaw; }
            for (int k = 0; k < 4; k++)
            {
                ref var f = ref b.Feet[k]; float lift = 0f; if (f.Up) { f.T += dt / f.Long; float e = LiveGaunt.Ease(f.T); var h = LiveGaunt.Turned(Home(g, k), b.Yaw + b.Turn * 0.08f); f.X = Mathf.Lerp(f.FromX, b.X + h.x, e); f.Y = Mathf.Lerp(f.FromY, b.Y + h.y, e); f.Yaw = f.FromYaw + LiveGaunt.Wrap(b.Yaw - f.FromYaw) * e; lift = Mathf.Sin(Mathf.PI * Mathf.Clamp01(f.T)); if (f.T >= 1f) { f.Up = false; lift = 0f; Trod(b, k, f.X / Unit, -f.Y * Sin / Unit); } }
                var a = k == 0 ? b.Now.Fr : k == 1 ? b.Now.Fl : k == 2 ? b.Now.Hr : b.Now.Hl; float rest = g.J[10 + k * 4 + 3].z; P s; if (b.Aloft) { var h = Home(g, k); s = new P(h.x, h.y, rest); b.Way[k] = 0f; f.X = b.X; f.Y = b.Y; f.Yaw = b.Yaw; } else { s = LiveGaunt.Turned(new P(f.X - b.X, f.Y - b.Y, 0f), -b.Yaw); s.z = rest + 9f * g.K * lift; b.Way[k] = LiveGaunt.Wrap(f.Yaw - b.Yaw); }
                { float ox = a.x - b.Set_[k].x, oy = a.y - b.Set_[k].y, sped = Mathf.Sqrt(ox * ox + oy * oy) / Mathf.Max(0.001f, dt); b.Set_[k] = a; if (dt > 0f && !b.Aloft && !b.Dead) lift = Mathf.Max(lift, b.Hop[k] = Mathf.MoveTowards(b.Hop[k], Mathf.Clamp01(sped / 50f) * 0.45f, dt * 6f)); if (!b.Aloft) s.z = rest + 9f * g.K * lift; }          // a foot that a move sets elsewhere is lifted there, it does not slide
                b.Spot[k] = s + a * g.K; b.Lifted[k] = Mathf.Max(lift, Mathf.Clamp01(a.z / 20f));
            }
        }
        static void PoseNow_(Body b, LiveRig g) 
        {
            // his head never goes into the floor: if a pose, a turn and a breath together would put it there, the neck gives way upward
            var a = b.Now; float least = (b.Dead ? 3.2f : 5.5f) * g.K; for (int i = 0; i < 6; i++) { Pose(g, a, b.Spot, b.Way, 0f, b.Lifted, false); float chin = Mathf.Min(Muzzle(g).z - 5f * g.K * Mathf.Max(0f, a.Jaw), To[5].z - 5f * g.K); float deep = least - chin; if (deep <= 0f) break; a.N0 -= Mathf.Clamp(deep / (34f * g.K), 0.01f, 0.35f); a.Nod -= 0.03f; } g.Skin(Turns, To, Vs, Ns, 2.2f * g.K * a.Sac);
        }

        // ---- where his mouth is ----
        /// <summary>Where a move's shots leave him (tiles, y down, as BossFrame.Emitter gives it): the mouth of the live body as it lets go, on the picture; false when he is not drawn this way.</summary>
        internal static bool Mouth(Mutant m, string kind, out float x, out float y)
        {
            x = y = 0f; if (!On) return false; var g = Get(); var b = _b; if (g == null || b == null || b.Of != m || Time.time - b.At > 0.3f) return false; var a = Loosed(kind); a.Side += b.Look * 0.25f; Pose(g, a, b.Spot, b.Way, 0f, b.Lifted); var q = Muzzle(g); (x, y) = OnMap(b, q); y += 0.35f;          // (BulletKit's shots are drawn 0.35 above their place)
            for (int i = 0; i < 8 && BulletKit.Blocks(x, y); i++) { var (cx, cy) = Ballistics.Pos(m); x += (cx - x) * 0.25f; y += (cy - y) * 0.25f; } return true;
        }
        /// <summary>Between the lips, in his own space.</summary>
        static P Muzzle(LiveRig g) { var q = g.Nose; q.x -= 4f * g.K; q.z -= 2.6f * g.K; return Turns[5] * (q - g.J[5]) + To[5]; }
        static (float x, float y) OnMap(Body b, P q) { var t = LiveGaunt.Turned(q, b.Yaw); return ((b.X + t.x) / Unit, -(b.Y * Sin + t.y * Sin + t.z * 0.8660254f) / Unit + LiveMutants.Ground - b.Lift); }

        // ---- in the scene ----
        static bool Is(ICombatant u) => u is Mutant m && m.Db == MotherHollow.Def;
        public static bool Drawn(ICombatant u) => On && Rt.On && Is(u) && Get() != null;
        sealed class Hide { public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public UnityEngine.Material Lit, Flat; public Color Tint = Color.white; }
        static readonly Dictionary<SpriteRenderer, Hide> Hides = new Dictionary<SpriteRenderer, Hide>();
        public static void Show(ICombatant u, SpriteRenderer marker, float tile)
        {
            bool on = Drawn(u); Hides.TryGetValue(marker, out var s); if (!on && s == null) return; if (on) marker.enabled = false; else { if (s.Go != null && s.Go.activeSelf) { s.Go.SetActive(false); marker.enabled = true; } return; }
            var g = Get(); var m = (Mutant)u; if (s == null || s.Go == null)
            {
                s = Hides[marker] = new Hide { Go = new GameObject("LivePallidElder"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh; s.Lit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, g.Of.Skin); s.Flat = LiveElder.Skinned("Sprites/Default", null, g.Of.Skin);
            }
            if (!s.Go.activeSelf) s.Go.SetActive(true); using (Perf.Sec("live pallid elder")) PoseNow(m, Time.time, s.Mesh); float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.rotation = Quaternion.identity; s.Go.transform.position = marker.transform.position + new Vector3(0f, -LiveMutants.Ground * tile, 0f);
            var use = Lighting2D.On && s.Lit != null ? s.Lit : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID; if (marker.color != s.Tint) { s.Tint = marker.color; s.Lit?.SetColor("_White", s.Tint); s.Flat?.SetColor("_Color", s.Tint); } BossScene.Need(); LiveElder.NeedGround();
        }
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || _b == null || _b.Of != u) return 0f; float s = Mathf.Abs(Mathf.Sin(_b.Yaw)); return Mathf.Lerp(3.4f, 1.9f, s * s); }

        // ---- for the view, the harness and the films ----
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { var g = Get(); if (g == null || !Is(m)) return false; var b = Tick(m, g, now); PoseNow_(b, g); After(b, g, now); if (into != null) LiveMaw.Build(Vs, Ns, b.Yaw, b.Dead, g.Of, into); return true; }
        /// <summary>One move at its fullest wind-up (loose: as it lets go), turned to yaw.</summary>
        internal static void Show(string move, bool loose, float yaw, UnityEngine.Mesh into)
        {
            var g = Get(); var a = loose ? Loosed(move) : Wound(move); var spot = new P[4]; for (int k = 0; k < 4; k++) { var h = Home(g, k); h.z = g.J[10 + k * 4 + 3].z; spot[k] = h + (k == 0 ? a.Fr : k == 1 ? a.Fl : k == 2 ? a.Hr : a.Hl) * g.K; } Pose(g, a, spot, new float[4], 0f, new[] { Mathf.Clamp01(a.Fr.z / 20f), Mathf.Clamp01(a.Fl.z / 20f), 0f, 0f }); LiveMaw.Build(Vs, Ns, yaw, false, g.Of, into);
        }
        internal static (float yaw, string shows, float low) StateOf() { float low = 99f; var g = Get(); for (int i = 0; i < g.Of.V.Length; i++) low = Mathf.Min(low, Vs[i].z); return (_b.Yaw, _b.Shown_, low / Unit); }
        /// <summary>By how much a foot that stands is off the place where it was put (tiles).</summary>
        internal static float Slip() { float worst = 0f; if (_b == null || _b.Aloft || _b.Dead) return 0f; for (int k = 0; k < 4; k++) { if (_b.Feet[k].Up || _b.Lifted[k] > 0f) continue; var q = To[10 + k * 4 + 3] - _b.Spot[k]; worst = Mathf.Max(worst, q.Length / Unit); } return worst; }
    }
}
