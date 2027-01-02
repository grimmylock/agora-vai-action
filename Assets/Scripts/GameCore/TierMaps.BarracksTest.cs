// 2027-01-02: map 4 (Vanguard Barracks) as its own 160x200 TEST map, reached from the Testing Ground.
// Coordinates are the drawing's (ArtSource/maps/specs.py, 'barracks'). Today's Tier 4, its story and its siege are not
// touched: the Barrier here is only the wall and its gate (Barrier.cs works on today's map). No people.
using System;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const string BarracksTestZone = "barracks_test";

        /// <summary>The road north and the road to the Ghost Town, walked tile by tile by the harness.</summary>
        public static readonly (int x, int y)[] BtRoad = { (90, 199), (90, 170), (104, 152), (118, 134), (118, 96), (106, 78), (90, 64), (90, 30), (90, 0) },
            BtWest = { (0, 110), (52, 110), (58, 94), (76, 86), (100, 84), (112, 88) };

        public static MapLayout BarracksTest()
        {
            const int W = 160, H = 200;
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed(BarracksTestZone));
            c.FillAll(Empty, 0);
            c.PaintWhere(Gravel, (x, y) => true);
            c.PaintNoise(Dirt, 12f, 0.5f, 105);
            c.PaintWhere(DarkGrass, (x, y) => y < 30);
            c.PaintNoise(Mud, 7f, 0.62f, 107, (x, y) => y > 32 && y < 62);                 // the shelled ground
            WildEdge(c, (x, y) => y < 30 ? "redfoliage" : "foliage", 2, 4);

            // ---- roads first: they keep their own ground
            c.Road(5, Asphalt, BtRoad);
            c.Road(4, Asphalt, BtWest);

            // ---- the Barrier: a low concrete wall bowing north, one gate on the road, the firing step and two towers behind it
            int Arc(int x) => 28 + (x - 90) * (x - 90) / 700;
            for (int x = 3; x < W - 3; x++)
            {
                if (Math.Abs(x - 90) <= 3) continue;
                int y = Arc(x);
                for (int dy = 0; dy <= Math.Abs(Arc(x + 1) - y); dy++) { c.Put(x, y + dy, Solid, "jersey"); c.Keep(x, y + dy - 1, 1, 5); }
                c.Paint(x, y + 2, 1, 2, Grate);
            }
            foreach (int gx in new[] { 85, 95 }) { c.Rect(gx, 26, 2, 4, Solid, 0, "concrete"); c.Keep(gx, 26, 2, 4); }   // the gate's posts
            for (int x = 87; x <= 93; x++) c.Deco(x, 33, "barrierpole");
            Tower(c, 70, 36, 5); Tower(c, 110, 36, 5);
            c.Landmark("The Barrier", 84, 34);

            // ---- the siege lines in front of it: two lines of trenches, sandbags, what was thrown at the wall
            foreach (var line in new[] { new[] { (8, 56), (38, 58), (70, 56) }, new[] { (104, 57), (130, 55), (152, 58) } })
                for (int i = 0; i + 1 < line.Length; i++)
                    for (int x = line[i].Item1; x < line[i + 1].Item1; x++)
                    {
                        int y = line[i].Item2 + (line[i + 1].Item2 - line[i].Item2) * (x - line[i].Item1) / (line[i + 1].Item1 - line[i].Item1);
                        if (x % 11 > 1) c.Put(x, y, HardCover, "trench");                    // (gaps: you can walk through the line)
                    }
            foreach (var (bx, by, r) in new[] { (34, 42, 3), (66, 46, 3), (112, 50, 4), (136, 44, 3) })
            { c.PaintBlob(bx, by, r + 1, Mud); c.Blob(bx, by, r, Difficult, 0, 0.35f, "rubble"); }
            foreach (var (sx, sy) in new[] { (20, 50), (50, 52), (76, 52), (104, 50), (122, 46), (146, 50) })
                c.Put(sx, sy, HardCover, "sandbags").Put(sx + 1, sy, HardCover, "sandbags").Put(sx + 2, sy + 1, ScatterCover, "crate");
            foreach (var (bx, by) in new[] { (58, 40), (60, 40), (128, 40), (42, 49) }) c.Deco(bx, by, "bones");

            // ---- the two inner walls and their gates
            foreach (int wy in new[] { 64, 178 })
            {
                c.Fence(10, wy, 82, wy, "concrete", -1, 0, Solid).Fence(98, wy, 150, wy, "concrete", -1, 0, Solid);
                for (int x = 87; x <= 93; x++) c.Deco(x, wy + 2, "barrierpole");
            }
            // ...and the sides, so it is a camp with a wall round it: the Ghost Town road has its own gate
            c.Fence(10, 64, 10, 104, "concrete", -1, 0, Solid).Fence(10, 116, 10, 178, "concrete", -1, 0, Solid).Fence(150, 64, 150, 178, "concrete", -1, 0, Solid);
            for (int y = 107; y <= 113; y++) c.Deco(12, y, "barrierpole");
            c.Clear(73, 180, 7, 7, Concrete); Interiors.Stamp(c, 74, 181, Interiors.GuardE, Interiors.GuardEFloor, "slab", "barracks");   // the south gate's guard room
            Sandbags(c, 95, 181, 9, 4, 0, 3);

            // ---- the Parade Ground: where the camp musters. The stand the officers speak from, the flag, lamps, a truck being loaded
            c.Clear(62, 96, 44, 40, Concrete);
            c.Rect(76, 98, 14, 4, Empty, 1, "platform"); c.Ramp(83, 103, 0, -1, 2, 0, 1, 2, "platform");
            c.Put(83, 110, Solid, "pole");
            foreach (var (lx, ly) in new[] { (63, 97), (104, 97), (63, 134), (104, 134) }) c.Put(lx, ly, Solid, "pole");
            c.Put(96, 126, Solid, "wreck").Put(97, 126, HardCover, "part").Put(94, 129, HardCover, "boxstack").Put(99, 129, HardCover, "boxstack").Put(96, 130, ScatterCover, "crate");
            foreach (var (sx, sy) in new[] { (66, 128), (67, 128), (68, 128), (66, 131), (67, 131) }) c.Put(sx, sy, HardCover, "sandbags");   // filled, waiting to go up to the lines
            // the siege has turned half of it into a staging yard: tents for the relief, the column waiting to go north, a gun pit
            foreach (int tx in new[] { 64, 72 }) Interiors.Stamp(c, tx, 105, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse");
            foreach (int vy in new[] { 106, 111, 116, 121 }) c.Put(100, vy, HardCover, vy == 116 ? "van" : "apc").Put(101, vy, HardCover, "part");
            foreach (var (sx, sy) in new[] { (71, 117), (72, 116), (73, 116), (74, 117), (71, 120), (74, 120), (72, 121), (73, 121) }) c.Put(sx, sy, HardCover, "sandbags");
            c.Put(72, 118, ScatterCover, "crate").Put(73, 119, ScatterCover, "crate");
            foreach (var (bx, by) in new[] { (66, 112), (68, 112), (66, 114), (90, 128), (92, 128), (90, 130) }) c.Put(bx, by, HardCover, "boxstack");
            c.Put(68, 114, ScatterCover, "rustbarrel").Put(79, 110, ScatterCover, "logs").Put(87, 120, ScatterCover, "tires");
            c.Landmark("Parade Ground", 84, 114);

            // ---- Barracks Row: four barracks, the armoury and the mess hall, off one lane
            c.Clear(12, 122, 44, 50, Gravel);
            c.Paint(32, 122, 3, 50, Concrete);
            foreach (int by in new[] { 125, 139 }) foreach (int bx in new[] { 14, 35 }) Interiors.Stamp(c, bx, by, Interiors.BarracksLong, Interiors.BarracksLongFloor, "concrete", "barracks");
            Interiors.Stamp(c, 14, 154, Interiors.Armoury, Interiors.ArmouryFloor, "concrete", "barracks");
            Interiors.Stamp(c, 35, 154, Interiors.MessHall, Interiors.MessHallFloor, "concrete", "barracks");
            foreach (int bx in new[] { 18, 39 }) { c.Put(bx, 165, HardCover, "boxstack").Put(bx + 3, 166, ScatterCover, "rustbarrel").Put(bx + 5, 165, ScatterCover, "logs"); }
            c.Landmark("Barracks Row", 34, 170);

            // ---- the Motor Pool: a garage open to the south, trucks in front of it, fuel and parts
            c.Clear(12, 68, 38, 24, Concrete);   // (inside the west wall)
            c.Rect(14, 72, 22, 10, Solid, 0, "concrete"); c.Rect(15, 73, 20, 8, Empty);
            foreach (int bx in new[] { 17, 24, 30 }) c.Rect(bx, 81, 4, 1, Empty);
            foreach (var (vx, vy) in new[] { (17, 75), (24, 75), (40, 74), (40, 84) }) c.Put(vx, vy, HardCover, vx == 24 ? "wreck" : "apc").Put(vx + 1, vy, HardCover, "part");
            c.Put(31, 75, HardCover, "workbench").Put(45, 70, ScatterCover, "rustbarrel").Put(46, 70, ScatterCover, "rustbarrel").Put(47, 71, ScatterCover, "rustbarrel").Put(14, 88, ScatterCover, "tires").Put(20, 88, ScatterCover, "tires");
            c.Landmark("Motor Pool", 28, 86);

            // ---- the Command Post across the road: the war room, the radio mast and its generator
            c.Clear(123, 96, 26, 30, Gravel);
            Interiors.Stamp(c, 126, 100, Interiors.CommandPost, Interiors.CommandPostFloor, "concrete", "barracks");
            c.Put(146, 115, Solid, "antenna").Put(142, 116, HardCover, "transformer");
            c.Hut(128, 114, 7, 6, "concrete", 0);
            for (int x = 126; x < 144; x += 2) c.Put(x, 123, HardCover, "sandbags");
            c.Landmark("Command Post", 136, 110);

            // ---- the Aid Post behind the parade ground, out of the fire, with a tent for the overflow
            c.Clear(58, 142, 26, 20, Gravel);
            Interiors.Stamp(c, 62, 146, Interiors.Clinic, Interiors.ClinicFloor, "stucco", "clinic");
            Interiors.Stamp(c, 74, 146, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse");
            c.Put(74, 156, ScatterCover, "crate").Put(77, 156, ScatterCover, "crate").Put(80, 154, ScatterCover, "rustbarrel");
            c.Landmark("Aid Post", 70, 144);

            // ---- the Quartermasters' Camp by the south gate: two stores, the stacks waiting to go in, their fire
            c.Clear(127, 140, 22, 32, Dirt);
            c.Building(130, 143, 12, 8, "metal", Concrete, (130, 147));
            c.Building(130, 156, 12, 8, "metal", Concrete, (130, 160));
            foreach (var (bx, by) in new[] { (133, 145), (138, 145), (133, 158), (138, 158), (144, 146), (144, 150), (145, 148) }) c.Put(bx, by, HardCover, "boxstack");
            Fire(c, 139, 169);
            c.Landmark("Quartermasters' Camp", 129, 168);

            // ---- the woods (last: they only take open, unkept ground)
            c.Grove(3, 3, W - 6, 20, 0.18f, "redtree", "deadtree", (x, y) => x < 70 || x > 110);
            c.Grove(3, 150, W - 6, 44, 0.05f, "tree", "pine", (x, y) => x < 24 || x > 136);
            c.Grove(3, 30, W - 6, 34, 0.004f, "deadtree", null, (x, y) => true);
            c.Scatter(ScatterCover, 0.003f);
            c.Landmark("arrive:" + BarracksTestZone, 90, 192);
            return Finish(c);
        }
    }
}
