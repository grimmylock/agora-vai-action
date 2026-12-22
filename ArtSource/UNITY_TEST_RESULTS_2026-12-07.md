# Yan's Unity test results, 2026-12-07 (his words, grouped; 16 screenshots in the thread)

Passed: world state saves; melee slot + F parry ("number 3 everything works").
Screenshot hints: log lines end in a stray "de dano" (Loc pattern bug); Yefim box shows an untranslated line + "de dano"; red hazard overlay covers the whole screen; three red/green dummies stand behind bosses; a dark water/overlay shape sits over a dead mutant.

## A. Village, NPCs, dialogue
1. Dialogue bugged, part untranslated; "de dano" appended to English lines (Yefim box, log).
2. Nadia: normal NPC box first, real dialogue only the second time.
3. Medic E-prompt stays after walking away.
4. Duplicates: barman, headman Petro (and others). Petro has only basic dialogue.
5. Yefim is not a trader; after his first quest he has no more dialogue.
6. Village rookie carries a heavy machinegun.
7. Wanderers rookie aggroed with no cause.
8. Raiders keep wandering into the village, no guards at the entrances; villagers do not aggro on raiders.
9. "Kill raider boss" quest: boss spawns right outside the village; killing him completed 3 quests at once.
10. Lockers, workbenches etc. show the E prompt and do nothing.
11. Stashes give several weapons/armor per loot.

## B. Rendering / feel
12. Hands jitter holding an assault rifle un-aimed.
13. Campfire emits light but shadows stay the baked ones.
14. Some fence sections lack the right support beam.
15. Water effects draw above everything, outside the pools.
16. Building interiors show fully, not only the line of sight through windows/doors.
17. Dead mutants become an overlay over everything (like the water).
18. Some tree sprites have holes in the middle.
19. Flashlight turned off and could not be turned back on; pause menu has no settings button.

## C. Inventory
20. A "no space" slot lets you carry stuff indefinitely.
21. Y only swaps main/secondary, never equips the melee weapon.

## D. Bosses
22. Three (sometimes one) little dummy figures behind every boss (the targetable hitbox parts); small rocks/obstacles hide giant enemies behind them (draw order).
23. Hazard indicators far too visible, overlay everything instead of painting the ground; "giant overlay, can't see anything".
24. Specimen rematch has too much HP: halve it.
25. Eel: only the head is shown, plus the small red dummy; it stretches then snaps back instead of sliding; on death many bodies spawn mid-arena and the eel keeps jittering.
26. Arenas are too small (all hazard bosses seen so far).
27. Executions: camera shake too strong, remove it.

## E. Story / dungeons
28. Taken scene freezes when going down the ladder.
29. Sub-Station husks are friendly (E talk).
30. Some Sub-Station sections unreachable, cannot walk between them.

Not yet tested by Yan: most hazard bosses, co-op [2P] items, riot shield, beacons/tripod lights (not mentioned).
