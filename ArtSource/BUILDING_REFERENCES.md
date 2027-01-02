# References for places (read before building a market, bar, house, barracks...)

Yan, 2026-11-25: "search for references before building stuff like the bazaar and bar, right now they do not look very natural". Rule (also in CLAUDE.md): **before laying out a new kind of place, search for references, write the principles here, then build from them.** Web search returns text only (no images); if Yan has images he likes, he can drop them in `ArtSource/refs/` and they take priority.

## What the first search found (2026-11-25; thin, so treat as starting points)
- **Bazaar / souk:** looks chaotic but follows trade clustering (like goods together; Ottoman bazaars had passages given to one craft); narrow alleys with small stalls on both sides, shaded by a patchwork of awnings; grows organically in modules, never redrawn. A post-apocalyptic market reads as a labyrinth of makeshift stalls, scrap heaps and bright tarps. Fallout 4's Nuka-Town market is walked as a loop from the entrance: livestock pen, weapon and general stalls, workbenches. Sources: wikipedia Bazaar/Suq, historyrise.com Ottoman marketplaces, connollycove.com, fables.gg post-apocalyptic world entries, gamerguides.com Fallout 4 Nuka-Town market.
- **Bar / pub:** about 3 ft (one tile) clear behind the counter for staff; about 2 ft of counter per seated customer; the counter and stools along one wall, booths or small tables along the opposite wall, round four-chair tables on the open floor; short logical paths between bar and seating; a back-of-house (kitchen/store) behind the bar. Sources: pos.toasttab.com bar floor plans, restaurant.eatapp.co, dimensions.com bar, critical-hits.com "architect DM".
- **Natural dressing:** "chaos with logic" - clusters with a reason (a stool by a stove, crates by a stall), uneven spacing, empty space kept on purpose; avoid grids and mirrored halves (Dishonored 2 level designer, 80.lv; gamedesignskills.com environmental storytelling).

## Rules we take from it
1. **Cluster by function, with a reason**: arms next to armour, medical alone, the black market tucked in a corner behind crates; the bar's kegs behind the counter, the stove with armchairs at the cold end.
2. **Goods and mess round every stall**: crates, sacks, barrels, a stool for the seller, a notice board on the wall; keep the queue space in front open.
3. **Counter = L or island with a staff aisle one tile wide**, shelves and kegs behind it, stools pulled out unevenly on the customer side.
4. **Furniture goes on walls or in groups, never single props floating in the middle**; tables in 2-3 with different spacing; space for a pool table to be played (about one tile clear round it).
5. **No mirrored or evenly stepped rows**; vary gaps (2-3-1), offset neighbouring stalls by a row.
6. Props cannot rotate yet (one south-facing sprite each): keep shelves and counters visually backed by something, and use the sprites' fronts toward the open floor.

## Place 1: Perimeter start area (2026-11-26): roadside station, farmstead, army field camp, checkpoint
Sources (text searches, thin): pos.toasttab.com / plan7architect.com / partstown.com gas-station and convenience-store design; britannica.com "farm building", core.ac.uk "Arranging the Buildings in the Farmstead", resilience.org "anatomy of a homestead landscape"; horizonstructures.com / equisearch.com barn layouts; chestofbooks.com camp layout, FM 3-19.40, a company camp SOP.
- **Roadside station:** pump islands out front under a canopy, parallel to the road with a way in and a way out; the shop door faces the pumps; sales floor with shelves in a loop and the cold drinks at the far side, the register by the door with a view of the whole floor; behind it a stock room and a toilet; a small garage bay or workbench at the end for the cheap repairs rural stations did.
- **Farmstead:** the farmyard is the centre, buildings face it (U or rectangle); the house sits apart, toward the road, with a yard or garden; the barn downwind of the house, silos at the end of the barn, a water source and a woodpile near the house; a tractor or cart parked in the open, haybales and a trough near the barn.
- **Barn:** a central aisle with stalls facing each other across it, a hayloft overhead (hay stored away from the stalls), a tack room across from the stalls, a workbench and tool wall, feed bins; a cowshed is a row of stalls along both long walls with troughs.
- **Field camp:** tents or huts in rows with even gaps and guy-line room, the command tent near the road with space to park, the field kitchen and mess apart from the sleeping huts, the latrine downhill and about 30 m from the kitchen but not far from the beds, a motor pool, sandbag walls and guard posts on the perimeter with a patrol lane inside.
- **Checkpoint:** a barrier across the road, a guard booth beside it (desk, stove, radio, bunk), a second shelter or sandbag nest on the far side, jersey barriers making the lane a zig-zag, a lamp and a sign.

## Lesson from place 1 (Yan, 2026-11-26: "it doesn't look like a gas station at all, the walls, the tiles, the furniture placement")
The first pass used layout principles only (loop aisle, register by the door, back room) and the game's default dark mossy plaster, grey slab floor and generic shelves: nothing said "gas station". The text searches never give pictures, so before building a kind of place, **write its visual identity down first and make every item real**: (1) the silhouette (gas station: a low flat-roofed box with a glass front and a big flat CANOPY over the pumps, a tall price sign by the road); (2) the signature props (pumps in a row on an island, canopy, price sign, drinks coolers on the back wall, ice chest outside, snack rack, counter by the door); (3) the materials (pale painted stucco with a coloured fascia band, shop-front glass, white floor tile, grey concrete forecourt); (4) what would be missing if you took the building away (the canopy and pumps still say "gas station"). New wall/floor/props are made for it if the game has none. Gas station sources: thc.texas.gov "Field Guide to Gas Stations in Texas" (box with canopy, pumps on separate islands, large glass, signage), archdaily "Evolution of Gas Stations", scottsdaleaz.gov gas station design guidelines, nrsplus / gilbarco c-store layouts (coolers along the back wall, gondolas perpendicular to them, register near the door).

## Place 2: Fishing Village (2026-11-26)
Sources (text): wikipedia "Fishing village" and "Stilt house/Palafito", concellofisterra.com Fisterra planning document, atlasobscura "Funaya of Ine" and "Hastings net huts", marcachile.cl palafitos of Chiloe, ferrovial stilt houses.
- Siting: around a small sheltered harbour with a safe way to land fish and tie boats; narrow lanes run parallel to the shore, crossed by paths down to the water.
- Houses: small, with room for gear, wood on piles at the water's edge (palafitos); the boat house keeps boats on the ground floor and nets on the loft above (funaya); net shops / net huts stand near the water.
- Work areas: drying racks and a smokehouse near the water, a cleaning table and crates at the jetty root, traps and floats stacked by the sheds.
- Visual identity (checklist): silhouette = low grey plank houses along a shoreline with jetties and boats; props = rowboat, fish drying rack, net on posts, crab pots, fish crates and tub, cleaning table, barrels; materials = sea-bleached grey driftwood boards with a tarred black foot, dark plank floors; the marsh keeps it damp and muted (the toxic water stays, nothing bright).

## Place 3: Scrapyard (2026-11-26)
Sources (text, thin): wikipedia "Wrecking yard", recyclingtoday "The lay of the land", ISRI scrap articles, model-railroad scrapyard threads, NATSO truck stop floor layout, toasttab diner floor plans.
- Yard: an office/shack by the entrance, a crusher, cars stacked in rows, scrap sorted by kind, a workshop for the yard's own equipment, a guard dog or two by the gate, a cutting/welding spot.
- Truck stop: the diner is for solo drivers at night (a counter with stools, booths on the windows, a kitchen run behind), separate car and truck lanes, direct walk from the lot to the door, a repair garage and diesel pumps.
- Visual identity: scrap = rust-orange and blue-grey junk, corrugated metal, tyres, oil drums, forge and anvil; the Scrap King's throne is junk (car seats, steering wheel, hubcaps); the diner reuses the stucco-and-red-band look with a lit DINER sign on a pole.

## Place 5: Ghost Town (2026-11-26)
No new search this round (the Church uses the cathedral's own props; the petrol station and pharmacy follow the "Lesson from place 1" checklist). Visual identity: a church = nave, a central aisle, rows of pews, an altar with candelabra, a font by the door, confessionals on a side wall; a council hall = a dais with desks at one end and rows of benches facing it, notice boards and bookshelves; a pharmacy = medicine cabinets and shelves behind a counter by the door; the petrol station is the roadside station again (stucco box, coolers, pumps under a canopy, price sign).

## Place: department store (2026-11-27)
Search found little on floor plans (retail design history, beauty counters by the entrance on the ground floor, Retail Dive / Glossy). What we took: a storefront of big display windows with a hanging sign and glass double doors; cosmetics-style display counters in rows near the front; paying counters (checkouts) by the entrance; customer service desk; mannequins by the windows; fitting rooms; at the back, away from customers: stock room with a loading door, office, staff room and tiled restrooms. One floor only (Yan: "we'll leave it at one floor"; escalators and lift removed).
Fitting rooms (searched 2026-11-28; sources: accessibility rule 521 CMR 33, fitsmallbusiness.com fitting-room design tips, coohom changing-room guides): a row of single-person cubicles side by side along a wall, each about 20-35 sq ft, closed by a curtain or louvre door facing the shop floor, a hook and a bench inside, and a mirror outside the cubicles (offset so it is not seen from the doorway) with a bench to wait on. The earlier walled block with side doors read as "doors to nowhere" because the front wall hid the cubicles' interior; now they are curtained booth props in a row.

## Lightning rods / power poles (2026-11-30, the eel deck; Yan: "more like a lightning rod, something long and slim and maybe pointy")
Principles from the references (Franklin rod / air terminal, historic and substation practice):
- An air terminal is a **slim, tall, pointed metal rod** (copper, bronze, aluminium or steel), the tip often brass; blunt-tipped modern ones exist, but the readable silhouette is a needle.
- It stands on a **stand/plinth** bolted to the structure, in historic rods with a **glass or porcelain ball/insulator** section; substations use **ribbed porcelain insulator stacks** (wider discs on a thin core).
- A thick **down-conductor** (copper or aluminium cable, not painted) runs from the foot to a **ground plate or rod**; usually more than one.
- Height beats width: it must read as the tallest thing on the deck.
Built from these: `ArtSource/world/make_lightning_rod.py` (hand-drawn, 0 credits, writes `settle_pl/raw_pole.png`): concrete plinth with bolts, steel collar, aged-copper ground cable, a long slim steel mast with clamp rings, a ribbed porcelain insulator, a thinner steel terminal with a brass ferrule and a long brass needle. The old Pixel Lab capacitor-bank pole is replaced (it is in git history).
Sources: https://en.wikipedia.org/wiki/Franklin_rod , https://www.designingbuildings.co.uk/wiki/Lightning_rod , https://www.proficad.com/help/lp/lightning/lightning.htm , https://www.nps.gov/orgs/1739/upload/preservation-brief-50-lightning-protection.pdf , https://edisontechcenter.org/LightningSuppression.html

## Place: a tunnel dug to a hidden lab (2026-12-28, the Blender version of "Taken")
Text searches, thin: DTIC report ADA146814 (blast doors are set in reinforced concrete cast round a frame), declassified CIA imagery report 1675137 (concrete-framed adit doors, small personnel doors), US 30 CFR 75.522-1 (mine lighting: lamps in glass enclosures, cable on insulators or armoured).
- A door in rock has a concrete collar cast from one rock face to the other, a steel frame, a threshold; reader, status lamp and conduit are on the collar. No brick.
- Every pool of light has a lamp: caged bulkhead lamps on the wall, one cable stapled from lamp to lamp, going into the concrete at the door.
- The corridor is held up: steel ribs on the face between the lamps, timber cribs where the plan has props.
- Loose things stand on something: precast blocks on sleepers; portable floodlights on their own generator.

## The Medic's House, Bonfire Village (2026-12-28, for the Blender version)
Sources: general knowledge plus the handoff's list; the text search gave nothing on the furniture and no photo could be opened, so if Yan has pictures they take priority.
- A village medical post run by one person: whitewash over plaster or brick, oil paint to shoulder height (it can be scrubbed), wooden casements with a half curtain and a pot plant, a step and a small plate over the door.
- Inside: one working wall (glass-fronted cabinet, files, supply chest, sink, fridge), a few beds on the other side, the middle kept clear. Small floor tiles or painted boards.
- Every item says what it is for: bottles behind glass, a tap over the basin, sheets on the beds. A cross is white on olive or green on white.
- What the game shows: the plan's floor (`k`) is white kitchen tile and today's render does draw it.

## Furniture set (2026-12-29, Blender version)
Sources: general knowledge; one text search (barracks furniture) gave nothing on shapes or sizes. Yan's own pictures would take priority.
- Two worlds of furniture in the Zone: what the army and the institutes left (painted steel, stencilled boxes, iron tube beds) and what people nailed together since (planks, crates, a door for a table top, corrugated tin).
- Scale: 16 map px = one tile = a man of 1.8 m. Seats 5-7 px high, tables 8, a bar 11, lockers 20. A bed is 17-18 long.
- Each piece shows its use at game size: a glowing fire door, a coat in the open locker, a vise on the bench, crosses on the map.
- Rules carried over from the Medic's House: one soft shadow, cloth without straight folds, nothing red or high in contrast on large surfaces.

## Bonfire Village in Blender (2026-12-29): log houses, sheet-metal shacks, a palisade
Two text searches, no picture opened; the izba details (carved window heads, crossed log ends, shake and board roofs) are general knowledge, not from a source. Yan's own pictures would take priority.
- Log walls are logs laid flat, locked together at the corners by notches, with moss packed in the joints to keep the weather out. So: courses, green-brown joints, sawn log ends at the corners; the wall's top is a log too.
- A palisade is small or middling trunks upright with no gap between, usually sharpened; rails lashed across them. Trunks differ in thickness, and heights are uneven where people built it themselves.
- What people patch with is what they have: a tin sheet, planks, a door. One patch here and there, not on every stretch.
- A roof hangs over its walls. A door in a side wall is then out of sight, so it gets a lean-to, a step and a lamp.
Sources: https://en.wikipedia.org/wiki/Palisade , https://en.wikipedia.org/wiki/Stockade , https://www.nps.gov/parkhistory/online_books/fova/hsr/hsr1-1a.htm , https://www.designingbuildings.co.uk/wiki/Log_construction , https://riksantikvaren.no/content/uploads/2024/06/Infoark_logbuildings.pdf

## Place: a flooded pump hall (2026-12-31, the eel's arena, Depths level 3; plan `ArtSource/plans/depths_v3_3.py`)
From two searches (engineering guides for pumping stations; read as search summaries, not page by page; nothing found on old Soviet halls):
- A wet pit is one open basin: water comes in through big pipes in a wall, the pumps stand drowned in it, people stay above on platforms and stairs.
- Railings and grating belong on every platform and stair that crews use; grating where a floor gets wet, plate elsewhere.
- A trash rack stands before the pumps; dirt settles on the bottom. A gantry crane over the pit lifts pumps out.
What we take: outfall pipes in a high wall straight over the water, a row of drowned pumps, a fallen crane, a rack at the drain, a control booth looking down into the pit, one walkway in, at a corner.
Sources: https://www.txdot.gov/manuals/des/hyd/chapter-11--pump-stations/section-2--pump-station-components/overview-of-components.html , https://www.epa.gov/sites/production/files/2016-01/documents/pump-station-drawings.pdf , https://portal.ct.gov/-/media/dot/documents/ddrainage/123pdf.pdf

## Place: a hospital morgue (2027-01-01, the rest of `hospital_morgue`; kit `ArtSource/blender/rooms/ward.py`)
From two searches, read as search summaries (health building guides, photo collections of closed morgues):
- Bodies are kept in banks of steel cabinets with doors stacked two or three high, trays on rollers; the floor in front stays clear to pull a tray out. Or a walk-in cold room with racks.
- The dissection room lies beside the cold store: fixed tables, washbasins, floor drains, an apron on a hook, a board on the wall; water stains on the floor.
- What we add from the game: trolleys wear the corridor's walls and floor, so a bump rail and a worn track.
Not found: old wall and floor finishes in words; those follow the Autopsy Theatre (glazed tiles, painted line, plaster).
Sources: https://services.dha.gov.ae/tahpi-app/HealthFacilityGuidelines/Guidelines/FileContent/Preview/DHAHFG/DHA_part_b_mortuary_unit , https://www.mymortuarycooler.com/blogs/mortuary-equipment-planning-guides/hospital-morgue-design-guide , https://weburbanist.com/2012/06/04/morbid-abandonments-14-deserted-morgues-mortuaries/

## Place: an old indoor substation (2027-01-01, Sub-Station Depths levels 1 to 3 above the arena; kit `ArtSource/blender/rooms/depths.py`)
From two searches, read as search summaries; neither found a description of an old switchgear hall, its cable trenches, a wall diagram or a water gauge. Those come from general knowledge and from what the map already had.
- An indoor substation is split into rooms by job: control room, metering and protection, the main bars. Old halls with open, air-insulated gear are much bigger than new ones.
- Parts for old gear are no longer made; people had them copied from retired pieces. So: cubicles that differ, one robbed, one burnt.
- An underground reservoir is brick with a cement lining and has a narrow walkway round its edge, steep stairs only for the crew.
What we take: cubicles in rows with copper bars on porcelain over them, plates over cable trenches that lead to every row, the station drawn on the control room's wall with the desks facing it, the arena's brick and concrete.
Sources: https://www.slideshare.net/slideshow/substation-topicdocx/263751157 , https://library.e.abb.com/public/4a1cc745c9cb8dbbc1257427002d7723/34-38%201M813_ENG72dpi.pdf , https://www.tdworld.com/substations/article/21127752/super-substation-design-and-build , https://www.smithsonianmag.com/smart-news/houston-opens-its-huge-underground-cathedral-visitors-180959204/ , https://apps.environment.nsw.gov.au/dpcheritageapp/ViewHeritageItemDetails.aspx?ID=5062281

## Houses and yards seen from above, as built on 2027-01-02
- A wall shows its front only where it faces south; its top everywhere else. The top is plain and dull so that the front and the roof carry the building.
- Two-storey walls (plaster, concrete, old brick) are 40 px high with an upper row of windows in a rhythm of every second tile, broken now and then; huts are 28 with none.
- One house, one material; damage has a place (a worn patch, a boarded window, a pipe), not a pattern on every tile.
- Forest edges: trees closer and darker, single trees and bushes in front of them; paths fray, paved ground ends in slabs.

## Road, stream, railway cutting (2027-01-02, for the new open maps)
Read as search summaries, not whole pages. Nothing was found on plants in an abandoned road, on culvert headwalls or on a crest's overhang: those are general knowledge.
- A road breaks from its edge inwards, where the shoulder does not hold it: pieces break off there first, in small sharp-sided blocks. Without traffic it cracks in big blocks all over, from cold and age. Water gets in and lifts more.
- A stream cuts the outside of a bend (steep, undercut, clods falling in) and lays gravel and mud on the inside. Roots hold a bank, so a grown bank is steeper than a bare one.
- A cutting: ballast, then a strip beside it where water stands (the cess), then the slope: blocky rock low down, soil and plants above, a ditch behind the crest.
What we take: no edge of a road, bank or cutting is a strip of even width; what is broken lies next to where it broke off; the two banks of a stream are never alike; the cutting is steep towards the road and runs out gently behind.
Sources: https://www.txdot.gov/manuals/mnt/ope/pavement/routine_pavement_maintenance/flexible_pavement_distress_maintenance_.html , https://en.wikipedia.org/wiki/Crocodile_cracking , https://www.networkrail.co.uk/running-the-railway/looking-after-the-railway/earthworks-cutting-slopes-and-embankments , https://www.fs.usda.gov/biology/nsaec/fishxing/publications/PDFs/AOP_PDFs/Chapter5.pdf , https://en.wikipedia.org/wiki/Bank_erosion

## Signature places of maps 3 to 9 (2027-01-02, previews in `blender/places/`; written from general knowledge of such places, no web search done)
- **Roundhouse:** stalls fan round a turntable, one track per stall, the pit has a ring rail and the bridge carries the track; doors toward the pit, windows in the outer wall, one chimney a stall.
- **Rail yard:** tracks run parallel and join by switches; a raised signal box with windows all round beside them; a water tower on legs with a swinging spout.
- **Container yard:** rows with lanes for a crane between them, stacked two or three high, a gantry on rails astride the rows.
- **Market and bar hub:** one way in past a gate and towers, a fire in the middle, stalls facing the way, the bar the biggest building with a sign.
- **Barrier wall:** bowed toward the threat, buttressed, a single gate between two towers, trench, sandbags and steel hedgehogs in front.
- **Barracks:** long blocks in a row with even windows, a parade ground with a flag before them; a motor pool has open sheds, a fuel point and a fence.
- **Forest camp:** cabins in rows with porches, a bigger mess hall, a fire ring, a pond with a jetty and boathouse.
- **School, petrol station:** school in wings with rows of even windows and a yard; pumps on islands under a canopy, shop behind, price sign by the road.
- **Quarry:** stepped benches down to water, one haul ramp, a crane or derrick on the rim, the camp back from the edge.
- **Antenna station:** masts held by guy wires, dishes on posts, a flat control building, fenced with one gate.
- **Cathedral square:** front with door and rose window between two towers, steps, a fountain in the open, benches, tram rails along the edge.
- **Dry dock:** a sunken walled basin with stepped end, the hull on keel blocks, a crane on the side.
## Heavy industry and the gorge (2027-01-02, for Black Valley + Industrial Basin; from general knowledge of such places, no new search)
- **Works wall:** cast panels between posts, all one height, a few cracked or fallen with their bars showing; wire on top. The gate is the only wide gap: two heavy pillars, a leaf that slides, a hut beside it for the man who opened it.
- **Power plant:** parts in the order the coal goes: heap, covered belt climbing to the tallest block (boilers), long low hall with tall windows (turbines), ducts out the back to the stack. The stack stands apart on its own foot and tapers; bands near the top, a caged ladder.
- **Silos** stand in a row joined at the top by one gallery; the belt's leg comes up at one end. **Gantry crane:** two legs on their own rails either side of the siding, a beam across, the cab hangs under it.
- **Settling ponds:** concrete rim a step high, walkway to the middle, scum against the side the wind blows to. They lie below the works, before the water goes back to the river. **Substation:** gravel, portals in a line, one transformer a bay, everything behind a fence.
- **Bridges over a gorge:** the road's stands on piers from the bottom; the railway's is a steel truss from rock to rock, and when it goes it goes at the joints: one span down, its end still hanging from the bearing.
- **Mine mouth:** a portal of timber or concrete set into a cut rock face, sized to a wagon, rails out of it, spoil to one side where it was tipped.
