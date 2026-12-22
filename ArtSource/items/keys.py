# Key / story item icons (2026-12-10, Yan's pick: 48 px detail, 2 px black outline). One per item Id that the game gives as Type = "key".
# Writes Assets/Resources/Sprites/Items/icon_key_<id>.png (HudView.Pack.Icon looks these up first) and pilot/keys_x3.png.
# Run: python3 ArtSource/items/keys.py
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__)); from icon_kit import *
from pilot import keycard, PLASTIC, GOLD
from artifacts import N, C, IRON, BRASS, SCAB, VIOLET, CYAN, AMBER, LIME, CLOT, OUT, new, done, dome, lumps, sheet

PAPER = ramp(['6e6450', '9c9076', 'c8bc9c', 'e6dcc0', 'f8f2e0'])
INK = (40, 34, 30)
STEEL = ramp(['2c3036', '4a5058', '6e7680', '98a0aa', 'c8ced6', 'eef2f6'])
WOOD = ramp(['3a2410', '5c3a1a', '845628', 'a8763a', 'c89a58'])
LEATHER = ramp(['2a160c', '482818', '6a3e24', '8c5834', 'ae7a4c'])
GREENBK = ramp(['0e2416', '1a3e26', '2a5c38', '3e7e4c', '5aa064'])
OLIVE = ramp(['26281a', '3c4028', '585e3a', '767e50', '989e6c'])
BLUE = ramp(['0e1a3e', '1a2e6a', '284a9a', '3c6ec8', '6c9ae8'])

def rot(x, y, cx, cy, deg):
    a = np.radians(deg); return (x - cx) * np.cos(a) - (y - cy) * np.sin(a), (x - cx) * np.sin(a) + (y - cy) * np.cos(a)
def slab(ic, x, y, cx, cy, hw, hh, deg, pal, bevel=2.5, bias=0.0, depth=0):
    """A flat rotated box with bevelled edges; depth = pixels of the darker side below it."""
    u, v = rot(x, y, cx, cy, deg); m = (np.abs(u) < hw) & (np.abs(v) < hh)
    if depth: side = (np.abs(u) < hw) & (v >= hh) & (v < hh + depth); ic.shade(side, np.zeros_like(x), pal[:1])
    bev = np.clip(np.minimum(hw - np.abs(u), hh - np.abs(v)) / bevel, 0, 1); ic.shade(m, bev * 3, pal, bias=bias); return m, u, v
def lines(ic, m, u, v, rows, x0, x1, col, gap=0):
    for r in rows:
        sel = m & (np.abs(v - r) < 0.5) & (u > x0) & (u < x1)
        if gap: sel &= ((u * 1.0).astype(int) % gap) != 0
        ic.rgb[sel] = col

def card_alpha(): return keycard(N, 2, BLUE)
def card_annex(): return keycard(N, 2)

def fragment(glow):
    def f():
        ic, x, y = new(); u, v = rot(x, y, C, C, -20)
        edge = 13 + 2.5 * np.sin(u * 0.45 + 1) + 1.5 * np.abs(np.sin(u * 0.8))                              # a broken top edge
        m = (np.abs(u) < 15) & (v < 12) & (v > -edge + 4)
        bev = np.clip(np.minimum(15 - np.abs(u), 12 - v) / 2.5, 0, 1); ic.shade(m, bev * 3, IRON)
        tr = m & ((np.abs(np.sin(u * 0.8)) < 0.12) | (np.abs(v - 3) < 0.5) | (np.abs(v + 3) < 0.5) & (u > -6)) & (bev > 0.6)
        ic.rgb[tr] = glow[3]                                                                          # glowing traces
        led = m & (np.hypot(u - 9, v - 7) < 2); ic.shade(led, dome(x, y, *(C, C), 3, 3), glow, bias=0.6)
        return done(ic)
    return f

def drive_beta():
    ic, x, y = new(); m, u, v = slab(ic, x, y, C, C, 17, 10, 12, OLIVE, depth=2)
    for k in (-12, 12): cap = m & (np.abs(u - k) < 4); ic.shade(cap, np.clip((4 - np.abs(u - k)) / 2, 0, 1) * 3, STEEL)   # rubber/steel end caps
    lab = m & (np.abs(u) < 6) & (np.abs(v) < 5); ic.shade(lab, np.ones_like(x), PAPER, bias=0.1); lines(ic, lab, u, v, [-2, 0, 2], -4, 4, INK)
    led = m & (np.hypot(u - 7, v + 6) < 1.3); ic.rgb[led] = (255, 80, 60); return done(ic)

def sheet_icon(rows, grid=False, fold=True, deg=-8, signed=False):
    def f():
        ic, x, y = new(); m, u, v = slab(ic, x, y, C, C, 15, 19, deg, PAPER, bevel=3, bias=0.05)
        if fold: cut = m & (u - v > 15 + 19 - 7); ic.a[cut] = False; ic.rgb[cut] = 0; tri = (u - v > 34 - 13) & (u - v <= 27) & (u < 15) & (v > -19); ic.shade(tri, np.zeros_like(x), PAPER[1:3])
        lines(ic, m, u, v, rows, -11, 9, INK, gap=4)
        if grid:
            g = m & (np.abs(u) < 11) & (v > -2) & (v < 14) & (((u.astype(int) % 5) == 0) | ((v.astype(int) % 4) == 0)); ic.rgb[g] = (70, 60, 52)
        if signed:
            for i in range(10): px, py = C - 2 + i, C + 12 + 2 * np.sin(i * 1.3); ic.put([(px, py)], (40, 60, 120))
        return done(ic)
    return f

def ledger(pal):
    def f():
        ic, x, y = new()
        slab(ic, x, y, C + 1, C + 2, 16, 18, -6, PAPER, bevel=1.5)                                   # the page block peeking out
        m, u, v = slab(ic, x, y, C - 1, C, 16, 18, -6, pal, bevel=3)
        sp = m & (u < -12); ic.shade(sp, np.clip((u + 16) / 4, 0, 1) * 2, pal, bias=-0.2)            # the spine
        lb = m & (np.abs(u - 2) < 7) & (np.abs(v + 6) < 4); ic.shade(lb, np.ones_like(x), PAPER); lines(ic, lb, u - 2, v + 6, [-1, 1], -5, 5, INK)
        for k in (-14, 14): band = m & (np.abs(v - k) < 1); ic.rgb[band] = pal[0]
        return done(ic)
    return f

def plate():
    ic, x, y = new(); m, u, v = slab(ic, x, y, C, C, 18, 12, -10, STEEL, bevel=2, depth=2)
    for (a, b) in [(-15, -9), (15, -9), (-15, 9), (15, 9)]: s = m & (np.hypot(u - a, v - b) < 1.6); ic.shade(s, dome(x, y, C, C, 2, 2), STEEL[:3])
    for (px, py) in [(-8, -4), (-8, 4), (-8, 0), (-6, -4), (-4, -4), (-4, 0), (-4, 2), (-4, 4), (-6, 4), (0, 0), (2, 0), (6, -4), (7, -4), (7, 0), (7, 4), (7, -2), (7, 2), (6, 4), (8, 4)]:   # "G-1" stamped
        sel = m & (np.abs(u - px) < 1) & (np.abs(v - py) < 1); ic.rgb[sel] = STEEL[0]
    return done(ic)

def medical_crate():
    ic, x, y = new(); m, u, v = slab(ic, x, y, C, C + 1, 17, 15, 0, WOOD, bevel=2, depth=3)
    for k in (-8, 0, 8): pl = m & (np.abs(v - k) < 0.5); ic.rgb[pl] = WOOD[0]                     # planks
    cr = m & (((np.abs(u) < 2.5) & (np.abs(v) < 8)) | ((np.abs(u) < 8) & (np.abs(v) < 2.5))); ic.shade(cr, np.ones_like(x), ramp(['2a7a3a', '3ea050', '6cc878']))   # a green plus (not a red cross)
    for (a, b) in [(-14, -12), (14, -12), (-14, 12), (14, 12)]: ic.put([(C + a, C + 1 + b)], STEEL[4])
    return done(ic)

def brass_key():
    ic, x, y = new()
    ring = dome(x, y, 14, 18, 9, 9) - dome(x, y, 14, 18, 4.5, 4.5) * 1.5; rm = ring > 0; ic.shade(rm, np.clip(ring, 0, 1) * 4, BRASS)
    sh, _ = tube(x, y, [(21, 22), (40, 34)], 2.6, 2.6); ic.shade(sh > 0, sh * 3, BRASS)
    for (a, b) in [(33, 30), (37, 32)]:
        bit = (np.abs(x - a) < 2) & (y > b) & (y < b + 7) & (np.abs((y - b) - (x - a) * 0.6) < 6); ic.shade(bit, np.ones_like(x) * 0.5, BRASS)
    return done(ic)

def psi_core(cracked):
    def f():
        ic, x, y = new(); h = dome(x, y, C, C, 12, 12); m = h > 0
        ic.shade(m, h * 8, VIOLET if not cracked else ramp(['1a1426', '2e2440', '4a3a66', '6a5a8a']), bias=0.1 if not cracked else -0.05)
        for a in np.linspace(0, np.pi, 4, endpoint=False):                                            # the cage: bands round the sphere
            u, v = rot(x, y, C, C, np.degrees(a)); band = m & (np.abs(u) < 1.2); ic.shade(band, h * 3, STEEL)
        eq = (np.abs(np.hypot(x - C, (y - C) * 2.2) - 13) < 1.5); ic.shade(eq, np.ones_like(x), STEEL)
        if cracked:
            pts = [(C - 7, C - 8), (C - 3, C - 3), (C - 5, C + 1), (C + 1, C + 4), (C + 4, C + 9)]
            for i in range(len(pts) - 1):
                for t in np.linspace(0, 1, 8): ic.put([(pts[i][0] + (pts[i+1][0] - pts[i][0]) * t, pts[i][1] + (pts[i+1][1] - pts[i][1]) * t)], (230, 200, 255))
        else: ic.put([(C - 5, C - 6), (C - 4, C - 6), (C - 5, C - 5)], (255, 255, 255))
        return done(ic)
    return f

def canister():
    ic, x, y = new(); u, v = rot(x, y, C, C, -30); m = (np.abs(u) < 8) & (np.abs(v) < 17)
    h = np.sqrt(np.clip(1 - (u / 8) ** 2, 0, 1)); ic.shade(m, h * 4 + 0.01 * v, STEEL)
    band = m & (np.abs(v) < 4); ic.shade(band, h * 4, AMBER)
    hz = band & ((((u + v) * 0.5).astype(int) % 3) == 0); ic.rgb[hz] = (30, 26, 20)                # hazard stripes
    cap = (np.abs(u) < 5) & (v > -21) & (v <= -17); ic.shade(cap, np.sqrt(np.clip(1 - (u / 5) ** 2, 0, 1)) * 3, IRON)
    return done(ic)

def dogtag():
    ic, x, y = new()
    for t in np.linspace(0, 1, 36):                                                               # the bead chain
        px, py = 10 + 26 * t, 8 + 10 * np.sin(t * 3.0) + 2;
        if int(t * 36) % 2 == 0: ic.put([(px, py), (px + 1, py)], STEEL[3])
    m, u, v = slab(ic, x, y, C + 2, C + 6, 10, 14, 20, STEEL, bevel=3, bias=0.05)
    rr = m & (np.abs(np.abs(u) - 8.5) < 0.4) | m & (np.abs(np.abs(v) - 12.5) < 0.4); ic.rgb[rr] = STEEL[1]   # the rolled rim
    lines(ic, m, u, v, [-5, -2, 1, 4], -6, 6, STEEL[1], gap=3); hole = m & (np.hypot(u, v + 10) < 1.5); ic.a[hole] = False
    return done(ic)

def trophy():
    ic, x, y = new()
    pts = [(14, 10), (17, 20), (22, 29), (28, 36), (35, 41), (40, 42)]; h, t = tube(x, y, pts, 6.5, 1.0); m = h > 0
    ic.shade(m, h * 6, ramp(['5a3a2a', '8a6046', 'b88c64', 'dcc094', 'f4e4c0'])); rd = m & (t > 0.55); ic.shade(rd, h * 6, CLOT, bias=0.15)   # an old red-stained fang
    cord, _ = tube(x, y, [(8, 6), (14, 10), (20, 6)], 1.2, 1.2); ic.shade(cord > 0, cord * 2, LEATHER)
    return done(ic)

def courier_pack():
    ic, x, y = new(); m, u, v = slab(ic, x, y, C, C + 3, 17, 14, 0, LEATHER, bevel=3)
    flap = m & (v < 2); ic.shade(flap, np.clip((2 - v) / 4, 0, 1) * 2 + 0.5, LEATHER, bias=0.05); ic.rgb[m & (np.abs(v - 2) < 0.6)] = LEATHER[0]
    bk = m & (np.abs(u) < 3) & (np.abs(v - 3) < 2.5); ic.shade(bk, np.ones_like(x), BRASS)
    strap, _ = tube(x, y, [(C - 14, C - 8), (C - 8, 6), (C + 8, 6), (C + 14, C - 8)], 1.6, 1.6); ic.shade((strap > 0) & ~m, strap * 2, LEATHER)
    return done(ic)

ICONS = {
    'story_keycard': card_alpha, 'story_annex_card': card_annex,
    'story_fragment_alpha': fragment(CYAN), 'story_fragment_beta': fragment(AMBER), 'story_fragment_gamma': fragment(LIME),
    'story_drive_beta': drive_beta, 'story_annex_files': sheet_icon([-14, -12, -10], grid=True), 'story_tithe_manifest': sheet_icon([-14, -11, -8, -5, -2, 1, 4, 7, 10]),
    'story_p_note': sheet_icon([-10, -7, -4, 0], fold=False, deg=10, signed=True), 'story_kennel_ledger': ledger(LEATHER), 'story_ledger': ledger(GREENBK),
    'story_gaunt_plate': plate, 'story_pills': medical_crate, 'story_gamma_vault_key': brass_key,
    'story_core': psi_core(False), 'story_core_cracked': psi_core(True), 'story_canister': canister, 'story_dogtag': dogtag,
    'story_trophy': trophy, 'story_courier_pack': courier_pack,
}

if __name__ == '__main__':
    ims = {k: f() for k, f in ICONS.items()}
    for k, im in ims.items(): im.save(os.path.join(OUT, f'icon_key_{k}.png'))
    sheet(ims, 'keys_x3.png'); print('wrote', len(ims), 'icons')
