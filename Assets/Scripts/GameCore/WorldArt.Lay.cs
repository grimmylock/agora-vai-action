// 2027-01-02 (Yan, on the pictures: "wire these four into the new Perimeter, at full sharpness"): the open country's long things - road, stream, banks, the Cutting, the track - are modelled along their own line for one map
// (ArtSource/blender/rooms/lay.py, pack_lay.py) and lie on it as pictures at 64 px a tile. Sprites/lay_<map>.txt says which tiles they cover and what ground is painted under them; what those tiles ARE (Ground, Type, Height, Look) is
// never touched: steps, cover, water and sight read the map as before. What stands up (the rock of a bank) is cut in strips a tile deep, kept by the bank's own tiles, so people go in front of it and behind it.
// A changed road or bank in the layout needs the sheets packed again (OpenMapArtChecks says so).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>How many sheets of its own each such map has (pack_lay.py prints it).</summary>
        static int LaySheets(string zone) => zone == "perimeter_test" ? 4 : zone == "valley_basin_test" ? 4 : 0;      // (a method, not a table: the list of skins is built before this file's own statics)
        static string LaySheet(string zone) { string s = ""; for (int k = 1; k <= LaySheets(zone); k++) s += $"+skin_lay_{zone}_{k}"; return s; }
        static char[] _laid; static readonly List<Standing> _lies = new List<Standing>();      // a letter a tile ('.' none; 'a' + ground: covered; a capital: its own look goes too; '0' + ground: a yard's ragged border, nothing else changes); the pictures that lie on the ground
        static void LayBegin(string zone)
        {
            _laid = null; _lies.Clear(); if (!_over || zone == null || LaySheets(zone) == 0) return;
            var t = Resources.Load<TextAsset>("Sprites/lay_" + zone); if (t == null) return; var rows = t.text.Split('\n'); if (rows.Length < _h || rows[0].TrimEnd().Length != _w) return;
            _laid = new char[_w * _h]; for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) _laid[y * _w + x] = rows[y][x];
            foreach (var kv in _skin) if (kv.Key.StartsWith("lay_", StringComparison.Ordinal)) _lies.Add(new Standing { Spr = kv.Value, X = kv.Value.ShDx, Y = kv.Value.ShDy, SortOff = -kv.Value.ShDy - 106 });
        }
        /// <summary>Is this tile drawn by the map's own ground pictures?</summary>
        public static bool Laid(int x, int y) => _laid != null && x >= 0 && y >= 0 && x < _w && y < _h && _laid[y * _w + x] >= 'A';
        /// <summary>The pictures that lie on the ground of this map, for the view: they never change.</summary>
        public static IReadOnlyList<Standing> Lies_ => _lies;
        /// <summary>What the painter sees on a covered tile: the ground beside the road instead of the road, no rails, no tile of cliff.</summary>
        static void LayRefresh(int i)
        {
            char c = _laid[i]; if (c == '.') return; if (c < 'A') { _ground[i] = (GroundType)(c - '0'); return; } bool all = c < 'a'; _ground[i] = (GroundType)(c - (all ? 'A' : 'a'));
            if (all && (_look[i] == "cliff" || _look[i] == "rail" || _look[i] == "rail_v")) _look[i] = null;
        }
        static bool Woods(string l) => l == "tree" || l == "pine" || l == "foliage";
        /// <summary>A tree of the woods: what grows where goes by stands a dozen tiles wide (firs, leaf trees still green, yellow ones), with young ones between; the map's edge is the same wood, thicker, not a hedge.</summary>
        static bool WoodAt(int x, int y, string l, out Standing st)
        {
            st = default; float stand = Smooth(x, y, 13, 301) + (H01(x, y, 302) - .5f) * .34f, r = H01(x, y, 303); bool edge = l == "foliage"; if (edge && r > .66f) { if (r > .84f) return false; l = "bush"; }
            bool low = l != "bush" && H01(x, y, 304) < (edge ? .16f : .12f);
            var s = l == "bush" ? PickAt("p_bush", "bush", x, y) : low ? Get((stand < .5f ? "p_wood_youngpine_" : "p_wood_youngtree_") + SpreadIndex(x, y, 4)) : stand < .46f ? PickAt("p_pine", "pine", x, y) : stand < .64f ? Get("p_wood_greentree_" + SpreadIndex(x, y, 10)) : H01(x, y, 305) < .06f ? PickAt("p_deadtree", "deadtree", x, y) : PickAt("p_tree", "tree", x, y);
            s ??= PickAt("p_pine", "pine", x, y); if (s == null) return false; if (s.Src != null) s.Like ??= low ? null : Like("p_tree_0");
            st = new Standing { Spr = s, CellX = x, CellY = y, Fades = s.Tall, X = x * Px + 8 + (int)((H01(x, y, 4) - .5f) * 13f), Y = y * Px + 13 - (int)(H01(x, y, 5) * 9f) }; return true;
        }
        static bool Wild(string l) => l == "tallgrass" || l == "tallgrass_dry" || l == "flowers" || l == "tuft";
        /// <summary>On these maps the small growth stands in patches, tall where it is left alone and hardly any between, and off the tiles' grid (the drawing only).</summary>
        static bool Strewn(int x, int y, string l) => _laid != null && Wild(l) && Smooth(x, y, 7, 308) * .7f + Smooth(x, y, 3, 309) * .3f + (H01(x, y, 310) - .5f) * .25f > .46f;
        static Spr Like(string n) => _spr.TryGetValue(n, out var s) ? s : null;
        static float Smooth(int x, int y, int size, int k)
        {
            float u = (float)x / size, v = (float)y / size; int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v); u -= i; v -= j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
            return Mathf.Lerp(Mathf.Lerp(H01(i, j, k), H01(i + 1, j, k), u), Mathf.Lerp(H01(i, j + 1, k), H01(i + 1, j + 1, k), u), v);
        }
        // how deep in the woods' edge a place is, 0..1 a tile: the ground darkens under the trees by degrees, with no edge along the tiles
        static float[] _shadeWood;
        static void WoodShade()
        {
            _shadeWood = null; if (_laid == null) return; var a = new float[_w * _h];
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) { int n = 0, of = 0; for (int b = -2; b <= 2; b++) for (int c = -2; c <= 2; c++) { int u = x + c, v = y + b; of++; if (u < 0 || v < 0 || u >= _w || v >= _h || _look[v * _w + u] == "foliage") n++; } a[y * _w + x] = (float)n / of; }
            _shadeWood = a;
        }
        static float WoodShadeAt(int gx, int gy)
        {
            float u = gx / (float)Px - .5f + (H01(gx >> 1, gy >> 1, 306) - .5f) * .5f, v = gy / (float)Px - .5f + (H01(gx >> 1, gy >> 1, 307) - .5f) * .5f; int i = Mathf.Clamp(Mathf.FloorToInt(u), 0, _w - 2), j = Mathf.Clamp(Mathf.FloorToInt(v), 0, _h - 2); u = Mathf.Clamp01(u - i); v = Mathf.Clamp01(v - j);
            float k = Mathf.Lerp(Mathf.Lerp(_shadeWood[j * _w + i], _shadeWood[j * _w + i + 1], u), Mathf.Lerp(_shadeWood[(j + 1) * _w + i], _shadeWood[(j + 1) * _w + i + 1], u), v); return 1f - .42f * k * k;
        }
        /// <summary>A covered tile's own standing picture: a strip of the bank, or a mark (blood, oil) that would otherwise be painted under the road.</summary>
        static bool LayAt(int x, int y, string l, out Standing st)
        {
            st = default; var s = l == null ? Get("bank_" + x + "_" + y) : null; if (s != null) { st = new Standing { Spr = s, CellX = x, CellY = y, Fades = true, X = s.ShDx, Y = s.ShDy }; return true; }
            if (!IsDecal(l) || (s = Pick("d_" + l, H01(x, y, 7))) == null) return false;
            st = new Standing { Spr = s, CellX = x, CellY = y, X = x * Px + 8, Y = y * Px + 8 + s.MH / 2, SortOff = -(y * Px + 8 + s.MH / 2) - 103 }; return true;
        }
    }
}
