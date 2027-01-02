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
            if (id == LabLocks.Depths3) return raw;   // 2026-12-31: a place planned and drawn as a whole (WorldArt.Room): nothing is strewn over it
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
                [TierMaps.ValleyTestZone] = () => TierMaps.ValleyTest(),
                [TierMaps.HubTestZone] = () => TierMaps.HubTest(),
                [TierMaps.BarracksTestZone] = () => TierMaps.BarracksTest(),
                [TierMaps.PerimeterTestZone] = () => TierMaps.PerimeterTest(),   // 2027-01-02: the new layout on trial
                ["chapel_crypt"] = () => TierDungeons.ChapelCrypt(),
                ["storm_drain"] = () => TierDungeons.StormDrain(),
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

        // The finale (2026-12-31, Yan: "Build all three"): the station as a building you can follow (ArtSource/plans/reactor_core_v2.py: gate, washing, canteen, control; fuel pool, reactor, turbines, switches; the water under it),
        // and south-east of it the Calm Voice's arena, tile for tile as it was (its numbers are the 300x300 map's: Ax, Ay take that map's place). W -> Siege Ward.
        private static MapLayout ReactorCore()
        {
            const int Ax = 128, Ay = 106; var c = new TerrainCanvas(300 - Ax, 300 - Ay, Seed("reactor_core"));
            for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) c.Put(x, y, Solid, "concrete");
            TierDungeons.StampReactor(c, 1, 4);
            // 2026-12-15/16 (Yan's Calm Voice arena sketch, story/calm_voice_arena_sketch.png, measured: the room is 295x192 px, so 15x10 here = 45x30 tiles after the 3x upscale; the left corridor is 133 px long and 20 thick
            // (7 x 1 here), the right one 100 long and 16 thick (5 x 1), the left one starts 54 px (3 rows) below the top wall and the right one 112 px (6 rows); the opening in the top wall is 70x54 px (4x3 here),
            // centred; nothing else: no pillars, no caves, plain dead-end corridors). Yan's first read of the 12-15 build: "doesn't follow my drawing". The only addition is the way in (Yan, 12-16: "the sketch is the room only, the way in can be a corridor with a door through the bottom"). Carved after the Cooling Tunnels' walks and the debris scatter; the harness floods the map to prove it is sealed.
            void Room(int x, int y, int w, int h, int g = 1) { c.Rect(x - Ax - g, y - Ay - g, w + 2 * g, h + 2 * g, Empty); c.Paint(x - Ax - g, y - Ay - g, w + 2 * g, h + 2 * g, GroundType.Concrete); }   // g: the old map's enlarging took a tile off every wall
            Room(222, 258, 45, 30);                                            // the room
            Room(240, 249, 12, 9);                                             // the opening in the top wall (the Giant Door)
            Room(201, 267, 21, 3);                                             // the west corridor (the higher one)
            Room(267, 276, 15, 3);                                             // the east corridor (the lower one)
            Room(243, 288, 3, 6); Room(243, 291, 48, 3); Room(285, 192, 6, 102); Room(276, 186, 15, 6, 0);   // the way in (Yan: a corridor with a door through the bottom): from the Drain Passage, along the east side and under the room
            void Mark(string n, int x, int y) => c.Landmark(n, x - Ax, y - Ay);
            Mark("Calm Arena", 243, 273); Mark("Giant Door", 243, 252); Mark("Gun West", 222, 267); Mark("Gun East", 264, 276); Mark("Horde West", 204, 267); Mark("Horde East", 276, 276); Mark("The Last Gate", 285, 216);
            var m = c.ToMapLayout(); m.FullSize = true; return m;
        }

        // ---------------------------------------------------------------- Hidden Sub-Nodes
        // Rock/concrete mass with the design's room-grid stamped in the middle at 4x, a couple of
        // organic side passages, and the way back out pinned to the grid's E cell.
    }
}
