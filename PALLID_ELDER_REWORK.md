# The Pallid Elder (formerly Mother Hollow): rework plan (2026-12-03)

**Renamed by Yan, 2026-12-03: "rename him to Pallid Elder".** The old fight (`MotherHollow.cs`, flag `mother_hollow_done`, trophy "Pack-Mother's Skull") stays until the new one replaces it; the new boss is the Pallid Elder, a bigger, older Pallid Prowler (his candidate 3, `ArtSource/pallid_elder/concepts/cand3_seed31.png`). Below, "Mother Hollow" means the old boss or the old plan text.

Status: PLAN, nothing built. Decisions needed from Yan are at the end. Related: `BOSS_CONCEPTS_V3.md` (the old build), `ArtSource/canine_cutout.py` (the cut-out rig of Yan's own Prowler), `Tools/editor/` (the execution editor this reuses), `ArtSource/WORK_LOG.md` batches 9if, 9ih, 9bs-9bx.

## 1. What Yan said, in order
- 2026-11-21: "Mother Hollow fits and it's well animated" (first look at the concept and the clips).
- 2026-12-02, after playtesting at home: the fight is **basically unusable**: *unreadable attacks, it teleports around on the leap, it spawns way too many adds, its walk animation is broken, its attack animations are not synced.*
- After the walk fix: the **steps are too short, "feels like a turtle"**, and **the sprite doesn't really fit the vibe**: a full rework.
- The same day, about all bosses: the game **feels like a "video"**, everything is a pre-determined sprite, nothing physical; blood should spill from the body, not be stamped; *"the mutant bosses suffer the most from this because their sprite is just PNGs of animations."*
- Earlier hitbox notes that still apply: hitboxes follow the facing (9bs), the head must be where the sprite's head is (9bt), a boss's attack gets its own hit outline (9bx).
- 2026-12-03: "We'll try with a new Mother Hollow", animated like the executions: **limbs and joints specified, the attacks and the hitboxes animated by us**, not Pixel Lab strips.

## 2. Why the old one failed (from the code, not a guess)
| Symptom | Cause |
|-|-|
| attacks not synced | the fight (`Boss.cs`, timers: `Wind`, `Open`) and the picture (a baked strip, `BossArt.cs`) are two clocks; they only agree if someone typed matching numbers (the Pounce clip's hit frame was 1.24 s, its `Wind` 0.9 s) |
| unreadable | the telegraph is whatever the AI strip happens to show; a hurt, idle and attack frame all look alike at 0.75 scale |
| teleports on the leap | the leap was an instant jump the renderer smoothed (`Rt.Glide` capped at 2.5 tiles, now 12): movement was never part of the animation |
| walk "broken" / "turtle" | the stride is a fixed 110 ms-a-frame strip; it is not tied to ground speed, so feet slide or crawl |
| too many adds | a move with no cooldown (fixed to 30 s, 2/3 adds, cap 4) |
| "video", not physical | creature bosses are excluded from physical blood (`Blood.IsHuman`, Blood.cs:53), a hit plays a puff; hitboxes are an outline of the baked frame |
| doesn't fit the vibe | a Pixel Lab body anchored on the Prowler; it is "a horse-size dog" drawn by a different hand than the game's own mutants |

## 3. Pillars (every choice below serves one)
1. **One clock.** A clip is data (keys on joints). The same data says when the telegraph shows, when the attack volume is live, when the projectile leaves, when the sound plays. `Boss.Move` reads its timings from the clip. Nothing to sync.
2. **Movement is part of the animation.** The pounce is an arc the legs and body fly along; no teleport. The walk's stride length is locked to ground speed.
3. **Hurt volumes and attack volumes are bones.** Capsules on joints: the head is where the head is, the jaw bites where the jaw is, a swung paw hurts where the paw is, only during the keys marked live.
4. **Physical response.** A hit draws blood from the part that was hit, in the shot's direction, onto walls and floor (the physical blood system, with an ichor profile for her); parts react (head jerks, leg buckles, sacs burst); she dies by collapsing, not by playing a clip.
5. **Reads at a glance.** One idea per move, a pose you can see from across the cave (crouch low = pounce, head back and neck swelling = spit, rear up = howl), plus the existing white/red glints and a ground telegraph.
6. **Looks like our mutants.** Built from the game's own Pallid Prowler art, not a generated body.

## 4. The creature (art)
Concept stays: the Pallid Prowler grown to horse size: low hunched bone-grey body, bony hump, thin bent legs, eyeless skull, acid-green maw. New: brood sacs on the belly (they swell on a howl, burst at phase 2: the visible phase change), bone plates along the spine (cover the joins).

**Parts (draw order back to front):** far foreleg (upper, lower, paw), far hindleg (thigh, shin, paw), tail, hindquarters, spine plates, belly sacs ×3, forequarters + hump, neck, head (skull), lower jaw, near foreleg, near hindleg. About 20 parts, each a rectangle of one picture with a joint, a parent and an overlap of 2-3 px with its neighbour so no gap shows when it turns.

**Art route (needs Yan's pick, section 8):**
- **A (recommended): drawn from the Prowler's own HD sprite.** I cut it into the parts above (the cut-out tool already does this for the canines, `canine_cutout.py`: whole-pixel moves, the neutral pose equals the original pixel for pixel) and draw the extra parts (sacs, plates, a longer jaw) in the same pixel style with the existing `pxart.py`. No credits. She is the same species as the dens' Prowlers, so the brood and the mother match.
- B: Yan draws or sketches the parts; I clean and rig them (his art copied faithfully, never resampled).
- C: Pixel Lab, **one part at a time** (about 20 generations, I say the cost first, Yan approves). Only if A and B do not give the look.

**Size problem to decide:** "horse size" means about 2x the Prowler. 2x nearest-neighbour keeps every pixel but makes chunky pixels next to the rest of the game; redrawing the parts at finer detail avoids that but is more art work. I would do the redraw for the head and legs (what you look at) and the 2x copy for hidden or dark parts.

## 5. The rig and its moves
**Skeleton:** root (body centre) → hindquarters → tail; root → forequarters → neck → head → jaw; each leg a 3-bone chain (thigh, shin, paw) off its quarters; sacs hang off the belly and swing a little behind the body (a spring, so they feel heavy). Keys: rotation and offset per bone, easing between, exactly as the execution editor's limbs, plus a parent chain (**new**: today's limbs are flat).

**Moves** (clip lengths are the move's wind-up; "live" = the attack volume):
| Move | Telegraph (the pose) | Live window | Notes |
|-|-|-|-|
| Walk / prowl | gait: diagonal pairs, hump rolls | no | stride locked to speed; she circles at the edge of the light |
| Bite (white, parry) | head draws back, jaw opens 0.5 s | jaw capsule, 0.12 s | the parry window sits on the live frames |
| Pounce (red, dive under) | drops flat, back legs coil, ground ring marks the landing 0.6 s | paws at landing + small shock radius | a real arc: take-off, airborne (shadow stays on the floor), landing; no teleport; one landing |
| Howl | rears on hind legs, sacs pulse | none | brood from the cave's niches: 2 (phase 1), 3 (phase 2), cap 4, cooldown 30 s (kept) |
| Spit (red) | head back, neck swells, glob forms in the maw | the glob in flight, then the puddle | a projectile leaving the mouth bone and landing on a marked spot, not an instant stain at your feet |
| Drag (phase 2) | low, forelegs trailing | along the flank, the whole charge | long sweeping lunge, ground-hugging |
| Hurt | per part: head jerk, flank flinch, a leg buckle | none | scaled by the damage; no full-body flash |
| Phase 2 (50 %) | roar, sacs burst, ichor sprays | none | the visible change: new moves, sacs gone |
| Break / death | legs fold, parts settle one by one | none | the existing break + execution flow in `Boss.cs` stays; parts drop with the ragdoll code (`UnitMotionView.Kill`) |

Cut or hold for later: bite-and-shake grab (in the old concept, never built), a bigger brood. Say if you want them back.

**Hurt volumes** (damage multipliers, tunable): skull (weak, the head you see), jaw, hump, body, legs (low), sacs (weak points: shoot a sac and it bursts, ichor, a stagger). **Attack volumes** exist only in the keys the animation marks.

## 6. What gets built, in order
| Step | What | Reuses | New | Size |
|-|-|-|-|-|
| 1 | Decisions + a concept sheet: the parts and the assembled neutral pose, a render for Yan to OK | `canine_cutout.py`, `pxart.py` | the extra parts | M |
| 2 | Rig data format + the C# evaluator + the JS evaluator + a golden test | the execution data, `ExecData`, `exec_eval.js`, the match test | bone hierarchy, volumes, events | L |
| 3 | The view: parts as child sprites with the hierarchy and draw order | `UnitParts.cs` | parent chain, any sprite size (it assumes 16 px today) | M |
| 4 | The editor's boss mode: load the parts, set joints and parents, draw volumes on the picture, timeline with live windows and events, a stand-in player | the execution editor (timeline, events, layers, undo, save) | the hierarchy tools, volume tools | L |
| 5 | Fight integration: a move reads its clip, the strike comes from the live window, hit resolution uses the volumes | `Boss.cs`, `Ballistics.cs` | hurt volumes in `Ballistics`, windows in `Boss` | L |
| 6 | Movement: the walk locked to speed, the pounce arc, no teleports | `Rt.Glide` | the arc as clip data | M |
| 7 | Physical response: ichor blood from the hit part, sacs, parts that fall at the break | `Blood.cs`, `UnitMotionView` | a creature blood profile | M |
| 8 | Co-op: send the clip and its age (as the executions do) | the execution block of the snapshot | boss clip block | S |
| 9 | Tests: golden eval, no teleport (max one-frame jump), stride vs speed, no clip longer than its wind-up, hit windows inside their clips; the Testing Ground entry stays | `mhtrace`, `bossprobe` | the new checks | M |

Steps 2-4 make a general boss rig system (the Orderly and the Excavator could follow). Step 1 can run in parallel.

## 7. Risks
- **Holes behind a turning limb** (flat art has nothing behind an arm): the overlap and the spine plates hide most; parts drawn as parts from the start avoid it.
- **Rotated pixel art is jagged**; the executions already accept it. Limit leg turns to small steps or snap to the pixel grid for the big parts.
- **Hurt volumes on moving bones cost more than a fixed footprint** (`Ballistics` bodies are footprints today): measure with `Perf` before the fight is tuned.
- **Nothing here has been seen in Unity**, the same as the executions: the first run is Yan's.
- Yan's own words about the old sprite are short ("doesn't fit the vibe"): the concept sheet (step 1) is where we learn what he meant, before the expensive steps.

## 8. Decisions needed from Yan
1. **Art route:** A (the Prowler's own art, recommended), B (Yan draws parts) or C (Pixel Lab, per part, paid)?
2. **The vibe:** in a few words or a reference: what was wrong with the old sprite (too smooth? proportions? colours? too much like a dog? not scary?) and what should she feel like?
3. **Size:** how big on screen compared with the player (the old one was about 4 tiles long)?
4. **Moves:** keep the list above? Anything to add (the shake grab) or cut?
5. **Adds and arena:** keep 2/3 adds from the three niches and the dark cave, or change the fight's shape?
6. **Death:** parts falling and a heavy blood spill, or a quieter collapse?
7. **Scope:** build the general boss-rig system first (steps 2-4) with her as the first user, or a Mother Hollow only version?

## 9. Yan's answers (2026-12-03)
- Size about 4 tiles long, moves as listed (bite, pounce, howl, spit, phase-2 drag), adds 2-3 from the niches: **yes** to all.
- The vibe: **"a big dog, a little more decayed than the Pallid Prowlers."** What was wrong with the old sprite: **"it has a human skull for a head, hard to animate, not really doglike, just too smooth and round"** (the old concept `mother_hollow_vs_pallid.png`: a smooth tube body, round sacs, a bald skull head). So: a long canine skull and snout with teeth, gaunt and angular like the Prowler, torn hide over ribs, bare bone patches, nothing smooth or round.
- Death (parts falling, spill): **after the concept.**
- Scope: **the general rig system first**, Mother Hollow its first user.
- Art route: **C, Pixel Lab** ("I can't draw and the Prowler's own art is too small": it is 47 x 23 px, 1.5 tiles; she needs about 128 px).
- Rule 10 applies: the cost is said before any generation and Yan answers the approval prompt. Pro Flash prices (balance read 2026-12-03: 927.85 generations left, the guard keeps a 500 reserve, 40 per 12 h, 10 per call): 5 generations up to 96 px, 6 from 100 to 208 px, 9 from 212 to 256 px, per image (create, edit and inpaint cost the same).

## 10. SCRAPPED (2026-12-03): the part rig
Yan, after the Pixel Lab walk read as a limp again: "lets scrap the limb-by-limb cutting sprites version for the mutants, it only works with the human sprites, it looks terrible on the more detailed mutants." Sections 4 (parts) and 6 steps 2-4 (the rig data, the evaluator, the view, the editor mode) are dropped; what was built is in `ArtSource/_scrapped/pallid_elder_part_rig_2026-12-03/`. Kept from the plan: the pillars (one clock, movement is part of the animation, hit and hurt volumes that follow the body, physical response, readable poses, our own Prowler look), the creature (the chosen candidate 3, `concepts/cand3_seed31.png`), the moves and the fight's shape. How the animation and the hit volumes work without parts is open (see the chat of 2026-12-03).

## 11. Built in the game (2026-12-04)
The Pallid Elder is in the Secret Cave slot of Mother Hollow (class `MotherHollow`): clips idle, walk, hurt, beam, howl, death; ranged only (Acid Beam, Acid Mortar, Howl, phase 2 Mortar Volley), keeps ~7 tiles away, no melee yet. WORK_LOG 9le, checklist `PLAYTEST_PALLID_ELDER.md`. Nothing run in Unity.
