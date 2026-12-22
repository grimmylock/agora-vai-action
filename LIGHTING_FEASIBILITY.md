# Real lighting: feasibility (2026-12-07)

Asked by Yan: "REAL LIGHTING instead of the brighter sprites ... actual reactive light and shadows, the flashlight an actual light. Check how hard it would be first." Assessment only; nothing was changed in the game. Not run in Unity (this was a cloud session); everything below is from reading the code and Unity's docs.

## Short answer
Doable, and easier than "the game is 2D" suggests, because **Unity's 2D renderer already does real lights and shadows**, and the project is already on it (URP 17.5, `Renderer2D.asset`). A first version even exists: **F6** (editor/dev builds) switches on URP 2D lights (`Unity2D/Light2DRig.cs`, `GameCore/Lighting2D.cs`, WORK_LOG 2026-11-17). It has never been judged: it was written without shadow casters, and Yan's Unity runs since then compared the CPU overlay (F7), not F6. So the real work is not "build lighting" but "make F6 good, and retire the CPU overlay".
Rough size: a decent night/interior result (lamps + flashlight, walls cast shadows) is **about 4-6 working sessions**, mostly Unity-in-the-loop. Everything incl. unit shadows, co-op flashlights and optional normal maps is **about 2-3 weeks of sessions**. Main risks: shadow casters for 3/4 walls, cost with many lights, and that the harness cannot test any of it.

## How lighting works today
1. **Night/darkness = a CPU-drawn overlay**, not lights. `AtmosphereView.DrawLight*` paints a texture over the screen (~4-8 texels a tile): dark where unlit, bright near lamps, tinted warm. `Lighting.cs` + `WorldArt.Lights.cs` bake each placed lamp/campfire/ceiling/emergency light once against what stands round it (shadows by walls, sprite pixels) and sum them into a field per redraw. The sprites themselves are lit identically everywhere; "light" is just the overlay multiplying the picture. This is what cost frames in Nov 2026 (WORK_LOG 6409-6420: whole-view redraw in C#, lamp rebakes while fighting) and it is why a flashlight is "a bright area".
2. **The flashlight** = a cone in the overlay plus `Vision` (sight cone); no light object.
3. **Daylight shadows** are baked into the ground texture (`WorldArt.ComposeGround`, sun key steps every 10 game minutes) plus unit shadow shears. The ground is one composed texture per zone (y-sorted `SpriteRenderer`s for standing things: walls with cap + front face, trees, props, `TacticalGridView.PlaceStanding`).
4. **The sight mask** (what you cannot see is hidden) is a separate overlay from `Vision` LOS; it is gameplay, not lighting, and should stay.
5. **Gameplay light** (`LightMap.cs`: lit rooms, stealth 60 % when unlit) is a separate tile map. It must stay (enemies, harness, net all use it) but should be derived from the same lamp list so the picture and the rules agree.
6. **URP state:** 2D Renderer, four light blend styles, light RT scale 0.5, shadow quality default. No ShadowCaster2D anywhere, no normal maps, no custom shaders (`Shader.Find` once in the rig).

## What F6 already does and lacks
Global light (ambient, ~10 % at night), a spot light for the local flashlight, a point light per placed lamp within 36 tiles (max 32), every world SpriteRenderer swapped to `Sprite-Lit-Default` by a once-a-second `FindObjectsByType` scan (new sprites stay unlit up to 1 s; units, props, bullets pop). Missing: shadows (light goes through walls, hidden only by the sight mask), light height (a lamp lights a wall's cap and face the same), normal maps, other players' flashlights (the rig reads `Player.Current` only; the flashlight state is not in the network snapshot, `Net.cs` carries aim but no flashlight bit), a build-safe shader reference (`Shader.Find` can strip in builds), lights count/perf budget.

## Options
| Option | What it is | Result | Cost / risk |
|-|-|-|-|
| A. URP 2D lights + shadow casters (recommended core) | Finish F6: ShadowCaster2D from wall/cover data, shadowed flashlight and lamps, lit materials set at sprite creation | Real light, real shadows, reactive (doors, destroyed cover, moving props, units) | Moderate. Casters for a 200x200 map must be generated and culled; shadow cost per light |
| B. Add normal maps on top of A | Secondary textures on sprites, normal map for the baked ground | Surfaces catch light direction: the "Octopath/Hades" depth | Art cost (see below); ground needs a parallel normal texture; optional polish |
| C. Own light pass (custom renderer feature / compute) | Raycast visibility from the tile map (same data as `Vision`), draw a light buffer ourselves | Exact match to gameplay LOS, full control, pixel-snapped look | Highest cost, reinvents URP, more bugs; only if A's look or perf fails |
| D. Keep the CPU overlay, improve it | Cheaper field, flashlight cone with wall occlusion | Looks like today, slightly better | Cheap, but it is exactly what Yan dislikes: still a filter |
| E. Hybrid (recommended path) | A first; B later where it pays; keep sun shadows baked; keep `Vision`/`LightMap` for rules | | |

## Why A works here, and what is hard
- Unity 17.5 gives: point/spot/global lights, per-light shadows, `CompositeShadowCaster2D` (merges child casters), a public `ShadowShape2DProvider` / `ShadowShape2D.SetShape(vertices, indices, Lines)` API to set shapes from code (docs 6000.6; check that 6000.5.6 has it: the Unity 6.5 shadows pages exist), light blend styles already configured.
- **Casters from data, not editing.** We own the tile map. Merge wall/solid cells (`TileType`, same pass as `CoverWrap`) into rectilinear outlines per building/block, one composite caster per region, only within ~40 tiles of the player, rebuilt on `WorldArt.Refresh` (already fired when a prop moves or a wall breaks, `Lighting.Invalidate` hooks there today). Low cover (vaultable) should not cast; tall cover and walls do.
- **3/4 view is the real design problem.** Walls are drawn as a cap that rises over the cell behind plus a front face. A 2D shadow caster is a flat footprint. A light south of a wall should light the face and put the cap in shadow; a light north should leave the face dark. Footprint casters at the wall's base line plus a per-light "height" fake gets most of the way; expect a few tuning rounds with Yan's eyes. Interiors (the many dungeons) are the easy, high-value case: dark rooms, hard shadows, the sight mask already hides leaks.
- **Sorting:** sprites use `sortingOrder` = foot row (y-sorted), which works with lit sprite shaders. The units' `HeldWeaponView` hands/guns, ragdoll pieces, effects (`CombatFx` pixelfx) must be assigned lit or unlit on purpose. Overlays, fog, rain, the sight mask stay unlit (already separated by `SortTop-40`).
- **Look:** smooth light on pixel art is mushy. Fix with the light RT scale (0.5 now; pixel-snapped lower), banded falloff, or a light-buffer posterize pass. Needs one renderer feature (small).
- **Day:** sun shadows are baked and fine. Do not move day to real lights; only dusk/night/interiors/storm get lights. The global light replaces `Atmosphere`'s darkness; the colour grade (F8) must be checked against it.

## Performance (the game has had stutter)
- URP 2D cost scales with (lights x shadow casters x screen). Budget: **1 shadowed flashlight per player, ~6-8 shadowed lamps near the camera, the rest of the (max 32) lamps unshadowed small points**, light RT at 0.5, lamps beyond the view culled by us. Shadows off for lamps far from the screen.
- Remove the per-second `FindObjectsByType` scan: assign the lit material when `PlaceStanding` creates a sprite (one shared material, SRP-batcher friendly).
- Replacing `AtmosphereView.DrawLightFine` + `Lighting.Field` + lamp bakes (the CPU sum that already cost frames) should be a net **saving**; the GPU work is the new cost. Only a Unity profile in a Development build tells which wins; Editor Mono numbers are ~10x pessimistic (perf_notes). `Perf.cs` sections exist for the rig.
- Caster rebuild must be incremental (per building) and never run in the tick path that was just fixed.

## Co-op / network
- Lights are cosmetic: each client draws its own; nothing about lights goes through the snapshot except one thing: **the other players' flashlights** need an on/off bit (aim is already sent, `Net.cs:159`). Light2DRig must loop `Player.All`, not `Player.Current` (project rule 9).
- Gameplay light (`LightMap`, stealth) stays host-authoritative on the CPU. Keep it from the same lamp list so clients and host agree. Risk: the picture shows a lit spot the stealth rule treats as dark (or the other way). A short audit pass fixes it.
- Sight mask stays per client (`Vision`).

## Art impact
- **Option A needs no art change.** Sprites keep their colours; faction colours stay readable as long as the ambient is not too dark (hard rule 3: lighting may tint and darken, never recolour: lit shader multiplies, fine; avoid additive coloured lights over suit colours; tune the global).
- **Normal maps (option B)** are the only art cost. Walls, props and trees from the atlas (`world_atlas`), units (32x32 armour sheets, Pixel Lab/SpriteCook creatures, bosses) each need a companion map; the ground is composed at runtime, so its normal map is composed too (same code path as `ComposeGround`, double memory). Cheap path: generate maps from sprite height heuristics with a Python script (no credits). Better path: Pixel Lab `create_normal_map` (credit cost, **not spent**; state cost before any use, project rule). Suggest: ground + walls + a few props first, units last or never (units lit flat still read well in 3/4 pixel games).
- Secondary: bosses/animation clips (`BossArt` .bytes) are loaded as textures at runtime; adding secondary textures there is custom code, another reason to defer.

## Risks (ranked)
1. **No harness coverage.** `Unity2D/` is excluded from the harness; every iteration needs Yan's Unity run (a compile error already happened once, WORK_LOG 6407). Mitigate: small stages, each ends with "press F6, look at this one room", logs via `Perf`.
2. **3/4 walls look wrong at first** (face/cap lighting); needs art-eye tuning.
3. **Shadow cost** with many lights/casters; stutter history. Budgeted above; measure in a Development build.
4. **Look vs pixel art** (mushy gradients); needs the posterize/pixel-snap step.
5. **Visual vs gameplay light disagree.** Audit stage.
6. **Duplicated lighting systems** while both exist: Lighting v2 overlay and URP lights; ship one. Plan removes the overlay at the end (F7 path), keeps `Vision` mask and `LightMap`.
7. Build-only issues: `Shader.Find`, stripped shaders; reference a material asset instead.

## Recommended path and stages
**E: hybrid, A first.**
0. *Baseline (0.5 session + Yan 15 min).* Yan runs the existing F6 in the Gaunt cave and a lit interior, sends `[PERF]` lines and a screenshot of what bothers him. Cheapest way to learn his taste and the GPU cost before any new code.
1. *Shadows (2-3 sessions).* Wall/solid-cell outlines -> composite shadow casters around the player; shadows on the flashlight and nearest 6-8 lamps; lit material set at sprite creation (kill the scan); budget and culling; global light replaces the night overlay when the new path is on. Exit: a dark interior where the flashlight cone is blocked by walls and lamps cast room-shaped light.
2. *3/4 pass and look (1-2 sessions).* Light height per light, face/cap handling, light RT pixel-snap/posterize, flicker, warm/cold colours, rain/fog interaction, colour grade check.
3. *Co-op and gameplay coherence (1 session).* `Player.All` flashlights, flashlight bit in the snapshot, `LightMap` from the same lamps, audit stealth vs picture.
4. *Retire the old path (1 session).* Delete the CPU overlay and lamp bakes (`Lighting.cs`, `WorldArt.Lights.cs` bake, `AtmosphereView.DrawLightFine`) keep the sight mask; F6/F7 become one setting plus a "lighting quality" option.
5. *Optional: normal maps and unit shadows (3-6 sessions).* Ground + walls + props first; unit cast shadows from lamps by small casters on units; credits only with Yan's go.

## What Yan should decide
1. Scope: lights only at dusk/night/interiors (recommended), or also day (day would need real sun lighting and a reworked baked shadow system, a much bigger job)?
2. Normal maps: yes/no, and for what (recommend: later, ground and walls first, procedural; Pixel Lab credits only after he approves a price).
3. Should units cast shadows from lamps/flashlight (nice, extra cost)?
4. Performance target and the minimum machine: it sets the number of shadowed lights.
5. OK to remove the current CPU night overlay once the new one passes his eye (recommended), accepting that he is the test loop?
6. Does he want Stage 0 first (run F6 and tell me what he sees)? Recommended: yes.

---
## Yan's decisions (2026-12-07) and the revised plan
1. **Real sun by day too** (not just night). 2. **Normal maps: yes** (ground and walls first). 3. **Units cast shadows from lamps and flashlight: yes, all units** (players, NPCs, mutants). 4. **Spec:** his PC is an RTX 4060 Ti + Ryzen 5 5600G; lower spec is better, graphics options are fine. 5. **OK to delete the CPU night overlay** once the new look passes. 6. Stage 0 (F6 run) postponed: he is away from the PC.

What the sun decision changes (my assessment, not yet tried):
- URP 2D has **no directional light and no height-based shadows**: a Point light's shadow is a flat extrusion away from the light. A far point light can fake a sun direction, but shadow length would not follow wall height or time of day. So the sun needs its own shadow pass: extrude each caster by its tile `Height` along the sun vector (we already know the sun angle, `WorldArt.SunKey`) into a small shadow render texture that multiplies the ground and the sprites. Done on the GPU this **replaces the baked CPU sun re-bake** (`ComposeGround` every 10 game minutes, the cause of the 0.2 s freezes in perf_notes), so it should be a perf gain, and shadows then move smoothly with the clock.
- Normal maps then need a sun direction too: a simple custom lit shader (or a far light) feeding sun + lamps into the normal-map shading. Starting point: ground and walls only.
- Unit shadows: each unit casts a small ShadowCaster2D (footprint ellipse) for lamps/flashlight, plus a sun shadow from its silhouette, replacing today's shear in `CastShadows`. Needs a graphics option (off/low/high) since it is the main extra cost with many NPCs.
- Graphics options (suggested): lighting quality Low (unshadowed points, baked sun as today), Medium (shadowed flashlight + 4 lamps, GPU sun), High (all shadows, unit shadows, normal maps). Low keeps the game playable on weak PCs.

Effort goes up: sun pass +2-3 sessions, normal maps +3-4 (ground map composed beside `ComposeGround`, wall maps from the atlas, a script to generate them), unit shadows +1-2. Total about 4-5 weeks of sessions. Order: stage 1 (casters + shadowed lamps/flashlight), GPU sun shadows, normal-mapped ground/walls, unit shadows, retire overlay and CPU sun bake, graphics options.
