// 2026-12-08 World stage 4 (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1), Tier 2 at 300x300. Same method as Tier1Spread.cs: the authored 200x200 map (TierMaps.Tier2Old)
// is cut into its clusters (the Plant, the Maze, the Nest, the bridges...), each pasted pixel for pixel at a new spot; the long structures that run the width of the
// map (the rim, the gulley with its three crossings, the south ridge with its three passes) are drawn again at 300 wide, and the ground between is new:
// roads, valley woods, basin yards, scrap fields, small camps and vignettes. Landmarks, exits, stashes and containers are anchors inside the clusters, so they move
// with them; the story code finds places by name and region, never by coordinate (Tier2Poi's radiant spots now look the landmark up).
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier2Size = 300;

        /// <summary>Where every Tier 2 cluster went (also the "what moved" list of the review). Rect on the old 200x200 canvas -> top-left on the new one.</summary>
        public static readonly Piece[] Tier2Pieces =
        {
            new Piece("Sniper's Lip", 112, 2, 16, 9, 172, 2),
            new Piece("Road Cut + Hub exit", 94, 0, 13, 15, 144, 0),
            new Piece("Radio Repeater", 172, 3, 10, 8, 262, 3),
            new Piece("Mine Adit", 34, 8, 13, 7, 58, 8),
            new Piece("Old Mine Works", 12, 14, 62, 25, 36, 14),
            new Piece("Burnt Tank", 124, 17, 14, 12, 189, 28),
            new Piece("Hunter's Shack", 174, 22, 12, 13, 262, 38),
            new Piece("Chokepoint Bridge", 90, 35, 22, 20, 140, 56),
            new Piece("The Ford", 20, 36, 16, 15, 37, 57),
            new Piece("Rail Bridge Camp", 154, 35, 18, 22, 235, 56),
            new Piece("Hanged Man's Tree", 72, 48, 12, 10, 106, 78),
            new Piece("The Wreck Line", 56, 60, 18, 14, 86, 94),
            new Piece("Overturned Lorry", 116, 70, 18, 8, 166, 106),
            new Piece("Central Plant + Smokestack", 4, 98, 86, 36, 18, 147),
            new Piece("Silo Row", 10, 136, 58, 16, 40, 200),
            new Piece("Loading Dock", 12, 150, 56, 24, 22, 232),
            new Piece("Workers' Flats", 74, 138, 18, 36, 118, 200),
            new Piece("Crane Cab + Chemical Dump", 8, 178, 28, 16, 40, 268),
            new Piece("Gatehouse", 42, 184, 18, 10, 104, 278),
            new Piece("Substation", 82, 182, 16, 13, 124, 268),
            new Piece("Tire Fort", 120, 85, 14, 11, 182, 136),
            new Piece("The Maze", 112, 98, 62, 54, 170, 162),
            new Piece("Scrap King's Nest", 174, 100, 26, 32, 274, 145),
            new Piece("Dog Kennels", 174, 134, 18, 14, 250, 196),
            new Piece("Crusher Row", 106, 156, 90, 14, 186, 236),
            new Piece("Truck Stop", 102, 174, 34, 25, 160, 264),
            new Piece("Rusted Bus", 144, 176, 10, 10, 222, 268),
            new Piece("Scrapper's Shack", 172, 179, 16, 13, 262, 266),
        };

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries.</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier2Camps =
        {
            ("Pine Hollow Fire", 122, 32, true, true), ("Charcoal Burners' Camp", 228, 24, true, true), 
            ("Drifters' Fire", 24, 100, true, true), ("Ridge Picket", 118, 112, false, false), ("Sentry Hollow", 222, 108, true, true), 
            ("Night Shift Fire", 130, 172, true, true), ("Pipe Yard Camp", 132, 250, true, true), ("Gantry Camp", 14, 222, true, true), 
            ("Salvagers' Fire", 156, 214, true, true), ("Hook Gang Fire", 284, 226, false, false), ("Breakers' Camp", 160, 240, true, true), 
        };

        // x of the three crossings (and the three passes): the old 40/100/160 at 1.5x
        const int T2West = 60, T2Mid = 150, T2East = 240;

        public static MapLayout Tier2()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier2Old();
            const int S = Tier2Size;
            var c = new TerrainCanvas(S, S, TerrainCanvas.Seed("tier2"));
            c.FillAll(Empty, 0);
            c.Regions((x, y) =>
            {
                float wob = (c.Noise(x, y, 30f, 61) - 0.5f) * 20f;
                if (y < 122 + wob * 0.3f) return "black_valley";
                return x < 150 + wob ? "industrial_basin" : "scrapyard";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;

            // ---- ground
            c.PaintWhere(DarkGrass, (x, y) => In(x, y, "black_valley"));
            c.PaintNoise(Dirt, 16f, 0.6f, 63, (x, y) => In(x, y, "black_valley"));
            c.PaintWhere(Concrete, (x, y) => In(x, y, "industrial_basin"));
            c.PaintNoise(Gravel, 14f, 0.55f, 65, (x, y) => In(x, y, "industrial_basin"));
            c.PaintNoise(Grass, 18f, 0.66f, 67, (x, y) => In(x, y, "industrial_basin"));
            c.PaintWhere(Dirt, (x, y) => In(x, y, "scrapyard"));
            c.PaintNoise(Gravel, 12f, 0.55f, 69, (x, y) => In(x, y, "scrapyard"));
            WildEdge(c, (x, y) => In(x, y, "black_valley") ? (y < 20 ? "cliff" : "foliage") : In(x, y, "industrial_basin") ? "foliage" : "junk");

            // ---- the structures that run the width of the map, drawn again at 300 wide
            c.Rect(0, 0, S, 13, Solid, 5, "cliff");                                  // the north rim and the gravel lane along it
            c.Rect(8, 5, S - 16, 2, Empty, 6); c.Paint(8, 5, S - 16, 2, Gravel);
            foreach (int rx in new[] { 87, 225 }) { c.Ramp(rx, 12, 0, -1, 6, 0, 6, 2); c.Paint(rx, 7, 2, 6, Dirt); }
            c.Rect(0, 61, S, 6, Difficult, -2, "rubble");                            // the gulley (rows 60-67) and the mud round it
            c.Paint(0, 60, S, 8, Mud);
            for (int x = 0; x < S; x++) if (c.Noise(x, 63, 4f, 71) > 0.55f) c.Put(x, 63, Difficult, null);
            for (int y = 14; y < 56; y++) c.Deco(243, y, "rail_v");                  // the rail line north and south of the broken bridge (the bridge piece carries its own stretch)
            for (int y = 78; y < 120; y++) c.Deco(243, y, "rail_v");
            // the valley's woods (old densities, 1.5x the ground) and the south ridge with its three passes
            c.Grove(4, 14, S - 8, 44, 0.035f, "pine", "tree");
            c.Grove(4, 70, S - 8, 48, 0.03f, "pine", "deadtree");
            for (int x = 0; x < S; x++)
            {
                if (Math.Abs(x - T2West) <= 6 || Math.Abs(x - T2Mid) <= 6 || Math.Abs(x - T2East) <= 6) continue;
                int top = 120 + (int)(c.Noise(x, 0, 7f, 73) * 3);
                c.Rect(x, top, 1, 6, Solid, 3, "cliff");
            }
            // ---- basin: a belt of old forest on the west edge and round the yards' south side; scrapyard: heaps of its own between the places
            c.Grove(4, 140, 14, 150, 0.05f, "pine", "tree");
            foreach (var (hx, hy, hr) in new[] { (168, 150, 3), (200, 150, 4), (156, 190, 3), (270, 230, 4), (170, 252, 3), (294, 200, 3), (210, 226, 3), (262, 124 + 20, 3), (190, 296 - 10, 3), (232, 292, 3), (300 - 14, 262, 3) })
                ScrapHeap(c, hx, hy, hr);

            // ---- the clusters
            foreach (var p in Tier2Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            // the wrecks along the valley road: the old formula at the new width, skipping the cluster that carries its own
            for (int i = 0; i < 16; i++)
            {
                int wx = 20 + i * 18 + (i % 2) * 3;
                if (Math.Abs(wx - T2Mid) < 10 || (wx > 80 && wx < 108)) continue;
                int wy = 98 + (i % 3);
                c.Put(wx, wy, Solid, "wreck").Put(wx + 1, wy, Solid, "wreck").Put(wx + 2, wy + 1, Difficult, "rubble");
            }

            // plan stamps are remembered by position (the harness checks them): move the old ones with their clusters
            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
                foreach (var p in Tier2Pieces)
                    if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H) { Interiors.Stamped.Add((st.seed, st.rows, st.x0 - p.Sx + p.Nx, st.y0 - p.Sy + p.Ny)); break; }

            // ---- roads: the Hub road down the middle (asphalt), the basin's streets, the valley and scrapyard tracks; every end meets a stub that came with a cluster
            c.Road(5, Asphalt, (150, 14), (150, 55));
            c.Road(5, Asphalt, (150, 76), (150, 143));
            c.Road(3, Dirt, (150, 40), (112, 38), (96, 32));                         // to the mine works
            c.Road(3, Dirt, (150, 40), (196, 42), (240, 46), (264, 46));             // to the burnt tank and the hunter's shack
            c.Road(3, Dirt, (104, 96), (150, 96), (190, 96), (225, 90), (243, 80));
            c.Road(3, Dirt, (85, 96), (62, 98), (60, 126));
            c.Road(3, Dirt, (70, 97), (52, 88), (45, 74));
            c.Road(3, Dirt, (243, 80), (240, 126));
            c.Road(3, Dirt, (150, 104), (130, 108), (118, 108));
            c.Road(5, Asphalt, (60, 126), (60, 143));
            c.Road(5, Asphalt, (18, 143), (150, 143));
            c.Road(4, Asphalt, (108, 143), (108, 299));
            c.Road(4, Asphalt, (22, 191), (108, 191));
            c.Road(3, Dirt, (108, 262), (84, 262), (62, 258));
            c.Road(4, Dirt, (150, 126), (152, 150), (168, 172));                     // from the passes down to the Maze
            c.Road(3, Dirt, (152, 140), (182, 142));
            c.Road(4, Dirt, (240, 126), (244, 150), (244, 190), (244, 236), (246, 252), (246, 299));
            c.Road(3, Dirt, (244, 190), (262, 184), (274, 178));
            c.Road(3, Dirt, (246, 258), (190, 258), (178, 264));
            c.Road(3, Dirt, (246, 258), (262, 266));
            Poles(c, 20, 134, 290, 134, 12);
            c.Exit("marshes", 246, 299).Exit("smugglers_run", 108, 299);

            // ---- small camps between the places: somewhere to stop (each is a landmark, so squads can claim it)
            foreach (var (name, x, y, lit, tent) in Tier2Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }
            // ---- vignettes between the places, by what the ground is: valley (wreck, body and pack, ruin, cold fire, dead tree), basin (containers, collapsed shed, drums, cold fire, pipe run),
            // scrapyard (a heap, a wreck row, a tyre ring, cold fire, a body in the scrap). Nothing to loot: they are reasons to look.
            int placed = 0;
            for (int tries = 0; tries < 900 && placed < 40; tries++)
            {
                int x = 12 + c.Next(S - 40), y = 16 + c.Next(S - 36), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.HeightAt(i, j) != 0 || c.GroundOf(i, j) == Water || c.GroundOf(i, j) == Mud || j < 15 || j > 292 || i > 292) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2; string reg = c.RegionAt(cxm, cym); int k = placed % 5;
                if (reg == "black_valley")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, null); c.Put(cxm, cym, HardCover, "wreck").Deco(cxm + 2, cym + 1, "bones").Put(cxm - 2, cym, ScatterCover, "debris"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Put(cxm + 1, cym, ScatterCover, "crate").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 2, cym - 1, ScatterCover, "logs"); break;
                        case 2: Ruin(c, x, y, 7, 6, "plaster"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, Dirt); c.Put(cxm, cym, Solid, "deadtree").Deco(cxm + 1, cym + 1, "bones").Deco(cxm - 1, cym + 1, "bones"); break;
                    }
                else if (reg == "industrial_basin")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Concrete); c.Rect(x + 1, y + 1, 4, 2, Solid, 0, "container"); c.Put(x + 6, y + 2, ScatterCover, "crate").Put(x + 2, y + 5, ScatterCover, "crate").Deco(x + 6, y + 5, "grime"); break;
                        case 1: Ruin(c, x, y, 7, 6, "metal"); break;
                        case 2: c.Clear(x, y, w, h, Gravel); for (int i = 0; i < 6; i++) c.Put(x + 1 + i, y + 2 + (i % 2) * 3, ScatterCover, "rustbarrel"); c.Deco(x + 3, y + 4, "puddle").Deco(x + 5, y + 4, "oil"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, Concrete); for (int i = 0; i < 8; i++) c.Deco(x + i, y + 3, i % 4 == 1 ? "pipepost" : "pipe"); c.Deco(x + 2, y + 4, "puddle"); break;
                    }
                else
                    switch (k)
                    {
                        case 0: ScrapHeap(c, cxm, cym, 3); break;
                        case 1: c.Clear(x, y, w, h, null); for (int i = 0; i < 3; i++) c.Put(x + 1 + i * 3, y + 3 + (i % 2), HardCover, "wreck"); c.Deco(x + 4, y + 6, "oil"); break;
                        case 2: c.Clear(x, y, w, h, Dirt); for (int i = 0; i < 12; i++) { double a = i * 0.52; c.Put(cxm + (int)(Math.Cos(a) * 3), cym + (int)(Math.Sin(a) * 3), ScatterCover, "tires"); } break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 1, cym, ScatterCover, "debris").Put(cxm - 2, cym - 1, ScatterCover, "crate"); break;
                    }
                placed++;
            }

            c.Scatter(ScatterCover, 0.008f);
            c.Paste(o, 15, 103, 52, 24, 29, 152, false);   // the Central Plant's hall again, as authored: the vignettes had put a collapsed shed and a drum dump inside it (pasted last, so nothing else on the map moves)
            // 2026-12-29 (Yan: "there's buildings inside the building"): the room grid's four "#D#" pieces, at scale 3, stood in the hall as solid windowed blocks. Cleared here, after everything, so nothing else moves.
            foreach (var (bx, by) in new[] { (29, 155), (71, 155), (29, 170), (71, 170) }) c.Clear(bx, by, 9, 3, Concrete, false);
            return Finish(c);
        }
    }
}
