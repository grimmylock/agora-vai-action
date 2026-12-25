"""The Bone Rake warning (Yan, 2026-12-25: the claw strokes read as wooden planks): a jagged crack in the ground, light coming up through it.
Four 24x17 pieces in one strip; each starts and ends on the middle row, so CombatFxView.Hazards chains them into one crack per lane. Run from the repo root."""
import random
from PIL import Image, ImageDraw
W, H, MID = 24, 17, 8
# a split in the ground, not a bolt: dark broken gap, dull ember light deep in it, torn pale lips and thrown stones
LIP, EMBER, DEEP, GAP, STONE = (214, 190, 150, 255), (226, 126, 52, 255), (132, 62, 30, 255), (10, 6, 5, 255), (150, 132, 108, 255)

def piece(seed):
    r = random.Random(seed)
    xs = [0] + sorted(r.sample(range(3, W - 3), 5)) + [W - 1]
    ys = [MID] + [MID + r.randint(-2, 2) for _ in range(5)] + [MID]
    line = list(zip(xs, ys))
    m = Image.new("L", (W, H)); d = ImageDraw.Draw(m)
    for k in (2, 4):                                                  # short side splits, dark only
        x, y = line[k]; s = -1 if k == 2 else 1
        d.line([(x, y), (x + r.randint(-2, 3), y + s * r.randint(4, 6))], fill=1)
    for a, b in zip(line, line[1:]):
        wide = r.randint(3, 5) if 0 < a[0] and b[0] < W - 1 else 3     # the gap opens and pinches
        d.line([a, b], fill=1, width=wide)
    d.line(line, fill=2)
    for a, b in zip(line[1::2], line[2::2]): d.line([a, b], fill=3)     # the light only shows in places
    out = Image.new("RGBA", (W, H)); px = m.load(); o = out.load()
    for y in range(H):
        for x in range(W):
            if px[x, y]: o[x, y] = {1: GAP, 2: DEEP, 3: EMBER}[px[x, y]]
            elif y + 1 < H and px[x, y + 1] and r.random() < 0.75: o[x, y] = LIP       # the far lip catches the light
            elif y - 1 >= 0 and px[x, y - 1] and r.random() < 0.3: o[x, y] = STONE
    for _ in range(4):                                                 # stones thrown clear
        x, y = r.randrange(1, W - 2), r.choice((r.randrange(1, 4), r.randrange(13, 15)))
        o[x, y] = o[x + 1, y] = STONE; o[x, y + 1] = o[x + 1, y + 1] = GAP
    return out

strip = Image.new("RGBA", (W * 4, H))
for v in range(4):
    p = piece(v + 3); assert p.getpixel((0, MID))[3] and p.getpixel((W - 1, MID))[3], "the pieces must join"
    strip.paste(p, (v * W, 0))
strip.save("Assets/Resources/Sprites/Fx/px_gaunt_crack.png")
