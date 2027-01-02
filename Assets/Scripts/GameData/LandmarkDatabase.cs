// New (Batch 7): ported from the Zone Map file's "Location Details" sections - every one of the
// 29 zones' 2-5 named landmarks, verbatim flavor text included. Previously these only existed as
// markdown a human GM would read; nothing in Unity ever surfaced a zone's actual place-names, so
// every zone looked like an anonymous field of random loot containers (TerrainMap.
// SpawnInteractiveObjects) with no identity of its own. See LandmarkPlacement.cs for how these get
// placed on the tactical grid and surfaced to the player.
using System.Collections.Generic;

namespace GameData
{
    public class LandmarkDef
    {
        public string Name;
        public string Description;
        // Non-null on the handful of landmarks the Zone Map file explicitly calls out as a hidden
        // node's physical entrance (Rust Culvert, Loading Dock, ...) - already gated for real by
        // MacroMapDatabase's AccessCondition/ZoneTravel.SearchArea; this just lets the landmark's
        // own flavor text say so once that node is actually discovered.
        public string HiddenNodeId;
    }

    public static class LandmarkDatabase
    {
        private static LandmarkDef L(string name, string desc, string hiddenNode = null) =>
            new LandmarkDef { Name = name, Description = desc, HiddenNodeId = hiddenNode };

        public static readonly Dictionary<string, List<LandmarkDef>> ByZone = new Dictionary<string, List<LandmarkDef>>
        {
            ["perimeter"] = new List<LandmarkDef>
            {
                L("Checkpoint Gate", "The rusted vehicle barrier and guard hut where new arrivals used to be processed - now abandoned but structurally intact."),
                L("Watchtower 3", "A leaning steel tower with a sniper's-eye view over the northern field; the ladder is missing several rungs."),
                L("Rust Culvert", "A drainage tunnel running under the perimeter road; a hidden path is said to lie behind the brush near its mouth.", hiddenNode: "secret_cave"),
                // the map overhaul: the rest of the Perimeter's places on the Tier 1 map
                L("Old Farmstead", "A farmhouse, a barn and a long cowshed round a fenced yard. Whoever holds it can see anyone coming up the track."),
                L("Old Cemetery", "Rows of leaning headstones behind a low fence, and the roofless-looking chapel at the top. Nobody buries anyone here any more."),
                L("Chapel Crypt", "A trapdoor behind the chapel altar. Cold air comes up the steps, and something down there has been chewing on the old coffins."),
                L("Roadside Station", "A fuel stop at the fork, its pumps long dry. The shop's windows are boarded and somebody keeps coming back for the stock room."),
                L("Army Field Camp", "The cordon troops' camp: sandbags, tents and a trench line, abandoned in a hurry. Watchtower 3 still leans over the corner."),
                L("Crashed Car", "A car nosed into the ditch with the driver still in it. A note in the glovebox: \"stash behind the bus stop, south side.\""),
                L("Bus Stop", "A concrete shelter on the main road. The note from the crashed car was right - there's a loose slab behind it."),
                L("Transformer Yard", "A fenced substation where the pole line ends. The transformers still hum when the weather turns."),
                L("Lone Grave", "A single cross in the open field. The note pinned to it reads: \"Left you your share, brother. Under the stones.\""),
                L("Collapsed Footbridge", "The old plank bridge over the drainage stream, broken in the middle. You can still wade across."),
                L("Sniper Nest", "A hunting stand rebuilt as a firing post over the fork. Somebody left a bag up there."),
                L("Burnt-Out Carrier", "An armoured carrier burnt out on the depot road, from the first months after the cordon went up."),
                // 2026-12-08 (world stage 2): small camps between the places on the 300x300 Tier 1 map
                L("Drovers' Rest", "A tent and a fire where the farm track meets the road. Travellers stop here and leave the ashes warm."),
                L("Milestone Fire", "A fire pit beside a cracked milestone in the old fields. Someone keeps it going."),
                L("Trappers' Camp", "A tent and a fire in the west woods, skins stretched on a frame. The trappers keep to themselves."),
                L("Marsh Edge Fire", "A fire on the last dry ground before the marsh. Wanderers wait here for the light to change."),
                L("Pylon Camp", "A cold fire under the pole line. Whoever sat here left in a hurry."),
                L("Hunters' Lodge", "A tent and a fire in the central woods, a long way from anywhere. Boot prints lead in from every side."),
                L("Linesmen's Fire", "A fire by the rail embankment where the line crews used to eat. The rails still hum in wet weather."),
                L("Reed Fire", "A fire pit on the dry edge of the reeds, south of the pumping station."),
                L("Smoke Camp", "Ashes, a chair and a pile of bones between the transformer yard and the army camp."),
            },
            ["bonfire_village"] = new List<LandmarkDef>
            {
                L("The Bonfire Camp", "A semi-permanent ring of stones and salvaged furniture where Wanderers and freelancers trade rumors - the zone's closest thing to a social hub, now the middle of a walled village."),
                L("Yefim's Footlocker", "A tarp-roofed lean-to around a modified shipping crate. Old Man Yefim trades out of it (B to trade)."),
                L("Bunkhouse", "Rows of bunks for anyone who pays their way. Rest here (Z) and you wake up patched up."),
                L("Medic's House", "The village medic works out of the old plaster house - bandages, stitches, and no questions."),
                L("The Smoking Barrel", "The village bar: a plank counter, a few stools and a barrel the barman will not discuss. News comes in with the drinks."),
                L("Repair Bench", "A tin shed with a vice, a grinder and a bench full of parts. Bring your gear when it's falling apart."),
                L("Job Board", "A board by the fire stuck full of notes: jobs, warnings, and who owes whom (J for jobs)."),
            },
            ["marshes"] = new List<LandmarkDef>
            {
                L("The Causeway", "A single raised wooden walkway, the only dry through-route across the marsh; falling off means wading in contaminated water."),
                L("Sunken Tanker", "A rusted chemical tanker truck half-submerged in the marsh, looted long ago but still used as a landmark and occasional sniper's roost."),
                L("Reed Blind", "Thick reed cover along the eastern bank, a favored ambush spot for Raiders."),
                L("Fishing Village", "Stilt huts and jetties on the one dry island in the marsh. The fishermen left, but their boat shed and drying racks are still standing."),
                L("Headman's House", "The biggest house in the fishing village. The headman kept the keys to everything round here in his strongbox."),
                L("Pumping Station", "The station that once kept the fields dry. Its pumps are dead and the basement under the pump room is flooded."),
                L("Pump Room", "A concrete room with a hatch in the floor - the stairs go down into the basement.", hiddenNode: null),
                L("Flooded Bunker", "A concrete bunker entrance on a hummock in the marsh, its steel door locked. The key was never handed back."),
                L("Fisherman's Shack", "A shack on stilts at the edge of the reeds, with a jetty and a padlocked locker."),
                L("Duck Blind", "A hide in the reeds with a raised platform. Good for shooting ducks, or people on the causeway."),
            },
            ["smugglers_run"] = new List<LandmarkDef>
            {
                L("The Cutting", "The main rail trench itself, littered with abandoned handcarts and crates. One handcart near the midpoint has been tarped over and fitted with a padlocked crate lid - \"The Runner\" works out of it."),
                L("Blind Curve", "A sharp bend in the trench with poor sightlines both ways; a common ambush point."),
                L("Overwatch Ridge", "The embankment lip above the cutting, reachable by a scramble path - good vantage for ranged characters."),
                L("Rail Depot", "The freight depot at the cutting's mouth: a warehouse, offices, a loco shed and wagons left on the sidings. Smuggling crews use it as a waystation."),
                L("Loading Office", "A concrete office on the depot yard. Under the floor is a hatch into the smugglers' tunnel."),
                L("Water Tower", "A tank on stilts over the depot yard. From the top you can see the whole yard and the road."),
                L("Signal Box", "The signalman's hut at the mouth of the cutting, windows shot out."),
                L("Derailed Wagon", "A freight wagon off its rails near the north end of the cutting, crates still spilling out of it."),
                L("Dead Scavenger's Camp", "A cold campfire in a forest clearing and what's left of the scavenger who camped there. His pack is still under the log."),
                L("Old Well", "A stone well west of the depot. Something heavy is tied to the rope down there."),
                L("Logging Camp", "Log piles, a sawmill shed and a few cabins in the middle of the woods. Squads like it for the cover."),
                L("Hunter's Hide", "A plank hide deep in the woods, with a locker the hunter never came back for."),
                L("Radio Mast", "A relay mast on a hill above the woods, with an equipment shed. You can see half the tier from up here."),
            },
            ["scrapyard"] = new List<LandmarkDef>
            {
                L("Crusher Row", "A line of dead hydraulic car-crushers, some still hissing residual pressure; good cover, bad place to stand still."),
                L("The Maze", "The densest stack of scrap - a genuine navigational hazard with blind corners everywhere."),
                L("Scrap King's Nest", "An elevated shack built from car doors atop the tallest pile, favored by whoever currently controls the yard."),
                L("Crusher Pit", "A hatch in the concrete between the crushers, down into the hydraulic pit. Things live in the oil down there."),
                L("Truck Stop", "A motel and a diner on the old highway, where convoys used to stop. Raiders use the rooms now."),
                L("Tire Fort", "A ring of stacked tires somebody built to hold off dogs. It didn't work."),
                L("Dog Kennels", "The yard's old guard-dog pens. The gnawed bones aren't all from dogs."),
                L("Rusted Bus", "A bus rusted onto its rims among the wrecks, good cover from three sides."),
                L("Scrapper's Shack", "A tin shack where a scrapper sorted copper. His locker is still bolted to the wall."),
                L("Salvagers' Fire", "A tent and a fire at the edge of the scrap, where crews sort a day's haul before dark."),
                L("Hook Gang Fire", "A cold fire ringed with bones and chains. The hook gang moved on, or didn't leave."),
                L("Breakers' Camp", "A tent and a fire beside the crusher line, where the breakers waited for the next hulk."),
            },
            ["industrial_basin"] = new List<LandmarkDef>
            {
                L("Silo Row", "Four grain/chemical silos, two collapsed, two still climbable for overwatch."),
                L("Central Plant", "The main processing building - a multi-level interior, good for a vertical firefight."),
                L("Loading Dock", "A flat concrete apron where a sealed service hatch is hidden.", hiddenNode: "secret_lab_alpha"),
                L("Workers' Flats", "Plaster blocks where the plant's workers lived. Every flat was left with the table still laid."),
                L("Gatehouse", "The plant's gatehouse on the south road, the barrier still down."),
                L("Smokestack", "A brick stack with iron rungs up the side. Somebody keeps a rifle bag at the top."),
                L("Crane Cab", "A gantry crane over the yard. From the cab you can see half the basin."),
                L("Chemical Dump", "Rusted drums leaking into the ground. Detectors go mad here."),
                L("Substation", "The plant's fenced substation, the transformers long dead."),
                L("Night Shift Fire", "A tent and a fire east of the main road. The night shift never went home, and somebody keeps the embers alive."),
                L("Pipe Yard Camp", "A tent and a fire between stacks of pipe and rusted frames. The pipes hum when the wind is up."),
                L("Gantry Camp", "A tent and a fire under a collapsed gantry on the west edge of the basin."),
            },
            ["black_valley"] = new List<LandmarkDef>
            {
                L("Road Cut Checkpoint", "A cutting where the road to the Hub runs between two banks: the Raiders keep a toll post here."),   // 2026-11-19: Story 6c anchored it in the map but never listed it, so the toll beat never found it (Tier2Escort.Cut)
                L("Old Mine Works", "The pithead, the headframe and the spoil heaps of the valley's coal mine. The adit into the rim is still open."),
                L("Mine Adit", "The mine's entrance, cut into the north rim, ore rails running into the dark."),
                L("The Ford", "The one place the gulley can be waded, in full view of both banks."),
                L("Rail Bridge Camp", "A camp under the piers of the broken rail bridge. Someone left in a hurry and didn't take everything."),
                L("Radio Repeater", "A repeater mast on the rim, still blinking on a car battery."),
                L("Burnt Tank", "A tank burnt out on the valley floor, its turret thrown ten metres off."),
                L("Hanged Man's Tree", "A dead tree with a rope on it. Carved in the bark: \"what's mine is under the roots\"."),
                L("Overturned Lorry", "A supply lorry on its side by the valley road. Its cargo was taken, but not the driver's box."),
                L("Hunter's Shack", "A plank shack in the pines on the valley's east end."),
                L("The Wreck Line", "Burned-out trucks strung along the valley floor - this zone's main cover."),
                L("Sniper's Lip", "The north ridge overlooking the valley - exposed, but commands the whole route."),
                L("Chokepoint Bridge", "A half-collapsed footbridge, the only crossing over the valley's central gulley."),
                L("Pine Hollow Fire", "A tent and a fire in a hollow of pines north of the Hub road. The ashes are warm more often than not."),
                L("Charcoal Burners' Camp", "A tent and a fire in the east pines, black ground all round where the burners worked."),
                L("Drifters' Fire", "A tent and a fire on the way to the west pass, where drifters wait out the weather."),
                L("Ridge Picket", "A cold picket fire under the south ridge. Spent cases face the pass."),
                L("Sentry Hollow", "A tent and a fire in a hollow below the ridge, close enough to the east pass to run for it."),
            },
            ["scavengers_hub"] = new List<LandmarkDef>
            {
                L("The Bazaar", "Rows of container-stalls selling weapons, armor, consumables, and artifacts - the primary shop location."),
                L("Sentinel Checkpoint", "The guarded gate controlling entry; Sentinels keep the peace inside."),
                L("The Rusty Anchor", "The Hub's bar/inn - the best place for rumor hooks, faction contacts, and job boards."),
                L("Hub Clinic", "A plaster hut with shelves of dressings, a row of cots and a medic who has seen every kind of wound the Zone makes."),
                L("Repair Yard", "A fenced lot where a mechanic-type NPC could be stationed for gear repair/upgrade work."),
                L("Hub Bunkhouse", "Paid bunks behind the bazaar. Sleep here (Z) and wake up patched up."),
                L("Sentinel Barracks", "The Sentinels' quarters by the north wall. They keep the peace in here, and they mean it."),
                L("Sentinel Outpost", "A sandbagged post on the road north of the hub, the Sentinels' first line."),
            },
            ["rail_yards"] = new List<LandmarkDef>
            {
                L("Roundhouse", "The old locomotive maintenance building, now a Contractor staging point."),
                L("Container Stacks", "Rows of stacked freight containers forming a maze of firing lanes."),
                L("Signal Tower", "A tall trackside control tower with sightlines across the whole yard."),
                L("Rail Culvert", "A drainage tunnel beneath the tracks.", hiddenNode: "maintenance_tunnels"),
                L("Freight Platform", "The long concrete loading platform beside the tracks."),
                L("Burned Locomotive", "A diesel locomotive burnt out on the middle track, two flatcars still coupled behind it."),
                L("Loco Depot", "The engine shed in the south-east of the yards. Its pits are deep enough to hide in."),
                L("Yard Water Tower", "A water tower for the engines - a long view over the depot."),
                L("Track Workers' Hut", "A gangers' hut by the far rails, their locker still padlocked."),
                L("Billboard Perch", "A rickety platform behind a billboard frame. A sniper's nest, by the shell casings."),
                L("Switchmen's Fire", "A tent and a fire by the north tracks, where the switchmen waited for trains that stopped coming."),
                L("Brakemen's Camp", "A tent and a fire at the yard's east wall. The brakemen's lantern hooks are still on the posts."),
                L("Shunters' Fire", "A fire between the container lanes and the roundhouse. The ashes are never cold for long."),
                L("Coalers' Camp", "A tent and a fire east of the roundhouse, black dust ground into the earth."),
                L("Yardmaster's Fire", "A fire in the lee of the depot's wall, a yardmaster's chair pulled up to it."),
                L("Tie Pile Fire", "A cold fire among stacked sleepers in the south-east corner. Bones and a snapped rail spike."),
            },
            ["dried_lake"] = new List<LandmarkDef>
            {
                L("Breaker Room", "A concrete shed on the apron's east edge with the Sub-Station's breakers: cut the turrets here."),   // 2026-11-19: anchored by Story 7a but never listed, so "cut the turrets" could not be found (Tier3Story.Breaker)
                L("Stranded Ferry", "The lake ferry, beached on the lakebed when the water went. Its car-deck door hangs open."),
                L("Lakeside Camp", "Holiday cabins and a lodge on the old west shore, the lake a kilometre off now."),
                L("Lifeguard Tower", "The lifeguard's chair on stilts, staring at a beach with no water."),
                L("Old Pier", "A pier running out over cracked mud."),
                L("Water Works", "The settling pools and pump house that once fed the hub. The pools still hold water."),
                L("Downed Helicopter", "A helicopter that came down on the lakebed, its rotor bent into the mud."),
                L("Weather Station", "A fenced weather station, the instruments still turning."),
                L("Dead Surveyor", "A Surveyor in a hazmat suit, dead by his crate. His notes mention a cache."),
                L("Rowboat", "An upturned rowboat on the old shore. Something's under it."),
                L("Roadside Shrine", "A little shrine of stones and plastic flowers by the road south."),
                L("The Flats", "The open dry lakebed itself - almost no cover, easy to be spotted from a distance."),
                L("Sub-Station House", "The main transformer building, partially caved in; Surveyors sometimes camp here to study residual anomalous activity."),
                L("Tower Line", "The row of transmission towers crossing the lakebed - climbable for overwatch."),
                L("Drainage Sump", "A sunken concrete basin at the lake's lowest point.", hiddenNode: "sub_station_depths"),
                L("Salt Pan Fire", "A tent and a fire on a salt crust in the north of the lakebed. The crust crunches like snow."),
                L("Gauge Keepers' Camp", "A tent and a fire on the west shore, a water gauge still planted in the mud with no water to read."),
                L("Cracked Bed Camp", "A tent and a fire on the lakebed's middle ground, in sight of the ferry."),
                L("Causeway Fire", "A cold fire beside the road north. Whoever lit it left with the light."),
                L("Boatmen's Fire", "A fire on the south shore where the boatmen used to wait, an oar propped against a post."),
            },
            ["vanguard_barracks"] = new List<LandmarkDef>
            {
                L("Quartermasters' Camp", "A fire and a stack of ration crates outside the compound's south gate, where the supply carts wait."),
                L("Parade Ground", "The open central yard - now a kill-zone with no cover."),
                L("Barracks Row", "Three long dormitory buildings, good for room-to-room fighting."),
                L("Motor Pool", "A garage of stripped military vehicles - useful cover and a common ambush point."),
                L("Command Post", "A sandbagged bunker at the compound's north end, usually held by whichever faction currently controls the barracks."),
                L("Aid Post", "The barracks aid post: concrete walls, lockers of field dressings, cots for the ones who come back from the Barrier."),
                L("The Barrier", "The Liberators' wall: a bowed arc of concrete on the compound's north side, a steel catwalk behind it and two machine-gun towers in the yard."),   // 2026-11-18: the siege's own place (Tier4Story.BarrierName). It was only an anchor in the map, so the game never spawned it and BeginSiege found nothing
            },
            ["ghost_town"] = new List<LandmarkDef>
            {
                L("Rooftop Fire", "A tent and a fire in a gutted shop on the town's east side, smoke hidden by the broken roof."),
                L("Alley Fire", "A tent and a fire in a back alley south of the school, a mattress dragged out of a flat."),
                L("Town Hall", "The town hall on the square. Its basement stair is round the side, in a concrete hut."),
                L("School", "The town school, two storeys of classrooms with the desks still in rows."),
                L("Flats", "A block of flats on the south edge of town. Every door kicked in."),
                L("Petrol Station", "The town's petrol station, pumps dry, the shop full of broken glass."),
                L("Laundromat", "A laundromat with its machines open. One of them holds more than laundry."),
                L("Pharmacy", "The town pharmacy, picked over - but not by anyone who knew where to look."),
                L("Balcony Perch", "A rooftop perch over the south streets, sandbags on the parapet."),
                L("Playground", "Swings and a climbing frame, rusting in the long grass."),
                L("Bus Stop", "A bus shelter by the school, its timetable still on the wall."),
                L("Old Checkpoint", "The army's checkpoint on the west road out of town, abandoned in the evacuation."),
                L("Main Street", "The town's central row of shopfronts, most looted, some booby-trapped. One has been cleared and re-secured - a squatter runs their trade stall out of the old storeroom in back."),
                L("The Church", "A stone chapel at the town's edge, structurally sound and a common shelter point."),
                L("Row Houses", "A residential block, dense interior cover, easy to get flanked in."),
                L("Town Hall Basement", "Beneath the town hall - a sealed hatch is said to lie here.", hiddenNode: "secret_lab_beta"),
            },
            ["crimson_woods"] = new List<LandmarkDef>
            {
                L("Charcoal Pit Fire", "A tent and a fire beside a charcoal pit gone cold. The woodcutters' axes are still in the stumps."),
                L("Hollow Log Camp", "A tent and a fire in the lee of a hollow trunk, the bark carved with tally marks."),
                L("Poachers' Fire", "A tent and a fire off the north track. Snares hang in the branches, some of them sprung."),
                L("Sunken Road Fire", "A fire where the old road sinks below the roots, just north of the town. Someone keeps it lit."),
                L("Cinder Fire", "A tent and a fire at the east edge of the woods. The ground is black for ten paces round."),
                L("Logger's Rest", "A tent and a fire between the summer camp and the trench line, a two-man saw leaning on a stump."),
                L("Rail Spur Fire", "A cold fire by a rail spur that ends in the trees. Rust and bones."),
                L("Tramway Fire", "A tent and a fire where a tramway once ran south of the compound, the rails long since stripped."),
                L("Sentinel Firebase", "The Sentinels' sandbagged firebase on the road through the woods, their hold against the mutants."),
                L("Old Summer Camp", "A children's summer camp in the red forest: cabins, a mess hall, a pond. Its bomb shelter is still sealed - nearly."),
                L("Boathouse", "The camp boathouse on the pond, canoes rotting on the racks."),
                L("Shelter Hatch", "A concrete hut at the edge of the camp with a hatch down into the bomb shelter."),
                L("Ranger's Watchtower", "A fire lookout over the east woods."),
                L("Ranger Station", "The forest rangers' station, its radio long dead."),
                L("Hunter's Blind", "A hide of cut brush on a game trail."),
                L("Dead Zealot", "An Obelisk zealot, dead under a red tree. His last note points to a cache."),
                L("Forester's Hut", "A forester's hut in the north-west woods, its locker untouched."),
                L("Old Trench", "A trench line from some older war, dug through the forest floor."),
                L("Fallen Pylon", "A power pylon brought down across the clearing."),
                L("The Red Canopy", "The deep forest interior - thick tree cover, short sightlines."),
                L("Obelisk Shrine", "A crude stone marker erected by Obelisk zealots deep in the woods; treated as sacred ground by that faction."),
                L("Deadfall Clearing", "A wide clearing choked with fallen, petrified-looking trees - a common mutant nesting ground."),
                L("Sinkhole Grove", "A cluster of exposed roots and a collapsed sinkhole.", hiddenNode: "deep_caverns"),
            },
            ["quarry_basin"] = new List<LandmarkDef>
            {
                L("North Rim", "The north edge of the Quarry Basin, looking up the switchback road to the bunker."),
                L("Beachcombers' Fire", "A fire on the sand south of the dry dock, with a heap of salvage sorted by weight."),
                L("Drillers' Camp", "A tent and a fire south-west of the pit, a drill bit as tall as a man lying in the gravel."),
                L("Blasters' Camp", "A tent and a fire east of the blast shack, far enough from it to feel safe."),
                L("Spoil Heap Fire", "A cold fire at the foot of the spoil heaps. The pit's waste has buried half of it."),
                L("Truckers' Fire", "A tent and a fire beside a quarry road, a dump truck on its side behind it."),
                L("Mining Camp", "The Contractors' mining camp on the west rim: offices, workshops, fuel and floodlights. Their base in the north."),
                L("Equipment Shed", "Containers of mining gear, the Contractors' stores."),
                L("Overturned Excavator", "A giant excavator on its side at the rim, tracks in the air."),
                L("Sandbag Nest", "A sandbagged nest covering the road down to the quarry."),
                L("Generator Shed", "A tin shed with a dead generator and a padlocked toolbox."),
                L("Sinkhole", "A fresh collapse in the rim gravel. Don't stand too close."),
                L("The Terraces", "The stepped quarry walls, offering tiered elevated positions all the way down. A repurposed shipping container bolted to one upper terrace serves as a Contractor equipment shed."),
                L("Pit Floor", "The flooded bottom - anomaly activity concentrated here; approach with a Detector."),
                L("Crane Rig", "A massive derelict excavator crane spanning part of the pit - climbable and unstable."),
                L("Blast Shack", "An old explosives storage shed at the quarry's rim.", hiddenNode: "underground_labyrinth"),
            },
            ["ship_graveyard"] = new List<LandmarkDef>
            {
                L("Caulkers' Camp", "A tent and a fire between the hulks, a bucket of pitch gone hard beside it."),
                L("Tide Line Fire", "A tent and a fire on the sand behind Captain's Row, nets spread on the ribs of a boat."),
                L("Flooded Slipway", "A rusted hatch at the foot of the old slipway, welded shut from below - or so it looks."),   // Batch 88
                L("Fish Cannery", "The cannery on the old waterfront, its lines rusted solid."),
                L("Dry Dock", "A ship still sits in the drained dry dock, propped on blocks. Ramps lead down to the dock floor."),
                L("Dock Pump House", "A steel door in the dock wall, into the pump tunnels that drained it."),
                L("Lighthouse", "The lighthouse over a sea that isn't there any more. A long view, and a long climb."),
                L("Beached Lifeboat", "A ship's lifeboat on the sand, its emergency locker still shut."),
                L("Dead Diver", "A diver in an old dive suit, dead on dry land."),
                L("Buoy Pile", "Rusted buoys heaped where the tide line was."),
                L("Hermit's Shack", "A shack of driftwood and sheet steel on the north edge, a hermit's stash inside."),
                L("Anchor Chains", "Anchor chains as thick as a man's leg, running off into the sand."),
                L("The Hulks", "The largest beached freighters - climbable, with interior compartments to clear."),
                L("Rust Flat", "The open ground between wrecks - exposed but fast to cross."),
                L("Captain's Row", "A cluster of smaller wrecked vessels favored by Wanderer squatters. One hull's intact cargo hold has been converted into shared storage."),
            },
            ["antenna_grid"] = new List<LandmarkDef>
            {
                L("Winch Gang Camp", "A tent and a fire by a mast with its winch cable cut. The gang left in a hurry."),
                L("Dish Keepers' Camp", "A tent and a fire under the northern masts, a dish on the ground facing nowhere."),
                L("Cable Layers' Fire", "A fire on the east side of the field where the cable runs ended. Drums of wire, half unrolled."),
                L("Substation Fire", "A tent and a fire by the transformer field's fence, humming faintly."),
                L("Insulators' Camp", "A tent and a fire between the relay station and the pit, ceramic insulators stacked like plates."),
                L("Control Bunker", "The array's control bunker, half buried, its consoles still warm."),
                L("Bunker Apron", "The concrete in front of the bunker's shuttered main door. A machine gun covers the corridor behind it."),
                L("Hangar Door", "A blast-rated steel door in the bunker's side wall."),
                L("Hangar", "The bunker's hangar: crates stencilled GARRISON SUPPLY."),
                L("Control Hall", "The bunker's control hall. The array hums so loud it shakes dust from the ceiling."),
                L("Console", "The array's console. A shield projector covers its casing."),
                L("Lower Switchback", "The first sandbagged bend of the road up to the bunker."),
                L("Second Bend", "The second bend. A drainage ditch runs beside it."),
                L("Drainage Ditch", "A ditch under the second bend. Nobody watches a ditch."),
                L("Upper Switchback", "The last bend before the bunker apron, held by the Obelisk."),
                L("Transformer Field", "Rows of transformers humming in a fenced field. Hair stands up in here."),
                L("Fuel Depot", "Fuel tanks in two rows on the south-east edge. Don't shoot near them."),
                L("Mast Perch", "A climbing platform halfway up a mast, with a rifleman's bag tied to it."),
                L("Bone Circle", "A ring of stones round a pile of bones. The Obelisk were here."),
                L("Radio Van", "A broadcast van with its mast still raised, driver gone."),
                L("Generator Hut", "A concrete hut by the fuel depot with a locker of spares."),
                L("The Array", "The central cluster of tall antenna masts - climbable, dangerous in a storm."),
                L("Relay Station", "A squat concrete building at the array's center - Obelisk's forward outpost."),
                L("Dead Broadcast Van", "An abandoned mobile broadcast unit, sunk into the mud at the field's edge.", hiddenNode: "secret_lab_gamma"),
            },
            ["abandoned_city"] = new List<LandmarkDef>
            {
                L("Streetcar Camp", "A tent and a fire in the lee of a streetcar on its side, the rails torn up round it."),
                L("Laundry Line Fire", "A tent and a fire under a laundry line still strung across the street, the washing long since rotted away."),
                L("Hydrant Fire", "A tent and a fire beside a hydrant someone has been drinking from. The water runs a faint colour."),
                L("Tollbooth Fire", "A tent and a fire in the lee of a toll booth at the city's south-east gate, a bell on a string for a warning."),
                L("Department Store", "Four floors of a department store, gutted, every floor a firefight waiting to happen."),
                L("Police Station", "The city police station. The armoury's been emptied - the cells haven't."),
                L("Parking Garage", "A concrete parking garage, dark and echoing, cars still in their bays."),
                L("Cinema", "The cinema on the plaza, the last film's poster still up."),
                L("Tram Depot", "The tram depot, two trams left on the rails."),
                L("Burned Tram", "A tram burnt out in the street, a good wall to hide behind."),
                L("Clock Tower", "A clock tower over the north streets with a sniper's bag at the top."),
                L("Dead Scout", "A Garrison scout, dead in a doorway. His notes mark a cache."),
                L("Cart Barricade", "Shopping carts and rubbish chained across a street."),
                L("Evacuation Buses", "Two buses that never left, their doors still open."),
                L("Kiosk", "A newspaper kiosk with a strongbox under the counter."),
                L("Highrise Row", "A line of partially collapsed towers - multi-story interiors, extreme verticality."),
                L("Central Plaza", "A wide open square dominated by a dead fountain - brutal in a firefight, no cover in the middle."),
                L("Subway Entrance", "A caved-in metro stairwell at the plaza's edge - the marked route down.", hiddenNode: "underground_bunker"),
                L("Garrison Barricade", "A fortified street barricade marking the edge of Garrison-held territory. A sandbagged storeroom built into the anchoring building holds the line's supplies."),
            },
            ["outskirts"] = new List<LandmarkDef>
            {
                L("Survey Tower", "A steel lookout the Surveyors raised over the dead land. The ladder is still good and the view is long."),
                L("Pilgrims' Shrine", "A ring of standing stones round a bone-strewn floor, worn smooth by knees. Obelisk pilgrims come here before the crater."),
                L("Dead Convoy", "A line of buses and trucks that drove out toward The Wound and never turned round. Their cargo is scattered along the road."),
                L("Relic Hunters' Lodge", "A tin shack where the relic hunters sleep between trips to the crater. Their finds hang in nets from the rafters."),
                L("Seed Silo", "A concrete silo on the dead land's edge, its hatch cut open from outside. Something has made it a nest."),
                L("Glass Field", "A stretch of ground fused to green glass, bones frozen in it. It rings under your boots."),
                L("Pilgrims' Fire", "A tent and a fire at the edge of the dead land, a ring of small stones laid out by someone on their knees."),
                L("Surveyors' Camp", "A tent and a fire south of the crater, a theodolite on its tripod still pointing at The Wound."),
                L("Salt Fire", "A cold fire ringed with salt that has gone grey. Whoever lit it did not stay."),
                L("Gleaners' Camp", "A tent and a fire near the standing stones, sacks of sorted relics tied shut and left behind."),
                L("Relic Cache", "Someone's hoard of relics from the crater, hidden under a wreck."),
                L("Petrified Tree", "A tree turned to grey stone, every leaf intact."),
                L("Obelisk Wall", "A wall daubed with the Obelisk's sign, facing the crater."),
                L("Lost Expedition", "The tents of an expedition that walked to the crater and didn't walk back."),
                L("Standing Stones", "Grey stones in a ring nobody remembers putting up. Compasses spin here."),
                L("The Crater Rim", "The outer edge - already anomaly-dense; approach with a Detector or don't approach at all."),
                L("The Wound", "The crater's center, where reality visibly bends - a narrative centerpiece, not a place to linger."),
                L("Scattered Relics", "Debris and equipment from expeditions that didn't make it back, littering the approach."),
            },
            ["hospital"] = new List<LandmarkDef>
            {
                L("Sapper's Fire", "A tent and a fire between the trenches and the south wall, a tunnelling spade planted in the spoil."),
                L("Stretcher Camp", "A tent and a fire where stretchers lie in a row on the ground, the bearers' straps still on the poles."),
                L("Trench Mess Fire", "A fire and a pot behind the trench line, the stew skinned over with ash."),
                L("Bell Ringers' Camp", "A tent and a fire east of the road, within sound of the bell. Someone keeps cotton wool in their ears."),
                L("Siege Ward Hospital", "The hospital the ward was named for, its wards turned into strongpoints."),
                L("Garrison Armory", "A steel-doored ward room where Garrison keeps its guns and medicine. Barred while they hold the base."),   // Batch 87
                L("Morgue Stair", "A concrete hut beside the hospital with stairs down to the morgue."),
                L("Mortar Pit", "A Garrison mortar pit behind the trenches, the tube still aimed at the hospital."),
                L("Ward Bridge", "A plank-and-girder crossing in the wall's gap. A Garrison patrol uses it to reach the city."),
                L("Ward Gate", "The hospital's front yard gate, sandbagged, the Trenches behind it."),
                L("Ambulance Gate", "A side gate by the ambulances, wide enough for a stretcher."),
                L("Admissions Hall", "The ward block's reception: a desk turned into a barricade and a Garrison rifle line behind it."),
                L("Gallery Door", "A heavy door at the end of a quiet gallery. Behind the glass, machines hum."),
                L("Portal Room", "A ring of machines and a shimmer in the air that should not be there."),
                L("Service Door", "A steel door in the hospital's north wall, no sign on it. Beyond it a stair, and a freight cage."),
                L("Freight Lift Top", "A freight cage over a black shaft. The lever is clean; somebody oils it."),
                L("Ambulances", "Three ambulances burnt out in a row."),
                L("The Trenches", "Dug-in fighting positions crisscrossing the ward - the primary firefight terrain."),
                L("Bell Tower", "A shattered church tower still standing - prime sniper vantage over the whole ward."),
                L("Field Hospital Ruins", "A collapsed aid station - grim atmosphere, occasional salvage."),
                L("Catacomb Stair", "A stone stairwell beneath the bell tower's crypt.", hiddenNode: "siege_catacombs"),
            },
            ["reactor_core"] = new List<LandmarkDef>
            {
                L("Obelisk Gatehouse", "The plant's gate yard, sandbagged by Obelisk. Everyone who comes in from the Siege Ward is seen here first."),
                L("Decontamination Wing", "Shower stalls and a sealed hatch north of the gate yard, the tiles stained a colour no soap would shift."),
                L("Fuel Rod Gallery", "A long gallery above the hall, racks of spent rods still glowing in their channels."),
                L("Turbine Hall", "A hall of dead turbines on the way to the Gate, each the size of a house. Sound carries."),
                L("Obelisk Barracks", "The faithful's bunkhouse above the turbine hall. Sleeping mats, a shrine, and a duty roster that has not been kept."),
                L("Coolant Sump", "The second run of cooling tunnels, flooded to the shin. Something else uses these tunnels too."),
                L("Containment Hall", "The vast central chamber housing the ruptured reactor core itself - visibly wrong, heavily irradiated."),
                L("Control Room", "An elevated control gallery overlooking the containment hall - Obelisk's command point."),
                L("Cooling Tunnels", "A maze of maintenance tunnels beneath the facility - tight corridors, easy to get surrounded in."),
                L("The Last Gate", "The blast door sealing the facility's innermost chamber - the narrative endgame location."),
                L("Calm Arena", "A laboratory hall under a huge opening in its roof. Scorch marks and old blood on the floor: somebody was taught to fight here."),
                L("Giant Door", "A tall opening in the hall's top wall, black inside. Something large has been looking out of it for a very long time."),
                L("Gun West", "A belt-fed machine gun on a floor mount, pointed down the west corridor."),
                L("Gun East", "A belt-fed machine gun on a floor mount, pointed down the east corridor."),
                L("Horde West", "The cave at the end of the west corridor. Grates in the floor, and a smell."),
                L("Horde East", "The cave at the end of the east corridor. Grates in the floor, and a smell."),
                L("Freight Lift Bottom", "The cage's landing, green fog pooling at the floor. The way back up is a rope and a prayer."),
                L("Airlock", "A cooling-tunnel airlock, one door open. Something thin is strung across the sill."),
                L("Gas Bend", "The long way round the airlock: a pipe run that smells of rotten eggs."),
            },

            // ---- Hidden sub-nodes ----
            ["secret_cave"] = new List<LandmarkDef>
            {
                L("Stash Nook", "A dry alcove with old crates - the usual loot payoff for finding this node."),
                L("Dark Niche West", "A black niche off the dug tunnel, the floor scuffed by something that waits there."),
                L("Dark Niche South", "A dark hollow under the crawl, too small to stand up in and too quiet."),
                L("Dark Niche East", "A narrow pocket off the gallery tunnel. It smells wrong."),
                L("Mutant Den", "A trampled chamber north of the gallery, bones in the dust. Something big sleeps light here."),
                L("Cave Mouth", "The entrance chamber, still lit by daylight from outside."),
                // 2026-12-08 (the redo, ArtSource/plans/secret_cave_v2.py): the rest of the cave's named places
                L("Pool Chamber", "A wide pool of black runoff, knee-deep at its edges. The stream runs out of it toward the culvert."),
                L("Smugglers' Camp", "A lamplit camp with cots, crates and a rusted stove. Whoever kept it left in a hurry."),
                L("Maw Hollow", "A wet slot between the pool and the camp. Something has been dragging bones through it."),
                L("Drip Gallery", "Rock columns and drip pools. A red light glows across it from the far side."),
                L("Seep Hollow", "A flooded crawl, black water to the waist. Nothing can be seen under the surface."),
                L("Survey Post", "A Garrison camp with a red beacon, survey gear and a body with a key. It was the last place anyone wrote anything down."),
                L("Spring", "The source pool at the top of the cave, cold and still. Something has been feeding here."),
                L("Spring Gallery", "The head of the stream. An iron wheel stands on the weir, rusted to its spindle."),
            },
            // the map overhaul: Tier 1 dungeons (TierDungeons.cs)
            ["testing_ground"] = new List<LandmarkDef>   // the menu's dev range (TestingGround.cs; the names are its constants)
            {
                L("Armory Crate", "Every weapon, suit and supply in the Zone, free for the taking. E to open."),
                L("Spawner Terminal", "Puts any faction at any rank, or any mutant, on the range. E to use."),
                L("Spawn Pad", "Where the terminal sends what you ask for."),
            },
            ["chapel_crypt"] = new List<LandmarkDef>
            {
                L("Crypt Stair", "Stone steps down from the chapel. The air smells of wet earth and something worse."),
                L("Ossuary", "Niches stacked with old bones. Some of them were moved recently."),
                L("Sealed Vault", "The founders' vault at the heart of the crypt, behind a slab with a carved dial."),
                L("Charnel Room", "Bones sorted by size into bays along the walls."),
                L("Coffin Store", "Plain coffins stacked to the roof. One lid has been nailed from the inside."),
                L("Bishop's Crypt", "A side crypt behind an iron gate, the bishop's slab in the middle."),
                L("Founders' Tomb", "Two founders laid out side by side behind the vault."),
                L("Priest's Cell", "A cot, a desk and a footlocker. The priest never left."),
                L("Sacristy", "Vestments folded on shelves, a burial register with pages missing."),
            },
            ["pumping_basement"] = new List<LandmarkDef>
            {
                L("Basement Stair", "Concrete stairs down from the pump room, the bottom steps under black water."),
                L("Pump Hall", "The great pumps stand in a flooded hall. Pipes groan when the marsh water rises."),
                L("Control Room", "The station's control room, desks and lockers above the waterline."),
                L("Valve Gallery", "A long gallery of valve wheels and dead gauges, a cabinet of spares at the far end."),
                L("Outfall", "The drainage outfall at the end of the channel, grey daylight in the grating."),
                L("Sump", "The wet well at the bottom of the west leg, a blue lever on its wall."),
                L("Motor Room", "Stripped motors on a grate floor, windings cut out for copper."),
                L("Settling Tanks", "Black water in the tanks. Something is circling."),
                L("Screen House", "Bar screens choked with reeds, and the outfall pump panel."),
            },
            ["flooded_bunker"] = new List<LandmarkDef>
            {
                L("Blast Door", "The bunker's entrance from the marsh, behind the door the key opened."),
                L("Barracks", "Rows of rusted bunks and lockers. Whoever lived here left in a hurry."),
                L("Armory", "The bunker's armory. Most racks are empty - most."),
                L("Command Room", "Maps on the walls, a radio set, water to the knees."),
                L("Generator Room", "A diesel generator drowned to the axle, its switch panel dead."),
                L("Upper Hatch", "Rungs going down into wet dark, and a set of bars across the passage below."),
                L("Officers' Quarters", "The CO's cabin. A family photo with the water line across it."),
                L("Infirmary", "Six beds, one with a notebook on it."),
                L("Main Stair", "The stair down through the divider; wet prints lead up it."),
                L("Comms Room", "Dead radios, a hanging headset and a lever with an amber knob."),
            },
            ["storm_drain"] = new List<LandmarkDef>
            {
                L("Drain Mouth", "The way out: grey daylight at the end of the pipe."),
                L("East Feed", "A narrow side pipe, ankle deep in silt."),
                L("West Feed", "A side pipe that once fed the drain from the substation."),
                L("Mutant Den", "The collection chamber under the substation. Something enormous has been sleeping here."),
            },
            ["smugglers_tunnel"] = new List<LandmarkDef>
            {
                L("Hatch Ladder", "The ladder down from the depot's loading office."),
                L("Smugglers' Den", "A dug-out room shored with planks, where the crews sit out the patrols."),
                L("Cache Room", "The smugglers' store at the end of the tunnel. They don't like visitors in here."),
                L("Guard Post", "A sandbagged post at the bend, built to meet whoever came down the tunnel the wrong way."),
                L("Tally Wall", "The tunnel's dead end, a desk and a wall of scratches: whoever counts the goods counts them here."),
                L("Den Doorway", "The planked leg opens here on the Den's warm light."),
            },
            ["taken_tunnels"] = new List<LandmarkDef>
            {
                L("Hatch Ladder", "The ladder up from the Garrison's dig under the Loading Dock."),
                L("Lab Door", "A steel door in the corridor wall, an electronic lock beside it."),
                L("Broken Wall", "The corridor's east wall has burst outward. Behind the rubble a tunnel runs down into the dark, and warm air breathes out of it."),
                L("Nest", "Where the corridor ends. The air is warm and smells of meat."),
                L("Gaunt Arena", "The cavern past the nest, opened out into a ring of broken pillars: whatever screams in the dark stands here."),   // 2026-11-19: Tier 3 beat 4 (STORY_GAUNT_LAB.md)
                L("Arena North Mouth", "A narrow tunnel running off north from the cavern. Something has worn the floor smooth."),
                L("Arena South Mouth", "A narrow tunnel running off south from the cavern. Something has worn the floor smooth."),
                L("Gaunt Dais", "A pocket at the cavern's far end. The bones are arranged."),
                L("Loading Bay", "Behind the lab door: a short concrete corridor and a freight bay, crates stencilled with a Garrison mark."),
                L("Freight Lift", "A freight lift at the bay's end, its gate chained open. It goes down."),
            },
            ["abandoned_cathedral"] = new List<LandmarkDef>   // 2026-11-20: the Choir mission
            {
                L("Cathedral Doors", "The great doors, hanging open on one hinge. The city is a grey rectangle behind you."),
                L("Bell Rope", "A thick rope hanging from the belfry into the crossing, its end worn bare by hands. Above it, in the dark, something heavy waits."),
                L("Altar", "A stone altar at the head of the nave, brown with old stains. Candle stubs, a cracked cross."),
                L("West Door", "The west transept door. It was barred from inside once; the bar is on the floor."),
                L("East Door", "The east transept door, swollen in its frame."),
                L("Sacristy", "A small vestry off the apse: a cupboard of vestments, a locked cashbox, a rifle on the table."),
                L("Crypt Niche", "A side chapel gone to a den: bones in the corners, scratch marks up the wall."),
                L("Roost", "A chapel in the east aisle. Something has been sleeping here."),
                L("Window 1", "A tall window, its glass long gone."), L("Window 2", "A tall window, its glass long gone."), L("Window 3", "A tall window, its glass long gone."), L("Window 4", "A tall window, its glass long gone."),
                L("Window 5", "A tall window, its glass long gone."), L("Window 6", "A tall window, its glass long gone."), L("Window 7", "A tall window, its glass long gone."), L("Window 8", "A tall window, its glass long gone."),
            },
            ["loading_annex"] = new List<LandmarkDef>
            {
                L("Freight Lift", "The freight lift up to the tunnels, its gate chained open."),
                L("Intake Desk", "A steel desk and a ledger, the pages stuck together."),
                L("Cell Block", "A central aisle between six cells. Four doors stand open."),
                L("Handler's Office", "A plain office with a locked cabinet, a swivel chair, and a coat on a hook."),
                L("Control Room", "A bank of consoles round an old transmitter, still warm."),
                L("Vault", "A small vault behind a keypad door."),
            },
            ["crusher_pit"] = new List<LandmarkDef>
            {
                L("Pit Ladder", "The rungs down from Crusher Row, slick with oil."),
                L("Ram Hall", "The long pit where the crushers' hydraulic rams stand, half in black water."),
                L("Oil Sump", "The pit's sump: oil, water and whatever fell in."),
                L("Foreman's Cage", "A mesh cage where the foreman kept the logbooks and his locker."),
                L("Pay Vault", "The strongroom where the crews' wages were kept, behind a blast door that lost its power years ago."),
                L("Adit", "A drift cut out through the rock, daylight at the far end. A way out, not a way in."),
                L("Weigh Station", "A booth where loads were weighed and paid, ledgers and a cash drawer left behind."),
                L("Control Booth", "The ram controls behind a window wall: levers, gauges, a chair on its side."),
                L("Spillway", "The pit's outflow, a machine room with the breaker panel on its wall."),
            },
            ["valley_mine"] = new List<LandmarkDef>
            {
                L("Adit", "The mine's mouth. Daylight reaches in about ten metres."),
                L("Main Gallery", "The timbered main gallery, the ore rails running its length."),
                L("Flooded Drift", "A side drift the water took. Something swims in it."),
                L("Miners' Rest", "The miners' break room at the head of the gallery, lockers and a strongbox."),
                // 2026-12-08 (the brief valley_mine.md): the rest of the comb
                L("Shaft Bottom", "The bottom of the man-shaft. A cage lies crashed on its roof, its gate sprung."),
                L("Ore Chute", "A hopper gallery where the ore came down. The fall across its west end is shut."),
                L("Old Stope", "A timbered room cut into the rock. Props hold up a roof that is still sound."),
                L("Tool Drift", "An empty tool store, the racks stripped. A note is pinned to the door."),
                L("Powder Magazine", "A blasting store behind a keypad door at the north end of the west back drift."),
                L("Winding House", "The engine house at the north end of the east back drift. A breaker board hangs on the wall."),
            },
            ["stranded_ferry"] = new List<LandmarkDef>
            {
                L("Ferry Ramp", "The ramp up from the dried lake bed onto the car deck."),
                L("Car Deck", "The ferry's car deck, the last cars still chained down. A deck plate at the west end has rusted through."),
                L("Passenger Lounge", "Rows of seats and a bar, dust on everything."),
                L("Engine Room", "The ferry's engines in a bilge of black lake water."),
                L("Captain's Bridge", "The bridge, its windows looking out over a lake that isn't there."),
                // 2026-12-08 (the brief stranded_ferry.md): the rest of the three decks
                L("Forward Lobby", "The upper deck's bow landing. A keypad door in the north wall shows the bridge."),
                L("Aft Lobby", "A stair landing at the stern end of the upper deck. An iron gate shuts the way aft."),
                L("Galley", "A galley, the ovens cold. Through a wooden door to the west, the cold store."),
                L("Cold Store", "A cold room behind the galley, the frost gone off the racks long ago. Something has been sleeping here."),
                L("Purser's Cabin", "The purser's cabin off the cabin row. A ticket punch hangs off the locker."),
                L("Chain Locker", "A rusted hole in the bow block, a chain pooled in it, down to the crew deck."),
                L("Steering Gear", "The rudder machinery at the stern, the drain panel on the bulkhead."),
                L("Crew Mess", "Long tables under the red lamps, the water line on the walls above them."),
                L("Crew Quarters", "Bunks and lockers. The bosun's bunk has blood on it."),
            },
            ["camp_shelter"] = new List<LandmarkDef>
            {
                L("Shelter Stair", "The stairs down from the camp, to a blast door that didn't quite close."),
                L("Dormitory", "Bunks for the children, beds made, shoes paired underneath, drawings taped above every one."),
                L("Generator Room", "The shelter's diesel set, run dry. A sign says CRANK BY HAND."),
                L("Mess", "Long tables, a hundred cups in rows, paper chains still on the wall."),
                L("Filter Room", "The air filters: three drums as tall as a man, a hand crank for when the power fails."),
                L("Ration Store", "Ration racks, half empty, tins stamped with the shelter's number."),
                L("Radio Room", "A dead set, a headset on a hook, a last message pinned up and a lever with a blue knob."),
                L("Map Room", "The camp map with the evacuation routes in bright ink."),
                L("Shelter Command", "The command post at the back of the shelter. On the wall, the evacuation list, every name ticked."),
            },
            ["drydock_tunnels"] = new List<LandmarkDef>
            {
                L("Pump House Stair", "Steel stairs down from the dock wall, slick with old seawater."),
                L("Pump Gallery", "The dock's pumps in a long gallery. South, through an iron gate, lamps still burn."),
                L("Sluice Chamber", "The heart of the grid: four sluice wheels, a control desk, lamps on the dock's battery."),
                L("Fitters' Store", "The ship-fitters' store, tools and parts, a hook above the bench."),
                L("West Valve Chamber", "A junction of valves and pipes, tide marks to the ceiling. A lever with an amber knob."),
                L("East Valve Chamber", "A junction with a wheel snapped off its spindle."),
                L("Tide Gauge Room", "The gauge is stuck at FLOOD. A lever with a blue knob."),
                L("Silt Trap", "Silt to the knee at the end of the bottom culvert. Something big sleeps in it."),
            },
            ["hospital_morgue"] = new List<LandmarkDef>
            {
                L("Morgue Landing", "The stairs end at a tiled landing. It's cold down here, colder than it should be."),
                L("Autopsy Theatre", "A hall with steel tables under dead lamps, and a door at its foot that leads back to the corridor."),
                L("Chase Corridor", "A long corridor east, past the locked door, with gurneys and chairs shoved against the walls."),
                L("Anteroom West", "A desk and a bench, a bag on the floor."), L("Anteroom East", "A cabinet, a bag on the floor."),
                L("Cold Storage West", "Steel drawers along the wall."), L("Cold Storage Middle", "A gurney with a sheet over it."), L("Cold Storage East", "A bag hangs from the ceiling rail."),
                L("Dissection West", "A table with straps."), L("Dissection Middle", "A table with a lamp over it."), L("Dissection East", "A cabinet of instruments."),
                L("Washroom", "Four stalls, a row of basins and a bath, tiles and a drain."),
                L("Records Cage", "The register room, behind a red shutter: desks, files, and a safe."),
                L("Boiler Wing", "The plant at the corridor's west end: tanks, an engine, a boiler switch and a red lever."),
            },
            ["secret_lab_alpha"] = new List<LandmarkDef>
            {
                L("Reception Airlock", "The sealed entry chamber - control panel long dead, hatch forced open."),
                L("Sample Storage", "Shelves of ruined specimen containers - unsettling but low threat."),
            },
            ["sub_station_depths"] = new List<LandmarkDef>
            {
                L("Flooded Corridor", "Ankle-to-knee-deep water throughout - difficult terrain."),
                L("Transformer Vault", "The lowest chamber - heart of the old power system."),
            },
            ["sub_station_depths_3"] = new List<LandmarkDef>   // the eel's lair, the Sump (2026-11-04)
            {
                L("The Bottom", "The station's lowest sump, under the last of the water. Whatever the eel was guarding is down here."),
            },
            ["maintenance_tunnels"] = new List<LandmarkDef>
            {
                L("Access Hatch", "The hatch down from the rail culvert, rungs slick with rust."),
                L("Signal Box", "A lever frame with one lamp still lit. A lever with an amber knob."),
                L("Foreman's Locker", "A locker room at the line's west end, the foreman's locker at the back."),
                L("Pump House", "The drainage pumps inside the railway triangle, a spares cabinet on the wall."),
                L("Substation", "Transformers behind mesh, a breaker panel with one fuse clip empty."),
                L("Collapsed Section", "A cave-in off the line, rubble to the knees. Something is buried under it."),
                L("Tool Crib", "Track tools hung by outline, three outlines empty."),
                L("Surface Depot", "The engine shed at the line's end: a rail trolley on the inspection pit, a strongbox."),
            },
            ["secret_lab_beta"] = new List<LandmarkDef>
            {
                L("Entry Lift", "The lift down from the town hall's basement, its cage wedged open."),
                L("Reception", "A front desk under dead lamps: a card door one side, a door with no power the other."),
                L("Archive Room", "Intact filing and old terminals - good Intelligence-check flavor."),
                L("Isolation Ward", "A row of sealed cells - deeply unsettling, worth investigating carefully."),
                L("Guard Room", "Bunks and a locker by the lift hall, a duty board with every name crossed out."),
                L("Clean Room", "A glass-walled sample room, scorched, its cabinet door hanging."),
                L("Cold Lab", "Frost-furred benches and a humming cold store."),
                L("Isolation Cell 3", "The last cell, drag marks leading in and none out."),
                L("Cracked Wall", "Plaster that sounds hollow. Something was walled up behind it."),   // 2026-12-07: Boss 1's two marks (Boss.CrackedWall / Boss.VisorMark) were in the floor plan but not here, so no landmark was ever placed and the Visor never lay down
                L("The Black Visor", "A body in black armour at the end of a corridor nobody was meant to find, a hatchet in its back."),
            },
            ["deep_caverns"] = new List<LandmarkDef>
            {
                L("Surface Shaft", "The sinkhole's shaft, daylight a coin overhead."),
                L("Root Hall", "A wide chamber choked with hanging roots - poor sightlines."),
                L("Climbers' Camp", "A tent gone to rags, a cold stove, a crate of gear."),
                L("Old Dam", "A wall of mortared stone across the cave stream, its sluice gate shut."),
                L("Crystal Pool", "The sealed grotto in the island's heart, a pool with a faint anomalous glow."),
                L("Crystal Island", "The one light in the cave: an island of crystal in the middle of the lake."),
                L("Winch Grotto", "The dam's cable winch, a blue-knobbed lever, bones round its base."),
                L("Echo Gallery", "A long hall between two fingers where every step comes back twice."),
                L("Shore Shelf", "A dead-end shelf on the east shore."),
            },
            ["underground_labyrinth"] = new List<LandmarkDef>
            {
                L("The Fork", "The labyrinth's main branching point - three routes diverging."),
                L("Cave-In Chamber", "A partially collapsed hall - unstable footing. A rockfall fills the passage south."),
                L("Gallery Tunnel", "A rough tunnel, wide enough to drive a digger down, that ends at a squared-off pit. The walls are scored with teeth marks."),
                L("Grinder's Gallery", "The workings end in a vast squared-off pit, ringed with burrows too wide for a man. The floor is thick with bones and hard hats."),
            },
            ["lattice_foundry"] = new List<LandmarkDef>   // Batch 88; Batch 91: the test level
            {
                L("Foundry Lift", "A freight lift down from the slipway, its cage bent open."),
                L("Decon Lock", "Two steel chambers with shower heads in the ceiling. Both doors still seal."),
                L("Records Office", "Filing cabinets and a dead terminal. Somebody burned papers in a bin."),
                L("Observation Room", "Thick glass over the firing range, scorched from the far side."),
                L("Firing Range", "A long test lane, its concrete blocks pitted by something that wasn't a bullet."),
                L("Service Stair", "A steel stair down to the synthesis level."),
            },
            ["lattice_foundry_lower"] = new List<LandmarkDef>   // Batch 91: the synthesis level
            {
                L("Service Stair", "A steel stair up to the test level."),
                L("Cell Synthesizer", "A humming machine of coils and glass that eats artifacts and presses rail cells."),
                L("Coil Hall", "A round hall of copper coils, warm as a living thing."),
                L("Crew Quarters", "Bunks and lockers; someone still lives down here."),
                L("Foreman's Office", "A desk, a cot, and a wall of schematics for a rifle that fires light."),
                L("Plant Room", "Pumps and pipes that keep the hall cold."),
                L("Pattern Shop", "Patterns for a coil nobody ordered, stacked to the rafters."),
                L("Bus Room", "The bus switch for the hall, one fuse slot empty."),
                L("Reject Pit", "Failed synthesis, still warm."),
            },
            ["secret_lab_gamma"] = new List<LandmarkDef>
            {
                L("Entry Lift", "The lift down from the broadcast van's hatch."),
                L("Atrium", "A two-storey lobby round the lift core: a taped-over map, the security arm north, the plant south, a card door east."),
                L("Security Office", "A duty desk and a wall of monitors, a locker with a badge on a lanyard."),
                L("Specimen Holding", "Three holding tanks, their glass smashed outward, a wet trail leading east."),
                L("Cooling Plant", "Tanks and pipes that still drip, a pump stopped mid-stroke."),
                L("Lab 3", "Blood across the tiles and an observation window cracked from inside."),
                L("Signal Room", "Banks of dead equipment still faintly humming."),
                L("Sealed Vault", "A reinforced door - the node's main loot payoff."),
            },
            ["underground_bunker"] = new List<LandmarkDef>
            {
                L("Blast Door Foyer", "The entry chamber below the caved-in metro stair. Ahead, the BLAST door's twin lamps."),
                L("Bunker Barracks", "Bunks and lockers for the watch. The beds are still made."),
                L("Air Handling", "Fan housings and filter drums, the fans still turning, a spares box bolted under them."),
                L("Reactor A", "Reactor A, one fuse short on its output switch."),
                L("Reactor B", "Reactor B, the coolant wheel white with frost."),
                L("Bunker Armory", "Racks signed out the night the city fell. Not everything was taken."),
                L("Infirmary", "Six beds. A shape lies strapped to the last one."),
                L("Blast Lobby", "A wide lobby under two lamps, scorch marks round the doors where someone tried to cut in."),
                L("Command Centre", "A situation room round the wall map of the city, a safe under the duty officer's desk."),
            },
            ["siege_catacombs"] = new List<LandmarkDef>
            {
                L("Catacomb Stair", "The stair down from the bell tower's crypt."),
                L("Ossuary", "The lit crossing of four long galleries, skull walls and pillared aisles. The one place in the catacombs with light."),
                L("Sealed Crypt", "The deepest chamber, off the commander's office - worth a stat check to open the lid."),
                L("West Chamber", "A family chapel off the west gallery, pews and a plaque."),
                L("Sappers' Camp", "The sappers' last post at the east tip: cots, sandbags, a tool crate."),
                L("Bishop's Niche", "The longest burial niche in the north gallery."),
                L("Charnel Turn", "Where the dug Bone Gallery turns east, bones packed to the ceiling."),
                L("North Chamber", "The sexton's records room and the commander's office: a lectern, a map table, the burial roll."),
                L("Tomb of the Commander", "A long hall with the commander's effigy on its slab and two guard alcoves."),
                L("Commander's Guard East", "The east guard alcove of the tomb."),
                L("Commander's Guard West", "The west guard alcove of the tomb."),
            },
        };

        // 2027-01-02: the new Perimeter layout reuses Tier 1's places (the ones that stay on it)
        static LandmarkDatabase()
        {
            var names = new HashSet<string> { "Checkpoint Gate", "Watchtower 3", "Rust Culvert", "Old Farmstead", "Old Cemetery", "Chapel Crypt", "Roadside Station", "Army Field Camp", "Crashed Car", "Bus Stop", "Transformer Yard", "Lone Grave", "Collapsed Footbridge", "Sniper Nest", "Burnt-Out Carrier", "Trappers' Camp", "The Bonfire Camp", "Yefim's Footlocker", "Bunkhouse", "Medic's House", "The Smoking Barrel", "Repair Bench", "Job Board", "The Cutting", "Blind Curve", "Overwatch Ridge", "Rail Depot", "Loading Office", "Water Tower", "Signal Box", "Derailed Wagon", "Dead Scavenger's Camp", "Old Well", "Logging Camp", "Hunter's Hide", "Radio Mast" };
            var list = new List<LandmarkDef>();
            foreach (var z in new[] { "perimeter", "bonfire_village", "smugglers_run" }) foreach (var d in ByZone[z]) if (names.Contains(d.Name))
                list.Add(d.Name == "Rust Culvert" ? L("Rust Culvert", "A drainage tunnel running under the perimeter road.") : d);
            list.Add(L("Storm Drain", "The substation's outfall: a concrete pipe a man can walk into, its grate torn off."));
            list.Add(L("Secret Cave", "A black cleft in a crag, wide enough for a person. Cold air comes out of it."));
            ByZone["perimeter_test"] = list;

            // map 2 on trial reuses the Basin's and the Valley's places (the side camps are cut)
            var two = new HashSet<string> { "Silo Row", "Central Plant", "Loading Dock", "Workers' Flats", "Gatehouse", "Smokestack", "Crane Cab", "Chemical Dump", "Substation", "Night Shift Fire", "Road Cut Checkpoint", "Old Mine Works", "Mine Adit", "The Ford", "Rail Bridge Camp", "Radio Repeater", "Burnt Tank", "Hanged Man's Tree", "Overturned Lorry", "Hunter's Shack", "The Wreck Line", "Sniper's Lip", "Chokepoint Bridge", "Ridge Picket", "Sentry Hollow" };
            var valley = new List<LandmarkDef>();
            foreach (var z in new[] { "industrial_basin", "black_valley" }) foreach (var d in ByZone[z]) if (two.Contains(d.Name)) valley.Add(d);
            valley.Add(L("Boiler Room", "The plant's boiler room. A round hatch is set in the floor between the tanks."));
            ByZone["valley_basin_test"] = valley;

            // map 3 on trial reuses the Hub's and the Rail-Yards' places (four side camps are cut)
            var three = new HashSet<string> { "The Bazaar", "Sentinel Checkpoint", "The Rusty Anchor", "Hub Clinic", "Repair Yard", "Hub Bunkhouse", "Sentinel Barracks", "Sentinel Outpost", "Roundhouse", "Loco Depot", "Container Stacks", "Signal Tower", "Rail Culvert", "Freight Platform", "Burned Locomotive", "Yard Water Tower", "Track Workers' Hut", "Switchmen's Fire", "Brakemen's Camp", "Coalers' Camp" };
            var hub = new List<LandmarkDef>();
            foreach (var z in new[] { "scavengers_hub", "rail_yards" }) foreach (var d in ByZone[z]) if (three.Contains(d.Name)) hub.Add(d);
            hub.Add(L("Goods Shed", "Where freight was weighed before it went up the line."));
            hub.Add(L("Coal Stage", "Black heaps where the engines were fed."));
            ByZone["hub_rail_test"] = hub;
            ByZone["barracks_test"] = ByZone["vanguard_barracks"];
        }

        public static List<LandmarkDef> ForZone(string zoneId) =>
            ByZone.TryGetValue(zoneId, out var list) ? list : new List<LandmarkDef>();
    }
}
