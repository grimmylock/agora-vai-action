// The concrete set (ArtSource/blender/maps/concrete.py): built concrete walls, doors, floors and lamps from a kit, on the maps WorldArt.Skin.cs lists with a skin_concrete_ sheet. Pictures, and the round corners where they are drawn (SolidAt); what stands where and what a door does are the map's.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>The maps that wear the set, each with its style's sheet.</summary>
        public static IEnumerable<(string Zone, string Sheet)> ConcreteMaps { get { foreach (var s in Skins) foreach (var a in s.Atlas.Split('+')) if (a.StartsWith("skin_concrete_")) yield return (s.Zone, a); } }
        /// <summary>Harness: how solid a sprite's picture is at a pixel (top row first).</summary>
        public static byte AlphaOf(Spr s, int i, int j) => At(s, i, j).a;
        /// <summary>The map being drawn wears the concrete set.</summary>
        private static bool _conc; private static string _style = "";                                              // which look of it: pump, bunker, tunnel, lab, crusher; in rock: smuggler, cave, mine, cavern, cut
        /// <summary>Places in the village's look (maps/station.py): which look's fixtures they carry, and how much of the plaster is gone (0..1).</summary>
        static readonly Dictionary<string, (string style, float wear)> Places = new Dictionary<string, (string, float)> { ["alpha"] = ("lab", 0.22f), ["foundry"] = ("lab", 0.42f), ["reactor"] = ("bunker", 0.55f), ["depths"] = ("electric", 0.75f) };
        private static float _wear;
        /// <summary>The kit is a rock one (maps/cliff.py): the walls it stands for are the map's "cliff", the corners round everywhere, but for rock cut by machine.</summary>
        private static bool _rock; static string WallLook => _rock ? "cliff" : "concrete";
        static bool ConcWall(int x, int y) { if (x < 0 || y < 0 || x >= _w || y >= _h) return true; var t = TerrainMap.Tiles[y, x]; return t != null && t.Type == TileType.Solid && (_look[y * _w + x] == WallLook || _look[y * _w + x] == "window" || _look[y * _w + x] == "metaldoor") || IsDoorTile(x, y); }
        /// <summary>Walled in on all eight sides: the ground the place is dug into, drawn dark.</summary>
static bool Earth(int x, int y) => (_solidTop == null || x < 0 || y < 0 || x >= _w || y >= _h || !_solidTop[y * _w + x]) && Buried8(x, y);
        /// <summary>Does this wall tile get a picture? Earth only where it stands behind a wall's raised top (two tiles at most): the rest is painted into the ground.</summary>
        static bool ConcDrawn(int x, int y) => !Earth(x, y) || !_rock && y > 0 && (!Earth(x, y - 1) || y > 1 && !Earth(x, y - 2));
        static bool Front(int x, int y) => x > 0 && y > 0 && x < _w - 1 && y < _h - 1 && TerrainMap.Tiles[y, x].Type == TileType.Solid && _look[y * _w + x] == WallLook && TerrainMap.Tiles[y, x].Damage == 0 && WallMask(x, y) is int m && (m & 14) == 10 && Cove(x, y + 1) == null;
        static bool Wet(int x, int y) { for (int dy = 1; dy <= 2; dy++) for (int dx = -1; dx <= 1; dx++) { var t = TileAt(x + dx, y + dy); if (t != null && (t.Ground == GroundType.Water || t.Look == "floorpipe" || t.Look != null && t.Look.StartsWith("wc") || t.Look != null && t.Look.StartsWith("basin"))) return true; } return false; }
        /// <summary>What is fixed to a wall you look at. Pipes run a stretch of it and come down at its end; a drain's mouth is where the water is; rungs, vents and bare stretches between.</summary>
        static string ConcFixture(int x, int y)
        {
            string f = Fixed(x, y); if (_wear <= 0f || f != "0" || !Front(x, y)) return f;
            int b = x / 5, i = x - b * 5 - 1; if (i < 0 || i > 2 || H01(b, y, 93) > _wear) return f;                 // plaster come off down to the brick, three tiles wide, on a bare stretch
            for (int q = 0; q < 3; q++) if (!Front(b * 5 + 1 + q, y) || Fixed(b * 5 + 1 + q, y) != "0") return f;
            return Flak[(int)(H01(b, y, 94) * 3.99f) * 3 + i];
        }
        static readonly string[] Flak = { "flakal", "flakam", "flakar", "flakbl", "flakbm", "flakbr", "flakcl", "flakcm", "flakcr", "flakdl", "flakdm", "flakdr" };
        static string Fixed(int x, int y)
        {
            string under = LookAt(x, y + 1); if (under == "light") return "lamp"; if (under == "redlight") return "lampred"; if (under == "cablerun" && Front(x, y) && _skin.ContainsKey("w_concrete_10_port~0")) return "port";
            if (!Front(x, y)) return "0";
            if (_rock) return RockFixture(x, y);
            int a = x; while (x - a < 40 && Front(a - 1, y)) a--; int b = x; while (b - x < 40 && Front(b + 1, y)) b++;
            int i = x - a; float k = H01(x, y, 82);
            if (_style == "bunker")
            {   // the blast shell's steel frames at even steps, a number by each door, air filters
                if (IsDoorTile(x + 1, y)) return "stencil"; if (i % 7 == 3 && b - a >= 6) return "rib"; if (i % 7 == 6 && k < 0.45f) return "filter";
            }
            else if (_style == "electric") { if (IsDoorTile(x + 1, y) && k < 0.6f || Wet(x, y) && i % 8 == 3) return "gauge"; }
            else if (_style == "dock") { if (Wet(x, y) && i % 7 == 2) return "gauge"; if (i % 7 == 5 && k < 0.75f) return k < 0.45f ? "moor" : "fender"; }
            else if (_style == "shelter")
            {   // people live here: washing across three tiles, and between it patches, signs, drawings
                int w = i % 11 - 4; if (w >= 0 && w < 3 && i - w + 2 <= b - a && H01(x - w, y, 80) < 0.5f && LookAt(x - w, y + 1) != "light" && LookAt(x - w + 1, y + 1) != "light" && LookAt(x - w + 2, y + 1) != "light") return "wash" + "lmr"[w];
                if (IsDoorTile(x + 1, y) && k < 0.7f) return "sign"; if (i % 4 == 1 && k < 0.75f) return k < 0.4f ? "patch" : k < 0.55f ? "sign" : "drawing";
            }
            else if (_style == "crusher" && i % 9 == 8 && k < 0.7f) return "chain";
            else if (_style == "lab" && i % 5 == 2 && k < 0.5f) return "panel";
            for (int s = a, n = 0; s <= b && n < 40; n++)                                                           // stretches of 5 to 17 tiles, each with its own run of something or nothing
            {
                int len = 5 + (int)(H01(s, y, 81) * 13f), e = System.Math.Min(b, s + len - 1); if (x > e) { s = e + 1; continue; }
                int p0 = s + (int)(H01(s, y, 87) * 2.9f), p1 = e - (int)(H01(s, y, 88) * 2.9f); if (p1 - p0 < 2 || x < p0 || x > p1) break;
                float has = H01(s, y, 83);
                if (_style == "tunnel" && has < 0.62f) return x == p0 ? "trayl" : x == p1 ? "trayr" : "tray";
                if (_style == "lab") { if (has < 0.42f) return x == p0 ? "gasl" : x == p1 ? "gasr" : "gas"; if (has > 0.6f) break; }
                if (_style == "crusher") { if (has < 0.5f) return "plate"; if (has > 0.72f) break; }
                if (_style == "electric") { if (has < 0.42f) return x == p0 ? "insull" : x == p1 ? "insulr" : "insul"; if (has < 0.72f) return x == p0 ? "trayl" : x == p1 ? "trayr" : "tray"; return (x - p0) % 3 == 0 ? "switch" : "0"; }
                if (_style == "dock") { if (has < 0.4f) return x == p0 ? "ropel" : x == p1 ? "roper" : "rope"; if (has < 0.7f) return "hullp"; if (has > 0.85f) break; }
                if (_style == "bunker" || _style == "shelter") break;                                                                       // its frames stand where a pipe would run
                if (_style == "pump" && has > 0.56f || _style == "tunnel" && has > 0.85f) break;
                string f = _style == "tunnel" || H01(s, y, 84) < 0.38f ? "b" : ""; int gone = _style != "lab" && p1 - p0 >= 5 && H01(s, y, 85) < 0.45f ? p0 + 2 + (int)(H01(s, y, 89) * (p1 - p0 - 3)) : -9;      // a piece rusted out, now and then
                return (x == p0 ? "pipel" : x == p1 ? H01(s, y, 86) < 0.5f ? "piper" : "pipew" : x == gone - 1 ? "pipex" : x == gone ? "pipeg" : x == gone + 1 ? "pipey" : "pipe") + f;
            }
            if (i % 5 == 2 && Wet(x, y) && k < 0.7f) return "outlet";
            return i % 4 != 1 ? "0" : k > 0.78f ? "vent" : k > 0.66f && _style != "lab" ? "rungs" : "0";
        }
        /// <summary>What a stretch of rock shows, block of nine tiles by block: a timber frame three wide, a seam or a cable run, and between them the odd single thing.</summary>
        static string RockFixture(int x, int y)
        {
            int b = x / 9, i = x - b * 9; float r = H01(b, y, 91), k = H01(x, y, 82); bool Clear(int from, int to) { for (int q = from; q <= to; q++) if (!Front(b * 9 + q, y) || LookAt(b * 9 + q, y + 1) == "light" || LookAt(b * 9 + q, y + 1) == "redlight") return false; return true; }
            string Run(string kind, int from, int to) => i < from || i > to || !Clear(from, to) ? null : kind + (i == from ? "l" : i == to ? "r" : "m");
            if ((_style == "smuggler" || _style == "mine") && r < 0.62f && Run("shore", 2, 4) is string s) return s;
            if (_style == "mine" && r > 0.3f && r < 0.62f && Run("seam", 6, 8) is string t) return t;
            if (_style == "mine" && r >= 0.62f && r < 0.86f && Run("seam", 1, 6) is string u) return u;
            if (_style == "cut" && r < 0.5f && Run("cable", 1, 7) is string c) return c;
            return _style == "mine" && i % 4 == 1 && k > 0.6f ? "ore" : _style == "cut" && i % 4 == 0 && k > 0.35f ? "bolt" : _style == "cavern" && i % 3 == 1 && k > 0.45f ? "roots" : _style == "cave" && i % 3 == 1 ? k > 0.7f ? "drip" : k > 0.3f ? "wet" : "0" : "0";
        }
        /// <summary>WallKey, with a cast corner counted as wall: the wall behind it has no edge there.</summary>
        static string ConcKey(int x, int y)
        {
            bool W(int a, int b) => Wallish(a, b) || Cove(a, b) != null;
            int m = (W(x, y - 1) ? 1 : 0) | (W(x + 1, y) ? 2 : 0) | (W(x, y + 1) ? 4 : 0) | (W(x - 1, y) ? 8 : 0), c = 0;
            if ((m & 3) == 3 && W(x + 1, y - 1)) c |= 1; if ((m & 6) == 6 && W(x + 1, y + 1)) c |= 2; if ((m & 12) == 12 && W(x - 1, y + 1)) c |= 4; if ((m & 9) == 9 && W(x - 1, y - 1)) c |= 8;
            return c == 0 ? m.ToString() : m + "c" + c;
        }
        /// <summary>A door of the set part way open: frame and header stand still, the leaf slides into the wall (a pair parts; in a wall that runs away from you it slides north). open01: 0 shut, 1 open.</summary>
        static Color32[] ConcSlide(Spr closed, Spr open, float open01, bool normals)
        {
            Color32 P(Spr s, int i, int j) => normals ? NormalAt(s, i, j) : At(s, i, j);
            int w = closed.W, h = closed.H, foot = closed.Name.StartsWith("w_plaster_") ? 6 : _rock ? 12 : 0; var n = new Color32[w * h]; bool side = closed.Name.Split('_')[2] == "5";      // foot: a thin wall's face stands in from the tile's edge
            int x0 = side ? 8 : closed.Name.Contains("_r~") ? 0 : 4, x1 = side ? w - 8 : closed.Name.Contains("_l~") ? w : w - 4, y0 = side ? _rock ? h - 78 : foot > 0 ? h - 106 : h - 86 : h - 40 - foot, y1 = side ? _rock ? h - 18 : foot > 0 ? h - 86 : h - 66 : h - 1 - foot, way = closed.Name.Contains("_r~") ? 1 : -1, d = (int)(open01 * (side ? y1 - y0 : x1 - x0));
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                bool gap = j >= y0 && j < y1 && i >= x0 && i < x1; int a = side ? i : i - way * d, b = side ? j + d : j;
                n[j * w + i] = gap && a >= x0 && a < x1 && b < y1 ? P(closed, a, b) : P(open, i, j);
            }
            return n;
        }
        /// <summary>The frames of a door of the set opening or shutting, or null when this map does not wear it.</summary>
        static Sprite[] ConcDoorFrames(int x, int y, string look, bool opening)
        {
            if (!_conc || !ConcWall(x, y)) return null;
            string f = DoorFace(look); var closed = ConcSpr(x, y, f); var open = ConcSpr(x, y, f.EndsWith("_l") || f.EndsWith("_r") ? f + "_open" : "dooropen"); if (closed == null || open == null) return null;
            string key = closed.Name + "|" + opening; if (_doorFrames.TryGetValue(key, out var have)) return have;
            var res = new Sprite[DoorAnim.Frames]; for (int k = 0; k < res.Length; k++) { float o = DoorAnim.Progress(opening, k); res[k] = Bake(ConcSlide(closed, open, o, false), closed, ConcSlide(closed, open, o, true)); }
            return _doorFrames[key] = res;
        }
        /// <summary>A wall tile whose free corner stands where water was held: cast round.</summary>
        static bool Rounded(int x, int y) { for (int dy = -1; dy <= 1; dy += 2) for (int dx = -1; dx <= 1; dx += 2) if (!ConcWall(x + dx, y) && !ConcWall(x, y + dy) && (HeldWater(x + dx, y) || HeldWater(x, y + dy) || HeldWater(x + dx, y + dy))) return true; return false; }
        // ---- what is drawn is what stops you: the round corners. Everything else is square, so the map's own tiles say it.
        static float RoundOut => _rock ? 7f / 16f : 5f / 16f; static float RoundIn => _rock ? 13f / 16f : 14f / 16f;      // concrete.py ROUND, COVE; cliff.py field_of
        /// <summary>This map wears walls that are not all squares (Taken's rock, the concrete set's round corners): rounds and walkers ask SolidAt.</summary>
        public static bool Curved => RockOn || ConcOn;
        static bool ConcOn => _conc && Blender && ReferenceEquals(_concTiles, TerrainMap.Tiles);
        private static TerrainTile[,] _concTiles;
        /// <summary>A wall tile that is not solid all over: its square must not stop a round, its drawn shape does.</summary>
        public static bool ShapedTile(int x, int y) => RockOn ? TerrainMap.Tiles[y, x].Look == "cliff" : ConcOn && ConcWall(x, y) && !IsDoorTile(x, y) && _look[y * _w + x] == WallLook && TerrainMap.Tiles[y, x].Damage == 0 && Rounded(x, y);
        /// <summary>Is the point (in tiles; y grows south) inside a wall as it is drawn, where that is not simply its tile?</summary>
        public static bool SolidAt(float tx, float ty)
        {
            if (RockOn) return RockAt(tx, ty); if (!ConcOn) return false;
            int x = Mathf.FloorToInt(tx), y = Mathf.FloorToInt(ty); if (x < 0 || y < 0 || x >= _w || y >= _h) return false; float fx = tx - x, fy = ty - y;
            if (Cove(x, y) is string c) { float ax = c[1] == 'w' ? RoundIn - fx : fx - (1f - RoundIn), ay = c[0] == 'n' ? RoundIn - fy : fy - (1f - RoundIn); return ax > 0f && ay > 0f && ax * ax + ay * ay > RoundIn * RoundIn; }
            if (!ShapedTile(x, y)) return false;
            int sx = fx < 0.5f ? -1 : 1, sy = fy < 0.5f ? -1 : 1; if (ConcWall(x + sx, y) || ConcWall(x, y + sy)) return true;       // only the quarter whose two sides are free is cut
            float bx = (sx < 0 ? RoundOut - fx : fx - (1f - RoundOut)), by = (sy < 0 ? RoundOut - fy : fy - (1f - RoundOut)); return bx <= 0f || by <= 0f || bx * bx + by * by <= RoundOut * RoundOut;
        }
        /// <summary>The point lies on a wall's tile but in the part a round corner leaves open.</summary>
        public static bool CutAway(float tx, float ty) { if (!ConcOn) return false; int x = Mathf.FloorToInt(tx), y = Mathf.FloorToInt(ty); return x >= 0 && y >= 0 && x < _w && y < _h && ShapedTile(x, y) && !SolidAt(tx, ty); }
        static readonly int[] PipeRow = { 0, 1, 0, 0, 1, 0, 2, 0, 1, 0, 1 };                              // a valve wheel is the seldom one
        static readonly int[] TwoRow = { 0, 1, 0, 0, 1, 1, 0, 1, 0, 1, 1 };
        static readonly int[] FourRow = { 0, 2, 1, 3, 0, 1, 2, 0, 3, 1, 2 };
        static readonly int[] Row = { 0, 1, 0, 2, 1, 0, 0, 2, 0, 1, 2 };
        static Spr ConcSpr(int x, int y, string kind)
        {
            string key = ConcKey(x, y);
            Spr Pick(string k)
            {
                int n = 0; while (_skin.ContainsKey($"w_concrete_{key}_{k}~{n}")) n++; if (n == 0) return null;
                // along a wall the variants follow a row with never three alike (and hardly two), started anywhere; the bare bars are seldom
                bool down = key == "5"; int at = down ? y + (int)(H01(x, 0, 77) * 11f) : x + (int)(H01(0, y, 77) * 11f); int p = n == 2 ? TwoRow[at % 11] : kind.StartsWith("pipe") ? PipeRow[at % 11] % n : Row[at % 11] % n;
                if (_rock && n == 4) p = FourRow[at % 11]; else if (k == "0" && n == 4 && p != 3 && H01(x, y, 78) < 0.05f) p = 3;
                return _skin[$"w_concrete_{key}_{k}~{p}"];
            }
            if (kind == "0" && Rounded(x, y) && Pick("round") is Spr rd) return rd;
            var s = Pick(kind); if (s != null) return s;
            if (kind != "0" && kind != "crack") { int m = WallMask(x, y); key = (m & 10) == 0 && m != 0 ? "5" : (m & 1) != 0 ? "11c9" : "10"; s = Pick(kind) ?? Pick(kind.EndsWith("_open") ? "dooropen" : kind.Contains("door") || kind.StartsWith("x_") ? "door" : "0"); if (s != null) return s; key = ConcKey(x, y); }
            return Pick("0");
        }
        // Where water was held the corners are cast round: the rooms named so on the map (tanks, sumps, the pump hall, outfalls, cisterns) and whatever touches water. Found once a map (ConcBegin).
        private static bool[] _held, _solidTop;
        static readonly string[] Holds = { "tank", "sump", "pump hall", "outfall", "cistern", "reservoir", "channel", "culvert", "spillway" };
        static bool HeldWater(int x, int y) => _rock ? _style != "cut" : _held != null && x >= 0 && y >= 0 && x < _w && y < _h && _held[y * _w + x];
        static void ConcBegin()
        {
            _concTiles = TerrainMap.Tiles; _held = new bool[_w * _h]; _solidTop = new bool[_w * _h]; var seen = new bool[_w * _h]; var q = new List<int>();
            void Flood(int at, System.Func<int, int, bool> on) { q.Clear(); q.Add(at); seen[at] = true; for (int i = 0; i < q.Count; i++) { int cx = q[i] % _w, cy = q[i] / _w; for (int k = 0; k < 4; k++) { int nx = cx + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = cy + (k == 2 ? 1 : k == 3 ? -1 : 0); if (nx < 0 || ny < 0 || nx >= _w || ny >= _h || seen[ny * _w + nx] || !on(nx, ny)) continue; seen[ny * _w + nx] = true; q.Add(ny * _w + nx); } } }
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) _ground[y * _w + x] = ConcGround(x, y);       // now that every tile's look is known
            foreach (var lm in TerrainMap.Landmarks)
            {
                bool holds = false; string name = (lm.Name ?? "").ToLowerInvariant(); foreach (var h in Holds) if (name.Contains(h)) holds = true; int at = lm.Y * _w + lm.X;
                if (!holds || lm.X < 0 || lm.Y < 0 || lm.X >= _w || lm.Y >= _h || ConcWall(lm.X, lm.Y) || seen[at]) continue; int lx = lm.X, ly = lm.Y; Flood(at, (x, y) => !ConcWall(x, y) && System.Math.Abs(x - lx) <= 12 && System.Math.Abs(y - ly) <= 8); foreach (int i in q) _held[i] = true;             // the room itself, not every passage that opens into it
            }
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) if (TileAt(x, y).Ground == GroundType.Water && TileAt(x, y).Look == "deepwater") for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (x + dx >= 0 && y + dy >= 0 && x + dx < _w && y + dy < _h) _held[(y + dy) * _w + x + dx] = true;
            if (_rock) return;
            for (int i = 0; i < seen.Length; i++) seen[i] = false;                                                  // a small block between rooms is solid concrete, not the ground outside: a black square there reads as a room gone dark
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) { if (seen[y * _w + x] || !Buried8(x, y)) continue; Flood(y * _w + x, Buried8); bool edge = false; foreach (int i in q) if (i % _w == 0 || i / _w == 0 || i % _w == _w - 1 || i / _w == _h - 1) edge = true; if (!edge && q.Count <= 40) foreach (int i in q) _solidTop[i] = true; }
        }
        static bool Buried8(int x, int y) { for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (!ConcWall(x + dx, y + dy) || IsDoorTile(x + dx, y + dy)) return false; return true; }
        /// <summary>A room's inside corner is cast round (concrete.py cove): which corner of this floor tile, or null. Not where something stands, at a door, on boards or tiles, or where the way is one tile wide.</summary>
        static string Cove(int x, int y)
        {
            if (!_conc || x < 1 || y < 1 || x >= _w - 1 || y >= _h - 1) return null; var t = TerrainMap.Tiles[y, x]; if (t == null || t.Type != TileType.Empty || (_rock ? t.Look != null && !Decal.Contains(t.Look) : t.Look != null || t.Ground != GroundType.Concrete && t.Ground != GroundType.Grate)) return null;
            if (!HeldWater(x, y)) return null; bool n = ConcWall(x, y - 1), s = ConcWall(x, y + 1), w = ConcWall(x - 1, y), e = ConcWall(x + 1, y); if (n == s || w == e || IsDoorTile(x, y - 1) || IsDoorTile(x, y + 1) || IsDoorTile(x - 1, y) || IsDoorTile(x + 1, y)) return null;
            if (_rock) { int ox = w ? -2 : 2, oy = n ? -2 : 2; if (!ConcWall(x + ox, y) || !ConcWall(x, y + oy) || !ConcWall(x + ox, y + oy)) return null; }      // a thin wall has nothing to round it with
            return n ? w ? "nw" : "ne" : w ? "sw" : "se";
        }
        static Spr ConcreteAt(int x, int y, TerrainTile t, string l)
        {
            if (t.Type == TileType.Door) return ConcSpr(x, y, DoorFace(l));
            if (t.Type == TileType.DoorOpen) { string f = DoorFace(l); return ConcSpr(x, y, f.EndsWith("_l") || f.EndsWith("_r") ? f + "_open" : "dooropen"); }
            if (l == "window" || l == "metaldoor") return ConcSpr(x, y, l);
            return ConcSpr(x, y, t.Damage > 0 && !_rock ? "crack" : Earth(x, y) ? "earth" : ConcFixture(x, y));
        }
        /// <summary>The floor that runs up to a wall's foot (a rounded corner lets a little of it be seen).</summary>
        static GroundType ConcGround(int x, int y)
        {
            if (!ConcWall(x, y)) return TileAt(x, y).Ground;
            foreach (var (dx, dy) in new[] { (0, 1), (1, 0), (-1, 0), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1) }) if (x + dx >= 0 && y + dy >= 0 && x + dx < _w && y + dy < _h && !ConcWall(x + dx, y + dy)) return TileAt(x + dx, y + dy).Ground == GroundType.Water && !_rock ? GroundType.Concrete : TileAt(x + dx, y + dy).Ground;
            return GroundType.Concrete;
        }
        /// <summary>Which grating shows at a map pixel: bare, rusted or mossed over, in uneven patches with ragged edges.</summary>
        static Spr GrateAt(Spr bare, int gx, int gy, Lat big, Lat small)
        {
            float edge = H01(gx >> 1, gy >> 1, 46) * 0.07f, r = big.At(gx + 300, gy + 90) * 0.7f + small.At(gx + 40, gy) * 0.4f, m = big.At(gx + 1100, gy + 500) * 0.72f + small.At(gx, gy + 70) * 0.4f;
            return m + edge > 0.72f ? Get("g_gratemoss") ?? bare : r + edge > 0.71f ? Get("g_graterust") ?? bare : bare;
        }
        /// <summary>The floor gully on a cell, or null: under a pipe's foot or a drain's mouth, and here and there where the floor is lowest.</summary>
        static Spr ConcDrain(int x, int y)
        {
            if (y < 1 || TileAt(x, y).Type != TileType.Empty || _look[y * _w + x] != null || _ground[y * _w + x] != GroundType.Concrete || Cove(x, y) != null || !ConcWall(x, y - 1) || Earth(x, y - 1) || IsDoorTile(x, y - 1)) return null;
            string f = ConcFixture(x, y - 1); return f == "outlet" ? Get("f_drain_1") : f != null && f.StartsWith("piper") ? Get("f_drain_0") : null;
        }
    }
}
