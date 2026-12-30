// 2026-12-29 TEST (Yan: "one Gaunt, posed live"): the little Gaunt as a model that is posed every frame instead of playing pictures. Its hands and feet stay where they stand until the body has gone too far from them, then reach for a new
// spot ahead, in the crawl's own order (hind left, front left, hind right, front right); the trunk hangs between them on springs; the skull and the third arm follow the player by themselves. The limbs are solved as in
// ArtSource/mutants3d/gaunt_walk.py, the attacks are its same thirteen poses at today's times, and ArtSource/mutants3d/export_live.py writes the model. Off by default (Testing Ground).
// View only: it reads where the Gaunt is drawn, whom it hunts and which strike it plays, and writes nothing back. Every machine works its limbs out for itself, so nothing is sent but the host's switch (Net.cs).
// The ground is drawn from straight above and the body from 30 degrees up, which halves whatever goes away from the camera: so it is posed in a space where up-and-down is twice as long, and a planted hand stays on its spot of the map.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveGaunt
    {
        /// <summary>The live Gaunt, the host's choice (Testing Ground); off in every new or loaded game.</summary>
        public static bool On;
        const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f;          // model units a tile; the camera, 30 degrees up
        const int Limbs = 4, X = 4;                                     // FR, FL, HR, HL; the third arm
        static readonly int[] Order = { 3, 1, 2, 0 };                   // HL, FL, HR, FR

        // ---- a little vector maths of its own (floats only, nothing on the heap) ----
        internal struct P
        {
            public float x, y, z; public P(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
            public static P operator +(P a, P b) => new P(a.x + b.x, a.y + b.y, a.z + b.z); public static P operator -(P a, P b) => new P(a.x - b.x, a.y - b.y, a.z - b.z); public static P operator *(P a, float k) => new P(a.x * k, a.y * k, a.z * k);
            public float Dot(P b) => x * b.x + y * b.y + z * b.z; public P Cross(P b) => new P(y * b.z - z * b.y, z * b.x - x * b.z, x * b.y - y * b.x);
            public float Length => Mathf.Sqrt(x * x + y * y + z * z); public P One { get { float l = Length + 1e-9f; return new P(x / l, y / l, z / l); } }
        }
        internal struct M
        {
            public float a, b, c, d, e, f, g, h, i;
            public static M I => new M { a = 1f, e = 1f, i = 1f };
            public static P operator *(M m, P p) => new P(m.a * p.x + m.b * p.y + m.c * p.z, m.d * p.x + m.e * p.y + m.f * p.z, m.g * p.x + m.h * p.y + m.i * p.z);
            public static M operator *(M m, M n) => new M { a = m.a * n.a + m.b * n.d + m.c * n.g, b = m.a * n.b + m.b * n.e + m.c * n.h, c = m.a * n.c + m.b * n.f + m.c * n.i, d = m.d * n.a + m.e * n.d + m.f * n.g, e = m.d * n.b + m.e * n.e + m.f * n.h, f = m.d * n.c + m.e * n.f + m.f * n.i, g = m.g * n.a + m.h * n.d + m.i * n.g, h = m.g * n.b + m.h * n.e + m.i * n.h, i = m.g * n.c + m.h * n.f + m.i * n.i };
            public M Back => new M { a = a, b = d, c = g, d = b, e = e, f = h, g = c, h = f, i = i };
            public static M Spin(P axis, float t)
            {
                var n = axis.One; float s = Mathf.Sin(t), k = 1f - Mathf.Cos(t), co = 1f - k;
                return new M { a = co + n.x * n.x * k, b = n.x * n.y * k - n.z * s, c = n.x * n.z * k + n.y * s, d = n.y * n.x * k + n.z * s, e = co + n.y * n.y * k, f = n.y * n.z * k - n.x * s, g = n.z * n.x * k - n.y * s, h = n.z * n.y * k + n.x * s, i = co + n.z * n.z * k };
            }
            public static M Sx(float t) { float s = Mathf.Sin(t), k = Mathf.Cos(t); return new M { a = 1f, e = k, f = -s, h = s, i = k }; }
            public static M Sy(float t) { float s = Mathf.Sin(t), k = Mathf.Cos(t); return new M { a = k, c = s, e = 1f, g = -s, i = k }; }
            public static M Sz(float t) { float s = Mathf.Sin(t), k = Mathf.Cos(t); return new M { a = k, b = -s, d = s, e = k, i = 1f }; }
            /// <summary>The shortest turn from direction p to direction q.</summary>
            public static M Between(P p, P q) { p = p.One; q = q.One; var c = p.Cross(q); float s = c.Length; return s < 1e-6f ? I : Spin(c, Mathf.Atan2(s, p.Dot(q))); }
            /// <summary>The turn halfway from A to B: the ring of skin round a joint.</summary>
            public static M Half(M A, M B)
            {
                var D = B * A.Back; float t = Mathf.Acos(Mathf.Clamp((D.a + D.e + D.i - 1f) / 2f, -1f, 1f)); if (t < 1e-3f) return A;
                return Spin(new P(D.h - D.f, D.c - D.g, D.d - D.b), t / 2f) * A;
            }
        }

        // ---- the model ----
        struct Throw { public float X, Y, Z, Part; public static Throw Mix(Throw a, Throw b, float t) { if (a.Part <= 0f) { a.X = b.X; a.Y = b.Y; a.Z = b.Z; } if (b.Part <= 0f) { b.X = a.X; b.Y = a.Y; b.Z = a.Z; } return new Throw { X = Mathf.Lerp(a.X, b.X, t), Y = Mathf.Lerp(a.Y, b.Y, t), Z = Mathf.Lerp(a.Z, b.Z, t), Part = Mathf.Lerp(a.Part, b.Part, t) }; } }
        struct Act
        {
            public float Fwd, Low, Hx, Hz, Jaw, Rear, Nod, Tilt, Shake, Roll, Twist, Near; public Throw R, L, Arm;          // Rear: chest up; Nod: snout up; Tilt: the skull on its side; Shake: it trembles; Roll, Twist: the shoulders dropped to its right, the right one forward; Near: the claw comes at us
            public static Act Mix(Act a, Act b, float t) => new Act { Fwd = Mathf.Lerp(a.Fwd, b.Fwd, t), Low = Mathf.Lerp(a.Low, b.Low, t), Hx = Mathf.Lerp(a.Hx, b.Hx, t), Hz = Mathf.Lerp(a.Hz, b.Hz, t), Jaw = Mathf.Lerp(a.Jaw, b.Jaw, t), Rear = Mathf.Lerp(a.Rear, b.Rear, t), Nod = Mathf.Lerp(a.Nod, b.Nod, t), Tilt = Mathf.Lerp(a.Tilt, b.Tilt, t), Shake = Mathf.Lerp(a.Shake, b.Shake, t), Roll = Mathf.Lerp(a.Roll, b.Roll, t), Twist = Mathf.Lerp(a.Twist, b.Twist, t), Near = Mathf.Lerp(a.Near, b.Near, t), R = Throw.Mix(a.R, b.R, t), L = Throw.Mix(a.L, b.L, t), Arm = Throw.Mix(a.Arm, b.Arm, t) };
        }
        sealed class Model
        {
            public P[] V; public byte[] Bone, Ring; public int[] F; public Vector2[] Uv; public int[] Edge; public byte[] Shade; public P[][] J = new P[5][]; public float[][] L = new float[5][]; public P Head;
            public Texture2D Skin; public Texture2D[] Looks; public P[] N; public int[] At; public Vector2[] AtUv; public int[] Tri; public int Corners;          // N: which way the skin faces at rest; At: the corner each drawn corner is (one more wherever the skin's picture is cut)
        }
        static Model _model; static bool _tried; static readonly P Neck = new P(13f, 0f, 35.5f), Mid = new P(-4f, 0f, 34f), JawAt = new P(6.4f, 0f, -2.4f);
        public static bool Ready => Get() != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = Climbs = false; Scripted.Clear(); Lows = Scripted; Cells.Clear(); Crossings.Clear(); _model = null; _tried = false; Forget(); }
        public static void Forget() { Bodies.Clear(); }

        static Model Get()
        {
            if (_model != null || _tried) return _model; _tried = true;
            var mesh = Resources.Load<TextAsset>("Models/live_gaunt_mesh"); var atlas = Resources.Load<TextAsset>("Models/live_gaunt_atlas"); if (mesh == null || atlas == null) return null;
            using var r = new BinaryReader(new MemoryStream(mesh.bytes)); var m = new Model(); int nv = r.ReadInt32(), nf = r.ReadInt32(), ne = r.ReadInt32(); P At() => new P(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            m.V = new P[nv]; m.Bone = new byte[nv]; m.Ring = new byte[nv]; for (int i = 0; i < nv; i++) { m.V[i] = At(); m.Bone[i] = r.ReadByte(); m.Ring[i] = r.ReadByte(); }
            m.F = new int[nf * 3]; m.Uv = new Vector2[nf * 3]; for (int i = 0; i < nf; i++) { for (int k = 0; k < 3; k++) m.F[i * 3 + k] = r.ReadUInt16(); for (int k = 0; k < 3; k++) m.Uv[i * 3 + k] = new Vector2(r.ReadSingle(), r.ReadSingle()); }
            m.N = new P[nv]; for (int i = 0; i < nf; i++) { int a = m.F[i * 3], b = m.F[i * 3 + 1], c = m.F[i * 3 + 2]; var n = (m.V[b] - m.V[a]).Cross(m.V[c] - m.V[a]); m.N[a] += n; m.N[b] += n; m.N[c] += n; } for (int i = 0; i < nv; i++) m.N[i] = m.N[i].One;
            var known = new Dictionary<(int, float, float), int>(); var at = new List<int>(); var atUv = new List<Vector2>(); m.Tri = new int[nf * 3]; for (int i = 0; i < nf * 3; i++) { var key = (m.F[i], m.Uv[i].x, m.Uv[i].y); if (!known.TryGetValue(key, out int id)) { known[key] = id = at.Count; at.Add(m.F[i]); atUv.Add(m.Uv[i]); } m.Tri[i] = id; } m.At = at.ToArray(); m.AtUv = atUv.ToArray(); m.Corners = at.Count;
            m.Edge = new int[ne * 4]; m.Shade = new byte[ne]; for (int i = 0; i < ne; i++) { for (int k = 0; k < 4; k++) m.Edge[i * 4 + k] = r.ReadUInt16(); m.Shade[i] = r.ReadByte(); }
            for (int k = 0; k < 5; k++) { m.J[k] = new[] { At(), At(), At(), At() }; m.L[k] = new[] { (m.J[k][1] - m.J[k][0]).Length, (m.J[k][2] - m.J[k][1]).Length, (m.J[k][3] - m.J[k][2]).Length }; }
            m.Head = At();          // (the old attack cells that follow in the file are not read any more: Lunge, Rake, Hack)
            m.Looks = LiveMaw.Skins_("Models/live_gaunt_atlas", FilterMode.Bilinear); m.Skin = m.Looks[0];
            return _model = m;
        }

        // ---- one Gaunt: where its hands and feet stand and how its body hangs ----
        internal struct Spring
        {
            public float X, V;
            public void Go(float to, float hz, float damp, float dt) { float w = 6.2831853f * hz; V += ((to - X) * w * w - 2f * damp * w * V) * dt; X += V * dt; }
        }
        struct Foot { public bool Up, Aimed, Rough; public float X, Y, Yaw, FromX, FromY, FromYaw, ToX, ToY, ToYaw, T, Long, Lift, Stride, Aside, Heel, Lean, Z, FromZ, ToZ, Apex; }
        sealed class Body
        {
            public float At = -9f, X, Y, Px, Py, Vx, Vy, Fast, Yaw, Turn, Hunt, Open, Look, Nod, SinceLift, Life; public bool Set, Near; public int Next, Steps, Seed; public readonly Foot[] Feet = new Foot[Limbs];
            public readonly List<Low> Near2 = new List<Low>(); public int NearX = -1, NearY = -1; public Spring Fwd, Side, Up, Roll, Pitch, Twist, Bend, Rise, Slope;
            public string Kind; public float Struck = -9f, ActAt = -9f, Weight; public Act Now, From; public float FromWeight;
            public readonly P[] V = new P[512], N = new P[512]; public readonly P[][] Joint = { new P[4], new P[4], new P[4], new P[4], new P[4] };
            public int Smeared; public P Tip; public float TipAt = -9f; public readonly P[] SmearTip = new P[Smears], SmearRoot = new P[Smears]; public readonly float[] SmearAt = new float[Smears]; public bool Broke; public readonly P[] Claw = new P[Limbs]; public readonly bool[] Torn = new bool[Limbs]; public readonly P[] Pole = new P[Limbs], Elbow = new P[Limbs]; public readonly float[] Tight = new float[Limbs], Swing = new float[Limbs]; public bool Fresh = true; public float Quick; public float Prey = 99f, Crouch, Still, Brace, Away, Rough, NearAt = -9f, Hook, HookX, HookY, HookZ, SeenAt = -9f, LookAt = -9f, Climb = 1f, Died = -1f, Fall; public bool Has;
        }
        static readonly Dictionary<Mutant, Body> Bodies = new Dictionary<Mutant, Body>();

        // how it goes (tiles are 32 units; speeds are in the stretched space, so up and down the screen count double)
        /// <summary>How near its prey must be, in tiles, for the third arm to open, and how far away for it to fold again.</summary>
        public const float ArmAt = 6.5f, ArmOff = 8.5f;
        static float Stride(float v) => Mathf.Lerp(18f, 40f, Mathf.Clamp01((v - 30f) / 80f));                    // how far a foot slides back under it before it is moved
        static float Duty(float v) => Mathf.Lerp(0.76f, 0.50f, Mathf.Clamp01((v - 30f) / 160f));                 // how much of the time it stands: strolling one limb moves at a time, at full speed the steps overlap
        /// <summary>Nothing solid between it and him, by the game's own line of sight, on whichever machine draws it.</summary>
        static bool Sees(float x, float y, float px, float py) { var grid = GameServices.Grid; return grid == null || grid.CheckLineOfSight(Mathf.FloorToInt(x), Mathf.FloorToInt(y), Mathf.FloorToInt(px), Mathf.FloorToInt(py)); }
        internal static float Wrap(float a) { a = Mathf.Repeat(a + Mathf.PI, 2f * Mathf.PI); return a - Mathf.PI; }
        internal static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
        /// <summary>Chance of its own (the game's dice must not feel that it is drawn): -1..1.</summary>
        static float Odd(Body b, int salt) { uint h = (uint)(b.Seed * 73856093 ^ b.Steps * 19349663 ^ salt * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 32767.5f - 1f; }
        /// <summary>Where a hand or foot belongs under it. Standing they are set apart, and wider still while it strikes, so that its shape stays clear from every side.</summary>
        static P Home(Model m, int k, Body b) { var j = m.J[k][3]; bool fore = k < 2; float wide = Mathf.Max(b.Still * 0.8f, b.Brace); return new P(j.x + (fore ? 4f : 3f) * b.Hunt * (1f - wide) + (fore ? 3f : -4f) * wide, j.y * (1f + 0.08f * b.Hunt + (fore ? 0.42f : Mathf.Lerp(0.55f, -0.35f, b.Away)) * wide), j.z); }

        /// <summary>Its part of a frame: the limbs and the body move on by however long it has been. Called by the view; a second call at the same time changes nothing.</summary>
        static Body Tick(Mutant m, Model model, float now)
        {
            if (!Bodies.TryGetValue(m, out var b)) { if (Bodies.Count > 40) Bodies.Clear(); Bodies[m] = b = new Body { Seed = CombatantUtil.StableId(m) & 0xffff }; }
            if (b.Set && now == b.At) { b.Quick = 0f; return b; }
            var (cx, cy) = Rt.Centre(m); Around(b, m, cx, cy, now); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At; b.Has = LiveMutants.Prey(m, cx, cy, out float px, out float py); if (b.Has) { b.Px = px * Unit; b.Py = -py * Unit / Sin; b.Prey = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy)); }
            if (b.Has && m.IsAggroed && m.IsAlive() && (b.LookAt > b.Life || b.Life - b.LookAt > 0.15f)) { b.LookAt = b.Life; if (Sees(cx, cy, px, py)) b.SeenAt = b.Life; }
            float jump = Mathf.Abs(x - b.X) + Mathf.Abs(y - b.Y) * Sin;
            if (!m.IsAlive())
            {
                if (b.Died < 0f) { bool seen = b.Set && dt >= 0f && dt < 0.4f; if (!seen) Stand(b, m, model, x, y); b.Died = seen ? now : now - 9f; for (int k = 0; k < Limbs; k++) { ref var f = ref b.Feet[k]; f.FromX = f.X; f.FromY = f.Y; f.FromYaw = f.Yaw; } }          // first seen lying: it lies
                Fallen(b, model, now);
            }
            else if (!b.Set || dt < 0f || dt > 0.4f || jump > 0.8f * Unit || b.Died >= 0f) Stand(b, m, model, x, y);
            else
            {
                int n = Mathf.Clamp(Mathf.CeilToInt(dt * 60f - 0.01f), 1, 24); float sx = b.X, sy = b.Y;
                for (int i = 1; i <= n; i++) Move(b, m, model, sx + (x - sx) * i / n, sy + (y - sy) * i / n, dt / n);
            }
            b.Quick = 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / 0.04f); b.At = now; Strike(b, m, model, now); return b;
        }
        static void Stand(Body b, Mutant m, Model model, float x, float y)
        {
            bool first = !b.Set; b.Set = b.Fresh = true; b.X = x; b.Y = y; b.Vx = b.Vy = b.Turn = b.Fast = 0f; b.Fwd = b.Side = b.Up = b.Roll = b.Pitch = b.Twist = b.Bend = b.Rise = b.Slope = default; b.Hunt = m.IsAggroed ? 1f : 0f; b.Crouch = 0f; b.Still = 1f; b.Brace = 0f; b.SinceLift = 1f; b.Died = -1f; b.Fall = 0f; b.Climb = 1f; b.Look = b.Nod = 0f;
            if (m.IsAggroed && b.Has) b.Yaw = Mathf.Atan2(b.Py - y, b.Px - x); else if (first) b.Yaw = UnitSprites.Flipped(m) ? Mathf.PI : 0f;
            b.Away = Ease((Mathf.Sin(b.Yaw) - 0.25f) / 0.40f);
            for (int k = 0; k < Limbs; k++) { var h = Turned(Home(model, k, b), b.Yaw); b.Feet[k] = new Foot { X = x + h.x, Y = y + h.y, Yaw = b.Yaw }; }
        }
        internal static P Turned(P p, float yaw) { float c = Mathf.Cos(yaw), s = Mathf.Sin(yaw); return new P(p.x * c - p.y * s, p.x * s + p.y * c, p.z); }

        static void Move(Body b, Mutant m, Model model, float x, float y, float dt)
        {
            if (dt <= 0f) return; b.Life += dt; b.SinceLift += dt;
            float soft = 1f - Mathf.Exp(-dt / 0.06f), ax = b.Vx, ay = b.Vy; b.Vx += ((x - b.X) / dt - b.Vx) * soft; b.Vy += ((y - b.Y) / dt - b.Vy) * soft; b.X = x; b.Y = y;
            float v = Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy); b.Fast += (v - b.Fast) * (1f - Mathf.Exp(-dt / 0.12f)); bool going = v > 9f, striking = b.Kind != null;
            b.Hunt = Mathf.MoveTowards(b.Hunt, m.IsAggroed ? 1f : 0f, dt / 0.45f);
            float pace = Mathf.Clamp01(v / 50f); b.Crouch += (b.Hunt * pace - b.Crouch) * (1f - Mathf.Exp(-dt / 0.16f)); b.Still += (1f - pace - b.Still) * (1f - Mathf.Exp(-dt / 0.20f)); b.Brace = Mathf.MoveTowards(b.Brace, b.Kind != null ? 1f : 0f, dt / 0.12f);          // low when it goes; when it stops it stands up with its limbs apart
            b.Away = Ease((Mathf.Sin(b.Yaw) - 0.25f) / 0.40f);
            // it turns where it goes, or to its prey when it stands
            float want = b.Yaw; if (going && !striking) want = Mathf.Atan2(b.Vy, b.Vx); else if ((striking || m.IsAggroed) && b.Has) want = Mathf.Atan2(b.Py - y, b.Px - x);
            float off = Wrap(want - b.Yaw), rate = Mathf.Clamp(off * 9f, -8f, 8f); b.Turn += (rate - b.Turn) * (1f - Mathf.Exp(-dt / 0.05f)); b.Yaw = Wrap(b.Yaw + b.Turn * dt);
            float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), dx = b.Vx + c * 12f, dy = b.Vy + s * 12f, dl = Mathf.Sqrt(dx * dx + dy * dy) + 1e-3f, go = Mathf.Clamp01(v / 24f), fast = Mathf.Max(v, b.Fast * 0.6f);
            dx /= dl; dy /= dl;
            float stride = Mathf.Lerp(20f, Stride(fast), 0.4f + 0.6f * b.Hunt), duty = Duty(fast), cycle = stride / (duty * Mathf.Max(fast, 24f)), swing = Mathf.Clamp((1f - duty) * cycle * Mathf.Lerp(1f, 0.75f, Mathf.Clamp01((fast - 40f) / 60f)), 0.13f, 0.34f);

            bool climbs = Lows.Count > 0 && Rough(x, y), slow = climbs && v < 52f; if (slow) { stride = Mathf.Min(stride, 26f); swing = Mathf.Max(swing, 0.34f); }          // over something: shorter reaches, slower, one limb at a time
            b.Rough += ((climbs && (b.Rise.X > 2f || HeightAt(x + dx * 24f, y + dy * 24f) > 0f) ? 1f : 0f) - b.Rough) * (1f - Mathf.Exp(-dt / 0.15f));
            // ---- the feet ----
            int up = 0; for (int k = 0; k < Limbs; k++) if (b.Feet[k].Up) up++;
            for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; if (!f.Up) { f.T += dt; continue; }          // (standing: how long already)
                if (f.Apex <= 0f) f.Long = Mathf.Min(f.Long, Mathf.Max(swing * 1.25f, 0.12f)); f.T += dt / f.Long; float left = (1f - f.T) * f.Long;
                if (f.T < 0.8f)          // until it is nearly down it still looks for its spot: ahead of where the body will be by then, half a stride and as it will be turned
                {
                    float yaw = b.Yaw + Mathf.Clamp(b.Turn * Mathf.Max(left, 0f), -0.7f, 0.7f); var h = Turned(Home(model, k, b), yaw); float lead = go * stride * 0.5f * f.Stride;
                    var hip = Turned(model.J[k][0], yaw); float gx = h.x + dx * lead - dy * f.Aside - hip.x, gy = h.y + dy * lead + dx * f.Aside - hip.y, reach = Mathf.Sqrt(gx * gx + gy * gy), can = k < 2 ? 34f : 28f; if (reach > can) { gx *= can / reach; gy *= can / reach; }          // no farther than it can reach
                    float tx = x + b.Vx * left + hip.x + gx, ty = y + b.Vy * left + hip.y + gy, ta = yaw + (k % 2 == 0 ? -0.10f : 0.10f) + 0.02f * f.Aside, mind = f.Aimed ? 1f - Mathf.Exp(-dt / 0.05f) : 1f; f.Aimed = true;          // it does not change its mind in an instant
                    if (f.Rough)          // near something low: its place is chosen by the middle of the hand; one that goes up, down or over is settled as it lifts, one on the free floor only keeps clear
                    {
                        float half = k < 2 ? 3.9f : 2.9f, ux = Mathf.Cos(ta) * half, uy = Mathf.Sin(ta) * half, gx1 = tx + ux, gy1 = ty + uy;
                        if (f.T > 0.10f && f.Apex > 0f) { tx = f.ToX; ty = f.ToY; ta = f.ToYaw; }
                        else if (f.T > 0.10f) { Hold(ref gx1, ref gy1, out float in1, false); if (in1 > 0f || Between(f.FromX, f.FromY, gx1, gy1) > 0f) { tx = f.ToX; ty = f.ToY; } else { tx = gx1 - ux; ty = gy1 - uy; } }
                        else if (k < 2 && Lean(x, y, dx, dy, ref gx1, ref gy1, out f.ToZ)) { tx = gx1 - ux; ty = gy1 - uy; mind = 1f; f.Apex = Mathf.Max(f.FromZ, f.ToZ) + 6f; f.Long = Mathf.Max(f.Long, 0.42f); }          // both hands on the body it goes over
                        else { Grab(f.FromX + ux, f.FromY + uy, ref gx1, ref gy1, x, y, dx, dy); Hold(ref gx1, ref gy1, out f.ToZ, HeightAt(x, y) > 0f || HeightAt(x + dx * 26f, y + dy * 26f) > 0f && Forward(x, y, gx1, gy1, dx, dy), dx, dy); if (f.ToZ == 0f && HeightAt(x, y) > 8f && (!going || (gx1 - x) * dx + (gy1 - y) * dy < 6f)) Perch(x, y, ref gx1, ref gy1, out f.ToZ); tx = gx1 - ux; ty = gy1 - uy; mind = 1f; float over = Mathf.Max(Between(f.FromX, f.FromY, gx1, gy1), Mathf.Max(f.FromZ, f.ToZ)); f.Apex = over > 0f ? over + 6f : 0f; if (over > 8f) f.Long = Mathf.Max(f.Long, 0.50f); }
                    }
                    f.ToX += (tx - f.ToX) * mind; f.ToY += (ty - f.ToY) * mind; f.ToYaw += Wrap(ta - f.ToYaw) * mind;
                }
                float e = Over(ref f, f.T); f.X = Mathf.Lerp(f.FromX, f.ToX, e); f.Y = Mathf.Lerp(f.FromY, f.ToY, e); f.Yaw = f.FromYaw + Wrap(f.ToYaw - f.FromYaw) * e;
                if (f.T < 1f) continue;
                f.Up = false; f.T = 0f; f.X = f.ToX; f.Y = f.ToY; f.Z = f.ToZ; up--;          // down: the body drops onto it, and a hand hauls it forward
                float hard = Mathf.Clamp01(fast / 90f); b.Up.V -= (k < 2 ? 22f : 13f) * (0.35f + 0.65f * hard); b.Roll.V += (k % 2 == 0 ? -1f : 1f) * 0.5f * hard; if (k < 2) { b.Fwd.V += 26f * hard; b.Pitch.V += 0.5f * hard; }
            }
            // which limb has been left behind the most? going somewhere, the next in the crawl's order goes first whenever any of them wants to, unless one would be torn
            int best = -1; float most = 0f; bool must = false;
            for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; if (f.Up || k == 0 && b.Now.R.Part > 0.01f || k == 1 && b.Now.L.Part > 0.01f) continue; var h = Turned(Home(model, k, b), b.Yaw); float ex = f.X - x - h.x, ey = f.Y - y - h.y, back = -(ex * dx + ey * dy), side = Mathf.Abs(ex * dy - ey * dx), cross = Mathf.Max(0f, (k % 2 == 0 ? 1f : -1f) * (-ex * s + ey * c) - 8f) / 7f;          // cross: it stands under the other half of the body
                float need = going ? back / (stride * 0.5f) + side / 26f : Mathf.Sqrt(ex * ex + ey * ey) / 6.5f; need += Mathf.Abs(Wrap(f.Yaw - b.Yaw)) / 1.6f + cross;
                var hip = Turned(model.J[k][0], b.Yaw); float rx = f.X - x - hip.x, ry = f.Y - y - hip.y; float can2 = k < 2 ? 34f : 28f, used = climbs ? Used(b, model, k, rx, ry, f.Z) : 0f; bool far = f.T > 0.05f && (climbs ? used > (f.Z > 0f ? 0.76f : 0.82f) : rx * rx + ry * ry > can2 * can2);
                if (far) need += (climbs ? used > 0.89f : rx * rx + ry * ry > (k < 2 ? 37f * 37f : 31f * 31f)) ? 3f : 1.5f; if (going && !far && k != Order[b.Next]) need -= 0.10f; if (b.Feet[k ^ 1].Up) need -= far ? 0.2f : 1.2f;          // never both hands or both feet, unless it would be torn
                if (need > most) { most = need; best = k; must = far; }
            }
            int turn1 = Order[b.Next]; if (going && !must && most >= 1f && !b.Feet[turn1].Up && !b.Feet[turn1 ^ 1].Up && b.Feet[turn1].T > 0.06f && !(turn1 == 0 && b.Now.R.Part > 0.01f || turn1 == 1 && b.Now.L.Part > 0.01f)) best = turn1;
            int may = fast < 48f ? 1 : 2; float gap = cycle * 0.25f * 0.7f;
            if (b.Climb < 1f) best = -1;
            if (striking) { may = 2; gap = 0.07f; }          // it sets its limbs apart quickly, before the blow
            if (slow) { may = 1; gap = Mathf.Max(gap, 0.10f); }
            if (best >= 0 && most >= 1f && (up < may && b.SinceLift >= gap || must && up < (most > 2.6f ? slow ? 2 : 3 : slow ? 1 : 2) && b.SinceLift > 0.03f)) Lift(b, best, going ? swing : striking ? 0.17f : 0.26f, fast);

            // ---- the trunk hangs between the limbs that stand ----
            float fr = Ahead(b, 0, c, s), fl = Ahead(b, 1, c, s), hunt = b.Crouch * (1f - b.Weight), carry = 0f, sag = 0f, sideways = 0f; int down = 0;
            for (int k = 0; k < Limbs; k++) { ref var f = ref b.Feet[k]; if (f.Up) continue; down++; float ox = f.X - x, oy = f.Y - y, lx = ox * c + oy * s, ly = -ox * s + oy * c; var h = Home(model, k, b); carry += (k % 2 == 0 ? -1f : 1f) * (k < 2 ? 0.65f : 0.35f); sag += Mathf.Abs(lx - h.x) + Mathf.Abs(ly - h.y); sideways += ly; }
            if (down > 0) { sag /= down; sideways /= down; }
            float speed = Mathf.Clamp01(v / 90f), pull = ((b.Vx - ax) * c + (b.Vy - ay) * s) / dt, lean = Mathf.Clamp(b.Turn * (0.25f + 0.75f * speed), -7f, 7f);
            b.Fwd.Go(Mathf.Clamp(-pull * 0.012f, -4.5f, 4.5f), 2.2f, 0.42f, dt); b.Side.Go(Mathf.Clamp(sideways * 0.10f + lean * 0.35f, -4f, 4f), 2.4f, 0.55f, dt);
            b.Up.Go(3f * b.Still - Mathf.Min(sag * 0.10f, 3.2f * (1f - 0.7f * b.Still)) + 0.5f * Mathf.Sin(b.Life * 2.1f + b.Seed) * (1f - speed), 3.1f, 0.38f, dt);
            b.Roll.Go((0.05f + 0.10f * hunt) * Mathf.Clamp(carry, -1f, 1f) - lean * 0.035f, 2.6f, 0.5f, dt);
            b.Pitch.Go(Mathf.Clamp(-pull * 0.00035f, -0.12f, 0.12f), 2.4f, 0.45f, dt);
            b.Twist.Go(Mathf.Clamp((fr - fl) * 0.0042f, -0.16f, 0.16f) + lean * 0.022f, 2.8f, 0.6f, dt);
            b.Bend.Go(Mathf.Clamp(lean * 0.75f, -4f, 4f), 2.6f, 0.65f, dt);

            Carry(b, model, dt);

            // ---- the skull and the third arm go by themselves ----
            float look = 0.22f * Mathf.Sin(b.Life * 0.7f + b.Seed) + 0.12f * Mathf.Sin(b.Life * 1.9f), nod = 0f;
            bool sees = m.IsAggroed && b.Has && b.Life - b.SeenAt < 0.5f;          // it follows what it can see; cut off from him the skull comes round to the front and searches
            if (sees) { var n = Turned(Neck, b.Yaw); look = Mathf.Clamp(Wrap(Mathf.Atan2(b.Py - y - n.y, b.Px - x - n.x) - b.Yaw), -1.25f, 1.25f); nod = Mathf.Clamp01(1f - b.Prey / 4f) * -0.12f; }
            float quick = 1f - Mathf.Exp(-dt / (sees ? 0.09f : 0.30f)); b.Look += (look - b.Look) * quick; b.Nod += (nod - b.Nod) * quick;
            b.Near = sees && !(climbs && (b.Rise.X > 2f || Between(x, y, x + dx * 80f, y + dy * 80f) > 0f)) && b.Prey < (b.Near ? ArmOff : ArmAt);          // (climbing it needs the arm: folded, or on the edge)
            Edge(b, dt); b.Open = Mathf.MoveTowards(b.Open, b.Near ? 1f : 0f, dt / 0.45f);
        }
        static bool Forward(float x, float y, float tx, float ty, float dx, float dy) => (tx - x) * dx + (ty - y) * dy > -4f;          // (a hind foot still behind stays down until its turn)
        static float Ahead(Body b, int k, float c, float s) => (b.Feet[k].X - b.X) * c + (b.Feet[k].Y - b.Y) * s;
        static void Lift(Body b, int k, float swing, float fast)
        {
            ref var f = ref b.Feet[k]; b.Steps++; f.Up = true; f.Aimed = false; f.Rough = Lows.Count > 0 && Rough(b.X, b.Y); f.T = 0f; f.FromZ = f.ToZ = f.Z; f.Apex = f.Z > 0f ? f.Z + 6f : 0f; f.FromX = f.ToX = f.X; f.FromY = f.ToY = f.Y; f.FromYaw = f.ToYaw = f.Yaw;
            f.Long = swing * (1f + 0.13f * Odd(b, 1)); f.Stride = 1f + 0.16f * Odd(b, 2); f.Aside = 2.2f * Odd(b, 3); b.Swing[k] = 1f + 0.25f * Odd(b, 5); f.Lift = (k < 2 ? 7f : 4.5f) * (1f + 0.25f * Odd(b, 4)) * Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(fast / 60f));
            for (int i = 0; i < 4; i++) if (Order[i] == k) b.Next = (i + 1) % 4; b.SinceLift = 0f;
        }

        // ---- the attacks: the clips' own poses at the clips' own times, eased into from whatever it was doing and out again ----
        const float EaseIn = 0.16f, EaseOut = 0.28f;
        static void Strike(Body b, Mutant m, Model model, float now)
        {
            Act pose = default; string kind = null;
            if (b.Died < 0f && MutantAttack.ClipOf(m, out string k, out float start) && (k == "stab" || k == "swipe") && MutantAttack.Anim(Gaunt.Name, k) is ElderClips.ComboAnim a)
            {
                kind = k; if (b.Kind != k || b.Struck != start) { b.From = b.Now; b.FromWeight = b.Weight; b.ActAt = start; b.Struck = start; }
                float ms = (now - start) * 1000f, toUs = Mathf.Clamp01((-Mathf.Sin(b.Yaw) - 0.30f) / 0.35f); if (k == "swipe") pose = Rake(ms, a.Contacts); else { pose = Lunge(ms, a.Contacts); if (toUs > 0f) pose = Act.Mix(pose, Hack(ms), Ease(toUs)); }
            }
            if (kind != null) { }
            else if (b.Died >= 0f)
            {
                kind = "dead"; if (b.Kind != kind) { b.From = b.Now; b.FromWeight = b.Weight; b.ActAt = b.Died; }
                float side = (b.Seed & 1) == 0 ? 1f : -1f; pose = new Act { Hx = 1f, Hz = 1.5f, Jaw = -0.30f, Nod = -0.02f, Tilt = side * 0.75f, Arm = new Throw { X = 2f, Y = -36f, Z = 6f, Part = 1f } };
            }
            else if (Gaunt.Pose(m) == "scream")
            {
                kind = "scream"; float ago = Gaunt.PoseMs(m) / 1000f; if (b.Kind != kind || Mathf.Abs(now - ago - b.Struck) > 0.2f) { b.From = b.Now; b.FromWeight = b.Weight; b.ActAt = b.Struck = now - ago; }          // (a friend's snapshots wobble by a few hundredths: he keeps his first)
                pose = Scream(now - b.Struck, Gaunt.ScreamAt(m));
            }
            else if (b.Kind != null && kind == null) { b.From = b.Now; b.FromWeight = b.Weight; b.ActAt = now; }
            b.Kind = kind; float t = Ease((now - b.ActAt) / (kind == "dead" ? 0.6f : kind != null ? EaseIn : EaseOut)); b.Now = Act.Mix(b.From, pose, t); b.Weight = Mathf.Lerp(b.FromWeight, kind != null ? 1f : 0f, t);
            b.Climb = Gaunt.Pose(m) == "rise" && m.IsAlive() ? Mathf.Clamp01(Gaunt.PoseMs(m) / 1000f / ElderClips.Seconds(Gaunt.Name, "rise")) : 1f;
        }
        // 2026-12-30 (Yan: "the gaunt doesn't have all his old moves"): his old stab and swipe, as big as they were drawn: whole poses with the weight of the body behind them, at the same moments as before
        static Act Blow(float side, float x, float y, float z, float fwd, float low, float rear, float roll, float twist, float jaw, float near = 0f) { var t = new Throw { X = x, Y = y * side, Z = z, Part = 1f }; var a = new Act { Fwd = fwd, Low = low, Rear = rear, Roll = -roll * side, Twist = -twist * side, Jaw = jaw, Near = near, Tilt = 0.22f * side, Nod = -rear * 0.3f, Arm = new Throw { X = -16f, Y = -26f, Z = 62f, Part = 0.8f } }; if (side < 0f) a.R = t; else a.L = t; return a; }
        /// <summary>The stab: the body coils back over its haunches with the hand drawn in behind it, and then all of it goes into one straight arm, right hand, left hand. It holds there, shaking, before it takes the arm back.</summary>
        static Act Lunge(float ms, int[] hits) => ms < hits[0] + 190f ? Thrust(ms, 0f, hits[0], -1f) : Thrust(ms, hits[0] + 190f, hits[1], 1f);
        static Act Thrust(float ms, float from, float hit, float side)
        {
            var back = Blow(side, -21f, 19f, 44f, -7f, 4f, 0.26f, -0.16f, -0.50f, -0.12f); var full = Blow(side, 50f, 9f, 34f, 8f, -6f, -0.15f, 0.14f, 0.46f, -0.62f); if (side < 0f) back.L = new Throw { X = 24f, Y = 13f, Z = 20f, Part = 1f }; else back.R = new Throw { X = 24f, Y = -13f, Z = 20f, Part = 1f }; float drawn = from + (hit - from) * 0.45f, let = hit - 85f;
            if (ms < drawn) return Act.Mix(default, back, Ease((ms - from) / (drawn - from))); if (ms < let) { back.Fwd -= 1.5f * (ms - drawn) / (let - drawn); return back; } back.Fwd -= 1.5f; if (ms < hit) { float t = (ms - let) / 85f; return Act.Mix(back, full, t * t); }
            if (ms < hit + 120f) { full.Shake = 1f; full.R.Z += 1.2f * Mathf.Sin(ms * 0.09f); full.L.Z += 1.2f * Mathf.Sin(ms * 0.09f); return full; } return Act.Mix(full, default, Ease((ms - hit - 120f) / (side < 0f ? 70f : 280f)));
        }
        /// <summary>The swipe: it rears up with one hand high over its skull, holds, and rakes it down through whoever stands there into the floor; then the same hand tears back up.</summary>
        static Act Rake(float ms, int[] hits)
        {
            const float s = -1f; var up = Blow(s, -6f, 21f, 80f, -5f, 7f, 0.44f, -0.16f, -0.34f, -0.25f); var hit = Blow(s, 48f, 8f, 47f, 7f, 0f, 0.02f, 0.10f, 0.16f, -0.60f, 0.6f); var down = Blow(s, 32f, -19f, 3f, 8f, -8f, -0.24f, 0.30f, 0.52f, -0.50f); var low = Blow(s, 6f, -27f, 9f, 5f, -8f, -0.10f, 0.26f, 0.62f, -0.15f); var tear = Blow(s, 49f, 6f, 40f, 8f, -2f, 0.02f, -0.02f, 0.05f, -0.60f, 0.6f); var high = Blow(s, 20f, 30f, 78f, 6f, 6f, 0.38f, -0.20f, -0.42f, -0.60f);
            up.Arm = new Throw { X = -14f, Y = -8f, Z = 84f, Part = 1f }; hit.Arm = new Throw { X = 34f, Y = -4f, Z = 72f, Part = 1f }; down.Arm = new Throw { X = 58f, Y = 2f, Z = 24f, Part = 1f }; low.Arm = new Throw { X = 30f, Y = 14f, Z = 30f, Part = 1f }; tear.Arm = new Throw { X = 44f, Y = 6f, Z = 34f, Part = 1f }; high.Arm = new Throw { X = 26f, Y = -14f, Z = 82f, Part = 1f }; up.L = new Throw { X = 17f, Y = 13f, Z = 27f, Part = 1f }; high.L = new Throw { X = 20f, Y = 14f, Z = 26f, Part = 1f };          // the third arm comes down half a beat behind the hand; reared up, neither hand is on the floor
            float h0 = hits[0], h1 = hits[1]; if (ms < h0 * 0.48f) return Act.Mix(default, up, Ease(ms / (h0 * 0.48f))); if (ms < h0 - 95f) { up.Shake = 0.5f; return up; } if (ms < h0) { float t = (ms - h0 + 95f) / 95f; return Act.Mix(up, hit, t * t); }
            if (ms < h0 + 65f) return Act.Mix(hit, down, (ms - h0) / 65f); if (ms < h0 + 190f) return down; if (ms < h1 - 200f) return Act.Mix(down, low, Ease((ms - h0 - 190f) / (h1 - h0 - 390f))); if (ms < h1 - 85f) return low; if (ms < h1) { float t = (ms - h1 + 85f) / 85f; return Act.Mix(low, tear, t * t); }
            if (ms < h1 + 75f) return Act.Mix(tear, high, (ms - h1) / 75f); if (ms < h1 + 230f) return high; return Act.Mix(high, default, Ease((ms - h1 - 230f) / 380f));
        }
        /// <summary>The smear a striking claw leaves, as on his old swipe: the last tenth of a second of its way, wrist to claw, in his own bone colour, fading.</summary>
        const float SmearTime = 0.11f; const int Smears = 12;
        static void Smear(Body b, float now)
        {
            int k = b.Kind != "stab" && b.Kind != "swipe" ? -1 : b.Now.R.Part > 0.9f ? 0 : b.Now.L.Part > 0.9f ? 1 : -1; if (k < 0) { b.Smeared = 0; return; } var o = b.Joint[k]; var tip = o[3] + (o[3] - o[2]).One * 9f; var root = o[2]; var c = Turned(tip, b.Yaw); float since = now - b.TipAt, speed = since > 1e-4f ? (c - b.Tip).Length / since : 0f; if (since <= 1e-4f) return; b.Tip = c; b.TipAt = now; if (since > 0.2f || speed < 420f) return;
            for (int i = Mathf.Min(b.Smeared, Smears - 1); i > 0; i--) { b.SmearTip[i] = b.SmearTip[i - 1]; b.SmearRoot[i] = b.SmearRoot[i - 1]; b.SmearAt[i] = b.SmearAt[i - 1]; } b.SmearTip[0] = c; b.SmearRoot[0] = Turned(root + (tip - root) * 0.62f, b.Yaw); b.SmearAt[0] = now; b.Smeared = Mathf.Min(b.Smeared + 1, Smears);
        }
        /// <summary>The stab when it comes toward the camera, where a straight thrust shows nothing: the arm is hauled back high and held there, the shoulder drops and the claw is driven down past the skull at whoever stands in front.
        /// It lands on the clip's own two moments, right hand then left; it is only mixed in as the Gaunt faces us.</summary>
        static Act Hack(float ms) { var hits = ElderClips.Get(Gaunt.Name, "stab").Contacts; return ms < hits[0] + 170f ? Arm(ms, 0f, hits[0], -1f) : Arm(ms, hits[0] + 170f, hits[1], 1f); }
        static Act Arm(float ms, float from, float hit, float side)
        {
            Act At(float x, float y, float z, float fwd, float low, float rear, float roll, float twist, float near, float jaw) { var t = new Throw { X = x, Y = y * side, Z = z, Part = 1f }; var a = new Act { Fwd = fwd, Low = low, Rear = rear, Roll = -roll * side, Twist = -twist * side, Near = near, Jaw = jaw, Tilt = 0.30f * side, Nod = rear * 0.4f }; if (side < 0f) a.R = t; else a.L = t; return a; }
            var back = At(-13f, 25f, 65f, -3f, 1.5f, 0.24f, -0.20f, -0.30f, 0f, -0.1f); var over = At(34f, 17f, 62f, 3f, 2f, 0.10f, 0.05f, 0.10f, 0.4f, -0.3f); var down = At(55f, 10f, 5f, 7f, -4f, -0.10f, 0.26f, 0.24f, 1f, -0.5f);
            float raised = from + (hit - from) * 0.42f, let = hit - 100f, mid = hit - 52f;          // up, held, over the top, down
            if (ms < raised) return Act.Mix(default, back, Ease((ms - from) / (raised - from))); if (ms < let) { back.Low += 1.2f * (ms - raised) / (let - raised); return back; }
            back.Low += 1.2f; if (ms < mid) { float t = (ms - let) / (mid - let); return Act.Mix(back, over, t * t * (2f - t)); } if (ms < hit) { float t = (ms - mid) / (hit - mid); return Act.Mix(over, down, t * (1f + t) * 0.5f); } if (ms < hit + 80f) return down;
            return Act.Mix(down, default, Ease((ms - hit - 80f) / (side < 0f ? 90f : 260f)));
        }
        /// <summary>The call: a breath, chest up and the skull thrown back, the scream held and trembling; as the call lands (`at`) the third arm snaps out at whom it is for.</summary>
        static Act Scream(float t, float at)
        {
            var breath = new Act { Low = -4f, Rear = -0.06f, Nod = -0.25f, Fwd = -2f }; var howl = new Act { Low = 5f, Rear = 0.40f, Nod = 0.55f, Jaw = -0.55f, Fwd = -4f, Shake = 1f, Arm = new Throw { X = -8f, Y = -24f, Z = 58f, Part = 0.8f } };
            var point = new Act { Low = 1f, Rear = 0.08f, Nod = 0.05f, Jaw = -0.45f, Fwd = 3f, Shake = 0.35f, Arm = new Throw { X = 42f, Y = -10f, Z = 47f, Part = 1f } };
            if (t < 0.22f) return Act.Mix(default, breath, Ease(t / 0.22f)); if (t < at - 0.09f) return Act.Mix(breath, howl, Ease((t - 0.22f) / 0.30f)); return Act.Mix(howl, point, Ease((t - at + 0.09f) / 0.09f));
        }
        /// <summary>Dead: the arms go first, the body drops between the limbs and they slide out flat. It ends up differently each time (Seed), and lies.</summary>
        static void Fallen(Body b, Model m, float now)
        {
            float t = now - b.Died, slide = Ease((t - 0.12f) / 0.65f); b.Fall = Mathf.Clamp01((t - 0.04f) / 0.42f); b.Fall *= b.Fall; b.Turn = 0f;          // (its own clock stands still: set back to nothing, the third arm and the skull would jump)
            float bounce = t > 0.46f ? Mathf.Exp(-(t - 0.46f) * 9f) * Mathf.Abs(Mathf.Sin((t - 0.46f) * 15f)) * 2.2f : 0f, side = (b.Seed & 1) == 0 ? 1f : -1f;
            b.Up.X = Mathf.Lerp(b.Up.X, bounce, b.Fall); b.Roll.X = Mathf.Lerp(b.Roll.X, side * 0.30f, b.Fall * 0.2f + 0.8f * Ease((t - 0.2f) / 0.5f)); b.Pitch.X = 0.20f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.6f)); b.Twist.X = Mathf.Lerp(b.Twist.X, side * -0.12f, slide); b.Bend.X = Mathf.Lerp(b.Bend.X, side * 3f, slide); b.Fwd.X *= 1f - slide; b.Side.X *= 1f - slide;
            float rx = 9f * Mathf.Cos(b.Yaw), ry = 9f * Mathf.Sin(b.Yaw), rest = Mathf.Max(HeightAt(b.X, b.Y), Mathf.Max(HeightAt(b.X + rx, b.Y + ry), HeightAt(b.X - rx, b.Y - ry))); b.Rise.X = Mathf.Lerp(b.Rise.X, rest, b.Fall); b.Slope.X *= 1f - b.Fall; b.Hook = 0f;          // dead on top of something it lies over it
            b.Look = Mathf.Lerp(b.Look, side * 0.55f, slide * 0.3f); b.Nod *= 1f - slide; b.Open = Mathf.Max(0f, 1f - t * 4f) * b.Open;
            for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; f.Up = false; f.Z = HeightAt(f.X, f.Y); float s1 = k % 2 == 0 ? -1f : 1f, odd = Mathf.Sin(b.Seed * 1.7f + k * 2.3f); var hip = Turned(m.J[k][0], b.Yaw); float ang = b.Yaw + s1 * (k < 2 ? 0.75f + 0.35f * odd : 2.15f + 0.3f * odd), far = (k < 2 ? 41f : 31f) * (0.92f + 0.08f * odd);
                float tx = b.X + hip.x + Mathf.Cos(ang) * far, ty = b.Y + hip.y + Mathf.Sin(ang) * far, e = Ease((t - 0.12f - 0.05f * k) / 0.6f); f.X = Mathf.Lerp(f.FromX, tx, e); f.Y = Mathf.Lerp(f.FromY, ty, e); f.Yaw = f.FromYaw + Wrap(ang - f.FromYaw) * e;
            }
        }

        // ---- the pose ----
        static readonly M[] Turns = new M[20], Rings = new M[20]; static float _away; static M _trunk, _still; static P _at, _calm; static float _bend;
        static P OnTrunk(P p) { float e = (p.x - Mid.x) / 20f; p.y += _bend * e * e; return _trunk * (p - Mid) + Mid + _at; }
        static void Pose(Body b, Model m)
        {
            float w = b.Weight, h = b.Crouch * (1f - w), under = b.Climb < 1f ? 76f * (1f - Ease((b.Climb - 0.22f) / 0.62f)) - 2.5f * Mathf.Sin(b.Climb * 19f) * (1f - b.Climb) : 0f; ref var act = ref b.Now; h *= 1f - b.Fall; under += 25.5f * b.Fall;
            // seen from behind and standing it would be a squatting man: there it stays hunched, the trunk nearly level, the shoulder blades its highest point and the skull hung low before it
            float away = b.Fall > 0f || b.Climb < 1f ? 0f : Ease((Mathf.Sin(b.Yaw) - 0.25f) / 0.40f) * Mathf.Clamp01(Mathf.Max(b.Still, w)); _away = away; h = Mathf.Max(h, 0.55f * away); float rear = act.Rear * (1f - 0.85f * away) - 0.10f * away, low = Mathf.Lerp(act.Low, Mathf.Min(act.Low, 0f), away) - 1.0f * away;
            _still = M.Sy(0.15f * h - b.Slope.X - rear + 0.05f * b.Fall); _trunk = M.Sy(0.15f * h + b.Pitch.X - b.Slope.X - rear + 0.05f * b.Fall) * M.Sx(b.Roll.X + act.Roll) * M.Sz(b.Twist.X + act.Twist); _bend = b.Bend.X;
            _at = new P(b.Fwd.X + act.Fwd, b.Side.X, -1.2f - 8.5f * h + b.Up.X + low - under + b.Rise.X); _calm = new P(b.Fwd.X * 0.5f + act.Fwd, b.Side.X * 0.4f, -1.2f - 8.5f * h + b.Up.X * 0.25f + low - under + b.Rise.X);
            for (int k = 0; k < 5; k++) Limb(b, m, k, h); b.Fresh = false; Smear(b, b.At);
            for (int k = 0; k < 5; k++) for (int i = 0; i < 4; i++) Rings[k * 4 + i] = i == 0 ? Turns[k * 4] : M.Half(Turns[k * 4 + i - 1], Turns[k * 4 + i]);
            var neck = _still * (Neck - Mid) + Mid + _calm; float shiver = act.Shake * Mathf.Sin(b.Life * 71f); M head = M.Sz(0.05f * shiver) * Skull(b, act, h, 1f), throat = Skull(b, act, h, 0.45f), jaw = M.Sy(0.05f * Mathf.Sin(b.Life * 3.1f) - act.Jaw - 0.10f * b.Open); var hinge = m.Head + JawAt;
            P headAt = neck + new P(act.Hx + 1f * away, 0f, 3f * h * (1f - away) + act.Hz - 3.5f * away), throatAt = neck + new P(0.4f * act.Hx, 0f, 0.4f * (3f * h * (1f - away) + act.Hz - 3.5f * away));
            // the skin: every corner goes with its bone (written out: this is the loop that costs)
            float close = 0.38f * act.Near * Mathf.Clamp01((-Mathf.Sin(b.Yaw) - 0.30f) / 0.35f); int claw = act.R.Part > act.L.Part ? 0 : 1; var elbow = b.Joint[claw][1];          // there is no perspective here: the claw that comes at us is drawn larger, from the elbow on
            int bone = -1, ring = 0; M t = default; float px = 0f, py = 0f, pz = 0f, qx = 0f, qy = 0f, qz = 0f;
            for (int i = 0; i < m.V.Length; i++)
            {
                int n = m.Bone[i]; float x = m.V[i].x, y = m.V[i].y, z = m.V[i].z, nx = m.N[i].x, ny = m.N[i].y, nz = m.N[i].z;
                if (n != bone || m.Ring[i] != ring)
                {
                    bone = n; ring = m.Ring[i]; P from, to;
                    if (n == 0) { t = _trunk; from = Mid; to = Mid + _at; } else if (n == 1) { t = throat; from = Neck; to = throatAt; } else if (n == 2) { t = head; from = Neck; to = headAt; } else if (n == 3) { t = head * jaw; from = hinge; to = head * (hinge - Neck) + headAt; }
                    else { int k = (n - 4) / 4, l = (n - 4) % 4; t = ring != 0 ? Rings[n - 4] : Turns[n - 4]; from = m.J[k][l]; to = b.Joint[k][l]; }
                    px = from.x; py = from.y; pz = from.z; qx = to.x; qy = to.y; qz = to.z;
                }
                if (n == 0) { float e = (x - Mid.x) / 20f; y += _bend * e * e; }
                x -= px; y -= py; z -= pz; ref var v = ref b.V[i]; v.x = t.a * x + t.b * y + t.c * z + qx; v.y = t.d * x + t.e * y + t.f * z + qy; v.z = t.g * x + t.h * y + t.i * z + qz;
                if (close > 0f && n >= 5 + claw * 4 && n <= 7 + claw * 4) { v.x = elbow.x + (v.x - elbow.x) * (1f + close); v.y = elbow.y + (v.y - elbow.y) * (1f + close); v.z = elbow.z + (v.z - elbow.z) * (1f + close); }
                ref var w1 = ref b.N[i]; w1.x = t.a * nx + t.b * ny + t.c * nz; w1.y = t.d * nx + t.e * ny + t.f * nz; w1.z = t.g * nx + t.h * ny + t.i * nz;
            }
        }
        static M Skull(Body b, in Act act, float h, float w) => M.Sz(w * b.Look) * M.Sy(w * (0.03f * (1f - h) * Mathf.Sin(b.Life * 1.3f) - 0.10f * h - b.Nod - act.Nod * (1f - 0.8f * _away) + 0.12f * _away)) * M.Sx(w * act.Tilt + w * 0.10f * Mathf.Sin(b.Life * 0.9f + 1f) * (1f - 0.6f * h));

        static void Limb(Body b, Model m, int k, float h)
        {
            var j = m.J[k]; var o = b.Joint[k]; float L1 = m.L[k][0], L2 = m.L[k][1], L3 = m.L[k][2]; var a = OnTrunk(j[0]); int t = k * 4;
            if (k == X)          // cocked over the back, swaying after the body; close to its prey it opens and reaches for it over the skull
            {
                float slow = b.Life + b.Seed; var arm = _trunk * M.Sy(0.07f * Mathf.Sin(slow * 2.3f) + b.Up.X * 0.03f) * M.Sx(0.08f * Mathf.Sin(slow * 1.7f) - b.Roll.X * 0.6f); o[0] = a; o[1] = a + arm * (j[1] - j[0]); var fore = arm * M.Sy(0.16f * Mathf.Sin(slow * 1.9f + 1f)); o[2] = o[1] + fore * (j[2] - j[1]); var hand = fore * M.Sy(0.3f * Mathf.Sin(slow * 2.7f + 2f)); o[3] = o[2] + hand * (j[3] - j[2]);
                Turns[t] = arm; Turns[t + 1] = fore; Turns[t + 2] = Turns[t + 3] = hand;
                var to = Turned(new P(33f, -15f, 0f), b.Look * 0.75f); var reach = new Throw { X = to.x + 3f + 2.5f * Mathf.Sin(slow * 5.1f), Y = to.y, Z = 43f + 12f * b.Still + 2f * Mathf.Sin(slow * 3.7f), Part = Ease(b.Open) * (1f - 0.9f * b.Brace) }; var hit = b.Now.Arm;
                if (b.Hook > 0f) { var on = Turned(new P(b.HookX - b.X, b.HookY - b.Y, 0f), -b.Yaw); reach = Throw.Mix(reach, new Throw { X = on.x, Y = on.y, Z = b.HookZ + L3 * 0.7f, Part = 1f }, Ease(b.Hook)); }
                if (hit.Part > 0f) { float own = hit.Part / (hit.Part + reach.Part * (1f - hit.Part)); reach = new Throw { X = Mathf.Lerp(reach.X, hit.X, own), Y = Mathf.Lerp(reach.Y, hit.Y, own), Z = Mathf.Lerp(reach.Z, hit.Z, own), Part = Mathf.Max(reach.Part, hit.Part) }; }
                Reach(m, k, o, t, reach); return;
            }
            // the hand or foot: on its spot of the ground, heel coming up as it is left behind; in the air it swings through and opens for the ground
            ref var f = ref b.Feet[k]; bool front = k < 2; float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), ox = f.X - b.X, oy = f.Y - b.Y; var home = Home(m, k, b); var spot = new P(ox * c + oy * s, -ox * s + oy * c, j[3].z); if (f.Up) spot.y += (j[3].y > 0f ? 1f : -1f) * (front ? 11f : 6f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(f.T)) * b.Swing[k];          // it swings out round the body, not under its own shoulder
            float heel = 0f, lean = 0f, lift = 0f; spot.z += f.Z; if (b.Climb < 1f) spot.z -= (front ? 26f : 34f) * (1f - Ease((b.Climb - (front ? 0.16f + 0.13f * (k % 2) : 0.54f + 0.10f * (k % 2))) / 0.22f));          // climbing out: one hand, the other, then the feet
            if (!f.Up) { float u = Mathf.Clamp01(0.5f - (spot.x - home.x) / 40f); heel = 0.75f * Mathf.Pow(Mathf.Max(0f, (u - 0.74f) / 0.26f), 1.3f); lean = 0.22f - 0.5f * u; f.Heel = heel; f.Lean = lean; }
            if (b.Fall > 0f) { heel *= 1f - b.Fall; lean *= 1f - b.Fall; spot.z = Mathf.Lerp(spot.z, 1.6f + f.Z, b.Fall); }
            else if (f.Up) { float u = Mathf.Clamp01(f.T), arc = Mathf.Sin(Mathf.PI * u); lift = f.Lift * arc; heel = f.Heel * Mathf.Pow(1f - u, 1.4f) + 0.35f * arc; lean = f.Lean * (1f - u) + 0.22f * u - 0.25f * arc; }
            var turn = M.Sz(Wrap(f.Yaw - b.Yaw)); var paw = turn * M.Sy(heel); var tip = new P(front ? 7.7f : 5.7f, 0f, 0.1f - j[3].z); var d = spot + new P(0f, 0f, lift) + turn * tip - paw * tip;
            var shank = turn * (M.Sy(front ? heel * 0.6f - lean * 0.5f : -lean) * (j[2] - j[3])); var e = d + shank; var r = e - a; float tight = Ease((20f - r.Length) / 12f); tight = b.Tight[k] = b.Fresh ? tight : b.Tight[k] + (tight - b.Tight[k]) * b.Quick;
            if (tight > 0f) { float side = j[1].y > 0f ? 1f : -1f; e = d + (shank.One * (1f - tight) + new P(-0.80f, side * 0.30f, front ? 0.25f : 0.05f).One * tight).One * L3; r = e - a; }          // the foot right under the hip: the heel tips back and makes room, so the knee need not fold shut
            float far = r.Length, max = (L1 + L2) * 0.985f, min = Mathf.Abs(L1 - L2) + 0.4f; b.Torn[k] = false;
            if (far > max) { e = a + r * (max / far); e = d + (e - d).One * L3; r = e - a; far = r.Length; if (far > max) { b.Torn[k] = !f.Up; e = a + r * (max / far); d = e + (d - e).One * L3; r = e - a; far = max; } }          // the last of it: the hand comes off the ground before the arm is stretched
            if (far < min) { e = a + r.One * min; r = e - a; far = min; }
            float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var u1 = r * (1f / far); var pole = (_trunk * (j[1] - j[0])).One * (1f - h) + new P(front ? -0.25f : 0.35f, j[1].y > 0f ? 1f : -1f, 0.06f + 0.9f * b.Rough).One * Mathf.Max(h, b.Fall); if (!front && _away > 0f) pole = pole * (1f - _away) + new P(0.95f, j[1].y > 0f ? 0.40f : -0.40f, 0.10f) * _away;          // from behind the knees point forward, under the belly
            if (b.Fall > 0f) pole = pole * (1f - b.Fall) + new P(front ? -0.7f : 0.7f, j[1].y > 0f ? 0.7f : -0.7f, -0.15f) * b.Fall;
            float beside = Mathf.Max(0f, u1.Dot(pole.One)); beside *= beside * (1f - b.Fall); pole = pole * (1f - beside) + new P(-0.2f, 0f, 1f) * beside;          // straight out to its side a limb has its elbow up
            pole = b.Pole[k] = b.Fresh ? pole : b.Pole[k] + (pole - b.Pole[k]) * b.Quick; pole = (pole - u1 * pole.Dot(u1)).One; pole = b.Elbow[k] = b.Fresh ? pole : (b.Elbow[k] + (pole - b.Elbow[k]) * b.Quick).One; pole = (pole - u1 * pole.Dot(u1)).One;          // (and it never flips in an instant)
            b.Claw[k] = d + paw * tip; o[0] = a; o[1] = a + u1 * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)); o[2] = e; o[3] = d; for (int i = 0; i < 3; i++) Turns[t + i] = M.Between(j[i + 1] - j[i], o[i + 1] - o[i]); Turns[t + 3] = paw;
            if (k < 2) Reach(m, k, o, t, k == 0 ? b.Now.R : b.Now.L);
        }
        /// <summary>An arm thrown out: its wrist goes to a place, the hand follows the line of the forearm (gaunt_walk.py, reach).</summary>
        static void Reach(Model m, int k, P[] o, int t, Throw to)
        {
            if (to.Part < 0.01f) return; float q = to.Part, L1 = m.L[k][0], L2 = m.L[k][1], L3 = m.L[k][2]; var j = m.J[k]; var a = o[0]; var e = o[2] * (1f - q) + new P(to.X, to.Y, to.Z) * q; var r = e - a; float far = r.Length, max = (L1 + L2) * 0.985f, min = Mathf.Abs(L1 - L2) + 0.4f;
            if (far > max) { e = a + r * (max / far); far = max; } else if (far < min) { e = a + r.One * min; far = min; }
            var u = (e - a) * (1f / far); float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var pole = (o[1] - a).One; pole = pole * (1f - q) + (k == X ? new P(-0.62f, -0.45f, 0.64f) : new P(-0.55f, k == 0 ? -1f : 1f, 0.25f)) * q;          // the elbow goes out to the side, not across the skull
            if (k != X) { float beside = Mathf.Max(0f, u.Dot(pole.One)); beside *= beside * q; pole = pole * (1f - beside) + new P(-1f, 0f, 0.2f) * beside; }          // (an arm passing its own side keeps its elbow behind it)
            pole = (pole - u * pole.Dot(u)).One; var hand = ((o[3] - o[2]).One * (1f - q) + (e - (a + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)))).One * q).One; var was = Turns[t + 3];
            o[1] = a + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)); o[2] = e; o[3] = e + hand * L3; for (int i = 0; i < 3; i++) Turns[t + i] = M.Between(j[i + 1] - j[i], o[i + 1] - o[i]);
            Turns[t + 3] = q > 0.99f ? Turns[t + 2] : Blend(was, Turns[t + 2], q);
        }
        static M Blend(M A, M B, float q) { var D = B * A.Back; float t = Mathf.Acos(Mathf.Clamp((D.a + D.e + D.i - 1f) / 2f, -1f, 1f)); return t < 1e-3f ? A : M.Spin(new P(D.h - D.f, D.c - D.g, D.d - D.b), t * q) * A; }

        // ---- the drawing: turned, seen from 30 degrees up, far triangles first (as LiveGun) ----
        static readonly Vector3[] Verts = new Vector3[4096], Norms = new Vector3[4096]; static readonly Vector2[] Uvs = new Vector2[4096]; static readonly int[] Tris = new int[6144];
        static readonly float[] Sx = new float[512], Sy = new float[512], Sz = new float[512]; static readonly Vector3[] Way = new Vector3[512]; static readonly bool[] Seen = new bool[1024], Below = new bool[512]; static readonly float[] Keys = new float[2400]; static readonly int[] Items = new int[2400];
        /// <summary>The soft edge, in tiles: about a pixel and a half at 1080p, the skin's own colour a little darker, fading out.</summary>
        const float Rim = 0.018f;
        static bool Lies(Body b, Model m, int item, float c, float s)
        {
            P p; if (item >= 0) p = (b.V[m.F[item * 3]] + b.V[m.F[item * 3 + 1]] + b.V[m.F[item * 3 + 2]]) * (1f / 3f); else { int e = -1 - item; p = (b.V[m.Edge[e * 4]] + b.V[m.Edge[e * 4 + 1]]) * 0.5f; }
            return Hidden(p.x * c - p.y * s + b.X, p.x * s + p.y * c + b.Y, p.z);
        }
        static void Build(Body b, Model m, UnityEngine.Mesh mesh, Skin skin = null)
        {
            float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw); int nv = m.V.Length, nf = m.F.Length / 3, n = 0; var F = m.F; var E = m.Edge;
            bool floor = b.Climb < 1f || b.Fall > 0f;          // half in the ground, or lying on it: nothing is drawn under it
            for (int i = 0; i < nv; i++)          // right, up, toward us
            {
                var p = b.V[i]; Below[i] = floor && p.z <= 0f; if (Below[i]) p.z = 0f; float x = p.x * c - p.y * s, y = p.x * s + p.y * c; Sx[i] = x / Unit; Sy[i] = (p.z * Cos + y * Sin) / Unit; Sz[i] = (p.z * Sin - y * Cos) / Unit;
                var q = b.N[i]; x = q.x * c - q.y * s; y = q.x * s + q.y * c; Way[i] = new Vector3(x, q.z * Cos + y * Sin, y * Cos - q.z * Sin);          // Unity looks along +z: toward us is -z
            }
            for (int t = 0; t < nf; t++)
            {
                int i0 = F[t * 3], i1 = F[t * 3 + 1], i2 = F[t * 3 + 2]; bool seen = (Sx[i1] - Sx[i0]) * (Sy[i2] - Sy[i0]) - (Sx[i2] - Sx[i0]) * (Sy[i1] - Sy[i0]) > 0f && !(Below[i0] && Below[i1] && Below[i2]); Seen[t] = seen;
                if (seen) { Keys[n] = Sz[i0] + Sz[i1] + Sz[i2]; Items[n++] = t; }
            }
            for (int e = 0; e < m.Shade.Length; e++)          // an edge between a side we see and one we don't: the outline, or a limb in front of the body
            {
                int f = E[e * 4 + 2], g = E[e * 4 + 3]; if (Seen[f] == Seen[g] || Below[E[e * 4]] && Below[E[e * 4 + 1]]) continue; if (!Seen[f]) f = g; Keys[n] = Sz[F[f * 3]] + Sz[F[f * 3 + 1]] + Sz[F[f * 3 + 2]] - 1e-4f; Items[n++] = -1 - e;
            }
            Array.Sort(Keys, Items, 0, n); int vn = m.Corners, tn = 0;
            for (int i = 0; i < vn; i++) { int v = m.At[i]; Verts[i] = new Vector3(Sx[v], Sy[v], 0f); Norms[i] = Way[v]; } Array.Copy(m.AtUv, Uvs, vn);
            Behind = 0; bool low = Lows.Count > 0;
            for (int pass = low ? 0 : 1; pass < 2; pass++) { if (pass == 1) Behind = tn; for (int i = 0; i < n; i++)          // (what stands behind a low object is drawn first: LiveGaunt.Climb.cs)
            {
                if (low && Lies(b, m, Items[i], c, s) != (pass == 0)) continue;
                int t = Items[i]; if (t >= 0) { Tris[tn++] = m.Tri[t * 3]; Tris[tn++] = m.Tri[t * 3 + 2]; Tris[tn++] = m.Tri[t * 3 + 1]; continue; }          // clockwise = Unity's front
                int e = -1 - t; int va = E[e * 4], vb = E[e * 4 + 1], f = Seen[E[e * 4 + 2]] ? E[e * 4 + 2] : E[e * 4 + 3]; float ax = Sx[va], ay = Sy[va], bx = Sx[vb], by = Sy[vb], ex = bx - ax, ey = by - ay, l = Mathf.Sqrt(ex * ex + ey * ey); if (l < 1e-5f || vn > 4090) continue;
                float nx = ey / l, ny = -ex / l; int far = F[f * 3]; if (far == va || far == vb) far = F[f * 3 + 1]; if (far == va || far == vb) far = F[f * 3 + 2]; if ((Sx[far] - ax) * nx + (Sy[far] - ay) * ny > 0f) { nx = -nx; ny = -ny; }          // away from the side we see
                int shade = m.Shade[e]; float u0 = (shade % 8 * 32 + 3f) / 256f, u1 = (shade % 8 * 32 + 29f) / 256f, vv = 1f - (264f + shade / 8 * 12 + 6f) / 304f, ox = nx * Rim * 1.4f, oy = ny * Rim * 1.4f, ix = nx * Rim * 0.6f, iy = ny * Rim * 0.6f;
                Verts[vn] = new Vector3(ax - ix, ay - iy, 0f); Verts[vn + 1] = new Vector3(bx - ix, by - iy, 0f); Verts[vn + 2] = new Vector3(ax + ox, ay + oy, 0f); Verts[vn + 3] = new Vector3(bx + ox, by + oy, 0f); Norms[vn] = Norms[vn + 2] = Way[va]; Norms[vn + 1] = Norms[vn + 3] = Way[vb];
                Uvs[vn] = Uvs[vn + 1] = new Vector2(u0, vv); Uvs[vn + 2] = Uvs[vn + 3] = new Vector2(u1, vv); int p1 = 1, p2 = 2; if (ex * oy - ox * ey > 0f) { p1 = 2; p2 = 1; }
                Tris[tn++] = vn; Tris[tn++] = vn + p1; Tris[tn++] = vn + p2; Tris[tn++] = vn + 3; Tris[tn++] = vn + p2; Tris[tn++] = vn + p1; vn += 4;
            } }
            for (int i = 0; i + 1 < b.Smeared; i++)          // the smear, over everything, seen from both sides
            {
                float a0 = (b.At - b.SmearAt[i]) / SmearTime, a1 = (b.At - b.SmearAt[i + 1]) / SmearTime; if (a0 >= 1f || vn > 4090) break; a1 = Mathf.Min(1f, a1); const float vs = 1f - (264f + 12f + 6f) / 304f, us = 5f * 32f; void At(int n1, P p, float age) { Verts[n1] = new Vector3(p.x / Unit, (p.z * Cos + p.y * Sin) / Unit, 0f); Norms[n1] = new Vector3(0f, 0.3f, -0.95f); Uvs[n1] = new Vector2((us + Mathf.Lerp(9f, 28f, age)) / 256f, vs); }          // (shade 13: his palest bone)
                At(vn, b.SmearTip[i], a0); At(vn + 1, b.SmearTip[i + 1], a1); At(vn + 2, b.SmearRoot[i], a0); At(vn + 3, b.SmearRoot[i + 1], a1); Tris[tn++] = vn; Tris[tn++] = vn + 1; Tris[tn++] = vn + 2; Tris[tn++] = vn + 3; Tris[tn++] = vn + 2; Tris[tn++] = vn + 1; Tris[tn++] = vn; Tris[tn++] = vn + 2; Tris[tn++] = vn + 1; Tris[tn++] = vn + 3; Tris[tn++] = vn + 1; Tris[tn++] = vn + 2; vn += 4;
            }
            int cut = 0; if (skin != null)          // in the game what stands behind the cover is a piece of its own, drawn before the cover
            {
                cut = Behind; if (cut > 0) { if (skin.BackMesh == null) { skin.BackMesh = new UnityEngine.Mesh(); skin.BackMesh.MarkDynamic(); } var back = skin.BackMesh; back.Clear(); back.SetVertices(Verts, 0, vn); back.SetNormals(Norms, 0, vn); back.SetUVs(0, Uvs, 0, vn); back.SetTriangles(Tris, 0, cut, 0, false); back.bounds = new Bounds(Vector3.zero, new Vector3(8f, 8f, 1f)); } skin.Cut = cut;
            }
            mesh.Clear(); mesh.SetVertices(Verts, 0, vn); mesh.SetNormals(Norms, 0, vn); mesh.SetUVs(0, Uvs, 0, vn); mesh.SetTriangles(Tris, cut, tn - cut, 0, false); mesh.bounds = new Bounds(Vector3.zero, new Vector3(8f, 8f, 1f));
        }

        // ---- in the scene ----
        sealed class Skin { public GameObject Go, Back; public MeshRenderer R, BackR; public UnityEngine.Mesh Mesh, BackMesh; public UnityEngine.Material Lit, Flat; public Color Tint = Color.white; public Mutant Lying, Who; public int Cut; }
        static readonly Dictionary<SpriteRenderer, Skin> Skins = new Dictionary<SpriteRenderer, Skin>();
        /// <summary>Whether this one is drawn live now: the little Gaunt, alive or fallen.</summary>
        public static bool Drawn(ICombatant u) => On && Rt.On && u is Mutant m && !(u is HumanEnemy) && (m.Db?.Name ?? m.Name) == Gaunt.Name && !Gaunt.IsElder(m) && (Gaunt.Pose(m) is string p ? p == "scream" || p == "rise" : true) && Get() != null;
        /// <summary>Called by the view once the marker is placed and coloured: the model stands in for its picture, which is only switched off (everything else still reads it).</summary>
        public static void Show(ICombatant u, SpriteRenderer marker, float tile, bool dying)
        {
            bool on = Drawn(u); Skins.TryGetValue(marker, out var s); if (!on && s == null) return;
            marker.enabled = !on; if (!on) { if (s.Go != null && s.Go.activeSelf) s.Go.SetActive(false); if (s.Back != null && s.Back.activeSelf) s.Back.SetActive(false); return; }
            var model = Get();
            if (s == null || s.Go == null)
            {
                s = Skins[marker] = new Skin { Go = new GameObject("LiveGaunt"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh;
                var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); var flat = Shader.Find("Universal Render Pipeline/Unlit"); if (lit != null) s.Lit = new UnityEngine.Material(lit) { mainTexture = model.Skin }; if (flat != null) s.Flat = new UnityEngine.Material(flat) { mainTexture = model.Skin };
            }
            if (s.Who != u) { s.Who = (Mutant)u; var skin = model.Looks[NetWorld.LookOf(s.Who, model.Looks.Length)]; if (s.Lit != null) s.Lit.mainTexture = skin; if (s.Flat != null) s.Flat.mainTexture = skin; }
            if (!s.Go.activeSelf) s.Go.SetActive(true);
            if (dying && s.Lying != u) { }          // the blow that killed it is still on its way: it holds as it is
            else if (s.Lying != u) using (Perf.Sec("live gaunt")) { var b = Tick((Mutant)u, model, Time.time); Pose(b, model); Build(b, model, s.Mesh, s); s.Lying = b.Died >= 0f && Time.time - b.Died > 2.5f ? (Mutant)u : null; }          // (a body that has come to rest is not worked out again)
            if (Bodies.TryGetValue((Mutant)u, out var up)) { if (up.Climb >= 1f) up.Broke = false; else if (!up.Broke) { up.Broke = true; var gr = marker.GetComponent<UnityEngine.Rendering.SortingGroup>(); BrokenFloor.Begin(marker.transform.position + new Vector3(0f, -LiveMutants.Ground * tile, 0f), tile, up.Seed, Gaunt.PoseMs((Mutant)u) / 1000f, gr != null ? gr.sortingOrder : marker.sortingOrder); } }
            float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.localRotation = Quaternion.identity; s.Go.transform.localPosition = new Vector3(0f, -LiveMutants.Ground * k, 0f);
            var use = Lighting2D.On && s.Lit != null ? s.Lit : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; Split(s, (Mutant)u, marker, use); s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID;
            if (s.Lit != null && marker.color != s.Tint) { s.Tint = marker.color; s.Lit.SetColor("_White", s.Tint); }          // rage, a cast shadow over it, fading out of sight: the picture's own tint
        }
        /// <summary>At low cover: all of it that is not behind the cover is drawn over it, the rest (Build's first triangles) under it, on a renderer outside the marker's sorting group.</summary>
        static void Split(Skin s, Mutant m, SpriteRenderer marker, UnityEngine.Material use)
        {
            bool at = false; int under = 0, over = 0; if (Climbs && Bodies.TryGetValue(m, out var b) && b.Near2.Count > 0 && (b.Rise.X > 1.5f || s.Cut > 0)) { Orders(b, out under, out over); at = over != 0; }
            if (at) { var g = marker.GetComponent<UnityEngine.Rendering.SortingGroup>(); if (g != null && g.sortingOrder <= over) g.sortingOrder = over + 1; else if (g == null && marker.sortingOrder <= over) marker.sortingOrder = over + 1; }
            bool show = at && s.Cut > 0; if (!show) { if (s.Back != null && s.Back.activeSelf) s.Back.SetActive(false); return; }
            if (s.Back == null) { s.Back = new GameObject("LiveGauntBehind"); s.Back.transform.SetParent(marker.transform.parent, false); s.Back.AddComponent<MeshFilter>().sharedMesh = s.BackMesh; s.BackR = s.Back.AddComponent<MeshRenderer>(); s.Back.AddComponent<LiveGun.OwnMesh>().Mesh = s.BackMesh; }
            if (!s.Back.activeSelf) s.Back.SetActive(true); if (s.BackR.sharedMaterial != use) s.BackR.sharedMaterial = use; var t = s.Go.transform; s.Back.transform.position = t.position; s.Back.transform.rotation = t.rotation; s.Back.transform.localScale = t.lossyScale; s.BackR.sortingLayerID = marker.sortingLayerID; s.BackR.sortingOrder = under - 1;
        }
        /// <summary>How much wider than a man's its ground shadow is (before the view scales the marker); 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || !Bodies.TryGetValue((Mutant)u, out var b)) return 0f; float s = Mathf.Abs(Mathf.Sin(b.Yaw)); return Mathf.Lerp(2.4f, 1.8f, s * s) * Mathf.Clamp(b.Climb * 1.6f - 0.3f, 0.15f, 1f) / Gaunt.ArtScale; }

        // ---- for the harness and the offline renders (ArtSource/mutants3d/live_show.py) ----
        public struct Look { public bool Planted, Torn; public float X, Y, Stretch; }          // a hand or foot: on the ground?, where on the map, how much of its limb is used up
        /// <summary>Poses it for this moment, as the view does. False = it is not drawn live.</summary>
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { if (!Drawn(m)) return false; var model = Get(); var b = Tick(m, model, now); Pose(b, model); if (into != null) Build(b, model, into); return true; }
        /// <summary>One of its four hands and feet as it is drawn: the claw's place on the map.</summary>
        public static Look FootOf(Mutant m, int k)
        {
            if (!Bodies.TryGetValue(m, out var b)) return default; var model = Get(); var o = b.Joint[k]; ref var f = ref b.Feet[k]; float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw); var d = b.Claw[k]; float wx = b.X + d.x * c - d.y * s, wy = b.Y + d.x * s + d.y * c;
            bool thrown = k == 0 && b.Now.R.Part > 0.01f || k == 1 && b.Now.L.Part > 0.01f;
            return new Look { Planted = !f.Up && !thrown, X = wx / Unit, Y = -wy * Sin / Unit, Stretch = ((o[2] - o[0]).Length) / (model.L[k][0] + model.L[k][1]), Torn = b.Torn[k] };
        }
        /// <summary>Where the wrist of a limb is from the body's middle, on the map (4 = the third arm); how far the skull is turned; how open the third arm is; how much of an attack is on.</summary>
        public static (float x, float y) WristOf(Mutant m, int k) { if (!Bodies.TryGetValue(m, out var b)) return default; var d = Turned(b.Joint[k][2], b.Yaw); return (d.x / Unit, -(d.y * Sin) / Unit); }
        public static (float body, float skull, float open, float strike) StateOf(Mutant m) => Bodies.TryGetValue(m, out var b) ? (b.Yaw, Wrap(b.Yaw + b.Look), b.Open, b.Weight) : default;
        /// <summary>Whether the skull follows somebody now; how high the chest is (tiles); how far on the screen a wrist is from the middle of the skull (tiles).</summary>
        public static bool Tracks(Mutant m) => Bodies.TryGetValue(m, out var b) && b.Died < 0f && m.IsAggroed && b.Has && b.Life - b.SeenAt < 0.5f;
        public static float ChestOf(Mutant m) { if (!Bodies.TryGetValue(m, out var b)) return 0f; return (b.Joint[0][0].z + b.Joint[1][0].z) / 2f / Unit; }
        public static float ClearOf(Mutant m, int k)
        {
            if (!Bodies.TryGetValue(m, out var b)) return 0f; var model = Get(); P sum = default; int n = 0; for (int i = 0; i < model.V.Length; i++) if (model.Bone[i] == 2) { sum += b.V[i]; n++; }
            var d = Turned(b.Joint[k][2] - sum * (1f / n), b.Yaw); float x = d.x, y = d.z * Cos + d.y * Sin; return Mathf.Sqrt(x * x + y * y) / Unit;
        }
        /// <summary>On the screen, in tiles above its feet: the top of the back (trunk and spines), the top of the skull without its horns; and how high the chest is.</summary>
        public static (float back, float skull, float chest) TopsOf(Mutant m)
        {
            if (!Bodies.TryGetValue(m, out var b)) return default; var model = Get(); float back = -99f, skull = -99f; for (int i = 0; i < model.V.Length; i++) { int n = model.Bone[i]; if (n != 0 && n != 2 || n == 2 && model.V[i].z > model.Head.z + 5f) continue; float y = Up(b, b.V[i]); if (n == 0) back = Mathf.Max(back, y); else skull = Mathf.Max(skull, y); }
            return (back, skull, ChestOf(m));
        }
        static float Up(Body b, P p) { p = Turned(p, b.Yaw); return (p.z * Cos + p.y * Sin) / Unit; }
        /// <summary>How far above (below: less than 0) the tip of the snout a hand is on the screen.</summary>
        public static float OverSkull(Mutant m, int k)
        {
            if (!Bodies.TryGetValue(m, out var b)) return 0f; var model = Get(); float low = 99f, hand = 99f; for (int i = 0; i < model.V.Length; i++) { int n = model.Bone[i]; if (n == 2) low = Mathf.Min(low, Up(b, b.V[i])); else if (n == 6 + k * 4 || n == 7 + k * 4) hand = Mathf.Min(hand, Up(b, b.V[i])); }
            return hand - low;
        }
        /// <summary>The largest step any corner of the skin takes between two poses is measured on these (body space, units).</summary>
        public static int Corners(Mutant m, float[] into) { if (!Bodies.TryGetValue(m, out var b)) return 0; var model = Get(); int n = model.V.Length; for (int i = 0; i < n; i++) { var p = Turned(b.V[i], b.Yaw); into[i * 3] = p.x; into[i * 3 + 1] = p.y; into[i * 3 + 2] = p.z; } return n; }
    }
}
