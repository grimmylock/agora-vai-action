// 2027-01-01: the two growths of Secret Lab Gamma as models posed every frame (rules: Growths.cs; models: ArtSource/mutants3d/growths). View only, from what the rules, or a friend's copy of them, say.
// The nerveling: six legs of three bones that walk three and three, a body, an eye with two lids. Lying it is flat, dull and shut, a part of the patch; crouched it is small with the eye wide on you; in the air it opens like a hand; holding on, its legs close round the head; dead it lies on its back, legs drawn in.
// The knot: a heap that breathes, one eye that follows you, four arms of ten bones; shot off, an arm leaves a stump and lies on the floor. Dead its two halves fall apart to both sides of the door and stay there.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static class LiveGrowths
    {
        const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f; static readonly float[] Leg = { 0.52f, 1.42f, 2.5f, 3.78f, 4.86f, 5.77f };
        static readonly Color White = new Color(1f, 1f, 1f, 1f); static LiveRig _small, _big, _arm; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(24); static float _frameAt = -9f; static string _zone; static readonly Splashes Gore = new Splashes("blood"); static BossScene.Pic _white;
        struct Pose
        {
            public float L1, L2, L3, Pitch, Roll, Open, Gait, Shake, Sink, Dull; public static Pose Mix(in Pose a, in Pose b, float t) { t = Mathf.Clamp01(t); float F(float p, float q) => p + (q - p) * t; return new Pose { L1 = F(a.L1, b.L1), L2 = F(a.L2, b.L2), L3 = F(a.L3, b.L3), Pitch = F(a.Pitch, b.Pitch), Roll = F(a.Roll, b.Roll), Open = F(a.Open, b.Open), Gait = F(a.Gait, b.Gait), Shake = F(a.Shake, b.Shake), Sink = F(a.Sink, b.Sink), Dull = F(a.Dull, b.Dull) }; }
        }
        static readonly Pose Lies = new Pose { L1 = -0.05f, Open = 0f, Sink = 7f, Dull = 1f }, Stands = new Pose { L1 = 0.62f, L2 = -0.80f, L3 = -0.55f, Open = 0.7f }, Crouched = new Pose { L1 = 0.95f, L2 = -1.25f, L3 = -0.75f, Open = 1.15f, Pitch = -0.30f, Shake = 0.35f }, Flies = new Pose { L1 = 0.35f, L2 = 0.15f, L3 = 0.25f, Open = 1.3f, Pitch = -0.85f },
            Clings = new Pose { L1 = -0.30f, L2 = -0.95f, L3 = -0.80f, Open = 0.85f }, Dead = new Pose { L1 = 0.75f, L2 = 0.95f, L3 = 0.95f, Roll = 2.75f, Open = 0.25f };
        sealed class Body { public Mutant U; public float X, Y, High, Yaw, Life, DiedAt, TintAt = -9f, Step, FellFrom; public Color Tint; public int Hp; public bool Known, Gone, Drew; public Pose Now = Lies; public Growths.St Was; public readonly P[] V, N; public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public readonly PicHits Hit; public Body(int n) { Hit = new PicHits(n); V = new P[n]; N = new P[n]; } }
        static readonly List<Body> Bodies = new List<Body>(16); static readonly M[] T = new M[24]; static readonly P[] To = new P[24];
        sealed class Limb { public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(), Cut = new UnityEngine.Mesh(); public readonly PicHits Hit = new PicHits(500); public P[] V, N; public Growths.Does Was; public readonly float[] Yaw = new float[Bones], Up = new float[Bones]; public float CutX, CutY, CutYaw; public bool Off; }
        const int Bones = 10; const float Hangs = 0.42f;          // (how high up the door it sits)
        static readonly Limb[] Limbs = new Limb[Growths.Arms]; static Body _heap; static P[] _cv, _cn; static int _lastArm = -1; static float _lastAt = -9f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { _small = _big = _arm = null; _tried = false; Forget(); }
        public static void Forget() { Bodies.Clear(); _heap = null; System.Array.Clear(Limbs, 0, Limbs.Length); Pieces.Clear(); Gore.Clear(); _zone = null; _lastArm = -1; }
        static bool Load() { if (_tried) return _arm != null; _tried = true; _small = LiveRig.Load("growth_nerveling"); _big = LiveRig.Load("growth_knot"); _arm = LiveRig.Load("growth_arm"); if (_small == null || _big == null) _arm = null; return _arm != null; }
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        static void Draw(UnityEngine.Mesh m, LiveRig g, float x, float y, float high, float row, int nudge, Color tint) => Pieces.Add(new LiveSpecimen.Piece { Mesh = m, Skin = g.Of.Skin, X = x, Y = -y + high, Row = row, Nudge = nudge, Lit = true, Tint = tint });

        /// <summary>Once a picture (CombatFxView, or a film).</summary>
        internal static void Frame(float now)
        {
            if (_frameAt == now) return; if (Growths.All.Count == 0 && Growths.Knot == null || !Rt.On || !Load()) { if (_zone != null) Forget(); return; } if (_zone != TerrainMap.ZoneId) { Forget(); _zone = TerrainMap.ZoneId; }
            float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; _turn++; Pieces.Clear(); BossScene.Begin(now); Gore.Pictures(); if (_white.W <= 0f) _white = BossScene.Of("white");
            for (int i = Bodies.Count - 1; i >= 0; i--) { bool here = false; for (int k = 0; k < Growths.All.Count && !here; k++) here = Growths.All[k].U == Bodies[i].U; if (!here) Bodies.RemoveAt(i); }
            for (int i = 0; i < Growths.All.Count; i++) { var n = Growths.All[i]; Body b = null; for (int k = 0; k < Bodies.Count && b == null; k++) if (Bodies[k].U == n.U) b = Bodies[k]; if (b == null) Bodies.Add(b = new Body(_small.Of.V.Length) { U = n.U, Hp = n.U.Hp, Yaw = n.U.X * 1.7f + n.U.Y * 2.3f, Life = (n.U.X * 7 + n.U.Y * 3) % 11, Was = n.State }); Small(b, n, now, dt); }
            if (Growths.Knot != null) Heap(now, dt); else _heap = null; Gore.Draw(now);
        }

        // ---- the nerveling ----
        static void Small(Body b, Growths.Nerve n, float now, float dt)
        {
            bool dead = !b.U.IsAlive(); var (x, y) = Rt.Centre(b.U); float t = now - n.At, s = now - b.DiedAt; if (b.Known) { float mx = x - b.X, my = y - b.Y, d = Mathf.Sqrt(mx * mx + my * my); if (d < 1.5f) b.Step += d; if (!dead && n.State == Growths.St.Scuttles && d > 0.004f) Turn(b, Mathf.Atan2(-my, mx), dt, 0.10f); } if (dead && !b.Gone) { b.Gone = true; b.DiedAt = b.Known ? now : now - 9f; s = now - b.DiedAt; b.FellFrom = b.High; if (b.Known) { Gore.Splash(x, y, b.High, 0.8f, now); BossScene.Sound("hit_flesh", x, y, 0.8f, 1.5f); } }
            b.X = x; b.Y = y; b.Life += dt; if (b.U.Hp < b.Hp && !dead) Gore.Splash(x, y, b.High + 0.15f, 0.5f, now); b.Hp = b.U.Hp; if (b.Was != n.State) { Changed(b, n, now); b.Was = n.State; } b.Known = true;
            bool sees = LiveMutants.Prey(b.U, x, y, out float px, out float py); float to = sees ? Mathf.Atan2(-(py - y), px - x) : b.Yaw; Pose want; float quick = 0.09f, high = 0f; switch (n.State)
            {
                case Growths.St.Lies: want = Lies; want.L1 += 0.03f * Mathf.Sin(b.Life * 1.3f); break;
                case Growths.St.Stirs: { float k = t / Growths.StirFor; want = Pose.Mix(Lies, Stands, LiveGaunt.Ease(k * 1.15f)); want.Shake = 1f - k * 0.6f; want.Open = k > 0.35f ? 1f : 0f; Turn(b, to, dt, 0.25f); break; }
                case Growths.St.Crouches: want = Crouched; quick = 0.12f; Turn(b, to, dt, 0.06f); break;
                case Growths.St.Leaps: want = Flies; quick = 0.05f; if (b.High <= 0f) Turn(b, to, 1f, 0.01f); high = Growths.LeapHigh * Mathf.Sin(Mathf.Clamp01(t / Growths.LeapFor) * Mathf.PI * 0.86f); break;
                case Growths.St.Clings: want = Clings; quick = 0.05f; high = Growths.Head; want.Shake = 0.5f + 0.5f * Mathf.Sin(now * 9f); want.Pitch = 0.25f * Mathf.Sin(now * 7f); want.Roll = 0.22f * Mathf.Sin(now * 5.3f); break;
                case Growths.St.Tumbles: { float k = Mathf.Clamp01(t / Growths.TumbleFor); want = k < 0.55f ? Dead : Stands; want.Open = 1f; if (k < 0.55f) { want.Gait = 1.4f; } quick = 0.11f; high = Mathf.Max(0f, b.High + dt * (t < 0.12f && b.High > 0.05f ? 2.5f : -3.4f)); break; }
                default: want = Stands; want.Gait = 1f; break;
            }
            if (dead) { want = Dead; quick = 0.13f; high = Mathf.Max(0f, b.FellFrom - 5f * s * s); if (s > 8f) b.Now = Dead; else if (s < 1.4f) { want.Shake = 0.7f * (1.4f - s); want.L2 += 0.25f * Mathf.Sin(s * 27f) * (1f - s / 1.4f); } float r = 0.5f * Mathf.Clamp01((s - 0.15f) / 1.2f); if (r > 0.02f) BossScene.Lay(BossScene.Floor, BossScene.Of("blood_pool1"), x, y + 0.05f, 0f, r * 1.9f, r * 1.1f, 40f * (b.U.X % 9), BossScene.See(0.8f)); }
            b.High = high; bool seen = Near(x, y), still = b.Drew && (dead ? s > 3f : n.State == Growths.St.Lies && (_turn + b.U.X) % 4 != 0); if (!seen) { b.Drew = false; if (!still) b.Now = Pose.Mix(b.Now, want, 1f); return; } if (!still) { b.Now = Pose.Mix(b.Now, want, Soft(n.State == Growths.St.Lies && !dead ? dt * 4f : dt, quick)); Put(b, b.Now, now, sees, px, py); } var tint = now - b.TintAt < 0.2f ? b.Tint : Color.Lerp(White, new Color(0.62f, 0.55f, 0.50f), b.Now.Dull); bool on = n.State == Growths.St.Clings && !dead;
            if (!dead || s < 0.5f) Shade(x, y + 0.02f, 0.42f - 0.10f * Mathf.Clamp01(high), 0.34f * (1f - 0.4f * Mathf.Clamp01(high)) * (1f - b.Now.Dull)); if (!still) { LiveMaw.Build(b.V, b.N, b.Yaw, high <= 0.01f, _small.Of, b.Mesh); b.Drew = true; } Draw(b.Mesh, _small, x, y, high, on ? y + 0.55f : y + 0.05f, on ? 3 : 0, tint);
        }
        static int _turn;
        /// <summary>Close enough to be seen by whoever plays here; the others are not posed at all.</summary>
        static bool Near(float x, float y) { var p = Player.Current; if (p == null) return true; float dx = x - p.X, dy = y - p.Y; return dx * dx < 20f * 20f && dy * dy < 13f * 13f; }
        static void Turn(Body b, float to, float dt, float slow) { float d = Mathf.DeltaAngle(b.Yaw * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad; b.Yaw += d * Soft(dt, slow); }
        static void Changed(Body b, Growths.Nerve n, float now)
        {
            switch (n.State) { case Growths.St.Stirs: BossScene.Sound("hit_flesh", b.X, b.Y, 0.5f, 1.7f); Gore.Splash(b.X, b.Y, 0f, 0.5f, now); break; case Growths.St.Crouches: BossScene.Sound("weaver_crack", b.X, b.Y, 0.35f, 2f); break; case Growths.St.Leaps: BossScene.Sound("swing", b.X, b.Y, 0.7f, 1.6f); break; case Growths.St.Clings: BossScene.Sound("hit_flesh", b.X, b.Y, 1f, 1.1f, 0.18f); break; case Growths.St.Tumbles: BossScene.Sound("hit_flesh", b.X, b.Y, 0.6f, 1.4f); Gore.Dust(b.X, b.Y, 0.3f, 6, 1.1f, now); break; }
        }
        /// <summary>Bends it: each leg turns up and down about its own side and swings about the body, three and three; the body is then set down on its feet.</summary>
        static void Put(Body b, in Pose q, float now, bool sees, float px, float py)
        {
            float shakes = q.Shake; float J(float f, float a) => a * shakes * Mathf.Sin(now * f + b.Life); var body = M.Spin(new P(1f, 0f, 0f), q.Roll + J(47f, 0.05f)) * M.Sy(q.Pitch + J(39f, 0.06f)); var at = new P(J(53f, 0.5f), J(61f, 0.5f), _small.J[0].z); T[0] = body; To[0] = at; float low = 0f; float walk = b.Step * 9.5f;
            for (int k = 0; k < 6; k++)
            {
                float a = Leg[k], ph = walk + (k % 2) * Mathf.PI + (q.Gait > 1.1f ? now * 31f + k : 0f), lift = Mathf.Max(0f, Mathf.Sin(ph)) * 0.42f * q.Gait, sw = Mathf.Cos(ph) * 0.34f * q.Gait * (Mathf.Sin(a) >= 0f ? 1f : -1f); var side = new P(Mathf.Sin(a), -Mathf.Cos(a), 0f); int j = 1 + 3 * k; float i_ = 0.07f * Mathf.Sin(b.Life * 2.1f + k * 1.9f);
                T[j] = body * M.Sz(-sw) * M.Spin(side, q.L1 + lift + i_ * (1f - q.Dull)); To[j] = at + body * (_small.J[j] - _small.J[0]); T[j + 1] = T[j] * M.Spin(side, q.L2 - lift * 0.5f); To[j + 1] = To[j] + T[j] * (_small.J[j + 1] - _small.J[j]); T[j + 2] = T[j + 1] * M.Spin(side, q.L3 + i_); To[j + 2] = To[j + 1] + T[j + 1] * (_small.J[j + 2] - _small.J[j + 1]); float foot = (To[j + 2] + T[j + 2] * new P(6f * Mathf.Cos(a), 6f * Mathf.Sin(a), -0.4f)).z; if (foot < low) low = foot;
            }
            float up = b.High > 0.01f ? 0f : Mathf.Abs(q.Roll) > 1.2f ? 4.0f - at.z * 0.2f : -low - q.Sink * 0.1f; if (b.High <= 0.01f || low < 0f) for (int k = 0; k < 19; k++) To[k].z += up; var eye = To[0] + body * (_small.J[19] - _small.J[0]); float yaw = 0f; if (sees) yaw = Mathf.Clamp(Mathf.DeltaAngle(b.Yaw * Mathf.Rad2Deg, Mathf.Atan2(-(py - b.Y), px - b.X) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -0.7f, 0.7f);
            float blink = Mathf.Repeat(b.Life, 4.3f) < 0.14f ? 0.1f : 1f, open = q.Open * blink; T[19] = body * M.Sz(yaw * 0.8f); T[20] = body * M.Spin(new P(0f, -1f, 0f), 0.75f * open); T[21] = body * M.Spin(new P(0f, 1f, 0f), 0.5f * open); To[19] = To[20] = To[21] = eye; _small.Skin(T, To, b.V, b.N);
        }

        // ---- the knot ----
        static void Heap(float now, float dt)
        {
            var u = Growths.Knot; if (_heap == null || _heap.U != u) { _heap = new Body(_big.Of.V.Length) { U = u, Hp = u.Hp }; for (int i = 0; i < Limbs.Length; i++) { Limbs[i] = new Limb { V = new P[_arm.Of.V.Length], N = new P[_arm.Of.V.Length], Was = Growths.Arm_[i].State }; for (int k = 0; k < Bones; k++) Rests(i, k, 0f, out Limbs[i].Yaw[k], out Limbs[i].Up[k]); } }
            var b = _heap; bool dead = !u.IsAlive(); (b.X, b.Y) = Rt.Centre(u); if (dead && !b.Gone) { b.Gone = true; b.DiedAt = b.Known ? now : now - 99f; if (b.Known) { for (int i = 0; i < 6; i++) Gore.Splash(b.X - 1.1f + i * 0.44f, b.Y + 0.1f, 0.3f + 0.25f * (i % 3), 1.5f, now); BossScene.Sound("hz_splash", b.X, b.Y, 1f, 0.7f, 0.35f); } } float s = now - b.DiedAt; b.Life += dt; bool shut = now - Growths.ShutAt < Growths.ShutFor;
            if (u.Hp < b.Hp && !dead) Gore.Splash(b.X + 1.2f * (LiveElder.Roll((int)(now * 50f), 1) - 0.5f), b.Y - 0.2f, 0.9f, 0.6f, now); b.Hp = u.Hp; b.Known = true; bool sees = LiveMutants.Prey(u, b.X, b.Y, out float px, out float py); b.Now.Open = Mathf.Lerp(b.Now.Open, dead ? 0.2f : shut ? -0.05f : !u.IsAggroed ? 0.25f : 1f, Soft(dt, 0.08f)); b.Now.Sink = Mathf.Lerp(b.Now.Sink, shut && !dead ? 1f : 0f, Soft(dt, 0.07f)); b.Yaw = -Mathf.PI / 2f;          // (its eye leans to us, the heap lies across the door)
            if (!Near(b.X, b.Y)) { b.Drew = false; return; } bool still = b.Drew && dead && s > 4f;
            float breath = 1f + 0.022f * Mathf.Sin(b.Life * 1.7f) - 0.10f * b.Now.Sink, wide = 1f - 0.05f * b.Now.Sink; if (shut) wide += 0.012f * Mathf.Sin(now * 49f); var size = new M { a = wide, e = wide, i = breath }; var eye = _big.J[1]; if (!dead)
            {
                T[0] = T[4] = size; To[0] = To[4] = default; for (int k = 1; k < 4; k++) To[k] = size * eye; float way = sees ? Mathf.DeltaAngle(b.Yaw * Mathf.Rad2Deg, Mathf.Atan2(-(py - b.Y), px - b.X) * Mathf.Rad2Deg) * Mathf.Deg2Rad : 0.4f * Mathf.Sin(b.Life * 0.5f); T[1] = M.Spin(new P(-Mathf.Sin(way), Mathf.Cos(way), 0f), sees ? 0.62f : 0.2f); float bl = Mathf.Repeat(b.Life, 5.7f) < 0.16f ? 0.05f : 1f; T[2] = M.Spin(new P(0f, -1f, 0f), 0.75f * b.Now.Open * bl); T[3] = M.Spin(new P(0f, 1f, 0f), 0.6f * b.Now.Open * bl);
            }
            else
            {
                float k = LiveGaunt.Ease((s - 0.25f) / 0.9f), shake = s < 0.5f ? 1.5f * Mathf.Sin(s * 71f) * (1f - s * 2f) : 0f; for (int h = 0; h < 2; h++) { float q = h == 0 ? 1f : -1f; var m = M.Sx(-q * 0.34f * k) * new M { a = 1f + 0.10f * k, e = 1f - 0.12f * k, i = 1f - 0.34f * k }; T[h * 4] = m; To[h * 4] = new P(-33f * k + shake, q * 31f * k, 13f * k + 5f * Mathf.Sin(k * Mathf.PI)); }          // each half falls over on its own side, out of the doorway and into the corridor
                for (int i = 1; i < 4; i++) { T[i] = T[0] * M.Spin(new P(0f, i == 3 ? 1f : -1f, 0f), i == 1 ? 0f : 0.35f * b.Now.Open); To[i] = To[0] + T[0] * eye; } float r = 1.15f * Mathf.Clamp01((s - 0.2f) / 1.6f); if (r > 0.02f) BossScene.Lay(BossScene.Floor, BossScene.Of("blood_pool1"), b.X, b.Y - 0.95f, 0f, r * 2f, r * 0.62f, 0f, BossScene.Tint(0.62f, 0.5f, 0.5f, 0.85f));
            }
            if (!still) { _big.Skin(T, To, b.V, b.N); LiveMaw.Build(b.V, b.N, b.Yaw, true, _big.Of, b.Mesh); b.Drew = true; } float down = dead ? LiveGaunt.Ease((s - 0.25f) / 0.6f) : 0f; b.High = Hangs * (1f - down); if (!dead) Shade(b.X, b.Y - 0.55f, 1.9f, 0.5f); Draw(b.Mesh, _big, b.X, b.Y, b.High, down > 0.35f ? b.Y - 0.5f : Growths.DoorY + 1.1f, 0, now - b.TintAt < 0.2f ? b.Tint : White); for (int i = 0; i < Limbs.Length; i++) Arm(i, b, now, dt, shut);
        }
        /// <summary>How each bone of an arm stands at rest: curled on the floor beside the heap, stirring.</summary>
        static void Rests(int i, int k, float now, out float yaw, out float up) { float q = i < 2 ? 1f : -1f; yaw = Mathf.PI / 2f + q * (i % 3 == 0 ? 0.85f : 0.25f) + q * 0.34f * k + 0.10f * Mathf.Sin(now * 1.1f + i * 2f - k * 0.5f); up = k == 0 ? 0.55f : k == 1 ? 0.05f : k == 2 ? -0.55f : k < 5 ? -0.18f : 0.06f * Mathf.Sin(now * 1.6f + i - k); }
        static void Arm(int i, Body heap, float now, float dt, bool shut)
        {
            var l = Limbs[i]; var a = Growths.Arm_[i]; float t = now - a.At, aim = Mathf.Atan2(-a.Dy, a.Dx), rx = heap.X + Growths.RootX[i], ry = heap.Y + Growths.RootY[i]; bool off = a.State == Growths.Does.Gone; if (l.Was != a.State) { if (a.State == Growths.Does.Draws) BossScene.Sound("weaver_crack", rx, ry, 0.3f, 1.2f); if (a.State == Growths.Does.Whips) BossScene.Sound("swing", rx, ry, 1f, 0.8f); if (a.State == Growths.Does.Back && l.Was == Growths.Does.Whips) { float ex = rx + a.Dx * 2.6f, ey = ry + a.Dy * 2.6f; Gore.Dust(ex, ey, 0.35f, 8, 1.4f, now); BossScene.Sound("pounce_land", ex, ey, 0.7f, 1.3f, 0.10f); } if (off) Cut(l, rx, ry, now); l.Was = a.State; }
            if (off && !l.Off) { l.Off = true; if (l.CutX == 0f) { l.CutX = rx + (i < 2 ? -0.9f : 0.9f); l.CutY = ry - 0.5f; l.CutYaw = i * 1.9f; Lying(l, 1f); } } if (off && !heap.U.IsAlive() && now - heap.DiedAt > 0.3f) { Draw(l.Cut, _arm, l.CutX, l.CutY, 0f, l.CutY + 0.05f, 0, White); return; }
            for (int k = 0; k < Bones; k++)
            {
                Rests(i, k, now, out float yaw, out float up); float quick = 0.16f; if (a.State == Growths.Does.Draws) { float w = LiveGaunt.Ease(t / (Growths.DrawFor * 0.75f)); up = Mathf.Lerp(up, 1.15f + 0.20f * k + 0.05f * Mathf.Sin(now * 23f) * (t / Growths.DrawFor), w); yaw = aim; quick = 0.11f; } else if (a.State == Growths.Does.Whips) { float w = Mathf.Clamp01(t / (Growths.WhipFor * 0.62f) * 1.5f - k * 0.055f); up = Mathf.Lerp(1.15f + 0.20f * k, k == 0 ? 0.10f : k < 3 ? -0.10f : 0f, LiveGaunt.Ease(w)); yaw = aim; quick = 0.008f; } else if (a.State == Growths.Does.Back && t < 0.22f) { up = k < 3 ? -0.06f : 0f; yaw = aim; quick = 0.02f; } else if (a.State == Growths.Does.Back) quick = 0.14f;
                if (shut && a.State == Growths.Does.Rests) { up += k == 0 ? 0.5f : 0.1f; quick = 0.06f; } float e = Soft(dt, quick); l.Yaw[k] += Mathf.DeltaAngle(l.Yaw[k] * Mathf.Rad2Deg, yaw * Mathf.Rad2Deg) * Mathf.Deg2Rad * e; l.Up[k] += (up - l.Up[k]) * e;
            }
            var at = new P(0f, 0f, 10f); for (int k = 0; k < Bones; k++) { T[k] = M.Sz(l.Yaw[k]) * M.Sy(-l.Up[k]); To[k] = at; if (off && k > 1) T[k] = default; at = at + T[k] * new P(_arm.J[1].x, 0f, 0f); float floor = Mathf.Lerp(7f, 1.5f, k / (float)Bones); if (at.z < floor) at.z = floor; }
            _arm.Skin(T, To, l.V, l.N); LiveMaw.Build(l.V, l.N, 0f, true, _arm.Of, l.Mesh); float row = Mathf.Max(ry, ry + a.Dy * (a.State == Growths.Does.Whips || a.State == Growths.Does.Back ? 0.2f : 0f)) + 0.30f; if (!off) Shade(rx + Mathf.Cos(l.Yaw[3]) * 0.6f, ry - Mathf.Sin(l.Yaw[3]) * 0.6f, 0.5f, 0.25f); Draw(l.Mesh, _arm, rx, ry, 0f, row, 0, now - heap.TintAt < 0.2f && _lastArm == i ? heap.Tint : White); if (off) Draw(l.Cut, _arm, l.CutX, l.CutY, 0f, l.CutY + 0.05f, 0, White);
        }
        /// <summary>Shot off: what was beyond the second bone drops where it was and lies there.</summary>
        static void Cut(Limb l, float rx, float ry, float now) { l.Off = true; l.CutX = rx + Mathf.Cos(l.Yaw[4]) * 0.9f; l.CutY = ry - Mathf.Sin(l.Yaw[4]) * 0.9f; l.CutYaw = l.Yaw[3]; Gore.Splash(l.CutX, l.CutY, 0.4f, 1.2f, now); BossScene.Sound("hit_flesh", l.CutX, l.CutY, 1f, 0.9f, 0.1f); Lying(l, 1f); }
        static void Lying(Limb l, float curl)
        {
            _cv ??= new P[_arm.Of.V.Length]; _cn ??= new P[_arm.Of.V.Length]; var at = new P(0f, 0f, 4.5f); for (int k = 0; k < Bones; k++) { T[k] = k < 2 ? default : M.Sz(l.CutYaw + 0.42f * curl * (k - 2) * (k % 4 < 2 ? 1f : 0.3f)); To[k] = at; if (k >= 2) { at = at + T[k] * new P(_arm.J[1].x, 0f, 0f); at.z = Mathf.Lerp(4.5f, 1.2f, k / 9f); } } _arm.Skin(T, To, _cv, _cn); LiveMaw.Build(_cv, _cn, 0f, true, _arm.Of, l.Cut);
        }
        /// <summary>A soft dark on the floor: two flat ovals, the inner darker.</summary>
        internal static void Shade(float x, float y, float r, float a) { if (_white.W <= 0f) _white = BossScene.Of("white"); for (int q = 0; q < 2; q++) { float k = r * (q == 0 ? 1f : 0.72f); var c = BossScene.Tint(0f, 0f, 0f, a * 0.5f); for (int i = 0; i < 12; i += 2) { float a0 = i * 0.5236f, a1 = a0 + 0.5236f, a2 = a1 + 0.5236f; BossScene.Floor.Put(x, -y, x + Mathf.Cos(a2) * k, -y + Mathf.Sin(a2) * k * 0.55f, x + Mathf.Cos(a1) * k, -y + Mathf.Sin(a1) * k * 0.55f, x + Mathf.Cos(a0) * k, -y + Mathf.Sin(a0) * k * 0.55f, _white.U0, _white.V0, _white.U1, _white.V1, c, c); } } }

        // ---- where they are hit: on the drawn bodies (LiveHits) ----
        static Body Find(ICombatant u) { for (int i = 0; i < Bodies.Count; i++) if (Bodies[i].U == u) return Bodies[i]; return null; }
        internal static bool Hits(ICombatant u) => Growths.Is(u) && _arm != null && Time.time - _frameAt < 0.3f && u.IsAlive() && (u == Growths.Knot ? _heap : Find(u))?.Drew == true;
        static PicHits Lay(Body b, LiveRig g) { b.Hit.Lay(_frameAt, g, b.V, b.X, b.Y - b.High, b.Yaw); return b.Hit; }
        static PicHits Lay(int i) { var l = Limbs[i]; l.Hit.Lay(_frameAt, _arm, l.V, _heap.X + Growths.RootX[i], _heap.Y + Growths.RootY[i], 0f); return l.Hit; }
        static bool Has(int i) => Limbs[i] != null && !Limbs[i].Off;
        internal static float Clear(ICombatant u, float x, float y) { if (u != Growths.Knot) return Lay(Find(u), _small).Clear(x, y); float d = Lay(_heap, _big).Clear(x, y); for (int i = 0; i < Limbs.Length; i++) if (Has(i)) d = Mathf.Min(d, Lay(i).Clear(x, y)); return d; }
        internal static bool Aimed(ICombatant u, float ax, float ay, out float fx, out float fy, out float high) { float cy = u == Growths.Knot ? _heap.Y - 0.6f : Find(u).Y - 0.1f; fx = ax; fy = Mathf.Max(cy, ay - Ballistics.FeetBelow + 0.05f); high = fy + Ballistics.FeetBelow - ay; return Clear(u, ax, ay) < 0.08f; }
        internal static bool Struck(ICombatant u, float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part)
        {
            side = 0f; part = "Body"; if (u != Growths.Knot) return Lay(Find(u), _small).Struck(x0, y0, dx, dy, range, h, behind, pad, out at, null, out _); bool hit = Lay(_heap, _big).Struck(x0, y0, dx, dy, range, h, behind, pad, out at, null, out _); int arm = -1; for (int i = 0; i < Limbs.Length; i++) if (Has(i) && Lay(i).Struck(x0, y0, dx, dy, range, h, behind, pad, out float q, null, out _) && q < at) { at = q; arm = i; hit = true; } if (hit) { _lastArm = arm; _lastAt = Time.time; } return hit;
        }
        /// <summary>Which arm the last round or blade met (-1: the heap itself).</summary>
        internal static int LastArm(float now) => now - _lastAt < 0.25f ? _lastArm : -1;
        /// <summary>The nearest place a blade can reach: an arm that is out, or the heap's foot. (A blade that meets an arm cuts that arm.)</summary>
        internal static (float x, float y) Near(ICombatant u, float px, float py)
        {
            if (u != Growths.Knot) { var q = Find(u); return (q.X, q.Y); } float ex = (px - _heap.X) / 1.6f, ey = (py - _heap.Y) / 0.7f, e = Mathf.Sqrt(ex * ex + ey * ey), bx = e <= 1f ? px : _heap.X + ex / e * 1.6f, by = e <= 1f ? py : _heap.Y + ey / e * 0.7f, bd = (bx - px) * (bx - px) + (by - py) * (by - py); int arm = -1;
            for (int i = 0; i < Limbs.Length; i++) { var s = Growths.Arm_[i].State; if (!Has(i) || s != Growths.Does.Back) continue; float rx = _heap.X + Growths.RootX[i], ry = _heap.Y + Growths.RootY[i], k = Mathf.Clamp((px - rx) * Growths.Arm_[i].Dx + (py - ry) * Growths.Arm_[i].Dy, 0f, Growths.Reach), qx = rx + Growths.Arm_[i].Dx * k, qy = ry + Growths.Arm_[i].Dy * k, d = (qx - px) * (qx - px) + (qy - py) * (qy - py); if (d < bd) { bd = d; bx = qx; by = qy; arm = i; } } _lastArm = arm; _lastAt = Time.time; return (bx, by);
        }
        /// <summary>For the checks: a place on its skin in the picture.</summary>
        internal static (float x, float y) SkinAt(ICombatant u, int f) { var h = u == Growths.Knot ? Lay(_heap, _big) : Lay(Find(u), _small); f = f % (h.F.Length / 3) * 3; return ((h.X[h.F[f]] + h.X[h.F[f + 1]] + h.X[h.F[f + 2]]) / 3f, (h.Y[h.F[f]] + h.Y[h.F[f + 1]] + h.Y[h.F[f + 2]]) / 3f); }

        // ---- in the scene ----
        public static bool Drawn(ICombatant u) => Rt.On && Growths.Is(u) && Load();
        static readonly HashSet<SpriteRenderer> Hid = new HashSet<SpriteRenderer>();
        public static void Show(ICombatant u, SpriteRenderer marker) { if (Drawn(u)) { marker.enabled = false; Hid.Add(marker); var b = u == Growths.Knot ? _heap : Find(u); if (b != null) { b.Tint = marker.color; b.Tint.a = 1f; b.TintAt = marker.color.r + marker.color.g + marker.color.b > 2.95f ? -9f : Time.time; } } else if (Hid.Count > 0 && Hid.Remove(marker)) marker.enabled = true; }
        public static float ShadowWidth(ICombatant u) => Drawn(u) ? 0.02f : 0f;          // (it lays its own)
        internal static string SkinName(Texture2D t) => _arm == null ? null : t == _small.Of.Skin ? "growth_nerveling" : t == _big.Of.Skin ? "growth_knot" : t == _arm.Of.Skin ? "growth_arm" : null;
        internal static (float high, float open, bool gone) StateOf(Mutant u) { var b = u == Growths.Knot ? _heap : Find(u); return b == null ? default : (b.High, b.Now.Open, b.Gone); }
        static LiveSpecimen.View _one; static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { using (Perf.Sec("live growths")) Frame(Time.time); if (Pieces.Count == 0) return; if (_one == null) { _one = new GameObject("LiveGrowths").AddComponent<LiveSpecimen.View>(); _one.L = Pieces; _one.Fresh = Fresh; } BossScene.Need(); }
    }
}
