// 2026-12-31 (Yan: "no room mixes old sprites and Blender art", "share the artstyle" with the bosses): a ROOM that is converted as a whole. Inside its walls every picture comes from its own sheet, in both looks of the map; an old one
// cannot get in, a look without a picture there draws nothing. First room: the Autopsy Theatre (ArtSource/blender/rooms: theatre.py makes the pictures, pack_theatre.py the sheet); then the whole of Sub-Station Depths, level 3, the eel's arena
// (sump.py, pack_sump.py). 64 px a tile, smooth, as the bosses are drawn.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>The sheets a converted map wears. (The morgue: the theatre has one of its own, everything else shares the other.)</summary>
        static readonly string[] MorgueSheets = { "skin_theatre", "skin_ward" }, SumpSheets = { "skin_sump" }, NoSheets = { };
        static string[] RoomSheetsOf(string zone) => RoomZone(zone) ? MorgueSheets : zone == LabLocks.Depths3 ? SumpSheets : zone != null && Maps.TryGetValue(zone, out var own) ? own : NoSheets;
        /// <summary>Maps with natural rock walls modelled as one surface (rooms/cavewall.py): that rock has sheets of its own, as many as pack_map.py wrote.</summary>
        static readonly (string zone, int sheets)[] RockMaps = { ("underground_labyrinth", 3), ("secret_cave", 2), ("smugglers_tunnel", 1), ("valley_mine", 1), ("deep_caverns", 1), ("loading_annex", 1) };
        /// <summary>Every other converted map, each with a sheet of its own (ArtSource/blender/rooms/pack_map.py), drawn the morgue's way. A map goes in here when all of it is converted.</summary>
        static readonly Dictionary<string, string[]> Maps = MapSheets(
            "sub_station_depths", "sub_station_depths_1", "sub_station_depths_2",
            "pumping_basement", "flooded_bunker", "camp_shelter", "maintenance_tunnels", "crusher_pit", "drydock_tunnels",
            "underground_bunker", "lattice_foundry", "lattice_foundry_lower", "secret_lab_alpha", "secret_lab_beta", "secret_lab_gamma",
            "reactor_core", "secret_cave", "smugglers_tunnel", "valley_mine", "deep_caverns", "loading_annex",
            "underground_labyrinth", "farmhouse_upper", "flats_2", "flats_3", "school_upper", "chapel_crypt",
            "siege_catacombs", "abandoned_cathedral", "stranded_ferry");
        static Dictionary<string, string[]> MapSheets(params string[] zones) { var d = new Dictionary<string, string[]>(); foreach (var z in zones) { int n = 0; foreach (var r in RockMaps) if (r.zone == z) n = r.sheets; var all = new string[1 + n]; for (int k = 0; k <= n; k++) all[k] = "skin_" + z + (k == 0 ? "" : k == 1 ? "_rock" : "_rock" + k); d[z] = all; } return d; }
        /// <summary>Is this map drawn by pack_map.py's sheet? (The harness walks them all.)</summary>
        public static IEnumerable<string> ConvertedMaps => Maps.Keys;
        static bool OnMap => TerrainMap.ZoneId != null && Maps.ContainsKey(TerrainMap.ZoneId);
        static bool IsRoomSheet(string atlas) => atlas == "skin_theatre" || atlas == "skin_ward" || atlas == "skin_sump" || atlas == "skin_over" || atlas == "skin_over_things" || atlas == "skin_over_trees" || atlas.StartsWith("skin_", StringComparison.Ordinal) && Maps.ContainsKey(atlas.Replace("_rock3", "").Replace("_rock2", "").Replace("_rock", "").Substring(5));
        static readonly (int x0, int y0, int x1, int y1) Room = (153, 5, 185, 33);      // its walls included (ArtSource/plans/autopsy_theatre.py)
        static bool RoomZone(string zone) => zone == OrderlyBoss.MorgueZone;
        /// <summary>Is this tile drawn from a converted place's own sheets?</summary>
        public static bool InRoom(int x, int y) => RoomZone(TerrainMap.ZoneId) || TerrainMap.ZoneId == LabLocks.Depths3 || OnMap;
        static bool InTheatre(int x, int y) => x >= Room.x0 && x <= Room.x1 && y >= Room.y0 && y <= Room.y1 && RoomZone(TerrainMap.ZoneId) || x == Room.x0 && y == Room.y1 + 1 && RoomZone(TerrainMap.ZoneId);      // and the wall tile under its south-west corner, whose top leans in
        /// <summary>A picture of the room's sheet by name, or null.</summary>
        static Spr RoomPic(string name) { var all = RoomSheetsOf(TerrainMap.ZoneId); for (int i = 0; i < all.Length; i++) if (LoadSkin(all[i]) is Dictionary<string, Spr> d && d.TryGetValue(name, out var s)) return s; return null; }

        /// <summary>What the game puts down by itself (a stash, a note): its old picture if the room has none, for a thing you can use must never be invisible. On the maps of pack_map.py anything at all: a boss may put down what nobody thought of.</summary>
        static Spr Loose(string l) => OnMap || l.StartsWith("stash_", StringComparison.Ordinal) || l == "papers" ? Get("p_" + l + "_0") : null;

        /// <summary>What stands on a tile of the room: a wall, a door, a piece of furniture (r_&lt;look&gt;_&lt;variant&gt;), or one of the hive's or the floor's pictures, which know their own place.</summary>
        static bool RoomAt(int x, int y, TerrainTile t, string l, out Standing st)
        {
            st = default; if (TerrainMap.ZoneId == LabLocks.Depths3) return SumpAt(x, y, t, l, out st);
            if (!InTheatre(x, y)) return WardAt(x, y, t, l, out st);
            if (x == Room.x0 || x == Room.x1 || y == Room.y0 || y >= Room.y1)
            {
                var w = t.Type == TileType.DoorOpen ? null : RoomPic(t.Type == TileType.Door ? "r_door" : $"w_at_{x}_{Math.Min(y, Room.y1)}"); if (w == null) return false;
                st = new Standing { Spr = w, CellX = x, CellY = y, Fades = true, X = x * Px + 8, Y = y * Px + Px - 1 }; return true;
            }
            if (l == null) return false;
            if (l.StartsWith("hivepart_", StringComparison.Ordinal))
            {
                var q = l.Split('_'); var h = RoomPic($"p_hive_{q[1]}_{Hive.StateOf(q[1])}_{q[2]}"); if (h == null) return false;
                st = new Standing { Spr = h, CellX = x, CellY = y, Fades = h.Tall, X = h.ShDx, Y = h.ShDy }; return true;
            }
            if (l == "medcabinet" && t.Opened) l = "medcabinet_open";
            if (l == "pew_m") l += LookAt(x - 1, y) != "pew_m" ? "_l" : LookAt(x + 1, y) != "pew_m" ? "_r" : H01(x, y, 21) < .4f ? "_m" : H01(x, y, 22) < .5f ? "_n" : "_o";
            var s = RoomPic("r_" + l + "_" + (int)(H01(x, y, 3) * 3f)) ?? RoomPic("r_" + l + "_0") ?? Loose(l); if (s == null) return false;
            st = new Standing { Spr = s, CellX = x, CellY = y, Fades = s.Tall, X = x * Px + 8 + (PairWide.Contains(l) ? 8 : 0), Y = y * Px + 13 - (WallHung.Contains(l) ? 13 : 0), SortOff = l.StartsWith("vent_floor", StringComparison.Ordinal) ? -13 : 0 }; return true;
        }

        static readonly HashSet<string> Lies = new HashSet<string> { "blood", "splat", "bloodtrail", "oil", "papers", "glass", "bones", "grime", "cablerun", "floordrain", "scorch" };
        /// <summary>The morgue outside the theatre (ArtSource/blender/rooms/ward.py, pack_ward.py) and every map of pack_map.py: which picture a tile wears was decided when the sheet was packed, so here it is only looked up. Floors and dirt are carried by tiles that have no picture of their own (solid rock, deep water).</summary>
        static bool WardAt(int x, int y, TerrainTile t, string l, out Standing st)
        {
            st = default; Spr s; string at = x + "_" + y; if (l == "") l = null;
            if (t.Type == TileType.Solid) s = RoomPic("w_at_" + at) ?? Carried(x, y);
            else if (t.Type == TileType.Door) s = RoomPic("d_" + at) ?? (l != null && l.EndsWith("_on", StringComparison.Ordinal) ? RoomPic("n_" + at + "_on") : null) ?? RoomPic("n_" + at);
            else if (t.Type == TileType.DoorOpen) s = RoomPic("o_" + at);
            else
            {
                if (l == null || l == "deepwater") { s = Carried(x, y); if (s == null) return false; st = new Standing { Spr = s, CellX = x, CellY = y, X = s.ShDx, Y = s.ShDy }; return true; }
                string of = t.Opened ? l + "_open" : l;
                s = t.Opened ? null : RoomPic("a_" + l + "_" + at);
                if (s == null)
                {
                    if (l.StartsWith("pew_", StringComparison.Ordinal)) of = "pew_m_" + l.Substring(4);      // the theatre's benches
                    else if (l.StartsWith("desk_", StringComparison.Ordinal)) of = "desk_tipped";
                    s = RoomPic("m_" + of + "_0") ?? RoomPic("r_" + of + "_0") ?? RoomPic("m_" + l + "_0") ?? RoomPic("r_" + l + "_0") ?? Loose(l); if (s == null) return false;
                    st = new Standing { Spr = s, CellX = x, CellY = y, Fades = s.Tall, X = x * Px + 8, Y = y * Px + 13, SortOff = Lies.Contains(l) ? -y * Px - 113 : 0 }; return true;
                }
            }
            if (s == null) return false;
            st = new Standing { Spr = s, CellX = x, CellY = y, Fades = s.Tall, X = s.ShDx, Y = s.ShDy }; return true;
        }

        /// <summary>What lies on the ground somewhere on the map and is kept by this tile. The water goes once it is pumped out.</summary>
        static Spr Carried(int x, int y) { string n = "p_ward_" + (y * _w + x); return y == 0 && OnMap && LabLocks.Drained(TerrainMap.ZoneId) ? RoomPic(n + "_dry") ?? RoomPic(n) : RoomPic(n); }

        const int SumpGround = 16;      // the water, the floors: big pictures that know their own place, carried by the first tiles of the map's top row (solid, nothing of their own there)
        /// <summary>The eel's arena: everything that stands still is one drawing of the whole place, cut up by tile (s_x_y); what can change has its own: water that drains, grating (g_x_y_state), doors (d_x_y), looks (r_look).</summary>
        static bool SumpAt(int x, int y, TerrainTile t, string l, out Standing st)
        {
            st = default; Spr s; string at = x + "_" + y;
            if (y == 0 && x < SumpGround) s = LabLocks.Drained(LabLocks.Depths3) ? RoomPic($"p_pit_{x}_dry") ?? RoomPic("p_pit_" + x) : RoomPic("p_pit_" + x);
            else if (t.Type == TileType.Door || t.Type == TileType.DoorOpen) s = RoomPic(t.Type == TileType.Door ? "d_" + at : "d_" + at + "_open");
            else if (l != null && (RoomPic("r_" + (l == "pole" && x > 27 ? "pole_east" : l) + "_0") ?? Loose(l)) is Spr own)      // (each pole's cable runs to the nearer side)
                { st = new Standing { Spr = own, CellX = x, CellY = y, Fades = own.Tall, X = x * Px + 8, Y = y * Px + 13, SortOff = l == "blood" ? -y * Px - 113 : 0 }; return true; }
            else { int g = Sump.State(x, y); s = g >= 0 ? RoomPic($"g_{at}_{(g == 2 ? "gone" : g == 1 ? "bent" : "whole")}") : RoomPic("s_" + at); }
            if (s == null) return false;
            st = new Standing { Spr = s, CellX = x, CellY = y, Fades = s.Tall, X = s.ShDx, Y = s.ShDy }; return true;
        }

        /// <summary>The room's steel doors run back into the wall: the leaf gets shorter from its near end.</summary>
        static Sprite[] RoomDoorFrames(int x, int y, bool opening)
        {
            var d = InTheatre(x, y) ? RoomPic("r_door") : RoomPic($"d_{x}_{y}"); if (d == null) return null; string key = d.Name + "|" + opening; if (_doorFrames.TryGetValue(key, out var have)) return have;
            var res = new Sprite[DoorAnim.Frames];
            for (int k = 0; k < res.Length; k++)
            {
                int cut = Mathf.Clamp(Mathf.RoundToInt(DoorAnim.Progress(opening, k) * d.H), 0, d.H - 1); var rect = new Rect(d.X, d.SrcH - d.Y - d.H + cut, d.W, d.H - cut);
                res[k] = Sprite.Create(d.Tex, rect, new Vector2((d.PvX + 0.5f) / d.W, (d.H - d.PvY - 1f - cut) / (d.H - cut)), Px * d.S, 0, SpriteMeshType.FullRect, Vector4.zero, false, new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = d.Nrm } });
            }
            return _doorFrames[key] = res;
        }

        /// <summary>Harness: a see-through picture laid on the ground under everything that stands (ComposePreviewAt's own size and order), to look at art before it is wired in (Tools/render, LAY=).</summary>
        public static Color32[] PreviewUnder;
        /// <summary>Harness: a part of the map (tiles) at n pixels a map pixel, every sprite at its own density.</summary>
        public static Color32[] ComposePreviewAt(string zoneId, int n, int x0, int y0, int x1, int y1)
        {
            var px = ComposePreview(zoneId); if (px == null) return null; int W = _w * Px, H = _h * Px, w = (x1 - x0) * Px * n, h = (y1 - y0) * Px * n, ox = x0 * Px * n, oy = y0 * Px * n; var o = new Color32[w * h];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) o[(h - 1 - j) * w + i] = px[(H - 1 - (oy + j) / n) * W + (ox + i) / n];
            if (PreviewUnder != null && PreviewUnder.Length == o.Length) for (int i = 0; i < o.Length; i++) if (PreviewUnder[i].a != 0) o[i] = Over(o[i], PreviewUnder[i]);
            var all = new List<Standing>(); for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) if (StandingAt(x, y, out var st)) all.Add(st);
            all.Sort((a, b) => a.Sort != b.Sort ? a.Sort.CompareTo(b.Sort) : a.X.CompareTo(b.X));
            var roofs = new List<RoofView.Building>(); if (!NoRoofs && !_interior) { RoofView.Find(); roofs.AddRange(RoofView.Buildings); roofs.Sort((a, b) => RoofView.SortOf(a).CompareTo(RoofView.SortOf(b))); } int ro = 0; var layer = roofs.Count > 0 ? new Color32[W * H] : null;
            void Roof(RoofView.Building b)                                     // a roof hides what sorts before it, as in the game
            {
                RoofView.PaintInto(layer, b); int l = Math.Max(0, (b.X0 - 4) * Px), r = Math.Min(W, (b.X1 + 5) * Px), t = Math.Max(0, (b.Y0 - 7) * Px), d = Math.Min(H, (b.Y1 + 5) * Px);
                for (int y = t; y < d; y++) for (int x = l; x < r; x++) { int q = (H - 1 - y) * W + x; var c = layer[q]; if (c.a == 0) continue; layer[q] = default; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int oxp = x * n + i - ox, oyp = y * n + j - oy; if (oxp >= 0 && oyp >= 0 && oxp < w && oyp < h) o[(h - 1 - oyp) * w + oxp] = new Color32(c.r, c.g, c.b, 255); } }
            }
            foreach (var st in all)
            {
                while (ro < roofs.Count && RoofView.SortOf(roofs[ro]) < st.Sort) Roof(roofs[ro++]);
                var s = st.Spr; int k = n / s.S, left = k * (s.S * st.X + s.S / 2 - s.PvX) - ox, top = k * (s.S * (st.Y + 1) - 1 - s.PvY) - oy;
                if (Creep.PreviewAt >= 0f && Creep.Of(s.Name) is Creep.Piece cr)      // the overgrowth as it lies at that moment
                {
                    var dx = new float[256]; var dy = new float[256]; var gl = new float[256]; Creep.Pose(cr, Creep.PreviewAt, dx, dy, gl);
                    for (int j = Math.Max(-16, -top); j < s.H * k + 16 && top + j < h; j++) for (int i = Math.Max(-16, -left); i < s.W * k + 16 && left + i < w; i++) { Creep.Source(cr, s.S, (i + .5f) / k, (j + .5f) / k, dx, dy, gl, out int sx, out int sy, out float tone); if (sx < 0 || sy < 0 || sx >= s.W || sy >= s.H) continue; var c = At(s, sx, sy); c = new Color32((byte)(c.r * tone), (byte)(c.g * tone), (byte)(c.b * tone), c.a); if (c.a != 0) { int q = (h - 1 - top - j) * w + left + i; o[q] = Over(o[q], c); } }
                    continue;
                }
                for (int j = Math.Max(0, -top); j < s.H * k && top + j < h; j++) for (int i = Math.Max(0, -left); i < s.W * k && left + i < w; i++) { var c = At(s, i / k, j / k); if (c.a != 0) { int q = (h - 1 - top - j) * w + left + i; o[q] = Over(o[q], c); } }
            }
            while (ro < roofs.Count) Roof(roofs[ro++]);
            return o;
        }
    }
}
