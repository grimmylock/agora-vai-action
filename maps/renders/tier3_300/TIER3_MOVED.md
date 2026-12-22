# Tier 3 at 300x300: what moved (2026-12-08)

Old map 200x200, new map 300x300 (2.25x area). Same method as Tiers 1 and 2: every authored cluster is the old rectangle pasted pixel for pixel (tile x,y, top-left); everything between is new.

| Cluster | Old (x,y) size | New (x,y) |
|-|-|-|
| Scavenger's Hub (walls, bazaar, bar, clinic, barracks, Tier 2 gate) | 64,140 72x60 | 114,240 (+50,+100) |
| Sentinel Outpost | 90,116 22x16 | 140,186 |
| Weather Station | 74,8 16x14 | 104,14 |
| Stranded Ferry (Ferry Ramp, car-deck door, exit to the ferry) | 48,38 30x14 | 46,60 |
| Dead Surveyor | 78,55 8x8 | 118,62 |
| Sub-Station House + Breaker Room | 36,66 40x29 | 28,108 |
| Downed Helicopter | 75,72 8x6 | 100,100 |
| Drainage Sump (hatch to Sub-Station Depths) | 56,96 12x12 | 84,132 |
| Rowboat | 68,126 8x8 | 110,176 |
| Lakeside Camp + Lifeguard Tower + Old Pier | 4,98 52x43 | 6,150 |
| Water Works | 14,146 40x42 | 30,214 |
| Roadside Shrine | 6,190 10x10 | 8,290 |
| Freight Platform | 128,42 44x8 | 200,68 |
| Rail Culvert (Maintenance Tunnels) | 116,40 10x10 | 188,66 |
| Signal Tower | 182,36 10x16 | 254,62 |
| Burned Locomotive | 147,54 18x6 | 219,80 |
| Container Stacks | 110,66 78x28 | 186,120 |
| Roundhouse | 116,106 48x24 | 206,176 |
| Billboard Perch | 138,130 6x9 | 170,140 |
| Loco Depot + Yard Water Tower | 144,138 50x38 | 222,216 |
| Track Workers' Hut | 184,182 10x12 | 262,262 |

## Re-drawn (not pasted)
- Hub road north (asphalt) from the Hub's north gate through the Sentinel Outpost, forking at (150,170) to Ghost Town (exit (60,0), north-west across the lakebed) and Vanguard Barracks (exit (240,0), north-east through the yards). The Tier 2 exit (Black Valley) stays inside the Hub piece, now at (150,299) on the south edge.
- Dirt tracks from the roads to the ferry, the Sub-Station House, the helicopter, the sump, the rowboat, the lakeside camp, the water works (from the Hub's west gate), the container stacks, the roundhouse and the depot (from the Hub's east gate), and a spur to the track workers' hut.
- The three yard tracks (rows 76/82/88, x 160-292), a pole line, the Tower Line along the lakebed (the Tower Line and The Flats landmarks are re-pinned), regions (Hub x116-184 and y>=242; lake west, yards east), lakebed ground and the shore's belt of forest.
- The Bazaar's four stalls moved with the Hub: `Bazaar.Stalls` now holds the new tiles (`Bazaar.MoveX/MoveY` = the shift), the old authoring subtracts it.

## New
- 11 small camps (Salt Pan Fire, Gauge Keepers' Camp, Cracked Bed Camp, Causeway Fire, Boatmen's Fire on the lakebed; Switchmen's Fire, Brakemen's Camp, Shunters' Fire, Coalers' Camp, Yardmaster's Fire, Tie Pile Fire in the yards). Each is a landmark, so squads claim them as POIs.
- 36 vignettes in free ground, by region: lakebed (a hull, body and pack, dead tree, cold fire, cairn), yards (a wagon, containers, crates, cold fire, a concrete ruin).

## Numbers (harness, Tier3SpreadChecks)
- Distance from walkable ground to the nearest place: median 17 (was 10), p90 30 (was 20), max 54 (was 37). Same as Tier 2; 18-20 would need farther-apart clusters, not fewer camps.
- Every old landmark, exit, stash and container exists and is reachable on foot from the Hub gate. Two landmarks sit on a wall/tree tile exactly as on the old map (Lakeside Camp on a cabin wall, Roadside Shrine in the edge trees) and are exempt from the walk test; the tiles next to them are reachable.
- Tier 2 -> 3 and 3 -> 4 transitions: exits black_valley (150,299), ghost_town (60,0), vanguard_barracks (240,0), pinned on the edges.

## Not checked
Unity: load time/ground memory on 300x300, A* budget on 100-200 tile routes, cluster seams, whether the Dried Lake's big open sand reads as empty rather than atmospheric (it is the emptiest area: almost no cover, as the old landmark text says).
