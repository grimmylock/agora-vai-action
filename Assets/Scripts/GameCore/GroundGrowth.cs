// 2026-12-16 (Yan: "if all ground effects need to be tile-by-tile it won't look good ... without me placing them by hand"): procedural GROUND GROWTH.
// A zone's profile names its sources (the wall-foot of a room, props like tanks) and ONE amount knob. Build() spreads a field from the sources (distance + noise),
// paints it as a per-pixel layer (organic edge, no tile squares, veins, wet speckle) and scatters big decals on the thick parts (mounds, pustules, tendrils) by rules:
// never overlapping, never on props/cover, never on the straight lanes from the room's doors to its centre. WorldArt blends the layer into the baked ground.
// Material = a colour set, so blood / rust / ice are one Profile line each (Blood, Rust, Ice below are colours only, unseen).
// Co-op: Build is a pure function of (profile, map tiles, zone seed) - no Random, no time, no story flag - so every peer bakes the same pixels from the same map; nothing rides the snapshot.
using System;
using System.Collections.Generic;

namespace GameCore
{
    public static class GroundGrowth
    {
        public struct Mat { public uint Edge, Dark, Mid, Light, Vein, Wet; }   // 0xRRGGBB
        public static readonly Mat Flesh = new Mat { Edge = 0x3a1218, Dark = 0x5a1d27, Mid = 0x7c2a35, Light = 0x9a3f48, Vein = 0x2e0c14, Wet = 0xd98a8a };
        public static readonly Mat Blood = new Mat { Edge = 0x2a0a0a, Dark = 0x4a0e0e, Mid = 0x621414, Light = 0x7d1d1d, Vein = 0x240606, Wet = 0xb04040 };
        public static readonly Mat Rust = new Mat { Edge = 0x2e1a10, Dark = 0x4a2a18, Mid = 0x6b3b20, Light = 0x8a5230, Vein = 0x22120a, Wet = 0xb8763c };
        public static readonly Mat Ice = new Mat { Edge = 0x4a6a7a, Dark = 0x6f95a8, Mid = 0x93bccb, Light = 0xbfe0ea, Vein = 0x3e5f70, Wet = 0xffffff };

        public class Profile
        {
            public string Zone; public (int x0, int y0, int x1, int y1)[] Rooms; public Mat Look = Flesh;
            public float Amount = 0.6f;                       // THE knob: 0 = a little at the walls, 1 = most of the room and the corridors round it
            public string[] SourceLooks = new string[0];      // props that also feed it (a tank)
        }
        // Pilot: the Specimen's rematch lab. Always on (not story-gated) so a client needs no extra flag.
        public static readonly Profile[] Profiles = { new Profile { Zone = "secret_lab_gamma", Rooms = new[] { (58, 30, 82, 46) }, Amount = 0.4f, SourceLooks = new[] { "tank" } } };
        public static Profile For(string zone) { foreach (var p in Profiles) if (p.Zone == zone) return p; return null; }

        public class Result { public uint[] Px; public int W, H; public List<(string kind, int x, int y)> Decals = new List<(string, int, int)>(); public uint Hash() { uint h = 2166136261; foreach (var v in Px) h = (h ^ v) * 16777619; return h; } }

        // --- tiny deterministic noise (no UnityEngine, no System.Random state shared with the game)
        static uint Mix(uint h) { h ^= h >> 16; h *= 0x7feb352d; h ^= h >> 15; h *= 0x846ca68b; h ^= h >> 16; return h; }
        static float Hs(int x, int y, int k) => (Mix((uint)(x * 73856093) ^ (uint)(y * 19349663) ^ (uint)(k * 83492791)) & 0xffffff) / 16777216f;
        static float Val(float x, float y, int cell, int k)
        {
            float fx = x / cell, fy = y / cell; int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy); float tx = fx - ix, ty = fy - iy;
            tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
            float a = Hs(ix, iy, k), b = Hs(ix + 1, iy, k), c = Hs(ix, iy + 1, k), d = Hs(ix + 1, iy + 1, k);
            return (a + (b - a) * tx) + ((c + (d - c) * tx) - (a + (b - a) * tx)) * ty;
        }
        static float Fbm(float x, float y, int cell, int k) => Val(x, y, cell, k) * 0.6f + Val(x, y, cell / 2, k + 1) * 0.3f + Val(x, y, Math.Max(2, cell / 4), k + 2) * 0.1f;

        /// <param name="solid">per tile: wall / blocks everything. <param name="look">per tile prop look (null = bare floor). <param name="floor">per tile: ground that can grow (not water).
        public static Result Build(Profile p, int w, int h, bool[] solid, string[] look, bool[] floor, int px, int seed)
        {
            // 1. the field: 0 at a source, growing with walking distance; f = 1 - d/reach (reach grows with Amount)
            float reach = 4f + 12f * p.Amount; var d = new float[w * h]; for (int i = 0; i < d.Length; i++) d[i] = float.MaxValue;
            bool InRoom(int x, int y) { foreach (var r in p.Rooms) if (x >= r.x0 && x <= r.x1 && y >= r.y0 && y <= r.y1) return true; return false; }
            bool S(int x, int y) => x < 0 || y < 0 || x >= w || y >= h || solid[y * w + x];
            var q = new Queue<int>();
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                if (solid[y * w + x] || !floor[y * w + x]) continue;
                bool src = InRoom(x, y) && (S(x + 1, y) || S(x - 1, y) || S(x, y + 1) || S(x, y - 1));
                if (!src && look[y * w + x] != null && Array.IndexOf(p.SourceLooks, look[y * w + x]) >= 0 && InRoom(x, y)) src = true;
                if (src) { d[y * w + x] = 0; q.Enqueue(y * w + x); }
            }
            while (q.Count > 0)   // relaxation, 8 neighbours (diagonals cost 1.4): fine for dungeon-sized maps
            {
                int i = q.Dequeue(), x = i % w, y = i / w; if (d[i] >= reach) continue;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue; int nx = x + dx, ny = y + dy; if (S(nx, ny) || !floor[ny * w + nx]) continue;
                    float nd = d[i] + (dx != 0 && dy != 0 ? 1.4f : 1f); int j = ny * w + nx; if (nd < d[j]) { d[j] = nd; q.Enqueue(j); }
                }
            }
            var f = new float[w * h];
            for (int i = 0; i < f.Length; i++) f[i] = d[i] == float.MaxValue ? 0f : 1f - d[i] / reach;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)   // a wall takes its floor neighbours' best, so the blend at the wall foot does not fade to 0
                    if (solid[y * w + x]) { float best = 0; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { int nx = x + dx, ny = y + dy; if (nx >= 0 && ny >= 0 && nx < w && ny < h && !solid[ny * w + nx]) best = Math.Max(best, f[ny * w + nx]); } f[y * w + x] = best; }
            float F(float gx, float gy)   // bilinear over tile centres
            {
                float fx = gx / px - 0.5f, fy = gy / px - 0.5f; int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy); float tx = fx - ix, ty = fy - iy;
                float T(int xx, int yy) => f[Math.Max(0, Math.Min(h - 1, yy)) * w + Math.Max(0, Math.Min(w - 1, xx))];
                float a = T(ix, iy), b = T(ix + 1, iy), c = T(ix, iy + 1), e = T(ix + 1, iy + 1);
                return (a + (b - a) * tx) + ((c + (e - c) * tx) - (a + (b - a) * tx)) * ty;
            }

            // 2. the carpet, per pixel: field + noise over a threshold, edge rim, shade, veins, wet speckle
            int W = w * px, H = h * px; var res = new Result { Px = new uint[W * H], W = W, H = H }; var cover = new float[W * H]; var dome = new float[W * H];   // cover = depth over the threshold (>0 = grown)
            float thr = 0.5f - 0.18f * p.Amount;
            for (int gy = 0; gy < H; gy++) for (int gx = 0; gx < W; gx++)
            {
                int t = (gy / px) * w + gx / px; if (solid[t] || !floor[t] || f[t] <= 0f && F(gx, gy) <= 0f) continue;
                float field = F(gx, gy), n = Fbm(gx, gy, 28, seed + 1);
                float v = field * 0.95f + (n - 0.5f) * 0.8f; float dep = v - thr; if (dep <= 0f) continue; cover[gy * W + gx] = dep;
            }
            Mat m = p.Look; var rnd = new Random(seed ^ 0x9e3b);
            // 3. decals (before shading, so veins and mounds sit in the same layer): candidates in row-major order, rules decide
            var lanes = new List<(float x, float y)>();   // door-to-centre lines (a door = a gap in the room's border walls)
            foreach (var r in p.Rooms)
            {
                float cx = (r.x0 + r.x1) / 2f, cy = (r.y0 + r.y1) / 2f;
                for (int x = r.x0; x <= r.x1; x++) foreach (int y in new[] { r.y0, r.y1 }) if (!S(x, y) && floor[y * w + x] && S(x - 1, y) && S(x + 1, y)) AddLane(lanes, x, y, cx, cy);
                for (int y = r.y0; y <= r.y1; y++) foreach (int x in new[] { r.x0, r.x1 }) if (!S(x, y) && floor[y * w + x] && S(x, y - 1) && S(x, y + 1)) AddLane(lanes, x, y, cx, cy);
            }
            bool OnLane(int x, int y) { foreach (var l in lanes) if (Math.Abs(l.x - x) < 1.5f && Math.Abs(l.y - y) < 1.5f) return true; return false; }
            var placed = new List<(int x, int y, float r)>();
            bool Free(int x, int y, float r) { foreach (var o in placed) { float dx = o.x - x, dy = o.y - y; if (dx * dx + dy * dy < (o.r + r) * (o.r + r)) return false; } return true; }
            bool Fits(int x, int y, int rad)   // every tile in the disc: grown floor, no prop, not a door/lane
            {
                for (int dy = -rad; dy <= rad; dy++) for (int dx = -rad; dx <= rad; dx++)
                {
                    if (dx * dx + dy * dy > rad * rad + 1) continue; int nx = x + dx, ny = y + dy;
                    if (S(nx, ny) || !floor[ny * w + nx] || !Bare(look[ny * w + nx]) || OnLane(nx, ny) || f[ny * w + nx] < 0.2f) return false;
                }
                return true;
            }
            var kinds = new[] { ("mound", 2, 0.5f, 0.03f), ("pustule", 1, 0.4f, 0.08f), ("tendril", 1, 0.25f, 0.05f) };   // kind, tile radius, min field, chance per candidate tile
            foreach (var (kind, rad, minF, chance) in kinds)
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    if (solid[y * w + x] || f[y * w + x] < minF || Hs(x, y, seed + (int)kind[0]) > chance * (kind == "tendril" ? 2f : 1f)) continue;
                    if (!Fits(x, y, kind == "tendril" ? 0 : rad) || !Free(x, y, kind == "tendril" ? 1.5f : rad + 0.7f)) continue;
                    placed.Add((x, y, kind == "tendril" ? 1.5f : rad + 0.7f)); res.Decals.Add((kind, x, y));
                    float cxp = x * px + px / 2f, cyp = y * px + px / 2f;
                    if (kind == "tendril")   // climbs outward along the falling field, wiggling
                    {
                        float ang = (float)(Hs(x, y, seed + 5) * Math.PI * 2), len = 5 + Hs(x, y, seed + 6) * 4; float tx = cxp, ty = cyp;
                        for (float s = 0; s < len * px; s += 1.5f)
                        {
                            ang += (Val(s, x * 7 + y, 10, seed + 7) - 0.5f) * 0.45f; tx += (float)Math.Cos(ang) * 1.5f; ty += (float)Math.Sin(ang) * 1.5f;
                            int tt = ((int)ty / px) * w + (int)tx / px; if ((int)tx < 0 || (int)ty < 0 || (int)tx >= W || (int)ty >= H || solid[tt] || !Bare(look[tt]) || !floor[tt]) break;
                            float rr = 2.6f * (1f - s / (len * px)) + 0.6f; for (int dy = -3; dy <= 3; dy++) for (int dx = -3; dx <= 3; dx++) if (dx * dx + dy * dy <= rr * rr) { float hv = 0.5f - 0.2f * (dx * dx + dy * dy) / (rr * rr + 1); Stamp(cover, W, H, (int)tx + dx, (int)ty + dy, hv); Stamp(dome, W, H, (int)tx + dx, (int)ty + dy, hv * 0.6f); }
                        }
                    }
                    else   // mound / pustule: a lumpy dome; rim handled by the shading below (depth falls to 0 at the edge)
                    {
                        float R = rad * px * (kind == "mound" ? 1.0f : 0.85f);
                        for (int dy = (int)-R - 3; dy <= R + 3; dy++) for (int dx = (int)-R - 3; dx <= R + 3; dx++)
                        {
                            float a = (float)Math.Atan2(dy, dx), lump = 1f + (Val(a * 6f + 20f, 0f, 4, seed + x * 3 + y) - 0.5f) * 0.45f, dist = (float)Math.Sqrt(dx * dx + dy * dy) / (R * lump);
                            if (dist < 1f) { float hv = 0.2f + (1f - dist * dist) * 0.8f; Stamp(cover, W, H, (int)cxp + dx, (int)cyp + dy, 0.6f + hv); Stamp(dome, W, H, (int)cxp + dx, (int)cyp + dy, hv); }
                        }
                    }
                }
            // 4. colour: depth picks Edge / Dark / Mid / Light, a ridged noise makes veins, rare wet glints; mounds add a highlight from the north-west
            for (int gy = 0; gy < H; gy++) for (int gx = 0; gx < W; gx++)
            {
                float dep = cover[gy * W + gx]; if (dep <= 0f) continue; int t = (gy / px) * w + gx / px; if (solid[t] || !floor[t]) continue;
                uint c; float dm = dome[gy * W + gx];
                if (dm > 0f)   // a raised decal: lit from the north-west, dark outline, a wet glint on the lit side
                {
                    float DAt(int xx, int yy) => xx < 0 || yy < 0 || xx >= W || yy >= H ? 0f : dome[yy * W + xx];
                    float gr = DAt(gx - 2, gy - 2) - DAt(gx + 2, gy + 2);   // positive = the NW neighbour is higher: this pixel is in shade
                    c = dm < 0.06f ? m.Edge : gr > 0.06f ? m.Dark : gr < -0.06f ? m.Light : m.Mid;
                    if (dm > 0.3f && gr < -0.12f && Hs(gx, gy, seed + 80) < 0.07f) c = m.Wet;
                    if (dm > 0.06f && Math.Abs(Fbm(gx, gy, 14, seed + 81) - 0.5f) < 0.02f) c = m.Vein;
                    res.Px[gy * W + gx] = 0xff000000u | c; continue;
                }
                float shade = Fbm(gx, gy, 9, seed + 40) * 0.5f + dep * 0.7f;
                if (dep < 0.05f) c = m.Edge;
                else if (dep < 0.11f) c = m.Dark;
                else c = shade < 0.62f ? m.Dark : shade < 0.95f ? m.Mid : m.Light;
                float ridge = Math.Abs(Fbm(gx, gy, 26, seed + 60) - 0.5f);
                if (dep > 0.12f && ridge < 0.014f) c = m.Vein;
                if (dep > 0.3f && Hs(gx / 2, gy / 2, seed + 70) < 0.012f) c = m.Wet;
                res.Px[gy * W + gx] = 0xff000000u | c;
            }
            return res;
        }
        static bool Bare(string l) => l == null || l == "grime" || l == "oil" || l == "papers" || l == "glass" || l == "bones" || l == "blood" || l == "splat" || l == "bloodtrail" || l == "litter" || l == "scorch" || l == "puddle";   // floor litter the growth may cover; anything else is a prop
        static void Stamp(float[] cover, int W, int H, int x, int y, float v) { if (x >= 0 && y >= 0 && x < W && y < H && cover[y * W + x] < v) cover[y * W + x] = v; }
        static void AddLane(List<(float, float)> l, int x, int y, float cx, float cy) { for (int s = 0; s <= 12; s++) l.Add((x + (cx - x) * s / 12f, y + (cy - y) * s / 12f)); }
    }
}
