# To test in Unity (sorted 2026-12-22, in the order you meet things)

Nothing below has been ticked by anyone. Everything is built and the offline harness is green, but only Yan can judge feel, look and sound. Tick a box only after playing it; send what looks wrong (Console text or a screenshot).

**What the automatic Unity check already covers** (`Tools/autocheck/run.ps1`, last run 2026-12-22, WORK_LOG "map-load freezes, final state": 54 of 54 maps and boss arenas load, no console errors, world art on screen, load times). It does NOT cover: HUD, audio, gameplay, fight feel, readability of telegraphs, real co-op. Items marked **[auto: load only]** have their "does it load without red" part covered; the rest still needs eyes.

**Where the old list went.** The full 2026-12-22 list (1008 lines, 314 boxes) is kept unchanged in `ArtSource/TO_TEST_ARCHIVE_2026-12-22.md`, with a "Sorted" note under every section saying what became of it. Item tags like *(old: Village start bugs)* name the archive section. `ArtSource/UNITY_TEST_PASS.md` (2026-12-07) is superseded by this file.

**New work goes at the bottom** under "Added since the sort". Keep it one box per thing a human has to judge. Nothing is tested until Yan says so; write "harness only" if that is all there is.

Legend: **[2P]** needs two machines (never tried over a real connection). **[Yan decides]** needs his call before testing means anything.

---

## 0. Smoke (5 minutes)

- [ ] Open the project: no red in the Console at compile. Press Play, main menu: the ground under the village shows (not black) and the backdrop goes dusk/night with the campfire lit. *(old: Menu black ground)*
- [ ] New Game: a "LOADING..." screen shows briefly, the map completes (props, roofs, exits, player marker), nothing moves or shoots during the load, ESC to menu mid-load then New Game again works. Same for entering any tier or dungeon. In `[PERF] HITCH` lines the worst load frame should be well under 1 s. **[auto: load only]** *(old: the three 2026-12-22 map-load entries)*
- [ ] ESC pauses; Options opens over the game (controls, language, Lighting Low/Medium/High) and Back returns to the paused game; F4 switches the HUD style. *(old: RT fix thread)*
- [ ] Save, quit Unity, reopen, Continue: dropped item, half-looted body, opened door, shot-apart cover, searched stash and squads are as you left them, same map. A second slot is its own world. New Game right after a loaded game starts clean (no corpses, items, old squads, stray effects). Note save/load time. *(old: Talk box, save/load; Unified talk box)*

## 1. Tier 1: Bonfire Village and your first hour

### The village
- [ ] Yefim (E): his introduction and the courier job, not a radiant job offer. Nadia (E at the Medic's House): her box, "patch up" works. Exactly one Nadia and one other medic, also after a second New Game in the same session and after restarting Unity. *(old: Village start bugs; Fix pass 12-08)*
- [ ] Every friendly person opens one talk box (greeting, service, "What is going on?", chat, "Any work for me?" for a Wanderer, Goodbye). Grisha: drink and rumours. "Make camp by the fire" works with a person beside it. A story person with nothing to say answers "Nothing new." *(old: Talk box; Unified talk box)*
- [ ] The job board looks like a board on legs, shows 3 notes; taking and finishing all 3 leaves it bare until the next day; a 4th job says "You already carry 3 jobs." *(old: human bosses circle, quest board bullet)*
- [ ] Village people: lines and prices read right in English and pt-BR (no stray "de dano"), lockers and workbenches always say something, no rookie with a machine gun or sniper. *(old: Village people, dialogue, jobs)*
- [ ] Village fights: guards and the three gate guards shoot raiders and mutants on sight; villagers hit by a raider do not turn on you; raiders on quest squads stay out. *(old: Village combat and AI)*
- [ ] Fight something out of sight (behind a wall, in the dark): no blood puff, hurt sound or spark at the hidden target; gunshots are still heard. *(old: Village start bugs)*

### Your body and hands
- [ ] Pack (I): the case with tabs; hover a gun for its stats line; MAIN, SECOND and MELEE slots; drag MAIN/SECOND/MELEE onto each other and they trade; a gun is refused in MELEE; a sniper in hand with any gun as SECOND is allowed; the starting blade sits in MELEE and stays after save/Continue. Item icons are sharp and consistent (artifacts, keys, mutant parts, boss trophies, suits); no white squares. *(old: Melee slot and F parry; Weapon stats in the pack; item icons x3; icon sizes)*
- [ ] Quick slots: six cells in the pack, drag a consumable on; keys 1-6 use them; 5 and 6 default to grenades; the RE4 HUD diamond shows all six without overlap; picks survive a save. *(old: Quick slots 1-6)*
- [ ] Y cycles main, second, melee; LMB swings the drawn blade; F parries with the slotted melee while the gun stays equipped and returns to hand; with no melee slotted F is a bare-handed parry; a PERFECT parry (first 0.2 s) catches a human's melee swing when your hands are empty. Picking up more than the bag holds drops the surplus after ~0.5 s with "No room in your pack". *(old: RT fix thread; Melee slot; 2026-12-11 Yan's four)*
- [ ] Gun feel: tracers and pellets leave the gun level when you aim left/right at empty floor, and only climb onto a big body over the last ~1.5 tiles; the first execution after New Game does not hitch; gun executions and the shotgun head-off play. *(old: Shots from above; Bullets vs big sprites; Execution freeze; Execution poses; revolver fanning)*
- [ ] Dive (V): the blob shadow stays flat on the ground through crouch, roll and landing. Roll Out (needs Professional rank): dive then Space in the last 0.3 s gives a 0.3 s roll; guns and hands spin with the body on every gun class. *(old: Testing Ground black screen + dive shadow; Roll Out)*
- [ ] Going down: no death before the bleed-out runs out, bleed/poison cleared on going down, a long frame cannot bleed you out. **[Yan decides]** the notes disagree on the bleed-out time: ~40 s (12-10) versus 10 s solo / 30 s with a friend (RT 9mc). Which is current? *(old: 2026-12-10 downed + hitch; Downed + bleed/toxic)*
- [ ] Flashlight (U): works while downed; the beam is long and wide (counts as sight underground); Low/Medium/High all look sane. *(old: flashlight x2; Wider flashlight)*
- [ ] Riot shield (900 Ru at a trader): hold RMB with a pistol or SMG, a plate toward the crosshair, slower, trigger dead; front rounds stop and redden it; flank and behind hurt; boss rounds pass; 400 durability is a guess. **[Yan decides]** the stand-in art is code-drawn. *(old: Riot shield)*
- [ ] Hitting people: wounding a Neutral human no longer aggros his faction, killing him does (-10 rep). Melee-armed humans run straight at you instead of hanging back. *(old: 2026-12-11 Friendly fire; melee enemies rush)*

### Walking the map (Tier 1 is 300x300)
- [ ] Walk the gate to the fork to the Scrapyard exit and the Industrial Basin exit: length feels right, road, stream, causeway and lake meet the old clusters without seams. Dungeon doors still work: Rust Culvert (Secret Cave), Chapel Crypt, Farmhouse stairs, Loading Office hatch, Pump Room, Flooded Bunker door. The lake jetty eel easter egg. **[Yan reviews the renders first, `maps/renders/tier1_300/`]** *(old: World stage 2)*
- [ ] Squads live in places: by day at camps and building doors, at night inside buildings; they get through doors; no 3-4 squads bunched on one landmark; a wiped squad is replaced after some game hours (F10 skips an hour); enough packs to meet. *(old: World stage 1; NPC population)*
- [ ] Mutants move in straight lines on open ground, play the bite animation before the damage lands, packs do not stall or bunch oddly; the "!" over an enemy fills yellow then goes red. *(old: Hound follow; Mutants walk freely; Mutant attack hitboxes)*
- [ ] Look: roofs open by line of sight and fade smoothly; walls fade to ~0.22 behind a unit; fences have end posts; trees are the 12 code-drawn variants, block their tile and fade when you walk behind; props share one muted palette; doors swing (6 frames, you can walk through from frame 0); lockers, cabinets, fridges and chests show open after you search them; "...Safe" stashes look like safes. *(old: Rendering fixes; Animated doors; Animated containers; One prop palette; Weathered props; Code-drawn leafy trees; Records Cage)*
- [ ] Lighting at night near the campfire and a lamp (Medium/High): sun shadows follow the clock, people, trees, rocks and crates throw ground shadows and none darken their own sprite, the flashlight is shadowed by props. Dead mutants draw under a living player. *(old: Real lighting stages; shadows steps 1-3; F6 lights)*
- [ ] Performance: walk and fight for two minutes outdoors; send every `[PERF] HITCH` line and the "map view rebuilt" lines if anything stutters. *(old: Stutter passes)*

### Your hound and squad orders (the last feature)
- [ ] Testing Ground > Mutants > HOUND: pick a form; it stands beside you, sharp art, follows your walk and sprint in smooth curves, bites a Blind Maw and a dummy, you cannot hit it, enemies sometimes go for it, downed it limps off and returns ~60 s later, it survives save/load and zone travel. Hold Z (~0.2 s): attack-on-sight / defend only / ignore; middle mouse pings a spot or focuses an enemy. *(old: hound entries x4)* **[2P]** each player's hound, the client sees it bite.

### Tier 1 story and places
- [ ] Pavel in the Flooded Bunker walks home with you; the Culvert canister and the Blight Brute chase; the reveal at the Medic's House; the night defence (4 husk waves, win rate never measured). *(old: Flooded Bunker v2; STORY_STATUS Tier 1)*
- [ ] Dungeon walk-through, one run each with the keys: Secret Cave v2 (rockfalls and pry bar, iron gate, Weir wheel, Brood Run), Chapel Crypt, Pumping Basement, Flooded Bunker. Doors, levers, pumps and codes work, no furniture in doorways, washroom stalls look right. **[auto: load only]** *(old: Secret Cave v2; dungeon queue entries)*
- [ ] **Pallid Elder** (Secret Cave den, or Testing Ground > BOSS): he never walks, only hops between four spots; head-down clips are acid beam/HOSE/spit, head-up clips are SLICK/howl/drool; the HOSE has one gap, the SLICK pool burns and eats crates (7 boulders stay), the howl lane brings Prowlers, the crossfire in the last quarter; the bar says PALLID ELDER; the death clip ends by itself. Too hard or too short for the first boss? *(old: Elder remake; Elder co-op + cover pass; Elder bullets as pixelfx)*
- [ ] **Ferryman** as an ordinary mutant: in the Fishing Village lake only the lantern shows; shoot it and it surfaces blind for 3 s; on the shore it bites and shoves you toward the water; "lights on the water" at the Headman's House. *(old: Ferryman and Choir as ordinary mutants; Ferryman/Choir hitboxes)*

## 2. Tier 2: the road north
- [ ] Arrival from the Tier 1 causeway/cutting; walk gate to hub; the 11 new camps; the valley not too empty; Loading Dock, Crusher Pit, Valley Mine adit entrances. *(old: Tier 2 at 300x300)*
- [ ] **Taken door scene**: E at the lab door, the player who pressed E walks (no snap) to the reader beside the door, three swipes, sergeant lines, alarm at ~6 s; hold ESC to skip. Corridor: beacons hang on the north wall (dark until the alarm, then glow and sweep), 7 tripod lamps are obstacles but bullets pass, lamp size and F6 cone origin. Run the corridor with the horde chasing. *(old: Cutscene toolkit; Taken corridor x3; Fix pass 12-08 beacons)*
- [ ] Taken ladder: answer the sergeant and go down the hatch: the maze appears and the black lifts (no freeze); leave the tunnels and the camera follows you. Horde FPS (read `[PERF]` `rt.enemies` under ~5 ms). *(old: Fix pass 12-08; Taken horde FPS)*
- [ ] Scrapyard bosses via Testing Ground (Spool at the Dog Kennels, Scrap King at the Nest): land on open ground, intro camera, breather, circling, guard/parry. King: ground pound ring, scrap throw (the hammer visibly flies, a sidestep beats it), jump slam (disc locks 1.0 s, landing puff + shake), phase 2 hammer spin. Spool: barbed combos, "Beyblade" spin with the bat orbiting. Is King HP too long? *(old: human bosses circle; Scrap King jump slam; Spool Beyblade; scrap throw; Bosses and fights)*
- [ ] Valley Mine v2 (Lamp Room start, one pry bar opens four rockfalls, keypad, powder magazine, breaker, blast doors) and the **Gallery Choir as an ordinary mutant** (it stands and sings 4 s, the ring fills, unaware mutants within 20 tiles head for you; one grab). *(old: Valley Mine v2; Choir (ChoirSong) entry)*
- [ ] Crusher Pit v2 and Secret Lab Alpha: keys, levers, vault chain. **The brain in the vat** (Alpha): shatter debris with no cover near, the ring of orbs stays inside the room; **IT REMEMBERS YOU** flags after the fight. *(old: Crusher Pit v2; the brain in the vat; Specimen designer review)*
- [ ] Taken story beats beyond the door: Bogdan/Yefim's last request, the Runner, Liberators' bridge, trail and escort north (never run in Unity). *(old: STORY_STATUS Tier 2)*

## 3. Tier 3: Safe Haven
- [ ] Arrival from Tier 2 at the hub's south gate; bazaar stalls; hub to Sentinel Outpost; Ghost Town and Vanguard exits; Dried Lake not too empty. *(old: Tier 3 at 300x300)*
- [ ] Lev, the pills, the Sub-Station, the leak, Osei's alternative pills source. *(old: STORY_STATUS Tier 3)*
- [ ] **Door Under the Dock / Elder Gaunt**: infested tunnels, the door fight; the Elder is claws (2-3-4 hit combos with pale discs), horde calls at 75/40 % (he points, the wave runs out), the enraged hunt, the telegraphed slam + ground wave; no scream cone, no shriek, no lunge any more. Is phase 1 too empty? Annex horde scene: the siren and scream are steady, mutants along the south wall can be hit. *(old: Elder Gaunt ice moves removed; Horde scene)*
- [ ] Stranded Ferry v2 and its rooms: three decks read as one ship, bosun's body opens the gate, one pump drains all three floods, the chief's log gives the keypad code, rooms are furnished (galley, saloon, bridge...), the ferry's Ferryman is a retired boss (TG only). *(old: Stranded Ferry v2; rooms pilot; Lock gate)*
- [ ] Sub-Station Depths: husks fight you (no "friendly" talk prompt), every section reachable once the key chain is done. **Deck eel** (Drowner, Depths level 3, or TG): shoot it where you see it (resting in water 30 %, on deck full, pinned double); head slam / tail / serpentine telegraphs red and readable; the head lands on the outline when it fills; bite: parry in the last 0.6 s then mash F to pin its head on a pole; juveniles; the body ribbon bends cleanly; it slides along the deck edge between slams. *(old: Substation husks; Deck eel x6)*
- [ ] Water Works: two Ferrymen in the Dried Lake tanks. Maintenance Tunnels v2 (Rail Culvert, Perception DC 15 entry, amber lever, fuse, badge, breaker, roller door). *(old: Ferryman entry; Maintenance Tunnels v2)*

## 4. Tier 4: the Barrier
- [ ] Arrival from Tier 3; walk the south gate to the compound; Deep Caverns, Camp Shelter and Secret Lab Beta entrances; the town streets. *(old: Tiers 4 and 5 at 300x300)*
- [ ] The Barrier siege (90 fanatics, beats at 30/55/75, Preacher): the pulse is a round purple disc that fills 1.4 s then hurts only inside it (a dive passes), the shell timer disc, the core goes to the nearest living player, Osei's "core on his back" once per fight; core intact/cracked on his bar; win rate never measured. *(old: Preacher fairness; Boss review fixes; audit part 2)*
- [ ] **Visor** in Lab Beta's hidden wing (break the Cracked Wall with E, E on the body in black armour): fast knife strings (Stitch, Cross-cut, Slip and stab) parryable, knife throw lane, line dash lane (0.8 s lock), guard pips. **Verger**: Reaper's Zig readable. Both: breather, circling, they do not block damage. *(old: Visor strings; Visor line dash; Verger Zig; human-boss breather)*
- [ ] Deep Caverns, Camp Shelter, Secret Lab Beta v2 walk-throughs (levers, badge, fuse, keypad, steam door, shutter). *(old: dungeon queue entries)*

## 5. Tier 5: the Array
- [ ] Arrival, Quarry Basin north rim to Bosch, the road of Obelisk squads, Bunker Apron, Hangar Door (5 s ember disc), Grey Heavy, Control Hall: the whole `array` chain end to end. Is the bunker room big enough for the fight? Stand-ins listed in the archive. *(old: Tier 5 story chain)*
- [ ] **Array Commander**: shield while his guards live (10 s clock when 2 are left, then Tolik tackles), waves at 66/33 %, 3:00 broadcast clock then THE SONG PEAKS (trickle Fanatics every 8 s), gravity sphere and shockwave readable, down only 3 s after the tackle. Marshal and Commander suits wear and drop. *(old: Array Commander; Marshal suits; Boss review fixes)*
- [ ] **Grinder** (Underground Labyrinth, Perception 18, sand cave with three lever gates, 8 wall holes): the head runs the straight track to the next hole, no hole jumps; bite lane, dig-slam, scoop, burrow ring outline locks 0.45 s before it lands; Cross leaves a 4 s low wall; ring body and spikes read; the arena fits it. *(old: Grinder entries x7; Grinder's Gallery)*
- [ ] **Mind Weaver** (Coil Hall behind the bus-switch doors): camera holds ~2.4 s, whole sprite fits, hitbox hugs the sprite (F6), threads, puppets on strings (three melee hits drop one), phase 3 web, cuttable threads have a halo, death fade then the cache. *(old: Mind Weaver x5)*
- [ ] **The grown Specimen** (Tier 5, Lab Gamma, reached from the broadcast van; Signal Room, grown over with flesh): it hops between four anchors, bullets come from its body, the eye on its cord (shoot it off), brain takes 40 % while the eye lives, SPOREFALL, CLOSING WALLS, weeping, cracks at 75/50/25 %; the flesh floor and walls pulse without hitching on entering; badge, power and keypad doors; wakes only past the Archive door. *(old: grown Specimen; Ground growth x3; Secret Lab Gamma v2; Specimen designer review)*
- [ ] Lattice Foundry lower and Dry Dock Tunnels walk-throughs (badge, fuse, valves, levers, the one drain). *(old: dungeon queue entries)*

## 6. Tier 6: the Siege Ward
- [ ] The `ward` chain: Sub-Station House drawer, Ward Bridge and Sergeant Oles, Ward Gate mortar disc, Admissions Hall, Gallery Door and the three portal answers. Landmark spots sensible in the 300x300 map. *(old: Tier 6 story chain)*
- [ ] **Marshal Varga**: thrust/butt/flurry, his Frontier Revolver fans the hammer at the hip (3x rate), gunslinger (walks to cover, aim line, fan the hammer cone), dynamite discs, the revolver in hand, execute or spare. Is he fair? *(old: Marshal x3)*
- [ ] **Hospital Morgue**: the swarm chase from the Landing's power door (corridors big enough, nothing stuck), the control-room desk gives the torch, the flame jet and fuel bar, fuel caches, molotov (T), the hive door shuts, hatcheries burn in ~10 s, the Orderly finale. Slashes read as crescents; he walks and does not teleport. **[Yan decides]** the old Orderly fight still exists until the new one is accepted. *(old: Orderly entries x8; Morgue Torch; swarm entries)*
- [ ] Bell Tower and the Choir (ChoirBoss): never run, not synced. Siege Catacombs v2 walk. Underground Bunker v2 (entry from the Abandoned City, Perception DC 19). Smugglers' Tunnel v2 (the notes do not say which tier). *(old: Siege Catacombs v2; Tiers 6 and 7 at 300x300; Underground Bunker v2; Smugglers' Tunnel)*

## 7. Tier 7: the descent
- [ ] Siege Ward service door to the lift (all living players must be in the cage), Cooling Tunnels acid discs, the airlock wire, the race, the gate and LISTEN (hold fire 11 s). *(old: Tier 7 story chain)*
- [ ] **Calm Voice** arena: the Giant Door lab, floor guns (E to man), horde calls from both caves, corruption patches, the giant's FIST/ARM/FACE markers every 7 s in phase 2. The ending is a stand-in ("TO BE CONTINUED"): **[Yan decides]**. *(old: Calm Voice arena; overnight batch)*

## 8. Bosses, shared checks (do once, on any boss)
- [ ] Testing Ground > BOSS buttons: Console clean after each press, you land on open ground near the lair, intro camera right, Respawn restarts, BACK TO RANGE heals you. **[auto: load only]** Retired bosses still listed there: Gallery Choir, Ferryman. *(old: Testing Ground boss entries)*
- [ ] Telegraphs: a faint tint is coming, stronger is hurting, grey is over; readable on light and dark ground; the boss's lights cast on the floor in dark arenas; no hit through walls from slam rings. *(old: telegraphs style B; boss effect lights; No more hits through walls)*
- [ ] Hit shapes hug the sprite (F6), shots at head and feet land, armor lowers boss damage, no "1 damage" hits while a boss is in a breather. *(old: Boss hit shape; armor vs boss damage; 1 damage bug)*
- [ ] Effects (pixelfx) are the same size as the move's marker, hard edges beside the sprites. *(old: fx sized to hit areas; strips fitted)*
- [ ] After New Game or Load no boss keeps the last run's state; boss deaths end by themselves (no E prompt). *(old: Bosses and fights)*

## 9. Co-op: one real two-machine session (never tried over a connection)
Host and client must be on the same build (the snapshot format changed several times).
- [ ] **[2P]** Join by code: the friend appears, walks, shoots, goes down and is revived; the client sees fog/storm/rain, enemies as mirrors, damage numbers and log lines. *(old: full-review fixes; Net notes)*
- [ ] **[2P]** The friend's E: talk box on their screen, doors, containers, keys, levers and pumps change for both; late joiner sees opened doors after a few seconds. *(old: Unified talk box; Co-op dungeon keys; doors; containers)*
- [ ] **[2P]** Friend's pack and gear: reloads from his pack, kills fill his pack, human kills cost his reputation, his armor reduces the damage he takes, his flashlight lights for the host, his quick slots work, his hound and guard show. *(old: full-review fixes; armor vs boss damage; flashlights; quick slots)*
- [ ] **[2P]** Cutscenes: the Taken door scene, ESC skip needs both players; Tier 5/6/7 scenes; the lift needs all players. *(old: Cutscene toolkit; story chains)*
- [ ] **[2P]** Any boss fight: the client sees the boss, telegraphs, bullets, hazards, bars and deaths; boss HP is +60 % per extra living player; the client's shots hit the mirror. Specifically: Elder pools and lanes, Specimen eye and cord, Grinder run and outline, eel body, Weaver size and hands, Array Commander clock and guard count, Orderly walking. *(old: Co-op sync of the hazard bosses; Boss co-op health; per-boss co-op bullets)*
- [ ] **[2P]** Swarm and torch: the second player sees the same swarm, the hive door shuts for both, a second torch burns but only the first shows a fuel bar. *(old: swarm entries)*

## 10. Portuguese (pt-BR), one pass at the end
- [ ] Switch to pt-BR in Options; play a firefight (barks), read a rumour, a Lev mission, a boss title card, the status line, an epilogue card, a radiant job paid out, a road toll, the Liberator search. Look for English left over, wrong `{}` pattern catches, text overflowing frames. **[Yan decides]** open wording questions listed in the archive (faction names, "vocês", "É o tempo", Pitman's Ram Key). *(old: pt-BR append; pt-BR batches E-I)*

## 11. Waiting on a decision before testing means anything
- Stranded Ferry's ship picture is not drawn in the game (only the mask), so there is nothing to compare. *(old: Stranded Ferry: Gemini ship footprint)*
- Boss weapons in the Testing Ground were scrapped; Marshal's unique rifle, Tamsin/Varga sprites, Tolik sprite, Yarka sprite are stand-ins.
- The Orderly's old Boss.cs moves are unreachable code; delete after Yan's OK on the remake.
- Gallery Choir and Ferryman as bosses are retired; their Testing Ground buttons remain.

---

## Added since the sort
(new lines from other threads go here, newest last)
- [ ] Elder Gaunt below 40 %: the two-fist slam (now the double ring) starts only after a claw combo is over, and heavier armour takes less from it.
- [ ] **Boss fixes, 2026-12-22** (harness only; the first five solo):
  - [ ] **Calm Voice**: at each horde call he stands untouchable (rounds and blades ring off) until the horde is dead, 25 s at most, then says "Enough. My turn." Is it clear that he cannot be hurt? The slowing floor patches are violet now, not red: can you still see them on that floor?
  - [ ] **Marshal Varga**: rounds hit him whenever the revolver is in his hand (cover trips and the hammer fan). He was bulletproof 76 % of the fight, now about 31 %. Too easy with a rifle?
  - [ ] **Scrap King**: the hammer throw glints red like his other unblockable moves (no shouted name: that was wrong here).
  - [ ] **Hive**: run the torch dry, let go of the trigger: the tank fills back to a quarter in about 12 s, enough for one hatchery. Too generous or too slow?
  - [ ] **[2P]** Hive: when the torch carrier dies for good, the nearest friend standing gets the torch with what was left in the tank.
  - [ ] **[2P]** Any boss: you dive under a swing while a friend stands in it: it hits the friend, not you.
- Orderly sprite: strips baked to 166x107 (Lanczos, ArtSource/bake_orderly_small.py) instead of a runtime Point shrink at 0.6; `UnitSprites.HDFx(fullH)` keeps the world size. Check: Orderly in Testing Ground is crisp, same size as before, feet still anchored.

- 2026-12-22 Mind Weaver: she no longer jitters (the mutant AI used to walk her and Tick snapped her back; Rt.cs skip) and her hitbox stays on her sprite; shoot her from the side and from below and tell me if side shots still miss. Her attack gap and the Pallid Elder's are doubled (Weaver 7.2 - 0.8/phase, Elder 5.2 - 0.6/phase).

- 2026-12-23 Mind Weaver strands redrawn as "Silk" (Yan picked option C from the preview; `CombatFxView.Weaver.cs` `Silk()`): outlined pale thread on the pixel grid, fibres, dew beads, warm ramp for heart strands, grey for residue. Check in Unity: do strands read on every floor, is the taut hum band as wide as the hit (0.22 + foot), quad count/FPS in the web phase (14 strands + hearts), co-op client sees the same (data unchanged, same view code). The preview was Python; the Unity quads are rotated, so edges may be softer than the preview.

## 2026-12-23 Grinder mouth, code-drawn (never run in Unity)
- The PNG mouth is gone: `boss_grinder_head.png` is now the code-drawn maw (`grinder_body_test.py maw()`, 112 px, ring lip, three rings of hooked teeth, dark throat). `CombatFxView.GrinderBody.cs` points it where the neck points and squashes it by how much it faces the camera (down the screen = full circle, sideways = oval, up the screen = flat and darker). Check it in Testing Ground > Grinder at every heading: no mirrored/jumping head, it sits on the first ring, size next to the body (3.5 tiles vs 2.7 thick). Preview: project files grinder/grinder_maw_angles.png.
- 2026-12-23 Mutant voices + boss-move sounds (real CC0, `MutantVoice.cs`, `import_creatures.py`; never heard in Unity, Claude cannot audition): (1) Console clean, the new `mv_*`/`hz_*` wavs import (Audio folder, new .meta files appear). (2) Spot a Prowler/Maw/Brute: a growl as the red "!" shows (once per 8 s per mutant), a snarl on each bite/claw, a yelp on some hits, a death cry. Big bodies should sound lower. Bug swarm = chitters, Weavers = alien sounds. (3) Eel (Testing Ground): the head slam thuds with a splash (`hz_slam_heavy`), the tail lash whooshes, the serpentine band is one water rush. Grinder = rock slam, Ferryman = splash, cones = a breath/spray, rings = a deep boom. (4) Co-op: a joined friend hears the same (view-side, no packet). Tell Claude which families sound wrong (which file) and it re-picks from the packs.

- 2026-12-23 Gun sounds by caliber (`Sfx.ShotGroup`, `import_gun_groups.py`; never heard): fire a 9mm pistol, a .45, a revolver, an SMG, 5.56 / 5.45 / 7.62 rifles, an LMG, a lever rifle, a bolt rifle, a .50 and a shotgun: each should sound clearly different from the next and vary shot to shot (3-6 takes each). Level against the old sounds is matched by loudness only; tell Claude which feels too loud/quiet. Reloads now have 2-3 takes each. Also the bullet-hell bosses' shots (Specimen, Elder, Brain, Orderly) now make a sound per volley.

- [ ] **Elder Gaunt, the new fight, 2026-12-22** (Testing Ground > BOSS The Elder Gaunt; also from 75 % / 40 %):
  - [ ] Phase 1: Bone Rake. Can you see the gap between the three lanes in time, and do the bone shards look right on that floor? A boulder must stop a lane.
  - [ ] ~~Phase 1-2 ground bubbles and Prowler packs~~ removed 2026-12-27 (mini-gaunts, see the bottom).
  - [ ] Phase 2: he coils and charges. Hiding behind a boulder must get you hurt; the boulder is gone after it. Does the sped-up walk pass for a run?
  - [ ] Phase 2, not confirmed by the Unity check (its log cannot tell them from the other claw marks): claw marks open a second later where you stood. Do they appear, and are they readable among the claw discs?
  - [ ] Phase 3: bait the charge into the cavern wall: he kneels 1.8 s. Long enough to be worth it?
  - [ ] Phase 3, not confirmed by the Unity check either: both fists, twice. Out of the first ring, back in for the second. Does his second pound match the second ring?
  - [ ] The boulder burst (`gaunt_rock`) and the pound (`gaunt_pound`): does the picture match the marked area it goes off in (burst radius 1.9 tiles, first ring 3.8)? They are drawn at a fixed size, not scaled to the area.
  - [ ] Damage (slam 200, ring 140, rake 150, echo 130, charge 280) and the length of the fight: all first guesses.
  - [ ] **[2P]** A friend sees every mark, the charge, the broken boulders and the boss bar; charges go for whoever stands farthest away.

- 2026-12-23 pause stutter: cause was SaveSystem.HasSave() parsing every save (6 s with 16 saves); it now only looks for a character file. Test: ESC opens instantly; LOAD still shows with saves.

- Ward Hulk (2026-12-23): HP 10000 -> 3000; melee damage now lands on frame 5 (the fists-down slam) at 660 ms, was frame 3 (arms still raised) at 465 ms. Check in the morgue: the hit should land as the fists hit the ground. Co-op: the clip and the hit are host-side, nothing new to sync. Note: `ArtSource/export_room_mutants.py` picks the contact frame by widest extent and would regenerate 3 for the Hulk.
- [ ] Elder Gaunt, 2026-12-24 (harness only): The double ring and the wall crash shake the screen (too much? too little?).
  - [ ] **[2P]** The friend hears the Elder's rake claw, his screams, the rock breaks, pounds and burrows, and their screen shakes.

- 2026-12-24 EVERY hazard boss: floor discs, rings and lanes were drawn as faint squares (a code bug); they now draw as round discs, real rings and soft lanes at the written strength, about 3-4x stronger. Look: too strong or right? The eel's extra 2.6x is removed (it only made up for this).
- 2026-12-24 Elder Gaunt: rake gouges are torn (jagged, thinning), not three ruled lines; the double ring's second hit throws rocks up round the ring.
- 2026-12-24 Ring attacks (Gaunt double ring, Choir, Scrap King, Array Commander): no floor light in the safe middle any more. Check the centre looks safe.

- 2026-12-24 Elder Gaunt: warnings have crisp edges; the rake is claw marks in the dirt; dust and chips on claw, slam, ring, echo and burrow hits. Edges and rake marks lie under characters and props; on Low lighting they dim with the night. Check on a joined friend too.
- [ ] **Scrap King polish, 2026-12-24** (harness only):
  - [ ] Ground pound: grit hops in the ring while he lifts, is thrown up when the hammer lands, with a shake. Does it read as "not there, not here either: stand close"?
  - [ ] Crush: a thud and a small shake when he lands, even when it misses.
  - [ ] **[2P]** The friend sees the white/red glint and the parry spark, hears the pound and jump-slam landings, sees him leap on the jump slam (not on Crush yet).
- [ ] **Verger polish, 2026-12-24** (harness only):
  - [ ] Toll: a pale ring on the floor shows how far the bell stroke reaches. Is it visible and the right size?
  - [ ] Husk call (75% and 35%): he raises the scythe and a low bell note sounds. Does it read?
  - [ ] Reaper's Zig (crop-swipe poses): still unjudged. Scythe held the right way at rest and mid-swing?
  - [ ] **[2P]** The friend sees his wind-ups, the glint, the counter over his head, the thrown scythe, the hat coming off, the red glow, name cards and MASH PARRY prompts (same for the other human bosses' wind-ups and counters), and can mash out of the chain.
  - [ ] **[2P]** The friend sees the white/red glint and the parry spark, hears the pound and jump-slam landings, sees him leap on the jump slam and the Crush.
- 2026-12-24 Mind Weaver polish (side branch claude/project-thread-42dp79): sounds on every beat (throw, taut twang, hook sinking, spindle slam, puppets hauled up, strands creeping back, her wake and death cries), screen shake on the two cracks, her death and the spindle slam, she throws again for the second fan / net volley, she sags when her hook cord is cut in phase 2. **[2P]** the friend now hears her sounds, sees the name card and the intro / death camera hold.
- 2026-12-24 Mind Weaver from the first recording: the crack / heart-cut / cord-cut bursts sit on her ribs (were at her tail); calling the puppets no longer draws a stray sweep fan. Harness only.
  - [ ] Ground pound: the ground round his feet stays clear (only the ring is red). Testing Ground: only one Scrap King at the Nest.
- 2026-12-24 Ring attacks (Gaunt double ring, Choir, Scrap King, Array Commander): no floor light in the safe middle any more. Check the centre looks safe.
- [ ] 2026-12-24 tinted effect puffs now show their tint (they drew in the art's own colour): the Verger's phase-2 motes and every boss's phase aura should be red, not purple; the red warning spark red; the white one and the parry spark warm white.
- [ ] **Scrap King and Verger, new moves** (Testing Ground > Humans tab > orange "TEST WITH NEW MOVES", right under each boss's normal entry; today's bosses are unchanged everywhere else). Fight both versions and compare:
  - [ ] **[2P]** The friend sees the version the host picked.
- [ ] **The Visor, new moves** (Testing Ground > Humans tab > orange entry under the Visor's; pull the hatchet and he gets up). Harness and code renders only:
  - [ ] He springs back up to 3/4 of a tile before each blow and comes in again. Can you still hit him in his wind-ups, and do bullets and blades land where you see him?
  - [ ] Corners and walls: he never slides into one. Ice pick, Lunge and Execution: spring back, then the rush, one smooth motion.
  - [ ] The longer knife: does it stop where his hits land? Knife throw and line dash still look right.
  - [ ] **[2P]** The friend sees the same steps and leaps (his leaps were never shown to a friend before, today's version included).
  - [ ] Every attack: the body crouches, steps and lunges, the weapon follows your direction. Do the wind-ups still tell the moves apart in time to dodge?
  - [ ] Weapon and hands sit right on the body, the shadow follows, nothing jumps between two moves, when stunned, thrown, parried or executed.
  - [ ] Verger's reach went from 2.9 to 2.35 tiles (his hands are closer to the body now). Do hits land where the blade is? Up and down the blade looks shorter than sideways. Is he too easy?
  - [ ] Verger without his hat (phase 2), and his coat tail and scarf while he moves.
  - [ ] **[2P]** The friend sees the same poses, also on a guard and when the weapon is knocked aside.
  - [ ] After the finisher the hammer / scythe lies on the floor at the body's feet, not standing up. **[2P]** for the friend too.
  - [ ] No stutter the first time he does a move (Feint Cut and Hook were the worst). Is the cathedral's loading screen much longer?


- 2026-12-25 Elder Gaunt light: a soft light over him for host and friend, does not read as a halo (Medium or High lighting; none on Low).
- 2026-12-24 Elder Gaunt: hit chips look like rock? Far ring of the double slam readable? No gold square under him during the fight (host and friend).
- 2026-12-24 Elder Gaunt double slam: far ring edge stays cream in the dark (not grey), centre still reads safe; dust pixels match the rocks. No console errors from the unlit material.
- 2026-12-25 Elder Gaunt moves: wind-ups read longer, hits feel heavy, smear sits at his claws (both facings), ghosts trail the charge, friend sees the same.
- 2026-12-25 Elder Gaunt arena: claw marks, old blood and bones show on the floor, warnings still read over them, nothing blocks; new rocks look right.
- 2026-12-25 Elder Gaunt: rake reads as claw marks; you are easy to find in the arena; late in the fight he stands out from the red adds.
- [ ] New rocks, stones, tyres and rubble (branch claude/project-thread-suovua, not merged): walk past them in the scrapyard and perimeter. Do rocks still read as cover, and does the rubble read as walkable, in day and night?
- [ ] New pines: no gap, no more than 2 alike side by side; they sway gently, neighbours out of step; walking behind one still fades it; no new stutter in dense forest (also with Lighting High: their ground shadows stay still). (branch claude/project-thread-0j8ll5)
- [ ] New bushes and dry brush (branch claude/project-thread-suovua): can you still see them well against grass, day and night?
- [ ] New sandbags, log barricades and fences (branch claude/project-thread-suovua): do the pieces join, at corners too, and do they still read as cover?
- [ ] New debris, reeds, pillars, tanks and vehicles (branch claude/project-thread-suovua): do the angled buses and carriers match where you actually get blocked?
- [ ] New concrete barriers and block walls (side branch): do runs and corners join cleanly, and does the cover match what you see?
- [ ] **New pines** (in realtime-proto, passed the Unity check): no gap, never more than 2 alike side by side, sway gently with neighbours out of step. Too wide or crowded?
- [ ] **New rocks, stones, tyres, rubble**: do rocks still read as cover and rubble as walkable, day and night (rubble nearly disappears outside the flashlight)?
- [ ] **Tree fade**: walk into the densest forest. You should show through most of the way, and trees ease in and out. A tree should not fade when only empty space around it is over you.
- [ ] **Tree fade, not tested at all**: two walls stacked in front of you in a small building (they now go more see-through than before). Still readable as walls? **[2P]** a friend behind trees fades them on your screen too.
- Deep forest and behind walls: you (and a co-op friend) show through at about half strength; not too bright at night, gone the moment you step out.

- [ ] Flashlight (all maps): cone 30% wider; your own character is a bit lit with it on, not a halo; Lighting Low still looks right.
- [ ] Elder Gaunt rake: warning reads as a splitting, glowing crack in all directions; no flat rows under the bone shards.

- [ ] **Your own new moves, 2026-12-26** (harness only until the Unity recording passes): Testing Ground > Humans tab > "NEW MOVES": NEW / TODAY'S. ON by default since 2026-12-28 (Yan), for you and the ordinary soldiers.
  - [ ] Every melee weapon: click string, held swing, throw, guard, in all directions, standing and walking. Is the blade's edge in front, does the overhead go over the head when you aim up and down?
  - [ ] Every long gun: raise, bursts, reload. Aimed down it sits at his side. Is the kick too much or too little?
  - [ ] Does what the blade touches match what gets hit? (Reach is unchanged; the hands are drawn nearer the body.)
  - [ ] **[2P]** A friend sees your swings (he never did before, in today's moves either) and both of you see the host's choice.
  - [ ] Pistols and one-handed SMGs too. Ordinary soldiers use the same moves while the switch is on (bosses keep their own); is a swinging soldier as easy to read as before?
- [ ] **New moves, the other actions, 2026-12-26** (same switch: Testing Ground > Humans tab > "NEW MOVES"): throw each grenade kind, a molotov, search a body, vault, get downed and crawl; do they read, and does the flying grenade help? Soldiers now wind up 0.4 s before a grenade leaves: fair? [2P] revive each other and watch the friend's vault, throw and search.
- [ ] **New moves, items and two pistols, 2026-12-26** (same switch): use a medkit, a bandage, a stim and food standing, walking and crouched; do you recognise each at a glance? With the Gunslinger kit (Testing Ground): fire both, reload (R does one after the other), throw a grenade, dive. In co-op: does a friend see the gun you hold and your second pistol?
- [ ] **New moves, walking, 2026-12-26** (same switch, harness only until the Unity recording passes): walk, run and crouch in every direction. Is the turned body right when you walk one way and look another? Does the crouch read as steps? Does the gun go back to rest after you stop aiming? Swing an axe out of the rest: any snap? [2P] does a crouching friend step too?

- [ ] **[2P]** Co-op weapons (harness only): as the joined friend, press Y and Q, and change weapons in the pack. Does the host see the right gun, and do the shots hit as hard as that gun should? Known gaps: your own ammo counter does not move (it never did), and U (flashlight) probably does nothing for you.

- [ ] **Hourly freeze, 2026-12-26** (harness only): stand in the open world through a few in-game hours (F10 is +1 hour): does the half-second freeze still happen? If it does, send the [PERF] HITCH line with SquadManager.TickHour.
- [ ] **[2P]** Co-op, second pass (harness only), as the joined friend: does your ammo counter move when you fire and reload? Do keys 1-6 and USE in the pack heal you? Do grenades fly (T)? Does U change what the host sees? Does the camera lean to your crosshair? Does your pause menu leave the game running? Do wounds show on your body panel? After MAIN MENU, does a New Game run normally?
- [ ] **[2P]** Co-op step 1, the friend's own character (harness only): Join with a PC that has a saved character. Does it arrive with its own gear, rank and perks, and does the host see that gear? Fire, use a bandage, leave by MAIN MENU: is the change there when that character is played again? Is their own world as they left it?
- [ ] **[2P]** Co-op step 2, looting and pickups (harness only), as the joined friend: press E next to a body. Does the loot screen open, do Take / Take all / money / ammo / Put work, and can the host no longer take what you took? Pick up and drop items on the ground. Walk away: does the screen close?
- [ ] **[2P]** Co-op step 3, money, XP and shop (harness only), as the joined friend: does your XP go up on kills and your money on loot and pay? Press B at a shop: buy a gun, ammo and a bandage, sell something. Can you use what you bought? Press P after a rank-up to pick a perk. Does a locker or a job reward reach your pack?
- [ ] **[2P]** Co-op step 4 (harness only), as the joined friend: take a job from a board or a person: does it show in the host's J, and in yours? When it is done, do you both get paid? Press G near an anomaly with an artifact: does it reach your pack? Throw a blade: does it leave your hand, and can you get it back with E (on the floor and stuck in cover)? Buy and equip an artifact and a perk: does anything change?
- [ ] **[2P]** Co-op, after step 4 (harness only), as the joined friend: repair and upgrade your gun: does it hit as hard as yours should? Press M and J: do you see the host's world and jobs? Die with a friend still up, then wipe: does your gear wear, and does half your pack lie where you fell?
- [ ] **Marshal Varga's new revolver picture** (Gemini B, 2026-12-26): in his hand it sits in the glove, the muzzle flash comes from the barrel end, the hammer cocks cleanly, and fanning the hammer still lines up. Seen only in the Python held preview.
- [ ] **Executions, slower and bigger** (2026-12-26, harness only): Testing Ground > Humans > EXECUTION TEST, one of each weapon class. Can you read what happens now? Is any of them too long to sit through in a fight (you are untouchable and the others wait, about half a second longer than before)? **[2P]** Both screens need the same build, or the timing drifts.
- [ ] **Executions, the barrel on the victim** (2026-12-27, harness only): shotgun, pistol, rifle, SMG and sniper executions, starting on his left and on his right. Does the barrel point at him when it fires, with the flash at its tip, and only then kick up? **[2P]** The same seen by a friend.
- [ ] **Trinta e Doze** (joke weapon, harness only): in Testing Ground take it from the armory crate or buy it at a Tier 2 trader. Is the grip in the glove and the other hand on the foregrip, aiming all round? Does the muzzle flash come from the barrel end? Does the hammer cock, and the cylinder swing out on reload (never seen)? Do the kick and the wide pattern feel funny and still useful? **[2P]** does your friend see it in your hands and hear it fire?

- [ ] **[2P]** Co-op after the simulated session (harness only): change map as host: does the friend come with you? As the friend: does the host wear their suit on your screen, does your own walk look smooth, and do quick clicks on a laggy link all fire?
- [ ] **[2P]** Co-op, hire and turn-in (harness only), as the joined friend: hire the Wanderer from a shop (B, Hire): do they walk with you, and can you dismiss them? Finish a job yourself: is the turn-in question on your screen? Do you both get XP from a kill near each other, a bit less than solo? Do job items you pick up count at turn-in?
- [ ] **New moves, looking up-left and up-right** (2026-12-27, harness only): with NEW MOVES on, aim, walk and swing in all four diagonals. Does the head look the way you aim? **[2P]** The same for a friend.
- [ ] **New moves, upright while aiming** (2026-12-27, harness only): aim each gun class around you and fire. Is he upright, does the stock stay on the shoulder, does the recoil still feel strong enough?
- [ ] **Morgue doorway flicker, 2026-12-27** (harness only): in the Hospital Morgue, stand well inside a Dissection or Cold Storage room, off to one side of its door, with a Hulk in the corridor. Does it walk in through the door without flickering in and out or jumping? Also lure any mutant round a wall corner, and your hound too. **[2P]** does the friend see the same?
- [ ] **Painted guns and fatter barrels, 2026-12-27** (pictures only, not seen in Unity): Testing Ground armory. Painted: Kaban-12, TR-30, HR36K, VK-74 Obelisk, PPZ Zubr, Bayou Pump, NA-94, Corvan LMG, Marksman, Sayan-12, Tambour-12; fatter barrels: Sayan-12, Kaban-12, Karusel-5; Wasp-9 stray dot gone. For each: the hand, the pack picture, a reload (does the loose magazine match the gun's colour?), Bayou's pump, Karusel's hammer and reload, Tambour's drum, Zubr's tube magazine. Do rounds still leave from the barrel end?
- **Knives 20% longer (2026-12-27, Yan):** the four knives' blades are 20% longer, same handles. Look at them in the hand, mid-swing and thrown/stuck; the Visor (old moves), Marshal Varga and the Array Commander share these pictures, so theirs grew too. Hit reach unchanged.
- [ ] **Shots on the Elder Gaunt** (2026-12-27, harness only; F6 shows the hit outline): aim at his feet, chest, head and raised arms from left, right and below. Does the blood burst on the crosshair, not at his feet? Does the tracer climb straight to it, and does your gun stay on the crosshair while firing? Do rounds past him miss? Same quick look on the Pallid Elder, a Brute and one tall boss (the landing height is shared code). Co-op: the friend's blood lands at height too **[2P]**.
- [ ] **The Great Bell** (2026-12-27, harness only): shoot its posts, sides and crown. It had a tiny hit column before.
- [ ] **Elder Gaunt, mini-gaunts, 2026-12-27** (side branch `claude/gaunt-minis`, harness only; Testing Ground > BOSS The Elder Gaunt):
  - [ ] First call at 30 s: two small Gaunts claw out of the floor, he walks to the middle. No Prowlers or Veil Prowlers at any point, and no call for a minute or while one is alive.
  - [ ] Is 1,000 HP right for a mini-gaunt with your gun, and are two enough (or too many)? Their claws have floor marks and hit for half a wild Gaunt: dodgeable?
  - [ ] During the call: he stands mid-cavern throwing a longer rake and ground bursts under you (20 s at most). Readable while two minis are on you? He is not shielded.
  - [ ] Mini-gaunt art is the wild Gaunt at its normal size (not shrunk). Can you tell it from the Elder at a glance? Does its health bar look right, also on a joined friend?
  - [ ] Phase 1 has only the rake between calls now (the packs are gone). Too empty?
  - [ ] **[2P]** Three mini-gaunts with two players; the friend sees them climb out, shoot them, and sees every mark.
- [ ] **Varga's revolver fanned from the hip** (2026-12-27, side branch claude/project-thread-nx4l32-fan): hold the trigger without aiming = all six at ~353 rpm with the free hand slapping the hammer; aimed = one shot a click; NEW MOVES off and on; holding fire through a reload does not cut it. **[2P]** the friend fires and sees the same. Harness + Python previews only.
- 2026-12-27 Pallid Elder to the Gaunt standard (branch claude/project-thread-suhssd, not merged): the hop is a coil, leap and thud (no flicker); acid gathers at his mouth on every wind-up; lobs, drops, pools and burrow lanes have crisp green edges at the real burn size; pools look bigger (they now match what burns); marks are bubbling acid and overlapping ones merge; he is visible in the dark; crack ring is green and fine; soft light on him; bones and claw marks in the den; howl/landing/death sounds and shake, also for a friend; he howls only when the last Prowlers are dead; body stays after death (until you quit). Play it with sound: does the leap read, is the den too busy, are the sounds right? Never tried with a real second player.
- [ ] **[2P]** Co-op on a bad link, as the joined friend: tap E quickly at bodies, doors, people and items: does every press do something?
- [ ] **[2P]** Co-op, as the joined friend: the clock is normal after a boss hit-stop; you see tracers from your gun, the host's and enemies'; the morgue swarm moves and can be burnt; the Ferryman's deck lights again after the kill.
- [ ] **[2P]** Co-op throws: host and friend each throw a blade (into a man, into a wooden wall, onto the floor): the other sees it fly, stick and fall; pull it out and pick it up: it goes from both screens.
- Known small gap (not built): **[2P]** NPC idle small talk only triggers near the host, so a friend away from the host hears none.
- Known limit: in a crowd that fills the snapshot (about 55+ enemies sent) the friend sees no thrown or lying weapons until it thins; the nearest to a friend are sent first. Kept on purpose: enemies matter more.
- [ ] **[2P]** Co-op, as the friend: your shots and enemies' look like the host's flying streaks; the Ferryman's (and Verger's, Array Commander's) health bar moves from the first hit and matches the host's.
- [ ] 2026-12-27 Co-op, as the joined friend: after any boss hit-stop the game runs at normal speed again; the Pallid Elder's crack front travels; no ring or bullets left after a kill. Same for Specimen and Orderly bullets (they now stop at walls on your screen).

- Trinta e Doze, after the first film: on a reload the cylinder leaves the frame window where you can see it; the second glove is visible on the foregrip.
- [ ] **Halden Service Revolver barrel 10 px longer** (2026-12-27, Yan asked): hold, fire and reload it facing all ways; the muzzle flash should start at the barrel tip; the laser still sits under the barrel.
- [ ] **Guns seen from above** (2026-12-27; Testing Ground > Humans > GUNS SEEN FROM ABOVE, off by default): aim straight down and up with a pistol, a rifle, a shotgun and a heavy gun. Do the gloves sit under the gun on the grip and handguard? Aimed up, does the barrel show above the head? Does the muzzle flash start at the barrel tip? Is the switch to and from the side view acceptable? Reload, carry and two pistols keep the side view. **[2P]** the friend sees it too.
- [ ] **New gun models in every angle** (2026-12-27, harness only; Testing Ground > Humans > GUN MODELS, ON by default since the stale-picture fix): for a pistol, SMG, rifle, shotgun, heavy gun, revolver, break-action and each blunt weapon: all eight aims, reload, fire, a swing. Does the grip stay in the glove when you flip the switch? Do magazine, cylinder, barrels, pump, slide, lever and hammer still line up? **[2P]** the friend sees the same.
- [ ] **Guns turn smoothly with the aim** (2026-12-27, harness only, NOT in realtime-proto; same GUN MODELS switch, on by default): sweep the mouse a full circle with a pistol, revolver, rifle, shotgun, heavy; standing and walking; NEW MOVES off and on. Any jump of gun, hands or flash? Does the change from hd side picture to the 4 px tilt pictures show as a blur or size change? Fire while turning near straight up/down; reload and two pistols there. Hitch when first drawing a gun? **[2P]** the friend sees your gun turn and you see theirs.

- v2 gun reloads (after the cap fix): magazines, cylinders, break actions and tube shells have no raised lip over the gun when seated (try PPZ Zubr, Tambour-12, RK-12).

- Smooth gun turning, not confirmed in Unity yet: (1) reloads in game, also aiming straight up or down and on the other player's screen; (2) a friend's gun turning on the HOST's screen.

- Gun turning, pop fix: aim slowly from level to straight down and up with a pistol and a rifle; no jump from the side picture to the angled ones. Watch the very last step into the from-above picture, memory/hitch when first drawing a gun.

- Melee with NEW MOVES off: swing an axe and a knife aimed straight up, down and diagonal, standing and walking; also a soldier swinging at you from above/below, and on the friend's screen.

- Raising a lowered gun to aim (2026-12-28): pistol and rifle, mouse left and right, above and below: it should glide quickly, no hop; a click to fire still snaps up at once; friend's screen too.

- **LIVE RK-12 test (2026-12-28, never run in Unity):** Testing Ground > Weapons, give yourself an RK-12 Kuvalda; then the tab with "RK-12 AS A LIVE 3D MODEL", Turn on. Look: does it show at all (pink or invisible = the shader); sides not inside out; lit like the hands in the dark (try Lighting High and Low); hands over/under it right; turn the aim a full circle; fire (hammer, drum) and reload (drum swings out); walk behind cover; a friend sees it; [PERF] lines with several armed with it. Hands fix (2026-12-28): at every aim the grip glove should cover the grip, not float over the trigger; aiming straight up or down both gloves peek out from under the gun; reload hand at the drum.
- **LIVE 3D, four more guns, hand-modelled (2026-12-28, never run in Unity):** Testing Ground > Humans > LIVE 3D GUNS on; take a Steppe Eagle, VK-74, Kaban-12 and M91 Trekhlineyka from Weapons. Look: hands still on grip and handguard; slide kicks back on a shot; magazine leaves and returns on reload; the M91 bolt works; charging handle; raising from lowered; aim straight up and down; a friend sees it.
- **Guns from above, hands (2026-12-28):** aim straight down and up with a pistol, a revolver and a rifle, NEW GUN MODELS on, live 3D on and off: the hands are on the gun's own line (stacked at the pistol grip, under the handguard on a long gun), not one each side, and do not vanish completely; a friend sees it. Testing Ground dummies no longer show a 2147... damage number when they stand up again.
- **Live 3D pistols and revolvers (2026-12-28):** Testing Ground > Humans > LIVE 3D GUNS on, take each pistol and revolver from the Weapons tab: aim all round (left side shows its own side), fire (slide runs back, hammer, trigger, revolver drum turns), reload (magazine drops and goes in; revolver cylinder swings out and shuts), hands on the grip, a friend sees the same.
- **Live 3D guns, drawing-faced redo (2026-12-28, harness only):** LIVE 3D GUNS on, every gun except the RK-12: the side view should look like the normal gun; no gaps or seams when tilted; moving parts carry their own drawing when they move; [PERF] lines with several 3D-gun soldiers around (more triangles per gun now).
- **Live 3D SMGs (2026-12-28, harness only):** LIVE 3D GUNS on, the five SMGs: looks like the drawing; magazine out and in on reload; handle moves (Wasp and Hornet: face left to see it); gun in the hands as before; a friend sees it; [PERF] lines with several around.
- **RK-12 redo (2026-12-28, harness only):** LIVE 3D switch for the RK-12 on: looks like its drawing all round; hammer and trigger on a shot; drum out, brass out and back on reload. Better or worse than the old model? (old one can be put back).
- **Painted gun tops (2026-12-28, harness only):** LIVE 3D GUNS on: RK-12, Halden .45, Wasp-9, VK-74 aimed straight down/up and diagonally: does the top read as part of the gun?
- **3D guns, B look (2026-12-28, harness only):** LIVE 3D GUNS on: no black lines; do dark guns still read against dark armour and at night (Lighting High and Low)?
- **Live 3D assault rifles (2026-12-28, harness only):** LIVE 3D GUNS on, each assault rifle: looks like its drawing; magazine out and in; charging handle; bullpups (Bulldog, Corvan Bullpup) magazine behind the grip; hands as before.
- **Live 3D marksman, bolt and lever rifles (2026-12-28, harness only):** LIVE 3D GUNS on, the ten sniper-class rifles: looks like its drawing; lever swings after a shot (Frontier, Nightwalker, facing both ways); bolt lifts and runs back (Sever-98, Grom, Trekhlineyka); magazine out and in; hands follow lever and bolt; a friend sees it.
- **Live 3D shotguns (2026-12-28, harness only):** LIVE 3D GUNS on, the twelve other shotguns: looks like its drawing; Obrez and Sever-34 break open on their hinge (both ways); pumps and lever move and the hands follow; Trinta cylinder and Sayan magazine come out; the shell now shows in the loading hand (it was hidden with any 3D gun); a friend sees it.
- **Live 3D heavy guns (2026-12-28, harness only):** LIVE 3D GUNS on, the six heavy guns: looks like its drawing; ammo box, drum or pan comes off and goes back on reload; charging handle; hands as before; a friend sees it; [PERF] with several around.
- **3D gun animation fixes (2026-12-28, harness only):** LIVE 3D GUNS on: pump back on Ranger P8, Bayou, Hound-13 leaves a plain grey tube, nothing stays in front; VK-74 family charging handle visible on each shot; on a reload the new magazine passes in front of the grip (both facings), then seats behind.
- **3D melee trial (2026-12-28, harness only):** LIVE 3D WEAPONS on, fire axe, sledgehammer, hunting knife: follows every swing with NEW MOVES on and off, edge leads as with the flat picture, flips when facing left, no hitch on the first swings, a friend sees it. Thrown/stuck ones are still flat.
- **Tambour drum arm (2026-12-28, harness only):** LIVE 3D WEAPONS on, reload the Tambour-12: the drum hangs from an arm under the frame and the barrel stays joined to the gun.
- [ ] Props fit fix: single machines, reeds/debris as cover, raised pipeline (does it fade when you stand behind it?), roots and rubble at night.
- [ ] Parked cars and the armored carrier block their whole width (harness only): walk and shoot at both ends of a car; nothing unseen blocks you, no doorway or road got closed; shoot one end to rubble and the whole car should go. [2P] the friend is blocked at the same places. (branch claude/project-thread-suovua)
- **NEW MOVES on by default (2026-12-28, harness only):** start or load a normal game without visiting the Testing Ground: you and the soldiers move the new way. The switch still turns it off. Watch: soldiers wind up 0.4 s before a grenade, a smoke can now flies before it opens, [PERF] with many soldiers. **[2P]** a friend sees the same, also after the host turns it off.
- **3D melee, the rest of the player weapons (2026-12-28, harness topchecks only):** LIVE 3D WEAPONS on, switchblade, machete, trench knife, ritual blade, hatchet, baseball bat, hammer, barbed wire bat, tactical hatchet: each looks like its drawing, follows the swings, no hitch; the barbed wire stays small.
- **3D weapons on the human bosses (2026-12-28, harness topchecks only):** LIVE 3D WEAPONS on, fight the Visor, Spool, Scrap King, Verger, Marshal Varga, Array Commander, Calm Voice (and King, Verger, Visor with TEST WITH NEW MOVES): same moves and timing, weapon sits in the hands, Verger's second-phase red glow still shows on the scythe, Varga's revolver and fanning look right, thrown scythe and hammer (still flat) swap back cleanly. **[2P]** a friend sees the same.
- **3D melee swings (2026-12-28, harness only):** LIVE 3D WEAPONS on (Testing Ground > Humans; NEW MOVES on, its default). Swing all 12 melee weapons in every direction, quick clicks and held: does the weapon come over the shoulder, does its edge lead, is the pale band behind the head right (not a glowing patch at night)? Standing, walking, crouched; a soldier swinging at you; the hit lands when it looks like it lands. **[2P]** a friend sees the same swings. Aimed straight up: does the head stay in sight above him?
- **Changing melee weapon mid-swing (2026-12-28, harness only):** NEW MOVES on, swing the switchblade and change to the machete at once, and other pairs: no red errors, the map keeps drawing, the new weapon settles at rest.
- **3D guns aimed straight up and down (2026-12-28, side branch claude/live3d-topview, harness topchecks only):** LIVE 3D WEAPONS on, aim up and down with every pistol and one gun per type: the gun is clearly visible (up: not lost behind the head), swinging round from a diagonal has no jump, muzzle flash and rounds leave the barrel's end; the Verger's scythe blade is as wide as the flat one. **[2P]** a friend sees the same (view only, no new sync).
- **3D Trinta e Doze and torch aimed up and down (2026-12-28, side branch claude/live3d-trinta, harness topchecks only):** LIVE 3D WEAPONS on, aim straight up and down with Trinta e Doze and the morgue torch: each reads as one gun, seen from the side like the flat picture, hands on the grip and foregrip, flash at the barrel's end. **[2P]** a friend sees the same (view only, no new sync).
- **3D weapons on by default + finer gloves (2026-12-28, side branch claude/live3d-default, harness only):** start a normal game without the Testing Ground: guns and melee are 3D with the 3D swings; the switch still turns it off. **Array Commander's 3D weapon has never been filmed in Unity: look at it.** Gloves are smaller, no black line, on every hand (empty, gun, melee, bosses, ragdolls); on Ranger P8, Bayou Pump and Hound-13 the pump hand sits a little lower, aimed sideways, diagonal and while reloading, without creeping. **[2P]** a friend sees the same, also after the host turns 3D off.
