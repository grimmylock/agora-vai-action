# Yet to test in Unity (Yan tests when home; Claude keeps adding)

Everything below is built and passes the offline harness but has NOT been run in Unity. Tick it off, or send what looks wrong.

## Mind Weaver (Tier 5, Coil Hall)
- [ ] Real flow: reach the Coil Hall (Lattice Foundry lower floor, behind the bus-switch doors). Step through any of its three doors (north, west, south): camera holds on her ~2.4 s, then the name card and the fight.
- [ ] She hangs over the Cell Synthesizer in the middle; whole sprite (about 8.4 tiles tall) fits the screen, no cut-off at the hall walls.
- [ ] Leave and come back mid-fight: she is whole again. After she falls (weaver_done) she does not return.
- [ ] Hitbox (size 8), her sounds (throw, taut, snap, hum, crack), wear sheets (darker at the cracks 70 % / 40 %).
- [ ] Threads: thrown tip from her hand, braided taut rope, slack yarn, hand origins on the sprite.
- [ ] Phase 3 web: touching a strand slows + hurts, melee cuts, cutting a heart strand opens her 3 s at x2 damage, strands re-string every 20 s. (Balance may be too harsh.)
- [ ] Co-op snapshot of the Weaver (threads, pose) on a client.
- [ ] Cell registration: the six cast frames do not jump on the skull between frames.
- [ ] Testing Ground > Weaver still works.

## Bosses and fights
- [ ] Wind-up speed fit: creature clips sped up (never below x0.55) so the hit lands with the move; 17 attacks changed. Does the animation still look right?
- [ ] Pallid Elder: strip alignment (feet on the line, no hop between idle/walk/beam/howl/hurt/death).
- [ ] Scrap King HP 24000 (was 5000): too long, too short?
- [ ] New Game / Load: no boss keeps its state from the last run (Rt.ResetBossState).
- [ ] Walk/idle stutter fix (`BossArt.MoveHoldSeconds`), Verger rite, Grinder/Ferryman lunge (a double movement?).

## Other
- [ ] Execution poses: gun executions and the shotgun head-off (commit 35f6b59).
- [ ] New lab floors: four code-drawn floors replace the green tile (commit a0d0717).
- [ ] Earlier: stutter fixes (ground re-bake, LOS, NPC A*, tick burst cap); [PERF] lines in the Console if it persists.
