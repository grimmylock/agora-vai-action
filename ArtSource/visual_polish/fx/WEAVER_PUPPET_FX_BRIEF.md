# Mind Weaver: "husk hauled in" effect, design for Yan (2026-12-10)

**What it is for.** When the Weaver summons her puppets (`WeaverBoss.Summon`), 2-4 husks appear about 5 tiles from her and two violet cords run from her raised hand to each one. Today they just pop in. This effect plays once at each husk's tile as it arrives. The husk sprite itself is the game's own unit (a `Husk`, CLAUDE.md rule 10: never generated), so the effect must **not** contain a body, a creature, a face, horns or eyes: only what happens around and under him.

**The beat (about 1.2 s, then it's gone).**
1. 0.0-0.3 s: two or three taut violet threads snap down into the floor at the spot from above (from where her hand is), each with a tiny white spark where it hits.
2. 0.3-0.6 s: the floor tears open along the threads: a dark slit with a faint violet glow inside, a few floor chips and dust thrown out low, not a crater.
3. 0.6-0.9 s: the threads go tight and *pull up*: a short column of grey dust and frayed thread ends rises to about 1.5 tiles (the husk is hauled up through it; the game draws him over it).
4. 0.9-1.2 s: the dust falls and thins, the slit closes to a scorch-like mark, the last frayed thread ends drift down and fade. End empty.

**Look.** Grey dust and dark floor debris, with the violet only on the threads, the slit's inner glow and the sparks. No pillar of light, no rune circle, no demonic shapes. The mood is "pulled up by strings", not "summoned from hell". Light from the upper left, hard colour steps, a white core only on the sparks.

**Colours.** Violet ramp (the Weaver's, `export_strips.py` VIOLET): `#0f0a18 #1f1433 #38225a #5a3a8c #8660bd #b894e6 #dcc4fa #f6ecff`. Dust ramp (DUST): `#1c1813 #3a3229 #5a4f40 #7d7052 #a0936f #cfc4a4 #efe8d4`.

**Size and format.** About 2 tiles wide by 2 tiles tall of drawing, on frames of 96 x 96 px at half-pixels (32 px per tile), origin = the husk's feet at the centre-bottom third of the frame (so the game can place it at his tile). A horizontal strip of square frames, transparent, 15 fps, 15-20 frames. File name `px_weaver_haul.png` in `Assets/Resources/Sprites/Fx/` (a `.meta` like the others: no compression, point filter). Faces no direction (it is symmetric enough not to flip).

**Wiring once it exists (one line, no wire change).** `CombatFx.PxAt("weaver_haul", hk.X, hk.Y)` in `WeaverBoss.Summon` after each husk is placed; it rides the existing px events to co-op clients, and `NetWorldBossFx` in the harness gets the name added.
