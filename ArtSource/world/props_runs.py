# 2026-12-25 (Yan: "check all the props from the game to match them all"): sandbags, log barricades and chain-link fence redrawn at double density in code.
# Code, not Gemini: these pieces must join tile to tile. Sizes and pivots are the old ones doubled, so footprints and cover do not change.
import os, random
from PIL import Image, ImageDraw
from props import Prop

DARK = (24, 22, 20, 255)
CANVAS = [(62, 55, 39, 255), (86, 77, 53, 255), (108, 97, 66, 255), (128, 115, 79, 255)]
BARK = [(45, 33, 24, 255), (66, 48, 33, 255), (86, 63, 42, 255), (108, 81, 54, 255)]
WOOD = [(120, 92, 58, 255), (158, 126, 82, 255), (184, 152, 104, 255)]
STEEL = [(48, 53, 55, 255), (86, 93, 96, 255), (124, 131, 132, 255), (163, 168, 164, 255)]
RUST = [(92, 52, 32, 255), (128, 72, 40, 255)]
MOSS = [(64, 78, 42, 255), (88, 102, 54, 255)]

def _bag(d, r, x, y, w=16, h=8):
    """one filled sack: dark rim, lit top, shaded belly, a stitched end and cloth grain"""
    base = r.choice((1, 1, 2)); h2 = h + r.choice((0, 0, -1))
    d.rounded_rectangle([x, y, x + w - 1, y + h2], 3, fill=CANVAS[base], outline=DARK)
    d.line([(x + 3, y + 1), (x + w - 4, y + 1)], fill=CANVAS[min(3, base + 1)]); d.line([(x + 4, y + 2), (x + w - 7, y + 2)], fill=CANVAS[min(3, base + 1)])
    d.line([(x + 2, y + h2 - 1), (x + w - 3, y + h2 - 1)], fill=CANVAS[base - 1])
    d.line([(x + w - 3, y + 2), (x + w - 3, y + h2 - 2)], fill=CANVAS[base - 1])
    for _ in range(7): d.point((x + r.randrange(2, w - 3), y + r.randrange(2, max(3, h2 - 1))), CANVAS[r.choice((base - 1, min(3, base + 1)))])

def _sand_h(im, r, x0, y0, w, rows=3):
    d = ImageDraw.Draw(im)
    for row in range(rows):                                                     # each course below lies over the one above, as in a 3/4 view
        y = y0 + row * 6; off = 8 if row % 2 else 0
        for x in range(x0 - off, x0 + w, 16): _bag(d, r, x, y, 16, 8)

def sandbags(seed):
    r = random.Random(seed); im = Image.new("RGBA", (36, 26)); _sand_h(im, r, 2, 2, 32)
    return Prop(im, (18, 22), (16, 4, 2, -1), scale=2)

def _sand_v(im, r, y0, y1, x0=2):
    d = ImageDraw.Draw(im)
    for col, off in ((0, 0), (1, 6)):
        for y in range(y0 - 12 + off, y1, 11):
            if y + 11 > y0: _bag(d, r, x0 + col * 10, max(y, y0 - 3), 10, 11)

def sandbags_v(seed):
    r = random.Random(seed); im = Image.new("RGBA", (24, 50)); _sand_v(im, r, 3, 34); d = ImageDraw.Draw(im)
    for k in range(2): _bag(d, r, 2, 34 + k * 6, 20, 8)                          # the southern end: a short front face
    return Prop(im, (12, 46), (11, 4, 1, -1), scale=2)

def sandbags_c(seed):
    r = random.Random(seed); im = Image.new("RGBA", (36, 60)); _sand_v(im, r, 3, 36, 8); _sand_h(im, r, 2, 36, 32)
    return Prop(im, (18, 56), (16, 4, 2, -1), scale=2)

def _end(d, r, cx, cy, rx=4, ry=4):
    d.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=WOOD[1], outline=DARK)
    d.ellipse([cx - rx + 2, cy - ry + 2, cx + rx - 2, cy + ry - 2], outline=WOOD[0])
    d.point((cx - 1, cy - 2), WOOD[2]); d.point((cx, cy), BARK[1])

def _log_h(d, r, x, y, n):
    d.rounded_rectangle([x, y, x + n, y + 9], 3, fill=BARK[2], outline=DARK)
    d.line([(x + 2, y + 1), (x + n - 3, y + 1)], fill=BARK[3]); d.line([(x + 2, y + 7), (x + n - 2, y + 7)], fill=BARK[1]); d.line([(x + 2, y + 8), (x + n - 2, y + 8)], fill=BARK[0])
    for _ in range(7):                                                          # bark furrows
        bx, by = x + r.randrange(2, max(3, n - 8)), y + r.randrange(2, 7); d.line([(bx, by), (bx + r.randrange(2, 6), by)], fill=BARK[r.choice((0, 1, 3))])
    if r.random() < 0.35:
        for _ in range(8): d.point((x + r.randrange(3, 14), y + r.randrange(1, 3)), MOSS[r.randrange(2)])
    _end(d, r, x + n - 2, y + 5, 3, 4)

def logs(seed):
    r = random.Random(seed); im = Image.new("RGBA", (44, 26)); d = ImageDraw.Draw(im)
    _log_h(d, r, 2 + r.randrange(2), 12, 20); _log_h(d, r, 19 + r.randrange(3), 13, 20); _log_h(d, r, 9 + r.randrange(5), 4, 22)
    return Prop(im, (22, 22), (18, 4, 1, -1), scale=2)

def _log_v(d, r, x, y0, y1):
    d.rounded_rectangle([x, y0, x + 11, y1], 3, fill=BARK[2], outline=DARK)
    d.line([(x + 2, y0 + 2), (x + 2, y1 - 2)], fill=BARK[3]); d.line([(x + 9, y0 + 2), (x + 9, y1 - 2)], fill=BARK[1]); d.line([(x + 10, y0 + 2), (x + 10, y1 - 2)], fill=BARK[0])
    for _ in range((y1 - y0) // 4):
        bx, by = x + r.randrange(2, 10), y0 + r.randrange(2, max(3, y1 - y0 - 8)); d.line([(bx, by), (bx, by + r.randrange(2, 6))], fill=BARK[r.choice((0, 1, 3))])
    _end(d, r, x + 5, y1 - 3, 5, 3)

def logs_v(seed):
    r = random.Random(seed); im = Image.new("RGBA", (28, 46)); d = ImageDraw.Draw(im)
    _log_v(d, r, 2, 2 + r.randrange(3), 42); _log_v(d, r, 14, 2 + r.randrange(3), 40 - r.randrange(3))
    return Prop(im, (14, 42), (11, 4, 1, -1), scale=2)

def logs_c(seed):
    r = random.Random(seed); im = Image.new("RGBA", (44, 56)); d = ImageDraw.Draw(im)
    _log_v(d, r, 10, 3, 40); _log_v(d, r, 22, 3, 38)
    _log_h(d, r, 2, 42, 20); _log_h(d, r, 19, 43, 22); _log_h(d, r, 9, 34, 24)
    return Prop(im, (22, 52), (18, 4, 1, -1), scale=2)

def _post(d, r, x, y0, y1):
    d.rectangle([x, y0, x + 3, y1], fill=STEEL[1], outline=DARK); d.line([(x + 1, y0 + 1), (x + 1, y1 - 1)], fill=STEEL[2])
    d.rectangle([x - 1, y0 - 1, x + 4, y0 + 1], fill=STEEL[2], outline=DARK)
    for _ in range(4): d.point((x + r.randrange(1, 3), r.randrange(y0 + 3, y1 - 1)), RUST[r.randrange(2)])

def _fence(seed, torn=False, end=False):
    r = random.Random(seed); im = Image.new("RGBA", (36, 34)); d = ImageDraw.Draw(im)
    for y in range(6, 26):                                                       # diamond mesh, a period of 8 so tiles join
        for x in range(2, 34):
            if torn and x > 14 + abs(y - 24) // 2 and y > 24 - (x * 7 % 13): continue
            if (x + y) % 8 == 0: im.putpixel((x, y), STEEL[2])
            elif (x - y) % 8 == 0: im.putpixel((x, y), STEEL[1])
    for _ in range(14):                                                          # rust on the wire
        x, y = r.randrange(3, 33), r.randrange(7, 25)
        if im.getpixel((x, y))[3]: im.putpixel((x, y), RUST[r.randrange(2)])
    d.rectangle([2, 4, 33, 6], fill=STEEL[2], outline=None); d.line([(2, 3), (33, 3)], fill=DARK); d.line([(2, 4), (33, 4)], fill=STEEL[3]); d.line([(2, 6), (33, 6)], fill=STEEL[0])
    d.line([(2, 26), (33, 26)], fill=STEEL[1])
    _post(d, r, 2, 3, 30)
    if end: _post(d, r, 30, 3, 30)
    return Prop(im, (18, 30), None, scale=2)

def fence(seed): return _fence(seed)
def fence_torn(seed): return _fence(seed, torn=True)
def fence_end(seed): return _fence(seed, end=True)

def fence_v(seed):
    """a run going north-south is seen edge-on: two rails, the mesh as a thin strip between, a post every tile"""
    r = random.Random(seed); im = Image.new("RGBA", (12, 48)); d = ImageDraw.Draw(im)
    for y in range(2, 46):
        im.putpixel((4, y), DARK); im.putpixel((5, y), STEEL[2 if y % 4 < 2 else 1]); im.putpixel((6, y), STEEL[1 if y % 4 < 2 else 0]); im.putpixel((7, y), DARK)
    for _ in range(5): im.putpixel((r.choice((5, 6)), r.randrange(4, 44)), RUST[r.randrange(2)])
    _post(d, r, 4, 3, 16); _post(d, r, 4, 26, 39)
    return Prop(im, (6, 44), None, scale=2)

# pipes: the overhead heating line (two foil-wrapped pipes, post every few tiles), floor duct pipe and a small stack. Ends run off the canvas so tiles join.
FOIL = [(52, 56, 59, 255), (80, 84, 86, 255), (108, 112, 113, 255), (136, 140, 139, 255), (168, 170, 166, 255)]
CONC = [(74, 72, 66, 255), (104, 101, 92, 255), (134, 130, 119, 255)]

def _tube(d, r, y, h, tones, w=32, seams=16, torn=0):
    """a horizontal pipe: dark rim top and bottom, a lit upper third, seams and rivets; variants add torn foil"""
    shade = [3, 4, 4, 3, 2, 2, 1, 1, 0, 0]
    for j in range(h): d.line([(0, y + j), (w - 1, y + j)], fill=tones[max(0, min(len(tones) - 1, shade[j * len(shade) // h]))])
    d.line([(0, y - 1), (w - 1, y - 1)], fill=DARK); d.line([(0, y + h), (w - 1, y + h)], fill=DARK)
    off = r.randrange(seams)
    for x in range(off, w, seams):
        d.line([(x, y), (x, y + h - 1)], fill=tones[1]); d.line([(x + 1, y + 1), (x + 1, y + h - 2)], fill=tones[min(len(tones) - 1, 3)])
        d.point((x - 2, y + 2), tones[0]); d.point((x - 2, y + h - 3), tones[0])
    for _ in range(torn):
        x = r.randrange(2, w - 10); n = r.randrange(4, 9)
        for i in range(n):
            top = y + 2 + (i in (0, n - 1)) + r.randrange(2); bot = y + h - 3 - r.randrange(2)
            d.line([(x + i, top), (x + i, max(top, bot))], fill=RUST[i % 3 != 0]); d.point((x + i, top - 1), tones[4])
    for _ in range(10): d.point((r.randrange(w), y + r.randrange(2, h - 1)), r.choice((tones[1], tones[2], RUST[1])))

def _heat(seed, post):
    r = random.Random(seed); v = (seed - 1000) // 77 % 7; im = Image.new("RGBA", (32, 58)); d = ImageDraw.Draw(im)
    _tube(d, r, 2, 8, FOIL, torn=1 if v in (1, 4) else 0)
    _tube(d, r, 12, 8, [FOIL[0]] + FOIL[:4], torn=1 if v in (2, 4) else 0)             # the farther one a step darker
    if v == 3:                                                                          # a red valve wheel on top
        d.rectangle([14, 0, 17, 3], fill=STEEL[2]); d.line([(11, 0), (20, 0)], fill=(176, 56, 40, 255)); d.line([(12, 1), (19, 1)], fill=(122, 36, 28, 255))
    if v == 5:
        for _ in range(16): d.point((r.randrange(32), r.choice((2, 2, 3, 12, 13))), MOSS[r.randrange(2)])
    if v == 6:                                                                          # a mended sleeve
        for y0 in (2, 12): d.rectangle([11, y0, 19, y0 + 7], fill=STEEL[1], outline=DARK); d.line([(12, y0 + 1), (18, y0 + 1)], fill=STEEL[3])
    if post:
        d.rectangle([6, 20, 25, 23], fill=CONC[1], outline=DARK); d.line([(7, 21), (24, 21)], fill=CONC[2])
        d.rectangle([12, 24, 18, 56], fill=CONC[1], outline=DARK); d.line([(13, 24), (13, 55)], fill=CONC[2]); d.line([(17, 24), (17, 55)], fill=CONC[0])
        for _ in range(8): d.point((r.randrange(13, 18), r.randrange(25, 55)), r.choice((CONC[0], RUST[0])))
    return Prop(im, (16, 56), None, True, scale=2)        # overhead: you walk under it, so it stands above your head and fades over you

def pipe(seed): return _heat(seed, False)
def pipepost(seed): return _heat(seed, True)

def floorpipe(seed):
    r = random.Random(seed); im = Image.new("RGBA", (32, 14)); d = ImageDraw.Draw(im)
    for x in (5, 23): d.rectangle([x, 9, x + 3, 12], fill=STEEL[0], outline=DARK)
    _tube(d, r, 3, 7, STEEL[:1] + STEEL, seams=20, torn=1 if (seed - 1000) // 77 % 3 == 0 else 0)
    return Prop(im, (16, 14), None, False, scale=2)

def pipes(seed):
    """three lengths of steel pipe stacked, the open ends showing (round hollow ends, so it never reads as logs)"""
    r = random.Random(seed); im = Image.new("RGBA", (36, 26)); d = ImageDraw.Draw(im)
    tones = [STEEL, [RUST[0], RUST[0], RUST[1], (156, 92, 52, 255)]][(seed - 1000) // 77 % 4 == 0]
    for x, y in ((2, 13), (16, 13), (9, 4)):
        x += r.randrange(3)
        d.rounded_rectangle([x, y, x + 17, y + 10], 4, fill=tones[1], outline=DARK); d.line([(x + 3, y + 2), (x + 14, y + 2)], fill=tones[3]); d.line([(x + 3, y + 8), (x + 14, y + 8)], fill=tones[0])
        d.ellipse([x, y, x + 8, y + 10], fill=tones[2], outline=DARK); d.ellipse([x + 2, y + 2, x + 6, y + 8], fill=DARK); d.line([(x + 3, y + 7), (x + 5, y + 7)], fill=tones[0])
    return Prop(im, (18, 24), (15, 4, 2, -1), scale=2)

NAMES = ("sandbags", "sandbags_v", "sandbags_c", "logs", "logs_v", "logs_c", "fence", "fence_torn", "fence_end", "fence_v", "pipe", "pipepost", "floorpipe", "pipes")
NEW = {} if os.environ.get("NO_GEM") else {n: globals()[n] for n in NAMES}
VARIANTS = {n: 16 for n in NEW}
