// 2027-01-01: where the live Specimen is hit: on his skin and the eye's as they are drawn (PicHits), and on the tank, which is a foot, a drum and a cap in the picture. Asked through LiveHits.
using UnityEngine;

namespace GameCore
{
    /// <summary>A mesh laid flat into the picture (tiles, y down), and what a round or the crosshair meets on it. A round is a line there: its place on the floor + half a tile - its height.</summary>
    internal sealed class PicHits
    {
        public readonly float[] X, Y; readonly float[] _off, _along; public int N; public int[] F; public float At = -9f;
        public PicHits(int n) { X = new float[n]; Y = new float[n]; _off = new float[n]; _along = new float[n]; }
        const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f;
        /// <summary>The body as it was drawn at that time, turned by yaw, its origin at (x, y); worked out once a picture, and only if somebody asks.</summary>
        public void Lay(float at, LiveRig g, LiveGaunt.P[] v, float x, float y, float yaw) { if (At == at) return; At = at; F = g.Of.F; N = g.Of.V.Length; float c = Mathf.Cos(yaw), s = Mathf.Sin(yaw); for (int i = 0; i < N; i++) { ref var q = ref v[i]; X[i] = x + (q.x * c - q.y * s) / Unit; Y[i] = y - ((q.x * s + q.y * c) * Sin + q.z * Cos) / Unit; } }
        /// <summary>How far a place in the picture is from it (0: on it).</summary>
        public float Clear(float ax, float ay)
        {
            float best = 99f; for (int i = 0; i < F.Length; i += 3) { float e0 = Edge(F[i], F[i + 1], ax, ay, ref best), e1 = Edge(F[i + 1], F[i + 2], ax, ay, ref best), e2 = Edge(F[i + 2], F[i], ax, ay, ref best); if (e0 >= 0f && e1 >= 0f && e2 >= 0f || e0 <= 0f && e1 <= 0f && e2 <= 0f) return 0f; } return best;
        }
        float Edge(int a, int b, float x, float y, ref float best) { float ex = X[b] - X[a], ey = Y[b] - Y[a], qx = x - X[a], qy = y - Y[a], k = Mathf.Clamp01((qx * ex + qy * ey) / Mathf.Max(1e-6f, ex * ex + ey * ey)), dx = qx - ex * k, dy = qy - ey * k, d = dx * dx + dy * dy; if (d < best * best) best = Mathf.Sqrt(d); return ex * qy - ey * qx; }
        /// <summary>Where a round first meets it (mark: which corners are a part of their own, hit whatever is in front; then marked says so).</summary>
        public bool Struck(float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, bool[] mark, out bool marked)
        {
            at = 1e9f; marked = false; float sy = y0 + Ballistics.FeetBelow - h, lo = 1e9f, hi = -1e9f, left = 1e9f, right = -1e9f; for (int i = 0; i < N; i++) { float rx = X[i] - x0, ry = Y[i] - sy, t = rx * dx + ry * dy, o = rx * dy - ry * dx; _along[i] = t; _off[i] = o; if (t < lo) lo = t; if (t > hi) hi = t; if (o < left) left = o; if (o > right) right = o; }
            if (left > pad || right < -pad || hi <= behind || lo > range) return false; for (int f = 0; f < F.Length; f += 3)
            {
                float t0 = 1e9f, t1 = -1e9f; for (int e = 0; e < 3; e++) { int a = F[f + e], b = F[f + (e + 1) % 3]; float oa = _off[a], ob = _off[b], u0 = 0f, u1 = 1f, d = ob - oa; if (Mathf.Abs(d) < 1e-6f) { if (Mathf.Abs(oa) > pad) continue; } else { float p = (-pad - oa) / d, q = (pad - oa) / d; if (p > q) (p, q) = (q, p); u0 = Mathf.Max(0f, p); u1 = Mathf.Min(1f, q); if (u0 > u1) continue; } float ta = _along[a] + (_along[b] - _along[a]) * u0, tb = _along[a] + (_along[b] - _along[a]) * u1; t0 = Mathf.Min(t0, Mathf.Min(ta, tb)); t1 = Mathf.Max(t1, Mathf.Max(ta, tb)); }
                if (t0 > t1) continue; if (mark != null && !marked && mark[F[f]] && mark[F[f + 1]] && mark[F[f + 2]] && t1 > behind) marked = true; if (t1 <= behind || t0 > range + 0.0001f) continue; at = Mathf.Min(at, Mathf.Max(t0, 0.001f));
            }
            return at < 1e8f;
        }
    }

    public static partial class LiveSpecimen
    {
        static readonly PicHits Skin_ = new PicHits(2400), Eye_ = new PicHits(1000), Tank_ = new PicHits(12); static readonly float[] Boxes = { -22f, 22f, -13f, 10f, -16f, 16f, 5f, 72f, -18f, 18f, 60f, 84f };
        internal static bool Hits(ICombatant u) => On && _ball != null && Time.time - _frameAt < 0.3f && (_v != null && BrainBoss.Is(u) && !BrainBoss.Current.Drained || _b != null && _b.Grown && !_b.Dead && _b.Of == u || _e != null && !_e.Dead && _e.Of == u && u != null);
        /// <summary>The shape that is hit, as drawn last, and the floor row it stands on.</summary>
        static PicHits Of(ICombatant u, out float cy)
        {
            if (BrainBoss.Is(u)) { float x = BrainBoss.Current.HomeX + 0.5f, y = BrainBoss.Current.HomeY + 0.5f; cy = y + 0.6f; if (Tank_.At != _frameAt) { Tank_.At = _frameAt; Tank_.N = 12; Tank_.F ??= new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7, 8, 9, 10, 8, 10, 11 }; for (int i = 0; i < 3; i++) { float a = Boxes[i * 4] / 16f, b = Boxes[i * 4 + 1] / 16f, lo = Boxes[i * 4 + 2] / 16f, hi = Boxes[i * 4 + 3] / 16f; int k = i * 4; Tank_.X[k] = Tank_.X[k + 1] = x + a; Tank_.X[k + 2] = Tank_.X[k + 3] = x + b; Tank_.Y[k] = Tank_.Y[k + 3] = y - lo; Tank_.Y[k + 1] = Tank_.Y[k + 2] = y - hi; } } return Tank_; }
            if (_b != null && _b.Of == u) { cy = _b.Y; Skin_.Lay(_frameAt, _grown, Vs, _b.X, _b.Y - _b.High, _b.Yaw); return Skin_; } cy = _e.Y; Eye_.Lay(_frameAt, _ball, Ev, _e.X, _e.Y - _e.High, _e.Yaw); return Eye_;
        }
        internal static bool Aimed(ICombatant u, float ax, float ay, out float fx, out float fy, out float high) { var h = Of(u, out float cy); fx = ax; fy = Mathf.Max(cy, ay - Ballistics.FeetBelow + 0.05f); high = fy + Ballistics.FeetBelow - ay; return h.Clear(ax, ay) < 0.07f; }
        internal static bool Struck(ICombatant u, float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part) { side = 0f; part = "Body"; return Of(u, out _).Struck(x0, y0, dx, dy, range, h, behind, pad, out at, null, out _); }
        /// <summary>The nearest place a blade can reach: the foot of the tank; under him, where he hangs (his cords are in reach).</summary>
        internal static (float x, float y) Near(ICombatant u, float px, float py) { var (x, y) = Rt.Centre(u); float rx = BrainBoss.Is(u) ? 1.3f : u == SpecimenGrown.Eye ? 0.5f : 1.1f, ry = rx * 0.62f, dx = px - x, dy = py - y, k = Mathf.Sqrt(dx * dx / (rx * rx) + dy * dy / (ry * ry)); return k <= 1f ? (px, py) : (x + dx / k, y + dy / k); }
        internal static float Clear(ICombatant u, float x, float y) => Of(u, out _).Clear(x, y);
        internal static (float x, float y) SkinAt(ICombatant u, int f) { var h = Of(u, out _); f = f % (h.F.Length / 3) * 3; return ((h.X[h.F[f]] + h.X[h.F[f + 1]] + h.X[h.F[f + 2]]) / 3f, (h.Y[h.F[f]] + h.Y[h.F[f + 1]] + h.Y[h.F[f + 2]]) / 3f); }
        /// <summary>The tank stands on the floor: nobody walks through its foot, in the fight or after it (Rt.WorldTick, the host).</summary>
        internal static void Solid()
        {
            if (!On || TerrainMap.ZoneId != BrainBoss.Lab) return; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p == null || !p.IsAlive()) continue; var (x, y) = Ballistics.Pos(p); float dx = (x - BrainBoss.VatX - 0.5f) / 1.45f, dy = (y - BrainBoss.VatY - 0.5f) / 0.95f, d = Mathf.Sqrt(dx * dx + dy * dy); if (d >= 1f) continue; if (d < 0.01f) { dy = 1f; d = 1f; } float k = (1f - d) / d; Rt.MoveBy(p, dx * k * 1.45f, dy * k * 0.95f); }
        }
    }
}
