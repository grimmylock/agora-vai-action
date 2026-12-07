"""The Mind Weaver's sheet (Yan's six cast frames, snapped to the game grid) -> Assets/Resources/Sprites/Mutants/boss_weaver.png
6 cells of 240x320 in a row, cell i = mind_weaver_cast_grid_{i+1}.png UNCHANGED (never resampled: Yan's art). WeaverBoss.ArtFrame picks the cell.
Run: python3 ArtSource/make_weaver_sheet.py  (writes the PNG and, once, its .meta from the Fx strip template)"""
import os, re, uuid
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "mutants_anim", "mind_weaver_cast", "grid")
OUT = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants", "boss_weaver.png")
cells = [Image.open(os.path.join(SRC, f"mind_weaver_cast_grid_{i}.png")).convert("RGBA") for i in range(1, 7)]
assert all(c.size == (240, 320) for c in cells)
sheet = Image.new("RGBA", (240 * 6, 320), (0, 0, 0, 0))
for i, c in enumerate(cells): sheet.paste(c, (i * 240, 0))
sheet.save(OUT)
meta = OUT + ".meta"
if not os.path.exists(meta):
    m = open(os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Fx", "fx_hit_spark.png.meta")).read()
    m = re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, m, count=1); m = re.sub(r"maxTextureSize: \d+", "maxTextureSize: 16384", m)
    open(meta, "w").write(m)
print("wrote", OUT, sheet.size)
