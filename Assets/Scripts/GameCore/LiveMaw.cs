// 2026-12-30 (Yan: "Blind Maw, step 3: make it LIVE, like the Gaunt. Test it with ten on screen"): the Blind Maw as a model posed every frame. A battering ram: it walks heavily with its head swinging low, hunts at a rolling lumber,
// opens its jaws wide before every bite, and charges like a bull. It has no eyes: the head comes round to its prey in small jerks. Off by default (Testing Ground); today's sprite stays as the fallback.
// View only, like LiveGaunt.cs (whose vector maths, camera and stretched ground it shares): it reads where the Maw is drawn, whom it hunts, its health and which attack it plays, and writes nothing back. Speed, hit times, damage and
// hit shapes are the game's. Every machine works the legs out for itself; only the host's switch is sent (Net.cs).
// The legs go by the ground covered, never by the clock: each foot stands on its spot of the map while its part of the stride lasts, then reaches for the place where it will be needed next. It cannot slide.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;
using Spring = GameCore.LiveGaunt.Spring;

namespace GameCore
{
    public static class LiveMaw
    {
        /// <summary>The live Maw, the host's choice (Testing Ground); off in every new or loaded game.</summary>
        public static bool On;
        public const string Name = "Blind Maw"; const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f; const int Limbs = 4;          // FR, FL, HR, HL

        internal sealed class Model { public P Waist; public P[] Tail; public int[] Quill = new int[0]; public P[] Root; public P[][] Digits; public P[] V, N; public byte[] Bone, Ring; public int[] F, At, Tri; public Vector2[] AtUv; public int Corners; public P[][] J = new P[Limbs][]; public float[][] L = new float[Limbs][]; public P Up, Down, Mid, Neck; public float K; public Texture2D Skin; public Texture2D[] Looks; }
        static Model _model; static bool _tried;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _model = null; _tried = false; Forget(); }
        public static void Forget() { Bodies.Clear(); }
        static Model Get()
        {
            if (_model != null || _tried) return _model; _tried = true; return _model = Load("maw");
        }
        /// <summary>A closed skin with its bones (ArtSource/mutants3d/export_maw.py, export_prowler.py); null when the files are missing.</summary>
        internal static Model Load(string file, FilterMode filter = FilterMode.Point)
        {
            var mesh = Resources.Load<TextAsset>("Models/live_" + file + "_mesh"); var skin = Resources.Load<TextAsset>("Models/live_" + file + "_skin"); if (mesh == null || skin == null) return null;
            using var r = new BinaryReader(new MemoryStream(mesh.bytes)); var m = new Model(); int nv = r.ReadInt32(), nf = r.ReadInt32(); P Read() => new P(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            m.V = new P[nv]; m.N = new P[nv]; m.Bone = new byte[nv]; m.Ring = new byte[nv]; for (int i = 0; i < nv; i++) { m.V[i] = Read(); m.Bone[i] = r.ReadByte(); m.Ring[i] = r.ReadByte(); }
            m.F = new int[nf * 3]; m.Tri = new int[nf * 3]; var known = new Dictionary<(int, float, float), int>(); var at = new List<int>(); var uv = new List<Vector2>();
            for (int i = 0; i < nf; i++) { for (int k = 0; k < 3; k++) m.F[i * 3 + k] = r.ReadUInt16(); for (int k = 0; k < 3; k++) { var q = new Vector2(r.ReadSingle(), r.ReadSingle()); var key = (m.F[i * 3 + k], q.x, q.y); if (!known.TryGetValue(key, out int id)) { known[key] = id = at.Count; at.Add(key.Item1); uv.Add(q); } m.Tri[i * 3 + k] = id; } }
            for (int i = 0; i < nf; i++) { int a = m.F[i * 3], b = m.F[i * 3 + 1], c = m.F[i * 3 + 2]; var n = (m.V[b] - m.V[a]).Cross(m.V[c] - m.V[a]); m.N[a] += n; m.N[b] += n; m.N[c] += n; } for (int i = 0; i < nv; i++) m.N[i] = m.N[i].One; m.At = at.ToArray(); m.AtUv = uv.ToArray(); m.Corners = at.Count;
            for (int k = 0; k < Limbs; k++) { m.J[k] = new[] { Read(), Read(), Read(), Read() }; m.L[k] = new[] { (m.J[k][1] - m.J[k][0]).Length, (m.J[k][2] - m.J[k][1]).Length, (m.J[k][3] - m.J[k][2]).Length }; }
            m.Up = new P(r.ReadSingle(), 0f, r.ReadSingle()); m.Down = new P(r.ReadSingle(), 0f, r.ReadSingle()); m.K = r.ReadSingle(); m.Mid = new P(-6f, 0f, 28f) * m.K; m.Neck = new P(14.5f, 0f, 27f) * m.K;
            if (r.BaseStream.Position < r.BaseStream.Length) { m.Mid = Read(); m.Neck = Read(); m.Waist = Read(); m.Tail = new[] { Read(), Read(), Read(), Read() }; int nq = r.ReadInt32(); m.Quill = new int[nq]; m.Root = new P[nq]; for (int i = 0; i < nq; i++) { m.Quill[i] = r.ReadUInt16(); m.Root[i] = Read(); }
                if (r.BaseStream.Position < r.BaseStream.Length) { int nd = r.ReadInt32(); m.Digits = new P[nd][]; for (int i = 0; i < nd; i++) m.Digits[i] = new[] { Read(), Read(), Read() }; } }          // (a prowler's)
            m.Looks = Skins_("Models/live_" + file + "_skin", filter); m.Skin = m.Looks[0]; return m;          // crisp texels: blurred it is a slab of meat (Yan)
        }

        /// <summary>Its looks (Yan, 2026-12-31: "a few variations of each enemy ... so everything doesn't look the same"): the first skin, then name1, name2 ... for as many as there are; the body is the same (ArtSource/mutants3d/export_looks.py).</summary>
        internal static Texture2D[] Skins_(string name, FilterMode filter)
        {
            var all = new List<Texture2D>(); for (int i = 0; i < 8; i++) { var bytes = Resources.Load<TextAsset>(i == 0 ? name : name + i); if (bytes == null) break; var t = new Texture2D(2, 2, TextureFormat.RGBA32, filter != FilterMode.Point); t.LoadImage(bytes.bytes); t.filterMode = filter; t.wrapMode = TextureWrapMode.Clamp; all.Add(t); } return all.ToArray();
        }

        // ---- one Maw ----
        struct Foot { public bool Up; public float X, Y, Yaw, FromX, FromY, FromYaw, ToX, ToY, T, Long, Lift, Heel; }
        /// <summary>What an attack asks of the body: Open 0 (at rest) to 1 (fully), below 0 shut tight; Fwd, Low in units; Nod + = nose down; Turn, Tilt of the head; Rear = chest up; Twist = the shoulders thrown round; Paw, Step = how high the front feet are off the ground and how far ahead they are set.</summary>
        internal struct Act { public float Open, Fwd, Low, Nod, Turn, Tilt, Rear, Twist, Paw, Step; public static Act Mix(in Act a, in Act b, float t) => new Act { Open = Mathf.Lerp(a.Open, b.Open, t), Fwd = Mathf.Lerp(a.Fwd, b.Fwd, t), Low = Mathf.Lerp(a.Low, b.Low, t), Nod = Mathf.Lerp(a.Nod, b.Nod, t), Turn = Mathf.Lerp(a.Turn, b.Turn, t), Tilt = Mathf.Lerp(a.Tilt, b.Tilt, t), Rear = Mathf.Lerp(a.Rear, b.Rear, t), Twist = Mathf.Lerp(a.Twist, b.Twist, t), Paw = Mathf.Lerp(a.Paw, b.Paw, t), Step = Mathf.Lerp(a.Step, b.Step, t) }; }
        sealed class Body
        {
            public float At = -9f, X, Y, Vx, Vy, Fast, Yaw, Turn, Phase, Bull, Hunt, Life, SinceLift = 1f, Px, Py, Look, LookTo, LookNext, Growl = -9f, Hurt = -9f, Struck = -9f, Line, Skid = -9f, Slid, Died = -9f, Fall; public int Hp, Seed, Beat; public bool Set, Has, Ran, Dead, Fresh = true; public string Kind;
            public readonly Foot[] Feet = new Foot[Limbs]; public Spring Up, Fwd, Side, Roll, Pitch, Head; public Act Now; public readonly P[] V = new P[512], N = new P[512]; public readonly P[][] Joint = { new P[4], new P[4], new P[4], new P[4] }; public readonly P[] Claw = new P[Limbs]; public readonly bool[] Torn = new bool[Limbs]; public readonly P[] Elbow = new P[Limbs]; public float Quick; public bool New = true;
        }
        static readonly Dictionary<Mutant, Body> Bodies = new Dictionary<Mutant, Body>();
        static float Wrap(float a) => LiveGaunt.Wrap(a); static float Ease(float t) => LiveGaunt.Ease(t); static P Turned(P p, float yaw) => LiveGaunt.Turned(p, yaw);
        static float Odd(Body b, int salt) { uint h = (uint)(b.Seed * 73856093 ^ b.Beat * 19349663 ^ salt * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 32767.5f - 1f; }          // chance of its own: the game's dice must not feel that it is drawn

        // how it goes, by speed (units a second in the stretched space: 32 = a tile; up and down the screen counts double). Travel: the ground a standing foot passes under it; Duty: how much of a stride it stands
        static float Travel(float v) => Mathf.Lerp(10.5f, 20f, Mathf.Clamp01((v - 20f) / 90f));
        static float Duty(float v) => v < 96f ? Mathf.Lerp(0.74f, 0.55f, Mathf.Clamp01((v - 20f) / 76f)) : Mathf.Lerp(0.55f, 0.22f, Mathf.Clamp01((v - 96f) / 200f));
        static readonly float[] Lumber = { 0.75f, 0.25f, 0.50f, 0f }, Gallop = { 0.60f, 0.46f, 0.13f, 0f };          // when in the stride each foot comes down: one after another round the body; charging, the hind pair drives and the front pair catches it
        static P Home(Model m, int k, Body b) { var j = m.J[k][3]; float wide = b.Kind == "charge" ? 1.12f : 1.03f; return new P(j.x, j.y * wide, j.z); }

        static Body Tick(Mutant m, Model model, float now)
        {
            if (!Bodies.TryGetValue(m, out var b)) { if (Bodies.Count > 60) Bodies.Clear(); Bodies[m] = b = new Body { Seed = CombatantUtil.StableId(m) & 0xffff }; } if (b.Set && now == b.At) return b;
            var (cx, cy) = Rt.Centre(m); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At, jump = Mathf.Abs(x - b.X) + Mathf.Abs(y - b.Y) * Sin; b.Has = LiveMutants.Prey(m, cx, cy, out float px, out float py); if (b.Has) { b.Px = px * Unit; b.Py = -py * Unit / Sin; }
            string kind = null; float start = 0f; if (m.IsAlive() && MutantAttack.ClipOf(m, out string k, out start)) kind = k; bool stands = !b.Set || dt < 0f || dt > 0.4f || jump > 1.4f * Unit;
            if (!m.IsAlive())
            {
                if (!b.Dead) { bool seen = b.Set && dt >= 0f && dt < 0.4f; if (!seen) Stand(b, m, model, x, y); b.Dead = true; b.Kind = null; b.Died = seen ? now : now - 9f; for (int i = 0; i < Limbs; i++) { ref var f = ref b.Feet[i]; f.FromX = f.X; f.FromY = f.Y; f.FromYaw = f.Yaw; } }
                Fallen(b, model, now); b.Quick = 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / 0.045f); b.At = now; return b;
            }
            if (stands || b.Dead) { Stand(b, m, model, x, y); dt = 0f; }
            if (kind != null && (kind != b.Kind || Mathf.Abs(start - b.Struck) > 0.2f)) { b.Struck = start; b.Ran = false; b.Skid = -9f; b.Line = b.Has ? Mathf.Atan2(b.Py - y, b.Px - x) : b.Yaw; } b.Kind = kind;          // (a friend's snapshots wobble by a few hundredths: he keeps his first)
            if (m.Hp < b.Hp && dt > 0f && now - b.Hurt > 0.18f) Flinch(b, m, now); b.Hp = m.Hp;
            if (dt > 0f) { int n = Mathf.Clamp(Mathf.CeilToInt(dt * 60f - 0.01f), 1, 24); float sx = b.X, sy = b.Y; for (int i = 1; i <= n; i++) Move(b, m, model, sx + (x - sx) * i / n, sy + (y - sy) * i / n, dt / n, now); }
            var want = Attack(b, now); b.Now = b.Fresh ? want : Act.Mix(b.Now, want, 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / (kind != null ? 0.014f : 0.11f))); b.Fresh = false; b.Quick = 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / 0.045f); if (dt <= 0f) b.New = true; b.At = now; return b;
        }
        static void Stand(Body b, Mutant m, Model model, float x, float y)
        {
            bool first = !b.Set; b.Set = b.Fresh = true; b.Dead = false; b.Fall = 0f; b.X = x; b.Y = y; b.Vx = b.Vy = b.Fast = b.Turn = b.Bull = 0f; b.Up = b.Fwd = b.Side = b.Roll = b.Pitch = b.Head = default; b.Hp = m.Hp; b.Hunt = m.IsAggroed ? 1f : 0f; b.Skid = b.Growl = -9f;
            if (m.IsAggroed && b.Has) b.Yaw = Mathf.Atan2(b.Py - y, b.Px - x); else if (first) b.Yaw = UnitSprites.Flipped(m) ? Mathf.PI : 0f;
            for (int k = 0; k < Limbs; k++) { var h = Turned(Home(model, k, b), b.Yaw); b.Feet[k] = new Foot { X = x + h.x, Y = y + h.y, Yaw = b.Yaw }; }
        }
        static void Flinch(Body b, Mutant m, float now)
        {
            b.Hurt = now; float from = b.Has ? Wrap(Mathf.Atan2(b.Py - b.Y, b.Px - b.X) - b.Yaw) : 0f, side = Mathf.Sin(from); b.Beat++;          // knocked away from where it is hurt from: the head jerks, the weight sways, it does not stop
            b.Side.V -= side * 60f; b.Roll.V += side * 2.2f; b.Fwd.V -= Mathf.Cos(from) * 45f; b.Pitch.V -= 1.4f * Mathf.Cos(from); b.Head.V += (side >= 0f ? -1f : 1f) * 9f; b.LookNext = 0f;
        }

        static void Move(Body b, Mutant m, Model model, float x, float y, float dt, float now)
        {
            b.Life += dt; b.SinceLift += dt; float soft = 1f - Mathf.Exp(-dt / 0.05f), ax = b.Vx, ay = b.Vy; b.Vx += ((x - b.X) / dt - b.Vx) * soft; b.Vy += ((y - b.Y) / dt - b.Vy) * soft; b.X = x; b.Y = y; float v = Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy); b.Fast += (v - b.Fast) * (1f - Mathf.Exp(-dt / 0.12f));
            bool charge = b.Kind == "charge", going = v > 10f; if (m.IsAggroed && b.Hunt <= 0f && !charge) b.Growl = now; b.Hunt = Mathf.MoveTowards(b.Hunt, m.IsAggroed ? 1f : 0f, dt / 0.5f);
            if (charge && v > 110f && now - b.Struck > MutantAttack.ChargeWindupSeconds - 0.06f) { b.Ran = true; b.Skid = -9f; } else if (b.Ran && v < 60f && b.Skid < 0f) { b.Skid = now; b.Slid = 0f; b.Ran = false; b.Fwd.V += 60f; b.Pitch.V += 2.6f; }          // the run is over: it digs its feet in
            b.Bull = Mathf.MoveTowards(b.Bull, b.Ran ? 1f : 0f, dt / 0.12f);
            float want = b.Yaw; if (charge && !b.Ran) want = b.Line; else if (going && b.Kind == null || b.Ran) want = Mathf.Atan2(b.Vy, b.Vx); else if ((b.Kind != null || m.IsAggroed) && b.Has) want = Mathf.Atan2(b.Py - y, b.Px - x);
            float off = Wrap(want - b.Yaw), rate = Mathf.Clamp(off * 7f, -5f, 5f); b.Turn += (rate - b.Turn) * (1f - Mathf.Exp(-dt / 0.07f)); b.Yaw = Wrap(b.Yaw + b.Turn * dt); float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), dx = going ? b.Vx / v : c, dy = going ? b.Vy / v : s;

            // ---- the skid: for a moment the feet plough on with the body, which the game has stopped already; then it steps back under itself ----
            float since = now - b.Skid; if (b.Skid > 0f && since < 1.1f) { float to = since < 0.26f ? 8f * (1f - (1f - since / 0.26f) * (1f - since / 0.26f)) : 8f * (1f - Ease((since - 0.45f) / 0.6f)), d = to - b.Slid; b.Slid = to; if (since < 0.27f) for (int k = 0; k < Limbs; k++) { ref var f = ref b.Feet[k]; f.X += c * d; f.Y += s * d; f.ToX += c * d; f.ToY += s * d; } } else b.Slid = 0f;

            // ---- the feet ----
            float duty = Duty(v), travel = Travel(v), cycle = travel / duty; if (going) b.Phase = Mathf.Repeat(b.Phase + v * dt / cycle, 1f); int up = 0; for (int k = 0; k < Limbs; k++) if (b.Feet[k].Up) up++; float worst = 0f; int next = -1;
            for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; float ph = Mathf.Repeat(b.Phase - Mathf.Lerp(Lumber[k], Gallop[k], b.Bull), 1f); var home = Turned(Home(model, k, b), b.Yaw);          // 0: it comes down; duty: it leaves the ground
                if (!f.Up)
                {
                    float ex = f.X - x - home.x - c * b.Slid, ey = f.Y - y - home.y - s * b.Slid, far = Mathf.Sqrt(ex * ex + ey * ey), behind = -(ex * dx + ey * dy); f.T += dt;
                    if (going && ph >= duty && ph < 1f - (1f - duty) * 0.25f && behind > -travel * 0.2f || far > travel * 0.5f + 6f) { Lift(b, k, going ? Mathf.Clamp((1f - Mathf.Max(ph, duty)) * cycle / v, 0.09f, 0.40f) : 0.26f, Mathf.Lerp(2.6f, 3.6f, Mathf.Clamp01(v / 100f)) + 2.6f * b.Bull); up++; continue; }
                    if (!going) { far += 9f * Mathf.Abs(Wrap(f.Yaw - b.Yaw)); if (far > 5f && far > worst) { worst = far; next = k; } }
                    f.Heel = going ? 0.55f * Mathf.Pow(Mathf.Clamp01(behind / (travel * 0.55f)), 2f) : f.Heel * (1f - Mathf.Clamp01(dt / 0.1f)); continue;
                }
                f.T += dt / f.Long; float left = Mathf.Max(0f, 1f - f.T) * f.Long; if (f.T < 0.85f) { var h = Turned(Home(model, k, b), b.Yaw + Mathf.Clamp(b.Turn * left, -0.6f, 0.6f)); float lead = going ? travel * 0.5f : 0f, tx = x + b.Vx * left + h.x + dx * lead + c * b.Slid, ty = y + b.Vy * left + h.y + dy * lead + s * b.Slid, mind = f.T < 0.1f ? 1f : 1f - Mathf.Exp(-dt / 0.05f); f.ToX += (tx - f.ToX) * mind; f.ToY += (ty - f.ToY) * mind; }
                float e = Ease(f.T); f.X = Mathf.Lerp(f.FromX, f.ToX, e); f.Y = Mathf.Lerp(f.FromY, f.ToY, e); f.Yaw = f.FromYaw + Wrap(b.Yaw - f.FromYaw) * e; if (f.T < 1f) continue;
                f.Up = false; f.T = f.Heel = 0f; float hard = Mathf.Clamp01(v / 100f); b.Up.V -= (k < 2 ? 34f : 12f) * hard; b.Roll.V += (k % 2 == 0 ? -1f : 1f) * (k < 2 ? 0.9f : 0.4f) * hard; if (k < 2) b.Pitch.V += 0.55f * hard;          // its weight comes down on the front legs
            }
            if (next >= 0 && up < (b.Kind != null ? 2 : 1) && b.SinceLift > 0.06f) Lift(b, next, 0.26f, 2.6f);

            // ---- the trunk: hung on springs, rolling its hump from side to side over the foot that carries it ----
            float w = 6.2831853f * b.Phase, run = Mathf.Clamp01((v - 30f) / 70f) * (1f - b.Bull), walk = Mathf.Clamp01(v / 30f) * (1f - b.Bull), pull = ((b.Vx - ax) * c + (b.Vy - ay) * s) / dt, lean = Mathf.Clamp(b.Turn, -4f, 4f);
            float roll = Mathf.Cos(w - 1.2f) * (0.055f * walk + 0.05f * run) - lean * 0.03f;
            b.Roll.Go(roll, 2.4f, 0.55f, dt); b.Side.Go(Mathf.Cos(w - 1.2f) * (1.1f * walk + 0.8f * run), 2.4f, 0.6f, dt); b.Fwd.Go(Mathf.Clamp(-pull * 0.010f, -4f, 4f), 2.2f, 0.5f, dt);
            b.Pitch.Go(Mathf.Clamp(-pull * 0.0003f, -0.10f, 0.10f) + 0.05f * run * Mathf.Cos(2f * w) + 0.13f * b.Bull * Mathf.Sin(w - 2.4f), 2.6f, 0.5f, dt); b.Up.Go(-1.2f + 0.35f * Mathf.Sin(b.Life * 1.7f + b.Seed) * (1f - run) - 0.7f * run - 1.2f * b.Bull + 1.8f * b.Bull * Mathf.Sin(w - 0.6f), 2.9f, 0.45f, dt); b.Head.Go(0f, 2.8f, 0.4f, dt);

            // ---- the head. No eyes: calm it swings low from side to side, listening and smelling, and stops now and then; hunting it finds its prey again and again in short jerks, a little wrong each time ----
            if (b.Life >= b.LookNext)
            {
                b.Beat++; bool knows = m.IsAggroed && b.Has; if (knows) { var n = Turned(model.Neck, b.Yaw); b.LookTo = Mathf.Clamp(Wrap(Mathf.Atan2(b.Py - y - n.y, b.Px - x - n.x) - b.Yaw), -0.75f, 0.75f) + 0.13f * Odd(b, 1); b.LookNext = b.Life + 0.30f + 0.22f * Odd(b, 2); } else b.LookNext = b.Life + 0.5f;
            }
            float look = b.LookTo; if (b.Hunt < 0.5f) { float t = b.Life * 1.9f + b.Seed; look = 0.52f * Mathf.Sin(t) * (0.75f + 0.25f * Mathf.Sin(t * 0.37f)); } b.Look += (look - b.Look) * (1f - Mathf.Exp(-dt / (b.Hunt < 0.5f ? 0.12f : 0.045f)));
        }
        static void Lift(Body b, int k, float time, float high) { ref var f = ref b.Feet[k]; b.Beat++; f.Up = true; f.T = 0f; f.Long = time * (1f + 0.05f * Odd(b, 3)); f.Lift = high * (k < 2 ? 1f : 0.8f) * (1f + 0.15f * Odd(b, 4)); f.FromX = f.ToX = f.X; f.FromY = f.ToY = f.Y; f.FromYaw = f.Yaw; b.SinceLift = 0f; }

        // ---- the attacks, at the game's own times (already slowed 1.4 times in MutantAttack.cs: only read here) ----
        static Act Attack(Body b, float now)
        {
            float t = now - b.Struck; if (b.Kind == "charge") return Charge(b, t, now);
            if (b.Kind != null && MutantAttack.Anim(Name, b.Kind) is GameData.AttackAnim a)
            {
                // 2026-12-30 (Yan: "his basic attack doesn't seem very agressive, make it more violent"): it throws its whole weight. The hit moments are the game's, as before
                bool rip = b.Kind == "bite2"; float side = (b.Seed & 1) == 0 ? 1f : -1f, hit = a.ContactMs / 1000f, all = a.TotalMs / 1000f, go = hit - 0.12f, up = go * 0.55f; Act wind, bite;
                if (rip) { wind = new Act { Open = 1f, Fwd = -7f, Low = -5f, Nod = 0.12f, Turn = 0.80f * side, Tilt = -0.60f * side, Twist = 0.42f * side, Rear = -0.04f }; bite = new Act { Open = -0.3f, Fwd = 13f, Low = -3f, Nod = 0.02f, Turn = -0.50f * side, Tilt = 0.55f * side, Twist = -0.34f * side, Rear = 0.02f, Step = 9f }; }          // coiled away to one side, then ripped across
                else { wind = new Act { Open = 1f, Fwd = -8f, Low = 5f, Nod = -0.18f, Rear = 0.52f, Paw = 11f, Step = 4f }; bite = new Act { Open = -0.3f, Fwd = 15f, Low = -6f, Nod = 0.26f, Rear = -0.20f, Step = 11f }; }          // up on its hind legs with its mouth wide open, then down on you with everything
                if (t < up) { var w = Act.Mix(default, wind, Ease(t / up)); w.Open = Ease(t / (up * 0.8f)); return w; } if (t < go) { wind.Turn += 0.05f * Mathf.Sin(t * 70f); wind.Fwd -= 1.5f * (t - up) / (go - up); return wind; }
                wind.Fwd -= 1.5f; if (t < hit) { float q = (t - go) / 0.12f; var w = Act.Mix(wind, bite, q * q); w.Paw = Mathf.Max(wind.Paw * (1f - q * q), rip ? 5f * Mathf.Sin(Mathf.PI * q) : 0f); w.Open = q < 0.75f ? 1f : Mathf.Lerp(1f, -0.3f, (q - 0.75f) / 0.25f); return w; }
                float s = t - hit, tear = Mathf.Min(0.42f, (all - hit) * 0.7f); if (s < tear) { float q = s / tear, w = Mathf.Sin(s * 40f) * (1f - 0.45f * q) * Mathf.Clamp01(s / 0.04f); var h = bite; h.Turn = bite.Turn * (1f - q) + 0.55f * w * side; h.Tilt = bite.Tilt * (1f - q) - 0.40f * w * side; h.Twist = bite.Twist * (1f - q) + 0.16f * w * side; h.Fwd -= 11f * q * q; h.Low += 2f * q; h.Nod -= 0.12f * q; h.Paw = 3f * Mathf.Abs(w) * q; h.Step = bite.Step * (1f - 0.4f * q); return h; }          // it has hold, and tears: thrown from side to side as it hauls back
                bite.Fwd -= 11f; bite.Low += 2f; bite.Nod -= 0.12f; bite.Turn = bite.Tilt = bite.Twist = 0f; bite.Step *= 0.6f; float r = Mathf.Clamp01((s - tear) / Mathf.Max(0.15f, all - hit - tear)); var end = Act.Mix(bite, default, Ease(r)); end.Paw = 3f * Mathf.Sin(Mathf.PI * r); end.Open = 0.35f * Mathf.Sin(Mathf.PI * r); return end;
            }
            float g = now - b.Growl; if (g < 0.95f) { float q = Ease(g / 0.18f) * (1f - Ease((g - 0.65f) / 0.30f)); return new Act { Open = 0.95f * q, Nod = -0.10f * q, Rear = 0.05f * q, Turn = 0.05f * q * Mathf.Sin(g * 60f) }; }          // it has caught your scent
            return default;
        }
        static Act Charge(Body b, float t, float now)
        {
            var low = new Act { Open = 1f, Fwd = -5f, Low = -5f, Nod = 0.34f, Rear = -0.07f }; if (!b.Ran && b.Skid < 0f) { var w = Act.Mix(default, low, Ease(t / 0.30f)); w.Open = Ease((t - 0.05f) / 0.28f); w.Turn = 0.04f * Mathf.Sin(t * 48f) * Ease(t / 0.3f); return w; }          // planted, coiled, head down, mouth open
            var run = new Act { Open = 0.92f, Fwd = 2f, Low = -2.5f, Nod = 0.27f }; if (b.Ran) return run;
            float s = now - b.Skid; var dig = new Act { Open = 0.55f, Fwd = -5f, Low = -4.5f, Nod = -0.12f, Rear = 0.10f }; return s < 0.28f ? Act.Mix(run, dig, Ease(s / 0.12f)) : Act.Mix(dig, new Act { Open = 0.25f, Low = -1f, Nod = 0.10f, Turn = 0.22f * Mathf.Sin(s * 9f) }, Ease((s - 0.28f) / 0.35f));          // it brakes on stiff legs, then shakes its head and looks for you again
        }

        /// <summary>Dead: the front legs give way first, it goes down on its chest, the rest of it drops after, the legs slide out from under it and the jaw falls open on the floor. It lies there.</summary>
        static void Fallen(Body b, Model m, float now)
        {
            float t = now - b.Died, side = (b.Seed & 1) == 0 ? 1f : -1f, chest = Ease(t / 0.32f), over = Ease((t - 0.20f) / 0.42f), thud = t > 0.62f ? Mathf.Exp(-(t - 0.62f) * 9f) * Mathf.Abs(Mathf.Sin((t - 0.62f) * 14f)) : 0f; b.Fall = over; b.Vx = b.Vy = b.Turn = 0f; b.Kind = null;
            b.Pitch.X = 0.24f * chest * (1f - over); b.Up.X = -m.K * (7f * chest * (1f - over) + 14.4f * over) + 1.4f * thud; b.Roll.X = side * 0.30f * over; b.Side.X = side * 1.5f * over; b.Fwd.X = 3f * chest; b.Head.X = 0f; b.Look = Mathf.Lerp(b.Look, -side * 0.30f, over * 0.5f); b.Now = Act.Mix(b.Now, new Act { Open = 0.55f, Nod = 0.06f, Tilt = side * 0.22f }, 0.12f); if (t > 3f) b.Now = new Act { Open = 0.55f, Nod = 0.06f, Tilt = side * 0.22f };
            for (int k = 0; k < Limbs; k++)          // the legs slide out the way it falls
            {
                ref var f = ref b.Feet[k]; f.Up = false; f.Heel = 0f; var j = m.J[k][3]; var to = Turned(new P(j.x + (k < 2 ? 8f : -5f), j.y * (j.y * side > 0f ? 1.7f : 2.2f), 0f), b.Yaw); float q = Ease((t - 0.10f) / 0.6f); f.X = Mathf.Lerp(f.FromX, b.X + to.x, q); f.Y = Mathf.Lerp(f.FromY, b.Y + to.y, q); f.Yaw = f.FromYaw + (j.y > 0f ? 0.6f : -0.6f) * q;
            }
        }

        // ---- the pose ----
        static readonly M[] Turns = new M[16], Rings = new M[16]; static M _trunk; static P _at;
        static P OnTrunk(Model m, P p) => _trunk * (p - m.Mid) + m.Mid + _at;
        static void Pose(Body b, Model m)
        {
            ref var a = ref b.Now; _trunk = M.Sz(a.Twist) * M.Sx(b.Roll.X) * M.Sy(b.Pitch.X - a.Rear); _at = new P(b.Fwd.X + a.Fwd + b.Slid, b.Side.X, b.Up.X + a.Low); for (int k = 0; k < Limbs; k++) Leg(b, m, k); b.New = false; for (int i = 0; i < 16; i++) Rings[i] = i % 4 == 0 ? Turns[i] : M.Half(Turns[i - 1], Turns[i]);
            float up = a.Open >= 0f ? 0.576f * a.Open : 0.20f * a.Open, down = a.Open >= 0f ? 0.244f * a.Open : 0.50f * a.Open, calm = 1f - b.Hunt; bool dead = b.Dead; up += dead ? 0f : 0.03f * Mathf.Sin(b.Life * 2.3f) * (1f - Mathf.Clamp01(a.Open));
            M still = M.Sx(b.Roll.X * (dead ? 1f : 0.35f)) * M.Sy(b.Pitch.X * (dead ? 1f : 0.4f)), head = still * M.Sz(b.Look * (b.Kind == null ? 1f : 0.5f) + a.Turn + 0.05f * b.Head.X) * M.Sy(a.Nod + (dead ? 0f : 0.10f * calm + 0.05f * calm * Mathf.Sin(b.Life * 4.7f) * Mathf.Max(0f, Mathf.Sin(b.Life * 0.9f)))) * M.Sx(a.Tilt), half = M.Half(_trunk, head), upper = head * M.Sy(-up), lower = head * M.Sy(down);          // calm it noses about; the head keeps steadier than the trunk
            var neck = OnTrunk(m, m.Neck); P upAt = head * (m.Up - m.Neck) + neck, downAt = head * (m.Down - m.Neck) + neck;
            int bone = -1, ring = 0; M t = default; float px = 0f, py = 0f, pz = 0f, qx = 0f, qy = 0f, qz = 0f;
            for (int i = 0; i < m.V.Length; i++)
            {
                int n = m.Bone[i]; if (n != bone || m.Ring[i] != ring)
                {
                    bone = n; ring = m.Ring[i]; P from, to; switch (n) { case 0: t = _trunk; from = m.Mid; to = m.Mid + _at; break; case 1: t = half; from = m.Neck; to = neck; break; case 2: t = head; from = m.Neck; to = neck; break; case 3: t = upper; from = m.Up; to = upAt; break; case 4: t = lower; from = m.Down; to = downAt; break; default: int k = (n - 5) / 4, l = (n - 5) % 4; t = ring != 0 ? Rings[n - 5] : Turns[n - 5]; from = m.J[k][l]; to = b.Joint[k][l]; break; }
                    px = from.x; py = from.y; pz = from.z; qx = to.x; qy = to.y; qz = to.z;
                }
                float x = m.V[i].x - px, y = m.V[i].y - py, z = m.V[i].z - pz; ref var v = ref b.V[i]; v.x = t.a * x + t.b * y + t.c * z + qx; v.y = t.d * x + t.e * y + t.f * z + qy; v.z = t.g * x + t.h * y + t.i * z + qz; x = m.N[i].x; y = m.N[i].y; z = m.N[i].z; ref var w = ref b.N[i]; w.x = t.a * x + t.b * y + t.c * z; w.y = t.d * x + t.e * y + t.f * z; w.z = t.g * x + t.h * y + t.i * z;
            }
        }
        static void Leg(Body b, Model m, int k)
        {
            var j = m.J[k]; var o = b.Joint[k]; float L1 = m.L[k][0], L2 = m.L[k][1], L3 = m.L[k][2]; bool front = k < 2; int t = k * 4; ref var f = ref b.Feet[k]; var a = OnTrunk(m, j[0]); var spot = Turned(new P(f.X - b.X, f.Y - b.Y, 0f), -b.Yaw); spot.z = j[3].z; if (front) { spot.x += b.Now.Step; spot.z += b.Now.Paw * (k == 0 ? 1f : 0.8f); }
            float heel = f.Heel + (front ? 0.06f * b.Now.Paw : 0f), lean = Mathf.Clamp((spot.x - j[3].x) * 0.022f, -0.45f, 0.45f); if (f.Up) { float u = Mathf.Clamp01(f.T), arc = Mathf.Sin(Mathf.PI * u); spot.z += f.Lift * arc; heel = f.Heel * (1f - u) * (1f - u) + (0.22f + 0.23f * b.Bull) * arc; } if (b.Fall > 0f) spot.z = Mathf.Lerp(spot.z, 2.2f, b.Fall);
            var turn = M.Sz(Wrap(f.Yaw - b.Yaw)); var paw = turn * M.Sy(heel); var tip = new P(3.2f * m.K, 0f, -j[3].z); var d = spot + turn * tip - paw * tip; var e = d + turn * (M.Sy(heel * 0.55f - lean) * (j[2] - j[3])); if (!b.Dead) e.z = Mathf.Min(e.z, a.z - 5f * m.K); var r = e - a; float far = r.Length, max = (L1 + L2) * 0.988f, min = Mathf.Abs(L1 - L2) + 0.5f; b.Torn[k] = false;
            if (far > max) { e = a + r * (max / far); e = d + (e - d).One * L3; r = e - a; far = r.Length; if (far > max) { b.Torn[k] = !f.Up && !b.Dead; e = a + r * (max / far); d = e + (d - e).One * L3; r = e - a; far = max; } } if (far < min) { e = a + r.One * min; r = e - a; far = min; }
            float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var u1 = r * (1f / far); float sideways = j[1].y > 0f ? 1f : -1f; var pole = new P(front ? -1f : 1f, sideways * 0.28f, 0.10f) * (1f - b.Fall) + new P(front ? -0.35f : 0.35f, sideways, 0.35f) * b.Fall; pole = (pole - u1 * pole.Dot(u1)).One; pole = b.Elbow[k] = b.New ? pole : (b.Elbow[k] + (pole - b.Elbow[k]) * b.Quick).One; pole = (pole - u1 * pole.Dot(u1)).One;          // (never in an instant)
                     // elbows back, knees forward, both a little out
            b.Claw[k] = d + paw * tip; o[0] = a; o[1] = a + u1 * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)); o[2] = e; o[3] = d; for (int i = 0; i < 3; i++) Turns[t + i] = M.Between(j[i + 1] - j[i], o[i + 1] - o[i]); Turns[t + 3] = paw;
        }

        // ---- the drawing: turned, seen from 30 degrees up, far triangles first. No outline and no darker edge (Yan) ----
        static readonly Vector3[] Verts = new Vector3[9000], Norms = new Vector3[9000], Way = new Vector3[3072]; static readonly int[] Tris = new int[15000], Items = new int[5000]; static readonly float[] Sx = new float[3072], Sy = new float[3072], Sz = new float[3072], Keys = new float[5000]; static readonly bool[] Below = new bool[3072];
        static void Build(Body b, Model m, UnityEngine.Mesh mesh) => Build(b.V, b.N, b.Yaw, b.Dead, m, mesh);
        /// <summary>once: a see-through body: what lies wholly behind a nearer part of it is left out, so it shows once and not twice.</summary>
        /// <summary>For the next Build only (yaw 0): what lies behind this plane is left out (somebody half in a hole in a wall or the floor).</summary>
        internal static bool Cuts; internal static P CutN; internal static float CutD;
        internal static void Build(P[] bV, P[] bN, float yaw, bool dead, Model m, UnityEngine.Mesh mesh, bool once = false)
        {
            float c = Mathf.Cos(yaw), s = Mathf.Sin(yaw); int n = 0, tn = 0, nf = m.F.Length / 3, vn = m.Corners; var F = m.F;
            bool cut = Cuts; Cuts = false; for (int i = 0; i < m.V.Length; i++) { var p = bV[i]; Below[i] = p.z <= 0f; if (cut) { float over = p.x * CutN.x + p.y * CutN.y + p.z * CutN.z + CutD; Below[i] = over <= 0f; if (over < 0f) p = p - CutN * over; } else if (Below[i] && dead) p.z = 0f; float x = p.x * c - p.y * s, y = p.x * s + p.y * c; Sx[i] = x / Unit; Sy[i] = (p.z * Cos + y * Sin) / Unit; Sz[i] = (p.z * Sin - y * Cos) / Unit; var q = bN[i]; x = q.x * c - q.y * s; y = q.x * s + q.y * c; Way[i] = new Vector3(x, q.z * Cos + y * Sin, y * Cos - q.z * Sin); }          // right, up, toward us; Unity looks along +z
            for (int t = 0; t < nf; t++) { int i0 = F[t * 3], i1 = F[t * 3 + 1], i2 = F[t * 3 + 2]; if ((Sx[i1] - Sx[i0]) * (Sy[i2] - Sy[i0]) - (Sx[i2] - Sx[i0]) * (Sy[i1] - Sy[i0]) <= 0f || (dead || cut) && Below[i0] && Below[i1] && Below[i2]) continue; Keys[n] = Sz[i0] + Sz[i1] + Sz[i2]; Items[n++] = t; }
            Array.Sort(Keys, Items, 0, n); if (once) n = Uncover(F, n); for (int i = 0; i < vn; i++) { int v = m.At[i]; Verts[i] = new Vector3(Sx[v], Sy[v], 0f); Norms[i] = Way[v]; } for (int i = 0; i < n; i++) { int t = Items[i] * 3; Tris[tn++] = m.Tri[t]; Tris[tn++] = m.Tri[t + 2]; Tris[tn++] = m.Tri[t + 1]; }
            mesh.Clear(); mesh.SetVertices(Verts, 0, vn); mesh.SetNormals(Norms, 0, vn); mesh.SetUVs(0, m.AtUv, 0, vn); mesh.SetTriangles(Tris, 0, tn, 0, false); mesh.bounds = new Bounds(Vector3.zero, new Vector3(8f, 8f, 1f));
        }

        const int Grid = 80; const float Fine = 25f; static readonly int[] Taken = new int[Grid * Grid]; static int _stamp;
        /// <summary>Leaves out every triangle that lies wholly behind nearer ones, on a grid of 25 cells a tile (three pixels each at 1080p). The list runs from far to near. Each edge is stepped along, not worked out again for every cell.</summary>
        static int Uncover(int[] F, int n)
        {
            _stamp++; int kept = n; var taken = Taken; for (int i = n - 1; i >= 0; i--)
            {
                int t = Items[i] * 3, a = F[t], b = F[t + 1], c = F[t + 2]; float ax = Sx[a] * Fine + 40f, ay = Sy[a] * Fine + 25f, bx = Sx[b] * Fine + 40f, by = Sy[b] * Fine + 25f, cx = Sx[c] * Fine + 40f, cy = Sy[c] * Fine + 25f; bool shows = false, hit = false;
                int x0 = (int)(ax < bx ? ax < cx ? ax : cx : bx < cx ? bx : cx), x1 = (int)(ax > bx ? ax > cx ? ax : cx : bx > cx ? bx : cx), y0 = (int)(ay < by ? ay < cy ? ay : cy : by < cy ? by : cy), y1 = (int)(ay > by ? ay > cy ? ay : cy : by > cy ? by : cy); if (x0 < 0) x0 = 0; if (y0 < 0) y0 = 0; if (x1 >= Grid) x1 = Grid - 1; if (y1 >= Grid) y1 = Grid - 1;
                float dx1 = by - ay, dx2 = cy - by, dx3 = ay - cy, dy1 = bx - ax, dy2 = cx - bx, dy3 = ax - cx, u = x0 + 0.5f; for (int y = y0; y <= y1; y++)
                {
                    float v = y + 0.5f, e1 = dy1 * (v - ay) - dx1 * (u - ax), e2 = dy2 * (v - by) - dx2 * (u - bx), e3 = dy3 * (v - cy) - dx3 * (u - cx); for (int at = y * Grid + x0, end = y * Grid + x1; at <= end; at++) { if (e1 >= 0f && e2 >= 0f && e3 >= 0f) { hit = true; if (taken[at] != _stamp) { taken[at] = _stamp; shows = true; } } e1 -= dx1; e2 -= dx2; e3 -= dx3; }
                }
                if (shows || !hit) Items[--kept] = Items[i];          // (a sliver between two cells is kept: a thin leg is made of them)
            }
            Array.Copy(Items, kept, Items, 0, n - kept); return n - kept;
        }

        // ---- in the scene (as LiveGaunt.Show) ----
        sealed class Skin { public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public UnityEngine.Material Lit, Flat; public Color Tint = Color.white; public Mutant Lying, Who; }
        static readonly Dictionary<SpriteRenderer, Skin> Skins = new Dictionary<SpriteRenderer, Skin>();
        public static bool Drawn(ICombatant u) => On && Rt.On && u is Mutant m && !(u is HumanEnemy) && (m.Db?.Name ?? m.Name) == Name && Get() != null;
        public static void Show(ICombatant u, SpriteRenderer marker, float tile, bool dying)
        {
            bool on = Drawn(u); Skins.TryGetValue(marker, out var s); if (!on && s == null) return; if (on) marker.enabled = false; else { if (s.Go != null && s.Go.activeSelf) { s.Go.SetActive(false); marker.enabled = !LiveGaunt.Drawn(u) && !LiveProwler.Drawn(u); } return; }
            var model = Get(); if (s == null || s.Go == null)
            {
                s = Skins[marker] = new Skin { Go = new GameObject("LiveMaw"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh;
                var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); var flat = Shader.Find("Universal Render Pipeline/Unlit"); if (lit != null) s.Lit = new UnityEngine.Material(lit) { mainTexture = model.Skin }; if (flat != null) s.Flat = new UnityEngine.Material(flat) { mainTexture = model.Skin };
            }
            if (s.Who != u) { s.Who = (Mutant)u; var skin = model.Looks[NetWorld.LookOf(s.Who, model.Looks.Length)]; if (s.Lit != null) s.Lit.mainTexture = skin; if (s.Flat != null) s.Flat.mainTexture = skin; }
            if (!s.Go.activeSelf) s.Go.SetActive(true); if (!(dying && s.Lying != u) && s.Lying != u) using (Perf.Sec("live maw")) { var b = Tick((Mutant)u, model, Time.time); Pose(b, model); Build(b, model, s.Mesh); s.Lying = b.Dead && Time.time - b.Died > 3.2f ? (Mutant)u : null; }          // (the killing blow still on its way: it holds as it is; a body at rest is not worked out again)
            float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.localRotation = Quaternion.identity; s.Go.transform.localPosition = new Vector3(0f, -LiveMutants.Ground * k, 0f);
            var use = Lighting2D.On && s.Lit != null ? s.Lit : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID; if (s.Lit != null && marker.color != s.Tint) { s.Tint = marker.color; s.Lit.SetColor("_White", s.Tint); }
        }
        /// <summary>How much wider than a man's its ground shadow is; 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || !Bodies.TryGetValue((Mutant)u, out var b)) return 0f; float s = Mathf.Abs(Mathf.Sin(b.Yaw)); return Mathf.Lerp(2.5f, 1.8f, s * s); }

        // ---- for the harness and the films (ArtSource/mutants3d/maw_show.py) ----
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { if (!Drawn(m)) return false; var model = Get(); var b = Tick(m, model, now); Pose(b, model); if (into != null) Build(b, model, into); return true; }
        public static (bool planted, bool torn, float x, float y) FootOf(Mutant m, int k) { if (!Bodies.TryGetValue(m, out var b)) return default; var d = Turned(b.Claw[k], b.Yaw); return (!b.Feet[k].Up && !(k < 2 && (b.Now.Paw > 0.2f || b.Now.Step > 0.2f)), b.Torn[k], (b.X + d.x) / Unit, -(b.Y + d.y) * Sin / Unit); }
        /// <summary>How open the mouth is (0 at rest, 1 fully, below 0 shut), which way the body and the head point, how far the body is ahead of its place (tiles), whether it is running a charge or skidding.</summary>
        public static (float open, float body, float head, float fwd, bool runs, bool skids) StateOf(Mutant m) => Bodies.TryGetValue(m, out var b) ? (b.Now.Open, b.Yaw, Wrap(b.Yaw + b.Look + b.Now.Turn), (b.Fwd.X + b.Now.Fwd + b.Slid) / Unit, b.Ran, b.Skid > 0f && b.At - b.Skid < 1.1f) : default;
        public static int Corners(Mutant m, float[] into) { if (!Bodies.TryGetValue(m, out var b)) return 0; int n = Get().V.Length; for (int i = 0; i < n; i++) { into[i * 3] = b.V[i].x; into[i * 3 + 1] = b.V[i].y; into[i * 3 + 2] = b.V[i].z; } return n; }
        /// <summary>How high the highest corner of the trunk and of the head lie (tiles), and the lowest corner of all.</summary>
        public static (float back, float head, float low) TopsOf(Mutant m) { if (!Bodies.TryGetValue(m, out var b)) return default; var model = Get(); float back = -99f, head = -99f, low = 99f; for (int i = 0; i < model.V.Length; i++) { float z = b.V[i].z; if (model.Bone[i] == 0) back = Mathf.Max(back, z); else if (model.Bone[i] >= 2 && model.Bone[i] <= 4) head = Mathf.Max(head, z); low = Mathf.Min(low, z); } return (back / Unit, head / Unit, low / Unit); }
    }
}
