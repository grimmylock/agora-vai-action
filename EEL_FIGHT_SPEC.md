# The eel fight: attack specs and the dodge test (2026-11-30)

Source of truth for the numbers: `Assets/Scripts/GameCore/EelFightSpec.cs` (the fight code will read these constants). Design decisions are in `ACTION_DESIGN.md` ("Eel fight structure", "Eel attacks and arena rules"). Nothing here is built into the fight yet; only the test runs.

## The arena the test uses
A 21 x 13 cement core (tile (x, y), x east, y south) inside a 2-tile grated ring that is electrified once the fight starts; the gantry too. Four poles at (2,2) (18,2) (2,10) (18,10) and the crane base / valve at (9..11, 6) block movement. Anything off the core counts as deadly.

## The player the test assumes (the slowest fair one)
Sprint 4.4 tiles/s (`Rt.cs:87`), a 0.30 s reaction after the outline appears, radius 0.4. No dive and no hopping over hazards: those are extra margin.

## Attacks
| Attack | From | Outline | Warning | Notes |
|-|-|-|-|-|
| Head slam | phase 2 (75 %) | circle, radius 1.8, centred on where the player stands when THIS slam's warning starts | 0.95 s, the same in every phase | 1 to 3 slams in a row, each re-aimed |
| Tail slam | phase 2 (75 %) | strip 1.8 wide, 6 tiles deep, through the player's row or column, from any of the four sides | 1.2 s | two hits |
| Serpentine | phase 3 (50 %) | a band 2.4 wide along a sine path (amplitude 3.2, wavelength 12) from the west edge to the east edge; centre line at y 4.5, 6.5 or 8.5; four phase offsets | 1.4 s, then the head runs it at 10 tiles/s | head bites and drags, body harmless; the player is thrown onto the nearest free cement tile with a 1.0 s no-hit window |
| Double serpentine | phase 4 (25 %) | two serpentines one after the other; the second band appears once the first head has left the deck | 1.4 s for the second | |
| Thrown juveniles | from phase 2 | one-tile electric hazards, at most 6 at once, at least 3 tiles apart, never within 2 of a pole, 9 s life | a shadow before landing | hazards only |

Escalation is by **attack gap** (3.0 s, 2.2 s at phase 3, 1.6 s at phase 4, 1.2 s at the last pole), not by shortening warnings.

## The test (`EelDodge.Run`, harness check "eel: no attack is unavoidable")
For every attack, every player start tile, and many random hazard layouts (6 hazards): the walking distance from the start tile to the nearest safe tile must be at most speed x (warning - reaction). Also: a throw always has a landing tile. The harness requires zero failures and a worst margin of at least 0.25 tiles. Command with a full report: `dotnet /tmp/test.dll eeldodge 60`.

## What the test found while writing this (so the spec changed)
- Head slam at a 0.75 s warning (a shortened phase 4) failed 2,346 times in the first run: from the corner you need 2.4 tiles of running and have 2.0. Fix: the warning stays 0.95 s, difficulty comes from the gap.
- Tail slam at 0.95 s failed along the edges. Fix: 1.2 s.
- The double serpentine with both bands overlapping trapped players in corners (nowhere to go). Fix: the runs are sequential.
- Final: 809,227 cases, 0 fail; the tightest case has 0.43 tiles of slack (about 0.1 s), a corner start against the last serpentine.

## Not covered by the test (needs Unity)
Whether the numbers feel fair (human reaction varies), the dive and hazard hopping, damage values, the pole beats, the cutscenes, co-op (two players dodging), and the electrified-ring damage.

## 2026-12-31: changed with the live body
The serpentine run starts on the side he is on and he comes to rest on the other; a pole he tears out lies as rubble on the map. The rest of this spec stands. `LiveEel.cs`, WORK_LOG "Three live bosses in one night".
