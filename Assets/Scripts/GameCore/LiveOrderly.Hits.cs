// 2026-12-31 (Yan: "fix the bullet hits"): the live Orderly is hit on the mesh as it is drawn, in every pose, on the wall and in the air. The corners of his skin are laid flat into the picture once a frame (tiles, y down); a round is a line there: its place on the floor + half a tile - its height.
using UnityEngine;

namespace GameCore
{
    public static partial class LiveOrderly
    {
        static readonly PicHits _flat = new PicHits(2048); static float[] _px => _flat.X; static float[] _py => _flat.Y; static bool[] _bagV; static float _flatAt = -9f; static Body _flatOf; static float _cx, _cy;
        internal static bool Hits(ICombatant u) => On && _b != null && _b.Of == u && !_b.Gone && !_b.Dead && Time.time - _b.At < 0.3f && _rig != null;
        static void Flat()
        {
            if (_flatAt == _b.At && _flatOf == _b) return; _flatAt = _b.At; _flatOf = _b; var m = _rig.Of; int n = _flat.N = m.V.Length; _flat.F = m.F; (_cx, _cy) = (_b.X / Unit, -_b.Y * Sin / Unit); float c = _turned ? 1f : Mathf.Cos(_b.Yaw), s = _turned ? 0f : Mathf.Sin(_b.Yaw), top = _cy + LiveMutants.Ground - _b.Lift - Mathf.Max(0f, _b.Air);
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
            Flat(); return _flat.Clear(ax, ay);
        }
        /// <summary>A round: the first of his skin on its line. The blood bag counts when the line runs through it, whatever limb is in front of it.</summary>
        internal static bool Struck(float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part)
        {
            Flat(); side = 0f; bool hit = _flat.Struck(x0, y0, dx, dy, range, h, behind, pad, out at, _burst ? null : _bagV, out bool bag); part = bag ? "Bag" : "Body"; return hit;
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
