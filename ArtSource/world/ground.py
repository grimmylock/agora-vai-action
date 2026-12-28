# Tileable 64x64 ground textures + small decals for the 3/4 world (Batch 30).
# Quiet, low-contrast, flat patches - the props carry the detail (STYLE_RESEARCH section 3).
import numpy as np
from PIL import Image, ImageDraw
from worldlib import *

S = 64

def base(pal, seed, cuts, cells=(16, 8, 4), weights=(0.55, 0.3, 0.15)):
    n = fbm(S, S, seed, cells, weights)
    n = (n - n.min()) / (n.max() - n.min() + 1e-6)
    return quantize(n, pal, cuts)

def speckle(im, seed, cols, dens):
    r = rng(seed); a = np.array(im)
    for _ in range(int(S * S * dens)):
        x, y = r.randrange(S), r.randrange(S); a[y, x] = r.choice(cols)
    return Image.fromarray(a, "RGBA")

def blades(im, seed, pal, n):
    r = rng(seed)
    for _ in range(n):
        x, y = r.randrange(S), r.randrange(S); c = r.choice(pal)
        px(im, x, y, c); px(im, x, (y - 1) % S, c)
        if r.random() < .4: px(im, (x + 1) % S, (y - 1) % S, c)
    return im

def grass(seed, pal=None):
    pal = pal or P["grass"]
    im = base(pal[:4], seed, [0.25, 0.55, 0.8])
    im = blades(im, seed + 1, [pal[3], pal[4]], 90)
    im = blades(im, seed + 2, [pal[0]], 50)
    return im

def darkgrass(seed):
    pal = P["darkgrass"]
    im = base(pal, seed, [0.3, 0.6, 0.85])
    im = blades(im, seed + 1, [pal[3], P["grass"][3]], 70)
    return speckle(im, seed + 3, [P["forest"][0]], 0.02)

def dirt(seed):
    pal = P["dirt"]
    im = base(pal, seed, [0.2, 0.5, 0.82], cells=(16, 8, 2), weights=(0.5, 0.3, 0.2))
    im = speckle(im, seed + 1, [pal[3], P["gravel"][3]], 0.02)
    return speckle(im, seed + 2, [pal[0]], 0.02)

def mud(seed):
    pal = P["mud"]
    im = base(pal, seed, [0.12, 0.45, 0.93], cells=(32, 16, 8), weights=(0.5, 0.35, 0.15))
    return speckle(im, seed + 2, [pal[3], pal[0]], 0.02)

def water(seed):
    pal = P["water"]
    im = base(pal[:3], seed, [0.15, 0.9], cells=(32, 16, 8))
    r = rng(seed + 5); d = ImageDraw.Draw(im)
    for _ in range(8):                                                             # ripple glints
        x, y = r.randrange(S), r.randrange(S); l = r.randint(2, 4)
        d.line([(x, y), (x + l, y)], fill=pal[3])
    return im

def asphalt(seed):
    pal = P["asphalt"]
    im = base(pal, seed, [0.25, 0.55, 0.85], cells=(16, 4, 2), weights=(0.4, 0.35, 0.25))
    im = speckle(im, seed + 1, [pal[3], P["gravel"][2]], 0.03)
    r = rng(seed + 7); d = ImageDraw.Draw(im)
    for _ in range(2):                                                              # hairline cracks
        x, y = r.randrange(S), r.randrange(S)
        for k in range(r.randint(5, 10)):
            nx, ny = x + r.choice((-1, 0, 1)), y + r.choice((0, 1))
            px(im, nx % S, ny % S, pal[0]); x, y = nx, ny
    return im

def concrete(seed, slab=32):
    pal = P["concrete"]
    im = base(pal[1:5], seed, [0.2, 0.55, 0.88], cells=(32, 8, 4))
    im = speckle(im, seed + 1, [pal[0], pal[4]], 0.02)
    d = ImageDraw.Draw(im)
    for k in range(0, S, slab):                                                     # slab joints
        d.line([(k, 0), (k, S - 1)], fill=pal[0]); d.line([(0, k), (S - 1, k)], fill=pal[0])
    return im

def sand(seed):
    pal = P["sand"]
    im = base(pal, seed, [0.25, 0.55, 0.85], cells=(32, 16, 4))
    return speckle(im, seed + 1, [pal[0], P["gravel"][3]], 0.015)

def gravel(seed):
    pal = P["gravel"]
    im = base(pal, seed, [0.3, 0.5, 0.75], cells=(8, 4, 2), weights=(0.3, 0.35, 0.35))
    return speckle(im, seed + 1, [pal[3], pal[0], P["rock"][4]], 0.06)

def cave(seed):
    pal = P["cave"]
    im = base(pal, seed, [0.3, 0.6, 0.85], cells=(16, 8, 4))
    return speckle(im, seed + 1, [pal[3], pal[0]], 0.03)

def floor(seed):
    pal = P["floor"]
    im = Image.new("RGBA", (S, S), pal[2]); d = ImageDraw.Draw(im); r = rng(seed)
    for y in range(0, S, 8):                                                        # worn planks
        d.line([(0, y + 7), (S - 1, y + 7)], fill=pal[0])
        off = (y * 13 + seed) % 24
        for x in range(off, S, 24): d.line([(x, y), (x, y + 6)], fill=pal[1])
        for x in range(S):
            if r.random() < .06: px(im, x, y + r.randrange(7), pal[3])
            if r.random() < .03: px(im, x, y + r.randrange(7), pal[1])
    return im

def lab(seed):
    pal = P["lab"]
    im = Image.new("RGBA", (S, S), pal[2]); d = ImageDraw.Draw(im); r = rng(seed)
    for k in range(0, S, 32):
        d.line([(k, 0), (k, S - 1)], fill=pal[1]); d.line([(0, k), (S - 1, k)], fill=pal[1])
    for _ in range(40): px(im, r.randrange(S), r.randrange(S), r.choice((pal[3], pal[1])))
    return im

def kitchen(seed):
    """2026-11-24 (Yan: white kitchen tiles): a checker of small white and pale grey-green tiles with dark grout, a few cracks and stains, for kitchens and bathrooms (GroundType.KitchenTile)."""
    A, B, G = hx("#cfcdc3"), hx("#b9beb6"), hx("#7f847d")
    im = Image.new("RGBA", (S, S), A); d = ImageDraw.Draw(im); r = rng(seed)
    for ty in range(0, S, 16):
        for tx in range(0, S, 16):
            if ((tx // 16) + (ty // 16)) % 2: d.rectangle((tx, ty, tx + 15, ty + 15), fill=B)
    for k in range(0, S, 16): d.line([(k, 0), (k, S - 1)], fill=G); d.line([(0, k), (S - 1, k)], fill=G)
    for _ in range(50): px(im, r.randrange(S), r.randrange(S), r.choice((hx("#a9aaa0"), hx("#dedcd2"), hx("#9a9c93"))))
    for _ in range(3):                                                                    # a hairline crack
        x, y = r.randrange(S), r.randrange(S)
        for _k in range(r.randint(6, 12)): px(im, x % S, y % S, hx("#6f736c")); x += r.choice((0, 1)); y += 1
    return im

def boards(seed):
    """2026-11-26 (Yan: the jetties are a different, brighter wood than the grey driftwood houses): weathered grey boards laid across the walkway, dark gaps, nail heads, damp stains and a little moss (GroundType.Boards)."""
    pal = [hx("#4a443c"), hx("#5c5750"), hx("#6d675c"), hx("#7a756b")]
    im = Image.new("RGBA", (S, S), pal[1]); d = ImageDraw.Draw(im); r = rng(seed)
    for ty in range(0, S, 8):
        tone = r.choice(pal[1:]); d.rectangle((0, ty, S - 1, ty + 6), fill=tone)
        d.line([(0, ty + 7), (S - 1, ty + 7)], fill=hx("#1d1b18"))                                          # the gap between boards
        cut = r.randrange(6, S - 6)                                                                         # a butt joint with two nails each side
        d.line([(cut, ty), (cut, ty + 6)], fill=hx("#2a2723"))
        for nx in (cut - 4, cut + 4, 3, S - 4): px(im, nx % S, ty + 2, hx("#2a2723")); px(im, nx % S, ty + 3, hx("#8a8478"))
        for _ in range(r.randint(2, 5)): px(im, r.randrange(S), ty + r.randrange(7), r.choice((pal[0], pal[3])))   # grain
    for _ in range(40): px(im, r.randrange(S), r.randrange(S), hx("#3a382f"))                               # damp stains
    for _ in range(14): px(im, r.randrange(S), r.randrange(S), hx("#4b5a3c"))                               # moss
    return im

def grate(seed):
    """A steel catwalk deck (the Depths' flooded levels, Yan 2026-11-04: "walk in platforms ... all rusted up and maybe with some moss
    from being wet all the time"; no guard rails). Bar grating: bearing bars every 3 px with the black water showing between them, a
    cross rod every 8, a heavier frame seam every 16 (one panel a tile). Rust eats it in patches, moss grows where it stays wet."""
    st = P["steel"]
    gap = hx("#0e1412")                                                                   # the water, far below, through the grating
    im = Image.new("RGBA", (S, S), gap); a = np.array(im)
    # rust and moss are laid on by WorldArt (Rusty) with its own noise, so they don't repeat every 4 tiles like a tiling texture would
    for y in range(S):
        for x in range(S):
            seam = x % 16 == 0 or y % 16 == 0
            slot = x % 3 == 0 and y % 5 != 2 and not seam                                 # 1 px slots between the bearing bars
            if slot: continue
            c = st[2] if x % 3 == 1 else st[1]                                            # each bar lit on its left, shaded on its right
            if y % 5 == 2 and x % 3 == 0: c = st[1]                                       # the cross rods
            if seam: c = st[3] if (y % 16 == 1 or x % 16 == 1) else st[2]
            if seam and (x % 16 == 0) and (y % 16 == 0): c = st[1]
            a[y, x] = c
    return Image.fromarray(a, "RGBA")

def flagstone(seed):
    """2026-11-20 the cathedral floor: a checker of large flags in two cool greys, dark grout, hairline cracks, wear in the middle of each flag, a few dark stains and chips (64x64, tiles)."""
    r = rng(seed); n = fbm(S, S, seed, (16, 8, 4), (0.5, 0.3, 0.2)); n = (n - n.min()) / (n.max() - n.min() + 1e-6)
    A = ramp("#3a3d44", "#454952", "#515662", "#60666f"); B = ramp("#2c2e35", "#363941", "#41454e", "#4d525c"); GR = hx("#16171a")
    im = blank(S, S)
    for y in range(S):
        for x in range(S):
            fx, fy = x // 16, y // 16; pal = A if (fx + fy) % 2 == 0 else B
            v = n[y, x]; i = 0 if v < .25 else 1 if v < .55 else 2 if v < .85 else 3
            if x % 16 == 0 or y % 16 == 0: c = GR
            elif x % 16 == 1 or y % 16 == 1: c = pal[min(3, i + 1)]                  # the lit lip of the flag (top-left)
            elif x % 16 == 15 or y % 16 == 15: c = pal[max(0, i - 1)]
            else: c = pal[i]
            im.putpixel((x, y), c)
    for _ in range(7):                                                                    # hairline cracks
        x, y = r.randrange(S), r.randrange(S)
        for _k in range(r.randint(4, 10)):
            px(im, x % S, y % S, GR); x += r.choice((-1, 0, 1)); y += r.choice((0, 1, 1))
    for _ in range(5):                                                                    # dark stains
        cx, cy = r.randrange(S), r.randrange(S)
        for _k in range(r.randint(6, 14)): px(im, (cx + r.randint(-3, 3)) % S, (cy + r.randint(-3, 3)) % S, hx("#1a1b1f"))
    return im

GROUNDS = {
    "grass": grass, "darkgrass": darkgrass, "dirt": dirt, "mud": mud, "asphalt": asphalt, "concrete": concrete,
    "floor": floor, "labtile": lab, "sand": sand, "gravel": gravel, "water": water, "cavefloor": cave, "grate": grate, "flagstone": flagstone, "kitchentile": kitchen, "boards": boards,
}
import lab_floors as _lf
GROUNDS.update({"lab" + k: (lambda fn=fn, b=b: (lambda seed=3: _lf.mk(b, 5, fn)))() for k, (fn, b) in {"concrete": _lf.V["A_cold_concrete"], "steel": _lf.V["B_steel_plate"], "lino": _lf.V["C_linoleum"], "grate": _lf.V["D_grated_metal"]}.items()})   # 2026-12-07: four lab floors (labconcrete / labsteel / lablino / labgrate), picked per zone in WorldArt.LabFloorFor
try:
    import sys as _sys, os as _os; _sys.path.insert(0, _os.path.join(_os.path.dirname(_os.path.abspath(__file__)), "tiles_pl")); import pl_ground; (None if _os.environ.get("NO_PL") else pl_ground.register(GROUNDS))   # 2026-11-21: Pixel Lab ground textures (tiles_pl), used in place of the procedural ones
except ImportError:
    pass

# ---------------- decals (walkable decoration, baked into the ground layer)
def tuft(seed, pal=None):
    pal = pal or P["grass"]; r = rng(seed); im = blank(8, 7)
    for k in range(r.randint(4, 6)):
        x = 1 + r.randrange(6); h = r.randint(3, 6)
        for y in range(h): px(im, x + (1 if y > h - 2 and r.random() < .5 else 0), 6 - y, pal[4] if y > h - 3 else pal[3] if y > 1 else pal[2])
    return outline(im, (*P["grass"][0][:3], 255))

def flowers(seed):
    r = rng(seed); im = tuft(seed + 3)
    for _ in range(r.randint(1, 3)):
        px(im, 1 + r.randrange(6), r.randrange(3), r.choice((hx("#c9b458"), hx("#d8d2c0"), hx("#a8606a"))))
    return im

def pebbles(seed):
    r = rng(seed); im = blank(8, 6)
    for _ in range(3):
        x, y = r.randrange(6), r.randrange(4)
        px(im, x, y, P["rock"][3]); px(im, x + 1, y, P["rock"][2]); px(im, x, y + 1, P["rock"][1])
    return im

def leaves(seed):
    r = rng(seed); im = blank(10, 8)
    for _ in range(7): px(im, r.randrange(10), r.randrange(8), r.choice((P["redleaf"][3], P["drygrass"][2], P["dirt"][3])))
    return im

def litter(seed):
    r = rng(seed); im = blank(8, 6)
    c = r.choice((hx("#8a8270"), hx("#6b5f4c"), P["tin"][2], P["rust"][2]))
    x, y = r.randrange(0, 5), r.randrange(0, 4)
    for dx in range(3): px(im, x + dx, y, c); px(im, x + dx, y + 1, tuple(int(v * .75) for v in c[:3]) + (255,))
    px(im, r.randrange(8), r.randrange(6), c)
    return im

def bones(seed):
    im = blank(10, 6); c = hx("#cfc6ae"); s = hx("#8f8774")
    for x in range(1, 8): px(im, x, 2, c)
    for p in ((0, 1), (0, 3), (8, 1), (8, 3)): px(im, *p, c)
    for x in range(2, 7): px(im, x, 3, s)
    disc(im, 6, 4, 1.5, c)
    return outline(im, (*s[:3], 255))

def puddle(seed):
    r = rng(seed); im = blank(14, 7)
    for y in range(7):
        for x in range(14):
            if ((x - 6.5) / 6.5) ** 2 + ((y - 3) / 3) ** 2 <= 1 - r.random() * 0.15: px(im, x, y, P["water"][2])
    for x in range(4, 8): px(im, x, 2, P["water"][3])
    return im

def crack(seed):
    r = rng(seed); im = blank(12, 8); x, y = 1, r.randrange(2, 6)
    for _ in range(11):
        px(im, x, y, P["asphalt"][0]); x += 1; y = max(0, min(7, y + r.choice((-1, 0, 0, 1))))
    return im

def oilstain(seed):
    r = rng(seed); im = blank(12, 7)
    for y in range(7):
        for x in range(12):
            if ((x - 5.5) / 5.5) ** 2 + ((y - 3) / 3) ** 2 <= 1 - r.random() * 0.3: px(im, x, y, (24, 24, 26, 120))
    return im

# Batch 92 (Yan: "make it dark, gritty, dirty, bloody"): lab grime. Old blood is brown-red, never bright; it reads on
# lab tile and concrete under the dark wash.
BLOOD = (hx("#3a0f0c"), hx("#55160f"), hx("#6e2219"), hx("#84301f"))

def blob(im, cx, cy, rx, ry, col, r, rough=0.3, a=255):
    w, h = im.size
    for y in range(h):
        for x in range(w):
            if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1 - r.random() * rough: px(im, x, y, (*col[:3], a))

def blood(seed):                                   # a pool: dark dried rim, wetter middle, a lobe or two that ran off
    r = rng(seed); im = blank(18, 12)
    blob(im, 8.5, 6, 7.6, 4.6, BLOOD[0], r, 0.4)
    for _ in range(r.randint(1, 3)): blob(im, r.randint(3, 14), r.randint(3, 8), r.uniform(2, 3.5), r.uniform(1.5, 2.5), BLOOD[1], r, 0.35)
    blob(im, 8.5, 6, 5.2, 3.0, BLOOD[1], r, 0.35)
    blob(im, 8, 5.5, 3.2, 1.8, BLOOD[2], r, 0.3)
    for _ in range(5): px(im, r.randrange(18), r.randrange(12), BLOOD[0])
    px(im, 7, 5, BLOOD[3]); px(im, 8, 5, BLOOD[3])
    return im

def splat(seed):                                   # spatter: drops flung one way, a few big ones
    r = rng(seed); im = blank(16, 12); ang = r.uniform(0, 6.28)
    import math
    for _ in range(r.randint(12, 18)):
        d = r.uniform(0, 7); x = int(8 + math.cos(ang) * d + r.uniform(-2, 2)); y = int(6 + math.sin(ang) * d * 0.7 + r.uniform(-1.5, 1.5))
        px(im, x, y, r.choice(BLOOD[:3]))
        if r.random() < .3: px(im, x + 1, y, BLOOD[0])
    blob(im, 8, 6, 2.2, 1.6, BLOOD[1], r, 0.2)
    return im

def bloodtrail(seed):                              # a dragged smear: overlapping smudges and drips, reads in any direction
    r = rng(seed); im = blank(16, 14)
    for _ in range(r.randint(3, 5)):
        blob(im, r.uniform(4, 12), r.uniform(4, 10), r.uniform(1.5, 3.2), r.uniform(1.2, 2.4), r.choice(BLOOD[:2]), r, 0.45, r.choice((200, 230, 255)))
    for _ in range(r.randint(4, 8)): px(im, r.randrange(16), r.randrange(14), r.choice(BLOOD[:3]))
    return im

def grime(seed):                                   # a broad dark stain: soot, mould, old water
    r = rng(seed); im = blank(22, 14)
    blob(im, 10.5, 7, 10.5, 6.5, (28, 26, 20), r, 0.5, 80)
    blob(im, r.randint(6, 15), r.randint(4, 9), 5, 3, (22, 20, 15), r, 0.45, 100)
    for _ in range(r.randint(2, 4)): blob(im, r.randint(2, 19), r.randint(2, 11), 1.6, 1.2, (40, 44, 30), r, 0.3, 120)   # mould spots
    return im

def scorch(seed):                                  # burnt floor with a grey ash ring
    r = rng(seed); im = blank(14, 9)
    blob(im, 6.5, 4.5, 6.5, 4.2, (40, 38, 34), r, 0.3, 140)
    blob(im, 6.5, 4.5, 4.0, 2.6, (14, 13, 12), r, 0.25, 210)
    return im

def papers(seed):                                  # dropped sheets and a folder
    r = rng(seed); im = blank(12, 8)
    for _ in range(r.randint(2, 4)):
        x, y = r.randrange(9), r.randrange(6); c = r.choice((hx("#b9b3a0"), hx("#a39d88"), hx("#8f8a78")))
        for dx in range(3):
            for dy in range(2): px(im, x + dx, y + dy, c)
        px(im, x + 1, y, hx("#6b675a"))
    return im

def glass(seed):                                   # broken glass: pale glints
    r = rng(seed); im = blank(10, 7)
    for _ in range(r.randint(6, 9)): px(im, r.randrange(10), r.randrange(7), r.choice((hx("#a7c0c4"), hx("#7f9599"), hx("#d6e2e0"))))
    return im

def clawmarks(seed):
    """gouges dragged side by side into the rock (the Elder Gaunt's arena): a dark cut with a faint lit lip under it, thin at both ends. 2 to 4 of them, at any of several slants"""
    r = np.random.RandomState(seed); im = blank(30, 28); slope = [0.55, -0.45, 0.2, 0.9, -0.8, -0.15, 0.4, -0.3][(seed // 13) % 8]
    bend = r.uniform(0.8, 3.2) * (1 if r.rand() < 0.5 else -1); count = int(r.randint(2, 5)); gap = int(r.randint(4, 6))
    for k in range(count):
        n = int(r.randint(10, 21)); x0 = 3 + int(r.randint(0, 5)) + k; y0 = 14 - slope * n / 2 + (k - (count - 1) / 2.0) * gap
        for i in range(n):
            u = i / (n - 1.0); x = x0 + i; y = int(round(y0 + slope * i - bend * np.sin(u * np.pi)))
            thick = 2 if 0.2 < u < 0.75 else 1
            for t in range(thick): px(im, x, y + t, hx("#120d0c", 235))
            if 0.1 < u < 0.9: px(im, x, y + thick, hx("#7d7064", 150))
    return im.transpose(Image.FLIP_LEFT_RIGHT) if r.rand() < 0.5 else im

def oldblood(seed):
    """blood that dried into the rock: a lopsided dull stain with a darker middle and a few thrown drops"""
    r = np.random.RandomState(seed); im = blank(30, 24)
    for c, size, spread in ((hx("#2e1210", 150), 5.0, 6), (hx("#3b1411", 175), 3.2, 4), (hx("#220c0b", 190), 2.0, 3)):
        for k in range(5):
            disc(im, 15 + r.uniform(-spread, spread), 12 + r.uniform(-spread, spread) * 0.6, size * r.uniform(0.45, 1.0), c, 0.6)
    for k in range(9):
        a = r.uniform(0, 6.28); d = r.uniform(8, 13)
        x = int(15 + np.cos(a) * d); y = int(12 + np.sin(a) * d * 0.65)
        px(im, x, y, hx("#33110f", 180)); px(im, x + 1, y, hx("#33110f", 140))
    return im

def oldbones(seed):
    """what he left of them, grey-brown so it sits in the floor and is not mistaken for loot: four kinds of heap (ribs, crossed long bones, a skull among bits, loose splinters), each mirrored or turned"""
    r = np.random.RandomState(seed); im = blank(30, 24); kind = seed % 4
    lit, mid, dark = hx("#8d8272"), hx("#6b6155"), hx("#241d19", 210)
    def bone(x0, y0, x1, y1, knob=True):
        n = int(max(abs(x1 - x0), abs(y1 - y0))) + 1
        for i in range(n):
            x = int(round(x0 + (x1 - x0) * i / max(1, n - 1))); y = int(round(y0 + (y1 - y0) * i / max(1, n - 1)))
            px(im, x, y + 1, dark); px(im, x, y, lit if i % 5 else mid)
        if knob:
            for x, y in ((x0, y0), (x1, y1)):
                for dx, dy in ((0, -1), (0, 1)): px(im, int(x) + dx, int(y) + dy, mid)
                px(im, int(x), int(y) + 2, dark)
    def skull(sx, sy):
        disc(im, sx, sy + 1, 3.4, dark); disc(im, sx, sy, 3.0, lit); px(im, sx - 1, sy, dark); px(im, sx + 1, sy, dark); px(im, sx, sy + 2, dark)
    def bits(n, x0, x1, y0, y1, long):
        for k in range(n):
            x = int(r.randint(x0, x1)); y = int(r.randint(y0, y1)); a = r.uniform(0, 3.14); l = r.uniform(2, long)
            bone(x, y, x + np.cos(a) * l, y + np.sin(a) * l * 0.7, False)
    if kind == 0:                                              # ribs, some broken off short, and a bone beside them
        ox = int(r.randint(4, 9)); oy = int(r.randint(3, 7)); step = int(r.randint(3, 5)); tall = int(r.randint(5, 9)); lean = r.uniform(-0.5, 0.5)
        for k in range(int(r.randint(3, 6))):
            cut = int(r.randint(0, 3))
            for i in range(tall - cut):
                xx = ox + k * step + int(round(2.2 * np.sin(i / (tall - 1.0) * np.pi) + lean * i))
                px(im, xx + 1, oy + i, dark); px(im, xx, oy + i, mid if i in (0, tall - 1) else lit)
        bone(r.randint(3, 9), r.randint(18, 21), r.randint(16, 26), r.randint(16, 21))
    elif kind == 1:                                            # long bones lying across each other
        bone(r.randint(3, 9), r.randint(5, 10), r.randint(18, 26), r.randint(13, 20))
        bone(r.randint(4, 10), r.randint(15, 20), r.randint(19, 26), r.randint(3, 10))
        bits(int(r.randint(1, 4)), 3, 24, 3, 20, 5)
    elif kind == 2:                                            # a skull among pieces
        skull(int(r.randint(7, 22)), int(r.randint(7, 16))); bits(int(r.randint(3, 7)), 3, 24, 3, 20, 6)
        bone(r.randint(3, 12), r.randint(17, 21), r.randint(14, 26), r.randint(15, 21))
    else:                                                      # loose splinters
        bits(int(r.randint(6, 12)), 3, 25, 3, 20, 7)
    t = r.randint(0, 4)
    return im.transpose(Image.FLIP_LEFT_RIGHT) if t == 1 else im.transpose(Image.FLIP_TOP_BOTTOM) if t == 2 else im.transpose(Image.ROTATE_90) if t == 3 else im

DECALS = {"oldblood": oldblood, "oldbones": oldbones, "clawmarks": clawmarks, "tuft": tuft, "flowers": flowers, "pebbles": pebbles, "leaves": leaves, "litter": litter, "bones": bones,
          "puddle": puddle, "crack": crack, "oil": oilstain,
          "blood": blood, "splat": splat, "bloodtrail": bloodtrail, "grime": grime, "scorch": scorch, "papers": papers, "glass": glass}
