// 2026-11-10 (Yan, on the Secret Cave render: "add a corner where we'll spawn a mutant to give the player a scare ... on the top big corner a higher tier mutant, 1 tier above
// the area"): authored lairs. A lair is a landmark in a dungeon's plan (a niche off a tunnel, a den); the first time you enter the map one mutant is placed there, unaware,
// holding its ground (the usual detection fills before it comes for you). A niche mutant is the zone's tier, a den's is TierPlus above. Once per world save (a story flag), so
// a lair you cleared stays cleared. These are authored placements, not rolls near the player (CLAUDE.md rule 7): the mutant is an ordinary offline squad of one.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class DungeonLairs
    {
        class Lair { public string Zone, Landmark, Kind, Faction; public int TierPlus, Count = 1; }   // Count: how many of Kind (2026-12-16: the Ferrymen come solo or in pairs)   // Faction "Raiders" = one raider holds the post (2026-12-09, Smugglers' Tunnel)   // Kind: a placed mutant by name (MutantDatabase.Wards); null = a random one of the zone's tier
        static readonly Lair[] All =
        {
            new Lair { Zone = "secret_cave", Landmark = "Dark Niche West", TierPlus = 0 },
            new Lair { Zone = "secret_cave", Landmark = "Dark Niche South", TierPlus = 0 },
            new Lair { Zone = "secret_cave", Landmark = "Dark Niche East", TierPlus = 0 },
            new Lair { Zone = "secret_cave", Landmark = "Mutant Den", TierPlus = 1 },
            new Lair { Zone = "secret_cave", Landmark = "Maw Hollow", TierPlus = 0 },      // 2026-12-08 (brief): the Squeeze
            new Lair { Zone = "secret_cave", Landmark = "Seep Hollow", TierPlus = 0 },     // the flooded Seep crawl
            new Lair { Zone = "secret_cave", Landmark = "Survey Post", TierPlus = 0 },     // the Garrison post guarding the gate key (an ambusher)
            new Lair { Zone = "smugglers_tunnel", Landmark = "Guard Post", Faction = "Raiders" },   // 2026-12-09 (brief smugglers_tunnel.md): a raider holds the post that faces Bend 2
            new Lair { Zone = "smugglers_tunnel", Landmark = "Tally Wall", TierPlus = 0 },
            new Lair { Zone = "smugglers_tunnel", Landmark = "Den Doorway", TierPlus = 0 },
            new Lair { Zone = "lattice_foundry_lower", Landmark = "Foreman's Office", TierPlus = 0 },   // 2026-12-09 (brief lattice_foundry_lower.md): three T5 niches and the Reject Pit's T6 den
            new Lair { Zone = "lattice_foundry_lower", Landmark = "Pattern Shop", TierPlus = 0 },
            new Lair { Zone = "lattice_foundry_lower", Landmark = "Bus Room", TierPlus = 0 },
            new Lair { Zone = "lattice_foundry_lower", Landmark = "Reject Pit", TierPlus = 1 },
            new Lair { Zone = "deep_caverns", Landmark = "Winch Grotto", TierPlus = 0 },    // 2026-12-09 (brief deep_caverns.md): the lever's guard, two niches, the T5 den in the sealed grotto
            new Lair { Zone = "deep_caverns", Landmark = "Echo Gallery", TierPlus = 0 },
            new Lair { Zone = "deep_caverns", Landmark = "Root Hall", TierPlus = 0 },
            new Lair { Zone = "deep_caverns", Landmark = "Crystal Pool", TierPlus = 1 },
            new Lair { Zone = "stranded_ferry", Landmark = "Chain Locker", TierPlus = 0 },   // 2026-12-08 (the brief stranded_ferry.md): the T3 niches and the Cold Store den (T4)
            new Lair { Zone = "stranded_ferry", Landmark = "Purser's Cabin", TierPlus = 0 },
            new Lair { Zone = "stranded_ferry", Landmark = "Steering Gear", TierPlus = 0 },
            new Lair { Zone = "stranded_ferry", Landmark = "Cold Store", TierPlus = 1 },
            new Lair { Zone = "valley_mine", Landmark = "Ore Chute", TierPlus = 0 },       // 2026-12-08 (the brief valley_mine.md): the T2 niches
            new Lair { Zone = "valley_mine", Landmark = "Old Stope", TierPlus = 0 },
            new Lair { Zone = "valley_mine", Landmark = "Winding House", TierPlus = 0 },
            new Lair { Zone = "valley_mine", Landmark = "Flooded Drift", TierPlus = 1 },   // 2026-11-19 (Yan: "a random one tier higher mutant ... 'wow what was that'"): what swims in the drift
            new Lair { Zone = "chapel_crypt", Landmark = "Charnel Room", TierPlus = 0 },
            new Lair { Zone = "chapel_crypt", Landmark = "Coffin Store", TierPlus = 0 },
            new Lair { Zone = "chapel_crypt", Landmark = "Bishop's Crypt", TierPlus = 0 },
            new Lair { Zone = "chapel_crypt", Landmark = "Founders' Tomb", TierPlus = 0 },   // 2026-12-09 (brief chapel_crypt.md): the four T1 niches
            new Lair { Zone = "pumping_basement", Landmark = "Sump", TierPlus = 0 },
            new Lair { Zone = "pumping_basement", Landmark = "Motor Room", TierPlus = 0 },
            new Lair { Zone = "pumping_basement", Landmark = "Settling Tanks", TierPlus = 0 },
            new Lair { Zone = "crusher_pit", Landmark = "Oil Sump", TierPlus = 1 },
            new Lair { Zone = "siege_catacombs", Landmark = "West Chamber", TierPlus = 0 },
            new Lair { Zone = "siege_catacombs", Landmark = "Sappers' Camp", TierPlus = 0 },
            new Lair { Zone = "siege_catacombs", Landmark = "Bishop's Niche", TierPlus = 0 },
            new Lair { Zone = "siege_catacombs", Landmark = "Charnel Turn", TierPlus = 0 },
            new Lair { Zone = "siege_catacombs", Landmark = "Commander's Guard East", TierPlus = 0 },
            new Lair { Zone = "siege_catacombs", Landmark = "Commander's Guard West", TierPlus = 0 },
            new Lair { Zone = "crusher_pit", Landmark = "Foreman's Cage", TierPlus = 0 },   // 2026-12-09 (brief crusher_pit.md)
            new Lair { Zone = "crusher_pit", Landmark = "Weigh Station", TierPlus = 0 },
            new Lair { Zone = "crusher_pit", Landmark = "Spillway", TierPlus = 0 },
            new Lair { Zone = "abandoned_cathedral", Landmark = "Crypt Niche", TierPlus = 0 },   // 2026-11-20: blood-lured (Noise.Smell) mutants of the Choir mission
            new Lair { Zone = "abandoned_cathedral", Landmark = "Roost", TierPlus = 1 },        // and what nests in the sump
            // 2026-11-21 (the Orderly stalks the morgue's long corridor; the rooms off it are where you hide from it, and what waits in them is taken out with melee or it hears the shot): two in the Anteroom, three in Cold Storage, three in the Dissection Hall, one in the washroom
            new Lair { Zone = "hospital_morgue", Landmark = "Anteroom West", Kind = "Ward Wretch", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Anteroom East", Kind = "Ward Crawler", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Cold Storage West", Kind = "Ward Crawler", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Cold Storage Middle", Kind = "Ward Wretch", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Cold Storage East", Kind = "Ward Hulk", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Dissection West", Kind = "Ward Wretch", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Dissection Middle", Kind = "Ward Hulk", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Dissection East", Kind = "Ward Crawler", TierPlus = 0 },
            new Lair { Zone = "hospital_morgue", Landmark = "Washroom", Kind = "Ward Hulk", TierPlus = 0 },
            new Lair { Zone = "secret_lab_gamma", Landmark = "Security Office", TierPlus = 0 },
            new Lair { Zone = "secret_lab_gamma", Landmark = "Specimen Holding", TierPlus = 0 },
            new Lair { Zone = "secret_lab_gamma", Landmark = "Cooling Plant", TierPlus = 0 },
            new Lair { Zone = "secret_lab_gamma", Landmark = "Lab 3", TierPlus = 0 },
            new Lair { Zone = "secret_lab_beta", Landmark = "Guard Room", TierPlus = 0 },
            new Lair { Zone = "secret_lab_beta", Landmark = "Clean Room", TierPlus = 0 },
            new Lair { Zone = "secret_lab_beta", Landmark = "Cold Lab", TierPlus = 0 },
            new Lair { Zone = "secret_lab_beta", Landmark = "Isolation Cell 3", TierPlus = 0 },
            new Lair { Zone = "underground_bunker", Landmark = "Infirmary", TierPlus = 0 },
            new Lair { Zone = "underground_bunker", Landmark = "Bunker Armory", TierPlus = 0 },
            new Lair { Zone = "underground_bunker", Landmark = "Air Handling", TierPlus = 0 },
            new Lair { Zone = "underground_bunker", Landmark = "Reactor B", TierPlus = 0 },
            new Lair { Zone = "maintenance_tunnels", Landmark = "Signal Box", TierPlus = 0 },
            new Lair { Zone = "maintenance_tunnels", Landmark = "Pump House", TierPlus = 0 },
            new Lair { Zone = "maintenance_tunnels", Landmark = "Collapsed Section", TierPlus = 1 },
            new Lair { Zone = "drydock_tunnels", Landmark = "West Valve Chamber", TierPlus = 0 },
            new Lair { Zone = "drydock_tunnels", Landmark = "Tide Gauge Room", TierPlus = 0 },
            new Lair { Zone = "drydock_tunnels", Landmark = "East Valve Chamber", TierPlus = 0 },
            new Lair { Zone = "drydock_tunnels", Landmark = "Silt Trap", TierPlus = 1 },
            new Lair { Zone = "camp_shelter", Landmark = "Generator Room", TierPlus = 0 },
            new Lair { Zone = "camp_shelter", Landmark = "Ration Store", TierPlus = 0 },
            new Lair { Zone = "camp_shelter", Landmark = "Radio Room", TierPlus = 0 },
            new Lair { Zone = "camp_shelter", Landmark = "Map Room", TierPlus = 0 },
            new Lair { Zone = "flooded_bunker", Landmark = "Barracks", TierPlus = 0 },
            new Lair { Zone = "flooded_bunker", Landmark = "Armory", TierPlus = 0 },
            new Lair { Zone = "flooded_bunker", Landmark = "Generator Room", TierPlus = 0 },
            new Lair { Zone = "flooded_bunker", Landmark = "Officers' Quarters", TierPlus = 0 },
            // 2026-12-16 (Yan's brief): the Ferryman (Lurker.cs) is put in the deepest water within WaterReach of its landmark, never on land; the Choir (ChoirSong.cs) on its landmark like any lair.
            // These keys also name their mutant in the lair's flag, so a landmark can hold one of them besides its old lair.
            new Lair { Zone = "marshes", Landmark = "Headman's House", Kind = "Ferryman (marsh)", Count = 2 },   // the Fishing Village's lake: what drove the fishermen out
            new Lair { Zone = "marshes", Landmark = "Reed Blind", Kind = "Ferryman (marsh)" },
            new Lair { Zone = "flooded_bunker", Landmark = "Comms Room", Kind = "Ferryman (marsh)" },
            new Lair { Zone = "flooded_bunker", Landmark = "Command Room", Kind = "Ferryman (marsh)" },
            new Lair { Zone = "pumping_basement", Landmark = "Sump", Kind = "Ferryman (marsh)" },
            new Lair { Zone = "dried_lake", Landmark = "Water Works", Kind = "Ferryman", Count = 2 },        // the dried lake's only standing water: its settling tanks (the old shore and reeds are dry)
            new Lair { Zone = "drydock_tunnels", Landmark = "East Valve Chamber", Kind = "Ferryman" },
            new Lair { Zone = "drydock_tunnels", Landmark = "West Valve Chamber", Kind = "Ferryman" },
            new Lair { Zone = "valley_mine", Landmark = "Miners' Rest", Kind = "Choir" },
            new Lair { Zone = "valley_mine", Landmark = "Tool Drift", Kind = "Choir" },
            new Lair { Zone = "crusher_pit", Landmark = "Ram Hall", Kind = "Choir" },
            new Lair { Zone = "maintenance_tunnels", Landmark = "Substation", Kind = "Choir" },
            new Lair { Zone = "siege_catacombs", Landmark = "Ossuary", Kind = "Choir" },
            new Lair { Zone = "chapel_crypt", Landmark = "Sacristy", Kind = "Choir (crypt)" },
        };
        public const int WaterReach = 18;
        static bool Placed(Lair l) => l.Kind != null && (l.Kind.StartsWith(Lurker.Name) || l.Kind.StartsWith(ChoirSong.Name));

        /// <summary>2026-11-23: the Testing Ground boss duels in a dungeon: its lairs count as cleared, so no stray mutant joins the fight.</summary>
        public static void Skip(string zone) { foreach (var l in All.Where(l => l.Zone == zone)) MacroState.Current.StoryFlags.Add(Flag(l)); }
        static string Flag(Lair l) => "lair:" + l.Zone + ":" + l.Landmark + (Placed(l) ? ":" + l.Kind : "");   // (the older lairs keep their flags: saves)

        /// <summary>The landmark names of a zone's lairs (tests and the examine text).</summary>
        public static IEnumerable<string> LandmarksOf(string zone) => All.Where(l => l.Zone == zone && !Placed(l)).Select(l => l.Landmark);
        /// <summary>2026-12-16: the (landmark, kind, count) of the Ferryman and Choir placements of a zone (tests).</summary>
        public static IEnumerable<(string landmark, string kind, int count)> PlacedOf(string zone) => All.Where(l => l.Zone == zone && Placed(l)).Select(l => (l.Landmark, l.Kind, l.Count));
        public static string KindOf(string zone, string landmark) => All.FirstOrDefault(l => l.Zone == zone && l.Landmark == landmark && !Placed(l))?.Kind;
        public static int TierPlusOf(string zone, string landmark) => All.FirstOrDefault(l => l.Zone == zone && l.Landmark == landmark && !Placed(l))?.TierPlus ?? 0;

        /// <summary>The deepest free water tile within WaterReach of (x, y) (the nearer one on a tie), or null when there is none.</summary>
        public static (int x, int y)? WaterNear(int x, int y)
        {
            (int x, int y)? best = null; int bd = -1, bdist = 0;
            for (int dy = -WaterReach; dy <= WaterReach; dy++)
                for (int dx = -WaterReach; dx <= WaterReach; dx++)
                {
                    int tx = x + dx, ty = y + dy; if (!Lurker.Water(tx, ty) || TerrainMap.UnitAt(tx, ty) != null) continue;
                    int d = Lurker.Depth(tx, ty), dist = System.Math.Max(System.Math.Abs(dx), System.Math.Abs(dy));
                    if (d > bd || d == bd && dist < bdist) { bd = d; bdist = dist; best = (tx, ty); }
                }
            return best;
        }

        /// <summary>Called when a map is entered (ZoneTravel): places each lair's mutant the first time.</summary>
        public static void OnEnterZone(ZoneDef zone)
        {
            if (zone == null || MacroState.Current == null) return;
            bool any = false;
            foreach (var l in All.Where(x => x.Zone == zone.Id))
            {
                var flags = MacroState.Current.StoryFlags;
                if (flags.Contains(Flag(l))) continue;
                var lm = TerrainMap.Landmarks?.FirstOrDefault(q => q.Name == l.Landmark);
                if (lm == null) continue;
                flags.Add(Flag(l));
                if (l.Faction == "Raiders")
                {
                    var rs = SquadManager.CreateOfflineSquad(zone.Id, "Raiders", 1);
                    if (rs == null || rs.Members.Count == 0) continue;
                    var r = rs.Members[0]; r.X = lm.X; r.Y = lm.Y; r.IsAggroed = false; rs.Job = "hold";
                    if (!EncounterState.Enemies.Contains(r)) EncounterState.Enemies.Add(r);
                    any = true; continue;
                }
                int t = Mathf.Clamp(zone.Tier + l.TierPlus, 1, MutantDatabase.MaxTier);
                var db = l.Kind != null && MutantDatabase.Wards.TryGetValue(l.Kind, out var wd) ? wd : (EncounterGeneration.PickRandomMutantByTier(t, t) ?? EncounterGeneration.PickRandomMutantByTier(1, t));
                var sq = SquadManager.CreateOfflineSquad(zone.Id, "Mutant", 1);
                if (sq == null) continue;
                sq.Members.Clear(); sq.Job = "hold";
                for (int k = 0; k < l.Count; k++)
                {
                    (int x, int y)? at = (lm.X, lm.Y);
                    if (db.Behavior == "lurk") at = WaterNear(lm.X, lm.Y);                 // the Ferryman: the deepest free water near its landmark, or not at all
                    if (at == null) continue;
                    var m = EncounterGeneration.CreateMutantFromDb(db, at.Value.x, at.Value.y);
                    if (db.Behavior == "lurk") { m.X = at.Value.x; m.Y = at.Value.y; }
                    m.IsAggroed = false; sq.Members.Add(m);
                    if (!EncounterState.Enemies.Contains(m)) EncounterState.Enemies.Add(m);
                    any = true;
                }
            }
            if (any) SquadManager.PositionSquadsInZone(zone.Id);
        }
    }
}
