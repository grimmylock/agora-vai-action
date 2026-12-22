# Dungeon variety (2026-12-08, Yan: "full pass on dungeon variety, search for references")

## References used
- Jennell Jaquays' maps, as broken down by The Alexandrian ("Jaquaying the Dungeon"): loops, several entrances (midpoint entry), secret/unusual paths, shortcuts that skip rooms, minor elevation shifts, sub-levels. https://thealexandrian.net/wordpress/13085/roleplaying-games/jaquaying-the-dungeon
- Sly Flourish, "A Simpler Checklist for Jaquays-style Dungeon Maps": non-linear asymmetric layouts, multiple ways in, looping paths, several routes start to finish, secret hallways, shortcuts. https://slyflourish.com/simpler_jaquay_style_maps.html
- Joris Dormans, Unexplored's cyclic dungeon generation (Game Developer): start from one cycle (two arcs from start to goal), grow by inserting nodes INTO cycles (not branches on the end), nest lock-and-key loops, make arcs differ (short+dangerous / long+safe / one-way), shortcuts connect distant parts, solvable in either direction. https://gamedeveloper.com/design/unexplored-s-secret-cyclic-dungeon-generation-
- Dune (2021/2024): warm ochre sand, wind-cut sandstone, hard directional light; the Fremen sietches are cut into rock (Dezeen/Domus interviews with Patrice Vermette; the pages say little about cave materials, so the look is ours: ochre floor, bedded sandstone walls).

## Audit of the 19 dungeon graphs (`ArtSource/plans/dungeons/*.mmd`)
Nodes / loops (edges - nodes + 1) / locks: nearly all are 7-9 nodes, ONE loop, 3-4 locks in a chain, on 40-85 x 40-50 tile maps (the Labyrinth was 72x78 with ZERO loops: a single line E -> goal).
Problem: a chain of rooms with the goal visible from the start reads as a corridor with doors. Every dungeon also uses the same four lock kinds (badge, fuse/power, pump/drain, lever/gate) and the same "start at one end, boss at the other" shape.

## Method from now on (what the Labyrinth v2 does)
1. Start in the middle of the map (midpoint entry), 3+ ways out of the first room, most of them dead ends or loops.
2. Every region has its own cycle; locks sit on edges BETWEEN regions, keys sit FAR from their locks (the red lever is in the far NE, its gate in the centre-west).
3. A gate that opens is also a shortcut back; no bypass round a lock (flood-checked on the real map: `ChainChecks`).
4. Dead ends hold loot (nooks), so exploring pays; the walk to the goal is ~2x the straight distance.
5. One material and one light per dungeon (sand cave: ochre floor, sandstone walls; damp cave: dark wet green-grey), not "cave" for all of them.
6. Generate the shape with a script (`ArtSource/plans/labyrinth_v2.py` is the template: cell graph + organic blobs + wiggling passages + nooks + verification), hand-edit after.

## Per-dungeon hook proposals (not built; each gets its own look, loops and one signature mechanic)
| Dungeon | Hook |
|-|-|
| secret_cave (T1) | DAMP cave: wet floor, drip pools, a stream you can follow upstream as the second route |
| chapel_crypt (T1) | ossuary rings: concentric rooms, an inner and outer corridor that loop |
| pumping_basement (T1) | flood levels: pump a hall to open a loop that was underwater |
| flooded_bunker (T1) | two floors with a hatch loop; half-flooded command level |
| smugglers_tunnel (T1) | long dug tunnel with side crawlspaces, a guard post you can bypass by crawling |
| crusher_pit (T2) | timed rams: a loop only open between cycles |
| valley_mine (T2) | mine shafts: vertical shortcuts (lift up/down), rails |
| stranded_ferry (T3) | decks of a ship, hull-plate holes as shortcuts |
| camp_shelter (T4) | Cold War shelter: sealed doors that reopen from the other side (one-way shortcuts) |
| drydock_tunnels (T5) | sluice maze: water level changes which passages exist |
| underground_labyrinth (T5) | DONE v2: sand cave, 150x140, 3 nested lever loops, the Grinder's Gallery |
| deep_caverns (T4) | DAMP cave with a crystal lake; the lake level is the lock |
| hospital_morgue (T6) | wings round a courtyard, the records safe is the lock |
| siege_catacombs (T6) | bone-lined rings, rockfalls that open shortcuts |
| labs (alpha, beta, gamma) | keep their lock chains; add a second route round each lock (vent / cable duct) as loops |
