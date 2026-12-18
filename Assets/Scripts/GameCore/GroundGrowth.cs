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
        public const int Frames = 8; public const float FrameTime = 0.15f;   // the loop: 8 shadings of the same carpet, 1.2 s round (Yan: 3 frames looked abrupt)
        public struct Mat { public bool Flat; public uint Edge, Dark, Mid, Light, Pale, Bruise, Vein, Wet; }   // 0xRRGGBB
        public static readonly Mat Flesh = new Mat { Edge = 0x200a0e, Dark = 0x33121a, Mid = 0x4a1a22, Light = 0x5e2830, Pale = 0x7a4448, Bruise = 0x2a1024, Vein = 0x1a070c, Wet = 0x9a6064 };
        public static readonly Mat Blood = new Mat { Flat = true, Edge = 0x2a0a0a, Dark = 0x3a0b0b, Mid = 0x501212, Light = 0x6a1a1a, Pale = 0xa03030, Bruise = 0x300a1a, Vein = 0x240606, Wet = 0xb04040 };
        public static readonly Mat Resin = new Mat { Edge = 0x2a1a08, Dark = 0x4a2e0e, Mid = 0x6e4a18, Light = 0x92681f, Pale = 0xc79a3a, Bruise = 0x3a2410, Vein = 0x1c1004, Wet = 0xe0b860 };   // 2026-12-17: the Orderly's hive (amber, not the Specimen's red flesh)
        public static readonly Mat Moss = new Mat { Edge = 0x101a0c, Dark = 0x1c2c14, Mid = 0x2c4220, Light = 0x41602c, Pale = 0x6a8a48, Bruise = 0x2a3418, Vein = 0x0c1408, Wet = 0x9ab87a };
        public static readonly Mat Rust = new Mat { Edge = 0x2e1a10, Dark = 0x4a2a18, Mid = 0x6b3b20, Light = 0x8a5230, Pale = 0xb27a48, Bruise = 0x3a2a30, Vein = 0x22120a, Wet = 0xb8763c };
        public static readonly Mat Ice = new Mat { Edge = 0x4a6a7a, Dark = 0x6f95a8, Mid = 0x93bccb, Light = 0xbfe0ea, Pale = 0xe8f6fa, Bruise = 0x5a7a9a, Vein = 0x3e5f70, Wet = 0xffffff };

        public class Profile
        {
            public string Zone; public (int x0, int y0, int x1, int y1)[] Rooms; public Mat Look = Flesh;
            public float Reach = 0f, Bias = 0f;              // Reach > 0 overrides the spread (tiles); Bias raises the threshold (patchier)
            public bool Decals = true, WallFeet = true;      // WallFeet false: only the SourceLooks feed it (local patches)
            public float Pick = 1f;                           // the share of source props that actually grow (by hash, so every peer picks the same)                        // false: just the carpet (rust, oil)
            public float Amount = 0.6f;                       // THE knob: 0 = a little at the walls, 1 = most of the room and the corridors round it
            public (float x, float y, float ang, float len)[] Strands;   // 2026-12-17 (Yan's sketch): tendrils that cross the room, each a wobbling path from a start tile (angle in radians, 0 = east, pi/2 = south) for len tiles, tapering; pure function like the rest
            public string[] SourceLooks = new string[0];      // props that also feed it (a tank)
        }
        // Pilot: the Specimen's rematch lab. Always on (not story-gated) so a client needs no extra flag.
        public static readonly Profile[] Profiles = { new Profile { Zone = "secret_lab_gamma", Rooms = new[] { (58, 30, 82, 46) }, Amount = 0.4f, SourceLooks = new[] { "tank" } },
            new Profile { Zone = "hospital_morgue", Look = Resin, Rooms = new[] { (154, 6, 184, 10), (154, 28, 184, 32) }, Amount = 0.5f,
                Strands = new[] { (158f, 9f, 1.95f, 30f), (163f, 9f, 1.6f, 30f), (171f, 9f, 1.25f, 32f), (174f, 9f, 1.9f, 28f), (180f, 9f, 1.65f, 30f), (183f, 9f, 1.45f, 27f) } } };   // 2026-12-17 (Yan: replace the sparse blood): the Orderly's hive, the Autopsy Theatre, grown over with flesh (the morgue's blood pools were only this profile before)
        public static Profile For(string zone) { foreach (var p in Profiles) if (p.Zone == zone) return p; return null; }

        public class Result { public uint[] Px; public int W, H; public float[] Field; public int Tiles; public Mat Look; public int[] AnimIdx; public uint[] AnimCol; public int RowLo, RowHi;   // pixels whose colour differs between frames: index (gy*W+gx), then 3 colours each
            /// <summary>Writes frame k into a layer the size of Px (only the animated pixels change).</summary>
            public void SetFrame(int k, uint[] layer) { for (int i = 0; i < AnimIdx.Length; i++) layer[AnimIdx[i]] = AnimCol[i * Frames + k]; } public List<(string kind, int x, int y)> Decals = new List<(string, int, int)>(); public uint Hash() { uint h = 2166136261; foreach (var v in Px) h = (h ^ v) * 16777619; return h; } }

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
            float reach = p.Reach > 0f ? p.Reach : 4f + 12f * p.Amount; var d = new float[w * h]; for (int i = 0; i < d.Length; i++) d[i] = float.MaxValue;
            bool InRoom(int x, int y) { if (p.Rooms == null) return true; foreach (var r in p.Rooms) if (x >= r.x0 && x <= r.x1 && y >= r.y0 && y <= r.y1) return true; return false; }
            bool S(int x, int y) => x < 0 || y < 0 || x >= w || y >= h || solid[y * w + x];
            var q = new Queue<int>();
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                if (solid[y * w + x] || !floor[y * w + x]) continue;
                bool src = p.WallFeet && InRoom(x, y) && (S(x + 1, y) || S(x - 1, y) || S(x, y + 1) || S(x, y - 1));
                if (!src && look[y * w + x] != null && Array.IndexOf(p.SourceLooks, look[y * w + x]) >= 0 && InRoom(x, y) && Hs(x, y, seed + 120) < p.Pick) src = true;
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
            if (p.Strands != null) for (int si = 0; si < p.Strands.Length; si++)   // tendrils: a path of tile-sized steps, the field peaks on it and fades 1.6 tiles away, thinner towards the tip
            {
                var st = p.Strands[si]; float sx = st.x, sy = st.y, a = st.ang;
                for (float u = 0f; u < st.len; u += 0.5f)
                {
                    a += (Val(sx * 0.9f, sy * 0.9f, 3, seed + 300 + si) - 0.5f) * 0.3f; sx += (float)Math.Cos(a) * 0.5f; sy += (float)Math.Sin(a) * 0.5f;
                    int cx = (int)Math.Floor(sx), cy = (int)Math.Floor(sy); if (cx < 0 || cy < 0 || cx >= w || cy >= h || solid[cy * w + cx]) break;
                    float peak = 1.1f - 0.15f * (u / st.len), rad = 1.5f - 0.35f * (u / st.len);
                    for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++)
                    {
                        int nx = cx + dx, ny = cy + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h || solid[ny * w + nx] || !floor[ny * w + nx]) continue;
                        float dd = (float)Math.Sqrt((nx + 0.5f - sx) * (nx + 0.5f - sx) + (ny + 0.5f - sy) * (ny + 0.5f - sy)); if (dd >= rad) continue;
                        float val = peak * (1f - dd / rad); if (val > f[ny * w + nx]) f[ny * w + nx] = val;
                    }
                }
            }
            float F(float gx, float gy)   // bilinear over tile centres
            {
                float fx = gx / px - 0.5f, fy = gy / px - 0.5f; int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy); float tx = fx - ix, ty = fy - iy;
                float T(int xx, int yy) => f[Math.Max(0, Math.Min(h - 1, yy)) * w + Math.Max(0, Math.Min(w - 1, xx))];
                float a = T(ix, iy), b = T(ix + 1, iy), c = T(ix, iy + 1), e = T(ix + 1, iy + 1);
                return (a + (b - a) * tx) + ((c + (e - c) * tx) - (a + (b - a) * tx)) * ty;
            }

            // 2. the carpet, per pixel: field + noise over a threshold, edge rim, shade, veins, wet speckle
            int W = w * px, H = h * px; var res = new Result { Px = new uint[W * H], W = W, H = H }; var cover = new float[W * H]; var dome = new float[W * H];   // cover = depth over the threshold (>0 = grown)
            float thr = 0.5f - 0.18f * p.Amount + p.Bias;
            for (int gy = 0; gy < H; gy++) for (int gx = 0; gx < W; gx++)
            {
                int t = (gy / px) * w + gx / px; if (solid[t] || !floor[t] || f[t] <= 0f && F(gx, gy) <= 0f) continue;
                float field = F(gx, gy), n = Fbm(gx, gy, 28, seed + 1);
                float v = field * 0.95f + (n - 0.5f) * 0.8f;
                if (p.Look.Flat) v += (Hs(gx, gy, seed + 141) - 0.5f) * 0.3f * (1f - Math.Min(1f, Math.Max(0f, v - thr) * 5f)) + (Val(gx * 0.35f, gy * 1.1f, 6, seed + 142) - 0.5f) * 0.35f;   // a spray: ragged speckled edge and streaks, not a solid blob float dep = v - thr; if (dep <= 0f) continue; cover[gy * W + gx] = dep;
                float dep = v - thr; if (dep <= 0f) continue; cover[gy * W + gx] = dep;
            }
            Mat m = p.Look; var anim = new List<int>(); var animC = new List<uint>();
            // 3. decals (before shading, so veins and mounds sit in the same layer): candidates in row-major order, rules decide
            var lanes = new List<(float x, float y)>();   // door-to-centre lines (a door = a gap in the room's border walls)
            if (p.Rooms != null) foreach (var r in p.Rooms)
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
            foreach (var (kind, rad, minF, chance) in p.Decals ? kinds : new (string, int, float, float)[0])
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
            // 4. thickness lip: 3 px of shaded underside below the carpet's south edge (3/4 view: the mass has height)
            var lip = new byte[W * H];
            for (int gy = 1; gy < H; gy++) for (int gx = 0; gx < W; gx++)
            {
                if (cover[gy * W + gx] > 0f) continue; int t = (gy / px) * w + gx / px; if (solid[t] || !floor[t]) continue;
                for (int j = 1; j <= 3 && gy - j >= 0; j++) if (cover[(gy - j) * W + gx] > 0f && dome[(gy - j) * W + gx] <= 0f) { lip[gy * W + gx] = (byte)j; break; }
            }
            // 5. colour, once per animation frame: the carpet's shape never changes, only its shading (a slow wave of brightness crawling out from the walls, pulsing veins, bubbles that swell, new glints)
            float Cov(int xx, int yy) => xx < 0 || yy < 0 || xx >= W || yy >= H ? 0f : cover[yy * W + xx];
            float DomeAt(int xx, int yy) => xx < 0 || yy < 0 || xx >= W || yy >= H ? 0f : dome[yy * W + xx];
            var cols = new uint[Frames];
            for (int gy = 0; gy < H; gy++) for (int gx = 0; gx < W; gx++)
            {
                int ix = gy * W + gx; float dep = cover[ix]; int t = (gy / px) * w + gx / px;
                if (dep <= 0f && (m.Flat || lip[ix] == 0) || solid[t] || !floor[t]) continue;
                float dm = dome[ix], fF = F(gx, gy), nn = Fbm(gx, gy, 40, seed + 90);
                float fib = Val(gx * 0.45f, gy * 1.3f, 5, seed + 91), n9 = Fbm(gx, gy, 9, seed + 40);
                float dith = (((gx & 1) + ((gy & 1) << 1)) * 0.25f - 0.375f) * 0.07f;
                float ridge = Math.Abs(Fbm(gx, gy, 26, seed + 60) - 0.5f), ridge2 = Math.Abs(Fbm(gx, gy, 12, seed + 62) - 0.5f);
                float lit = Cov(gx, gy - 2) <= 0f ? 1f : 0f;   // open ground to the north: this is a lit rim
                for (int k = 0; k < Frames; k++)
                {
                    float ph = k / (float)Frames, tw = 6.2832f; uint c;
                    float wave = (float)Math.Sin(tw * (fF * 5f - ph) + nn * 5f);
                    if (dep <= 0f) c = lip[ix] == 1 ? m.Dark : m.Edge;
                    else if (m.Flat)   // a liquid: a dark pooled core fading to a thin lighter rim, a glossy sheen on the north-west, a few lit flecks
                    {
                        float core = Math.Min(1f, dep * 3.2f), sheen = Val(gx * 0.8f, gy * 0.8f, 7, seed + 130);
                        c = core < 0.45f ? m.Mid : m.Dark;
                        if (core > 0.5f && sheen > 0.78f && Cov(gx - 2, gy - 2) > 0f) c = m.Light;   // the wet catching the light
                                                if (core > 0.5f && Hs(gx, gy, seed + 131) < 0.004f) c = m.Wet;
                    }
                    else if (dm > 0f)   // a raised decal: lit from the north-west, dark outline, wrinkle rings, a wet glint on the lit side
                    {
                        float gr = DomeAt(gx - 2, gy - 2) - DomeAt(gx + 2, gy + 2) + 0.04f * (float)Math.Sin(tw * ph);
                        float sh = 0.5f - gr * 3.5f + dith + (fib - 0.5f) * 0.12f;
                        c = dm < 0.06f ? m.Edge : sh < 0.3f ? m.Dark : sh < 0.55f ? m.Mid : sh < 0.8f ? m.Light : m.Pale;
                        if (dm > 0.3f && Math.Sin(dm * 28f + nn * 6f) > 0.9f) c = m.Dark;
                        if (dm > 0.3f && gr < -0.1f && Hs(gx, gy, seed + 80 + k) < 0.05f) c = m.Wet;
                        if (dm > 0.06f && Math.Abs(Fbm(gx, gy, 14, seed + 81) - 0.5f) < 0.018f) c = (float)Math.Sin(tw * (dm * 3f - ph)) > 0.6f ? m.Light : m.Vein;
                    }
                    else
                    {
                        float sh = fib * 0.30f + n9 * 0.30f + dep * 0.55f + 0.13f * wave + dith;
                        if (ridge < 0.03f) sh -= 0.12f;                      // the shade round a vein
                        c = dep < 0.05f ? m.Edge : sh < 0.50f ? m.Dark : sh < 0.72f ? m.Mid : sh < 0.95f ? m.Light : m.Pale;
                        if (dep < 0.11f && dep >= 0.05f) c = lit > 0f ? m.Light : m.Dark;   // rim: lit on the north side, shaded elsewhere
                        if (dep > 0.12f && Hs(gx / 5, gy / 5, seed + 95) < 0.06f && n9 > 0.55f) c = m.Bruise;   // bruised patches
                        if (dep > 0.12f && ridge < 0.012f) c = (float)Math.Sin(tw * (fF * 7f - ph)) > 0.55f ? m.Light : m.Vein;     // blood pumping along the veins
                        else if (dep > 0.2f && ridge2 < 0.007f) c = m.Vein;                                                         // fine capillaries
                        // bubbles: a 6 px cell may hold one that swells and shrinks with the phase
                        if (dep > 0.15f)
                        {
                            int cx6 = gx / 6, cy6 = gy / 6; float hb = Hs(cx6, cy6, seed + 96);
                            if (hb < 0.09f)
                            {
                                float bx = cx6 * 6 + 1.5f + Hs(cx6, cy6, seed + 97) * 3f, by = cy6 * 6 + 1.5f + Hs(cx6, cy6, seed + 98) * 3f;
                                float rr = 1.7f + 0.6f * (float)Math.Sin(tw * (ph + hb * 11f)), ddx = gx - bx, ddy = gy - by, dd = (float)Math.Sqrt(ddx * ddx + ddy * ddy);
                                if (dd < rr) c = dd < rr * 0.5f && ddx < 0.5f && ddy < 0.5f ? m.Wet : dd > rr - 0.9f ? m.Dark : m.Pale;
                            }
                        }
                        if (dep > 0.3f && Hs(gx, gy, seed + 70 + k) < 0.006f) c = m.Wet;   // a new glint every frame
                    }
                    cols[k] = 0xff000000u | c;
                }
                res.Px[ix] = cols[0];
                bool differs = false; for (int k = 1; k < Frames; k++) if (cols[k] != cols[0]) differs = true;
                if (differs) { anim.Add(ix); for (int k = 0; k < Frames; k++) animC.Add(cols[k]); }
            }
            res.Field = f; res.Tiles = w; res.Look = m;
            res.AnimIdx = anim.ToArray(); res.AnimCol = animC.ToArray();
            if (anim.Count > 0) { res.RowLo = anim[0] / W; res.RowHi = anim[anim.Count - 1] / W; }
            return res;
        }
        static bool Bare(string l) => l == null || l == "grime" || l == "oil" || l == "papers" || l == "glass" || l == "bones" || l == "blood" || l == "splat" || l == "bloodtrail" || l == "litter" || l == "scorch" || l == "puddle";   // floor litter the growth may cover; anything else is a prop
        /// <summary>One pixel of flesh creeping up a wall face from its foot, or 0 for bare wall. f = the field at the wall's foot (0..1), wx = world pixel x, hy = pixels above the foot, faceH = the face's height. Same palette and phase as the floor, so they pulse together.</summary>
        public static uint WallPx(Mat m, float f, int wx, int hy, int faceH, int seed, int k)
        {
            float ph = k / (float)Frames, tw = 6.2832f;
            float reach = faceH * Math.Min(0.7f, f * 0.8f) * (0.45f + 1.0f * Fbm(wx, 0, 9, seed + 110)) + (Val(wx, 0, 3, seed + 111) - 0.5f) * 5f;   // ragged top edge with drips
            if (hy >= reach) return 0;
            float left = reach - hy;
            if (left < 1.5f) return 0xff000000u | m.Edge;
            float fib = Val(wx * 0.5f, hy * 1.1f, 5, seed + 112), n9 = Fbm(wx, hy, 8, seed + 113);
            float dith = (((wx & 1) + ((hy & 1) << 1)) * 0.25f - 0.375f) * 0.07f;
            float sh = fib * 0.35f + n9 * 0.3f + Math.Min(left / faceH, 0.5f) * 0.5f + 0.12f * (float)Math.Sin(tw * (f * 5f - ph) + hy * 0.25f) + dith;
            uint c = left < 3.5f ? m.Dark : sh < 0.45f ? m.Dark : sh < 0.68f ? m.Mid : sh < 0.9f ? m.Light : m.Pale;
            if (Math.Abs(Fbm(wx, hy, 12, seed + 114) - 0.5f) < 0.02f && left > 4f) c = (float)Math.Sin(tw * (hy * 0.12f - ph)) > 0.5f ? m.Light : m.Vein;
            if (left > 6f && Hs(wx, hy, seed + 115 + k) < 0.006f) c = m.Wet;
            return 0xff000000u | c;
        }
        static void Stamp(float[] cover, int W, int H, int x, int y, float v) { if (x >= 0 && y >= 0 && x < W && y < H && cover[y * W + x] < v) cover[y * W + x] = v; }
        static void AddLane(List<(float, float)> l, int x, int y, float cx, float cy) { for (int s = 0; s <= 12; s++) l.Add((x + (cx - x) * s / 12f, y + (cy - y) * s / 12f)); }
    }
}
