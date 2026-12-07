# The Mind Weaver (Tier 5 boss) - design for Yan's approval

DRAFT v2, 2026-12-06 (Yan's answers folded in, see section 12). **BUILD STATUS 2026-12-07 (WORK_LOG 9lo-9lw): puppets, pull, residue, the phase 3 web with heart strands (simplified: her attacks do not yet use the web), sounds, damage wear, co-op snapshot are now built; still open: her end/drop, the real story entry, HP tuning, unique poses. Older status (9lo): first slice done in `WeaverBoss.cs`: thread core, phase 1 moves, loom, snare, melee cutting, Testing Ground entry. Not yet: puppets, pull, residue, phase 3 web, net mirror, art, sounds.** **Design only: no code written, no art credits spent.** Yan agreed the sketch in chat ("sounds good"); this
turns it into numbers and a build plan. Every number is a first guess in the same units as `BrainBoss.cs` (tiles, seconds, damage per
`Hurt`) and is meant to be tuned in Unity. Roster entry: `BOSS_ROSTER.md` #6 (Lattice Foundry, Synthesis Level, the Coil Hall).
Puppets as adds: Yan's pick ("Husks on threads; cutting a thread frees/stuns the Husk"). The small Mind Weaver stays out of every pool.

## 1. The idea in one paragraph

A bullet-hell fight like the Brain in the vat, but the "bullets" are **lines**. The Weaver stands (mostly) still at one end of a round
hall and spins threads between anchor points in the room. Every thread has the same three beats, so the player learns one rule and then
reads every pattern with it: **TELEGRAPH** (a faint dashed line says where it will be) -> **TAUT** (the line snaps tight, bright, and hurts
anything it touches) -> **SLACK** (it sags, goes grey, harmless; later phases leave some behind as slow, sticky hazards). The dive (Space,
i-frames) passes through a taut thread exactly like it passes through the Brain's orbs. Cutting is the new verb: shoot or slash a thread
and it parts, which stuns a Husk puppet it holds, opens the Weaver for damage, or clears a lane in phase 3.

## 2. What is reused from the Brain (BrainBoss.cs)

| Brain framework piece | Used here |
|-|-|
| `Fight` (Phase, Moves, Bag, Next, Drained, Stage), `Move` (Kind, WindUntil, DoneAt, Count), `Tick`, `Act`, `Done` | Same loop in a new `WeaverBoss.cs`: one move (two from phase 2) per volley, shuffled bag that grows each phase, `Gap(f) = 2.2 - 0.3*Phase` s between volleys |
| Wind-up then release (`ArtRow` shut-eyes rows, `CombatFx.Push("charge"/"release")`) | The Weaver's cast frames play as the tell: cast 1-2 = winding, cast 5 = release (see section 8) |
| `Hurt(p, dmg, what)`, `Rt.Untouchable(p)` (dive), `Rt.MoveBy` (shove/drag), `LaserHitGap` 0.6 s per-player re-hit lockout | Thread damage, dive immunity and the same 0.6 s lockout so a taut line can't tick you to death |
| Beam sweep maths (`SweepBeams`: angle, wall-stop length, point-to-line `off` test) | A thread is the same test with two endpoints instead of one origin |
| `CoverHp` / `Pulse` / `Throws` (props torn up) | Optional: the Coil Hall's coils and machines are the anchors; the crack pulse is re-skinned as a thread "ripple" |
| Phase cracks at 75/50/25 %, `OnDamaged`, `HitStop`, stagger FX, `GameLog.Event` lines | Phase changes at 70 / 40 % (3 phases), same stagger + a log line |
| `Boss.SplashTitle/Sub`, `HudView.Boss.cs` bar, `BossArt.cs` clips, `Boss.DamageScale`, `CoopScale` | Standard boss plumbing; HP solved with `tierttk` to the Tier 5 target (410 s, `WORK_LOG` 9bi) |
| `Husk.Shamble` (500 HP, club, slow) | The puppets |
| Escape ending + story flag (`brain_escaped`) | Not reused: the Weaver dies (see open questions) |

Dodge bosses are host-side (`Rt.WorldTick`); the Weaver follows suit and gets a `NetWorld` mirror like the other bosses (section 9).

## 3. Arena: the Coil Hall

The room already exists: `dungeon_plans.py lattice_foundry_lower`, `p.room(24, 14, 25, 20)` = **25 x 20 tiles**, three dead power doors
(N, W, S; the east wall is solid), the Cell Synthesizer `Y` at the middle (36,24), eight coils `m` at (31,19) (41,19) (29,24) (43,24)
(31,29) (41,29) (36,18) (36,30). Scale check: the Brain's room is smaller; 25x20 is big enough for 8-tile cradles.

- **The Weaver** stands at the east end, on the solid east wall side (about x=47, y=24), facing west. She is *not* a chase boss. 163x294 px
  is about 5 x 9 tiles at the game's 32 px per tile; she fills the east wall, like the Brain fills its vat.
- **Anchor points** (where threads attach): the 8 coils, the Synthesizer, 6 *wall hooks* (brass eyelets drawn on the north and south
  walls and the doors, x = 26, 32, 38, 44 on y=14 and y=33) and the Weaver's own two hands. Anchors are named entries in `WeaverBoss.Anchors`,
  built from the plan's `m` tiles + a fixed list (so the room can be re-planned without code changes).
- **Floor anchors** for the loom (phase 2-3) are not tiles: they are *plates* (8x8 px brass studs) drawn on the floor at the edge
  rows (y=15 and y=32) and the columns x=25 and x=45. They are not obstacles.
- **Cover**: coils are solid (rounds don't pass). Decision: **coils are indestructible** here. The fight is about
  reading lines, not about stripping cover; the Brain's whole "cover has HP" system is not reused. (Open question 3 if Yan wants it.)
- **Doors stay shut** during the fight (as the Brain's room: nothing walks in, nothing walks out).
- Lighting: the coils glow (copper, warm); the threads are the brightest thing in the room so they stay readable under `Vision.Light`.

## 4. The thread: data, life, collision, drawing (lines, not sprites)

### 4.1 Data

```
class Thread {            // one segment; polylines are several Threads sharing an Id
  int Id; string Kind;    // lash | cradle | loom | snare | puppet | residue
  Pt A, B;                // endpoints in tile units (float); either may be a moving point (a player, a Husk, the Weaver's hand)
  float BornAt, TautAt, SlackAt, GoneAt;   // the 3 beats are absolute times (Time.time), like Beam.Until
  string State;           // telegraph | taut | slack   (derived from the times; stored for the snapshot)
  float Width;            // half-width in tiles for hit test: 0.22 taut, 0.15 residue
  int Damage; float SlowMul;   // damage on touch; residue instead slows
  bool Cuttable; int Hp;  // cutting: Hp > 0 = a thread you can cut (knots, puppet cords, loom strands in phase 3)
  Player Aim; Husk Puppet;
}
```
`WeaverBoss.Threads` is a plain list like `BrainBoss.Orbs`; it is cleared in `Reset()` and on phase change like `Moves/Beams`.

### 4.2 Life of every thread (the one rule the player learns)

| Beat | Looks | Does | Default length |
|-|-|-|-|
| TELEGRAPH | 1 px, pale violet, dashed, slowly pulsing; the Weaver's hand glows at its origin; a low hum | nothing | **0.9 s** (Brain: orb wind-up 0.65-0.85, laser 1.0; a line has no travel time, so it gets the long end) |
| TAUT | 2 px, white-pink core, bright, a shiver; a bright "twang" at the snap | `Damage` once per player per 0.6 s on contact; dive = immune | **0.35 s** for lashes/loom, **1.4 s** for a closing net |
| SLACK | 1 px, grey-violet, sagging into a curve, fading | nothing; in phase 2-3 some become **residue** (see 4.5) | 0.8 s |

Phase 3 shortens the telegraph to 0.75 s on repeats of a pattern the player has already seen in that fight (never below 0.6 s; "no hit
without a tell", same fair-scare rule as the eel).

### 4.3 Collision

Lines, not sprites. Per frame, per player (and per Husk puppet for friendly-fire cuts, section 6): distance from the player's footprint centre
(`Ballistics.Pos(p)`) to the segment AB, exactly the laser's `off` test generalised:

```
t = clamp(dot(P-A, B-A) / |B-A|^2, 0, 1);  d = |P - (A + t(B-A))|;   hit if d <= Width + 0.3   // 0.3 = player half footprint
```
- Only in state **taut**, and not if `Rt.Untouchable(p)` (dive / execution), and not if `LaserHitAt`-style lockout (0.6 s) is active.
- **Walls**: a thread is *authored* between two anchors, so it never needs wall clipping; sweeps (lash) clip their length to the first Solid/Door
  tile with the same 0.25-tile stepping loop as `SweepBeams`.
- **Moving endpoints** (snare ring, puppet cord, lash tip) just update A/B every frame before the test; swept area is covered by testing at
  `dt` steps of at most 0.25 tile of tip travel (same as the beam loop), so a fast tip cannot skip a player.
- **Cutting (Yan, 2026-12-06: melee only for now)**: a `Cuttable` thread is cut only by a *melee swing* whose arc (`Melee.cs` / `HeldPoseMath.MeleeFrame`) overlaps AB (segment vs the swing's arc/box, the same test the melee hit uses). **Rounds pass through threads and do not cut them**; explosives and fire do not cut or burn either. Parked as later options, not designed: round cutting, burning (incendiaries, fire pools, coil arcs).
  Each cut takes `Hp` hits (knots 1, puppet cords 3, phase-3 strands 6). Non-cuttable taut threads are not cuttable at all, so a net can't just be swung away (that would delete the cradle and snare moves). Because only melee cuts, **every cut puts the player in reach** of a thread (and of puppets): cuts are a risk, which is the point; knots and cords are placed within 2-3 tiles of the thing they hold, and a cut swing counts as an attack (can be done in a dive's recovery).

### 4.4 Rendering

Reuse what `CombatFxView.cs` already does for the Brain (`Line(angle, len, width, colour)` pooled sprites for beams and cones, lines 699-737):
- A pooled quad per thread segment, a 1x1 white sprite stretched and rotated between A and B (no per-thread texture). Dashes for telegraph =
  a tiled 4-on/4-off 1xN strip texture with UV scroll. Taut = two quads (2 px core + 4 px low-alpha glow).
- Slack = a 3-point polyline with a sag offset that decays; drawn as 3 quads.
- Draw order: above the ground and shadows, **below** units (player and Husks y-sorted over it), except the lash tip glow, which is above.
- **Anchors** draw as knot sprites (small) at both ends of every thread so the player sees where lines are *tied*; a taut line shows a small
  brightness burst at its ends on the snap.
- Colour: telegraph and slack are low-contrast, taut is the highest-contrast element on screen (like faction colours must stay readable:
  lighting may darken threads, never recolour them: taut = warm white-pink always).
- Cost: at most 40 live threads (cap per volley and `Gap`), so at most ~120 quads; pooled, the same order as the Brain's 40-orb rings.
- Pixel look: for stepped, hard-pixel lines (matching the rest of the game's pixel art) the quad is snapped to the pixel grid in the shader/camera
  pixel-snap the game already uses; no antialiased lines.

### 4.5 Residue (the slow hazard)

When some threads go slack in phase 2-3 they become `Kind = "residue"`: a grey, slightly glistening line that stays for **9 s**
(then fades 1 s). Touching it does **no big damage**: `SlowMul = 0.55` (movement 55 %, applied through the same hook a bleed/stagger
uses on `Rt.State`) for 1.5 s and 40 damage once per second ("sticky"). Dive passes through it. Residue is **cuttable (1 hit)** and
a cut residue strand is gone. At most 10 residue threads at once (oldest vanish first) so the room never becomes unfair.

## 5. Attacks

Brain-equivalent wind-up per move = the Weaver's cast tell (0.65-1.0 s) *plus* the thread's own telegraph. Damage in Brain units
(orb 100, bolt 130, laser 120, throw 180, crush 220). Thread numbers that matter for fairness (**minimum gap 1.6 tiles** between two taut
lines unless the gap is a dive-only gap) are harness checks (section 10).

| # | Move | What happens | Numbers (guesses) | Phase | Counter |
|-|-|-|-|-|-|
| 1 | **Lash** (single) | A thread whips from her hand through your current position to the far wall, one line; the tip is the front, the line stays taut 0.35 s | tell 0.65 s (cast 1-2) + telegraph 0.9 s (line fixed on where you stood at lock-in, locks 0.3 s before taut so you can still move away); damage **120**; length to wall | 1 | step sideways, or dive |
| 2 | **Fan** (3-5 lashes) | The Brain's "aimed" volley with lines: 3 lashes 14 deg apart at you (5 in phase 3) | damage 100 each; 2 volleys in phase 2+, 0.5 s apart | 1 | go between |
| 3 | **Sweep lash** | One thread pivots round the Weaver's hand like the 5th cast frame: a 110 deg arc, sweeping at 70 deg/s (Brain laser 105 deg/s, slower because it is a *wall* of line you can't dodge by position, only by timing or the dive) | telegraph = the whole arc's two end lines glow 1.0 s; sweep ~1.6 s; damage **140**, one hit per player per sweep; phase 3: a second, reverse sweep after 0.7 s | 1 | dive, or hide behind a coil (lines stop at solids) |
| 4 | **Cat's cradle** (net) | 6 anchors on a ring r=9 around you (wall-clipped to room) tie into a star net (chords, each anchor to the third next). It telegraphs as the final lines (dashed), snaps taut, then the ring **closes** r 9 -> 3.5 in 1.4 s | telegraph 1.1 s; taut + closing 1.4 s; damage **110**, hit once per thread; the widest gap is always >= 1.8 tiles and rotates so there is always one cell to run to; phase 2: 7 anchors; phase 3: two nets one after another, the second offset | 1 (6 anchors) | run to a gap cell, or dive out |
| 5 | **Loom** | A grid of *floor-anchored* parallel lines: 8 lines across the hall, then it plucks them **one at a time** (row by row, 0.25 s apart, left to right or random order): each plucked line goes taut for 0.3 s. The plucks sound as a rising scale (rising pitch tells the order). From phase 2 the grid has columns too (a woven checker: 1 row of cells is safe, the safe row moves) | 8 rows, spacing 2.4 tiles (cell 2.4 minus line width = 2.0 safe); telegraph = all 8 dashed 1.1 s; then pluck 0.3 s each, order runs along the hall (easy to read); damage **100**; phase 2: 8 rows + 7 columns, plucked rows first then columns; phase 3 loom is *not* plucked: it stays woven (see phase 3) | 2 | stand mid-cell, or follow the scale |
| 6 | **Snare loop** | A thread loop (a ring of 12 segments, r = 4) falls around **each** player (nearest first) and **tightens** r 4 -> 0 over 2.2 s. Inside = safe now, but the loop is *taut* and cuts at the end: when r < 0.9 you are bound (rooted 1.5 s, 160 damage). | telegraph 0.9 s (a dashed circle on the floor, the Brain's close ring warn style); close 2.2 s; **break out**: dive through the thread (immune), or cut the loop with 3 hits (it has a visible knot where it ties, Cuttable, Hp 3); in co-op another player can cut it | 2 | dive out, or cut the knot |
| 7 | **Puppet pull** | A hooked cord shoots at **you** from the Weaver (single taut cord, thin, fast: telegraph 0.8 s on the line, taut at once): if it hits you (not diving) you're *hooked* and dragged toward a hazard at 1.8 tiles/s (Brain pull is 1.3): the hazard is the Weaver's **loom spindle** (burning hum, 220 damage "caught in the spindle" at the end) or a coil (phase 3, electric arc 160). **Cuttable at the knot** (the point where the cord is tied to the Weaver, 2 hits, or the cord itself 3 hits). Cut = you fall free, the Weaver staggers 0.8 s (damage window, section 7) | cord 0.12 s travel at 18 tiles/s; drag up to 6 tiles; cut = free + the Weaver takes a 0.8 s open window (x2 damage) | 2 | dive before it lands, or cut it, or have a friend cut it |
| 8 | **Puppets** | The Weaver strings 2 Husks (500 HP shamblers) in; each hangs from two cords to her hand. A puppet moves toward you at ShamblerStepMul 1.5. **Cut a cord (3 hits)**: the Husk is **stunned 3 s** (falls, can be executed/killed). Cut both: it dies. A living puppet's cord stays taut (and hurts you if you cross it), so they are also *moving hazards* | 2 husks (phase 2), 3 (phase 3, 4 in 4-player co-op), cords Cuttable Hp 3, stun 3 s, re-summon every 40 s if killed | 2 | cut -> stun -> kill |
| 9 | **Woven room** (phase 3) | See section 6: the whole hall is pre-strung with strands, you cut strands with melee to carve lanes | | 3 | cut (melee) |

**Bag growth** (Brain: `Refill`): phase 1 = {lash, fan, sweep, cradle}; phase 2 adds {loom, snare, puppets, pull}; phase 3 adds {woven room} and makes
every repeat shorter. Two moves at once from phase 2 (Brain's phase >= 2 rule), with the `Heavy` set = {loom, snare, pull, woven room} that
may never run together (same rule as laser/pull/scan).

## 6. Phases and thresholds

One HP pool (Boss.DamageScale / CoopScale as normal). HP: solve `tierttk` to the Tier 5 target (410 s) when built. Thresholds mirror the
Brain's phase table in spirit (it cracks at 75/50/25); three phases suit a bigger fight with a gimmick each, so **70 % and 40 %**.

**Phase 1 (100-70 %): simple lines.** Lash, fan, sweep, cradle. All threads go TELEGRAPH -> TAUT -> SLACK and vanish. No residue, no adds.
`Gap` 2.2 s. The player learns: dashed = coming, bright = hurts, dive passes it.

**Phase 2 (70-40 %): grids, sweeps, and what they leave behind.** Bag adds loom, snare, pull, puppets. Two moves at once (a sweep over a cradle is
**allowed**, a loom with a snare is not). Slack threads of the loom and the cradle become **residue** (slow, sticky, 9 s) so the floor fills with
slowing lines to dodge through: the cost of every dodge is now a position problem too. `Gap` 1.9 s. Crack at 70 %: the Weaver pauses, her
threads ripple outward (a pulse-like wave that re-skins `BrainBoss.Pulse`: all cuttable threads on screen snap, 60 damage if you're not diving).

**Phase 3 (40-0 %): the pre-woven room.** At 40 % she pulls the whole hall into a **web**: 14-18 *strands* strung floor to ceiling wall to wall
(authored per hall as `WeaverBoss.Web`, e.g. a "6 x 6 skein" of diagonals forming 9-12 safe pockets), all **taut but not killing: they hurt on
touch (80) and slow** like residue. Standing in a pocket is safe; lanes are carved by **cutting strands** (3-6 melee hits) **Her attacks now use the web**: lashes need an open line so a cut lane is
also a firing line for her, the sweep stops at strands (they are cover, ironically). Every 20 s she **re-strings** 2-3 strands (so lanes close).
A cut strand goes slack and vanishes.
Attacks in the bag: fan, sweep, cradle (inside the web, anchors snap to strand nodes), loom plucks along strand rows, puppet pull
(the drag runs *along* a strand to the spindle), snare. `Gap` 1.6 s, telegraphs 0.75 s on repeats.
**Damage windows:** cutting any "heart strand" (the 3 that run to her own hands, glowing) opens her for a **3 s double-damage window** (she
sags, the Brain's "bare brain" payoff) and each window has a 25 s cooldown. Cutting a **puppet's** last cord also opens a 1 s window.
Hit stop + stagger on every phase crack (reuse `Boss.HitStop`, `CombatFx.Push("stagger")`).

**Finish:** at 0 HP all strands go slack at once, she stops, hangs by her own threads for 3 s (the Brain's "still" stage), then they snap and she
falls; the story key/flag (open question 4).

## 7. Cutting threads: what it does (summary)

| Cut | Effect |
|-|-|
| a loop's knot / the loop (snare) | you are free; the loop falls slack |
| a puppet's cord | Husk stunned 3 s (one cord), dead (both), and the Weaver's open window 1 s |
| the puppet-pull cord or its knot | free; the Weaver staggers 0.8 s (x2 damage) |
| residue | removes one slow line |
| web strand (phase 3) | opens a lane; a heart strand = the 3 s x2 damage window (25 s cooldown) |
| thread cut while an ally is in it (co-op) | frees the ally; no friendly fire between players already (`Gunplay.Targets`) |
Non-cuttable: lash, fan, sweep, cradle (they exist for 0.35-1.4 s anyway), the loom's plucks .
Fire, explosives and bullets do **not** cut threads in this version (Yan: melee only for now). Electric coils: a thread that touches a coil arcs (phase 3 puppet pull's second hazard).

## 8. Art needed (no paid credits; this is what exists and what I would hand-draw or code)

Exists: the Weaver's 163 x 294 stand sprite (`mind_weaver_stand_1x.png`, also x16 preview) and **six cast frames** (`weaver/frames/mind_weaver_cast_1..6.png`,
780 x 1180 each: the 6-frame cast animation; the tween was already spent, 50 generations, Pixel Lab cap for Mind Weaver is **spent**) and a grid sheet.
Mapping (no new frames): cast 1-2 = the wind-up for every move; cast 3-4 = hold (the telegraph window); cast 5 = **the lash release** (the arm sweeps;
also the sweep-lash tell); cast 6 = recovery. Hurt/phase-crack and death stills are from the same sheet by code (flash, shake, tint, a rising float for
the death), and the unused small hand-built Mind Weavers (`mind_weaver_small_{a,b,c}.png`) stay parked.

New, all hand-built or code-drawn (Yan: free assets/recolouring allowed; pixel size is free):
1. **Thread rendering**: code only (stretched quads, section 4.4). No sprite.
2. **Knot / anchor sprites** (8x8 and 12x12, 3-4 frames: tied, taut-flash, cut): hand-drawn in a python generator like the other `ArtSource` props.
3. **Floor plates** for the loom (8x8 brass studs, 2 states) and **wall hooks** (brass eyelets, 12x12): same.
4. **The spindle** (the puppet-pull hazard): a 24x24 spinning spool, 6 frames, hand-built (cheap), in front of the Weaver.
5. **Puppet look**: the existing Husk sprites; cords are lines; an "unstrung" fall (code: the ragdoll that already exists for deaths).
6. **Residue** is the slack thread shader (grey, glistening highlight scrolling along it).
7. **FX**: existing pixelfx effects (`CombatFx.PxAt`): a spark for a cut, a flash on snap; maybe a new "thread snap" effect via the pixelfx skill (code, free).
8. **Sounds**, procedural like the Brain's (`ArtSource/audio/sfx.py`): a low hum for telegraph, a twang for taut (pitch by row for the loom scale), a wet snap for a cut,
   a rising scale for the loom, a creak for a closing net, a spindle whirr.
9. **Web strands** (phase 3): also lines, plus node knots.
Optional, **only with Yan's go and a stated cost**: a second pose (arms wide, "weaving") and a death pose drawn with Pixel Lab/SpriteCook. Not required for the fight.

## 9. Co-op (hard rule 9) and net

- Targets: every move picks per player (`Player.All`, alive and not downed): lash/fan aim at the nearest, cradle and snare run **once per player**
  (up to 4 simultaneously in 4-player, capped at 40 threads total), puppets chase the nearest player, pull hooks one player at a time (the others can cut it).
- Anyone can cut anything; damage windows apply to everyone.
- Net: `NetWorld` mirror like the duel bosses: snapshot (<= 1280 bytes, unreliable) carries the live threads as (id, kind, state, A, B as 1/16-tile shorts, width index): about
  10 bytes each, 40 threads = 400 bytes, plus the Weaver's pose and phase. The client never ticks the fight; it draws threads from the mirror, interpolating A/B,
  and runs the same render path. Cuts are decided on the host (melee is already host-resolved).

## 10. Harness checks to write with the implementation (not run now)

- Thread lifecycle (times, states, dive immunity, 0.6 s lockout); segment-vs-circle hit test (end caps, degenerate A=B).
- **Fairness**: for every pattern, over a simulated 2 s, there is a reachable standing cell or a dive window: min gap >= 1.6 tiles for loom and cradle, closing nets leave a path until the last 0.3 s; a bot (`bossprobe`, like the other bosses) must beat the fight with the standard dive.
- Cut tests (melee cuts; rounds, grenades and fire must NOT cut), Hp counts, puppet stun, the damage window cooldown, phase thresholds, co-op 2 players, a client mirror round trip.
- Performance: thread count <= 40, pool reuse, no allocation per frame in `Tick`.

## 11. Build plan (when Yan approves)

1. `Thread` list, the 3-beat life, collision, render (quads + dashes) with a Testing Ground entry `BOSS The Mind Weaver` and a test thread spawner (dev).
2. Phase 1 moves (lash, fan, sweep, cradle), fixed art mapping, sounds.
3. Phase 2 (loom, snare, pull, puppets, residue).
4. Phase 3 (web, heart strands, windows), phase cracks, death.
5. Net mirror, pt-BR lines, harness checks, `PLAYTEST_MIND_WEAVER.md` like the other bosses, work-log batch.
Each step is pushable to `realtime-proto`; nothing is run in Unity by me.

## 12. Yan's answers (2026-12-06) and what is still open

Decided:
1. **Dive always gets you through a net**: yes. The closing is the clock; no "too tight to dive" tail.
2. **Cutting is melee only for now**: bullets, explosives and fire do not cut (sections 4.3, 7). A melee weapon is therefore required for the puppet and web mechanics; a player with no melee weapon still has the dodge and can fight the phase-1 and phase-2 attacks and aim at the Weaver, but cannot free a snare except by diving. Check at build time that every player starts with a melee weapon (the Hunting Knife is in the starting kit; verify) and consider a fallback: a cut-free knot (if no one cuts a puppet cord, it slackens by itself after 12 s).
3. **Her end (dies or escapes) and her drop**: **TBD, Yan is not sure yet.** The build defaults to the fight ending at 0 HP with the 3 s hanging-by-threads stage and no flag; the story flag, the cache and the "psi perk" get filled in later without touching the fight code (a single `OnDefeated` hook).
4. **Puppets: 2 / 3 / 4 Husks at 500 HP**: "seems right".

Still open (small, no one is waiting on them):
- Do you want new weaving and death poses? The six cast frames cover the fight; new poses cost Pixel Lab generations (her cap is spent), so none are planned.
- Names and log lines for the phase-3 web are placeholders (English first, pt-BR table later).
