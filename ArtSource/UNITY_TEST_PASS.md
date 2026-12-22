# Unity test pass (2026-12-07) - SUPERSEDED 2026-12-22 by the sorted `ArtSource/TO_TEST.md`

> Kept for history. Several sections describe bosses and moves that were reworked or retired since (Choir, Ferryman, old Elder, Specimen, Grinder).

Source: `ArtSource/TO_TEST.md` (full detail, nothing removed). Nothing here has been run in Unity; the harness is green.
Start: pull `realtime-proto`, open in Unity, wait for compile. **Fail** = red Console error, wrong behaviour, or "looks wrong" - send a screenshot/Console text.
[2P] = needs two players/instances (never tried over a real connection).

## 0. Smoke (5 min) - do first
1. Open the project. Console red at compile? -> stop, send it.
2. Main menu > New Game (name a character). Plays, no red in Console.
3. Press ESC (pause), F4 (HUD style), F6 (2D lights on/off). Nothing throws.

## 1. Save / Load / New Game (most likely to break, wide impact)
1. Drop an item, kill someone, loot only half the body, open a door, shoot a cover tile apart, search a stash. Pause > Save, quit Unity, reopen, Continue. PASS: all as you left it, same map, squads where they were. FAIL: map regenerated, item/body gone, red errors. Note Save/Load time.
2. Make a second slot with a different world, Load it. PASS: its own world, not the first.
3. New Game right after a loaded game. PASS: no corpses, dropped items, old squads or stray hit effects; exactly one Nadia.
4. Start New Game twice in one session, then after a Unity restart. PASS: still one Nadia + one other Medic.
5. Known not saved: boss fight in progress (restarts at arena entrance), live story units.

## 2. Village start + talk box
1. New Game. E next to Yefim. PASS: intro + courier job (menu "What is going on?" first). FAIL: only a radiant job offer.
2. E at the Medic's House: Nadia's box, "patch up" works.
3. Grisha (bar): drink, "Heard anything?". Plain villager, guard, trader: box with greeting, chat, Goodbye. A passing Wanderer: "Any work for me?" offers a job. Job board: "Read the job board". Fire: "Make camp by the fire" works even with a person beside it. Story person with nothing to say: "Nothing new."
4. Fight something behind a wall / in the dark. PASS: no blood puff, hurt sound or spark at the hidden target; shots still audible; hits on visible units and on you look/sound normal.
5. [2P] A joined friend's E opens the box on THEIR screen and their answer works.

## 3. Melee slot + F parry
1. Pack (I): third slot MELEE under SECOND. Drag a blade/club/axe on (or right-click > MELEE SLOT). A gun is refused. Unslot works. Five-slot layout fits.
2. Sniper in hand + any gun as SECOND: allowed, no "goes back in the pack".
3. Gun in hand, knife slotted, press F: guard plays on the knife, gun stays equipped and returns to hand. Parry / perfect parry / block still work. No melee slotted: bare-handed parry.
4. New Game: starting blade is in MELEE. Save, quit, Continue: still there.
5. [2P] Friend sees your guard on the slotted blade.

## 4. Riot shield
1. Console clean. Buy "Riot Shield" at a trader (900 RU).
2. Pistol/SMG out, hold RMB: plate toward crosshair, slower, no sprint, trigger dead. Release: gun works.
3. Rifle/shotgun without the Shield Wall perk: RMB just aims. Melee out: RMB throws.
4. Enemy rounds from the front stop on the plate (grey spark, plate reddens); flank/behind hurt you. Explosives and melee ignore it. Durability 400: breaks too fast / never?
5. Boss rounds pass the shield.
6. [2P] Friend behind you is covered; no shooting through the plate; client sees plate + wear.

## 5. Taken door scene, beacons, tripod lights (F6)
1. Taken lab door, E. PASS: bars in, the player who pressed E WALKS (no snap) to the reader beside the door, back to camera, swipes 3 times (glove and card at his side, only up at the reader for the swipe), sergeant lines, alarm at ~6 s. FAIL: snap, floating hand/card, reader at wrong height.
2. Hold ESC: "Hold ESC to skip" shows, release resets, alarm still starts after a skip.
3. Alarm, F6 OFF: red domes on cream bases with horn sirens on the corridor's NORTH WALL, beams sweep. F6 ON: red spots turn ~1.8 s per turn, shadows behind walls. Watch frame rate ([PERF] lines).
4. Tripod lamps (Yan's sprite): ~1.8 tiles tall next to a player, off panel grey, lit after the alarm, mirrored when facing west; F6 cone starts at the lamp head, not above/below. 7 lamps are obstacles: run door to hatch with the horde chasing, too many/in the way? Bullets pass them.
5. Old steady red point lights still there: keep or remove?
6. [2P] Client sees bars, camera, reader, hand, beacons (from 6.1 s), the friend who pressed E is the one walking; skip needs all players holding ("1/2"); after the alarm client camera follows sergeant then Gaunt; shouts over heads.

## 6. Hazard bosses (Testing Ground > BOSS buttons; each lands you in the real arena)
Always: Console first after pressing each button (map load, then fight). Die in an arena: Respawn restarts it. Pause > BACK TO RANGE returns healed.
- **Pallid Elder** (Secret Cave, Mutant Den): beam = dashed line that follows you, bright after ~1.2 s, step off to dodge; mortar rings (single/line/cross/ring - standing in the ring's hole is safe); howl lane then Prowlers (cap 4); 70 % Den Rush + winded x2 window; 40 % three beams + lane. Death clip ends by itself (no E), `mother_hollow_done`.
- **Deck eel** (Drowner, Depths L3): shoot it where you SEE it (rest in water = quarter damage, on deck full, pinned double). Pole bait: shield up near a pole, slam circle lands on the pole, eel pinned 5 s. Telegraphs: faint tint = coming, stronger = hit, grey = over; readable? Bitten: carried to the edge, held 1.6 s, thrown back. 2 s window long enough for melee?
- **Gallery Choir** (Miners' Rest): four amber rings roll out from the mouths (cover/dive stops them); three lamps on the faces (shoot one: mouths stop 12 s, x2 window; all out: 6 s + splash); grasp lane drags you; 70 % scream cone + double rings.
- **Grinder** (Quarry Basin): bite lane (head open ~1.6 s after), dig-slam leaves a 25 s rubble mound (shootable cover, shouldn't trap you), burrow rush stalls on a mound in the lane (~4 s window), crew of three (3 s / all 8 s), 70 % double bite. Death: no execution, crew and mounds vanish.
- **Specimen** (Lab Gamma Signal Room): eye beam lane 1 s then bright 0.6 s (drawn from the floating eye correctly?), pulse/pull/lash marker discs, blink disc + 1.2 s opening, shoot the eye off: beams stop, brain x2 for 6 s.
- **Ferryman** (Stranded Ferry deck): bite/claw lanes, hands disc, 70 % reel lane, lantern cone starts at the green lantern (looking at it dazzles). Hands plays claw, Reel plays lure (stand-ins): acceptable? Purple spheres in Specimen strips acceptable?
- **Mind Weaver** (real flow: Coil Hall in Lattice Foundry lower floor; or Testing Ground): camera holds ~2.4 s, name card, fight; whole sprite fits; thread throw/taut/slack; phase 3 web (touch = slow + hurt, melee cuts, heart strand = 3 s x2 window, re-strings 20 s; may be too harsh); no cell jump on the skull; leave and return mid-fight, she is whole.
- **Others**: Spool, Scrap King (HP now 24000: too long?), Orderly ("Corridor" = real flow, "Theatre" = finale), Visor (Lab Beta hidden wing; E on the body in black armour).
- Land position, open ground, boss visible, intro camera right for each. New Game/Load: no boss keeps the last run's state.
- Wind-up fit: creature animations still look right? Strips on the feet line, no hop between idle/walk/attack/hurt/death. Walk/idle stutter, Grinder/Ferryman lunge double movement?
- Balance notes welcome: damage per ring, telegraph time, attack rate.
- [2P] hazard snapshot: client sees rings/lines/lanes; Choir lamps + x2 glow; Grinder mounds (walkable/shelter?), crew, window glow; Specimen eye on cord, beams, orbs, slack cord when the eye dies; Weaver snapshot; Orderly run loop; deck eel body (slam, tail, run, pinned, juveniles, death). Known not synced: Great Bell (Tier 6), Weaver hooks/puppet cords, Brain cones/bursts, boss intro/death scenes.

## 7. Small stuff
1. Execution poses with a gun in hand + shotgun head-off.
2. Lab floors: four new code-drawn floors, one per map, look OK?
3. Stutter: walk around busy maps; any [PERF] Console lines?
4. Testing Ground arenas: do other squads sit near the arena on Scrapyard / Quarry Basin?
5. Lighting F6 (stage 1 wall shadows): flashlight shadowed, nearest lamps cast shadows; frame cost.
