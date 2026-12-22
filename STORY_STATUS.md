# Story status: what exists in code (rewritten 2026-12-14 from `realtime-proto`, HEAD 300097a3)

**Legend.** *Built* = code exists and is wired into the live loop. *Harness* = a check in `Tools/compile_check/test/Program.cs` covers it (the harness was NOT re-run for this rewrite; it was last reported green at the 2026-12-11 handoff). *Never run in Unity* = true for every row below unless said otherwise (Yan's last story playtest predates all of it). The story text is translated (pt-BR batches A-I in `Assets/Resources/Lang/pt-BR.txt`; Tier 5-7 lines are translated ahead of their code).

## At a glance

| Tier | Story chain | Harness | State |
|-|-|-|-|
| 1 Bonfire Village | built (first morning to the night defence) | `Tier1StoryChecks` (Program.cs:232) | never run in Unity |
| 2 The Road North | built (Taken, King, Bogdan, Runner, Liberators, Exile, Crown, escort) | `Tier2PoiChecks`, `AnnexDoorChecks`, Crown duel dump; ~63 refs to Tier2Jobs/Escort/CrownJob in Program.cs | never run in Unity |
| 3 Safe Haven | built (Lev, Sub-Station, Door Under the Dock, Gaunt, Annex) | `Tier3StoryChecks`, `AnnexQuestChecks`, `GauntChecks` | never run in Unity |
| 4 The Barrier | built (siege, core, Apex, Summit) | `Tier4StoryChecks` (Program.cs:6102) | never run in Unity |
| 5 The Array | built 2026-12-14 (`Tier5Story.cs`, mission `array`, steps 1-10, plus `ArrayCommander.cs`) | `ArrayChecks` (Program.cs:5274) | never run in Unity |
| 6 The Siege Ward | built 2026-12-14 (`Tier6Story.cs`, `MarshalBoss.cs`, mission `ward`) | `Tier6Checks` | never run in Unity |
| 7 The Descent | built up to a stand-in ending 2026-12-14 (`Tier7Story.cs`, `CalmVoiceBoss.cs`, mission `descent`); **the ending is undecided** | `Tier7Checks` | never run in Unity |

## Where the chain stands (corrected 2026-12-22)

Tiers 1-7 each have a story class and a harness check; nothing has been run in Unity. The Summit (`Tier4Story.cs:268`) is followed by the Tier 5 `array` mission, which reads the Tier 4 flags; Tier 5 done starts Tier 6 `ward`, Tier 6 done starts Tier 7 `descent`. The chain ends at a **stand-in**: Tier 7 step 7 (E at the Coolant Sump, "TO BE CONTINUED", `tier7_ending_pending`) because Yan has not decided the ending. The earlier version of this section said the chain stopped after the Summit and that no Tier 5-7 classes existed; that was written before 2026-12-14 and was wrong afterwards. See the per-tier sections below for what is stand-in.

## Tier 5: built 2026-12-14 (Tier5Story.cs, ArrayCommander.cs; harness `ArrayChecks`, never run in Unity)
| Piece | State |
|-|-|
| The Array Commander duel (`ArrayCommander.cs`): shield while his guards live, Tolik's tackle drops it, three waves at 66 % / 33 %, a 3-minute broadcast clock that "peaks" instead of wiping, hazards, execution sets `array_done` and drops the Broadcast Key (`story_broadcast_key`); lair landmark "Control Bunker" in `antenna_grid` | built (commit 300097a3, 2026-12-12), co-op sync and `ArrayChecks` incl. a two-player extra-guards check; Testing Ground entry (`TestingGround.cs:184`); never run in Unity |
| The `array` mission chain (serpentine road of checkpoints, the breach, "before the push") | built 2026-12-14 (`Tier5Story.cs`, commit ba32f33e; stand-ins listed in TO_TEST archive "Tier 5 story chain"); design in `returns/1a_story_T5_part1.md`, `1b_story_T5_part2.md`, `STORY_DIALOGUE.md` "TIER 5 - THE ARRAY" (line ~440) |
| Tolik beside you; Husks released from the array stay "dead inside" | designed (outline) |

## Tier 6: built 2026-12-14 (Tier6Story.cs, MarshalBoss.cs; harness `Tier6Checks`, never run in Unity)
Mission `ward`, steps 1-7 then Done, starts on `tier5_done`. Design `returns/1c_story_T6.md`, flags `1e`; writer's picks taken (all three portal answers, the Marshal can be spared, insider Rask/Tamsin, Hale's drawer a real choice, the Mind's husk in the Morgue's Records Cage).
| Step | State |
|-|-|
| 1 fallback: E at the Sub-Station House, Hale's drawer (`hale_trusted` / `hale_searched`) | built |
| 2 city: gravity echo radio at the Clock Tower | built (a radio line, no Liberator team) |
| 3 bridge: `T6BridgeScene`, a Garrison squad with Sergeant Oles; the last soldier surrenders; free / shoot / escort (`prisoner_*`) | built; "surrender" is IsAggroed off + Hold; no Ambulance Gate gate, no dog tag |
| 4 Ward Gate: the Mortar Pit throws a 250 telegraphed disc at a player in 24 tiles every 14 s | built |
| 5 Marshal: `T6MarshalScene`, then `MarshalBoss` (duel, rifle line at 66 / 33 %, grenade discs, execute or spare at the break) | built; spared Varga is removed from the map (like Spool); unique rifle and sub-level key not built |
| 6 portal: `T6PortalScene`, a three-answer talk (A shoot console `portal_shut`+`rask_caught`, B shoot Rask `rask_dead`, C push through `portal_crossed`), `pavel_rescued` / `pavel_through` | built; the Portal Room is a room of the Armoury Compound (stand-in for the sub-level); [C] is `T6BetweenScene` (white fade in place), no `the_between` zone |
| 7 barricade (A, B): 8 s, a door-side Line hazard every 3 s, then Rask or Tamsin through the door (`tier6_reveal`; Lev's `rask_let_go` / `lev_faced`; Varga's line) -> `tier6_done`, Garrison pass flag | built |
| Records Cage husk (`mind_heard_morgue`) | built (E within 5 of the cage once the mission runs) |
NOT built: Rask behind glass at the Sub-Station after A, T7 reads of these flags (Tier 7 story does not exist), Tamsin and Varga as units, pt-BR lines, Lev's box (`lev_steady`).
Co-op: Cine ids appended after Tier 5's (`t6_bridge`, `t6_marshal`, `t6_portal`, `t6_between`), the Marshal is the last entry of `Boss.Registry`, grenades, mortars and the door pounding are Hazards, talks go through TalkBox; no wire byte of its own. Harness: scene round-trips, registry index, each portal answer's exclusive flag.

## Tier 7: chain built up to the ending, 2026-12-14 (Tier7Story.cs, CalmVoiceBoss.cs; harness `Tier7Checks`, never run in Unity)
Mission `descent`, steps 1-7, starts on `tier6_done`. Design `returns/1d_story_T7.md`, flags `1e`; writer's picks taken. **THE ENDING IS UNDECIDED (Yan): step 7 is a stand-in** (E at the Coolant Sump: radio lines, `tier7_ending_pending`, "TO BE CONTINUED"); the mission never reaches Done, no `tier7_done`, no `mind_done`/`ending_*`.
| Step | State |
|-|-|
| 1 guide: Yarka at the Service Door (Siege Ward), Garrison yard squad unless `marshal_spared`, Hale's crate = a gas-hood item per player with `hale_trusted` | built; Yarka is a talk, no unit |
| 2 lift: E on the lever, every living player within 8 tiles, `T7LiftScene`, Lev/Osei radio, the party drops to `reactor_core` at Freight Lift Bottom | built; Lev is radio only |
| 3 tunnels: telegraphed acid gas discs (hood or toxic-proof armour = immune), the wire at the Airlock: E = `wire_cut`; walking in = `wire_tripped` (alarm squad, Gas Bend vents) | built; wire has no prop, cutting is instant |
| 4 race: 2 Obelisk squads + 1/2/3 robed squads (`portal_shut` / `rask_dead` / `portal_crossed`) walk from the Fuel Rod Gallery to The Last Gate; first there = `race_won` / `race_lost` | built; robes are harmless (Those), only Obelisk are fought |
| 5 gate: `T7GateScene`, talk; LISTEN = every player holds fire 11 s = `calm_voice_listened`, `T7CalmScene`; FIGHT or any shot = `CalmVoiceBoss` duel (`calm_voice_done`) | built; the talk waits until the yard has no hostile racers; no unique blade |
| 6 crates: `T7CratesScene` at the Containment Hall = `crates_seen` | built |
| 7 the bottom | **STAND-IN** |
NOT built: `reactor_bottom`, the Mind and the Stillness, the three holds, the lift going up, Leash Rack, Control Room hold, Lev in the cage, pt-BR lines. Co-op: scene ids appended after Tier 6's, the Calm Voice is the last `Boss.Registry` entry, gas is a Hazard, talks via TalkBox, no wire byte of its own. Harness: scene round-trips, hazard round-trip, registry index, exclusive flag groups G/H/I.

## Tier 1 (Tier1Story.cs, .Pavel.cs, .Defence.cs, Husk.cs, GreyRobes.cs)
| Beat | State |
|-|-|
| First morning, courier's pack, Raider camp (Stas), cut fence, distress loop, Headman's key | built earlier (Story 4) |
| The Engineer: Pavel in the Flooded Bunker, walks home with you | built; if he dies the step resets (no soft lock) |
| The Culvert: canister, the Blight Brute (10,000 HP, slower than you), hoard (Tier 3 bag) | built; chase untuned |
| Reveal at the Medic's House (flag `husks_known`) | built |
| Night defence of Bonfire Village (4 Husk waves, door HP, auto-save reload on loss) | built; win rate NOT measured |
| Husks (unit, AI, sprites) | built; roaming packs in the A-Life after the canister (`Husk.Roam`, up to 4 packs of 4-8, one tier above yours at most) |
| "Those" (robed figures: turn away, smoke when hit, watch Pavel's walk) | built; **placeholder sprite** |

## Tier 2 (Tier2Story.cs, Tier2Jobs.cs, Tier2Escort.cs)
| Beat | State |
|-|-|
| "Taken" (grab, interrogation, maze, door, horde, run) | built earlier |
| Scrap King's call and the Loading Dock crew | built (replaces SCRAPKING-1) |
| Bogdan / Yefim's last request (fight or the dog tag) | built (replaces YEFIM-3) |
| Runner's patron (free him or side with the King) | built (replaces RUNNER-3) |
| Liberators at the Chokepoint Bridge (search, pay, other crossing, convoy) | built; a talk point, not a gate |
| Trail north: Radio Repeater, Husks with Tier 2 gear, robed figures | built |
| Escort: snipers at Sniper's Lip, Raider toll at the road cut, Hub arrival | built; new landmark "Road Cut Checkpoint" |
| Brute's return (Yefim's rematch request, +1500 Ru) | built; not checked in the harness |
| Crusher Row (the Garrison is the backer) and Rooke at the Maze (SCRAPKING-2/3) | built (6d); the rest of Black Valley is still generic |
| "The Exile" (Spool, Dog Kennels): the King sends you after Spool (barbed wire bat duel, Visor-style parries). At the break: FINISH him (the bat, his Barbwire Coat and the ledger drop; the King takes the ledger, 1200 Ru) or HEAR HIM OUT (he gives you the bat as proof of death; show the King: 600 Ru, you keep the bat; the ledger stays with Spool) | built 2026-11-19; the King sold the hatch (confirmed by Yan) |
| "The Crown" (Spool alive, or the King already your enemy because you sided with Rooke): the tithe cart (a Garrison escort at the Truck Stop, the manifest), Spool walks with you to the Nest, half the men turn, you hold off three waves of loyal Raiders (smaller for the turned half and with Rooke) while SPOOL DUELS THE KING (scripted clashes; Spool wins when the last wave is dead), take the crown: he is exiled for good, Spool keeps the Nest and the Tier 2 trade, the Crown of Scrap perk (10 % of melee damage taken goes back), you keep the bat and get the coat | built 2026-11-19; never run in Unity; the turned men and Rooke's men do not fight (the live AI only fights the player): they shrink the waves; Spool is the one Companion; a save mid-waves restarts the waves |

## Tier 3 (Tier3Story.cs)
| Beat | State |
|-|-|
| Lev Marchuk, the pills (Stranded Ferry crate), the Confession | built |
| Pavel from the Hub to the Sub-Station, the lockdown (breaker room), the Reveal | built; new landmark "Breaker Room" (position not looked at) |
| Osei's spikes ("a pulse"), Hale (supply racket), Rask (coffee) | built |
| Voss and the Contractors' leak hunt (Quill at the Signal Tower, the ledger, the snipers were paid by "those") | built (polish, 7b) |
| Osei as an alternative pills source | built (E at the House while Lev's job is open) |
| **The Door Under the Dock** (Tier3Annex*.cs, GauntBoss.cs, ElderClips*.cs; design in STORY_GAUNT_LAB.md): Osei asks, supply case, the infested tunnels, the door fight, the Elder Gaunt boss (3 phases, 2/3/4-hit combos, scream, hordes, shriek, slam), the Loading Annex (6 loot bags, 5 papers inside desks/lockers/consoles, vault code in two halves, the calibration table), hand-in | built 2026-11-19; NEVER run in Unity; all numbers are guesses; Pixel Lab art for the Elder and the small Gaunts wired in (rise, combos, death) |

## Tier 4 (Tier4Story.cs, Preacher.cs) - built 2026-11-18
| Beat | State |
|-|-|
| Liberators' call (Miro), Tolik, wait for dawn | built (talk points + units; new landmark "The Barrier") |
| The Barrier itself (Barrier.cs): an arc of low concrete blocks (high cover, 3,000 HP a tile), a steel catwalk deck behind it with a face, railing and steps, an HP bar on the HUD; the horde tears at it and goes through gaps; two concrete watchtowers with usable machine guns (Emplacement.cs: E at the steps, belt-fed, never lootable) | built (8b-8f); not run in Unity |
| The Siege: a horde of 90 fanatics fed in at 20-30 alive at once, beats at 30 / 55 / 75 (grenades, a machine-gun nest, the Preacher), the Preacher (pulse every 7 s, dive through it), eight mutants wait behind the line and leave when he falls | built; win rate NOT measured |
| The core: intact or cracked (an explosion on the Preacher cracks it); keep / destroy / sell to the Garrison (flags `core_kept`, `core_destroyed`, `core_sold_garrison`) | built |
| The Apex (Old Crimson, 6x health) and the Hunter | built |
| The Summit (Dovbush and Miro, a truce) | built (flag `truce_sentinels_liberators`) |
| Tolik fights beside you; a vision-swim effect and art for the Preacher's wave | not built |

## The old `StorySystem.cs` five-act chain ("Heart of the Zone")
Still compiled **and still live** (360 lines): `TalkBox.cs:65` calls `StorySystem.TryInteract`; `ZoneTravel.cs:111,185` and `Tier1Story.Pavel.cs:129` call `OnEnterZone`; `Weapon.cs:166` `OnKill`; `WorldUI.cs:54` shows "MAIN STORY - ACT n"; `TacticalGridView` marks its objectives; `SaveSystem.cs:280-281` and `GameBootstrap.cs:138` reset/apply it. Its acts: 1 Origin (Lab Alpha fragment), 2 Guardians (Lab Beta drive, decoded by Osei), 3 The Signal (Lab Gamma fragment + Lodestone), 4 Allegiance (pick a sponsor faction at the Garrison Barricade), 5 Last Gate (Reactor Core, ending by sponsor, Black Star). It **runs in parallel with the new Tier 1-4 story and is unrelated to it**: nothing links `Story.*` flags to it, so a player sees two "main story" tracks (the new missions and "ACT n"). It is the thing the new ending (Epilogue/Cut-Take-Listen, `returns/3_endings.md`) is meant to replace. Not removed, not harness-confirmed against the new story.

## Pavel's arc, Tiers 3-5
Drafted in `STORY_PAVEL_ARC.md` (and `returns/2_pavel_arc.md`): P3-1..P5-5. **Nothing built; four NEW items wait on Yan's yes** (Lev and the clinic, the Commander as Pavel's old lead, a second 'fade' way through the Array console, a destroyed core made viable by the Annex table).

## Cross-cutting gaps
1. **Nothing was played in Unity.** First pass: Console red, then the Brute chase, a Husk, one night defence, the robed sprite, the escorts, then the Tier 3 door and Gaunt, the Barrier siege.
2. **Pavel's three escorts** (bunker, north, lake) share one rule (`Tier1Story.PavelLost`).
3. **People are units** (`StoryNpcs.cs`, `StoryBarks.cs`): they stand at landmarks, unkillable, unarmed. No Tier 5-7 people yet.
4. **"Those" art:** Husks fine (Yan); the robed sprite is a placeholder.
5. **Translation:** Tiers 1-7 drafted lines done; new lines still need adding as they are written.
6. **A-Life:** Husk packs roam (no deck, no home); hostile gangs that see you first fight you before you can talk above Tier 1.
7. **Ending flags exist but nothing reads them:** `runner_free`/`runner_king`, `bridge_passed`/`bridge_fought`, `lev_confessed`, `hale_cleared`, `spikes_known`, `pavel_lost`, `petro_robbed`, `tier1_done`, `tier2_done`, `tier3_reveal`, `core_kept`/`core_destroyed`/`core_sold_garrison`, `truce_sentinels_liberators`, `array_done`, `array_peak`.
8. **Co-op rule 1 (project instructions):** every new story step must sync through the host snapshot and add a harness round-trip check; Tier 5-7 builds inherit that.

## Next steps for Tiers 6 and 7 (ordered)
1. **Finish the Tier 5 chain first** (other thread) and make its last step start Tier 6: a hand-off like the Summit's `Story.SetStep`, so the chain has no gap between `Tier4Story.cs:268`, `array`, and `ward`. Confirm what sets `array_done` is read by T6.
2. **Get Yan's answers to the open decisions** in `1c_story_T6.md` (decision 1: the portal as one scene with [A] wait and shoot the console, [B] shoot Rask now, [C] push through; reconcile with `STORY_DIALOGUE.md:531-536`) and `1d_story_T7.md` (uses the four existing T7 landmarks; the endings are `3_endings.md`).
3. **`Tier6Story.cs`** (new, same shape as `Tier4Story.cs`: `TryInteract`, `Tick`, `TickRt`, flags from `1e_story_flags_T5_T7.md`), steps T6-1..T6-5 first: fallback at the Sub-Station, road through the Abandoned City, bridge ambush, storming the Ward grounds. Add `Tier6StoryChecks()` and a co-op round trip.
4. **The Marshal** as a `Boss.cs` duel def (spare or not), then **the portal scene** and the barricade reveal ("a leash, not a weapon"), T6-6..T6-8. Cutscenes append at the END of `Cine.Known` (`Cine.cs:26`).
5. **`Tier7Story.cs`**: guide, Cooling Tunnels, freight lift, airlock wire, the race (size set by the T6 portal outcome), the Calm Voice at The Last Gate.
6. **The Mind** per `4_boss_mind.md` and the transmitter hall / bottom (T7-7, T7-8); Pavel's arc P5 items only after Yan's yes on the four new items.
7. **Endings last**: `Epilogue.cs` + `PostGame.cs` per `3_endings.md`, which also retires `StorySystem.cs` (act chain, sponsor, Black Star): decide what replaces its Act UI line and its price/artifact hooks (`ShopSystem.cs:75-76`, `WorldEvents.cs:104,264,279`) before deleting.
8. Add each built piece to `ArtSource/TO_TEST.md`.

