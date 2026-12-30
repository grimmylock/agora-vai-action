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

## Elder Gaunt (second)

| Move | Rules today | What the body does |
|-|-|-|
| Claw combos of 2, 3, 4 | contacts per clip | the little Gaunt's stab and swipe, chained; each blow from another arm |
| Echo | a second swipe a second later | nothing on the body: a claw trail left hanging where it will hit |
| Bone rake | three lanes, one after another | both long arms sunk in the floor, dragged toward him; one jerk per lane |
| Boulder charge | a marked lane | down on all arms like a bull, head under, antlers first; hits the wall and folds |
| Double ring | inside, then outside | rears to full height, both fists down; stays down for the second ring |
| The call | mini-gaunts rise | the scream that is already live, then the arm snaps out |

Needs: a scale and an older paint on the Gaunt that exists; about five new poses. The cheapest boss to do.

## The rest, by what the code can carry

- **Specimen, Mind Weaver, Brain** float or hang: no legs, mostly cords and an eye. Simple bodies, but the cords need work of their own.
- **Ferryman, Orderly** crawl on many limbs: the Gaunt's arm code fits. The Orderly's blades and his bag are new.
- **Gallery Choir**: a dozen bodies in one mass. The hardest; I would leave it a strip longest.
- **Grinder**: his long body is already bent by code (`GrinderBody.cs`); he needs a head, not a new system.
- **Ordinary mutants with something to throw**: the Pallid's spit is done. The Blight Brute's boulder, slam and swipe are next, when he goes live.

## Order I would take

1. Blight Brute live (boulder throw: the first real "pick up, wind up, release").
2. Elder Gaunt (reuses the most).
3. Pallid Elder (needs his own body, and the mouth point).
4. Then one boss at a time, grey body, paint, movement, as now.

## For Yan to decide

- May shots leave from the real mouth, also when he faces up or down? (Changes where they are born by up to half a tile; speed and damage stay.)
- Is the order right, or the Pallid Elder before the Elder Gaunt?
