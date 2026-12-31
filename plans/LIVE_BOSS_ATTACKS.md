# How the mutant bosses get their ranged and special attacks on live models (plan, 2026-12-31, nothing built)

Yan: "see how we'll go about doing boss and mutant ranged and animated attacks, like the mutant bosses movesets, not the human bosses. So pallid elder, elder gaunt, etc."

## What is there today (read in the code)

- **The rules already exist and stay.** Who fires what, when, how fast and how hard: the Pallid Elder in `MotherHollow.cs` on `BossFrame.cs` + `BulletKit.cs` (fan, wave, hose, slick, howl, ring, rain, crossfire); the Elder Gaunt in `GauntBoss.cs` (combos, bone rake, boulder charge, double ring, the call); the others in their own files on `Hazards.cs`.
- **The body only plays a strip.** The Pallid Elder has two attack clips for about nine moves: `howl` for whatever he lobs, `beam` for the rest (`MotherHollow.cs:245`). Side on only.
- **Shots leave from a fixed point**, a set distance left or right of him (`BossFrame.cs:62`, `Emitter`). It is right for a side-on strip and wrong for a body that turns: facing you, the acid would leave his shoulder.
- **The Elder Gaunt takes his poses by name** (`Gaunt.ForcePose`, `Gaunt.cs:99`; the rake: `GauntBoss.cs:153`), and the live Gaunt already reads such poses for the little one; the Elder is left out on purpose (`LiveGaunt.cs:463`).

## The idea: three small pieces, used by every boss

1. **A mouth that knows where it is.** The live model tells where a named point is now (mouth, right claw, tail end) and `Emitter` asks it; without a live model, today's fixed point. Then the acid leaves the teeth from all sides. This moves where a shot is BORN by up to about half a tile, so it is a change to the fight, not only to the picture: your yes needed.
2. **Every move gets its own wind-up, release and recovery**, as poses, at the times the rules already give (`WindUntil`, `DoneAt` in `BossFrame.Move`; tele and strike times in `GauntBoss`). The pose reads the clock, never sets it.
3. **Each move must be told apart by the body alone**, before any marker shows. That is the test for the sheet: the wind-ups side by side in plain black.

## Pallid Elder (first: he shares the live Pallid's four-legged code)

| Move | Rules today | What the body does |
|-|-|-|
| Spit (fan), dribble (wave) | bullets | neck drawn back, head low, a snap forward for each volley; dribble: the head weaves with the wave |
| Hose | a jet that sweeps | feet planted wide, throat swelling, the head itself sweeps along the jet |
| Slick, downpour | lobbed blobs | rears up, throws the head back, coughs upward |
| Howl (brood) | Prowlers run a lane | up on stiff front legs, muzzle to the sky, ribs heaving |
| Retch (ring with a gap) | a ring | curls up, shudders, bursts open; the gap is where he turns his face away |
| Crossfire | the burrows spit | does not spit: slams both front feet, head low, waiting |
| Hop | fade, gone, lands | the Veil's crouch and spring, already built |

Needs: his own body and paint (older, taller, long-necked), about eight poses, the mouth point.

## Elder Gaunt (first; replaced by Yan's own brief, 2026-12-31)

His own body, not the little one scaled up. Steps: grey body, OK, paint, OK, the wind-ups of all moves side by side in black, then movement. The moves and their poses are in Yan's brief (WORK_LOG, "the Elder Gaunt begins"); the rules, times and marks of `GauntBoss.cs` do not change.

## The rest, by what the code can carry

- **Specimen, Mind Weaver, Brain** float or hang: no legs, mostly cords and an eye. Simple bodies, but the cords need work of their own.
- **Ferryman, Orderly** crawl on many limbs: the Gaunt's arm code fits. The Orderly's blades and his bag are new.
- **Gallery Choir**: a dozen bodies in one mass. The hardest; I would leave it a strip longest.
- **Grinder**: his long body is already bent by code (`GrinderBody.cs`); he needs a head, not a new system.
- **Ordinary mutants with something to throw**: the Pallid's spit is done. The Blight Brute's boulder, slam and swipe are next, when he goes live.

## Decided by Yan, 2026-12-31

- Shots may leave from the real mouth, also when he faces up or down (born up to half a tile elsewhere; speed and damage stay).
- The Elder Gaunt first, then the Pallid Elder. The Blight Brute's movement waits.

## The Elder's effects (2026-12-31, built in `LiveElder.Floor.cs`; the game's view does not draw them yet, only the films do)

Three layers, each with one job.
1. **The marks on the floor** (rings, lanes, the echo's cuts, the charge's arrows) stay as they are: `CombatFxView.Hazards.cs`, tint "bone". They are the rules of the fight. The burst itself (dust, spikes) is what gets a better start.
2. **What his body does to the floor**, new: dust, cracks, chips and a drag groove that start at the real place of the hand, foot or antlers at the moment of the hit. Same way as the little Gaunt breaking out of the floor (`LiveGaunt.Floor.cs`): it runs off the pose's own clock on every machine, so nothing is sent to a friend, and it works on their screen by itself. Drawings we have: `px_gaunt_crack0-2`, `px_gaunt_rock`, `px_gaunt_pound`, the map's stones and rubble. No credits.
3. **What you feel**: camera shake (`camshake`, today only the ring, the slam and the wall), sound (`hz_slam_*`, `claw`, `hit_dirt`, `gaunt_scream`, all there), and a short freeze of his pose on the hit (already in the pose).

| Move | On the floor | You feel |
|-|-|-|
| Walk | a puff under each foot, more when enraged | a low thud a step |
| Claws 1-3 | cracks and chips where the nails go in, a short groove as he pulls them out | light shake, claw and dirt |
| Slam, double ring | big cracks under both fists, dust running outward with the ring | strong shake, heavy slam |
| Bone rake | a groove behind the hand as it drags; the shards run on from where it ends | grinding, then the crack |
| Charge | scrape marks while he paws, dust from hands and feet, clods thrown back | thuds that get faster |
| Rock / wall | pieces from the antlers, dust from above, a crack in the wall | the hardest shake of the fight |
| Floor burst | cracks run out from his hand to the marks | a rumble before, then the bursts |
| Call, roar | spit and dust blown from the mouth, loose stones hop | the scream, a long tremble |
| Phase 3 | strands of drool, dust falling from the roof now and then | |
| Death | dust as the knees land, a bigger cloud as the body does | then silence |

No glow, no colour of its own: dust is the colour of the floor, so the marks stay the brightest thing. A cap on pieces at once, a line in the speed check, and the marks are never covered (dust is drawn thin and gone within a second).
Open: do the pixel dust and cracks sit well on the smooth body? If not, the same shapes are drawn smooth in code, no bought art.
Order: with the live moves in the game, first the claws and the slam, look at them, then the rest.
