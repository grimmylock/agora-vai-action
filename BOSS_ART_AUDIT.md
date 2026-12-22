# Boss art and animation audit (2026-12-07)

Audit only. No code changed, no Pixel Lab / SpriteCook credits spent, nothing run in Unity. Read: `CLAUDE.md`, `HANDOFF_2026-12-05.md`, `BOSS_HAZARD_REWORK.md`, `TO_TEST.md`, `WORK_LOG` 9lo-9lz-e, `BossArt.cs` (clip table), each boss file's `Moves`, the strips in `Assets/Resources/Sprites/{Mutants/anim,Fx}`, and the Ferryman WIP patch. Contact sheets of every strip: `maps/renders/boss_audit/strips_<boss>.png` (made by `ArtSource/boss_audit_sheet.py`, rerun to refresh; the eel sheet is a downscaled preview).

## 1. Summary

- **Every creature boss has the same seven clips** (idle, walk, hurt, death and 2-3 attack clips) from the first Pixel Lab pass. The hazard rework added 3-6 new attack *shapes* per boss, but the sprites only play those old clips. So a move's picture and its hazard often say different things (Ferryman "tide" plays the claw, Grinder "Burrow Rush" plays the walk, Elder "Den Rush" plays the howl).
- **Most of the gap can be closed for free**, because the hazard itself is drawn in code and the sprite only has to *wind up*. The biggest free win is **per-frame anchors read from the strips**: the lantern, lamps, crew, IV bag and mouths are distinct colours, so a script can write a table "where is the lantern in frame N" (tested on the Ferryman: the green lantern is found in all 13 `lure` frames, 101 px idle, flare blob 550 px on the flare frames). Weak-point targets, cones and projectiles then follow the drawing instead of a guessed offset.
- **The eel is not missing art.** 17 clips with wound overlays exist (`boss_eel_anims.json`), plus juvenile strips. The old note "it has no sprite or animation yet" is out of date. Only the front-facing head (Yan's own drawing) is missing.
- **The Mind (T7) has no art and no design drawing at all**; it is built last, code-first.
- **Money:** Pixel Lab cap is 50 per boss; Elder is at 52 (closed), Mind Weaver's tween used 50 (spent). SpriteCook has 2 credits and its cheapest still costs 6, so it cannot make even one image now.

## 2. Prices (what I could and could not verify)

| Service | What | Price | Source |
|-|-|-|-|
| SpriteCook | balance | **2 credits** (top-up, no subscription) | `get_credit_balance`, 2026-12-07, verified |
| SpriteCook | cheapest still (Pixel Engine Image, 1K) | 6 credits; Flare 1K medium 8; Nano Banana 2.1 1K 12 | `list_generation_models`, verified. Animation price is not in that catalogue: **unverified** |
| Pixel Lab | everything | **cannot verify**: the Pixel Lab connector here answers 401 (no token). Figures below are from our own ledger and notes, i.e. what past calls cost, not today's price list | `ArtSource/credit_ledger.jsonl`, project memory |
| Pixel Lab | custom skeleton estimate | 1 generation | ledger |
| Pixel Lab | `animate-with-skeleton-v3`, 4-14 frames | 3 generations (1-3 frames: 2) | ledger, HANDOFF |
| Pixel Lab | `animate-pixminimax` 64x32, 4 frames | 1 generation | ledger |
| Pixel Lab | `interpolation-v2` | 10 per job | project memory (Mind Weaver tween = 50) |
| Pixel Lab | `edit_image_pixen` fix of one frame | 1 | ledger |
| Pixel Lab | pro-flash still (concept) | 6-9 | ledger |

Per-boss Pixel Lab tally: the ledger only starts 2026-11-30. Before that the hand tally in `BOSS_CONCEPTS_V3.md` says every boss was under 20 of 50, but that was *before* Yan's ChatGPT redraws (2026-11-21), the Orderly's clip redo (9bd/9be: 12 + 24 generations) and the Choir walk (4), none of which are tallied per boss. **I cannot say how much each boss has left; Yan or a PC thread should read the Pixel Lab dashboard before any spend.** Known: Elder 52/50 (closed), Orderly probably near or over 50 (12 + 24 + earlier), Mind Weaver spent. Any spend is stated first and goes through `Tools/guard/credit_guard.py` (rule 10).

## 3. Free code-only toolkit (what exists, what to add)

Exists today: a clip is sped up to fit the wind-up (never below x0.55, `BossArt.Start`); the hurt clip when hit between moves (`BossArt.Hurt`); the stalker "run" = the walk strip played faster (`BossArt.Frame`, key `run`); a walk tied to ground distance (`BossArt.Strides`, Elder only); the x2 exposed window (`Boss.Fight.ExposedFrom/Until`, `Boss.cs:107`); hit profiles per clip (`HitProfiles.AttackRuns`); pixelfx strips and `CombatFx.PxAt`; per-boss tints and shapes of hazards (`Hazards.cs`). The boss is one marker sprite whose frame is picked in `UnitSprites.cs:99` and scaled in `TacticalGridView.cs:1231`.

To add (all small, none needs credits; I have **not** checked the tint path in `TacticalGridView`, so "flash/squash" assumes a per-marker colour and scale hook that probably exists but is unread):

1. **Anchor tables** from colour (lantern, lamps, crew, IV bag, mouth, blade tips) written to JSON by a script and read by the fight and the hazard view. Biggest value, per boss below.
2. **Hold and reverse frames**: freeze on the wind-up's last frame for a long telegraph (a 1.5 s tell on a 0.9 s clip), play a clip backwards for a recovery.
3. **View effects on the marker**: white flash on a phase crack or window opening, a squash on a slam landing, a bob while winded, a darkening tint for "winded/exposed", a shake for wind-ups (one shared helper, per-boss amounts).
4. **Overlay sprites in code**: glow on lamps/lantern, open-mouth ring on the Choir's back, drips, steam, dust (pixelfx or hand-built, like the Weaver's knots).
5. **Reuse with a mirror or crop**: e.g. the Grinder's `slam` frames 3-5 (body stretched flat) as a burrow dive; the death strip's first frames as a "stagger".

Rule check: mutants and bosses are never cut into parts (Yan, 2026-12-03) - none of the above cuts a boss; overlays sit on top.

## 4. Per boss: attacks, clip used, gap, options

Legend: **Stand-in** = plays a clip whose picture does not match the move. Severity = how much it hurts the *fight* (telegraph readability), not how it looks on a still.

### 4.1 The Ferryman (T3) - severity HIGH (the paused work)
Clips: idle 8, walk 12, bite 13, claw 13, lure 13, hurt 9, death 13. `dive` and `emerge` folders in `bosses_v3/ferryman/` hold only a blank canvas: **never generated**.

| Planned attack (WIP patch / plan 3.3) | Clip today | Gap |
|-|-|-|
| Bite lane (lunge across the deck) | `bite` (mouth opens wide, hit frame 8) | fine; the strip does not move the body forward, the code lunge does |
| Claw line | `claw` (long arm reaches up and forward) | fine |
| Lantern sweep (rotating cone, the signature) | `lure` (lantern rises and flares, frames 2-9) | **partial**: it flares once; a turning cone needs the lantern to *aim* and swing for 1.5 s. The cone's origin must follow the lantern (it rises 40 px) |
| Tide band, then hands | `claw` | **stand-in**: a slam on the deck would read better; the band itself is code |
| Reel (drag) | `lure` | stand-in: a pull/haul pose (lantern dips toward the player) |
| Double Claw | `claw` x2 | fine |
| Lantern as a window target | none | no art; target must sit on the moving lantern: `hurt` flings it 120 px sideways |
| Dive / ambush from the water | none | unbuilt, no art |

- **Code-only:** lantern anchor table (tested: found in 100% of idle/lure/claw/bite frames; the `hurt` flight needs the table or the target is wrong); hold the `lure` frame 6 (lantern up, flare) for the whole sweep and let the code cone turn from it; tide = `claw` + squash + water splash pixelfx; reel = `lure` reversed; lantern window = a glow overlay on the anchor. Dive/ambush: drop it (the plan already says no tilt, "needs a water look in code").
- **Yan could draw/supply:** (a) lantern held high, body turned toward you, arm up (the sweep pose); (b) body slammed flat on the deck, hands out (the tide). Two key poses; I convert them faithfully (`ferryman_from_gpt.py` route).
- **Paid (unverified prices):** Pixel Lab skeleton route needs a rig first, the Ferryman has none (its clips came from the text animator): 1 estimate + 3 per clip, so about 7 for two clips, 14 with a second seed (ledger precedent: Orderly/Choir). Needs Yan's remaining-budget check. SpriteCook: not possible (2 credits).
- **Recommend:** code-only + (a) and (b) from Yan, or ship with the stand-ins and tune in Unity first. The fight reads from the telegraph, not the sprite.

### 4.2 The Gallery Choir (`SingerBoss`, T2) - severity HIGH-MEDIUM
Clips: idle 8 (lamps flare in frames 3-7), walk 8 (skeleton walk), note 13, scream 13, grasp 13, hurt 9, death 13.

| Attack | Clip | Gap |
|-|-|-|
| Note (rings from 4 mouths) / Chorus | `note` | **weak**: the body barely changes between frames; the singing mouths on its back never visibly open, so the ring seems to come from nowhere. Ring positions are guesses (`MouthDX/DY`) |
| Grasp (arm lane + drag) | `grasp` | arm reach is small and the arm lane is long |
| Slam disc | `grasp` | **stand-in** (limbs slam down, not an arm out) |
| Scream cone (phase 2) | `scream` | weak, same issue as note |
| Lamps (3 targets) | none | lamps are glow only; positions guessed (`LampAt`); the idle strip shows two yellow lamps in frames 3-7 and none in 0-2 |

- **Code-only:** anchor tables for the lamps (yellow dots) and mouth positions (hand-marked once per frame range, dark mouths are not colour-detectable), glow overlays that open at each mouth for the wind-up (a ring pulse sprite), flash/shake on the marker; a long hold on `note` frame 5.
- **Yan could supply:** a "mouths open, body swelling" pose (note/scream), and a slammed-down limb pose for the Slam.
- **Paid:** Pixel Lab: the Choir has a 45-joint rig (`choir_skel`), so a clip is 3 generations (about 6 for note + slam, 12 with retries). Walk used 4. SpriteCook no.
- **Recommend:** overlays first; they do the visible work for rhythm. One redone `note` clip is the best spend if Yan wants art.

### 4.3 The Specimen, grown (T4) - severity MEDIUM
Clips: idle 8, walk 8, orbs 13, mind 9, laser 13, hurt 9, death 13; eye: idle 8, charge 9, death 9.

| Attack | Clip | Gap |
|-|-|-|
| Orbs / Storm | `orbs` | **FX baked into the body**: purple spheres and spokes are painted in the strip, so they appear whether or not a hazard exists and clash with the code orbs |
| Pulse, Pull, Mind-Lash, Blink | `mind` | one clip for four moves; frames 2-5 are a big baked violet disc, which also looks like the Pulse telegraph |
| Eye beam | eye `charge` | fine; brain `laser` clip is almost the idle (the beam now comes from the eye) |
| Reflect (planned) | none | no reflector art or pose; unbuilt |
| Blink | `mind` | needs a fade out / fade in (code alpha) |

- **Code-only:** for the Pulse use `mind` as is (it already is the Pulse); for Pull, Mind-Lash and Blink play the same clip with different tints (Pull: pull-in tint, Lash: eye-open flash), blink = alpha fade; hide the baked orbs by using frames 0, 2, 7 only for Orbs (the sphere frames are 1 and 3-6, so a short hold on 0 and 2 is the "gathering" tell), or accept them as the wind-up. The Orbs strip is the one real art conflict.
- **Yan/paid:** a clean "eyes open, tendrils up" pose without baked FX (orbs wind-up). Pixel Lab: the vat brain has no skeleton rig in the repo; the old clips came from pixflux at init weight. About 4-8 generations, unverified.
- **Recommend:** code-only; revisit only if Yan dislikes the baked orbs in Unity.

### 4.4 The Grinder (`ExcavatorBoss`, T5) - severity MEDIUM
Clips: idle 8, walk 8, bite 13, slam 13 (rears up, crashes flat, dust), spit 13 (gravel), hurt 9, death 13. Body is a long worm, side on.

| Attack | Clip | Gap |
|-|-|-|
| Bite, Double Bite | `bite` | fine |
| Dig-Slam | `slam` | good (the best match in the roster: frames 3-5 flat with dust) |
| Scoop (gravel) | `spit` | good |
| Burrow Rush | `walk` | **stand-in**: a charge should look like a fast surge |
| Burrow / erupt | `slam` | **stand-in and unbuilt**: it does not vanish; it should dive, ripple, erupt |
| Crew (3 targets between rings) | none | placeholder mutants; the crew are tiny details in the sprite (boots, hands), not detectable by colour |

- **Code-only:** rush = walk strip at x2.5 speed (the stalker "run" mechanism already does this) + dust trail pixelfx; burrow = play `slam` frames 0-3 then fade the marker out (alpha) and draw the ripple line (already a hazard); eruption = `slam` frames 8-12 reversed with the dust pixelfx at the marked disc. Crew: hand-mark three positions per clip once (the worm moves little), glows on them.
- **Yan/paid:** a "diving head-first into the ground" pose; Pixel Lab rig does not exist for the Grinder; 1 estimate + 3, about 4-8. Not needed if the code route works.
- **Recommend:** code-only; it is the cheapest of the five to finish.

### 4.5 The Orderly (T6) - severity HIGH but deferred (Yan: it waits)
Clips: idle, walk, saw, chop, grab, drip, lamp_tear, hurt, death (+ `_b` burst-bag copies of each). `drag` and `overhead` are **stale files** still in the folder (not in `BossArt` table, wrong canvas width: drag/overhead frames are cut off); delete them. The hazard version is not built, so there is nothing to stand in for yet.

| Planned (plan 3.7) | Clip | Gap |
|-|-|-|
| Saw drag (spark-trail line) | `saw` / the stale `drag` | `saw` frames 2 and 5 show a large red wedge artifact (Yan's frame-by-frame, 9be) |
| Gurney roll, steam vents, cold-drawer gates | none | props and hazards, all code; no boss pose needed |
| Tube Lash | `grab` | weak (arms barely move; known) |
| Lights out | none | code (darkness) |
| IV bag as a target | none | the bag is red and trackable by colour (and `_b` frames exist for the burst state) |
| Phase 2 rush | `saw`, `chop`, `lamp_tear` | OK |

- **Code-only:** IV-bag anchor table, dark-room flash on saw sparks, `run` from the walk strip.
- **Paid:** the Orderly probably used most of its Pixel Lab budget (see section 2). Do not spend before the dashboard check. Yan's own saw/chop key poses would be the cheaper route.
- **Recommend:** nothing now; when it comes up, first clean the saw artifact frames and delete the stale strips (free).

### 4.6 The Pallid Elder (T1) - severity LOW
Clips: idle 8, walk 8 (tied to distance), beam 10, howl 10, hurt 3, death 5 (Yan's pick). Pixel Lab is closed for him (52/50).

| Attack | Clip | Gap |
|-|-|-|
| Beam, Light and Lane | `beam` (hit frame 3) | fine |
| Acid Mortar, Volley | `howl` | **stand-in**: the head goes up (howl) but the blob leaves from the mouth (`MouthDX/DY`). Reads as "he howls, a blob appears". The old `lob` draft (rear, gulp, spit) exists unused in `pallid_elder/pixellab_lob` |
| Howl | `howl` | fine |
| Den Rush | `howl` | stand-in: should be a run; |
| Winded window (after rush) | none | a panting pose |
| Melee | none | Yan: later |

- **Code-only:** Den Rush = walk strip at x2.5 (the `run` mechanism) with a lean; winded = `hurt` frame 2 held + bob + tint; Mortar: use frames 0-3 of the existing `lob` draft strip if it looks better in a side-by-side (free, already paid for).
- **Paid:** none needed; a melee clip would be an over-cap spend (Yan's call).
- **Recommend:** the cheapest boss to finish; do after the Weaver.

### 4.7 The Mind Weaver (T5) - severity LOW-MEDIUM
Art: six cast frames from Yan (240x320 cells), wear sheets (`boss_weaver_d1/d2`), no hurt or death frames. Pixel Lab cap **spent** (tween 50). Frame mapping: 1-2 wind-up, 3-4 hold, 5 release, 6 recovery.
- Gaps: no unique pull, puppet, snare, loom or web poses (all reuse the same cast); no phase-crack or death pose (flinch = frame 2, death = frame 1, hanging at 0 HP); the hitbox is still 4.5 in the harness note (see 9lq: it is set to 8 later).
- **Code-only:** per-move tints and a hands-spread overlay (the threads originate from her hands, so anchors of hand positions per frame would be useful: a colour-free hand-mark table); a rising float and violet flash at cracks.
- **Yan could supply:** one "arms wide weaving" pose and one death/limp pose (the BOSS_MIND_WEAVER doc already says "not required").
- **Paid:** `interpolation-v2` is 10 per job and her cap is spent: needs an explicit over-cap OK. SpriteCook: no.

### 4.8 The deck eel (T3 dungeon) - severity LOW
Art exists, 0 credits: `rear_idle, lunge, snap, slam, hurt, reveal, vomit, retreat, sweep, pinned, drag, tail_slam, pierced, wrap_back/front, swim` (each with 75/50/25 % wound overlays), body slices, jaw, juvenile fly/flail strips. 
- Gap: **front-facing head** for opening/ending (Yan's own drawing; the file was never saved). Everything else is a *code/view* question that only Unity can answer (the view's head vs the logic's `HitPos`, first-pass body slices, draw order).
- **Recommend:** no art work; ask Yan for the front-head drawing only when he wants the cutscene.

### 4.9 The Mind (T7, final) - not built
No concept art, no sprite, no clips. The design (`BOSS_DESIGNS.md`) is "no body: a hall that has become a face" with walls breathing on the 11 s beat, so art is mostly code (tiles, overlays, husks, the pulse). Whether it needs a creature sprite is a design decision for Yan; defer until the ending is built.

### Side note: the Brain in the vat (T4 lab)
`boss_brain_vat.png` is a 1024x1760 sheet with eyes-open/shut rows driving the wind-up. Its moves are unchanged and are covered by the Specimen notes above.

## 5. Ranking and recommended art order

Ranked by how much the missing animation hurts the fight (readable telegraph, fits the new hazard):

| # | Boss | Why |
|-|-|-|
| 1 | Ferryman | three of its six moves are stand-ins, the signature move (sweeping lantern) has no sweeping pose, the lantern target moves, the dive was never made, and its hazard code is paused |
| 2 | Gallery Choir | the rhythm fight's signature (mouths singing) is not visible on the sprite; note, scream, grasp read as near-idle |
| 3 | Specimen, grown | baked orbs fight the code orbs; one clip for four moves |
| 4 | Grinder | one stand-in rush and an unbuilt burrow, otherwise the best match |
| 5 | Orderly | worst art problems but waiting on Yan; no hazard version exists |
| 6 | Pallid Elder | howl as mortar and run |
| 7 | Mind Weaver | six frames cover it; death and pull poses are polish |
| 8 | Deck eel | complete except the front head |
| 9 | The Mind | no art, and not until the ending |

Recommended order:
1. **One free batch for all five hazard bosses** (the toolkit in section 3): anchor tables, hold frames, view flash/squash/tint, glow overlays, run-from-walk for the rushes, delete the stale Orderly strips. Do this *before any paid work*, then look at it in Unity.
2. **Ferryman**: 2 key poses (lantern-aim, deck-slam) from Yan, or Pixel Lab after a dashboard check (about 7-14 generations unverified), then un-pause the hazard patch.
3. **Choir**: the open-mouth overlay; one redone `note` clip only if the overlay is not enough (about 3-6 generations).
4. **Grinder, Specimen**: code-only.
5. **Elder**: side-by-side of the `lob` draft vs `howl`; code run.
6. Orderly, Weaver extras, eel front head, the Mind: later, each needs Yan's drawing or an explicit budget OK.

## 6. Decisions needed from Yan

1. May I do the **free code-only art batch** (anchor tables, holds, overlays, flashes) for all hazard bosses first? (Recommended. No credits.)
2. **Ferryman:** do you want to draw/supply the two key poses (lantern-aim, deck-slam), have me spend Pixel Lab (I will state the exact cost first and need the dashboard balance for that boss), or ship with stand-ins and judge in Unity? Un-pause the Ferryman hazard patch (`/mnt/project-files/wip/ferryman_hazard_wip.patch`) now or after (1)?
3. **Pixel Lab balances:** can a PC thread (with the token) read the per-boss spend and current prices? I could not verify any Pixel Lab price from the cloud.
4. **SpriteCook** has 2 credits and cannot generate anything: top up, or treat it as closed?
5. Are baked FX on the Specimen's `orbs`/`mind` strips acceptable, or should those frames be avoided?

## 7. What I did not check
Nothing was run in Unity. Per-frame anchor detection was tested only on the Ferryman's lantern (colour match on the exported strips). I did not read the marker tint/scale code path. Pixel Lab prices are from our own ledger, not the live price list. Frame counts and clip names come from `BossArt.cs` and the strips on disk (the `bosses_v3` working folders have extra frames).
