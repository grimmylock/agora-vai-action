"""The Trinta e Doze (Yan, 2026-12-27: a joke weapon, a homemade revolver for 12g shells with a foregrip), drawn in code from
his reference photo (only the gun). Muzzle right, at the double-size guns' density. Writes weapon_TrintaEDoze_hd and its
moving pieces: _body/_part (hammer), _hdbody/_hdcyl (cylinder swung out on a reload).
python3 ArtSource/weapons/trinta/draw.py"""
import os, random
from PIL import Image, ImageDraw, ImageChops, ImageFilter

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons')
W, H = 188, 104
K, NONE = (14, 14, 18, 255), (0, 0, 0, 0)
STEEL = [(22, 23, 28), (36, 38, 46), (54, 58, 68), (88, 94, 106), (142, 150, 160)]     # shadow .. glint
TUBE = [(28, 29, 34), (46, 48, 56), (76, 80, 90), (122, 128, 138), (190, 196, 200)]    # the barrel: a length of pipe, shinier
BARE = [(62, 54, 42), (96, 86, 66), (134, 124, 98), (170, 160, 130), (202, 194, 166)]  # the frame where the paint is gone
BLACK = [(16, 16, 19), (25, 25, 29), (37, 37, 43), (56, 56, 64), (80, 80, 90)]
RUST = [(78, 46, 30), (120, 74, 42), (150, 100, 58)]
rng = random.Random(3012)


def mask_of(pts=None, box=None, r=0):
    m = Image.new('L', (W, H), 0); d = ImageDraw.Draw(m)
    if box: d.rounded_rectangle(box, r, fill=255)
    else: d.polygon(pts, fill=255)
    return m


def part(im, mask, ramp, hi=3, lo=4, wear=0, rust=0):
    """One piece: flat mid tone, a lit top (hi px), a shaded underside (lo px), scratches and rust, a dark outline."""
    x0, y0, x1, y1 = mask.getbbox()
    px, m = im.load(), mask.load()
    for x in range(x0, x1):
        ys = [y for y in range(y0, y1) if m[x, y]]
        for y in ys:
            t, b = y - ys[0], ys[-1] - y
            i = 4 if t == 1 else 3 if t <= hi else 1 if b < lo else 2
            if b <= 0: i = 0
            px[x, y] = ramp[i] + (255,)
    cells = [(x, y) for x in range(x0, x1) for y in range(y0, y1) if m[x, y]]
    for n, cols in ((wear, ramp[3:]), (rust, RUST)):
        for _ in range(n):
            x, y = rng.choice(cells); c = rng.choice(cols)
            for dx in range(rng.randint(1, 4)):
                if x + dx < W and m[x + dx, y]: px[x + dx, y] = c + (255,)
    edge = ImageChops.subtract(mask.filter(ImageFilter.MaxFilter(3)), mask)
    im.paste(Image.new('RGBA', (W, H), K), (0, 0), edge)


def blank(): return Image.new('RGBA', (W, H), NONE)


def draw():
    under, hammer, cyl, over = blank(), blank(), blank(), blank()

    # the hammer: a thick spur behind the frame
    part(hammer, mask_of([(18, 8), (30, 6), (38, 13), (44, 24), (36, 28), (30, 18), (20, 15)]), STEEL, wear=4)

    # grip: the revolver's curved black handle
    part(under, mask_of([(32, 40), (60, 48), (53, 60), (46, 72), (44, 86), (45, 98), (20, 99), (13, 92), (16, 80), (24, 62), (28, 48)]), BLACK, hi=4, lo=5)
    d = ImageDraw.Draw(under)
    for y in range(62, 94, 4):                                      # chequering
        for x in range(22, 42, 4):
            if under.getpixel((x, y))[:3] == BLACK[2]: d.point((x + (y // 4) % 2 * 2, y), fill=BLACK[3])
    d.ellipse((30, 72, 34, 76), fill=STEEL[3], outline=K)

    # trigger guard (strip steel, bent by hand) and trigger
    d.line([(52, 56), (54, 68), (60, 73), (80, 73), (87, 68), (90, 54)], fill=K, width=6, joint='curve')
    d.line([(52, 56), (54, 68), (60, 73), (80, 73), (87, 68), (90, 54)], fill=STEEL[2], width=3, joint='curve')
    d.line([(68, 54), (67, 61), (71, 67)], fill=K, width=5); d.line([(68, 54), (67, 61), (71, 67)], fill=STEEL[3], width=2)

    # the frame: behind the cylinder, the top strap over it, the floor under it
    part(under, mask_of([(56, 8), (118, 8), (118, 14), (56, 14)]), STEEL, hi=1, lo=2, wear=6)
    part(under, mask_of([(56, 52), (118, 46), (118, 56), (62, 59)]), STEEL, hi=2, lo=3, rust=4)
    part(under, mask_of([(30, 22), (40, 12), (60, 8), (62, 60), (48, 58), (34, 48)]), BARE, hi=4, lo=6, wear=40, rust=14)
    d.line([(33, 30), (42, 22), (42, 14)], fill=BARE[0]); d.line([(38, 44), (58, 46)], fill=BARE[0])
    for x, y in ((40, 36), (52, 20), (52, 50)):                     # screws
        d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=STEEL[1], outline=K); d.point((x, y), fill=STEEL[4])
    part(under, mask_of(box=(44, 3, 49, 12)), STEEL)                # rear sight: two welded pins
    part(under, mask_of(box=(55, 2, 59, 9)), STEEL)

    # the cylinder: fat enough for shotgun shells
    part(cyl, mask_of(box=(61, 14, 112, 53), r=4), STEEL, hi=6, lo=9, wear=26, rust=8)
    c = ImageDraw.Draw(cyl)
    for y in (23, 36):                                              # flutes
        c.rounded_rectangle((70, y, 108, y + 6), 3, fill=STEEL[0], outline=K); c.line((73, y + 5, 105, y + 5), fill=STEEL[2])
    for x in (66, 109): c.line((x, 16, x, 51), fill=STEEL[0])
    for y in (20, 33, 47): c.rectangle((62, y, 64, y + 2), fill=K)  # stop notches

    # barrel: a thick pipe, a welded rib on top, a tall blade sight, a collar at the cylinder
    part(over, mask_of(box=(114, 16, 180, 43), r=2), TUBE, hi=7, lo=10, wear=30, rust=12)
    part(over, mask_of([(114, 9), (178, 11), (178, 16), (114, 16)]), BLACK, hi=1, lo=2)
    part(over, mask_of([(166, 11), (171, 3), (176, 3), (176, 11)]), STEEL)
    part(over, mask_of(box=(113, 12, 121, 49)), STEEL, hi=5, lo=8, rust=6)
    part(over, mask_of(box=(176, 15, 182, 44)), STEEL, hi=6, lo=9)
    o = ImageDraw.Draw(over)
    for x in range(123, 176, 5): o.point((x, 15), fill=rng.choice([TUBE[4], RUST[1], TUBE[2]]))   # weld bead
    o.line((124, 33, 172, 33), fill=TUBE[1])
    part(over, mask_of([(121, 43), (164, 43), (158, 48), (121, 49)]), STEEL, hi=2, lo=2, rust=5)

    # foregrip: clamped under the barrel, a ribbed tube, light enough that the dark glove reads on it
    part(over, mask_of(box=(137, 43, 164, 51), r=2), STEEL, hi=2, lo=3, wear=4)
    part(over, mask_of([(141, 51), (160, 51), (162, 93), (143, 94)]), TUBE, hi=2, lo=3)
    o = ImageDraw.Draw(over)
    for x, col in ((144, TUBE[3]), (145, TUBE[4]), (146, TUBE[3]), (156, TUBE[1]), (157, TUBE[1]), (158, TUBE[0])): o.line((x, 53, x + 2, 91), fill=col)
    for y in range(60, 86, 6): o.line((143, y, 160, y), fill=TUBE[0])
    part(over, mask_of(box=(139, 92, 165, 98), r=3), TUBE, hi=2, lo=2)
    part(over, mask_of(box=(148, 45, 153, 49), r=2), BARE, hi=1, lo=1)
    return under, hammer, cyl, over


def stack(*layers):
    out = blank()
    for l in layers: out.alpha_composite(l)
    return out


if __name__ == '__main__':
    under, hammer, cyl, over = draw()
    full = stack(hammer, under, cyl, over)
    body = stack(under, cyl, over)                                  # the gun without its hammer
    frame = stack(hammer, under, over)                              # the gun with the cylinder swung out
    shown = Image.new('L', (W, H), 0)
    for x in range(W):
        for y in range(H):
            if full.getpixel((x, y)) != body.getpixel((x, y)): shown.putpixel((x, y), 255)
    part_png = blank(); part_png.paste(full, (0, 0), shown)
    body = stack(under, over)                                       # in the game the window is EMPTY: the cylinder is its own sprite
    for name, im in (('hd', full), ('body', body), ('part', part_png), ('hdbody', frame), ('hdcyl', cyl)):
        im.save(os.path.join(OUT, f'weapon_TrintaEDoze_{name}.png'))
    assert stack(under, cyl, over, part_png).tobytes() == full.tobytes()         # the pieces make the gun
    print(full.size, full.getbbox())
