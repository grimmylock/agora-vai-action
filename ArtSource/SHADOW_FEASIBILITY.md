# Shadows: what is possible (2026-12-10, before building anything)

**Two shadow systems exist today:**
- **The sun (by day):** `SunShadowView` + `WorldArt.BuildSunMesh`. Each standing atlas sprite is sheared onto the ground from its own silhouette, so props already get *shaped* sun shadows. Units get a soft blob that leans away from the sun (TacticalGridView.cs:135-139). Units do **not** get a silhouette sun shadow.
- **Light shadows (night, lamps, the flashlight; Medium/High only):** `Unity2D/Light2DRig.cs`.
  - Walls are merged into rectangles.
  - Each prop is a rectangle "a third of a tile deep" at its feet (`BuildChunk`).
  - Each enemy is a 0.5 x 0.3 box at the feet (`UnitCasters`).
  - **This is the "squared, no shape" look.**

Everything sits on one sorting layer, `Default` (ProjectSettings/TagManager.asset; the code sets only `sortingOrder`). URP 17.6.

## (a) Objects shadow themselves when lit from below or the side
**Why:** URP 2D throws a shadow away from the light, on the screen plane, onto every sprite on the layers the caster targets.
- A prop's caster is a separate object from the prop's sprite, so `selfShadows = false` (Light2DRig.cs:221) never applies to it.
- Lit from below, the shadow runs up the screen, which is exactly where the prop's own sprite is drawn.

| Option | Pros | Cons |
|-|-|-|
| 1. **Ground-only shadows:** a new sorting layer `Ground` under `Default` for the baked map bands, and casters that shadow only `Ground` (their sorting-layer list set once, by reflection, like `Reset` today) | Fixes it fully. One setting per caster, no per-frame cost. | A prop or a person standing in another object's shadow is no longer darkened by it (the ground under them is). Touches the map bands' sorting (`TacticalGridView.Rebuild`) and TagManager.asset. Must be checked in Unity. |
| 2. Shrink each caster to a thin line at the feet | Tiny change | Does not fix it: lit from below, even a line's shadow still runs up over the sprite. |
| 3. One caster per prop on the prop's own sprite (self-shadow off works then) | Self-shadow off is then honoured | Hundreds of extra components (the 2026-12-08 [PERF] note: about 0.5 ms each to create), and see the ceiling below. |

**Recommendation: option 1.**

## (b) The player has no reactive shadow
`UnitCasters` only loops over `EncounterState.Enemies`; no player is ever a caster. Adding `Player.All` (you and joined friends) is small, and the positions are already in the snapshot, so nothing changes on the wire.

**The catch:** URP 2D cannot exclude one caster from one light. Your own flashlight starts inside your own caster, so it would shadow its own beam.
- **Fix:** move the flashlight's light origin to the gun's muzzle side (a few pixels in front of the body). The body is then behind the beam's origin.
- A friend's flashlight still meets your body, which is correct.

## (c) Shapes instead of squares: the honest ceiling
URP 2D shadows are a caster's outline stretched away from the light, flat on the screen. They do not know height.

| Option | Pros | Cons |
|-|-|-|
| **Footprint polygons:** an octagon for trunks, barrels and boulders, a capsule for people, a rounded box for crates, chosen per prop kind | Cheap (a few vertices, the same chunked build). Shadows get round or tapered starts instead of boxes. | Still a footprint: a tree's shadow is its trunk's, not its crown's. |
| **The sprite's own outline as the caster** (URP's sprite shape source) | Exact silhouettes | **Wrong for this 3/4 view.** A sprite's height on screen is drawn upward, so a side light smears the whole tree crown sideways along the ground, as if the tree lay flat. It also costs a mesh build per sprite. |

**Recommendation: footprint polygons.**
- They are the achievable "shaped" look.
- The by-day sun shadows already carry the real silhouettes.
- Real height-aware shadows would need a different technique (normal maps plus a shader). Normal maps are approved but not built: a later step.

## Quality tiers and co-op
- Everything here is Medium/High only. **Low** keeps the old overlay and the baked sun (`Lighting2D.Quality == 0`: no casters, as today).
- Co-op: every caster is built on each machine from positions it already has (the map, the enemy mirrors, the players in the snapshot). There is no shared state, so no wire change and no new round-trip check.

## Proposed order (Yan decides)
1. (b) players as casters, plus the flashlight origin moved to the muzzle.
2. (c) footprint polygons.
3. (a) ground-only shadows. This is the riskiest (it changes the sorting layers), so it goes last, behind a quick revert switch.
