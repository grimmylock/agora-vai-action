// Boss 2 (Yan, 2026-11-03: "right now it looks very even in space, it doesn't have a linear progression ... most rooms are locked,
// the few that are open have either a key, a hole in the wall going into the other room ... i'd like them to be engaging to explore
// and figure out"): the dungeons' locks (ArtSource/plans/lab_plans.py alpha_plan / depths_plan, each a mission graph checked on the
// plan grid). One lock type, one look, everywhere:
//   staff badge - blue-lit doors (plan '1'); the badge is in a locker ('3')
//   power       - dead hazard-striped blast doors (plan '2'); a switch ('5') that needs a fuse from a crate ('4')
//   drain       - black deep water (plan 'W', Sub-Station Depths): over your head until the pump switch ('6', needs power) runs
// Keys live in MacroState.Keys (saved with the world), one set per dungeon ("alpha_staff", "depths_power"...): a lock is a wall to
// everyone until the player holds that dungeon's key, then it's a door like any other (or knee-deep water). Nothing is spent, so
// nothing can strand you.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class LabLocks
    {
        // Secret Lab Alpha's keys by name (the harness and older code use these)
        public const string Staff = "alpha_staff", Fuse = "alpha_fuse", Power = "alpha_power";
        public const string Locker = "Security Locker", Crate = "Fuse Crate", Switch = "Generator Switch";
        public const string Depths = "sub_station_depths", Depths1 = "sub_station_depths_1", Depths2 = "sub_station_depths_2", Depths3 = "sub_station_depths_3";

        /// <summary>A key-giving object in a plan: its name, look, the key kind it gives, the kind it needs, what it says.</summary>
        class Thing { public string Name, Look, Kind, Needs, Desc, Says; public int Ru; }

        static readonly Dictionary<string, string> Prefix = new Dictionary<string, string> { ["secret_lab_alpha"] = "alpha", ["taken_tunnels"] = "annex", ["loading_annex"] = "annex", [Depths] = "depths", [Depths1] = "depths", [Depths2] = "depths", [Depths3] = "depths", ["pumping_basement"] = "pump", ["secret_cave"] = "cave", ["smugglers_tunnel"] = "smug", ["chapel_crypt"] = "crypt", ["valley_mine"] = "mine", ["crusher_pit"] = "crusher", ["flooded_bunker"] = "bunker", ["stranded_ferry"] = "ferry", ["camp_shelter"] = "shelter", ["drydock_tunnels"] = "dock", ["hospital_morgue"] = "morgue", ["maintenance_tunnels"] = "mtun", ["underground_bunker"] = "ubunk", ["deep_caverns"] = "cavern", ["underground_labyrinth"] = "maze", ["siege_catacombs"] = "siege", ["lattice_foundry_lower"] = "foundry", ["secret_lab_gamma"] = "gamma", ["secret_lab_beta"] = "beta" };

        /// <summary>Which drain key a map's deep water answers to. The Depths' flooded levels each drain with their own pump; the station's
        /// basin only empties when the last level is drained (the eel boss, ACTION_DESIGN "Dodge bosses"). Any other map: "drain".</summary>
        static readonly Dictionary<string, string> Water = new Dictionary<string, string>
            { [Depths] = "drain3", [Depths1] = "drain1", [Depths2] = "drain2", [Depths3] = "drain3" };
        static string WaterKind(string zone) => Water.TryGetValue(zone ?? "", out var k) ? k : "drain";

        static readonly Dictionary<string, Dictionary<char, Thing>> Things = new Dictionary<string, Dictionary<char, Thing>>
        {
            ["secret_lab_alpha"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = Locker, Look = "stash_footlocker", Kind = "staff", Ru = 60, Desc = "A dented steel locker, SECURITY stencilled on the door.",
                                    Says = "[LAB] A staff badge on a blue lanyard, still warm from nobody's neck. The card readers will know it." },
                ['4'] = new Thing { Name = Crate, Look = "stash_toolbox", Kind = "fuse", Desc = "A crate of electrical spares.",
                                    Says = "[LAB] A heavy fuse in a greased sleeve, stamped GEN-2. It would fit a generator." },
                ['5'] = new Thing { Name = Switch, Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The generator's main switch. The fuse slot is empty: you'd need a fuse from somewhere in the labs.",
                                    Says = "[LAB] The generator coughs, catches. Somewhere deep in the walls a lot of locks let go at once." },
            },
            // Sub-Station Depths (Tier 3, under the Dried Lake): a flooded switching station. Badge in the dispatcher's locker -> the cable
            // gallery -> the battery room's breaker (needs the fuse from the workers' quarters) -> the pump room -> the basin drains -> the vault.
            [Depths] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Dispatcher's Locker", Look = "stash_footlocker", Kind = "staff", Ru = 80, Desc = "A grey locker, the shift roster still taped to it.",
                                    Says = "[DEPTHS] A staff badge clipped inside the door, the photo bleached to nothing. The card readers down here still take it." },
                ['4'] = new Thing { Name = "Spares Crate", Look = "stash_toolbox", Kind = "fuse", Desc = "A crate of electrical spares by the battery racks.",
                                    Says = "[DEPTHS] A cartridge fuse as long as your forearm, BATTERY BANK B on the tag." },
                ['5'] = new Thing { Name = "Battery Breaker", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The battery bank's breaker. One fuse holder is empty and scorched.",
                                    Says = "[DEPTHS] The breaker slams home. The batteries hum, and down the halls the blast doors' lights wake up." },
            },
            // Pumping Station Basement (Tier 1, under the marshes; the lock-and-key redo of 2026-11-10, dungeons/pumping_basement.mmd): spares crate in the valve
            // gallery -> the breaker in the control room -> power opens the pump panel's door -> the pump -> the culvert's black water drains -> the outfall.
            ["pumping_basement"] = new Dictionary<char, Thing>
            {
                // 2026-12-09 rebuild: the blue penstock lever (Sump, west leg) lifts the portcullis onto the top bar and the east leg; the outfall pump panel (Screen House) drains the culvert and the channel together
                ['3'] = new Thing { Name = "Penstock Lever", Look = "lever_c", Kind = "lever3", Desc = "A blue-knobbed lever on the wet well's wall, slick with spray.",
                                    Says = "[PUMPS] The penstock lever goes over. Far up the west gallery a blue portcullis grinds up out of its slot." },
                ['6'] = new Thing { Name = "Outfall Pump Panel", Look = "labswitch", Kind = "drain",
                                    Desc = "The outfall pump's panel, its lamps dark, a shift note taped over the switch: DO NOT START.",
                                    Says = "[PUMPS] The pump shudders, then thumps. Down the culvert and the outfall channel the black water starts to slide away." },
            },
            // Secret Cave (Tier 1; the 2026-12-08 redo, ArtSource/plans/secret_cave_v2.py): two slabs dropped across the tunnels (one pry bar lifts both); an iron gate north of the
            // smugglers' camp (the key is on the Garrison corpse at the Survey Post); the Black Reach, deep water, drains from a valve wheel behind the gate.
            ["secret_cave"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Smugglers' Crate", Look = "stash_toolbox", Kind = "pry", Desc = "A split wooden crate in the corner of the old camp, a bent tool sticking out of the straw.",
                                    Says = "[CAVE] A steel pry bar, bent and rust-red, still sharp at one end. It would lever a fallen slab." },
                ['3'] = new Thing { Name = "Garrison Corpse", Look = "stash_footlocker", Kind = "gate", Desc = "A surveyor in a grey Garrison coat, face down by his case. A ring of keys is still clipped to his belt.",
                                    Says = "[CAVE] A heavy iron key on a ring of survey tags, the bow stamped with a GATE mark. It would fit the iron gate in the north passage." },
                ['6'] = new Thing { Name = "Weir Wheel", Look = "labswitch", Kind = "drain", Desc = "A cast-iron valve wheel on the spring's weir, rusted to its spindle.",
                                    Says = "[CAVE] The wheel turns, grinding, and somewhere under the cave the black water starts to slide away down the channel." },
            },
            // Smugglers' Tunnel (Tier 1, from the depot's loading office; dungeons/smugglers_tunnel.mmd): an iron gate across the tunnel, padlocked; the key is in the guard post's footlocker.
            ["smugglers_tunnel"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Dead Guard", Look = "stash_footlocker", Kind = "gate", Desc = "The post's guard, slumped against the sandbags beside a cold brew pot, a loop of wire still round his wrist.",
                                    Says = "[TUNNEL] A heavy iron key on a loop of wire, a smeared GATE scratched in the bow. It would fit the padlocked gates at the bend and in the crawl." },
                ['3'] = new Thing { Name = "Tally Scratches", Look = "stash_pda", Kind = "code", Desc = "Rows of scratches in the clay, grouped in fives, and four numbers cut deeper at the end of the last row.",
                                    Says = "[TUNNEL] The smugglers' count, and under it four digits dug in twice. A keypad stolen from a Garrison store would take them." },
            },
            // Chapel Crypt (Tier 1, under the chapel; dungeons/chapel_crypt.mmd): an iron gate across the burial passage (the key is in the priest's cell) and, beyond it, a sealed slab over the family
            // vault whose combination the ossuary's ledger gives.
            ["chapel_crypt"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Burial Ledger", Look = "stash_pda", Kind = "code", Desc = "A water-stained ledger chained to the ossuary wall, open to its last page.",
                                    Says = "[CRYPT] The last page is a column of dates, three of them ringed in the priest's hand, the same figures scratched among the skulls. Dial them on the vault's slab and it would turn." },
                ['4'] = new Thing { Name = "Priest's Strongbox", Look = "stash_footlocker", Kind = "gate", Desc = "A small iron strongbox under the priest's cot, its hasp snapped.",
                                    Says = "[CRYPT] An iron key as long as a hand, the bow worn smooth by thumbs. It would fit the gate on the bishop's crypt." },
                // 2026-12-09 rebuild: gate key -> the Bishop's Crypt -> the amber lever lifts the inner ring's two portcullises -> the ledger's dates open the vault's slab
                ['6'] = new Thing { Name = "Amber Lever", Look = "lever_b", Kind = "lever2", Desc = "A lever with an amber knob behind the bishop's slab, its stem green with damp.",
                                    Says = "[CRYPT] The amber lever drops. Inside the crypt, two sets of bars grind up out of the stone and a row of votive lamps shows through." },
            },
            // Valley Mine (Tier 2, off Black Valley's rim; ArtSource/plans/valley_mine_v2.py, the brief valley_mine.md, 2026-12-08): four rockfalls, one pry bar in the
            // Shaft Bottom's man-cage (the rockfalls are the 'pry' kind, all of them one key); the shift board in the Winding House is the code for the Magazine's keypad; the
            // Magazine's crate has the fuse for the Winding House breaker, which throws the power for the Choir's blast door and the Back Door.
            ["valley_mine"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Cage Wreck", Look = "stash_toolbox", Kind = "pry", Desc = "A man-cage crashed on its roof, the gate sprung. A steel pry bar is wedged under the floor plate.",
                                    Says = "[MINE] A long steel pry bar, the end worn to a chisel edge. It would lever any fallen timber set." },
                ['3'] = new Thing { Name = "Shift Board", Look = "stash_pda", Kind = "code", Desc = "A chalk shift board on the engine house wall, the day's shifts in a column and one number boxed twice.",
                                    Says = "[MINE] A chalk number boxed twice under the last shift, and a line through it: 'the Garrison's, not ours'. A keypad would take those digits." },
                ['6'] = new Thing { Name = "Magazine Crate", Look = "stash_toolbox", Kind = "fuse", Desc = "A crate of blasting spares, its lid pried off and the straw pulled out.",
                                    Says = "[MINE] A cartridge fuse in a greased sleeve, BLAST 3 on the tag. It would fit a breaker." },
                ['5'] = new Thing { Name = "Breaker", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The engine house breaker. One fuse holder is empty and scorched.",
                                    Says = "[MINE] The breaker slams home. Under the floor the engine coughs, and far off a blast door's lamp comes on." },
            },
            // Crusher Pit (Tier 2, under Crusher Row; dungeons/crusher_pit.mmd): the Alpha locks. The foreman's locker in the oil sump holds the staff badge (the service tunnel's blue door), the spares crate in the cage the
            // fuse, the ram breaker in the control booth needs it; power wakes the dead blast door onto the pay vault.
            ["crusher_pit"] = new Dictionary<char, Thing>
            {
                // 2026-12-09 rebuild: red lever (Control Booth) -> hall crossing + Ring A west; amber lever (Oil Sump) -> Ring B east + the Scrap Bins gate; fuse in the cage, breaker in the Spillway -> the vault's power door
                ['3'] = new Thing { Name = "Red Lever", Look = "lever_a", Kind = "lever1", Desc = "A floor lever with a red knob in the control booth, its housing split by a dropped chain.",
                                    Says = "[PIT] The red lever goes over. Below the booth a portcullis grinds up out of its slot." },
                ['6'] = new Thing { Name = "Amber Lever", Look = "lever_b", Kind = "lever2", Desc = "An amber-knobbed lever on the sump's pump rack, slick with oil.",
                                    Says = "[PIT] The amber lever drops. Far out on the outer ring a second set of bars rattles up." },
                ['4'] = new Thing { Name = "Ram Spares Crate", Look = "stash_toolbox", Kind = "fuse", Desc = "A crate of hydraulic spares under the foreman's desk.",
                                    Says = "[PIT] A heavy cartridge fuse in a greased sleeve, RAM FEED 3 on the tag." },
                ['5'] = new Thing { Name = "Ram Breaker", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The rams' breaker panel in the spillway. One fuse holder is empty and scorched.",
                                    Says = "[PIT] The breaker slams home. Far off, the pay vault's blast door lamp turns amber." },
            },
            // Flooded Bunker (Tier 1, behind the marsh blast door; ArtSource/plans/flooded_bunker_v2.py, the brief flooded_bunker.md, 2026-12-09): the duty locker in the Barracks holds the staff badge (two badge doors: the
            // officers' wing and the Armory), the CO's notebook in the Infirmary the keypad's code (the Command Room), the amber lever in the Comms Room lifts the Hatch Passage's portcullis (a from-behind shortcut).
            // The way INTO the bunker is the zone key "flooded_bunker" (Tier1Story).
            ["flooded_bunker"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Duty Locker", Look = "stash_footlocker", Kind = "staff", Ru = 50, Desc = "A dented steel locker at the head of a bunk, DUTY OFFICER stencilled on it.",
                                    Says = "[BUNKER] A staff badge on a faded lanyard, a face scratched out of the photo. The card readers still know it." },
                ['4'] = new Thing { Name = "CO's Notebook", Look = "stash_pda", Kind = "code", Desc = "A damp notebook on the last infirmary bed, the corner of the page folded down.",
                                    Says = "[BUNKER] The last page: four figures underlined twice and 'COMMAND POST, IF I DON'T MAKE IT'. They would fit the keypad on the lower floor." },
                ['6'] = new Thing { Name = "Amber Lever", Look = "lever_b", Kind = "lever2", Desc = "A lever with an amber knob under a hanging headset, bolted to the Comms Room wall.",
                                    Says = "[BUNKER] The amber lever drops. Far to the south a set of bars grinds up out of the water and the hatch passage opens." },
            },
            // The Stranded Ferry (Tier 3, the dried lake; ArtSource/plans/stranded_ferry_v2.py, the brief stranded_ferry.md, 2026-12-08): three locks, one pump. The bosun's body in the
            // Crew Quarters holds the gate key (the Crew Grille, the stern); the bilge pump panel in the Steering Gear is the drain (one pump clears three floods); the chief's log in the
            // Engine Room is the code for the bridge's keypad.
            ["stranded_ferry"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Bosun's Body", Look = "stash_footlocker", Kind = "gate", Desc = "The bosun, face down across his bunk. A ring of keys is still clipped to his belt.",
                                    Says = "[FERRY] A ring of iron keys off the bosun's belt. The longest one would fit the grille at the stern." },
                ['6'] = new Thing { Name = "Bilge Pump Panel", Look = "labswitch", Kind = "drain", Desc = "A pump panel on the steering gear's bulkhead, its handle taped over in red.",
                                    Says = "[FERRY] The pump coughs, catches and roars. Somewhere forward the black water drops away from the Shaft Well, the Bilge Walk and the Stern Ramp." },
                ['3'] = new Thing { Name = "Chief's Log", Look = "stash_pda", Kind = "code", Desc = "A wet logbook under the engine room's chart table, the last page written in pencil.",
                                    Says = "[FERRY] 'Bridge door: the code is the crossing time, four digits, do not write it down.' The last entry is a crossing: he is still rowing." },
            },
            // Camp Shelter (Tier 4; ArtSource/plans/camp_shelter_v2.py, the brief camp_shelter.md, 2026-12-09): sealed doors that open from the far side. The warden's drawer (dorm wing) holds the staff badge (the Dorm Link and the Staff Corridor);
            // the Filter Room's hand crank is the coolant that clears the Air Duct's steam door; the Radio Room's blue lever lifts the Trunk's shutter (a shortcut home).
            ["camp_shelter"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Warden's Drawer", Look = "stash_footlocker", Kind = "staff", Ru = 140, Desc = "The bottom drawer of the warden's desk, a child's drawing of a sun taped inside it.",
                                    Says = "[SHELTER] A warden's pass card on a whistle cord. The readers on the Dorm Link and the staff corridor would know it." },
                ['4'] = new Thing { Name = "Filter Hand Crank", Look = "labswitch", Kind = "coolant", Desc = "The filter drums' hand crank, a stencil beside it: CRANK BY HAND IF THE POWER FAILS.",
                                    Says = "[SHELTER] The crank turns, stiff, then easier. Somewhere above, the steam in the air duct thins and a valve wheel spins free." },
                ['6'] = new Thing { Name = "Blue Shutter Lever", Look = "lever_c", Kind = "lever3", Desc = "A lever with a blue knob under the radio set, a headset hanging beside it.",
                                    Says = "[SHELTER] The blue lever drops. Far down the trunk the main shutter grinds up, and the lamps of the Decon show through." },
            },
            // Dry Dock Tunnels (Tier 5; ArtSource/plans/drydock_tunnels_v2.py, the brief drydock_tunnels.md, 2026-12-09): the sluice maze. The amber lever (West Valve Chamber) lifts the east sluice; the pump panel (Pump Panel Room) is the one drain
            // for both drowned culverts; the blue lever (Tide Gauge Room) lifts the bottom-left sluice; the sluice wheel handle (Fitters' Store) is the gate key for the iron gate under the start.
            ["drydock_tunnels"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Amber Sluice Lever", Look = "lever_b", Kind = "lever2", Desc = "A lever with an amber knob on the valve chamber's wall, a tag: EAST CULVERT.",
                                    Says = "[DOCK] The amber lever drops. Far across the grid, a sluice grinds up out of its slot." },
                ['5'] = new Thing { Name = "Culvert Pump Panel", Look = "labswitch", Kind = "drain", Desc = "The drainage pump panel, every dial stuck at FLOOD.",
                                    Says = "[DOCK] The pumps groan and take hold. In both drowned culverts the black water starts to drop, a hand's width at a time." },
                ['6'] = new Thing { Name = "Blue Sluice Lever", Look = "lever_c", Kind = "lever3", Desc = "A blue-knobbed lever beside the tide gauge, the gauge stuck at FLOOD.",
                                    Says = "[DOCK] The blue lever drops. Westward a sluice rattles up, and a cold draught comes along the bottom culvert." },
                ['3'] = new Thing { Name = "Sluice Wheel Handle", Look = "stash_toolbox", Kind = "gate", Desc = "A cast-iron crank handle hung on a hook above the store's bench.",
                                    Says = "[DOCK] The sluice wheel's handle, heavy as a sledge. It fits the iron gate on the centre culvert." },
            },
            // Hospital Morgue (Tier 6), REDONE 2026-11-21 (Yan's sketch): one lock. The duty officer's desk in the office off the long corridor holds the key to the locked door at the corridor's east end; beyond it the chase corridor and the big room.
            ["hospital_morgue"] = new Dictionary<char, Thing>
            {
                // 2026-12-17: the Morgue Torch lies on the control room's desk (Swarm.RunTick hands the flamethrower to the nearest player once this key is held; the hive door's lock asks for it too)
                ['R'] = new Thing { Name = "Crematorium Desk", Look = "stash_toolbox", Kind = "torch", Desc = "A steel desk in the crematorium control room, a flamethrower laid across it, the tank still full.",
                                    Says = "[MORGUE] A flamethrower, tank full, a HOT WORK tag on its trigger guard. It will burn through anything in the way." },
                // 2026-12-09 rebuild: the duty drawer's badge opens the Boiler Wing (red lever = the Records Cage shutter, boiler switch = the power door onto the chase); the porters' spares box in the Washroom holds the fuse the switch needs
                // 2026-12-18 (Yan: "fuel canisters along the way"): three caches on the run (the chase corridor, the Crematorium Hall, the south hall). Granted refuels the torch and hands out molotovs (Swarm.Resupply, host only)
                ['7'] = new Thing { Name = "Fuel Cache", Look = "stash_toolbox", Kind = "fuel1", Desc = "A porter's cart shoved against the corridor wall, red jerrycans strapped to it.", Says = "[MORGUE] Red jerrycans marked FUEL, and a crate of spirit bottles with rags stuffed in their necks." },
                ['8'] = new Thing { Name = "Fuel Cache", Look = "stash_toolbox", Kind = "fuel2", Desc = "A steel tank cage by the cremator doors, jerrycans stacked inside.", Says = "[MORGUE] Jerrycans of burner fuel behind a steel cage, and a crate of spirit bottles with rags stuffed in their necks." },
                ['9'] = new Thing { Name = "Fuel Cache", Look = "stash_toolbox", Kind = "fuel3", Desc = "A crate at the south hall's end, a jerrycan on its lid.", Says = "[MORGUE] One last jerrycan, still sloshing, and a crate of spirit bottles with rags stuffed in their necks." },
                // 2026-12-31 (Yan: "flamethrower sequences"): the two door cranks of the run. Pulled (the torch in hand first), Swarm.RunTick winds the door beside them open while the swarm comes at you
                ['¤'] = new Thing { Name = "Cremator Door Motor", Look = "labswitch", Kind = "crank1", Needs = "torch", Desc = "The starter for the motor on the Body Store door, a tag wired to it: SLOW. DO NOT LEAVE UNATTENDED. You would need fire to stand here that long.",
                                    Says = "[MORGUE] The motor catches and the door starts to grind up. Everything in the walls has heard it." },
                ['§'] = new Thing { Name = "Body Store Crank", Look = "labswitch", Kind = "crank2", Needs = "torch", Desc = "A geared crank for the south door, its chain slack. You would need fire to stand here that long.",
                                    Says = "[MORGUE] The chain takes up and the south door begins to lift, one tooth at a time." },
                ['3'] = new Thing { Name = "Duty Drawer", Look = "stash_footlocker", Kind = "staff", Ru = 180, Desc = "A steel drawer in the cold store's duty desk, jammed half open, a ring of cards inside.",
                                    Says = "[MORGUE] A staff badge on a brass tag: PLANT. The boiler wing's readers will take it. Whatever walks these halls will hear you using it." },
                ['4'] = new Thing { Name = "Porters' Spares Box", Look = "stash_toolbox", Kind = "fuse", Desc = "A tin box of porters' spares on the washroom shelf, a fuse rattling loose in it.",
                                    Says = "[MORGUE] A cartridge fuse in a paper sleeve, BOILER 2 pencilled on it. It would fit the boiler switch." },
                ['5'] = new Thing { Name = "Boiler Switch", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The boiler's main switch. The fuse holder is empty and scorched.",
                                    Says = "[MORGUE] The switch bangs home and the boilers cough awake. Far down the hall, a dead door's lamp turns amber." },
                ['6'] = new Thing { Name = "Red Lever", Look = "lever_a", Kind = "lever1", Desc = "A floor lever with a red knob beside the boiler, its tag reading RECORDS.",
                                    Says = "[MORGUE] The red lever goes over. Along the corridor an iron shutter rattles up from the records cage." },
            },
            // Maintenance Tunnels (hidden, Tier 3; ArtSource/plans/maintenance_tunnels_v2.py, the brief maintenance_tunnels.md, 2026-12-09): "set the points". The Signal Box's amber lever lifts both gates of the West Leg (the Pump House fuse inside);
            // the foreman's locker badge opens the Substation (the breaker); the fuse in the breaker throws the power for the depot's roller door.
            ["maintenance_tunnels"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Track Foreman's Locker", Look = "stash_footlocker", Kind = "staff", Ru = 100, Desc = "A locker with a rail company crest, the padlock long since cut.",
                                    Says = "[TUNNELS] A maintenance pass on a chain. The substation's reader will take it." },
                ['4'] = new Thing { Name = "Pump House Spares Cabinet", Look = "stash_toolbox", Kind = "fuse", Desc = "A cabinet of pump spares, every drawer labelled in a neat hand.",
                                    Says = "[TUNNELS] A traction fuse, long as a forearm, SUB 2 on the label." },
                ['5'] = new Thing { Name = "Substation Breaker", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The substation's main breaker. One fuse clip gapes empty.",
                                    Says = "[TUNNELS] The breaker bangs shut and the transformers start to sing. Far down the branch a roller door rattles up." },
                ['6'] = new Thing { Name = "Signal Box Lever", Look = "lever_b", Kind = "lever2", Desc = "A lever with an amber knob in the signal frame, tagged WEST POINTS.",
                                    Says = "[TUNNELS] The amber lever drops. Down the line two sets of points gates grind up together." },
            },
            // Underground Bunker (hidden, Tier 6; ArtSource/plans/underground_bunker_v2.py, the brief underground_bunker.md, 2026-12-09): "the BLAST door". The barracks duty locker's badge opens the east side (two badge doors); Reactor B's valve wheel is the coolant
            // for the Blast Lobby's steam door; the Air Handling fuse in Reactor A's switch throws the power for its inner door into the core.
            ["underground_bunker"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Watch Officer's Locker", Look = "stash_footlocker", Kind = "staff", Ru = 200, Desc = "A locker at the end of the bunks, WATCH OFFICER stencilled on it, the bed beside it still made.",
                                    Says = "[BUNKER] A watch officer's pass. The readers on the bunker's east side will know it." },
                ['4'] = new Thing { Name = "Air Handling Spares", Look = "stash_toolbox", Kind = "fuse", Desc = "A spares box bolted under the fan housings, the fans still turning.",
                                    Says = "[BUNKER] A sealed fuse, REACTOR A - BUS B printed on the tube." },
                ['5'] = new Thing { Name = "Reactor A Switch", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "Reactor A's output switch, one fuse short.",
                                    Says = "[BUNKER] Reactor A runs up. At the blast lobby one of the two ready lamps turns green and a motor starts to whine." },
                ['6'] = new Thing { Name = "Reactor B Valve Wheel", Look = "labswitch", Kind = "coolant", Desc = "Reactor B's coolant valve wheel, frost on its rim.",
                                    Says = "[BUNKER] The wheel turns, stiff. Pipes knock, and in the blast lobby the steam door's lock lets go." },
            },
            // Deep Caverns (hidden, Tier 4; rebuilt 2026-12-09): the winch lever (blue portcullis, the dam's sluice gate), the pry bar (the chimney foot and the grotto).
            ["deep_caverns"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Climbers' Crate", Look = "stash_toolbox", Kind = "pry", Ru = 120, Desc = "A crate of climbing gear at a camp nobody came back to: rope, pitons, a long steel bar.",
                                    Says = "[CAVERNS] A pry bar as long as your arm. It would shift a fallen slab." },
                ['6'] = new Thing { Name = "Winch Lever", Look = "lever_c", Kind = "lever3", Desc = "A blue-knobbed lever on the dam's cable winch, the cable running off along the ceiling.",
                                    Says = "[CAVERNS] The winch grinds. Far to the north, along the cable's line, the dam's sluice gate lifts." },
            },
            // Underground Labyrinth (hidden, Tier 5; dungeons/underground_labyrinth.mmd): gate key -> pry bar -> the slab's code.
["underground_labyrinth"] = new Dictionary<char, Thing>
            {
                ['4'] = new Thing { Name = "Red Lever", Look = "lever_a", Kind = "lever1", Ru = 150, Desc = "A heavy floor lever with a red knob, chained in the up position. The chain has rusted through.",
                                    Says = "[LABYRINTH] The red lever goes over. Far off, iron grinds on stone: a gate with a red plate has lifted." },
                ['3'] = new Thing { Name = "Amber Lever", Look = "lever_b", Kind = "lever2", Desc = "A floor lever with an amber knob, set in a steel box bolted to the rock.",
                                    Says = "[LABYRINTH] The amber lever drops. Somewhere behind you a second portcullis rattles up." },
                ['6'] = new Thing { Name = "Blue Lever", Look = "lever_c", Kind = "lever3", Desc = "A floor lever with a blue knob. Bones lie round its base.",
                                    Says = "[LABYRINTH] The blue lever. The last gate rises, and a breath of cold air comes up the passage from the hall." },
            },
            // Siege Catacombs (hidden, Tier 6; dungeons/siege_catacombs.mmd): the sexton's key (iron gate), the sappers' pry bar (rockfalls), the burial roll (the Sealed Crypt's slab).
            ["siege_catacombs"] = new Dictionary<char, Thing>
            {
                // 2026-12-09 rebuild: the sappers' pry bar (East tip) lifts both rockfalls -> the North and its burial roll (the code) -> the sealed slab -> the Bone Gallery and the Tomb, where the sexton's key on the effigy opens the South gate from behind
                ['4'] = new Thing { Name = "Sappers' Crate", Look = "stash_toolbox", Kind = "pry", Desc = "A crate stencilled with an engineers' badge: fuse wire, a lamp, digging bars.",
                                    Says = "[CATACOMBS] A sapper's digging bar. Enough to lever a fallen block aside." },
                ['6'] = new Thing { Name = "Burial Roll", Look = "stash_pda", Kind = "code", Desc = "A ledger of the dead, chained to a lectern. The last page lists the commander's tomb and four numbers.",
                                    Says = "[CATACOMBS] The tomb's entry: a name scratched out, and the four numbers of its seal." },
                ['3'] = new Thing { Name = "Commander's Effigy", Look = "stash_chest", Kind = "gate", Ru = 220, Desc = "A stone commander laid out on his slab, one hand closed over something.",
                                    Says = "[CATACOMBS] A long iron key in the stone fist, cold as the bones. The gate at the south arm's mouth has a lock that size." },
            },
            // The Lattice Foundry's synthesis level (Tier 5; dungeons/lattice_foundry_lower.mmd, built without the coolant lock): the Foreman's locker = badge -> the plant room (fuse) -> the bus switch
            // in the cable tunnel -> power wakes the Coil Hall's doors (the Cell Synthesizer).
            ["lattice_foundry_lower"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Foreman's Locker", Look = "stash_footlocker", Kind = "staff", Ru = 160, Desc = "A locker beside the Foreman's cot, schematics taped inside the door.",
                                    Says = "[FOUNDRY] A plant pass, the photo burned away at one corner. The plant room's readers will take it." },
                ['4'] = new Thing { Name = "Crew Quarters Spares", Look = "stash_toolbox", Kind = "fuse", Desc = "A spares case under a bunk in the crew quarters.",
                                    Says = "[FOUNDRY] A bus fuse in a ceramic sleeve, COIL HALL FEED on the band." },
                ['6'] = new Thing { Name = "Coolant Valve Wheel", Look = "labswitch", Kind = "coolant", Desc = "The plant room's coolant main: a wheel valve as wide as your arms, wired shut with a tag.",
                                    Says = "[FOUNDRY] The wheel turns, the pipes knock, and cold runs through the level. The steam at the crew quarters' doors thins and stops." },
                ['5'] = new Thing { Name = "Coil Hall Bus Switch", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The bus switch for the Coil Hall, at the end of the cable tunnel. A fuse is missing.",
                                    Says = "[FOUNDRY] The cables in the tunnel start to hum, and round the ring four dead doors come alive." },
            },
            // Secret Lab Gamma (hidden, Tier 5; dungeons/secret_lab_gamma.mmd): the Alpha locks; the Sealed Vault itself opens with the story key (StorySystem, EelBoss.VaultKeyId).
            ["secret_lab_gamma"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Gamma Security Locker", Look = "stash_footlocker", Kind = "staff", Ru = 170, Desc = "A grey locker in the security office, a duty roster curling on the door.",
                                    Says = "[GAMMA] A security badge, the stripe still bright. The labs' reader will take it." },
                ['4'] = new Thing { Name = "Gamma Lab Spares", Look = "stash_toolbox", Kind = "fuse", Desc = "A spares case under a lab bench, marked with the station's antenna sign.",
                                    Says = "[GAMMA] A long glass fuse, GEN HALL on the cap." },
                ['6'] = new Thing { Name = "Researcher's Notes", Look = "stash_pda", Kind = "code", Desc = "A bound notebook on the archive desk, a four-digit number circled on every page.",
                                    Says = "[GAMMA] \"It learned the carrier frequency.\" And below it, circled: the records passage's keypad code." },
                ['5'] = new Thing { Name = "Gamma Generator Switch", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The generator hall's switch. A fuse holder stands empty.",
                                    Says = "[GAMMA] The generators wind up. Down the Middle Arm a dead door wakes, and something in the Signal Room starts to hum." },
            },
            // Secret Lab Beta (hidden, Tier 4; dungeons/secret_lab_beta.mmd): the Alpha locks; Boss 1's wing stays behind its cracked wall (Boss.TryBreakWall).
            ["secret_lab_beta"] = new Dictionary<char, Thing>
            {
                ['3'] = new Thing { Name = "Guard Room Locker", Look = "stash_footlocker", Kind = "staff", Ru = 130, Desc = "A guard's locker, a uniform jacket still on its hanger.",
                                    Says = "[BETA] A guard's badge clipped to the jacket. The lab wing's reader will take it." },
                ['4'] = new Thing { Name = "Archive Strongbox", Look = "stash_toolbox", Kind = "fuse", Desc = "A strongbox on the archive's bottom shelf, among boxes of punched tape.",
                                    Says = "[BETA] Somebody locked a generator fuse away with the files. WARD CIRCUIT, the tag says." },
                ['6'] = new Thing { Name = "Lab Notebook", Look = "stash_pda", Kind = "code", Desc = "A researcher's notebook left open on a bench, a door code written inside the cover and underlined twice.",
                                    Says = "[BETA] Four digits, underlined: the archive's keypad." },
                ['5'] = new Thing { Name = "Beta Generator Switch", Look = "labswitch", Kind = "power", Needs = "fuse",
                                    Desc = "The generator's switch, tagged DO NOT ENERGISE - WARD. The fuse is gone.",
                                    Says = "[BETA] The generator catches. Across the reception, the Isolation Ward's door unlocks itself." },
            },
            // the flooded levels under it (Yan, 2026-11-04): each level's pump drops its water and opens the stairs further down.
            // the last pump is gated by the eel (Stashes.Blocked: Story flag eel_fled)
            [Depths1] = new Dictionary<char, Thing> { ['6'] = new Thing { Name = "Cistern Pump", Look = "labswitch", Kind = "drain1", Needs = "power",
                Desc = "A sump pump's panel, its lamps dark: no power reaches this level.",
                Says = "[DEPTHS] The pump bangs into life. The black water slides off the stairs going down." } },
            [Depths2] = new Dictionary<char, Thing> { ['6'] = new Thing { Name = "Lower Pump", Look = "labswitch", Kind = "drain2", Needs = "drain1",
                Desc = "The lower pump's panel.",
                Says = "[DEPTHS] Somewhere below, a second pump answers. The water drops again." } },
            [Depths3] = new Dictionary<char, Thing> { ['6'] = new Thing { Name = "Main Sump Pump", Look = "labswitch", Kind = "drain3", Needs = "drain2",
                Desc = "The last pump, at the very bottom of the station.",
                Says = "[DEPTHS] The last pump screams, then settles. The whole station drains, all the way up to the basin." } },
        };

        static string Zone => TerrainMap.ZoneId;
        static string KeyIn(string zone, string kind) => Prefix.TryGetValue(zone ?? "", out var p) ? p + "_" + kind : null;
        /// <summary>This map's key of a kind ("staff", "fuse", "power", "drain"), or null if the map has no locks.</summary>
        public static string Key(string kind) => KeyIn(Zone, kind);
        /// <summary>Has this flooded level's pump run (its water is gone)?</summary>
        public static bool Drained(string zone) => Has(KeyIn(zone, WaterKind(zone)));
        /// <summary>Does the world hold this kind of key on this map (the Morgue Torch)?</summary>
        public static bool HasKind(string kind) => Has(Key(kind));
        static bool Has(string key) => key != null && MacroState.Current != null && MacroState.Current.Keys.Contains(key);

        public static bool Is(string key) => key != null && Prefix.Values.Any(p => key.StartsWith(p + "_"));

/// <summary>Every lock look and the key kind it asks for. Doors (TileType.Door) and barriers (TileType.Difficult); an unlocked one's look gets "_on".
        /// 2026-11-11: + the keypad door (the code), the steam door (the coolant valve), three lever gates (portcullis a/b/c: lever1/2/3).</summary>
        static readonly Dictionary<string, string> LockKinds = new Dictionary<string, string>
        {
            ["rockfall"] = "pry", ["irongate"] = "gate", ["sealslab"] = "code", ["door_badge"] = "staff", ["door_power"] = "power", ["door_hive_shut"] = "hive", ["door_hive_hold"] = "hold",
            ["door_keypad"] = "code", ["door_steam"] = "coolant", ["portcullis_a"] = "lever1", ["portcullis_b"] = "lever2", ["portcullis_c"] = "lever3",
        };
        static bool IsBarrier(string look) => look != null && !look.StartsWith("door_") && !look.StartsWith("dx_");

        /// <summary>The key a lock's look asks for, or null for an ordinary door (and for one already unlocked, "_on").</summary>
        public static string KeyOf(string look) => look == null ? null : look == "deepwater" || look == Sump.Gone ? Key(WaterKind(Zone)) : LockKinds.TryGetValue(look, out var kind) ? Key(kind) : null;

        /// <summary>A lock nobody can pass yet: it has a lock and the player doesn't hold the key.</summary>
        public static bool Locked(TerrainTile t)
        {
            if (t == null || t.Look == null || !(t.Type == TileType.Door || t.Type == TileType.Difficult)) return false;
            var k = KeyOf(t.Look);
            return k != null && !Has(k);
        }

/// <summary>A dungeon's own line for a lock's look ("zone:look"), where the default line (an iron gate's guard post...) does not fit the place.</summary>
        static readonly Dictionary<string, string> Nags = new Dictionary<string, string>
        {
            ["hospital_morgue:door_hive_hold"] = "The door is down and its motor is cold. Something beside it must start it.",
            ["hospital_morgue:door_hive_shut"] = "The hive door is shut, and something heavy is leaning on the other side.",
            ["siege_catacombs:irongate"] = "An iron gate, older than the war. The sexton will have kept its key close to the bones he tended.",
            ["siege_catacombs:sealslab"] = "The crypt's slab, a dial of four rings sunk in it. The burial roll would have the numbers.",
            ["taken_tunnels:door_badge"] = "The door is locked. The reader blinks blue and wants a card - not the one the Garrison put in your hand: a real one, from whoever answers that scream.",
            ["drydock_tunnels:irongate"] = "A sluice gate, wound shut. The wheel's handle is gone from its square; whoever worked the sluices will have hung it up in their chamber.",
        };

        static float _nagAt = -99f;
        /// <summary>Bumping into a lock says what it wants (not more than every 2 seconds). True if (x, y) was one.</summary>
        public static bool Nag(int x, int y)
        {
            var t = x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height ? TerrainMap.GetTile(x, y) : null;
            if (!Locked(t)) return false;
            if (Time.time - _nagAt > 2f)
            {
                _nagAt = Time.time;
                GameLog.Write(Nags.TryGetValue(Zone + ":" + t.Look, out var own) ? own
                            : t.Look == "door_keypad" ? "The door is locked. A keypad beside it blinks red: ENTER CODE."
                            : t.Look == "door_steam" ? "Steam hisses from the door's seams, too hot to go near. A coolant valve somewhere would have to be opened."
                            : t.Look.StartsWith("portcullis_") ? "A portcullis is down across the passage, a coloured plate on its beam. Somewhere a lever with the same colour lifts it."
                            : t.Look == "sealslab" ? "A great stone slab seals the way, a carved dial in its face. Somewhere in the crypt the numbers must be written down."
                            : t.Look == "irongate" ? "An iron gate across the tunnel, padlocked. Whoever kept the guard post will have had the key."
                            : t.Look == "rockfall" ? "A slab of fallen rock fills the tunnel, too heavy to shift by hand. Something to lever it with, maybe."
                            : t.Look == "door_badge" ? "The door is locked. A card reader blinks blue: STAFF BADGE REQUIRED."
                            : t.Look == "door_power" ? "The blast door is dead. A hazard light: NO POWER ON THIS LEVEL."
                            : "The water is black and over your head. Somewhere a pump would have to run to clear it.");
            }
            return true;
        }

        /// <summary>What picking a key up says and does: the badge and the power relight their doors green, the drain empties the deep water.</summary>
        public static void Granted(string key, bool say = true)   // say = false: a client already got the host's log line
        {
            var thing = Things.SelectMany(z => z.Value.Values.Select(v => (z.Key, v))).FirstOrDefault(p => KeyIn(p.Key, p.v.Kind) == key);
            if (say && thing.v != null) GameLog.Write(thing.v.Says);
bool any = false;
            foreach (var kv in LockKinds) if (key == Key(kv.Value)) { Relight(kv.Key); any = true; }
            if (any && key != Key("staff")) Sfx.Play("explosion", null, 0.4f, 0.05f, 0.25f);
            Thrown(key);
            if (say && !Net.Client && thing.v != null && thing.v.Kind.StartsWith("fuel") && Zone == "hospital_morgue") Swarm.Resupply();   // a cache on the run
            if (key != null && key == KeyIn(Boss.VisorLab, "wall")) Boss.OpenWall();   // Beta's Cracked Wall: a world key, so a client's copy of the map opens it too
            if (key == Key(WaterKind(Zone))) { Sfx.Play("explosion", null, 0.35f, 0.05f, 0.2f); Whirlpools(key); Drain(); }
        }

        /// <summary>The doors of one kind stop looking locked (their look gets "_on": a green light) - they're ordinary doors now.</summary>
static void Relight(string look)
        {
            bool barrier = IsBarrier(look);
            for (int y = 0; y < TerrainMap.Height; y++)
                for (int x = 0; x < TerrainMap.Width; x++)
                {
                    var t = TerrainMap.GetTile(x, y);
                    if (t.Look == look && (t.Type == TileType.Door || (barrier && t.Type == TileType.Difficult))) { t.Look = look + "_on"; TerrainMap.DirtyTiles.Add((x, y)); }
                }
        }

        /// <summary>A lever that gave this key shows as thrown (its look gets "_on").</summary>
        static void Thrown(string key)
        {
            foreach (var o in TerrainMap.InteractiveObjects)
            {
                if (o.GrantsKey != key) continue;
                var t = TerrainMap.GetTile(o.X, o.Y);
                if (t.Look != null && t.Look.StartsWith("lever_") && !t.Look.EndsWith("_on")) { t.Look += "_on"; TerrainMap.DirtyTiles.Add((o.X, o.Y)); }
            }
        }

        /// <summary>RT fx 4: as a pump starts, up to three whirlpools turn in the deep water round it (nearest first, 3+ tiles apart).</summary>
        static void Whirlpools(string key)
        {
            var pump = TerrainMap.InteractiveObjects.FirstOrDefault(o => o.GrantsKey == key);
            if (pump == null) return;
            var spots = new List<(int x, int y)>();
            for (int r = 1; r <= 12 && spots.Count < 3; r++)       // 12: the basin valve stands well back from the pit
                for (int dy = -r; dy <= r && spots.Count < 3; dy++)
                    for (int dx = -r; dx <= r && spots.Count < 3; dx++)
                    {
                        int x = pump.X + dx, y = pump.Y + dy;
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != r || x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height) continue;
                        var t = TerrainMap.GetTile(x, y);
                        if (t.Type != TileType.Difficult || t.Look != "deepwater") continue;
                        if (spots.Any(s => Mathf.Max(Mathf.Abs(s.x - x), Mathf.Abs(s.y - y)) < 3)) continue;
                        spots.Add((x, y));
                    }
            foreach (var s in spots) CombatFx.PxAt("whirlpool", s.x, s.y);
        }

        /// <summary>The deep water drops to knee height: plain flooded floor (slow, like any 'w').</summary>
        static void Drain()
        {
            for (int y = 0; y < TerrainMap.Height; y++)
                for (int x = 0; x < TerrainMap.Width; x++)
                {
                    var t = TerrainMap.GetTile(x, y);
                    if (t.Type == TileType.Difficult && t.Look == "deepwater") { t.Look = null; TerrainMap.DirtyTiles.Add((x, y)); }
                }
            if (Zone == Depths3) TerrainMap.DirtyTiles.Add((0, 0));      // (its water is one picture, carried there: WorldArt.SumpAt)
            else if (WorldArt.InRoom(0, 0)) for (int x = TerrainMap.Width - 2; x < TerrainMap.Width; x++) TerrainMap.DirtyTiles.Add((x, 0));      // (the Depths above it: pack_depths.py, the last two of the top row)
        }

        /// <summary>Called when a map is built: locks whose key the player already holds start open (a save, a second visit).</summary>
        public static void Refresh()
        {
foreach (var kv in LockKinds) if (Has(Key(kv.Value))) { Relight(kv.Key); Thrown(Key(kv.Value)); }
            if (Has(Key(WaterKind(Zone)))) Drain();
            if (Zone == Boss.VisorLab && Has(Key("wall"))) Boss.OpenWall();
        }

        /// <summary>Every key a dungeon's locks ask for (tests: walk the whole map as someone who found them all).</summary>
        public static IEnumerable<string> KeysOf(string zone) =>
            !Prefix.ContainsKey(zone ?? "") ? Enumerable.Empty<string>()
            : (Things.TryGetValue(zone, out var d) ? d.Values.Select(v => KeyIn(zone, v.Kind)) : Enumerable.Empty<string>())
              .Concat(new[] { KeyIn(zone, "power"), KeyIn(zone, WaterKind(zone)) })
              .Concat(zone == Boss.VisorLab ? new[] { KeyIn(zone, "wall") } : new string[0])   // the Cracked Wall, broken: a synced world flag
              .Concat(zone == "taken_tunnels" || zone == "loading_annex" ? new[] { KeyIn(zone, "staff"), KeyIn(zone, "code") } : new string[0]).Distinct();   // keys found on another level count too; the Annex's card (the Elder drops it) and the vault code

        /// <summary>Co-op: the keys this map's dungeon asks for that the world holds, one bit each in KeysOf order (the same build lists the same order on both sides).
        /// shortcut: 16 keys a dungeon, the harness checks every dungeon fits; a key taken away (the Annex card) is not un-set on a client until the next map.</summary>
        public static ushort Mask() { int m = 0, i = 0; foreach (var k in KeysOf(Zone).Take(16)) { if (Has(k)) m |= 1 << i; i++; } return (ushort)m; }

        /// <summary>Client: what the host holds. A new key does what picking it up does (doors light green, water drains, levers show thrown), and its object is gone from the map.</summary>
        public static void ApplyMask(ushort mask)
        {
            int i = 0;
            foreach (var k in KeysOf(Zone).Take(16))
            {
                if ((mask & (1 << i++)) == 0 || !MacroState.Current.Keys.Add(k)) continue;
                Granted(k, false);
                TerrainMap.InteractiveObjects.RemoveAll(o => o.GrantsKey == k);
            }
        }

        /// <summary>The plan letters of a dungeon's key objects, as stash names for FloorPlan (null if it has none).</summary>
        public static Dictionary<char, string> StashesOf(string zone) =>
            Things.TryGetValue(zone, out var d) ? d.ToDictionary(kv => kv.Key, kv => kv.Value.Name) : null;

        /// <summary>The map's interactive object for a named key object of this dungeon; false for any other name.</summary>
        public static bool Spawn(string name, int x, int y)
        {
            if (Zone == null || !Things.TryGetValue(Zone, out var d)) return false;
            var th = d.Values.FirstOrDefault(v => v.Name == name);
            if (th == null) return false;
            TerrainMap.InteractiveObjects.Add(new InteractiveObjectInstance
            {
                X = x, Y = y, Name = th.Name, Stat = new[] { "Strength" }, Dc = 0, Reward = th.Ru > 0 ? new InteractiveReward { Ru = th.Ru } : null,
                Description = th.Desc, GrantsKey = Key(th.Kind), Requires = th.Needs == null ? null : Key(th.Needs),
            });
            var t = TerrainMap.Tiles[y, x];
            if (t.Look == null) { t.Look = th.Look; if (th.Look != "labswitch" && !th.Look.StartsWith("lever_")) t.Type = TileType.Difficult; }   // boxes are climbed over; a switch is a panel on the floor
            return true;
        }
    }
}
