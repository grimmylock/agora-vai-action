# Execution animations - Yan's idea, 2026-12-02 (parked, nothing built)

**Clarified by Yan (same day):** Thing-Thing / Madness Combat are the reference for the violent, bloody art style and combat feel. The references for the ENEMY EXECUTIONS are Resident Evil 4 Remake, Resident Evil Requiem, Space Marine 2, John Wick style combat and gun-fu. The "What the search found" section below (first search) was about the wrong thing; the second search is below it.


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

## References for the executions (second search, 2026-12-02; previews and guides, not developer statements)
- RE4 Remake: a well-timed knife parry staggers an enemy and opens a contextual melee (roundhouse kick, or a critical knife stab); shooting a leg makes an enemy kneel, then a melee from behind is the suplex (can instantly kill, single target only); no dodge, parry costs knife durability.
- RE Requiem: Leon's hatchet parry staggers, then finishers: judo throws, kicks, a hatchet chop to the head; barehanded attacks can be parried too; sneaking up on an infected for a killing blow; melee frees you quicker when grabbed; Grace stabs to stagger and harvests blood from staggered enemies; elites and bosses can be staggered reliably.
- Space Marine 2: executions refill armour and, inside the white "contested health" window, some health; stuns and interruptions are the risk while you are locked in; players ask for health back from executions as in the first game.
- Gun-fu (John Wick Hex, Spine, Suit for Hire): momentum like judo, free-flow tactical awareness, make the player feel overpowered at moments; Suit for Hire reportedly gives ammo and invincibility frames on an execution (secondary source).

## What to take (proposal, not decided)
1. **Stagger gate** (RE4/Requiem/SM2): an enemy is executable only when staggered: a parry (the Visor parry code already exists), a leg-shot kneel (`Body.cs` has six parts and fractures: to verify), a charged melee hit, a point-blank shotgun, concussion, surrender.
2. **Contextual by direction** (RE4): from behind = neck break / suplex-style throw, from the front = hatchet or knife, downed = stomp or stab. Data-driven table (condition, priority, pose list), not a code branch per move.
3. **A reward** (SM2 / Suit for Hire), pick one: armour or health inside a short window, an ammo refund, or a short invulnerability. Without one executions are pure style.
4. **Gun-fu chain**: end an execution by turning to the next target with a point-blank shot, and use the existing lift-and-throw (`Melee.cs`, RMB) as the "grapple". Reload inside the flow.
5. **Risk while locked** (SM2): the executor commits; in co-op a friend can interrupt a rescue or the victim's mates can hit you.
6. **Presentation** (Madness Combat feel): hit-stop, a camera punch, heavy blood from `Blood.cs` (gib/spray per weapon), sound.
7. **Art cost**: human victims = armoured unit sprites posed in code (rule 10, free); mutant executions need drawn poses (credits: say the cost first). First prototype: human + melee, code only.
