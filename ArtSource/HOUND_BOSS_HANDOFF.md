# Hounds in boss fights: handoff for the boss sessions (2026-12-20)

Yan's companion hound (one per player, `Hound.cs`) now takes part in boss fights. Yan asked for this note to be passed to whoever works on the bosses, so you know what changed in your files and what is left for you.

**The rule I kept: with no hound in the fight, nothing changes.** `dotnet /tmp/test.dll bossprobe` prints exactly the same table before and after these changes (all 11 duel bosses, checked 2026-12-20), and the full harness passes. Please keep that true: a fight without a hound must behave exactly as before.

## What the hound does

Each of the 16 forms gets a mix of four roles from its two upgrade slots (slot 1 counts 60 %, slot 2 counts 40 %), worked out by `Hound.RoleOf(form)`:

| Line | Role |
|-|-|
| Veil | **dodge 35 %**: the hit misses and the hound sidesteps |
| Pallid | dodge 15 % |
| Dread | **parry 45 %** (a bite, claw or blow from a body; never a bullet or an area effect), dodge 5 %, guard 5 % |
| Maw | **guard 25 %** (takes that much less damage), **leech 35 %** (heals that share of the damage its bites deal) |

The idea (ACTION_DESIGN.md, hound section) is that in solo play the hound holds the boss off (by dodging, parrying or tanking) while the player deals with the adds or the weak points.

## What changed in shared files

| File | Change |
|-|-|
| `BossAggro.cs` (new) | `Targets(boss)` returns the living, standing players plus the hounds, nearest first. A hound that bit this boss in the last 4 s counts 3 tiles closer. On a tie a player comes first, and with no hound the order is exactly the old one. `Pick(boss)` returns the first entry. |
| `Hazards.cs` | `Tick` also catches hounds standing in a bright hazard. They get their own lockout (`Hazard.HoundHitAt`). A hazard with a `Damage` number goes through `Hound.TakeBlow`. A hazard whose `Owner` is a `Boss.Fight` with an armed `Unit` and whose `Hit` is a weapon blow (Damage 0) goes through `Hound.TakeWeaponBlow`, which runs `Melee.HitUnit` on the hound. Any other custom `Hit` spares the hound. A blow counts as one from the boss's body, so it can be parried, when it has `Sight` or its Kind is `lane` or `rush`. |
| `SingerBoss.cs`, `ExcavatorBoss.cs`, `FerrymanBoss.cs` | The `Targets(f)` one-liner now returns `List<ICombatant>` from `BossAggro.Targets(f.Unit)`. In Ferryman, the parameters of `OnDeck`, `Lane`, `Pounce`, `Tide`, `Rise` and `Emerge` went from `Player` to `ICombatant`; they only read positions. The `Hit` callbacks are still `Action<Hazard, Player>`. |
| `MarshalBoss.cs` | The dynamite target is now `BossAggro.Pick(f.Unit)`. |
| `Mutant.cs` (`Attack`) | A hound target can dodge or parry first (`Hound.Defends`), then takes damage after its guard (`Hound.Guarded`). A hound attacker heals (`Hound.Leech`). |
| `Gunplay.cs` (`Resolve`) | A round can miss a hound (`Hound.DodgesShot`). |
| `RtAi.cs`, `Companion.cs`, `Rt.cs` | Not boss code. Enemies that pick the hound fight it every frame, and mutants walk freely (`Rt.WalkFree`). See WORK_LOG 2026-12-19/20. |

## Not done (yours, if you want it)

Each of these pieces of boss code still only ever targets players.

1. **`Boss.cs` duel bosses.** `Begin` sets the aim at the nearest player (`f.AimX/AimY`, the loop near "Player t = null; int bd = int.MaxValue"). The strikes (`Quake`, `Howl`, `Toll`, the default strike through `Melee.HitUnit` / `Parry`) loop over `Player.All`.
   - Aim: `BossAggro.Pick(f.Unit)`.
   - Strikes: also loop `Hound.Units()` and call `Hound.TakeWeaponBlow(hound, f.Unit, blow: true)`, or `Hound.TakeBlow(hound, damage, blow)` for fixed damage.
2. **`BossFrame.cs`** (the Pallid Elder, the Orderly). `Tick` picks `Player target` from `Hazards.Standing`, and `Move.Target` is a `Player`. The Telegraph and Release callbacks in `MotherHollow.cs` and `OrderlyBoss.cs` take a `Player`.
   - Change `Move.Target` to `ICombatant` and choose the target with `BossAggro.Targets(f.Unit)`.
   - Hazards these bosses own with `Owner` = the frame (not a `Boss.Fight`) and a custom `Hit` currently spare the hound. Give them a `Damage` number, or call `Hound.TakeBlow` from their `Hit`.
3. **`SpecimenGrown.cs`**: the eye targets and `PickAnchor` loop over `Player.All`.
4. **Eel (`EelArena` / `EelDeck`)**, **Choir (`ChoirBoss`)**, **Weaver**, **Brain**, **Calm Voice**: not looked at.

## API

- `BossAggro.Targets(Mutant boss)` returns `List<ICombatant>`; `BossAggro.Pick(boss)` returns the first.
- `Hound.Units()`: the living hound units (a reused list, no allocation).
- `Hound.Is(c)`: true when a combatant is a hound.
- `Hound.RoleOf(form)` returns `(dodge, parry, guard, leech)`.
- `Hound.TakeBlow(Mutant hound, int damage, bool blow)` returns the damage dealt: it tries a parry (if `blow`), then a dodge, then applies the damage after guard and Phys-DR.
- `Hound.TakeWeaponBlow(Mutant hound, HumanEnemy boss, bool blow)` does the same with the boss's weapon (`Melee.HitUnit`), then guard.
- `Hound.Defends(attacker, hound)` / `Hound.DodgesShot(shooter, hound)`: the checks before damage.
- `Hound.Harrying(hound, who, seconds)`: true if the hound bit `who` within that many seconds.
- `Hound.Roll`: the random function the role checks use; the harness pins it.

Checks in `HoundChecks` (test/Program.cs): "hound roles", "hound in a boss hazard", "bosses: with no hound the old target...". Nothing here has been run in Unity yet.
