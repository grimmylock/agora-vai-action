# 2026-12-17 (Yan: the hive's hatcheries, code-drawn first): a pulsing amber resin egg sac on the wall, 64 px cells (2 tiles wide), 8 pulse frames.
# Writes Sprites/Mutants/mutant_hd_hatchery.png (frame 0) and anim/hatchery_walk.bytes / hatchery_run.bytes (the same strip: it never walks, the strips only keep the mutant loader happy).
# Free (no generated art). Palette = GroundGrowth.Resin so it sits in the wall growth.
import math, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Sprites')
EDGE, DARK, MID, LIGHT, PALE, VEIN, WET = [tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) for h in ('2a1a08', '4a2e0e', '6e4a18', '92681f', 'c79a3a', '1c1004', 'e0b860')]
def frame(k):
    t = k / 8.0; pulse = 0.5 + 0.5 * math.sin(t * 2 * math.pi)
    im = Image.new('RGBA', (64, 64), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse((6, 40, 58, 62), fill=EDGE + (255,)); d.ellipse((8, 38, 56, 60), fill=DARK + (255,))      # the base mound on the floor
    d.ellipse((12, 30, 52, 56), fill=MID + (255,)); d.ellipse((16, 32, 48, 52), fill=LIGHT + (255,))
    for (cx, cy, r, ph) in ((24, 30, 9, 0.0), (40, 28, 10, 0.33), (32, 20, 11, 0.66)):                  # three egg sacs, each pulsing out of step
        q = 0.5 + 0.5 * math.sin((t + ph) * 2 * math.pi); rr = r + q * 1.5
        d.ellipse((cx - rr, cy - rr, cx + rr, cy + rr), fill=EDGE + (255,)); d.ellipse((cx - rr + 1, cy - rr + 1, cx + rr - 1, cy + rr - 1), fill=MID + (255,))
        g = int(150 + 100 * q); d.ellipse((cx - rr * 0.55, cy - rr * 0.55, cx + rr * 0.55, cy + rr * 0.55), fill=(min(255, g + 55), g, 40, 255))   # the glow inside
        d.ellipse((cx - rr * 0.35, cy - rr * 0.8, cx - rr * 0.05, cy - rr * 0.5), fill=WET + (255,))     # a wet highlight
    for x0 in (14, 22, 34, 44, 50): d.line((x0, 52, x0 + (3 if x0 < 32 else -3), 44 - int(pulse * 2)), fill=VEIN + (255,), width=1)   # veins down the mound
    return im
fr = [frame(k) for k in range(8)]
os.makedirs(os.path.join(R, 'Mutants', 'anim'), exist_ok=True)
fr[0].save(os.path.join(R, 'Mutants', 'mutant_hd_hatchery.png'))
strip = Image.new('RGBA', (64 * 8, 64))
for i, f in enumerate(fr): strip.paste(f, (i * 64, 0))
for n in ('walk', 'run'): strip.save(os.path.join(R, 'Mutants', 'anim', f'hatchery_{n}.bytes'), format='PNG')
sheet = Image.new('RGBA', (64 * 8 * 3, 64 * 3), (30, 30, 30, 255)); sheet.paste(strip.resize((64 * 8 * 3, 64 * 3), Image.NEAREST), (0, 0), strip.resize((64 * 8 * 3, 64 * 3), Image.NEAREST))
sheet.save('/tmp/hatchery_preview.png'); print('hatchery art', strip.size)
