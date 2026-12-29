# Handoff: remake every prop in Blender, in the style of the first preview (2026-12-29)

For Yan's other Claude account, the **props** window. It runs unattended overnight. A second window does mutants: stay on your own branch and off its files.

Yan, in his words: "make a handoff file for the other acount to remake all our props with blender, i mean all of them in the style of that one first preview you made".

"The first preview" is `first_preview.png` (right half), made by `first_preview.py`. Reading it that way is an assumption from the earlier thread; it is the picture he called better and more detailed. Setup, how a picture gets into the game, and past mistakes are in `HANDOFF_BLENDER_2026-12-28.md` (in this zip) and are not repeated here. Read `CLAUDE.md`.

## Start

1. Fetch `claude/eager-goldberg-wchiht` (your furniture and Medic's House) and `claude/project-thread-sy0ubv` (Taken, latest 49054c7e).
2. New branch `claude/blender-props` from `claude/eager-goldberg-wchiht`, then merge `origin/claude/project-thread-sy0ubv`. One text conflict is expected at the end of `ArtSource/WORK_LOG.md`: keep both.
3. Copy this note, `PROPS_LIST.md` and `first_style.py` into `ArtSource/blender/props/`. Commit and push.

## How to work tonight

1. **Style test first: batch 0** (crate, rustbarrel, jersey, sandbags, tires, lockers). Four of them are in the first preview, so compare side by side. Be honest with yourself, list every difference, redo until it matches. Commit.
2. Then batch by batch through `PROPS_LIST.md`, in order. **Models and pictures only. Nothing is built into the game** (no atlas in `Assets/`, no C# changes) until Yan has seen it.
3. **Do not stop to ask.** Write every question into `ArtSource/blender/props/QUESTIONS.md`, take the safest default or skip the prop, and go on.
4. For each batch: one contact sheet, `maps/renders/props/batch_NN.png`, each prop **next to today's**, at game pixels (2 px a map px, enlarged only with nearest neighbour), all variants, sides and open states, with a player sprite for scale. Under each, your own verdict: **keep / fix / redo**, and why. Fix your own "redo" ones once before moving on; what still fails stays marked redo.
5. **Commit and push after every batch**, tick the list, add a line to `ArtSource/WORK_LOG.md`.
6. In the morning Yan should find: `maps/renders/props/README.md` with one line per batch (done, counts of keep / fix / redo, open questions). Keep it current after every batch, so stopping at any point leaves it true.

## The style, pinned down

Taken from `first_preview.py` (working code) and compared with what exists now.

| | First preview (target) | Taken now (`skin.py`) | Your furniture (`furniture.py`) |
|-|-|-|-|
| Density | 2 picture px per map px | same | same |
| Camera | shear `y += z`, straight down, ortho | same | same |
| Light | direction (-.5, .25, .83), `albedo * (.62 + .55 * max(0, n·sun))`: tops and left faces bright, fronts and right sides dark | same (`PSUN`) | same base |
| Edge | the shape's own outline at x0.55 | 0.55 (0.4 on stone) | check |
| Wear | flecks 1x1 map px x0.86 (10 %); blots 3x3 map px x0.84 (28 %); streaks 1 wide x 7 tall x0.88 (14 %) | flecks x0.87, blots, a few bright flecks x1.2, no streaks | grime 0.7, house 0.45 |
| Foot | no darkening up the height | `ao=False` | check |
| Shadow | down and half as far right, up to 5 map px, floor x0.70 | same shape, baked at 36 % black (keep 36: under half, so bullets and light pass) | softer |
| Depth | props squashed to 0.6 of their ground depth (`squash`) | built to today's footprint | to today's footprint |
| Bevels | planks jitter .15; posts bevel .3; jersey .5; sandbags 1.7 with jitter .35 (map px) | similar | rounded boxes |
| Wood | `4a3424 6b4b30 86603c 9c7448` | adds a darker `2e2119` | own set |
| Other colours | barrel `5d3a2a 7a4a2e 8f5a32 6a4330`, bands `47302a`; concrete `8f8c80`, paint `b8922e`; sand `8a7a52 99885c 7d6e4a` | | |

- `style_reference.png` shows today, Taken, the preview's wear, and that wear without blots. `first_style.py` renders it. The differences in wear are small: most of what made the preview read well is **separate modelled pieces** (each plank, brick and bag its own object with a gap and a bevel), warm colour and clear top / front contrast.
- **A conflict to know about.** The furniture fix list asked for no square noise (`grime=0`) and Yan disliked square blots on floors. The first preview has wear on its props. For batch 0, use the preview's wear and add a second sheet without the 3 px blots, so Yan picks in the morning. Never put blots on floors.
- Do not edit `skin.py` (the Taken files). Put the shared look in one new module, `ArtSource/blender/props/style.py`, that builds on `skin.py` the way `clinic.py` does.

## Rules for every prop

- Design it for what it really is, not a copy or extrusion of the old sprite. Check real references before an unfamiliar one.
- Props are built from exact shapes (no sculpting; that is for creatures only).
- Same footprint, drawn box, pivot, collision, loot and open / on / tipped states (`sprite()` reads today's canvas).
- Variety: never more than two alike close together. Keep at least today's number of variants.
- Judge at game pixels only. Never show Yan a high-resolution beauty render.
- Original names only: no real brands or models. No paid art credits are needed.

## What exists, and how it combines

- **Taken** (`PROPS_LIST.md` column "Exists"): crate, rustbarrel, rubble, rock, block, pillar, stash footlocker. Columns are OK'd by Yan; the rest he has seen but not signed off one by one. Re-emit them through your style module (import the builders, do not edit them).
- **Your furniture** is under review. `furniture_fix_list.md` and `furniture_review.png` are the fixes (side views first: they read as slabs; toilets, sinks, bathtubs). Those fixes still apply, except that the wear rule above replaces its `grime=0`. Keep what was marked green, redo the rest inside batches 4 to 10, in the preview style.

## Later, when Yan approves the pictures (not tonight)

- One shared atlas for all props, `skin_props`, worn on every map, replacing `skin_furniture`; only walls and other one-place pieces keep their own atlas. All 800 pictures at 2 px a map px are about 1.5 million pixels before shadow padding (my estimate): colour plus normals should fit 2048x2048 each, about 34 MB loaded once. State the real number as it grows.
- Behind the Blender switch, co-op synced (`Snapshot.Blender`), harness checks per set, `ArtSource/TO_TEST.md`.
- **No Unity result exists yet** for the Blender look. A check of Taken was requested on Yan's PC; do not assume it passed.
- Never push `main` or `realtime-proto`, no pull requests.
