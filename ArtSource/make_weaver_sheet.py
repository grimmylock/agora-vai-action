"""The Mind Weaver's sheet (Yan's six cast frames, snapped to the game grid) -> Assets/Resources/Sprites/Mutants/boss_weaver.png
6 cells of 240x320 in a row, cell i = mind_weaver_cast_grid_{i+1}.png (never resampled: Yan's art; only the body holes are filled, weaver_fill.py). WeaverBoss.ArtFrame picks the cell.
Run: python3 ArtSource/make_weaver_sheet.py  (writes the PNG and, once, its .meta from the Fx strip template)"""
import os, re, uuid
from PIL import Image
import numpy as np
from weaver_fill import fill_body, register    # 2026-12-07: the keyed grid lost the arms' and torso's flesh (Yan: 'the original sprite wasn't like that'); closed outlines are filled
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "mutants_anim", "mind_weaver_cast", "grid")
OUT = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants", "boss_weaver.png")
cells = [Image.open(os.path.join(SRC, f"mind_weaver_cast_grid_{i}.png")).convert("RGBA") for i in range(1, 7)]
assert all(c.size == (240, 320) for c in cells)
sheet = Image.new("RGBA", (240 * 6, 320), (0, 0, 0, 0))
filled = register([fill_body(np.array(c))[0] for c in cells], 4)      # cell 5 is her idle: the others are moved to put the skull where it sits
for i, c in enumerate(filled): sheet.paste(Image.fromarray(c), (i * 240, 0))
sheet.save(OUT)
# damage stages (2026-12-07, boss audit): after her cracks at 70 % and 40 % she looks worn - the same cells, darker and drained of colour (boss_weaver_d1 / _d2), picked by WeaverBoss's phase
def worn(img, dark, drain):
    a = np.array(img).astype(float); g = a[..., :3].mean(axis=2, keepdims=True)
    a[..., :3] = (a[..., :3] * (1 - drain) + g * drain) * dark; return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")
for n, (dk, dr) in {1: (0.86, 0.25), 2: (0.7, 0.5)}.items(): worn(sheet, dk, dr).save(OUT.replace(".png", "_d%d.png" % n))
meta = OUT + ".meta"
if not os.path.exists(meta):
    m = open(os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Fx", "fx_hit_spark.png.meta")).read()
    m = re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, m, count=1); m = re.sub(r"maxTextureSize: \d+", "maxTextureSize: 16384", m)
    open(meta, "w").write(m)
for n in (1, 2):
    mm = OUT.replace(".png", "_d%d.png" % n) + ".meta"
    if not os.path.exists(mm): open(mm, "w").write(re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, open(meta).read(), count=1))
print("wrote", OUT, sheet.size)
