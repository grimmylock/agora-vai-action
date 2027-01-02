// Where the live Mind Weaver is hit: on her as she is drawn, each of the five parts (PicHits). Asked through LiveHits.
using UnityEngine;

namespace GameCore
{
    public static partial class LiveWeaver
    {
        internal static bool Hits(ICombatant u) => On && _known && _of == u && u != null && WeaverBoss.Is(u) && !WeaverBoss.Current.Drained && Time.time - _frameAt < 0.3f;
        static PicHits Of(int i) { var p = _p[i]; p.Hit.Lay(_frameAt, p.G, p.V, _x, _y, _yaw); return p.Hit; }
        internal static float Clear(float x, float y) { float d = 99f; for (int i = 0; i < 5 && d > 0f; i++) d = Mathf.Min(d, Of(i).Clear(x, y)); return d; }
        internal static bool Aimed(float ax, float ay, out float fx, out float fy, out float high) { fx = ax; fy = Mathf.Max(_y, ay - Ballistics.FeetBelow + 0.05f); high = fy + Ballistics.FeetBelow - ay; return Clear(ax, ay) < 0.10f; }
        internal static bool Struck(float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part) { side = 0f; part = "Body"; at = 1e9f; bool hit = false; for (int i = 0; i < 5; i++) if (Of(i).Struck(x0, y0, dx, dy, range, h, behind, pad, out float q, null, out _) && q < at) { at = q; hit = true; } return hit; }
        internal static (float x, float y) Near(float px, float py) { float dx = px - _x, dy = py - _y, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), k = Mathf.Min(1f, 0.7f / d); return (_x + dx * k, _y + dy * k); }
        internal static (float x, float y) SkinAt(int f) { var h = Of(f % 5); f = f / 5 % (h.F.Length / 3) * 3; return ((h.X[h.F[f]] + h.X[h.F[f + 1]] + h.X[h.F[f + 2]]) / 3f, (h.Y[h.F[f]] + h.Y[h.F[f + 1]] + h.Y[h.F[f + 2]]) / 3f); }
    }
}
