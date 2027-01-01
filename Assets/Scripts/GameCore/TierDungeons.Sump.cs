// Written by ArtSource/plans/depths_v3_3.py --write: what stands in Sub-Station Depths, level 3 (the eel's arena). Do not edit by hand.
namespace GameCore
{
    public static partial class TierDungeons
    {
        internal static readonly (int x, int y, int w, int h, TileType type, string look)[] SumpPieces =
        {
            (3, 17, 2, 2, TileType.HardCover, "pit_pump"),
            (3, 23, 2, 2, TileType.HardCover, "pit_pump"),
            (3, 29, 2, 2, TileType.HardCover, "pit_pump"),
            (3, 35, 2, 2, TileType.HardCover, "pit_pump"),
            (48, 14, 5, 2, TileType.HardCover, "pit_crane"),
            (55, 24, 1, 6, TileType.HardCover, "pit_rack"),
            (4, 4, 3, 2, TileType.HardCover, "pit_genset"),
            (9, 3, 2, 1, TileType.HardCover, "pit_fuel"),
            (12, 3, 1, 2, TileType.HardCover, "pit_board"),
            (3, 7, 2, 1, TileType.ScatterCover, "pit_barrels"),
            (12, 7, 1, 1, TileType.ScatterCover, "pit_crates"),
            (19, 7, 4, 1, TileType.HardCover, "pit_console"),
            (33, 7, 4, 1, TileType.HardCover, "pit_console"),
            (26, 5, 3, 1, TileType.ScatterCover, "pit_table"),
            (20, 3, 3, 1, TileType.HardCover, "pit_panel"),
            (31, 3, 3, 1, TileType.HardCover, "pit_panel"),
            (38, 3, 2, 1, TileType.HardCover, "pit_lockers"),
            (44, 4, 2, 2, TileType.HardCover, "pit_cage"),
            (47, 4, 2, 2, TileType.HardCover, "pit_cage"),
            (50, 4, 2, 2, TileType.HardCover, "pit_cage"),
            (45, 7, 1, 1, TileType.HardCover, "pit_vat"),
            (49, 7, 1, 1, TileType.HardCover, "pit_vat"),
            (52, 7, 1, 1, TileType.ScatterCover, "pit_crates"),
            (3, 12, 2, 1, TileType.ScatterCover, "pit_crates"),
            (13, 12, 1, 1, TileType.ScatterCover, "pit_barrels"),
            (16, 12, 1, 1, TileType.ScatterCover, "pit_coil"),
            (12, 43, 2, 1, TileType.ScatterCover, "pit_crates"),
            (31, 44, 4, 2, TileType.HardCover, "pit_boat"),
            (40, 43, 2, 1, TileType.ScatterCover, "pit_barrels"),
            (20, 5, 1, 1, TileType.Empty, "light"),
            (36, 5, 1, 1, TileType.Empty, "light"),
            (7, 7, 1, 1, TileType.Empty, "light"),
            (47, 7, 1, 1, TileType.Empty, "light"),
            (6, 12, 1, 1, TileType.Empty, "light"),
            (17, 21, 1, 1, TileType.Empty, "redlight"),
            (37, 21, 1, 1, TileType.Empty, "redlight"),
            (17, 33, 1, 1, TileType.Empty, "redlight"),
            (37, 33, 1, 1, TileType.Empty, "redlight"),
            (9, 43, 1, 1, TileType.Empty, "redlight"),
            (47, 43, 1, 1, TileType.Empty, "redlight"),
            (21, 6, 1, 1, TileType.Empty, "blood"),
            (32, 6, 1, 1, TileType.Empty, "blood"),
        };
        static void Sump(TerrainCanvas c) { foreach (var (x, y, w, h, type, look) in SumpPieces) for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) c.Put(x + i, y + j, type, look); }
    }
}
