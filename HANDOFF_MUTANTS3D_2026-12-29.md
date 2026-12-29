# Handoff: all mutants in 3D, overnight (2026-12-29)

For the chat window on Yan's other account that is making the little Gaunt. You run **unattended all night**. Yan asked: "remake all mutants as well". This adds to `HANDOFF_GAUNT3D_2026-12-29.md` and your own `CLAUDE.md`; nothing there is repeated unless it matters.

## Where to work

- New branch `claude/mutants3d` from your Gaunt branch `claude/dreamy-faraday-3zxky1` (it has `ArtSource/gaunt3d/`, the Blender skills and Rule 11). Keep clear of the props window's branch and files.
- Code in `ArtSource/mutants3d/<name>/`, pictures in `maps/renders/mutants3d/`. Turn the Gaunt scripts into shared tools before the second creature (pixel pass, sheet, silhouette row), so you do not copy them 15 times.
- **Commit and push after every mutant**, so a stop or a usage limit loses nothing. Keep `maps/renders/mutants3d/LOG.md` current: done, verdict, minutes spent, questions for Yan.
- Never wait for an answer: write the question down, take the reasonable choice, go on. Avoid anything that raises a permission prompt (paid tools do; so may installing software beyond the pip setup).

## Scope

- **Do:** model; views from the side, three-quarter, toward us, three-quarter away and away, at real game pixels next to today's sprite; a black silhouette row; an honest verdict; redo weak views once or twice. Then one rough walk, only if the stills hold up.
- **Don't:** attacks, anything built into the game, Unity, paid services (Pixel Lab, SpriteCook), people, bosses, `main`, pull requests, merges.
- Look A: 3D models drawn as pixel art. Sculpt with Blender's brushes (creatures only, Rule 11).
- Yan has **not** approved a final Gaunt yet. So everything tonight is a proposal.

## What the Gaunt taught (check every creature against this)

- No even tubes. Limbs thick at the body and thin at the end.
- Never upright like a person unless it is one. The rough Gaunt still walks like a man seen from behind: fix that.
- All feet on one ground line.
- The silhouette reads from every side (`gaunt_D_three_shapes`, `gaunt_F_four_fixes`).
- Keep open ribs and the flesh colour. Extra limbs must be easy to spot.
- Clear light and dark sides. Judge at game pixels, not on the large render.
- The coded body (F) still beat the sculpted one (G, H) at game pixels. So build the body from joints first, sculpt over it, and keep whichever is better at game pixels. Say which.
- **Blind Maw, the earlier test** (`refs/blind_maw_3d/`): Yan says it looked okay as a reference. Honestly: v2 was the old sprite puffed to a thickness, so **only the side view held up**; head-on it is a thin column, from behind a featureless tube. Take its colour and face, not its method. Never copy or extrude a sprite.

## The order

First finish the Gaunt's body. Then, by how often players meet them. `refs/<name>/sheet.png` has today's sprite and every clip; the clips are `Assets/Resources/Sprites/Mutants/anim/<name>_*.bytes` (PNGs). Canvas is in art px; 32 px = 1 tile (the Gaunt: 43). Sprites face right. Times are total / hit, in ms. Speed is tiles a second. Walk frames last 125 ms, run frames 80.

| # | Mutant (tier) | Canvas | Speed | What makes it that creature | Attacks today | Lives in | Study |
|-|-|-|-|-|-|-|-|
| 1 | Blind Maw (1) | 60x37 | 3 | Deep blood red, no eyes, huge heavy open jaws, big shoulder hump, 4 legs, pale claws | bite, second bite, charge in a straight line (the game plays its clips 1.4x slower: bites 1085/497 and 1309/693) | packs on Tier 1-2 ground, story waves, dungeon niches | hyena shoulders; hippo gape; naked mole-rat head |
| 2 | Pallid Prowler (1) | 47x23 | 2.4 | Hairless bone white, very low and thin, glowing green mouth, 4 legs | bite 775/355, 935/495; spits acid 695/380 | with the Maw | starved coyote; sphynx cat skin |
| 3 | Swarm (1) | 16x16 | 3.6 | A brown rat with a red eye and pink tail; comes 4 to 8 at once | plain bite, no strip | Tier 1-2, story waves | brown rat. Keep it cheap: it is tiny. (`refs/concepts` "Rot Crawler" is an unapproved idea, not the game) |
| 4 | Veil Prowler (2) | 64x37 | 3 | Blue-black, one red eye, lean, long tail; cloaks | bite, second bite 935/495, leap from cloak 1065/650 | Tier 2-3, dungeons, waves | stalking black panther |
| 5 | Dread Prowler (4) | 75x41 | 3.6 | Brown, a mane of pale quills, orange eyes, biggest of the four-legged ones | bite 775/355, 935/440; leap that knocks down 1085/650 | Tier 3+, story, Annex | African wild dog; porcupine quills; caracal leap |
| 6 | Blight Brute (4) | 64x64 | 1.8 | Huge olive mound, yellow growths and spikes on the back, knuckle walker | swipe 1000/480, ground slam 1510/760, boulder throw 1610/1310 | Tier 3+ | gorilla; bear; shelf fungus |
| 7 | Ferryman (1 and 3, same art) | 95x54 | 2.4 | Green-grey drowned thing, low, a lantern on a stalk over its head; under water only the lantern shows | rises, bites, drags you | water in dungeons and the lake | anglerfish; giant salamander |
| 8 | Choir (1 and 2, same art) | 109x62 | 1.8 | A long mound of fused bodies, many dark mouths and legs, spines | slow long-armed grab (reach 2 tiles) 1907/930; sings for help | dungeons | Surinam toad holes; a centipede's many legs |
| 9 | Ward Wretch (5) | 48x63 | 2.4 | Grey thin patient in a gown, black open mouth; upright, it was a person | claw 1760/465, leap 1899/1550 | hospital morgue | emaciated anatomy |
| 10 | Ward Crawler (5) | 64x48 | 3 | The same grey skin, on all fours, very long arms | 1857/1237, leap 1899/1550 | morgue | spider monkey limbs |
| 11 | Ward Hulk (5) | 56x64 | 1.8 | Bloated, apron, masked head, black gaping mouth | 1760/660 | morgue | elephant seal folds; obese torso anatomy |
| 12 | Orderly swarmer (6) | 64x64 | 3 | A mutated cockroach seen from above, long legs, wings (Yan: cockroaches, not small Orderlies) | plain bite | the swarm fight | cockroach |
| 13 | Hatchery (6) | 64x64 | rooted | Amber egg mound with glowing sacs; never attacks | none | the hive | mantis egg case; wasp nest |
| 14 | Mind Weaver (3) | 16x16 | 2.4 | Purple, big brain head, lit eyes, trailing tendrils. **Spawns are switched off** | ranged | nowhere now | octopus; `refs/concepts` |
| 15 | Void Weaver (5) | 16x16 | 3 | Dark violet hooded floater, pale eyes, motes round it. **Spawns are switched off** | ranged | nowhere now | cuttlefish; `refs/concepts` |

14 and 15 have only a 16 px sprite, so the design is open: do them last and offer two shapes. Nos. 1, 2, 4 and 5 are all four-legged: one rig may serve them, but each must keep its own build. Where a canvas is too small for the detail, keep today's size; do not scale a creature up.

## Not now (Yan decides)

Mutant bosses: Elder Gaunt, Pallid Elder, the Brain in the Vat, Mind Weaver (boss), Specimen, Grinder, the Orderly (boss), the eel; retired or parked: Ferryman boss, Choir boss (the Great Bell), Verger beast. The hound is a pet, not a mutant. Human enemies and husks are people: never.

## The morning

One contact sheet, `maps/renders/mutants3d/CONTACT.png`: every mutant, today's sprite next to the 3D one at game pixels, your verdict (**good**, **needs work**, **better in 2D**) and the minutes each cost. Then a short message: what is done, what is not, your questions. Don't flatter the results: "better in 2D" is a useful answer. The performance of this in Unity is unknown and nothing Blender has run in Unity yet.
