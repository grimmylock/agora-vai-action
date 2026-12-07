# Mutant bosses as hazard fights: the plan (2026-12-07)

**Planning only.** No code written, no Pixel Lab / SpriteCook credits spent, nothing run in Unity. Every cost is a guess in "batches" (S = 1, M = 2-3, L = 4-5 sessions of the size we have been working in).
Yan's direction (2026-12-07): *keep the human NPC bosses as parry/dodge duels; rework the mutant bosses into semi-bullet-hell, Binding of Isaac / Enter the Gungeon style fights like the Brain in the Vat and the Mind Weaver. Mutant sprites come from outside the engine, so they never feel physical and precise hitbox tuning failed; the only mutant fight that felt real was the old eel (parry-hold on the mouth, the grab, the attacks).*
Sources read: `CLAUDE.md`, `HANDOFF_2026-12-05.md`, `BOSS_MIND_WEAVER.md`, `BOSS_CONCEPTS_V3.md`, `BOSS_ROSTER.md`, `WeaverBoss.cs`, `BrainBoss.cs`, the boss files, `EelDeck/EelFightSpec/EelArena`.

## 1. Verdict: yes, with four conditions

The idea is right, and the reason is mechanical, not just taste. A duel needs the boss's *body* to be a precise physical object (reach, swing arc, a parry window that matches the pixels). A bullet-hell needs the *world* to be precise (lines, discs, lanes, timings that we draw in code), and the sprite only has to be a big, readable set piece. Hazards drawn in code are always exact, so the art pipeline stops being the weak link. The Weaver and the Brain already prove the frame: `Fight / Move / Bag / Gap / phase at HP threshold`, wind-up, release, recovery.

Conditions that keep it from going wrong:

1. **Do not build six more before the Weaver has been played.** Nothing of the Weaver has run in Unity (`ArtSource/TO_TEST.md`); the Brain ran once. If the telegraph / taut / slack language does not read on screen, we find out on one boss, not seven. Meanwhile we can build the shared kit and one cheap pilot (section 3, 7).
2. **Every hazard boss needs two ways to hurt it and room for both builds** (section 4). The Weaver's "cut with melee only" is the one place where a gun build is locked out of a mechanic; that is Yan's own call ("for now"), so it is a question (section 9), not something I changed.
3. **Keep one "contact" beat per fight.** The eel felt real because you touched it. A hazard boss loses that unless the world supplies contact: a cord you cut, a lamp you shatter, a crystal you turn, a rock you duck behind. Each boss below has one on purpose.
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
| Weak point as its own unit | `SpecimenGrown.EyeDef` (a separate `Mutant`) | lamps, hoses, crystals, sacs: targets placed by code, not read off the sprite |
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

### 3.2 The Gallery Choir / the Singer (T2, Valley Mine, Miners' Rest) - the rhythm fight. Cost **M**
*Today:* `SingerBoss.cs`, rooted wall; Note (knockdown + deafen), Grasp (drag 4 tiles), Crush (parry), phase 2 Scream and Chorus. Lamps as weak points and the face tearing open were never built. Static art = the least sprite risk of all.
- **Verb: the 11 s beat** (the game's pulse). A metronome pip on the boss bar; every attack lands on a beat, so the fight is a rhythm you read. Nothing else in the game has this.
- **Arena fit:** the Main Gallery is a long corridor: rolling wave bands travel down it, timber alcoves (existing cover) are the safe pockets. Needs a rock-frame mask so the painted rectangle's edges stop showing (known issue in `BOSS_CONCEPTS_V3.md`).
- **Attacks:** *Note* -> a ring pulse with 2-3 rotating gaps (the Preacher's pulse ring idea, gaps added), 1.2 s tell on the beat, 120. *Reaching hands* -> at 4-6 cracked spots hands push out of the wall (disc telegraph 0.9 s); a caught player is dragged toward the mouth (one shared drag) until the hand is shot or cut (hand = a small target with HP, melee or gun). *Scream* (P2) -> a lane/cone straight down the gallery, hide in an alcove. *Chorus* -> two rings offset by half a beat.
- **Phases:** 70 / 40 %. P2 lamps: the two amber lamps are targets; killing one blinds that side's hands for 10 s; both = the face tears open and the chest is the exposed target (x2, 6 s).
- **Damage:** body in the open face; lamps, hands are shootable *and* meleeable; the alcoves are close-range pockets (melee can stand next to the wall).
- **Co-op:** ring and lanes are global; hands one per player; metronome is host time.
- **Leftovers:** keep Singer clips; the Crush parry goes away; Rooted already exists.

### 3.3 The Ferryman (T3, Stranded Ferry, Car Deck) - gaze and tide. Cost **M-L**
*Today:* `FerrymanBoss.cs` duel frame: Thrust (parry), Hook (drag), Flare (don't look), Hands; P2 Row. Yan's playtest asked for "clearly mutant, not human-shaped" (task #17); the cone/gaze idea is already unique.
- **Verb: the lighthouse.** The lantern is a rotating beam (a cone sweep, Brain scan style); you hide in the shadow of the cars (cover) or turn away (aim off). Plus the **phantom lake**: the deck floods in bands (tide lines wash across, slowing, bright foam leading edge), cars and raised bumpers are dry islands.
- **Arena fit:** the car deck (rows of cars are the cover and the islands). No arena tilt (too costly and it moves everything): the tide band carries the "deck rows" idea instead.
- **Attacks:** *Lantern sweep* -> 100 degree cone, 1.0 s telegraph (the lamp glows), sweeps 60 degrees/s, dazzle 2 s + 90 damage (dive no help against the gaze, as now; cover does). *Boat-hook cast* -> a rope line thrown at you (thread rules), catches = drag to the rail; cut the rope (melee, 3 hits) or shoot the hook (gun, hook is a small target). *Tide* -> a band 3 tiles wide, 1.5 s tell as a dashed row, then water sweeps over the deck: slow 0.55 for 3 s and drowned hands (small disc hazards) grab; stand on cars/dry. *Row* (P2) -> a full-width sweep with one gap.
- **Phases:** 70 / 40 %. P2: two bands at once, lantern sweeps both ways. P3: the glass cracks, the lantern is the exposed target (x2) for 4 s after each sweep; the face-in-glass beat (concept) is part of the death scene.
- **Damage:** body; the lantern glass (shootable) and the rope (meleeable) are the two routes. The dry cars are melee pockets near him.
- **Co-op:** per-player hook; one lantern; tide global.
- **Leftovers:** Thrust/parry and `Flare` duel logic go; clips stay. Needs a water look for the tide (code, no paid art).

### 3.4 The Specimen, grown (T4, Deep Caverns, Crystal Pool) - mirrors. Cost **M**
*Today:* `SpecimenGrown.cs` on `BrainBoss` code with an eye target (`EyeHp 55100`), Lash, Skitter, Mind-Lash, Scream, Frenzy. Biggest sameness risk: it is "the Brain with legs".
- **Verb: reflect.** Four crystal clusters round the pool; its eye beam (the Brain's laser) bounces off crystals. You rotate/shatter crystals by shooting or striking them (they turn 45 degrees per hit), so the beam is steered back at its own body for big damage, or at its pool. It also drinks from the pool to heal (the concept's idea); a shattered crystal denies a drink.
- **Arena fit:** the island is round and open, perfect for bouncing lines. Water ring = the edge.
- **Attacks:** *Eye beam* with 1-2 bounces (line, 1.0 s tell as a dashed polyline), *stalk lash* lanes from the island edge, *skitter* dash (lane, 0.8 s), *Mind-Lash* (aim drift, kept as a status), *scream* (cone, P2). Husk puppets are **dropped** here (they belong to the Weaver, sameness).
- **Phases:** 70 / 40 %. P3: two eyes' worth of beams; crystals regrow every 25 s.
- **Damage:** a reflected beam hits for a fixed percentage (x3 an ordinary window), body and eye also hittable normally; crystals are shot or struck (both builds). "It remembers" becomes a cheap opener: it picks its first move from your last fight's most used weapon type (gun / melee) if we want it.
- **Co-op:** crystals are shared, the beam targets per player; mirrors are synced like hazards.
- **Leftovers:** keep the Brain loop as the parent; skip `PulseDamage/LaserDamage` duplication by moving to the shared kit.

### 3.5 The Mind Weaver (T5, Coil Hall) - the reference, mostly built
Verb: **cut what holds you** (threads, puppets, the web). Built: thread core, phase 1-2, web, heart strands, co-op snapshot. Open: her end/drop (Yan), HP placeholder, the web attacks not yet using the strands, Unity run. Nothing in this plan changes her; she is the control experiment.

### 3.6 The Grinder / Excavator (T5, Quarry Basin, Pit Floor) - build the cover. Cost **M**
*Today:* `ExcavatorBoss.cs` duel frame: Boom Sweep, Dig-Slam, Scoop, Track Charge. A machine has a solid, honest body, so it is the cheapest creature to keep real.
- **Verb: rubble.** Every dig-slam leaves a rubble mound (cover that blocks lanes). The Track Charge ploughs through the mounds and stalls on the pit wall = the cab opens (exposed window), so you steer his charge into the walls by where you stand and where the rubble is. Your cover is built out of his attacks.
- **Arena fit:** the pit floor is a large flat rectangle, ideal for lane charges; the crane rig and the overturned excavator are fixed cover.
- **Attacks:** *Boom sweep* around the cab: a wrecking arc with a **dead zone** next to the cab (hugging him is safe = melee pocket), 1.0 s tell, 140. *Dig-slam* -> a disc where you stood (r 2), leaves a mound. *Scoop-and-throw* -> rubble lands on 3-5 marked spots. *Track charge* -> a 3-tile-wide lane, 1.1 s tell, 8 tiles.
- **Phases:** 70 / 40 %. P2 the glass breaks and the husk driver is shootable; P3 the boom drags along the ground (a sweep that never lifts, you dive).
- **Damage:** body is huge; **hoses** (3, small targets on the boom, shoot or cut, each slows the boom) and the **cab glass** are the exposed routes. A stalled charge = 4 s window, any weapon.
- **Co-op:** charge targets the nearest player, the rest keep the sweep busy; mounds are shared state (small, sync as hazards).
- **Leftovers:** the "board its arm" idea stays parked.

### 3.7 The Orderly (T6, Hospital Morgue, Autopsy Theatre) - the worst fight today, so the biggest win. Cost **L**
*Today:* `OrderlyBoss.cs`, a huge parry duel; Yan's playtest called it unusable and "doesn't line up" (task #22; handoff 4). Duelling a 3/4-view giant on mismatched sprites is exactly the case Yan describes.
- **Verb: lights out.** The morgue lights die at phase 2 and you read the room by his saw sparks and the dashed telegraphs. Contact comes from the world: **cold drawers** along the walls slide out as lane gates (rows to dive or duck behind), steam vents in a floor grid.
- **Arena fit:** the Autopsy Theatre as a room with slabs (cover) and a drain grid.
- **Attacks:** *Gurney roll* -> a bed on wheels shoved across the room as a bouncing hazard (lane + 2 bounces, 1.2 s tell, 130; Gungeon feel), *saw drag* -> he drags the rail and leaves a spark trail line that stays 2 s, *steam vents* -> grid discs on a 3x3 pattern, going off in order (a pattern you read), *grab* removed (becomes the drag to the slab on a lane hit, shared drag).
- **Phases:** 70 / 40 %. P2 lights out + double gurney; P3 he unhooks the rail: two saw trails at once.
- **Damage:** body is huge; **the IV bag** on his back (existing, 55000 HP target, shoot or hit) stops his healing and makes him bleed (gives players a tool). Heals 6 % once per squeeze unless interrupted (kept).
- **Co-op:** gurneys target a player each; darkness is per player light (`Vision.Light` already per local player).
- **Leftovers:** parry/grab, the stalk stage (`StalkTick`) can be removed once the new loop runs.

### 3.8 Not in the first wave
- **Elder Gaunt (T3, `GauntBoss.cs`):** kept as is (Yan, 2026-12-07: basically ready as a fight). No change in this plan.
- **Preacher (T4):** a human NPC boss and a wave fight: he fights alongside a horde of human enemies in the Barrier defence mission (Yan, 2026-12-07). Not part of this rework; stays as is.
- **Blight Brute / Verger beast:** out of scope (Yan, 2026-12-07: the Verger beast is scrapped, the Blight Brute is no longer a boss). Nothing to rework.
- **The Mind (T7, final boss):** the natural last piece. A living arena that uses every verb (walls, husks, threads, the pulse). Build last, with the ending, **L**.
- **The eel (deck version, parked):** see section 6; a strong later candidate for the kit.

## 4. Melee and gun builds both get a route (rule for every boss)

1. **Body**: always hittable, full damage, a generous hurtbox (one big ellipse per boss; no per-frame tuning, which is the part that failed). No "invulnerable unless" gating: damage is never switched off, only boosted in windows.
2. **Windows**: each boss has an "exposed" state (x2 damage, 3-6 s; the Weaver's heart-strand pattern) opened by a **mechanic with two routes**: ranged (shoot the lamp / hose / crystal / hook) and melee (cut the cord / strike the crystal / stand in the dead zone). Cost to the player is symmetrical: ranged is safer and slower (more hits), melee is faster but inside the hazards. (Not every boss needs a hazard that stays until cut: the persistent-until-cut idea is the Weaver's alone; elsewhere the target only opens a window, and every hazard expires on its own.)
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
| 3 | **Gallery Choir** | static boss, distinct verb (rhythm), cheap art, lamps/hands test the "two routes" rule | M |
| 4 | **Excavator** | solid body, rubble gives the cover verb, tests dead-zone pockets for melee | M |
| 5 | **Specimen, grown** | extends the Brain code, mirror verb | M |
| 6 | **Ferryman** | needs a tide/water look and a lantern cone | M-L |
| 7 | **Orderly** | hardest (darkness, gurneys, vents); best done when the kit is mature | L |
| 8 | **The Mind (T7)** with the ending | uses every verb | L |
| 3 | **Deck eel: fix the fight** (Yan: it has the base, it bugs a lot) | already built, only needs to work; audit first | S-M |
| later | migrate Brain/Weaver to the kit | optional | S each |

Total about 14-20 batches; roughly 5 batches get three bosses and the kit. **Alternative:** worst-first, move the Orderly to step 3 (it is the one that is broken today). I recommend not doing it before the kit has two bosses proven, because it is also the hardest.

**Decided (Yan, 2026-12-07): the next work is finishing the Mind Weaver and the Pallid Elder on the shared kit. Everything else, the Orderly included, comes after.**

## 8. Sameness risks and how each is handled

| Risk | Handling |
|-|-|
| Every fight is "dodge the lines" | each boss owns a verb: Weaver cut, Choir rhythm, Elder light/lanes, Ferryman gaze/tide, Specimen reflect, Excavator rubble, Orderly darkness; the verb is also the second damage route |
| The same shapes everywhere | each boss owns a shape: Weaver lines, Choir rings, Elder lanes, Ferryman rotating cone and bands, Specimen bouncing beams, Excavator discs and a lane charge, Orderly bouncing bodies and a vent grid |
| Round arena, boss at the wall, every time | mix rooted (Choir, Weaver) and mobile (Elder, Excavator, Specimen); corridor (Choir), field (Elder, Excavator), island (Specimen), deck rows (Ferryman), room with gates (Orderly) |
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

All code references are from reading the repo; no harness, no Unity. Numbers are guesses. The Excavator, Ferryman and Orderly moves are read from `BOSS_CONCEPTS_V3.md` and the boss files' headers, not from a run. Costs are rough.
