// 2027-01-01 (Yan: "then go onto fixing the overworld", "Everything must follow the artstyle"): the six big maps in the same look as the converted dungeons. Props, trees, decals and grounds come under today's own names from one shared
// set of sheets (skin_over the walls, skin_over_ground, skin_over_things, skin_over_trees: ArtSource/blender/rooms/pack_over.py, WorldArt.Get finds them first), so what stands where, how it spreads, sways and is pushed stays as it was. Walls do not: today's are a picture per shape and neighbour, here they
// are a few pieces chosen by what lies round the tile, as in the dungeons. A side that faces south shows its front, the rest of a wall its top. Bonfire Village keeps its own houses (skin_village).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        const string OverSheet = "skin_over+skin_over_ground+skin_over_things+skin_over_trees";
        static bool _over;                                                      // the map being drawn wears it (ChooseSkin)
        /// <summary>Is the map being drawn one of the converted open ones?</summary>
        public static bool OpenLook => _over;
        /// <summary>Does the picture cover this map pixel? In Unity the big sheets' pixels are on the card only; s.Solid says it then.</summary>
        static bool Covers(Spr s, int x, int y) => _over && s.Solid != null ? SolidAt(s, x, y) : AtM(s, x, y).a >= 128;
        /// <summary>A wall's picture: its top 16 rows are depth, not height.</summary>
        static bool WallPic(Spr s) => s.Name.StartsWith("w_", StringComparison.Ordinal) || _over && s.Name.StartsWith("k_", StringComparison.Ordinal) && !s.Name.StartsWith("k_mass", StringComparison.Ordinal);
        static readonly HashSet<string> Timbered = new HashSet<string> { "plank", "driftwood" };

        /// <summary>A wall, a window, a cliff, a thicket: something a room or a path ends at, doors included.</summary>
        static bool OverWallish(int x, int y)
        {
            if (x < 0 || y < 0 || x >= _w || y >= _h) return true; var t = TileAt(x, y); if (t.Type == TileType.Door || t.Type == TileType.DoorOpen) return true;
            string l = _look[y * _w + x]; return t.Type == TileType.Solid && l != null && (BuiltWall.Contains(l) || Mass.Contains(l) || l == "window" || l == "metaldoor");
        }
        static bool OverDoor(int x, int y) { if (x < 0 || y < 0 || x >= _w || y >= _h) return false; var t = TileAt(x, y).Type; return t == TileType.Door || t == TileType.DoorOpen; }
        /// <summary>A door in a wall that runs north and south: seen from above.</summary>
        static bool OverSideDoor(int x, int y) => OverDoor(x, y) && OverWallish(x, y - 1) && OverWallish(x, y + 1) && !(OverWallish(x - 1, y) && OverWallish(x + 1, y));
        /// <summary>Does this tile of a wall show its front?</summary>
        static bool OverFace(int x, int y) => y + 1 < _h && OverWallish(x, y) && (!OverWallish(x, y + 1) || OverDoor(x, y) && !OverSideDoor(x, y)) && !OverSideDoor(x, y) && !OverSideDoor(x, y + 1);
        static string OverMaterial(int x, int y) { string l = _look[y * _w + x]; return l != null && BuiltWall.Contains(l) ? l : HostMaterial(x, y); }
        static int OverHeight(string mat) => RoofView.TwoStorey.Contains(mat) ? 40 : 28;

        /// <summary>The set a wall's front comes from: its material out of doors, paper or tiles inside a house.</summary>
        static string OverKit(int x, int y, string mat)
        {
            int below = Math.Min(y + 1, _h - 1) * _w + x; bool inside = _outside != null && !_outside[below] && GroundKinds.Indoor(_ground[below]);
            if (inside && !Timbered.Contains(mat) && mat != "metal" && mat != "hull" && mat != "container" && mat != "gothic") return "in" + OverHeight(mat) + (_ground[below] == GroundType.Floor ? "_house" : "_rooms");
            if (mat != "container") return mat;
            while (x > 0 && _look[y * _w + x - 1] == "container") x--; while (y > 0 && _look[(y - 1) * _w + x] == "container") y--;      // one container, one colour
            return "container" + (H01(x, y, 91) < .4f ? "" : H01(x, y, 91) < .7f ? "b" : "c");
        }

        /// <summary>The converted picture for a wall, window or door drawn today as `old`, or null to keep that (the village's own houses).</summary>
        static Spr OverWall(int x, int y, TerrainTile t, string l, bool open)
        {
            if (!_over || TerrainMap.ZoneId == "perimeter" && x >= KitArea.X0 && y >= KitArea.Y0 && x <= KitArea.X1 && y <= KitArea.Y1) return null;
            bool door = t.Type == TileType.Door || t.Type == TileType.DoorOpen;
            if (!door && l != null && Mass.Contains(l))
            {
                if (l != "cliff" && l != "sandstone") return Get($"k_mass_{l}_{(int)(H01(x, y, 92) * 6f)}");
                bool Open(int a, int b) => a >= 0 && b >= 0 && a < _w && b < _h && !OverWallish(a, b); int m = (Open(x - 1, y) ? 1 : 0) | (Open(x + 1, y) ? 2 : 0) | (Open(x, y - 1) ? 4 : 0);
                return Open(x, y + 1) ? Get($"k_rface_{m}_{x % 8}") : Get($"k_rtop_{m}_{(int)(H01(x, y, 92) * 4f)}");
            }
            if (OverSideDoor(x, y)) return Get(open ? "k_side_open" : Timbered.Contains(HostMaterial(x, y)) || t.Look == null || t.Look == "dx_plank" || t.Look == "front" ? "k_side_wood" : "k_side_steel");
            string mat = door || l == "window" || l == "metaldoor" ? HostMaterial(x, y) : l; int h = OverHeight(mat); string cap = Timbered.Contains(mat) ? "timber" : "cap";
            if (!OverFace(x, y)) return Get($"k_{cap}{h}_{x % 4}_{y % 4}");      // its top, as high as its front: a roof lies between them
            string kit = OverKit(x, y, mat);
            if (door || l == "metaldoor") { string face = door ? t.Look ?? "door" : "metal", end = open ? "_open" : ""; return Get($"k_{kit}_{face}{end}") ?? Get($"k_{kit}_{(face.EndsWith("_l", StringComparison.Ordinal) ? "door_l" : face.EndsWith("_r", StringComparison.Ordinal) ? "door_r" : "door")}{end}") ?? Get($"k_{kit}_door{end}"); }
            bool room = kit.StartsWith("in", StringComparison.Ordinal); float roll = H01(x, y, 93);
            int q = l == "window" ? 5 : t.Damage > 0 || Ruined(x, y, l) && roll < .12f ? 3 : !room && h == 40 && x % 2 == 0 && H01(x, y, 44) < .75f ? 6 : roll < .88f ? (int)(H01(x, y, 94) * 3f) : H01(x, y, 94) < .4f ? 3 : 4;
            return Get($"k_{kit}_{q}");
        }
    }
}
