# Mutants in 3D, the night of 2026-12-29

Start with `CONTACT.png`. `<name>.png` has the five views, the black silhouettes and the real size; `<name>_walk.gif` the rough walk (side, three-quarter, toward us, away).
3D drawn as pixel art with the sharp pixel step (`ArtSource/gaunt3d/sharp.py`) on every one. Everything is a proposal: no game files touched, nothing run in Unity, no paid service used, harness not run (no game code changed).

**Minutes:** they were made side by side in batches, so there is no true time per mutant. 17 shapes took about half an hour together, about 2 minutes each; that is the number in the table.
**Commits:** also in batches, not one per mutant as asked.

"Walk vs game speed": how much faster this rough walk would have to play (or how much longer its steps must be) to match the creature's speed in the game without its feet sliding.

| Mutant | Done | Verdict | Minutes | Why | Body used | Walk vs game speed |
|-|-|-|-|-|-|-|
| Gaunt | stills, sharp step, walk | good | several rounds with Yan | Clearly sharper with the new pixel step. A bit less crisp than today's from the side. | sculpted over the coded body | - |
| Blind Maw | stills, rough walk | needs work | about 2 | Side and three-quarter strong. Head-on the jaws don't read. | coded (brushes changed 4% of the pixels) | x1.3 |
| Pallid Prowler | stills, rough walk | good | about 2 | Reads from every side. Taller than today's and less starved. | coded (brushes changed 8% of the pixels) | x1.5 |
| Swarm rat | stills, rough walk | better in 2D | about 2 | Too few pixels: today's rat is clearer. | coded (not sculpted: too thin for the brushes) | x5.1 |
| Veil Prowler | stills, rough walk | good | about 2 | The best of the hounds. The back view is a dark column. | coded (brushes changed 4% of the pixels) | x1.3 |
| Dread Prowler | stills, rough walk | needs work | about 2 | Good body. The quills clump into slabs, and today's face is meaner. | coded (brushes changed 3% of the pixels) | x1.2 |
| Blight Brute | stills, rough walk | needs work | about 2 | Lost the mass and rough skin. The chest mouth hangs too low and can't be seen from the side. | coded (brushes changed 2% of the pixels) | x1.6 |
| Ferryman | stills, rough walk | good | about 2 | Lantern and low body read at once. Smoother than today's. | coded (brushes changed 4% of the pixels) | x2.3 |
| Choir | stills, rough walk | good | about 2 | Fused bodies, mouths and spines read. Taller than today's. | coded (brushes changed 1% of the pixels) | x2.8 |
| Ward Wretch | stills, rough walk | needs work | about 2 | Looks like a mannequin. The face and torn mouth only work in today's. | coded (brushes changed 2% of the pixels) | x2.6 |
| Ward Crawler | stills, rough walk | needs work | about 2 | Good pose. Skin too smooth, and too human from behind. | coded (brushes changed 2% of the pixels) | x1.0 |
| Ward Hulk | stills, rough walk | needs work | about 2 | Front is close. The side is narrow and the back is a plain grey lump. | coded (brushes changed 1% of the pixels) | x2.6 |
| Orderly swarmer | stills, rough walk | good | about 2 | Clearly a cockroach and sharper than today's. Close to a spider head-on. | coded (brushes changed 3% of the pixels) | x1.7 |
| Hatchery | stills | better in 2D | about 2 | It works, but it never turns, so 3D adds nothing. | coded (brushes changed 2% of the pixels) | - |
| Mind Weaver A | stills, hover | better in 2D | about 2 | Octopus with a brain. Eyes only read head-on. | coded (not sculpted) | - |
| Mind Weaver B | stills, hover | better in 2D | about 2 | Bare brain on a spine. Reads worse than A. | coded (not sculpted) | - |
| Void Weaver A | stills, hover | better in 2D | about 2 | Hood and two eyes: close to today's, not better. | coded (not sculpted) | - |
| Void Weaver B | stills, hover | better in 2D | about 2 | Upright cuttlefish. Too vague at this size. | coded (not sculpted) | - |

## Checked by script (`ArtSource/mutants3d/check.py`)

- 6 to 11 colours each, all from today's sprite plus black; no half-clear pixels; lone pixels under 1% (up to 3% on the four weavers, mostly their floating motes).
- Feet on one ground line in the stills. In the walk a planted foot misses its mark by up to 3.4 px on the Dread Prowler, 1.9 on the Ferryman, 1.7 on the Veil Prowler and 1.5 on the Blind Maw; under 1 px on the rest.
- Flicker: up to 34% of the skin changes colour from one frame to the next, up to 18% clearly (the Gaunt: 23-30% and 7-10%). Worst: Blind Maw at three-quarter (18% clearly), Orderly swarmer (up to 16%), Ferryman (up to 13%).
- The check found two faults, both fixed for all: the eye colour spread over the rat's whole head every second frame, and the skin on a leg spun when the leg passed the vertical.

## Questions for Yan

1. Which of the "good" ones go on (better walk, then attacks)? My pick: Veil Prowler and Orderly swarmer first.
2. Rat, Hatchery and the two Weavers: keep today's 2D? I would.
3. Weavers: if they do go 3D, shape A or B? A for both.
4. Sculpting changed almost nothing you can see at this size (the last column but one). Skip it for the small ones?
5. The three Ward patients lose their faces. A larger head than life, or stay 2D?
6. The Gaunt crouches differently seen from behind, so he changes stance when he turns. Fine, or one stance for all sides?

## Not done

- No reference photos were looked up for the shapes; they come from today's sprites and the notes in the handoff.
- No attacks, bosses, hound or humans, as agreed.
