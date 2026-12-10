# Boss trophy icons (2026-12-10, boss brief task 4; Yan's style: 48 px, 2 px black outline, light from the upper left).
# The trophies are Type = "misc"; HudView.Pack.Icon looks up icon_misc_<id> first. Writes Assets/Resources/Sprites/Items/icon_misc_<id>.png
# and pilot/trophies_x3.png. Run: python3 ArtSource/items/trophies.py
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__)); from icon_kit import *
from artifacts import N, C, IRON, BRASS, AMBER, CYAN, LIME, CLOT, OUT, new, done, lumps, sheet
from keys import STEEL, PAPER, INK, slab, lines, rot
from parts import MAW_GUM, NERVE

BONEW = ramp(['4e483c', '7c7462', 'a8a08a', 'cec6b0', 'ece6d4', 'fffaee'])
GLASS = ramp(['24343a', '3c5860', '5c8088', '8cb0b4', 'c4e0e0'])
GREENGLOW = ramp(['3a7a10', '6cc020', 'b4f050', 'f0ffc0'])
TEAL = ramp(['0c2a28', '145048', '1e7e70', '38b0a0', '7ce0d0', 'dcfff8'])
RUST = ramp(['2a140a', '4a2410', '6e3a1a', '965a2c', 'b87e48'])

def skull():                                                    # the Pallid Elder: a long pale skull, green light in the jaw
    ic, x, y = new()
    cran = dome(x, y, 18, 18, 13, 11); snout = dome(x, y, 32, 24, 13, 7.5); h = np.maximum(cran, snout * 0.85); m = h > 0; ic.shade(m, h * 8, BONEW)
    eye = (dome(x, y, 20, 19, 4, 3.4) > 0.2); ic.rgb[eye & m] = (14, 12, 10)
    nose = (dome(x, y, 40, 21, 1.6, 1.2) > 0); ic.rgb[nose & m] = (30, 26, 22)
    jaw, _ = tube(x, y, [(14, 30), (26, 33), (42, 31)], 3.2, 2.4); jm = (jaw > 0) & ~((y < 30) & m); ic.shade(jm, jaw * 3, BONEW, bias=-0.1)
    glow = m & (y > 27) & (y < 31) & (x > 24) & (x < 42); ic.shade(glow, np.ones_like(x), GREENGLOW, bias=0.2)   # the green light that leaks from his jaw
    for k in range(5): tx = 27 + 3 * k; ic.put([(tx, 29), (tx, 30)], BONEW[5])                                       # teeth
    ic.put([(13, 11), (14, 11), (13, 12)], (255, 255, 255)); return done(ic)

def lantern(glass_pal, light_pal, frame_pal, hook=True):
    def f():
        ic, x, y = new()
        body = (np.abs(x - C) < 9) & (y > 15) & (y < 38); hb = np.sqrt(np.clip(1 - ((x - C) / 9) ** 2, 0, 1)); ic.shade(body, hb * 3, glass_pal, bias=0.05)
        core = dome(x, y, C, 27, 8, 11); ic.shade((core > 0.05) & body, core * 3, light_pal, bias=0.15)
        for bx in (C - 9, C - 3, C + 3, C + 9):                                                         # the cage bars
            bar = (np.abs(x - bx) < 1.1) & (y > 14) & (y < 39); ic.shade(bar, np.ones_like(x) * 0.6, frame_pal)
        for yy, w in ((13, 11), (39, 12)):
            cap = (np.abs(x - C) < w) & (np.abs(y - yy) < 2.2); ic.shade(cap, np.clip((w - np.abs(x - C)) / 3, 0, 1) * 2, frame_pal)
        top = dome(x, y, C, 10, 5, 3); ic.shade(top > 0, top * 3, frame_pal)
        if hook: rg = (np.abs(np.hypot(x - C, y - 5) - 3.4) < 1.1) & (y < 7); ic.shade(rg, np.ones_like(x) * 0.6, frame_pal)
        return done(ic)
    return f

def specimen_tissue():                                          # a sealed sample jar with a grey-pink lump in cloudy fluid
    ic, x, y = new()
    jar = (np.abs(x - C) < 12) & (y > 12) & (y < 42); hj = np.sqrt(np.clip(1 - ((x - C) / 12) ** 2, 0, 1)); ic.shade(jar, hj * 2, GLASS, bias=-0.05)
    lump = lumps(x, y, C, 30, 8, 23, n=8, amp=0.3); ic.shade((lump > 0) & jar, lump * 5, MAW_GUM, bias=0.05)
    for (sx, sy) in [(C - 6, 20), (C + 5, 24), (C - 3, 37), (C + 7, 33)]: ic.put([(sx, sy)], GLASS[4])                # bubbles
    lid = (np.abs(x - C) < 13) & (y > 7) & (y <= 12); ic.shade(lid, np.clip((13 - np.abs(x - C)) / 3, 0, 1) * 2, STEEL)
    lab = jar & (np.abs(x - C) < 8) & (y > 15) & (y < 21); ic.shade(lab, np.ones_like(x), PAPER); lines(ic, lab, x - C, y - 18, [0], -6, 6, INK)
    shine = jar & (np.abs(x - (C - 8)) < 1) & (y > 15) & (y < 38); ic.rgb[shine] = GLASS[4]; return done(ic)

def grinder_tooth():                                            # a broken excavator tooth: a heavy steel wedge with a bolt plate, worn bright at the tip
    ic, x, y = new(); u, v = rot(x, y, C, C, 35)
    m = (u > -17) & (u < 17) & (np.abs(v) < 13 - (u + 17) * 0.32); h = np.clip(1 - np.abs(v) / np.maximum(13 - (u + 17) * 0.32, 0.1), 0, 1)
    ic.shade(m, h * 3 + u * 0.03, RUST)
    tip = m & (u > 9); ic.shade(tip, h * 3, STEEL, bias=0.1)
    for (a, b) in [(-12, -3), (-12, 3)]: s = m & (np.hypot(u - a, v - b) < 1.8); ic.shade(s, np.ones_like(x) * 0.4, IRON)
    brk = m & (u < -14) & (np.sin(v * 2.2) > 0.2); ic.a[brk] = False; return done(ic)

def orderly_tag():                                              # the Orderly's ward name tag: a clip-on card with a photo square and a red stripe
    ic, x, y = new(); m, u, v = slab(ic, x, y, C, C + 3, 13, 17, -8, ramp(['8a8e92', 'b8bcc0', 'dcdfe2', 'f4f6f8']), bevel=2.5, bias=0.05)
    st = m & (v > -17) & (v < -11); ic.shade(st, np.ones_like(x), ramp(['6e1010', 'a51d1d', 'd83a30']))
    ph = m & (np.abs(u + 4) < 5) & (v > -8) & (v < 3); ic.shade(ph, np.ones_like(x) * 0.3, ramp(['3c4046', '5a6068']))
    head = m & (np.hypot(u + 4, v + 3) < 2.6); ic.rgb[head] = (120, 126, 132)
    lines(ic, m, u, v, [7, 10, 13], -9, 9, INK, gap=3)
    clip = (np.abs(x - C - 1) < 3) & (y > 2) & (y < 10); ic.shade(clip, np.ones_like(x) * 0.5, STEEL); return done(ic)

ICONS = {'mother_hollow_skull': skull, 'choir_lamp': lantern(GLASS, AMBER, BRASS), 'ferry_lantern': lantern(GLASS, TEAL, IRON),
         'specimen_tissue': specimen_tissue, 'grinder_tooth': grinder_tooth, 'orderly_tag': orderly_tag}

if __name__ == '__main__':
    ims = {k: f() for k, f in ICONS.items()}
    for k, im in ims.items(): im.save(os.path.join(OUT, f'icon_misc_{k}.png'))
    sheet(ims, 'trophies_x3.png'); print('wrote', len(ims), 'icons')
