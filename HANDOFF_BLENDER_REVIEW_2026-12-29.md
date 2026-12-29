# Review handoff: Blender art after Taken (2026-12-29)

For the account supervising the game. Covers the work done since `HANDOFF_BLENDER_2026-12-28.md` (b2a52898) on branch **`claude/eager-goldberg-wchiht`**. Nothing is in `realtime-proto` or `main`. No pull request.

**Status in one line:** the Medic's House and the household furniture (32 kinds, 92 pictures with their sides, backs and variants) are in the game as a second look you switch on from the Testing Ground; a normal game looks as before, except for one shadow fix (below). **None of it has been run in Unity.**

## Paste this into the supervising session

> Fetch `claude/eager-goldberg-wchiht` of grimmylock/agora-vai-action and read `HANDOFF_BLENDER_REVIEW_2026-12-29.md` there. Check the work it describes, starting with "Please look hard at". Do not merge or change anything; tell me what you find.

## Read this first

| | |
|-|-|
| Changes a normal game | Yes, one thing, on Medium and High lighting: the sun's shadows no longer fall inside buildings (Yan asked for it). Everything else shows only with the Blender look on |
| Uses paid credits | No |
| Harness | One failure, "Density probe: close alone" (1235 of 1000). b2a52898 gives the same numbers, so it is older than this work |
| Waiting on Yan | A Unity run. Pictures of the current state: `maps/renders/clinic/house_b_round2.png`, `maps/renders/furniture/in_game.png`, `in_game_2.png` |

## What was done

| Commit | What | Yan's words |
|-|-|-|
| a7616c26, ff1d8c1d | Medic's House: three styles shown, B built in | "Build house B" |
| 7f676613 | Seven fixes: floor, cots, brick, doorway and sign, shadows, windows, new pictures | his list of seven |
| 14bcfd53, 9a879dc6 | No sun shadows under roofs, for furniture and then for outer walls | "Fix the roof shadows for today's furniture too", "Fix wall shadows too" |
| 95ce23d0, a746134e | Furniture: twelve pieces shown, then built in for every map | "Use your picks" |
| cca7c64b and the commit after it | Twenty more pieces shown, then built in | "Rest of the furniture", "Use your picks" |

**Chosen by Claude, not by Yan:** which clinic furniture goes with house B (he named only the house; he later said to keep the cabinets, shelf, sink and fridge); the furniture picks (he accepted both proposed lists as a whole); which blanket, colour or model the second families got (single beds plum, second cabinet olive, the other toilet, basin, kitchen and wardrobe names wear the picked model of their kind).

## Where things are

| What | Where |
|-|-|
| Models | `ArtSource/blender/clinic.py` (house, clinic pieces), `furniture.py` (the set every map wears). They build on `skin.py`, which was not edited |
| Atlases | `Assets/Resources/Sprites/skin_clinic*`, `skin_furniture*` |
| Which map wears what | `WorldArt.Skin.cs`: every map wears `skin_furniture`; Taken and `perimeter` have their own atlas on top. `Skinned` = any Blender map, `SkinOn` = Taken only |
| Pictures for one place | `w_at_<x>_<y>` (house walls; `_open` for the door), `p_footlocker_0_at_142_251` (the medic's chest) |
| Sun shadows | `WorldArt.Sun.cs` (`BuildSunMesh`, `RoofMask`), `RoofView.Roofed` |
| Switches | Testing Ground: "The Medic's House - BLENDER VERSION", "BLENDER FURNITURE ON EVERY MAP" |
| Checks | `HouseSkinChecks` (inside `NetWorldChecks`), `SunMeshChecks` in `Tools/compile_check/test/Program.cs` |
| Log, test list | end of `ArtSource/WORK_LOG.md`, end of `ArtSource/TO_TEST.md` |

## What was checked, and how far that goes

- **Unchanged look, pixel for pixel, in offline daylight renders:** today's Tier 1 map (roofs on), today's Taken, Blender Taken. Not compared: other maps, night lighting.
- **Full harness** on the code of a746134e: the one old failure. No game code changed after it, only pictures and one check's list. The side-view pictures were re-rendered after that run; the co-op, sun and translation checks were run again on them.
- **Co-op:** the snapshot carries the host's choice, checked on the village map, both ways, in the harness only.
- **Weak spots of my checks:** "stands on today's spot" only compares pivots to the pixel's parity; the stencil that keeps shadows out of rooms runs only on a graphics card, so the harness checks the cells it covers and not the picture; the night pictures sent to Yan were computed from the numbers in `Light2DRig.cs`, not drawn by it.

## Please look hard at

1. **`WorldArt.Sun.cs` `RoofMask`** (affects a normal game): invisible quads drawn first so the stencil refuses shadows there. It relies on triangle order inside one mesh and on the 2D renderer's stencil buffer (on in `Settings/Renderer2D.asset`). Wrong would look like missing shadows outside, or squares on floors.
2. **Rebuild condition in `TacticalGridView.UpdateView`** (`|| WorldArt.StaleSkin`): if it ever stayed true, the map would reload for ever. It compares what was asked for, not what loaded, so missing files should not trigger that.
3. **Wall height of double-size walls** in `WorldArt.Lights.cs` and the baked sun shadows (`s.H` became `s.MH`): correct for them, no change for single-size walls. It touches the light on Taken's Blender door, which was not compared at night.
4. **Memory:** a visited map's atlas stays loaded (about 32 MB of texture for Taken, plus its pixel copy). Marked in the code.
5. **The house's place:** its walls are tied to tiles 138-146 x 250-257 of `perimeter`. If the map moves, `HouseSkinChecks` fails; re-run `clinic.py` with the new `HX, HY`.

## Known limits

- Searched furniture has no open picture (today's double-size furniture has none either); only the stash footlocker does.
- Single-picture pieces repeat side by side, as today. The desk is wood or steel by position, not by room.
- With the look on, the clinic's tile floor shows in every kitchen-tiled room of Tier 1, and has no normal map there (a whole-map one would cost about 90 MB).
- The roof of the house is still today's grey one.

## Merging

Tried in memory against `claude/project-thread-sy0ubv` at 49054c7e (two commits I do not have: the broken columns and the floor blots):
- One conflict, text only, at the end of `ArtSource/WORK_LOG.md`: keep both parts. No code or atlas conflict.
- The merged code compiles and passes `NetWorldChecks` and `SunMeshChecks`.
- `clinic.py` and `furniture.py` were run against that branch's `skin.py`: the furniture comes out identical; in the clinic only the tile floor changes slightly, because `skin.py` no longer puts square blots on floors (an improvement: re-run `clinic.py` after merging).
- `realtime-proto` has nothing this branch lacks.

Nothing should go to `realtime-proto` before the Unity check.

## How to check it yourself

```bash
Tools/render/render.sh perimeter
```
```bash
SKIN=1 NOROOF=1 RENDER_X2=1 Tools/render/render.sh perimeter
```
```bash
cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NetWorldChecks SunMeshChecks
```
The first is today's look, the second the Blender one with roofs off (the clinic is at tiles 138-146 x 250-257, 32 px a tile). The third prints only FAIL lines and two headings when all is well.

**In Unity** (Console first): both Testing Ground entries; the house door; walking in front of and behind the bunk, shelf and tool board; a clear morning in several buildings on Medium and High; night with the flashlight; "Turn off" on a map already visited; a joined friend. The full list is at the end of `ArtSource/TO_TEST.md`.

## What comes next

1. Yan's Unity run and this review; then fixes.
2. Furniture still in today's art, by use: display counter, staff table, pool table, market stalls, fish-cleaning table, stairs; hospital, lab and church pieces belong to the dungeon dressing set.
3. Then the building walls, the third set of the first handoff's table.
