# Playtest: the Pallid Elder (2026-12-04)

Nothing here has been run in Unity. The harness (`Tools/compile_check`, ALL CHECKS PASSED) covers the rules and the numbers, not how it looks or feels. Ten minutes in the Testing Ground:

**Start:** main menu > Testing Ground > Bosses > "BOSS Pallid Elder". Open the Console first: any red line is the first thing to report.

1. **Look.** He should stand on the ground (feet where he walks), about 3 tiles long. Is the scale right (set at 0.8, `BossArt.Scales`)? Does he walk without his paws sliding (the walk is tied to ground distance)?
2. **Keeping his distance.** Walk at him: he should back away to about 7 tiles. Run past him: does he turn? (There is no melee yet, so a player next to him is safe. Yan: melee later.)
3. **Acid Beam** (red glint, then the clip: head level, mouth open, a jet).
   - Does the green jet leave his mouth, along the line to where you stood when he wound up, tilted at the angle of that line?
   - Stand on the line when it starts: you should be hit 4 times in 1.2 s and get Toxic Bleed. Step off the line (sideways) during the wind-up: no hit. A dive goes under a beat.
   - Does the picture line up with the damage? The line is drawn 6.5 tiles long (damage range 6.5 tiles, half-width 0.8). If the jet looks shorter or longer than where it hurts, tell me which way. Cover does not stop the beam yet.
4. **Acid Mortar** (red glint, he rears his head, the blob leaves).
   - A green ring should appear on the ground where it will land and stay about 1.5 s. The blob should fly an arc to the ring. Is the launch direction (nearly straight up, from the howl clip) believable? It lands 1.5 s later in the splash; standing inside the ring (2 tiles across each way) hurts, outside does not.
   - Too fast, too slow, too small, too hard to read?
5. **Howl.** 2 Pallid Prowlers (3 in phase 2, at most 4 alive) come in a ring round him (there are no niches in the Testing Ground), cooldown 30 s.
6. **Phase 2** (half health): the Mortar Volley, 3 blobs one after another, each aimed anew. Is it fair?
7. **Hurt and death.** Any hit plays the 3-frame flinch unless a move is playing. At the break (1 HP) the death clip: he rears, screams (frame held 0.7 s), collapses (5 frames). Execute him (the usual prompt): the skull drops ("Pallid Elder's Skull").
8. **Hit volumes.** Aim at his head, body and legs: do shots land where the picture is? He has a hit profile generated from his stand picture plus each attack clip (`HitProfiles` "boss:pallid_elder"). The head share is 55-100 % of his height: tell me if headshots feel wrong.
9. **Co-op** (only if you can): a second player should see him, his clips and the stream/blob/ring (the effects ride the snapshot). Not tested.

**Report as:** what you did, what you expected, what you saw, a screenshot or short video. For feel, say "too fast / too slow / too small", the numbers are guesses.

## What I know is missing or rough
- No melee (the swipe is parked, `pixellab_swipe3/`, Yan: "reads like a nudge").
- The beam ignores cover; the stream picture is 6.5 tiles, the number is a guess.
- The acid pool is gone (Yan: the toxic puddle did not fit); the landing is the existing acid splash.
- The Mother Hollow story flag, trophy id and zone are unchanged (`mother_hollow_done`, `mother_hollow_skull`, secret_cave); only the names changed. Old saves with her killed keep working.
- The death uses frames 1-5 only; frame 5 ends with his head on the ground. Frames 6-8 are not used.
- The boss portrait, sounds (he reuses `acid_spit`, `mother_howl`) and the roam/wake logic are the old Mother Hollow's.

## 2026-12-31: a live body, a new den, fairer rules
Testing Ground > BOSS Pallid Elder > "NEW: live". Stand behind a boulder when he draws himself up on his toes: the wave breaks on it. Watch the floor at every crack: stones come down and stay as cover. His landing is marked. What changed and what is unsure: `ArtSource/WORK_LOG.md`, "Three live bosses in one night"; boxes to tick: `ArtSource/TO_TEST.md`, last section.
