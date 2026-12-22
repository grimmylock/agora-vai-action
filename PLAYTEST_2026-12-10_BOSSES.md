# Boss playtest, Yan, 2026-12-10 (his words, sorted into a fix list)

Tiers (Yan): S none yet ("most of them have broken animations or buggy fights"). A: Specimen, Verger. B: Mind Weaver, the other human bosses. C: Pallid Elder, Elder Gaunt. D: everything else (eel, Grinder, Ferryman...).

## Who takes what (Yan, 2026-12-11)
- **This session (account that built the Grinder body / boss fx):** the creature bosses: Grinder, deck eel, Ferryman, Pallid Elder, Specimen.
- **The other session:** the Verger, the other human bosses, the Mind Weaver, the Elder Gaunt (its ice telegraphs were already done in 31adea9). Don't edit the other side's boss files without asking Yan.
- The worm's other mouth angles: Yan decides later (code-drawn or Pixel Lab).

## Bugs (fix first)
- **Grinder (worm)**: "teleporting around"; "doesn't move around completely, just disappears sometimes"; "needs art from other angles for its mouth".
- **Ferryman**: "teleports around, his attacks have barely any visual effects".
- **Deck eel**: "very buggy, has no tells on its attacks anymore, the old parry animation with closing its mouth also doesn't play".
- **Pallid Elder**: "sometimes fires the beam and turns around leaving the fire effect behind (shooting fire from his ass)"; "the mortar attacks are cool but animation needs some syncing up"; "the stream of fire attack still has that ugly weird cut-off point in the end".
- **Elder Gaunt**: "new ice attacks have no tell and impossible to dodge".
- **Specimen**: "the glass shard attack in the second/third phase sometimes comes from nothing and is not dodgeable"; "the balls that spawn around the player and track into him sometimes spawn outside the walls if the player is close to it and disappear on contact".
- **Verger**: "the 3 second 'breathing' period in human npc bosses is not very well communicated, so sometimes they just stand there doing nothing and it looks like they bugged out"; "still wields his scythe facing the wrong direction (same problem with the player equipping it)".

## Tuning
- **Mind Weaver**: "a little on the hard side and the attacks come too often"; "the arena might need to be bigger and its sprite smaller, like 2/3 of what it is right now". Animations and attack variety "good enough".

## Design (needs Yan's direction before building)
- **Verger in co-op**: "a constant presence of husks to keep the other players occupied while the Verger focuses one of them".
- **Other human bosses**: "need some work to reach the Verger's level ... in move variety and overall feel, they just stand around a lot, if the player doesn't move at all they don't as well". Co-op distraction for them too, "minus the Visor, that one is a strict 1 on 1 fight".

## Status (2026-12-11, this session's share; all harness-checked, none run in Unity; WORK_LOG RT 9mm-9mq)
- Grinder: FIXED the hole-hopping (2-3 strikes per hole; down-then-up hole changes; idle weave) - 9059f11. OPEN: mouth art from other angles (Yan decides later).
- Deck eel: FIXED tells (eel's tint 2.6x stronger) and the jaw frames on the bite/jaw-hold - 113a8e2.
- Ferryman: FIXED the Pounce snap (boss slides up to 30 tiles) and gave him his own effects - 6a6bc64.
- Pallid Elder: FIXED beam turning, mortar mouth point, stream cut-off - be3684e.
- Brain in the vat (Yan's "Specimen"): FIXED shards from nothing and orbs behind walls - 0a5c08f.
- Other session's share (Verger, human bosses, Mind Weaver, Gaunt): see its own log entries.
