# Story cutscenes: from dialogue to short animated, interactive beats (DESIGN, 2026-12-07)

**Status (2026-12-07): toolkit core (`Cine.cs`: runner, camera, skip, co-op sync) and the Taken door scene are built (not run in Unity). Yan decided: the Taken door is cutscene only (no input; the player who pressed E does the swipe), order toolkit > Taken > Tier 1 > Tier 3, skip = everyone holds. Prompts and the other scenes wait for his re-check of the scene list.** Yan's idea: instead of plain dialogue, a story scene is a short animated beat in which the player sometimes does something with their hands (the 'Taken' door: swipe the card through the reader). Pavel's Tier 3-5 arc is still with Yan, so the scenes it touches are marked **PLACEHOLDER** and are not designed here.
Sources read: `STORY_DIALOGUE.md` (every `[CUT]`), `STORY_STATUS.md`, `Story.cs`, `Tier2Story.cs`, `Tier1Story.Pavel.cs`, `VergerPhase2.cs`, `HudView.Boss.cs`, `Net.cs`/`NetWorld.cs`, `STORY_PAVEL_ARC.md` (project files).

## 1. What exists today (verified in code)

| Piece | Where | What it does |
|-|-|-|
| Camera frame | `Story.Cutscene(x,y,s)` `Story.cs:114`; `TacticalGridView.cs:253` | frames the player and a point for N seconds; players stand still (`PlayerController.cs:65`, `:80`) |
| Cinematic camera | `Story.CamLock/CamHalf/CamRate/Letterbox/CineEnd` `Story.cs:118-119`; `TacticalGridView.cs:1193`; bars in `HudView.Boss.cs:53` | locks on a point at a zoom, black bars, eases back to the player on release |
| Screen fade | `Story.Fade(color, alpha, s)` `Story.cs:123` | white flash / black cut |
| Staged scene by hand | `Tier2Story.DoorScene` `Tier2Story.cs:262`, `Tier2Story.Grab` `:110`, `VergerPhase2.cs` | a stage counter and `t >= X` ifs; every scene re-invents its own timeline |
| Lines | `Story.Talk` (ChoiceUI panel), `Story.Radio` (log), `Banter.Say` (over a head), `Shout` | three different ways to speak, none timed by a script |
| A hands-on beat | `VergerPhase2.cs:110` (mash the parry key in slow motion, `Boss.Hold`) | the only interactive cutscene so far |
| Actor poses | `Rt.Knockdown`, `Execution.cs` (scripted poses on existing sprites, player locked and untouchable), `Gaunt` hold-a-pose, `Vision.Spotlight` | enough to act out most things without new art |
| Skip | `PlayerController.cs:70` ESC (host, only for the eel / Verger rite) | not general |

**Co-op gap (verified):** `grep` finds no cutscene state (`CamLock`, `Letterbox`, `Fade`, `InCutscene`) in `Net.cs` or `NetWorld.cs`. A joined player today sees no bars, no locked camera and no fade; `Story.Talk` panels are host-only (`Story.cs:11`). The snapshot has a 1280-byte budget (`CLAUDE.md`, Network row), so the fix has to be tiny: see 3.4.

## 2. The scenes (21)

The 20 `[CUT]` lines of `STORY_DIALOGUE.md` plus the Taken door scene (built from Yan's 2026-11-17 request, no `[CUT]` line). "Wired" = something already happens in code.
Verdicts: **BEAT** = short animated scene, no input; **INTERACTIVE** = a beat with one thing for the player to do; **DIALOGUE** = stays dialogue (maybe with a camera frame); **PLACEHOLDER** = waits for Yan's Pavel arc or the undecided ending.
Cost key: **S** = under a day inside the toolkit, **M** = about a batch, **L** = more than a batch. New art: none unless stated.

### Tier 1
| # | Scene | Wired today | Proposal | Player does | Cost / art |
|-|-|-|-|-|-|
| 1 | First morning (`:19`) | Talk only, no camera | **BEAT** into dialogue: camera finds each player, then Yefim (smoke, kettle, sleeping dog already exist as ambience) | nothing | S, none |
| 2 | The Burst, the looping radio (`:93`) | Talk + radio line | **INTERACTIVE**: close-up on the counter radio; the player turns the dial (hold left/right) until the loop comes out of the static | tune the dial | S-M, a code-drawn dial UI |
| 3 | Pavel behind the barricade (`:125`) | Talk | **INTERACTIVE**: pull the barricade aside (hold E; two players pull faster), then the camera finds Pavel on his crate | hold E (co-op: hold together) | S, none |
| 4 | The Brute stands up (`:153`) | **Wired**: `Story.Cutscene` on the Brute, 3.2 s (`Tier1Story.Pavel.cs:162`) | **BEAT**, upgraded: letterbox, camera swing to the dark, dust falling, breath fog, a heartbeat of locked controls, then the chase | nothing (control returns on the beat) | M; a rise clip for the Brute is the only art option (see 4) |
| 5 | Canister opened at the medic's table (`:164`) | Talk | **INTERACTIVE**, tiny: undo the two latches (two presses), camera on the drive and the printed logs | 2 presses | S, code-drawn props |
| 6 | Dusk: the guard lowers his binoculars (`:180`) | Trigger at dusk (`Tier1Story.Defence.cs:30`), no scene | **BEAT**: pan to the watchtower, the marsh moving in the grey, then the fence orders | nothing | S, none |

### Tier 2, "Taken"
| # | Scene | Wired today | Proposal | Player does | Cost / art |
|-|-|-|-|-|-|
| 7 | Flashbang and the beating (`:202`) | **Wired**: white fade, knockdown, log lines, black, wake (`Tier2Story.cs:81-117`) | **BEAT**, same shape but staged: shake, ringing, boots at the edges of the frame, camera low | nothing | S, none |
| 8 | Interrogation in the shed (`:203`) | **Wired** as a `Story.Talk` panel (`:176`) | stays **DIALOGUE** but framed (bare bulb, chair, Krol holds up the passcard); the weapons go into the box one by one | E on the box per weapon (optional, auto after 6 s) | S-M, a code-drawn box and card prop |
| 9 | Krol's shot if you stall (`:225`) | **Wired** as game over to the auto-save | **BEAT**: black, one shot, load. Stays non-interactive | nothing | S |
| 10 | The door and the card (Yan's idea) | **Wired**: E at the door, camera lock, four lines, buzz, alarm (`Tier2Story.DoorScene`, `:262`) | **INTERACTIVE**, the pilot scene; see section 5 | swipe the card | M, code-drawn reader and card |
| 11 | The corridor lights flicker, the horde comes, camera pulls back to the soldiers (`:231`) | **Wired**: `StartAlarm` red lights, horde (`:272`) | **BEAT**: the camera pulls back from the soldiers to the dark end, the wall bursts; then RUN | nothing | S |

### Tier 3
| # | Scene | Wired today | Proposal | Player does | Cost / art |
|-|-|-|-|-|-|
| 12 | Lev at the corner table (`:308`) | Talk point at the Anchor (`Tier3Story.cs:39`) | **BEAT** into dialogue: camera from the barman to the corner table, the untouched plate | nothing | S |
| 13 | Lev puts the glass down (`:314`) | Talk branch | **BEAT** inside the branch: a two-second close-up, the room's noise drops. (Lev's clinic, from the Pavel arc, is NEW and **PLACEHOLDER**) | nothing | S |
| 14 | The Reveal in Osei's lab (`:364`) | Talk | **PLACEHOLDER**: Pavel's Revision C (P3-1) lands in this room. Staging waits for Yan's arc. Default if nothing changes: DIALOGUE with a two-screen camera frame | placeholder | S once decided |

### Tiers 4-7 (outline only in code)
| # | Scene | Wired today | Proposal | Player does | Cost / art |
|-|-|-|-|-|-|
| 15 | The Preacher through the smoke (`:408`) | Siege and Preacher built (`Preacher.cs`), no intro scene found | **BEAT**: camera lifts to the tall white figure and the sphere, the pulse rolls out (vision-swim is already "not built" in `STORY_STATUS.md`). Pavel's "seams" barks (P4-2) are **PLACEHOLDER** | nothing | M, the swim effect |
| 16 | Array control hall, the Commander (`:470`) | not built | **BEAT**, then fight. Pavel as the hacker (P5-2) is **PLACEHOLDER** | nothing for now | M |
| 17 | The silence after the array dies (`:488`) | not built | **BEAT**: dust, the mutants all face one way (P5-3, **PLACEHOLDER** for its content) | nothing | S |
| 18 | The portal, wait and shoot the console (`:532`) | not built | **INTERACTIVE**: you pick the moment: the console is a target, shoot it as the first figure steps in | aim and shoot | M |
| 19 | The portal, shoot Rask now (`:536`) | not built | **INTERACTIVE**, same scene, other branch: shoot Rask. The same `Cine` scene, two outcomes | aim and shoot | S on top of 18 |
| 20 | Freight cage into the green fog (`:559`) | not built | **BEAT** in a lift: the cage drops, lights flicker, Lev on the radio. Walkable cage, no input | nothing | M; fog and cage prop, a clip if wanted |
| 21 | The bottom, the ending (`:566`) | not built; ending undecided | **PLACEHOLDER** until Yan decides the ending; will be a choice scene (the existing choice panel) | choice | L |

Summary: 8 beats (1, 4, 6, 7, 9, 11, 12, 13 plus 15-17, 20 once built), 6 interactive (2, 3, 5, 10, 18, 19), 1 stays dialogue (8, with staging), 2 placeholders (14, 21) plus Pavel hooks inside 14-17. Everything in Tiers 1-3 can be done with no new art.

## 3. The toolkit: one small scene runner, built from what exists

Goal: stop hand-writing `if (_stage == n && t >= x)`. A scene is a list of **beats** on a clock; the runner replaces the ad-hoc timelines in `DoorScene`, `Grab` and the rest. It wraps `Story.CamLock/Fade/Letterbox`, `Banter`, `Story.Talk`, `Rt.Knockdown` and the Verger mash; it adds no new rendering stack.

### 3.1 Beats (the verbs)
`Cam(point|actor, zoom, rate)` · `Bars(on|off)` · `Fade(color, alpha, s)` · `Shake(amount, s)` · `Wait(s)` · `Say(actor, line)` (over the head, as `Banter`) · `Radio(who, line)` · `Talk(...)` (the existing choice panel, for real branches) · `Move(actor, tile, speed)` / `Face(actor, dir)` / `Pose(actor, pose)` (existing `Rt.Knockdown`, `Execution` poses, unit slide `Rt.Glide`) · `Sfx(key)` / `Ambient(key)` · `Spot(actor)` (`Vision.Spotlight`) · `Set(flag)` / `Save()` · `Prompt(kind, target, onDone, fallback)` · `Branch(cond, sceneA, sceneB)` · `End()` (calls `CineEnd`, control returns).

### 3.2 Prompts (what the hands do)
One on-screen prompt style (the RE4 HUD's brass look, `HudView.Prompts.cs`), five kinds, each reading only the **existing input packet** (so a joined player's input already reaches the host):
- **Press** (E), **Hold** (E for N s, co-op: progress adds up), **Mash** (the Verger quick-time, `VergerPhase2.cs:110`, generalised),
- **Swipe** (drag the mouse through a slot along a line; speed band shown; a keyboard fallback: hold a direction key),
- **Aim-shoot** (a marked target for a shot: uses the normal gun, scene-scoped).
Rules: **an interactive beat never hard-fails the player.** Each prompt has a `fallback` (auto-completes after a timeout, or fails in a way the story wants). Death is never a result unless the scene is a fight. The prompt names the key (and the pad button when a pad exists).

### 3.3 Skip and pause
- ESC skips a scene the player has seen before (flag `cine:<id>` in `StoryFlags`) at once; first time it asks for a hold of ESC (so a stray press does not drop a story beat). Skipping runs the remaining `Set/Save/End` beats only (state stays correct, e.g. the alarm still starts), exactly as `VergerPhase2.Skip` does.
- The Testing Ground gets a **Scenes** list (replay any scene), like the existing "Tier 2: Taken" button.

### 3.4 Co-op (decided at design, built with the toolkit)
Principle from Yan's rules: **all players see it, and the beat is synced at build time.** Cheapest correct design:
1. A scene is **deterministic data** (the beat list is the same code on every machine). The host sends one small block in the snapshot: `sceneId (1 byte) + beat index (1 byte) + elapsed (2 bytes, 10 ms) + state byte (running/skipped/prompt state)`: about 5 bytes of the 1280.
2. The client **runs the camera, bars, fade, shake and captions locally** from `(sceneId, elapsed)`, so they are smooth on any connection and nothing per-frame travels.
3. **Actors are host-simulated**; they already reach clients as unit mirrors (`NetWorld`) and move with `Rt.Glide`. The lines (`Say`) ride the existing damage-number/log/banter sync (`NetWorld` carries log lines already).
4. **Prompts:** every player sees the prompt; the **actor player** (who pressed E, or the nearest) performs it. Others' presses reach the host as normal input and count only on Hold (shared effort). A joined player's E starting a scene already works for the eel (`PlayerController.cs:79`).
5. **Skip:** the host's player may skip alone in solo; with 2+ players it needs everyone's hold (a vote), shown as "SKIP 1/3". Clients cannot desync the world by skipping locally.
6. **Dialogue panels (`Story.Talk`)** stay host-driven with the choice made by the actor player; clients get the line as a caption in the same scene clock. (Today clients get nothing: `Story.cs:11`.)
7. **Harness:** a round-trip check per scene id: write the block, read it, assert the camera/bars/fade state at several elapsed times equals the host's; a skip leaves flags and save identical to a full play (the same pattern as `VergerPhase2`).
8. Not downed or dead players: they get the scene as spectators; a downed player is not a prompt actor.

## 4. Estimate (in the project's own unit, the batch; art credits: none spent)

| Part | Cost | Notes |
|-|-|-|
| A. `Cine` runner + beats + camera/fade/bars/shake + skip + Testing Ground list | 1 batch | wraps what exists; rewrite `DoorScene` onto it as the proof |
| B. Prompts (Hold, Mash, Press, Swipe, Aim-shoot) + RE4-style prompt UI | 1 batch | Mash exists; Swipe is the one new input |
| C. Co-op sync block, client-side playback, vote-skip, harness round-trips | 1 batch | designed in 3.4; must ship with A (rule: co-op at build time), so A+C is one build |
| D. Tier 1 scenes (1-6), Taken (7-11) | 3-4 batches | most are S; 10 (the card) is the pilot, 4 the biggest |
| E. Tier 3 Lev scenes (12-13) | under 1 batch | |
| F. Tiers 4-7 (15-21) | after the story is decided | 15, 18/19 and 20 are the real work; 14, 21 and the Pavel hooks are open |

Total for a first playable chain (A-E): **about 7-8 batches**; F is not estimated until the content is fixed.
All code written for this must use the ponytail skill and ship with its co-op sync and harness checks. Each built scene goes into `ArtSource/TO_TEST.md` (nothing here has run in Unity).

**Art needs.** Scenes 1-3, 5-13 need none beyond code-drawn UI props (a reader and card, a radio dial, a latch, a box), drawn with the existing `pxart.py` tools or free CC0 pieces (source + licence recorded in `ArtSource/external/SOURCES.md`). Optional art: a **rise/stand clip for the Blight Brute** (scene 4; a cut-out rig from the existing sprite may be enough, as in `canine_cutout.py`, so try that first) and a **lift/cage and fog** for scene 20. If a generator is wanted for either, **no price is quoted here: it has to be looked up and stated to Yan before any spend** (Pixel Lab only; SpriteCook is abandoned).

## 5. Pilot: the card at the door ("Taken", scene 10)

Today: E at the door, camera locks, the sergeant says "Card - now", a log line says you run it, a buzz, "Again!", then the alarm (`Tier2Story.cs:262-270`). Proposed:
1. E at the door. Camera close on the reader, bars in, soldiers' rifles at your back (they move in with `Move`, muzzles in frame).
2. A card prompt appears over the slot. The player **swipes** the passcard (drag down through the slot; a thin green speed band).
3. Swipe 1: flat buzz, red blink. Krol: "Slower." Swipe 2: buzz again. Krol: "Again." Swipe 3: the reader blinks red and the siren starts (the existing `StartAlarm`).
4. The player believes it is a skill check; by story it cannot succeed (the card doesn't open this door). Timeout fallback: if no swipe in 6 s, a soldier shoves your hand through.
5. The scene sets the second auto-save at the start (as today) and hands to the alarm.

Questions for Yan are in the thread (swipe always fails? what the speed does; mouse or key; whose hands in co-op).

## 6. Decisions needed from Yan
1. The card at the door: details (section 5).
2. OK that interactive beats never hard-fail and always have a timeout fallback?
3. OK on which scenes get an input (2, 3, 5, 8-box, 10, 18, 19)? Anything to add or drop?
4. Order: toolkit (A-C) then Taken as the pilot, then Tier 1, then Tier 3. Or Tier 1 first?
5. Skip in co-op: everyone must hold, or the host alone?
