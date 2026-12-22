# Tier 2 at 300x300: what moved (2026-12-08)

Old map 200x200, new map 300x300 (2.25x area). Same method as Tier 1: every authored cluster is the old rectangle pasted pixel for pixel; coordinates are tile (x, y), top-left of the rectangle. Everything between the clusters is new.
Frame (old -> new): rim rows 0-13 (same), gulley rows 39-46 -> 60-67, south ridge rows 78-83 -> 120-125, the three crossings/passes at x 40/100/160 -> 60/150/240, Basin | Scrapyard split x 100 -> about 150.

| Cluster | Old (x,y) size | New (x,y) |
|-|-|-|
| Sniper's Lip | 112,2 16x9 | 172,2 |
| Road Cut Checkpoint + Hub exit | 94,0 13x15 | 144,0 |
| Radio Repeater | 172,3 10x8 | 262,3 |
| Mine Adit (to the Valley Mine) | 34,8 13x7 | 58,8 |
| Old Mine Works | 12,14 62x25 | 36,14 |
| Burnt Tank | 124,17 14x12 | 189,28 |
| Hunter's Shack | 174,22 12x13 | 262,38 |
| Chokepoint Bridge | 90,35 22x20 | 140,56 |
| The Ford | 20,36 16x15 | 37,57 |
| Rail Bridge Camp | 154,35 18x22 | 235,56 |
| Hanged Man's Tree | 72,48 12x10 | 106,78 |
| The Wreck Line | 56,60 18x14 | 86,94 |
| Overturned Lorry | 116,70 18x8 | 166,106 |
| Central Plant + Smokestack | 4,98 86x36 | 18,147 |
| Silo Row | 10,136 58x16 | 40,200 |
| Loading Dock (Secret Lab Alpha hatch + Hatch Tunnels entrance) | 12,150 56x24 | 22,232 |
| Workers' Flats | 74,138 18x36 | 118,200 |
| Crane Cab + Chemical Dump | 8,178 28x16 | 40,268 |
| Gatehouse | 42,184 18x10 | 104,278 |
| Substation | 82,182 16x13 | 124,268 |
| Tire Fort | 120,85 14x11 | 182,136 |
| The Maze | 112,98 62x54 | 170,162 |
| Scrap King's Nest (the Crown mission's King) | 174,100 26x32 | 274,145 |
| Dog Kennels (Spool) | 174,134 18x14 | 250,196 |
| Crusher Row + Crusher Pit | 106,156 90x14 | 186,236 |
| Truck Stop | 102,174 34x25 | 160,264 |
| Rusted Bus | 144,176 10x10 | 222,268 |
| Scrapper's Shack | 172,179 16x13 | 262,266 |

## Re-drawn (not pasted)
- Rim and lane at 300 wide (ramps at x 87 and 225), the gulley, the rail line, the ridge with its three passes, the valley woods, the wreck line along the valley road.
- Hub road (asphalt) from the Hub exit (150,0) through the Chokepoint Bridge and the middle pass to the basin; basin streets; dirt tracks to the mine, the burnt tank, the hunter's shack, the ford, both side passes, the Maze, the Nest and the truck stop; the spine road x 244-246 from the south gate through Crusher Row's gap to the east pass.
- Exits: to Tier 1 pinned on the south edge, Smuggler's Run at (108,299), Toxic Marshes at (246,299). The Hub exit stays on the north edge at (150,0). The two Tier 1 exits are not at the old x (46/166), so the arrival point differs from the old map.
- Hidden entrances travel with their clusters: Secret Lab Alpha hatch and the Hatch Tunnels (Taken) entrance in the Loading Dock, the Crusher Pit under Crusher Row, the Valley Mine adit. Elder Gaunt's staging is inside the Hatch Tunnels / Loading Annex dungeons, not on this map, so it is untouched.
- Tier2Poi's radiant job spots now look the landmark up instead of using literal tiles.

## New
- 11 small camps (Pine Hollow Fire, Charcoal Burners' Camp, Drifters' Fire, Ridge Picket, Sentry Hollow in the valley; Night Shift Fire, Pipe Yard Camp, Gantry Camp in the basin; Salvagers' Fire, Hook Gang Fire, Breakers' Camp in the scrapyard). Each is a landmark, so squads claim them as POIs.
- 40 vignettes in free ground, themed by region: valley (wreck, body and pack, plaster ruin, cold fire, dead tree), basin (container pair, collapsed metal shed, drum yard, cold fire, pipe run), scrapyard (scrap heap, wreck row, tyre ring, cold fire, a body in the scrap); 11 extra scrap heaps and a pole line along the ridge foot.

## Numbers (harness, Tier2SpreadChecks)
- Distance from walkable ground to the nearest place: median 17 tiles (was 11), p90 28 (was 20), max 54 (was 35). Plan asked 18-20: not reached. I tried removing four more camps and the median did not move, so reaching 18-20 needs the clusters farther apart (a bigger map) rather than fewer camps; your call.
- Every old landmark, exit, stash and container exists on the new map and is reachable on foot from the south gate, except the Radio Repeater, whose rim lane is blocked by its own antenna and crate exactly as on the old map.

## Not checked
Unity: ground memory and sun re-bake on 300x300, load time, A* budgets for 100-200 tile routes (still no waypoint graph), how the cluster seams look in game, the valley feeling like forest padding (the vignettes are there but it is the least dense area).
