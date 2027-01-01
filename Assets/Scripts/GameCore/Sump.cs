// 2026-12-31 (Yan: the eel's "arena should be remade just like the orderlies was, to fit the fight"): what can break in Sub-Station Depths, level 3. The fight calls these on every machine (EelArena, EelDeck);
// the plan is ArtSource/plans/depths_v3_3.py, the pictures ArtSource/blender/rooms/sump.py, the drawing WorldArt.Room.cs.
namespace GameCore
{
    public static class Sump
    {
        public const string Bent = "grating_bent", Gone = "grating_gone", Stump = "pole_stump";
        static bool Here => TerrainMap.ZoneId == LabLocks.Depths3;
        /// <summary>The seven tiles where the walkway meets the deck, and the walkway: they bend and never go, so nobody is cut off.</summary>
        public static bool Holds(int x, int y) => x <= 16 && y <= 20 || y <= 20 && x == 17 || y == 20 && x == 18;
        /// <summary>A tile of the live grating: 0 whole, 1 bent, 2 gone; -1 = no grating.</summary>
        public static int State(int x, int y) { var t = Here && x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height ? TerrainMap.GetTile(x, y) : null; return t == null ? -1 : t.Look == Gone ? 2 : t.Look == Bent ? 1 : t.Ground == GroundType.Grate && t.Look == null ? 0 : -1; }
        /// <summary>Sets a grating tile at least this far gone; never mends one. Gone is deep water: nobody enters it until the pit is drained. Whoever stands there is the caller's to move. True if it changed.</summary>
        public static bool Break(int x, int y, int to)
        {
            int now = State(x, y); if (now < 0) return false; if (to > 1 && Holds(x, y)) to = 1; if (to <= now) return false;
            TerrainMap.SetTileType(x, y, to > 1 ? TileType.Difficult : TileType.Empty, to > 1 ? Gone : Bent); return true;
        }
        /// <summary>The deck as it was before the fight: grating whole, poles standing (the eel won, or nobody finished it).</summary>
        public static void Mend()
        {
            if (!Here) return; for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++) if (TerrainMap.GetTile(x, y)?.Look is string l) { if (l == Bent || l == Gone) TerrainMap.SetTileType(x, y, TileType.Empty, null); else if (l == Stump) { TerrainMap.SetTileType(x, y, TileType.Solid, "pole"); LightMap.Forget(); } }
        }
        /// <summary>A pole torn out: a stump you can walk over, and its lamp is dark. True if one stood there.</summary>
        public static bool Fell(int x, int y)
        {
            if (!Here || TerrainMap.GetTile(x, y)?.Look != "pole") return false;
            TerrainMap.SetTileType(x, y, TileType.Difficult, Stump); LightMap.Forget(); return true;
        }
    }
}
