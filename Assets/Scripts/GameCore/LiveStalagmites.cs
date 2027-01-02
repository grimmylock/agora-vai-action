// 2027-01-02: the Gallery's stones as models (rules: Stalagmites.cs; ArtSource/mutants3d/stalagmite). Each is four pieces that fit together: the foot and the shaft in three. On the floor it is one still picture until he smashes it and the pieces fly the way he went.
// The ones overhead are the same stones hung by the foot, which fades into the dark under the ceiling. Cracked loose, one trembles and sheds sand; falling, the foot stays up and the rest drops point first: on the floor it bursts, in his back it stands buried to the wound until he rises and shakes it out. View only, from the state every machine has.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static class LiveStalagmites
    {
        const float Unit = 32f, Sin = 0.5f; static readonly LiveRig[] _rig = new LiveRig[2]; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(4);
        sealed class Body { public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public P[] V, N; public Stalagmites.St Was; public bool Known, Still; public float Thin = 1f, At, Wy, Dust; public Vector2 On; public bool OnHim; public float Off = -1f; }
        static readonly Body[] _b = new Body[8]; static readonly M[] T = new M[4]; static readonly P[] To = new P[4]; static readonly float[] Yaw = { 0.3f, 2.4f, 4.1f, 5.6f, 1.2f, 3.3f, 5.1f, 0.1f }; static readonly Splashes Sand = new Splashes("blood"); static float _frameAt = -9f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { _tried = false; _rig[0] = _rig[1] = null; _caps[0] = _caps[1] = null; Forget(); }
        public static void Forget() { System.Array.Clear(_b, 0, _b.Length); Pieces.Clear(); Sand.Clear(); _frameAt = -9f; }
        static bool Load() { if (_tried) return _rig[1] != null; _tried = true; _rig[0] = LiveRig.Load("stalagmite_a"); _rig[1] = _rig[0] == null ? null : LiveRig.Load("stalagmite_b"); return _rig[1] != null; }
        static float Ease(float t) => LiveGaunt.Ease(t); static float Roll(int a, int b) => LiveElder.Roll(a, b);

        internal static void Frame(float now)
        {
            if (_frameAt == now) return; if (!Stalagmites.Here || !Load()) { if (Pieces.Count > 0) Forget(); return; } float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; Pieces.Clear(); BossScene.Begin(now); Sand.Pictures(); for (int i = 0; i < 8; i++) One(i, now, dt); Sand.Draw(now);
        }
        static void One(int i, float now, float dt)
        {
            ref var s = ref Stalagmites.All[i]; var g = _rig[i % 2]; var b = _b[i] ??= new Body { V = new P[g.Of.V.Length], N = new P[g.Of.V.Length] }; if (!b.Known || b.Was != s.State) { if (b.Known) Changed(i, b, now); b.Was = s.State; b.Known = true; b.Still = false; b.At = s.At; }
            var p = Player.Current; if (p != null && (Mathf.Abs(s.X - p.X) > 24 || Mathf.Abs(s.Y - p.Y) > 16)) return; float t = now - s.At; float want = 1f; if (s.Up && p != null) { var (px, py) = Ballistics.Pos(p); float foot = s.Hangs ? s.Cy - 1.8f : s.Cy; if (Mathf.Abs(px - s.Cx) < 0.85f && py < foot && py > foot - 3.2f) want = 0.42f; } b.Thin += (want - b.Thin) * (1f - Mathf.Exp(-dt * 9f));
            bool moves = s.State == Stalagmites.St.Falls || s.State == Stalagmites.St.Cracked || s.State == Stalagmites.St.Down && (t < 1.2f || b.OnHim || b.Off >= 0f && t < b.Off + 1.2f); if (!b.Still || moves) { Pose(i, b, g, now, t); g.Skin(T, To, b.V, b.N); if (s.Hangs) for (int k = 0; k < b.N.Length; k++) b.N[k] = b.N[k] * (1f / Big); bool ends = s.Hangs && s.State == Stalagmites.St.Down && !b.OnHim; if (_inHim) { LiveMaw.Cuts = true; LiveMaw.CutN = new P(0f, 0f, 1f); LiveMaw.CutD = -Back; } LiveMaw.Build(b.V, b.N, 0f, !s.Hangs || ends, g.Of, b.Mesh, s.Hangs && s.Up); if (s.Hangs) { for (int k = 0; k < g.Of.Corners; k++) { float z = b.V[g.Of.At[k]].z, see = Mathf.Clamp01((Top - 24f - z) / 78f); byte dim = (byte)(70f + 185f * see); int c = Caps(i % 2)[k]; if (c == 1 && s.Up || c > 1 && (s.State != Stalagmites.St.Down || b.OnHim)) see = 0f; Fade[k] = new Color32(dim, dim, dim, (byte)(255f * Mathf.Clamp01(see * 1.25f))); } b.Mesh.SetColors(Fade, 0, g.Of.Corners); } b.Mesh.bounds = new Bounds(Vector3.zero, new Vector3(12f, 12f, 1f)); b.Still = !moves; }
            if (!s.Hangs) { LiveGrowths.Shade(s.Cx, s.Cy + 0.05f, 0.95f, 0.5f); if (s.State == Stalagmites.St.Down) for (int k = 1; k <= 3; k++) LiveGrowths.Shade(s.Cx + s.Dx * Far[k], s.Cy + s.Dy * Far[k] + 0.1f, 0.7f, 0.4f); }
            else if (s.State != Stalagmites.St.Down) { float near = s.State == Stalagmites.St.Falls ? Mathf.Clamp01(t / Stalagmites.FallFor) : 0f; LiveGrowths.Shade(s.Cx, s.Cy, 1.15f - 0.45f * near, (s.State == Stalagmites.St.Stands ? 0.26f : 0.36f) + 0.3f * near); } else if (!b.OnHim) LiveGrowths.Shade(s.Cx, s.Cy + 0.1f, 0.9f, 0.4f);
            if (s.State == Stalagmites.St.Cracked && now > b.Dust) { b.Dust = now + 0.7f + 0.9f * Roll((int)(now * 7f), i); Sand.Dust(s.Cx, s.Cy, 0.5f, 2, 0.5f, now); Sand.Chips(s.Cx + 0.5f * (Roll((int)(now * 11f), i) - 0.5f), s.Cy, 2, 0.8f, now); }
            float row = b.OnHim || _inHim ? Mathf.Max(b.On.y, s.Cy) + 2.2f : s.Hangs && s.State != Stalagmites.St.Down ? s.Cy + 1f : s.Cy + 0.15f;
            if (b.OnHim && s.State == Stalagmites.St.Down) { if (_wound.W <= 0f) _wound = BossScene.Of("blood_pool0"); float wide = 1.9f * Ease(t / 0.5f), r = row - 0.03f; BossScene.Stand(_wound, b.On.x, r, r - b.On.y + Back * 0.866f / Unit, wide, wide * 0.5f, Yaw[i] * 20f, BossScene.See(0.92f), true); }
            Pieces.Add(new LiveSpecimen.Piece { Mesh = b.Mesh, Skin = g.Of.Skin, X = s.Cx, Y = -s.Cy, Row = row, Lit = true, Tint = new Color(1f, 1f, 1f, b.Thin) });
        }
        static readonly byte[][] _caps = new byte[2][];
        /// <summary>Which corners belong to the faces inside a break (1 to 3, from the foot): while the stone is whole they must not show through its faded part.</summary>
        static byte[] Caps(int r)
        {
            if (_caps[r] != null) return _caps[r]; var g = _rig[r]; var m = g.Of; var a = new byte[m.Corners]; for (int q = 0; q < m.F.Length; q += 3) for (int k = 1; k < 4; k++) for (int j = 0; j < 3; j++) if ((m.V[m.F[q + j]] - g.J[k]).Length < 0.3f) a[m.Tri[q]] = a[m.Tri[q + 1]] = a[m.Tri[q + 2]] = (byte)k; return _caps[r] = a;
        }
        static readonly float[] Far = { 0f, 0.95f, 2.05f, 2.95f };
        static void Changed(int i, Body b, float now)
        {
            ref var s = ref Stalagmites.All[i]; switch (s.State)
            {
                case Stalagmites.St.Cracked: Sand.Dust(s.Cx, s.Cy, 1.1f, 9, 1.4f, now); Sand.Chips(s.Cx, s.Cy, 7, 1.6f, now); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 1f, 0.7f, 0.5f); break;
                case Stalagmites.St.Falls: BossScene.Sound("weaver_crack", s.Cx, s.Cy, 1f, 0.6f, 0.15f); break;
                case Stalagmites.St.Down: b.Off = -1f;
                    b.OnHim = s.Pins; if (s.Hangs) { float x = s.Cx, y = s.Cy; if (s.Pins) { b.On = Spot(i); x = b.On.x; y = b.On.y; for (int k = 0; k < 7; k++) Sand.Splash(x + 1.1f * (Roll(i * 9 + k, 2) - 0.5f), y - 0.5f * Roll(i * 9 + k, 4), 2f + 2.5f * Roll(i * 9 + k, 5), 0.35f, now); } else LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.9f, now); Sand.Dust(x, y, 1.5f, 18, 3f, now); Sand.Chips(x, y, 14, 3.2f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 0.95f, 0.6f); BossScene.Sound("hz_slam_rock", x, y, 1f, 1.1f); break; }
                    for (int k = 1; k <= 3; k++) { float x = s.Cx + s.Dx * Far[k], y = s.Cy + s.Dy * Far[k]; Sand.Dust(x, y, 1.3f, 12, 2.8f, now); Sand.Chips(x, y, 8, 3f, now); } BossScene.Sound("weaver_crack", s.Cx, s.Cy, 1f, 0.6f, 0.15f); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 1f, 0.9f, 0.6f); break;
            }
        }
        /// <summary>How high the ones overhead hang by their foot, and how high the hide of his back is: below that a spike in him is not seen.</summary>
        const float Big = 1.5f, Top = 258f, Back = 82f, Deep = 52f; static readonly Color32[] Fade = new Color32[3072]; static bool _inHim; static BossScene.Pic _wound;
        /// <summary>The middle of his back nearest to where spike i comes down.</summary>
        static Vector2 Spot(int i) { ref var s = ref Stalagmites.All[i]; var q = GrinderBody.At(GrinderBody.Nearest(s.Cx, s.Cy, 0f)); return new Vector2(q.x, q.y); }
        /// <summary>Where the four pieces are, from the place on the floor.</summary>
        static void Pose(int i, Body b, LiveRig g, float now, float t)
        {
            ref var s = ref Stalagmites.All[i]; _inHim = false; var turn = M.Spin(new P(0f, 0f, 1f), Yaw[i]); bool down = s.State == Stalagmites.St.Down; var hang = new P(0f, 0f, s.Hangs ? Top : 0f); if (s.Hangs) turn = M.Spin(new P(1f, 0f, 0f), Mathf.PI) * turn * new M { a = Big, e = Big, i = Big };
            for (int k = 0; k < 4; k++) { T[k] = turn; To[k] = hang + turn * g.J[k]; } if (s.State == Stalagmites.St.Stands) return; float burst = 0f;
            if (s.Hangs)
            {
                if (s.State == Stalagmites.St.Cracked) { var loose = M.Spin(new P(Mathf.Cos(Yaw[i]), Mathf.Sin(Yaw[i]), 0f), 0.04f * Ease(t / 0.25f) + 0.012f * Mathf.Sin(now * 47f + i) * Mathf.Clamp01(Mathf.Sin(now * 1.7f + i * 2f) * 2f - 0.6f)); for (int k = 1; k < 4; k++) { T[k] = loose * turn; To[k] = To[1] + loose * (turn * (g.J[k] - g.J[1])) + new P(0f, 0f, k == 1 ? -4f : 0f); } return; }
                bool him = down ? b.OnHim : Stalagmites.Pierce(i); if (him && !down) b.On = Spot(i); float far = Mathf.Clamp01(down ? 1f : t / Stalagmites.FallFor); far *= far; var to = him ? new P((b.On.x - s.Cx) * far * Unit, -(b.On.y - s.Cy) * far * 2f * Unit, 0f) : default; to.z = -far * (Top - Tall * Big - (him ? Back - Deep : 2f)); for (int k = 1; k < 4; k++) To[k] = To[k] + to; _inHim = him; if (!down) return;
                if (him && t < Stalagmites.PinSeconds && (t < 0.4f || GrinderBody.Pinned)) { float writhe = 0.05f * Mathf.Sin(t * 9f) * Mathf.Exp(-t * 0.8f); var sway = M.Spin(new P(0f, 1f, 0f), writhe); var root = new P(To[3].x, To[3].y, Back); for (int k = 1; k < 4; k++) { T[k] = sway * turn; To[k] = root + sway * (To[k] - root); } return; }
                _inHim = false; if (him) { b.OnHim = false; b.Off = t; Sand.Dust(b.On.x, b.On.y, 1.2f, 12, 2f, now); BossScene.Sound("hz_slam_rock", s.Cx, s.Cy, 0.7f, 1.3f, 0.1f); }
            }
            bool was = s.Hangs && b.Off >= 0f; if (was) burst = b.Off; var d = new P(s.Dx, -s.Dy, 0f); var axis = new P(-d.y, d.x, 0f);
            for (int k = 1; k < 4; k++)
            {
                float half = (k < 3 ? (g.J[k + 1] - g.J[k]).z : 32f) * 0.5f, side = (Roll(i * 7 + k, 3) - 0.5f) * 0.5f, hop = Mathf.Clamp01((t - burst) / (0.34f + 0.08f * k)), a = Yaw[i] + k * 2.1f; var lies = M.Spin(new P(0f, 0f, 1f), (Roll(i * 5 + k, 8) - 0.5f) * (s.Hangs ? 5f : 1.5f)) * M.Spin(axis, 1.5708f) * M.Spin(new P(0f, 0f, 1f), Yaw[i] + 2f * Roll(i + k, 5));
                var mid = s.Hangs ? new P(0.9f * Unit * Mathf.Cos(a), 0.9f * Unit * Mathf.Sin(a), 20f - 3f * k) : new P((s.Dx * Far[k] - s.Dy * side) * Unit, -(s.Dy * Far[k] + s.Dx * side) * 2f * Unit, 16f - 2f * k); var from = To[k] + T[k] * new P(0f, 0f, half); if (was) from = new P((b.On.x - s.Cx) * Unit, -(b.On.y - s.Cy) * 2f * Unit, Back + 20f * (3 - k));
                var at = from * (1f - hop) + mid * hop; at.z += 22f * Mathf.Sin(Mathf.PI * hop) * (1f - hop * 0.5f); if (hop > 0.25f) T[k] = s.Hangs ? lies * new M { a = Big, e = Big, i = Big } : lies; To[k] = at - T[k] * new P(0f, 0f, half);
            }
        }
        const float Tall = 106f;
        internal static string SkinName(Texture2D t) => _rig[1] == null ? null : t == _rig[0].Of.Skin ? "stalagmite_a" : t == _rig[1].Of.Skin ? "stalagmite_b" : null;
        static LiveSpecimen.View _one; static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { if (!Stalagmites.Here && Pieces.Count == 0) return; using (Perf.Sec("stalagmites")) Frame(Time.time); if (Pieces.Count == 0) return; if (_one == null) { _one = new GameObject("LiveStalagmites").AddComponent<LiveSpecimen.View>(); _one.L = Pieces; _one.Fresh = Fresh; } BossScene.Need(); }
    }
}
