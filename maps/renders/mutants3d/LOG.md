# Pallid Prowler and Ward Wretch, walking (2026-12-29)

Yan: 'Go with "filter plus rules", and keep the outline. Take only the lighting from the console version', wider front and back, the head lower and to one side, "no green visible from behind", a walk in 5 directions at real size, twice (this pixel size and today's), nothing flickering, and then the Ward Wretch "with the same rules".

- `<name>_walk_fine.gif`, `<name>_walk_coarse.gif`: real size at 1080p (77 px a tile), dark floor, flashlight, the player, today's Blind Maw. Fine = twice today's pixels, coarse = today's pixels.
- `<name>_close_fine.gif`, `<name>_close_coarse.gif`: enlarged, daylight above, flashlight below, today's sprite on the left.

**How it holds still.** The skin hangs on bones; trunk and head move by whole pixels only; the dog keeps its head level while its back dips. The eye is one pixel at the eye's own centre. `walk.py` counts, frame against frame, how many of the marked pixels change where the trunk is on top: Pallid Prowler eye 0%, ribs 0-5%, wounds 0-7%; Ward Wretch eye and spine 0%, wounds 0-1%. Shading on the moving legs and the gown does change from frame to frame and was not counted.

**Light.** Worked out for each pixel from the way the skin faces (`draw.py`), so it can come from any side. Lit side pale, far side black with a faint grey edge (`403d45`). In the game this needs a second picture per frame (which way each pixel faces) and a small shader; today's sprites are only made lighter or darker as a whole. Not built.

**Speed** (Yan: "why is the walking animations so fast?"). The first version was timed so that the feet did not slide at the game's speed for these two, 2.4 tiles a second (`RtAi.cs:54-59`): two and a half strides a second, a chase. Now a walk: the dog 1.0 s a cycle, one foot after another; the Wretch 1.2 s, a shuffle with a dragging right foot. The feet stay put at about 0.6 tiles a second. At 2.4 they would skate, as today's strips do (`MutantWalk.cs:12`). So the game needs a slower pace while they roam, or a run of their own for the chase. Neither is built.

**What the Ward Wretch is:** a patient, starved, shaved, the skull opened and stitched; the jaw has come out of its joint; arms too long; a gown open down the back so the spine shows, brown down the front from the mouth. 14 colours; the dog 15. As tall as today's sprite.

**PS1 preview** (Yan: "try one preview with the ps1 filter stuff"): `ps1_preview.gif`, both walks, clean pixels above, the old console look below, same flashlight. The dog has the look of the first console preview again (hard dirt, dark between the ribs, the lamp in front of him, the head stretched forward), after Yan: "pallid prowler doesn't look like it did in that one preview". About 1,300 triangles for the dog and 1,320 for the Wretch, a 128 x 128 skin and a 64 x 64 gown texture, corners snapped to whole pixels, light per corner, 15-bit colour with an ordered dither, no outline. Flicker not measured there: the wobble is the point. (`export_low.py`, `ps1.py`, `ps1_sheet.py`.)

**Side by side** (Yan: "im still unsure, do a side-by-side only the pallid prowler"): `pallid_compare.gif`, clean pixels left, PS1 right, the same walk and the same lamp (`dog_compare.py`): enlarged with the flashlight, the other four directions, daylight, and real size on the lab floor in both lights.

**The mix** (Yan: "Try the mix"): third column of `pallid_compare.gif` (`mix.py`). Outline, eye, teeth and rib lines of the clean pixels; dirt painted into the skin, warmer tones and a fade that thins out at the edge of the light from the PS1 look. 15 colours and black. Trunk pixels that change colour from one frame to the next, averaged over the five directions: clean 9% under the lamp and 5% by day, PS1 40% and 26%, mix 10% and 3%. Pallid Prowler only.

**The mix is the look** (Yan: "The mix is the look: drop the other two"). Clean and PS1 previews and their scripts removed (in git history). Shadow in solid steps, thinner drool, bigger teeth. Legs, front/back and movement redone:
- Cause of the slabs: the veins under the skin were tied to the trunk, so the skin over them stayed behind when a leg moved. Now every piece of flesh names its own bone (`creature.py`), and skin bends only at joints (`dog_walk.py`).
- `python3 dog_walk.py <rig.npz>` checks it: over 8 frames bone length is off by 0.8% at most, thickness by 0.8%. Skin right at the shoulder and hip still folds (a crease in grey frame 5).
- Front: legs and shoulders 1.4 px further out on each side, camera at 8 degrees. A higher camera (22, 32) was tried and made the column longer. The other views stay at 14.
- Head nods, shoulder blades rise under load, drool and tail swing. Flicker: ribs 0-1% (three-quarter 11%), eye and wounds 0%.
- `pallid_legs_grey.png`, `pallid_frames_lamp.png`, `pallid_frames_day.png`, `pallid_walk.gif` (real size). Waiting for Yan's approval of the legs before any other mutant.

**A new, simple body** (Yan, 2026-12-29: "Stop repairing this model and build a new, simple body"): `pallid_dog/body.py`, one closed skin, 672 triangles, built from rings by dog anatomy; not sculpted, by his word for this creature. `pallid_body_grey.png` (made with `plain.py`): flat, smooth and silhouette, five sides. The script stops if the skin has an open edge, is more than one piece, or leaves 400 to 800 triangles. A 250-triangle model he sent was studied for simplicity only: its files and pictures stay out of the repo, nothing of it was imported. Waiting for his approval of the grey body. Then: skeleton with one bone a corner, 8 grey walk frames, a painted 128 x 128 texture, the mix pixel look (`mix.py`). The older bodies (`creature.py`, `sculpt.py`) go once this one is approved.

**The new body, finished** (Yan: "fix the problems you listed, then it's aprovved"): eye hollows, narrower muzzle, head lower so it shows in the front silhouette, knee moved down to where a dog has it, 676 triangles. Then, in his order:
- Skeleton: one bone a corner; the ring round each joint turns half with each of its two bones. `dog_walk.py` checks it over 8 frames: bone lengths exact, girth within 6 to 15% (measured at two places on each bone; the upper arm by the shoulder is the 15%).
- Paint: `pallid_dog/paint.py`, one 128 x 128 texture (`pallid_skin.png`): shade, grime, wrinkles, rib shadows, sores, dried blood, teeth, eyes, the glowing mouth.
- The mix, 16 colours. Flicker: 0% for eye and sores in every view, ribs 0 to 3%.
- To rebuild: `body.py` -> `paint.py` -> `walk.py dog` -> `scene.py`. The drool is an effect, not part of the skin. The first, sculpted body is gone (git history has it).
- `pallid_body_grey.png`, `pallid_legs_grey.png`, `pallid_painted.png`, `pallid_frames_lamp.png`, `pallid_frames_day.png`, `pallid_walk.gif`.

**No filter, no outline** (Yan: "I prefer the unfiltered model over the hard outline. Drop the pixel filter and the black outline"): `render.py` draws the painted model straight at 77 px a tile with smooth edges and cast shadows; near an edge his own skin gets up to 45% darker, no black. 724 triangles. Toed paws with claws, torn slits for wounds, dark mouth with a glowing throat, brighter eyes, a stalking pose with bent front legs. Legs: lengths exact, girth within 14%. `show.py` makes `pallid_walk_flashlight.gif`, `pallid_walk_daylight.gif`, `pallid_four.png`, `pallid_frames_<light>.png` (drawn at four times the size). `mix.py` removed. The Ward Wretch still uses the older pixel way.

**The little Gaunt, the same way** (Yan: "do the gaunt the same way"): `gaunt/body.py` (one closed skin, 858 triangles: five limbs, fifteen fingers and toes, antlers), `gaunt_walk.py` (bones and an 8-frame crawl), `gaunt/paint.py` (256 x 256: he has about three times the Prowler's skin, so this is the same grain; colours are today's sprite's), drawn by `render.py`, shown by `show.py`. Kept from Yan's earlier decisions: three arms with the third cocked over the back from behind the right shoulder, left antler broken off, low crawl, elbows and knees above the rump so he is no man from behind. Limbs: lengths exact, girth within 15%, nothing goes through the floor. Shared tools: `shell.py` (building a skin), `texels.py` (unwrapping, texels); the Prowler's pictures came out byte for byte the same after the move. `gaunt_walk_flashlight.gif`, `gaunt_walk_daylight.gif`, `gaunt_four.png`, `gaunt_frames_<light>.png`. The older Gaunt (`ArtSource/gaunt3d/`) is left alone.

**Into the game, for a test** (Yan: "This look is approved for a test: no filter, no outline ... then stop making new mutants"). Fixes first. Gaunt: front elbows bent and brought down (the "bloody stump above his back" was read as the far front elbow standing up behind the spine; the far knee is lower too, and the arm over the back has a pointed elbow and no blood), the jaw grows out of the skull, the shadow follows his feet. Prowler: uneven, soft rib shadows, grey-brown dirt on belly, legs and back, bigger eyes and an open dark mouth from the front.
- `export_game.py` writes `Assets/Resources/Sprites/Mutants/live/`: eight real directions (no mirroring), stand, walk and today's attacks, 312 + 280 pictures at 80 px a tile, no light painted in (made with `FLAT=1`: only a soft dark where he folds and the slight darker edge stay), a normal map beside each at half size. 44 MB when loaded, only while the switch is on.
- Attack poses: `ATTACKS` in `dog_walk.py` and `gaunt_walk.py`, same number of pictures and times as today's.
- To rebuild: `body.py`, `FLAT=1 paint.py`, `export_game.py`. `show_game.py` draws `attacks_in_game_light.gif` from the exported files, lit by their normals offline.
- Code: `Assets/Scripts/GameCore/LiveMutants.cs`.

**Feet, camera and edges, 2026-12-29.** Yan: "Fix how the little Gaunt and the Pallid Prowler move and sit in the scene first." `cameras_and_edges.png`: 14, 30 and 42 degrees, smooth edges above, hard edges at the player's pixel size below, on the scrapyard's floor with its Blender crate. He picked 30 degrees, smooth.

- `gaits.py`: a walk (0.66 tiles a cycle for the Prowler, 0.91 for the Gaunt) and a gallop (1.61 and 2.32), sixteen pictures each; the gallop has all four off the ground 40 % of the time.
- The floor is drawn from straight above, a body from `EL` degrees up, so a step away from you is shortened by sin(EL). `render.heading` turns the body until its feet travel along its path on the map and says how many tiles that cycle covers; going up or down the legs therefore step faster (twice at 30 degrees, 1.5 times at 42, 4 times at 14).
- `feet.py <camera> 16 <prowler body.npz> <gaunt body.npz>` measures the drift. Every planted foot, 32 directions, all three cameras, real speed: 0.032 tile at most.
- `compare.py` makes the picture and the GIFs (real speed only). `show.py` and the old walk GIFs, whose feet slid, are gone.
- Known: seen from behind the Gaunt's long body stands up in the picture and looks a bit like a man, more so the higher the camera. In the gallop's most stretched pictures the Prowler's front legs thin by up to 18 % at a joint (the rule was 15 %).

**The chase, second version, 2026-12-29.** Yan: "Camera: 30 degrees, smooth edges. The runs are not right: both are a dog's gallop. Replace them." The walks are approved.

- **Gaunt, the crawl:** the walk's order, one limb after another, one or two always on the ground; trunk 8.5 units lower and level, elbows and knees out to the sides, the skull still while the shoulders roll. Two tiles a cycle sideways (0.67 s), 1.6 up and down (0.53 s). Within 6.5 tiles of its prey the third arm opens (`open`, half a cycle) and stays out (`near`).
- **Prowler, the stalking trot:** diagonal legs together, head low and still, the spine bending a little from side to side. 1.0 tile a cycle sideways (0.42 s), 0.97 up and down (0.41 s). The gallop is version B: Testing Ground > Mutants.
- **`start`**, one cycle, takes them from the walk to the chase: the standing feet keep their place while the body speeds up.
- Going up or down the screen a step shows at half its length, so there they take longer steps with less time on the ground (`Gait.far`).
- Longest steps the legs can take without stretching: Gaunt 54 units (1.7 tiles; it uses 28 to 32), Prowler 20 (0.6 tile; it uses 14 to 19.5).
- Known: skin girth in the most bent pictures: the Prowler's thigh 16 %, the Gaunt's third upper arm 17 % when it reaches out (the rule is 15 %).
- The two wolves Yan sent were only looked at and measured (in the trot diagonal feet land together, each is down 40 to 45 % of the cycle, the head stays within 2 % of the body's length); nothing of them is in the models or the repo.
- `compare.py ... runs` makes the GIF: before beside now, and the moment they spot you.

**The Prowler's run, new legs, 2026-12-29.** Yan: "crawl and walk are okay, run is still bad. Here are 2 references" (two animated wolves: watched and measured, nothing taken from them).

- What was wrong, seen as stick figures beside the wolves': our legs never opened. Crouched body, short steps, crumpled legs in both the trot and the gallop, and in the gallop the back folded like a hinge (54 degrees; the wolves 15 and 29).
- Now, in both: the front leg lands almost straight, well ahead; the hind leg pushes off almost straight behind; in the air the paw folds up and trails. The body stands higher than in the first trot. `Dog.bones`, the block under `if S:`.
- **A, the trot:** 1.29 tiles a cycle sideways (0.54 s; it was 0.42), 0.99 up and down (0.41 s). **B, the gallop:** 1.88 tiles sideways (0.78 s), the spine bends about half as much.
- Longest step the legs take: 19 to 20 units (0.6 tile). Girth: front wrist 16 % in the trot, 19 % in the gallop (the rule is 15 %).

**Files:** `flesh.py` (anatomy), `pallid_dog/`, `wretch/` (creature, brushes), `export_rig.py`, `dog_walk.py`, `wretch_walk.py` (bones and gait), `draw.py` (pixels and light), `walk.py` (strips and the check), `scene.py`, `close.py`.

**Weak:** head-on the dog's head covers one front leg; at today's pixel size the ribs drop to every other one and the Wretch's face loses its teeth; the scene's flashlight is an imitation of the game's. Walk only: no attacks, not in the game, not run in Unity, harness not run (no game code changed).

# Pallid Prowler, the creature (third try, 2026-12-29)

Yan on the second version: "theres no detail, it looks worse than a ps1 game ... The 3d model recreated the drawing in 3d but did not create the creature itself, just the drawing".

(The pictures of this body are replaced by the walk above.) `pallid_dog_console.png`: the old console look.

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
