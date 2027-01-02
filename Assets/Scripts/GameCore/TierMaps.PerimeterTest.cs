// 2027-01-02 (Yan, on the drawn layout: "ok, fix them"): the Perimeter as its own 220x280 map around one road, a TEST
// version reached from the Testing Ground. Layout: world_sketch_2027-01-01/perimeter_layout_v5.png. Today's Tier 1
// (Tier1Spread.cs), its story and its saves are not touched. No people on it yet: it is for walking and judging.
using System;
using System.Linq;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const string PerimeterTestZone = "perimeter_test";
        /// <summary>The dungeons entered from the test map. Their way back says "perimeter"; ZoneTravel sends a tester back here.</summary>
        public static readonly string[] PerimeterTestWays = { "chapel_crypt", "secret_cave", "smugglers_tunnel", "farmhouse_upper", "storm_drain" };

        static readonly (int x, int y)[] PtRoad = { (186, 279), (186, 268), (183, 258), (176, 250), (167, 246), (147, 243), (133, 241), (123, 237), (116, 229), (112, 218), (109, 208), (109, 200), (108, 178), (108, 166), (110, 150), (104, 132), (95, 114), (91, 96), (93, 80), (90, 66), (78, 52), (74, 40), (78, 28), (86, 16), (86, 0) };
        // straight legs with square corners (the track art has no diagonals: a slanted line renders as a stair of sleepers)
        // (through the depot yard: in by the west fence, between the warehouse and the shed, out by a gate in the north fence)
        static readonly (int x, int y)[] PtRail = { (0, 132), (14, 132), (14, 104), (52, 104), (52, 82), (66, 82), (66, 40), (70, 40), (70, 22), (77, 22), (77, 0) };

        /// <summary>The westmost rail tile within two rows of y (a large number where there is none).</summary>
        static int PtRailWest(int y)
        {
            int west = 999;
            for (int i = 0; i + 1 < PtRail.Length; i++)
                if (y >= Math.Min(PtRail[i].y, PtRail[i + 1].y) - 2 && y <= Math.Max(PtRail[i].y, PtRail[i + 1].y) + 2) west = Math.Min(west, Math.Min(PtRail[i].x, PtRail[i + 1].x));
            return west;
        }
        // (centre x, y, radius x, y): the woods and the open fields of the drawing
        static readonly (int x, int y, int rx, int ry)[] PtWoods = { (36, 40, 36, 44), (40, 140, 34, 20), (160, 40, 66, 48), (190, 90, 30, 40), (130, 90, 26, 30), (197, 188, 22, 30), (160, 165, 22, 12), (112, 263, 34, 11), (148, 222, 30, 13) };
        static readonly (int x, int y, int rx, int ry)[] PtFields = { (58, 190, 52, 30), (128, 196, 34, 24), (180, 256, 30, 22), (140, 128, 32, 22), (44, 250, 40, 28), (152, 194, 24, 18) };

        public static MapLayout PerimeterTest()
        {
            const int W = 220, H = 280;
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed(PerimeterTestZone));
            c.FillAll(Empty, 0);

            // how far inside the nearest of a set of ellipses (>0 inside), with a ragged rim
            float In(int x, int y, (int x, int y, int rx, int ry)[] set)
            {
                float best = -1f, wob = (c.Noise(x, y, 9f, 61) - 0.5f) * 0.5f;
                foreach (var e in set) { float dx = (x - e.x) / (float)e.rx, dy = (y - e.y) / (float)e.ry; best = Math.Max(best, 1f + wob - dx * dx - dy * dy); }
                return best;
            }
            bool Wood(int x, int y) => In(x, y, PtWoods) > 0f && In(x, y, PtFields) < 0.15f;

            c.PaintWhere(Grass, (x, y) => true);
            c.PaintNoise(DarkGrass, 22f, 0.6f, 21);
            c.PaintWhere(DarkGrass, Wood);
            c.PaintNoise(Dirt, 11f, 0.66f, 23, (x, y) => In(x, y, PtFields) > 0f);
            WildEdge(c, (x, y) => "foliage", 2, 4);
            Stream(c, 3, (0, 150), (22, 153), (50, 158), (80, 158), (112, 166), (140, 173), (170, 172), (196, 166), (219, 164));

            // ---- the Cutting: two banks that follow the road's bend, so you cannot see round Blind Curve
            (int x, int y)[] bend = { (86, 0), (86, 16), (78, 28), (74, 40), (78, 52), (90, 66), (93, 74) };
            int ridge = 0, ridgeEnd = 0;
            foreach (int side in new[] { -1, 1 })
                for (int y = 0; y < 76; y++)
                {
                    int k = 0; while (k + 2 < bend.Length && bend[k + 1].y <= y) k++;
                    float t = Math.Min(1f, (y - bend[k].y) / (float)(bend[k + 1].y - bend[k].y));
                    int road = (int)Math.Round(bend[k].x + (bend[k + 1].x - bend[k].x) * t);
                    int inner = road + side * (13 + (int)(c.Noise(side * 40, y, 5f, 71) * 4f)), deep = 4 + (int)(c.Noise(side * 40, y, 6f, 72) * 7f);
                    if (y > 66) deep = Math.Max(1, deep - (y - 66) / 2);            // the banks tail off
                    if (side < 0) inner = Math.Min(inner, PtRailWest(y) - 4);       // a train clears the west bank, with room for the track's curves
                    for (int d = 0; d < deep; d++) c.Put(inner + side * d, y, Solid, "cliff");
                    for (int d = 0; d < deep; d++) c.RectHeight(inner + side * d, y, 1, 1, 3);
                    c.Keep(Math.Min(inner, inner + side * deep), y, deep + 1, 1);
                    // Overwatch Ridge: a walkway along the top of the east bank, and a scramble path up from the woods
                    if (side > 0 && y >= 33 && y <= 46) for (int d = 1; d <= 2; d++) { c.Put(inner + d, y, Empty); c.RectHeight(inner + d, y, 1, 1, 5); c.Paint(inner + d, y, 1, 1, Dirt); }
                    if (side > 0 && y == 39) { c.Ramp(inner + deep + 4, 39, -1, 0, deep + 2, 0, 5, 2); c.Paint(inner + 3, 39, deep + 3, 2, Dirt); c.Keep(inner, 39, deep + 5, 2); ridge = inner + 1; ridgeEnd = inner + deep + 4; }
                }

            // ---- roads and tracks (before the places: they clear and keep their own ground)
            c.Road(5, Asphalt, PtRoad);
            c.Road(4, Asphalt, (110, 150), (132, 146), (160, 141), (190, 137), (219, 134));        // to the Marshes
            c.Road(3, Dirt, (66, 255), (82, 248), (98, 232), (112, 218));                          // village
            c.Road(2, Dirt, (42, 236), (46, 226), (46, 214), (46, 194));                                      // farm
            c.Road(2, Dirt, (46, 194), (46, 188), (56, 170), (62, 160), (66, 140), (60, 124));     // footbridge to the depot
            c.Road(3, Dirt, (95, 110), (82, 108), (74, 107));                                      // depot gate
            c.Road(2, Dirt, (126, 145), (138, 120), (152, 100), (165, 88), (160, 66), (152, 52), (150, 47));   // logging, mast
            c.Road(2, Dirt, (165, 88), (180, 100), (190, 106));
            c.Road(2, Dirt, (ridgeEnd, 40), (ridgeEnd + 10, 44), (134, 53), (152, 52));      // the ridge path goes on, down to the mast track
            c.Road(2, Dirt, (50, 84), (40, 74), (34, 60), (35, 36));                               // west woods
            c.Road(2, Dirt, (110, 196), (124, 194), (138, 192));                                   // chapel
            Bridge(c, 106, 161, 5, 9); c.Paint(106, 161, 5, 9, Asphalt);
            for (int y = 161; y < 170; y++) for (int x = 106; x < 111; x++) c.Deco(x, y, null);     // (the road over the Rust Culvert, not planks)
            Bridge(c, 60, 154, 3, 3); Bridge(c, 60, 161, 3, 3);                                    // the broken footbridge: two stumps
            c.Put(61, 158, Difficult, "rubble");
            c.Landmark("Collapsed Footbridge", 61, 162);

            // ---- the south fence and the way in, through the army camp
            c.Fence(2, 272, 217, 272, "fence", 178, 15);
            for (int x = 184; x <= 188; x++) c.Deco(x, 266, "barrierpole");
            c.Put(181, 266, HardCover, "jersey").Put(182, 266, HardCover, "jersey").Put(190, 266, HardCover, "jersey").Put(191, 266, HardCover, "jersey");
            c.Landmark("Checkpoint Gate", 189, 264);
            c.Keep(155, 240, 52, 32);
            c.Paint(155, 240, 52, 32, Dirt);
            c.Road(5, Asphalt, (186, 279), (186, 268), (183, 258), (176, 250), (167, 246), (155, 244));   // (repainted over the camp's earth)
            Interiors.Stamp(c, 158, 254, Interiors.CommandHut, Interiors.CommandHutFloor, "metal", "barracks");
            Interiors.Stamp(c, 158, 263, Interiors.MessHut, Interiors.MessHutFloor, "metal", "barracks");
            Interiors.Stamp(c, 192, 244, Interiors.FieldBarracks, Interiors.FieldBarracksFloor, "metal", "barracks");
            Interiors.Stamp(c, 192, 253, Interiors.FieldBarracks, Interiors.FieldBarracksFloor, "metal", "barracks");
            Tower(c, 201, 265, 4);
            c.Landmark("Watchtower 3", 201, 265);
            c.Fence(155, 240, 206, 240, "fence", 20, 6).Fence(155, 271, 178, 271).Fence(194, 271, 206, 271).Fence(206, 240, 206, 271).Fence(155, 240, 155, 271, "fence", 2, 6);
            Sandbags(c, 170, 252, 8, 5, 3); Sandbags(c, 190, 260, 6, 4, 2);
            c.Put(170, 262, HardCover, "apc").Put(172, 268, HardCover, "outhouse").Put(176, 262, ScatterCover, "campfire").Put(174, 263, ScatterCover, "logs").Put(178, 263, ScatterCover, "logs");
            c.Landmark("Army Field Camp", 173, 258);

            // ---- Bonfire Village: two rows of houses facing the bonfire square (Yan: "rows of houses instead of that big one")
            c.Clear(23, 237, 43, 33, Dirt);
            c.PaintNoise(Grass, 7f, 0.55f, 31, (x, y) => x >= 23 && x <= 65 && y >= 237 && y <= 269);
            for (int x = 22; x <= 66; x++) { if (x < 41 || x > 43) c.Put(x, 236, Solid, "plank"); c.Put(x, 270, Solid, "plank"); }
            for (int y = 236; y <= 270; y++) { c.Put(22, y, Solid, "plank"); if (y < 253 || y > 257) c.Put(66, y, Solid, "plank"); }
            c.Paint(25, 250, 39, 11, Dirt);
            c.Road(3, Dirt, (42, 235), (42, 250));
            c.Road(3, Dirt, (45, 255), (66, 255));
            // the north row: every front on one line
            Interiors.Stamp(c, 25, 240, Interiors.Bunkhouse, Interiors.BunkhouseFloor, "plank", "bunkhouse");
            c.Landmark("Bunkhouse", 32, 250);
            Interiors.Stamp(c, 45, 241, Interiors.Clinic, Interiors.ClinicFloor, "stucco", "clinic");
            c.Landmark("Medic's House", 49, 250);
            Interiors.Stamp(c, 56, 241, Interiors.CabinHunter, Interiors.CabinHunterFloor, "plank", "house");
            // the south row, their tops on one line (the cabins' and the shed's doors are on that side, onto the square)
            Interiors.Stamp(c, 26, 262, Interiors.Bar, Interiors.BarFloor, "plank", "bar");
            c.Landmark("The Smoking Barrel", 25, 265);
            Interiors.Stamp(c, 36, 262, Interiors.Cabin2, Interiors.Cabin2Floor, "plank", "house");
            Interiors.Stamp(c, 45, 262, Interiors.Cabin1, Interiors.Cabin1Floor, "plank", "house");
            Interiors.Stamp(c, 54, 262, Interiors.Workshop, Interiors.WorkshopFloor, "metal", "workshop");
            c.Landmark("Repair Bench", 58, 260);
            c.Rect(25, 252, 2, 6, Solid, 0, "container").Put(28, 253, ScatterCover, "crate").Put(28, 257, ScatterCover, "crate");   // Yefim's store, closing the square's west end
            c.Landmark("Yefim's Footlocker", 29, 255);
            Fire(c, 43, 255);
            c.Put(40, 257, ScatterCover, "armchair").Put(47, 253, ScatterCover, "noticeboard");
            c.Landmark("The Bonfire Camp", 43, 256).Landmark("Job Board", 47, 254).Landmark("arrive:" + PerimeterTestZone, 43, 258);
            c.Put(51, 252, ScatterCover, "lamp").Put(36, 252, ScatterCover, "lamp").Put(62, 253, Solid, "stones").Deco(61, 253, "puddle");
            c.Keep(22, 236, 45, 35);

            // ---- the farmstead: house, barn, cowshed round a yard
            c.Clear(25, 175, 40, 30, Dirt);
            c.PaintNoise(Grass, 8f, 0.5f, 33, (x, y) => x >= 25 && x < 65 && y >= 175 && y < 205);
            TierDungeons.StampHouse(c, 27, 177, "farmhouse_ground", "wall", "Farmhouse Stairs", "farmhouse_upper");
            Interiors.Stamp(c, 45, 177, Interiors.Barn, Interiors.BarnFloor, "plank", "workshop");
            Interiors.Stamp(c, 28, 195, Interiors.Cowshed, Interiors.CowshedFloor, "stucco", "house");
            c.Fence(24, 174, 66, 174).Fence(24, 206, 66, 206, "fence", 20, 4).Fence(24, 174, 24, 206).Fence(66, 174, 66, 206, "fence", 14, 4);
            c.Put(61, 189, Solid, "tank").Put(61, 193, Solid, "tank").Put(55, 199, HardCover, "tractor").Put(40, 190, ScatterCover, "trough").Put(52, 190, ScatterCover, "haybale");
            c.Put(57, 203, Solid, "stones").Deco(58, 203, "puddle"); c.Stash("Old Well", 56, 202); c.Landmark("Old Well", 57, 201);
            c.Landmark("Old Farmstead", 43, 190);
            c.Keep(24, 174, 43, 33);
            Field(c, 68, 180, 14, 10); Field(c, 10, 212, 16, 10); Field(c, 60, 210, 12, 9);
            Hedge(c, 8, 206, 22, 206); Hedge(c, 70, 172, 70, 214);

            // ---- the chapel, cemetery and crypt, behind trees from the soldiers
            c.Clear(139, 181, 26, 24, Grass, false);
            c.Fence(138, 180, 165, 180).Fence(138, 205, 165, 205, "fence", 12, 3).Fence(138, 180, 138, 205, "fence", 11, 3).Fence(165, 180, 165, 205);
            c.Hut(141, 183, 9, 12, "plaster", 0, false);
            c.Put(142, 184, ScatterCover, "desk").Put(148, 184, ScatterCover, "armchair");
            c.Deco(145, 185, "hatch");
            c.Landmark("Chapel Crypt", 145, 186).Exit("chapel_crypt", 145, 185);
            Graves(c, 152, 184, 5, 7);
            c.Landmark("Old Cemetery", 152, 200);
            c.Road(2, Dirt, (139, 197), (150, 197), (150, 203));
            c.Grove(139, 181, 26, 24, 0.02f, "deadtree");
            c.Keep(138, 180, 28, 26);

            // ---- the road to the Marshes: the station, the transformer yard, the power line, the marsh's edge
            c.Clear(119, 127, 20, 14, Concrete);
            Interiors.Stamp(c, 121, 128, Interiors.Station, Interiors.StationFloor, "stucco", "shop");
            foreach (int px in new[] { 125, 128, 131 }) c.Put(px, 139, HardCover, "fuelpump");
            c.Put(120, 137, HardCover, "stationsign").Put(137, 133, HardCover, "dumpster").Put(134, 138, ScatterCover, "tires");
            c.Landmark("Roadside Station", 127, 138);
            c.Clear(166, 146, 14, 11, Gravel);
            c.Fence(166, 146, 179, 146).Fence(166, 156, 179, 156, "fence", 6, 3).Fence(166, 146, 166, 156).Fence(179, 146, 179, 156);
            c.Put(170, 149, HardCover, "transformer").Put(175, 149, HardCover, "transformer").Put(170, 153, HardCover, "transformer").Put(172, 153, ScatterCover, "rustbarrel");
            c.Landmark("Transformer Yard", 173, 154);
            Poles(c, 172, 145, 217, 118, 12);
            for (int y = 146; y <= 194; y++)                                    // the marsh: a ragged shore, narrowing to nothing at both ends
            {
                float t = (y - 170) / 25f;
                int left = W - 2 - (int)Math.Round(12f * Math.Sqrt(Math.Max(0f, 1f - t * t)) + (c.Noise(3, y, 5f, 85) - 0.5f) * 9f);
                if (left >= W - 3) continue;
                c.Paint(left - 2, y, 2, 1, Mud); c.Paint(left, y, W - 2 - left, 1, Water);
                if (left + 1 < W - 3) c.Rect(left + 1, y, W - 4 - left, 1, Difficult);
            }
            c.Blob(205, 172, 4, ScatterCover, 0, 0.5f, "reeds"); c.Blob(207, 154, 3, ScatterCover, 0, 0.5f, "reeds");

            // ---- the road north: crashed car, bus stop, grave, carrier, sniper nest, a camp by the road
            c.Put(104, 198, HardCover, "wreck").Deco(105, 200, "bones").Put(103, 197, ScatterCover, "debris");
            c.Landmark("Crashed Car", 103, 200);
            c.Put(114, 184, HardCover, "busstop").Put(113, 184, HardCover, "part");
            c.Stash("Bus Stop", 115, 183); c.Landmark("Bus Stop", 113, 186);
            c.Put(124, 208, ScatterCover, "stones").Deco(125, 209, "bones").Deco(123, 209, "flowers");
            c.Stash("Lone Grave", 125, 207); c.Landmark("Lone Grave", 124, 210);
            c.Put(99, 126, HardCover, "apc").Put(100, 126, HardCover, "part").Put(101, 126, HardCover, "part");
            c.Landmark("Burnt-Out Carrier", 100, 128);
            Tower(c, 106, 110, 3); c.Stash("Sniper Nest", 107, 111); c.Landmark("Sniper Nest", 106, 114);
            Fire(c, 124, 96);

            // ---- the Rail Depot: warehouse, offices, loco shed, the loading office over the smugglers' hatch
            c.Clear(19, 85, 56, 38, Gravel, false);
            c.PaintNoise(Dirt, 9f, 0.55f, 41, (x, y) => x >= 19 && x < 75 && y >= 85 && y < 123);
            c.Fence(18, 84, 75, 84, "fence", 40, 12).Fence(18, 123, 75, 123, "fence", 38, 8).Fence(18, 84, 18, 123, "fence", 18, 14).Fence(75, 84, 75, 123, "fence", 20, 7);
            c.Block(21, 87, 22, 12, "concrete", 1, Concrete);
            c.Block(21, 110, 12, 9, "plaster", 1, Concrete);
            c.Block(56, 87, 18, 10, "wall", 1, Concrete);
            for (int y = 105; y < 123; y++) c.Deco(46, y, "rail_v");
            c.Rect(46, 109, 1, 3, Solid, 0, "container").Rect(46, 113, 1, 4, Solid, 0, "container").Rect(51, 112, 1, 4, Solid, 0, "container").Rect(34, 101, 4, 2, Solid, 0, "container").Rect(24, 101, 4, 2, Solid, 0, "container");
            c.Put(38, 107, ScatterCover, "crate").Put(40, 108, ScatterCover, "crate").Put(39, 116, ScatterCover, "crate").Put(60, 107, Barrel).Put(55, 119, ScatterCover, "tires");
            c.Hut(68, 113, 7, 6, "concrete", 2, true);
            // (Hut may turn the door to a side nobody sees from above: this one is on the front)
            c.Put(68, 116, Solid, "concrete").Put(74, 116, Solid, "concrete").Put(71, 118, Door, "metal");
            c.Deco(71, 115, "hatch");
            c.Landmark("Loading Office", 71, 117).Exit("smugglers_tunnel", 71, 115);
            Tower(c, 55, 115, 4); c.Landmark("Water Tower", 55, 119);
            c.Landmark("Rail Depot", 46, 102);
            c.Keep(18, 84, 58, 40);

            // ---- the rail: one line from the west edge, through the depot yard and up the Cutting (laid after the depot, which clears its yard)
            for (int i = 0; i + 1 < PtRail.Length; i++)
            {
                var (x, y) = PtRail[i]; var (tx, ty) = PtRail[i + 1];
                int x0 = Math.Min(x, tx), y0 = Math.Min(y, ty), w = Math.Abs(tx - x) + 1, h = Math.Abs(ty - y) + 1;
                c.Paint(x0 - 1, y0 - 1, w + 2, h + 2, Gravel); c.Keep(x0 - 1, y0 - 1, w + 2, h + 2);
                for (int yy = y0; yy < y0 + h; yy++) for (int xx = x0; xx < x0 + w; xx++) { c.Put(xx, yy, Empty, "rail"); c.RectHeight(xx, yy, 1, 1, 0); }
            }

            foreach (int x in new[] { 51, 53 }) c.Put(x, 84, Empty);                // the gate in the depot's north fence

            // ---- the Cutting's own things, and the signal box at its mouth
            c.Put(80, 62, Solid, "container").Put(81, 63, ScatterCover, "crate").Put(70, 30, ScatterCover, "debris");
            c.Landmark("The Cutting", 84, 60).Landmark("Blind Curve", 74, 38).Landmark("Overwatch Ridge", ridge, 36);
            c.Rect(80, 9, 2, 4, Solid, 0, "container"); c.Put(82, 8, ScatterCover, "crate").Put(80, 14, ScatterCover, "crate");
            c.Landmark("Derailed Wagon", 82, 13);
            c.Clear(95, 69, 12, 13, null); Interiors.Stamp(c, 97, 70, Interiors.HutSignal, Interiors.HutSignalFloor, "brick", "workshop");
            c.Landmark("Signal Box", 98, 81);

            // ---- the woods' places: logging camp, hide, mast hill, the two west camps
            c.Clear(154, 80, 24, 20, Dirt, false);
            c.Block(157, 83, 10, 7, "plank", 1, Dirt);
            Interiors.Cabin(c, 169, 81, 4); Interiors.Cabin(c, 169, 91, 2);
            for (int x = 156; x < 166; x += 2) c.Put(x, 95, ScatterCover, "logs");
            c.Landmark("Logging Camp", 163, 92);
            c.Clear(188, 99, 11, 11, null); Interiors.Cabin(c, 190, 100, 2);
            c.Stash("Hunter's Hide", 192, 102); c.Landmark("Hunter's Hide", 189, 109);
            c.HeightBlob(150, 40, 14, 2, 0.3f);
            c.Clear(138, 29, 24, 18, Gravel, false);
            c.Put(146, 33, Solid, "antenna").Put(147, 33, Solid, "part");
            Interiors.Stamp(c, 150, 34, Interiors.HutB, Interiors.HutBFloor, "metal", "workshop");
            c.Fence(138, 29, 161, 29).Fence(138, 29, 138, 46).Fence(161, 29, 161, 46, "fence", 7, 3);
            c.Landmark("Radio Mast", 146, 36);
            c.Clear(31, 29, 9, 9, Dirt, false);
            Fire(c, 35, 33, false); c.Deco(37, 31, "bones"); c.Stash("Scavenger's Pack", 37, 34); c.Landmark("Dead Scavenger's Camp", 34, 36);
            Fire(c, 38, 62); c.Landmark("Trappers' Camp", 38, 64);

            // ---- a few small finds, each placed by hand
            Ruin(c, 66, 138, 7, 6); Ruin(c, 196, 198, 8, 6, "plank"); Ruin(c, 22, 138, 6, 5);
            c.Put(200, 124, HardCover, "wreck").Put(202, 124, ScatterCover, "crate");
            c.Put(178, 60, HardCover, "wreck").Put(177, 62, ScatterCover, "debris");
            c.Clear(127, 65, 3, 3, Dirt, false); c.Stash("Dry Cache", 128, 66); c.Put(127, 65, ScatterCover, "logs");

            // ---- the dungeon entrances that are not doors of a building
            foreach (var (bx, by) in new[] { (114, 169), (114, 172), (110, 173), (113, 174) }) c.Put(bx, by, Difficult, "brush");
            c.Landmark("Rust Culvert", 112, 170);                  // the stream passes under the road here (no pipe sprite: its mouths would face along the road, unseen)

            // ---- the Secret Cave, north-east (Yan: "an actual cave in a wall not a random rock pile"; no road to it): a cliff runs down the north-east
            //      edge and the cave is one piece of it. Each piece stands alone (swap its name to change its look); everything under and behind only blocks.
            // The rock is ONE drawn face cut into 13 slices (ArtSource/world/scarp.py, which prints these numbers): the foot row of every column from 167,
            // and of every slice (4 tiles wide, from x 168). Everything under and behind it only blocks; the cave is in the slice at 200.
            int[] foot = { 10, 11, 11, 11, 12, 12, 12, 13, 13, 13, 13, 14, 14, 14, 15, 15, 15, 16, 16, 16, 17, 17, 18, 18, 18, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 20, 20, 20, 21, 21, 22, 22, 23, 23, 24, 24, 24, 25, 25, 26 };
            int[] slice = { 11, 13, 14, 15, 16, 18, 19, 19, 19, 20, 22, 24, 25 };
            for (int x = 167; x < W; x++)
                for (int y = x < 172 ? foot[x - 167] - 3 : 0; y <= foot[x - 167]; y++)
                {
                    bool top = y < foot[x - 167] - 6;                   // the ground above the cliff: grass and pines nobody can reach
                    if (top) c.Paint(x, y, 1, 1, DarkGrass);
                    c.Put(x, y, Solid, top && c.Noise(x, y, 1.3f, 81) > 0.6f ? (c.Noise(x, y, 4f, 82) > 0.5f ? "pine" : "tree") : "part"); c.Keep(x, y, 1, 1);
                }
            for (int i = 0; i < slice.Length; i++) c.Deco(168 + 4 * i, slice[i], "scarp" + i.ToString("00"));
            for (int x = 192; x <= 208; x++) for (int y = 20; y <= 27; y++)    // the trees stand back from the mouth, unevenly
                if ((x - 200) * (x - 200) + (y - 20) * (y - 20) * 2 < 24 + c.Noise(x, y, 2f, 83) * 30f) c.Keep(x, y, 1, 1);
            c.Deco(197, 21, "bones");
            c.Landmark("Secret Cave", 200, 22).Exit("secret_cave", 200, 20);

            // ---- the storm drain (Yan: "yes storm drain", "needs to make sense and have the surrounding architecture"): the substation's outfall. Two fat pipes
            //      run down from the transformer yard into a concrete bank wall; the big drain comes out of it over an apron into the stream. The way in is not built yet.
            c.Clear(165, 157, 25, 11, null);
            c.Paint(164, 166, 27, 4, Mud);                                 // the bank the wall holds, down to the water
            c.PaintLine(140, 173, 170, 172, 3, Water); c.PaintLine(170, 172, 196, 166, 3, Water);   // (the bank's mud stops at the stream, not across it)
            c.Paint(173, 168, 9, 3, Concrete); c.Paint(176, 168, 3, 4, Water);
            foreach (int px in new[] { 169, 174 }) for (int y = 157; y <= 164; y++) c.Put(px, y, ScatterCover, "bankpipe");
            c.Fence(166, 162, 188, 162, "fence", 12, 4);
            for (int x = 166; x <= 188; x++) for (int y = 165; y <= 167; y++) c.Put(x, y, Solid, "part");
            foreach (int px in new[] { 169, 174 }) c.Put(px, 165, Solid, "bankpipe");   // (the pipes run into the wall)
            foreach (int wx in new[] { 172, 182 }) c.Deco(wx, 167, "bankwall");
            c.Deco(168, 167, "bankend_w").Deco(186, 167, "bankend_e");
            c.Deco(177, 167, "drainmouth");
            c.Landmark("Storm Drain", 177, 170).Exit("storm_drain", 177, 168);
            c.Put(165, 168, ScatterCover, "debris").Put(189, 167, ScatterCover, "rubble").Deco(181, 169, "debris");
            c.Keep(164, 156, 27, 16);

            // ---- the woods, thick where the drawing has them (last: they only take open, unkept ground)
            c.Grove(3, 3, W - 6, H - 6, 0.20f, "pine", "tree", (x, y) => Wood(x, y) && c.Noise(x, y, 13f, 63) < 0.62f);
            c.Grove(3, 3, W - 6, H - 6, 0.02f, "tree", "pine", (x, y) => Wood(x, y) && c.Noise(x, y, 13f, 63) >= 0.62f);   // glades
            c.Grove(3, 3, W - 6, H - 6, 0.004f, "tree", "pine", (x, y) => In(x, y, PtFields) < 0f);
            c.Scatter(ScatterCover, 0.004f);
            return Finish(c);
        }
    }
}
