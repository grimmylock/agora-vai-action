# Handoff: model every map in Blender, the way "Taken" was done (2026-12-29)

For Yan's other Claude account, a fresh window with none of the earlier chats.

Yan, in his words: "the scenarios should all be modeled in it", "like taken".

"Like Taken" means walls, floors, columns, doors, lamps and props rebuilt to fit the place. Swapping loose props is not enough.

## Start

1. Repo `grimmylock/agora-vai-action`. Read `CLAUDE.md`.
2. Branch `claude/blender-maps` from `realtime-proto` (5497ec1e when this was written). It already holds Taken, the furniture, the Medic's House and 798 Blender props.
3. Read `HANDOFF_BLENDER_2026-12-28.md` (in this zip): setup, how a picture gets into the game, and past mistakes. Its "what is left" table is replaced by this note, and its first set (the Medic's House) is done.
4. Renders need `pip install numpy pillow scipy` and .NET 8; models need `bpy==4.5.*` on Python 3.11.

## Where the game stands

- Testing Ground > "BLENDER PROPS ON EVERY MAP" (off by default) puts the Blender props on every map. It passed a Unity check at 900da06e. The fixes after it (5497ec1e: cables, kitchen tiles, tyres, crushed car) were **not** run in Unity.
- Only Taken has Blender walls and floors. The Medic's House has its own walls and floor (`clinic.py`).
- So on 38 of the 39 playable maps, walls, doors and nearly all ground are still old art, apart from that one house.

## What is missing, on every map

| Thing | State | Where it is drawn |
|-|-|-|
| Built walls (concrete, plaster, wall, hull, metal, plank, container, gothic, brick, stucco, slab, driftwood) and windows | old, except Taken and the Medic's House | `w_*` sprites, `WorldArt.StandingAt` |
| Doors (about 25 kinds, closed, open and swing frames) | old | `w_*` |
| Natural walls (cliff, sandstone, junk heaps) and their tops | old, except Taken's rock | `w_*`, `g_rocktop_pl` |
| Floors and ground (16 kinds) | old, except Taken's cave floor and one tile floor | `g_*`, `WorldArt.Floors.cs` |
| Floor detail (grime, platforms, boardwalks, trenches, road lines, rails, bones, papers, blood, oil, glass) | old | `d_*`, `f_*`, `PaintFlats` |
| Roofs | old: painted by code, no sprites | `RoofView.cs` |
| Ceiling and alarm lights | **30 maps light a tile with no lamp drawn at all** (only Taken has lamps) | `LightKind` in `WorldArt.Lights.cs`, `SkinLamp` |
| Props | mostly done. Left: rock, stones, rockfall, roots, deck edge and steps, statue, mannequin | `p_*` |
| Trees, bushes, reeds, tall grass, flowers | old | `p_tree`, `p_bush`, `d_tallgrass`... |
| Boss arena pieces drawn by code or their own pictures (eel deck, grinder, hazards, vats) | not checked one by one | `CombatFxView*.cs` |
| Already done | lamp posts, campfires, vehicles, furniture, crates, barrels, sandbags, fences, stashes | `ArtSource/blender/props/` |

**Trees and plants:** an earlier thread advised leaving ground, plants, rocks and people in 2D. That was Claude's advice, not Yan's decision, and his words now say whole scenarios. Where you think old art reads better, show him both side by side and let him choose.

**Not scenery, leave alone:** mutants (another window, `claude/mutants3d`), bosses, players, people.

## Order (a proposal from how often a player sees each place)

1. **Bonfire Village** (map `perimeter`, about tiles 122-162 x 248-274). Seen on every new game. Buildings, doors, windows, roofs, the ground around them. Show Yan before going on.
2. **Concrete kit, proven on Pumping Station Basement** (`pumping_basement`, Tier 1, 60x48): concrete walls, doors, floor, grate, ceiling lamps. Concrete walls appear on 22 or more maps, so this pays off the most.
3. The rest of the **Tier 1 map**, then Tier 1 dungeons: flooded_bunker, smugglers_tunnel (cliff kit), secret_cave, chapel_crypt, farmhouse_upper.
4. **Tier 2:** scrapyard, secret_lab_alpha, crusher_pit, valley_mine.
5. **Tier 3:** scavengers_hub, sub_station_depths (4 maps), stranded_ferry, maintenance_tunnels.
6. **Tiers 4-6:** vanguard_barracks, secret_lab_beta, camp_shelter, deep_caverns, upstairs maps, loading_annex, quarry_basin, lattice_foundry (2), secret_lab_gamma, underground_labyrinth, drydock_tunnels, abandoned_city, cathedral, underground_bunker, morgue, siege_catacombs.
7. **Tier 7:** reactor_core last (53,000 concrete wall tiles; needs the kit only).

Trade-off: village materials (plank, metal, stucco) are reused less than concrete. Doing step 2 first would cover more maps sooner; the village comes first because Yan sees it most. He may swap them.

## Method

As in Taken (`ArtSource/blender/skin.py`): 3D models drawn as pixel art at 2 picture px per map px, shear `y += z`, straight-down ortho camera, a normal map beside each colour atlas, same sprite name, canvas and pivot as today's so collision and layout do not move. Do not edit the Taken files; build on them as `clinic.py` and `props/style.py` do. `WorldArt.Skin.cs` swaps sprites by name.

**The change from Taken: make a kit per material, not one picture per map.** Taken and the Medic's House were modelled for their own place. That does not scale to 39 maps. One set of wall, door and floor pieces per material, reused everywhere, with a few variants so no more than two alike sit together. Model places by hand only where it matters (a landmark, a boss room).

## Memory limits

Measured on Yan's PC: Taken costs **+207 MB** of graphics memory and about 0.1 s on first entry (212-226 ms in all, behind the loading screen). Its first version cost +510 MB because it cut one picture per tile (4,334 sprites).

- Never one sprite per tile. Join runs, or reuse the same few. Hundreds of different wall sprites on a map, not thousands.
- One atlas per material, loaded only on maps that use it, and **dropped on leaving**. Today `_skins` in `WorldArt.Skin.cs` keeps every atlas loaded.
- Load a step per frame (`LoadSkinStep`). Atlases must fit 4096.
- Measure `Profiler.GetAllocatedMemoryForGraphicsDriver` against today's art.

**Estimate for all maps (computed from today's sprite sizes at 2x with normals, not measured):** about 250 MB if every wall, floor and decal set were loaded at once; about 60-150 MB on a map using 3 to 5 materials, plus 33 MB for the props. Unity's extra cost per different sprite is not in that figure. Tell Yan the measured number after the village, before going on.

## Yan's taste

- Pixel style, as in Taken. He compared it with a smooth 3D look and chose this.
- "the walls do no need to be straight like that, they can have curves [...] right now everything seems to be made out of squares"
- "we need everything to be adapted to and make sense not only copied from the sprites"
- Wall tops and sides read as the same material.
- Every light has a visible lamp that points where it lights.
- Judge at game pixels, never a high-resolution beauty render. Old beside new, before building it in.
- Props, walls, doors and buildings are built from exact shapes, not sculpted (`CLAUDE.md` rule 11: sculpting is for creatures only).

## Known faults

- Pale square behind lab cables, kitchen tiles repainted across the Tier 1 map, tyres like cogs, cables like rubber rings, unreadable scrap heap: fixed in 5497ec1e, not seen in Unity.
- Curved walls change where you can walk and where bullets stop (`RockAt`); keep the drawn shape and the collision the same.
- Torch side light is weak on props; Low lighting draws alarm floodlights as flat rectangles (old art too).
- Plaza fountain is 16 small ones and the cathedral altar is six altars, as today (`ArtSource/blender/props/QUESTIONS.md`).

## Standing rules

- **Co-op at build time:** the host's version rides the snapshot (`Net.cs`, `Snapshot.Blender`). Anything new syncs with it and gets a harness round-trip check (`TakenSkinChecks` in `Tools/compile_check/test/Program.cs`). `SAMEPROPS=1 Tools/render/render.sh` checks the switch moves no prop.
- Use the ponytail skill for code (`.claude/skills/ponytail`).
- Never push `main`. No pull requests. Do not push `realtime-proto`: it needs a Unity check on Yan's PC and his OK first.
- Behind the Testing Ground switch until Yan says otherwise. Add everything unverified to `ArtSource/TO_TEST.md`; log in `ArtSource/WORK_LOG.md`.
- A green harness is not a Unity run. Say so.
- Original names only. No paid art credits are needed.

## In this zip

- `today/`: village, pumping basement and lab as they look with the switch on (offline renderer, game pixels).
- `taken_examples/`: Taken pictures, including three rejected ones.
- `tools/artuse.patch` + `tools/gaps.py`: the check behind the table below. `git apply tools/artuse.patch`, then `ARTUSE=1 Tools/render/render.sh`, then `python3 -I tools/gaps.py` from the repo root.

## Map by map (counted from the game with the switch on)

Old walls and floors are tile counts (largest few). Doors are tiles. Props are new / old, without trees, bushes, reeds and grass.

| Map | Size | Old walls | Old doors | Old floors | Props new / old | Old props |
|-|-|-|-|-|-|-|
| `perimeter` The Perimeter | 300x300 | foliage 3985, cliff 655, plank 385, metal 206, wall 199 | 68 | darkgrass 25304, grass 19710, dirt 13433, water 6545 | 1948 / 256 | rock 144, stones 112 |
| `scrapyard` The Scrapyard | 300x300 | cliff 1528, junk 1237, foliage 721, metal 397, plaster 387 | 45 | dirt 27858, darkgrass 18129, gravel 14274, concrete 11306 | 3979 / 440 | rock 319, stones 121 |
| `scavengers_hub` Scavenger's Hub | 300x300 | concrete 4053, hull 1495, container 690, cliff 336, foliage 319 | 44 | gravel 22626, dirt 19446, sand 16101, grass 9648 | 1997 / 613 | rock 510, stones 103 |
| `vanguard_barracks` Vanguard Barracks | 300x300 | plaster 2582, redfoliage 2015, concrete 506, plank 287, wall 229 | 122 | darkgrass 32796, dirt 24384, asphalt 13512, grass 3962 | 2327 / 157 | stones 73, deck_edge 43, rock 33, deck_steps 8 |
| `quarry_basin` Quarry Basin | 300x300 | concrete 3775, cliff 1043, hull 969, junk 330, metal 302 | 58 | gravel 35020, sand 20774, dirt 11945, concrete 6584 | 3387 / 531 | rock 436, stones 95 |
| `abandoned_city` Abandoned City | 300x300 | plaster 5642, cliff 1024, gothic 470, brick 452, slab 328 | 149 | dirt 36430, asphalt 19835, mud 18114, concrete 5364 | 2223 / 570 | rock 440, stones 128, mannequin 2 |
| `reactor_core` The Reactor Core | 300x300 | concrete 53653, window 25 | 15 | concrete 79164, gravel 10656, mud 180 | 206 / 1 | rock 1 |
| `secret_cave` Secret Cave Area | 110x80 | cliff 1231 | 0 | cavefloor 3621, water 587, mud 36 | 18 / 13 | rock 7, rockfall 6 |
| `chapel_crypt` Chapel Crypt | 56x56 | wall 644 | 24 | gravel 767, concrete 688, cavefloor 505, mud 139 | 81 / 0 | - |
| `farmhouse_upper` Farmhouse - Upstairs | 18x15 | wall 35, window 8 | 2 | concrete 43, floor 41 | 9 / 0 | - |
| `school_upper` School - First Floor | 36x22 | wall 125, window 12 | 8 | floor 242, concrete 137 | 22 / 0 | - |
| `flats_2` The Flats - Second Floor | 22x20 | plaster 56, window 6 | 3 | concrete 327, floor 113 | 9 / 0 | - |
| `flats_3` The Flats - Top Floor | 22x20 | plaster 56, window 6 | 3 | concrete 327, floor 113 | 9 / 0 | - |
| `pumping_basement` Pumping Station Basement | 60x48 | concrete 570 | 34 | concrete 2075, grate 336, cavefloor 192, water 177 | 102 / 0 | - |
| `flooded_bunker` Flooded Bunker | 64x40 | concrete 515 | 39 | concrete 1494, water 211, cavefloor 203, floor 192 | 255 / 0 | - |
| `smugglers_tunnel` Smugglers' Tunnel | 70x46 | cliff 508 | 6 | floor 648, cavefloor 622, mud 230, dirt 92 | 81 / 0 | - |
| `loading_annex` The Loading Annex | 64x42 | cliff 339 | 13 | concrete 803, labtile 365 | 86 / 0 | - |
| `abandoned_cathedral` The Abandoned Cathedral | 64x54 | gothic 207, window 19 | 5 | labtile 1744, concrete 1246, cavefloor 466 | 131 / 6 | statue 6 |
| `taken_tunnels` The Hatch Tunnels | 150x68 | - | 0 | - | 76 / 0 | - |
| `crusher_pit` The Crusher Pit | 72x60 | concrete 807, window 12 | 13 | concrete 3190, cavefloor 974, grate 71, floor 50 | 87 / 0 | - |
| `valley_mine` The Valley Mine | 76x72 | cliff 690 | 15 | gravel 1986, cavefloor 654, water 59, mud 36 | 92 / 12 | rockfall 12 |
| `stranded_ferry` The Stranded Ferry | 112x58 | hull 909, window 26 | 19 | labtile 3009, concrete 1916, cavefloor 587, floor 412 | 235 / 0 | - |
| `camp_shelter` The Camp Shelter | 70x50 | concrete 561 | 51 | concrete 2398, floor 380, cavefloor 341, kitchentile 167 | 115 / 0 | - |
| `drydock_tunnels` The Dry Dock Tunnels | 80x64 | concrete 692 | 8 | concrete 3675, cavefloor 569, grate 360, floor 192 | 122 / 0 | - |
| `hospital_morgue` The Hospital Morgue | 188x36 | plaster 1065, window 2 | 53 | labtile 2919, cavefloor 1485, concrete 519, floor 272 | 242 / 0 | - |
| `secret_lab_alpha` Secret Lab Alpha | 72x44 | concrete 506, window 10 | 17 | labtile 2920, concrete 240, water 8 | 254 / 0 | - |
| `sub_station_depths` Sub-Station Depths | 72x44 | concrete 506, window 9 | 13 | concrete 2831, water 270, cavefloor 67 | 147 / 0 | - |
| `sub_station_depths_1` Sub-Station Depths - Cistern | 64x40 | concrete 192 | 0 | water 1765, grate 395, concrete 305, cavefloor 95 | 10 / 0 | - |
| `sub_station_depths_2` Sub-Station Depths - Lower Cistern | 72x41 | concrete 505, window 14 | 13 | concrete 2177, cavefloor 501, grate 173, water 101 | 103 / 0 | - |
| `sub_station_depths_3` Sub-Station Depths - Sump | 56x48 | concrete 248, window 11 | 3 | concrete 1316, water 1189, grate 173, cavefloor 10 | 36 / 0 | - |
| `maintenance_tunnels` Maintenance Tunnels | 90x50 | concrete 567 | 33 | concrete 2981, gravel 715, cavefloor 434, grate 180 | 91 / 0 | - |
| `secret_lab_beta` Secret Lab Beta | 84x60 | plaster 829 | 67 | labtile 3449, concrete 987, floor 480, kitchentile 124 | 146 / 0 | - |
| `deep_caverns` Deep Caverns | 90x64 | cliff 501 | 0 | gravel 1207, water 1044, cavefloor 410, mud 217 | 58 / 14 | roots 8, rockfall 6 |
| `underground_labyrinth` Underground Labyrinth | 150x140 | sandstone 3023 | 0 | sandcave 5369, concrete 2368, cavefloor 655 | 39 / 55 | rock 55 |
| `secret_lab_gamma` Secret Lab Gamma | 84x56 | concrete 842 | 67 | labtile 3505, concrete 659, floor 298, grate 168 | 160 / 0 | - |
| `lattice_foundry` The Lattice Foundry | 74x36 | concrete 580 | 20 | labtile 2561, concrete 89, water 14 | 63 / 0 | - |
| `lattice_foundry_lower` The Lattice Foundry - Synthesis Level | 74x48 | concrete 740 | 34 | labtile 2287, concrete 803, floor 252, grate 120 | 106 / 0 | - |
| `underground_bunker` Underground Bunker | 96x64 | concrete 950 | 46 | concrete 3254, cavefloor 1428, labtile 712, floor 288 | 133 / 0 | - |
| `siege_catacombs` Siege Catacombs | 80x80 | wall 729 | 6 | concrete 1341, cavefloor 682, dirt 416, floor 80 | 108 / 8 | rockfall 8 |

`testing_ground` is left out (developer range). Other region names (marshes, smugglers_run, bonfire_village...) are parts of the maps above.
