"""Variants of the Varga revolver at the other guns' pixel density (under 200 px wide, so the game keeps point filtering), from drafts already paid for.
py ArtSource/weapons/pixellab_varga/crisp.py  -> crisp_<a|b|c>.png here (no spend)."""
import os
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
N = ((1, 0), (-1, 0), (0, 1), (0, -1))

def cut(path):
    """white backdrop out (raw drafts) -> RGBA."""
    im = Image.open(path).convert('RGBA'); W, H = im.size; m = im.convert('RGB'); key = (255, 0, 254)
    for q in [(x, y) for x in range(0, W, 4) for y in (0, H - 1)] + [(x, y) for y in range(0, H, 4) for x in (0, W - 1)]:
        if m.getpixel(q) != key and min(m.getpixel(q)) > 225: ImageDraw.floodfill(m, q, key, thresh=30)
    for y in range(H):
        for x in range(W):
            if m.getpixel((x, y)) == key or min(m.getpixel((x, y))) > 244: im.putpixel((x, y), (0, 0, 0, 0))
    return im

STEEL = ['1d242b', '2b343d', '3b4752', '4e5d69', '6e8291', 'a9bac6']   # the .45 Service's blued steel, plus a glint
WOOD = ['3a1d19', '4c2823', '5d322b', '7a4438', '96594a']                   # the Service Revolver's grip
BLUE = '3c6079'

def finish(im):
    """Each pixel snapped to the game guns' own ramps by brightness: grip to the wood, the rest to steel (blued flecks of the frame kept)."""
    W, H = im.size; a = im.getchannel('A').point(lambda v: 255 if v > 127 else 0); px = im.load()
    wood = Image.new('L', (W, H), 0)
    for y in range(H):
        for x in range(W):
            r, g, b, _ = px[x, y]
            if a.getpixel((x, y)) and r > g + 18 and x < W * 0.28 and y > H * 0.35: wood.putpixel((x, y), 255)
    def lum(x, y): r, g, b, _ = px[x, y]; return 0.3 * r + 0.59 * g + 0.11 * b
    cuts = {}
    for name, ramp, shares in (('wood', WOOD, (0.08, 0.25, 0.75, 0.93)), ('steel', STEEL, (0.18, 0.42, 0.68, 0.84, 0.95))):
        v = sorted(lum(x, y) for y in range(H) for x in range(W) if a.getpixel((x, y)) and (wood.getpixel((x, y)) > 0) == (name == 'wood'))
        cuts[name] = (ramp, [v[int(len(v) * f)] for f in shares])
    flat = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    for y in range(H):
        for x in range(W):
            if not a.getpixel((x, y)): continue
            r, g, b, _ = px[x, y]; name = 'wood' if wood.getpixel((x, y)) else 'steel'; ramp, cut = cuts[name]
            h = BLUE if name == 'steel' and b > r + 35 else ramp[sum(lum(x, y) > t for t in cut)]
            flat.putpixel((x, y), tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,))
    for _ in range(2):                                                              # lone pixels take the colour around them
        src = flat.copy()
        for y in range(1, H - 1):
            for x in range(1, W - 1):
                c = src.getpixel((x, y))
                near = [src.getpixel((x + i, y + j)) for i in (-1, 0, 1) for j in (-1, 0, 1) if (i or j)]
                near = [n for n in near if n[3]]
                if c[3] and near and near.count(c) < 2: flat.putpixel((x, y), max(set(near), key=near.count))
    out = Image.new('RGBA', (W + 8, H + 8), (0, 0, 0, 0)); out.paste(flat, (4, 4), a); src = out.copy()
    for y in range(out.height):
        for x in range(out.width):
            if not src.getpixel((x, y))[3] and any(0 <= x + i < out.width and 0 <= y + j < out.height and src.getpixel((x + i, y + j))[3] for i, j in N):
                out.putpixel((x, y), (0, 0, 0, 255))
    b = out.getbbox(); return out.crop((b[0] - 4, b[1] - 4, b[2] + 4, b[3] + 4))

if __name__ == '__main__':
    big = Image.open(os.path.join(D, 'candidate_c.png')).convert('RGBA')
    k = 124 / (big.getbbox()[2] - big.getbbox()[0])
    small = big.resize((round(big.width * k), round(big.height * k)), Image.BOX)
    for tag, im in (('a', cut(os.path.join(D, 'raw_a.png'))), ('b', cut(os.path.join(D, 'raw_b.png'))), ('c', small)):
        out = finish(im); out.save(os.path.join(D, f'crisp_{tag}.png')); print(tag, out.size)
