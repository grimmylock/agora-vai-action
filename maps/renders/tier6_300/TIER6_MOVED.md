# Tier 6 at 300x300: what moved (2026-12-12)

Old map 200x200, new 300x300 (`Tier6Spread.cs`, old authoring kept as `Tier6Old`). Same method as Tiers 1-5: every cluster pasted pixel for pixel at 1.5x of its old corner; the ground between is new. Content intact: the Choir's Bell Tower and Catacomb Stair, the Cathedral, the Subway hatch to the Underground Bunker, the Morgue stair, The Wound and its crater, the Garrison Barricade, every landmark, stash and container (checked by the harness). Exits: Tier 5 arrival at (225,299) (lines up with Tier 5's north exit at x 225), Reactor Core exit at (195,0).

| Cluster | Old (x,y) size | New (x,y) |
|-|-|-|
| Highrise Row | 78,84 58x28 | 117,126 |
| Tenement House | 136,84 32x24 | 204,126 |
| Office Block | 176,84 24x24 | 264,126 |
| Central Plaza + Cathedral + Subway | 106,112 46x44 | 159,168 |
| Cinema + Clock Tower | 152,108 34x32 | 228,162 |
| Evacuation Buses | 186,136 12x16 | 279,204 |
| Department Store | 60,116 38x30 | 90,174 |
| Police Station | 62,148 22x20 | 93,222 |
| Dead Scout | 98,144 8x10 | 147,216 |
| Parking Garage | 88,156 28x22 | 132,234 |
| Garrison Barricade | 146,156 46x28 | 219,234 |
| Tram Depot | 60,178 34x20 | 90,267 |
| Corner Shop | 114,178 22x20 | 171,267 |
| Kiosk | 184,184 14x14 | 276,276 |
| Armoury + Ward Block + Morgue | 62,5 76x25 | 93,8 |
| Bell Tower | 158,6 24x16 | 237,9 |
| The Trenches | 66,30 86x28 | 99,45 |
| Field Hospital Ruins | 160,30 38x26 | 240,45 |
| Mortar Pit | 124,60 16x10 | 186,90 |
| Ambulances | 150,62 20x6 | 225,93 |
| The Wound + Crater Rim | 0,78 58x66 | 0,117 |
| Lost Expedition + Petrified Tree | 28,56 22x20 | 42,84 |
| Scattered Relics | 8,26 12x12 | 12,39 |
| Relic Cache | 36,16 12x12 | 54,24 |
| Obelisk Wall | 12,146 14x10 | 18,219 |
| Standing Stones | 16,170 18x20 | 24,255 |

## Re-drawn / new
- The Siege Ward's walls (north y 6, south y 114 with gates at x 150 and 240, west x 93, east x 297), a ward road from the Reactor gate (195,0) down to both south gates, an east-west road at y 40, a survey track on the ward's west wall, a dirt road from the crater's east gap into the city, the Garrison road in from the south.
- The city streets come from the dresser's city pass over the bare gaps (as in Tier 4's town).
- 12 camps (`Tier6Camps`, landmark entries added in all three regions), 7 small craters and 4 wrecks in the dead land, ~44 vignettes.
- Regions re-cut at 1.5x: Epicenter (outskirts) west of x 87, the ward (hospital) north of y 120, the city the rest.

- Second pass (same day, coordinator's ask): six places for the bare west dead land: Survey Tower, Pilgrims' Shrine, Dead Convoy, Relic Hunters' Lodge (hut), Seed Silo (enterable block), Glass Field.

## Numbers (harness)
Median distance to the nearest place 16 (was 8-10), p90 30, max 57.

## Not checked
Unity: load time, ground memory, the Choir fight on the moved tower, GarrisonRaid on the moved compound, cluster seams, the outskirts' emptiness (the west dead land is big and sparse by design; add more if it plays empty).
