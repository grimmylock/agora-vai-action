using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    /// <summary>2026-12-14 animated doors. A door that opens or closes plays a 6-frame strip over its tile (visual only: the tile changes type at frame 0, so walking is never delayed).
    /// The strips are made at run time from the door's own closed and open sprites (no new pixels or colours): the part that differs is the panel; it swings (squashed toward the right hinge),
    /// slides sideways into the wall (lab/glass/blast doors) or rolls up (roller, power door). Co-op: the host logs every door tile change with a sequence number and resends the last few
    /// for 1.5 s in the snapshot; a client applies each once with TerrainMap.SetTileType, which starts the same animation there. Host and client must be on the same build (the snapshot layout changed).</summary>
    public static class DoorAnim
    {
        public const float Dur = 0.5f; public const int Frames = 6;
        public class Run { public int X, Y; public bool Opening, Box; public float T0; public string Face; public Sprite[] Sprites; public bool Built; }   // Box: a container lid/door (WorldArt.ContainerFrames), not a door tile
        public static readonly List<Run> Active = new List<Run>();

        static bool IsDoor(TileType t) => t == TileType.Door || t == TileType.DoorOpen;
        /// <summary>Set while a client applies state it missed (a late joiner): the change is made without playing the animation.</summary>
        static bool _quiet;

        /// <summary>Called by TerrainMap.SetTileType with the old and new state of a tile.</summary>
        public static void Changed(int x, int y, TileType ot, string ol, TileType nt, string nl)
        {
            if (nl == "rubble" && ol == "rock") { Log(x, y, (byte)nt, nl); return; }   // 2026-12-22: a boulder the Elder Gaunt (or a blast) breaks is broken on every screen
            if (nl != null && nl.StartsWith("hive_", System.StringComparison.Ordinal)) { Log(x, y, (byte)nt, nl); Hive.Redraw(nl); return; }   // 2026-12-31: a hatchery whole, burning or burnt out: the host's word, on every screen
            if ((nl ?? ol) is string g && g.StartsWith("grating_", System.StringComparison.Ordinal)) { Log(x, y, (byte)nt, nl ?? ""); return; }          // the eel's deck: a tile of grating bent, gone or whole again
            if (!IsDoor(ot) && !IsDoor(nt)) return;
            float now = Time.time;
            Log(x, y, (byte)nt, nl ?? "");
            Active.RemoveAll(r => now - r.T0 > Dur + 1f || r.X == x && r.Y == y);
            if (_quiet) return;
            if (ot == TileType.Door && nt == TileType.DoorOpen && nl != "broken") Active.Add(new Run { X = x, Y = y, Opening = true, T0 = now, Face = ol });
            else if (ot == TileType.DoorOpen && ol != "broken" && nt == TileType.Door) Active.Add(new Run { X = x, Y = y, Opening = false, T0 = now, Face = nl });
        }

        /// <summary>Host: a container (stash, locker, crate...) was opened. `face` = its look before opening. Same log and wire as door changes, the type byte carries BoxBit.</summary>
        public static void Opened(int x, int y, string face)
        {
            Log(x, y, (byte)(BoxBit | (byte)TerrainMap.GetTile(x, y).Type), face ?? "");
            Active.RemoveAll(r => r.X == x && r.Y == y);
            if (!_quiet) Active.Add(new Run { X = x, Y = y, Opening = true, Box = true, T0 = Time.time, Face = face });
        }
        public const byte BoxBit = 0x80;
        static void Log(int x, int y, byte type, string look)
        {
            if (Net.Mode != Net.Role.Host) return;
            float now = Time.time; var e = new Entry { Seq = ++_seq, X = x, Y = y, Type = type, Look = look, At = now, Zone = TerrainMap.ZoneId };
            _log.RemoveAll(o => now - o.At > 1.5f); _log.Add(e); _state[(e.Zone, x, y)] = e;
        }

        // ---------------------------------------------------------------- containers: the open picture of furniture that has none
        /// <summary>Furniture look -> (motion, rect in sprite pixels of the part that opens). The sprite is the closed one of that look (p_look_N); back views (_fn, _fe...) are not in the table and just stay shut.
        /// swing = one door, hinge on the right; double = two doors; up = a lid; down = a drawer slides out.</summary>
        public static readonly Dictionary<string, (string kind, int x0, int y0, int x1, int y1)> Furniture = new Dictionary<string, (string, int, int, int, int)>
        {
            ["lockers"] = ("swing", 11, 9, 20, 44), ["cabinet"] = ("down", 3, 18, 18, 27), ["wardrobe"] = ("double", 5, 7, 22, 29), ["fridge"] = ("swing", 3, 3, 19, 33),
            ["medcabinet"] = ("double", 4, 5, 27, 30), ["crate"] = ("up", 3, 2, 30, 9), ["footlocker"] = ("up", 3, 2, 34, 13), ["icechest"] = ("up", 3, 2, 34, 10),
            ["nightstand"] = ("down", 3, 21, 18, 26), ["kitchensink"] = ("double", 3, 19, 34, 32), ["kitchencounter"] = ("double", 3, 19, 37, 32),
        };
        const int Drop = 4;   // how far a drawer slides out, in sprite pixels
        /// <summary>"p_lockers_0" -> "lockers"; null for anything else.</summary>
        public static string FamilyOf(string sprName)
        {
            if (sprName == null || !sprName.StartsWith("p_")) return null; int u = sprName.LastIndexOf('_'); if (u < 2) return null;
            string f = sprName.Substring(2, u - 2); return Furniture.ContainsKey(f) ? f : null;
        }
        public static string StashKind(string sprName) => sprName.Contains("safe") ? "swing" : "up";

        /// <summary>Fixed dark interior palette for opened containers (the only colours that are not the sprite's own): darkest shadow, back wall, lit floor.</summary>
        public static readonly Color32 D0 = new Color32(14, 12, 14, 255), D1 = new Color32(30, 27, 28, 255), D2 = new Color32(52, 46, 44, 255);
        static int Lum(Color32 c) => c.r + c.g + c.b;
        /// <summary>Lightest / darkest opaque colour of a pixel set inside a rect, skipping `skip` (the outline).</summary>
        static Color32 Pick(Color32[] c, int w, int x0, int y0, int x1, int y1, bool light, Color32 skip)
        {
            Color32 best = skip; bool have = false;
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { var p = c[y * w + x]; if (p.a == 255 && !Same(p, skip) && (!have || (light ? Lum(p) > Lum(best) : Lum(p) < Lum(best)))) { best = p; have = true; } }
            return best;
        }

        /// <summary>The open picture of a closed sprite. The opening gets a rim (the sprite's own darkest tone), a shaded dark interior (D0-D2: top shadow, back wall, a lit floor, a shelf line in tall ones) and, so it has thickness: a door leaves
        /// a 3 px edge-on strip on its hinge side (highlight edge, then its own face) and a shadow beside it; a lid keeps its top 2 rows with a lit underside; a drawer slides down showing its lit top edge and a dark cavity above it.</summary>
        public static Color32[] Synth(Color32[] c, int w, int h, string kind, int x0, int y0, int x1, int y1)
        {
            var o = (Color32[])c.Clone(); Color32 edge = default;
            for (int y = 0; y < h; y++) if (c[y * w + w / 2].a > 0) { edge = c[y * w + w / 2]; break; }   // topmost opaque pixel of the middle column = the outline
            Color32 rim = Pick(c, w, x0, y0, x1, y1, false, edge), lit = Pick(c, w, x0, y0, x1, y1, true, edge);
            if (kind == "down")
            {
                for (int y = y0; y < y0 + Drop; y++) for (int x = x0; x <= x1; x++) o[y * w + x] = x == x0 || x == x1 ? D0 : y == y0 ? D0 : y == y0 + Drop - 1 ? D2 : D1;
                for (int y = y0 + Drop; y <= y1 + Drop; y++) for (int x = x0; x <= x1; x++) o[y * w + x] = c[(y - Drop) * w + x];
                for (int x = x0; x <= x1; x++) o[(y0 + Drop) * w + x] = lit;   // the drawer's lit top edge
                return o;
            }
            int hx0 = kind == "double" ? x0 + 3 : x0, hx1 = kind == "swing" || kind == "double" ? x1 - 3 : x1, ty = kind == "up" ? y0 + 2 : y0;   // the opening itself
            for (int y = ty; y <= y1; y++) for (int x = hx0; x <= hx1; x++)
            {
                bool wall = x == hx0 || x == hx1 || y == y1, top = y < ty + 2, shelf = kind != "up" && y1 - ty > 14 && (y == ty + (y1 - ty) * 2 / 5 || y == ty + (y1 - ty) * 2 / 5 + 1);
                o[y * w + x] = wall && !top ? (y == y1 ? rim : D0) : top ? D0 : shelf ? (y == ty + (y1 - ty) * 2 / 5 ? D2 : D0) : y >= y1 - 2 ? D2 : D1;
            }
            if (kind == "swing") for (int y = y0; y <= y1; y++) { o[y * w + x1 - 2] = lit; o[y * w + x1 - 3] = D0; }   // door seen edge-on: lit edge, its face behind, shadow in front of it
            if (kind == "double") for (int y = y0; y <= y1; y++) { o[y * w + x0 + 2] = lit; o[y * w + x0 + 3] = D0; o[y * w + x1 - 2] = lit; o[y * w + x1 - 3] = D0; }
            if (kind == "up") for (int x = x0; x <= x1; x++) o[(y0 + 1) * w + x] = lit;   // the lid's underside catches the light
            return o;
        }

        // ---------------------------------------------------------------- the pictures
        /// <summary>swing (hinged, squashed toward the right edge), side (slides left into the wall), up (rolls up). `used` = the closed sprite's face name.</summary>
        public static string KindOf(string used)
        {
            if (used.StartsWith("x_")) return used == "x_roller" ? "up" : used == "x_lab" || used == "x_curtain" || used.StartsWith("x_glass") ? "side" : "swing";
            return used.StartsWith("blastdoor") || used.StartsWith("badgedoor") || used.StartsWith("keypaddoor") || used.StartsWith("steamdoor") ? "side" : used.StartsWith("powerdoor") ? "up" : "swing";
        }

        static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

        /// <summary>One frame, top-down pixels: p = 0 is the closed sprite, p = 1 the open one. Only pixels of the two sprites are used.</summary>
        public static Color32[] Frame(Color32[] closed, Color32[] open, int w, int h, string kind, float p, bool edges = false)
        {
            edges &= p > 0f;   // the first frame is the closed sprite exactly
            var f = (Color32[])open.Clone(); int x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (!Same(closed[y * w + x], open[y * w + x])) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
            if (x1 < 0 || p >= 1f) return f;
            int bw = x1 - x0 + 1, bh = y1 - y0 + 1;
            void Put(int sx, int sy, int dx, int dy) { var c = closed[sy * w + sx]; if (c.a > 0) f[dy * w + dx] = c; }
            Color32 lit = default; if (edges) { int lb = -1; for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { var q = closed[y * w + x]; if (q.a == 255 && Lum(q) > lb) { lb = Lum(q); lit = q; } } }
            // free edge of the moving part: lit, and the part tapers 2 rows top and bottom as it swings away (edges only: containers)
            int Taper(int k, int n) => edges && n > 1 ? Mathf.RoundToInt(2f * Mathf.Sin(p * Mathf.PI) * (1f - k / (float)(n - 1))) : 0;
            if (kind == "swing") { int wd = Mathf.RoundToInt(bw * (1f - p)); for (int i = 0; i < wd; i++) { int tp = Taper(i, wd); for (int y = y0 + tp; y <= y1 - tp; y++) Put(x0 + i * bw / wd, y, x1 - wd + 1 + i, y); if (edges) for (int y = y0 + tp; y <= y1 - tp; y++) if (i == 0) f[y * w + x1 - wd + 1] = lit; } }
            else if (kind == "double") { int hl = bw / 2, hr = bw - hl, wl = Mathf.RoundToInt(hl * (1f - p)), wr = Mathf.RoundToInt(hr * (1f - p)); for (int i = 0; i < wl; i++) { int tp = Taper(wl - 1 - i, wl); for (int y = y0 + tp; y <= y1 - tp; y++) { Put(x0 + i * hl / wl, y, x0 + i, y); if (edges && i == wl - 1) f[y * w + x0 + i] = lit; } } for (int i = 0; i < wr; i++) { int tp = Taper(i, wr); for (int y = y0 + tp; y <= y1 - tp; y++) { Put(x1 - hr + 1 + i * hr / wr, y, x1 - wr + 1 + i, y); if (edges && i == 0) f[y * w + x1 - wr + 1] = lit; } } }
            else if (kind == "down") { int sh = Mathf.RoundToInt(Drop * p); f = (Color32[])closed.Clone(); for (int y = y0; y < y0 + sh; y++) for (int x = x0; x <= x1; x++) f[y * w + x] = edges ? open[y * w + x] : open[y0 * w + x0]; for (int y = y0; y <= y1 - Drop; y++) for (int x = x0; x <= x1; x++) Put(x, y, x, y + sh); if (edges && sh > 0) for (int x = x0; x <= x1; x++) f[(y0 + sh) * w + x] = lit; }
            else if (kind == "side") { int sh = Mathf.RoundToInt(bw * p); for (int x = x0 + sh; x <= x1; x++) for (int y = y0; y <= y1; y++) Put(x, y, x - sh, y); }
            else { int hd = Mathf.RoundToInt(bh * (1f - p)); for (int i = 0; i < hd; i++) for (int x = x0; x <= x1; x++) Put(x, y0 + i * bh / hd, x, y0 + i); if (edges && hd > 1) for (int x = x0; x <= x1; x++) f[(y0 + hd - 1) * w + x] = lit; }
            return f;
        }

        /// <summary>Progress (0 closed .. 1 open) shown by frame i of a run.</summary>
        public static float Progress(bool opening, int i) { float p = i / (float)(Frames - 1); return opening ? p : 1f - p; }

        // ---------------------------------------------------------------- co-op: door tile changes on the wire
        struct Entry { public int Seq, X, Y; public byte Type; public string Look; public float At; public string Zone; }
        static readonly List<Entry> _log = new List<Entry>(); static int _seq, _seen, _cur; const int MaxSend = 4, MaxState = 2;
        /// <summary>The last change of every door and container tile of each map this session (host), so a late joiner can be told what it missed: MaxState of them ride each snapshot in turn, as Seq 0.</summary>
        static readonly Dictionary<(string, int, int), Entry> _state = new Dictionary<(string, int, int), Entry>();
        static List<Entry> StateNow() { var l = _state.Values.Where(e => e.Zone == TerrainMap.ZoneId).ToList(); return l.Count <= MaxState ? l : Enumerable.Range(0, MaxState).Select(i => l[(_cur + i) % l.Count]).ToList(); }
        public class In { public int Seq, X, Y; public byte Type; public string Look; }

        static List<Entry> Recent(float now) => _log.Where(e => now - e.At < 1.5f).Skip(System.Math.Max(0, _log.Count(e => now - e.At < 1.5f) - MaxSend)).ToList();
        /// <summary>Worst case bytes of the block (the enemy list leaves room for it).</summary>
        public static int NetReserve() => 1 + (Recent(Time.time).Count + StateNow().Count) * 29;
        public static void Write(BinaryWriter w)
        {
            var r = Recent(Time.time); var st = StateNow(); _cur += MaxState; w.Write((byte)(r.Count + st.Count));
            foreach (var e in r.Concat(st.Select(e => { e.Seq = 0; return e; }))) { w.Write(e.Seq); w.Write((short)e.X); w.Write((short)e.Y); w.Write(e.Type); w.Write(e.Look.Length > 16 ? e.Look.Substring(0, 16) : e.Look); }   // shortcut: looks over 16 chars are cut, none exist today (the harness checks)
        }
        public static List<In> Read(BinaryReader r)
        {
            var l = new List<In>(); int n = r.ReadByte();
            for (int i = 0; i < n; i++) l.Add(new In { Seq = r.ReadInt32(), X = r.ReadInt16(), Y = r.ReadInt16(), Type = r.ReadByte(), Look = r.ReadString() });
            return l;
        }
        /// <summary>On a client: apply each change once, oldest first (SetTileType also starts the animation).</summary>
        public static void Apply(List<In> l)
        {
            if (l == null) return;
            foreach (var e in l.OrderBy(x => x.Seq == 0 ? int.MaxValue : x.Seq))   // the standing state last, so a fresh change still plays its animation
            {
                if (e.Seq > 0 && e.Seq <= _seen) continue;
                _quiet = e.Seq == 0;   // Seq 0 = the host's standing state: apply only what differs, without the animation
                if (e.Seq > 0) _seen = e.Seq;
                string look = e.Look == "" ? null : e.Look;
                if ((e.Type & BoxBit) != 0) TerrainMap.OpenAt(e.X, e.Y);
                else if (e.Seq > 0 || TerrainMap.GetTile(e.X, e.Y).Type != (TileType)e.Type || TerrainMap.GetTile(e.X, e.Y).Look != look) TerrainMap.SetTileType(e.X, e.Y, (TileType)e.Type, look);
                _quiet = false;
            }
        }
        public static void ResetHost() { _log.Clear(); _state.Clear(); _cur = 0; }
        public static void ResetClient() { _seen = 0; Active.Clear(); }
    }
}
