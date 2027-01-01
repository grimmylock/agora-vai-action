// Batch 34: roofs. Every walled-in space gets a roof at wall height (lifted 18 px, flush with the wall
// caps), drawn over everything inside it. The roof comes off:
//   - completely while the player is inside that building;
//   - room by room from outside, for rooms the player can see into (through a door, a window, a
//     broken wall). Inner walls keep their strip of roof, which reads as the wall top.
// Buildings are found by a flood fill from the map edge that stops at walls and doors (like
// MapDresser.Indoors), split into connected rooms-groups. Pixels are generated here (tar roofs with a
// parapet shadow, moss and vents; corrugated tin for metal/plank/hull sheds).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public class RoofView
    {
        public const int Lift = 28;                       // wall face height in px of one storey (walls.py STOREY; Batch 106, was 18)
        public const int LiftTall = 40;                   // Batch 119: brick, plaster and concrete buildings are two storeys (walls.py STOREY2)
        public static readonly System.Collections.Generic.HashSet<string> TwoStorey = new System.Collections.Generic.HashSet<string> { "wall", "plaster", "concrete", "gothic" };
        static readonly HashSet<string> Built = new HashSet<string> { "wall", "plaster", "stucco", "slab", "brick", "concrete", "gothic", "plank", "driftwood", "metal", "hull", "window", "metaldoor" };
        static readonly HashSet<string> Tin = new HashSet<string> { "metal", "plank", "driftwood", "hull" };

        public enum Roof { Tar, Tin, Slab, Gable, Hip, Saw }
        public enum Cover { Tile, Slate, TinGreen, TinRed, TinBare, Felt , Gothic }

        public sealed class Building
        {
            public int Id, X0, Y0, X1, Y1;               // roof cell bounds (inclusive)
            public bool[] Cell;                          // roof over (x - X0, y - Y0)
            public bool TinRoof;
            // Batch 122 (Yan: "different roofs that fit each kind of building"): the roof's shape and covering, from the walls'
            // material and the building's size; Front is the side its main door is on (0 S, 1 E, 2 W, 3 N)
            public Roof Style; public Cover Mat; public string WallMat; public int Front; public bool RidgeNS;
            public int Lift = RoofView.Lift;             // Batch 119: the wall height its roof sits on
            public Color32[] Px, Base;                   // roof pixels (texture covers the bounds + 1 cell margin), Unity row order
            public int TW => (W + 2) * TerrainArt.Px;
            public int TH => (H + 2) * TerrainArt.Px;
            public bool[] Open;                          // cells being cut away (the target; Fade follows it)
            public bool[] Want; public float[] Fade;     // the picture's cut, Fine x Fine sight samples a cell: Fade 0 = roof, 1 = gone, eased toward Want over ~0.25 s by Animate
            public bool Moving;
            public bool Stale, Wanted; public float Drawn;   // waiting to be re-traced; has some cut; when the picture was last redrawn
            public int[] Room;                           // room index per cell (-1: a wall under the roof)
            public int Rooms;
            public SpriteRenderer Sr; public Texture2D Tex;
            public float Alpha = 1f;
            // a roof modelled in Blender (WorldArt.RoofPic): a picture of its own size, Dens px a map px, its top left at (OX, OY) map px; Dens 0 = painted here, over the bounds and a tile more
            public int Dens, OX, OY, PW, PH;
            public int W => X1 - X0 + 1;
            public int H => Y1 - Y0 + 1;
        }

        const int Fine = 4;
        const float SeeThrough = 0.3f;   // 2026-12-31 (Yan): seen from outside the cut roof stays this opaque, like a roof you stand behind; inside, the whole roof is off (Alpha 0)
        public static int[] IdMap { get; private set; }   // building id per cell (-1 = none); roof cells and the building's interior
        public static List<Building> Buildings { get; private set; } = new List<Building>();
        static int _w, _h;
        static RoofView _live;

        /// <summary>Is (x, y) under a roof that is currently drawn (not cut away / faded)?</summary>
        public static bool Covered(int x, int y)
        {
            if (_live == null || IdMap == null || x < 0 || y < 0 || x >= _w || y >= _h) return false;
            int id = IdMap[y * _w + x]; if (id < 0) return false;
            var b = Buildings[id];
            return b.Alpha > 0.5f && b.Cell[(y - b.Y0) * b.W + x - b.X0] && !b.Open[(y - b.Y0) * b.W + x - b.X0];
        }

        /// <summary>Is (x, y) inside a building (its rooms and inner walls, not its outer ones), whether or not the roof is drawn just now?</summary>
        public static bool Roofed(int x, int y) => IdMap != null && x >= 0 && y >= 0 && x < _w && y < _h && IdMap[y * _w + x] >= 0;

        /// <summary>Does the map pixel (px, py, y down) show the inside of a building (its floor, or the face of its back wall)? No weather there. A roof still drawn, or an outer wall standing in front, is out in the open.</summary>
        public static bool Dry(int px, int py)
        {
            const int P = TerrainArt.Px;
            if (IdMap == null || px < 0 || py < 0 || px / P >= _w) return false;
            int x = px / P;
            for (int y = System.Math.Min(_h - 1, (py + LiftTall) / P); y >= py / P; y--)   // south to north: the first roofed cell or outer wall that reaches this pixel is what you see
            {
                int id = IdMap[y * _w + x];
                if (id >= 0)
                {
                    var b = Buildings[id];
                    if (py < y * P - b.Lift) continue;
                    return !(b.Alpha > 0.05f);   // a see-through cut still has a roof: the rain lands on it
                }
                if (WallAt(x, y) && py >= y * P - (TwoStorey.Contains(TerrainMap.GetTile(x, y).Look ?? "") ? LiftTall : Lift)) return false;
            }
            return false;
        }

        static bool Floored(int x, int y) { var g = TerrainMap.GetTile(x, y).Ground; return GroundKinds.Indoor(g); }

        public static bool WallAt(int x, int y)
        {
            var t = TerrainMap.GetTile(x, y);
            if (t.Type == TileType.Door || t.Type == TileType.DoorOpen) return true;
            return t.Type == TileType.Solid && t.Look != null && Built.Contains(t.Look);
        }

        /// <summary>Finds the buildings of the current map and paints their roofs (no Unity objects: testable).</summary>
        static readonly (int, int)[] Dir4 = { (1, 0), (-1, 0), (0, 1), (0, -1) };   // 2026-12-22: was a new array per flood-fill step (garbage by the hundred MB)
        public static void Find() { var e = FindSteps(); while (e.MoveNext()) { } }

        /// <summary>Find, one building per step (the map load slices it, TacticalGridView.RebuildSteps).</summary>
        public static System.Collections.IEnumerator FindSteps()
        {
            _w = TerrainMap.Width; _h = TerrainMap.Height;
            int W = _w, H = _h;
            if (ZoneLayoutRecipes.IsInterior(TerrainMap.ZoneId) || TerrainMap.ZoneId == Tier7Story.Zone)
            {
                // underground there is no sky to roof over: a crypt or bunker is all "indoors" and must stay visible
                IdMap = new int[W * H]; for (int i = 0; i < IdMap.Length; i++) IdMap[i] = -1;
                Buildings = new List<Building>();
                yield break;
            }
            var outside = new bool[W * H]; var q = new Queue<int>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                    if ((x < 5 || y < 5 || x >= W - 5 || y >= H - 5) && !WallAt(x, y) && !Floored(x, y)) { outside[y * W + x] = true; q.Enqueue(y * W + x); }
            while (q.Count > 0)
            {
                int i = q.Dequeue(), x = i % W, y = i / W;
                foreach (var (dx, dy) in Dir4)
                {
                    int nx = x + dx, ny = y + dy, n = ny * W + nx;
                    if (nx < 0 || ny < 0 || nx >= W || ny >= H || outside[n] || WallAt(nx, ny)) continue;
                    outside[n] = true; q.Enqueue(n);
                }
            }
            // a roof cell: indoors, or a wall with indoors/walls all round (inner partitions); outer walls keep their caps
            bool Inside(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && !outside[y * W + x] && !WallAt(x, y);
            bool Roof(int x, int y)
            {
                if (x < 1 || y < 1 || x >= W - 1 || y >= H - 1 || outside[y * W + x]) return false;
                if (!WallAt(x, y)) return true;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (outside[(y + dy) * W + x + dx]) return false;
                return true;
            }
            IdMap = new int[W * H]; for (int i = 0; i < IdMap.Length; i++) IdMap[i] = -1;
            Buildings = new List<Building>();
            var cells = new List<int>(); var pending = new List<Building>();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (IdMap[y * W + x] >= 0 || !Roof(x, y)) continue;
                    int id = Buildings.Count; cells.Clear();
                    IdMap[y * W + x] = id; q.Enqueue(y * W + x);
                    int x0 = x, x1 = x, y0 = y, y1 = y;
                    while (q.Count > 0)
                    {
                        int i = q.Dequeue(), cx = i % W, cy = i / W; cells.Add(i);
                        x0 = System.Math.Min(x0, cx); x1 = System.Math.Max(x1, cx); y0 = System.Math.Min(y0, cy); y1 = System.Math.Max(y1, cy);
                        foreach (var (dx, dy) in Dir4)
                        {
                            int nx = cx + dx, ny = cy + dy;
                            if (nx < 0 || ny < 0 || nx >= W || ny >= H || IdMap[ny * W + nx] >= 0 || !Roof(nx, ny)) continue;
                            IdMap[ny * W + nx] = id; q.Enqueue(ny * W + nx);
                        }
                    }
                    var b = new Building { Id = id, X0 = x0, Y0 = y0, X1 = x1, Y1 = y1 };
                    b.Cell = new bool[b.W * b.H]; b.Open = new bool[b.W * b.H]; b.Want = new bool[b.W * b.H * Fine * Fine]; b.Fade = new float[b.Want.Length];
                    foreach (int i in cells) b.Cell[(i / W - y0) * b.W + i % W - x0] = true;
                    // rooms: the indoor cells split by walls and doors
                    b.Room = new int[b.W * b.H]; for (int k = 0; k < b.Room.Length; k++) b.Room[k] = -1;
                    var rq = new Queue<int>();
                    for (int k = 0; k < b.Room.Length; k++)
                    {
                        int kx = x0 + k % b.W, ky = y0 + k / b.W;
                        if (!b.Cell[k] || b.Room[k] >= 0 || WallAt(kx, ky)) continue;
                        b.Room[k] = b.Rooms; rq.Enqueue(k);
                        while (rq.Count > 0)
                        {
                            int c = rq.Dequeue(), cx = c % b.W, cy = c / b.W;
                            foreach (var (dx, dy) in Dir4)
                            {
                                int nx = cx + dx, ny = cy + dy, n = ny * b.W + nx;
                                if (nx < 0 || ny < 0 || nx >= b.W || ny >= b.H || !b.Cell[n] || b.Room[n] >= 0 || WallAt(x0 + nx, y0 + ny)) continue;
                                b.Room[n] = b.Rooms; rq.Enqueue(n);
                            }
                        }
                        b.Rooms++;
                    }
                    // roof material: the outer walls' (majority)
                    int tin = 0, other = 0, tall = 0;
                    var mats = new Dictionary<string, int>();
                    int[] doorsOn = new int[4]; int front = -1;
                    for (int yy = y0 - 1; yy <= y1 + 1; yy++)
                        for (int xx = x0 - 1; xx <= x1 + 1; xx++)
                        {
                            if (xx < 0 || yy < 0 || xx >= W || yy >= H || !WallAt(xx, yy)) continue;
                            var t = TerrainMap.GetTile(xx, yy);
                            if (t.Type == TileType.Door || t.Type == TileType.DoorOpen)
                            {
                                bool Out(int ax, int ay) => ax >= 0 && ay >= 0 && ax < W && ay < H && outside[ay * W + ax];
                                int side = Out(xx, yy + 1) ? 0 : Out(xx + 1, yy) ? 1 : Out(xx - 1, yy) ? 2 : Out(xx, yy - 1) ? 3 : -1;
                                if (side >= 0) { doorsOn[side]++; if (t.Look == "front") front = side; }
                                continue;
                            }
                            var l = t.Look; if (l == null) continue;
                            if (Tin.Contains(l)) tin++; else other++;
                            if (TwoStorey.Contains(l)) tall++;
                            if (l != "window") mats[l] = (mats.TryGetValue(l, out var n0) ? n0 : 0) + 1;
                        }
                    b.TinRoof = tin > other;
                    if (tall * 2 > tin + other) b.Lift = LiftTall;
                    if (front < 0) foreach (int sd in new[] { 0, 1, 2, 3 }) if (doorsOn[sd] > 0) { front = sd; break; }
                    b.Front = System.Math.Max(0, front);
                    string wm = null; int best = 0;
                    foreach (var kv in mats) if (kv.Value > best) { best = kv.Value; wm = kv.Key; }
                    b.WallMat = wm ?? "wall";
                    Choose(b, cells.Count == b.W * b.H);
                    pending.Add(b);   // painted below, all together on the thread pool (a big complex is a million pixels: one 1.8 s step on reactor_core)
                    Buildings.Add(b);
                    yield return null;
                }
            var paint = System.Threading.Tasks.Task.Run(() => System.Threading.Tasks.Parallel.ForEach(pending, Paint));   // Paint reads the map and writes only its own building's pixels, no Unity call
            WorldArt.TrackPaint(paint);
            while (!paint.IsCompleted) yield return null;
            paint.Wait();
        }

        static Color32 C(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
        static readonly Color32[] Tar = { C("2f2c2a"), C("3a3634"), C("45403c"), C("57524b") };
        static readonly Color32[] TinC = { C("3b4245"), C("525c5e"), C("6b7675"), C("88928d") };
        static readonly Color32[] Rust = { C("3a2219"), C("5e3524"), C("86502e") };
        static readonly Color32 Moss = C("2c3322"), Moss2 = C("363f27"), Vent = C("6b6a64"), VentTop = C("8c8a82"), VentDark = C("2a2a28");

        static float Hash(int x, int y, int k) => ZoneThemes.Hash01(x, y, 7919 * k + 17);
        static float Smooth(int x, int y, int cell, int k)
        {
            float fx = (float)x / cell, fy = (float)y / cell; int ix = Mathf.FloorToInt(fx), iy = Mathf.FloorToInt(fy);
            float tx = fx - ix, ty = fy - iy; tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
            float a = Hash(ix, iy, k), b = Hash(ix + 1, iy, k), c = Hash(ix, iy + 1, k), d = Hash(ix + 1, iy + 1, k);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
        }

        /// <summary>Batch 122: which roof a building gets. Huts and village houses are pitched (clay tile, wavy cement sheets,
        /// painted or rusty tin, roofing felt), as in the references (ArtSource/refs/bld_*); blocks keep concept A's flat tar
        /// roof with a parapet; factories and big brick halls a saw-tooth; small concrete boxes a bare slab. A pitched roof's
        /// ridge runs along the front (the main door's side), so a house facing east or west shows its gable end to the south.</summary>
        static void Choose(Building b, bool rect)
        {
            float h = Hash(b.X0, b.Y0, 60), h2 = Hash(b.Y0, b.X0, 61);
            int span = System.Math.Min(b.W, b.H);
            bool pitched = false;
            b.Style = b.TinRoof ? Roof.Tin : Roof.Tar;
            switch (b.WallMat)
            {
                case "plank": case "driftwood":
                    if (span <= 10) { pitched = true; b.Mat = h < 0.45f ? Cover.Felt : h < 0.8f ? Cover.TinBare : Cover.TinRed; }
                    break;
                case "metal": case "hull":
                    if (span <= 8 && h < 0.5f) { pitched = true; b.Mat = Cover.TinBare; }
                    else if (span > 12 && h < 0.6f) b.Style = Roof.Saw;              // a workshop hall
                    break;
                case "brick": case "wall":
                    if (span <= 10) { pitched = true; b.Mat = h < 0.55f ? Cover.Tile : Cover.Slate; }
                    else if (span <= 16) { pitched = true; b.Mat = h < 0.4f ? Cover.Slate : h < 0.7f ? Cover.TinRed : Cover.TinBare; }
                    else b.Style = h < 0.55f ? Roof.Saw : Roof.Tar;
                    break;
                case "stucco": b.Style = Roof.Slab; break;   // 2026-11-26: a flat roof (the gas station)
                case "plaster":
                    if (span <= 10) { pitched = true; b.Mat = h < 0.35f ? Cover.TinGreen : h < 0.6f ? Cover.TinRed : Cover.Slate; }
                    break;
                case "gothic": pitched = true; b.Mat = Cover.Gothic; if (span <= 8) { b.Style = Roof.Hip; b.RidgeNS = b.Front == 1 || b.Front == 2; return; } break;   // 2026-11-20: the cathedral: a slate gable over dark stone; a small square tower gets a hip (pyramid) roof
                case "concrete": case "slab":
                    if (span <= 8 && b.W * b.H <= 72) b.Style = Roof.Slab;
                    else if (span >= 10 && b.W * b.H >= 150 && h < 0.4f) b.Style = Roof.Saw;   // a factory hall
                    break;
            }
            if (!pitched) return;
            b.Style = rect ? Roof.Gable : Roof.Hip;
            b.RidgeNS = b.Front == 1 || b.Front == 2;
            if (b.RidgeNS ? b.W > 14 : b.H > 14) b.RidgeNS = !b.RidgeNS;   // never a span past ~14 tiles: turn it along the long side
            if (h2 < 0.08f) b.Style = Roof.Hip;                            // the odd hip roof on a plain box
        }

        static readonly Dictionary<Cover, Color32[]> CoverPal = new Dictionary<Cover, Color32[]>
        {
            [Cover.Tile] = new[] { C("4a281f"), C("67372a"), C("7e4433"), C("94553f") },
            [Cover.Slate] = new[] { C("4f514c"), C("666862"), C("7b7d76"), C("8f9088") },
            [Cover.Gothic] = new[] { C("182224"), C("233134"), C("30434a"), C("40585f") },        // 2026-11-20: the cathedral's dark patina slate
            [Cover.TinGreen] = new[] { C("2f3a2c"), C("3e4c3a"), C("4e5f48"), C("617359") },
            [Cover.TinRed] = new[] { C("3e2520"), C("55322a"), C("6a4033"), C("7d4e3e") },
            [Cover.TinBare] = new[] { C("3b4245"), C("525c5e"), C("6b7675"), C("88928d") },
            [Cover.Felt] = new[] { C("312d2a"), C("403b37"), C("4e4842"), C("625b53") },
        };
        static readonly Color32 Lichen = C("7d7a52"), Batten = C("2a1d17"), Board = C("5e4a38"), Glass = C("2b3539"), Glass2 = C("3f4c51");
        static Color32 Mul(Color32 c, float k) => new Color32((byte)Mathf.Clamp(c.r * k, 0, 255), (byte)Mathf.Clamp(c.g * k, 0, 255), (byte)Mathf.Clamp(c.b * k, 0, 255), 255);

        /// <summary>The gable end's wall (a house turned east or west shows it to the south): the walls' material, in px.</summary>
        static Color32 GableWall(string mat, int wx, int wy)
        {
            switch (mat)
            {
                case "plank": case "driftwood": return wx % 4 == 0 ? C("3f3126") : Hash(wx, 0, 70) < 0.5f ? C("5f4a37") : C("6a523d");
                case "plaster": return Hash(wx, wy, 71) < 0.15f ? C("837c6c") : C("9a9282");
                case "brick": return Hash(wx, wy, 73) < 0.5f ? C("7e4433") : C("8a4c38");
                case "stucco": return Hash(wx, wy, 71) < 0.15f ? C("b9b19a") : C("d2cab4");
                case "gothic": return Hash(wx, wy, 72) < 0.2f ? C("3a3e46") : C("4a4f58");
                case "concrete": case "slab": case "metal": case "hull": return Hash(wx, wy, 72) < 0.2f ? C("6a6c66") : C("7d7f78");
                default:
                    bool mortar = wy % 3 == 0 || (wx + (wy / 3 % 2) * 3) % 6 == 0;
                    return mortar ? C("6e5f52") : Hash(wx / 6, wy / 3, 73) < 0.5f ? C("7e4433") : C("8a4c38");
            }
        }

        /// <summary>On a converted map (WorldArt.Over.cs) a painted roof takes the shared look's tones: darker, less colour, and worn in small squares like everything round it.</summary>
        static void Tone(Building b)
        {
            if (!WorldArt.OpenLook) return; int w = b.TW;
            for (int i = 0; i < b.Px.Length; i++)
            {
                var c = b.Px[i]; if (c.a == 0) continue; int x = i % w, y = i / w; float g = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f, wear = Smooth(x + b.X0 * 16, y + b.Y0 * 16, 7, 83) * 0.7f + Hash((x + b.X0 * 16) >> 1, (y + b.Y0 * 16) >> 1, 84) * 0.3f, k = wear < 0.3f ? 0.54f : wear > 0.72f ? 0.80f : 0.67f;
                b.Px[i] = new Color32((byte)((g + (c.r - g) * 0.8f) * k), (byte)((g + (c.g - g) * 0.8f) * k), (byte)((g + (c.b - g) * 0.8f) * k), c.a);
            }
        }

        static void Paint(Building b)
        {
            if (WorldArt.RoofPic(b.X0 - 1, b.Y0 - 1, b.W + 2, b.H + 2) is WorldArt.Spr pic)
            {
                b.Dens = pic.S; b.PW = pic.W; b.PH = pic.H; b.OX = (b.X0 - 1) * TerrainArt.Px - pic.PvX / pic.S; b.OY = (b.Y0 - 1) * TerrainArt.Px - pic.PvY / pic.S;
                b.Px = WorldArt.RoofPixels(pic); b.Base = (Color32[])b.Px.Clone(); return;
            }
            if (b.Style == Roof.Gable || b.Style == Roof.Hip || b.Style == Roof.Saw || b.Style == Roof.Slab) { PaintShaped(b); return; }
            int P = TerrainArt.Px, pw = b.TW, ph = b.TH;
            b.Px = new Color32[pw * ph];
            bool RoofCell(int cx, int cy) { cx -= 1; cy -= 1; return cx >= 0 && cy >= 0 && cx < b.W && cy < b.H && b.Cell[cy * b.W + cx]; }
            // texture px (gx, gy) -> on the roof? Roof cells, plus up to 4 px into a wall cell next to one (under the thin cap)
            bool In(int gx, int gy)
            {
                if (gx < 0 || gy < 0 || gx >= pw || gy >= ph) return false;
                int cx = gx / P, cy = gy / P;
                if (RoofCell(cx, cy)) return true;
                if (!WallAt(b.X0 - 1 + cx, b.Y0 - 1 + cy)) return false;
                int lx = gx % P, ly = gy % P;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if ((dx == 0 && dy == 0) || !RoofCell(cx + dx, cy + dy)) continue;
                        int ex = dx < 0 ? lx : dx > 0 ? P - 1 - lx : 0, ey = dy < 0 ? ly : dy > 0 ? P - 1 - ly : 0;
                        if (ex < 4 && ey < 4) return true;
                    }
                return false;
            }
            for (int py = 0; py < ph; py++)
                for (int pxl = 0; pxl < pw; pxl++)
                {
                    if (!In(pxl, py)) continue;
                    int wx = (b.X0 - 1) * P + pxl, wy = (b.Y0 - 1) * P + py;          // world px: stable patterns across rebuilds
                    Color32 c;
                    if (b.TinRoof)
                    {
                        c = TinC[1 + (wx % 4 == 0 ? 1 : 0) + (wx % 4 == 1 ? 1 : 0)];
                        if (Smooth(wx, wy, 9, 3) > 0.68f && Hash(wx, wy, 4) < 0.7f) c = Rust[(int)(Hash(wx, wy, 5) * 3)];
                    }
                    else
                    {
                        float v = Hash(wx, wy, 1);
                        c = v < 0.05f ? Tar[3] : v < 0.3f ? Tar[1] : Tar[2];
                        float tone = Smooth(wx, wy, 40, 8) - 0.5f;                                     // patched, re-tarred areas
                        c = new Color32((byte)Mathf.Clamp(c.r * (1f + tone * 0.25f), 0, 255), (byte)Mathf.Clamp(c.g * (1f + tone * 0.25f), 0, 255), (byte)Mathf.Clamp(c.b * (1f + tone * 0.25f), 0, 255), 255);
                        float m = Smooth(wx, wy, 14, 2);
                        if (m > 0.72f && Hash(wx, wy, 6) < (m - 0.72f) * 5f) c = Hash(wx, wy, 7) < 0.5f ? Moss : Moss2;   // moss where water stands
                    }
                    // parapet shadow on the inner top/left edges, lip on the outer edges
                    bool edgeN = !In(pxl, py - 1), edgeW = !In(pxl - 1, py), edgeS = !In(pxl, py + 1), edgeE = !In(pxl + 1, py);
                    if (!b.TinRoof && (!In(pxl, py - 2) || !In(pxl - 2, py))) c = Tar[0];
                    if (edgeN || edgeW || edgeS || edgeE) c = new Color32((byte)(c.r * 0.55f), (byte)(c.g * 0.55f), (byte)(c.b * 0.55f), 255);
                    b.Px[(ph - 1 - py) * pw + pxl] = c;
                }
            // a few vents / boxes on bigger flat roofs
            if (!b.TinRoof)
                for (int k = 0; k < b.W * b.H / 40; k++)
                {
                    int vx = (int)(Hash(b.X0, b.Y0, 20 + k) * (pw - 10)) + 2, vy = (int)(Hash(b.Y0, b.X0, 40 + k) * (ph - 10)) + 2;
                    bool ok = true;
                    for (int y = vy - 1; y < vy + 8 && ok; y++) for (int x = vx - 1; x < vx + 8; x++) if (!In(x, y)) { ok = false; break; }
                    if (!ok) continue;
                    for (int y = 0; y < 7; y++)
                        for (int x = 0; x < 7; x++)
                        {
                            var c = y < 2 ? VentTop : x == 0 || x == 6 || y == 6 ? VentDark : Vent;
                            if (y >= 2 && y <= 4 && x >= 2 && x <= 4) c = VentDark;
                            b.Px[(ph - 1 - (vy + y)) * pw + vx + x] = c;
                        }
                    for (int x = 1; x < 8; x++) { int sy = vy + 7; if (In(vx + x, sy)) { int i = (ph - 1 - sy) * pw + vx + x; b.Px[i] = Tar[0]; } }   // its shadow
                }
            Tone(b); b.Base = (Color32[])b.Px.Clone();
        }

        /// <summary>Batch 122: pitched, saw-tooth and slab roofs. Each roof pixel finds how far the roof's edge is up, down, left
        /// and right of it; that picks its slope (which way it faces, so its light) and how far up the slope it is (the courses
        /// of tiles or sheets run parallel to the eaves).</summary>
        static void PaintShaped(Building b)
        {
            int P = TerrainArt.Px, pw = b.TW, ph = b.TH;
            b.Px = new Color32[pw * ph];
            bool RoofCell(int cx, int cy) { cx -= 1; cy -= 1; return cx >= 0 && cy >= 0 && cx < b.W && cy < b.H && b.Cell[cy * b.W + cx]; }
            var inn = new bool[pw * ph];
            for (int gy = 0; gy < ph; gy++)
                for (int gx = 0; gx < pw; gx++)
                {
                    int cx = gx / P, cy = gy / P;
                    bool on = RoofCell(cx, cy);
                    if (!on && WallAt(b.X0 - 1 + cx, b.Y0 - 1 + cy))
                    {
                        int lx = gx % P, ly = gy % P;
                        for (int dy = -1; dy <= 1 && !on; dy++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                if ((dx == 0 && dy == 0) || !RoofCell(cx + dx, cy + dy)) continue;
                                int ex = dx < 0 ? lx : dx > 0 ? P - 1 - lx : 0, ey = dy < 0 ? ly : dy > 0 ? P - 1 - ly : 0;
                                if (ex < 4 && ey < 4) { on = true; break; }
                            }
                    }
                    inn[gy * pw + gx] = on;
                }
            bool In(int x, int y) => x >= 0 && y >= 0 && x < pw && y < ph && inn[y * pw + x];
            int[] dN = new int[pw * ph], dS = new int[pw * ph], dW = new int[pw * ph], dE = new int[pw * ph];
            for (int x = 0; x < pw; x++)
            {
                for (int y = 0; y < ph; y++) dN[y * pw + x] = In(x, y) ? (y > 0 ? dN[(y - 1) * pw + x] : 0) + 1 : 0;
                for (int y = ph - 1; y >= 0; y--) dS[y * pw + x] = In(x, y) ? (y < ph - 1 ? dS[(y + 1) * pw + x] : 0) + 1 : 0;
            }
            for (int y = 0; y < ph; y++)
            {
                for (int x = 0; x < pw; x++) dW[y * pw + x] = In(x, y) ? (x > 0 ? dW[y * pw + x - 1] : 0) + 1 : 0;
                for (int x = pw - 1; x >= 0; x--) dE[y * pw + x] = In(x, y) ? (x < pw - 1 ? dE[y * pw + x + 1] : 0) + 1 : 0;
            }
            // which slope (0 N, 1 S, 2 W, 3 E) and the distance up it from its eave; the south slope is the bigger one (seen from the south)
            int Face(int i)
            {
                switch (b.Style)
                {
                    case Roof.Gable: return b.RidgeNS ? (dW[i] <= dE[i] ? 2 : 3) : (dN[i] * 0.58f < dS[i] * 0.42f ? 0 : 1);
                    case Roof.Hip:
                        float n = dN[i] / 0.42f, so = dS[i] / 0.58f, w = dW[i] / 0.5f, e = dE[i] / 0.5f, m = Mathf.Min(Mathf.Min(n, so), Mathf.Min(w, e));
                        return m == so ? 1 : m == n ? 0 : m == w ? 2 : 3;
                    default: return 1;
                }
            }
            int Up(int i, int f) => f == 0 ? dN[i] : f == 1 ? dS[i] : f == 2 ? dW[i] : dE[i];
            float[] Lit = { 1.3f, 0.9f, 1.12f, 0.78f };
            var pal = CoverPal.TryGetValue(b.Mat, out var cp) ? cp : CoverPal[Cover.Slate];
            Color32[] Concrete = { C("4f514a"), C("62645c"), C("74766d"), C("878980") };
            var face = new int[pw * ph];
            for (int i = 0; i < face.Length; i++) face[i] = inn[i] ? Face(i) : -1;

            for (int py = 0; py < ph; py++)
                for (int pxl = 0; pxl < pw; pxl++)
                {
                    int i = py * pw + pxl;
                    if (!inn[i]) continue;
                    int wx = (b.X0 - 1) * P + pxl, wy = (b.Y0 - 1) * P + py;
                    Color32 c;
                    bool edge = !In(pxl, py - 1) || !In(pxl - 1, py) || !In(pxl, py + 1) || !In(pxl + 1, py);
                    if (b.Style == Roof.Slab)
                    {
                        float v = Hash(wx, wy, 80);
                        c = v < 0.08f ? Concrete[0] : v < 0.5f ? Concrete[1] : Concrete[2];
                        float st = Smooth(wx, wy, 18, 81);
                        if (st > 0.66f) c = Mul(c, 0.86f);                                                      // rain stains
                        if (Smooth(wx, wy, 11, 82) > 0.74f && Hash(wx, wy, 83) < 0.55f) c = Hash(wx, wy, 84) < 0.5f ? Moss : Moss2;
                        int rim = Mathf.Min(Mathf.Min(dN[i], dS[i]), Mathf.Min(dW[i], dE[i]));
                        if (rim == 2) c = Concrete[3];                                                          // the slab's lip
                        if (edge) c = Mul(c, 0.55f);
                        b.Px[(ph - 1 - py) * pw + pxl] = c;
                        continue;
                    }
                    if (b.Style == Roof.Saw)
                    {
                        const int T = 40;
                        int t = (dN[i] - 1) % T;
                        if (t < 7)
                        {   // the north light: a strip of glazing, steel glazing bars, the odd pane gone
                            c = t == 0 || wx % 6 == 0 ? Vent : (Hash(wx / 6, wy / 7, 85) < 0.15f ? VentDark : t < 3 ? Glass2 : Glass);
                        }
                        else
                        {
                            int a = wx % 3;
                            c = a == 0 ? TinC[3] : a == 1 ? TinC[2] : TinC[1];
                            if (Smooth(wx, wy, 9, 86) > 0.68f && Hash(wx, wy, 87) < 0.7f) c = Rust[(int)(Hash(wx, wy, 88) * 3)];
                            c = Mul(c, 1.1f - 0.25f * (t - 7) / (T - 8f));
                            if (t >= T - 2) c = Tar[0];                                                           // the valley gutter
                        }
                        if (edge) c = Mul(c, 0.55f);
                        b.Px[(ph - 1 - py) * pw + pxl] = c;
                        continue;
                    }
                    int f = face[i], d = Up(i, f) - 1, along = f < 2 ? wx : wy;
                    switch (b.Mat)
                    {
                        case Cover.Tile:
                        {
                            int course = d / 3, r = d % 3, tile = (along + (course % 2) * 2) / 4;
                            c = r == 0 ? pal[1] : r == 2 && Hash(tile, course, 90) < 0.5f ? pal[3] : pal[2];
                            if ((along + (course % 2) * 2) % 4 == 0) c = pal[1];
                            if (Hash(tile, course + wy / 97, 91) < 0.15f) c = Mul(c, 0.88f);
                            if (Smooth(wx, wy, 11, 92) > 0.8f && Hash(tile, course, 93) < 0.7f) c = r == 0 ? Mul(Batten, 1.3f) : Batten;   // tiles gone: the battens
                            break;
                        }
                        case Cover.Slate:
                        {
                            int a = along % 4;
                            c = a == 0 ? pal[3] : a == 2 ? pal[1] : pal[2];
                            if (d % 12 == 0) c = pal[0];                                                        // the sheets overlap
                            if (Smooth(wx, wy, 7, 94) > 0.6f && Hash(wx, wy, 95) < 0.18f) c = Lichen;
                            if (Smooth(wx, wy, 13, 96) > 0.82f) c = Batten;                                      // a broken sheet
                            break;
                        }
                        case Cover.Felt:
                        {
                            int r = d % 6;
                            c = r == 0 ? pal[3] : r == 1 ? pal[0] : Hash(wx, wy, 97) < 0.3f ? pal[1] : pal[2];
                            if (Smooth(wx, wy, 10, 98) > 0.76f) c = along % 5 == 0 ? Batten : Board;             // torn off: the boards
                            break;
                        }
                        default:
                        {   // corrugated tin: ribs running down the slope, sheet joints, rust
                            int a = along % 3;
                            c = a == 0 ? pal[3] : a == 1 ? pal[2] : pal[1];
                            if (d % 24 == 0) c = pal[0];
                            if (Smooth(wx, wy, 9, 99) > (b.Mat == Cover.TinBare ? 0.62f : 0.72f) && Hash(wx, wy, 100) < 0.7f) c = Rust[(int)(Hash(wx, wy, 101) * 3)];
                            break;
                        }
                    }
                    if (Smooth(wx, wy, 14, 102) > 0.75f && d < 10 && Hash(wx, wy, 103) < 0.5f) c = Hash(wx, wy, 104) < 0.5f ? Moss : Moss2;   // moss along the eaves
                    c = Mul(c, Lit[f]);
                    // the ridge and hips: where two slopes meet, a lighter cap
                    bool ridge = false;
                    foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1), (2, 0), (-2, 0), (0, 2), (0, -2) })
                        if (In(pxl + dx, py + dy) && face[(py + dy) * pw + pxl + dx] != f) ridge = true;
                    if (ridge) c = Mul(pal[3], f == 0 || f == 2 ? 1.2f : 1.0f);   // a 2-3 px cap, its lit side brighter
                    if (d == 1) c = Mul(c, 0.8f);                                                               // the drip edge
                    // a roof turned north-south shows its gable end to the south: the wall rises above the eaves into a triangle
                    if (b.Style == Roof.Gable && b.RidgeNS)
                    {
                        int span = dW[i] + dE[i];
                        float g = 1f - Mathf.Abs(dW[i] - dE[i]) / (float)span, G = Mathf.Min(18f, span * 0.45f);
                        if (dS[i] <= G * g)
                        {
                            c = Mul(GableWall(b.WallMat, wx, wy), 0.95f);
                            if (G >= 10 && Mathf.Abs(dW[i] - dE[i]) <= 2 && dS[i] >= 3 && dS[i] <= 6) c = C("2a2522");   // the loft vent
                            if (dS[i] > G * g - 1.5f) c = C("2f2722");                                            // the barge board
                        }
                    }
                    if (edge) c = Mul(c, 0.55f);
                    b.Px[(ph - 1 - py) * pw + pxl] = c;
                }
            Tone(b); b.Base = (Color32[])b.Px.Clone();
        }

        // ------------------------------------------------------------------ view
        readonly Transform _root;
        int _seenVersion = -1, _lastInside = -2, _next;
        const float Redraw = 0.05f; const double FrameShareMs = 1.5;
        readonly System.Diagnostics.Stopwatch _budget = new System.Diagnostics.Stopwatch();

        public RoofView(Transform root, bool build = true)
        {
            _root = root; _live = this;
            if (build) { Find(); var e = Build(); while (e.MoveNext()) { } }
        }

        /// <summary>The roofs' textures and sprites, one building per step (the caller yields between steps when it has used its frame's time). 2026-12-22: FullRect, no mesh tracing.</summary>
        public System.Collections.IEnumerator Build()
        {
            int P = TerrainArt.Px; var root = _root; float t0 = Time.realtimeSinceStartup;
            foreach (var b in Buildings)
            {
                int tw = b.Dens > 0 ? b.PW : b.TW, th = b.Dens > 0 ? b.PH : b.TH;
                b.Tex = new Texture2D(tw, th, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                b.Tex.SetPixels32(b.Px); b.Tex.Apply();
                var go = new GameObject($"Roof{b.Id}");
                go.transform.SetParent(root, false);
                go.transform.position = b.Dens > 0 ? new Vector3(b.OX / (float)P, -b.OY / (float)P, 0f) : new Vector3(b.X0 - 1, -(b.Y0 - 1) + b.Lift / (float)P, 0f);       // top-left (margin cell), lifted to wall height
                b.Sr = go.AddComponent<SpriteRenderer>();
                b.Sr.sprite = Sprite.Create(b.Tex, new Rect(0, 0, tw, th), new Vector2(0f, 1f), P * System.Math.Max(1, b.Dens), 0, SpriteMeshType.FullRect);
                // just under the building's south wall: over everything inside, under everything in front of it
                b.Sr.sortingOrder = SortOf(b);
                if (Time.realtimeSinceStartup - t0 > 0.03f) { yield return null; t0 = Time.realtimeSinceStartup; }
            }
        }

        /// <summary>The building over (x, y) is gone (a watchtower crumbled): its roof stops being drawn for good.</summary>
        public static void Drop(int x, int y)
        {
            if (IdMap == null || x < 0 || y < 0 || x >= _w || y >= _h) return;
            int id = IdMap[y * _w + x]; if (id < 0 || id >= Buildings.Count) return;
            var b = Buildings[id];
            for (int i = 0; i < b.Cell.Length; i++) if (b.Cell[i]) IdMap[(b.Y0 + i / b.W) * _w + b.X0 + i % b.W] = -1;
            b.Cell = new bool[b.Cell.Length]; b.Alpha = 0f;
            if (b.Sr != null) b.Sr.enabled = false;
        }

        /// <summary>Is any living player north of this building, under the screen area its lifted roof covers (so the roof is drawn over them)?</summary>
        static bool Behind(Building b)
        {
            float top = b.Y0 - 1 - b.Lift / (float)TerrainArt.Px, bottom = top + b.H + 2;       // the roof's rows on screen, in tiles (y down)
            foreach (var u in Player.All)
            {
                if (!u.IsAlive() || u.X < b.X0 - 1 || u.X > b.X1 + 1 || u.Y > b.Y1) continue;   // in front of (or level with) the south wall: drawn over the roof already
                float feet = u.Y + 0.9f, head = feet - 1.6f;
                if (feet > top && head < bottom) return true;
            }
            return false;
        }

        /// <summary>Per frame: fade the roof the player is under; cut away what the player can see into.</summary>
        public void Tick(Player p)
        {
            if (p == null || IdMap == null) return;
            int inside = p.X >= 0 && p.Y >= 0 && p.X < _w && p.Y < _h ? IdMap[p.Y * _w + p.X] : -1;
            foreach (var b in Buildings)
            {
                float target = b.Id == inside ? 0f : Behind(b) ? 0.3f : 1f;   // 2026-11-18 (Yan: "these walls block vision completely ... when you're behind a building"): a roof drawn over a player standing behind its building goes see-through
                if (b.Alpha != target) { b.Alpha = Mathf.MoveTowards(b.Alpha, target, Time.deltaTime * 4f); b.Sr.color = new Color(1f, 1f, 1f, b.Alpha); }
            }
            if (Vision.Moves != _seenVersion || inside != _lastInside)   // Moves, not Version: turning the aim must not re-trace the roofs
            {
                _seenVersion = Vision.Moves; _lastInside = inside;
                foreach (var b in Buildings) b.Stale = true;
            }
            // 2026-12-31 (Unity check: all the roofs re-traced and redrawn in one frame took 10-16 ms): a few buildings a frame, round and round, until the frame's share is spent
            _budget.Restart();
            for (int n = Buildings.Count; n > 0 && _budget.Elapsed.TotalMilliseconds < FrameShareMs; n--)
            {
                _next = (_next + 1) % Buildings.Count; var b = Buildings[_next];
                if (b.Id == inside) continue;   // its roof is off altogether
                if (b.Stale) { b.Stale = false; if (Cut(b) && !b.Moving) { b.Moving = true; b.Drawn = Time.time - Redraw; } }
                if (b.Moving && Time.time - b.Drawn >= Redraw)
                {
                    if (Animate(b, Time.time - b.Drawn)) { b.Tex.SetPixels32(b.Px); b.Tex.Apply(); }
                    b.Drawn = Time.time;
                }
            }
        }

        /// <summary>Eases the cut toward its target (the roof fades out or back in); true if any pixel changed.</summary>
        public static bool Animate(Building b, float dt)
        {
            int P = TerrainArt.Px, pw = b.TW, ph = b.TH, fw = b.W * Fine; bool any = false, left = false; float step = dt * 4f, blend = 1f;
            if (_dirty.Length < b.W * b.H) _dirty = new bool[b.W * b.H]; else System.Array.Clear(_dirty, 0, b.W * b.H);
            var dirty = _dirty;
            for (int k = 0; k < b.Fade.Length; k++)
            {
                float t = b.Want[k] ? 1f : 0f;
                if (b.Fade[k] == t) continue;
                b.Fade[k] = Mathf.MoveTowards(b.Fade[k], t, step); any = true; if (b.Fade[k] != t) left = true;
                int sx = k % fw, sy = k / fw;   // a sample by a tile's side also blends into the next tile
                int x0 = System.Math.Max(0, (sx - 2) / Fine), x1 = System.Math.Min(b.W - 1, (sx + 2) / Fine), y0 = System.Math.Max(0, (sy - 2) / Fine), y1 = System.Math.Min(b.H - 1, (sy + 2) / Fine);
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) dirty[y * b.W + x] = true;
            }
            for (int y = b.Y0; y <= b.Y1; y++)
                for (int x = b.X0; x <= b.X1; x++)
                {
                    int i = (y - b.Y0) * b.W + x - b.X0;
                    if (!dirty[i] || !b.Cell[i]) continue;
                    float flat = Flat(b, x - b.X0, y - b.Y0);   // most cells are wholly roof or wholly cut: no blending there
                    if (b.Dens > 0)
                    {   // a pitched roof: the part that hides this floor tile on the screen (a border tile also has the overhang beside it)
                        if (flat < 1f && (x == b.X0 || x == b.X1 || y == b.Y0 || y == b.Y1)) flat = -1f;   // the overhang past the last tile has no sample: it stays roof, so blend pixel by pixel
                        int S = b.Dens, l = x == b.X0 ? 0 : (x * P - b.OX) * S, r = x == b.X1 ? b.PW : ((x + 1) * P - b.OX) * S, t0 = y == b.Y0 ? 0 : (y * P - b.OY) * S, bt = y == b.Y1 ? b.PH : ((y + 1) * P - b.OY) * S;
                        for (int py = System.Math.Max(0, t0); py < System.Math.Min(b.PH, bt); py++) for (int q = System.Math.Max(0, l); q < System.Math.Min(b.PW, r); q++) { int k = (b.PH - 1 - py) * b.PW + q; var c = b.Base[k]; if (c.a == 0) continue; if (flat < 0f && (q % S == 0 || q == System.Math.Max(0, l))) blend = Keep(b, (b.OX + q / S + 0.5f) / P, (b.OY + py / S + 0.5f) / P); c.a = (byte)(c.a * (flat < 0f ? blend : flat)); b.Px[k] = c; }   // blended once a map pixel
                        continue;
                    }
                    for (int py = 0; py < P; py++)
                        for (int pxl = 0; pxl < P; pxl++)
                        {
                            int k = (ph - 1 - ((y - b.Y0 + 1) * P + py)) * pw + (x - b.X0 + 1) * P + pxl;
                            var c = b.Base[k]; c.a = (byte)(c.a * (flat < 0f ? Keep(b, x + (pxl + 0.5f) / P, y + (py + 0.5f) / P) : flat)); b.Px[k] = c;
                        }
                }
            b.Moving = left; return any;
        }

        static bool[] _dirty = new bool[0];

        /// <summary>The roof kept over the whole of cell (cx, cy) when every sample that can blend into it says the same; -1 when they differ.</summary>
        static float Flat(Building b, int cx, int cy)
        {
            int fw = b.W * Fine; float v = -1f;
            for (int y = System.Math.Max(0, cy * Fine - 2); y < System.Math.Min(b.H * Fine, (cy + 1) * Fine + 2); y++)
                for (int x = System.Math.Max(0, cx * Fine - 2); x < System.Math.Min(fw, (cx + 1) * Fine + 2); x++)
                {
                    if (!b.Cell[y / Fine * b.W + x / Fine]) continue;
                    float f = b.Fade[y * fw + x];
                    if (v < 0f) v = f; else if (f != v) return -1f;
                }
            return v < 0f ? 1f : 1f - (1f - SeeThrough) * v;
        }

        /// <summary>How much of the roof stays (1 = all) at a floor point in tiles: the four nearest sight samples blended (those outside the roof don't count), so the edge of the cut is soft.</summary>
        static float Keep(Building b, float fx, float fy)
        {
            fx = (fx - b.X0) * Fine - 0.5f; fy = (fy - b.Y0) * Fine - 0.5f;
            int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy), fw = b.W * Fine; float tx = fx - x0, ty = fy - y0, sum = 0f, weight = 0f;
            for (int n = 0; n < 4; n++)
            {
                int x = x0 + (n & 1), y = y0 + (n >> 1);
                if (x < 0 || y < 0 || x >= fw || y >= b.H * Fine || !b.Cell[y / Fine * b.W + x / Fine]) continue;
                float w = ((n & 1) == 1 ? tx : 1f - tx) * ((n >> 1) == 1 ? ty : 1f - ty);
                sum += w * b.Fade[y * fw + x]; weight += w;
            }
            return weight > 0f ? 1f - (1f - SeeThrough) * sum / weight : 1f;
        }

        /// <summary>Opens the roof cells over floor the player can see (and closes the rest); true if anything changed.</summary>
        public static bool Cut(Building b)
        {
            int P = TerrainArt.Px; bool changed = false;
            // a room is a candidate when any of its floor is in line of sight; only the cells actually in sight open below (the room check just skips unseen rooms cheaply)
            var seen = new bool[b.Rooms];
            bool anyRoom = false;
            for (int i = 0; i < b.Room.Length; i++)
                if (b.Room[i] >= 0 && !seen[b.Room[i]] && Vision.InSight(b.X0 + i % b.W, b.Y0 + i / b.W)) seen[b.Room[i]] = anyRoom = true;
            if (!anyRoom && !b.Wanted) return false;   // nothing seen and nothing cut: most buildings on the map, every step
            b.Wanted = false;
            for (int y = b.Y0; y <= b.Y1; y++)
                for (int x = b.X0; x <= b.X1; x++)
                {
                    int i = (y - b.Y0) * b.W + x - b.X0;
                    if (!b.Cell[i]) continue;
                    bool room = b.Room[i] >= 0 && seen[b.Room[i]];
                    bool open = room && Vision.InSight(x, y);   // 2026-12-07 (Yan: interiors showed whole): only the floor in line of sight comes off, not the whole room
                    if (open != b.Open[i]) { b.Open[i] = open; changed = true; }
                    // a tile with nothing seen on it or next to it needs no sight lines
                    int around = 0;
                    if (room) for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (Vision.InSight(x + dx, y + dy)) around++;
                    // 2026-12-31 (Yan: the cut "looks bad" tile by tile): the picture follows sight lines sampled Fine x Fine inside the tile, so its edges run straight from the window
                    // the four corner samples first: a tile they agree on is all one, and only a tile a sight line crosses traces all sixteen
                    int corners = 0;
                    if (around > 0) for (int n = 0; n < 4; n++) if (Vision.SeesPoint(x + ((n & 1) == 0 ? 0.5f : Fine - 0.5f) / Fine, y + ((n & 2) == 0 ? 0.5f : Fine - 0.5f) / Fine)) corners++;
                    for (int n = 0; n < Fine * Fine; n++)
                    {
                        float ox = (n % Fine + 0.5f) / Fine, oy = (n / Fine + 0.5f) / Fine;
                        bool want = corners == 4 || corners > 0 && Vision.SeesPoint(x + ox, y + oy);
                        int k = ((y - b.Y0) * Fine + n / Fine) * b.W * Fine + (x - b.X0) * Fine + n % Fine;
                        b.Wanted |= want;
                        if (want != b.Want[k]) { b.Want[k] = want; changed = true; }   // the pixels follow in Animate
                    }
                }
            return changed;
        }

        /// <summary>Harness: paints one roof (closed) into a full-map ground-order image (row 0 = bottom).</summary>
        public static void PaintInto(Color32[] px, Building b)
        {
            int P = TerrainArt.Px, W = _w * P, H = _h * P, pw = b.TW, ph = b.TH;
            if (b.Dens > 0)
            {
                for (int y = 0; y < b.PH / b.Dens; y++) for (int x = 0; x < b.PW / b.Dens; x++) { var c = b.Px[(b.PH - 1 - y * b.Dens) * b.PW + x * b.Dens]; int gx = b.OX + x, gy = b.OY + y; if (c.a > 0 && gx >= 0 && gy >= 0 && gx < W && gy < H) { int k = (H - 1 - gy) * W + gx; var d = px[k]; float a = c.a / 255f; px[k] = new Color32((byte)(d.r + (c.r - d.r) * a), (byte)(d.g + (c.g - d.g) * a), (byte)(d.b + (c.b - d.b) * a), 255); } }
                return;
            }
            for (int y = 0; y < ph; y++)
                for (int x = 0; x < pw; x++)
                {
                    var c = b.Px[(ph - 1 - y) * pw + x]; if (c.a == 0) continue;
                    int gx = (b.X0 - 1) * P + x, gy = (b.Y0 - 1) * P + y - b.Lift;
                    if (gx < 0 || gy < 0 || gx >= W || gy >= H) continue;
                    { int k = (H - 1 - gy) * W + gx; if (c.a == 255) px[k] = c; else { var d = px[k]; float a = c.a / 255f; px[k] = new Color32((byte)(d.r + (c.r - d.r) * a), (byte)(d.g + (c.g - d.g) * a), (byte)(d.b + (c.b - d.b) * a), 255); } }
                }
        }
        public static int SortOf(Building b) => WorldArt.SortBase + (b.Y1 + 1) * TerrainArt.Px + TerrainArt.Px + (b.Dens > 0 ? 1 : -2);   // a modelled roof hangs over its south wall; whoever stands before that wall is still in front of it
    }
}
