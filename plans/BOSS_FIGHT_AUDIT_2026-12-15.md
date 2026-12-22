# Boss fight audit, 2026-12-15 (creature / hazard bosses + the Scrap King question)

Scope: Pallid Elder, Gallery Choir, Ferryman, Specimen, Grinder, Orderly, deck eel (code read), plus Yan's Scrap King report. The other audit thread covers Weaver, Brain, Gaunt, Preacher, Brute and the human duel bosses (`BOSS_FIGHT_AUDIT_2026-12-15_part2.md`). Hitboxes ("only the feet are hit") belong to the `Fix boss hit area at sprite feet` thread and are NOT touched here.

**What this audit is and is not.** Nothing here was run in Unity. Everything marked VERIFIED came from the harness (`dotnet /tmp/test.dll bossaudit`, new in this batch, and `bossprobe`) or from a cited line of code. Anything about how a fight *looks or feels* (animation sync, VFX, readability) cannot be checked from here and is listed as UNVERIFIED. Full harness: ALL CHECKS PASSED before and after the fixes.

## The new probe

`dotnet /tmp/test.dll bossaudit [boss] [seconds]` stands a motionless player 3 / 7 / 12 tiles from each duel boss for `seconds`, boss health stepped 95% -> 60% -> 30% so every phase runs. It prints per boss and range: every move started, hazards made vs hazards that ever hurt someone, time the boss could act and did not, share of time bullets get through, and moves that NEVER fired. `AUDIT_TRACE=1` prints each move with the boss's distance. Its limit: the player never moves, so it finds starved moves, dead hazards and stalls, not fairness or feel.

## Findings, ranked by how much they break the fight

### Fixed (one commit each, harness green)

1. **Pallid Elder: half of phases 2-3 could never happen (VERIFIED).** Acid Mortar, Mortar Volley and Light and Lane had `MinDist 4` (`MotherHollow.cs` Def). In phase 2 `KeepAt2 = 4` only steps him back when closer than 3, and the Den Rush ends adjacent to you, so he settles at distance 3 and the three moves are ineligible forever; he cycled Beam / Den Rush / Howl. Probe: Light and Lane 0 uses in 540 s, Volley 3 -> after fix every move fires. Fix: `MinDist 3`. Design side effect for Yan: more mortar rings in phase 2-3, as originally intended.
2. **Specimen: Pull and Mind-Lash hit a different area than they draw (VERIFIED by code).** The marker is a circle of radius `PullReach`/`MindRange` (`SpecimenGrown.Telegraph`) but the blow tested `CombatantUtil.Distance`, which is a square: a player standing at the square's corner (up to 1.4x farther than the circle) was pulled or lashed with no marker under them. Fix: both use the same Euclidean distance as the marker.
3. **Scrap King: swats bullets with no hammer (VERIFIED by code, `Boss.Deflects`).** Human duel bosses swat any round unless staggered, in an opening or changing. During Hammer spin the hammer is in the air (`KingHammer.Away`) but he still deflected. Now he does not. See the King section for the rest.

### Not fixed: needs Yan or is big

4. **Hit areas (shared, other thread).** Not assessed. One data point only: the generated hit profiles (`HitProfiles.cs` "boss:*") are cut at the same scale the boss is drawn (ppt 43 at 0.75, 19 at 1.7, 40 at 0.8, 38 at 0.85), so the shapes are not off by a scale factor. Two are thin: `specimen_v2` has mean half-width 0.50 tile on a 3.6-tile-wide drawing and the eye 0.43 on 1.9. Treat as a lead, not a finding.
5. **Elder's resting distance in phase 2 is a design question.** `KeepAt2 = 4` with the step-back threshold at `< 3` lets a Den Rush park him at 3. Beams and rings from 3 tiles are fair per the fairness probe, but if Yan wants phase 2 to feel like "the ground between you is his" this is by design.
6. **Orderly Tube Lash almost never fires.** 0 uses in 540 s at all three ranges (Pounce and Saw/Chop/Grab take the 4-7 tile band: `OrderlyBoss.cs` Def, `MinDist 3.5 .. LashRange 7`, Pounce weight 4 from 4 tiles). It matters because Tube Lash was the "ends free kiting" move; Pounce now does that job. Candidates: drop the Lash, or raise its weight / give Pounce a cooldown. Left alone: bf7df6e2 just rebalanced this boss.
7. **Specimen: 38-49 marker discs per 180 s never "hurt" (not a bug).** They are markers; the blow itself is a direct check at the strike (Pulse/Pull/Mind). Only the Blink disc hurts, and a stationary player 5+ tiles away never stands on it. Listed so nobody reads the probe column as dead hazards.
8. **Ferryman: Pounce (needs 5+ tiles) fires 0-1 times in 180 s, Tide/Rise rarely at range 3.** Cooldowns and the 5-tile gate; fine unless Yan wants the lane lunge seen more.

### Scrap King (Yan: "missing animations and hits from ranged")

- **Missing animations (VERIFIED, art/code gap):** the three new moves from 30a58629 (`Ground pound`, `Scrap throw`, `Hammer spin`, `Boss.cs` King Def) all use `Poses = {0}`, the Smash pose. There is no pound, throw or spin pose; the hammer leaves his hands only as a drawn spinning sprite (`KingHammer.Away`). That is a missing-art problem (no new `HeldPoseMath` poses were made), not a state bug.
- **"Does not take ranged hits" splits into two:**
  - *By design, unchanged:* Visor, Spool, King and Verger swat rounds except in openings. The probe: bullets get through 25% of the time for the King (Visor 21%, Spool 23%, Verger 15%). The new moves did not shrink that share; King is no worse than the others. If Yan wants more, raise `Open` on the new moves (1.6 / 2.2 / 2.6 s today).
  - *Fixed above:* the swat during the airborne hammer.
  - *Probably the shared feet-only hurtbox bug* (rounds that hit the upper body missing): not reproducible in the harness, which aims at the body centre; belongs to the other thread.

## Which problems are the generated sprites, which are code

Honest split, from what can be checked here:

- **Code, fixable (this audit):** unreachable moves (Elder), telegraph/hit mismatch (Specimen), swat with no weapon (King). All small. The probe found NO stalled state machines, NO hazards that never spawn, and NO phase that never starts in the six hazard bosses and the eel path it covers (phase 2 reached everywhere; every move fires after the Elder fix except the Orderly's Tube Lash). The co-op block already round-trips hazards for King, Choir lamps, Grinder body, Ferryman bands, Orderly; I added nothing new there.
- **Art-side (generated sprites), cannot be fixed by code:** the King's missing poses; the Grinder sprite needing new angles (Yan's own note); the Ferryman looking out of place; Orderly animation/hitbox disagreement (animation clips have a fixed hit frame, `BossArt` table, while hitboxes come from the idle clip only, so a pose that leans or lunges is never reflected in `HitProfiles`; the per-clip "boss:x|clip" profiles exist only for mother_hollow and ferryman at the places I looked).
- **Unknown until Unity:** anything about how readable the telegraphs are against the generated bodies. The code side of the "hazard fights" is consistent (telegraph = hit shape by construction, `Hazard.Hit` on the same shape); the complaint that they feel bugged more likely comes from the hit area and from the art not matching the hazards (e.g. beams start at the feet-based mouth offsets `MouthDX/DY` tuned by eye).

My judgement on "continue with generated sprites": the combat logic of the mutant bosses is in better shape than the complaints suggest and is mostly decoupled from the art (hazards are drawn in code). The art is the risky part: fixed-size clips with fixed hit frames, no per-pose hit shapes, and no way to add poses cheaply (the King shows the cost). A reasonable middle: keep the generated sprites as set pieces, keep the fights on hazards (which already ignore the sprite), and decide per boss whether the idle silhouette alone is acceptable as the hit shape once the hit-area thread lands.

## To check in Unity (also in `ArtSource/TO_TEST.md`)

Elder phase 2-3 mortar rings now appear (stand 3-4 tiles away); Specimen Pull/Mind reach matches the drawn circle (stand on the diagonal edge); King: shoot during Hammer spin, rounds should land.

## Not audited here

Deck eel (read only, not changed), Mind Weaver, Brain, Gaunt, Preacher, Brute, Visor, Spool, Verger, Marshal, Array Commander, Calm Voice (other thread). Marshal idled 90 s at range 3 in my first probe (`bossaudit Marshal`), worth a look by whoever owns the human bosses.
