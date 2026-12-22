// 2026-12-08 World stage 2 (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1): Tier 1 at 300x300. The authored 200x200 map (TierMaps.Tier1Old) is cut into its
// clusters (village, cemetery, farmstead, depot, ...); each cluster is pasted pixel for pixel at a new spot, and the ground between them is
// new: long roads, a stream, forest sections, small bonfire camps and a few vignettes. Landmarks, exits, stashes and containers are anchors
// inside the clusters, so they move with them; the story code finds places by name and region, never by coordinate.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier1Size = 300;

        /// <summary>One authored cluster: its rect on the old 200x200 canvas and where its top-left goes on the new one.</summary>
        public readonly struct Piece
        {
            public readonly string Name; public readonly int Sx, Sy, W, H, Nx, Ny;
            public Piece(string name, int sx, int sy, int w, int h, int nx, int ny) { Name = name; Sx = sx; Sy = sy; W = w; H = h; Nx = nx; Ny = ny; }
        }

        /// <summary>Where every cluster went (also the "what moved" list of the review).</summary>
        public static readonly Piece[] Tier1Pieces =
        {
            new Piece("Bonfire Village + Checkpoint Gate", 56, 144, 60, 56, 106, 244),
            new Piece("Old Cemetery + Chapel Crypt", 12, 156, 38, 34, 38, 236),
            new Piece("Old Farmstead", 12, 108, 48, 43, 44, 168),
            new Piece("Rust Culvert + Roadside Station", 88, 119, 36, 28, 138, 150),
            new Piece("Rail Depot", 13, 66, 67, 40, 50, 108),
            new Piece("Radio Mast Hill", 92, 22, 22, 26, 140, 16),
            new Piece("Logging Camp", 96, 67, 27, 26, 145, 72),
            new Piece("Hunter's Hide", 119, 86, 13, 15, 190, 90),
            new Piece("Sniper Nest", 82, 100, 10, 10, 128, 112),
            new Piece("Burnt-Out Carrier", 78, 106, 8, 6, 120, 140),
            new Piece("Bus Stop", 100, 147, 10, 9, 153, 207),
            new Piece("Lone Grave", 119, 148, 10, 10, 192, 200),
            new Piece("Crashed Car", 70, 126, 12, 10, 100, 196),
            new Piece("Collapsed Footbridge", 78, 137, 6, 6, 128, 185),
            new Piece("Dead Scavenger's Camp", 9, 43, 11, 10, 22, 40),
            new Piece("Old Well", 3, 103, 10, 9, 14, 150),
            new Piece("Transformer Yard", 126, 170, 16, 13, 196, 264),
            new Piece("Army Field Camp", 148, 148, 42, 40, 232, 236),
            new Piece("Pumping Station", 148, 112, 34, 28, 232, 176),
            new Piece("Fishing Village", 146, 56, 46, 43, 236, 96),
            new Piece("Flooded Bunker + planks", 166, 14, 30, 20, 250, 24),
            new Piece("Sunken Tanker", 136, 33, 14, 10, 205, 75),
            new Piece("Duck Blind", 146, 16, 12, 12, 228, 44),
            new Piece("Reed Blind", 172, 98, 13, 13, 274, 138),
            new Piece("Fisherman's Shack", 180, 109, 16, 14, 268, 158),
        };
        // the Cutting (north of the depot) is stretched: its uniform middle row is repeated, so the walk up the rail line is 43 tiles longer
        const int CuttingStretch = 43;

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries.</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier1Camps =
        {
            ("Drovers' Rest", 140, 212, true, true), ("Milestone Fire", 176, 222, true, false), ("Trappers' Camp", 28, 112, true, true),
            ("Marsh Edge Fire", 196, 122, true, false), ("Pylon Camp", 168, 203, false, false), ("Hunters' Lodge", 112, 42, true, true),
            ("Linesmen's Fire", 125, 58, true, false), ("Reed Fire", 262, 214, true, false), ("Smoke Camp", 215, 245, false, false),
        };

        public static MapLayout Tier1()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier1Old();
            var c = new TerrainCanvas(Tier1Size, Tier1Size, TerrainCanvas.Seed("tier1"));
            c.FillAll(Empty, 0);

            c.Regions((x, y) =>
            {
                if (x >= 108 && x <= 150 && y >= 246 && y <= 286) return "bonfire_village";
                float wob = (c.Noise(x, y, 33f, 11) - 0.5f) * 27f;
                if (x > 206 + wob && y < 212 + wob * 0.5f) return "marshes";
                if (x < 190 + wob && y < 150 + wob * 0.6f) return "smugglers_run";
                return "perimeter";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;

            c.PaintWhere(Grass, (x, y) => true);
            c.PaintNoise(DarkGrass, 26f, 0.52f, 21);
            c.PaintNoise(Dirt, 18f, 0.66f, 23, (x, y) => In(x, y, "perimeter") || In(x, y, "bonfire_village"));
            c.PaintNoise(DarkGrass, 14f, 0.45f, 25, (x, y) => In(x, y, "smugglers_run") && x > 96);
            c.PaintNoise(Gravel, 16f, 0.62f, 27, (x, y) => In(x, y, "smugglers_run") && x < 96);
            c.PaintWhere(Mud, (x, y) => In(x, y, "marshes"));
            WildEdge(c, (x, y) => "foliage");

            // ---- woods: the old blobs and groves at 1.5x, then the clusters go on top
            foreach (var (bx, by, r) in new[] { (12, 30, 13), (22, 8, 10), (8, 58, 9), (76, 14, 10), (88, 50, 9), (122, 22, 11), (126, 62, 8), (70, 60, 6), (186, 160, 7), (8, 92, 6) })
                c.Blob(bx * 3 / 2, by * 3 / 2, r * 3 / 2, Solid, 0, 0.5f, "foliage");
            c.Blob(30, 120, 14, Solid, 0, 0.5f, "foliage"); c.Blob(18, 205, 10, Solid, 0, 0.5f, "foliage"); c.Blob(185, 40, 12, Solid, 0, 0.5f, "foliage"); c.Blob(110, 60, 10, Solid, 0, 0.5f, "foliage");
            c.Blob(185, 135, 9, Solid, 0, 0.5f, "foliage"); c.Blob(205, 215, 10, Solid, 0, 0.5f, "foliage"); c.Blob(110, 190, 8, Solid, 0, 0.5f, "foliage"); c.Blob(172, 230, 8, Solid, 0, 0.5f, "foliage");
            c.Grove(4, 4, 90, 105, 0.05f, "pine", "tree");
            c.Grove(96, 4, 100, 165, 0.06f, "pine", "tree");
            c.Grove(4, 150, 75, 90, 0.014f, "tree", "pine");
            c.Grove(165, 210, 45, 80, 0.012f, "tree");
            c.Grove(168, 150, 40, 55, 0.02f, "tree", "pine");

            // the stream that drains the fields: west of the farm road, under the main road at the Rust Culvert, on into the marsh
            Stream(c, 3, (3, 224), (30, 223), (70, 224), (105, 216), (124, 196), (138, 180), (146, 172), (160, 171), (185, 167), (205, 160));

            // ---- the clusters
            foreach (var p in Tier1Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            // the Cutting: 66 rows, the uniform row 22 repeated
            const int cx = 65;
            c.Paste(o, 28, 0, 48, 22, cx, 0);
            for (int k = 0; k < CuttingStretch; k++) c.Paste(o, 28, 22, 48, 1, cx, 22 + k, false);
            c.Paste(o, 28, 23, 48, 43, cx, 22 + CuttingStretch);

            // plan stamps are remembered by position (the harness checks them): move the old ones with their clusters
            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
            {
                int nx = -1, ny = -1;
                foreach (var p in Tier1Pieces) if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H) { nx = st.x0 - p.Sx + p.Nx; ny = st.y0 - p.Sy + p.Ny; }
                if (st.x0 >= 28 && st.x0 < 76 && st.y0 >= 0 && st.y0 < 66) { nx = st.x0 - 28 + cx; ny = st.y0 + (st.y0 >= 23 ? CuttingStretch - 1 : 0); }
                if (nx >= 0) Interiors.Stamped.Add((st.seed, st.rows, nx, ny));
            }

            // ---- roads: main asphalt from the gate to the fork, the north-west branch to the depot, tracks to the woods and the marsh
            c.Road(5, Asphalt, (150, 243), (150, 179));
            c.Road(5, Asphalt, (150, 149), (150, 128));
            c.Road(5, Asphalt, (150, 128), (130, 134), (112, 143), (104, 150));
            c.Road(3, Dirt, (151, 128), (178, 135), (205, 150));
            c.Road(3, Dirt, (150, 127), (153, 110), (155, 99));
            c.Road(3, Dirt, (155, 71), (153, 60), (151, 50));
            c.Road(3, Dirt, (205, 150), (216, 170), (233, 190));
            c.Road(3, Dirt, (129, 243), (125, 228), (112, 214), (95, 200), (89, 191));
            c.Road(2, Dirt, (109, 272), (95, 272), (88, 252), (74, 252));
            c.Road(3, Dirt, (166, 276), (185, 272), (196, 270));
            c.Road(3, Dirt, (212, 270), (222, 262), (233, 255));
            c.Road(2, Dirt, (172, 92), (190, 96));
            Poles(c, 203, 263, 126, 138, 10);
            Boardwalk(c, (205, 150), (222, 150), (222, 64), (240, 64), (240, 40), (250, 40), (250, 0));
            Boardwalk(c, (222, 118), (238, 118));
            c.Exit("scrapyard", 250, 0);
            c.Landmark("The Causeway", 222, 108);
            // the lake south of the fishing village's jetty (the old map's dresser noise happened to put water there; the new coordinates would not): kept, so the dresser leaves it
            for (int y = 137; y <= 153; y++) for (int x = 238; x <= 272; x++)
            {
                float ex = (x - 254) / 16f, ey = (y - 145) / 8.5f;
                if (ex * ex + ey * ey < 0.85f + (c.Noise(x, y, 5f, 66) - 0.5f) * 0.5f && c.Get(x, y) == Empty && c.LookAt(x, y) == null) { c.Put(x, y, Difficult, null); c.Paint(x, y, 1, 1, Water); c.Keep(x, y, 1, 1); }
            }
            c.Road(2, Dirt, (26, 46), (27, 52), (30, 75), (40, 110), (46, 125), (52, 125));   // the dead scavenger's camp sat in a clearing; now a trail leads out of the west woods to the depot yard

            // ---- small bonfire camps between the places: somewhere to stop (each is a landmark, so squads can claim it)
            foreach (var (name, x, y, lit, tent) in Tier1Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }
            // ---- vignettes in the woods: a wreck, a body and a pack, a ruin, an old hunters' fire, a field gone to seed (nothing to loot: they are reasons to look)
            int placed = 0;
            for (int tries = 0; tries < 400 && placed < 26; tries++)
            {
                int x = 12 + c.Next(Tier1Size - 40), y = 12 + c.Next(Tier1Size - 40), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.RegionAt(i, j) == "bonfire_village" || c.GroundOf(i, j) == Water) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2;
                switch (placed % 5)
                {
                    case 0: c.Clear(x, y, w, h, null); c.Put(cxm, cym, HardCover, "wreck").Deco(cxm + 2, cym + 1, "bones").Put(cxm - 2, cym, ScatterCover, "debris"); break;
                    case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Put(cxm + 1, cym, ScatterCover, "crate").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 2, cym - 1, ScatterCover, "logs"); break;
                    case 2: Ruin(c, x, y, 7, 6); break;
                    case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                    default: Field(c, x, y, 10, 8); break;
                }
                placed++;
            }

            c.Scatter(ScatterCover, 0.01f);
            return Finish(c);
        }
    }
}
