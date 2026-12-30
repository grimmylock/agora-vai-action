"""The little Gaunt in 3D: a trial (HANDOFF_GAUNT3D_2026-12-29.md). An animal built from joints, never from the old drawing.
Units = art px (43 to a tile, as today's sprite). Model space: x forward, y to ITS left, z up, origin on the ground under the middle of the body.
POSE holds every joint; body(pose) grows the flesh on them, so a clip is only joints over time.
Run: python3.11 ArtSource/gaunt3d/gaunt.py <out dir>     (pip install "bpy==4.5.*" numpy pillow)"""
import os, sys, math, tempfile
import numpy as np, bpy
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
TODAY = f'{HERE}/../../Assets/Resources/Sprites/Mutants/mutant_hd_gaunt.png'
V = lambda *a: np.array(a, float)
def hx(s): return [int(s[i:i + 2], 16) for i in (0, 2, 4)]
# ramps, dark to light, taken from today's sprite
HIDE, BONE, FLESH, DARK, EYE, GORE, HORN = range(7)
RAMP = np.array([[hx(c) for c in r.split()] for r in (
    '0c0b10 18161b 242125 302c2c 3e3a36 4f4b42 656153 7e7967',
    '2b2620 4a4436 6b6450 867e66 a39a7e bfb496 d3c8a8 e2d9bf',
    '0a0305 150608 220a0d 310f12 42151a 551b1d 6a2323 7e2e2d',
    '030303 030303 050405 070507 090609 0b080b 0d0a0d 100c10',
    'c9cdbb c9cdbb c9cdbb d8dccb d8dccb e4e8d8 e4e8d8 f0f4e4',
    '1a0608 2b0a0c 3d0f11 511517 661d1d 7b2826 923b35 a85349',
    '1c1814 312b23 484132 5f5744 786f57 91876b a99f80 bdb393')], float)
WEIGHT = np.array([1, 1.5, 1, 1.25, 2.6, 1.1, 1.3])        # who wins a shared pixel: bone, teeth and the eye must not drown

# ------------------------------------------------------------ geometry
class Mesh:
    def __init__(s): s.v, s.n, s.f, s.a, s.part, s.count, s.tag, s.tags = [], [], [], [], 0, 0, '', {}          # tag: which piece of the animal a part belongs to
rng = np.random.default_rng(3)
def spline(p, n):
    """Catmull-Rom through the rows of p, n steps a span."""
    p = np.asarray(p, float); q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); out = []
    for i in range(1, len(q) - 2):
        for t in np.arange(n) / n:
            a, b, c, d = q[i - 1:i + 3]; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(out + [p[-1]])
CORD = np.array([.9, -1.0, .5, 1.1, -1.2, .2, -.9, 1.0, -1.1, .6, -.6, .3])          # sinew: light and dark cords running down a limb
def tube(m, pts, rad, mat, up=(0, 0, 1), seg=10, smooth=0, new=True, grain=.8):
    """A skin round a line of points. rad: one number, (side, up) or a row per point. mat: number or f(along 0..1, angle) (angle 0 = side +, pi/2 = up)."""
    pts = np.asarray(pts, float); rad = np.asarray(rad, float)
    if rad.ndim == 0: rad = np.full(len(pts), rad)
    if rad.ndim == 1: rad = np.stack([rad, rad], 1)
    if smooth: k = spline(np.hstack([pts, rad]), smooth); pts, rad = k[:, :3], np.maximum(k[:, 3:], .15)
    if new: m.part += 1
    m.tags[m.part] = m.tag
    tan = np.gradient(pts, axis=0); tan /= np.linalg.norm(tan, axis=1, keepdims=True) + 1e-9
    side = np.cross(np.asarray(up, float), tan); bad = np.linalg.norm(side, axis=1) < .15; side[bad] = np.cross((1., 0, .2), tan[bad])
    side /= np.linalg.norm(side, axis=1, keepdims=True); u = np.cross(tan, side)
    for i in range(1, len(pts)):                           # no sudden roll between rings
        if side[i] @ side[i - 1] < 0: side[i] *= -1; u[i] *= -1
    ang = np.arange(seg) * math.tau / seg; c, s = np.cos(ang), np.sin(ang)
    ring = pts[:, None] + side[:, None] * (rad[:, 0, None] * c)[..., None] + u[:, None] * (rad[:, 1, None] * s)[..., None]
    nr = side[:, None] * (c / rad[:, 0, None])[..., None] + u[:, None] * (s / rad[:, 1, None])[..., None]
    nr /= np.linalg.norm(nr, axis=-1, keepdims=True)
    base = m.count; R = len(pts)
    m.v += [ring.reshape(-1, 3), pts[:1] - tan[:1] * rad[0].mean() * .5, pts[-1:] + tan[-1:] * rad[-1].mean() * .5]
    m.n += [nr.reshape(-1, 3), -tan[:1], tan[-1:]]; m.count += R * seg + 2
    streak = np.resize(CORD, seg) * 1.45 if grain > 1 else rng.uniform(-.5, .5, seg); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pts, axis=0), axis=1))]
    blot = rng.uniform(-1, 1, (48, seg // 2 + 1))      # always 48 rows: a limb a hair longer must not reshuffle the whole hide
    def face(idx, i, j):
        mt = mat(min(1, i / max(1, R - 1)), ang[j] + math.pi / seg) if callable(mat) else mat
        off = 0
        if isinstance(mt, tuple): mt, off = mt
        g = off / grain + streak[j] + blot[int(L[min(i, R - 1)] / 2.5), j // 2] * .6
        m.f.append(idx); m.a.append((mt, m.part, g * grain))
    for i in range(R - 1):
        for j in range(seg):
            k = (j + 1) % seg; face((base + i * seg + j, base + i * seg + k, base + (i + 1) * seg + k, base + (i + 1) * seg + j), i, j)
    for j in range(seg):
        k = (j + 1) % seg
        face((base + k, base + j, base + R * seg), 0, j); face((base + (R - 1) * seg + j, base + (R - 1) * seg + k, base + R * seg + 1), R - 1, j)
def unit(a): return a / (np.linalg.norm(a) + 1e-9)
def ball(m, c, r, mat, ax=(1, 0, 0), new=True, seg=8):
    """An egg: r = (along ax, side, up)."""
    r = np.broadcast_to(np.asarray(r, float), 3); t = np.linspace(-.95, .95, 6); k = np.sqrt(1 - t * t)
    tube(m, V(*c) + np.outer(t * r[0], unit(V(*ax))), np.stack([k * r[1], k * r[2]], 1), mat, seg=seg, new=new)

# ------------------------------------------------------------ the pose: a starved body in a low crouch, weight forward on two planted hands
# Three arms: one planted on each side, and a third from behind ITS RIGHT shoulder, folded over the back: elbow high, the hand hanging beside the head. It goes up only to strike.
POSE = dict(
    wide=(6.0, 5.4, 5.6, 9.4, 12.4, 10.2, 4.0), deep=(4.4, 4.0, 4.0, 8.6, 11.8, 9.2, 3.8),           # half the trunk's width and depth, hips to neck
    spine=[(-35, 0, 45), (-37, 0, 53), (-31, 0, 64), (-18, 0, 71), (-6, 0, 67), (3, 0, 55)], neck=[(2, 0, 53), (12, 0, 50), (22, .5, 63)], head=(22.5, .5, 66.5), look=(1, .10, -.08), jaw=1.0,
    armR=[(-2, -12, 51), (-3, -30, 56), (16, -34, 34), (20, -31, 11)], reachR=(.55, -.15, -1),
    armR2=[(-5, -8, 67), (-25, -16, 99), (4, -27, 101), (16, -28, 84)], reachR2=(.25, .1, -1),
    armL=[(-2, 12, 51), (10, 30, 55), (32, 33, 34), (38, 30, 11)], reachL=(.55, .15, -1),
    legR=[(-35, -7, 45), (-28, -20, 30), (-53, -19, 19), (-49, -19, 2.6)], legL=[(-35, 7, 45), (-15, 18, 36), (-34, 16, 16), (-27, 16, 2.6)])

def torn(seed, near, far, k=1.0):
    """Hide that splits toward the joints: red flesh with a ragged dark rim, k = how badly. near / far = how far the tear runs from either end."""
    def f(q, a):
        c = max(math.exp(-(q / near) ** 2) if near else 0, math.exp(-((1 - q) / far) ** 2) if far else 0) * k
        c += .34 * math.sin(a * 2 + seed * 1.7 + q * 8) + .22 * math.sin(q * 21 + seed) + .16 * math.sin(a * 5 - q * 31 + seed)
        return (FLESH, 1.0) if c > .86 else (HIDE, -2.4) if c > .70 else HIDE
    return f
def limb(m, a, b, prof, mat, bow=(0, 0, 0), up=(0, 0, 1), flat=1.0, new=True):
    """One bone with its muscle: prof = (how far along, half thickness)..., bow = the middle pushed out, so nothing is a straight tube."""
    pts = [a + (b - a) * t + V(*bow) * math.sin(math.pi * t) for t, _ in prof]; r = np.array([k for _, k in prof])
    tube(m, pts, np.stack([r * flat, r], 1), mat, up=up, smooth=4, grain=1.3, seg=12, new=new)
def knob(m, p, out, r, k=1.0):
    """A knuckle of a joint: swollen, skinned, the bone standing out of it."""
    out = unit(out); ball(m, p, (r * 1.05, r, r), torn(p[0] + p[2], .5, .5, .62), new=False); q = p + out * r * .45
    tube(m, [q, q + out * r * .75, q + out * r * (1.1 + .5 * k)], (r * .62, r * .5, .25), (BONE, -1.3), seg=6)

def arm(m, j, reach, side, k=1.0, fan=1):
    """k only thickens. Thickness follows today's sprite: shoulder 7 px, upper arm 5, forearm under 4 (outline included), a little more contrast."""
    s, e, w, h = (np.array(x, float) for x in j); out = unit(e - (s + w) / 2); sd = s[0] * 3 + side
    limb(m, s, e, [(0, 4.3 * k), (.18, 3.9 * k), (.40, 3.1 * k), (.62, 1.75), (.85, 1.3), (1, 1.8)], torn(sd, .22, .22), bow=out * 1.6)
    knob(m, e, out, 2.35)
    limb(m, e, w, [(0, 1.8), (.16, 2.0), (.40, 1.45), (.70, .95), (.9, 1.0), (1, 1.4)], torn(sd + 2, .25, .12), bow=-out * 1.2, new=False)
    o2 = unit(w - (e + h) / 2); knob(m, w, o2, 1.75, .4)
    limb(m, w, h, [(0, 1.4), (.3, .95), (.75, .95), (1, 1.4)], torn(sd + 4, .14, 0), bow=o2 * .8, new=False)
    hand(m, h, unit(V(*reach)), side, 1.0, HIDE, fan)
def hand(m, h, d, side, k, mat, fan):
    """A talon cage: long thin fingers that bow outward and hook in at the claws. fan: 1 = open, near 0 = closed to a spearhead."""
    sp = V(.75, side * .62, .25); sp = unit(sp - d * (sp @ d)); cu = np.cross(d, sp); cu *= 1 if cu @ V(-1, -side * .3, -1) > 0 else -1     # spread seen from the side and from the front; curl goes back and down
    ball(m, h + d * 1.0, (2.3, 1.9, 1.4), mat, ax=d, new=False)
    for a, c, L in ((-1.5, .3, 11), (-.15, -.2, 18), (1.35, .1, 14.5)):
        L *= k; b = h + d * 1.6 + sp * a * 1.5
        k1 = b + unit(d * .9 + sp * a * .75 * fan - cu * (.45 - c) * fan) * L * .42; k2 = k1 + unit(d + sp * a * .30 * fan + cu * .35 * fan) * L * .30
        tip = k2 + unit(d * .8 - sp * a * .15 * fan + cu * .6 * fan) * L * .20; end = tip + unit(d * .7 - sp * a * .3 * fan + cu * .9 * fan) * L * .22
        off = max(0, .3 - end[2]); k2[2] += off * .5; tip[2] += off; end[2] += off
        tube(m, [b, k1, k2, tip], (1.0, 1.1, 1.0, .95), mat, seg=8, smooth=2, grain=1.0)
        tube(m, [tip, (tip + end) / 2 + d * .3, end + (end - tip) * .25], (1.15, 1.0, .5), (BONE, .4), seg=5, new=False)
def leg(m, j, side, toe=0):
    h, k, a, b = (np.array(x, float) for x in j); sd = h[0] + side * 5; out = unit(k - (h + a) / 2)
    limb(m, h + V(0, 0, 2), k, [(0, 5.0), (.22, 5.7), (.45, 4.9), (.70, 2.9), (.90, 1.9), (1, 2.3)], torn(sd, 0, .22), bow=V(-1.5, side * .8, -1.0), up=(1, 0, 0), flat=.86)
    knob(m, k, out, 2.75)
    limb(m, k, a, [(0, 2.2), (.22, 2.5), (.45, 1.8), (.72, 1.15), (.9, 1.1), (1, 1.6)], torn(sd + 3, .22, .12), bow=V(-.5, 0, -1.4), new=False)
    knob(m, a, unit(a - (k + b) / 2), 1.9, 1.0)
    limb(m, a, b, [(0, 1.6), (.35, 1.05), (.75, 1.15), (1, 1.8)], torn(sd + 5, .16, 0), new=False)
    for t, L in ((-1, 5.2), (0, 6.4), (1, 5.4)):               # three long clawed toes, spread: the foot shows from every side
        f = turn(side * .5) @ unit(V(math.cos(toe), t * .75, -math.sin(toe))); p = b + V(.6, t * 1.5, -.9)     # turned out
       
        tube(m, [p, p + f * L * .55 + V(0, 0, .9), p + f * L + V(0, 0, -.3)], (1.25, 1.05, .85), HIDE, seg=8, smooth=2)
        q = p + f * L + V(0, 0, -.1); tube(m, [q, q + f * 2.2 + V(0, 0, .3), q + f * 4.4 + V(0, 0, -1.2)], (1.25, 1.0, .5), (BONE, .2), seg=6, new=False)

def turn(a, b=0):
    """Yaw a (+ = to its left) after pitch b (+ = nose down)."""
    c, s, d, e = math.cos(a), math.sin(a), math.cos(b), math.sin(b); return np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]]) @ np.array([[d, 0, e], [0, 1, 0], [-e, 0, d]])
def body(P):
    global rng
    rng = np.random.default_rng(3); m = Mesh(); CH = turn(P.get('twist', 0), P.get('lean', 0))          # how the chest is turned: shoulders and blades go with it
    S = spline(P['spine'], 8); T = np.gradient(S, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); N = len(S)
    at = lambda t: (S[min(N - 1, int(t * (N - 1)))], T[min(N - 1, int(t * (N - 1)))])
    across = np.array([turn(P.get('twist', 0) * f)[:, 1] for f in np.linspace(0, 1, N)])                # the flanks turn with it, from none at the hips
    # the trunk hangs under the spine: narrow waist, deep chest. Raw flesh on the flanks, hide along the back.
    t = np.linspace(0, 1, N); wide = np.interp(t, (0, .12, .28, .45, .65, .85, 1), P['wide']); deep = np.interp(t, (0, .12, .28, .45, .65, .85, 1), P['deep'])
    under = np.array([unit(np.cross(a, b)) for a, b in zip(T, across)])
    if under[N // 2] @ V(1, 0, -1) < 0: under = -under
    C = S + under * (deep - 1.2)[:, None]
    def trunk(u, a):
        rag = math.sin(a) - (.40 if u < .3 else .34) - .12 * math.sin(u * 37) - .08 * math.sin(u * 83)
        if rag > .1 or u < .12 or u > .94:                 # the back: hide drawn tight, creased down from the spine, split here and there
            rip = math.sin(a * 3 + u * 9) + math.sin(u * 19 + a * 2 + 1.3); crease = math.sin(u * 34 + abs(a - math.pi / 2) * 3.4)
            return (FLESH, .3) if rip > 1.72 else (HIDE, -2.6 if rip > 1.5 else -1.7 if crease < -.72 else .9 if crease > .7 else 0)
        if rag > 0: return HIDE, -2.4
        return FLESH, .5 * math.sin(u * 70) + .6 * math.sin(a * 9 + u * 25) - (2.0 if u > .30 else 0)              # raw and stringy, darkest behind the ribs
    m.tag = 'trunk'; tube(m, C, np.stack([wide - 1.0 * (t > .3), deep - 1.0 * (t > .3)], 1), trunk, up=-under, seg=28)
    m.tag = 'ribs'
    for side in (-1, 1):                                    # ribs, both flanks: from the spine round to the breastbone
        for i, u in enumerate((.33, .45, .57, .69)):
            k = int(u * (N - 1)); w, d = wide[k] + 1.0, deep[k] + 1.0; c = C[k]; a = np.linspace(.42, (-.7, -1.05, -1.15, -1.1)[i], 10); x = np.linspace(0, 1, 10)[:, None]
            tube(m, c + np.outer(np.cos(a) * w * side, across[k]) - np.outer(np.sin(a) * d, under[k]) + x * (V(-1.2 + i * 2.6, 0, 0) + T[k] * 1.5), np.linspace(1.3, 1.05, 10), BONE, up=T[k], seg=8, grain=.3)
    m.tag = 'spikes'
    for i, u in enumerate(np.linspace(.07, .90, 8)):        # spikes down the back, uneven, leaning either way: the back's own silhouette
        p, d = at(u); L = (7.0 + 5.5 * math.sin(math.pi * min(1, u * 1.05))) * (1, .75, 1.1, .85, 1.15, .8, 1.05, .7, .9, .6)[i]
        o = unit(-under[int(u * (N - 1))] * .35 + V(-.30, (.42, -.36, .16, -.46)[i % 4], 1)); side_ = (HIDE, .8)               # they stand up off the back, so they show from behind too
        ball(m, p, (2.0, 2.3, 1.6), side_, ax=d)
        tube(m, [p, p + o * (L * .5), p + o * L + V(-L * .14, 0, 0)], (2.1, 1.5, .2), lambda q, _: (BONE, -.4 + 1.6 * q), seg=7, smooth=2, grain=.5)
    m.tag = 'pelvis'; ball(m, S[2] + V(1, 0, -2), (4.6, wide[0] + 1.6, 4.4), HIDE, ax=T[2])                                    # pelvis
    for side in (-1, 1):
        p = V(*P['armR' if side < 0 else 'armL'][0]); m.tag = 'armR' if side < 0 else 'armL'
        ball(m, p + CH @ V(-.8, -side * 1.2, .3), (4.9, 4.3, 5.0), torn(side, .4, .4, .5))                      # the shoulder: the thickest part of the arm
        m.tag = 'blades'; q = [p + CH @ c for c in (V(-14, -side * 5.5, 13), V(-10, -side * 3.0, 17), V(-5, -side * .5, 14), V(-1, side * 1.0, 8))]     # shoulder blades: two bare plates standing up off the back
        tube(m, q, [(1.0, .7), (2.1, .9), (2.0, 1.0), (1.0, .9)], lambda q, a: (BONE, -2.6 if .40 < q < .50 or q > .92 or q < .08 else -.6 + .7 * math.sin(a)), up=CH @ V(-.75, side * .5, .45), seg=10, smooth=4, grain=.7)
    m.tag = 'rags'
    for side in (-1, 1):                                    # the bare rim of the pelvis, and hide hanging in rags off the waist
        w = S[3]; side *= wide[5] / 5.4; tube(m, [w + V(-5, side * 3.5, 1), w + V(-1.5, side * 6.6, .5), w + V(3.5, side * 6.2, -4.5)], (.8, 1.05, .6), (BONE, -1.7), seg=6)
        for x, y, z, L in ((5.5, 4.6, 0, 9),): q = w + V(x, side * y, z); tube(m, [q, q + V(-.6, 0, -L * .6), q + V(.4, 0, -L)], (1.3, .9, .35), FLESH, seg=6)
    m.tag = 'neck'; tube(m, P['neck'], [(3.9, 4.6), (2.3, 3.0), (2.1, 2.6)], lambda q, a: (FLESH, .6) if math.sin(a) < -.35 + .3 * math.sin(q * 17) else HIDE, smooth=5, seg=14, grain=1.3)
    N2 = spline(P['neck'], 4)
    for i in (4,): tube(m, [N2[i] + V(0, 0, 2.0), N2[i] + V(-1.6, 0, 4.4), N2[i] + V(-3.4, 0, 5.8)], (1.0, .7, .2), (BONE, -1.0), seg=6)     # the spikes run on up the neck
    m.tag = 'armR'; arm(m, P['armR'], P['reachR'], -1, fan=P.get('fanR', 1)); m.tag = 'armL'; arm(m, P['armL'], P['reachL'], 1, 1.05, fan=P.get('fanL', 1))
    m.tag = 'arm3'; ball(m, V(*P['armR2'][0]) + CH @ V(0, .8, -.5), (4.0, 3.6, 4.0), torn(9, .4, .4, .7)); arm(m, P['armR2'], P['reachR2'], -1, .88)
    m.tag = 'legR'; leg(m, P['legR'], -1, P.get('toeR', 0)); m.tag = 'legL'; leg(m, P['legL'], 1, P.get('toeL', 0))
    m.tag = 'head'; head(m, V(*P['head']), unit(V(*P['look'])), P['jaw'])
    return m

def head(m, o, f, gape):
    """A bare deer skull, wide at the brow so it is a face from the front; o = back of the skull, f = where it points."""
    r = unit(np.cross(f, (0, 0, 1.))); u = np.cross(r, f); K = 1.0; r = r * .8; at = lambda x, y, z: o + (f * x + r * y + u * z) * K     # x along, y to ITS right, z up
    t = [(-3, -.4), (-.5, .5), (3.0, 1.3), (6.5, 1.1), (9.5, -.2), (14, -1.5), (18, -2.1), (20.5, -2.5)]; sz = [(2.8, 2.8), (5.0, 5.0), (6.5, 5.8), (6.7, 5.3), (4.4, 4.0), (3.2, 3.0), (3.0, 2.6), (2.0, 1.7)]
    def hole(q, a):                                          # eye sockets are painted on the bone, so they never stick out past the skull
        x = np.interp(q * (len(t) - 1), range(len(t)), [k[0] for k in t]); e = min(abs(a - .5), abs(a - math.pi + .5), abs(a - math.tau - .5))
        k = ((x - 7.6) / 3.1) ** 2 + (e / .78) ** 2
        if k < 1: return DARK
        up_ = math.sin(a); seam = abs(up_ - .2 - .25 * math.sin(x * .9)) < .17 and x > 11 or abs(x - 3.2 - 1.2 * math.sin(a * 5)) < .5 or abs(a - math.pi / 2) < .16 and 0 < x < 12      # sutures and cracks
        return BONE, (-1.6 if k < 1.7 else 0) + (-2.6 if seam else 0) - (1.6 if 11 < x < 14.5 and -.9 < math.asin(max(-1, min(1, up_))) < -.15 else 0) - max(0, -up_) * .8 - (.9 if x < 1 else 0)
    tube(m, [at(x, 0, z) for x, z in t], np.array(sz) * (.8, 1), hole, up=u, seg=32, smooth=7, grain=.8)
    for s in (-1, 1):
        ball(m, at(7.9, s * 5.9, 2.6), .95, EYE, new=False, seg=6)
        tube(m, [at(3.6, s * 5.2, 4.0), at(6.0, s * 4.9, 5.2), at(8.6, s * 2.6, 4.7)], (.7, .9, .5), (BONE, .9), seg=6, grain=.3)         # brow ridge
        ball(m, at(19.6, s * 1.5, -1.3), (1.9, .9, 1.1), DARK, ax=f)
        for i, (x, L) in enumerate(((8.2, 3.0), (11.6, 3.0), (15.0, 3.4), (18.4, 4.6))):              # upper teeth, uneven
            w = s * (3.7 - (x - 8) * .13); tube(m, [at(x, w, -3.0 - (x - 8) * .09), at(x + .3, w * .97, -4.0 - (x - 8) * .09 - L)], (1.15, .6), (BONE, .3), seg=6, grain=.2, new=i == 0)
        tube(m, [at(6, s * 3.6, -3.0), at(13, s * 2.9, -3.7), at(19.5, s * 1.9, -4.0)], (.8, .7, .6), GORE, seg=6)                           # gums
    m.tag = 'jaw'
    # the lower jaw: two long bones from the cheeks to a chin, hanging open; the gullet and gore between
    jf = f * math.cos(gape) - u * math.sin(gape); ju = u * math.cos(gape) + f * math.sin(gape); jt = lambda x, y, z: at(2.5, 0, -3.6) + (jf * x + r * y * 1.35 + ju * z) * K          # wider than the muzzle: head-on it is a mouth, not a beak
   
    tube(m, [at(1, 0, -2), at(3, 0, -5), jt(6, 0, 1.2), jt(13, 0, .6), jt(17.5, 0, .4)], [(3.0, 2.2), (3.3, 2.4), (4.6, 1.3), (4.0, .8), (2.3, .6)], lambda q, a: (GORE, -1.8 + 1.6 * math.sin(a * 6 + q * 9)), up=ju, seg=16, smooth=2)
    ball(m, at(5.5, 0, -4.5), (3.6, 3.0, 2.2), DARK, ax=f)
    for s in (-1, 1):
        tube(m, [jt(-1, s * 4.6, 1.5), jt(4, s * 5.0, -.2), jt(11, s * 4.3, -.6), jt(17, s * 2.9, -.2), jt(20, s * .8, .8)], [(.9, 1.5), (.9, 1.45), (.9, 1.25), (1.0, 1.15), (.9, .9)], lambda q, a: (BONE, -1.2 + .9 * q), up=ju, seg=10, smooth=2, grain=.9)
        for i, x in enumerate((8.5, 12.0, 15.4, 18.6)):
            tube(m, [jt(x, s * (4.6 - x * .13), .8), jt(x, s * (4.6 - x * .12), (3.0, 2.4, 3.6, 2.8, 4.8)[i])], (1.15, .6), (BONE, .3), seg=5, grain=.2, new=i == 0)
        tube(m, [at(1.5, s * 4.2, -2), jt(3, s * 4.0, 2.5), jt(7, s * 3.3, 1.4)], (1.0, .7, .5), GORE, seg=6)                    # torn cheek
    for x, y, L in ((9, 2.2, 7), (13, -1.6, 9), (17.5, .4, 6), (6, -2.8, 5), (3, 3.0, 8), (11, .2, 11)):                                                  # drips fall straight down
        p = jt(x, y, -1); tube(m, [p, p - V(0, 0, L * .6), p - V(0, 0, L)], (.65, .5, .55), (GORE, -.4), seg=5)
    m.tag = 'antlers'
    # antlers: up and back, spread wide so they frame the face head-on; not quite a pair
    tone = lambda k, _: (HORN, -1.2 + 2.4 * k)
    for s, q, tip, whole in ((1, .70, -.42, True), (-1, .63, .02, False)):      # its left one is broken off short
        ct, st = math.cos(tip), math.sin(tip); A = lambda x, y, z: at(1 + (x * ct + z * st) * q, s * (2.6 + y * q * 1.75), 4.4 + (z * ct - x * st) * q)
        beam = [A(0, 0, 0), A(-3, 5, 2.5), A(-6.5, 11.5, 5.5), A(-8, 17, 11)] + ([A(-6, 19.5, 18), A(-1, 18.5, 26)] if whole else [A(-7.6, 19, 16), A(-6.5, 19.8, 19.5)])
        tube(m, beam, (1.25, .85, .9, .7, .5, .12) if whole else (1.25, .9, 1.0, .85, .8, .8), tone if whole else lambda k, _: (BONE, 1.0) if k > .93 else (HORN, -1.2 + 1.6 * k), seg=8, smooth=4, grain=1.0)
        if not whole: tube(m, [beam[-1], beam[-1] + V(.6, 0, 2.2)], (.55, .1), (BONE, .6), seg=4, new=False)                    # the splinter
        for a, b, c in ((A(-4.6, 8, 4), A(-1.5, 9, 9), A(1, 8.5, 15)), (A(-7.6, 15.5, 9), A(-11, 21, 10.5), A(-13, 25, 15.5)), (A(-6.8, 18.8, 16), A(-10, 17, 21), A(-10.5, 14.5, 26)))[:3 if whole else 1]:
            tube(m, [a, b, c], (.75, .6, .1), tone, seg=6, smooth=3, new=False, grain=.8)

# ------------------------------------------------------------ Blender: three data pictures of the model, then pixels are chosen here
FAR, LINE = [28, 30], [1.0]                                # depth where far limbs start to sink back, and over how much; how big a step in depth draws a line (mutants3d/kit.py scales both to a creature)
SS = 4; SIZE = 1.0                                         # as tall on screen as today's
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 1; sc.cycles.filter_width = .01; sc.cycles.use_denoising = False
sc.render.film_transparent = True; sc.render.dither_intensity = 0; sc.view_settings.view_transform = 'Raw'
sc.render.image_settings.file_format = 'OPEN_EXR'; sc.render.image_settings.color_depth = '32'; sc.render.image_settings.color_mode = 'RGBA'
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.clip_end = 8000; co = bpy.data.objects.new('c', cam); sc.collection.objects.link(co); sc.camera = co
sc.world = bpy.data.worlds.new('w'); TMP = tempfile.mkdtemp()
def mat(attr):
    mt = bpy.data.materials.new(attr); mt.use_nodes = True; nt = mt.node_tree; nt.nodes.clear()
    o = nt.nodes.new('ShaderNodeOutputMaterial'); e = nt.nodes.new('ShaderNodeEmission'); nt.links.new(e.outputs[0], o.inputs['Surface'])
    if attr == 'ao': a = nt.nodes.new('ShaderNodeAmbientOcclusion'); a.samples = 16; a.inputs['Distance'].default_value = 14
    else: a = nt.nodes.new('ShaderNodeAttribute'); a.attribute_name = attr
    nt.links.new(a.outputs['Color'], e.inputs['Color']); return mt
MATS = {k: mat(k) for k in ('info', 'nrm', 'pos', 'ao')}
LIGHT = V(-.45, -.45, .77)                                  # from the upper left and a little in front, as the props
def view(m, yaw, camera, w, h, pivot=16):
    """The model turned by yaw (0 = facing right, 90 = away from us), drawn at w x h art px, its origin at the middle and `pivot` px up. camera: 'shear' or degrees up."""
    v = np.vstack(m.v) * SIZE; n = np.vstack(m.n); c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); R = np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]])
    v, n = v @ R.T, n @ R.T
    if camera == 'shear': scr = np.stack([v[:, 0], v[:, 1] + v[:, 2], v[:, 2]], 1)
    else: a = math.radians(camera); scr = np.stack([v[:, 0], v[:, 2] * math.cos(a) + v[:, 1] * math.sin(a), v[:, 2] * math.sin(a) - v[:, 1] * math.cos(a)], 1)
    for o in list(sc.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
    me = bpy.data.meshes.new('gaunt'); me.from_pydata(scr.tolist(), [], m.f); a = me.attributes.new('nrm', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.hstack([n * .5 + .5, np.ones((len(n), 1))]).astype(np.float32).ravel())
    a = me.attributes.new('pos', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.stack([scr[:, 2] + 500, scr[:, 2] * 0, scr[:, 2] * 0, scr[:, 2] * 0 + 1], 1).astype(np.float32).ravel())
    a = me.attributes.new('info', 'FLOAT_COLOR', 'FACE'); q = np.array(m.a); a.data.foreach_set('color', np.stack([q[:, 0], q[:, 1], q[:, 2] + 4, np.ones(len(q))], 1).astype(np.float32).ravel())
    ob = bpy.data.objects.new('gaunt', me); sc.collection.objects.link(ob)
    cam.ortho_scale = max(w, h); co.location = (0, h / 2 - pivot, 3000); sc.render.resolution_x, sc.render.resolution_y = w * SS, h * SS; got = {}
    for k in MATS:
        me.materials.clear(); me.materials.append(MATS[k]); sc.render.filepath = f'{TMP}/{k}.exr'; bpy.ops.render.render(write_still=True)
        im = bpy.data.images.load(sc.render.filepath); px = np.empty(w * h * SS * SS * 4, np.float32); im.pixels.foreach_get(px); got[k] = px.reshape(h * SS, w * SS, 4)[::-1]; bpy.data.images.remove(im)
    return pixels(got, w, h)
def pixels(got, w, h):
    """Pixel art from the data: each art px belongs to ONE part, takes one step of that part's ramp, and shapes get an edge in their own darkest colour."""
    blk = lambda a: a.reshape(h, SS, w, SS, -1).swapaxes(1, 2).reshape(h, w, SS * SS, -1)
    on = blk(got['info'][..., 3:])[..., 0] > .5; info = blk(got['info'][..., :3]); mt = np.where(on, np.rint(info[..., 0]), -1).astype(int); part = np.where(on, np.rint(info[..., 1]), -1).astype(int)
    lit = np.clip((blk(got['nrm'][..., :3]) * 2 - 1) @ LIGHT, -.35, 1); ao = blk(got['ao'][..., :1])[..., 0]
    votes = np.stack([((mt == k) & on).sum(-1) * WEIGHT[k] for k in range(len(RAMP))], -1); win = votes.argmax(-1); full = on.sum(-1) >= SS * SS * .36
    mine = (mt == win[..., None]) & on; cnt = np.maximum(mine.sum(-1), 1)
    avg = lambda a: (a * mine).sum(-1) / cnt
    z = avg(blk(got['pos'][..., :1])[..., 0]); z[~full] = -1e9; near_ = z[full].max() if full.any() else 0
    s = 1.0 + 3.7 * avg(lit) + 3.4 * (avg(ao) - .55) + .95 * avg(info[..., 2] - 4) + np.array([.1, .15, .1, 0, 0, .1, .7])[win] - np.where(win == HIDE, 1.1, .7) * np.clip((near_ - FAR[0] - z) / FAR[1], 0, 1)      # far limbs sink back
    step = np.clip(np.rint(s), 0, 7).astype(int)
    pt = np.where(mine, part, 0).max(-1); pt[~full] = 0
    col = RAMP[win, step]; rgba = np.zeros((h, w, 4)); rgba[full] = np.c_[col[full], np.full(full.sum(), 255)]
    # today's line: black round the outside, and inside wherever one part passes in front of another
    for y in range(h):
        for x in range(w):
            nb = [(y + b, x + a) for a, b in ((0, -1), (-1, 0), (1, 0), (0, 1)) if 0 <= y + b < h and 0 <= x + a < w]
            if not full[y, x]:
                if any(full[q] for q in nb): rgba[y, x] = (2, 2, 3, 255)
            elif win[y, x] == EYE: continue
            else:
                over = [q for q in nb if full[q] and pt[q] != pt[y, x] and z[q] > z[y, x] + 1.3 * LINE[0]]
                if not over: continue
                if win[y, x] in (FLESH, GORE): rgba[y, x, :3] = RAMP[win[y, x], max(0, step[y, x] - 2)]                    # under a rib or a tooth: just darker
                elif max(z[q] for q in over) > z[y, x] + (1.3 if win[y, x] == BONE else 2.0) * LINE[0]: rgba[y, x, :3] = (4, 4, 6) if win[y, x] != BONE else RAMP[BONE, 0] * .5
    return Image.fromarray(np.rint(rgba).astype(np.uint8), 'RGBA')

DIRS = [('right', 0), ('toward, right', -45), ('toward us', -90), ('toward, left', -135), ('left', 180), ('away, left', 135), ('away', 90), ('away, right', 45)]
if __name__ == '__main__':                                 # <out dir>: stills from 8 sides, and does everything stand on one ground?
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); m = body(POSE); v = np.vstack(m.v)
    for k, i in (('legR', 3), ('legL', 3), ('armR', 3), ('armL', 3)):
        p = POSE[k][i]; low = v[np.hypot(v[:, 0] - p[0] - 3, v[:, 1] - p[1]) < 12][:, 2].min(); print(f'{k} lowest point {low:.2f}'); assert abs(low) < .8, k
    for i, (_, yaw) in enumerate(DIRS): view(m, yaw, 28, 130, 166, 38).save(f'{out}/low_{i}.png')
