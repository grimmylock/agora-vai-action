# TO_TEST archive, 2026-12-22 (unsorted original, nothing deleted)

This is `ArtSource/TO_TEST.md` exactly as it stood on 2026-12-22 (1008 lines, 314 open boxes, none ticked), plus one "Sorted" note under every section saying what became of it. The text below the notes is untouched. The live list is `ArtSource/TO_TEST.md`.

Codes in the notes: **KEPT** = folded into the new list (the place is named). **SUPERSEDED** = a later entry or a rework replaced it (the feature may still exist in a changed form). **RETIRED** = the feature was dropped (Gallery Choir and Ferryman bosses; the 2026-11 Sump eel). **HARNESS ONLY** = nothing to judge in Unity. **PARKED** = needs a decision first.
Nothing here was ticked, and the sort did not tick anything: a note saying "automatic check covers loading" is not a test of the item.

---

# Yet to test in Unity (Yan tests when home; Claude keeps adding)

Everything below is built and passes the offline harness but has NOT been run in Unity. Tick it off, or send what looks wrong.

## Mind Weaver (Tier 5, Coil Hall)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5, Mind Weaver); details later changed by "Mind Weaver finished" and the rebalance.
- [ ] Real flow: reach the Coil Hall (Lattice Foundry lower floor, behind the bus-switch doors). Step through any of its three doors (north, west, south): camera holds on her ~2.4 s, then the name card and the fight.
- [ ] She hangs over the Cell Synthesizer in the middle; whole sprite (about 8.4 tiles tall) fits the screen, no cut-off at the hall walls.
- [ ] Leave and come back mid-fight: she is whole again. After she falls (weaver_done) she does not return.
- [ ] Hitbox (size 8), her sounds (throw, taut, snap, hum, crack), wear sheets (darker at the cracks 70 % / 40 %).
- [ ] Threads: thrown tip from her hand, braided taut rope, slack yarn, hand origins on the sprite.
- [ ] Phase 3 web: touching a strand slows + hurts, melee cuts, cutting a heart strand opens her 3 s at x2 damage, strands re-string every 20 s. (Balance may be too harsh.)
- [ ] Co-op snapshot of the Weaver (threads, pose) on a client.
- [ ] Cell registration: the six cast frames do not jump on the skull between frames.
- [ ] Testing Ground > Weaver still works.

## Pallid Elder as a hazard fight (Testing Ground > BOSS Pallid Elder; real flow: Secret Cave, Mutant Den)
> **Sorted 2026-12-22:** SUPERSEDED by "Pallid Elder remake on the boss frame": the beam, mortar, Den Rush and howl-lane moves of this version are gone. Generic checks (Console, death, co-op) kept in Tier 1 Elder.
- [ ] Console first: red errors from Hazards / CombatFxView.Hazards / MotherHollow?
- [ ] Beam: a pale dashed line from his mouth that follows you, goes bright after ~1.2 s (with the stream), turns grey; the jet matches the line; walls shorten it; stepping off after it locks dodges it.
- [ ] Mortar: rings appear with the blob in the air; fill grows to the ring; splash when it lands. Patterns: single, line of three, cross, ring (stand in the hole = safe).
- [ ] Howl: a dashed lane from a niche, then Prowlers run down it (do they slide or jump tile to tile?). Cap 4 alive.
- [ ] Phase 2 at 70 %: he stops backing away; Den Rush lane, he runs it and stands winded (x2 damage ~1.6 s; is the window readable?). Phase 3 at 40 %: splash, three beam lines + lane together.
- [ ] Do guns hurt him all the time (no more glancing)? After a beam, is his open jaw window clear?
- [ ] Death: the death clip, then it ends by itself (no E prompt), skull on the body, `mother_hollow_done`.
- [ ] In the den, outside your light only his green maw glows.
- [ ] Co-op: a client sees the rings, lines and lanes (hazard snapshot block).
- [ ] Balance: damage per ring/line, telegraph times, how often he attacks.

## Bosses and fights
> **Sorted 2026-12-22:** KEPT: folded into the new list partly (New Game/Load boss state, shared boss checks); the Scrap King HP 24000 and wind-up fit lines are SUPERSEDED (King HP -15 %, new poses).
- [ ] Wind-up speed fit: creature clips sped up (never below x0.55) so the hit lands with the move; 17 attacks changed. Does the animation still look right?
- [ ] Pallid Elder: strip alignment (feet on the line, no hop between idle/walk/beam/howl/hurt/death).
- [ ] Scrap King HP 24000 (was 5000): too long, too short?
- [ ] New Game / Load: no boss keeps its state from the last run (Rt.ResetBossState).
- [ ] Walk/idle stutter fix (`BossArt.MoveHoldSeconds`), Verger rite, Grinder/Ferryman lunge (a double movement?).

## Other
> **Sorted 2026-12-22:** KEPT: folded into the new list (execution poses, lab floors, stutter). Stutter line SUPERSEDED by the 2026-12-22 map-load work.
- [ ] Execution poses: gun executions and the shotgun head-off (commit 35f6b59).
- [ ] New lab floors: four code-drawn floors replace the green tile (commit a0d0717).
- [ ] Earlier: stutter fixes (ground re-bake, LOS, NPC A*, tick burst cap); [PERF] lines in the Console if it persists.

## Testing Ground boss entries now go to the real arenas (2026-12-07)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8). Choir and Ferryman buttons now start RETIRED bosses. Arena loading is covered by the automatic check; landing spot and camera still need eyes.
Every BOSS button (except the Elder Gaunt, Eel, Brain, Weaver, Verger, which already did) now closes the panel, loads the boss's real map, lands you ~9 tiles from its lair on the side you would arrive from, and spawns the boss with its own intro. Harness: all entries land in the right map near a live boss (Respawn restarts it, BACK TO RANGE returns); nothing here was run in Unity.
- [ ] Console first: red errors after pressing each BOSS button (map load from the range, then the fight).
- [ ] Spool (Scrapyard, Dog Kennels), Scrap King (Scrapyard, his Nest): do you land on open ground, can you see the boss, does the intro camera look right?
- [ ] Pallid Elder (Secret Cave, Mutant Den): niches, hazard lanes and brood work on the real map (they use the den's niche landmarks).
- [ ] Gallery Choir (valley mine, Miners' Rest), Ferryman (Stranded Ferry car deck), Specimen grown (Lab Gamma, Signal Room), Grinder (Quarry Basin pit): land position, cover and walls as the fight expects.
- [ ] Orderly: "Corridor" = the real flow (stalker loose, reach the Autopsy Theatre for the fight); "Theatre" = straight into the finale with the Orderly in the room.
- [ ] Visor: Lab Beta's hidden wing, the wall already broken, E on the body in black armour pulls the hatchet and he gets up. (This needed a fix: "Cracked Wall" and "The Black Visor" were missing from LandmarkDatabase, so in the real game the body never lay down and the wall could not be broken. Check the real flow too: Lab Beta, find the cracked wall.)
- [ ] Die in an arena: the death screen's Respawn restarts the same fight. Pause menu > BACK TO RANGE returns to the range with a healed character.
- [ ] Tier maps (Scrapyard, Quarry Basin): does the map load leave other squads on the map near the arena? (The entry clears enemies after loading; squads still exist in the A-Life.)

## Deck eel (The Drowner, Sub-Station Depths level 3) after the 2026-12-07 audit (Testing Ground > BOSS The Drowner)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel); hit target, telegraphs, bitten, co-op kept. Pole bait SUPERSEDED (bite-parry, 2026-12-10), eel body "not synced" SUPERSEDED.
- [ ] Console first: red errors from EelArena / CombatFxView.EelDeck / EelBody / the hazard view.
- [ ] Hit target: shoot the eel where you SEE it. At rest it lies in the water beside the deck (west or east), after a head slam it lies on the slam spot, after a tail slam at the tail's tip, pinned it is at the pole. (Before, the target stood on the north gantry, nowhere near the picture.) Does a blade reach it when it lies on the deck?
- [ ] Damage feel: resting in the water a shot counts a quarter, lying on the deck full, shield up nothing, pinned double. Is the quarter too low or too high for gun builds? Is the 2 s window (EelFightSpec.Expose) long enough for a melee build to walk in, hit and leave before the next slam?
- [ ] Phase 1 now has single head slams (it used to have none: a blade had nothing to reach).
- [ ] Pole bait: with the blue shield up, stand within ~3 tiles of a pole; the next head slam shows its circle ON the pole. Step out of the circle: the head crashes into the pole, the eel is pinned 5 s (double damage, driven down to the next threshold at most), then it tears the pole off. No parry needed any more.
- [ ] Telegraphs are now the hazard kit's timing with Yan's style B look (tint "ember": a faint red ground tint, no edges or dashes; he picked it 2026-12-07): faint = coming, stronger = hit, grey = over. Circle for the head slam, a lane for the tail, a chain of lane pieces for the serpentine that turn bright as the head reaches them. Are they readable? (Yan once asked for fainter ground tints; these are the kit's.) A co-op client should see them too.
- [ ] Bitten: you are really carried to the grating's edge and held down 1.6 s, then thrown back on the deck (before only the numbers moved). The ring's short stun now knocks you down for 0.6 s.
- [ ] Torn pole's cable burns out after 12 s; juveniles after 9 s. A downed player no longer takes ring damage.
- [ ] The eel's body drawing: does the view's head sit where the hit target is (it rests beside the deck, the home position now follows the side of the last slam, eased faster)? Not synced to clients yet: a client sees the telegraphs but not the eel's body.
- [ ] Co-op: a client sees the eel's body (slam, tail, serpentine run, pinned, juveniles, cables, death) on its own clock, not only the telegraphs.

## Gallery Choir as a hazard fight (Testing Ground > BOSS The Gallery Choir, Valley Mine, Miners' Rest) 2026-12-07
> **Sorted 2026-12-22:** RETIRED: the Gallery Choir is an ordinary mutant now (ChoirSong). Boss lines kept only as the Testing Ground button check. Known not synced Choir lamps: moot.
- [ ] Console first: red errors from SingerBoss / CombatFxView.Hazards.
- [ ] Note: four pale amber rings stand at the mouths along its back during the wind-up, then roll outward (5.5 tiles/s, to 14 tiles). Timber/cover between a mouth and you stops the hurt; a dive goes under. Does the ring read? Are the mouth positions (MouthDX/MouthDY) on the sprite's mouths?
- [ ] Lamps: three amber glows on the faces (no art yet, positions are guesses in SingerBoss.LampAt: do they sit on the three faces, on the side facing you?). Shoot or cut one: its glow goes grey, its mouths stop ringing 12 s, x2 window 3 s; all three out = 6 s window and a splash. They relight.
- [ ] Grasp: an amber lane to you, steps off after it locks (0.3 s before bright) dodge it; a hit drags you in. Slam: a disc round it. Phase 2 (70 %): Scream = a cone (cover stops it), Chorus = two sets of rings 0.9 s apart.
- [ ] Death: the death clip, then it ends by itself (no E), singer_done, trophy lamp.
- [ ] Not built: metronome pip, phase 3 at 40 %, shared drag-and-mash, lamp art.

## Grinder as a hazard fight (Testing Ground > BOSS The Grinder, Quarry Basin) 2026-12-07
> **Sorted 2026-12-22:** SUPERSEDED by the 2026-12-10/11/21 Grinder entries (crew removed, ringed body, holes, train between holes). Kept as the Grinder item in Tier 5.
- [ ] Console first: red errors from ExcavatorBoss / Hazards.
- [ ] Bite: amber lane from its head, tracks you until just before it goes bright; step out of it. Leaves its head open (x2 damage) ~1.6 s.
- [ ] Dig-Slam: disc where you stood, then a rubble mound (real cover tile) stays 25 s. Do mounds look like tiles you can shoot behind? Do they ever trap you?
- [ ] Burrow Rush: wide lane, it charges. Stand so a mound sits in the lane: it should stall into the rubble and open a ~4 s window.
- [ ] Burrow: a dashed ripple to you, it surfaces under the disc. Scoop: three small discs.
- [ ] Crew: three small targets between its rings (placeholder mutants: do they sit right?). Shoot one: 3 s window; all three: 8 s. Phase 2 (70 %): Double Bite.
- [ ] Death: death scene only, no execution; crew and mounds vanish.
- [ ] Not built: it does not vanish while burrowing, crew art.

## Specimen grown on the hazard kit (Testing Ground > BOSS The Specimen, Lab Gamma) 2026-12-07
> **Sorted 2026-12-22:** SUPERSEDED by "The grown Specimen, remade as the pilot boss": Pulse, Pull, Blink, Mind-Lash and the eye beam were cut. Eye shoot-off kept in Tier 5.
- [ ] Console first: red errors from SpecimenGrown / Hazards.
- [ ] The eye's beam: a faint lane while it charges (1 s), fixed where you stood, then bright 0.6 s. Is the lane drawn from the floating eye correctly (lift)? Phase 2: a sweep.
- [ ] Pulse / Pull / Mind-Lash: a marker disc round the brain during the wind-up showing the reach.
- [ ] Blink: a disc where it will come up; it hurts if you stand there; the brain is open 1.2 s after landing.
- [ ] Shoot the eye off: beams stop, the brain takes x2 for 6 s.
- [ ] Not built: reflectors, bounces, phase 3.

## Ferryman as a hazard fight + the free art batch (Testing Ground > BOSS The Ferryman) 2026-12-07
> **Sorted 2026-12-22:** RETIRED (Ferryman is an ordinary mutant). The Grinder/Elder run-speed and purple-sphere lines are SUPERSEDED.
- [ ] Console first: red errors from FerrymanBoss / BossArt / TacticalGridView.
- [ ] Bite and Claw: amber lanes from the body that follow you until just before they go bright; step out. Hands: a disc round it. Reel (phase 2, 70 %): a lane that hauls you in.
- [ ] Lantern sweep (Lure): a cone turns from the lantern over ~1.7 s; its origin should ride the lantern as it rises. Looking at it dazzles, looking away only costs the damage. Does the cone start where the green lantern is drawn?
- [ ] Stand-ins (Hands plays the claw, Reel plays the lure): readable enough, or do you want the two key poses?
- [ ] Grinder Burrow Rush and Elder Den Rush: the walk plays fast while they run. A boss's x2 window tints it warm: noticeable, too strong?
- [ ] Specimen: are the purple spheres baked into the orbs / mind strips acceptable? (BOSS_ART_AUDIT.md 4.3)

## Co-op sync of the hazard bosses (2026-12-07, WORK_LOG RT 9mb) - needs two instances; never tried over a real connection
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 9, trimmed to bosses that still exist). Choir lamps and the Ferryman: RETIRED. Known-not-synced list kept as a note.
- [ ] Choir: a client sees the three lamps (lit glow / grey ring when broken) and the Choir's x2 window glow on the body.
- [ ] Grinder: a client sees the rubble mounds appear and crumble as low-cover tiles (can it walk over / shelter behind them?), the crew units, the window glow.
- [ ] Specimen: a client sees the eye on its cord (charge frames), its beams and the storm orbs, and the cord going slack when the eye dies.
- [ ] Any hazard boss: the x2 window glow shows on the client; the Orderly's roaming state shows (run loop while it stalks).
- [ ] Known not synced: ChoirBoss (the Great Bell, Tier 6: bell, toll warning, husk waves are plain host state), the Weaver's hooks and puppet cord groups, the Brain's cones/bursts, the Eel's juvenile art beyond its block, per-boss intro/death scenes.


## Cutscene toolkit + Taken door (2026-12-07, `Cine.cs`, `CUTSCENES_DESIGN.md`)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 Taken door scene, section 9 co-op).
- [ ] Taken: E at the lab door: bars come in, the player who pressed E WALKS to the reader on the wall beside the door (back to the camera, facing north) while the others stand still, swipes the card down it 3 times (hand + card + lamp drawn in code), sergeant lines, then the alarm. Check: he really walks there (not a snap), faces north, the reader sits on the wall beside the door at the right height, the hand reads as a swipe, timing feels right (7 s).
- [ ] Hold ESC during it: "Hold ESC to skip" shows at the bottom; releasing resets; the alarm still starts after a skip. Does 1.2 s feel right?
- [ ] Co-op: a joined player sees the bars and the camera on the door (not just the host). Skip needs ALL living players to hold ("1/2" label); the friend's hold reaches the host.
- [ ] Co-op: the friend who pressed E is the one who walks (the host sees him walk, he sees himself walk); the host watching sees the same reader/hand.
- [ ] Co-op: after the alarm the client's camera follows the sergeant, then the Gaunt (lit in the dark) as on the host; soldiers' shouts show over their heads on the client; the bars end when the host's do.
- [ ] Known: the red corridor lights and the Gaunt's hordes are not part of this (tile changes / enemy mirrors are the older sync).

## Taken corridor: spinning red emergency beacons (2026-12-07)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 corridor), merged with the next two entries; later entries replace beacon placement (north wall).
- [ ] Console first (new code in `Beacon.cs`, `Light2DRig.Beacons`, `TacticalGridView.BeaconProps`).
- [ ] At the lab door the alarm starts: a small lamp (dark base, red lens) hangs at every second ceiling light of the corridor, the lens pulsing as the beam swings. Without F6: a red beam quad sweeps round each lamp.
- [ ] With F6 (2D lights): each beacon is a red spot light turning about once every 1.8 s, nearest three cast shadows behind walls/doors. Frame cost (`[PERF]` Light2DRig.Beacons).
- [ ] The old steady red point lights are still there (dim ambient); say if they should go.
- [ ] Co-op: a client sees the beacons from the moment the door scene reaches the alarm (6.1 s), and they stay until it leaves the map.

## Taken corridor: tripod work lights (2026-12-07, from Yan's reference photo; first guess, may be replaced)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 corridor); lamps replaced by Yan's sprite, see next entry.
- [ ] Along the corridor's north wall, one every ~11 tiles, a yellow tripod work lamp stands (code-drawn); grey panel while off. At the alarm the panels light up and (F6 on) each casts a wide warm cone, the nearest two with shadows; (F6 off) a soft warm glow quad. Say if you want them at all, elsewhere, or only the beacon.

## Tripod work light: Yan's own sprite (2026-12-07)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 corridor).
- [ ] Yan's Gemini sprite is IN (`Assets/Resources/Sprites/Props/worklight_off.png` / `worklight_on.png`, 96x115, drawn at 64 px per tile = 1.8 tiles tall; `WorkLightArt.Ppu` changes the size). Unity imports them with `Editor/WorkLightImport.cs` (point filter, readable). Check the size next to a player (too big? say a number), the pixel density next to the other props (it is twice as fine), and that after the alarm the panel is lit.
- [ ] The lamps stand on the floor, y-sorted with the players, mirrored for the ones facing west; the lit PNG shows after the alarm; with F6 the real light starts at the lamp head (the centre of the pixels that differ between the two PNGs) and points the way the lamp faces. Check the cone starts at the panel, not above or below it.
- [ ] Door scene v4: the player stands closer to the reader and uses his real walk frames (scripted input, same as walking); the corridor beacons are red domes on cream bases over black horn sirens (spinning highlight, pulsing glow; the real spot light with F6, the cheap beam without).
- [ ] Door scene v5: the emergency lights hang on the corridor's north wall (not mid-floor); the glove + card stay at the player's side while he walks and only come up to the reader for each swipe, then go back with him (nothing sits at the reader or floats over his head).
- [ ] Tripod lights as obstacles (Taken corridor): 7 lamps, staggered over the rows, you cannot walk through them and the horde's A* routes round them; run the corridor from the door to the hatch while the horde chases and say if they are too many / too few / in the way (spots: `Tier2Story.LampSpots`, never in a narrow stretch). Bullets still pass them (not cover).

## Taken corridor: beacons on the walls (2026-12-07, Yan: "i'd like them on the walls, yes")
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 corridor).
- [ ] Each spinning beacon is mounted on the corridor's north wall face (not floating at the old ceiling-light cell): cells come from `Tier2Story.BeaconSpots` (the floor cell under a wall, every second ceiling light's column). With F6 the red spot starts at the wall and sweeps the room; the half turning into the wall is dark (shadow caster). Check none sits behind a tripod lamp, and that the beams reach across the corridor.

## Village start bugs (2026-12-07, Yan: Yefim only a radiant quest, medic can't be talked to, five medics, phantom hit effects)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 village).
- [ ] New Game: E next to Yefim gives his introduction and the courier job (not a radiant job offer); E at the Medic's House opens Nadia's menu; the village has exactly one Nadia and one other "Medic" (start a second New Game in the same session and after restarting Unity, and check again).
- [ ] Fight something out of sight (behind a wall, in the dark): no blood puff, hurt/flesh sound or spark at the hidden target; gunshots are still heard. Hits on visible units and on you look and sound as before.
- [ ] A friend with no story and no service (a passing Wanderer) still offers his radiant job on E.

## Talk box, save/load, New Game clean-up (2026-12-07, Yan: "a stalker-style talk-box for every npc", "starting a new game should always clean everything up", "loading a save should keep everything as is")
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 village + Smoke: save/load).
- [ ] E next to any friendly person (villager, guard, trader, a passer-by) opens one box: greeting, his service (medic: patch up; bar: drink and rumours), his topics, "Any work for me?" when he has a radiant job, Goodbye. Yefim and the other story people still run their story lines first at their landmarks and fall to this box when they have nothing to say. Lines to add live in `Settlements.Talks` (named people) and `Settlements.Folk` (by name).
- [ ] Drop an item, kill someone and loot only half of him, save, quit Unity, load: the item lies where it was, the body is there with the rest of his loot, the squads are where they were. Load a different slot: its own world, not the other one.
- [ ] New Game straight after a loaded game: no corpses, no dropped items, no old squads, no stray hit effects; one Nadia.
- [ ] Not saved yet: doors opened, cover destroyed, containers already searched in the current zone, boss and story units' live state (story people re-appear from the story flags).

## Unified talk box (2026-12-07, Yan: "a stalker-style talk-box for every npc ... prevent these story vs radiant quests vs random dialogue from bugging out")
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 village talk box; co-op in section 9). Restyle of the box waits for Yan.
- [ ] `TalkBox.cs` is the ONE door to dialogue: E next to a person (story person, medic/bar, any friendly, the job board) opens their box. Topics come from providers (`TalkBox.Providers`): "What is going on?" (the story's own conversations, first), the service, "Any work for me?" / "Read the job board", chat lines, "Heard anything?", "Make camp by the fire" (a person beside the fire no longer blocks camping), Goodbye. Check: Yefim (intro runs from "What is going on?"), Nadia (patch up), Grisha (drink, news), a plain villager, the board. Story-person boxes whose story has nothing to say answer "Nothing new."
- [ ] Co-op (never over a real connection): a joined friend's E opens a box on THEIR screen; the page rides the snapshot, the answer the input packet; story lines through `Story.Talk` follow the friend. NOT covered: story code that calls `ChoiceUI.Show` directly still opens on the host's screen; wire text is cut (140 chars, 36 per label).
- [ ] Not STALKER-looking yet: the box is the existing dialogue panel (portrait, name, typed text, numbered answers). A restyle (topic list left, history) waits for Yan's picks.
- [ ] Open a door, shoot cover to pieces, search a stash and an anomaly field, save, quit, load: all as you left them (`WorldSnapshot.cs`; the map is saved whole, so it is also the same map, not a regenerated one). Check a save file size and the time Save/Load take with several visited maps (each map is a run-length coded string, a few KB to a few hundred KB).
- [ ] Not saved: a boss fight in progress (its moves, hazards and phase timers; a boss you have not beaten starts again from the arena entrance). Boss wins and story progress are saved as before (story flags).
## Melee slot and F parry (2026-12-07, Yan: "remove the sniper restriction on secondary weapons, add a melee slot ... F always parries with the slotted melee weapon but doesn't equip it")
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 body and hands).
- [ ] Pack (I): a third slot MELEE under SECOND. Drag a blade/club/axe onto it (or right-click > MELEE SLOT); a gun is refused. Drag out / right-click to unslot. Layout of the five slots and the info text below them fits.
- [ ] Sniper in hand + rifle (or anything) as SECOND now works; no "goes back in the pack" message.
- [ ] Gun in hand, knife slotted: F plays the guard on the knife, the gun is still equipped and back in your hand right after; parry/perfect parry/blocked work as before. No melee slotted: F is a bare-handed parry (no weapon drawn).
- [ ] New Game: the starting blade sits in MELEE (not SECOND). Save, quit, Continue: the melee slot is still filled.
- [ ] Co-op (never tried over a real connection): the friend's client shows your guard on the slotted blade.

## Riot shield (2026-12-07, Shield.cs, ShieldView.cs)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 riot shield). Not built list kept.
- [ ] Console first: red errors from Shield / ShieldView / TacticalGridView.
- [ ] Buy "Riot Shield" at any trader (900 RU, 6 kg). It sits in the pack; nothing to equip.
- [ ] With a pistol or SMG out, hold right mouse: a plate appears toward the crosshair, you slow down, sprint is off, the trigger does nothing. Release: gun works again.
- [ ] Rifle, shotgun etc. without the Shield Wall perk: right mouse still aims, no plate. With the perk (Sidearm group): shield works with any gun. Melee out: right mouse throws, no shield.
- [ ] Enemy rounds from the front stop on the plate (grey spark) and redden it as it wears; from the flank or behind you are hit. Shotgun pellets wear it 1.5x. Explosives and melee ignore it.
- [ ] Durability 400 is a guess: does it break too fast / never? A broken shield stays in the pack and can't be repaired yet.
- [ ] Bosses' own rounds pass the shield (hazard fights stay as they are).
- [ ] Co-op: a friend standing behind you is covered; nobody shoots through the plate either way; a client sees the host's and the friend's plate and its wear.
- [ ] Art: drop riot_shield_down/up/side.png into Assets/Resources/Sprites/ (brief: ArtSource/riot_shield/GEMINI_PROMPT.md); the stand-in is code-drawn.
- Not built: repairing a broken shield, shield-bash, loot drops, pack icon, pt-BR lines (missing lines stay English), a joined friend's own pack contents on the host.

## Rendering fixes (2026-12-07, from Yan's test report)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look). Trees line SUPERSEDED by "Code-drawn leafy trees"; the F6 campfire note by the lighting entries.
- [ ] Execution: no camera shake at all while an execution plays (gun shots, deathblow, "shake" events); normal shake returns after it ends.
- [ ] Wading ripples / whirlpools now lie on the ground, under the player and units, no longer over everything.
- [ ] Buildings from outside: only the floor you actually see through a door/window/gap loses its roof (a cone), not the whole room. Walk in: roof fades as before.
- [ ] Fences: the last tile of a horizontal run (and a lone tile) has a post on the right too (new sprite p_fence_end_0; atlas repacked).
- [ ] Trees: variants 8-9 were the sparse small birch with holes; every tree is a big birch now. Check no gaps in any canopy.
- [ ] Dead mutants as an overlay over everything: root cause NOT found by reading code (corpse markers sort like the living). If it still happens, note which mutant and whether its corpse is huge or a flat sheet.
- [ ] Campfire shadows: not changed here; the URP 2D lights branch (claude/project-thread-wgy2hd, F6) already makes placed lights incl. campfires into Point lights with shadow casters, needs Yan's F6 test first.

> Condensed ordered list for a testing pass: `ArtSource/UNITY_TEST_PASS.md`.

## Boss fix pass after Yan's 2026-12-07 Unity run (not run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED for the most part (Specimen HP halved: SUPERSEDED by the remake). Marker-on-the-ground idea lives on in the telegraph checks.
- [ ] Hazard markers now paint the GROUND (sort order 3/4, under units and the eel), alpha about halved, huge discs (mind pulse) halved again: no more giant overlay, enemies stay visible.
- [ ] The little dummy figures behind bosses are gone: the eel's hit box, the Choir's 3 lamps and the Grinder's 3 crew are no longer drawn as stand-in mutants (`BossArt.Hitbox`, matched by name so a co-op client hides its mirrors too). The Choir lamps keep their glow, the Grinder crew are now small rusty discs.
- [ ] Giant bosses draw over rocks/clutter up to 3 tiles in front of their feet.
- [ ] Specimen rematch HP halved (183800 -> 91900, eye 55100 -> 27550).
- [ ] Deck eel: the whole body shows (a comment had swallowed the slices' position/rotation line, so only the head drew); on death one corpse with the key and parts, not one per frame; death animation ends instead of jittering. Check it slides/lunges as wanted (neck stretches to the slam point and back by design: say if you want it to travel more).
- Not fixed: arenas too small (needs map edits, see thread), the Taken scene freezing on the ladder (cause not found without a Unity run).
## Village people, dialogue, jobs (2026-12-07, Yan's test report; harness passes, NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 village).
- [ ] No "de dano" tacked onto English log/dialogue lines in pt-BR; the village people's lines, labels and prices are Portuguese.
- [ ] Walk in and out of Bonfire Village a few times: still one Petro, one Yefim, one Nadia, one barman (Grisha). Village crews are now 10 people, not 13.
- [ ] E next to Nadia (even a few tiles from her house) opens HER box the first time. Medic prompt leaves when you walk away (not reproduced offline: if it still sticks, tell me what stood near).
- [ ] Yefim: "Let me see your goods" opens the shop; he and Petro/Stas have chat topics after their quests. In co-op a joined friend uses B for the shop.
- [ ] Take two or three "kill the boss" board jobs: killing one boss finishes only its own job; the boss stands 60+ tiles from you.
- [ ] Lockers/workbenches always say something ("nothing worth taking" / "is empty") instead of silently doing nothing.
- [ ] No village rookie with a machine gun or sniper rifle (new game).
## RT fix thread: stashes, pack, Y, flashlight, pause options (2026-12-07)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 body and hands, Smoke).
- [ ] Pause (ESC) > OPTIONS opens the controls/language panel over the game; Back returns to the pause menu's game (menu closed, still paused).
- [ ] Y cycles main gun > second > melee > main (empty slots skipped); LMB swings the drawn blade; opening the pack or saving puts the gun back first. Y is local-player only (a joined friend has no Y packet yet).
- [ ] Pick up more than the bag holds: after about half a second the surplus falls at your feet ("No room in your pack"). With the case open the strip still stages items.
- [ ] Random stashes: never two weapons/armor in one; gear in about 15%.
- [ ] Flashlight: U toggles even while downed; the log says it only shines in the dark. NOT in the net snapshot (Light2DRig uses Player.Current only).
## Substation husks (2026-12-07, fix after Yan's test report)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Depths).
- [ ] Sub-Station Depths: walk up to a husk and press E: no talk prompt, it fights you like any enemy (it was "friendly": Husks sit at Neutral rep and `EnemyAI.FriendlyToPlayer` counted that as friendly; now never).
- [ ] Depths 1-3 and the Sump: can you walk between every section once the key chain is done (badge -> fuse -> breaker -> pumps)? The harness says every level is fully connected with its keys (`DungeonReach`, all lab-plan dungeons), so if a section still blocks you, tell me where (tile or screenshot): it is then a lock not opening, a body in a 1-wide corridor, or a water tile before its pump.
## Village combat and AI (2026-12-07, from Yan's test report; harness passes, NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 village fights).
- No machine gun on Rookie/Experienced anyone (village medic, barman, villagers, raiders).
- A Wanderer/villager hit by a Raider no longer turns on YOU (IsAggroed only when the player or your companion shot it). Watch a raider-vs-village fight from a distance: villagers stay neutral to you.
- Village crews (guards, medic, barman, villagers) and the new 3 gate guards (Checkpoint Gate, road in) fight Raiders/mutants on sight now (NpcFights.InSquad accepts settled crews). Raiders on quest/job squads (backup, retreat, hold) are barred from the village too. Raiders already INSIDE are not pushed out, the guards shoot them.
- Hands: idle carried assault rifle should no longer flicker (carry angle snapped to the exact rest angle). If it still jitters, say whether it is while standing or walking.

## Fix pass 2026-12-08 (Yan's Unity findings)
> **Sorted 2026-12-22:** KEPT: folded into the new list partly: Taken ladder (Tier 2); arenas widened (Testing Ground landing, section 8). Deck eel slide: SUPERSEDED by the 12-21 eel movement entry. Hand flicker, dead-mutant-under-player, roof fade, shop prompt lines folded into look/body items.
- [ ] Taken ladder freeze: I could not reproduce it in the harness (it passes with a real save slot). The descent now has a 2.5 s timeout on the black fade and an exception guard that logs `Tier2Story.EnterMaze failed:` in the Console and retries once. Run Taken (Testing Ground > Tier 2: Taken or the real flow), answer the sergeant, go down the hatch. PASS: the maze appears, the black lifts. FAIL: still frozen: send the Console (red `EnterMaze failed`?) and say whether the screen is black or a still picture.
- [ ] Boss arenas widened (Yan: "the arenas are too small"). Testing Ground > BOSS Pallid Elder / Gallery Choir / Ferryman / Specimen. Floor within 12 tiles of each boss before -> after: Mutant Den 134 -> 412 (a 23-tile cave with 12 boulders, east of the old den chamber), Miners' Rest 178 -> 347 (28 x 12 hall with crates, boulders, timber), Car Deck 246 -> 504 (38 x 20 deck, ten more rows to the north, "Car Deck" lair now in its middle; the ramp is the new landmark "Ferry Ramp"), Signal Room 188 -> 344 (36 x 12, behind the same power door). Check: you land on open ground, the boss spawns mid-room, beams/rings have room, cover (boulders, crates, consoles) is where a fight wants it, nothing blocks the way in. Say if still too small and which.
- [ ] Deck eel slides (Yan: "doesn't slide around, stretches then goes back"): Testing Ground > BOSS The Drowner. Its resting point now glides at 5.5 tiles/s toward the side and row of the next slam; to change sides it goes round the SOUTH water (never across the deck). The hit target is the same point. Check: the whole body (not just the neck) travels along the deck's edge between slams, the tail trails behind it, no stretch-and-snap, no body over the deck, the head still rises from where the body is. [2P] a client sees the same slide (two new shorts in the eel block). Speed (SlideSpeed 5.5) and the south lane (CoreH + 4.5) are my numbers.

- [2026-12-08] Nadia: with a hostile awake within 12 tiles, E next to her still opens HER box first (was the generic villager box). Harness-checked, not run in Unity.

- [2026-12-08] Assault rifle carried without aiming: hands no longer flicker a row (hand pose angle now rounded to 3 decimals). Harness-checked at all gun classes, not run in Unity.

- [2026-12-08] Dead mutant under a living player: stand on/next to a fresh mutant corpse; the corpse must draw UNDER you (not over), and still over the ground. Not run in Unity.

- [2026-12-08] Roof line-of-sight cut now fades per cell (~0.25 s) instead of popping tile by tile: walk past a window/door and watch the roof open and close smoothly; check no stutter with several buildings in view. Local view only (co-op needs no sync). Harness-checked fade maths, not run in Unity.
- [2026-12-08] "Talk to the medic/barman" prompt only appears when Nadia / the barman is within 8 tiles (empty clinic: no prompt). Now translated "Falar com o médico/barman".

- [2026-12-08] Frozen picture in the Hatch Tunnels / after the Taken descent: travelling to a map now releases any leftover scene camera lock, letterbox and spotlight (`ZoneTravel.EnterZone`). Go Testing Ground > Elder Gaunt / Tier 3 story scene, then into the tunnels, and descend the Taken ladder: the camera must follow you. Harness-checked the release, not run in Unity.

- [2026-12-08] Console must show no red at Play start (the "Asymmetric link error: taken_tunnels / industrial_basin" is gone) and none after entering the Hatch Tunnels (no MissingReferenceException from the beacon/lamp renderers). Not run in Unity.

- [2026-12-08] F6 lights: Console must not show "More than one global light on layer Default"; with F6 on the Taken corridor is dark with lit pools (flashlight, work lights, beacons), off = old overlay. The scene's own Global Light 2D is muted while ours runs. Unity-only code, never compiled here.

- [2026-12-08] Taken corridor beacons hang on the wall from the start (dark dome, no glow/beam); the alarm only makes them glow and sweep. Tripod lamps were already there, dark until the alarm. Draw-only, every machine derives it from the map (no co-op wire). Not run in Unity.

- [2026-12-08] Dungeons: with no sky, the look cone no longer reveals the whole line of sight; you see the small radius plus the flashlight beam (U or pause menu FLASHLIGHT). Toggle it off: only the radius. Not run in Unity.

## F6 lights: what to read in the Console (2026-12-08, Yan: the lights are not reactive and cast no shadows)
> **Sorted 2026-12-22:** SUPERSEDED: F6 is a dev toggle now, URP 2D lights are the default and Options > Lighting exists. The [LIGHTS] Console procedure is obsolete; lighting kept as one item in Tier 1.
Press F6 (Console shows `[DEV] 2D lights on`), wait 3 seconds, and send me the `[LIGHTS]` line (it repeats every 3 s; a yellow warning with `<-- PROBLEM` means something is wrong and says what). Read it like this:
- `pipeline=` must be the URP asset (UniversalRP), `renderer=` must be `Renderer2D`. `NONE (built-in renderer!)` or another renderer = the project is not rendering with the 2D renderer.
- `sprites N, lit M`: M should be nearly all of N (the unlit ones listed by shader are the overlays: fog, rain, the sight mask). `lit 0` = the sprites still use the unlit shader, so no light can touch them.
- `global lights` must be exactly 1 (a second one breaks the lighting, as in the earlier Console error).
- `other lights N (shadowed S)`: the campfire, beacons, tripod lamps and the flashlight; S counts those that cast shadows. `lights with no target layer` must be 0.
- `wall casters C, with a shape W (Reset ok)`: W should equal C. If W is 0 the walls cannot cast shadows yet: send me that line, it says which part failed (`Reset threw ...` or `Reset not found` or no shape).
- Also look for any red error in the Console at the moment you press F6, and tell me what hour it is in the game and whether you are indoors (daytime outdoors the world is fully lit, so lamps barely show: the test is underground or at night).
Fixed this round, untested: lights made from script now target every sorting layer; wall casters get the `Reset` a script-made ShadowCaster2D never ran (the shape source and the layers it shadows), with a sprite quad and a box collider as shape sources; sprites are switched to the lit material every 0.25 s instead of once a second.
- [2026-12-08] Taken horde scene FPS (never run in Unity): the ~55 chasing mutants no longer run an A* search on every step (`Mutant.ChaseToward`: straight steps when the line is clear, a kept route, at most 2 searches a frame, pack mates ignored; soldiers' posts and the Gaunt's walk use it too; `Tier2Story.SoldiersFight` checks line of sight nearest-first). Go Testing Ground > Taken (or play to the lab door), trigger the alarm and watch the FPS through the Gaunt's scream and the first 30 s of the horde. In the Console read the `[PERF]` lines (every 5 s): `rt.enemies` should stay under ~5 ms per frame, `m.move` under ~2 ms, no `[PERF]` line over 6 ms. If it is still slow, send the `[PERF]` lines plus `Light2DRig.Lit scan`, `Light2DRig.Beacons`, `Light2DRig.Casters` (only with F6 on; it is off by default) so the cost can be split between AI and lights. Mutants now walk through pack mates' tiles when planning and sidestep when blocked, so check the horde still flows round the soldiers and does not stack up oddly in the corridor. Co-op: AI is host-only, nothing new to sync; a client should see the same horde as before.

- [2026-12-08] Performance pass (harness-verified only, never run in Unity): all NPC A* now shares one 6000-node pool per frame (`Pathfinding.FrameNodePool`; an empty pool returns "no route" and the caller steps straight), `Mutant.MoveToward` keeps its route, `CheckLineOfSight` and `MacroMapDatabase.Find` no longer allocate/scan (the latter was ~200 MB/30 s of garbage in a crowd), `Light2DRig` sprite scan 4x/s -> 1x/s. In Unity: play the Taken horde, the Testing Ground with 50+ enemies spawned, and the open overworld for a minute each, then send me the `[PERF]` lines from the Console (they now include `astar`, `rt.ai.mutant`, `rt.ai.human`, `hour.*` sections). Look for: enemies that stop and wait a frame when many chase at once (the pool), enemies walking worse around corners (kept routes), anything that now stands still. Not changed and still unmeasured in Unity: LocHook scan (every 20 frames in pt-BR), TacticalGridView per-frame marker loops.
- [2026-12-08] NPC population (harness-verified only, never run in Unity): Tier 1 now holds ~25 wild units instead of ~11 (quota = one squad per ~5k tiles of region, cap 8 a region), the loaded map is refilled (a below-quota region gets a squad that musters off the map and walks in through an exit, 1/8 chance an hour; it was never refilled while you stood on the map), and a squad on your map moves on about every 2 days (was ~19 hours). In Unity: New Game, walk Tier 1 for a while (spend a few game hours with F10 if you like): are there enough squads and mutant packs to meet, do they stay put long enough, does a squad you wiped out get replaced after some game hours by one walking in from an edge? Watch frame time (`[PERF]` lines) since there are more units on the map. Co-op: host-side only, nothing new synced; the snapshot already sends the nearest enemies first.
- [2026-12-08] Radiant "kill the boss" jobs now mark an EXISTING hostile human squad (your job's region first, then its map, then a neighbouring map) instead of putting one raider down (harness-verified only, never run in Unity): take a board/trader elimination job and the log says which crew and where it was last seen; the crew keeps roaming, only its best-ranked man counts, killing him on a neighbouring map finishes the job, other kills don't. If no squad fits, the old placed crew is used. Check: does the target crew really wander/stay findable, and does the quest line read right?
- [2026-12-08] Wider boss arenas, round 2 (never run in Unity): Pallid Elder den (Secret Cave), Specimen Signal Room (Lab Gamma), Grinder Pit Floor (Quarry Basin, new ramp positions: check you can still walk down every terrace and the worm fits).

## World stage 1: squads live in places (2026-12-08, Pois.cs + Posts.cs; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 walking the map).
- [ ] Walk Tier 1 by day and night: do squads stand at camps and outside building doors by day, and shelter INSIDE buildings at night (people in the Bunkhouse, a raider crew in a farmhouse)? Do they get through doors and reach the inside spot, or jam at the door?
- [ ] Do 3-4 squads still bunch round one landmark? (capacity is 2 squads per landmark place, 1-2 per building)
- [ ] Console `[PERF]` on the first map load (places are found by a flood fill at load, not in a frame).
- [ ] Co-op: a client sees the units inside a building where they stand (no new packet: the claim is host-only).
Not built yet (later stages): offline simulation far from players, mutant lairs with territory, saving claims, loot/caches per place, furnished buildings.
- [2026-12-08] Real lighting stages 1-2 + Lighting option (harness-verified only, NEVER run in Unity): (a) `Resources/Shaders/AgoraSunShadow.shader` + `GameCore/SunShadowView.cs` + `WorldArt.Sun.cs`: the sun's cast shadows are now ONE dynamic mesh (every standing sprite sheared onto the ground, walls by face height, stencil so overlaps darken once), moving smoothly with the clock; while it runs the baked ground no longer re-bakes per sun step (`WorldArt.GpuSun`, `BakeKey`). Check: Console for `[SUN]` warnings (shader missing/unsupported = shadows stay baked), shadows visible and pointing away from the sun, no stripes where walls overlap (if stencil is absent they double-darken), shadows under the sprites not over them, morning/noon/evening, rain/fog hides them, hitch on map load. Known gaps: units lose the old "dimmed in shade" tint, only the blob shadow; no shadow clipping to roofed floors; unit shadows from the sun not built yet. (b) `Lighting2D.Quality` (Options > Lighting: Low = old CPU overlay + baked shadows, Medium = URP 2D lights + 3 shadowed lamps, High = 6; default High; F6 cycles it). `Light2DRig` now runs in release builds too, so `Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default")` must survive stripping: test a build. (c) Co-op: flashlight/lamp state is still not in the snapshot (Light2DRig reads Player.Current only), so other players' flashlights do not light; NOT done yet.
- [2026-12-08] Lighting follow-up (harness-verified only, never run in Unity): co-op flashlights (`Net.cs` snapshot carries each player's flashlight bit; `Light2DRig` makes one spot per player, aimed from their `AimAt`; round-trip check in the harness), units dim behind walls again under the GPU sun (`WorldArt.ShadeRay`, walls only, no trees). Check: a second player's flashlight lights the dark for the host, dimming looks right. Still open: unit sun shadows (blob only), shadows not clipped to roofed floors (roofs hide them while shown), and `Shader.Find` stripping in a build (if the lit shader is missing, `Light2DRig` switches lighting to Low and logs it, so the game stays playable).
- [2026-12-08] Boss gear (harness-verified only, never run in Unity): (a) kill the Visor, Scrap King, Spool, Verger and check the dropped suit shows its worn-suit picture in the pack, not a white square (`HudView.Pack.Icon` falls back to `UnitSprites.ForArmorName`); the Visor's and King's suits are now real table entries (`ArmorDatabase` tier4 `BlackVisorSuit`, tier2 `ScrapKingSuit`) so they equip; (b) Testing Ground > Weapons / Armor pages end with the bosses' own gear (Verger's Scythe, Beast Claws, boss suits, ...). Co-op: the suits now have a NetWorld armour index (before, a client saw them with no suit).

## Grinder's Gallery (2026-12-08, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Grinder). Labyrinth v2 notes kept.
- Underground Labyrinth (Blast Shack on the Quarry Basin's east rim, Perception 18, three lever gates) now ends in the Grinder's Gallery instead of the Minotaur's Hall: a 30x22 rectangular arena, tunnel into its lower-left, eight burrow holes in the walls (2 top, 2 right, 2 bottom (wide), 2 left). Plan is hand-edited in `TierDungeons.LabPlans.cs` (the old `dungeon_plans.py` generator no longer matches).
- Fight: `ExcavatorBoss.Travel` puts the worm in a hole 5-14 tiles from you before each move (it jumps with a puff, no slide yet); bite lane 10, rush 16 tiles. Check: do the lanes read from the holes, is 5-14 tiles right, does the Burrow Rush stall on mounds, are the lanes unfair at the alcoves?
- Testing Ground > BOSS Grinder lands you in the tunnel mouth's end of the arena; worm starts in the farthest hole. Respawn / BACK TO RANGE still work.
- Co-op: worm position, hazards, crew, mounds sync as before (new harness checks `GalleryChecks`, `NetWorldGallery`). Unseen: hole art (just dark floor in wall alcoves), real two-player run.
- Not built: hole sprites/rubble rim, worm sliding along the wall between holes, a Contractors reason-to-go quest.
- Sand cave (2026-12-08): new ground types `SandCave` (the Labyrinth's floor now) and `DampCave` (defined, used nowhere yet), `SandTop` rock-mass top in the Labyrinth. Wall FACES are still the grey cliff sprites: a `sandstone` wall look is not made (needs walls.py + atlas pack + Yan's OK). Harness green; Unity unseen.
- Labyrinth v2 (2026-12-08, never run in Unity): 150x140, sand cave, sandstone walls (`w_sandstone_*` in the atlas: copied into `Assets/Resources/Sprites/world_atlas*`), 3 lever gates, nooks with loot. Check: do the walls read as sandstone, is the walk too long/short, are the lever/gate places fair, perf of the bigger map (corridor gate unaffected). `DampCave` ground still unused. Notes in `ArtSource/DUNGEON_VARIETY.md`.

- [2026-12-08] Stutter pass 2 (Yan: 3-4 s frames, PlayerController.Update 150 ms, heap 2.3 GB, 9962 sprites lit; never run in Unity): Console now prints `[PERF] HITCH <ms> ms frame. In sections: ...; about N ms ran outside any section (rendering/lights/shadows/engine/GC) | GC +a/b/c, heap` for every frame over 100 ms, and `[PERF] map view rebuilt for <zone>: managed heap A -> B MB` on every map view rebuild. Changes: Light2DRig switches sprites to the lit material 300 a frame (it did all ~10k in one frame), the wall-caster window moves in 16-tile steps (it rebuilt 213 casters, ~400 ms, as you walked), the [LIGHTS] report every 20 s (was 3 s, a 10k-sprite scan), sun-shadow mesh build without per-sprite list/culture StartsWith. TEST: play 2 minutes outdoors, walk, change map once; send me every `[PERF] HITCH` line and both rebuild lines. If HITCH says most of the time ran outside any section with GC +0, the cost is URP's 2D lights/shadows (9962 lit sprites x 8 lights): try Lighting quality Low or F6 off and compare. Not explained yet: the 2.3 GB managed heap (the logic heap is ~60 MB in the harness, so it is view-side arrays; the rebuild lines will show if it grows per map change). Shadow gap (small rubble and mutants cast none): SunShadowView only meshes `TacticalGridView.Standing` sprites; units are not in it (lighting thread).
- [2026-12-08] Lighting round 2 (Yan's screenshots: only the pillar cast a shadow; stutter; MissingReferenceException; `[LIGHTS] sprites 0` false alarm). Never run in Unity. Shadow casters are now chunked (16x16, one chunk per frame, rebuilt only when walls/props in it change; the old window rebuilt ~200 casters every step = the 400 ms `Light2DRig.Casters`), props with a ground shadow cast (rubble, crates, trees; lamps/fires excluded because a light inside a caster goes dark), living enemies get a small moving caster (nearest 14 within 22 tiles; players none, for the same reason). World sprites are lit when created (`Lighting2D.OnSprite`), the safety scan runs every 3 s, prunes destroyed sprites and swallows MissingReference; `[LIGHTS]` runs every 10 s and no longer warns while there are 0 sprites. Sun mesh rebuilds every 3 game minutes, no per-sprite allocation. Check: rubble/crates/mutants shadowed by the flashlight, `[PERF] Light2DRig.Casters` small, no red in the Console, stutter gone or at least not Light2DRig. Harness: all checks pass except a one-frame timing outlier in a different perf gate on each run (mean and p99 fine).

## World stage 2: Tier 1 at 300x300 (2026-12-08, harness + renders only, never run in Unity; Yan reviews the renders first)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 walk). Renders first, per Yan.
Renders and the list of what moved: `maps/renders/tier1_300/` (`TIER1_MOVED.md`). Build: `Tier1Spread.cs` pastes the old authored clusters apart, then roads, stream, causeway, lake, woods, 9 camps, 26 vignettes.
- [ ] After Yan approves the renders: New Game, walk gate -> fork -> Scrapyard exit and gate -> depot -> Industrial Basin exit. Does the length feel right, do roads/stream/causeway meet the clusters cleanly (seams at the pasted rectangles)?
- [ ] Console `[PERF]` on map load and the sun re-bake hitch (ground is one 4800x4800 px bake now, ~92 MB x2): chunk the ground only if it hitches.
- [ ] NPC A* on 100-200 tile routes (no waypoint graph yet): do squads get stuck or "no route" between far camps? PerfBudgetChecks pass in the harness only.
- [ ] Dungeon entrances still work: Rust Culvert (Secret Cave), Chapel Crypt, Farmhouse stairs, Loading Office hatch, Pump Room, Flooded Bunker door; the Scrapyard and Industrial Basin exits and the way back from Tier 2.
- [ ] Story: Pavel, the night defence, the Culvert job, the Runner in the Cutting, the Headman; lake-eel easter egg at the jetty; main-menu backdrop (fire moved to 129,266).
- [ ] Co-op: a client on the 300x300 map (same deterministic build; harness checks hash + a player at 289,280). Grinder mounds now send 16-bit tile coordinates (they were bytes: broke past x/y 255).
- [2026-12-08] Co-op dungeon keys and locks (never run over a real connection or in Unity). Before this a joined friend's E never reached `InteractionEngine` (only the host could take a key, throw a lever, run a pump), and no client was told about keys at all. Now: the host runs `AttemptInteract` for a friend's E when an interactive object is in reach (`PlayerController`), and every snapshot ends with a 2-byte key mask (`LabLocks.Mask`, `NetWorld.Write/Read`), which a client applies as a pickup (doors green, levers thrown, water drained, key object gone: `LabLocks.ApplyMask`). TEST with two machines: friend opens the Alpha badge locker, throws a Labyrinth lever, runs a Depths pump; the host and the friend both see the doors/gates/water change. Not synced: stash locks and codes (`Stashes`), the key's RU reward, a key taken away (the Annex card) until the client changes map.

- [2026-12-08] Secret Cave v2 (110 x 80, Haiku trial; never run in Unity). Check: the start at the culvert breach and the Rust Culvert entrance from the Perimeter (300x300 map); the two rockfalls share the pry bar (crate in the camp); the iron gate (the Garrison corpse at the Survey Post); the Weir wheel in the Spring Gallery drains the Black Reach; the seven lairs (Maw Hollow, Seep Hollow, Survey Post, three niches, den); the Brood Run ring feels like a ring; the den arena (30 x 19) and its three burrows; the lamps and the red beacon are readable from the Pool and the Drip Gallery; the Seep and the Ledge feel different. Co-op: a friend picks up the corpse's key and the host sees the gate open.

- [2026-12-08] Tier 2 at 300x300 (Tier2Spread.cs; renders reviewed first, never run in Unity). Check: load time and ground memory of the 300x300 map, arrival from the Tier 1 causeway/cutting (exits now at (246,299) and (108,299)), the walk from the south gate to the Hub exit, the Hatch Tunnels (Taken) and Secret Lab Alpha entrances in the Loading Dock, Crusher Pit, Valley Mine adit, the Crown mission (Spool at the Dog Kennels, the King at the Nest), the radiant job spots (Tier2Poi.Radiate), the cluster seams, the 11 new camps being claimed by squads, whether the valley feels empty. Co-op: the map is built deterministically from code (hash check in the harness); nothing new is synced.

## Valley Mine v2 (2026-12-08, not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 Valley Mine).
- Walk the new 76x72 map from the Adit: the Lamp Room start, the Main Gallery lamp line, the pry bar in the Shaft Bottom's cage (Cage Wreck).
- One pry bar opens all four rockfalls (Ore Chute, Old Stope, Tool Drift, Flooded Drift). Check that the falls look like rubble once opened.
- Shift Board (Winding House) gives the keypad code; the keypad at the West Back Drift's north end opens the Powder Magazine; the Magazine crate holds the fuse; the Breaker needs the fuse.
- Power opens the Choir Gallery's south blast door and the Back Door (arena east wall). Miners' Rest is the Singer's arena; check the wake feels right at 12 tiles.
- Flooded Drift has knee-deep water (`w`), a T3 den and the Drowned Cache; Old Stope and Ore Chute and Winding House each hold a T2 lair.
- Floor is Gravel everywhere (the brief wanted Boards in the Rest and Winding House; not done).
- Co-op: a joined friend's pickup of the Cage Wreck and the Breaker's throw are harness-checked only, not over a real connection.

- [2026-12-08] Tier 3 at 300x300 (Tier3Spread.cs; renders only, never run in Unity). Check: load time and ground memory, arrival from Tier 2 at the Hub's south gate (150,299), the Bazaar vendors (stalls moved to (121..137,246..247)), the Hub's north walk to the Sentinel Outpost and the fork, Ghost Town and Vanguard exits (60,0) / (240,0), Stranded Ferry, Drainage Sump (Depths), Rail Culvert (Maintenance Tunnels), Lev/lake/Sub-Station/leak story steps (landmark-based), the 11 new camps being claimed, whether the Dried Lake feels empty. Co-op: deterministic build (harness hash check); nothing new synced.

## Stranded Ferry v2 (2026-12-08, not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Stranded Ferry).
- Walk the new 112x58 ferry from the Ferry Ramp (bow door, Bow Bay): upper deck dark, car deck and lower deck lit red. Check the three decks read as one ship from the Bow Bay.
- Gate (Crew Grille, Aft Lobby side) opens from the bosun's body in the Crew Quarters; the bilge pump panel in the Steering Gear drains all three floods (Stern Ramp, Shaft Well, Bilge Walk) at once; the chief's log in the Engine Room gives the bridge keypad code.
- Stern Ramp: the stair's dry leg runs past the water; after the pump, the ramp joins the car deck (the long walk to the Ferryman).
- Engine trunk (x 47..49) arrives 9 tiles from the Car Deck landmark, not 2 (see WORK_LOG): check the Ferryman's wake feels right from the trunk.
- Windows: the bow jam is a 14-tile hull band with a 2-row window slot through it (see-through); Lounge south windows over the bow end of the car deck. Windows render black in the harness render (no window art).
- Floor is Concrete everywhere; Grate in the steering gear, shaft tunnel and engine room. Asphalt (car deck), wood (lounge, cabins) not authored.
- Lairs: Chain Locker, Purser's Cabin, Steering Gear (T3 niches); Cold Store (T4 den, behind the galley's wooden door).
- Co-op: the key mask round-trip (gate, drain, code) is harness-checked (FerryKeyChecks); a joined friend's pickup of the bosun's body and the pump, and the three floods changing on a client, are not checked over a real connection.

## Seeded stashes (co-op, 2026-12-08, not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (smoke: save/load and co-op; low risk, harness-checked).
- `Stashes.cs` rolls now draw from their own generator seeded by map, week and tier (was the global Random, which differed between machines). Check in Unity: a dungeon's junk footlockers and locked chests look the same after a restart, and the same map in a joined game matches the host's.
- Harness: `StashSeedChecks` (valley_mine, secret_cave, stranded_ferry, hospital_morgue) and the map-identity check in `MineChecks` now compare stash tiles too.
- The real-time balance checks (`RtBalanceChecks`) now run 48 trials instead of 12, with the win bands scaled to match (the global random stream moved, so 12 trials flipped a band).

## Stranded Ferry: Gemini ship footprint (2026-12-08)
> **Sorted 2026-12-22:** PARKED: the ferry picture is not drawn in the game, nothing to compare (section 11).
- Overworld ferry is now 112 x 38 tiles, walls and deck from `TierFerryMask.cs` (read off `dungeon_renders/ferry_gemini/ferry_sprite_112x38.png`). Bow door at (FerryX+110, FerryY+22).
- NOT in the game yet: the picture itself is not drawn. Needs a Unity overlay (ground level, under units). Unity-only, untested.
- Walk the ramp and the deck in Unity; check the mask against the picture (walls where cars and cabins are).
- Lake render with the picture composited on top: `dungeon_renders/ferry_gemini/lake_with_gemini_ship.png` (a composite, not the game).

## Stutter pass 2026-12-08 (cloud, nothing run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the 2026-12-22 map-load and rebuild work; kept as the performance item.
- Night/sight overlay (`AtmosphereView.DrawLight`): `UnseenK()` (3 culture-aware StartsWith + a lookup) ran per texel = the 260-310 ms "Atmosphere view" frames while downed; hoisted out of the loops. With F6 (2D lights) the per-texel `Vision.Light` is skipped. Old overlay textures/sprites are destroyed when the view size changes (zoom easing leaked one per draw, heap 2 GB). Look for `[PERF] Atmo.seen / Atmo.upload / Atmosphere view` in the Console: "Atmosphere view" should drop from ~270 ms to a few ms; heap should stop climbing ~60 MB per 5 s.
- `Light2DRig.Casters`: one pass sorts standing sprites into chunks (max 4 a second, was a full scan per dirty chunk each stamp change), chunks rebuilt only when their hash differs, children built under an inactive root. Look for `Light2DRig.Casters.scan` / `.build` in `[PERF]`; walk through the village and check wall/prop/unit shadows still appear and update.
- Hourly offscreen war: removed the per-strike `[OFFSCREEN WAR] ... simulated strike(s)` Debug.Log line (clash/destroyed lines stay). Look for `hour.resolve` in the hitch lines.

## Stutter pass 2 + shop fix 2026-12-08 (cloud, nothing run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the 2026-12-22 map-load work; the shop label fix (open every trader) folded into Tier 1 pack/shop.
- Shop "Can't add TextMeshProUGUI to Name because a Image is already added": `ShopUI.Lbl` built its label on a `Px` (Image) object; now a plain RectTransform. Open every trader (Buy/Sell tabs), check header, tabs, hints show.
- `Light2DRig` chunk build is now spread over frames (8 casters a frame, chunk switched on when complete): `[PERF] Light2DRig.Casters.build` should be < ~5 ms; shadows of a new chunk appear a fraction of a second late when you walk.
- `NpcFights.CachedFoe` expiry jittered and the foe search tests distance before the squad scan: the 45 ms `rt.enemies` spike every 0.4 s should go; new timer `rt.foe` shows what is left.
- Unexplained: one 4789 ms frame (heap 1.8 GB; probably a gen2 GC or a map/ground build). If it repeats, send the 5 s lines around it.

## Stranded Ferry rooms pilot 2026-12-09 (cloud, harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Stranded Ferry rooms).
- The ferry is now furnished by room type: `FloorPlan` has a DRESS layer (Interiors glyphs with facings) and a FLOOR layer, generated by `ArtSource/plans/stranded_ferry_v2.py --write` into `TierDungeons.FerryDress.cs`. Upper deck: ticket window, restroom, officers' cabin, galley, cafeteria, two passenger restrooms, first aid, bar, saloon, bridge (consoles stand in for the helm). Lower deck: crew mess with galley run, linen store, bunk room, bosun's cabin, crew head.
- Check in Unity: Console for red (a missing look would show as a missing sprite); walk the ship with all keys (Testing Ground or the keys): doors in the new partition walls open, no furniture in a doorway or stuck on a wall, floors per room (kitchen tile, wood, lab tile), the Cabin Row restroom stash is named Restroom Cupboard.
- Stand-ins until Yan's Gemini props arrive (ArtSource list in project files props_for_gemini): console for the helm, goods shelves for washing machines, barrel for lifebuoys.
- Co-op: furniture is static data built from the same plan on every machine; no containers or other dynamic state were added (stash letters are the existing stashes). Two builds are compared by StashSeedChecks (includes the ferry), and `NetWorldFerryRooms` round-trips a host snapshot: a client standing in another zone enters the ferry from it and must get identical type/look/ground on every tile. In Unity with two players: join, check both see the same rooms, kitchen tiles and furniture.

## Lock gate harness check 2026-12-09 (cloud, harness only)
> **Sorted 2026-12-22:** HARNESS ONLY: nothing to test in Unity.
- `LockGateChecks` (Tools/compile_check/test/Program.cs): each dungeon's goal room must be unreachable with no keys (also vaulting cover) or >= 150 tiles from the start. Exempt, in the check: Abandoned Cathedral (Husk mission + Verger), Smugglers' Tunnel (TODO, until its rebuild). Windows and holes are not modelled; nothing to test in Unity. Co-op: the check reads static map data; the host-to-client key snapshot is covered by `NetLocksChecks`, and the check adds that each dungeon's keys fit the 16-bit mask.

## Ferryman on the new Car Deck (2026-12-09, harness only; Testing Ground > BOSS Ferryman)
> **Sorted 2026-12-22:** RETIRED (Ferryman boss). Co-op line kept nowhere.
- [ ] Trunk: stand in the Engine Trunk; he must stay on the deck, and only the lantern (and the tide, which cannot reach the trunk) hurts you.
- [ ] Pounce: a long lane across the deck; sidestep in the last 0.3 s, then he lands beside you. Does the slide look right (no teleport)?
- [ ] Tide: the dashed path 1.5 s before, then a blue band; does it read as water? are the pale discs round each wreck readable as "dry"? slow and the hand under you; phase 2 (70 %) two bands + out-and-back sweep; phase 3 (40 %) 3 s open after each sweep. All numbers are guesses (speed 3.5, width 3, slow x0.55 for 3 s).
- [ ] Co-op (2-4): everyone is caught once per band; a client sees the bands, paths and lee discs.
- [ ] Half-lit deck: can you see him and the lantern from the Stern Ramp?

## Dungeon queue 2026-12-09: Smugglers' Tunnel v2 (70 x 46)
> **Sorted 2026-12-22:** KEPT: folded into the new list (dungeon walk-through items per tier; Smugglers' Tunnel in Tier 6 line, tier unknown).
- [ ] Hatch to Guard Post: a raider holds the post (sandbags face Bend 2). Does the outflank via Crawl B read? Are the dug-earth walls, boards and mud floors OK?
- [ ] Both iron gates (Bend 1, Crawl A) open with the dead guard's key; keypad on the Cache Room takes the tally's code (Tally Wall, far east). No way round either.
- [ ] Den: one warm lamp, 8x6 centre clear; bunk alcove; Cache Room shelves. Niche mutants at Tally Wall and Den Doorway.
- [ ] Co-op: a client joining from another zone sees the same rooms and the opened gates.

## Dungeon queue 2026-12-09: Deep Caverns v2 (90 x 64)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Deep Caverns in Tier 4; Lattice Foundry in Tier 5).
- [ ] Open palm: wade the lake from the ledge to the lit island; do outcrops read as cover, does the water look/feel right (no slowdown yet), is the island light the only light?
- [ ] Winch Grotto blue lever lifts the dam's blue portcullis; pry bar in the camp crate opens the chimney foot and the grotto seal; T5 den inside the grotto.
- [ ] Co-op: lever/pry pickups reach the host, clients see both falls and the gate open, same rooms on a joining client.

## Dungeon queue 2026-12-09: Lattice Foundry lower v2 (74 x 48 wheel)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Lattice Foundry in Tier 5; Crusher Pit Tier 2; Siege Catacombs Tier 6; Hospital Morgue Tier 6; Chapel Crypt, Pumping Basement Tier 1).
- [ ] Walk the lit inner ring vs the dark outer rim; four 3-wide power doors; stepping into a vestibule wakes the Weaver (hall x25..47 y15..32 unchanged, west half clear for puppets).
- [ ] Badge (Foreman's Office) opens 3 doors to the east sector; valve in the Plant Room clears the 2 steam doors; fuse in the Crew Quarters + bus switch in the Bus Room power the hall.
- [ ] Decon block: three single-toilet stalls with dividers. Co-op: both key chains split between players; client sees doors change.

- 2026-12-09 Crusher Pit v2 (72x60 spiral round the Ram Hall, furnished rooms, red/amber levers + fuse/breaker/vault chain, raider lairs): never run in Unity. Check the hall crossing gate, that both levers read right, the stalls, and the Adit dead end. Plan B: rams are dead props (no timed rams), no Pitman body.

- 2026-12-09 Siege Catacombs v2 (80x80 + cross round the lit Ossuary, pry/code/gate chain, Stair Chapel, North Chamber, Sappers' Camp, Tomb with two guard lairs): never run in Unity. Check the arms read as killing lanes from the hall, the gate opens from the Tomb side, the named guardian still curls round the Sealed Crypt. Not built: bone-fall trap (brief: later).

- 2026-12-09 Hospital Morgue v2 (175x36 ladder: patrol corridor y15-17, service passage, five rungs, Landing mid-map, power door + chase east, Autopsy Theatre; new chain badge -> Boiler Wing (red lever = Records Cage shutter, boiler switch needs the Washroom fuse) -> power door): never run in Unity. Check the Orderly still patrols y16 from the far end and hunts as before, the stalls, the new morgue props in the dress layer (fridge_lab, gurney, bodybag, office set) read right, nothing blocks the corridor sight line.

- 2026-12-09 Chapel Crypt v2 (56x56 two rings round the Sealed Vault; gate key -> Bishop's Crypt amber lever -> inner ring portcullises -> ledger code opens the slab; 13 furnished rooms, 4 T1 niche lairs): never run in Unity. Check the lit inner ring glows through the portcullis bars from the Stair Crypt and the outer ring kites a pack.

- 2026-12-09 Pumping Basement v2 (60x48 H: flooded crossbar + dry top bar behind a blue portcullis; blue lever in the Sump, one pump panel drains culvert + channel; 14 furnished rooms, 3 T1 lairs): never run in Unity. Check both water bodies drain for a client, the lit Control Room reads as the regroup point, wading 'w' is look-only. Old fuse/breaker chain is gone.

## Flooded Bunker v2 (2026-12-09, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 Flooded Bunker).
- 64 x 40, two floors side by side (dry upper west, half-flooded lower east, `w` is look only). Walk: Blast Door -> Barracks duty locker (badge) and Infirmary notebook (code) -> badge doors (officers' wing at y20, Armory) -> keypad between Officers' Quarters and Command Room -> amber lever in Comms lifts the Hatch Passage bars (shortcut up to the Upper Hatch).
- Check: the lower floor reads dark, the three washroom stalls each have one toilet, Pavel still stands at the Command Room (story), the badge/keypad/amber doors open for a client after the host's action.
- The perf world-upkeep gate got +4 KB slack (49 vs 48 KB after adding lairs; random-number shift, no new per-tick code).

## Camp Shelter v2 (2026-12-09, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Camp Shelter).
- 70 x 50 tree with three branches. Decon at the centre starts with three locked doors (Staff Corridor badge door E, Trunk blue shutter N, Dorm Link badge door S). Walk: Mess/Galley -> Warden's Office drawer (badge) -> Dorm Link opens home; east branch -> Filter Room crank (coolant) -> Air Duct steam door -> command wing; Radio Room lever lifts the Trunk shutter.
- Check: night-lights are the only light and the dorm wing has no blood or scorch; three washroom stalls and two command stalls each hold one toilet; both badge doors, the steam door and the shutter open for a client after the host's action.

## Dry Dock Tunnels v2 (2026-12-09, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Dry Dock).
- 80 x 64 grid of nine chambers. Walk: amber lever (West Valve Chamber) -> east side -> pump panel (the one drain: both drowned culverts) and blue lever (Tide Gauge Room) -> Sluice Chamber and Fitters' Store (handle) -> handle opens the iron gate under the start (25-tile shortcut).
- Check: the Sluice Chamber lamps are visible from the Pump Gallery through the iron gate; the washroom has three single stalls; the amber, blue, iron gate and both water culverts change for a client after the host's action; Silt Trap is the T6 den (TierPlus 1).

## Maintenance Tunnels v2 (2026-12-09, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Maintenance Tunnels).
- The zone is now flagged IsDungeon (AllowedFactions Mutant): lairs, squads and DungeonsCleared XP now apply here; check a clear still behaves, and the Perception DC 15 entry from the Rail-Yards still works.
- 90 x 50 railway wye. Walk: amber lever (Signal Box, far west) lifts both West Leg gates -> Pump House fuse; badge (Foreman's Locker) -> Substation breaker; breaker with the fuse -> the depot's roller door -> Surface Depot.
- Check: one lamp (Signal Box) visible down the line; Washroom has two single stalls; both points gates, the badge door and the roller door change for a client after the host's action; Collapsed Section is the T4 den (TierPlus 1).

## Underground Bunker v2 (2026-12-09, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Underground Bunker, tier from the Abandoned City entry).
- Zone now flagged IsDungeon + AllowedFactions Mutant (like the others): lairs, squads and clear XP now apply; check the Perception DC 19 entry from the Abandoned City still works.
- 96 x 64 horseshoe round a sealed core. Walk: Barracks badge -> east side (Air Handling fuse, Reactor B coolant wheel) -> steam door -> Blast Lobby; fuse into the Reactor A switch -> power door -> Command Centre.
- Check: the BLAST door's twin lamps are the only light (plain lamps; the light-per-reactor option is a later small code); four single stalls in the Washroom, two in the Officers' Washroom; both badge doors, the steam and the power door change for a client after the host's action; the core cannot be reached any other way.

- 2026-12-09 secret_lab_beta rebuilt (84x60, ArtSource/plans/secret_lab_beta_v2.py): badge -> fuse + notebook (Archive keypad) -> power -> Isolation Ward; break the Cracked Wall in the ward's south wall (E) and check the Visor's Cell opens, also on a co-op client (world key beta_wall). Never run in Unity.

## pt-BR append + whole lines (2026-12-09, never run in Unity; harness: ALL CHECKS PASSED)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 10 pt-BR).
- 766 new lines appended to `Assets/Resources/Lang/pt-BR.txt` (from `returns/part1/pt-BR_ALL_append.txt`; the three keys already in the table, Night Shift Roster / Ford Crossing Gauge / Orders, 6th Armoured Picket, keep their old lines).
- Four messages turned into whole lines per case (same text as before): Radiant `Pay` "Job done: ..." (4 variants), Radiant `Describe` pay line (4 variants, "Pays: ..."), Shakedown toll speech (with or without a gun), Tier2Jobs "They keep ..." (1 thing / N things). The CrownJob line already had a table line and needed no change.
- Check in Unity (pt-BR): a Radiant job paid with reputation and gear; a road toll with a gun in hand; a Liberator bridge search with one and with several blinking-light items. Look for English left over on these lines (the job's hook name and faction names stay English on purpose).
- The harness assertion for "Dr. Priya Osei" now expects "Dra. Priya Osei" (the append's translation: Osei is a woman, as in batch B). Yan to confirm.

## pt-BR batches E-I (2026-12-10, never run in Unity; harness: ALL CHECKS PASSED)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 10 pt-BR); open wording questions stay here.
- 760 new lines appended to `Assets/Resources/Lang/pt-BR.txt` from `returns/agora_vai_dev_session/pt-BR_E..I` (barks, rumours, Lev's lines and missions, boss title cards, Tier 5-7 story dialogue, Pavel/endings/Mind/side quests, loose lines). Keys already in the table kept their old line: "Reloading!", "Grenade!" / "GRENADE!".
- Pattern lines use `{}` in the English key and `{1}`, `{2}` in the Portuguese (placeholder counts checked). Batch I's stage timers (`Hold the door: {}` -> `Segurem a porta: {1}`) follow the same rule as the table's other patterns.
- Some rumour patterns start with `{}` (e.g. `{} took {}. Whoever held it before isn't saying anything.`). They are anchored and long, so they should not catch other text, but check the Console and a rumour board for a wrong match.
- Check in Unity (pt-BR): a firefight with the Portuguese barks; a rumour with two slots filled; a Lev mission line; a boss intro showing the Portuguese title under the English name; a full epilogue with six or more cards fits the card frame; a radiant hook with `{POI}` reads right; a stage timer counts down as `Segurem a porta: 2:59`.
- Open points from the batch files (Yan's decisions): faction names in rumour slots (English or translated); epilogues address the player as "vocês" (reads plural in solo); "It's weather" -> "É o tempo" (or "É clima"); "Pitman's Ram Key" -> "Chave do Pilão do Pitman"; "IT WEARS THE CREW" alternative title; the Mind has no intro line when neither portal_crossed nor mind_heard_morgue is set (needs one, the code side).

## Execution freeze (2026-12-10)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 gun feel).
- `ExecPose.Warm()` (called in `PlayerController.Awake`) parses `executions.json` at start-up; before, the first execution parsed it inside the player tick (the 1.4 s `[PERF] HITCH` in `Rt.PlayerTick`). Check: first execution after New Game no longer hitches. If a hitch remains, send the `[PERF]` lines (the rest would be first-use sprite/sound loads, not found in the code).
- Open: "animation sometimes doesn't play" - the plain `generic` kind has no scripted pose by design (`ExecPose.Route` falls back to it when the gun/victim class has no route). Say which weapon and enemy it happened with.

## Zone exit crash fix (2026-12-10, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Smoke: zone change with a gun out; no red).
- `TacticalGridView.Rebuild` now drops handles to the destroyed old root (reticle, laser, throw/slam rings, ground shadows, friend markers, ghosts, life-tilt maps). Check: leave the Taken tunnels to the Industrial Basin (and any zone change, host and client) with a gun out: no MissingReferenceException, reticle and laser still show. The ~1.8 s Rebuild hitch is NOT trimmed.

## 2026-12-10 flashlight x2 + boss red stand-in
> **Sorted 2026-12-22:** KEPT: folded into the new list (flashlight in Tier 1). The boss red stand-in (second Play run in the Editor, domain reload off) is NOT in the new list: it only matters if you leave Play and re-enter; test it then.
- Flashlight beam length doubled (Atmosphere.Look: 11 -> 22 tiles, caves 10 -> 20, fog cap 22), the drawn light circle round you doubled (Vision._radiusVis, Low lighting overlay), spot inner radius 0.5 -> 1 tile (Light2DRig). Check Low/Med/High: is the cone and circle bright enough, not blown out; the sight radius is unchanged, but the beam is also what the game counts as seen underground (Vision.Sees reads the same cone), so in dungeons you now see and target enemies 20 tiles down the beam instead of 10 (Yan, 2026-12-10: "yes, stay").
- Boss sprite "red dummy": UnitSprites.ResetCaches missed the HD strip caches (_hdFx etc.), so with domain reload off a second Play run drew boss clips from destroyed textures. Now cleared each run, and HDFx reloads a destroyed strip. Test: play Secret Cave (Pallid Elder), stop, play again, go back to the Elder; also each other boss. Not run in Unity or the harness (no .NET in the cloud box). Co-op: the client draws mirrors through the same UnitSprites path, nothing new to sync.
- (2026-12-10, same fix, second pass) `Rebuild` also resets the door-reader props (`_reader`, `_glove`, the keycard scene at the Taken door), `_still/_posed/_execTilted/_slides`. Check: do the Taken door scene, leave the tunnels, no MissingReferenceException.

## 2026-12-10 downed + hitch
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 going down).
- Body.TickDown now counts at most 0.1 s per frame (Body.MaxDownDt), so a long frame (Yan saw a 3.6 s [PERF] HITCH right as he went down, then "Player has fallen") can't bleed you out before you reach the stim. Harness check added in RtChecks (hitch costs <= 0.1 s); harness NOT run (no .NET in the cloud box). Same code runs for host and joined players (Rt.PlayerTick), nothing to sync. Test: go down, and if a freeze happens, you should still have ~40 s. The hitch itself (3.5 s outside any [PERF] section, right at the down event) is not found; if it still happens, send the [PERF] lines and say what was on screen (Testing Ground? a boss?).

## 2026-12-10 full-review fixes (harness run, never in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (co-op section 9; boss hitboxes in section 8; the solo reputation note in Tier 1). Ferryman trunk line RETIRED.
- Co-op with a friend (host + client): the friend reloads from his own pack; his mutant kills fill his pack; his human kills cost HIS reputation; a client who goes down is drawn lying with the DOWN countdown; fog/storm/rain match the host; long log lines arrive whole (cut at 180, was 90).
- Solo: an NPC that bleeds to death no longer costs you reputation or counts as your kill.
- pt-BR: the status line (DAY, NIGHT, STORM, STAMINA...) is in Portuguese now.
- Ferryman: with a friend in the engine trunk, the Pounce never snaps him to an old spot; the Tide's splash comes when the water goes bright.
- Second Play run in the Editor (domain reload off): the RE4 HUD rings, Yan's work light, cut pixelfx effects, double-size gun parts and the radio-call icon still draw.
- Boss hitboxes (2026-12-10): shoot the Mind Weaver at her head, arms and middle (Testing Ground > Weaver): rounds should hit wherever the picture is, and pass between her arms; F6 shows her hit shape. Also aim at the top of the Elder, Ferryman, Grinder, Orderly: every part you can see should take rounds (before, only the lowest tile did). Rounds aimed high now fly over low cover in front of a tall boss. Co-op: a client shooting a mirrored boss uses the same data (no wire change).

## 2026-12-10 inventory icon sizes + boss suit icons (never in Unity, no compile run: no .NET in the cloud box)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 pack icons).
- Open the pack with guns of one category side by side (sidearms: RK-12, Walden P9, Halden 45, Pchela...): each should now be drawn at the same pixel scale (RK-12 still the longest, but not stretched to fill 3 cells); check rifles/shotguns/snipers, the equip slots and the dragged icon too. Console: no red from `HudView.IconSize`.
- Boss suits (Black Visor Suit, The Scrap King, Barbwire Coat, Verger Coat): a 48 px icon like the faction suits (gloves above the shoulders), the Visor's helmet top outlined. Melee, consumables, artifacts, keys unchanged.

## 2026-12-10 item icons: Task 1 pilot (nothing visible changes yet)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 pack icons).
- Pick a style: `ArtSource/items/pilot/compare_x2.png` (today / A 48 px / B 24 px, at the pack's real cell size). Notes in `ArtSource/items/STYLE.md`.
- Mutant parts now remember the creature they came from (`InventoryItem.Key`, e.g. `pallid_prowler`). Kill a Prowler, then save and load: the part should still stack/sell as before. What "wrong" looks like: parts from different creatures no longer stack, or a trader refuses them.
- The pack now looks for `icon_artifact_<id>`, `icon_key_<id>` and `icon_part_<creature>` before the old family icons. None of those files exist yet, so every icon should look exactly as before. Wrong: a white square or the loot bag where an artifact, key or part icon used to be.

## 2026-12-10 hazard telegraphs to style B + Elder acid lights (Task 2, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 telegraphs). Elder acid lights partly SUPERSEDED by the Elder remake.
- Every boss telegraph now looks like the eel's: a faint tint with a soft, slightly ragged rim; no dashed edges, no white danger core, no edge rings. Check in Testing Ground for each boss (Elder, Choir, Ferryman, Grinder, Specimen, eel, Weaver, Brain). Wrong looks like: you can't tell coming from hurting, the soft rim makes a lane look narrower or wider than where it hits (lanes are drawn 1.25x wide, discs 1.06x), or a tint (pale, web) vanishes on light ground.
- Choir rings are one soft band now (cached sprite per hole size). Wrong: a ring with a hard inner edge, or a band that doesn't match where it hits.
- Lighting on Medium/High, at night or in a dungeon: the Elder's acid jet lights three flickering green spots along it; a lobbed blob carries a small green light and flares where it lands. On Low nothing changes. Wrong: lights stay after the effect, sit at his feet, or the `[PERF]` Light2DRig.Beacons line jumps. Same on a co-op client (it builds the lights from the px events it already gets).

## 2026-12-10 shadows step 1: players cast shadows (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 lighting).
- Lighting Medium/High, at night near a lamp or a campfire: you (and a co-op friend) should throw a short shadow away from the light, like enemies do. Wrong: no shadow, or your own flashlight beam goes dark/cut off (its origin moved 0.4 tiles ahead of you along the aim; aim straight up and straight down too).
- A friend standing in your flashlight should block it behind him.

## 2026-12-10 shadows step 2: round footprints (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 lighting).
- Lighting Medium/High at night near a lamp: trees, pines, bushes, rocks, barrels and people should throw a shadow with a rounded start (an ellipse/capsule footprint), crates/desks/walls keep the square one. Wrong: those props lose their shadow entirely (the caster may have picked a shape source it can't read), or the Console warns about ShadowCaster2D. The list of round kinds is by sprite name (`Light2DRig.RoundKinds`).

## 2026-12-10 item icons, full set (never seen in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 pack icons).
- Open the pack with artifacts, story items and mutant parts (Testing Ground armory, or a save). Each should show its own 48 px icon with a thick black outline instead of the old family icon. Wrong: a blurry icon (Unity compressed it: set the PNG's import to Point / no compression), the old icon (file name and item Id differ), or a magenta/blank square.
- Mutant parts picked up before this build have no creature key and keep the old icon; new kills get the creature's part.

## 2026-12-10 boss trophy icons (boss brief task 4, never seen in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 pack icons).
- Kill (or spawn on the Testing Ground) the Pallid Elder, Gallery Choir, Ferryman, Specimen, Grinder and Orderly and open the pack: each trophy (skull, lamp, lantern, tissue jar, tooth, name tag) should show its own icon, not the generic loot one. Wrong: the old icon (the `icon_misc_<id>` file name or the lookup in `HudView.Pack.Icon` is off), or a blurry icon (import as Point, no compression).

## 2026-12-10 boss effect lights (boss brief task 1, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8). Choir lamps RETIRED.
- Lighting Medium/High, in a dark arena: the brightest three boss hazards on the floor (any boss on the hazard kit: Elder, Choir, Specimen, Grinder, Ferryman, eel markers) cast a soft light of their tint, faint while the warning grows, full while it hurts. Wrong: lights that stay after the hazard, lights in the wrong spot (should sit at a lane's middle, a disc's centre), or a flood of light that hides the warning.
- Weaver phase 3: each uncut heart strand glows warm on the floor round its middle, breathing with it.
- Deck eel: while the shield is up, each pole that can ground it glows blue.
- Gallery Choir: each lit lamp glows amber. On a co-op client the lamps are not synced (SingerBoss.cs:12), so a friend sees neither lamp nor light (known, not changed).
- On Low nothing of this exists. On a client the hazard, heart and pole lights come from what the client already has (no new bytes).

## 2026-12-10 code-only boss animation (boss brief task 3, never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED in part: Den Rush and Grinder Burrow Rush lean no longer exist as such; the hurt-hold and fade-in lines are untested minor polish and are NOT carried over.
- Elder Den Rush and Grinder Burrow Rush: he should lean forward (about 9°) while running the lane and straighten after. Wrong: a lean while walking, a lean the wrong way when he faces left, or a tilt left on another unit afterwards (pooled markers are reset to upright).
- Any hazard boss in its x2 window (Elder after the beam or the rush, the others' windows): it should hold its hurt drawing, breathing between two frames, instead of idling. Wrong: it freezes mid-hurt after the window, or it holds the hurt drawing while walking.
- Specimen Blink and Grinder Burrow: where it appears, it fades in over a third of a second. Wrong: a flash at the old spot, or a fade on every step (only jumps of more than 2 tiles count).
- Quality is below hand-made art. Table and the rest: `ArtSource/visual_polish/BOSS_ANIM_TABLE.md`.

## 2026-12-10 Elder and Weaver rough-spot fixes (Yan's picks, never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED for the Elder (E1-E4 were the old moves); Weaver W1-W5 kept as the Weaver item (Tier 5).
- Elder E1: stand right next to him (or put a Prowler beside him) when he starts the Den Rush: if he can't run, the lane vanishes and nobody is hit.
- Elder E2: the Howl's lane stays faint (never bright) until the Prowlers have run down it, and it no longer swings after the howl. E3: a Prowler whose charge ends beside you bites once (then fights normally).
- Elder E4 / Weaver W3: beams, lanes, lashes and the pull cord stop following you 0.45 s before they bite (was 0.3): standing still and then stepping aside should now work.
- Weaver W1: at the 40 % crack and every 20 s re-string, new strands show as a warning for 0.9 s before they hurt, and no strand is strung again across where someone stands.
- Weaver W2 (co-op): in a busy phase 3, a friend should still see every lash/fan/sweep/snare that hits him (they are sent first; the web and residue last).
- Weaver W4: after you cut a heart strand, the other hearts glow dim for 25 s (cutting them does nothing then); a co-op friend sees the same.
- Weaver W5: one huge hit from above 70 % to below 40 % gives one crack (phase 2); the next hit gives the next.
- No feel change expected from E7/W9 (allocations removed): watch the `[PERF]` line during both fights.

## 2026-12-10 boss fx pass: Pallid Elder (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the Elder remake (den rush, howl, stage burst moved or removed).
- Den Rush: where he slams into the end of the lane, a flash, a dust ring and a settling cloud (`px_elder_slam`). Howl: a green acid bubble swells round him (`px_elder_howl`). A charging Prowler that bites at the end of its run: three bone-white claw marks on you (`px_prowler_bite`). At 70 % and 40 %: a green burst with rings (`px_elder_stage`).
- Wrong: nothing shows (strip name), an effect far too big for the den (the slam's dust spreads ~8 tiles: say if it should be smaller), or the bite showing on a friend's screen at the wrong player. All four ride the existing px events, so a co-op friend should see them too.

## 2026-12-10 boss fx pass: Mind Weaver (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Weaver; the snap burst).
- At her 70 % and 40 % cracks, a violet burst with rings (`px_weaver_snap`, replacing the rune circle there). When a snare loop finishes closing, the same burst where it shut; cut the loop first and there is none. The rune circle still marks a snare dropping.
- Her threads are unchanged (Yan: they look good). The husks still pop in with no effect: the design for a proper one is `ArtSource/visual_polish/fx/WEAVER_PUPPET_FX_BRIEF.md`.

## 2026-12-10 Weaver puppets: the hall's dead husks on strings (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Weaver puppets).
- Testing Ground > Weaver (or the real Coil Hall): 8 dead husks lie in a ring round her before she wakes. From phase 2, her Puppets move: dashed threads fly up from her hand and fall onto 2-4 bodies (the ones nearest you); 0.9 s later each stands up on a violet string hanging from above its head.
- Three melee hits on the string (swing at the space just above the husk's head) drop it back to a body; killing it also leaves a body. She strings bodies up again later (not while puppets are up, not more than every 40 s). Bodies can't be shot apart.
- Wrong looks like: a body drawn lying AND standing at once (the ragdoll should vanish when it stands), a body that stands with no string, a string that hurts when you walk near it (it shouldn't), loot or XP farmed from the same body over and over (killing a raised puppet may still give kill XP each time: tell me if that is a problem), or a co-op friend not seeing the bodies.

## 2026-12-10 boss fx pass: the Specimen (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the Specimen remake (pulse, pull, spark cut).
- Pulse: a blue bubble swells round it and pops (`px_spec_pulse`, was the thunderclap). Pull / Pull-Pulse: rings and grit rush into it, then a small burst back out (`px_spec_pull`). Eye beam: a small blue spark where the beam lands as it goes bright (`px_zap_hit`, once per beam; a sweeping beam sparks only at its start). Blink keeps its smoke puffs; the orbs are unchanged.
- Wrong: the pull's rings far bigger than its reach (about 5 tiles across), the spark at the eye instead of the far end, or nothing on a co-op friend's screen.

## 2026-12-10 boss fx pass: the Grinder (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the Grinder rework (dig-slam dust, erupt kept in Tier 5 item).
- Dig-Slam: a flash, a dust ring and settling dust (`px_elder_slam`, shared with the Elder) instead of the fire explosion. Going under (moving between burrows, the start of the Burrow Rush): the floor jolts and rips open with an orange glow (`px_grind_dive`). Coming up (burrow, the end of a move between burrows): a V of dirt and clods and a dust cloud (`px_grind_erupt`; exported at 10 fps, the game plays it at 15, so it is a little snappier than in the sheet).
- Wrong: fire still showing (a call I missed), the erupt's dust far too big for the gallery (~5 tiles of dust), or the rip showing along the whole rush path (it should play once where he goes under).

## 2026-12-10 deck eel: the bite-parry is back (logic; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel bite-parry).
- Once its shield is up (75/50/25 %), half its attacks are a BITE: it rears back toward you for 1.6 s, a marker goes down where it will strike 0.9 s before it lunges. Press parry (F) in the last 0.6 s before it lands, near the marker: "You catch its jaws!". Then mash F (about 6 presses a second for 4.5 s at most): the jaws shut and its head is slammed into the nearest standing pole: pinned, as before. No parry: the bite lands (40, dragged). Parry but mash too slowly: it bites you.
- The pole bait is gone (a head slam no longer goes for a pole); pinning needs the parry. The shield message in the log says so.
- Co-op: a friend's parry key reaches the host like any parry press; the bite's stage and grip ride the existing eel fields. Wrong: a client sees the bite as a serpentine run (the new kind value), or the parry never catches on a client.
- The view does NOT yet show a rear-back, a jaw hold or the head being driven into the pole: the body rework is the next commit.

## 2026-12-10 melee enemies rush (logic; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 melee enemies rush).
- A steady human with a melee weapon (or fists, or out of rounds) now walks straight at his target every frame (RtAi.Tick) instead of the cover/flank tile EnemyAI.PickTile chose, which kept them hanging back. Husks already did this. Shaken/fleeing men are unchanged.
- A spent A* pool (Pathfinding.PoolLeft) no longer wipes a walker's goal, so he tries again next step instead of standing for ~3 s until the next think.
- Test: Testing Ground, spawn knife/sledge raiders at 15+ tiles. Right: they run up and swing. Wrong: they stop at a distance again (then send the [PERF] lines and the weapon they held). Host-only AI, clients just see them move (no wire change).
## 2026-12-10 deck eel: body ribbon and coiling moves (view; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel ribbon).
- The body is one textured ribbon now (`EelRibbon.cs`, drawn in 14 mesh chunks in `CombatFxView.EelBody.cs`) instead of 280 slices: it should bend without gaps, overlaps or pieces flipping. A stretch running the other way from the head shows its belly (like an eel rolling over); the whole body flips facing only when the neck clearly turns (no flicker). Harness geometry next to the old slices: `maps/renders/eel/eel_ribbon_old_vs_new.png`.
- The head turns with its neck (up to 40 degrees). Head slam: it rears back over the water with the neck wound into an S, holds and trembles, then strikes straight down onto the spot. Bite: rears back further away from you, trembles, lunges low; while someone holds its jaws the head strains and shakes (less as the grip closes); on the jaw-shut the head is driven in an arc onto the nearest pole, then the pinned pose takes over.
- Wrong looks like: the body invisible or pink/magenta (the ribbon copies the head sprite's material: if the head shows but the body doesn't, the material or the texture wrap is the problem), the body drawn over poles it should pass behind (chunk sorting), the head pointing the wrong way after a flip, or the S-coil looking like a kink. Also check the `[PERF]` line: 14 small meshes rebuilt per frame.

## 2026-12-10 boss fx pass: deck eel (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel fx).
- Fight start: a lightning burst in the middle of the deck (`px_thunderclap`). Shield up (75/50/25 %): a blue bubble round the eel (`px_spec_pulse`). Pinned on a pole: a lightning burst at the pole. Pole torn off: a spark skitters round where it stood for a few seconds (`px_anomaly_livewire`). A juvenile lands: a small crackle there (`px_zap_hit`). Slams keep their code-drawn crack, dust and ring (no strip added).
- Wrong: an effect off the deck by a tile or more (deck to map offset), the shield bubble far from the eel's head, or nothing on a co-op friend's screen.

## 2026-12-10 boss fx: no reuse, purple Specimen, Orderly blood (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 effects; no-reuse rule). Ferryman/Choir/Gaunt lines RETIRED or SUPERSEDED.
- The lightning burst (`px_thunderclap`) is the eel's only. The Ferryman, Gallery Choir, Preacher, Gaunt, Verger phase 2, the cathedral job and the choir now show nothing where it was (Yan: fine for a while).
- New, each boss its own: Weaver cut/crack = violet hex sigil (`weaver_snap2`), her puppet hits = violet dagger flurry (`weaver_hit2`); Specimen pulse = purple dark burst, pull = purple implosion, eye beam end = purple void spark, and its floor markers are purple (`psy` tint); Grinder slam = dust landing (`grind_slam`), rock hits = boulders (`grind_rocks`); eel shield = blue force field (`eel_shield`), shield torn = chain lightning (`eel_torn`).
- Orderly: Saw / Saw Rush = an aimed steel reap, Chop = red cleave on you, the tube lash = red whip crack, Slab hits = red double slash, the lamp tear = amber burst. His bag burst has no effect yet.
- Wrong looks like: a Specimen marker still blue/white, a slash pointing away from the Orderly, an effect a co-op friend doesn't see.

## 2026-12-10 boss fx: Gaunt, Preacher, Orderly bag, Specimen blink; puppets give no XP (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED for Gaunt (call, shriek, stun, slam effects removed 12-21), Specimen blink and Orderly bag; Preacher fx kept in Tier 4.
- Gaunt: its call lands as a frost ring with ice crystals (`gaunt_call`); the Elder's shriek is a cold blast down its cone (`gaunt_shriek`, aimed); a player its scream knocks down gets little dizzy stars (`gaunt_stun`); its slam raises ice spikes (`gaunt_slam`). All bone-white/frost.
- Preacher (white-lilac): a casting circle and a pillar of light at his tell (`preach_tell`, played 2.5x faster to fit the 1.4 s tell), a ring with sparkles when the wave rolls out (`preach_wave`), a wireframe globe when his shell closes (`preach_shell`). He no longer shares the world anomaly's void pull.
- Orderly: the IV bag bursts as a dark blood geyser (`ord_bag`; was the Elder's acid splash). Specimen: a small purple puff where it blinks out and where it lands (`spec_blink`).
- Weaver: killing her puppets gives no rank XP.
- Wrong looks like: the shriek blast pointing away from its cone, the tell pillar still up long after the wave, a green splash on the Orderly.

## 2026-12-10 boss fx sized to the real hit areas (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 effects) for bosses that still exist; Gaunt call/shriek and Elder dash lines SUPERSEDED.
Sheet: `maps/renders/boss_fx_reach.png` (red = where it hurts, yellow = no damage). In Unity, each effect should sit on its hit area:
- Elder: the dash-end burst is half size (no blow there); a prowler's bite points at whom it bites (1.5 tiles).
- Weaver: a closing loop, a thread hit and a cut are small marks (1.5 tiles), not bursts.
- Specimen: the pulse fills its 6 tiles; the beam's end is 1 tile; the blink's landing fills its 1.8-tile hit.
- Grinder: rubble is now a falling stone on each 1.2-tile spot (was a boulder rolling 6 tiles); the burst up is its 2.4; going under is half size.
- Eel: a torn pole is a strike onto its one sparking tile (was chain lightning 6 tiles long); a landed juvenile is one tile.
- Orderly: the saw and chop are laid out from him to the end of his blade, toward you, after his step-in (they used to land on you wherever you stood); the tube lash stretches to you.
- Gaunt: the call has no effect now (no damage; 7 tiles of spikes read as an attack). Slam ring = 3.8, shriek = 14 tiles.
- Wrong: an effect much bigger or smaller than the move's floor marker; effects at a different size the second time (the size is a transform scale now, not the strip's first load).
- Known and left: pixelfx rings are flat (side view), so up and down they cover about a third of a round hit area; the floor markers show the true circle (Gaunt and Preacher have none); the shriek's plume is narrower than its cone; the Preacher's wave hits a square.

## 2026-12-10 Grinder without its crew (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Grinder).
- Testing Ground > Grinder: no small rusty discs behind its head, nothing to shoot there; the rush stalling on a rubble mound still opens a window.

## 2026-12-10 the Grinder's body and tunnel attacks (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Grinder, then SUPERSEDED in part by the 12-21 train).
Testing Ground > Grinder (the Gallery). Look for:
- The worm is a long ringed body coming out of one of the 8 wall holes, the head is the old mouth; between moves it goes down and comes up out of another hole.
- Bite: it draws back, lunges 10 tiles down the lane, pulls back. Dig-Slam: rears toward you and slams on the marked spot. Scoop: leans out and spits gravel. Burrow: goes down its hole, erupts out of the floor under you, sinks.
- Cross (was the Burrow Rush): the lane runs from its hole to another across the room; it shoots across; its body then lies there 4 s as a LOW WALL (you can't walk through, Space vaults it, it blocks gravel/bites like cover), then pulls through into the far hole and lives there. A rubble mound in the lane stops it short.
- Shooting the body hurts it at half rate; the head full.
- Wrong looks like: the body pink/invisible (material/texture), seams or folds at bends, the body drawn over walls/props it should be under, the head facing the wrong way, the old Pixel Lab worm still drawn on top, a player stuck inside the lying body, stutter (`[PERF] CombatFxView.Grinder`).
- Co-op: a friend sees the same body and can vault the same wall.

## Shots from above the character (2026-12-10, not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 gun feel).
- Aim left and right at empty floor (and a shotgun): tracers and pellets must leave the gun and stay level with it, not climb or fan above the character.
- Aim at an enemy's head/body: the tracer still eases up onto the height that hits (visual only; hit maths unchanged).
- Co-op: a friend's shots on the host look the same. Clients still draw no flying rounds (only the muzzle flash and the impact), as before.

## Downed + bleed/toxic (2026-12-10, not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 going down). The 10 s versus 40 s bleed-out conflict is raised in the new list.
- Get bleeding or poisoned (acid, Mother Hollow), then go down: you must not die until the 40 s bleed-out runs out; HP stays put while down, crawling still drains the timer faster.
- Stim up: bleed/toxic are gone (cleared on going down); get hit by acid while down: no tick damage.
- Co-op: a downed friend on the host behaves the same (ticks are host-side; no wire change).
- [ ] Bleed-out: go down solo = 10 s, with a friend joined = 30 s; client's countdown matches host's (RT 9mc)

- 2026-12-11 Friendly fire: hitting a Neutral/Friendly human (bullet or melee) no longer aggros its faction; only a KILL does (-10 rep stays). Stray shots in a big fight should just wound. Also `FriendlyToPlayer` is per player (co-op) and TurnLoop spotting uses the nearest player. Check: shoot a Wanderer once (no aggro), kill one (squad turns). Harness not run.

- 2026-12-11 (Yan's four): (1) Testing Ground leaves Wanderers Neutral (rest hostile). (2) The unarmed arm-catch is no dice any more: it needs a PERFECT parry (F, first 0.2 s) against a human's melee swing while no melee weapon is in hand; late parry = plain block; 10 s between catches. (3) Humans' melee swings now show a white rhythm mark over their head (Melee.NpcBeats -> BossBeatsView); the Elder Gaunt shows a red mark for its slam and its scream. Mutants' ordinary bites/swipes have NO mark (they land instantly, no wind-up exists). Marks are host-side only (clients don't see them, like the bosses'). (4) Wall fade alpha is 0.22 (merged with the parallel change; was 0.45) when a unit stands behind them. All unverified in Unity.
- [ ] Walls: stand behind a small shed; wall and roof clearly see-through (0.22 / 0.3), interior readable; a co-op friend behind a wall fades it too; sun shadows unchanged (2026-12-11)
- [ ] Elder Gaunt ground telegraphs (2026-12-11): scream = pale cone on the floor (13 tiles, 70 deg, follows you then locks 0.45 s before it goes bright), shriek (horde phase) = narrow pale cone 14 tiles / 28 deg, slam = pale disc 3.8 tiles round it; the old red slam ring is gone (the disc replaces it). Check the marker matches who gets hit, dive passes through, a co-op client sees the same markers, and the rhythm beat counter still reads beside them. Testing Ground > the Gaunt.
- [ ] Bullets vs big sprites (2026-12-11, drawing only): shoot a big mutant/boss from a distance and up close; the round must leave the gun level and only rise onto the body's height over the last 1.5 tiles (before: it eased up within 1.2 tiles of the muzzle and looked like it came from above the character). Co-op: a joined player's shots are made by the same PlayerFire on the host; clients draw rounds from the host snapshot as before. Harness was NOT run (no .NET in this container); a check was added ("muzzle fix: a shot at a tall body...").

## 2026-12-11 Grinder: hole changes (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the 2026-12-21 Grinder train entry.
- It strikes 2-3 times from one hole, then its head sinks back into that hole and rises out of another one; no instant jumps. Between moves its head weaves.

## 2026-12-11 deck eel: tells and the jaws (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel).
- Every head slam, tail sweep, serpent run and bite shows a clear red patch on the deck before it lands (stronger than other bosses' faint tints).
- The bite: the mouth opens while it rears back, gapes on the lunge; parry it and mash: the jaws close bit by bit; at full grip they shut and the head is slammed into the pole.

## 2026-12-11 Ferryman (never run in Unity)
> **Sorted 2026-12-22:** RETIRED (Ferryman boss).
- The Pounce is a fast rush across the deck, not a jump. Bite and Claw show a green slash down their lane; the Reel shows green streams pulling into him; the Hands and the Tide raise drowned hands under you; the Lure flares green at the lantern; the Pounce lands in a wave.

## 2026-12-11 Pallid Elder (never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by the Elder remake (beam facing, mortar origin; the stream became the hose).
- Run round behind him while he spits the acid beam: he keeps facing down the beam until it ends, then turns.
- The mortar's blobs leave from his mouth thrown up in the howl, not from in front of his chest.
- The acid stream narrows to a point and curls into smoke; no flat cut at its end.

## 2026-12-11 the brain in the vat (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 brain in the vat).
- Shatter in phase 2/3 with no cover near you: a lump of debris rips up about 4 tiles away, hangs a second, then bursts into shards (step sideways).
- Stand by a wall when it makes the ring of orbs round you: every orb is in the room with you; none appear behind the wall.

## 2026-12-11 human-boss breather (Verger, Visor, Spool, Scrap King; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2/4 human bosses). The "CATCHING BREATH" text was removed (RT 9mt) and the breather no longer blocks damage (2026-12-17).
- Let a boss finish three strings (or reach phase 2): he stops for ~4 s and takes no damage. Check: a pale breath cloud bobs over his head, the boss bar says "CATCHING BREATH - HEAL" in yellow, and his shoulders heave. He should no longer look bugged.
- Co-op: a joined client sees the same cloud and bar text (snapshot flag 128).

- Scythe at rest (Verger and a player holding the Verger's scythe, both facings): the blade points toward the target, not back over the head. Check the flip at swing start/end does not look like a pop; if it does, tell me.

- Boss breather without text (RT 9mt): Verger finishes a string set and rests ~4 s. Check: he sinks to a knee and heaves, you hear a heavy wheeze, then a sharp inhale about half a second before he attacks again; no "CATCHING BREATH" text. Co-op: the client sees/hears the same. Listen to `boss_wheeze` / `boss_inhale` (synthesised, may need tuning).
- Captions gone: guard pips under the boss bar (Visor etc.), gold bar flash when OPEN; Elder Gaunt body glows blue while its horde shield is up (host and client); Great Bell shows a ring on the ground for its toll; eel deck has no SHIELDED/GROUNDED text.

- Mind Weaver rebalance (RT 9mr): Testing Ground > BOSS The Mind Weaver. Check: (1) volleys come noticeably less often, (2) the hall is bigger (27 x 22) and the walls/doors/props/lighting look right (new map rows: also walk in through the power doors in a real run), (3) she is 2/3 of her old size: bullets hit her whole body, threads start in her raised hands, the string/heart strands and the charge glow sit on her hands, puppet strings still reach the ceiling, the loom (9 lines) spans the hall. Co-op: the client sees the same size and hands.

- Elder Gaunt combo markers (RT 9n0): fight the Elder up close. Check: a pale disc round it appears just before each claw (small) and a big one before the 4th blow's slam (phase 3); being inside the disc when it goes bright = hit, standing outside = safe, diving through = safe. The Elder pauses ~0.2 s before a combo starts. Co-op: the client sees the same discs and a second player standing in one is hit too.

## 2026-12-11 human bosses circle (Visor, Spool, Scrap King, Verger; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2/4 human bosses).
- Stand next to one: in his openings he should drift sideways round you (not freeze), in the breather he backs off 4 tiles, he never does the same move three times, and if you stand still ~4 s the next move is a lunge/ranged one. Does the drifting make melee hits feel unfair or the boss look jittery?
- Human boss guard: start a melee swing next to a boss while he is on his feet; sometimes he raises the parry pose and your blow rings off (spark, your arm jumps, short lockout). Shoot him outside his openings: he raises the same pose when a round is swatted. Does it read, and is 40 % / every 5-8 s too much? HP is -15 % on all four.
- Spool's new combos (Barb combo, Swing and slam, Wire flurry in phase 2): do the strings read, are the gaps parryable?
- Scrap King: Ground pound (ring, hurts the mid band), Scrap throw (lane), phase 2 Hammer spin (path lane + travelling disc, no flying hammer sprite yet). Co-op: with 2 players the King gets Raider adds and the Verger a husk every ~8 s (max 3 per extra player). Do the adds distract without swamping?
- Visor in co-op (2 players): he chases one of you for 10-15 s and then the other. If the one he is NOT chasing shoots him: puff of smoke, he is behind the shooter, a pale disc, then the neck snap (500 damage, down/bleed-out rules, 5 s on the ground). A dive should dodge it. Solo he must behave as before.
- King's Hammer spin: a sledgehammer sprite should spin along the path lane and the one in his hands should disappear until it is back (check it on a joined client too). Visor: shooting OR hitting him with the player he is not hunting brings the snap. Verger/King adds should go for the player the boss is NOT chasing.
- Quest board (2026-12-11): the Bonfire Village board should look like a board on legs (not a pole). Read it: 3 notes. Take all 3 and finish them: the board stays bare until the next in-game day, then shows 3 new notes. Carrying 3 jobs, taking a 4th (board, trader, stalker) says "You already carry 3 jobs."

- [2026-12-11] Tiers 4 and 5 at 300x300 (Tier4Spread.cs / Tier5Spread.cs; renders only, never run in Unity). Check: load time and ground memory; arrival from Tier 3 at (60,299) / (240,299) and from Tier 5 at (150,0); the walk from the south gate to the compound; the Barrier siege on the moved arc (Tier4Story, Testing Ground "Barrier defense"), watchtower guns, steps; the town's streets (city pass) between the far-apart clusters; Deep Caverns, Camp Shelter, Secret Lab Beta entrances; Tier 5: Blast Shack to the Underground Labyrinth (Grinder), Dry Dock tunnels, slipway hatch to the Lattice Foundry (Mind Weaver), broadcast van to Secret Lab Gamma (Specimen rematch), the pit's ramps; the 23 new camps being claimed by squads; cluster seams. Co-op: deterministic build (hash check in the harness), nothing new synced.

- [2026-12-12] Tiers 6 and 7 at 300x300 (Tier6Spread.cs; ReactorCore authored at 100x100 x3; renders only, never run in Unity). Check: load time and ground memory; arrival from Tier 5 at (225,299); the walk to the Garrison Barricade; the Bell Tower and the Choir fight on the moved tower; GarrisonRaid at the moved compound; the Subway, Cathedral and Morgue hatches; the crater and The Wound (Heart of the Wound still triggers); the west dead land (too empty?); Reactor Core: walk gate yard -> hall -> turbine hall -> Last Gate, Control Room clear -> Gate story, the new rooms' roofs.
- Not run in Unity. Not done: pt-BR lines for the 18 new landmark descriptions.
- [2026-12-12] Board/stalker jobs now go to the player who talked (Radiant.Take(j, x.P), QuestSystem.AcceptQuest(id, who)); the 3-job cap counts that player's jobs; Radiant.Expire keeps a taken job while ANY player still carries it. Co-op: a joined player takes a board job, the host's board does not free it. Harness green, not run in Unity; quest progress for remote players is unchanged (not checked).
## 2026-12-12 shadows step 3: ground-only shadows (never run in Unity; harness green, but Light2DRig is Unity-only)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 lighting).
- The map bands now sit on a new sorting layer `Ground` (TagManager, first in the list) and every shadow caster shadows only that layer (`Light2DRig.GroundOnly`, private URP field `m_ApplyToSortingLayers` by reflection). Lighting Medium/High at night, lit from below or the side: a tree/crate/person must NOT darken its own sprite any more; shadows still fall on the ground. Console: `[LIGHTS]`/Reset note must not say "Ground layer/field missing" (then it fell back to the old all-layer shadows).
- Side effect: things drawn on Default (blood, decals, props, other people) are no longer darkened by another object's shadow. Say if that looks wrong. If the whole map goes unlit/black, revert: remove `bsr.sortingLayerName` in TacticalGridView and the `GroundOnly` call.
- Co-op: casters are built locally from positions each machine already has; no wire change.

- [2026-12-12] Scrap King's ground-pound ring and spinning hammer no longer hurt through walls (line of sight from him needed; the scrap-throw lane already stopped at walls). Check in the King arena: stand behind a wall inside the ring's reach, you are safe; in the open you are hit as before. Harness green, not run in Unity.

- [2026-12-12] No more hits through walls (line of sight needed, host-side): Elder Gaunt scream, shriek, slam disc and claw disc (new `Hazard.Sight`, Hazards.Tick), and the Boss.cs Quake and Howl (Verger/King slam ring). Check: stand behind a pillar/wall inside the reach of each; you are safe, in the open you are hit as before. Singer rings and Ferryman flare already had it. Not covered: Grinder, Specimen, Elder mortars (they land at places, not from his body). Harness green, not run in Unity; no new harness check (needs a walled grid).

## Secret Lab Gamma v2 (2026-12-12, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Gamma).
- 84 x 56 E (ArtSource/plans/secret_lab_gamma_v2.py). Walk: Security Office badge (north arm) -> labs (Sample Prep fuse) -> Generator Hall switch (south arm) -> power door on the Middle Arm -> Archive notebook (keypad code) -> Records Passage keypad opens to the North Arm -> Signal Room (Specimen).
- Check: Specimen wakes only past the Archive door (12-tile radius from the Signal Room centre); the Blink box (25 x 17) has no furniture it can land in; one lamp group (Atrium) is the only light; both washrooms have single stalls; badge, power and keypad doors change for a client after the host's action; zone is now IsDungeon (Mutant only): lairs in Security Office, Specimen Holding, Cooling Plant, Lab 3. Perception DC 18 entry from the Antenna Grid still works. Dry Dock was already rebuilt (Dry Dock Tunnels v2 above).

## 2026-12-12 Array Commander (Tier 5 boss, ArrayCommander.cs; harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Array Commander); the clock-hits-zero decision is the code default, see the 12-19 review entry.
- Testing Ground > BOSS The Array Commander (or walk into the Control Bunker on the Tier 5 map: 14 tiles wakes him, a two-line talk first). Check: (1) the shield: rounds are swatted and his health does not drop while his guards live (blue pulsing bar, caption "SHIELD: KILL HIS GUARDS"); (2) kill every guard: Tolik "bursts in" (radio lines, a hit-stop, he drops staggered for 9 s, hit him); (3) at 66 % and 33 % the next wave and the shield again (6 guards +2 per wave, +3 per extra player); (4) the BROADCAST clock under the bar, 3:00 from the first frame; (5) his blows: white Strike, red Overhead, Gravity sphere (a violet disc that appears under you, stops tracking, then drifts toward the nearest player: dive or walk out), Shockwave (ring round him, 4.6 tiles). Are the numbers fair (70000 HP, damage mults are guesses)?
- Co-op: a joined client should see the shield bar colour, the clock and the sphere/ring hazards; with two players the waves are bigger.
- When the clock hits 0 (OnPeak, pending Yan's answer on the decision card): "THE SONG PEAKS", every enemy on the map is alerted, an extra sphere every 6 s; the fight goes on. Alternatives on the card: hard fail, or no consequence.
- Placeholders: the shield uses the Preacher's pixelfx shell (preach_shell); Tolik is only radio lines (no sprite); reward is a "Broadcast Key" item (no riot-shield item). NOT built: the console / thermite / Pavel burn-or-fade ending, the quiet after the song dies.

## Tier 5 story chain: mission "array" (2026-12-14, Tier5Story.cs; harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5).
- Start: finish the Tier 4 Summit. Osei's radio (line depends on core_kept / destroyed / sold), Pavel's line; Tolik's choice at the Barrier (E, only before leaving). Objective: North Rim (Quarry Basin north edge).
- North Rim: T5RimScene plays (8 s, camera up the road to the dishes). Then Bosch at Captain's Row (E within 9 tiles): do the job (go to Drydock Tunnels > Sluice Chamber, a log line, back to Bosch) / pay 2500 Ru / take (4 hostile Wanderers). Charges = a mission step, no item.
- Road: Obelisk squads appear at Lower Switchback, Second Bend, Upper Switchback (only when nobody is within 26 tiles); Drainage Ditch sets lev_ditch; quiet vs loud decided within 12 tiles of Upper Switchback (loud: Deacon Hesk + guard fight). Bunker Apron: T5ApronScene.
- Hangar Door (E, side wall west of the bunker): 5 s ember disc, 600 damage radius 3; then the wall opens. Hangar: Obelisk guards + Grey Heavy (heavy gun; gravity grenade: pull disc then a 300 fold; walk out at sprint). Kill all: step 7. E near the Hangar: crippled-Obelisk mercy talk.
- Control Hall: the Array Commander wakes only from step 7, within 7 tiles of Control Hall (the old 14-tile wake from the Bunker is gone). After he breaks: E at Console. With core_kept: 10 s countermeasure that fails; then E again = thermite (T5SilenceScene). Leave via the Apron: T5QuietScene, mutants hold 60 s, gravity choice (E at the Apron repeats the talk), Ru +3000, tier5_done.
- Check: the bunker geometry (walled 20x11, wall between Hangar and Hall with a gap, four low consoles in the hall: is the fight space big enough?), the new switchback road (only about 25 tiles long), the boss fight inside a real room, Hangar Door tiles look right when broken.
- Co-op: the blown door is a new trailing byte in the snapshot (NetBits, before the key mask): WIRE FORMAT CHANGED, host and client must be on the same build. Scenes are Cine ids 2-5. A client E at the door/console/Bosch works (host-side).
- NOT built (stand-ins): Hale's crate and the helmets, the main door's machine gun (a log line; front wall is solid), Bosch's Locker, a true Hold E for the countermeasure (timer), the Grey Heavy's art, a "those" faction for the Commander, converted Obelisk -> Husks, mutants turning to face north, the gravity device as an item, the T5HallScene/TackleScene (ArrayCommander has its own), Brother Teodor's name (a plain husk). Numbers are guesses.

## Tier 6 story chain: mission "ward" (2026-12-14, Tier6Story.cs + MarshalBoss.cs; harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6).
- Start: finish Tier 5 (`tier5_done`). Osei radios; E at the Sub-Station House: Hale's drawer talk (believe / open the drawer), then objective Ward Bridge. Check that Tier 3's own House talk does not steal the E press.
- City: radio at the Clock Tower if you gave the gravity device to the Liberators / destroyed it. Ward Bridge (inside the Siege Ward's centre-south gate, 300x300 map): T6BridgeScene, a Garrison squad with Sergeant Oles; kill the rest and he surrenders (E on him: free / shoot / take along).
- Ward Gate (front of the ward block): the Mortar Pit throws a telegraphed 250 disc at you within 24 tiles. Admissions Hall (a room of the ward block): T6MarshalScene, then Marshal Varga (duel: Thrust, Butt stroke, Flurry; Bayonet lunge in the last third). 66 %: three or more riflemen; grenade discs every 10 s. At the break E: execute or spare.
- Gallery Door (Armoury Compound, east side) -> T6PortalScene, then the three answers. A / B: E at the door again = 8 s barricade with a pounding line hazard, then Rask / Tamsin. C: white-fade scene in place, then the reveal by radio. Records Cage husk line in the Morgue.
- Co-op: a client sees the four scenes, the Marshal as a mirror boss, the grenade / mortar / pounding hazards. Talk choices belong to whoever pressed E.
- Stand-ins / NOT built: no `ward_sublevel` or `the_between` zone (Portal Room = an Armoury Compound room, the Between is a fade in place), Ambulance Gate is only a landmark, Oles has no dog tag, the Marshal's marksman rifle and Gallery key, Tamsin/Varga sprites, Rask behind glass at the Sub-Station, pt-BR lines. Spared Varga vanishes from the map. Check the ward's landmark spots (Ward Gate, Admissions Hall, Gallery Door, Portal Room) are sensible in the 300x300 render, and the Marshal's room is big enough (it is one ward-block room).

## Tier 7 story chain: mission "descent" (2026-12-14, Tier7Story.cs + CalmVoiceBoss.cs; harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 7). Ending is a stand-in.
- Start: finish Tier 6 (`tier6_done`). Siege Ward: new landmarks Service Door and Freight Lift Top near the north road (check they are on open ground in the 300x300 render). A Garrison squad holds the yard unless the Marshal was spared. E at the Service Door: Yarka (Hale's crate gives a gas hood per player with `hale_trusted`).
- Lift: E on Freight Lift Top; every living player must be in the cage (8 tiles). `T7LiftScene`, Lev/Osei radio, then the party appears at Freight Lift Bottom on the Reactor Core map. Check the map change is smooth (fade, no camera freeze) and the lift is one way.
- Cooling Tunnels: telegraphed acid discs near the Tunnels and the Airlock; hood = no damage. Airlock wire: E within 4 tiles cuts it (`wire_cut`); walking within 2.5 tiles trips it (alarm squad + Gas Bend vents). Check the new landmarks (Freight Lift Bottom, Airlock, Gas Bend) sit in reachable spots.
- Race: 2 Obelisk squads + 1-3 robed squads start at the Fuel Rod Gallery and are sent to The Last Gate with `RtAi.GoTo` every 0.5 s; check they actually walk there (HumanTurn may override) and that race_won / race_lost trigger sensibly.
- Gate: scene and talk start once no hostile racer is within 16 tiles. LISTEN: nobody fires for 11 s (any shot, melee swing included, breaks it and he fights). FIGHT: The Calm Voice duel (machete stand-in, grey robe, numbers guesses), E at the break finishes him.
- Crates scene at the Containment Hall, then the STAND-IN at the Coolant Sump: radio lines, `tier7_ending_pending`, "TO BE CONTINUED". No Mind, no ending, mission stays open.
- Co-op: four new Cine scenes (ids after Tier 6's), the Calm Voice is a mirror boss, gas rides the Hazards block. Talk choices belong to whoever pressed E; the lift and the listening need ALL players.
- Stand-ins / NOT built: see STORY_STATUS.md "Tier 7" (Mind, reactor_bottom, unique blade, wire prop, Yarka sprite, Lev in the cage, pt-BR lines).

## 2026-12-14 Preacher fairness + co-op, Elder Gaunt enraged tint (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Preacher).
- [ ] Preacher pulse is a round purple floor disc (9 tiles, `psy` tint) that fills during his 1.4 s tell, goes bright 0.3 s, hurts only inside the circle (old square corners are safe now), a dive goes through it. Co-op: a client sees the same disc.
- [ ] Preacher shield: a pale disc round him fills for the 15 s the shell is up and flashes when it drops.
- [ ] Preacher dead: the Psi-Core goes to the living player nearest his body (was always the host); one core in total, Miro's keep/destroy/sell still removes it from everyone.
- [ ] Elder Gaunt in phase 3: a client now sees the red-ish enraged tint too (pose code bit 8, no new bytes).

## 2026-12-14 Visor strings, Marshal and Array Commander suits (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Visor; Tier 5/6 suits).
- [ ] Visor: Stitch (4 fast cuts), Cross-cut (second cut comes late), Slip and stab (phase 2, red thrust last): are the strings readable and parryable? Too fast to parry on the 0.22 s gaps?
- [ ] Marshal Varga and the Array Commander now draw as their own sprites (cap + greatcoat; grey man, violet veins). Check they read at game size and the faction look still fits.
- [ ] Execute either one: the suit (and weapon) are on the corpse, and the suit can be worn (Marshal: spared = no coat).
- [ ] (2026-12-14, later) Marshal fights as "Marshal Varga" (moustache); his corpse drops Marshal's Duster (no moustache) that you can wear; the Array Commander's Fanatics wear the pale violet Array Suit and he wears Array Plate. Co-op client: does the Marshal show the right look?

## 2026-12-14 Marshal gunslinger, dynamite, Array tackle 3 s, cover x5 (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Marshal; Array 3 s tackle in Tier 5; cover x5 in Tier 1 look/fights; Orderly line SUPERSEDED by the remake).
- [ ] Marshal: after a string he walks to cover, draws the revolver, an aim line tracks you then he fires (1 round, 2 in phase 2); does he really stand behind cover and can you flush him out? Too frequent (11 s / 7 s)? Does he walk through you / get stuck on the way?
- [ ] Marshal dynamite: three fuse discs round you (150 each): readable, fair?
- [ ] Array Commander: down only 3 s after Tolik's tackle: enough to hurt him, or too little?
- [ ] COVER HP x5: light cover now takes 15 hits, boulders 50, concrete 30. Does firing at enemy cover feel too slow now? (Explosions on hard cover scaled too.)
- [ ] ORDERLY (hazard kit, RT 9n5): Saw cone, Chop disc, Grab and Lash lanes, Saw Rush string in phase 2. Do the floor markers line up with the animation hit frames? Is 257,600 HP now too low (he is always hittable)? Stalker Catch unchanged.

## 2026-12-14 Marshal revolver and dynamite pictures (files only, never seen in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Marshal).
- [ ] Once the Marshal code uses them: is the long single-action revolver a good size in the hand (k 4.5), grip in the glove, tracers from the muzzle, hammer turning on its hinge? Co-op client sees the same gun?
- [ ] Dynamite stick: readable at game size next to the fuse discs?

## 2026-12-14 Ferryman rework: dark deck, lantern light, water zones, dive (never run in Unity)
> **Sorted 2026-12-22:** RETIRED (Ferryman boss rework).
- [ ] Testing Ground > BOSS Ferryman. Console first. Does the car deck go dark when he wakes (placed lights out) and is it too black with the flashlight off / on? The lantern should be the main light (green, brighter in phase 2). Does `Lighting: Low` (old overlay) still look sane? After the kill the deck should relight.
- [ ] RISE (new move): two teal zones (phase 2: three) rise in 2 s, stay 9 s, ebb 2.5 s. Do they read as water (ripple glints)? Do they slow you without hurting, and is the lee of a wreck dry (grey blobs show only inside a zone)? Is 12 tiles wide too much of the deck?
- [ ] DIVE (new move): he fades out, only the lantern bobs across the water toward you (9 tiles/s), a pale disc under you tracks you then locks, he surfaces there: knockdown + open x2 for 2.4 s. Is the tell long enough (1.3 s sink + 1.7 s travel)? Do bullets while he is under do 15 % (SubScale)? With no water up a Dive raises water instead: acceptable or confusing?
- [ ] There are NO dive/emerge strips (only empty base canvases in ArtSource/mutants_anim/bosses_v3/ferryman): the sprite just fades. Does that look cheap? Real clips would cost Pixel Lab generations (ask first).
- [ ] Co-op (two PCs): client sees the zones, the disc, the dark deck, the lantern-only moment (submerged flag rides the boss block Extra). Not tried over a real connection.
- Previews (composites, not captures): `Tools/render/ferry_ingame_preview.py` (harness `ferryfight`), `Tools/render/orderly_ingame_preview.py` (harness `orderlyhaz`).
- [ ] MARSHAL GUNSLINGER (RT 9n6): leaning-back stance with the revolver, quickdraw, fan the hammer (cone marker, six rounds swept, glove slaps the hammer). Does the lean read? Do the six rounds match the bright cone? VargaRevolver sprite + hammer part in hand, dynamite stick drawn in each fuse circle (scale?).
- [ ] (2026-12-14) Varga revolver is now the sharper 132x58 picture: in the hand, grip in the glove, muzzle flash at the barrel end, hammer cut turning cleanly on the shot and while fanning; does it look washed out or thin next to other guns?
- [ ] (2026-12-14) Marshal fanning: the free hand now rakes across the revolver's hammer. Does it read as fanning at game speed, aiming left, up and down? Co-op client sees the same hand?

## 2026-12-14 Animated doors + door sync in co-op (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look; co-op in section 9).
- [ ] Open a plain door (walk into it): a 6-frame swing plays over the tile (about 0.5 s) and you can walk through from frame 0. Crisp pixels, no wrong colours, no pop at the end?
- [ ] Other doors move to fit: wood/metal/gothic/gate/cell swing (squash toward the right hinge); blast, badge, keypad, steam, lab and glass doors slide sideways into the wall; roller and power doors roll up. Does each read right? Blast and power doors have a taller frame than the others, check them first.
- [ ] Broken / blown doors do NOT animate (instant, as before). Closing runs the strip backwards (nothing closes doors yet, so only a lock reset would show it).
- [ ] Walls that fade out behind you: the swing overlay does not fade with them for 0.5 s (known).
- [ ] Co-op (two PCs, host and client on the SAME build: the snapshot layout changed, a door block was added before the Tier 5 byte): host opens a door, the client sees it open and plays the swing; the client's own collision matches. Clients now also see doors the host blew or locked/unlocked. Late joiners do not get doors opened before they joined (only the last 1.5 s ride the snapshot).

## 2026-12-14 Animated containers: lids, locker doors, drawers + door state for late joiners (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look; co-op in section 9).
- [ ] Loot a stash footlocker / chest (lid rises, 6 frames, ends on the existing open sprite) and a keypad safe (door swings). Loot arrives at once, the strip is only the overlay.
- [ ] Furnished-building containers now show OPEN after you search them (new `TerrainTile.Opened`; open picture is drawn from the closed sprite's own pixels, no new colours): lockers (middle door swings), cabinet and nightstand (a drawer slides out 4 px), wardrobe / medcabinet / kitchen sink and counter (two doors fold to the sides), fridge (door swings), crate / footlocker / ice chest (lid lifts). Do they read? Is the dark interior colour right (it is the darkest non-outline colour inside the opened part)?
- [ ] Back views (lockers/cabinet `_fn`, side views) and the other containers (boxstack, shelves, counters...) do NOT animate or change look; they only vanish from the loot list as before. Say which you want next.
- [ ] REWORKED 2026-12-14 after Yan ("pixels cut off instead of opened"): open states now have a rim, a shaded dark interior (fixed palette `DoorAnim.D0-D2`, the only non-sprite colours), a shelf line in tall pieces, doors seen edge-on with a lit edge and shadow, lids with a lit underside, drawers with a dark cavity and lit top edge; strips taper and light the free edge. Do they read as opened now? Previews are rendered by the REAL `DoorAnim` code (`Tools/render/container_preview.py`, not a Unity capture): `/mnt/project-files/containers/container_open_strips_v2.png` (before: `..._v1_before.png`).
- [ ] Co-op: client sees the open state and plays the same strip (container opens ride the door log: type byte bit 0x80, look = the closed look). Not tried over a real connection.
- [ ] Late joiner: the host now also sends the last state of every door/container tile of the map (2 per snapshot, in turn, Seq 0), the client applies only what differs, with no animation. Join after opening doors/lockers: do they show open after a few seconds? Limit: a map rebuilt from scratch on the host loses its list when the session restarts (ResetHost).
- Snapshot layout is unchanged since the door build (same block, 2 more entries max: ~58 bytes more worst case); host and client on the same build as before.

## Menu black ground (2026-12-15)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Smoke).
- [ ] Main menu: the ground under the village shows (not black), and the backdrop still turns to dusk/night with the campfire lighting its pool (this night now comes from the CPU overlay in the menu only; in game the 2D lights do it). Console: any red?
- [ ] In game (Medium/High lighting) nothing changed: ground lit as before. The scene's own Global Light 2D now targets all sorting layers (Light2DRig `_sceneFixed`). If the menu is still black, send the Console + a screenshot of the Hierarchy's Light 2D object.

- **Orderly fight idle fix (2026-12-15, harness green, not run in Unity):**  Harness: Pounce lane round-trips the hazard snapshot and carries it in. Yan's video showed the Orderly walking slowly while he shot from 10+ tiles; only the Drip (a heal) was in range. Now `Pursues` (jogs when you are >5 tiles away), new phase 1+2 `Pounce` (lane lunge, 4-14 tiles, reuses the synced `orush` hazard), Drip cooldown 25 s. Check: kiting at range now gets pounced, he closes in, area attacks keep coming.

- **Boss hit shape moved up half a tile (2026-12-15, harness green, not run in Unity):** creature bosses (Elder, Choir, Ferryman, Specimen, Grinder, Orderly, Mother Hollow...) are now hit on the body you see, crown to feet. Test: F6 boxes should hug the sprite (bottom edge on its feet), shoot head, edge and legs of each boss, tracers should end on the crosshair. If a boss still misses high or low, send an F6 + F12 (FrameDebug "hit feet vs drawn feet" line) screenshot.
## 2026-12-15 audit part 2 (not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Preacher radio line).
- Preacher: Osei's "core on his back" radio line plays once per fight, not on every pulse.
## Boss audit fixes (2026-12-15, harness green, not run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED in part: Elder mortar line (old moves). Scrap King hammer-in-air shots kept in Tier 2.
- [ ] Pallid Elder phase 2-3: Acid Mortar, Mortar Volley and Light and Lane now fire when you are 3 tiles away (they needed 4 and he rests at 3 after a Den Rush).
- [ ] Scrap King: shoot him while the hammer is in the air (Hammer spin): rounds land instead of sparking off.
- Probe: `dotnet /tmp/test.dll bossaudit [boss] [seconds]`; findings in `plans/BOSS_FIGHT_AUDIT_2026-12-15.md`.

- **Mind Weaver finished (2026-12-15, harness green, not run in Unity):** (1) Hitbox: her hit shape sat half a tile too low (she is a Mutant, so the creature-boss ground-line fix never reached her); her ground line is now her tile middle, profile regenerated (crown 5.7 tiles). Test: Testing Ground > Weaver, F6 boxes hug the sprite, shoot tail, chest, crown, arms; if it still misses send F6 + F12. (2) HP is 1/3 lower (143,066). (3) Phase 3: lashes, fans, sweeps and the pull cord stop at an uncut web strand; cut a lane and it becomes her firing line (cradle and loom are NOT tied to the web). (4) Death: after the 3 s hang her strands snap with bursts, camera holds, she fades over 3 s, then 1000 Ru each and "Weaver's Cache" (tier 5 stash) where she hung, weaver_done set. Co-op: dying flag rides the snapshot (client fades on its own clock); the cache is host-world like the Choir's. Check the fade looks right and the cache tile is reachable.
- [2026-12-15] Scrap King own attack poses (harness-verified only, never run in Unity): Ground pound = hammer high overhead then driven down; Scrap throw = hammer scooped low behind the hip then heaved out; Hammer spin = held out and spun like the Verger's whirl, then it leaves his hands. Check the strike frame lands as the ring / lane / disc goes bright (`HeldPoseMath.Style.King`, poses 3-5). Co-op: a client's King should raise the same pose (rides the boss block Extra, `KingHammer.NetExtra/FromNet`).

## 2026-12-15 Boss remake step 1: bullet kit + boss frame (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (shared with Elder/Specimen remake items; co-op bullets in section 9).
- Nothing to see yet: no boss uses it and there is no bullet view. Test with the pilot boss.
- [ ] Unity compile: new `BulletKit.cs`, `BossFrame.cs`; `NetWorld` snapshot has a new block after the hazards (co-op: host and client on the same build).
- [ ] With the pilot: bullets stop at walls, doors and cover; the pulse breaks crates, then tables, then cabinets; a hop shows its tell before the boss moves.
- [ ] Co-op with the pilot: a client sees the same bullets in the same places (one-way latency behind), bullets that hit vanish on both screens, a friend who joins mid-fight sees the same broken cover.

## 2026-12-15 The grown Specimen, remade as the pilot boss (RT 9my; harness green, NEVER run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Specimen).
Testing Ground > BOSS the Specimen (Secret Lab Gamma's Signal Room). Console first (red = compile), then:
- [ ] It never walks: it hangs on its spot and only HOPS between four anchors (it flickers, then lands). Bullets come out of its body, not its feet.
- [ ] The sprite is the tell: eyes shut = winding up, the release frame = the bullets leave (laser clip for the beam, "orbs" clip for most, "mind" for the rest).
- [ ] The look: bullets are flesh-red (the brain's strips tinted), spores are the code-drawn rosettes (swell and flash before they burst). Is it readable against the Gamma floor? Tell me what looks wrong.
- [ ] Its own moves: SPOREFALL (lobbed spores that stop and sit, then burst into shards), CLOSING WALLS (a wall of orbs sweeping across the room with two gaps; cover is a pocket), the eye's WEEPING (arcing tears every third eye shot). Fair? too slow / too fast?
- [ ] The eye on its cord: charges (its clip glows), fires a fan from ITS spot, tears, and in the last quarter a beam. Shoot it off: the cord goes slack and the eye stops; the brain goes on.
- [ ] Always hittable: shoot the brain the whole fight, the hit shape follows its drawn outline (F6 boxes), crown to base. Cracks at 75/50/25 % (eyes shut, then the cover pulse breaks crates, tables, cabinets).
- [ ] The boss bar shows (name + I/II/III/IIII); at the end it hangs, plays its death clip (2.2 s), then the loot: Ru, "Specimen Tissue", the cache.
- [ ] Co-op (host + a friend): the friend sees the brain (mirror), the same bullets in the same places, the eye and its cord, and the hop flicker.
- Preview from game code, not Unity: `maps/renders/boss_specimen/specimen_pilot.gif` (`Tools/render/specimen_clip.py`).
- Cut from the old fight on purpose: Pulse, Pull, Blink (now the hop), Mind-Lash, the eye's floor beam, the exposed windows. Ask if you want any back as a bullet pattern.
## 2026-12-15 Weapon stats in the pack, slot-to-slot drag, revolver fanning (harness green, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 pack; Tier 6 Marshal revolver).
- [ ] Hover a gun in the case: a stats line under the type (damage, rpm, reload, reach, spread, kick). Hover an equipped weapon slot: same line under the sight info.
- [ ] Drag MAIN onto SECOND / MELEE and back: they trade places (an empty slot just takes it), nothing goes through the bag. The melee slot refuses a gun (log line).
- [ ] Varga's Frontier Revolver (boss's): hip-fire fires about 3x as fast (450 rpm); aimed stays 150; stats line says "fans the hammer". The Halden Service Revolver (double action) does not fan.
- Co-op: slot swaps and fanning are per-player state like equip; fire rate is in the shared `Rt.PlayerTick` path (`Gunplay.HipRate`), so remote input fans too. A joined friend's weapon is still not synced beyond its optic (existing gap).
- Harness: `Gunplay.HipRate` revolver, `Gunplay.Stats`, `Player.SwapSlots` (empty, refused, full trade, pack untouched).

## 2026-12-15 armor vs boss damage (thread "Fix armor not reducing boss damage")
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8; section 9).
- Marshal dynamite (Hazards default Hit = BrainBoss.Hurt, anomaly DR only) now uses Hazards.HurtPhys (Phys-DR). Co-op: Rt.Input carries worn armor + Phys/Anom DR (Net.EncodeInput/OnInput) so the host body of a friend wears their armor (it had none: a joined player took full damage from everything). Harness: "Co-op armor" checks. NOT run in Unity.

## 2026-12-15 Pallid Elder remake on the boss frame (Testing Ground > BOSS Pallid Elder, or the Secret Cave's Mutant Den; harness green, NEVER run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 Pallid Elder).
- [ ] Console first: red errors from MotherHollow / BulletKit / CombatFxView (AcidSprite, PoolSprite, ElderGlows) / UnitSprites.Flipped.
- [ ] The den now has six crates (plan secret_cave_v2.py; the boulders stay). Does the arena look right with them? Delete and rebuild the map if the old cave is cached in a save (old saves are ignored anyway).
- [ ] He is rooted: he never walks, only hops (walk clip, flicker) between four spots. Does he turn to you only when a volley begins (never mid-jet)? Does the hit outline flip with the drawing?
- [ ] Tells: head down (beam clip) = spit / dribble / HOSE; head thrown up (howl clip) = SLICK, drool, retch, downpour, the howl, the crack. Do the clips line up with the release (bullets leave from the mouth)?
- [ ] The HOSE: a jet of acid bolts sweeping across you; cover stops it; one gap. Fair? Too fast (bolts 5.4 tiles/s, sweep 55 degrees in 1.5 s)?
- [ ] The SLICK: arcing blobs with a ring where each lands (1.4 s), a splash, then a 7 s pool that burns (55 a tick) and eats the crates under it (3.6 s). Readable? Does the pool sprite sit right on the floor? Does cover vanish too fast with the crack pulses?
- [ ] The DEN ANSWERS: the howl marks a lane from a burrow mouth (west / south / east of the den) and Prowlers charge down it; in the last quarter the CROSSFIRE: three lanes converge, then three fans leave the burrows (the mouths glow). Do the mouths line up with the tunnels in the real map?
- [ ] Difficulty vs the brain (harness bot: Elder 25/21/37/44 % threatened a phase, brain 16/33/43/36 %; hits 1/4/18/21 a phase). Gentle enough for the first boss? His HP (30800) is unchanged and he is now always hittable: is the fight too short?
- [ ] HUD bar shows "PALLID ELDER"; splash "TOO TALL TO BE HUNTED"; dark den: only his maw glows (CombatFxView.Hazards).
- [ ] Co-op (two machines): the client sees the same bullets, pools, lanes, his facing and hops; the Prowlers are mirrored mutants; cover wears the same.

- Helmets (2026-12-15): tier 5 steel helmet head DR 40->50%, tier 5 exo helmet 60->70%; armor tooltip (HudView.Case.cs) and examine line (Examine.cs) now show head DR + deflect (HeadGear.Label). Co-op: head gear follows the friend armor index sent in the Input packet. Not run in Unity.

- Roll Out (2026-12-15/16, unlocks at Professional, no perk): dive, then Space again in the last 0.3 s of the fall -> a 0.3 s roll along the dive instead of prone (15 stamina, first 0.15 s untouchable, no firing for its 0.3 s; gun and hands are children of the body and spin with it - check they look right mid-spin on every gun class). Too early / no stamina / below Professional = normal prone. Check: does 0.3 s feel forgiving, does the roll pose (flat spin, squashed) read on EVERY armor (it is a transform of the unit sprite, no per-armor art), is 0.15 s of i-frames enough to matter, a boss knockdown still floors you, co-op: a friend's roll shows on your screen (snapshot RollLeft).
## Calm Voice arena, step 1 (RT 9na, 2026-12-15): room, floor guns, horde calls (never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 7 Calm Voice).
- [ ] Console first: red errors from CalmArena / Emplacement (floor guns) / ZoneLayoutRecipes.ReactorCore.
- [ ] The Reactor Core's Last Gate is now a laboratory south of the Turbine Hall (render: project files story/calm_arena_render_v1.png): a plain 45x30-tile room with the Giant Door opening in the top wall and a dead-end corridor on each side (the left one higher and longer, the right one lower and shorter, as in the sketch; v2 2026-12-16 after Yan: v1 "doesn't follow my drawing"), the way in is a corridor along the bottom with a stub into the bottom wall (v3, Yan 12-16). Walk it from the Freight Lift: is the way in (the long east passage) clear and do the tiles look indoor (concrete, no trees)? Does the old Gate talk still start at the passage?
- [ ] E at "Gun West" / "Gun East" (corridor mouths): you stand still with a belt-fed LMG, no tower lift, walls still stop your rounds; E again leaves. Does the prompt show? (Guns exist on the whole map, fight or not.)
- [ ] Fight the Calm Voice: after 15 s and then every 45 s, "Grates grind open", mutants (Blind Maws, Pallid/Veil/Dread Prowlers) run out of both caves at you. Alone he steps back (untouchable, 25 s) while they come; with 2+ players he keeps fighting. Horde = 3 a player a cave (alone 6, four players 24). Too many/few? Can one gunner hold a corridor?
- [ ] Co-op (two machines): a friend's E at a gun mans it (never worked for joined players on the Barrier either: fixed the same way); the friend sees the horde and the withdrawn boss; their gun fire is the host's.
- [ ] Known gaps: the gunner holds a plain LMG (no tripod sprite), the client's own HUD ammo does not show the belt, hordes are not saved mid-fight, the Giant Door / corruption / giant (steps 3-4) and the duel rework (step 2) are not built.

## Scrap King jump slam (2026-12-16, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 King).
- [ ] Testing Ground > BOSS The Scrap King: "Jump slam" (about 1 in 7 moves, 14 s cooldown). A disc grows on you, follows you, LOCKS 1.0 s before it goes bright; he leaps 0.7 s before landing, beside it. Is 1.0 s of warning enough to dodge, and does the leap read (Boss.AirOf arc, no shadow scaling yet)?
- [ ] Phase 1: one slam. Below 50%: one slam per standing player, nearest first, 1.3 s apart, each disc on a different player. With two machines, does the client see the discs and him jumping?
- [ ] Disc radius 2.5 and damage (x1.3 hammer blow, knockdown) are guesses; he lands on a free tile beside the disc centre (can he land inside walls or look like he teleports?).
- [ ] Jump slam landing (2026-12-16, Yan: "a little puff of dust + a little screen shake + sound effect"): new strip px_king_slam (pixelfx impacts/ground-slam, rust palette, 18 frames, ArtSource/fx/export_strips.py), camshake 0.28 on every player's own screen, bucket_slam + hit_hard. Is the puff small enough/readable, is the shake too much with the hit-stop? Does the hammer follow the jump (raised in the air, chop on landing; Tools/render/king_slam.py shows the poses)?

## Visor line dash (2026-12-16, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Visor).
- [ ] Testing Ground > BOSS The Visor: "Line dash" (3-10 tiles away, 9 s cooldown, red). A thin line grows from him toward you and widens to 0.5 tile (Yan: half the first width); it follows you until 0.8 s before it goes bright, then he dashes down it and stabs (Parry.Unparryable, dive passes through). Is 0.8 s of lock enough to sidestep, does the dash look like a rush (Rt.Glide) and does the thrust pose (3) sell it?

## Verger "Reaper's Zig" (2026-12-16, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 4 Verger).
- [ ] Testing Ground > BOSS The Verger: "Reaper's Zig" (3-10 tiles away, 12 s cooldown, three red hits). Three thin lines laid out as a Z at once (forward at you, back across at 110 degrees, forward again), the first tracks you until 0.8 s before it goes bright, then the whole path locks; he dashes down each leg 0.6 s apart. Is the path readable (not a wall of lines), is 0.6 s between legs a fair rhythm to the sidestep, do the legs stop at walls and look right near them? The star version is NOT built (maybe for phase 2 if the Z reads well).

- **Spool "Beyblade" (2026-12-16, RT 9ne, never run in Unity):** Testing Ground > Spool. He spins on the spot and the bat leaves his hands and orbits him like a hammer throw (CombatFxView draws it on the bright "spin" disc, 1.3 tiles out, 2 turns a second; Unity-only, the harness preview cannot show it), a 2.3-tile disc on him hurts every 0.6 s (phase 2: 2.8 tiles, same 5-swing string), and he drifts toward you a tile every 0.45 s. Check: the spin reads, the disc matches the bat's reach, the drift is fair, co-op (disc shows on a client, bat spin from his swing state). Check the orbit's bat angle (blade should point outward) and its front/behind sorting. Tune: KingHammer.SpinR/SpinR2/SpinDrift/OrbitR/OrbitDps, the move's Hits/Gap in Boss.cs.

## Orderly finale remade on the boss frame, WALKING (2026-12-16, RT 9na, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Orderly; the finale is replaced by the hive when the swarm run is accepted).
- [ ] Testing Ground > BOSS Orderly (theatre entry), or the real morgue: reach the Autopsy Theatre. The stalker is replaced by the frame Orderly where it stood. He must WALK at you between moves (walk clip; run clip from the second crack at 50 %), stop in range, and stand still while a move winds up (sprite = tell). Check: does he get stuck on the tables / crates? does his hitbox sit on the drawn body while he walks? flips when he turns (art faces left)?
- [ ] His moves: slash fan, CROSS-CUT (two sheets of red slashes crossing on you, a gap in each), BLOOD DRAW (lobbed blood, red pools, they make you bleed and eat cover), RAIL SAW (white lane marked, he rushes down it, slashes fly off both sides), blood rain, curtain, spiral, DRIP (he mends 6 %, three times, unless you hurt him 3 % meanwhile). Slashes are STAND-IN code-drawn red bars, pools red discs (CombatFxView, Unity-only): say if they read.
- [ ] The IV bag on his back is still a weak point (x2.5): shoot it open, he bleeds and stops mending. Lamp rail comes down at 50 % (LightMap.Snuff): needs the real theatre landmark.
- [ ] Co-op: second player sees him walk (frame flag bit 64 + enemy position), the same slashes/pools, and the right HP bar (bodies with more than 65535 HP are now sent as a fraction; the Specimen benefits too).
- Old Boss.cs Orderly moves (Saw, Chop, Grab, Tube Lash, Drip, Pounce, Saw Rush) are still in OrderlyBoss.cs but unreachable now (only the stalker's Catch is used); delete after Yan's OK on the remake.
## Ferryman and Choir as ordinary mutants (2026-12-16, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 Ferryman lurker, Tier 2 Choir mutant).
Real game sprites, both made from the retired bosses' own Pixel Lab clips (no new credits): Ferryman `mutant_hd_ferryman.png` + `ferryman_lurk` (`ArtSource/ferryman_lurk_build.py`: idle, bite, hurt, death cut at the water line), Choir `mutant_hd_choir.png`, `choir_walk`, `choir_grab` (the boss grasp), `choir_sing` (the boss note, while it sings), `choir_death` (`ArtSource/choir_build.py`). Previews `ArtSource/mutants_anim/lurker_choir/*_preview.gif`. Are they too big next to the Prowler (84 / 96 px bodies)? No new effects: the tell is the old white glint, the song ring is the human caller's radio icon.
- [ ] Ferryman (Lurker.cs): find one in the Fishing Village lake (south of the Headman's House, a pair) or at the Reed Blind (marsh ones, weak), the Flooded Bunker (Comms Room, Command Room), the Pumping Basement Sump, the Water Works tanks on the Dried Lake (two, Tier 3), the Dry Dock valve chambers. Under water only the lantern shows and lights the water at night. Does it read, and is it findable?
- [ ] Shoot it under water: the round hits the lantern (deflect spark), it comes up blind for 3 s (stand pose, legs under the ripple) and takes damage like anything else. Melee or a grenade under water is undone and counts the same.
- [ ] Stand on the shore next to it: a glint (0.8 s), it rises, bites, and if it lands you are shoved 2 tiles toward the deep water and knocked down 0.6 s; it sinks and swims 3-5 tiles off, comes again after 3.5 s. Fair? Does the shove put you IN the water (walk speed there)? It never steps on land (can it get stuck in a cove: greedy swimming).
- [ ] Choir (ChoirSong.cs): Valley Mine (Miners' Rest, Tool Drift), Crusher Pit (Ram Hall), Maintenance Tunnels (Substation), Siege Catacombs (Ossuary), Chapel Crypt (Sacristy, weak). When it notices you it stands and sings 4 s, the radio ring over it filling; finished = unaware mutants within 20 tiles head for you. Kill it or break line of sight and it stops. Slow walk (1.8 tiles/s), one grab (the boss grasp, contact at 0.93 s). While it sings, every mouth on it opens (the boss note clip). Does the ring read as a song, not a radio?
- [ ] Co-op: a joined friend sees the lantern / the rise / blind and the Choir's ring (they ride the snapshot's pose slot; the harness checks the round trip). The placed morgue Wards now reach a client too (they were in no table before).
- [ ] Tier 1 note: walk up to the Headman's House: one log line, "lights on the water" (pt-BR line added).
- [ ] Known gaps: no death strips (the stand picture darkens), no Ferryman walk (it swims as the lantern), the Stranded Ferry has no water (no Ferryman there), the Tier 3 lake shore is dry (the Water Works tanks instead), Siege Catacombs (T6) and the Dry Dock (T5) get the Tier 2-3 strength.

## Ground growth (2026-12-16, GroundGrowth.cs; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Specimen, grown floor).
- [ ] Secret Lab Gamma: the Signal Room (and a little of the corridors round it) is grown over with flesh: patchy organic edge, mounds, pustules, tendrils, no tile squares. Renders only so far (`Tools/render/render.sh secret_lab_gamma`). Check: colour/brightness under the lab lighting, props and doors still readable on top, no stutter on entering (the layer is built once in `WorldArt.Begin`), co-op client sees the same pattern (nothing is sent; it is a pure function of the map).
- [ ] Always on in Gamma for now (not tied to the brain's escape) so a client needs no extra flag; story-gating needs one bit in the snapshot.
- [ ] Ground growth v2 (2026-12-16): more detail (fibres, veins that pulse, bubbles that swell, a thick underside lip, wrinkled mounds) and a 3-frame loop (0.45 s a frame, `WorldArt.StepGrowth` called from `TacticalGridView` before `UploadBands`). Check in Gamma's Signal Room: it visibly moves without flicker, no hitch every 0.45 s (look for a `[PERF] ground band upload` line), shadows and props are not overwritten by the animation, the carpet still looks right after the sun re-bake. Co-op: cosmetic only, each peer runs its own clock.
- [ ] Ground growth v3 (2026-12-16): the loop is now 8 frames at 0.15 s (was 3 at 0.45 s: "abrupt"), and the flesh creeps up plain walls (`GroundGrowth.WallPx`, `WorldArt.GrownWall`; each wall tile in reach gets its own 8-picture sprite strip, swapped in `TacticalGridView.AnimateFires` so walls pulse with the floor). Check in Gamma: walls still read as walls (top stays bare, doors/windows untouched), no hitch on entering the room (strips are built when the cells are first placed), memory fine. If the loop is still jerky, raise `Frames`.

## Ferryman / Choir hitboxes (2026-12-16, RT 9nl; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 Ferryman, Tier 2 Choir).
- [ ] Ferryman under water: only shots on the lantern hit (it surfaces blind); shots where its body would be pass through. F6 shows the lantern outline only.
- [ ] Ferryman bite: it swims to the water level with you, 1-2 tiles to the side, faces you, and its jaws reach about 1.7 tiles in front of it; standing behind it or two tiles above/below is safe. While biting, its lunge (head out in front) is hittable.
- [ ] Co-op: a client sees the Ferryman face the same way as the host (pose code bit 4).
- [ ] Choir: the grab starts from 2 tiles away (its arms), and the arms are part of its hit outline while it grabs.
- Render: `maps/renders/lurker_choir_hitboxes.png`.

## Mutant attack hitboxes per frame (2026-12-16, RT 9nm; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 mutants).
- [ ] While a mutant plays an attack clip it is hit on the outline of the picture drawn right now: a leaping Prowler / Ward Wretch / Ward Crawler is hit in the air (the ground under it is empty), a lunging head is hit out in front. F6 shows it frame by frame.
- [ ] When the clip ends it is the standing outline again. Not changed: walking/running (the walk union), a charge, the Gaunts' combo clips (ElderClips; still the old union).
- [ ] Co-op: a client's mirror uses the same frame (the clip and its age ride the snapshot already).
- Render: `maps/renders/mutant_hitboxes_attacks.png` (blue = the outline used for that frame).
- [ ] Ground growth rollout, first pass (2026-12-17; renders only): Hospital Morgue (blood), Flooded Bunker (moss), Maintenance Tunnels (rust). Whole-map profiles (`Rooms == null`) use `Reach`/`Bias` to stay in bands at wall feet. Awaiting Yan's verdict on the renders before more zones; decals are still flesh-shaped (off for blood/rust).

## Continuous floors (2026-12-16, RT 9nn, `WorldArt.Floors.cs`; renders only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look, dungeons).
- [ ] Lab lino, lab concrete, flagstone, kitchen tile, planks, grating, steel plate and the Pixel Lab cave floor/rock read as one surface: no repeat every 4 tiles, no seam on every tile (renders `maps/renders/floors_1..4.png`).
- [ ] The ground growth (flesh/rust) still draws on top of the new floors (Secret Lab Gamma).
- [ ] Two built floors meeting (a lab room and a corridor) meet on a slightly ragged line; a grate keeps its straight frame.
- [ ] Load time of a lab map: harness ground bake went ~40 -> ~80 ms on Secret Lab Alpha (other maps about the same). Watch the Console `[PERF]` line on load.
- [ ] Co-op: host and client floors look the same (same map seed; harness checks two bakes are identical when the atlas is packed).
- [ ] Ground growth, sparse mode (2026-12-17; render only): Hospital Morgue gets blood pools only round a half of its body bags, gurneys and existing blood marks (`Profile.WallFeet=false`, `Pick`). Check it reads natural and costs nothing noticeable.

## Testing Ground black screen + dive shadow (2026-12-16, RT 9no; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 landing; the black-screen part is covered by the automatic check: every arena loads).
- [ ] Testing Ground: run a fight on a map with ground growth (Specimen grown in Lab Gamma, the Orderly in the morgue, Maintenance Tunnels), then another fight (the Array Commander, the Ferryman...): the new map shows (it was a black screen: the next map's ground bake threw).
- [ ] Every Testing Ground entry once: the map shows, you stand on the floor near the boss. The harness put all 24 entries through 20 s of the fight each with no error (dev command `dotnet /tmp/test.dll only TgAudit`; area renders: `TGAUDIT=all Tools/render/render.sh`).
- [ ] Dive (V): the blob shadow stays flat on the ground under you through the crouch, the roll and the landing (it turned with the body before).

## One prop palette (2026-12-16, RT 9np; atlas repacked, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look).
- [ ] Props across the game look like one set: the Pixel Lab settled-place furniture (beds, bar, stoves, stalls) without its speckle, the code-drawn props a little less saturated (`maps/renders/props_palette_48.png`, the approved look).
- [ ] Nothing else changed: walls, floors, units, the UI (only prop pixels differ in the new atlas; the layout is identical).
- [ ] Coloured details that must stay readable still are: screens, warning lights, the lever knobs (red / yellow / blue), the red fuel barrel and toolbox, blood on the morgue props.

## Orderly fixes after Yan's Unity test (2026-12-17, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Orderly).
- [ ] Slashes are now code-drawn crescents (CombatFxView.SlashSprite), not red bars. Do they read as blade strokes?
- [ ] He no longer teleports: Rt.Glide let a frame boss snap after 2.5 tiles (the rail saw is up to 11) and his run (3.3 t/s) outran the slide (1.8*1.15) so the lag built up and then snapped. Now frame bosses slide up to 30 tiles, the rail saw is a dash of up to 14 t/s, and his steps follow `BossFrame.SpeedOf` (walk 3.0, run 4.2 from the 50 % crack).
- [ ] Shadow: a boss's shadow is now as wide as its drawing (TacticalGridView.UnitShadow, bosses only: BossFrame / BossArt.Drawn), flatter. Check the Orderly and another creature boss.
- [ ] The Autopsy Theatre is 31 x 27 (was 19 x 21), map 188 wide. The Morgue's theatre props come from ArtSource/plans/AutopsyTheatre.plan (33 x 29, regenerated; any layout saved in the plan editor from the old 21 x 23 plan is lost).

## Boss bullets as pixelfx skins (2026-12-17, never run in Unity; co-op = view only, the bullet events already carry Look/Kind)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 effects; Orderly bolts changed again 12-17 direction B).
- [ ] Orderly slash = `px_ord_reap` (scythe-reap, blood), crescent bulging the way it flies (rotation = travel angle + 90). Right size / direction / does it read?
- [ ] Pallid Elder blob, bolts and the lob in flight = `px_elder_blob` (acid fireball) rotated along the path; landing still the old puddle sprite.
- [ ] Brain and the grown Specimen (flesh tint): held orbs `px_brain_orb`, thrown/aimed `px_brain_shot`, bolts `px_brain_bolt`, shards `px_brain_disc` (Specimen shards keep the old red bit). Sizes use ppu 64/40/40/64 and `b.Radius/0.3` - tune if too big or small.
- Old code-drawn sprites remain as fallback if a strip is missing. Unused still: SporeSprite, PoolSprite.

## Pixel Lab trees (2026-12-16, RT 9nq; atlas repacked, never run in Unity)
> **Sorted 2026-12-22:** SUPERSEDED by "Code-drawn leafy trees" (the dead tree stays).
- [ ] The leafy tree and the dead tree are the Pixel Lab birches and dead tree Yan picked, ten variants each: about 3 in 10 full size, 7 in 10 mini (`maps/renders/trees_pl_variants.png`).
- [ ] A mini tree still blocks and fades like a tree (the tile and the fade are unchanged; only the picture is smaller). Check you are not stopped by an invisible trunk next to a small one.
- [ ] Units standing behind a full-size tree still fade it; shadows under the trees look right in daylight.
- [ ] The pines and bushes are still the old drawings (not picked).

## 2026-12-17 Boss "1 damage" bug (CombatRules.PhysicalDamage)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8).
- Cause: a boss in breather/stalk/phase change has Boss.DamageScale 0, but the 1-damage floor turned raw 0 into 1 per hit. Now 0 in = 0 out.
- Superseded by Yan (2026-12-17: "just remove those windows"): breather and Verger phase-2 cutscene no longer block damage (Boss.DamageScale); stalkers (not yet in the fight) still take 0.
- Unity: hit a human boss during his breather / Verger phase change: normal damage lands, no stray 1s.
- Also check whether any other 1-damage case remains (armour, parry window, guard); if so, send the log line.
- Orderly fx direction B (Yan picked, 2026-12-17, never run in Unity): blood bolts use ord_slash frames 1-2 (red blade sliver, rotated ang+21, scale capped 1.3) instead of the reap crescent. Check it points the way it flies and reads as blood. CombatFxView.cs DrawBullets.
- Orderly rescale + slide fix (2026-12-17, Yan approved; never run in Unity): drawn at 0.6 (was 0.85; BossArt.Scales), his hit profiles regenerated for 0.6 (only the boss:orderly blocks of HitProfiles.cs; other stale ones left), blood bolt skin at 38 px a tile (scale cap 0.8), walk/run frame now driven by distance walked (OrderlyFrame.Sprite, strides 1.6/2.4 tiles are guesses). Check: size next to the Elder/Gaunt, feet don't skate walking up/down, hits land on the smaller body, rake reach and the theatre still feel right.

## Weathered code-drawn props (2026-12-17, RT 9ns; atlas repacked, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look).
- [ ] The code-drawn props (crates, desks, cabinets, lockers, consoles, lab gear, vehicles, the watchtower...) look muted and dirty like the Pixel Lab furniture (`maps/renders/props_weathered.png`, `props_weathered_ingame.png`).
- [ ] Screens and warning lights still glow; the red barrels and toolboxes are a dark rusty red, not pink.
- [ ] Trees, bushes, rocks: unchanged.

## Code-drawn leafy trees (2026-12-17, RT 9nt; atlas repacked, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look).
- [ ] The leafy tree ("tree") is now 12 code-drawn variants (birch, broad, aspen; green, olive, yellow, rust) with leaves of single dots (`maps/renders/trees_code_dots.png`). The dead tree stays the Pixel Lab one; pines and bushes are the old drawings.
- [ ] A tree still blocks its tile and fades when you walk behind it; its ground shadow sits under the trunk.
- [ ] Does the colour sit with the ground, or should the leaves be more muted? Too dense?

## Wider flashlight (2026-12-17, RT 9nu; never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 flashlight).
- [ ] At night / in a dungeon the flashlight beam is 50 % wider (about 104 degrees instead of 69), both the light drawn and what counts as seen.
- Orderly swarm PROTOTYPE (2026-12-17, Testing Ground > "PROTOTYPE The Orderly swarm", never run in Unity; plan /mnt project files orderly_remake/ORDERLY_SWARM_PLAN.md): Swarm.cs (up to 320 simulated bug sprites, host-only bites, flame cone, per-player fuel 100 at 12/s), CombatFxView.DrawSwarm (baked px_orderly_bug strip, wing smears, only bugs within 16x11 tiles of you), px_flame_stream (recoloured Elder stream), NetWorld swarm block. Check: [PERF] line with the swarm full, whether the bugs read as Orderlies, wing flutter, flame look (the stream starts at the tile you stand on, not your exact position), fuel runs out (no HUD bar yet), a second player burns too and sees the same swarm, bites hurt. Unity import: px_orderly_bug.png and px_flame_stream.png need the usual Fx strip import (read/write, point filter).
- Orderly swarm step 2 (2026-12-17, never run in Unity): the REAL breakaway Orderlies. MutantDatabase.Wards["Orderly"] (Hp 900, 280 dmg, berserk, Tier 6, little-Gaunt size 2 tiles), art baked free by ArtSource/make_orderly_bug.py (mutant_hd_orderly.png + anim/orderly_walk.bytes, faces right, no attack strip, no hit silhouette: it uses the default body). Swarm.Breakaway makes PerPlayer (3) of them per living player out of a bug 7-16 tiles from you, every 2 s, and replaces dead ones. Check: they chase and bite, normal guns kill them, the client sees them (normal enemy mirror), the sprite is the right size and faces the way it walks, the hit box feels right without a silhouette.
- Swarm fixes (2026-12-17, never run in Unity): bugs no longer rotate (side-on art flips by sideways motion with hysteresis, leans up to 15 deg), wing smears over the back flap (0.28 x 0.03-0.16 tile), real Orderlies re-baked at 1.5 tiles wide (was 2). Check the flip does not flicker and the wing smear reads as flutter.
- Swarm wings (2026-12-17, never run in Unity): the wing is now one thin translucent blade behind each bug that swings +-40 deg (was a pale ellipse that read as a balloon). Check it reads as flutter.
- Swarm wings v3 (2026-12-17, never run in Unity): no separate wing object any more; the wings are cut out of the sprite (make_orderly_bug.py: dark mass on his back, rotated +-16 deg, alternating each walk frame) in both strips. The movement is subtle (dark on dark). Check if it reads; the strips must be re-imported.
- Orderly walk sped up (2026-12-17, never run in Unity): the bugs advance the walk strip at about 18 fps (was 11); the real Orderlies get orderly_run.bytes (same frames) so an aggroed one plays them at 0.08 s a frame (12.5 fps, was 8). Check the feet against their speed.
- Morgue Torch (2026-12-17, never run in Unity): the flamethrower is a real weapon item (WeaponDatabase MorgueTorch, shotgun class, Tier 5, Gunplay rows copied from the Bayou Pump, Dense k 5.75, grips guessed from the picture), equipped on the FIRST player only in the swarm prototype (TestingGround.OrderlySwarm); the others keep their guns. Check the held pose (glove on the pistol grip, support hand on the barrel, muzzle at the nozzle with Tools/render/held_hires_check.py), that it fires the flame (Swarm.PlayerTick takes the trigger) and not shells, and that reload does nothing odd. The flame still starts at your tile, not the muzzle.
- Swarm polish (2026-12-17, never run in Unity): the flame jet starts ~0.95 tile out along the aim (view: PxAimed, 'flame_stream'; the origin tile is still the player's, so up to half a tile off), the flame burns the real Orderlies (160 dmg every 0.2 s in the cone, Swarm.Scorch, kill credit to player 1), a fuel bar over the carrier (world-space, synced as carrier index + fuel in the swarm block, 89 bytes max), sounds swarm_buzz (every 0.55 s, louder with the bugs near you) and flame_burst (every 0.1 s while firing), made by ArtSource/audio/sfx_bosses.py (procedural, free). New wavs need the normal Unity import. Check the buzz isn't annoying/too loud with 300 bugs.
- Orderly swarm run (RT 9nd, never run in Unity): Testing Ground > Orderly corridor starts at the Landing; walk east through the power door (x>=107): swarm wakes and chases from behind and the flanks, infinite. Control room (x142-151, y6-13, off the chase corridor) hands you the Morgue Torch. Then east hall, Crematorium Hall, Body Store, south hall, hive door (x153, y30-32): when every player is inside the Theatre the door becomes a plain wall, the swarm stops and the old Orderly finale starts. Check: the corridors are big enough, swarm pressure feels like a push, nothing stuck behind walls, the torch is not missed, co-op (second player sees the same swarm and the shut door).
- Morgue torch desk + hive door (RT 9nd cont., never run in Unity): the Crematorium Desk (red toolbox by the desk, control room x142-151 y6-13) gives the flamethrower to the nearest player; the hive door (x153 y30-32) wears the dead power-door art, nags until the torch is taken, relights green, then swings shut for good when everyone is in the Theatre. Check: door looks right, closing swing plays on both screens, nobody can slip past unarmed.
- The hive (RT 9nd cont. 6, never run in Unity): after the hive door shuts, five amber egg-sac hatcheries on the Theatre's north wall hatch Orderlies; burn them with the torch (each death refuels +30), shoot them (PhysDR 0.4) or both; all five dead ends the fight. Check: the sac art reads, sprite pivot/size on the wall, hit boxes (bullets hit the sac?), Orderly count/pacing with 1 and 2 players, fuel enough, the Testing Ground "Orderly theatre" entry.
- Swarm fixes after Yan's run (RT 9nd cont. 8, never run in Unity): the flame is a particle jet (CombatFxView.DrawJet: shoots out, slows, bends with the aim, fades to smoke when you release); the run swarm is 520 bugs fanning across the corridor; bugs behind walls are not drawn; a knife in hand fires as a knife. Check the jet's length vs the damage reach (6 tiles), the bug count/perf in the Editor (every bug in view does a line-of-sight check), and the look of the puffs (square pixels, tinted).
- Roach swarm (RT 9nd cont. 10, never run in Unity): the swarm is top-down mutated cockroaches turning to face their heading (px_roach.png). Check the size (0.8 tile), readability on the dark floor, that the scuttle speed matches the movement, the burn tint, and that the 520-bug count is still fine on performance.

- 2026-12-18 hive + molotov (RT 9nd cont. 11): (1) torch burns a hatchery in the hive (it did nothing before the Quiet fix), ~10 s; guns do nothing to it. (2) Hatchery positions: 3 north, 2 south, resin both walls, sacs not stuck in props. (3) Fuel caches at corridor / Crematorium Hall / south hall: reachable, fuel +60, molotovs. (4) Molotov: T cycles to it, arc ring orange, pool 4 tiles wide, burns enemies and bugs, flame puffs read OK, client sees the pool. (5) Hatch pace feels like 1/3 s -> 1/s, not unfair at 2+ players.
- 2026-12-18 hound, first slice (never run in Unity): Testing Ground > Mutants tab > HOUND rows: Take one of the 16 forms. Check: (1) it stands beside you, the still and walk/run/bite strips are sharp (not blurred), the feet sit on the ground, it faces where it walks / its foe; (2) it follows when you walk and sprint (it is faster than your sprint), (3) spawn a Blind Maw "Aware of you": the hound runs it down and bites (the damage on the jaws' snap), (4) it bites a target dummy too, (5) enemies sometimes go for it; downed, it limps off and is back ~60 s later; (6) save, load: it comes back; travel to another zone: it arrives beside you; (7) co-op: each player's hound, the client sees it walk (no bite animation on the client); (8) size next to you (3-4 tiles long - Yan picked that size); your own shots can hit it.
- 2026-12-18 squad wheel + ping (never run in Unity): hold Z (~0.2 s) -> three boxes round the middle of the screen; move the mouse toward one and let go: ATTACK ON SIGHT (the hound and your hired partner go for any hostile they see, also Testing Ground dummies), DEFEND ONLY (default: only what is fighting you, or what hurt the hound), IGNORE COMBAT. A tap of Z still rests out of combat. Middle mouse: a yellow ring + chevron where you point for 3 s; on an enemy it is red and rides the enemy, and your hound/partner focus it even on Ignore; pinging the ground again drops the focus. Check: the wheel's look and readability (pt-BR too), the ping mark's size/colour on dark ground, the click sound, a client's ping shows for the host and back, the hound's leash is now 60 tiles.

## Quick slots 1-6 (2026-12-18, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 quick slots).
- [ ] Pack (I): a QUICK SLOTS row of six cells under the equipped slots (the pack is a little taller). Drag a consumable onto a cell to put it on that key; right-click a cell to go back to automatic.
- [ ] Keys 1-6 use the slot (5 and 6 default to the first two grenade kinds, molotov included). The RE4 HUD diamond shows 1-4 plus 5 and 6 in the upper corners: do they look right and not overlap?
- [ ] Picks are saved with the character. Co-op: the key press rides the Input packet (`Rt.Input.Quick`), so joined players use their own slots; harness `QuickSlotChecks`. Not tried over a real connection.

## Pallid Elder, co-op + cover pass (2026-12-18, Yan approved the designer review)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 Elder, co-op 9).
- Den has 7 boulders now (3 new: (49,21), (59,21), (54,25)): acid never eats them. Does the HOSE still have cover late in the fight?
- Co-op: HP +60 % and brood cap +1 per extra living player (counted at fight start / each howl); moves rotate between players; he swivels to the nearest player between moves. Test with 2 players on a real connection: is the extra HP fair, does the swivel read, do hose/slick feel fair when it targets the far player?

## 2026-12-18 Specimen grown: designer-review changes (RT 9nf; harness only, never run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 brain and Tier 5 Specimen).
- While the eye lives the brain takes 40 % of every blow (CoopScale.DamageTakenMult x SpecimenGrown.Guard): shoot the eye first. Check it reads clearly; there is only a log line, no bar marker yet.
- Wind-ups per move: laser 1.4 s, curtain 1.15 s, closing ring 0.9 s, the rest 0.62 s. The brain's sprite holds its last wind-up frame until the release; check the held frame looks like a tell, not a freeze.
- HP +60 % per extra living player (fixed when the fight starts, on top of CoopScale's damage-taken scaling, as the Elder); the eye shoots at a player other than the one the brain is on; moves rotate between players.
- IT REMEMBERS YOU: in Lab Alpha (vat fight) each player is sampled twice a second; the bigger habit (next to cover, or >9 tiles from the vat; needs 40 % of >= 20 samples) sets a story flag. Cover habit: the cover pulse wears 6 instead of 3 here. Range habit: the brain hops to the anchor nearest you. Play Lab Alpha hugging a crate, then Gamma, and check the log line and the faster cover loss. Flags only set when the vat fight ends, so old saves have no habit.
- Co-op: the pulse event now carries its wear on the wire (+1 byte per pulse); enemy HP for big bosses is sent as a fraction of their real max.

## 2026-12-18 Boss co-op health (RT 9ng; harness only)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 9).
- Yan: no boss damage scaling per extra player; every boss gets +60 % health per extra LIVING player. Done in one place, CoopScale.HpMultFor (applied as damage taken, so the bar, phases and drip-heal fractions work and it follows a player dying or joining mid-fight). The Elder and Specimen no longer scale their own HP. Check a 2-player fight: boss should take about 1.6x the blows of solo; mutants still +25 %.

## 2026-12-19 Boss review fixes (RT 9nh; harness green except the 3 old hound failures; nothing run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Array; Tier 3 eel; Tier 4 Preacher; Tier 5 Weaver). Elder Gaunt shriek/lunge/ground-wave lines SUPERSEDED by 12-21.
Yan: "apply everything" to the game-designer review. All co-op synced through the host snapshot.
- **Array Commander:** with <= 2 guards left a 10 s clock starts, then Tolik tackles anyway (60 s hard cap per shield). After the song peaks, a Fanatic comes in through a door about every 8 s (BossTrickle, cap 3 + 3 per extra player, works solo). Boss bar caption shows "GUARDS n" (bits 8-13 of the boss word; the seconds field is 8 bits now, max 180). Check: does the 10 s feel fair, do the trickle Fanatics pile up too fast?
- **Elder Gaunt (after 40 %):** shriek every ~8 s at a target farther than 5 tiles; LUNGE along a pale marked lane (1.1 s warning, locks 0.45 s before, 180 dmg, dive through it) at a target 6-15 tiles away, every ~11 s, the Elder lands 1.2 tiles short of where the lane ends; every telegraphed slam also sends a 7-tile ground wave (90 dmg) at the nearest player. All Hazards (pale), so clients see them. The lunge is a position jump (Rt.Glide slides it): check it does not look like a teleport.
- **Preacher:** Osei says "keep the core whole" when the fight starts and every 40 s while someone has a frag grenade armed. NEW boss bar for him with "CORE: INTACT / CRACKED" (one snapshot byte + his tile). His sprite pulses violet (whole-body tint, there is NO separate core sprite yet); cracked = red stutter; a blast plays a crack sound + log line. Check the bar shows up for a joined friend and the tint lands on the right unit.
- **Mind Weaver:** cuttable threads (web, snare, pull, cord) get a cyan halo; one-time log hint to cut them with a blade; a shot that crosses a grey sticky leftover cuts it (only those; web/heart/snare still need a blade). NOT done: HP from a timed run (143,067 stays; no bot can fight her yet) and "tie cradle and loom to the web" (unclear what was meant; ask Yan).
- **Deck eel:** the head is a spring-damper now (strikes overshoot and settle, ripple swells with head speed; the run, pin and death stay exact); every slam splashes (pixelfx "splash") and stops the frame 0.05 s on top of the existing shake; a shield nobody grounds drops after 25 s (the eel tears a pole off, as a pin would); a hit on the resting eel counts 30 % (was 25 %). Any player's parry already counted (EelArena feeds every player's press), no change needed. Check the overshoot does not poke the head through poles or look rubbery.

## 2026-12-19 overnight batch (RT 9ni; harness only, nothing run in Unity; details in project files overnight/CHANGES_2026-12-19.md)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Hound bite co-op, Tier 7 Calm Voice giant, Tier 4 Visor knife throw). Gaunt lines SUPERSEDED.
- **Hound bite on clients:** the host's hound bite now rides the snapshot's pose slot (code 1 + age), the client plays the bite strip from it. Check with two players: the other player's hound visibly bites (before: it only slid and snapped).
- **Squad order saved:** hold-Z order (attack / defend / ignore) is saved with the character and comes back after a load. Check: set Ignore, save, load; the hound still ignores combat. (The "Squad:" log lines still show on the host's log only.)
- **Specimen eye guard caption:** under the Specimen's boss bar "EYE ALIVE: THE BRAIN TAKES 40 %" while the eye lives; gone when the eye bursts. (Needs the bar to be shown on a joined client too; the eye itself is mirrored.)
- **Calm Voice arena, step 3 "the cheap giant":** from the first blow, slowing red patches (ember tint, up to 8) appear on the arena floor, one every 12 s, gone after 70 s. When he reaches phase 2 (40 %), the giant's attacks start coming through the Giant Door every 7 s, in turn: FIST (a 3-tile disc on up to 3 different players at once, 120 dmg), ARM (a 2.4-wide lane from the door to a player, 100), FACE (a 46-degree cone from the door, 80). All Hazards-kit markers, 1.7 s telegraph, no sprite, no camera zoom yet. Check: do the markers read as a giant (or just as hazards), is 7 s too busy next to the horde calls and the duel, does the red patch look like "corruption", co-op: a joined player sees the same markers; the dive clears them.
- **Visor knife throw:** new phase 1+2 move "Knife throw": a thin 16-tile lane from him that locks 0.6 s before it goes bright (never parried, a sidestep beats it), only from 5-16 tiles. Check it reads, the pose (thrust) is acceptable, cooldown 7 s is not spammy.
- pt-BR: about 65 old missing lines translated (quests, raid, faction, zone events, errors) and the new lines above.

## 2026-12-19 Hound follow + friendly fire (HoundChecks pass; full harness not run; not run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 hound and mutants).
- **Keeps up when you sprint:** sprint in a straight line (up/down and left/right): the hound runs (run art) at your pace and stays within a few tiles; no stop-go hops, especially going up/down.
- **Can't hit it:** shoot and swing at your own hound (and another player's): nothing lands. Enemies' shots still hit it.
- **(2026-12-19, 3rd round) Hound trots along:** walk up/down/sideways: it keeps moving ~2 tiles behind you instead of standing, then rushing, then stopping. Stop: it stops beside you.
- **Hound size:** now drawn at 64 px a tile (was 48): about the Veil Prowler's size, smaller than a Dread Prowler (`maps/renders/hound_scale_64.png`).
- **Mutants vs the hound:** a prowler that goes for your hound plays its bite and only hurts it on the bite's contact frame (before: hits with no animation).
- **Mutant vs squad fights:** watch a prowler pack fight raiders on your map: each bite plays its animation before the raider is hurt.
- **Enemies vs your hound / partner:** a mutant next to your hound (and further from you) goes for the hound and keeps at it; humans shoot it with their normal bursts. **Hound path:** walking diagonally or turning, it should move in smooth curves, not straight H/V/diagonal hops.
- **Hound walks freely:** on open ground it walks to you / its target in straight lines (any angle), around walls it still steps by tiles. Walk straight at it: it steps aside. Watch for it getting stuck on cover corners.
- **Mutants walk freely:** prowlers etc. closing in on open ground move in straight lines at any angle (no 8-way hops); round walls they still step by tiles. Watch packs (do they bunch up or stall?), the walk/run animation while moving, and co-op clients.
- **Hound roles:** Testing Ground, spawn prowlers next to a Dread+Dread (it should turn about half the bites with a parry spark, the prowler staggers), a Veil+Veil (misses and sidesteps, also vs raider shots), a Maw+Maw (takes noticeably less, its health climbs when it bites).

## 2026-12-20 Rebuild hitch diagnostics + wall-growth memory (not run in Unity; harness not run)
> **Sorted 2026-12-22:** SUPERSEDED by the 2026-12-22 map-load fix (the 7.5 s freeze was found in TacticalGridView.Rebuild).
- **7.5 s "TacticalGridView.Update" hitch (GC +232, heap 1.6 GB):** the sections in that log (Atmo.* only, no Vision/BakeTick) match the main-menu backdrop path, whose `Rebuild()` was the one rebuild with no `[PERF]` section. Now named: `Rebuild(menu)`, `Rebuild.ground`, `Rebuild.standing`, `Rebuild.roofs`, plus `DrawFriends`, `CombatFxView.Tick`, `BossBeats.Tick`. If it happens again, send the `[PERF] HITCH` line: the biggest of those is the cause.
- **Less garbage per rebuild:** grown wall sprites no longer keep 3 pixel arrays per wall cell in the game (only the render harness does, `WorldArt.KeepGrownPx`). Check: heap in `[PERF] map view rebuilt` lines grows less across New Game / Back to menu / Load cycles, and growth-covered walls still pulse.
- **Bosses vs hound:** Testing Ground, BOSS Gallery Choir / Grinder / Ferryman / Marshal with a hound: when it bites the boss (or stands nearer than you) the telegraphs aim at it; it dodges/parries/tanks them.

## 2026-12-21 Scrap King "Scrap throw" now throws the hammer (harness green; NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 2 King).
- **Scrap throw (4-10 tiles):** the red lane is only the telegraph now. After it goes bright his sledgehammer visibly flies down it (0.8 s, one way, spinning, drawn on the "spin" hazard like the Hammer spin) and hurts on arrival; it used to hit the whole lane instantly. Check: it reads, a sidestep still beats it, the hammer leaves his hands and is back after, the other co-op player sees the same flight.

## 2026-12-21 Testing Ground "Orderly swarm" starts like a real run (NOT run in Unity, harness not run)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Orderly swarm).
- The entry now calls `OrderlyChase`: every player spawns together at the Morgue Landing's east door (104,16), no torch given. Check: walking east through the power door wakes the swarm, the torch comes from the control-room desk (nearest player carries it), the hive door shuts, and Restart/BACK TO RANGE re-enter the same way. Co-op: all players spawn on the same tile (before, only the local one moved on the Chase entry).

## 2026-12-21 Elder Gaunt: ice moves, scream cone and lunge removed (harness green; NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Gaunt).
- Removed (Yan: "don't fit", "teleports around in the last phase"): the scream cone that knocked everyone down, the ranged shriek, the lunge (it moved the Elder to the end of its lane: that was the teleport), boulder shattering, the ice-spike slam effect. Left: claw combos, horde calls at 75/40 % (it points, the wave runs out), enraged hunt, the telegraphed slam + ground wave. Check in Unity: phase 1 is only claws + horde (maybe too empty?), no cones, no jumps past 40 %, the horde-scene scream (Tier3Annex cutscene) still plays.
## 2026-12-21 Horde scene (Tier 3 Annex): wall-hugging mutants can be hit, alarm audio no longer restarts (harness green; NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 Gaunt, Annex horde).
- **Wall huggers:** free walking lets a mutant's middle stand right at a wall's edge; rounds aimed at the wall side of its sprite ran through the wall tile first and were stopped (about a third of rounds at the edge). `Ballistics.Trace` now ignores a wall tile inside 0.5 tile of the body it is about to hit (`InBodyReach`). Host decides hits as before, nothing new to sync. Check: replay the horde return scene and shoot mutants running along the south wall; also shoot a raider hiding behind a wall corner (a round clipping a corner within 0.5 of his middle now gets through; known shortcut).
- **Audio:** the scene set `amb_alarm` every frame while the view set the cave bed every frame, so the loop restarted each frame. `Tier3Annex.AlarmOn` makes the siren the zone ambience (`Sfx.AmbientFor`) while the scene runs. Check: scream, horde and fight have steady audio; after the horde dies the cave bed returns. If it still bugs out after the scream, note what it does (cuts, loops, silence) - the Elder scream also plays from `Gaunt.cs:127` and the pool has 48 voices.

## 2026-12-21 Morgue Torch fires flame anywhere, not shotgun shells (harness green; NOT run in Unity)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 6 Morgue torch).
- Cause: the flame only took the trigger if `Swarm.Fuel` held the player (set by `Swarm.Give`, only the morgue run / old entries). A torch from the Testing Ground armory had no tank, so it fell through to the shotgun ("12g") code. Now the first trigger pull with the torch in hand fills the tank and turns the (bug-less) swarm sim on (`Swarm.EnsureOn`), so cones, burning of every enemy type, fuel use and the snapshot work outside the morgue (Swarm.cs `PlayerTick`).
- Test: Testing Ground armory > Morgue Torch > hold LMB on a dummy/enemy: jet shows, they burn, fuel bar drains, no shells. In co-op the host decides hits; clients see the jet (cones ride the swarm block). Limit: the snapshot carries ONE torch carrier's fuel (existing design), a second torch outside the run burns/draws but only the first shows a fuel bar to clients.

## 2026-12-21 Morgue Records Cage: the Records Safe now looks like a safe (NOT run in Unity, harness not run)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 1 look: safe sprite; Tier 6 Morgue route).
- Yan opened the red-lever shutter and found "nothing": the cage is an optional jackpot room (not the swarm/chase), and its "Records Safe" stash at (43,12) was a dark duffel bag in the far corner. Stash names ending in "Safe" now use the `stash_safe` sprite (`TerrainMap.cs` stash look). Check: the cage shows a safe in the east corner, it opens and pays; other dungeons' "...Safe" stashes now look like safes too. Real route: duty-drawer badge -> boiler wing -> fuse from the Washroom -> boiler switch -> power door east of the Landing (the swarm wakes past it).

## 2026-12-21 pixelfx strips fitted to the game's pixels (NOT run in Unity, harness not run)
> **Sorted 2026-12-22:** KEPT: folded into the new list (section 8 effects).
- `export_strips.py` now ends with `fit_strip`: "hard" strips (sparks, slashes, hits, bolts, acid hose/blob) get alpha cut at 50 % and 24 colours; "soft" ones (smoke, dust, water, rings) get alpha in 4 steps and 64 colours; 11 strips drawn finer than 32 px a tile (elder_slam, prowler_bite, weaver_snap2/hit2/cut, spec_spark, grind_dive/erupt/rocks, ferry_hands/land) are shrunk to the 32 px grid. All 68 strips were re-exported; `CombatFxView.PxPpu` for the shrunk ones is now 32 (same on-screen size as before).
- Test: Testing Ground, fire a few guns (muzzle, hit spark), grenade, Pallid Elder slam and prowler bite, Weaver hit, Grinder erupt, Ferryman land. Look for: effects the same SIZE as before (a shrunk strip drawn half or double size = a PxPpu mistake), hard edges beside the sprites, smoke still reading as smoke, the acid hose cut too hard.
- Not done: the 5 chunky 16 px/tile strips (elder_stream, elder_blob, void_pull, void_escape, preach_wave) keep their big pixels; pixelfx's canvas is fixed per effect so a double-size render needs per-effect geometry edits. Previews: project files pixelfx_fit/.

## 2026-12-21 Grinder: train between holes, eruption outline, body art (never run in Unity; harness green)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 5 Grinder).
- Testing Ground > Grinder: after 2-3 strikes from a hole the worm no longer sinks and pops up elsewhere; its head RUNS the straight track across the room to the next hole (12 tiles/s), the ringed body streams out of the hole behind it, the tail whips through (26 tiles/s) and the head comes up in the new hole. Nothing lies as a wall during the run (the Cross attack still does) and it picks a hole whose track stays 3 tiles clear of every player. Wrong: a hole jump, the body folding/snapping at the new hole, the fight stalling more than ~3 s, moves starting mid-run.
- Burrow (erupt): a RING OUTLINE (plus the faint fill) marks the spot under you, it follows you and locks 0.45 s before it lands, then the worm rears out of the floor there. Wrong: no outline, an outline that keeps moving after it turns bright, the worm popping up somewhere else.
- Body strip redrawn (`ArtSource/grinder_body_test.py export`): 4 tiles tall (was 3.25 and the spikes were clipped to hairlines), rings 2.66 tiles thick with short rusted spikes in the margin. Check: spikes read as spikes, ring body not too thin next to the old look, no seam where the strip repeats.
- Co-op: a client sees the run (holes, head and tail ride the props block as before) and the outline (new hazard kind "erupt", appended to the wire table). Harness round-trips both.
- Not done: the mouth art from other angles (Yan decides), head is still the 4x sprite mouth; a code-drawn full-res maw exists (`maw()` in the same script) if he prefers it.
## 2026-12-21 deck eel: movement matches its attacks (NOT run in Unity; harness green)
> **Sorted 2026-12-22:** KEPT: folded into the new list (Tier 3 eel).
- Fixed: (1) the head sprite hung ~3.6 tiles off the hit spot (anchor was on the spot) - the anchor is now pulled back 1.6 tiles along the head's facing so the head CENTRE sits on the outline, also on the serpentine run and the bite; (2) 2nd/3rd slam of a combo never restarted `Tell.Start`, so the head jumped to the new outline at once instead of winding up (logic fix in `EelDeck.Resolve`, synced to clients through the existing Start field); (3) the strike lagged behind the spring so the head landed after the hit - the strike/lunge is exact now; (4) tail tip reaches 95 % of the lane (was 85 %).
- Test: Testing Ground > BOSS The Drowner. Watch a head slam, a 2-3 slam combo, the serpentine run and a bite: does the head land on the filled outline at the moment it fills? Does the combo's next slam wind up again? Tail tip at the end of its lane? If the head now looks too far in/out, tune `EelHeadBack` in `CombatFxView.EelBody.cs`.

- [ ] 2026-12-22 Map-load freezes: main menu start (no multi-second hitch? check [PERF] lines), New Game -> Tier 1 load shows "LOADING..." black screen briefly, entering a dungeon/other tier shows it too, nothing in the Console red when a map is first asked for (lazy MapLayoutSet), repeated visits to Secret Lab Gamma don't grow memory.

- [ ] 2026-12-22 Light2DRig.Rebucket window rewrite: no IndexOutOfRange in the Console on map switches; shadows from props/walls still appear around you as you walk (Casters.scan time in [PERF] should drop).

- [ ] 2026-12-22 Sliced map load: New Game / entering a tier or dungeon shows LOADING, the Console has no red from RebuildSteps, the map ends up complete (props, roofs, exits, landmarks, player marker), enemies do not move or shoot during the load, ESC to menu mid-load and New Game again works, worst frame in [PERF] HITCH should drop to roughly the ground paint (~1.5 s) with the other parts under 100 ms each.

- [ ] 2026-12-22 AutoCheck tooling (Assets/Scripts/Editor/AutoCheck.cs, Tools/autocheck/run.ps1): run run.ps1 with Unity closed on this clone; report lands in Tools/autocheck/_out/<time>/report.md. Built and run in batch mode only; screenshots are world-only (no HUD).
- [ ] 2026-12-22 (side branch claude/map-load-pool-paint) ground paint on a pool thread: no "can only be called from the main thread" in the Console on any map; hospital_morgue / secret_lab_gamma / boss specimen / boss orderly finish loading; grown walls still animate; an opened locker still shows open after a sun step.

- [ ] 2026-12-22 Map-load freezes, summary for Yan: New Game and each tier / dungeon / boss arena shows LOADING and then plays, no frozen window longer than about a second, enemies do not act during the load, the ground, roofs, grown walls (Gamma, morgue) and opened lockers look right afterwards, a co-op friend loading a map cannot be hurt until done. Not tried over a real connection.
