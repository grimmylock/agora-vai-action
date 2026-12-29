# Handoff: making game art in Blender (2026-12-28)

For a second Claude Code session with this repo and none of the earlier chats or project memory.

## Paste this into the new session

> Read `HANDOFF_BLENDER_2026-12-28.md` on branch `claude/project-thread-sy0ubv` of grimmylock/agora-vai-action (fetch that branch; the file and the Blender code are not in `realtime-proto` yet), and `CLAUDE.md`. Then make the first set it proposes, the Medic's House in Bonfire Village, on your own branch. Before building anything, show me pictures of the models and let me choose. Use the ponytail skill for code.

If Yan attached `blender_handoff.zip`, unzip it into an empty folder: `examples/` and `references/` are the pictures named below.

## What exists

The "Taken" dungeon (Hatch Tunnels, map `taken_tunnels`) remade in Blender as a second version you reach from the Testing Ground. The original is untouched. **Never run in Unity yet**; everything was checked with the harness and offline renders.

| File | What it is |
|-|-|
| `ArtSource/blender/skin.py` | The whole generator: every model, the light, the grain, the atlas packing |
| `ArtSource/blender/one.py` | Renders one prop next to today's sprite, to iterate on a model |
| `ArtSource/blender/taken_rock.txt` | The dungeon's tile map, dumped with `DUMPROCK=` |
| `Assets/Scripts/GameCore/WorldArt.Skin.cs` | Swaps sprites by name while the Blender version is on |
| `Assets/Resources/Sprites/skin_blender{.bytes,_n.bytes,_meta.txt}` | The atlas, its normal map, its sprite table |
| `Assets/Resources/Sprites/Props/blender_*.bytes` | Lamps and beacons, which the view draws itself |

These are the Taken files. **Do not rebuild or edit them**; make your own set beside them.

## Setup

```
python3.11 -m venv /tmp/bl && /tmp/bl/bin/pip install "bpy==4.5.*" numpy pillow scipy   # no desktop Blender needed
apt-get update && apt-get install -y dotnet-sdk-8.0                                     # harness and renders
Tools/render/render.sh taken_tunnels                                                    # also packs today's atlas into Tools/render/_render
/tmp/bl/bin/python ArtSource/blender/one.py Tools/render/_render crate.png              # one prop, seconds
/tmp/bl/bin/python ArtSource/blender/skin.py Tools/render/_render                       # the whole Taken atlas, 1-2 min
SKIN=1 RENDER_X2=1 Tools/render/render.sh taken_tunnels                                 # the map as the game draws it, 2 px a map px
cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts                          # harness
```

Render switches: `VIEWLAMPS=1|2` (lamps, alarm off / on), `OPENDOOR=1`, `NORMALS=1`, `GAME=1 LIGHTS=x0,y0,x1,y1` (the game's Low lighting), `DUMPAT=x,y,r`. In the render PNG, image row = map y.

## How a picture gets into the game

- **The game's view:** screen up = ground y + height. Every mesh is sheared (`y += z`) and seen straight down by an orthographic camera (`emit` and `render` in `skin.py`).
- **Same name, same canvas, same pivot** as today's sprite. `sprite()` reads today's canvas and drawn box and builds the model to that footprint, so collision, loot and layout do not change. Props are 2 px a map px (`s = 2` in the meta line), floors 1 px.
- **Normal maps** are rendered alongside, softened (`normals_png`), and used by the Medium and High lighting in Unity (`Unity2D/`, which the harness does not compile). Low lighting is `WorldArt.Lights.cs`, which the renderer can show.
- **Collision** follows the tiles. Where Taken draws curved rock, `WorldArt.RockAt` uses the same curve for walking and bullets. Pixels under half opacity are ignored by bullets and light, which is why the baked prop shadow is 36 % black.
- **Co-op:** the host's choice of version rides the snapshot (`Net.cs`, `Snapshot.Blender`). Anything new needs the same and a harness round-trip check (see `TakenSkinChecks` in `Tools/compile_check/test/Program.cs`).

## Yan's rules from these rounds, in his words

- "the walls do no need to be straight like that, they can have curves, do not follow the sprites exactly, right now everything seems to be made out of squares"
- "we need everything to be adapted to and make sense not only copied from the sprites"
- "the small brick wall in the middle of the cavern walls makes no sense, and the lights are not complete"
- Wall tops and sides must read as the same material ("the top of them looks a bit unnatural compared to the sides").
- "floodlights are all facing down and it makes no sense, they need to light up the corridor": every light has a visible lamp that points where it lights.
- "they look worse [...] the preview you made look better and more detailed"
- Show choices as pictures and let him pick before building them in.
- Yan leans towards moving everything to 3D. Mutants, bosses, players and people are **undecided**: do not start on them.

## Mistakes already made, so you don't repeat them

| What went wrong | Fix | Picture in `examples/` |
|-|-|-|
| Walls built tile by tile came out square | One curved rock mass for the whole map, then cut per tile | `rejected_1_square_walls.png`, fixed in `tunnels.png` |
| Lamps and a brick wall copied from the old sprites | Model what would really be there, with its cable and mounting | `door.png` |
| Floodlights faced the floor or the player | Heads three quarters on, edges kept level (a truly turned box reads as tipped under the shear) | `rejected_2_floodlights_facing_down.png`, `floodlights_last_two_versions.png` |
| Props muddy and speckled next to the first test | Grain one **map** px (not picture px), the test's light (`PSUN`), warm wood, baked shadow | `rejected_3_muddy_props_and_fix.png` |
| Pick sheets drawn at 12 px a map px, the game draws 2 | **Show Yan game pixels** (enlarged with nearest neighbour), never a high-resolution beauty render | `worked_example_crate.png` |
| Atlas outgrew 4096, rock slices cut off | Trim empty rows; `assert` on both | |
| Glow drawn away from its lamp | A light's glow is drawn at (x, y - height): set it from the model's lens | `lamps_dark.png`, `floods_lit.png` |

`first_test_approved.png` is the picture Yan liked. `door.png`, `lift_room.png`, `lab_corridor.png`, `tunnels.png`, `arena.png`, `lamps_day.png` compare today with Blender in place; they are the current state, and Yan has not yet judged the last round of them.

**Worked example:** the crate is `b_crate` in `skin.py` (a dark core, three boards with gaps, corner posts, rails, one diagonal, four lid boards, nails), built by `sprite('p_crate_0', b_crate, 2)`. `one.py` renders it.

## Project rules

- Read `CLAUDE.md`. Original names only. Art credits (Pixel Lab) are paid: say the cost and wait; this work needs none.
- Branch from `claude/project-thread-sy0ubv` (it sits on `realtime-proto` 097da4f2). Never push `main`. No pull requests unless asked. Nothing is merged to `realtime-proto` before a Unity check.
- Use the ponytail skill. Co-op with a harness check from the start. Put everything unverified in `ArtSource/TO_TEST.md`, and log in `ArtSource/WORK_LOG.md`.
- Reference notes for a kind of place go in `ArtSource/BUILDING_REFERENCES.md` before you build it.
- A green harness is not a Unity run. Say so.

## Proposed first set (a proposal, Yan can change it): the Medic's House

The stucco house in the starting village (map `perimeter`, tiles about 138-146 x 250-257; authored at `TierMaps.cs` "Medic's House", plan `Clinic` in `InteriorPlans.Generated.cs`). Yan sees it on every new game, it is small, and it shares no model with Taken. It is stucco rather than the brick or concrete first suggested, because this is the building the player actually visits.

Pieces (`references/medics_house_sprites.png`): stucco walls (`w_stucco_*`, hundreds of autotile variants, so generate them in a loop), window, door closed and open, two medicine cabinets, bookshelf, footlocker, sink, fridge, three cots, floor. Today: `references/medics_house_today.png` and `village_today.png`.

How to wire it without clashing with Taken:
1. New `ArtSource/blender/clinic.py` writing `skin_clinic{.bytes,_n.bytes,_meta.txt}`. Reuse the functions of `skin.py` the way `one.py` does.
2. `WorldArt.Skin.cs` has one `SkinZone`. Turn it into "zone and atlas name" for two entries. This file, `Net.cs` (line with `SkinZone`) and `TestingGroundUI.cs` are shared: keep those edits small.
3. A Testing Ground entry next to "Taken - BLENDER VERSION".
4. Sprites are swapped by name over the whole map, so while the entry is on, every medicine cabinet, cot or stucco wall on the Tier 1 map changes too. That is fine for a preview; limiting it to one building would need new code.

What the house is, for reference: a village medical post run by one person. Whitewashed walls over plaster with a red band, a wooden door, a few metal cots, a glass-fronted enamel cabinet, a sink, an old rounded fridge. The plan asks for white tile, but today's render shows a bare grey floor: check which the game really shows before copying either. Links (from a search; I could not open the pictures, so check them yourself):
- 1950s enamel and glass medical cabinet: https://www.chairish.com/product/29106246/mid-century-industrial-medical-cabinet-on-casters-attributed-to-simmons-or-geneva-circa-1950s
- 1930s white enamelled cabinet: https://1stdibs.com/furniture/storage-case-pieces/dry-bars/tall-1930s-medical-storage-cabinet-white-black-enameled-steel-glass-door/id-f_14528212
- Interior of a Soviet hospital train (cots, fittings): https://resource.nlm.nih.gov/101405870
- Abandoned village clinic with furniture left in place: https://www.urbanexploration.nl/?p=16601
- Search Wikimedia Commons for "фельдшерско-акушерский пункт интерьер" (village medical post interior).

## What is left to make

Counted from the 53 real maps (`PROP_USE=1` with the renderer). Counts are placements and rounded; variants are grouped.

| Order | Set | Contents (tiles or placements / maps) | Note |
|-|-|-|-|
| 1 | Medic's House | above | first set |
| 2 | Furniture | footlockers 300/28, armchairs 280/26, lockers 270/41, tables 240/30, bunks 210/23, shelves 190/30, cots 180/23, stoves 170/20, desks 120/38, then benches, stools, beds, workbench, radio, map table, bar counter, toilet | small objects, reused everywhere |
| 3 | Building walls | concrete 90k/35, plaster 29k/23, brick 2.3k/10, stucco 2.3k/16, plank 3.7k/16, metal 4.7k/19, plus hull, container, junk, sandstone, gothic | the biggest visual change; one material at a time |
| 4 | Dungeon dressing | lab benches, vats, terminals, consoles, pipes, altar, pews, columns, tombs | per dungeon |
| 5 | Street props | debris 8.8k/29, crates 4.5k/50, tyres 3.1k/19, fences 4.5k/17, sandbags 3k, barrels 1.5k/45, jersey barriers, lamp posts, engines, antennas, poles, fuel pumps | |
| 6 | Vehicles | wrecks 1.9k/24, buses, APC, vans, watchtowers | few models, large |

**Stays 2D unless Yan says otherwise:** trees, bushes, reeds, grass, ground, loose rocks in the wild. **Undecided, not work:** mutants, bosses, players and people.

## What a Unity check has to cover

No red in the Console, with every lighting level (F6 and Options); doors open and close; the alarm turns lamps red and floodlights on, and their light points the way they do; entering hitch and memory with the extra atlas; units sort correctly behind curved rock and props; a joined friend sees the same version; the original map looks unchanged after leaving.

## Walls and other repeated pieces: never one sprite per tile (measured 2026-12-29)

Unity keeps graphics memory for every **different** sprite it draws (likely a GPU buffer each; the cause is inferred, the numbers are measured). The first Taken walls cut one picture per tile: 4,334 sprites, about 510 MB more graphics memory than the original map. Drawn as runs of up to 16 tiles (about 1,400 sprites) the gap fell to 207 MB, with no visible difference.

- Join neighbouring pieces into one picture when they share a sort line (`skin.py` walls: `r_rock_*`; the view: `WorldArt.DrawnAs`).
- Or reuse the same few sprites many times. A unique picture for every tile is the costly case.
- Aim for hundreds of different wall sprites on a map, not thousands, and measure `Profiler.GetAllocatedMemoryForGraphicsDriver` against the original.
