# How maps and mutants are made in Blender (guide for any new chat)

Written 2027-01-02 from the other account's code and notes, when it was running out of usage (Yan: "study how the other account makes the maps and mutants ... we'll continue through here after").
Read CLAUDE.md first (rules 4, 4b, 11, 12 decide the art). Older detail: `blender/maps/HANDOFF_MAPS_2026-12-29.md` (method and memory limits; its "where the game stands" table is out of date).

## Where the work is
| Branch | What | State |
|-|-|-|
| `claude/blender-maps` | map art: `ArtSource/blender/`, `skin_*` sheets, `WorldArt.Room/Over/Skin.cs` | every dungeon and the six old open maps converted; harness only, not run in Unity |
| `claude/mutants3d` | mutants and mutant bosses on 3D bodies: `ArtSource/mutants3d/`, `Live*.cs` | behind Testing Ground switches, off by default; only partly Unity-checked |
| `claude/project-thread-1dk9z9` | new overworld LAYOUTS (test maps `perimeter_test`, `valley_basin_test`), map drawings in `ArtSource/maps/` | layouts are decided there, looks in blender-maps |
| `claude/project-thread-rfsv7y` | this guide and `blender/places/` (previews of signature places) | pictures only |

The other account may still push to its two branches. `git fetch` first and merge into your own side branch.

## Setup (a fresh cloud container)
```
python3.11 -m venv /tmp/bl && /tmp/bl/bin/pip install bpy==4.5.* numpy pillow scipy
apt-get install -y dotnet-sdk-8.0
export PATH=/tmp/bl/bin:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1      # the render scripts call python3 and need scipy
Tools/render/render.sh perimeter                                 # once: builds the harness renderer
```

## Maps

### The method
- Everything built is modelled from EXACT SHAPES in Python (boxes, rods, turned profiles, slabs), not sculpted. Each thing is a function `thing(m, v=0)` that adds to a `style.Model`.
- `blender/style.py` is the only place that says how anything looks: 64 px a tile (4 px per map px, 16 map px a tile), drawn 2x finer and averaged, painted texels in 8 steps on a colour ramp per material, brightness bands floor < wall < prop < fire, no outline, no pixel filter. A model only names materials (`m.solid('brick')`). The list is `style.MATERIALS`.
- Axes: x east, y north, z up. The picture shows height straight up (picture up = y + z).
- Natural rock is never tile pieces: `rooms/cavewall.py` rounds the whole map's outline and models one surface.
- Long things (road, stream, cutting, track) are modelled along their own line: `rooms/lay.py` (not wired into the game yet).

### The scripts (`ArtSource/blender/rooms/`)
| Script | Does |
|-|-|
| `ward.py`, `depths.py`, `things.py`, `outdoors.py`, `hospital.py`, `shells.py` | the pieces. `python outdoors.py <work dir> [job ...]` writes one `<job>.npz` each; no job lists them |
| `cavewall.py <dump> <work> <map>` | rock walls for a whole map |
| `pack_map.py <dump> <work dirs> <map>...` | one dungeon's sheet `skin_<map>{,_n}.bytes` + `_meta.txt` |
| `pack_over.py <dump> <work dirs>` | the shared sheets of the open maps (`skin_over*`) |
| `names.py` | which of our pieces stands for each of today's sprite names (a new look needs a line) |
| `review.py` | day / broken / normals review picture; checks the brightness bands in greyscale |

`<dump>` is the finished maps as the game builds them: `dotnet test.dll mapdump <dir> [map...]` (the harness build, `Tools/compile_check`). Dump again and pack again whenever a plan changes (`MapArtChecks` fails otherwise). The converted maps are the list `Maps` in `WorldArt.Room.cs`; open maps are `pack_over.MAPS` + `OpenMapArtChecks`.

### Steps for one map or room
1. Search references for the kind of place and write the principles in `BUILDING_REFERENCES.md` (rule 4b).
2. Render today's picture of the spot: `SKIN=1 RENDER_X4=x0,y0,x1,y1 RENDER_HOUR=12` with `Tools/render` (64 px a tile).
3. Model in this order: floor, walls and doors, lamps, furniture, special props. A room goes into the game only when all of it is converted (rule 12).
4. Show Yan old beside new at real game pixels. Wire nothing before his yes.
5. Pack, run the harness (`MapArtChecks`, `OpenMapArtChecks`), list what is unseen in `TO_TEST.md`.

### Previews of a place before any layout exists
`blender/places/kit.py` models a whole signature place (ground and all) and puts today's game picture above it:
```
/tmp/bl/bin/python ArtSource/blender/places/kit.py map3.py <out dir> [place ...]
```
`map3.py` to `map7.py` hold the 15 places drawn so far. About 4 to 10 minutes a place on 4 cores (forests are the slow ones). `kit.py` run from the repo root; the map file name is relative to `places/`. These are MODEL PICTURES: no collision, no tile plan, not in the game. To make one real, its pieces go through the pipeline above on an approved layout.

### Memory limits (measured on Yan's PC, see the 12-29 handoff)
Never one sprite per tile (Taken cost +510 MB that way, +207 MB after). One sheet per map or kit, at most 4096, loaded a step per frame.

## Mutants

### The method
- Creatures are SCULPTED or built as one closed skin, using the Blender skills (rule 11). The ones Yan approved are simple closed low-poly bodies (about 700 to 900 triangles) built from rings by anatomy, with the horror painted on the skin.
- One folder per creature in `ArtSource/mutants3d/<name>/`: `body.py` (the skin, through `shell.py`; it stops on an open edge), `paint.py` (texture 128 or 256 square; `FLAT=1` for the game, which paints no light in), then an `export_*.py` that writes the game files.
- Example, the Blind Maw (run in `ArtSource/mutants3d/`): `blind_maw/body.py <out> 1.55` (length in tiles), `FLAT=1 blind_maw/paint.py`, `export_maw.py`, which writes `Assets/Resources/Models/live_maw_{mesh,skin}.bytes`.
- The game poses the mesh every frame (`LiveMaw.cs`, `LiveGaunt*.cs`, `LiveProwler.cs`, bosses `LiveElder*`, `LivePallidElder*`, `LiveEel*`, `LiveOrderly*`), view only. Shared: `LiveRig.cs`, `BossScene*.cs`. Films and checks: `Tools/compile_check/test/BossFilms.cs`.
- Walk before attacks. Checks that were used: planted feet drift under 0.05 tile at real speed (`feet.py`), limb length exact and girth within 15%.

### Order Yan approved things in
Grey body, then paint, then movement, each waiting for his OK. One creature at a time.

### What Yan rejected, and what he chose
| He rejected | He chose |
|-|-|
| a dog model that was detailed and complex ("sometimes less is more") | a new, simple closed body |
| sprite-like copying of the old drawing ("recreated the drawing in 3d but did not create the creature itself") | build the creature, not the drawing |
| the pixel filter with a hard black outline | painted model drawn straight, smooth edges, own skin darker at the edge |
| 14 and 42 degree cameras | 30 degrees |
| runs that were a dog's gallop | Gaunt crawls low and fast; Prowler trots (gallop kept as a second switch) |
| strips whose feet slid | frames chosen by distance walked, then posed live |

Bosses: glowing bullet-hell sprites, thrown lab equipment and ripped-up floor slabs for the brain fight were all rejected. Do not push ideas he did not ask for.

### Map art: what Yan rejected
- Copies of the old sprites ("design each thing to fit the place"). Straight square walls ("everything seems to be made out of squares").
- Wall tops that read as another material than the sides. Lamps that do not point where they light.
- A beauty render judged at high resolution; a smooth 3D look (he chose the pixel-painted one). Soft dirt blotches.
- Landmarks or entrances dropped alone on open ground: "an actual cave in a wall not a random rock pile". No road leads to a hidden cave.

## Skills (`.claude/skills/`, index and licences in its README)
| For | Skills |
|-|-|
| sculpting and creatures | `blender-director` first, then `creature-artist`, `sculpting`, `retopology`, `rigging`, `animation`, `body-horror-style`, `horror-style`, `pixel-art-style` (creatures only) |
| boss fights | `game-bosses`, `design-action-combat` (written for web games: take the method) |
| fitting a model to a drawing | `multiview-fit-loop` (needs opencv) |
| finding more | `find-skills` (`npx skills add vercel-labs/skills --skill find-skills`); read a skill's files before installing |
| levels | `level-design` |

No paid art credits are used anywhere in this pipeline.

## What is unfinished
**Maps (`claude/blender-maps`)**
- Nothing converted since the Taken check has been seen in Unity by Yan.
- Step A kit for the new maps (road, stream, Cutting, track in `lay.py`) is pictures only. Its notes for the layout side are at the end of `WORK_LOG.md` on that branch: the track stops at the depot fence, culvert pipes stand beside the road, the west bank touches the track, a square block of marsh at the east edge.
- Its overnight list: finish the Perimeter, the drain's inside, map 2 pieces, then dress `valley_basin_test`. Check that branch for how far it got.

**Newer than this guide's reading** (pushed during the night, not read or checked here): on `claude/blender-maps` the new Perimeter dressed and wired (`0fc0a968`, `7ae27e1d`, so `lay.py` is now used) and tools for map 2 (`6fbab38e`); on `claude/mutants3d` a live Mind Weaver. Read their commits first.

**Mutants (`claude/mutants3d`)**
- `maps/renders/mutants3d/verdicts.txt` (the other account's own marks): Ward Crawler, Orderly swarmer and Void Weaver "needs work".
- Live mutants and live bosses are switches, off by default.
- `plans/LIVE_BOSS_ATTACKS.md`: ranged and special attacks on live bodies, planned, not built.

## Proof that the scripts reproduce the game's art (2027-01-02)
- Map: `outdoors.py` watchtower, tractor, bus, blue stall and flatcar re-rendered and compared with `skin_over_things.bytes`: pixel identical.
- Mutant: Blind Maw mesh re-exported: identical. Its skin with TODAY's `paint.py` differs (the painter changed after the game skin was made); with the folder as of commit `6372e17a` and `FLAT=1` it is 99.96% identical. So re-exporting the Maw today changes its look a little.
