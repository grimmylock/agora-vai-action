# 2026-12-17 (swarm prototype, free): the swarm's bug = the Orderly's own walk frames, area-averaged down (a point-sampled 0.136 scale at runtime is noise) into 48x48 square cells
# -> Assets/Resources/Sprites/Fx/px_orderly_bug.png (8 frames, faces left, body centred). The little-Gaunt-size attackers would use the full strip at scale 0.34 instead.
import os
from PIL import Image
R = os.path.join(os.path.dirname(__file__), '..', 'Assets', 'Resources', 'Sprites')
w = Image.open(f'{R}/Mutants/anim/boss_orderly_walk.bytes').convert('RGBA'); fw = 276
fr = [w.crop((i * fw, 0, i * fw + fw, w.height)) for i in range(w.width // fw)]
bb = fr[0].getchannel('A').getbbox()
for f in fr[1:]:
    b = f.getchannel('A').getbbox(); bb = (min(bb[0], b[0]), min(bb[1], b[1]), max(bb[2], b[2]), max(bb[3], b[3]))
cw, ch = bb[2] - bb[0], bb[3] - bb[1]; s = 44.0 / max(cw, ch); out = Image.new('RGBA', (48 * len(fr), 48))
for i, f in enumerate(fr):
    c = f.crop(bb); c = c.resize((max(1, round(cw * s)), max(1, round(ch * s))), Image.LANCZOS); out.paste(c, (i * 48 + (48 - c.width) // 2, (48 - c.height) // 2), c)
out.save(f'{R}/Fx/px_orderly_bug.png'); print(len(fr), 'frames', out.size)
# the real breakaway Orderly (MutantDatabase.Wards "Orderly"): little-Gaunt size = 2 tiles wide, 64 px cells at 32 px a tile, drawn facing RIGHT like the other mutants (the boss art faces left: mirrored here),
# feet on the bottom row: Sprites/Mutants/mutant_hd_orderly.png (stand) and Sprites/Mutants/anim/orderly_walk.bytes (8 frames)
from PIL import ImageOps
W = 60.0 / cw; cells = []
for f in fr:
    c = f.crop(bb).resize((round(cw * W), round(ch * W)), Image.LANCZOS); c = ImageOps.mirror(c); cell = Image.new('RGBA', (64, 64)); cell.paste(c, ((64 - c.width) // 2, 64 - 2 - c.height), c); cells.append(cell)
cells[0].save(f'{R}/Mutants/mutant_hd_orderly.png'); strip = Image.new('RGBA', (64 * len(cells), 64))
for i, c in enumerate(cells): strip.paste(c, (i * 64, 0))
strip.save(f'{R}/Mutants/anim/orderly_walk.bytes', format='PNG'); print('orderly mutant art', strip.size)
