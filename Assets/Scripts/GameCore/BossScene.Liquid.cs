// 2026-12-31: what a boss's liquid does on the floor, the same for acid and blood: the marks that say where it will come down (beads that hop on the edge, faint first, clear in the last half second), pools, a jet in one piece, the crest of a wave that breaks behind boulders,
// a lane, stones out of the roof. Only drawn: the fights say where and when.
using UnityEngine;

namespace GameCore
{
    internal sealed partial class Splashes
    {
        readonly float[] Reach = new float[Rays]; float _waveOf = -9f; const int Rays = 96; BossScene.Pic[] _bubble; BossScene.Pic _jet, _crest, _glow, _white;
        /// <summary>Its pictures, looked up once.</summary>
        public void Pictures() { if (_crown != null && _crown[0].W > 0f) return; _crown = BossScene.Row(_of + "_crown", 6); _pool = BossScene.Row(_of + "_pool", 3); _drop = BossScene.Row(_of + "_drop", 3); _bubble = BossScene.Row(_of + "_bubble", 3); _stone = BossScene.Row(_chips, 5); _ripple = BossScene.Row("ripple", 3); _foam = BossScene.Row("foam", 3); _puff = BossScene.Of("puff"); _jet = BossScene.Of(_of + "_jet"); _crest = BossScene.Of(_of + "_crest"); _glow = BossScene.Of("glow"); _white = BossScene.Of("white"); }
        /// <summary>One bead of a mark: a drop of acid that hops on the floor, faint first, clear in the last half second.</summary>
        public void Bead(Quads F, float x, float y, int k, int seed, float u, float clear, float now, bool stone = false)
        {
            if (Roll(seed, k + 100) > 0.40f + 0.30f * u + 0.40f * clear) return; float hop = Mathf.Abs(Mathf.Sin(now * (11f + 5f * Roll(seed, k + 200)) + k * 1.7f)) * (0.02f + 0.08f * u * u + 0.08f * clear), big = Roll(seed, k + 400), s = (0.055f + 0.085f * big * big) * (0.85f + 0.65f * clear); float al = 0.30f + 0.22f * u + 0.48f * clear; if (stone) BossScene.Lay(F, _white, x, y, hop, s * 0.55f, s * 0.45f, k * 31f, BossScene.Tint(0.62f, 0.60f, 0.54f, al)); else BossScene.Lay(F, _drop[k % 3], x, y, hop, s * 1.25f, s * 1.25f, 0f, BossScene.See(al));
        }
        static float Clear(float left) { float v = Mathf.Clamp01((0.5f - left) / 0.4f); return v * v * (3f - 2f * v); }
        /// <summary>Where acid will come down: its wet shadow grows, the edge is what will burn.</summary>
        public void Mark(Quads F, float x, float y, float r, float u, float left, int seed, float now)
        {
            u = Mathf.Clamp01(u); float clear = Clear(left); BossScene.Lay(F, _pool[seed % 3], x, y, 0f, r * 2f * (0.25f + 0.7f * u), r * 2f * (0.25f + 0.7f * u), seed * 47 % 360, _acid ? BossScene.Tint(0.10f, 0.16f, 0.05f, 0.30f + 0.25f * u) : BossScene.Tint(0.22f, 0.05f, 0.05f, 0.30f + 0.25f * u)); int n = (int)(r * 6.2832f / 0.085f); for (int k = 0; k < n; k++) { float a = (k + 1.4f * Roll(seed, k)) / n * 6.2832f, q = r + 0.08f * (Roll(seed, k + 700) - 0.5f); Bead(F, x + Mathf.Cos(a) * q, y + Mathf.Sin(a) * q, k, seed, u, clear, now); }
        }
        public void Stone(Quads F, in Bullet b, float x, float y, float t, int seed, float now)
        {
            float left = b.Hold - t; if (left <= 0f) return; float u = t / b.Hold, clear = Clear(left); BossScene.Lay(F, _glow, x, y, 0f, 3.0f - 0.7f * u, 2.6f - 0.6f * u, 0f, BossScene.Tint(0f, 0f, 0f, 0.15f + 0.55f * u)); int n = (int)(b.Radius * 6.2832f / 0.10f); for (int k = 0; k < n; k++) { float a = (k + 1.4f * Roll(seed, k)) / n * 6.2832f, q = b.Radius + 0.08f * (Roll(seed, k + 700) - 0.5f); Bead(F, x + Mathf.Cos(a) * q, y + Mathf.Sin(a) * q, k, seed, u, clear, now, true); }
            for (int k = 0; k < 6; k++) { float h = 7f * (1f - Mathf.Repeat(now * (1.1f + 0.5f * Roll(seed, k)) + Roll(seed, k + 9), 1f)); BossScene.Lay(BossScene.Air, _white, x + (Roll(seed, k + 20) - 0.5f) * 0.9f, y + (Roll(seed, k + 30) - 0.5f) * 0.7f, h, 0.05f, 0.16f, 0f, BossScene.Tint(0.62f, 0.60f, 0.54f, 0.25f + 0.45f * u)); }          // grit trickling from the roof
            if (left < BulletKit.StoneFall) { float h = left / BulletKit.StoneFall; BossScene.Lay(BossScene.Air, _stone[seed % 5], x, y, 9f * h * h + 4f * h + 0.45f, 1.45f, 1.45f, seed * 40f + h * 140f, BossScene.See(1f)); }
        }
        public void Pool(Quads F, float x, float y, float r, float age, float left, int seed, float now)
        {
            float al = Mathf.Clamp01(left / 1.4f) * Mathf.Clamp01(age * 6f), big = r * 2f * (0.55f + 0.33f * Mathf.Clamp01(age * 3f)) * (0.86f + 0.14f * Mathf.Clamp01(left / 1.4f)); BossScene.Lay(F, _glow, x, y, 0f, r * 4f, r * 3.6f, 0f, _acid ? BossScene.Tint(0.40f, 0.72f, 0.12f, 0.20f * al) : BossScene.Tint(0.45f, 0.05f, 0.05f, 0.16f * al)); BossScene.Lay(F, _pool[seed % 3], x, y, -0.05f, big * (1f + 0.012f * Mathf.Sin(now * 3f + seed)), big * (1f + 0.012f * Mathf.Cos(now * 2.6f + seed)), 0f, BossScene.See(al));
            for (int k = 0; k < 9; k++) { float c = now * (0.8f + 0.7f * Roll(seed, k)) + Roll(seed, k + 30) * 7f; int beat = (int)c; float p = c - beat, a = Roll(seed + beat, k + 60) * 6.2832f, d = Mathf.Sqrt(Roll(seed + beat, k + 90)) * r * 0.72f; BossScene.Lay(F, _bubble[p < 0.45f ? 0 : p < 0.86f ? 1 : 2], x + Mathf.Cos(a) * d, y + Mathf.Sin(a) * d, 0f, 0.34f * (0.5f + 0.7f * p), 0.34f * (0.5f + 0.7f * p), 0f, BossScene.See(al * 0.95f)); }
            int n = (int)(r * 6.2832f / 0.16f); for (int k = 0; k < n; k++) { float a = (k + Roll(seed, k)) / n * 6.2832f; Bead(F, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, k, seed + 3, 0.6f, 0.25f * al, now); } if (Roll(seed, (int)(now * 20f)) < 0.05f * al) { float a = Roll(seed, (int)(now * 7f)) * 6.28f; Add(Bit.Steam, x + Mathf.Cos(a) * r * 0.5f, y + Mathf.Sin(a) * r * 0.5f, 0.1f, 0f, 0f, 0f, 0.7f, 1.3f, now); }
        }
        public void Stream(Quads A, float x0, float y0, float h0, float x1, float y1, float h1, int k, float now)
        {
            float ax = x0, ay = -y0 + h0, bx = x1, by = -y1 + h1, dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f || l > 3f) return; float w0 = 0.20f + 0.05f * Mathf.Sin(now * 23f + k * 1.9f), w1 = 0.20f + 0.05f * Mathf.Sin(now * 23f + (k + 1) * 1.9f), nx = -dy / l, ny = dx / l, u = Mathf.Repeat(k * 0.37f + now * 2.2f, 0.6f); BossScene.Band(A, _jet, ax, ay, nx * w0, ny * w0, bx, by, nx * w1, ny * w1, u, u + 0.38f, BossScene.See(1f), BossScene.See(1f));
        }
        public void Crest(Quads F, float x, float y, float r, float start, float now)
        {
            if (_waveOf != start) { _waveOf = start; for (int i = 0; i < Rays; i++) { float a = i * 6.2832f / Rays, l = 0.5f; while (l < BulletKit.PulseReach && !(TerrainMap.GetTile(Mathf.FloorToInt(x + Mathf.Cos(a) * l), Mathf.FloorToInt(y + Mathf.Sin(a) * l)) is var t && (t == null || t.Type == TileType.Solid))) l += 0.25f; Reach[i] = l; } }
            float fade = Mathf.Clamp01((BulletKit.PulseReach - r) / 2.5f), hi = 0.24f + 0.10f * Mathf.Sin(now * 9f); float Al(int i) { float a = i * 6.2832f / Rays; if (r > Reach[i]) return 0f; return fade * (BulletKit.Shelter && BulletKit.Sheltered(x, y, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r) ? 0.10f : 1f); }
            float a0 = Al(0); for (int i = 0; i < Rays; i++)
            {
                int j = (i + 1) % Rays; float a1 = Al(j); if (a0 > 0f || a1 > 0f) { float p = i * 6.2832f / Rays, q = (i + 1) * 6.2832f / Rays, c0 = Mathf.Cos(p), s0 = -Mathf.Sin(p), c1 = Mathf.Cos(q), s1 = -Mathf.Sin(q), rr = r - 0.42f, w = 0.62f, u = Mathf.Repeat(i * 0.5f, 1f); BossScene.Band(F, _crest, x + c0 * rr, -y + s0 * rr + hi * 0.5f, c0 * w, s0 * w + hi * 0.4f, x + c1 * rr, -y + s1 * rr + hi * 0.5f, c1 * w, s1 * w + hi * 0.4f, u, u + 0.5f, BossScene.See(a0), BossScene.See(a1)); if (Roll(i, (int)(now * 25f)) < 0.10f * a0) Add(Bit.Drop, x + c0 * r, y - s0 * r, 0.3f, c0 * 2.5f, -s0 * 2.5f, 1.8f, 0.12f, 0.8f, now); }
                a0 = a1;
            }
        }
        /// <summary>The lane the brood will come down, or a burrow's aim: wet runs along both its edges, drawn to you.</summary>
        public void Lane(Quads F, Hazard h, float now)
        {
            float dx = h.Bx - h.Ax, dy = h.By - h.Ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.3f) return; dx /= len; dy /= len; float u = Mathf.Clamp01((now - h.Born) / Mathf.Max(0.05f, h.TautAt - h.Born)), clear = now >= h.TautAt - Hazards.AimLock ? Clear(h.TautAt - now - 0.1f) : 0f; int n = (int)(len / 0.10f), seed = (int)(h.Ax * 7f + h.Ay * 13f); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < n; k++) { float d = k * 0.10f + 0.14f * Roll(seed, k), o = h.Width * 0.5f * s + 0.07f * (Roll(seed + s, k + 700) - 0.5f); Bead(F, h.Ax + dx * d - dy * o, h.Ay + dy * d + dx * o, k, seed + s, u, clear, now); }
            for (int k = 0; k < (int)(len * 2f); k++) { float d = Mathf.Repeat(Roll(seed, k + 900) * len + now * 3f, len), o = (Roll(seed, k + 950) - 0.5f) * h.Width * 0.7f; Bead(F, h.Ax + dx * d - dy * o, h.Ay + dy * d + dx * o, k + 2000, seed, u, clear * 0.6f, now); }
        }
    }
}
