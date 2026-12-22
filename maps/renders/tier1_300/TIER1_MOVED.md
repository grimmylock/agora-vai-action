# Tier 1 at 300x300: what moved (2026-12-08)

Old map 200x200, new map 300x300 (2.25x area). Each cluster is the old authored rectangle pasted pixel for pixel; coordinates are tile (x, y), top-left of the rectangle. Everything between the clusters is new.

| Cluster | Old (x,y) size | New (x,y) | Moved by (dx,dy) |
|-|-|-|-|
| Bonfire Village + Checkpoint Gate | 56,144 60x56 | 106,244 | +50,+100 |
| Old Cemetery + Chapel Crypt | 12,156 38x34 | 38,236 | +26,+80 |
| Old Farmstead | 12,108 48x43 | 44,168 | +32,+60 |
| Rust Culvert + Roadside Station | 88,119 36x28 | 138,150 | +50,+31 |
| Rail Depot | 13,66 67x40 | 50,108 | +37,+42 |
| Radio Mast Hill | 92,22 22x26 | 140,16 | +48,-6 |
| Logging Camp | 96,67 27x26 | 145,72 | +49,+5 |
| Hunter's Hide | 119,86 13x15 | 190,90 | +71,+4 |
| Sniper Nest | 82,100 10x10 | 128,112 | +46,+12 |
| Burnt-Out Carrier | 78,106 8x6 | 120,140 | +42,+34 |
| Bus Stop | 100,147 10x9 | 153,207 | +53,+60 |
| Lone Grave | 119,148 10x10 | 192,200 | +73,+52 |
| Crashed Car | 70,126 12x10 | 100,196 | +30,+70 |
| Collapsed Footbridge | 78,137 6x6 | 128,185 | +50,+48 |
| Dead Scavenger's Camp | 9,43 11x10 | 22,40 | +13,-3 |
| Old Well | 3,103 10x9 | 14,150 | +11,+47 |
| Transformer Yard | 126,170 16x13 | 196,264 | +70,+94 |
| Army Field Camp | 148,148 42x40 | 232,236 | +84,+88 |
| Pumping Station | 148,112 34x28 | 232,176 | +84,+64 |
| Fishing Village | 146,56 46x43 | 236,96 | +90,+40 |
| Flooded Bunker + planks | 166,14 30x20 | 250,24 | +84,+10 |
| Sunken Tanker | 136,33 14x10 | 205,75 | +69,+42 |
| Duck Blind | 146,16 12x12 | 228,44 | +82,+28 |
| Reed Blind | 172,98 13x13 | 274,138 | +102,+40 |
| Fisherman's Shack | 180,109 16x14 | 268,158 | +88,+49 |
| The Cutting + Signal Box (rail line north of the depot) | 28,0 48x66 | 65,0 48x108 | +37,0 (stretched: the uniform middle row repeated 43 times, so the walk up the line is 43 tiles longer) |

## Re-placed / re-drawn (not pasted)
- Main asphalt road: gate (150,243) to the fork (150,128); north-west branch to the depot's south gate; dirt tracks to the logging camp, the radio mast, the marsh junction (205,150) and the pumping station; farm track, cemetery lane, army-camp road. All ends meet the cluster road stubs that came with the pasted rectangles.
- Stream: from the west edge (3,224) round to the culvert bridge (146,172) and east into the marsh (205,160).
- Causeway: boardwalk from the marsh junction north to the Scrapyard exit at (250,0), plus a spur to the fishing village. Exit to Tier 2 (Scrapyard) re-pinned at (250,0). Exit to the Industrial Basin moved with the Cutting to (83,0) on the north edge.
- Lake south of the fishing village painted explicitly (it came from dresser noise before); `LakeEel` box moved with it. The Reed Blind sits on the lake's east bank.
- Woods: old blobs and groves at 1.5x plus eight new woods; the Dead Scavenger's Camp has a new trail out of the west woods.
- Regions (village / marshes / Smuggler's Run / Perimeter) redrawn at the new scale. Village is x108-150, y246-286.

## New
- Nine small bonfire camps (orange on the render): Drovers' Rest, Milestone Fire, Trappers' Camp, Marsh Edge Fire, Pylon Camp, Hunters' Lodge, Linesmen's Fire, Reed Fire, Smoke Camp. Each is a landmark so squads claim them as POIs; four have a tent.
- 26 wilderness vignettes (wreck, body and pack, ruin, cold hunters' fire, old field), placed in free ground.

## Numbers (harness, Tier1SpreadChecks)
- Distance from walkable ground to the nearest place: median 16 tiles (was 8), p90 28 (was 15), max 46 (was 38).
- Edge to edge: 300 tiles = about 115 s walking (was 77 s). Gate (150,299) to the Scrapyard exit (250,0): the road is about 330 tiles, 2 min 10 s walking (was about 73 s).

## Not checked
Unity: ground memory and the sun re-bake on a 300x300 map, load time, A* budgets for 100-200 tile NPC routes (no waypoint graph built yet), the look of the clusters' seams in game.
