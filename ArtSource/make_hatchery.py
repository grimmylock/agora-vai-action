# 2026-12-17 (Yan: the hive's hatcheries, code-drawn first): a pulsing amber resin egg sac on the wall, 64 px cells (2 tiles wide), 8 pulse frames.
# Writes Sprites/Mutants/mutant_hd_hatchery.png (frame 0) and anim/hatchery_walk.bytes / hatchery_run.bytes (the same strip: it never walks, the strips only keep the mutant loader happy).
# Free (no generated art). Palette = GroundGrowth.Resin so it sits in the wall growth.
import math, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Sprites')
EDGE, DARK, MID, LIGHT, PALE, VEIN, WET = [tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) for h in ('2a1a08', '4a2e0e', '6e4a18', '92681f', 'c79a3a', '1c1004', 'e0b860')]
def frame(k):
    """2026-12-31: the hatchery itself is modelled now (ArtSource/blender/hive, drawn as part of the room); the creature's own picture is only the red pulse inside its sac."""
    q = .5 + .5 * math.sin(k / 8 * 2 * math.pi); im = Image.new('RGBA', (64, 64), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for r, a in ((13, 26), (9, 34), (5, 44)): r += q * 1.6; d.ellipse((32 - r, 24 - r * 1.15, 32 + r, 24 + r * 1.15), fill=(196, 52, 34, int(a * (.45 + .55 * q))))
    return im
fr = [frame(k) for k in range(8)]
os.makedirs(os.path.join(R, 'Mutants', 'anim'), exist_ok=True)
fr[0].save(os.path.join(R, 'Mutants', 'mutant_hd_hatchery.png'))
strip = Image.new('RGBA', (64 * 8, 64))
for i, f in enumerate(fr): strip.paste(f, (i * 64, 0))
for n in ('walk', 'run'): strip.save(os.path.join(R, 'Mutants', 'anim', f'hatchery_{n}.bytes'), format='PNG')
sheet = Image.new('RGBA', (64 * 8 * 3, 64 * 3), (30, 30, 30, 255)); sheet.paste(strip.resize((64 * 8 * 3, 64 * 3), Image.NEAREST), (0, 0), strip.resize((64 * 8 * 3, 64 * 3), Image.NEAREST))
sheet.save('/tmp/hatchery_preview.png'); print('hatchery art', strip.size)
