# Item icon style target (2026-12-10, draft for Yan to pick)

## What the reference art does (measured from the files, not guessed)
| Reference | Size | Outline | Light | Colours | Density in the pack |
|-|-|-|-|-|-|
| Guns `Sprites/Weapons/weapon_*_hd.png` (e.g. PSh-18 104x79, VKS-74U 241x93) | real-proportion, 1 art px per UI px | 1 px pure black (0,0,0) on 90%+ of edge pixels | upper left | 1,700-2,100 (photo-derived, painterly) | about 1 art px per UI px (pistol 104 px in a 2x2 = 104 px box) |
| Suits `armor_icon_atlas.png` | 48 px cells, but the suit itself is the 16 px unit sprite | dark, chunky | front | few | 3 UI px per art px |
| Mutant HD `Sprites/Mutants/mutant_hd_*.png` | 47-98 px | dark outline, soft inner shading | upper left | many | world sprites |
| Today's items `Sprites/Items/icon_*.png` | 16 px (some 32x16) | near-black (20,22,23) | upper left | 4-5 | 3 UI px per art px (a 1x1 item is 48 px in a 56 px cell) |

The pack (HudView.Pack.cs `ItemImage`/`IconSize`) fits an icon into `(w*56-8) x (h*56-8)` with preserveAspect, so a 1x1 item (artifacts, keys, parts) always gets a 48x48 box, whatever its pixel count.

## The target (proposal)
- **Density: 48 px art for a 1x1 item**, the same 1:1 density as the guns, so the gun beside it and the item have the same pixel size. Bigger items keep that density (a 2x1 item = 96x48).
- **Outline:** 1 px pure black, outside the shape (as on the guns); nothing inside the outline is anti-aliased against it.
- **Light:** upper left (the guns and mutants agree). Each material gets one 4-6 tone ramp: 1 shadow, 2-3 mids, 1 light, and an optional single-pixel specular.
- **Palette:** per material, not one locked palette (the art style is unlocked, Yan 2026-11-10); a whole icon stays under about 20 colours.
- **Fill:** the subject spans about 40-44 px of the 48 (the pilot is 38-47: to even out in the full batch) so every 1x1 icon reads the same size (Yan's "sizes consistent per category").
- **Each item its own picture:**
  - 18 artifacts: the type decides the family (Gravitational = floating rings, Chemical = organic sacs, Thermal = clots and stones, Electrical = crystals and wisps), the tier the size and glow, and the Legendaries get their own silhouettes;
  - keys: keycard, brass key, psi-core, calibration table, ledger, manifest...;
  - mutant parts: one per creature (claw, jaw, sac, eye, spine, tendril) in that creature's colours.

## Candidates (real PNGs, composited at the pack's real cell size: `pilot/compare_x2.png`, shown 2x)
- **Today:** the 16 px code icons.
- **A, 48 px, the guns' density (recommended):** `pilot/A48_*.png`. It matches the guns. More pixels to hand-tune per icon.
- **B, 24 px, half density, drawn 2x:** `pilot/B24_*.png`. Faster to make and chunkier, but it sits between the guns and the suits and matches neither.
- **C, Pixel Lab:** not reachable from this cloud session (api.pixellab.ai is blocked by the session's network settings), so no cost was quoted and nothing was spent. Only if Yan wants it, from his PC.

The pilot is three icons: Heart of the Wound (a Legendary artifact), Annex Keycard (a key) and a Pallid Prowler claw (a mutant part). They are drawn in code by `icon_kit.py` + `pilot.py` (height fields lit from the upper left, ramps, 1 px black outline), then hand-tuned. `contact_sheet.py` rebuilds the sheets.

## Already wired (no art needed for it to work)
- Mutant parts now carry their source creature in `InventoryItem.Key`: `MutantLootSystem.SourceKey`, e.g. "pallid_prowler". `Key` was already saved and cloned.
- `HudView.Icon` looks for the item's own icon first, then falls back to today's family icon:
  - `icon_artifact_<id>` (e.g. `icon_artifact_heartOfTheWound`),
  - `icon_key_<id>`,
  - `icon_part_<creature>`.
- So shipping the art is just dropping the PNGs into `Assets/Resources/Sprites/Items/`.

## Decided (Yan, 2026-12-10)
"i like your version with the details and thick outlines, use that": 48 px for a 1x1 item, 2 px pure-black outline (`Icon.outline(width=2)`).
Built: `artifacts.py` (18), `keys.py` (20, one per key Id the game gives), `parts.py` (12, one per creature, colours sampled from its sprite). Sheets: `pilot/artifacts_x3.png`, `keys_x3.png`, `parts_x3.png`.
New key items need a line in `keys.py` ICONS, else they show the old key icon.
