# Pallid Prowler, the creature (third try, 2026-12-29)

Yan on the second version: "theres no detail, it looks worse than a ps1 game ... The 3d model recreated the drawing in 3d but did not create the creature itself, just the drawing".

`pallid_dog_model.png`: the model itself, up close. `pallid_dog_rules.png`: as pixels twice as fine, plain filter against filter plus rules. `pallid_dog_console.png`: the old console look.

- **What it is:** a dog that has been starving for a long time. Built from the skeleton out: skull, spine, ribs, shoulder blades, hip bones, then wasted muscle, then one skin over all of it. The skin is too big for it and hangs in folds, with dirt in them. The acid comes from a swollen gland under the throat and has eaten its lips back to the gums and burnt its chin, chest and forelegs.
- **How:** `ArtSource/mutants3d/pallid_dog/creature.py` (anatomy fused as soft volumes, `flesh.py`), `sculpt.py` (158 strokes of Blender's brushes), `portrait.py` (light and camera), `pixels.py` (pixels: 15 colours and black).
- **Ribs, spine knobs and folds are fewer and wider than a real dog's** so that each lands on whole pixels.
- Yan's six reference pictures (mutant dogs from other games) were used for anatomy and skin only; none of them is in the repo.
- **Filter plus rules** (Yan: "yes, try it on the pallid prowler, twice as fine"; `pixels_rules.py`): the model says what each spot is and every part has its own colours and rule: one lit pixel in a black socket for the eye, teeth kept apart, a light line beside a dark one for a rib, one dark line where a nearer part crosses a further one, acid without an outline. 15 colours and black. Runs by itself, so it would also work on a walk (flicker not tested).
- **Old console look** (Yan: "look into how the silent hill 1 enemies were made, i like their aesthetic"; `old_console.py`): the same dog with a body of about 900 polygons, one 128 x 128 texture with the shadows and dirt painted in, light per corner, 15-bit colour with an ordered dither, no outline, optionally only a flashlight. The numbers are typical of the console in general, not taken from that game.
- **Fault found and fixed:** the model's surface was inside out, so folds stood up as ridges and the brushes dug where they should add. `flesh.py` now refuses such a model.
- **Weak:** in the console look the eye is lost and thin claws break up; from behind in the flashlight the light is only on one edge.
- Stills of one creature. No walk, not in the game, not run in Unity, harness not run (no game code changed). The other mutants are still the second version below.

# Mutants in 3D, second version (2026-12-29)

Yan on the first version: "the models do not reach the readability of the sprites yet ... make them closer to the original drawing", "you copied the overall shape but failed to consider what each sprite was and how it would adapt into a 3d model", and "No walks yet".

`CONTACT.png`: drawing, last night's model, the new one from five sides. `<name>.png`: one mutant enlarged (drawing first). `gaunt_eye_level.png`: the Gaunt, approved camera above, eye level below. Stills only. Nothing built into the game, nothing run in Unity, harness not run (no game code changed), no paid service used.

## What went wrong, for all of them

1. **Camera.** The drawings are seen from eye level; the models were seen from 28 degrees above. Heads became skull tops, feet stood on several lines. Now 14 degrees.
2. **Side.** The Brute and the three Ward patients are drawn from the front. Side profiles hid their faces. Their "side" picture is now turned toward us, as drawn (`TURN`).
3. **Anatomy.** Animals were built from the brief, not from the drawing: a head for the headless Brute, a tail for the Ferryman.
4. **Proportion.** Heads and mouths are far oversized in the drawings; the models had natural ones. Joints are now placed on the drawing's own measurements.
5. **Tone.** Smooth light in five flat steps. The drawings are mostly dark, blotched, black underneath. Each model now uses the drawing's colours in the drawing's proportions, dark where the body closes on itself (`INK`, `Dressed.light` in `kit.py`).

It was mostly not the method: the same code and brushes made both versions. The brushes still change little at this size.

## Each one

"Overlap": how much of the drawing's outline and the side view's cover each other, before -> now. It measures shape only; the rat went down although it reads better (it is a little too long).

| Mutant | Verdict | What was wrong | Now | Overlap |
|-|-|-|-|-|
| Blind Maw | good | The drawing is a mouth on four columns; I gave it an ordinary snout. | Head a third of its length, jaws split wide, pale teeth in two bands, skinless pink head. | 77% -> 82% |
| Pallid Prowler | good | Stood too high, and the glow was a dot. | Trailing hind leg, ribs and spine, jaw full of glow, far legs in shadow. | 58% -> 73% |
| Veil Prowler | good | Was leaping; the drawing stands still. Smooth coat. | Long straight legs, ragged back, mostly black, one red eye. | 65% -> 77% |
| Dread Prowler | good | Mane was one slab, face was blank. | Separate quills, tuft on the flank, scarred head with burning eyes, belly lost in black. | 68% -> 78% |
| Blight Brute | good | I gave it a head. It has none: the face is the mouth in its chest. | No head, boulder arm standing on its fingers, crown of stalks, seen from the front as drawn. | 63% -> 83% |
| Ferryman | good | I built a salamander with a tail. It is a drowned thing under slack skin. | Bald hood with hollow eyes, rags, flat hands, no tail. The lantern hangs beside the face. | 55% -> 67% |
| Choir | good | Read as a spiky shell on legs. | Holes with lips, cavern in the flank, pale arm, limbs for spines, a crowd of human legs. | 65% -> 76% |
| Ward Wretch | good | Built from the side, so its face was hidden. | Turned to us as drawn: long skull hung forward, sockets, open mouth, gown, one hand reaching. | 50% -> 69% |
| Ward Crawler | needs work | Small head, body strung out. | Oversized head, folded crouch, hand thrown forward. Still weak: the near leg is a lump. | 51% -> 74% |
| Ward Hulk | good | A grey man with an apron. The cloth is the body. | All sheet, belly in rolls, torn hem, no neck, one round hole for a mouth. | 57% -> 79% |
| Orderly swarmer | needs work | An ordinary cockroach on the floor. | Reared up, forelegs raised, pale belly, wing cases like a coat. Still odd head-on. | 40% -> 51% |
| Hatchery | good | A hill with yellow buttons. | Three things as drawn: ribbed skirt, ring of big sacs, one shut egg. | 91% -> 92% |
| Swarm rat | good | Head and tail too long, eye flashing. | Low hump, nose at the ground, one red eye. | 78% -> 66% |
| Mind Weaver A | good | Eyes lost. | Domed brain, big lit eyes, short tendrils. | 71% -> 74% |
| Void Weaver A | needs work | Close already, washed out. | Hood over a dark bell. The eyes are still weaker than the drawing. | 77% -> 77% |

Shape B of both Weavers was redrawn with the new light only; A is better in both cases.

## Questions for Yan

1. The eye-level camera replaces "low camera A" on these. Keep it, and move the Gaunt to it too (`gaunt_eye_level.png`)? One camera should serve all.
2. The Brute and the Ward patients look much the same from the side and from three-quarter, because both are turned to us. Fine, or a true profile for the side?
