# Mutant part icons, one per creature (2026-12-10, Yan's pick: 48 px detail, 2 px black outline). The part type fits the creature, the colours are
# sampled from its sprite (Sprites/Mutants/mutant_hd_*.png). File names are MutantLootSystem.SourceKey (the creature's name as a slug).
# Writes Assets/Resources/Sprites/Items/icon_part_<creature>.png and pilot/parts_x3.png. Run: python3 ArtSource/items/parts.py
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__)); from icon_kit import *
from pilot import claw, BONE, FLESH, GORE
from artifacts import N, C, VIOLET, CLOT, OUT, new, done, lumps, sheet

def kind(hexes): return ramp(hexes)
VEIL_SKIN = kind(['16141e', '22202d', '373640', '575867', '7a7c8e']); VEIL_BONE = kind(['4a4a52', '74747e', '9c9ca6', 'c4c4cc', 'e6e6ec'])
DREAD_SKIN = kind(['2a1e1a', '3f302b', '635147', '86705e']); DREAD_BONE = kind(['5a3a14', '8a5c24', 'b07a34', 'd69b54', 'f0c884'])
MAW_GUM = kind(['2a0a10', '3f121b', '622c2c', '8a3c3c', 'a75051', 'd07a70']); TOOTH = kind(['6a6250', '9a9278', 'c8c0a4', 'ece6d0'])
WING = kind(['3a4034', '5a6452', '7e8a74', 'a4b09a', 'ccd6c0'])
GAUNT = kind(['1c1b19', '292826', '393631', '4a473e', '6d6654', 'a59c7f'])
EYE_W = kind(['8a8070', 'b8ae9c', 'ddd4c2', 'f6f0e4']); NERVE = kind(['3e1420', '6a2434', '9a3a48', 'c85a62'])
VOID = kind(['0c0a14', '1a1428', '2a2040', '3e3060', '5a4a86'])
BRUTE = kind(['262418', '3c3827', '575234', '726d45', '969358', 'b8b67a']); HORN = kind(['3a3020', '5e5038', '86764e', 'ae9e70', 'd4c89a'])
CRAWL = kind(['201f1e', '31302f', '42423f', '58574b', '7d7c7c', 'a8a69c'])
HULK = kind(['22221c', '37372e', '4d4c4f', '5f5e4f', '6e6e6a', '989687'])
WRETCH = kind(['1c1c18', '2b2b25', '39393b', '545446', '6f6e5d', '989687'])

def jaw():
    ic, x, y = new()
    pts = [(8, 18), (16, 30), (26, 35), (36, 32), (42, 22)]; h, t = tube(x, y, pts, 6, 5); m = h > 0; ic.shade(m, h * 6, MAW_GUM)
    for k in range(7):                                                   # teeth standing up from the gum line
        tt = 0.1 + 0.8 * k / 6; i = int(tt * (len(pts) - 1)); f = tt * (len(pts) - 1) - i; (ax, ay), (bx, by) = pts[i], pts[i + 1]
        px, py = ax + (bx - ax) * f, ay + (by - ay) * f - 5; ln = 7 if k % 3 == 1 else 5
        th, _ = tube(x, y, [(px, py), (px + 0.5, py - ln)], 2.0, 0.6); ic.shade(th > 0, th * 3, TOOTH)
    return done(ic)

def wing():
    ic, x, y = new(); u = (x - 10); v = (y - 36)
    r = np.hypot(u, v); a = np.arctan2(-v, u); m = (r < 36) & (a > 0.15) & (a < 1.25) & (r < 22 + 14 * np.sin((a - 0.15) / 1.1 * np.pi))
    ic.shade(m, np.clip(1 - r / 40, 0, 1) * 2, WING, bias=0.05)
    veins = m & ((np.abs(np.sin(a * 9)) < 0.18) | (np.abs(np.sin(r * 0.45)) < 0.1)); ic.rgb[veins] = WING[0]
    root = lumps(x, y, 11, 35, 4, 7); ic.shade(root > 0, root * 3, GAUNT); return done(ic)

def finger():
    ic, x, y = new(); pts = [(8, 40), (18, 30), (27, 20), (34, 13), (40, 9)]; h, t = tube(x, y, pts, 4.5, 2.6); m = h > 0; ic.shade(m, h * 5, GAUNT)
    for tt in (0.28, 0.58):                                              # swollen knuckles
        i = int(tt * 4); f = tt * 4 - i; (ax, ay), (bx, by) = pts[i], pts[i + 1]; px, py = ax + (bx - ax) * f, ay + (by - ay) * f
        k = dome(x, y, px, py, 5.2, 5.2); ic.shade(k > 0, k * 4, GAUNT, bias=0.05)
    nail, _ = tube(x, y, [(39, 10), (44, 5)], 1.8, 0.7); ic.shade(nail > 0, nail * 2, BONE)
    for (px, py) in [(6, 41), (7, 43), (9, 42)]: ic.put([(px, py)], GORE[1])
    return done(ic)

def eye():
    ic, x, y = new()
    nv, _ = tube(x, y, [(30, 30), (36, 37), (40, 44)], 3, 1.5); ic.shade(nv > 0, nv * 3, NERVE)
    h = dome(x, y, 22, 22, 13, 13); m = h > 0; ic.shade(m, h * 8, EYE_W)
    ir = (np.hypot(x - 18, y - 19) < 6) & m; ic.shade(ir, dome(x, y, 18, 19, 6, 6) * 3, VIOLET, bias=0.1)
    pu = (np.hypot(x - 18, y - 19) < 2.5) & m; ic.rgb[pu] = (10, 6, 16)
    vein = m & (np.abs(np.sin(np.arctan2(y - 22, x - 22) * 5)) < 0.1) & (np.hypot(x - 22, y - 22) > 9); ic.rgb[vein] = NERVE[2]
    ic.put([(15, 16), (16, 16)], (255, 255, 255)); return done(ic)

def tendril():
    ic, x, y = new(); t = np.linspace(0, 1, 40)
    pts = [(8 + 30 * s + 6 * np.sin(s * 9), 42 - 34 * s + 5 * np.cos(s * 7)) for s in t]; h, tt = tube(x, y, pts, 5, 1.2); m = h > 0; ic.shade(m, h * 5, VOID)
    sk = m & (np.abs(np.sin(tt * 40)) < 0.25) & (h < 0.7); ic.rgb[sk] = VOID[0]                        # ring segments
    tip = m & (tt > 0.85); ic.shade(tip, h * 4, VIOLET, bias=0.2); return done(ic)

def tusk():
    ic, x, y = new(); pts = [(10, 40), (14, 28), (21, 17), (30, 10), (40, 8)]; h, t = tube(x, y, pts, 7, 1.2); m = h > 0; ic.shade(m, h * 6, HORN)
    for tt in np.linspace(0.15, 0.75, 6):
        sel = m & (np.abs(t - tt) < 0.012); ic.rgb[sel] = HORN[1]                                          # growth rings
    crust = lumps(x, y, 11, 39, 8, 13, n=9, amp=0.3); ic.shade(crust > 0, crust * 5, BRUTE); return done(ic)

def vertebrae():
    ic, x, y = new()
    for (cx, cy) in [(13, 33), (24, 24), (35, 15)]:
        b = dome(x, y, cx, cy, 6.5, 5.5); ic.shade(b > 0, b * 5, CRAWL)
        sp, _ = tube(x, y, [(cx, cy), (cx - 7, cy - 8)], 2.2, 0.8); ic.shade(sp > 0, sp * 3, CRAWL, bias=0.05)   # the spine's spike
        for s in (-1, 1): pr, _ = tube(x, y, [(cx, cy), (cx + 8 * s, cy + 3 * s)], 1.6, 1.0); ic.shade(pr > 0, pr * 2, CRAWL)
    return done(ic)

def hide():
    ic, x, y = new(); h = lumps(x, y, C, C + 1, 18, 41, n=6, amp=0.12); m = h > 0.05
    ridge = 0.35 * np.abs(np.sin((x * 0.6 + y * 0.35)))                                                    # thick ridged hide
    ic.shade(m, h * 5 + ridge, HULK)
    for (px, py) in [(14, 18), (30, 14), (34, 30), (20, 32)]: k = dome(x, y, px, py, 3, 3); ic.shade((k > 0) & m, k * 3, HULK, bias=0.15)   # knobs
    edge = m & (h < 0.25); ic.rgb[edge & (((x + y).astype(int) % 3) == 0)] = GORE[1]; return done(ic)

def gland():
    ic, x, y = new(); h = lumps(x, y, C - 2, C + 3, 14, 17, n=8, amp=0.25); m = h > 0; ic.shade(m, h * 7, WRETCH)
    duct, _ = tube(x, y, [(C + 8, C - 6), (C + 14, C - 13), (C + 17, C - 18)], 3, 2); ic.shade(duct > 0, duct * 3, NERVE)
    blot = m & (h > 0.6) & (np.sin(x * 1.3) * np.sin(y * 1.1) > 0.6); ic.rgb[blot] = WRETCH[4]; return done(ic)

ICONS = {
    'pallid_prowler': lambda: claw(N, 2), 'veil_prowler': lambda: claw(N, 2, VEIL_BONE, VEIL_SKIN), 'dread_prowler': lambda: claw(N, 2, DREAD_BONE, DREAD_SKIN),
    'blind_maw': jaw, 'swarm': wing, 'gaunt': finger, 'mind_weaver': eye, 'void_weaver': tendril,
    'blight_brute': tusk, 'ward_crawler': vertebrae, 'ward_hulk': hide, 'ward_wretch': gland,
}

if __name__ == '__main__':
    ims = {k: f() for k, f in ICONS.items()}
    for k, im in ims.items(): im.save(os.path.join(OUT, f'icon_part_{k}.png'))
    sheet(ims, 'parts_x3.png'); print('wrote', len(ims), 'icons')
