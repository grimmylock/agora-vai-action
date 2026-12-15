# Boss fight audit, part 2 (2026-12-15)

Scope of this half: Mind Weaver, Brain in the vat, Elder Gaunt, Preacher, Brute, and the human duel bosses (Visor, Spool, Scrap King, Verger, Marshal Varga, Array Commander, Calm Voice).
The hazard creature bosses (Elder, Choir, Ferryman, Specimen, Grinder, Orderly, deck eel) are in `BOSS_FIGHT_AUDIT_2026-12-15.md`.
The shared hit-area-at-the-feet bug is owned by another thread; nothing here touches hitboxes.

Method, honestly: I read the boss files (`GauntBoss`, `Preacher`, `WeaverBoss`, `MarshalBoss`, `ArrayCommander`, `CalmVoiceBoss`, `SpoolBoss`, the `Boss.Tick` duel loop), ran the full harness (green at the start, `ALL CHECKS PASSED`) and
`dotnet /tmp/test.dll bossprobe all 2`. I did NOT play any of it in Unity. I saw only six still frames of Yan's Mind Weaver clip and the Ferryman screenshot. The bossprobe bot is crude (it only shoots in openings and parries on a fixed beat), so
"bot never broke him" is NOT evidence that a duel boss is unwinnable.

## Ranked findings (worst first)

1. **Shared: rounds only land near the feet of tall bosses (hitbox thread).** Not fixed here. Relevant evidence for the art question below: it shows on the Mind Weaver (Yan's own hand-drawn cast frames, not generated) and on generated-sprite bosses (Ferryman screenshot: the hit marker sits at the soles while the crosshair is on the chest). Same symptom on both art sources means the cause is the hit model in `Ballistics.cs`, not the pictures.
2. **Mind Weaver, design gap rather than a bug:** phase 3 web exists but her attacks do not use it; her end (`OnDefeated`) just removes her and sets `weaver_done`, no drop, no death scene; HP 214,600 is the Grinder's number as a placeholder. Not touched (design, needs Yan).
3. **Array Commander can soft-lock the shield.** While `_shield` is up he is immune until every add is dead (`ArrayCommander.Tick`). Unlike the Elder Gaunt (30 s) and the Preacher (15 s) there is no timeout, so one add stuck behind scenery means the shield never drops. The 3-minute song only adds spheres, it does not end the shield. Suggested: a 45-60 s shield timeout that triggers the tackle anyway. Design call, not changed.
4. **Preacher: Osei's radio line repeated on every pulse** (every 4.5-7 s for the whole fight, `Preacher.Tick`). FIXED: it plays once (`_radioed`, reset in `Reset`).
5. **Preacher shell skips a cycle on a big burst.** `crossed` can jump from 0 to 2 in one tick (one huge hit), then only one shell and one extra wave are made. Small, left as is.
6. **Elder Gaunt:** read through; phases (75 %, 40 %), shield timeout, wave hold, scream cone, slam disc, enrage and death cleanup all agree with their harness checks. No bug found by reading. Open risk only Yan can judge: after 40 % it never screams again and the only ranged answer is none, so a player who stays beyond 4.5 tiles meets only the combos.
7. **Marshal Varga:** cover trip, fan and dynamite state machine terminates (mode 1 has a 4 s cap, mode 2 a 7 s cap, fan ends itself). No stall found. Unverified: `FindSpot` needs real cover tiles in the Admissions Hall, so whether he ever leaves his desk depends on the map.
8. **Spool / Scrap King / Calm Voice / Visor / Verger** (plain `Boss.Tick` duels): no code defect found. Bot results (2 runs, not a verdict): Spool broken 183 s, Scrap King 217 s, Calm Voice 113 s; Visor, Verger, Array, Marshal not broken in 360 s by the parry-blind bot.
9. **Brain in the vat / Brute:** left alone, Yan says the brain works; the Blight Brute is an ordinary mutant (10,000 HP quest kill), not a scripted fight.

## Art or code? (for Yan's decision on generated sprites)

- The "hit only at the feet" complaint is code. The Mind Weaver proves it: no generated sprite is involved and it has the same bug.
- What generated sprites DO cost: every creature boss needs a hit silhouette (`HitProfiles`) cut from a frame and a clip table (`BossArt`), so any re-generation or re-anchoring silently desyncs art, footprint and telegraph (`ArtSource/boss_audit/`, `boss_fx_reach.py`). That is a pipeline cost, not a quality verdict.
- Verger and the brain, the two Yan trusts, are hand-authored/pose-driven (scythe poses, vat). That matches a pattern: fights built on a few authored poses with big readable tells work; fights depending on long generated clips need more per-clip fixing. This is an inference from the code, not a measurement.

## Fixed in this pass
- Preacher radio line once (commit "Preacher: radio line once").

## Not fixed, for Yan
Array shield timeout (3), Mind Weaver end/drop/HP (2), Gaunt long-range answer after 40 % (6).
