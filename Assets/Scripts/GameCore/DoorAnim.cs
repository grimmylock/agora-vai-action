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
        public class Run { public int X, Y; public bool Opening; public float T0; public string Face; public Sprite[] Sprites; public bool Built; }
        public static readonly List<Run> Active = new List<Run>();

        static bool IsDoor(TileType t) => t == TileType.Door || t == TileType.DoorOpen;

        /// <summary>Called by TerrainMap.SetTileType with the old and new state of a tile.</summary>
        public static void Changed(int x, int y, TileType ot, string ol, TileType nt, string nl)
        {
            if (!IsDoor(ot) && !IsDoor(nt)) return;
            float now = Time.time;
            if (Net.Mode == Net.Role.Host) { _log.RemoveAll(e => now - e.At > 1.5f); _log.Add(new Entry { Seq = ++_seq, X = x, Y = y, Type = (byte)nt, Look = nl ?? "", At = now }); }
            Active.RemoveAll(r => now - r.T0 > Dur + 1f || r.X == x && r.Y == y);
            if (ot == TileType.Door && nt == TileType.DoorOpen && nl != "broken") Active.Add(new Run { X = x, Y = y, Opening = true, T0 = now, Face = ol });
            else if (ot == TileType.DoorOpen && ol != "broken" && nt == TileType.Door) Active.Add(new Run { X = x, Y = y, Opening = false, T0 = now, Face = nl });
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
        public static Color32[] Frame(Color32[] closed, Color32[] open, int w, int h, string kind, float p)
        {
            var f = (Color32[])open.Clone(); int x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (!Same(closed[y * w + x], open[y * w + x])) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
            if (x1 < 0 || p >= 1f) return f;
            int bw = x1 - x0 + 1, bh = y1 - y0 + 1;
            void Put(int sx, int sy, int dx, int dy) { var c = closed[sy * w + sx]; if (c.a > 0) f[dy * w + dx] = c; }
            if (kind == "swing") { int wd = Mathf.RoundToInt(bw * (1f - p)); for (int i = 0; i < wd; i++) for (int y = y0; y <= y1; y++) Put(x0 + i * bw / wd, y, x1 - wd + 1 + i, y); }
            else if (kind == "side") { int sh = Mathf.RoundToInt(bw * p); for (int x = x0 + sh; x <= x1; x++) for (int y = y0; y <= y1; y++) Put(x, y, x - sh, y); }
            else { int hd = Mathf.RoundToInt(bh * (1f - p)); for (int i = 0; i < hd; i++) for (int x = x0; x <= x1; x++) Put(x, y0 + i * bh / hd, x, y0 + i); }
            return f;
        }

        /// <summary>Progress (0 closed .. 1 open) shown by frame i of a run.</summary>
        public static float Progress(bool opening, int i) { float p = i / (float)(Frames - 1); return opening ? p : 1f - p; }

        // ---------------------------------------------------------------- co-op: door tile changes on the wire
        struct Entry { public int Seq, X, Y; public byte Type; public string Look; public float At; }
        static readonly List<Entry> _log = new List<Entry>(); static int _seq, _seen; const int MaxSend = 4;
        public class In { public int Seq, X, Y; public byte Type; public string Look; }

        static List<Entry> Recent(float now) => _log.Where(e => now - e.At < 1.5f).Skip(System.Math.Max(0, _log.Count(e => now - e.At < 1.5f) - MaxSend)).ToList();
        /// <summary>Worst case bytes of the block (the enemy list leaves room for it).</summary>
        public static int NetReserve() => 1 + Recent(Time.time).Count * 29;
        public static void Write(BinaryWriter w)
        {
            var r = Recent(Time.time); w.Write((byte)r.Count);
            foreach (var e in r) { w.Write(e.Seq); w.Write((short)e.X); w.Write((short)e.Y); w.Write(e.Type); w.Write(e.Look.Length > 16 ? e.Look.Substring(0, 16) : e.Look); }   // shortcut: looks over 16 chars are cut, none exist today (the harness checks)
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
            foreach (var e in l.OrderBy(x => x.Seq)) { if (e.Seq <= _seen) continue; _seen = e.Seq; TerrainMap.SetTileType(e.X, e.Y, (TileType)e.Type, e.Look == "" ? null : e.Look); }
        }
        public static void ResetHost() { _log.Clear(); }
        public static void ResetClient() { _seen = 0; Active.Clear(); }
    }
}
