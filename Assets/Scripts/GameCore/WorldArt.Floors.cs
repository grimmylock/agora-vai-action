// Continuous floors (2026-12-16, brief: "every floor reads as a grid of identical little squares"). The built floors used to repeat one 64 px texture (4x4 tiles) with a seam on
// every tile. Here each one is DRAWN per pixel in world space from a layout (slabs, planks, plates, grating panels) whose sizes, joints and wear come from hashes of the
// map's seed (_seed), in the material's own colours (a luminance ramp taken from its old texture, so the look and the palette stay). Natural floors that come from a
// Pixel Lab texture (cave floor, rock) are sampled through a slow domain warp so the 64 px period disappears. Same map, same pixels: every co-op player bakes the same floor.
// The ground growth (_growth) is still painted over all of this in PaintGroundLocked.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>false = the old repeating textures (the renders' before/after switch, FLOORS=0).</summary>
        public static bool MacroFloors = true;

        /// <summary>A material's colours: its old texture's pixels sorted by brightness (the darkest 10 % dropped: grout and marks), as 12 steps; Grout = the dark end.</summary>
        internal sealed class FloorRamp { public Color32[] R; public Color32 Grout; }
        static readonly Dictionary<string, FloorRamp> _ramps = new Dictionary<string, FloorRamp>();
        static FloorRamp RampOf(Spr s)
        {
            if (_ramps.TryGetValue(s.Name, out var r)) return r;
            var px = new List<Color32>(s.W * s.H);
            for (int y = 0; y < s.H; y++) for (int x = 0; x < s.W; x++) px.Add(At(s, x, y));
            px.Sort((a, b) => (a.r * 3 + a.g * 6 + a.b).CompareTo(b.r * 3 + b.g * 6 + b.b));
            r = new FloorRamp { R = new Color32[12], Grout = px[px.Count * 3 / 100] };
            for (int i = 0; i < 12; i++) r.R[i] = px[Mathf.Clamp((int)(px.Count * (0.12f + 0.86f * i / 11f)), 0, px.Count - 1)];
            return _ramps[s.Name] = r;
        }
        static Color32 Tone(FloorRamp r, float t) => r.R[Mathf.Clamp((int)(t * 12f), 0, 11)];
        static Color32 Shade(Color32 c, float f) => new Color32((byte)Mathf.Min(255f, c.r * f), (byte)Mathf.Min(255f, c.g * f), (byte)Mathf.Min(255f, c.b * f), 255);

        /// <summary>Which brick of a running layout a pixel is in: rows rowH tall; along a row joints every `pitch` px, each moved by up to +-jitter/2; each row shifted by a hashed amount (0 none, 1 half a brick, 2 hashed).
        /// Returns the brick's row and index, the pixel's place in it (lx, ly) and the brick's width.</summary>
        static void Brick(int gx, int gy, int rowH, int pitch, int jitter, int stagger, int k, out int row, out int idx, out int lx, out int ly, out int w)
        {
            row = gy / rowH; ly = gy - row * rowH;                                                                // (gx, gy >= 0: integer division is the floor)
            int off = stagger == 0 ? 0 : stagger == 1 ? ((row & 1) == 1 ? pitch / 2 : 0) : (int)(H01(row, 0, k) * pitch);
            int x = gx + off; idx = x / pitch;
            if (jitter == 0) { lx = x - idx * pitch; w = pitch; return; }
            int b0 = idx * pitch + (int)((H01(row, idx, k + 1) - 0.5f) * jitter), b1 = (idx + 1) * pitch + (int)((H01(row, idx + 1, k + 1) - 0.5f) * jitter);
            if (x < b0) { idx--; b1 = b0; b0 = idx * pitch + (int)((H01(row, idx, k + 1) - 0.5f) * jitter); }
            else if (x >= b1) { idx++; b0 = b1; b1 = (idx + 1) * pitch + (int)((H01(row, idx + 1, k + 1) - 0.5f) * jitter); }
            lx = x - b0; w = b1 - b0;
        }

        /// <summary>A material's recipe, resolved once per map (PrimeFloors): which painter, its ramp, its lattices and sizes; read per pixel without lookups.</summary>
        internal sealed class FloorMat { public int Kind, Gen = -1, RowH, Pitch, Jitter, Stagger, K, Bar; public float PieceVar, Missing; public bool Faint; public FloorRamp R; public Lat Wear, Mott, Grain; }
        const int FTiles = 1, FPlanks = 2, FGrate = 3, FPlates = 4, FWarp = 5;   // Stagger: 0 rows line up, 1 half a piece, 2 a hashed shift per row
        static FloorMat Recipe(string name)
        {
            switch (name)
            {
                case "g_lablino": return new FloorMat { Kind = FTiles, RowH = 32, Pitch = 32, Stagger = 0, PieceVar = 0.16f, Missing = 0.025f, K = 301 };   // lino tiles, two map tiles a side, in lines
                case "g_labtile": case "g_labtile_pl": return new FloorMat { Kind = FTiles, RowH = 32, Pitch = 32, Stagger = 0, PieceVar = 0.08f, Missing = 0.02f, K = 311 };
                case "g_kitchentile": return new FloorMat { Kind = FTiles, RowH = 16, Pitch = 16, Stagger = 0, PieceVar = 0.08f, Missing = 0.03f, K = 321 };   // small kitchen tiles stay small
                case "g_labconcrete": return new FloorMat { Kind = FTiles, RowH = 48, Pitch = 72, Jitter = 30, Stagger = 1, PieceVar = 0.06f, K = 331, Faint = true };   // poured slabs, saw cuts
                case "g_flagstone": return new FloorMat { Kind = FTiles, RowH = 20, Pitch = 28, Jitter = 16, Stagger = 2, PieceVar = 0.16f, Missing = 0.03f, K = 341 };   // laid stones of uneven length
                case "g_floor": case "g_floor_pl": return new FloorMat { Kind = FPlanks, RowH = 7, Pitch = 60, Jitter = 50, Stagger = 2, K = 351 };
                case "g_boards": return new FloorMat { Kind = FPlanks, RowH = 6, Pitch = 52, Jitter = 44, Stagger = 2, K = 361 };
                case "g_grate": return new FloorMat { Kind = FGrate, RowH = 32, Pitch = 48, Stagger = 1, Bar = 3, K = 371 };
                case "g_labgrate": return new FloorMat { Kind = FGrate, RowH = 32, Pitch = 48, Stagger = 1, Bar = 4, K = 381 };
                case "g_labsteel": return new FloorMat { Kind = FPlates, RowH = 32, Pitch = 64, Stagger = 1, K = 391 };
                default: return new FloorMat { Kind = FWarp, K = 401 };                                           // cave floor, rock and anything else: the texture through a slow warp
            }
        }
        static void Resolve(Spr s)
        {
            var m = s.Mat ?? (s.Mat = Recipe(s.Name)); if (m.Gen == _gen) return;
            m.R = RampOf(s); int k = m.K;
            switch (m.Kind)
            {
                case FTiles: m.Wear = GetLat(56, k + 3); m.Mott = GetLat(6, k + 4); break;
                case FPlanks: m.Grain = GetLat(5, k + 3); m.Wear = GetLat(64, k + 4); break;
                case FGrate: m.Wear = GetLat(48, k + 3); break;
                case FPlates: m.Wear = GetLat(52, k + 3); break;
                case FWarp: m.Grain = GetLat(9, k); m.Mott = GetLat(9, k + 1); m.Wear = GetLat(70, k + 2); break;
            }
            m.Gen = _gen;
        }

        /// <summary>The floor pixel of a textured ground (g_*): drawn from its recipe, or the old texture when MacroFloors is off.</summary>
        static Color32 TexFloor(Spr s, int gx, int gy)
        {
            var m = s.Mat;
            if (!MacroFloors || m == null) return At(s, gx % s.W, gy % s.H);
            switch (m.Kind)
            {
                case FTiles: return Tiles(m, gx, gy);
                case FPlanks: return Planks(m, gx, gy);
                case FGrate: return Grating(m, gx, gy);
                case FPlates: return Plates(m, gx, gy);
                default: return Warped(s, m, gx, gy);
            }
        }

        // the last piece a painting thread looked at (pixels go left to right, so most pixels reuse their piece's hashes)
        sealed class Memo { public FloorMat M; public int Row, Idx, Gen; public float Ph, Cr, Y0, Y1, Jx, Jy; public bool Chip; }
        [System.ThreadStatic] static Memo _memo;   // one thread-static read per pixel (each [ThreadStatic] access costs)
        /// <summary>Slabs or tiles: one tone per piece plus a slow wear field and a mottle; a 1 px grout line; some pieces chipped at a corner, some with a jagged crack across, now and then one missing (the bed shows).</summary>
        static Color32 Tiles(FloorMat m, int gx, int gy)
        {
            var r = m.R; int k = m.K, rowH = m.RowH;
            Brick(gx, gy, rowH, m.Pitch, m.Jitter, m.Stagger, k, out int row, out int idx, out int lx, out int ly, out int w);
            var q = _memo ?? (_memo = new Memo());
            if (q.M != m || q.Row != row || q.Idx != idx || q.Gen != _gen) { q.M = m; q.Row = row; q.Idx = idx; q.Gen = _gen; q.Ph = H01(row * 7 + 3, idx, k + 2); q.Chip = H01(row, idx, k + 8) < 0.18f; q.Cr = H01(row, idx, k + 11); q.Y0 = 2f + H01(row, idx, k + 12) * (rowH - 4); q.Y1 = 2f + H01(row, idx, k + 13) * (rowH - 4); q.Jx = 0.3f + 0.7f * H01(row, idx, k + 15); q.Jy = 0.3f + 0.7f * H01(row, idx, k + 16); }
            float ph = q.Ph;
            float t = 0.5f + (ph - 0.5f) * m.PieceVar * 4f + (m.Wear.At(gx, gy) - 0.5f) * 0.45f + (m.Mott.At(gx, gy) - 0.5f) * 0.25f + (H01(gx, gy, k + 5) - 0.5f) * 0.12f;
            if (ph < m.Missing && lx >= 2 && ly >= 2 && lx < w - 1 + (int)(H01(gx, row, k + 6) * 2f) && ly < rowH - 1)   // a lifted tile: the rough bed under it, a broken lip round it
                return Shade(Lerp(r.Grout, Tone(r, 0.3f), H01(gx, gy, k + 7) * 0.5f), 0.85f);
            bool chip = q.Chip && lx + ly < 3 + (int)(H01(gx, gy, k + 9) * 2f);          // a corner knocked off
            if (chip) return r.Grout;
            if (lx == 0 || ly == 0) return Lerp(Tone(r, t), r.Grout, m.Faint ? 0.55f : lx == 0 ? q.Jx : q.Jy);   // each joint its own depth: some packed with dirt, some worn shallow (no ruled grid)
            if (!m.Faint && (lx == 1 || ly == 1)) t += 0.18f; else if (!m.Faint && (lx == w - 1 || ly == rowH - 1)) t -= 0.12f;   // the bevel
            var c = Tone(r, t);
            float cr = q.Cr;
            if (cr < 0.16f && w > 8)                                                                             // a crack from the left edge to the right, wandering a pixel at a time
            {
                float y0 = q.Y0, y1 = q.Y1;
                float cy = y0 + (y1 - y0) * lx / (float)w + (H01(gx >> 1, row * 31 + idx, k + 14) - 0.5f) * 2.2f;
                if (Mathf.Abs(ly - cy) < 0.6f && lx < w * (0.4f + cr * 4f)) c = Lerp(c, r.Grout, 0.75f);
            }
            return c;
        }

        /// <summary>Planks along x: rows `rowH` tall, ends every ~pitch px (jittered, rows shifted at random), a tone per plank, grain stretched along it, a dark seam between rows and at each end.</summary>
        static Color32 Planks(FloorMat m, int gx, int gy)
        {
            var r = m.R; int k = m.K;
            Brick(gx, gy, m.RowH, m.Pitch, m.Jitter, m.Stagger, k, out int row, out int idx, out int lx, out int ly, out int w);
            if (ly == 0 || lx == 0) return r.Grout;
            float ph = H01(row * 5 + 1, idx, k + 2);
            float t = 0.5f + (ph - 0.5f) * 0.45f + (m.Grain.At(gx * 0.18f + (idx & 7) * 29, gy) - 0.5f) * 0.5f + (m.Wear.At(gx, gy) - 0.5f) * 0.35f;
            if (ly == 1) t += 0.12f;
            if (H01(row, idx, k + 5) < 0.3f && (lx == 3 || lx == w - 4) && ly == m.RowH / 2) t -= 0.5f;          // nail heads
            return Tone(r, t);
        }

        /// <summary>Grating: panels (rows staggered by half), a 2 px frame, bars every `Bar` px running the long way, one tone per panel, a slow wear field.</summary>
        static Color32 Grating(FloorMat m, int gx, int gy)
        {
            var r = m.R; int rowH = m.RowH, bar = m.Bar;
            Brick(gx, gy, rowH, m.Pitch, 0, m.Stagger, m.K, out int row, out int idx, out int lx, out int ly, out int w);
            if (lx == 0 || ly == 0) return r.Grout;
            float t = 0.55f + (H01(row, idx, m.K + 2) - 0.5f) * 0.3f + (m.Wear.At(gx, gy) - 0.5f) * 0.35f;
            if (lx <= 2 || ly <= 2 || lx >= w - 2 || ly >= rowH - 2) return Tone(r, t + (lx == 1 || ly == 1 ? 0.2f : 0.05f));   // the frame
            if (lx % bar == 0) return Tone(r, t + 0.12f);                                                        // a bar, lit
            if (lx % bar == 1) return Tone(r, t - 0.1f);
            return Lerp(r.Grout, Tone(r, t - 0.35f), (ly % 8 == 4) ? 0.9f : 0.25f);                              // the dark between the bars (a cross bar every 8 px)
        }

        /// <summary>Steel tread plate: plates (staggered), a dark weld seam round each, rows of raised dashes, one tone per plate, slow wear.</summary>
        static Color32 Plates(FloorMat m, int gx, int gy)
        {
            var r = m.R;
            Brick(gx, gy, m.RowH, m.Pitch, 0, m.Stagger, m.K, out int row, out int idx, out int lx, out int ly, out _);
            if (lx == 0 || ly == 0) return r.Grout;
            float t = 0.45f + (H01(row, idx, m.K + 2) - 0.5f) * 0.3f + (m.Wear.At(gx, gy) - 0.5f) * 0.4f + (H01(gx, gy, m.K + 4) - 0.5f) * 0.08f;
            int dy = ly % 4, dx = (lx + (ly / 4 % 2) * 3) % 6;
            if (dy == 2 && dx < 3) t += 0.3f; else if (dy == 3 && dx < 3) t -= 0.15f;                             // a raised dash and its shadow
            return Tone(r, t);
        }

        /// <summary>A loose-ground texture (cave floor, rock) cut into patches ~32 px across with ragged edges (a small warp moves the cuts), each patch reading the texture from its own hashed
        /// place, under a slow tone: the 64 px repeat never lines up, and nothing is stretched (a big warp smeared the pebbles into streaks).</summary>
        static Color32 Warped(Spr s, FloorMat m, int gx, int gy)
        {
            int px = gx + (int)((m.Grain.At(gx, gy) - 0.5f) * 14f), py = gy + (int)((m.Mott.At(gx, gy) - 0.5f) * 14f);
            int cx = (px + 64) / 32, cy = (py + 64) / 32;
            int ox = (int)(H01(cx, cy, m.K + 5) * s.W), oy = (int)(H01(cx, cy, m.K + 6) * s.H);
            return Shade(At(s, (gx + ox) % s.W, (gy + oy) % s.H), 0.9f + 0.2f * m.Wear.At(gx, gy));
        }

        /// <summary>Everything the floor painters read, made before the rows are painted in parallel (the caches are not thread-safe).</summary>
        static bool[] _edgeCell;   // a built floor cell with a different built floor beside it (PrimeFloors)
        static void PrimeFloors(Spr[] tex, Spr rock)
        {
            if (_edgeCell == null || _edgeCell.Length != _w * _h) _edgeCell = new bool[_w * _h];
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++)
            {
                var g = _ground[y * _w + x]; bool e = false;
                if (Crisp(g)) for (int d = 0; d < 4 && !e; d++) { int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0), ny = y + (d == 2 ? 1 : d == 3 ? -1 : 0); if (nx >= 0 && ny >= 0 && nx < _w && ny < _h) { var n = _ground[ny * _w + nx]; e = n != g && Crisp(n); } }
                _edgeCell[y * _w + x] = e;
            }
            foreach (var s in tex) if (s != null && s.Src == null) Resolve(s);
            if (rock != null) Resolve(rock);
        }

        /// <summary>Outdoor concrete's joints: slabs 32 px deep and ~48 px long, each row shifted at random, and a joint left out here and there (was a straight 32 px grid).</summary>
        static bool ConcreteJoint(int gx, int gy)
        {
            if (!MacroFloors) return (gx & 31) == 0 || (gy & 31) == 0;
            Brick(gx, gy, 32, 48, 20, 2, 421, out int row, out int idx, out int lx, out int ly, out _);
            return ly == 0 && H01(gx / 24, row, 422) > 0.15f || lx == 0 && H01(row, idx, 423) > 0.2f;
        }

        /// <summary>Where two built floors meet, the line wanders by a pixel or two (a dithered edge, not a ruler line); null = keep the cell's own ground.</summary>
        static bool CrispEdge(int gx, int gy, GroundType own, out GroundType other)
        {
            other = own; if (!MacroFloors) return false;
            int lx = gx % Px, ly = gy % Px; if (lx > 1 && lx < Px - 2 && ly > 1 && ly < Px - 2) return false;
            if (_edgeCell == null || !_edgeCell[Mathf.Clamp(gy / Px, 0, _h - 1) * _w + Mathf.Clamp(gx / Px, 0, _w - 1)]) return false;
            int jx = (int)((H01(gx, gy, 411) - 0.5f) * 5f), jy = (int)((H01(gx, gy, 412) - 0.5f) * 5f);
            int sx = Mathf.Clamp((gx + jx) / Px, 0, _w - 1), sy = Mathf.Clamp((gy + jy) / Px, 0, _h - 1);
            var g = _ground[sy * _w + sx];
            if (g == own || !Crisp(g) || g == GroundType.Grate || own == GroundType.Grate || _buried != null && _buried[sy * _w + sx]) return false;   // a grate keeps its frame
            other = g; return true;
        }

    }
}
