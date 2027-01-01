// 2027-01-01 (Yan: "it doesn't really go into it's mouth during it"): the pole he bites, tears out and throws. It is a real pole between his teeth: a few rings of corners in the same mesh as his head, sorted with it, so the upper jaw covers it and the lower one lies under it.
// His head rolls onto its side to take a standing pole crosswise; the pole turns with the head from then on. In the air and on the floor it is the picture ("rod", ArtSource/mutants3d/boss_fx/pole.png).
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        const float PoleLong = 4.84f, GripAt = 1.35f, MouthFar = 2.33f, MouthLow = 0.35f, Bites = 0.78f; const int Sides = 8;          // tiles: the pole's length, how far up he bites it, where the middle of his open mouth is from the joint of the neck
        static readonly (float at, float r, Color32 c)[] PoleRings = { (0f, 0f, Iron), (0f, .24f, Iron), (.035f, .14f, Steel), (.12f, .14f, Steel), (.125f, .18f, Iron), (.165f, .18f, Iron), (.17f, .13f, Steel), (.39f, .13f, Steel), (.395f, .23f, Clay), (.49f, .17f, Shade), (.495f, .215f, Clay), (.59f, .15f, Shade), (.595f, .19f, Clay), (.69f, .12f, Shade), (.695f, .14f, Brass), (.75f, .06f, Brass), (1f, .015f, Brass) };
        static Color32 Iron => new Color32(44, 50, 66, 255); static Color32 Steel => new Color32(76, 86, 112, 255); static Color32 Clay => new Color32(200, 196, 200, 255); static Color32 Shade => new Color32(120, 116, 118, 255); static Color32 Brass => new Color32(186, 132, 50, 255);          // (times the skin's one plain spot, a tooth)
        static int _poleV, _poleC; static readonly Color32[] _poleTint = new Color32[PoleRings.Length * Sides];
        static P _axis, _poleMid, _poleWay; static float _clamp, _sign = 1f;          // the pole's way, foot to tip, as he should hold it; how much his head rolls for it (0..1); which cheek is up; where its middle is and which way it points, as drawn

        /// <summary>Adds the pole's corners behind the head's own.</summary>
        static LiveRig WithPole(LiveRig g)
        {
            var m = g.Of; int nv = _poleV = m.V.Length, nc = _poleC = m.Corners, nf = m.Tri.Length, n = PoleRings.Length * Sides; System.Array.Resize(ref m.V, nv + n); System.Array.Resize(ref m.N, nv + n); System.Array.Resize(ref g.A, nv + n); m.Bone = g.A; System.Array.Resize(ref m.Ring, nv + n); System.Array.Resize(ref g.B, nv + n); System.Array.Resize(ref g.W, nv + n); System.Array.Resize(ref g.Swells, nv + n); System.Array.Resize(ref m.At, nc + n); System.Array.Resize(ref m.AtUv, nc + n); int more = (PoleRings.Length - 1) * Sides * 6; System.Array.Resize(ref m.F, nf + more); System.Array.Resize(ref m.Tri, nf + more); m.Corners = nc + n;
            for (int i = 0; i < n; i++) { g.W[nv + i] = 1f; m.N[nv + i] = new P(0f, 0f, 1f); m.At[nc + i] = nv + i; m.AtUv[nc + i] = new Vector2(208f / 1024f, 1f - 116f / 1024f); _poleTint[i] = PoleRings[i / Sides].c; }
            int t = nf; for (int r = 0; r + 1 < PoleRings.Length; r++) for (int s = 0; s < Sides; s++) { int a = r * Sides + s, b = r * Sides + (s + 1) % Sides, c = a + Sides, d = b + Sides; t = Put(a, b, d, t); t = Put(a, d, c, t); } return g;
            int Put(int a, int b, int c, int at) { m.F[at] = nv + a; m.Tri[at++] = nc + a; m.F[at] = nv + b; m.Tri[at++] = nc + b; m.F[at] = nv + c; m.Tri[at++] = nc + c; return at; }
        }
        /// <summary>The head rolls so that the pole lies across its jaws.</summary>
        static P Rolled(P f, P up)
        {
            if (_clamp <= 0f) return up; var left = Mix(up.Cross(f).One, _axis * -_sign, _clamp); left = (left - f * left.Dot(f)).One; return f.Cross(left).One;
        }
        /// <summary>Lays the pole's corners through his mouth (v in his mesh's own measure), or folds them away.</summary>
        static void PoleIn(P at, P f, P left, P up)
        {
            bool has = _held >= 0; var w = left * -_sign; var mouth = at + f * MouthFar - up * MouthLow; var foot = mouth - w * GripAt; if (has) { _poleWay = w; _poleMid = foot + w * (PoleLong * 0.5f); }
            for (int r = 0; r < PoleRings.Length; r++) { var q = foot + w * (PoleRings[r].at * PoleLong); for (int s = 0; s < Sides; s++) { int i = _poleV + r * Sides + s; if (!has) { Hv[i] = at * 32f; continue; } float a = s * (6.2832f / Sides); var o = f * Mathf.Cos(a) + w.Cross(f) * Mathf.Sin(a); Hv[i] = (q + o * PoleRings[r].r) * 32f; Hn[i] = o; } }
        }
        /// <summary>Where the head must be to have the pole of the deck between its teeth: its foot on the floor, leaning by `lean` along `way` and by `aside` across.</summary>
        static void Bitten(int pole, P way, float lean, float aside, ref P h, ref P d)
        {
            var q = EelFightSpec.Poles[Mathf.Clamp(pole, 0, 3)]; var side = V(-way.y, way.x, 0f); _sign = way.x >= 0f ? 1f : -1f; _axis = (way * Mathf.Sin(lean) + side * aside + V(0f, 0f, Mathf.Cos(lean))).One; var f = (way - _axis * way.Dot(_axis)).One; var up = f.Cross(_axis * -_sign).One; h = At(q.x + 0.5f, q.y + 0.84f) + _axis * GripAt + f * (HeadLong - MouthFar) + up * MouthLow; d = f;
        }
    }
}
