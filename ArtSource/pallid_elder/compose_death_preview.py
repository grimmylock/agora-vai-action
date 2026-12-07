"""Mock-up: the Pallid Elder's death as a whole-sprite collapse in code (no parts cut: Yan's rule for mutants and bosses). Starts from the hurt frame, a white flash and\nshake, then he rolls onto his back (the picture squashes through nothing and comes out upside down), bounces once and lies there with legs up; the corpse darkens. Writes /tmp/g/pallid_elder_death.gif. Not game code."""
import math
from PIL import Image, ImageChops
HERE = __file__.rsplit('/', 1)[0]
base = Image.open(f'{HERE}/pixellab_hurt/f_01.png').convert('RGBA')
W, H = 260, 200; OX, OY = 40, 40; PIV = (OX + 46, OY + 134)           # hind feet on the ground
def ease(u): return u * u * (3 - 2 * u)
GROUND = OY + 134 + 2                                                            # the line his feet stand on
bb = base.getbbox()
def frame(t):
    c = Image.new('RGBA', (W, H), (46, 44, 52, 255)); sp = base.crop(bb); w, h = sp.size
    dx = 0; dy = 0; tint = 0.0; sy = 1.0
    if t < 0.25: dx = (1 if int(t * 40) % 2 else -1) * 2; tint = 0.9 if t < 0.08 else 0.0       # the killing hit: flash and shake
    elif t < 1.1: u = (t - 0.25) / 0.85; sy = math.cos(math.pi * ease(u))                          # rolls over onto his back: height 1 -> 0 -> -1 (nearest neighbour)
    elif t < 1.4: u = (t - 1.1) / 0.3; sy = -1.0; dy = -int(8 * math.sin(u * math.pi))             # lands: one bounce
    else: sy = -1.0
    if t > 2.6: tint = min(0.6, (t - 2.6) / 1.4 * 0.6)                                             # the corpse darkens
    hh = max(1, int(round(h * abs(sy)))); img = sp.resize((w, hh), Image.NEAREST)
    if sy < 0: img = img.transpose(Image.FLIP_TOP_BOTTOM)
    # his feet (the bottom of the picture) stay on the ground while upright; flipped, the old top rests on the ground
    y = GROUND - hh + dy if sy >= 0 else GROUND - hh + dy
    layer = Image.new('RGBA', (W, H), (0, 0, 0, 0)); layer.paste(img, (bb[0] + OX + dx, y))
    if tint:
        r, g, b2, a2 = layer.split(); k = int(255 * tint)
        if t < 1: white = Image.new('RGBA', layer.size, (255, 255, 255, 0)); white.putalpha(a2.point(lambda v: int(v * k / 255))); layer = Image.alpha_composite(layer, white)
        else: layer = Image.alpha_composite(layer, Image.merge('RGBA', (r.point(lambda v: 0), g.point(lambda v: 0), b2.point(lambda v: 0), a2.point(lambda v: int(v * k / 255)))))
    c.alpha_composite(layer); return c
fr = [frame(i * 0.04) for i in range(110)]
fr[0].convert('RGBA'); out = [f.resize((W * 3, H * 3), Image.NEAREST).convert('P') for f in fr]
out[0].save('/tmp/g/pallid_elder_death.gif', save_all=True, append_images=out[1:], duration=40, loop=0)
sh = Image.new('RGBA', (W * 3, H * 2))
for k, i in enumerate((0, 10, 22, 32, 40, 60)): sh.paste(fr[i], ((k % 3) * W, (k // 3) * H))
sh.save('/tmp/g/death_sheet.png')
