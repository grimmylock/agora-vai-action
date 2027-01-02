// 2027-01-02: map 3 (Scavengers' Hub + Rail-Yards) as its own 240x260 TEST map, reached from the Testing Ground.
// Coordinates are the drawing's (ArtSource/maps/specs.py, 'hub'). Today's Tier 3 (TierMaps.cs), its story and its
// saves are not touched. No people, traders or stashes: it is for walking and judging.
using System;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const string HubTestZone = "hub_rail_test";
        /// <summary>The dungeon entered from the test map. Its way back is Tier 3's; ZoneTravel sends a tester back here.</summary>
        public static readonly string[] HubTestWays = { "maintenance_tunnels" };

        /// <summary>The road, and the ways the harness walks end to end.</summary>
        public static readonly (int x, int y)[] HtRoad = { (132, 259), (132, 225), (122, 200), (112, 176), (100, 160), (90, 150), (90, 110), (102, 84), (100, 48), (90, 24), (90, 0) },
            HtLake = { (90, 150), (64, 156), (32, 150), (0, 150) };
        /// <summary>The drawing's slanting lines. The track pieces have no diagonal, so the tiles step along them (Steps).</summary>
        public static readonly (int x, int y)[][] HtRail =
        {
            new[] { (182, 259), (204, 215), (226, 170), (239, 150) }, new[] { (0, 210), (60, 184), (122, 154), (180, 106), (239, 62) },
            new[] { (60, 184), (110, 140), (150, 106), (239, 48) }, new[] { (122, 154), (150, 130), (200, 104), (239, 90) },
            new[] { (60, 130), (96, 170) }, new[] { (60, 130), (36, 113) }, new[] { (60, 130), (42, 150) }, new[] { (60, 130), (61, 106) },
            new[] { (0, 90), (24, 66), (56, 52), (60, 44) },
        };

        /// <summary>A slanting line as runs of at most 12 along its longer axis, each followed by one cross leg: every tile touches the next by a side.</summary>
        static System.Collections.Generic.IEnumerable<(int x, int y)> Steps((int x, int y)[] line)
        {
            for (int i = 0; i + 1 < line.Length; i++)
            {
                var (x, y) = line[i]; var (tx, ty) = line[i + 1];
                int dx = tx - x, dy = ty - y, n = Math.Max(1, (Math.Max(Math.Abs(dx), Math.Abs(dy)) + 11) / 12);
                bool wide = Math.Abs(dx) >= Math.Abs(dy);
                int cx = x, cy = y;
                for (int s = 1; s <= n; s++)
                {
                    int nx = x + dx * s / n, ny = y + dy * s / n;
                    while (wide ? cx != nx : cy != ny) { yield return (cx, cy); if (wide) cx += Math.Sign(dx); else cy += Math.Sign(dy); }
                    while (wide ? cy != ny : cx != nx) { yield return (cx, cy); if (wide) cy += Math.Sign(dy); else cx += Math.Sign(dx); }
                }
                yield return (tx, ty);
            }
        }

        public static MapLayout HubTest()
        {
            const int W = 240, H = 260;
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed(HubTestZone));
            c.FillAll(Empty, 0);
            // the yards: the slanting band of ballast between the drawing's two corners
            bool Yards(int x, int y) => y > 165 - x * 145 / 240 && y < 235 - x * 125 / 240;
            bool Wood(int x, int y)
            {
                float wob = (c.Noise(x, y, 9f, 61) - 0.5f) * 0.6f;
                foreach (var (ex, ey, rx, ry) in new[] { (40, 40, 48, 40), (30, 244, 44, 18), (205, 225, 40, 40), (222, 20, 24, 20) })
                { float dx = (x - ex) / (float)rx, dy = (y - ey) / (float)ry; if (dx * dx + dy * dy < 1f + wob) return true; }
                return false;
            }
            c.PaintWhere(Grass, (x, y) => true);
            c.PaintNoise(DarkGrass, 20f, 0.55f, 65);
            c.PaintNoise(Dirt, 16f, 0.66f, 63);
            c.PaintWhere(Gravel, Yards);
            c.PaintNoise(Dirt, 14f, 0.6f, 67, Yards);
            c.PaintWhere(DarkGrass, Wood);
            WildEdge(c, (x, y) => "foliage", 2, 4);

            // ---- roads and tracks (before the places: they clear and keep their own ground)
            c.Road(5, Asphalt, HtRoad);
            c.Road(4, Asphalt, HtLake);
            c.Road(2, Dirt, (119, 192), (130, 188), (140, 188));                                  // the Hub's gate
            c.Road(2, Dirt, (94, 130), (74, 128), (66, 130));                                     // the roundhouse
            c.Road(3, Dirt, (102, 84), (140, 70), (150, 68));                                     // the containers
            c.Road(2, Dirt, (110, 152), (122, 159));                                              // the culvert

            // ---- the embankment: two rock banks under the lines. The road goes through the gap; the culvert is cut in the piece between (after the roads, so it never stands on one)
            foreach (var bank in new[] { new[] { (0, 222), (60, 196), (112, 160) }, new[] { (132, 148), (180, 112), (239, 80) }, new[] { (112, 160), (132, 154) } })
                for (int i = 0; i + 1 < bank.Length; i++)
                {
                    var (ax, ay) = bank[i]; var (bx, by) = bank[i + 1]; int n = Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay));
                    for (int s = 0; s <= n; s++)
                    {
                        int x = ax + (bx - ax) * s / n, y = ay + (by - ay) * s / n;
                        for (int dy = -2; dy <= 2; dy++) if (x >= 0 && x < W && !c.Kept(x, y + dy)) { c.Put(x, y + dy, Solid, "cliff"); c.RectHeight(x, y + dy, 1, 1, 3); c.Paint(x, y + dy, 1, 1, Gravel); c.Keep(x, y + dy, 1, 1); }
                    }
                }

            // ---- THE HUB: a walled town in the old goods station, its gate on the west wall
            c.Clear(140, 160, 62, 56, Dirt);
            for (int x = 140; x <= 201; x++) { c.Put(x, 160, Solid, "concrete"); c.Put(x, 215, Solid, "concrete"); }
            for (int y = 160; y <= 215; y++) { if (y < 186 || y > 190) c.Put(140, y, Solid, "concrete"); c.Put(201, y, Solid, "concrete"); }
            c.Paint(141, 186, 56, 5, Concrete);                                                   // the street in from the gate
            c.Building(145, 165, 20, 10, "concrete", Concrete, (154, 174), (155, 174));           // the goods hall: the Bazaar
            foreach (var (sx, look) in new[] { (147, "stall_blue"), (151, "stall_red"), (156, "stall_green"), (160, "stall_ochre") }) c.Put(sx, 167, HardCover, look);
            c.Landmark("The Bazaar", 155, 171);
            c.Building(172, 165, 10, 10, "plaster", Floor, (176, 174));
            c.Put(174, 168, HardCover, "desk").Put(175, 168, HardCover, "desk").Put(176, 168, HardCover, "desk").Put(178, 171, ScatterCover, "stool").Put(180, 171, ScatterCover, "stool");
            c.Landmark("The Rusty Anchor", 177, 170);
            Interiors.Stamp(c, 188, 167, Interiors.ClinicSmall, Interiors.ClinicSmallFloor, "stucco", "clinic");
            c.Landmark("Hub Clinic", 193, 172);
            c.Fence(145, 183, 156, 183).Fence(145, 192, 156, 192, "fence", 4, 3);                  // the repair yard, open to the street
            c.Put(147, 184, Solid, "wreck").Put(148, 184, HardCover, "part").Put(153, 185, HardCover, "machine").Put(146, 190, ScatterCover, "crate");
            c.Landmark("Repair Yard", 150, 188);
            Interiors.Stamp(c, 190, 192, Interiors.BunkTall, Interiors.BunkTallFloor, "plank", "bunkhouse");
            c.Landmark("Hub Bunkhouse", 188, 200);
            Interiors.Stamp(c, 147, 202, Interiors.BarracksLong, Interiors.BarracksLongFloor, "concrete", "barracks");
            c.Landmark("Sentinel Barracks", 158, 206);
            c.Building(176, 204, 14, 8, "concrete", Concrete, (182, 204));
            c.Landmark("Sentinel Outpost", 184, 208);
            Fire(c, 170, 194);
            c.Keep(140, 160, 62, 56);
            c.Clear(133, 179, 7, 7, Concrete); Interiors.Stamp(c, 134, 180, Interiors.GuardE, Interiors.GuardEFloor, "slab", "barracks");
            Sandbags(c, 131, 192, 9, 4, 0, 3);
            c.Landmark("Sentinel Checkpoint", 137, 188);

            // ---- the roundhouse and its turntable
            c.Clear(40, 110, 40, 40, null); c.PaintBlob(60, 130, 18, Dirt);
            c.Building(34, 98, 20, 12, "wall", Concrete, (44, 109), (53, 104));
            c.Landmark("Roundhouse", 60, 130);
            c.Road(2, Dirt, (94, 130), (74, 128), (66, 130));

            // ---- the north yard: loco depot, containers, signal tower, the burned engine
            c.Clear(42, 40, 30, 18, Gravel); c.Building(46, 44, 22, 9, "metal", Concrete, (56, 52), (46, 48));
            c.Landmark("Loco Depot", 56, 34);
            c.Clear(150, 44, 44, 24, Concrete);
            foreach (var (bx, by) in new[] { (153, 48), (153, 57), (174, 48), (174, 57) }) c.Rect(bx, by, 16, 5, Solid, 0, "container");
            c.Landmark("Container Stacks", 172, 55);
            c.Rect(108, 60, 3, 3, Solid, 0, "concrete"); Tower(c, 114, 64, 6);
            c.Landmark("Signal Tower", 114, 68);
            foreach (var (wx, wy) in new[] { (188, 88), (192, 88), (196, 88) }) c.Put(wx, wy, Solid, "wreck").Put(wx + 1, wy, Solid, "wreck");
            c.Landmark("Burned Locomotive", 193, 85);
            for (int dy = 0; dy < 2; dy++) for (int dx = -1; dx <= 1; dx++) c.Put(40 + dx, 95 + dy, HardCover, "part");
            c.Put(40, 96, Solid, "tank");                                                          // stand-in: no water tower picture
            c.Landmark("Yard Water Tower", 40, 86);

            // ---- south and east of the lines
            c.Clear(6, 222, 40, 20, Concrete); c.Building(11, 226, 28, 10, "metal", Concrete, (24, 226), (38, 231));
            c.Landmark("Goods Shed", 20, 223);
            c.Clear(184, 124, 20, 14, Gravel); c.Blob(190, 130, 4, HardCover, 0, 0.35f, "rubble"); c.Blob(198, 127, 3, HardCover, 0, 0.35f, "rubble");
            c.Landmark("Coal Stage", 194, 136);
            c.Clear(196, 112, 26, 11, Concrete); c.Put(200, 116, ScatterCover, "crate").Put(201, 116, ScatterCover, "crate").Put(215, 118, ScatterCover, "rustbarrel");
            c.Landmark("Freight Platform", 209, 115);
            c.Hut(72, 208, 6, 5, "plank", 0); Fire(c, 82, 214);
            c.Landmark("Track Workers' Hut", 78, 206).Landmark("Switchmen's Fire", 80, 216);
            Fire(c, 40, 70); c.Landmark("Brakemen's Camp", 40, 68);
            Fire(c, 212, 146); c.Landmark("Coalers' Camp", 214, 148);

            // ---- the Rail Culvert: a concrete arch in the embankment, the way down to the Maintenance Tunnels
            c.Rect(119, 154, 3, 4, Solid, 3, "concrete"); c.Rect(124, 154, 3, 4, Solid, 3, "concrete");
            c.Clear(122, 156, 2, 5, Mud); c.RectHeight(122, 156, 2, 5, 0); c.Deco(122, 156, "culvert"); c.Deco(123, 156, "culvert");
            c.Landmark("Rail Culvert", 122, 160).Exit("maintenance_tunnels", 122, 156);

            // ---- the rail, laid after the places so nothing clears it (it goes over the banks, and stops short of walls)
            foreach (var line in HtRail)
                foreach (var (x, y) in Steps(line))
                {
                    if (x < 0 || x >= W || y < 0 || y >= H || c.GroundOf(x, y) == Concrete) continue;
                    if (c.HeightAt(x, y) == 0) { c.Put(x, y, Empty, "rail"); c.Keep(x - 1, y - 1, 3, 3); }
                }
            foreach (var (fx, fy) in new[] { (22, 201), (40, 193), (72, 178), (164, 97), (182, 86), (210, 71), (152, 127) })
            { for (int dx = -3; dx <= 3; dx++) c.Put(fx + dx, fy, HardCover, "part"); c.Put(fx, fy, HardCover, "flatcar"); }

            // ---- what a working yard leaves behind: stranded wagons, sleeper piles, containers, lamp poles
            foreach (var (fx, fy, n) in new[] { (44, 168, 3), (92, 178, 2), (20, 186, 2), (150, 92, 3), (196, 66, 3), (140, 136, 2), (170, 100, 2), (214, 95, 2), (28, 160, 2), (150, 78, 2) })
                for (int i = 0; i < n; i++)
                    for (int dx = 0; dx < 7; dx++) { int x = fx + i * 8 + dx; if (c.HeightAt(x, fy) == 0 && !c.Kept(x, fy)) c.Put(x, fy, HardCover, dx == 3 ? "flatcar" : "part"); }
            foreach (var (bx, by) in new[] { (96, 112), (36, 178), (60, 172), (156, 106), (140, 118), (220, 70), (180, 76), (16, 172) })
                if (!c.Kept(bx, by) && c.HeightAt(bx, by) == 0) c.Rect(bx, by, 4, 2, Solid, 0, "container").Put(bx + 5, by, ScatterCover, "rustbarrel").Put(bx + 2, by + 3, HardCover, "boxstack");
            foreach (var (lx, ly) in new[] { (30, 190), (52, 176), (82, 165), (130, 130), (146, 120), (166, 108), (188, 100), (210, 84), (86, 142), (76, 192), (104, 178), (120, 134) })
                if (!c.Kept(lx, ly) && c.HeightAt(lx, ly) == 0) c.Put(lx, ly, Solid, "pole").Put(lx + 3, ly + 2, ScatterCover, "logs").Put(lx - 4, ly - 3, ScatterCover, "debris");

            // ---- the woods (last: they only take open, unkept ground)
            c.Grove(3, 3, W - 6, H - 6, 0.20f, "pine", "tree", (x, y) => Wood(x, y) && c.Noise(x, y, 13f, 63) < 0.62f);
            c.Grove(3, 3, W - 6, H - 6, 0.004f, "tree", "deadtree", (x, y) => !Wood(x, y));
            c.Scatter(ScatterCover, 0.003f);
            c.Landmark("arrive:" + HubTestZone, 132, 250);
            return Finish(c);
        }
    }
}
