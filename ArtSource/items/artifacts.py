# The 18 artifact icons (2026-12-10, Yan's pick: A's 48 px detail with the 2 px black outline). Drawn in code with icon_kit.
# Family by type (Gravitational = floating spheres and rings, Chemical = organic sacs, Thermal = clots and stones,
# Electrical = crystals and wisps), size by tier, the Legendaries their own silhouettes.
# Writes Assets/Resources/Sprites/Items/icon_artifact_<id>.png (HudView.Pack.Icon looks these up first) and a sheet in pilot/.
# Run: python3 ArtSource/items/artifacts.py
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__)); from icon_kit import *
from pilot import heart
ROOT = os.path.join(os.path.dirname(__file__), '..', '..')
OUT = os.path.join(ROOT, 'Assets', 'Resources', 'Sprites', 'Items')
N = 48; C = 24.0

VIOLET = ramp(['2a1a4a', '43307a', '6650b0', '8f7ad6', 'b9a8f0', 'e6dcff'])
PEARL = ramp(['5e6a8a', '8d9bbd', 'b8c6e2', 'dce6f6', 'ffffff'])
IRON = ramp(['1c1c24', '2f3040', '474a60', '676c88', '9298b4'])
BRASS = ramp(['4a3410', '7a5a1c', 'b0862c', 'e0b850', 'fff0a8'])
FLESH = ramp(['3e1420', '6a2434', '9a3a48', 'c85a62', 'ee8c86', 'ffc4b4'])
RED = ramp(['3a0610', '640c1a', '981824', 'cc2c2c', 'f05a3a', 'ffa070'])
ORANGE = ramp(['5a1e06', '8e3a0a', 'c8641a', 'f0962a', 'ffc860', 'fff0b0'])
LIME = ramp(['1e3a0c', '345e14', '58901e', '86c22c', 'bce860', 'f0ffb0'])
CLOT = ramp(['1e0408', '3a0a10', '5e1418', '86241e', 'a83c28'])
SCAB = ramp(['2a1a10', '4a3020', '6e4a30', '967048', 'bea070'])
AMBER = ramp(['4a2006', '7a3a0c', 'b0601a', 'e08e2c', 'ffc45c', 'fff0b0'])
CYAN = ramp(['0c2a3e', '14506a', '1e7e9a', '38b0c8', '7ce0ec', 'dcffff'])
FROST = ramp(['2a3e5a', '4a6a90', '7aa0c8', 'b0d0ee', 'e6f4ff', 'ffffff'])
BLACK = ramp(['050508', '0e0c16', '1a1626', '2a2440', '403a60'])
EMBER = ramp(['6a0e04', 'b02a08', 'e8580e', 'ff9a28', 'ffd860', 'fffbe0'])

def new(): ic = Icon(N); x, y = ic.grid(); return ic, x, y
def scale(tier): return {1: 0.72, 2: 0.8, 3: 0.88, 4: 0.94, 5: 1.0, 6: 1.0}[tier]
def lumps(x, y, cx, cy, r, seed, n=7, amp=0.22):
    """A lumpy blob: a dome whose radius wobbles with the angle (deterministic per seed)."""
    rng = np.random.default_rng(seed); ang = np.arctan2(y - cy, x - cx); rr = np.full(x.shape, r)
    for k in range(2, 2 + n // 2): rr = rr + r * amp / k * np.sin(ang * k + rng.uniform(0, 6.28))
    d = 1 - ((x - cx) ** 2 + (y - cy) ** 2) / rr ** 2; return np.where(d > 0, np.sqrt(np.clip(d, 0, 1)), 0)
def spec(ic, pts, col=(255, 255, 255)): ic.put(pts, col)
def done(ic): ic.outline(width=2); return ic.image()
def ring(x, y, cx, cy, rx, ry, w):
    """An elliptic ring band seen at an angle: height = how near the ellipse line."""
    d = np.abs(np.sqrt(((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2) - 1) * min(rx, ry); q = 1 - (d / w) ** 2
    return np.where(q > 0, np.sqrt(np.clip(q, 0, 1)), 0)

# Gravitational ---------------------------------------------------------------------------------------------------
def driftBubble():
    ic, x, y = new(); r = 17 * scale(1); h = dome(x, y, C, C, r, r); m = h > 0
    ic.shade(m, h * 8, VIOLET, bias=0.1)
    inner = dome(x, y, C, C, r - 3, r - 3) > 0; ic.rgb[inner & (h > 0.75)] = VIOLET[3]      # a hollow look: the middle stays mid-tone, the rim catches light
    spec(ic, [(int(C - r * 0.45) + i, int(C - r * 0.5) + j) for i in range(3) for j in range(2)])
    spec(ic, [(int(C + r * 0.4), int(C + r * 0.45))], VIOLET[5]); return done(ic)

def twistknot():
    ic, x, y = new(); s = scale(2)
    t = np.linspace(0, 2 * np.pi, 80); pts = [(C + 14 * s * np.cos(a) + 3 * s * np.cos(3 * a), C + 9 * s * np.sin(a) + 4 * s * np.sin(2 * a)) for a in t]
    h, tt = tube(x, y, pts, 4 * s, 4 * s); m = h > 0; ic.shade(m, h * 5, VIOLET)
    band = m & ((tt * 12).astype(int) % 2 == 0) & (h < 0.6); ic.rgb[band] = VIOLET[1]        # the twist's grooves
    return done(ic)

def ballast():
    ic, x, y = new(); s = scale(3); r = 12 * s
    rg = ring(x, y, C, C + 1, 21 * s, 7 * s, 2.2 * s); back = (rg > 0) & (y < C + 1)
    ic.shade(back, rg * 3, BRASS, bias=-0.15)
    h = dome(x, y, C, C, r, r); m = h > 0; ic.shade(m, h * 9, IRON)
    front = (rg > 0) & (y >= C + 1); ic.shade(front, rg * 3, BRASS)
    spec(ic, [(int(C - 5 * s), int(C - 6 * s)), (int(C - 4 * s), int(C - 6 * s)), (int(C - 5 * s), int(C - 5 * s))], IRON[4]); return done(ic)

def weightlessPearl():
    ic, x, y = new(); r = 11
    for (rx, ry, tilt, back) in [(20, 6, 0.35, True), (19, 7, -0.5, True)]:
        xr = (x - C) * np.cos(tilt) + (y - C) * np.sin(tilt); yr = -(x - C) * np.sin(tilt) + (y - C) * np.cos(tilt)
        rg = ring(xr + C, yr + C, C, C, rx, ry, 1.6); ic.shade((rg > 0) & (yr < 0), rg * 2, VIOLET, bias=-0.1)
    h = dome(x, y, C, C, r, r); m = h > 0; ic.shade(m, h * 8, PEARL, bias=0.1)
    for (rx, ry, tilt) in [(20, 6, 0.35), (19, 7, -0.5)]:
        xr = (x - C) * np.cos(tilt) + (y - C) * np.sin(tilt); yr = -(x - C) * np.sin(tilt) + (y - C) * np.cos(tilt)
        rg = ring(xr + C, yr + C, C, C, rx, ry, 1.6); ic.shade((rg > 0) & (yr >= 0), rg * 2, VIOLET, bias=0.15)
    spec(ic, [(19, 18), (20, 18), (19, 19)]); return done(ic)

# Chemical --------------------------------------------------------------------------------------------------------
def sac(tier, pal, seed, core=None, veins=True):
    ic, x, y = new(); s = scale(tier); h = lumps(x, y, C, C + 1, 15 * s, seed); m = h > 0; ic.shade(m, h * 8, pal)
    if veins:
        rng = np.random.default_rng(seed + 9)
        for _ in range(3):
            a = rng.uniform(0, 6.28); px, py = C, C + 1
            for st in range(int(13 * s)):
                a += rng.uniform(-0.5, 0.5); px += np.cos(a); py += np.sin(a); ix, iy = int(px), int(py)
                if 0 <= ix < N and 0 <= iy < N and m[iy, ix]: ic.rgb[iy, ix] = pal[1]
    if core is not None:
        hc = dome(x, y, C + 1, C + 1, 6 * s, 6 * s); mc = (hc > 0.1) & m; ic.shade(mc, hc * 5, core, bias=0.3)
    spec(ic, [(int(C - 7 * s), int(C - 7 * s)), (int(C - 6 * s), int(C - 8 * s))], pal[-1]); return ic

def pulsePebble(): return done(sac(1, FLESH, 3, veins=False))
def fieryRouge(): return done(sac(2, RED, 11))
def heartspark(): return done(sac(3, ORANGE, 21, core=ramp(['ffd860', 'fff4b0', 'ffffff'])))
def lanternSeed():
    ic, x, y = new()
    body = dome(x, y, C, C + 3, 12, 15); m = body > 0
    ic.shade(m, body * 8, LIME, bias=0.05)
    ribs = m & (np.abs(np.sin((x - C) / 12 * 2.6)) < 0.16); ic.rgb[ribs] = LIME[1]                 # lantern ribs
    hc = dome(x, y, C + 1, C + 4, 6, 8); ic.shade((hc > 0.1) & m, hc * 4, ramp(['fff4a0', 'ffffe0', 'ffffff']), bias=0.3)
    stem, _ = tube(x, y, [(C, 10), (C + 2, 6), (C + 5, 4)], 2.2, 1.4); ic.shade(stem > 0, stem * 3, SCAB)
    return done(ic)

# Thermal ---------------------------------------------------------------------------------------------------------
def clot():
    ic, x, y = new(); h = lumps(x, y, C, C + 2, 13 * scale(1) * 1.1, 5, n=10, amp=0.35); m = h > 0; ic.shade(m, h * 7, CLOT)
    wet = m & (h > 0.85); ic.rgb[wet] = CLOT[3]; spec(ic, [(19, 20), (20, 19)], (255, 170, 150)); return done(ic)

def scabStone():
    ic, x, y = new(); s = scale(2); h = lumps(x, y, C, C + 1, 15 * s, 31, n=6, amp=0.18); m = h > 0
    rng = np.random.default_rng(4); grain = rng.uniform(-0.25, 0.25, h.shape)
    ic.shade(m, h * 8 + grain, SCAB)
    cr = m & (np.abs(np.sin(x * 0.9 + np.sin(y * 0.5) * 2.5)) < 0.12) & (h > 0.3); ic.rgb[cr] = CLOT[2]   # the scab's cracks show red
    return done(ic)

def rosary():
    ic, x, y = new(); pts = [(C + 15 * np.cos(a), C - 2 + 13 * np.sin(a)) for a in np.linspace(-np.pi * 0.85, np.pi * 0.85 * 1.0, 12)]
    for (bx, by) in pts:
        h = dome(x, y, bx, by, 3.6, 3.6); ic.shade(h > 0, h * 4, AMBER)
    h, _ = tube(x, y, [(C - 13, C + 6), (C - 6, C + 13), (C - 4, C + 19)], 1.1, 1.1); ic.shade(h > 0, h * 2, SCAB)  # the tail
    hc = dome(x, y, C - 4, C + 20, 4, 4); ic.shade(hc > 0, hc * 4, CLOT, bias=0.1); return done(ic)

# Electrical ------------------------------------------------------------------------------------------------------
def staticWisp():
    ic, x, y = new(); t = np.linspace(0, 3.2 * np.pi, 60)
    pts = [(C + (2 + 3.2 * a) * np.cos(a) * 0.85, C + (2 + 3.2 * a) * np.sin(a) * 0.7) for a in t[:: -1] * 0.78]
    h, tt = tube(x, y, pts, 1.2, 4.0); ic.shade(h > 0, h * 4, CYAN, bias=0.15)
    hc = dome(x, y, C, C, 4, 4); ic.shade(hc > 0, hc * 3, ramp(['bff6ff', 'ffffff']), bias=0.3); return done(ic)

def shard(ic, x, y, bx, by, ang, ln, wd, pal, bias=0.0):
    ux, uy = np.cos(ang), np.sin(ang); a = (x - bx) * ux + (y - by) * uy; b = -(x - bx) * uy + (y - by) * ux
    tip = np.clip(1 - a / ln, 0, 1); half = wd * np.where(a < ln * 0.7, 1, (ln - a) / (ln * 0.3))
    m = (a > 0) & (a < ln) & (np.abs(b) < half)
    h = np.where(b < 0, 1 + b / np.maximum(half, 0.1) * 0.2, 1 - b / np.maximum(half, 0.1) * 0.6)      # two facets: the lit left, the dark right
    ic.shade(m, h * 4 + a * 0.02, pal, bias=bias)

def quickglass():
    ic, x, y = new()
    for (bx, by, a, ln, wd) in [(C - 4, 40, -2.0, 24, 4), (C + 4, 40, -1.2, 22, 4), (C, 41, -1.57, 32, 5)]: shard(ic, x, y, bx, by, a, ln, wd, CYAN)
    base = lumps(x, y, C, 41, 9, 2, amp=0.1) * (y > 38); ic.shade(base > 0, base * 4, IRON); return done(ic)

def frostLattice():
    ic, x, y = new()
    for k in range(6): shard(ic, x, y, C, C, k * np.pi / 3 - np.pi / 2, 20, 2.6, FROST)
    for k in range(6):
        a = k * np.pi / 3 - np.pi / 2; bx, by = C + np.cos(a) * 11, C + np.sin(a) * 11
        shard(ic, x, y, bx, by, a + 0.9, 6, 1.6, FROST); shard(ic, x, y, bx, by, a - 0.9, 6, 1.6, FROST)
    hc = dome(x, y, C, C, 4.5, 4.5); ic.shade(hc > 0, hc * 3, FROST, bias=0.25); return done(ic)

# Legendary -------------------------------------------------------------------------------------------------------
def heartOfTheWound():
    return heart(N, 2)       # the pilot's heart, Yan's chosen look

def theLodestone():
    ic, x, y = new()
    h, tt = tube(x, y, [(C - 11, 42), (C - 12, 22), (C - 6, 12), (C + 6, 12), (C + 12, 22), (C + 11, 42)], 6, 6); m = h > 0; ic.shade(m, h * 6, IRON)
    tips = m & (y > 34); ic.shade(tips, h * 6, ramp(['5a0c10', '8a1a1a', 'c03228', 'e86048']))         # the poles
    for (sx, sy) in [(C, 38), (C - 2, 34), (C + 2, 30), (C, 26)]: spec(ic, [(sx, sy)], CYAN[4])           # a spark jumping between the poles
    return done(ic)

def lucifer():
    ic, x, y = new(); ang = np.arctan2(y - C, x - C); rr = 12 + 7 * np.maximum(0, np.cos(ang * 8)) ** 6
    d = 1 - ((x - C) ** 2 + (y - C) ** 2) / rr ** 2; h = np.where(d > 0, np.sqrt(np.clip(d, 0, 1)), 0); ic.shade(h > 0, h * 7, EMBER, bias=0.1)
    hc = dome(x, y, C, C, 6, 6); ic.shade(hc > 0, hc * 3, ramp(['fff0a0', 'ffffff']), bias=0.3); return done(ic)

def theBlackStar():
    ic, x, y = new(); ang = np.arctan2(y - C, x - C) + np.pi / 2; rr = 8 + 13 * np.maximum(0, np.cos(ang * 5 / 2 * 2)) ** 3
    d = 1 - ((x - C) ** 2 + (y - C) ** 2) / rr ** 2; h = np.where(d > 0, np.sqrt(np.clip(d, 0, 1)), 0); m = h > 0; ic.shade(m, h * 9, BLACK)
    rim = m & (h < 0.35); ic.rgb[rim] = VIOLET[2]                                                         # a violet rim: it eats light at the middle
    spec(ic, [(int(C) - 3, int(C) - 4), (int(C) - 2, int(C) - 4)], VIOLET[4]); return done(ic)

ICONS = dict(driftBubble=driftBubble, twistknot=twistknot, ballast=ballast, weightlessPearl=weightlessPearl,
             pulsePebble=pulsePebble, fieryRouge=fieryRouge, heartspark=heartspark, lanternSeed=lanternSeed,
             clot=clot, scabStone=scabStone, rosary=rosary, staticWisp=staticWisp, quickglass=quickglass, frostLattice=frostLattice,
             heartOfTheWound=heartOfTheWound, theLodestone=theLodestone, lucifer=lucifer, theBlackStar=theBlackStar)

def sheet(ims, name, cols=6):
    """A labelled contact sheet at 3x in pack cells, into pilot/<name>."""
    from PIL import Image, ImageDraw
    Z = 3; cell = 56 * Z; S = Image.new('RGBA', (cols * (cell + 10) + 10, ((len(ims) + cols - 1) // cols) * (cell + 30) + 10), (24, 21, 19, 255)); d = ImageDraw.Draw(S)
    for i, (k, im) in enumerate(ims.items()):
        cx, cy = 10 + (i % cols) * (cell + 10), 10 + (i // cols) * (cell + 30); d.rectangle([cx, cy, cx + cell - 1, cy + cell - 1], fill=(34, 30, 27), outline=(70, 58, 44))
        big = im.resize((48 * Z, 48 * Z), Image.NEAREST); S.alpha_composite(big, (cx + (cell - big.width) // 2, cy + (cell - big.height) // 2)); d.text((cx, cy + cell + 6), k[:28], fill=(220, 200, 170))
    S.save(os.path.join(os.path.dirname(__file__), 'pilot', name))

if __name__ == '__main__':
    ims = {k: f() for k, f in ICONS.items()}
    for k, im in ims.items(): im.save(os.path.join(OUT, f'icon_artifact_{k}.png'))
    sheet(ims, 'artifacts_x3.png'); print('wrote', len(ims), 'icons')
