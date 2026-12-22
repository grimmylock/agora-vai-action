# Pixel Lab log

Check here before generating, so nothing gets paid for twice. Per-job detail stays in `credit_ledger.jsonl`.
Rule: state the cost and wait for Yan's OK before any paid generation.

## Access on Yan's PC (2026-12-14)
- REST works with the token in `ArtSource/.pixellab_token` (git-ignored). Balance then: 824.85 of 2000 generations, $0 USD credits (Tier 1).
- Run scripts with `py`, not `python` (the Store alias can shadow it).
- `.mcp.json` holds a placeholder and is tracked by git: never put the real token in it. The claude.ai connector still returns 401.

## Queue
Empty.

## Made and spent (from this thread)
| Date | Asset | Generations |
|-|-|-|
| 2026-12-14 | Marshal single-action revolver `weapon_VargaRevolver_hd/_body/_part` (two image-to-pixelart drafts from Yan's photo, then finished by hand: `weapons/pixellab_varga/`; cap was 5) | 2 |
| 2026-12-14 | `weapon_DynamiteStick_hd` (drawn by hand) | 0 |
| 2026-12-14 | Revolver at 240x112, kept as generated (`weapons/pixellab_varga/candidate_c.png`, not installed; Yan: the hand-finished one "looks terrible") | 1 (3 of 5 used) |

Installed 2026-12-14: `crisp_b` (`pixellab_varga/crisp.py` + `install.py`, free; from the paid 128x60 draft, shaded with the game guns' colours), 132x58; Dense 4.5; Grips { 3.8, 9.1, NaN, NaN, 28.2, 2.4 }; hammer pivot (36, 13). The 244 px one was blurry: the game bilinear-shrinks it far more than other guns.
