# Tier 4 at 300x300: what moved (2026-12-11)

Old map 200x200, new 300x300. Same method as Tiers 1-3: each authored cluster is the old rectangle pasted pixel for pixel; places sit at 1.5x of their old corner, the Vanguard compound moves by (+60,+60) (`Barrier.MoveX/MoveY`) so the Barrier arc stays on it.

| Cluster | Old (x,y) size | New (x,y) |
|-|-|-|
| Sentinel Firebase | 86,48 30x26 | 129,72 |
| Obelisk Shrine | 46,14 22x20 | 69,21 |
| Deadfall Clearing | 24,62 24x20 | 36,93 |
| Sinkhole Grove | 6,72 18x18 | 9,108 |
| Old Summer Camp | 116,14 70x62 | 174,21 |
| Ranger's Watchtower | 182,76 10x10 | 273,114 |
| Ranger Station | 158,88 12x12 | 237,132 |
| Hunter's Blind | 68,40 10x10 | 102,60 |
| Dead Zealot | 76,78 12x10 | 114,117 |
| Forester's Hut | 6,26 14x14 | 9,39 |
| Old Trench | 138,102 20x8 | 207,153 |
| Fallen Pylon | 50,88 12x8 | 75,132 |
| Main Street + Laundromat | 12,98 84x22 | 18,147 |
| Row Houses | 12,120 44x32 | 18,180 |
| The Church | 75,123 28x20 | 112,184 |
| Town Hall | 8,152 32x20 | 12,228 |
| School | 46,154 34x20 | 69,231 |
| Bus Stop | 58,144 8x10 | 87,216 |
| Block (84,154) | 82,152 18x24 | 123,228 |
| Flats | 8,176 18x20 | 12,264 |
| Balcony Perch | 26,182 10x10 | 39,273 |
| Petrol Station + Pharmacy + Playground | 48,177 48x18 | 72,266 |
| Old Checkpoint | 2,114 10x14 | 3,171 |
| Vanguard Barracks | 122,118 66x64 | 182,178 |

## Re-drawn / new
- Roads: the woods road north to the Quarry Basin (exit now (150,0)), the firebase road to the Barrier, tracks to the summer camp, shrine, zealot, east tower and loggers; the town's two east-west streets and a north-south one, the Dried Lake road (exit (60,299)) and the Rail-Yards road (exit (240,299)) to the compound's south gate. The town's paving comes from the dresser's city pass.
- The Barrier is drawn by `BarrierBlock` (Tier4Spread.cs) at its new place; `Barrier.cs` constants and tower/stair columns shifted by MoveX/MoveY.
- 11 camps (`Tier4Camps`, landmark entries added), 14 red thickets, the woods' trees, 3 ruins, ~40 vignettes.

## Numbers (harness)
Median distance to the nearest place 16 (was 8-10), p90 30, max 56. Tiers 2-3 reached 17 with the same method.

## Not checked
Unity: load time and ground memory, A* on 150-tile routes, seams between pasted clusters, whether the woods feel empty, the siege (Tier4Story) on the moved Barrier.
