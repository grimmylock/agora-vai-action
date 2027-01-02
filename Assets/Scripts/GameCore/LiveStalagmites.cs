// 2027-01-02: the Gallery's four stalagmites as models (rules: Stalagmites.cs; ArtSource/mutants3d/stalagmite). Each is four pieces that fit together: the stump and the shaft in three. Standing it is one still picture; cracked it has shifted on its foot and sheds sand; falling it goes over whole, and where it lands it breaks:
// the pieces lie along the way it fell, or across his back as long as he is pinned, and roll off when he rises. View only, from the state every machine has. A standing one goes thin while the player who looks is behind it.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static class LiveStalagmites
    {
        const float Unit = 32f, Sin = 0.5f; static readonly LiveRig[] _rig = new LiveRig[2]; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(4);
        sealed class Body { public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public P[] V, N; public Stalagmites.St Was; public bool Known, Still; public float Thin = 1f, At, Wy, Dust; public readonly Vector2[] On = new Vector2[4]; public bool OnHim; }
        static readonly Body[] _b = new Body[4]; static readonly M[] T = new M[4]; static readonly P[] To = new P[4]; static readonly float[] Yaw = { 0.3f, 2.4f, 4.1f, 5.6f }; static readonly Splashes Sand = new Splashes("blood"); static float _frameAt = -9f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { _tried = false; _rig[0] = _rig[1] = null; Forget(); }
        public static void Forget() { System.Array.Clear(_b, 0, _b.Length); Pieces.Clear(); Sand.Clear(); _frameAt = -9f; }
        static bool Load() { if (_tried) return _rig[1] != null; _tried = true; _rig[0] = LiveRig.Load("stalagmite_a"); _rig[1] = _rig[0] == null ? null : LiveRig.Load("stalagmite_b"); return _rig[1] != null; }
        static float Ease(float t) => LiveGaunt.Ease(t); static float Roll(int a, int b) => LiveElder.Roll(a, b);

        internal static void Frame(float now)
        {
            if (_frameAt == now) return; if (!Stalagmites.Here || !Load()) { if (Pieces.Count > 0) Forget(); return; } float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; Pieces.Clear(); BossScene.Begin(now); Sand.Pictures(); for (int i = 0; i < 4; i++) One(i, now, dt); Sand.Draw(now);
        }
        static void One(int i, float now, float dt)
        {
            ref var s = ref Stalagmites.All[i]; var g = _rig[i % 2]; var b = _b[i] ??= new Body { V = new P[g.Of.V.Length], N = new P[g.Of.V.Length] }; if (!b.Known || b.Was != s.State) { if (b.Known) Changed(i, b, now); b.Was = s.State; b.Known = true; b.Still = false; b.At = s.At; }
            var p = Player.Current; if (p != null && (Mathf.Abs(s.X - p.X) > 24 || Mathf.Abs(s.Y - p.Y) > 16)) return; float t = now - s.At; float want = 1f; if (s.Up && p != null) { var (px, py) = Ballistics.Pos(p); if (Mathf.Abs(px - s.Cx) < 0.85f && py < s.Cy && py > s.Cy - 3.2f) want = 0.42f; } b.Thin += (want - b.Thin) * (1f - Mathf.Exp(-dt * 9f));
            bool moves = s.State == Stalagmites.St.Falls || s.State == Stalagmites.St.Cracked && t < 1.2f || s.State == Stalagmites.St.Down && (t < 1.2f || b.OnHim); if (!b.Still || moves) { Pose(i, b, g, now, t); g.Skin(T, To, b.V, b.N); LiveMaw.Build(b.V, b.N, 0f, true, g.Of, b.Mesh); b.Mesh.bounds = new Bounds(Vector3.zero, new Vector3(12f, 12f, 1f)); b.Still = !moves; }
            LiveGrowths.Shade(s.Cx, s.Cy + 0.05f, 0.95f, 0.5f); if (s.State == Stalagmites.St.Falls) for (int k = 1; k <= 3; k++) LiveGrowths.Shade(s.Cx + s.Dx * (k - 0.2f), s.Cy + s.Dy * (k - 0.2f), 0.9f, 0.10f + 0.42f * Mathf.Clamp01(t / Stalagmites.FallFor)); else if (s.State == Stalagmites.St.Down && !b.OnHim) for (int k = 1; k <= 3; k++) LiveGrowths.Shade(s.Cx + s.Dx * Far[k], s.Cy + s.Dy * Far[k] + 0.1f, 0.7f, 0.4f);
            if (s.State == Stalagmites.St.Cracked && now > b.Dust) { b.Dust = now + 1.1f + 1.3f * Roll((int)(now * 7f), i); Sand.Dust(s.Cx, s.Cy, 0.6f, 2, 0.6f, now); Sand.Chips(s.Cx + 0.4f * (Roll((int)(now * 11f), i) - 0.5f), s.Cy + 0.2f, 2, 0.9f, now); }
            float row = s.Up || s.State == Stalagmites.St.Falls ? s.Cy + 0.15f + (s.State == Stalagmites.St.Falls ? Mathf.Max(0f, s.Dy) * 2f * Mathf.Clamp01(t / Stalagmites.FallFor) : 0f) : b.OnHim ? Mathf.Max(b.Wy, s.Cy) + 2.2f : s.Cy + 0.1f + Mathf.Min(0f, s.Dy) * 0.5f;
            Pieces.Add(new LiveSpecimen.Piece { Mesh = b.Mesh, Skin = g.Of.Skin, X = s.Cx, Y = -s.Cy, Row = row, Lit = true, Tint = new Color(1f, 1f, 1f, b.Thin) });
        }
        static readonly float[] Far = { 0f, 0.95f, 2.05f, 2.95f };
        static void Changed(int i, Body b, float now)
        {
            ref var s = ref Stalagmites.All[i]; switch (s.State)
            {
                case Stalagmites.St.Cracked: LiveElder.Crack(LiveElder.Dig.Crater, s.Cx, s.Cy, 0.9f, now); Sand.Dust(s.Cx, s.Cy, 1.3f, 16, 2.2f, now); Sand.Chips(s.Cx, s.Cy + 0.2f, 12, 2.2f, now); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 1f, 0.7f, 0.5f); break;
                case Stalagmites.St.Falls: Sand.Dust(s.Cx, s.Cy, 1f, 10, 1.8f, now); Sand.Chips(s.Cx, s.Cy, 12, 2.6f, now); BossScene.Sound("weaver_crack", s.Cx, s.Cy, 1f, 0.6f, 0.15f); break;
                case Stalagmites.St.Down:
                    b.OnHim = s.Pins; if (s.Pins) { float w = GrinderBody.Nearest(s.Cx + s.Dx * 1.4f, s.Cy + s.Dy * 1.4f, 1.7f); for (int k = 1; k < 4; k++) b.On[k] = GrinderBody.At(Mathf.Max(0f, w - 1.25f * (k - 1))); b.Wy = Mathf.Max(b.On[1].y, b.On[3].y); } for (int k = 1; k <= 3; k++) { float x = s.Cx + s.Dx * Far[k], y = s.Cy + s.Dy * Far[k]; Sand.Dust(x, y, 1.3f, 12, 2.8f, now); Sand.Chips(x, y, 8, 3f, now); }
                    if (!s.Pins) LiveElder.Crack(LiveElder.Dig.Crater, s.Cx + s.Dx * 1.9f, s.Cy + s.Dy * 1.9f, 0.8f, now); BossScene.Sound("hz_slam_heavy", s.Cx + s.Dx * 1.5f, s.Cy + s.Dy * 1.5f, 1f, 0.95f, 0.6f); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 1f, 1.1f); break;
            }
        }
        /// <summary>Where the four pieces are, from the foot of the stone.</summary>
        static void Pose(int i, Body b, LiveRig g, float now, float t)
        {
            ref var s = ref Stalagmites.All[i]; var turn = M.Spin(new P(0f, 0f, 1f), Yaw[i]); var d = new P(s.Dx, -s.Dy, 0f); var axis = new P(-d.y, d.x, 0f); float lean = 0f; var st = s.State;
            if (st == Stalagmites.St.Cracked) { float a = Yaw[i] * 3f; d = new P(Mathf.Cos(a), Mathf.Sin(a), 0f); axis = new P(-d.y, d.x, 0f); lean = 0.045f * Ease(t / 0.25f) + 0.03f * Mathf.Sin(t * 41f) * Mathf.Clamp01(1f - t); }
            float most = b.OnHim || st == Stalagmites.St.Falls && GrinderBody.Active && GrinderBody.Under(s.Cx, s.Cy, s.Cx + s.Dx * 3f, s.Cy + s.Dy * 3f, 1.65f) ? 0.95f : 1.5f; if (st >= Stalagmites.St.Falls) lean = most * (st == Stalagmites.St.Falls ? Mathf.Pow(Mathf.Clamp01(t / Stalagmites.FallFor), 2.3f) : 1f);
            var tip = M.Spin(axis, lean) * turn; var foot = turn * g.J[1]; T[0] = turn; To[0] = turn * g.J[0]; for (int k = 1; k < 4; k++) { T[k] = tip; To[k] = foot + tip * (g.J[k] - g.J[1]); } if (st != Stalagmites.St.Down) return;
            float off = b.OnHim ? Ease((t - Stalagmites.PinSeconds) / 0.45f) : 1f; if (b.OnHim && t > Stalagmites.PinSeconds + 0.6f) { b.OnHim = false; Sand.Dust(s.Cx + s.Dx * 1.5f, s.Cy + s.Dy * 1.5f, 1.2f, 12, 2f, now); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 0.7f, 1.3f, 0.1f); }
            for (int k = 1; k < 4; k++)
            {
                float half = (k < 3 ? (g.J[k + 1] - g.J[k]).z : 32f) * 0.5f, side = (Roll(i * 7 + k, 3) - 0.5f) * 0.5f, hop = Mathf.Clamp01(t / (0.34f + 0.08f * k)); var lies = M.Spin(new P(0f, 0f, 1f), (Roll(i * 5 + k, 8) - 0.5f) * 1.5f) * M.Spin(axis, 1.5708f) * M.Spin(new P(0f, 0f, 1f), Yaw[i] + 2f * Roll(i + k, 5));
                var mid = new P((s.Dx * Far[k] - s.Dy * side) * Unit, -(s.Dy * Far[k] + s.Dx * side) * 2f * Unit, 16f - 2f * k); if (b.OnHim) { var up = new P((b.On[k].x - s.Cx) * Unit, -(b.On[k].y - s.Cy) * 2f * Unit, 2.72f * Unit + 9f - 2f * k); mid = up * (1f - off) + mid * off; mid.z += 10f * Mathf.Sin(Mathf.PI * off); }
                var from = To[k] + T[k] * new P(0f, 0f, half); var at = from * (1f - hop) + mid * hop; at.z += 22f * Mathf.Sin(Mathf.PI * hop) * (1f - hop * 0.5f); if (hop > 0.25f) T[k] = lies; To[k] = at - T[k] * new P(0f, 0f, half);
            }
        }
        internal static string SkinName(Texture2D t) => _rig[1] == null ? null : t == _rig[0].Of.Skin ? "stalagmite_a" : t == _rig[1].Of.Skin ? "stalagmite_b" : null;
        static LiveSpecimen.View _one; static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { if (!Stalagmites.Here && Pieces.Count == 0) return; using (Perf.Sec("stalagmites")) Frame(Time.time); if (Pieces.Count == 0) return; if (_one == null) { _one = new GameObject("LiveStalagmites").AddComponent<LiveSpecimen.View>(); _one.L = Pieces; _one.Fresh = Fresh; } BossScene.Need(); }
    }
}
