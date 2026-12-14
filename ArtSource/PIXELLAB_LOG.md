# Pixel Lab log

Check here before generating, so nothing gets paid for twice. Per-job detail stays in `credit_ledger.jsonl`.
Rule: state the cost and wait for Yan's OK before any paid generation.

## Access on Yan's PC (2026-12-14)
- REST works with the token in `ArtSource/.pixellab_token` (git-ignored). Balance then: 824.85 of 2000 generations, $0 USD credits (Tier 1).
- Run scripts with `py`, not `python` (the Store alias can shadow it).
- `.mcp.json` holds a placeholder and is tracked by git: never put the real token in it. The claude.ai connector still returns 401.

## Queue (priced 2026-12-14, waiting for Yan's OK; nothing generated)
Gun pictures in this game were made with SpriteCook (`WEAPON_SPRITE_RULES.md`), so a Pixel Lab match uses the existing revolver `_hd` pictures as style images.
- Marshal's single-action revolver: `Sprites/Weapons/weapon_VargaRevolver_hd.png`, ~128x84, muzzle right. `generate-with-style-v2`, 10 generations a call. Hammer `weapon_VargaRevolver_part.png` cut from it (free).
- Dynamite stick: `Sprites/Weapons/weapon_DynamiteStick_hd.png`, ~56x32. By hand (free) or `create-image-pixen` (1 generation).
- Fan-the-hammer hands: no art; the runtime glove (recoloured per armour) is moved in code.

## Made and spent (from this thread)
| Date | Asset | Generations |
|-|-|-|
