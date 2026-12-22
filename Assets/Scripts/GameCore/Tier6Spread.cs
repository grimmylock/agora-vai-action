// 2026-12-12 World stage 4e (plans/WORLD_SCALE_AND_POPULATION_PLAN.md, A1), Tier 6 at 300x300. Same method as Tier1-5 Spread: the authored 200x200 map (TierMaps.Tier6Old)
// is cut into clusters, each pasted pixel for pixel at 1.5x of its old corner (the city's blocks, the Cathedral and Subway on the plaza, the Garrison Barricade, the Siege Ward's
// compound / Bell Tower / trenches / field hospital, the crater of The Wound...); the ground between is new: the ward's walls and roads, the city's streets (MapDresser.City over the
// bare gaps), dead-land craters, small camps and vignettes. Landmarks, exits, stashes and containers are anchors inside the clusters and move with them.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierMaps
    {
        public const int Tier6Size = 300;

        /// <summary>Where every Tier 6 cluster went. Rect on the old 200x200 canvas -> top-left on the new one.</summary>
        public static readonly Piece[] Tier6Pieces =
        {
            // the city
            new Piece("Highrise Row", 78, 84, 58, 28, 117, 126),
            new Piece("Tenement House", 136, 84, 32, 24, 204, 126),
            new Piece("Office Block", 176, 84, 24, 24, 264, 126),
            new Piece("Central Plaza + Cathedral + Subway", 106, 112, 46, 44, 159, 168),
            new Piece("Cinema + Clock Tower", 152, 108, 34, 32, 228, 162),
            new Piece("Evacuation Buses", 186, 136, 12, 16, 279, 204),
            new Piece("Department Store", 60, 116, 38, 30, 90, 174),
            new Piece("Police Station", 62, 148, 22, 20, 93, 222),
            new Piece("Dead Scout", 98, 144, 8, 10, 147, 216),
            new Piece("Parking Garage", 88, 156, 28, 22, 132, 234),
            new Piece("Garrison Barricade", 146, 156, 46, 28, 219, 234),
            new Piece("Tram Depot", 60, 178, 34, 20, 90, 267),
            new Piece("Corner Shop", 114, 178, 22, 20, 171, 267),
            new Piece("Kiosk", 184, 184, 14, 14, 276, 276),
            // the Siege Ward
            new Piece("Armoury + Ward Block + Morgue", 62, 5, 76, 25, 93, 8),
            new Piece("Bell Tower", 158, 6, 24, 16, 237, 9),
            new Piece("The Trenches", 66, 30, 86, 28, 99, 45),
            new Piece("Field Hospital Ruins", 160, 30, 38, 26, 240, 45),
            new Piece("Mortar Pit", 124, 60, 16, 10, 186, 90),
            new Piece("Ambulances", 150, 62, 20, 6, 225, 93),
            // the Anomalous Epicenter
            new Piece("The Wound + Crater Rim", 0, 78, 58, 66, 0, 117),
            new Piece("Lost Expedition + Petrified Tree", 28, 56, 22, 20, 42, 84),
            new Piece("Scattered Relics", 8, 26, 12, 12, 12, 39),
            new Piece("Relic Cache", 36, 16, 12, 12, 54, 24),
            new Piece("Obelisk Wall", 12, 146, 14, 10, 18, 219),
            new Piece("Standing Stones", 16, 170, 18, 20, 24, 255),
        };

        /// <summary>Camps added between the places (name, fire x, y, lit, has a tent). Names are LandmarkDatabase entries (the list of the region the fire is in).</summary>
        public static readonly (string Name, int X, int Y, bool Lit, bool Tent)[] Tier6Camps =
        {
            ("Streetcar Camp", 185, 245, true, true), ("Laundry Line Fire", 215, 215, true, true), ("Hydrant Fire", 130, 185, true, true), ("Tollbooth Fire", 285, 235, true, true),
            ("Sapper's Fire", 125, 92, true, true), ("Stretcher Camp", 215, 75, true, true), ("Trench Mess Fire", 120, 80, true, false), ("Bell Ringers' Camp", 215, 22, true, true),
            ("Pilgrims' Fire", 40, 58, true, true), ("Surveyors' Camp", 70, 170, true, true), ("Salt Fire", 62, 215, false, false), ("Gleaners' Camp", 65, 252, true, true),
        };

        public static MapLayout Tier6()
        {
            int stamped0 = Interiors.Stamped.Count;
            var o = Tier6Old();
            const int S = Tier6Size;
            var c = new TerrainCanvas(S, S, TerrainCanvas.Seed("tier6"));
            c.FillAll(Empty, 0);
            c.Regions((x, y) =>
            {
                float wob = (c.Noise(x, y, 30f, 141) - 0.5f) * 18f;
                if (x < 87 + wob) return "outskirts";
                return y < 120 + wob * 0.4f ? "hospital" : "abandoned_city";
            });
            bool In(int x, int y, string r) => c.RegionAt(x, y) == r;

            // ---- ground: the city is left bare for the street pass; the ward is churned earth; the epicenter dead mud
            c.PaintWhere(Dirt, (x, y) => In(x, y, "abandoned_city"));
            c.PaintWhere(Dirt, (x, y) => In(x, y, "hospital"));
            c.PaintNoise(Mud, 14f, 0.55f, 143, (x, y) => In(x, y, "hospital"));
            c.PaintWhere(Dirt, (x, y) => In(x, y, "outskirts"));
            c.PaintNoise(Mud, 16f, 0.5f, 145, (x, y) => In(x, y, "outskirts"));
            WildEdge(c, (x, y) => In(x, y, "outskirts") ? "cliff" : "plaster");

            // ---- the ward's walls (the old ones at 1.5x: north y 6, south y 114 with two gates, west x 93, east x 297), the dead land's rocks and dead trees
            for (int x = 93; x <= 297; x++)
            {
                if (Math.Abs(x - 195) > 4) c.Put(x, 6, Solid, "plaster");
                if (Math.Abs(x - 150) > 4 && Math.Abs(x - 240) > 4) c.Put(x, 114, Solid, "plaster");
            }
            for (int y = 6; y <= 114; y++) { c.Put(93, y, Solid, "plaster"); c.Put(297, y, Solid, "plaster"); }
            c.Grove(4, 4, 83, 292, 0.012f, "rock", null, (x, y) => In(x, y, "outskirts"));
            c.Grove(4, 4, 83, 292, 0.05f, "deadtree", null, (x, y) => In(x, y, "outskirts"));

            // ---- roads first: the clusters are pasted over them, as the old map drew its roads before its places
            c.Road(5, Asphalt, (225, 299), (225, 262));                                // in from the Antenna Grid, to the Garrison Barricade's gate
            c.Road(5, Asphalt, (195, 0), (195, 40));                                   // the Reactor road through the ward
            c.Road(4, Asphalt, (130, 40), (255, 40));
            c.Road(4, Asphalt, (195, 40), (195, 85), (150, 85), (150, 126));           // down to the south gates
            c.Road(4, Asphalt, (195, 85), (240, 85), (240, 126));
            c.Road(3, Dirt, (57, 147), (90, 147), (118, 165));                         // from the crater's east gap into the city
            c.Road(3, Dirt, (57, 60), (93, 60));                                       // the survey track along the ward's west wall

            // ---- the clusters
            foreach (var p in Tier6Pieces) c.Paste(o, p.Sx, p.Sy, p.W, p.H, p.Nx, p.Ny);
            var oldStamps = Interiors.Stamped.GetRange(stamped0, Interiors.Stamped.Count - stamped0); Interiors.Stamped.RemoveRange(stamped0, oldStamps.Count);
            foreach (var st in oldStamps)
                foreach (var p in Tier6Pieces)
                    if (st.x0 >= p.Sx && st.x0 < p.Sx + p.W && st.y0 >= p.Sy && st.y0 < p.Sy + p.H) { Interiors.Stamped.Add((st.seed, st.rows, st.x0 - p.Sx + p.Nx, st.y0 - p.Sy + p.Ny)); break; }

            c.Exit("antenna_grid", 225, 299).Exit("reactor_core", 195, 0);
            Ruin(c, 105, 150, 7, 6, "plaster"); Ruin(c, 285, 90, 6, 6, "plaster"); Ruin(c, 114, 99, 8, 6, "plaster");

            // ---- the dead land round the crater: little craters (the old ones at 1.5x), the wrecks of the relic field
            foreach (var (kx, ky, kr) in new[] { (21, 75, 5), (60, 66, 4), (30, 249, 6), (69, 273, 4), (15, 210, 4), (72, 108, 4), (45, 21, 4) })
            { c.HeightBlob(kx, ky, kr, -1); c.PaintBlob(kx, ky, kr, Mud); c.Blob(kx, ky, kr / 2, Difficult, -1, 0.5f, "rubble"); }
            foreach (var (rx, ry) in new[] { (30, 90), (66, 240), (21, 270), (54, 285) })
            { c.Put(rx, ry, Solid, "wreck"); c.Deco(rx + 1, ry + 1, "bones"); c.Put(rx - 1, ry, ScatterCover, "crate"); }

            // ---- more to find in the dead land (the west third was bare): a survey tower, a shrine of stones, a dead convoy, a lodge and a silo you can enter, a field of glass
            Tower(c, 76, 46, 6); c.Landmark("Survey Tower", 76, 50);
            c.Clear(30, 102, 12, 12, Dirt, false); c.Ring(36, 108, 3, 4, Solid, 0, "pillar"); c.Rect(36, 104, 1, 2, Empty, 0).Rect(36, 111, 1, 2, Empty, 0); c.Deco(36, 108, "bones"); c.Landmark("Pilgrims' Shrine", 36, 108);
            c.Road(3, Dirt, (24, 196), (62, 196));
            for (int i = 0; i < 5; i++) { c.Put(28 + i * 8, 194, HardCover, i % 2 == 0 ? "bus" : "wreck"); c.Put(29 + i * 8, 194, HardCover, "part"); c.Put(30 + i * 8, 198, ScatterCover, "tires"); }
            c.Deco(44, 196, "bones"); c.Landmark("Dead Convoy", 44, 200);
            c.Clear(58, 124, 16, 12, Dirt); c.Hut(60, 126, 9, 7, "metal", 0, true); c.Put(72, 130, ScatterCover, "rustbarrel"); c.Landmark("Relic Hunters' Lodge", 64, 136);
            c.Block(70, 200, 10, 10, "concrete", 2); c.Landmark("Seed Silo", 75, 214);
            c.PaintBlob(45, 232, 10, Mud); c.HeightBlob(45, 232, 8, -1); c.Blob(45, 232, 4, Difficult, -1, 0.5f, "rubble"); c.Deco(48, 234, "bones"); c.Landmark("Glass Field", 45, 242);

            c.Landmark("Ward Bridge", 150, 112).Landmark("Ambulance Gate", 240, 111);   // 2026-12-14 (Tier 6 story): inside the ward's two south gates

            // ---- small camps between the places
            foreach (var (name, x, y, lit, tent) in Tier6Camps)
            {
                Fire(c, x, y, lit);
                if (tent) { c.Clear(x + 3, y - 3, 8, 6, Dirt); Interiors.Stamp(c, x + 4, y - 2, Interiors.Tent, Interiors.TentFloor, "metal", "bunkhouse"); }
                c.Put(x, y + 3, ScatterCover, "armchair").Put(x - 3, y - 2, ScatterCover, "rustbarrel");
                if (!lit) c.Deco(x + 1, y - 3, "bones");
                c.Landmark(name, x, y + 1);
            }

            // ---- vignettes in free ground: ward (a sandbag post, a stretcher and bones, a cold fire, a shell crater, crates), outskirts (a fallen pillar, bones, a cold fire, a rock heap, a wreck), city (a burnt car, a ruin, rubble and a body, a cold fire, a trolley row)
            int placed = 0;
            for (int tries = 0; tries < 1500 && placed < 44; tries++)
            {
                int x = 12 + c.Next(S - 40), y = 16 + c.Next(S - 36), w = 9, h = 8;
                bool free = true;
                for (int j = y - 5; j < y + h + 5 && free; j++) for (int i = x - 5; i < x + w + 5; i++) if (c.Kept(i, j) || c.HeightAt(i, j) != 0 || c.GroundOf(i, j) == Water || c.GroundOf(i, j) == Mud || c.GroundOf(i, j) == Asphalt || c.GroundOf(i, j) == Concrete || j < 15 || j > 292 || i > 292 || (i >= 92 && i <= 298 && j >= 5 && j <= 115 && (i < 96 || i > 294 || j < 9 || j > 111))) { free = false; break; }
                if (!free) continue;
                int cxm = x + w / 2, cym = y + h / 2; string reg = c.RegionAt(cxm, cym); int k = placed % 5;
                if (reg == "hospital")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, Dirt); for (int i = 0; i < 4; i++) c.Put(cxm - 2 + i, cym, HardCover, "sandbags"); c.Put(cxm - 2, cym + 2, ScatterCover, "crate"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Deco(cxm - 1, cym + 1, "blood").Put(cxm + 1, cym, ScatterCover, "debris"); break;
                        case 2: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        case 3: c.Clear(x, y, w, h, Dirt); c.Blob(cxm, cym, 2, Difficult, -1, 0.4f, "rubble"); break;
                        default: c.Clear(x, y, w, h, Dirt); c.Put(cxm, cym, ScatterCover, "crate").Put(cxm + 1, cym, ScatterCover, "crate").Put(cxm, cym + 1, ScatterCover, "debris"); break;
                    }
                else if (reg == "outskirts")
                    switch (k)
                    {
                        case 0: c.Clear(x, y, w, h, null); c.Put(cxm, cym, Solid, "pillar").Put(cxm + 1, cym + 2, Difficult, "rubble"); break;
                        case 1: c.Clear(x, y, w, h, Dirt); c.Deco(cxm, cym, "bones").Deco(cxm - 1, cym + 1, "bones").Put(cxm + 1, cym, ScatterCover, "debris"); break;
                        case 2: Fire(c, cxm, cym, false); c.Deco(cxm + 2, cym + 2, "bones"); break;
                        case 3: c.Clear(x, y, w, h, null); c.Blob(cxm, cym, 2, Solid, 0, 0.5f, "rock"); break;
                        default: c.Clear(x, y, w, h, null); c.Put(cxm, cym, Solid, "wreck").Deco(cxm + 1, cym + 1, "oil"); break;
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
