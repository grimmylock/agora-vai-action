# Can you tell what a room is for? (2026-12-30)

Yan: "In many maps you can't tell what a room is for, and props are scattered without logic." This is the list, nothing was changed for it.
Looked at: offline renders of every map (roofs off, room names overlaid), all 70 building plans, and the 251 buildings the game finds on the six open maps. Judged by eye, by one pair of eyes.
**Reads:** yes = you know it without a label; half = the furniture fits but it could be three other rooms; no = you can't tell.

## Why it happens
1. **`Furnish.Apply` (Furnish.cs) scrambles plans.** The last pass over every map swaps lab benches, desks, machines and lockers for other pieces by a hash, and drags desks, consoles, machines, lockers, cabinets and armchairs from the middle of a room to a wall within 9 tiles. A server row or a bank of consoles facing a window can't survive it. It is most of the "big square with furniture round the edges".
2. **The look `machine` is a lucky dip:** lathe, drill, press, saw, pump... one of many by position. Four "generators" come out as a drill, a saw and two lathes.
3. **Cables and pipes are stickers.** `cables` and `floorpipe` are floor decals put down one by one. Nothing checks that they touch anything.
4. **One box fits all.** The furnished dungeons (2026-12-09) are named and checked, but nearly every room is 12 x 7, with its pieces in one row on the north wall and an empty floor.
5. **Access to furniture is no longer the problem.** The plan of 2026-12-09 was carried out: 15 dungeons and the ferry use the same pieces as the buildings (`TierDungeons.DressOf`). Not on it: Secret Lab Alpha, the Lattice Foundry's upper level, Sub-Station Depths (4 maps), the Loading Annex, Valley Mine, the upper floors.

## Worst first
| # | Map | Rooms that read | What is wrong |
|-|-|-|-|
| 1 | Secret Lab Alpha (T2, story, boss) | 1 of 11 | see below. **Rebuilt 2026-12-30: 22 declared rooms (`plans/secret_lab_alpha_v2.py`); what follows is the old one** |
| 2 | (rebuilt 2026-12-31) The Reactor Core (T7, the finale) | 0 of 11 | halls of 40 x 25 tiles with nothing of their purpose in them |
| 3 | (rebuilt 2026-12-31) The Lattice Foundry, upper (T5) | 1 of 12 | bare rooms, one of them called a Firing Range |
| 4 | (rebuilt 2026-12-31) Sub-Station Depths, main level and Lower Cistern (T3) | 2 of 15 | machine tools in a switching station, loose cables, five rooms with no name at all |
| 5 | The Loading Annex (T4) | 3 of 7 | offices and vault are the same lockers; cables end nowhere |
| 6 | Secret Lab Beta, Secret Lab Gamma (T4, T5) | about half | right furniture, same box, all on the north wall |
| 7 | Lattice Foundry, Synthesis Level; Underground Bunker (T5, T6) | about half | the same |
| 8 | Valley Mine (T2) | 5 of 10 | rusty cars stand in for mine carts; Miners' Rest is a hall of lockers |
| 9 | About 20 carved buildings on the open maps | 0 | bare shells |

## Dungeons, room by room
**Secret Lab Alpha.** Labs west (jars, benches): half, a school lab. Room north of it (four odd machines): no. Vat room: no while the vat is off screen; twelve cable stickers in two heaps, wired to nothing; crates and desks in a ring. Archive (lockers and cold cabinets in rows): no, reads as a changing room or servers. Reception Airlock: no, two terminals and a barrel. Corridor: yes. Atrium: no, a hall with four blocks. Security: no, lockers again. Canteen: no, twelve lab terminals (the hash turned the tables into computers). Generator hall: no, centrifuges and lathes. Maintenance corridor: no, desks. Sample Storage: half, shelves of jars, but also desks and lockers.
**The Reactor Core.** Decontamination Wing, Fuel Rod Gallery, Turbine Hall, Obelisk Barracks, Containment Hall, Cooling Tunnels, Coolant Sump, Control Room, Gatehouse, East Gate, arena: all no. A turbine hall without a turbine, a fuel gallery without rods, a barracks with one crate. The Control Room is a strip of wooden floor.
**Lattice Foundry, upper.** Foundry Lift: half. Decon Lock: no (blood, no showers). Records Office: no (one computer, no files). Observation Room: no. Firing Range: no (rubble and blocks, no lanes or targets). Service Stair: half. Six unnamed rooms: no.
**Sub-Station Depths.** Switch hall: no (lathes and presses among filing cabinets, four loose cables). Dispatch / lockers: half. Battery room: no. Pump room: no. Basin: yes (flooded). Transformer Vault: half. Cable gallery: half, cables on the floor but not from or to anything. Transformer yard NE: half. *Cistern:* yes (catwalks over water). *Lower Cistern:* tank hall yes, long lab half, five side rooms no. *Sump:* yes (the arena), its three north rooms no.
**Loading Annex.** Freight Lift: half. Intake Desk: yes. Cell Block: yes. Control Room: half, consoles, but two broken pillars and two loose cables in the middle. Handler's Office: no. Vault: no. Corridors: yes.
**Secret Lab Beta.** Yes: Galley, Washroom and stalls, Staff Canteen, Isolation Ward, Generator Hall, Reception. Half: Guard Room, Lab A, Lab B (twins), Clean Room, Sample Store, Sample Cooler, Cold Lab (three alike), Records Office, Archive Room, Director's Office (three alike), Nurses Station, Staff Quarters, Fuel Store, the Visor's Cell. No: three Isolation Cells, one bed in 8 x 8.
**Secret Lab Gamma.** Yes: Signal Room, Staff Mess, washrooms, Atrium, Cooling Plant. Half: Labs 1, 2 and 3 (triplets), Sample Prep, Cold Store, Specimen Holding (rusty tanks), Archive, Security Office, Generator Hall, Workshop, Guard Barracks, Staff Quarters, Laundry. No: Armory (no weapons), Sealed Vault.
**Lattice Foundry, Synthesis Level.** Yes: Crew Galley, Mess, Quarters, showers. Half: Pattern Shop, Foreman's Office, Tool Crib, Plant Room, Coolant Pumps, Bus Room, Transformer Bay, Coil Feed Room, Cell Store. No: Switch Gallery, Stair Landing, Reject Pit, Coil Hall outside the fight (four small machines on one wall).
**Underground Bunker.** Yes: Mess, Galley, washrooms, Infirmary, Map Room, Command Centre. Half: Barracks, Comms, CO's Office, Officers' Quarters, Ration Stores, Air Handling. No: Reactor A and B (an engine block and a tank), Armory, Cipher Room, Foyer.
**Flooded Bunker.** Yes: Mess, Galley, washroom, Infirmary, Generator Room, Comms, Command Room. Half: Barracks, Storeroom, Armory, Decon Lock, Pump Closet, Lower Store, Officers' Quarters, Records. No: Duty Room, Upper Hatch.
**Camp Shelter.** Yes: Galley, Mess, dormitories, washrooms, Generator, Filter Room, Shelter Command. Half: Map Room and Radio Room (twins), Warden's Office, Officers' Bunks, Ration Store, Decon Lock.
**Pumping Station Basement.** Yes: Pump Hall, Settling Tanks, Outfall, Staff Room, Basement Stair, washroom. Half: Valve Gallery, Sump, Control Room, Workshop, Screen House, East Store. No: Motor Room, Chem Room.
**Maintenance Tunnels.** Yes: tunnels, Platelayers' Hut, Pump House, washroom. Half: Signal Box, Substation, Tool Crib, Surface Depot, Foreman's Locker, Access Hatch. No: Lamp Room, Collapsed Section (nothing collapsed).
**Crusher Pit.** Yes: Ram Hall, Crew Room, Oil Sump, Scrap Bins, washroom. Half: Foreman's Cage, Control Booth, Weigh Station (no scale), Baling Store, Spillway. No: Pay Vault.
**Dry Dock Tunnels.** Yes: Fitters' Mess, washroom, Pump Gallery, channels. Half: Dockmaster's Office, Sluice Chamber, three valve chambers (alike), Fitters' Store, Pump Panel Room, Tide Gauge Room, Silt Trap. No: Workmen's Niche.
**Hospital Morgue.** Yes: Cold Storage x3, Dissection x3, Chapel, Landing, Washroom, Boiler Wing, Locker Room, Laundry, Porters' Lobby, Autopsy Theatre. Half: Anterooms, Records Cage, Mortuary Office, Cleaning Store, Crematorium Control, Body Store. No: Crematorium Hall (no furnace to see).
**Stranded Ferry.** Yes: almost all; it was redone room by room. Half: Aft Lobby, Forward Lobby, Engine Room (small engines in a big room), Steering Gear.
**Chapel Crypt, Siege Catacombs.** Yes: chapels, ossuaries, Sappers' Camp, tombs. No: steel lab tables stand in for coffins and sarcophagi in 16 niches and vaults.
**Smugglers' Tunnel, Secret Cave, Deep Caverns, Hatch Tunnels, Abandoned Cathedral, Underground Labyrinth.** Yes, as places. Deep Caverns: piles of brick and planks in a natural lake make no sense; the "Crystal Pool" has no crystal.
**Valley Mine.** Yes: Main Gallery, tunnels, Flooded Drift, Shaft Bottom. Half: Powder Magazine, Winding House (no winding gear). No: Miners' Rest, Tool Drift, Ore Chute, Old Stope (crates).
**Upper floors.** Farmhouse: half. School: half (classrooms with two desks). Flats 2 and 3: no (a cabinet and a desk in each flat, no bed, no kitchen).

## Buildings on the open maps
**From a plan (70 plans): fine, leave them.** Homes, cabins, bars, clinics, barracks, station, diner, department store, church, garages all read. Weak ones: Morgue (two map tables and lockers, no body in sight), Shipyard (two rows of crates where a hull should lie), Warehouse S (crates at random), Bell Tower (no bell), Parking Garage (no cars).
**Carved, no plan: bare rooms, no.** Scrapyard 73,25 / 87,153 / 87,166. Barracks 225,44 / 126,231. Perimeter 55,130 / 94,112 / 145,78 Logging Camp hall, the Chapel 45,242, Pumping Station 241,184 and Pump Room 255,186 (no pumps). Hub 13,181 and the **Loco Depot** 229,225 (three wooden rooms, no rail, no engine). Quarry 39,179 / 96,45 / 22,92 (the big dock shed) / Control Hall 155,125 / Captain's Row 88,101, the generator houses (one crate each). City: Seed Silo 71,201. (x,y of the top left corner.)
**The Central Plant** (Scrapyard): half. 80 machine tools in rows, but no line that makes anything.

## Not checked
- Farmhouse, School and Flats ground floors on the open maps (seen only upstairs); cottages smaller than 5 x 4 tiles; about 40 roofed blocks that are solid and can't be entered.
- Anything the game adds while running: the vats and props of boss fights, containers, corpses, story people. Unity itself. How a room reads by flashlight alone.
