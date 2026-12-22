// Authored terrain for every zone (see 06_Zone_Map.md, the source reference doc). The map overhaul:
// Tiers 1-6 are one big map each now (TierMaps.cs) and their dungeons small full-size maps (TierDungeons.cs);
// what's left here is the Reactor Core and the original hidden sub-nodes. The notes below are from before. Grid sizes are
// roughly 2-2.2x the reference doc's suggested size per the user's request that 32x32 was "too
// small" for real exploration; hidden sub-nodes stay smaller since they're small interiors by
// design.
//
// Each method builds one zone's TerrainCanvas from stamps matching that zone's terrain
// description and named landmarks, then bakes it to a GameData.MapLayout. Where the doc gives an
// exact Room-grid for a landmark (RoomGrids.cs, generated from the doc) it is stamped in at 2-4x
// scale; map-sketch zones follow the sketch's north-to-south order and compass-tagged exits.
// Looks ("tree", "container"...) and floors (GroundType) are cosmetic - see ZoneThemes for what a
// zone uses when a stamp doesn't say. Landmark(...) pins a LandmarkDatabase entry to its spot;
// Exit(...) pins the walkable exit to a connected zone.
//
// Rules legend (TerrainTile.cs): Solid # · ScatterCover C (light, +1 AC) · HardCover = (+2 AC) ·
// Difficult ~ (2 MP) · Door D · Barrel (explodes) · Height = real elevation.
using System;
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static class ZoneLayoutRecipes
    {
        /// <summary>Batch 30: every zone is authored small and blown up by MapUpscaler (3x for the open
        /// zones, 2x for hidden interiors) so maps are big enough to explore. The map overhaul: tier maps and
        /// dungeons are authored at full size and skip the upscaler.</summary>
        public static MapLayoutSet BuildAll()
        {
            var all = BuildAuthored();
            var set = new MapLayoutSet();
            foreach (var kv in all) { var id = kv.Key; var make = kv.Value; set.Add(id, () => Finish(id, make())); }
            return set;
        }

        // 2026-12-22: a map is built when first asked for, not all ~45 at startup (the main menu froze for seconds)
        static MapLayout Finish(string id, MapLayout raw)
        {
            // tier maps and dungeons are authored at their final size (TierMaps.cs): no upscale pass
            var src = raw.FullSize ? raw : MapUpscaler.Upscale(raw, id, IsInterior(id) ? MapUpscaler.InteriorScale : MapUpscaler.Scale);
            return DoorStyles.Apply(Furnish.Apply(Grit.Apply(CoverWrap.Wrap(MapDresser.Dress(BuildingCarver.Carve(src, id), id), id), id, IsInterior(id)), id), id);   // door variety by place; Batch 72: cover that wraps; 92: grit
        }

        /// <summary>Batch 120: a building's upper floor - indoors (no roof drawn, no weather inside) but in daylight, not underground.</summary>
        public static bool IsUpstairs(string zoneId) => zoneId != null && (MacroMapDatabase.Find(zoneId)?.Upstairs ?? false);

        public static bool IsInterior(string zoneId) =>
            zoneId != null && (zoneId.StartsWith("secret_") || zoneId.StartsWith("underground_") || zoneId == "deep_caverns"
                               || zoneId == "sub_station_depths" || zoneId == "maintenance_tunnels" || zoneId == "siege_catacombs" || zoneId == "lattice_foundry"
                               || (MacroMapDatabase.Find(zoneId)?.IsDungeon ?? false));

        private static Dictionary<string, Func<MapLayout>> BuildAuthored()
        {
            return new Dictionary<string, Func<MapLayout>>
            {
                // the map overhaul: Tier 1 is one map; Toxic Marshes, Smuggler's Run and Bonfire Village are regions of it
                ["perimeter"] = () => TierMaps.Tier1(),
                ["chapel_crypt"] = () => TierDungeons.ChapelCrypt(),
                ["pumping_basement"] = () => TierDungeons.PumpingBasement(),
                ["flooded_bunker"] = () => TierDungeons.FloodedBunker(),
                ["smugglers_tunnel"] = () => TierDungeons.SmugglersTunnel(),

                // Tier 2 is one map too (owned by "scrapyard")
                ["scrapyard"] = () => TierMaps.Tier2(),
                ["crusher_pit"] = () => TierDungeons.CrusherPit(),
                ["taken_tunnels"] = () => TierDungeons.TakenTunnels(),
                ["loading_annex"] = () => TierDungeons.LoadingAnnex(),
                ["abandoned_cathedral"] = () => TierDungeons.Cathedral(),
                ["valley_mine"] = () => TierDungeons.ValleyMine(),

                // Tier 3 is one map (owned by the hub)
                ["scavengers_hub"] = () => TierMaps.Tier3(),
                ["stranded_ferry"] = () => TierDungeons.StrandedFerry(),

                // Tier 4 is one map (owned by the barracks)
                ["vanguard_barracks"] = () => TierMaps.Tier4(),
                ["camp_shelter"] = () => TierDungeons.CampShelter(),

                // Tier 5 is one map (owned by the quarry)
                ["quarry_basin"] = () => TierMaps.Tier5(),
                ["drydock_tunnels"] = () => TierDungeons.DrydockTunnels(),

                // Tier 6 is one map (owned by the city)
                ["abandoned_city"] = () => TierMaps.Tier6(),
                ["hospital_morgue"] = () => TierDungeons.HospitalMorgue(),

                ["reactor_core"] = () => ReactorCore(),

                ["secret_cave"] = () => TierDungeons.SecretCave(),
                ["secret_lab_alpha"] = () => TierDungeons.Lab("secret_lab_alpha", "concrete", LabTile, "Reception Airlock", "Sample Storage", "industrial_basin"),   // Batch 92: a floor plan
                ["sub_station_depths"] = () => TierDungeons.Lab("sub_station_depths", "concrete", Concrete, "Flooded Corridor", "Transformer Vault", "dried_lake", "sub_station_depths_1", "sub_station_depths_3"),
                ["sub_station_depths_1"] = () => TierDungeons.DepthsLevel("sub_station_depths_1", Grate, "sub_station_depths", "sub_station_depths_2"),   // the eel's levels
                ["sub_station_depths_2"] = () => TierDungeons.DepthsLevel("sub_station_depths_2", Grate, "sub_station_depths_1", "sub_station_depths_3"),
                ["sub_station_depths_3"] = () => TierDungeons.DepthsLevel("sub_station_depths_3", Concrete, "sub_station_depths_2", null, "The Bottom", "sub_station_depths"),   // Batch 92: a floor plan
                ["maintenance_tunnels"] = () => TierDungeons.MaintenanceTunnels(),   // 2026-11-11: the lock-and-key redo
                ["secret_lab_beta"] = () => TierDungeons.SecretLabBeta(),   // 2026-11-11: the lock-and-key redo
                ["deep_caverns"] = () => TierDungeons.DeepCaverns(),   // 2026-11-11: the lock-and-key redo
                ["underground_labyrinth"] = () => TierDungeons.UndergroundLabyrinth(),   // 2026-11-11: the lock-and-key redo
                ["secret_lab_gamma"] = () => TierDungeons.SecretLabGamma(),   // 2026-11-11: the lock-and-key redo
                ["lattice_foundry"] = () => TierDungeons.LatticeUpper(),         // Batch 91: floor plans (TierDungeons.Plans.cs)
                [TestingGround.Zone] = () => TestingGround.Map(),   // the menu's testing ground
                ["farmhouse_upper"] = () => TierDungeons.Upstairs("farmhouse_upper", "wall", "perimeter"),   // Batch 120: upper floors
                ["school_upper"] = () => TierDungeons.Upstairs("school_upper", "wall", "ghost_town"),
                ["flats_2"] = () => TierDungeons.Upstairs("flats_2", "plaster", "ghost_town", "flats_3"),
                ["flats_3"] = () => TierDungeons.Upstairs("flats_3", "plaster", "flats_2"),
                ["lattice_foundry_lower"] = () => TierDungeons.LatticeLower(),
                ["underground_bunker"] = () => TierDungeons.UndergroundBunker(),   // 2026-11-11: the lock-and-key redo
                ["siege_catacombs"] = () => TierDungeons.SiegeCatacombs(),   // 2026-11-11: the lock-and-key redo
            };
        }

        private static int Seed(string id) => TerrainCanvas.Seed(id);

        // ---------------------------------------------------------------- Tier 7

        // 100x100 finale, blown up 3x by MapUpscaler to 300x300 (2026-12-12, world stage 4f; was 68x68 -> 204x204). The old complex (Containment Hall + Control Room, Cooling
        // Tunnels, The Last Gate) keeps its shape and its landmarks; round it the plant grows: the Gatehouse yard and Decontamination Wing in the west, the Fuel Rod Gallery in the north,
        // the Turbine Hall and Obelisk Barracks in the east before the Gate, a second run of Cooling Tunnels (the Coolant Sump) in the south. W -> Siege Ward.
        private static MapLayout ReactorCore()
        {
            var c = new TerrainCanvas(100, 100, Seed("reactor_core"));
            c.FillAll(Solid, 2);                                       // rock/wall mass
            c.Stamp("Containment Hall + Control Room", 26, 38, 2, "concrete", Concrete, 0, "pipes");
            c.Landmark("Control Room", 48, 40).Landmark("Containment Hall", 48, 50);
            // west: the approach from the Siege Ward through the Gatehouse yard, the Decontamination Wing above it
            c.Line(1, 48, 26, 48, 3, Empty);
            c.Rect(8, 40, 14, 16, Empty); c.Put(12, 44, ScatterCover, "crate").Put(13, 44, ScatterCover, "crate").Put(18, 52, ScatterCover, "rustbarrel").Put(10, 52, ScatterCover, "crate");
            c.Landmark("Obelisk Gatehouse", 15, 47);
            c.Line(14, 34, 14, 40, 3, Empty); c.Rect(6, 20, 16, 14, Empty);
            c.Put(10, 24, Solid, "concrete").Put(18, 24, Solid, "concrete").Put(10, 30, Solid, "concrete").Put(18, 30, Solid, "concrete");
            c.Landmark("Decontamination Wing", 14, 27);
            // north: a long gallery above the hall
            c.Line(48, 24, 48, 38, 3, Empty); c.Rect(30, 12, 40, 12, Empty);
            for (int x = 34; x <= 66; x += 8) { c.Put(x, 15, Solid, "concrete"); c.Put(x, 20, Solid, "concrete"); }
            c.Landmark("Fuel Rod Gallery", 50, 17);
            // east: the Turbine Hall, the barracks above it, the Gate beyond
            c.Line(72, 48, 78, 48, 3, Empty); c.Rect(78, 34, 14, 30, Empty);
            for (int y = 38; y <= 60; y += 7) { c.Put(82, y, Solid, "concrete"); c.Put(88, y, Solid, "concrete"); }
            c.Landmark("Turbine Hall", 85, 48);
            c.Line(85, 24, 85, 34, 3, Empty); c.Hut(77, 8, 16, 16, "concrete", 0, true);
            c.Landmark("Obelisk Barracks", 85, 16);
            // south: the cooling tunnels and the Coolant Sump run
            c.Stamp("Cooling Tunnels", 6, 68, 3, "concrete", Concrete);
            c.Stamp("Cooling Tunnels", 52, 70, 3, "concrete", Concrete);
            c.Line(30, 58, 30, 70, 3, Empty); c.Line(58, 58, 58, 72, 3, Empty); c.Line(10, 56, 10, 70, 3, Empty);
            c.RandomWalk(18, 64, 60, 3, Empty, 0); c.RandomWalk(40, 64, 60, 3, Empty, 0); c.RandomWalk(70, 66, 50, 3, Empty, 0);
            c.Landmark("Cooling Tunnels", 14, 76).Landmark("Coolant Sump", 62, 78);
            c.Landmark("Freight Lift Bottom", 12, 50).Landmark("Airlock", 30, 64).Landmark("Gas Bend", 58, 66);   // 2026-12-14 (Tier 7 story, Tier7Story.cs)
            c.Border(Solid, 1, 2, "concrete");
            c.Scatter(ScatterCover, 0.02f, Empty, 0, "debris");
            // 2026-12-15/16 (Yan's Calm Voice arena sketch, story/calm_voice_arena_sketch.png, measured: the room is 295x192 px, so 15x10 here = 45x30 tiles after the 3x upscale; the left corridor is 133 px long and 20 thick
            // (7 x 1 here), the right one 100 long and 16 thick (5 x 1), the left one starts 54 px (3 rows) below the top wall and the right one 112 px (6 rows); the opening in the top wall is 70x54 px (4x3 here),
            // centred; nothing else: no pillars, no caves, plain dead-end corridors). Yan's first read of the 12-15 build: "doesn't follow my drawing". The only addition is the way in (Yan, 12-16: "the sketch is the room only, the way in can be a corridor with a door through the bottom"). Carved after the Cooling Tunnels' walks and the debris scatter; the harness floods the map to prove it is sealed.
            c.Rect(74, 86, 15, 10, Empty);                                     // the room
            c.Rect(80, 83, 4, 3, Empty);                                       // the opening in the top wall (the Giant Door)
            c.Rect(67, 89, 7, 1, Empty);                                       // the west corridor (the higher one)
            c.Rect(89, 92, 5, 1, Empty);                                       // the east corridor (the lower one)
            c.Rect(81, 96, 1, 2, Empty); c.Rect(81, 97, 16, 1, Empty); c.Rect(95, 64, 2, 34, Empty); c.Rect(92, 62, 5, 2, Empty);   // the way in (Yan: a corridor with a door through the bottom): a stub below the room, along the bottom, up the east side to the Turbine Hall
            c.Paint(74, 86, 15, 10, GroundType.Concrete); c.Paint(80, 83, 4, 3, GroundType.Concrete); c.Paint(67, 89, 7, 1, GroundType.Concrete); c.Paint(89, 92, 5, 1, GroundType.Concrete); c.Paint(81, 96, 1, 2, GroundType.Concrete); c.Paint(81, 97, 16, 1, GroundType.Concrete); c.Paint(95, 64, 2, 34, GroundType.Concrete); c.Paint(92, 62, 5, 2, GroundType.Concrete);
            c.Landmark("Calm Arena", 81, 91).Landmark("Giant Door", 81, 84).Landmark("Gun West", 74, 89).Landmark("Gun East", 88, 92).Landmark("Horde West", 68, 89).Landmark("Horde East", 92, 92);
            c.Landmark("The Last Gate", 95, 72);
            c.Exit("hospital", 0, 48);
            return c.ToMapLayout();
        }

        // ---------------------------------------------------------------- Hidden Sub-Nodes
        // Rock/concrete mass with the design's room-grid stamped in the middle at 4x, a couple of
        // organic side passages, and the way back out pinned to the grid's E cell.
    }
}
