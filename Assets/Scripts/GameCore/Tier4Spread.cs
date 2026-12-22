// 2026-12-11 World stage 4c (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1), Tier 4 at 300x300. Same method as Tier1Spread/Tier2Spread/Tier3Spread: the authored 200x200 map
// (TierMaps.Tier4Old) is cut into clusters, each pasted pixel for pixel at a new spot (the places sit at 1.5x of their old corner; the Vanguard compound moves by
// Barrier.MoveX/MoveY so the Barrier's arc stays on it); the ground between is new: roads, red thickets, small camps and vignettes. Landmarks, exits, stashes and containers
// are anchors inside the clusters and move with them. The town's streets come from the dresser's city pass (MapDresser.City) over the ghost_town region.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier4Size = 300;

        /// <summary>Where every Tier 4 cluster went. Rect on the old 200x200 canvas -> top-left on the new one.</summary>
        public static readonly Piece[] Tier4Pieces =
        {
            new Piece("Sentinel Firebase", 86, 48, 30, 26, 129, 72),
            new Piece("Obelisk Shrine", 46, 14, 22, 20, 69, 21),
            new Piece("Deadfall Clearing", 24, 62, 24, 20, 36, 93),
            new Piece("Sinkhole Grove", 6, 72, 18, 18, 9, 108),
            new Piece("Old Summer Camp", 116, 14, 70, 62, 174, 21),
            new Piece("Ranger's Watchtower", 182, 76, 10, 10, 273, 114),
            new Piece("Ranger Station", 158, 88, 12, 12, 237, 132),
            new Piece("Hunter's Blind", 68, 40, 10, 10, 102, 60),
            new Piece("Dead Zealot", 76, 78, 12, 10, 114, 117),
            new Piece("Forester's Hut", 6, 26, 14, 14, 9, 39),
            new Piece("Old Trench", 138, 102, 20, 8, 207, 153),
            new Piece("Fallen Pylon", 50, 88, 12, 8, 75, 132),
            new Piece("Main Street + Laundromat", 12, 98, 84, 22, 18, 147),
            new Piece("Row Houses", 12, 120, 44, 32, 18, 180),
            new Piece("The Church", 75, 123, 28, 20, 112, 184),
            new Piece("Town Hall", 8, 152, 32, 20, 12, 228),
            new Piece("School", 46, 154, 34, 20, 69, 231),
            new Piece("Bus Stop", 58, 144, 8, 10, 87, 216),
            new Piece("Block (84,154)", 82, 152, 18, 24, 123, 228),
            new Piece("Flats", 8, 176, 18, 20, 12, 264),
            new Piece("Balcony Perch", 26, 182, 10, 10, 39, 273),
            new Piece("Petrol Station + Pharmacy + Playground", 48, 177, 48, 18, 72, 266),
            new Piece("Old Checkpoint", 2, 114, 10, 14, 3, 171),
            new Piece("Vanguard Barracks", 122, 118, 66, 64, 182, 178),
        };

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries (the list of the region the fire is in).</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier4Camps =
        {
            ("Charcoal Pit Fire", 40, 22, true, true), ("Hollow Log Camp", 28, 66, true, true), ("Poachers' Fire", 135, 42, true, true),
            ("Sunken Road Fire", 40, 125, true, false), ("Cinder Fire", 252, 58, true, true), ("Logger's Rest", 215, 108, true, true),
            ("Rail Spur Fire", 275, 255, false, false),
            ("Rooftop Fire", 140, 205, true, true), ("Alley Fire", 150, 255, true, true), 
            ("Tramway Fire", 200, 270, true, true), ("Quartermasters' Camp", 236, 268, true, false),
        };

        /// <summary>The Barrier (Barrier.cs) at its place on the 300x300 map: the concrete arc, the catwalk behind it, the deck's edge and steps, the two watchtowers, the cleared field in front.</summary>
        static void BarrierBlock(TerrainCanvas c)
        {
            const int mx = Barrier.MoveX, my = Barrier.MoveY;
            foreach (var (bx, by) in Barrier.Cells) c.Put(bx, by, Solid, "jersey");
            for (int bx = Barrier.X0; bx <= Barrier.X1; bx++) { int bot = Barrier.BottomY(bx); c.Rect(bx, bot + 1, 1, 2, Empty, 0); c.Paint(bx, bot + 1, 1, 2, Grate); }
            var towers = Barrier.TowerCols();
            for (int bx = Barrier.X0; bx <= Barrier.X1; bx++)
            {
                int bot = Barrier.BottomY(bx);
                bool towerBody = System.Array.Exists(towers, tc => System.Math.Abs(tc - bx) <= 1);
                if (Barrier.StairCols.Contains(bx)) c.Deco(bx, bot + 3, "deck_steps");
                else if (!towerBody) c.Put(bx, bot + 3, Solid, "deck_edge");               // 2026-11-18 (Yan: "I can walk over the railings"): the rail and skirt are ONE tile you cannot cross; you leave the deck by the step
            }
            foreach (int tc in towers)                                                  // a tall concrete watchtower in the yard right behind the deck: a 3x2 block of footprint, its north-middle tile the gun nook (Emplacement.cs)
            {
                int bot = Barrier.BottomY(tc);
                for (int dx = -1; dx <= 1; dx++) { c.Put(tc + dx, bot + 3, Solid, "part"); c.Put(tc + dx, bot + 4, Solid, "part"); c.Paint(tc + dx, bot + 3, 1, 2, Concrete); }
                c.Put(tc, bot + 4, Solid, "tower_conc");                                // the one tile that draws the prop
            }
            for (int ty = 88 + my; ty <= 119 + my; ty++) for (int tx = 129 + mx; tx <= 183 + mx; tx++)       // clear the trees, brush and logs of the field in front of the barrier and the yard behind it
                if (!Barrier.Cells.Contains((tx, ty)) && c.Get(tx, ty) != Empty && !InTower(towers, tx, ty) && c.LookAt(tx, ty) != "deck_edge") c.Put(tx, ty, Empty);
            c.Keep(124 + mx, 86 + my, 66, 38);                                          // no trees or clutter round the barrier (the dresser leaves it as authored)
            c.Landmark("The Barrier", Barrier.CX, Barrier.StepY(Barrier.CX) + 1);   // Story 8: the Liberators' line on the north side (open ground, the cover line at y 120 + MoveY behind it)
        }

        public static MapLayout Tier4()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier4Old();
            const int S = Tier4Size;
            var c = new TerrainCanvas(S, S, TerrainCanvas.Seed("tier4"));
            c.FillAll(Empty, 0);
            c.Regions((x, y) =>
            {
                if (x >= 178 && x <= 252 && y >= 174 && (y <= 252 || x >= 232)) return "vanguard_barracks";
                float wob = (c.Noise(x, y, 30f, 101) - 0.5f) * 20f;
                return x < 159 + wob && y > 138 + wob * 0.5f ? "ghost_town" : "crimson_woods";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;

            // ---- ground: the town is left bare for the street pass; the woods are dark and red-leaved
            c.PaintWhere(DarkGrass, (x, y) => In(x, y, "crimson_woods"));
            c.PaintNoise(Dirt, 16f, 0.6f, 103, (x, y) => In(x, y, "crimson_woods"));
            c.PaintWhere(Dirt, (x, y) => In(x, y, "ghost_town"));
            c.PaintWhere(Gravel, (x, y) => In(x, y, "vanguard_barracks"));
            c.PaintNoise(Dirt, 14f, 0.5f, 105, (x, y) => In(x, y, "vanguard_barracks"));
            WildEdge(c, (x, y) => In(x, y, "crimson_woods") ? "redfoliage" : In(x, y, "ghost_town") ? "plaster" : "concrete");

            // ---- the woods: red thickets (old ones at 1.5x, a few more), then trees everywhere (the clusters overwrite them)
            foreach (var (bx, by, r) in new[] { (45, 60, 12), (90, 105, 8), (24, 21, 9), (126, 39, 9), (294 - 4, 45, 8), (168, 126, 7), (290, 150, 6), (60, 132, 5),
                                                (200, 18, 7), (270, 90, 8), (12, 150, 7), (230, 60, 6), (280, 20, 8), (170, 100, 6) })
                c.Blob(bx, by, r, Solid, 0, 0.5f, "redfoliage");
            c.Landmark("The Red Canopy", 45, 81);
            c.Grove(4, 4, S - 8, S - 8, 0.05f, "redtree", "deadtree", (x, y) => In(x, y, "crimson_woods"));
            c.Grove(4, 4, S - 8, S - 8, 0.02f, "redbush", null, (x, y) => In(x, y, "crimson_woods"));

            // ---- roads first: the clusters are pasted over them, as the old map drew its roads before its places
            c.Road(4, Dirt, (150, 0), (150, 90), (144, 144));                         // north through the woods to the Quarry Basin, down into town
            c.Road(4, Dirt, (150, 90), (195, 144), (232, 174));                       // from the firebase south-east to the Barrier
            c.Road(3, Dirt, (150, 80), (162, 56), (176, 46));                         // to the summer camp
            c.Road(3, Dirt, (150, 44), (112, 36), (82, 30));                          // west to the shrine
            c.Road(3, Dirt, (130, 90), (108, 100), (90, 108));                        // to the dead zealot and the deadfall
            c.Road(3, Dirt, (232, 174), (262, 140), (276, 118));                      // up the east side to the ranger's tower
            c.Road(3, Dirt, (232, 160), (222, 118), (214, 108));                      // to the loggers
            c.Road(5, Asphalt, (60, 299), (60, 222));                                 // the Dried Lake road in
            c.Road(5, Asphalt, (9, 175), (156, 175));                                 // the town's east-west streets
            c.Road(4, Asphalt, (144, 144), (144, 175));
            c.Road(5, Asphalt, (9, 220), (183, 220));
            c.Road(4, Asphalt, (66, 175), (66, 220));
            c.Road(5, Asphalt, (240, 299), (240, 262), (221, 250), (221, 241));      // the Rail-Yards road up to the compound's south gate
            c.Road(3, Dirt, (221, 262), (170, 270), (156, 262));                      // from the gate to the town's south-east

            // ---- the clusters
            foreach (var p in Tier4Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            BarrierBlock(c);
            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
                foreach (var p in Tier4Pieces)
                    if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H) { Interiors.Stamped.Add((st.seed, st.rows, st.x0 - p.Sx + p.Nx, st.y0 - p.Sy + p.Ny)); break; }

            c.Exit("quarry_basin", 150, 0).Exit("dried_lake", 60, 299).Exit("rail_yards", 240, 299);
            Ruin(c, 165, 162, 7, 6); Ruin(c, 288, 210, 6, 6, "concrete"); Ruin(c, 156, 285, 8, 6, "plaster");

            // ---- small camps between the places
            foreach (var (name, x, y, lit, tent) in Tier4Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }
            // ---- vignettes in free ground: woods (a body and pack, a hollow stump, a bone ring, fallen trunks, a cold fire), town (a burnt car, a collapsed ruin, rubble and a body, a cold fire, a shopping trolley row)
            int placed = 0;
            for (int tries = 0; tries < 1200 && placed < 40; tries++)
            {
                int x = 12 + c.Next(S - 40), y = 16 + c.Next(S - 36), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.HeightAt(i, j) != 0 || c.GroundOf(i, j) == Water || c.GroundOf(i, j) == Mud || c.RegionAt(i, j) == "vanguard_barracks" || j < 15 || j > 292 || i > 292) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2; int k = placed % 5;
                if (c.RegionAt(cxm, cym) == "crimson_woods")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Put(cxm + 1, cym, ScatterCover, "crate").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 2, cym - 1, ScatterCover, "debris"); break;
                        case 1: c.Clear(x, y, w, h, null); c.Put(cxm, cym, Solid, "deadtree").Deco(cxm + 1, cym + 1, "bones"); break;
                        case 2: c.Clear(x, y, w, h, Dirt); c.Ring(cxm, cym, 3, 3, ScatterCover, 0, "stones"); c.Deco(cxm, cym, "bones"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, null); for (int i = 0; i < 3; i++) c.Line(x + 1 + i * 3, y + 1, x + 2 + i * 3, y + 6, 1, ScatterCover, 0, true, "logs"); break;
                    }
                else
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Asphalt); c.Put(cxm, cym, HardCover, "wreck").Deco(cxm + 2, cym + 1, "oil").Put(cxm - 2, cym, ScatterCover, "tires"); break;
                        case 1: Ruin(c, x, y, 7, 6, "plaster"); break;
                        case 2: c.Clear(x, y, w, h, Dirt); c.Put(cxm, cym, Difficult, "rubble").Put(cxm + 1, cym + 1, Difficult, "rubble").Deco(cxm - 1, cym, "bones").Put(cxm + 2, cym - 1, ScatterCover, "debris"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, Concrete); for (int i = 0; i < 5; i++) c.Put(x + 1 + i, y + 3, ScatterCover, i % 2 == 0 ? "trash" : "crate"); break;
                    }
                placed++;
            }

            c.Scatter(ScatterCover, 0.006f);
            return Finish(c);
        }
    }
}
