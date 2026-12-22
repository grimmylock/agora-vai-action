// 2026-12-11 World stage 4d (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1), Tier 5 at 300x300. Same method as Tier1-4 Spread: the authored 200x200 map (TierMaps.Tier5Old)
// is cut into clusters, each pasted pixel for pixel at 1.5x of its old corner (the Pit with its Grinder terraces, the Blast Shack over the Underground Labyrinth, the Dry Dock over
// the Drydock Tunnels, the slipway hatch to the Lattice Foundry, the Broadcast Van over Secret Lab Gamma...); the ground between is new: roads, the mast array at 300 wide,
// small camps and vignettes. Landmarks, exits, stashes and containers are anchors inside the clusters and move with them.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier5Size = 300;

        /// <summary>Where every Tier 5 cluster went. Rect on the old 200x200 canvas -> top-left on the new one.</summary>
        public static readonly Piece[] Tier5Pieces =
        {
            new Piece("The Pit + Generator Shed + Sandbag Nest", 60, 108, 81, 84, 90, 162),
            new Piece("Blast Shack", 144, 124, 12, 12, 216, 186),
            new Piece("Mining Camp", 8, 116, 52, 62, 12, 174),
            new Piece("Overturned Excavator", 160, 178, 8, 8, 240, 267),
            new Piece("Sinkhole", 145, 165, 10, 10, 218, 248),
            new Piece("The Hulks", 8, 8, 44, 40, 12, 12),
            new Piece("Fish Cannery", 54, 6, 32, 22, 81, 9),
            new Piece("Second Wreck", 56, 28, 34, 12, 84, 42),
            new Piece("Hermit's Shack", 86, 6, 8, 10, 129, 9),
            new Piece("Beached Lifeboat", 48, 48, 8, 6, 72, 72),
            new Piece("Anchor Chains", 28, 49, 20, 5, 42, 74),
            new Piece("Dead Diver", 72, 52, 8, 6, 108, 78),
            new Piece("Buoy Pile", 84, 42, 8, 8, 126, 63),
            new Piece("Captain's Row", 54, 64, 40, 36, 81, 96),
            new Piece("Dry Dock + Shipyard + Lighthouse", 2, 54, 48, 62, 3, 81),
            new Piece("Relay Station", 126, 36, 48, 50, 189, 54),
            new Piece("Control Bunker", 102, 82, 24, 16, 153, 123),
            new Piece("Transformer Field", 174, 16, 24, 32, 261, 24),
            new Piece("Fuel Depot", 174, 114, 24, 64, 261, 171),
            new Piece("Dead Broadcast Van", 182, 90, 12, 12, 273, 135),
            new Piece("Mast Perch", 108, 46, 10, 10, 162, 69),
            new Piece("Bone Circle", 116, 66, 10, 10, 174, 99),
            new Piece("Radio Van", 158, 94, 8, 6, 237, 141),
            new Piece("Generator Hut", 184, 178, 10, 14, 276, 267),
        };

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries (the list of the region the fire is in).</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier5Camps =
        {
            ("Caulkers' Camp", 25, 62, true, true), ("Beachcombers' Fire", 60, 155, true, false), ("Tide Line Fire", 135, 110, true, true), ("Winch Gang Camp", 140, 35, true, true),
            ("Dish Keepers' Camp", 160, 30, true, true), ("Cable Layers' Fire", 255, 100, true, false), ("Substation Fire", 190, 25, true, true), ("Insulators' Camp", 210, 120, true, true),
            ("Drillers' Camp", 70, 255, true, true), ("Blasters' Camp", 240, 215, true, true), ("Spoil Heap Fire", 200, 285, false, false), ("Truckers' Fire", 120, 275, true, true),
        };

        public static MapLayout Tier5()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier5Old();
            const int S = Tier5Size;
            var c = new TerrainCanvas(S, S, TerrainCanvas.Seed("tier5"));
            c.FillAll(Empty, 0);
            c.Regions((x, y) =>
            {
                float wob = (c.Noise(x, y, 30f, 121) - 0.5f) * 18f;
                if (y > 156 + wob * 0.4f && x < 258 + wob) return "quarry_basin";
                return x < 144 + wob ? "ship_graveyard" : "antenna_grid";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;

            // ---- ground
            c.PaintWhere(Gravel, (x, y) => In(x, y, "quarry_basin"));
            c.PaintNoise(Sand, 18f, 0.58f, 123, (x, y) => In(x, y, "quarry_basin"));
            c.PaintWhere(Sand, (x, y) => In(x, y, "ship_graveyard"));
            c.PaintNoise(Mud, 16f, 0.6f, 125, (x, y) => In(x, y, "ship_graveyard"));
            c.PaintWhere(Gravel, (x, y) => In(x, y, "antenna_grid"));
            c.PaintNoise(Dirt, 18f, 0.52f, 127, (x, y) => In(x, y, "antenna_grid"));
            c.PaintNoise(DarkGrass, 24f, 0.66f, 129, (x, y) => In(x, y, "antenna_grid"));
            WildEdge(c, (x, y) => In(x, y, "ship_graveyard") ? "junk" : In(x, y, "antenna_grid") ? "concrete" : "cliff");

            // ---- the Array: masts in a grid across the north-east field (the old grid at 1.5x spacing), clear of the relay compound and the road
            for (int gx = 148; gx < 296; gx += 14)
                for (int gy = 12; gy < 160; gy += 14)
                    if (!(gx > 180 && gx < 246 && gy > 46 && gy < 112) && Math.Abs(gx - 225) > 4 && In(gx, gy, "antenna_grid")) c.Put(gx, gy, Solid, "antenna");
            c.Landmark("The Array", 177, 33);

            // ---- roads first: the clusters are pasted over them, as the old map drew its roads before its places
            c.Road(5, Gravel, (150, 299), (150, 254));                                // in from the Crimson Woods, towards the pit's south ramp
            c.Road(4, Gravel, (150, 254), (200, 246), (250, 200), (262, 165), (228, 150), (225, 127));   // east round the pit, up to the relay
            c.Road(4, Asphalt, (225, 0), (225, 54));                                  // the Antenna Grid's road from the City, to the relay's north gate
            c.Road(4, Asphalt, (225, 104), (225, 127));
            c.Road(3, Dirt, (150, 254), (100, 252), (70, 230), (62, 205));            // west to the mining camp's gate
            c.Road(3, Dirt, (103, 203), (62, 205));
            c.Road(3, Dirt, (225, 150), (225, 186));                                  // to the blast shack
            c.Road(3, Dirt, (37, 172), (40, 148), (70, 120), (95, 112), (110, 70), (100, 30));   // the mining camp's north gate up the shore to the captain's row and the cannery
            c.Road(3, Dirt, (119, 115), (160, 100), (190, 100), (225, 127));          // from the shore to the antenna road
            c.Road(3, Dirt, (160, 100), (162, 78));                                   // to the mast perch
            c.Road(3, Dirt, (150, 152), (150, 162));
            c.Road(3, Dirt, (150, 162), (150, 152), (158, 150), (164, 150), (169, 148));            // 2026-12-14: the serpentine road up from the basin's north rim to the bunker apron (Tier5Story)

            // ---- the clusters
            foreach (var p in Tier5Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
                foreach (var p in Tier5Pieces)
                    if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H) { Interiors.Stamped.Add((st.seed, st.rows, st.x0 - p.Sx + p.Nx, st.y0 - p.Sy + p.Ny)); break; }

            c.Landmark("North Rim", 150, 162).Landmark("Lower Switchback", 150, 152).Landmark("Second Bend", 158, 150).Landmark("Drainage Ditch", 162, 152).Landmark("Upper Switchback", 168, 149);
            c.Line(160, 153, 165, 153, 1, Difficult, 0, true, "rubble"); Sandbags(c, 147, 154, 6, 2, 0); Sandbags(c, 156, 152, 5, 2, 0); Sandbags(c, 165, 151, 5, 2, 0);
            c.Landmark("Rust Flat", 96, 75).Landmark("Sandbag Nest", 160, 246).Landmark("Generator Shed", 97, 247);   // the last two stood on the old south rim, just outside their cluster
            c.Exit("crimson_woods", 150, 299).Exit("abandoned_city", 225, 0);
            Ruin(c, 150, 90, 7, 6, "concrete"); Ruin(c, 90, 156, 8, 6); Ruin(c, 240, 288, 6, 5, "concrete");
            Poles(c, 156, 162, 255, 162, 10);

            // ---- small camps between the places
            foreach (var (name, x, y, lit, tent) in Tier5Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }
            // ---- vignettes in free ground: shore (a hull, a body and pack, drums, a cold fire, a cable coil), quarry (a spoil heap, a machine wreck, crates and tarp, a cold fire, a tipped cart), antenna (a fallen mast, bones, a cold fire, a radio crate, a cable run)
            int placed = 0;
            for (int tries = 0; tries < 1200 && placed < 40; tries++)
            {
                int x = 12 + c.Next(S - 40), y = 16 + c.Next(S - 36), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.HeightAt(i, j) != 0 || c.GroundOf(i, j) == Water || c.GroundOf(i, j) == Mud || j < 15 || j > 292 || i > 292) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2; string reg = c.RegionAt(cxm, cym); int k = placed % 5;
                if (reg == "ship_graveyard")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, null); c.Rect(cxm - 2, cym, 4, 1, Solid, 0, "hull"); c.Deco(cxm + 3, cym + 1, "bones"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Put(cxm + 1, cym, ScatterCover, "crate").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 2, cym - 1, ScatterCover, "debris"); break;
                        case 2: c.Clear(x, y, w, h, null); for (int i = 0; i < 5; i++) c.Put(x + 1 + i, y + 2 + (i % 2) * 2, ScatterCover, "rustbarrel"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, null); c.Ring(cxm, cym, 1, 2, ScatterCover, 0, "stones"); break;
                    }
                else if (reg == "quarry_basin")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Gravel); c.Blob(cxm, cym, 3, ScatterCover, 0, 0.4f, "rubble"); break;
                        case 1: c.Clear(x, y, w, h, null); c.Put(cxm, cym, HardCover, "machine").Put(cxm + 1, cym, HardCover, "part").Deco(cxm - 1, cym + 2, "oil"); break;
                        case 2: c.Clear(x, y, w, h, Gravel); c.Put(cxm, cym, ScatterCover, "crate").Put(cxm + 1, cym + 1, ScatterCover, "crate").Put(cxm - 2, cym, ScatterCover, "debris").Deco(cxm, cym + 2, "bones"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, null); c.Put(cxm, cym, ScatterCover, "tires").Put(cxm + 1, cym, HardCover, "part").Put(cxm + 2, cym, HardCover, "part"); break;
                    }
                else
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, null); c.Line(x + 1, cym, x + w - 2, cym + 1, 1, Difficult, 0, true, "rubble"); c.Put(x + 1, cym, Solid, "antenna"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 1, cym, ScatterCover, "debris"); break;
                        case 2: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        case 3: c.Clear(x, y, w, h, Gravel); c.Put(cxm, cym, ScatterCover, "crate").Put(cxm + 1, cym, ScatterCover, "crate").Put(cxm, cym + 1, ScatterCover, "rustbarrel"); break;
                        default: c.Clear(x, y, w, h, Gravel); for (int i = 0; i < 8; i++) c.Deco(x + i, y + 3, "rail"); break;
                    }
                placed++;
            }

            c.Scatter(ScatterCover, 0.006f);
            return Finish(c);
        }
    }
}
