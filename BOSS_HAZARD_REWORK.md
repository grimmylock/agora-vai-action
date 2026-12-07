# Mutant bosses as hazard fights: the plan (2026-12-07)

**Planning only.** No code written, no Pixel Lab / SpriteCook credits spent, nothing run in Unity. Every cost is a guess in "batches" (S = 1, M = 2-3, L = 4-5 sessions of the size we have been working in).
Yan's direction (2026-12-07): *keep the human NPC bosses as parry/dodge duels; rework the mutant bosses into semi-bullet-hell, Binding of Isaac / Enter the Gungeon style fights like the Brain in the Vat and the Mind Weaver. Mutant sprites come from outside the engine, so they never feel physical and precise hitbox tuning failed; the only mutant fight that felt real was the old eel (parry-hold on the mouth, the grab, the attacks).*
Sources read: `CLAUDE.md`, `HANDOFF_2026-12-05.md`, `BOSS_MIND_WEAVER.md`, `BOSS_CONCEPTS_V3.md`, `BOSS_ROSTER.md`, `WeaverBoss.cs`, `BrainBoss.cs`, the boss files, `EelDeck/EelFightSpec/EelArena`.

## 1. Verdict: yes, with four conditions

The idea is right, and the reason is mechanical, not just taste. A duel needs the boss's *body* to be a precise physical object (reach, swing arc, a parry window that matches the pixels). A bullet-hell needs the *world* to be precise (lines, discs, lanes, timings that we draw in code), and the sprite only has to be a big, readable set piece. Hazards drawn in code are always exact, so the art pipeline stops being the weak link. The Weaver and the Brain already prove the frame: `Fight / Move / Bag / Gap / phase at HP threshold`, wind-up, release, recovery.

Conditions that keep it from going wrong:

1. **Do not build six more before the Weaver has been played.** Nothing of the Weaver has run in Unity (`ArtSource/TO_TEST.md`); the Brain ran once. If the telegraph / taut / slack language does not read on screen, we find out on one boss, not seven. Meanwhile we can build the shared kit and one cheap pilot (section 3, 7).
2. **Every hazard boss needs two ways to hurt it and room for both builds** (section 4). The Weaver's "cut with melee only" is the one place where a gun build is locked out of a mechanic; that is Yan's own call ("for now"), so it is a question (section 9), not something I changed.
3. **Keep one "contact" beat per fight.** The eel felt real because you touched it. A hazard boss loses that unless the world supplies contact: a cord you cut, a lamp you shatter, a reflector you turn, a rock you duck behind. Each boss below has one on purpose.
4. **Each boss gets its own verb**, otherwise they all become "dodge the lines" (sameness risks in section 8).

## 2. The shared kit (what we reuse, what we add)

What exists and is reusable as-is (cite: `BrainBoss.cs`, `WeaverBoss.cs`):

| Piece | Where | Use |
|-|-|-|
| Fight / Move / shuffled Bag / `Gap(f)` / `Heavy` (two heavy moves never together) | `BrainBoss.cs:37-48,207-233`, `WeaverBoss.cs:191-205` | the move director of every fight |
| Telegraph -> Taut/Danger -> Slack/Recovery, per-hazard times | `WeaverBoss.Thread` | the one rule the player learns |
| Dive immunity + 0.6 s re-hit lockout | `Rt.Untouchable`, `LaserHitAt`, `TautGap` | fairness |
| Segment-vs-footprint test | `WeaverBoss.SegDist` | lines and lanes |
| Beam sweep, cone scan, ring pulse, thrown objects, orbs | `BrainBoss` (Beams, Cones, Pulse, Throws, Orbs) | discs, rings, cones |
| Cuttable groups (Hp, melee arc test) | `WeaverBoss.Group`, `CutByMelee` | cords, hoses, knots |
| Hook / drag / mash | `WeaverBoss.Hook`, `VergerHook.cs`, Choir Grasp, Ferryman Hook | one drag mechanic instead of four |
| Weak point as its own unit | `SpecimenGrown.EyeDef` (a separate `Mutant`) | lamps, reflectors, the Grinder's crew, the IV bag: targets placed by code, not read off the sprite |
| Damage window x2 | `WeaverBoss.DamageMult`, heart strands | "exposed" state, a bonus window instead of a nerf |
| Phase cracks, hit-stop, splash card, boss bar | `Boss.HitStop`, `Boss.Splash`, `HudView.Boss.cs` | plumbing |
| Co-op snapshot block | `NetWorld.WriteWeaver/WriteBrain` | mirror pattern (clients never tick) |
| Fairness harness | `EelDodge.Run` (a simulated player on every safe tile must be able to escape every attack), `bossprobe` bot | generalise, see below |

**The problem to fix first:** Brain and Weaver are two forks of the same loop (658 and 536 lines, each with its own orbs/threads, its own net block, its own render path). A third and fourth copy would be expensive to keep right. Proposal (**kit, M**):

- `Hazard` list shared by all hazard bosses: one class with a `Shape` (Line, Disc, Ring, Cone, Lane/Rect), three absolute times (telegraph, danger end, gone), `Damage`, optional `Slow`, optional cut `Group`, optional moving endpoints. The Weaver `Thread` is the Line case.
- One `HazardFight` base: phases at thresholds, bag with growth per phase, gap, the Heavy rule, damage windows, the `OnDefeated` hook.
- One net block `WriteHazards` (shape, state, params, ~12 bytes each, cap ~40 = ~480 of the 1280-byte snapshot) and one render path (pooled quads, as `CombatFxView.Weaver.cs` does).
- The `EelDodge` idea made generic: `FairnessProbe(hazards, arena)`: every standable tile must have an escape or a dive window for every pattern. Pure logic, no Unity types, runs in the harness. This is the most valuable thing the scrapped eel leaves behind.
- **Do not migrate Brain and Weaver at first** (they are untested in Unity; changing them blind adds risk). Build the kit under the first new boss, migrate the old two afterwards if it paid off.

Standard hazard grammar for all bosses (the player learns it once): **dashed/pale = coming, bright/solid = hurts, grey/limp = harmless; dive passes through; minimum 0.65 s telegraph (0.9 s default, never below 0.6 s); no hit without a tell.** The tint of the telegraph is per boss (acid green, amber, lantern teal...) so a fight has its own colour, but the shape language is shared. Faction colours are untouched (rule 3).

## 3. Per boss

For each: what it is today, the signature arena mechanic ("verb"), arena fit, attacks (telegraph / danger / recovery), phases, how melee and gun builds both damage it, co-op, leftovers, cost. All numbers are first guesses in the Weaver's units (tiles, seconds) and need a Unity run.

Common to all (not repeated): one HP pool (existing `tierttk` HP targets stay as the starting point), phases at 70 / 40 % unless said otherwise, `Gap = 2.2 - 0.3 * phase`, 2 moves at once from phase 2 with the Heavy rule, hit-stop + stagger at cracks, co-op HP scale as now.

### 3.1 Pallid Elder (T1, Secret Cave, the Mutant Den) - the tutorial fight. Cost **S-M**
*Today:* `MotherHollow.cs`, a duel-frame caster that keeps 7 tiles away: Acid Beam, Acid Mortar, Howl (brood), Mortar Volley. Already half a hazard boss; it is also the first boss a new player meets, so it should teach the language.
- **Verb: the dark and the lanes.** Only his green maw shows outside your light (`Vision.Light`). The den's three dark niches are *lanes*: his Howl telegraphs one niche (dashed lane on the floor), then Prowlers charge down it (each is a small bullet you can kill or dodge). Brood becomes bullets, not a crowd you tank.
- **Arena fit:** the existing den; stalagmites as cover. Niches are authored landmarks already, so nothing spawns next to the player (rule 7).
- **Attacks:** *Acid Beam* -> a sweep (like the Weaver's), 1.1 s tell, 4 beats, 140 per tick-hit. *Mortar* -> a pattern of discs (cross, ring, a line walking toward you), blob lands 1.5 s after its ring appears, r 2. *Lane Howl* -> 1 lane (2 in phase 2), 0.9 s tell, 3 Prowlers per lane at 6 tiles/s. *Pounce is dropped*; phase 2 *Drag* becomes a lane dash through the den.
- **Phases:** 70 / 40 %. P2: he stops retreating ("the ground between you is his now"), double mortar; P3: lanes plus beam together.
- **Damage:** body always hittable (big hurtbox, no sprite precision). Exposed window: after a beam his mouth stays open 1.8 s (x2; existing `Open`). Melee reach: he must come to you or be baited: his Drag dash ends adjacent to a niche wall, stunning him 1 s = a melee window (and a gun window).
- **Co-op:** per-player aim for beam and mortar; lanes shared; Prowler count capped at 4 (existing cap).
- **Leftovers:** keep the clips, `px_elder_*` effects, the death clip. Drop his duel `Boss.Def` moves once the new loop runs.

### 3.2 The Gallery Choir (T2, Valley Mine, Miners' Rest) - the rhythm fight. Cost **M**
*Today:* `SingerBoss.cs` (class and flag keep the old Singer name). Since 2026-11-21 it is Yan's ChatGPT drawing: a dozen dead miners fused into one crawling mass, singing mouths along its back, three screaming faces with burning helmet lamps at the front, timber and a cart wheel grown through it. It crawls (not rooted). Moves today: Note, Grasp, Crush (parry), Scream, Chorus.
- **Verb: the 11 s beat** (the game's pulse). The mouths sing in time; a metronome pip on the boss bar; every attack lands on a beat, so the fight is a rhythm you read.
- **Arena fit:** the gallery corridor. It crawls toward you slowly, so the corridor is the lane and the timber props and carts are the safe pockets.
- **Attacks:** *Note* -> ring pulses from several mouths along its back (each mouth a source), with gaps; 1.2 s tell on the beat, 120; the Chorus is two rings offset by half a beat. *Grasp* -> the long arm as a lane/line, 1.0 s tell; a caught player is dragged (shared drag + mash) and the arm retracts on its own. *Scream* (P2) -> a cone/lane down the gallery, hide behind timber. *Crush* (parry) is replaced by a close slam disc.
- **Phases:** 70 / 40 %. The three faces carry the three lamps: each lamp is a small target (gun or melee); breaking one silences its mouth group (fewer ring sources) for 10 s and opens a window. All three out = the exposed phase.
- **Damage:** body, lamps; the timber pockets let melee stand next to it between pulses.
- **Co-op:** rings global, arm per player, metronome is host time.
- **Leftovers:** keep the clips; the parry Crush goes away.

### 3.3 The Ferryman (T3, Stranded Ferry, Car Deck) - lure and tide. Cost **M-L**
*Today:* `FerrymanBoss.cs`. Since 2026-11-21 it is Yan's anglerfish drawing: a drowned corpse with a split-torso mouth, rib teeth, four backward-bent limbs, a spine with a ship's lantern and a drowned face in the glass. Crawls, side on. Moves today: Bite (parry), Claw, Lure (the lantern dazzle: aim on the light = dazed), Hands; P2 Reel (drag), Double Claw. Not built: the dive and ambush from the water.
- **Verb: the lure.** The lantern on its spine is a lighthouse: a rotating cone (Brain scan style); you hide in the shadow of the cars or look away (aim off the light). Plus the **phantom lake**: the deck floods in bands that wash across (slow + drowned hands), cars and bumpers are dry islands.
- **Arena fit:** the car deck. No arena tilt (too costly).
- **Attacks:** *Lantern sweep* -> 100 degree cone, 1.0 s telegraph (the lamp glows), 60 degrees/s, dazzle 2 s + 90 damage. *Bite* -> a lunge lane across the deck (dive under; parry dropped). *Claw* -> a long-arm line. *Tide* -> a 3-tile band, 1.5 s dashed tell, then slow 0.55 for 3 s and hand discs. *Reel* (P2) -> the drag, mash to break.
- **Phases:** 70 / 40 %. P2 two bands and a two-way sweep; P3 the glass cracks: the lantern is a window target after each sweep. The face in the glass is part of its death scene.
- **Damage:** body; the lantern (a small target above the body, guns and melee) opens the window; dry cars are close-range pockets.
- **Co-op:** one lantern, per-player bite/claw aim, tide global.
- **Leftovers:** parry Bite goes; clips stay. Needs a water look for the tide (code, no paid art).

### 3.4 The Specimen, grown (T4, Secret Lab Gamma, Signal Room) - the cord and the eye. Cost **S-M**
*Today:* `SpecimenGrown.cs`, built on the Brain's moves (Orbs/Storm, Pulse, Pull, Pull-Pulse, Mind-Lash, Blink) plus **the eye as its own unit** on a cord that circles the brain and fires beams (sweeps in P2; shooting the eye off stops the beams). The brain keeps its distance and blinks. It is already mostly a hazard boss; the rework is smaller than the others, and the biggest risk is that it is "the Brain again".
- **Verb: reflect.** The beam is the one hazard that can be turned back: reflectors in the Signal Room (monitor glass, dish panels; to be authored in the plan, the earlier crystal pool belonged to an old location) bounce the eye's beam; you rotate or break them so a bounce hits the brain for a big fixed-percentage window. The cord is also a line the eye drags across the room (a moving hazard, telegraphed).
- **Arena fit:** the Signal Room, a lab room: open floor, consoles as cover.
- **Attacks:** *Eye beam* with 1-2 bounces (dashed polyline 1.0 s), *Orbs/Storm* as patterned discs/rings (existing code), *Pulse* ring with a gap, *Pull*, *Blink* with a landing disc telegraph, *Mind-Lash* (aim drift, kept as a status).
- **Phases:** 70 / 40 %. P3: two beams; reflectors reset every 25 s.
- **Damage:** body, the eye (own unit, gun or melee), a reflected beam.
- **Co-op:** the beam targets per player; reflectors synced as hazards.
- **Leftovers:** the Brain loop stays the parent; no puppets (the Weaver has them).

### 3.5 The Mind Weaver (T5, Coil Hall) - the reference, mostly built
Verb: **cut what holds you** (threads, puppets, the web). Built: thread core, phase 1-2, web, heart strands, co-op snapshot. Open: her end/drop (Yan), HP placeholder, the web attacks not yet using the strands, Unity run. Nothing in this plan changes her; she is the control experiment.

### 3.6 The Grinder (T5, Quarry Basin, Pit Floor) - build the cover. Cost **M**
*Today:* `ExcavatorBoss.cs` (class and flag keep the old Excavator name). The Excavator was scrapped (art style); since 2026-11-21 the boss is **the Grinder**, Yan's drawing of a huge blind toothed worm that ate a quarry crew and their digger (rusted spikes, boots and hands between its rings), side on, crawling. Moves today: Bite, Dig-Slam, Scoop (gravel), Burrow Rush, P2 Double Bite. Not built: the exposed crew as weak points, burrowing under the ground. A worm body is a long, soft silhouette, so hazards matter more than its hurtbox.
- **Verb: rubble and the burrow.** Every dig-slam leaves a rubble mound (cover that blocks lanes). The Burrow Rush drives straight down a lane and, if it hits a mound or the pit wall, it stalls and the exposed crew show: a window. The worm also can burrow: it vanishes into the pit floor and its path is shown as a moving ripple line, then it erupts at a marked disc (a new telegraphed move, replacing the unbuilt "burrow").
- **Arena fit:** the Pit Floor, a wide flat area; the crane rig and the crew's wreck are fixed cover.
- **Attacks:** *Bite* -> a close lane lunge, 1.1 s tell; *Dig-Slam* -> a disc where you stood (r 2) leaving a mound; *Scoop* -> gravel on 3-5 marked spots; *Burrow Rush* -> a 3-tile lane, 8 tiles; *Burrow and erupt* -> a rippling line then an eruption disc; P2 *Double Bite*.
- **Phases:** 70 / 40 %. P3 two ripples at once; mounds are buried by new slams.
- **Damage:** body; the **exposed crew** along its rings (3 small targets, gun or melee) each open a window; a stalled rush = a 4 s window.
- **Co-op:** the rush targets the nearest player; ripples and mounds are shared hazard state.

### 3.7 The Orderly (T6, Hospital Morgue, Autopsy Theatre) - the biggest job, built later. Cost **L**
*Today:* `OrderlyBoss.cs`. Since 2026-11-21 it is Yan's insect drawing: a patient stretched into a mantis, bone-saw blade arms, a body bag fused over the back like wing cases, six forearm legs, a face on its belly, an IV pole with a bag of dark blood on its back. Moves today: Saw (parry), Chop, Grab, Tube Lash, Drip, Saw Rush (+ a stalk stage). Yan's playtest called it unusable; **he asked for it to wait** (it will take a lot of work).
- **Verb: lights out.** The morgue lights die at P2 and you read the room by saw sparks and dashed telegraphs. Cold drawers along the walls slide out as lane gates; steam vents in a floor grid.
- **Attacks:** *Gurney roll* (bouncing bed lane), *Saw drag* (a spark-trail line that lasts 2 s), *Steam vents* (a 3x3 disc pattern in order), *Tube Lash* as a line, *Saw Rush* as a lane. Grab becomes a lane hit that drags (shared drag).
- **Phases:** 70 / 40 %; P2 lights out; P3 two saw trails.
- **Damage:** body; the **IV bag** on its back (a target, existing 55000 HP) stops its healing (Drip is kept).
- **Co-op:** gurneys target a player each; darkness per player light.
- **Leftovers:** parry Saw, Grab as slab slam and the stalk stage go.

### 3.8 Not in the first wave
- **Elder Gaunt (T3, `GauntBoss.cs`):** kept as is (Yan, 2026-12-07: basically ready as a fight). No change in this plan.
- **Preacher (T4):** a human NPC boss and a wave fight: he fights alongside a horde of human enemies in the Barrier defence mission (Yan, 2026-12-07). Not part of this rework; stays as is.
- **Blight Brute / Verger beast:** out of scope (Yan, 2026-12-07: the Verger beast is scrapped, the Blight Brute is no longer a boss). Nothing to rework.
- **The Mind (T7, final boss):** the natural last piece. A living arena that uses every verb (walls, husks, threads, the pulse). Build last, with the ending, **L**.
- **The eel (deck version, parked):** see section 6; a strong later candidate for the kit.

## 4. Melee and gun builds both get a route (rule for every boss)

1. **Body**: always hittable, full damage, a generous hurtbox (one big ellipse per boss; no per-frame tuning, which is the part that failed). No "invulnerable unless" gating: damage is never switched off, only boosted in windows.
2. **Windows**: each boss has an "exposed" state (x2 damage, 3-6 s; the Weaver's heart-strand pattern) opened by a **mechanic with two routes**: ranged (shoot a lamp, reflector, crew member or the IV bag) and melee (strike the same target up close / stand in a safe pocket). Cost to the player is symmetrical: ranged is safer and slower (more hits), melee is faster but inside the hazards. (Not every boss needs a hazard that stays until cut: the persistent-until-cut idea is the Weaver's alone; elsewhere the target only opens a window, and every hazard expires on its own.)
3. **Safe pockets**: every arena has a close pocket (dead zone under the boom, an alcove, a dry car) so melee can fight next to him, and a far pocket so guns can stand off.
4. **Check the numbers**: boss HP was solved with the best *gun* (`tierttk`, `WORK_LOG` 9bi). The same harness should be run with the best melee weapon per tier before tuning, because hazard fights punish melee harder; adjust windows first, HP second (rule 6 was removed 2026-12-02, so HP may move, but windows keep the "tool, not nerf" feel).

## 5. Co-op (hard rule 9)

- Targets are per player (`Player.All`, alive and not downed): lashes, hooks and mortars aim at the nearest or one each; global patterns (rings, tides, lanes) are shared.
- Host ticks the fight; clients draw from a mirror (the `NetWorld` pattern: they never tick). One generic hazard block replaces a block per boss, so the 1280-byte snapshot budget is shared and capped (about 40 hazards, ~480 bytes, plus the boss pose).
- Per-player duplicates (nets, snares, hooks) are capped at 40 hazards total, so 4 players do not turn it into a wall.
- Anyone can shoot/cut anything; windows apply to all. HP scale and `CoopScale` are untouched.
- Nothing in any of this has been tried over a real connection (same as today); the new block adds a client-mirror round-trip harness check per boss, like the Weaver's.

## 6. What happens to the leftover parry / grab / eel code

- **Boss.cs parry duel stays** (humans use it: Visor, Spool, King, Verger). Creature `Def`s are removed from `Boss.Registry` one at a time, only when their replacement runs, so harness checks and the Testing Ground entries keep working until then. No big deletion up front.
- **Break + execution finisher on creatures:** dropped (Yan: death scene only; finishers are for human bosses).
- **Drag/grab:** four copies (`VergerHook`, Choir Grasp, Ferryman Hook, Weaver Hook) collapse into one shared drag + mash; the Verger keeps his own (human duel).
- **The eel (Yan, 2026-12-07 correction: the deck version was never scrapped, it just did not work as a parry duel; the scrapped one was the older five-deep-pool Sump fight, already deleted 2026-12-01). Today: `EelArena.cs`, `EelDeck.cs`, `EelFightSpec.cs`, `CombatFxView.Eel*.cs`, `LakeEel.cs` (~960 lines), the `EelDodge` harness, the v2 Depths plans `ArtSource/plans/depths_v2_*.txt`, `EEL_FIGHT_SPEC.md`):**
  - The deck design (a platform, heads and tails slamming from the water, electrified ring, four poles) is already a hazard fight, God of War hydra style. Yan (2026-12-07): it already has the base, the fight just needs to work (it bugs a lot). So the plan is to fix it, not rebuild it; art needs are to be checked in the audit. Nothing is archived or deleted.
  - Generalise its fairness test (`EelDodge`) into the kit's `FairnessProbe`; keep everything else as is until Yan decides where the eel goes in the order (it has no sprite or animation yet, so it needs art before it can ship).

## 7. Build order (recommended)

| Step | What | Why here | Cost |
|-|-|-|-|
| 0 | **Yan plays the Weaver and Brain** (`TO_TEST.md`) | decides whether the language reads | Yan |
| 1 | Shared kit: `Hazard` shapes, `HazardFight`, hazard net block, generic `FairnessProbe` | everything below needs it; built under step 2, not before | M |
| 2 | **Pallid Elder** | first boss a player meets, art and clips exist, already ranged, cheapest proof the kit works | S-M |
| 3 | **Deck eel: fix the fight** (Yan: it has the base, it bugs a lot) | already built, only needs to work; audit first | S-M |
| 4 | **Gallery Choir** | distinct verb (rhythm), a slow crawler in a corridor, lamps test the "two routes" rule | M |
| 5 | **Grinder** (the worm; the Excavator was scrapped) | rubble and burrow verbs, tests exposed-crew windows | M |
| 6 | **Specimen, grown** | already half hazard (eye on a cord), reflect verb | S-M |
| 7 | **Ferryman** | needs a tide/water look and a lantern cone | M-L |
| 8 | **Orderly** | hardest (darkness, gurneys, vents); Yan: it waits | L |
| 9 | **The Mind (T7)** with the ending | uses every verb | L |
| later | migrate Brain/Weaver to the kit | optional | S each |

Total about 14-20 batches; roughly 5 batches get three bosses and the kit. **Alternative:** worst-first, move the Orderly to step 3 (it is the one that is broken today). I recommend not doing it before the kit has two bosses proven, because it is also the hardest.

**Decided (Yan, 2026-12-07): the next work is finishing the Mind Weaver and the Pallid Elder on the shared kit. Everything else, the Orderly included, comes after.**

## 8. Sameness risks and how each is handled

| Risk | Handling |
|-|-|
| Every fight is "dodge the lines" | each boss owns a verb: Weaver cut, Choir rhythm, Elder light/lanes, Ferryman gaze/tide, Specimen reflect, Grinder rubble and burrow, Orderly darkness; the verb is also the second damage route |
| The same shapes everywhere | each boss owns a shape: Weaver lines, Choir rings, Elder lanes, Ferryman rotating cone and bands, Specimen bouncing beams, Grinder discs and a lane charge, Orderly bouncing bodies and a vent grid |
| Round arena, boss at the wall, every time | mix rooted (Weaver) and mobile (Elder, Choir, Grinder, Specimen, Ferryman); corridor (Choir), field (Elder, Grinder), room (Specimen), deck rows (Ferryman), room with gates (Orderly) |
| Same HP/phase rhythm | 70/40 is the default; the Elder and Specimen can use 3 phases with different gimmicks, the Choir 2 phases + a finale |
| Puppets / cords / drag repeat | puppets only for the Weaver; cords for the Weaver and Ferryman (different purpose); one shared drag |
| Bosses stop feeling like a threat | keep one contact beat per fight and a real body hit target (section 1 condition 3) |
| Humans and mutants read the same | duels keep glints and parry windows; hazard fights use floor marks only. Name the language once in the splash card |
| Telegraph clutter at 4 players | cap 40 hazards; per-player patterns thinned in co-op |
| The audio gets samey | each boss gets 3 own sounds (procedural, `sfx_bosses.py`), a different "danger" cue |

## 9. Open questions for Yan

1. **Scope (answered by Yan, 2026-12-07):** Ferryman and Orderly are mutants and in; the Elder Gaunt stays as is, the Preacher stays as a human wave fight, the Verger beast is scrapped and the Blight Brute is no longer a boss.
2. **Cuts (answered by Yan, 2026-12-07: not every boss needs a permanent-unless-cut hazard):** cutting stays the Weaver's own verb. Other bosses use only timed hazards that expire by themselves; where a boss has a small interactive target (lamp, hose, crystal, Ferryman's rope, Choir hands), it is a window opener, not a hazard you must clear, and guns and melee can both hit it. Weaver cords stay melee-only until Yan says otherwise.
3. **Finishers (answered by Yan, 2026-12-07):** hazard bosses get a death scene only; finishers and executions are for human bosses. A drained stage like the Weaver's hang or the Brain's still stage is fine as the death scene.
4. **Order (answered by Yan, 2026-12-07):** finish the Weaver and the Pallid Elder first (kit built under the Elder); the Orderly waits, it will take a lot of work. The rest follows the table in section 7.
5. **The deck eel (answered by Yan, 2026-12-07):** it already has the base; the job is to make the fight work (it bugs a lot today), not to rebuild it. Planned right after the Weaver and the Pallid Elder: first a bug audit of `EelArena/EelDeck` and the Testing Ground entry (I have not read its bugs yet), then the fixes, using the kit's fairness probe where it helps.
6. **Colour per fight (answered by Yan, 2026-12-07):** colour-coded per boss is fine; the exact colours are to be decided later (the ones named in this doc are placeholders).

## 10. What I did not check

All code references are from reading the repo; no harness, no Unity. Numbers are guesses. The first draft of the Choir, Ferryman, Specimen, Grinder and Orderly sections used the older `BOSS_CONCEPTS_V3.md` concepts; they were rewritten on 2026-12-07 from the boss files' headers and WORK_LOG 9aj-9ar, still not from a run. Costs are rough.
