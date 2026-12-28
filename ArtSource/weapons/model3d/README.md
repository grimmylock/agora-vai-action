# Weapons modelled from their parts (preview only, nothing in the game)
Yan, 2026-12-27: each weapon is looked at and modelled as the object it is. The near face is the game's own drawing;
each part in `model3.py` (GUNS) gets a cross-section (round / soft / box) and a half width.
- Run from this folder: `OUT=/some/dir/ python3 model3.py` (stills and clips) or `... model3.py check` (big, every aim).
- `thick.py` = the flat / old-3D comparison code, `prev.py` = the game's holds. Needs numpy, pillow, scipy.
- `frames.json.gz` = hold/fire frames dumped from the game code with the temporary harness commands in `wepframes_*patch.py`.
- `long.py` = SMG and rifle parts, `big.py` = shotguns, snipers, heavy. Family sheets: `OUT=dir/ python3 model3.py family KEY...`
