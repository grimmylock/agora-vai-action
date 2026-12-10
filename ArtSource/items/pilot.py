# 3-icon pilot (2026-12-10): Heart of the Wound (Legendary artifact), Annex Keycard (key), Pallid Prowler claw (mutant part),
# each at 48 px (approach A, the weapons' density) and 24 px (approach B, half density, shown 2x). Run: python3 ArtSource/items/pilot.py
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__)); from icon_kit import *
OUT = os.path.join(os.path.dirname(__file__), 'pilot'); os.makedirs(OUT, exist_ok=True)

CRIMSON = ramp(['3a0712', '5e0b1c', '8c1426', 'b8202e', 'e0453a', 'ff8a5c'])
CORE = ramp(['ff7a2e', 'ffb347', 'ffe08a', 'fff6d6'])
BONE = ramp(['5a4a36', '8a7656', 'b8a47c', 'dccba0', 'f4ead0'])
FLESH = ramp(['3b3640', '5d5866', '847f8c', 'aaa6b0'])
GORE = ramp(['3a0a0e', '6a1418', '952126'])
PLASTIC = ramp(['55606a', '8a96a0', 'b9c3ca', 'e2e8ec'])
STRIPE = ramp(['6e1010', 'a51d1d', 'd83a30'])
GOLD = ramp(['6b4a10', 'a8781e', 'e0b048', 'fff0a0'])

def heart(n, w=1):
    k = n / 48; ic = Icon(n); x, y = ic.grid()
    h = np.maximum.reduce([dome(x, y, 17*k, 19*k, 11*k, 11*k), dome(x, y, 31*k, 19*k, 11*k, 11*k)])
    tri = (y > 20*k) & (y < 42*k) & (np.abs(x - 24*k) < (42*k - y) * 0.82); h = np.where(tri, np.maximum(h, 0.55 * (1 - np.abs(x - 24*k) / (22*k)) + 0.25), h)
    m = h > 0; ic.shade(m, h * 9 * k, CRIMSON)
    # veins: darker lines following a few curves; a hot core that shows through a crack
    for t in np.linspace(0, 1, int(40*k)):
        for (ax, ay, bx, by) in [(15, 14, 22, 34), (32, 13, 27, 33), (24, 24, 24, 40)]:
            px, py = int((ax + (bx - ax) * t + 2 * np.sin(t * 7)) * k), int((ay + (by - ay) * t) * k)
            if 0 <= px < n and 0 <= py < n and m[py, px]: ic.rgb[py, px] = CRIMSON[1]
    core = dome(x, y, 24*k, 23*k, 5.5*k, 7*k) > 0.15; ic.shade(core & m, dome(x, y, 24*k, 23*k, 5.5*k, 7*k) * 6 * k, CORE, bias=0.25)
    ic.put([(int(13*k), int(13*k)), (int(14*k), int(12*k)), (int(28*k), int(12*k))], (255, 220, 200))
    ic.outline(width=w); return ic.image()

def keycard(n, w=1, stripe=None):
    stripe = stripe or STRIPE
    k = n / 48; ic = Icon(n); x, y = ic.grid()
    # a card tilted a little: rotate coordinates
    a = np.radians(-14); cx, cy = 24*k, 26*k; u = (x - cx) * np.cos(a) - (y - cy) * np.sin(a); v = (x - cx) * np.sin(a) + (y - cy) * np.cos(a)
    m = (np.abs(u) < 20*k) & (np.abs(v) < 13*k)
    bev = np.clip(np.minimum(20*k - np.abs(u), 13*k - np.abs(v)) / (2.5*k), 0, 1)
    edge = ((np.abs(u) < 20*k) & (v >= 13*k) & (v < 14.6*k)); ic.shade(edge, np.zeros_like(x), PLASTIC[:1])   # the card's thickness along its lower edge
    ic.shade(m, bev * 3, PLASTIC, bias=0.1)
    st = m & (v > -13*k) & (v < -7*k); ic.shade(st, bev * 3, stripe)
    chip = m & (u > -16*k) & (u < -7*k) & (v > -2*k) & (v < 6*k); ic.shade(chip, dome(x, y, cx - 11.5*k, cy + 2*k, 6*k, 6*k) * 4 + 0.3, GOLD)
    hole = (np.hypot(u - 15*k, v - 7*k) < 1.8*k) & m; ic.rgb[hole] = (0, 0, 0); ic.a[hole] = False
    for i in range(int(18*k)):   # printed lines (the name)
        uu, vv = -4*k + i, 1*k
        px, py = int(cx + uu * np.cos(-a) - vv * np.sin(-a)), int(cy + uu * np.sin(-a) + vv * np.cos(-a))
        if m[py, px] and i % 3 != 2: ic.rgb[py, px] = PLASTIC[1]
    ic.outline(width=w); return ic.image()

def claw(n, w=1, bone=None, flesh=None):
    bone = bone or BONE; flesh = flesh or FLESH
    k = n / 48; ic = Icon(n); x, y = ic.grid()
    pts = [(14*k, 36*k), (19*k, 25*k), (25*k, 15*k), (32*k, 8*k), (39*k, 6*k), (43*k, 9*k), (44*k, 14*k)]
    h, t = tube(x, y, pts, 8.5*k, 1.2*k); m = h > 0
    base = m & (t < 0.28); ic.shade(m, h * 7 * k, bone)
    hb = dome(x, y, 13*k, 37*k, 11*k, 8.5*k); fm = hb > 0; ic.shade(fm, hb * 6 * k, flesh)   # the torn pallid knuckle
    for (px, py) in [(6, 40), (7, 41), (10, 43), (5, 38), (14, 43), (17, 42), (8, 42)]: ic.put([(int(px*k), int(py*k))], GORE[1])
    ic.put([(int(6*k), int(39*k)), (int(11*k), int(43*k)), (int(9*k), int(42*k))], GORE[0])
    ridge = m & (t > 0.3) & (t < 0.9)
    for tt in np.linspace(0.32, 0.85, 4):   # growth ridges across the talon
        i = int(tt * (len(pts) - 1)); (ax, ay), (bx, by) = pts[i], pts[i + 1]; f = tt * (len(pts) - 1) - i; px, py = ax + (bx - ax) * f, ay + (by - ay) * f
        ic.put([(int(px + 1), int(py + 1)), (int(px + 2), int(py))], bone[1])
    ic.outline(width=w); return ic.image()

def thick(im):   # A's detail with B's outline weight: one more black ring outside the 1 px outline (2 px at the pack's 1:1 scale, like B's 1 px shown 2x)
    a = np.array(im); al = a[..., 3] > 0; o = np.zeros_like(al)
    o[1:, :] |= al[:-1, :]; o[:-1, :] |= al[1:, :]; o[:, 1:] |= al[:, :-1]; o[:, :-1] |= al[:, 1:]; o &= ~al
    a[o] = (0, 0, 0, 255); return Image.fromarray(a, 'RGBA')

if __name__ == '__main__':
  for name, f in [('heart_of_the_wound', heart), ('annex_keycard', keycard), ('claw_pallid_prowler', claw)]:
    a = f(48); a.save(f'{OUT}/A48_{name}.png'); f(24).save(f'{OUT}/B24_{name}.png'); thick(a).save(f'{OUT}/A48T_{name}.png')
  print('pilot icons in', OUT)
