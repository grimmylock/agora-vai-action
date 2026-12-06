"""Pallid Prowler death from Pixel Lab (2026-12-06, Yan: "use pixellab as was done with blind maw, an actual animation and not only a sprite manipulation").
The Blind Maw's way (9jg): one animate-pixminimax call (ArtSource/pixellab_pinned_fall.py, 1 generation, seed 31, 4 frames on a 64x32 canvas), the stand sprite as
the first frame and the drawn dead pose on its side (make_prowler_corpse_side.py) pinned as the last. Cells = generated frames 1-3 (hit, legs buckle, going down) + the
exact dead pose, cropped back to the stand canvas (47x23, the stand sprite sat at x 8, y 9 on the 64x32 canvas). Frames 2-3 ended 2 px above the ground and are set
down onto it. Writes anim/pallid_prowler_fall.bytes (4 cells) and anim/pallid_prowler_corpse.bytes (= the dead pose)."""
import os
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
SRC = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/prowler_fall_pl')
DEAD = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_dead_side_47x23.png')
ANIM = os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim')
W, H, OX, OY = 47, 23, 8, 9
cells = []
for i in (1, 2, 3):
    f = Image.open(os.path.join(SRC, 'f_%02d.png' % i)).convert('RGBA')
    drop = 32 - f.getbbox()[3]                       # stand it on the ground row
    c = Image.new('RGBA', (W, H), (0, 0, 0, 0)); c.alpha_composite(f.crop((OX, OY - drop, OX + W, OY - drop + H)))
    a = c.split()[3].point(lambda v: 255 if v >= 128 else 0); c.putalpha(a)   # hard pixel edges
    cells.append(c)
dead = Image.open(DEAD).convert('RGBA'); cells.append(dead)
strip = Image.new('RGBA', (W * len(cells), H), (0, 0, 0, 0))
for i, c in enumerate(cells): strip.alpha_composite(c, (i * W, 0))
strip.save(os.path.join(ANIM, 'pallid_prowler_fall.bytes'), 'PNG')
dead.save(os.path.join(ANIM, 'pallid_prowler_corpse.bytes'), 'PNG')
strip.save(os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_fall_strip.png'))
dead.save(os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_corpse_47x23.png'))
print('cells', len(cells), strip.size)
