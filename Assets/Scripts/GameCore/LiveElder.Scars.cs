// 2026-12-31 (Yan: "i don't like how the broken ground effects dissapear out of nowhere"): nothing the Elder breaks goes away again. A break stands fresh for a while, then it crumbles: raised earth sinks back, holes and splits fill, the pale
// edges darken, some plates close altogether (Break.Calm, LiveElder.Ground.cs). What is left, shallow cracks, is then painted into the ground as a scar and the break is free for the next blow: a hundred scars cost no more than one. They stay until
// the map is left or a new fight begins. The painting is done here pixel by pixel, a little every picture, into squares of 4 x 4 tiles; the view (LiveElder.View.cs) only shows them. No engine drawing: the harness paints and sees the same.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveElder
    {
        internal const int ScarSide = 4, ScarPx = 64, ScarSize = ScarSide * ScarPx;          // tiles a square, pixels a tile (at 1080p a tile is 77)
        /// <summary>One square of scarred ground: its place in squares (y down), its pixels from the bottom up, whether the view must take them anew.</summary>
        internal sealed class Scar { public int X, Y; public Color32[] Px = new Color32[ScarSize * ScarSize]; public bool New; }
        internal static readonly List<Scar> Scars = new List<Scar>(); internal static int ScarsPainted;
        const int ScarsMax = 80, PaintTris = 260, PaintPixels = 26000;          // at most this much of a break is painted in one picture
        static readonly Vector3[] Pv = new Vector3[GroundVerts]; static readonly Vector2[] Pu = new Vector2[GroundVerts]; static readonly int[] Pt = new int[GroundVerts * 2]; static Break _painting; static int _paintAt, _paintEnd; static Color32[] _skinPx;
        /// <summary>The ground skin's pixels, from the bottom up (the harness hands them in: it cannot read a picture).</summary>
        internal static Color32[] SkinPixels { get { if (_skinPx == null) _skinPx = GroundSkin.GetPixels32(); return _skinPx; } set => _skinPx = value; }

        static Scar Square(int x, int y)
        {
            for (int i = 0; i < Scars.Count; i++) if (Scars[i].X == x && Scars[i].Y == y) return Scars[i]; if (Scars.Count >= ScarsMax) return null; var s = new Scar { X = x, Y = y }; Scars.Add(s); return s;
        }
        /// <summary>Takes the oldest break that has crumbled, and paints a little more of it. When all of it is on the ground its plates go: nothing is seen to change.</summary>
        static void Paint(float now)
        {
            if (_painting == null)
            {
                Break b = null; for (int i = 0; i < BreaksMax; i++) { var q = Breaks[i]; if (q != null && q.Used && q.Calm >= 1f && (b == null || q.Number < b.Number)) b = q; } if (b == null) return;
                Shape(b, now); System.Array.Copy(Gv, Pv, _gv); System.Array.Copy(Gu, Pu, _gv); System.Array.Copy(Gt, Pt, _gt); _painting = b; _paintAt = 0; _paintEnd = _gt;
            }
            var px = SkinPixels; bool know = px != null && px.Length == 512 * 512; int budget = PaintPixels, last = Mathf.Min(_paintEnd, _paintAt + PaintTris * 3); float ox = _painting.X * ScarPx, oy = _painting.Y * ScarPx; Scar at = null; for (; _paintAt < last && budget > 0; _paintAt += 3)
            {
                int a = Pt[_paintAt], b = Pt[_paintAt + 1], c = Pt[_paintAt + 2]; float ax = Pv[a].x * ScarPx + ox, ay = oy - Pv[a].y * ScarPx, bx = Pv[b].x * ScarPx + ox, by = oy - Pv[b].y * ScarPx, cx = Pv[c].x * ScarPx + ox, cy = oy - Pv[c].y * ScarPx, ar = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay); if (ar > -0.0001f && ar < 0.0001f) continue; ar = 1f / ar;
                int x0 = Mathf.FloorToInt(Mathf.Min(ax, Mathf.Min(bx, cx))), x1 = Mathf.CeilToInt(Mathf.Max(ax, Mathf.Max(bx, cx))), y0 = Mathf.FloorToInt(Mathf.Min(ay, Mathf.Min(by, cy))), y1 = Mathf.CeilToInt(Mathf.Max(ay, Mathf.Max(by, cy))); budget -= (x1 - x0) * (y1 - y0) + 4; float ua = Pu[a].x, va = Pu[a].y, ub = Pu[b].x, vb = Pu[b].y, uc = Pu[c].x, vc = Pu[c].y;
                for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++)
                {
                    float qx = x + 0.5f, qy = y + 0.5f, k0 = ((bx - qx) * (cy - qy) - (cx - qx) * (by - qy)) * ar, k1 = ((cx - qx) * (ay - qy) - (ax - qx) * (cy - qy)) * ar, k2 = 1f - k0 - k1; if (k0 < 0f || k1 < 0f || k2 < 0f) continue; int sx = Fold(x), sy = Fold(y); if (at == null || at.X != sx || at.Y != sy) { at = Square(sx, sy); if (at == null) continue; at.New = true; }
                    int u = Mathf.Clamp((int)((ua * k0 + ub * k1 + uc * k2) * 512f), 0, 511), v = Mathf.Clamp((int)((va * k0 + vb * k1 + vc * k2) * 512f), 0, 511); at.Px[(ScarSize - 1 - (y - sy * ScarSize)) * ScarSize + x - sx * ScarSize] = know ? px[v * 512 + u] : new Color32(60, 50, 40, 255);
                }
            }
            if (_paintAt < _paintEnd) return; _painting.Used = false; _painting = null; ScarsPainted++;
        }
        /// <summary>Blood that dries where it fell: a dark blot painted into the ground for good, with a ragged edge and a rim.</summary>
        internal static void Stain(float x, float y, float r, int seed)
        {
            if (SkinPixels == null) return; float ox = x * ScarPx, oy = y * ScarPx, R = r * ScarPx, w1 = Roll(seed, 1) * 6.28f, w2 = Roll(seed, 2) * 6.28f, w3 = Roll(seed, 3) * 6.28f; int tx = int.MinValue, ty = 0; bool bare = false; int x0 = Mathf.FloorToInt(ox - R * 1.3f), x1 = Mathf.CeilToInt(ox + R * 1.3f), y0 = Mathf.FloorToInt(oy - R * 1.3f), y1 = Mathf.CeilToInt(oy + R * 1.3f); Scar at = null;
            for (int py = y0; py < y1; py++) for (int px = x0; px < x1; px++)
            {
                float dx = px + 0.5f - ox, dy = py + 0.5f - oy, d2 = dx * dx + dy * dy; if (d2 > R * R * 1.6f) continue; int qx = px >> 6, qy = py >> 6; if (qx != tx || qy != ty) { tx = qx; ty = qy; var tile = TerrainMap.GetTile(qx, qy); bare = tile != null && tile.Type != TileType.Solid; } if (!bare) continue; float a = Mathf.Atan2(dy, dx), edge = R * (0.94f + 0.12f * Mathf.Sin(a * 3f + w1) + 0.08f * Mathf.Sin(a * 7f + w2) + 0.05f * Mathf.Sin(a * 13f + w3)), k = 1f - Mathf.Sqrt(d2) / edge; if (k <= 0f) continue;
                float al = Mathf.Clamp01(k * R / 2.5f) * (0.62f + 0.22f * Mathf.Clamp01(1f - Mathf.Abs(k * R - 3f) / 4f)) * (0.86f + 0.14f * Mathf.Sin(px * 0.21f + w2) * Mathf.Sin(py * 0.17f + w1)); int sx = Fold(px), sy = Fold(py); if (at == null || at.X != sx || at.Y != sy) { at = Square(sx, sy); if (at == null) continue; at.New = true; }
                ref var c = ref at.Px[(ScarSize - 1 - (py - sy * ScarSize)) * ScarSize + px - sx * ScarSize]; float have = c.a / 255f, sum = al + have * (1f - al); c = new Color32((byte)((46f * al + c.r * have * (1f - al)) / sum), (byte)((11f * al + c.g * have * (1f - al)) / sum), (byte)((12f * al + c.b * have * (1f - al)) / sum), (byte)(sum * 255f));
            }
        }
        static int Fold(int v) => v >= 0 ? v / ScarSize : (v - ScarSize + 1) / ScarSize;
    }
}
