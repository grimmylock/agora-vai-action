# Execution animations - Yan's idea, 2026-12-02 (parked, nothing built)

Yan: "Another thing that could help the game feel more like Thing-Thing and Madness Combat are execution animations" (said now so it is not forgotten).

## What the search found (thin)
- Madness: Project Nexus has executions: a modding guide mentions an `ExecuteEvent` (the moment a takedown lands) and an execution category string; a Steam Workshop thread says the game breaks when an execution animation is missing. No list of the built-in ones was found.
- Thing-Thing / Thing-Thing Arena (Weasel, Newgrounds): nothing found about finishers; it is a shooter with weapon swapping.
- Design write-ups (other games): finishers gated by a stagger state (stagger bar, low stamina, or low health); candidate executions picked by conditions + priority; finishers as data assets, not code; Wanted: Dead chains finishers on staggered groups; Sifu pulls the camera in for them; a top-down dev notes the action "feels far away" so extra feedback is needed.

## Fit with what is already in the game (to check against the code before building)
- Triggers that already exist: downed (`Body.cs`), `Morale == "Surrendered"` (HumanEnemy), melee swing/charge/throw (`Melee.cs`), hit-stop and bullet time (`NetWorld`/Rt), blood (`Blood.cs`), camera cuts (`Story.CamCut`).
- Rule 10: people are never generated. Human victims are unit sprites in armour; poses for them are code-driven (`HeldPoseMath`, ragdoll), not generated art. Mutant executions would need drawn poses (credits: say the cost first).
- Rule 9: co-op - the victim is locked and others keep moving; the snapshot needs the execution state.
- Open questions for Yan: what triggers it (downed/stagger/surrender/low HP); what it gives (silence, ammo, health, nothing); is the executor vulnerable while locked; humans only, mutants too, or both.
