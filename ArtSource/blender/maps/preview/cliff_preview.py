"""The cliff set drawn on a real map, without touching the game: patches a scratch copy of Assets/Scripts (argument) so StandingAt hands out the kit's pieces. Used for the pictures of 2026-12-30; to wire in after Yan's OK."""
import sys
G = sys.argv[1] + '/GameCore/'
def sub(p, *prs):
    s = open(p).read()
    for a, b in prs: assert s.count(a) == 1, (p, s.count(a), a[:80]); s = s.replace(a, b)
    open(p, 'w').write(s)
open(G + 'WorldArt.Cliff.cs', 'w').write('''using UnityEngine;
namespace GameCore { public static partial class WorldArt {
    private static bool _cliff;
    static bool Rk(int x, int y) { if (x < 0 || y < 0 || x >= _w || y >= _h) return true; var t = TerrainMap.Tiles[y, x]; return t != null && t.Type == TileType.Solid && _look[y * _w + x] == "cliff" || IsDoorTile(x, y); }
    static bool Deep(int x, int y, int r) { for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++) if (!Rk(x + dx, y + dy) || IsDoorTile(x + dx, y + dy)) return false; return true; }
    static string RkCove(int x, int y)
    {
        if (x < 1 || y < 1 || x >= _w - 1 || y >= _h - 1 || Rk(x, y)) return null; var t = TerrainMap.Tiles[y, x]; if (t.Type != TileType.Empty || t.Look != null && !Decal.Contains(t.Look)) return null;
        bool n = Rk(x, y - 1), s = Rk(x, y + 1), w = Rk(x - 1, y), e = Rk(x + 1, y); if (n == s || w == e || IsDoorTile(x, y - 1) || IsDoorTile(x, y + 1) || IsDoorTile(x - 1, y) || IsDoorTile(x + 1, y)) return null; return (n ? "n" : "s") + (w ? "w" : "e");
    }
    static bool CliffAt(int x, int y, out Standing st)
    {
        st = default; if (!_cliff) return false; string cove = RkCove(x, y); var tile = TileAt(x, y); if (cove == null && !Rk(x, y)) return false;
        Spr s;
        if (cove != null) s = Get("w_cliffk_" + cove + "_0~0");
        else
        {
            if (Deep(x, y, 2) && !(y > 1 && !Deep(x, y - 2, 2))) return false; bool K(int a, int b) => Rk(a, b) || RkCove(a, b) != null; int m = (K(x, y - 1) ? 1 : 0) | (K(x + 1, y) ? 2 : 0) | (K(x, y + 1) ? 4 : 0) | (K(x - 1, y) ? 8 : 0), c = 0;
            if ((m & 3) == 3 && K(x + 1, y - 1)) c |= 1; if ((m & 6) == 6 && K(x + 1, y + 1)) c |= 2; if ((m & 12) == 12 && K(x - 1, y + 1)) c |= 4; if ((m & 9) == 9 && K(x - 1, y - 1)) c |= 8;
            string key = c == 0 ? m.ToString() : m + "c" + c, kind = "0"; int n = 1;
            if (IsDoorTile(x, y)) { key = (m & 10) == 10 ? "10" : "5"; kind = tile.Type == TileType.DoorOpen ? "dooropen" : "door"; }
            else if (Deep(x, y, 1)) { key = "15c15"; kind = Deep(x, y, 2) ? "earth" : "rim"; if (kind == "earth") kind = "rim"; }
            else if ((m & 14) == 10 && RkCove(x, y + 1) == null)
            {   string under = LookAt(x, y + 1); int b = x / 9, at = x - b * 9 - 2; float r = H01(b, y, 91); bool F(int q) => Rk(q, y) && !IsDoorTile(q, y) && !Rk(q, y + 1) && RkCove(q, y + 1) == null; if (under == "light") kind = "lamp"; else if (r < 0.62f && at >= 0 && at < 3 && F(x - at) && F(x - at + 1) && F(x - at + 2)) kind = "shore" + "lmr"[at]; if (kind != "0") key = (m & 1) != 0 ? "11c9" : "10"; }
            while (_skin.ContainsKey($"w_cliffk_{key}_{kind}~{n}")) n++; int p = n < 2 ? 0 : n == 2 ? TwoRow[(x + 7 * y) % 11] : n == 3 ? Row[(x + 3 * y) % 11] : new[] { 0, 2, 1, 3, 0, 1, 2, 0, 3, 1, 2 }[(x + (m == 5 ? y : 0) + (int)(H01(0, m == 5 ? x : y, 77) * 11f)) % 11]; s = Get($"w_cliffk_{key}_{kind}~{p}") ?? Get($"w_cliffk_{key}_0~0");
        }
        if (s == null) return false; st = new Standing { Spr = s, CellX = x, CellY = y, Fades = true, X = x * Px + 8, Y = y * Px + Px - 1, SortOff = cove != null && cove[0] == 'n' ? -Px + 1 : 0 }; return true;
    }
} }
''')
sub(G + 'WorldArt.Skin.cs', ('("pumping_basement", "skin_concrete_pump"),', '("pumping_basement", "skin_concrete_pump"), ("smugglers_tunnel", "skin_concrete_cliff"),'), ('_conc = skin.ContainsKey("w_concrete_10_0~0");', '_cliff = skin.ContainsKey("w_cliffk_10_0~0"); _conc = skin.ContainsKey("w_concrete_10_0~0");'))
sub(G + 'WorldArt.cs', ('            if (_conc && t.Type == TileType.Solid && l == "concrete" && !ConcDrawn(x, y)) return false;', '            if (CliffAt(x, y, out st)) return true; if (_cliff && Rk(x, y)) return false; if (_cliff && l == "light" && !Rk(x, y - 1) && Get("p_light_0") is Spr hung0) { st = new Standing { Spr = hung0, CellX = x, CellY = y, X = x * Px + 8, Y = y * Px + 13 }; return true; }\n            if (_conc && t.Type == TileType.Solid && l == "concrete" && !ConcDrawn(x, y)) return false;'),
    ('            if (_conc) { _earth = new bool', '            if (_cliff) { _earth = new bool[_w * _h]; for (int ey = y0; ey <= y1; ey++) for (int ex = x0; ex <= x1; ex++) _earth[ey * _w + ex] = Rk(ex, ey) && Rk(ex, ey + 1); }\n            if (_conc) { _earth = new bool'), ('                            if (_conc && _earth[ci])', '                            if ((_conc || _cliff) && _earth[ci])'))
