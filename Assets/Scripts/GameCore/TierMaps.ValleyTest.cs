// 2027-01-02: map 2 (Black Valley + Industrial Basin) as its own 220x280 TEST map, reached from the Testing Ground.
// Coordinates are the drawing's (ArtSource/maps/specs.py, 'valley'). Today's Tier 2 (TierMaps.cs), its story and its
// saves are not touched; the "Taken" scene and its renames are not on it. No people: it is for walking and judging.
using System;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const string ValleyTestZone = "valley_basin_test";
        /// <summary>The dungeons entered from the test map. Their way back is Tier 2's; ZoneTravel sends a tester back here.</summary>
        public static readonly string[] ValleyTestWays = { "secret_lab_alpha", "valley_mine", "taken_tunnels" };

        /// <summary>The ways the harness walks end to end: both Scrapyard roads and the mine track.</summary>
        public static readonly (int x, int y)[] VtScrapLow = { (106, 184), (132, 180), (164, 176), (192, 166), (219, 158) },
            VtScrapUp = { (103, 58), (128, 56), (154, 46), (190, 48), (219, 56) }, VtOreRoad = { (103, 58), (78, 60), (52, 56), (32, 56), (27, 53) };
        static readonly (int x, int y)[] VtRoad = { (86, 279), (86, 252), (90, 232), (96, 215), (104, 196), (108, 178), (105, 158), (112, 140), (112, 126), (113, 112), (118, 98), (110, 80), (103, 62), (108, 46), (122, 32), (132, 18), (132, 0) };
        // straight legs only (the track art has no diagonals): the main line, the Silo Row siding, the west spur and the crane's siding
        static readonly (int x, int y)[][] VtRail =
        {
            new[] { (77, 279), (77, 246), (68, 246), (68, 156), (130, 156), (130, 142), (168, 142), (168, 100), (176, 100), (176, 18), (182, 18), (182, 0) },
            new[] { (68, 212), (22, 212) },
            new[] { (130, 150), (48, 150) },
            new[] { (68, 196), (72, 196), (72, 174) },                                              // the crane's second track
        };
        static readonly (int x, int y)[] VtGorge = { (0, 126), (28, 130), (60, 124), (90, 128), (112, 126), (140, 130), (168, 124), (196, 128), (219, 122) };
        // (centre x, y, radius x, y): the drawing's woods
        static readonly (int x, int y, int rx, int ry)[] VtWoods = { (50, 18, 50, 20), (190, 28, 34, 30), (40, 95, 40, 24), (170, 100, 40, 20), (8, 200, 8, 70), (214, 120, 10, 90), (140, 268, 50, 12) };

        static int VtAlong((int x, int y)[] line, int at, bool byY)
        {
            int k = 0; while (k + 2 < line.Length && (byY ? line[k + 1].y : line[k + 1].x) <= at) k++;
            var (ax, ay) = line[k]; var (bx, by) = line[k + 1];
            float t = byY ? (at - ay) / (float)(by - ay) : (at - ax) / (float)(bx - ax);
            t = Math.Max(0f, Math.Min(1f, t));
            return (int)Math.Round(byY ? ax + (bx - ax) * t : ay + (by - ay) * t);
        }

        /// <summary>The works' yards were left bare between the places: where a stretch of open paving is wide enough, a heap of one kind of leftovers.</summary>
        static void YardClutter(TerrainCanvas c)
        {
            for (int gy = 142; gy <= 262; gy += 11)
                for (int gx = 20; gx <= 198; gx += 11)
                {
                    int x = gx + c.Next(5) - 2, y = gy + c.Next(5) - 2, kind = c.Next(5);
                    bool bare = true;
                    for (int dy = -3; dy <= 3 && bare; dy++)
                        for (int dx = -3; dx <= 3; dx++)
                            if (c.Get(x + dx, y + dy) != Empty || c.LookAt(x + dx, y + dy) != null || c.GroundOf(x + dx, y + dy) != Concrete) { bare = false; break; }
                    if (!bare) continue;
                    if (kind == 0) c.Put(x, y, HardCover, "boxstack").Put(x + 1, y, HardCover, "boxstack").Put(x, y + 1, ScatterCover, "crate").Put(x + 2, y + 1, ScatterCover, "crate");
                    else if (kind == 1) c.Put(x - 1, y, HardCover, "pipes").Put(x, y, HardCover, "pipes").Put(x - 1, y + 1, HardCover, "pipes").Put(x + 1, y + 1, ScatterCover, "rustbarrel");
                    else if (kind == 2) c.Put(x, y, ScatterCover, "rustbarrel").Put(x + 1, y, ScatterCover, "rustbarrel").Put(x, y + 1, ScatterCover, "rustbarrel").Put(x - 1, y - 1, ScatterCover, "tires");
                    else if (kind == 3) c.Put(x, y, HardCover, "scrap").Put(x + 1, y, HardCover, "scrap").Put(x + 1, y + 1, Difficult, "rubble").Put(x - 1, y + 1, ScatterCover, "tires");
                    else c.Put(x, y, Difficult, "rubble").Put(x + 1, y, Difficult, "rubble").Put(x, y + 1, Difficult, "rubble");
                    c.Deco(x - 2, y + 2, "debris").Deco(x + 2, y - 1, "debris").Deco(x + 3, y + 2, "brush");
                }
        }

        public static MapLayout ValleyTest()
        {
            const int W = 220, H = 280;
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed(ValleyTestZone));
            c.FillAll(Empty, 0);
            bool North(int x, int y) => y < VtAlong(VtGorge, x, false);
            bool Wood(int x, int y)
            {
                float wob = (c.Noise(x, y, 9f, 61) - 0.5f) * 0.6f;
                foreach (var e in VtWoods) { float dx = (x - e.x) / (float)e.rx, dy = (y - e.y) / (float)e.ry; if (dx * dx + dy * dy < 1f + wob) return true; }
                return false;
            }

            c.PaintWhere(Concrete, (x, y) => true);
            c.PaintNoise(Gravel, 14f, 0.55f, 65);
            c.PaintNoise(Grass, 18f, 0.66f, 67);
            c.PaintWhere(DarkGrass, North);
            c.PaintNoise(Dirt, 16f, 0.6f, 63, North);
            c.PaintWhere(Dirt, (x, y) => { float dx = (x - 110) / 40f, dy = (y - 70) / 34f; return dx * dx + dy * dy < 1f; });   // the trampled ground round the upper junction
            c.PaintWhere(DarkGrass, Wood);
            WildEdge(c, (x, y) => "foliage", 2, 4);

            // ---- the gorge: a rock bank each side of the water, three ways over
            for (int x = 0; x < W; x++)
            {
                int mid = VtAlong(VtGorge, x, false), deep = 5 + (int)(c.Noise(x, 7, 5f, 71) * 3f);
                for (int y = mid - deep; y <= mid + deep; y++)
                {
                    if (Math.Abs(y - mid) <= 2) { c.Put(x, y, Difficult); c.Paint(x, y, 1, 1, Water); }
                    else { c.Put(x, y, Solid, "cliff"); c.RectHeight(x, y, 1, 1, 3); c.Paint(x, y, 1, 1, Gravel); }
                    c.Keep(x, y, 1, 1);
                }
            }
            // ---- the rock face down the west side of the valley (the mine is cut into it), and the banks of the road cut to the Hub
            (int x, int y)[] west = { (24, 0), (20, 22), (24, 40), (17, 50), (18, 66), (8, 84), (0, 100) };
            for (int y = 0; y < 100; y++)
                for (int x = 0, face = VtAlong(west, y, true) + (int)(c.Noise(1, y, 4f, 72) * 3f) - 1; x <= face; x++)
                {   // the face itself is a few tiles of rock; behind it the hill's forest, not a flat grey field
                    if (x > face - 5 - (int)(c.Noise(x, y, 3f, 74) * 4f)) { c.Put(x, y, Solid, "cliff"); c.RectHeight(x, y, 1, 1, 3); }
                    else { c.Paint(x, y, 1, 1, DarkGrass); c.Put(x, y, Solid, c.Noise(x, y, 1.3f, 75) > 0.55f ? "pine" : "part"); }
                    c.Keep(x, y, 1, 1);
                }
            foreach (int bank in new[] { 119, 145 })
                for (int y = 0; y < 24; y++)
                {
                    int x = bank - (y > 10 ? (y - 10) / 2 : 0), d = 3 + (int)(c.Noise(bank, y, 5f, 73) * 3f);
                    c.Rect(x - d / 2, y, d, 1, Solid, 3, "cliff"); c.Keep(x - d / 2, y, d, 1);
                }
            // Sniper's Lip: a rock shelf over the bridge, climbed from the west
            c.Rect(84, 98, 14, 9, Solid, 3, "cliff"); c.Keep(75, 98, 23, 9);
            c.Rect(87, 101, 10, 2, Empty, 5); c.Paint(87, 101, 10, 2, Gravel);
            c.Ramp(78, 101, 1, 0, 9, 0, 5, 2); c.Paint(78, 101, 9, 2, Dirt);

            // ---- roads and tracks (before the places: they clear and keep their own ground)
            c.Road(5, Asphalt, VtRoad);
            c.Road(4, Asphalt, VtScrapLow);                                                       // to the Scrapyard, lower
            c.Road(2, Gravel, VtOreRoad);                                                         // the ore road to the mine
            c.Road(2, Dirt, (154, 46), (176, 36), (194, 26));                                     // the shack
            c.Road(2, Dirt, (190, 48), (194, 66), (198, 74));                                     // the repeater
            c.Road(3, Gravel, VtScrapUp);                                                         // to the Scrapyard, upper
            c.Road(2, Dirt, (100, 200), (80, 200), (60, 202));                                    // Silo Row
            c.Road(2, Dirt, (96, 215), (70, 232), (48, 238));                                     // the flats
            c.Road(3, Dirt, (96, 215), (130, 214), (142, 212));                                   // the plant
            c.Road(2, Dirt, (36, 136), (30, 140), (38, 160), (72, 168), (104, 176));              // the quiet way round by the ford
            c.Road(2, Dirt, (36, 118), (44, 106), (70, 80), (102, 62));

            // ---- the three crossings
            c.Clear(30, 117, 11, 20, null); c.RectHeight(30, 117, 11, 20, 0); c.Rect(30, 123, 11, 12, Difficult); c.Paint(30, 117, 11, 20, Mud); c.Paint(30, 123, 11, 10, Water);
            c.Landmark("The Ford", 35, 120);
            c.Clear(108, 117, 9, 19, Concrete); c.RectHeight(108, 117, 9, 19, 0); c.Paint(110, 117, 5, 19, Asphalt);   // the deck is no wider than the road and its kerbs
            for (int y = 120; y <= 132; y++) { c.Put(107, y, Solid, "fence_v"); c.Put(117, y, Solid, "fence_v"); }
            c.Put(114, 124, Difficult, "rubble").Put(115, 124, Difficult, "rubble");
            c.Landmark("Chokepoint Bridge", 112, 125);
            Sandbags(c, 105, 137, 13, 4, 0, 3);
            c.Clear(165, 116, 7, 20, Gravel); c.RectHeight(165, 116, 7, 20, 0);   // the rail bridge came down: a narrow scramble over its wreckage
            for (int y = 120; y <= 131; y++) for (int x = 165; x < 172; x++) if (c.Noise(x, y, 2f, 75) > 0.5f) c.Put(x, y, Difficult, "rubble");
            foreach (var (px, py) in new[] { (164, 119), (172, 119), (164, 130), (172, 130) }) c.Rect(px, py, 1, 2, Solid, 0, "concrete");

            // ---- the factory wall and the way in through the gatehouse
            c.Fence(3, 258, 81, 258, "concrete", -1, 0, Solid).Fence(92, 258, 150, 258, "concrete", -1, 0, Solid);
            for (int i = 0; i <= 20; i++) c.Rect(150 + i / 2, 258 + i, 1, 1, Solid, 0, "concrete");
            c.Put(76, 258, Empty); c.Put(77, 258, Empty); c.Put(78, 258, Empty);                    // the rail goes through
            for (int x = 84; x <= 88; x++) c.Deco(x, 260, "barrierpole");
            c.Hut(94, 261, 7, 7, "concrete", 2);
            c.Landmark("Gatehouse", 95, 269);
            c.Landmark("arrive:" + ValleyTestZone, 86, 270);

            // ---- the Central Plant in its walled yard, in the order the coal goes (the looks side's pieces, ArtSource/blender/rooms/basin.py):
            //      the heap and covered belt (12 tiles), the boiler house with the hatch (9x8), the turbine hall (18x8), the smokestack
            c.Clear(140, 188, 58, 35, Concrete);
            c.Fence(140, 188, 197, 188).Fence(140, 222, 197, 222, "fence", 30, 5).Fence(140, 188, 140, 222, "fence", 22, 6).Fence(197, 188, 197, 222);
            c.Building(167, 197, 9, 8, "metal", Concrete, (171, 204), (175, 201));                                  // boiler house
            c.Building(178, 197, 18, 8, "metal", Concrete, (178, 201), (187, 204));                                 // turbine hall
            foreach (var (bx, by) in new[] { (168, 198), (170, 198), (172, 198) }) c.Put(bx, by, Solid, "tank");     // the boilers
            c.Deco(173, 201, "hatch");
            for (int x = 181; x <= 193; x += 4) c.Put(x, 199, HardCover, "machine");                                // the turbines
            c.Paint(141, 197, 9, 9, Gravel); c.Blob(145, 201, 3, HardCover, 0, 0.35f, "rubble");                     // the coal heap
            for (int x = 149; x <= 166; x++) { c.Put(x, 201, ScatterCover, "pipe"); if (x % 3 == 0) c.Put(x, 199, HardCover, "pipepost").Put(x, 203, HardCover, "pipepost"); }   // stand-in: the game has no coal belt picture
            c.Landmark("Central Plant", 187, 207).Landmark("Boiler Room", 171, 202).Exit("taken_tunnels", 173, 201);
            for (int dy = 0; dy < 2; dy++) for (int dx = -1; dx <= 1; dx++) c.Put(192 + dx, 191 + dy, HardCover, "part");
            c.Put(192, 192, Solid, "tower_conc");                                                 // stand-in: the game has no smokestack picture
            c.Landmark("Smokestack", 189, 193);
            c.Stash("Smokestack", 189, 191);
            Fire(c, 152, 215);
            c.Landmark("Night Shift Fire", 154, 216);
            foreach (var (mx, my) in new[] { (180, 213), (188, 213) }) c.Put(mx, my, HardCover, "transformer");       // the step-up bay behind the hall
            foreach (var (px, py) in new[] { (144, 192), (150, 192), (160, 218), (166, 218) }) c.Put(px, py, HardCover, "pipes").Put(px + 1, py, HardCover, "part");

            // ---- substation and the chemical ponds
            c.Clear(176, 240, 26, 14, Gravel);
            c.Fence(176, 240, 201, 240).Fence(176, 253, 201, 253, "fence", 10, 4).Fence(176, 240, 176, 253).Fence(201, 240, 201, 253);
            c.Put(181, 245, HardCover, "transformer").Put(188, 245, HardCover, "transformer").Put(195, 245, HardCover, "transformer");
            c.Landmark("Substation", 188, 250);
            Poles(c, 188, 238, 188, 233, 5);
            foreach (var (px, py, pr) in new[] { (140, 249, 6), (156, 251, 4) }) { c.PaintBlob(px, py, pr + 2, Mud); c.Blob(px, py, pr, Difficult, 0, 0.3f, null); c.PaintBlob(px, py, pr, Water); }
            foreach (var (bx, by) in new[] { (148, 243), (150, 244), (163, 246), (164, 248), (132, 242) }) c.Put(bx, by, ScatterCover, "rustbarrel");
            c.Landmark("Chemical Dump", 163, 243);

            // ---- the Workers' Flats: empty ruins at the gate, far from the chemicals
            c.Clear(18, 222, 46, 33, Dirt, false);
            Ruin(c, 22, 227, 26, 7, "plaster"); Ruin(c, 22, 237, 26, 7, "plaster"); Ruin(c, 22, 247, 26, 7, "plaster"); Ruin(c, 52, 227, 9, 15, "plaster");
            c.Landmark("Workers' Flats", 50, 245);

            // ---- Silo Row on its siding, and the crane over the other spur
            c.Clear(18, 190, 42, 20, Concrete);
            Silo(c, 23, 196, true); Silo(c, 29, 196, true); Silo(c, 35, 196, true); Silo(c, 41, 196, true);
            c.Building(22, 204, 31, 6, "metal", Concrete, (36, 204), (22, 207), (52, 207));
            c.Landmark("Silo Row", 47, 199);
            foreach (int lx in new[] { 64, 76 }) for (int y = 182; y <= 186; y += 4) c.Put(lx, y, HardCover, "pipepost");   // stand-in: the game has no crane picture
            for (int x = 64; x <= 76; x++) c.Deco(x, 182, "pipe");
            c.Landmark("Crane Cab", 74, 188);

            // ---- the Loading Dock: the freight lift down to Secret Lab Alpha is inside the warehouse
            c.Clear(72, 158, 30, 28, Concrete);
            c.Building(79, 162, 18, 15, "metal", Concrete, (88, 176), (79, 170), (96, 170));
            c.Put(82, 165, ScatterCover, "crate").Put(83, 165, ScatterCover, "crate").Put(93, 166, Barrel).Put(82, 173, ScatterCover, "crate").Put(93, 173, ScatterCover, "crate");
            c.Rect(73, 180, 4, 2, Solid, 0, "container").Rect(98, 160, 2, 4, Solid, 0, "container");
            c.Deco(88, 170, "hatch");
            c.Landmark("Loading Dock", 88, 182).Exit("secret_lab_alpha", 88, 170);

            // ---- the valley: the mine and its works. The adit is the opening in a spur of the west rock, facing south (ArtSource/world/scarp.py's slices)
            const int mineY = 50;
            for (int x = 10; x < 34; x++)
                for (int y = mineY - 12; y <= mineY; y++)
                {
                    bool top = y < mineY - 6;
                    if (top) c.Paint(x, y, 1, 1, DarkGrass);
                    c.Put(x, y, Solid, top && c.Noise(x, y, 1.3f, 81) > 0.6f ? "pine" : "part"); c.RectHeight(x, y, 1, 1, 0); c.Keep(x, y, 1, 1);
                }
            foreach (var (sx, sy, slice) in new[] { (14, mineY, 6), (18, mineY, 7), (22, mineY, 8), (26, mineY, 9), (30, mineY + 2, 10) }) c.Deco(sx, sy, "scarp" + slice.ToString("00"));
            c.Clear(19, mineY + 1, 9, 5, Gravel);
            c.Landmark("Mine Adit", 22, mineY + 3).Exit("valley_mine", 22, mineY + 1);
            c.Clear(30, 55, 28, 22, Dirt, false);
            c.Block(34, 60, 12, 7, "plaster", 1, Gravel); c.Block(50, 60, 8, 6, "wall", 1, Gravel); c.Block(36, 70, 7, 6, "wall", 1, Gravel);
            Tower(c, 51, 72, 5);
            c.Road(2, Gravel, VtOreRoad);                                                         // (the ore road again, over the works' aprons)
            c.Landmark("Old Mine Works", 44, 68);

            // ---- what stopped on the road, and the finds
            foreach (var (wx, wy) in new[] { (106, 105), (118, 108), (105, 111), (119, 114) }) c.Put(wx, wy, Solid, "wreck").Put(wx + 1, wy, Solid, "wreck");
            c.Landmark("The Wreck Line", 122, 108);
            c.Put(122, 92, HardCover, "wreck").Put(123, 92, HardCover, "part").Put(124, 92, HardCover, "part").Put(125, 93, ScatterCover, "crate");
            c.Stash("Overturned Lorry", 126, 92); c.Landmark("Overturned Lorry", 123, 94);
            c.Clear(90, 69, 9, 7, Dirt); c.Put(94, 72, Solid, "deadtree").Deco(95, 73, "bones");
            c.Stash("Under the Roots", 92, 70); c.Landmark("Hanged Man's Tree", 95, 74);
            c.Clear(144, 66, 12, 9, Dirt); c.Put(148, 70, HardCover, "wreck").Put(149, 70, HardCover, "part").Put(150, 71, Difficult, "rubble").Deco(147, 71, "bones");
            c.Landmark("Burnt Tank", 150, 73);
            c.Clear(196, 73, 11, 10, Gravel); c.Put(199, 76, Solid, "antenna").Put(200, 76, Solid, "part").Put(202, 79, ScatterCover, "crate");
            c.Landmark("Radio Repeater", 199, 79);
            c.Clear(191, 20, 10, 9, null); c.Hut(193, 21, 6, 5, "plank", 0);
            c.Stash("Hunter's Shack", 197, 22); c.Landmark("Hunter's Shack", 195, 28);
            c.Hut(122, 5, 5, 5, "concrete", 1, true);
            for (int x = 130; x <= 134; x++) c.Deco(x, 12, "barrierpole");
            c.Landmark("Road Cut Checkpoint", 128, 11);
            Fire(c, 118, 51); c.Landmark("Sentry Hollow", 120, 50);
            Fire(c, 48, 141, false); c.Landmark("Ridge Picket", 48, 138);
            Fire(c, 182, 111, false); c.Put(180, 113, ScatterCover, "crate");
            c.Stash("Bridge Camp", 184, 111); c.Landmark("Rail Bridge Camp", 182, 113);

            // ---- the rail, laid after the places so nothing clears it; it is broken where it crossed the gorge
            foreach (var line in VtRail)
                for (int i = 0; i + 1 < line.Length; i++)
                {
                    var (x, y) = line[i]; var (tx, ty) = line[i + 1];
                    int x0 = Math.Min(x, tx), y0 = Math.Min(y, ty), w = Math.Abs(tx - x) + 1, h = Math.Abs(ty - y) + 1;
                    for (int yy = y0; yy < y0 + h; yy++)
                        for (int xx = x0; xx < x0 + w; xx++)
                        {
                            if (yy >= 119 && yy <= 131) continue;
                            c.Put(xx, yy, Empty, "rail"); c.RectHeight(xx, yy, 1, 1, 0); c.Keep(xx - 1, yy - 1, 3, 3);
                        }
                }

            // ---- what the plant left behind: wagons on the sidings, a tank farm piped to the plant, the drain run to the ponds,
            //      containers waiting at the dock, the shift's parked vehicles, the pipe yard
            foreach (var (fx, fy) in new[] { (32, 212), (52, 212), (112, 150), (100, 156), (68, 232) })
            { for (int dx = -4; dx <= 4; dx++) c.Put(fx + dx, fy, HardCover, "part"); c.Put(fx, fy, HardCover, "flatcar"); }
            c.Clear(182, 174, 30, 13, Concrete);
            c.Fence(182, 174, 211, 174, "fence", 12, 5).Fence(182, 186, 211, 186).Fence(182, 174, 182, 186).Fence(211, 174, 211, 186);
            foreach (var (tx, ty) in new[] { (188, 177), (197, 177), (206, 177), (188, 182), (197, 182), (206, 182) })
            { for (int dy = 0; dy < 2; dy++) for (int dx = -1; dx <= 1; dx++) c.Put(tx + dx, ty + dy, HardCover, "part"); c.Put(tx, ty + 1, Solid, "tank"); }
            void Run(int x0, int y0, int x1, int y1)   // a pipe run on posts: an L, east-west then north-south
            {
                for (int x = Math.Min(x0, x1); x <= Math.Max(x0, x1); x++) c.Put(x, y0, ScatterCover, x % 4 == 0 ? "pipepost" : "pipe");
                for (int y = Math.Min(y0, y1); y <= Math.Max(y0, y1); y += 3) c.Put(x1, y, ScatterCover, "pipepost");
            }
            Run(146, 234, 146, 241);
            foreach (var (bx, by) in new[] { (116, 160), (122, 160), (116, 165), (125, 167), (119, 171), (80, 189), (86, 189) })
            { c.Rect(bx, by, 4, 2, Solid, 0, "container"); }
            foreach (var (bx, by) in new[] { (104, 165), (101, 172), (80, 184), (130, 165), (132, 163) }) c.Put(bx, by, HardCover, "boxstack");
            foreach (var (vx, vy) in new[] { (116, 204), (122, 204), (128, 204), (119, 218), (131, 219) }) c.Put(vx, vy, HardCover, vx % 2 == 0 ? "wreck" : "van").Put(vx + 1, vy, HardCover, "part");
            foreach (var (px, py) in new[] { (114, 230), (120, 230), (126, 231), (114, 236), (121, 237) }) c.Put(px, py, HardCover, "pipes").Put(px + 1, py, HardCover, "part");
            foreach (var (mx, my) in new[] { (134, 196), (134, 203), (199, 222), (200, 228), (64, 196), (64, 202), (160, 170), (148, 168) }) c.Put(mx, my, HardCover, "machine").Put(mx, my + 2, ScatterCover, "rustbarrel");
            foreach (var (ly, lx) in new[] { (244, 92), (220, 99), (196, 110), (168, 112), (142, 117) }) c.Put(lx, ly, Solid, "pole");

            // ---- the woods (last: they only take open, unkept ground)
            c.Grove(3, 3, W - 6, H - 6, 0.20f, "pine", "tree", (x, y) => Wood(x, y) && c.Noise(x, y, 13f, 63) < 0.62f);
            c.Grove(3, 3, W - 6, H - 6, 0.02f, "tree", "deadtree", (x, y) => Wood(x, y) && c.Noise(x, y, 13f, 63) >= 0.62f);
            c.Grove(3, 3, W - 6, H - 6, 0.006f, "pine", "deadtree", (x, y) => !Wood(x, y) && North(x, y));
            c.Scatter(ScatterCover, 0.004f);
            YardClutter(c);
            return Finish(c);
        }
    }
}
