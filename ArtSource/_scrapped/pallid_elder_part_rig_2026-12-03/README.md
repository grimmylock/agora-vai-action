# Scrapped: the Pallid Elder as a cut-out part rig (2026-12-03)

Yan: "lets scrap the limb-by-limb cutting sprites version for the mutants, it only works with the human sprites, it looks terrible on the more detailed mutants."

What is here (kept, not used): the 23 parts cut from `ArtSource/pallid_elder/concepts/cand3_seed31.png` (a lossless partition, padded joints, a belly fill, a mouth interior), the rig data format and its JS / Python evaluators (golden-tested to 6e-14), the viewer, and the IK walk generator (walk v1 and v2: planted paws, three always down in v2). They worked as engineering; the look of rotated cut-out pixel art on a detailed creature is what failed.

To run anything from here, copy the folder back to where the scripts expect it: `make_parts.py`, `rig.py`, `make_walk.py`, `dump_golden.py` to `ArtSource/pallid_elder/` (with `parts/` and `rig/`), and `editor/*` to `Tools/editor/`.

What stays in the game: the LIMB tool of the execution editor (`UnitParts.cs`, `ExecPose.Limb`), for HUMAN unit sprites only.
