// 2026-12-08 World stage 4b (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1), Tier 3 at 300x300. Same method as Tier1Spread.cs / Tier2Spread.cs: the authored 200x200 map (TierMaps.Tier3Old)
// is cut into clusters, each pasted pixel for pixel at a new spot (the Hub moves by (+50,+100), see Bazaar.MoveX/MoveY); the ground between is new: the two Hub roads north, tracks,
// the cracked lakebed with its small camps and finds, the yard's gravel and rails. Landmarks, exits, stashes and containers are anchors inside the clusters and move with them.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier3Size = 300;

        /// <summary>Where every Tier 3 cluster went. Rect on the old 200x200 canvas -> top-left on the new one.</summary>
        /// <summary>2026-12-08 (Yan: "the big ship"): the Stranded Ferry on the dried lake is the interior ship at its own size (112 x 58, bow east; ArtSource/plans/stranded_ferry_v2.py).
        /// Its bow door is the way in, on the interior's Ferry Ramp row. The lake pieces must keep clear of this rectangle (Program.cs checks it).</summary>
        public const int FerryX = 8, FerryY = 32, FerryW = 112, FerryH = 58;

        /// <summary>Local ferry coordinates (0..FerryW-1, 0..FerryH-1): a boat's outline inside the box. The stern is rounded, the bow tapers to a blunt nose
        /// (8 tiles tall at the bow ramp, so the bow door sits on the hull), the middle is the full width.</summary>
        static bool InFerryHull(int x, int y)
        {
            const double cy = (FerryH - 1) / 2.0, hw = FerryH / 2.0;
            double half = hw;
            if (x < 14) { double t = (14 - x) / 14.0; half = Math.Max(12, hw * Math.Sqrt(Math.Max(0, 1 - t * t))); }   // the stern: rounded
            else if (x > 80) half = 8 + (hw - 8) * (111 - x) / 31.0;     // the bow: a pointed nose, 8 tiles tall at the bow ramp
            return Math.Abs(y - cy) <= half;
        }

        static void BigFerry(TerrainCanvas c)
        {
            for (int y = 0; y < FerryH; y++)
                for (int x = 0; x < FerryW; x++)
                    if (InFerryHull(x, y)) c.Put(FerryX + x, FerryY + y, Solid, "hull");     // the hull: a boat's outline, rounded stern, tapering bow (Yan's annotation, 2026-12-08)
            c.Rect(FerryX + 96, FerryY + 21, 10, 15, Solid, 3, "window");                   // the bridge at the bow, inside the bow's taper
            c.Rect(FerryX + 60, FerryY + 22, 8, 12, Solid, 2, "concrete");                  // the funnel, amidships
            c.Paint(FerryX + 112, FerryY + 27, 4, 9, Grate);                                // the car ramp on the lakebed, in front of the bow door
            c.Put(FerryX + 111, FerryY + 31, Door, "metal");                                 // the bow door: the way in
            c.Paint(FerryX + 111, FerryY + 31, 1, 1, Grate);
            c.Landmark("Stranded Ferry", FerryX + 113, FerryY + 31).Exit("stranded_ferry", FerryX + 111, FerryY + 31);
        }

        public static readonly Piece[] Tier3Pieces =
        {
            new Piece("Scavenger's Hub", 64, 140, 72, 60, 114, 240),
            new Piece("Sentinel Outpost", 90, 116, 22, 16, 140, 186),
            new Piece("Weather Station", 74, 8, 16, 14, 104, 14),
            new Piece("Dead Surveyor", 78, 55, 8, 8, 134, 66),   // 2026-12-08: moved east, off the big ferry's bow
            new Piece("Sub-Station House", 36, 66, 40, 29, 28, 108),
            new Piece("Downed Helicopter", 75, 72, 8, 6, 100, 100),
            new Piece("Drainage Sump", 56, 96, 12, 12, 84, 132),
            new Piece("Rowboat", 68, 126, 8, 8, 110, 176),
            new Piece("Lakeside Camp", 4, 98, 52, 43, 6, 150),
            new Piece("Water Works", 14, 146, 40, 42, 30, 214),
            new Piece("Roadside Shrine", 6, 190, 10, 10, 8, 290),
            new Piece("Freight Platform", 128, 42, 44, 8, 200, 68),
            new Piece("Rail Culvert", 116, 40, 10, 10, 188, 66),
            new Piece("Signal Tower", 182, 36, 10, 16, 254, 62),
            new Piece("Burned Locomotive", 147, 54, 18, 6, 219, 80),
            new Piece("Container Stacks", 110, 66, 78, 28, 186, 120),
            new Piece("Roundhouse", 116, 106, 48, 24, 206, 176),
            new Piece("Billboard Perch", 138, 130, 6, 9, 170, 140),
            new Piece("Loco Depot", 144, 138, 50, 38, 222, 216),
            new Piece("Track Workers' Hut", 184, 182, 10, 12, 262, 262),
        };

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries.</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier3Camps =
        {
            ("Salt Pan Fire", 30, 22, true, true), ("Gauge Keepers' Camp", 12, 98, true, true), ("Cracked Bed Camp", 84, 98, true, true)   /* 2026-12-08: moved off the big ferry (FerryX/Y) */, ("Causeway Fire", 136, 118, false, false),
            ("Boatmen's Fire", 84, 196, true, false), ("Switchmen's Fire", 172, 36, true, true), ("Brakemen's Camp", 280, 96, true, true), ("Shunters' Fire", 232, 160, true, false),
            ("Coalers' Camp", 276, 200, true, true), ("Yardmaster's Fire", 196, 232, true, false), ("Tie Pile Fire", 280, 284, false, false),
        };

        public static MapLayout Tier3()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier3Old();
            const int S = Tier3Size;
            var c = new TerrainCanvas(S, S, TerrainCanvas.Seed("tier3"));
            c.FillAll(Empty, 0);
            c.Regions((x, y) =>
            {
                if (x >= 116 && x <= 184 && y >= 242) return "scavengers_hub";
                float wob = (c.Noise(x, y, 30f, 81) - 0.5f) * 18f;
                return x < 153 + wob ? "dried_lake" : "rail_yards";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;
            bool Lakebed(int x, int y) => In(x, y, "dried_lake") && y < 205 + c.Noise(x, y, 14f, 83) * 15 && x > 6;

            c.PaintWhere(Grass, (x, y) => true);
            c.PaintNoise(DarkGrass, 22f, 0.55f, 85);
            c.PaintWhere(Sand, Lakebed);
            c.PaintNoise(Gravel, 12f, 0.6f, 87, Lakebed);
            c.PaintNoise(Mud, 9f, 0.7f, 89, Lakebed);
            c.PaintWhere(Gravel, (x, y) => In(x, y, "rail_yards") && y < 195);
            c.PaintNoise(Dirt, 14f, 0.55f, 91, (x, y) => In(x, y, "rail_yards"));
            c.PaintWhere(Dirt, (x, y) => In(x, y, "scavengers_hub"));
            WildEdge(c, (x, y) => In(x, y, "dried_lake") ? (y < 150 ? "cliff" : "foliage") : In(x, y, "rail_yards") ? "concrete" : "foliage");

            // ---- the yard's rails (three tracks, 160-292), a pole line, the woods of the north-east and the shore's belt of old forest
            for (int x = 160; x < 293; x++) { c.Deco(x, 76, "rail"); c.Deco(x, 82, "rail"); c.Deco(x, 88, "rail"); }
            c.Grove(160, 4, 132, 54, 0.03f, "pine", "tree");
            c.Grove(190, 150, 100, 130, 0.012f, "tree");
            c.Grove(4, 200, 12, 90, 0.05f, "pine", "tree");
            // Tower Line: dead masts marching across the lakebed (the old one had a gap where its landmark stands)
            for (int i = 0; i < 10; i++) if (i != 4) c.Put(14 + i * 14, 40 + (i % 2), Solid, "antenna");
            c.Landmark("Tower Line", 70, 26);   // 2026-12-08: moved north of the big ferry
            c.Landmark("The Flats", 24, 112);

            // ---- the clusters
            foreach (var p in Tier3Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            for (int y = 254; y < 293; y++) c.Deco(254, y, "rail_v");   // the spur south of the depot to the track workers' hut
            Poles(c, 160, 50, 290, 50, 10);

            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
                foreach (var p in Tier3Pieces)
                    if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H)
                {
                    int nx = st.x0 - p.Sx + p.Nx, ny = st.y0 - p.Sy + p.Ny;
                    bool onFerry = nx >= FerryX - 8 && nx < FerryX + FerryW && ny >= FerryY - 8 && ny < FerryY + FerryH;   // 2026-12-08: a hut under the big ferry is dropped with it
                    if (!onFerry) Interiors.Stamped.Add((st.seed, st.rows, nx, ny));
                    break;
                }

            // ---- roads: the Hub road north, forking to Ghost Town (north-west) and Vanguard Barracks (north-east); tracks to the places
            c.Road(5, Asphalt, (150, 239), (150, 202));
            c.Road(5, Asphalt, (150, 185), (150, 170));
            c.Road(4, Asphalt, (150, 170), (142, 150), (138, 100), (132, 60), (124, 31), (100, 28), (60, 14), (60, 0));   // 2026-12-08: round the big ferry's bow, north of the Weather Station
            c.Road(4, Asphalt, (150, 170), (160, 152), (160, 50), (200, 38), (240, 30), (240, 0));
            c.Road(3, Dirt, (136, 77), (122, 62));   // 2026-12-08: the track ends at the ferry's bow ramp
            c.Road(3, Dirt, (138, 118), (68, 118));
            c.Road(3, Dirt, (138, 102), (108, 102));
            c.Road(3, Dirt, (138, 138), (96, 138));
            c.Road(3, Dirt, (150, 180), (118, 180));
            c.Road(3, Dirt, (150, 172), (58, 172));
            c.Road(3, Dirt, (116, 268), (70, 262), (66, 252));
            c.Road(3, Dirt, (160, 150), (186, 134));
            c.Road(3, Dirt, (160, 190), (206, 188));
            c.Road(3, Dirt, (184, 268), (215, 262), (224, 250));
            c.Road(2, Dirt, (254, 292), (262, 268));
            c.Exit("ghost_town", 60, 0).Exit("vanguard_barracks", 240, 0);

            // ---- small camps between the places
            foreach (var (name, x, y, lit, tent) in Tier3Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }
            // ---- vignettes: on the lakebed (a hull, a body and pack, a dead tree, a cold fire, a cairn), in the yards (a wagon, containers, crates and tarp, a cold fire, a ruin). Nothing to loot.
            int placed = 0;
            for (int tries = 0; tries < 900 && placed < 36; tries++)
            {
                int x = 12 + c.Next(S - 40), y = 16 + c.Next(S - 36), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.HeightAt(i, j) != 0 || c.GroundOf(i, j) == Water || c.RegionAt(i, j) == "scavengers_hub" || j < 15 || j > 292 || i > 292 || (j >= 72 && j <= 92 && i >= 156)) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2; int k = placed % 5;
                if (c.RegionAt(cxm, cym) == "dried_lake")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, null); c.Rect(cxm - 2, cym, 4, 1, Solid, 0, "hull"); c.Deco(cxm + 3, cym + 1, "bones"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Put(cxm + 1, cym, ScatterCover, "crate").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 2, cym - 1, ScatterCover, "debris"); break;
                        case 2: c.Clear(x, y, w, h, null); c.Put(cxm, cym, Solid, "deadtree").Deco(cxm + 1, cym + 1, "bones"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: c.Clear(x, y, w, h, null); c.Put(cxm, cym, ScatterCover, "stones").Put(cxm + 1, cym + 1, ScatterCover, "stones").Deco(cxm - 1, cym, "flowers"); break;
                    }
                else
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Gravel); c.Put(cxm, cym, HardCover, "flatcar").Put(cxm - 1, cym, HardCover, "part").Put(cxm + 1, cym, HardCover, "part").Put(cxm + 2, cym, HardCover, "part"); break;
                        case 1: c.Clear(x, y, w, h, Gravel); c.Rect(x + 1, y + 1, 4, 2, Solid, 0, "container"); c.Put(x + 6, y + 3, ScatterCover, "crate").Deco(x + 6, y + 5, "grime"); break;
                        case 2: c.Clear(x, y, w, h, Dirt); c.Put(cxm, cym, ScatterCover, "crate").Put(cxm + 1, cym + 1, ScatterCover, "crate").Put(cxm - 2, cym, ScatterCover, "logs").Deco(cxm, cym + 2, "bones"); break;
                        case 3: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        default: Ruin(c, x, y, 7, 6, "concrete"); break;
                    }
                placed++;
            }

            c.Scatter(ScatterCover, 0.006f);
            BigFerry(c);   // last: the ship is the largest thing on the lake and overwrites what the pieces and roads left in its footprint
            return Finish(c);
        }
    }
}
