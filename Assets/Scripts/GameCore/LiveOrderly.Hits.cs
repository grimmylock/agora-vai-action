// 2026-12-31 (Yan: "fix the bullet hits"): the live Orderly is hit on the mesh as it is drawn, in every pose, on the wall and in the air. The corners of his skin are laid flat into the picture once a frame (tiles, y down); a round is a line there: its place on the floor + half a tile - its height.
using UnityEngine;

namespace GameCore
{
    public static partial class LiveOrderly
    {
        static readonly float[] _px = new float[2048], _py = new float[2048], _off = new float[2048], _along = new float[2048]; static bool[] _bagV; static float _flatAt = -9f; static Body _flatOf; static float _cx, _cy;
        internal static bool Hits(ICombatant u) => On && _b != null && _b.Of == u && !_b.Gone && !_b.Dead && Time.time - _b.At < 0.3f && _rig != null;
        static void Flat()
        {
            if (_flatAt == _b.At && _flatOf == _b) return; _flatAt = _b.At; _flatOf = _b; var m = _rig.Of; int n = m.V.Length; (_cx, _cy) = (_b.X / Unit, -_b.Y * Sin / Unit); float c = _turned ? 1f : Mathf.Cos(_b.Yaw), s = _turned ? 0f : Mathf.Sin(_b.Yaw), top = _cy + LiveMutants.Ground - _b.Lift - Mathf.Max(0f, _b.Air);
            if (_bagV == null) { _bagV = new bool[n]; var bag = new LiveGaunt.P(-46f, -1f, 138f) * _rig.K; for (int i = 0; i < n; i++) _bagV[i] = _rig.A[i] == 7 && (m.V[i] - bag).Length < 15f * _rig.K; }
            for (int i = 0; i < n; i++) { ref var v = ref Vs[i]; _px[i] = _cx + (v.x * c - v.y * s) / Unit; _py[i] = top - ((v.x * s + v.y * c) * Sin + v.z * 0.8660254f) / Unit; }
        }
        /// <summary>The crosshair at (ax, ay), on his skin or a hair beside it (his limbs are thin).</summary>
        internal static bool Aimed(float ax, float ay, out float fx, out float fy, out float high)
        {
            Flat(); fx = ax; fy = Mathf.Max(_cy, ay - Ballistics.FeetBelow + 0.05f); high = fy + Ballistics.FeetBelow - ay; return Clear(ax, ay) < 0.07f;
        }
        /// <summary>How far a place in the picture is from his skin (0: on it).</summary>
        internal static float Clear(float ax, float ay)
        {
            Flat(); var F = _rig.Of.F; float best = 99f; for (int i = 0; i < F.Length; i += 3)
            {
                float e0 = Edge(F[i], F[i + 1], ax, ay, ref best), e1 = Edge(F[i + 1], F[i + 2], ax, ay, ref best), e2 = Edge(F[i + 2], F[i], ax, ay, ref best); if (e0 >= 0f && e1 >= 0f && e2 >= 0f || e0 <= 0f && e1 <= 0f && e2 <= 0f) return 0f;
            }
            return best;
        }
        static float Edge(int a, int b, float x, float y, ref float best) { float ex = _px[b] - _px[a], ey = _py[b] - _py[a], qx = x - _px[a], qy = y - _py[a], k = Mathf.Clamp01((qx * ex + qy * ey) / Mathf.Max(1e-6f, ex * ex + ey * ey)), dx = qx - ex * k, dy = qy - ey * k, d = dx * dx + dy * dy; if (d < best * best) best = Mathf.Sqrt(d); return ex * qy - ey * qx; }
        /// <summary>A round: the first of his skin on its line. The blood bag counts when the line runs through it, whatever limb is in front of it.</summary>
        internal static bool Struck(float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part)
        {
            Flat(); at = 1e9f; side = 0f; part = "Body"; float sy = y0 + Ballistics.FeetBelow - h; int n = _rig.Of.V.Length; float lo = 1e9f, hi = -1e9f, left = 1e9f, right = -1e9f; for (int i = 0; i < n; i++) { float rx = _px[i] - x0, ry = _py[i] - sy, t = rx * dx + ry * dy, o = rx * dy - ry * dx; _along[i] = t; _off[i] = o; if (t < lo) lo = t; if (t > hi) hi = t; if (o < left) left = o; if (o > right) right = o; }
            if (left > pad || right < -pad || hi <= behind || lo > range) return false; var F = _rig.Of.F; bool bag = false; for (int f = 0; f < F.Length; f += 3)
            {
                float t0 = 1e9f, t1 = -1e9f; for (int e = 0; e < 3; e++) { int a = F[f + e], b = F[f + (e + 1) % 3]; float oa = _off[a], ob = _off[b], u0 = 0f, u1 = 1f, d = ob - oa; if (Mathf.Abs(d) < 1e-6f) { if (Mathf.Abs(oa) > pad) continue; } else { float p = (-pad - oa) / d, q = (pad - oa) / d; if (p > q) (p, q) = (q, p); u0 = Mathf.Max(0f, p); u1 = Mathf.Min(1f, q); if (u0 > u1) continue; } float ta = _along[a] + (_along[b] - _along[a]) * u0, tb = _along[a] + (_along[b] - _along[a]) * u1; t0 = Mathf.Min(t0, Mathf.Min(ta, tb)); t1 = Mathf.Max(t1, Mathf.Max(ta, tb)); }
                if (t0 > t1) continue; if (!_burst && !bag && _bagV[F[f]] && _bagV[F[f + 1]] && _bagV[F[f + 2]] && t1 > behind) bag = true; if (t1 <= behind || t0 > range + 0.0001f) continue; at = Mathf.Min(at, Mathf.Max(t0, 0.001f));
            }
            if (at > 1e8f) return false; if (bag) part = "Bag"; return true;
        }
        /// <summary>The nearest place of him a blade can reach from (px, py): what hangs less than 1.2 tiles over the floor.</summary>
        internal static (float x, float y) Near(float px, float py)
        {
            Flat(); float bd = 1e9f, bx = -999f, by = -999f, up = _b.Lift + Mathf.Max(0f, _b.Air), c = _turned ? 1f : Mathf.Cos(_b.Yaw), s = _turned ? 0f : Mathf.Sin(_b.Yaw); int n = _rig.Of.V.Length; for (int i = 0; i < n; i++) { ref var v = ref Vs[i]; if (v.z * 0.8660254f / Unit + up > 1.2f) continue; float x = _px[i], y = _cy - (v.x * s + v.y * c) * Sin / Unit, d = (x - px) * (x - px) + (y - py) * (y - py); if (d < bd) { bd = d; bx = x; by = y; } } return (bx, by);
        }
        /// <summary>For the checks: a place on his skin in the picture (face f), and the middle of the bag.</summary>
        internal static (float x, float y) SkinAt(int f) { Flat(); var F = _rig.Of.F; f = f % (F.Length / 3) * 3; return ((_px[F[f]] + _px[F[f + 1]] + _px[F[f + 2]]) / 3f, (_py[F[f]] + _py[F[f + 1]] + _py[F[f + 2]]) / 3f); }
        internal static (float x, float y, int n) BagIn() { Flat(); float x = 0f, y = 0f; int n = 0; for (int i = 0; i < _bagV.Length; i++) if (_bagV[i]) { x += _px[i]; y += _py[i]; n++; } return (x / Mathf.Max(1, n), y / Mathf.Max(1, n), n); }
    }
}
