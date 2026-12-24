using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    /// <summary>2026-12-24 (Yan: the outline "doesn't read as light"): two ways to make the Elder Gaunt readable, both off until he picks. OnHim = a dim cold light over him. Spots = glowing fungi and cracks in the
    /// Gaunt Arena, placed from the walls only, so every player gets the same ones without anything on the wire. F2 (dev) steps none / him / spots / both.</summary>
    public static class GauntGlow
    {
        public static bool OnHim, Spots;
        public static void Cycle()
        {
            int s = ((OnHim ? 1 : 0) + (Spots ? 2 : 0) + 1) % 4; OnHim = (s & 1) != 0; Spots = (s & 2) != 0;
            GameLog.Write($"[DEV] Gaunt light: on him {(OnHim ? "on" : "off")}, cavern spots {(Spots ? "on" : "off")}");
        }

        public struct Spot { public int X, Y; public bool Crack; }
        const int Cell = 9, HalfW = 36, HalfH = 27;
        static readonly List<Spot> _spots = new List<Spot>();
        static List<LandmarkInstance> _for;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { OnHim = Spots = false; _spots.Clear(); _for = null; }

        static int Hash(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177u; return (int)((h ^ (h >> 16)) & 0x7fffffff); } }
        static bool Wall(int x, int y) => TerrainMap.GetTile(x, y) is TerrainTile t && t.Type == TileType.Solid;

        /// <summary>The arena's spots (empty elsewhere). One per 9x9 cell: a fungus on a tile beside a cave wall, or in one open cell in three a crack. Boulders are never looked at (they break in the fight).</summary>
        public static List<Spot> In()
        {
            var marks = TerrainMap.Landmarks; if (ReferenceEquals(marks, _for)) return _spots;
            _for = marks; _spots.Clear();
            var a = TerrainMap.ZoneId == Tier3Annex.Zone && marks != null ? marks.Find(l => l.Name == Tier3Annex.Arena) : null; if (a == null) return _spots;
            for (int cy = a.Y - HalfH; cy < a.Y + HalfH; cy += Cell)
                for (int cx = a.X - HalfW; cx < a.X + HalfW; cx += Cell)
                {
                    int start = Hash(cx, cy) % (Cell * Cell); bool found = false;
                    for (int k = 0; k < Cell * Cell && !found; k++)
                    {
                        int i = (start + k * 7) % (Cell * Cell), x = cx + i % Cell, y = cy + i / Cell;
                        if (TerrainMap.GetTile(x, y) == null || Wall(x, y) || !(Wall(x - 1, y) || Wall(x + 1, y) || Wall(x, y - 1) || Wall(x, y + 1))) continue;
                        _spots.Add(new Spot { X = x, Y = y }); found = true;
                    }
                    if (found || Hash(cy, cx) % 3 != 0) continue;
                    int px = cx + start % Cell, py = cy + start / Cell; if (TerrainMap.GetTile(px, py) != null && !Wall(px, py)) _spots.Add(new Spot { X = px, Y = py, Crack = true });
                }
            return _spots;
        }
    }
}
