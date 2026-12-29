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
HIDE, BONE, FLESH, DARK, EYE, GORE = range(6)
RAMP = [[hx(c) for c in r.split()] for r in (
    '131217 1f1d21 2c292a 3b3834 4e4a42 6a6455',
    '3a352c 5c5546 857c65 aa9f84 c9bea2 ded5bb',
    '12070a 21090c 340f12 4a1518 621d1e 7a2a28',
    '050406 070508 0a070a 0d090c 100b0e 140d10',
    'b9bcab b9bcab cfd3c1 cfd3c1 e0e4d2 e0e4d2',
    '2a0a0b 3d0e10 541416 6b1b1c 852524 9c3530')]
RAMP = np.array(RAMP, float)
WEIGHT = np.array([1, 1.5, 1, 1.25, 2.6, 1.1])        # who wins a shared pixel: bone, teeth and the eye must not drown

# ------------------------------------------------------------ geometry
class Mesh:
    def __init__(s): s.v, s.n, s.f, s.a, s.part, s.count = [], [], [], [], 0, 0
rng = np.random.default_rng(3)
def spline(p, n):
    """Catmull-Rom through the rows of p, n steps a span."""
    p = np.asarray(p, float); q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); out = []
    for i in range(1, len(q) - 2):
        for t in np.arange(n) / n:
            a, b, c, d = q[i - 1:i + 3]; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(out + [p[-1]])
CORD = np.array([0, .9, -.9, .3, -1.3, .7, 0, -1.0, .8, -1.3])
def tube(m, pts, rad, mat, up=(0, 0, 1), seg=10, smooth=0, new=True, grain=.8):
    """A skin round a line of points. rad: one number, (side, up) or a row per point. mat: number or f(along 0..1, angle) (angle 0 = side +, pi/2 = up)."""
    pts = np.asarray(pts, float); rad = np.asarray(rad, float)
    if rad.ndim == 0: rad = np.full(len(pts), rad)
    if rad.ndim == 1: rad = np.stack([rad, rad], 1)
    if smooth: k = spline(np.hstack([pts, rad]), smooth); pts, rad = k[:, :3], np.maximum(k[:, 3:], .15)
    if new: m.part += 1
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
    streak = CORD * .55 if grain > 1 else rng.uniform(-.5, .5, seg); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pts, axis=0), axis=1))]
    blot = rng.uniform(-1, 1, (int(L[-1] / 2.5) + 2, seg // 2 + 1))
    def face(idx, i, j):
        mt = mat(min(1, i / max(1, R - 1)), ang[j] + math.pi / seg) if callable(mat) else mat
        g = streak[j] + blot[int(L[min(i, R - 1)] / 2.5), j // 2] * .6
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

# ------------------------------------------------------------ the pose: standing, weight on the hind legs, claws near the ground
# Two arms on ITS RIGHT (one from the shoulder, a second lower and further forward, from the ribs), one longer arm on its left.
POSE = dict(
    spine=[(-25, 0, 45), (-25, 0, 52), (-20, 0, 60), (-12, 0, 66.5), (-2, 0, 68.5), (7, 0, 67)],
    neck=[(5, 0, 66), (11, 0, 64), (15, 0, 68)],
    head=(14.5, 0, 72), look=(1, 0, -.16), jaw=1.0,
    armR=[(1, -11, 64), (-9, -23, 40), (7, -21, 31), (-1, -22, 13)], reachR=(.75, -.2, -.6),
    armR2=[(6, -8, 56), (16, -21, 36), (27, -17, 45), (35, -14, 29)], reachR2=(.8, 0, -.6),
    armL=[(1, 11, 64), (5, 24, 38), (20, 25, 30), (17, 23, 12)], reachL=(.8, .2, -.55),
    legR=[(-24, -7, 46), (-19, -11.5, 27), (-35, -12, 17), (-32, -12, 3)], legL=[(-24, 7, 46), (-9, 11.5, 28), (-24, 12, 16), (-20, 12, 3)])

def arm(m, j, reach, side, k=1.0, mat=HIDE):
    s, e, w, h = map(np.array, j); s, e, w, h = (x.astype(float) for x in (s, e, w, h)); r = lambda *a: np.array(a) * k
    tube(m, [s + (e - s) * t for t in (0, .25, .6, .9, 1)], r(3.1, 2.7, 1.6, 1.45, 2.4), mat, smooth=2, grain=1.3)
    tube(m, [e + (w - e) * t for t in (0, .3, .75, 1)], r(2.4, 2.0, 1.3, 2.0), mat, smooth=2, new=False, grain=1.3)
    tube(m, [w + (h - w) * t for t in (0, .3, .8, 1)], r(2.0, 1.55, 1.25, 1.5), mat, smooth=2, new=False, grain=1.3)
    hand(m, h, unit(V(*reach)), side, k, mat)
def hand(m, h, d, side, k, mat):
    """A palm, four long hooked fingers and a thumb; each fan-spread, ends in a bone claw."""
    across = unit(np.cross((0, 0, 1.), d)); down = np.cross(d, across); down *= -np.sign(down[2] + 1e-9)
    ball(m, h + d * 1.6, (2.8, 2.7, 1.9), mat, ax=d, new=False)
    for i, a in enumerate((-1.0, 0, 1.0, 2.0 * -side)):
        f = unit(d + across * a * .85); L = (11.0, 12.0, 10.5, 8.0)[i] * k
        b = h + d * 2.4 + across * a * 1.7; mid = b + f * L * .55 - down * 2.0; tip = mid + f * L * .35 + down * L * .3; end = tip + down * 4.0 - f * .8
        off = max(0, .3 - end[2]); mid[2] += off * .5; tip[2] += off; end[2] += off
        tube(m, [b, mid, tip], (1.15, 1.2, .95), mat, seg=6, smooth=2)
        tube(m, [tip, (tip + end) / 2 + f * .6, end], (1.05, .85, .3), BONE, seg=5, new=False)
def leg(m, j, side):
    h, k, a, b = (np.array(x, float) for x in j)
    tube(m, [h + V(0, 0, 3), h + (k - h) * .3 + V(-1.5, side * 1, 0), h + (k - h) * .75, k], [(3.4, 4.2), (3.4, 4.5), (1.9, 2.4), (2.3, 2.6)], HIDE, up=(1, 0, 0), smooth=3, grain=1.3)
    tube(m, [k, k + (a - k) * .35 + V(0, 0, -.6), k + (a - k) * .85, a], (2.5, 2.2, 1.35, 2.1), HIDE, smooth=2, new=False, grain=1.3)
    tube(m, [a + unit(a - b) * 1.5, a + (b - a) * .5, b], (2.1, 1.45, 1.9), HIDE, smooth=2, new=False, grain=1.3)
    for t in (-1, 0, 1):                                    # three toes, long bone nails
        f = unit(V(1, t * .5, 0)); p = b + V(1, t * 1.6, -.8)
        tube(m, [p, p + f * 3.4 + V(0, 0, .4), p + f * 5.4 + V(0, 0, -.7)], (1.7, 1.5, 1.1), HIDE, seg=6, new=False)
        tube(m, [p + f * 5.2 + V(0, 0, -.5), p + f * 8.4 + V(0, 0, -1.4)], (1.05, .4), BONE, seg=5, new=False)

def body(P):
    m = Mesh()
    S = spline(P['spine'], 8); T = np.gradient(S, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); N = len(S)
    at = lambda t: (S[min(N - 1, int(t * (N - 1)))], T[min(N - 1, int(t * (N - 1)))])
    across = V(0, 1, 0)
    # the trunk hangs under the spine: narrow waist, deep chest. Raw flesh on the flanks, hide along the back.
    t = np.linspace(0, 1, N); wide = np.interp(t, (0, .12, .28, .45, .65, .85, 1), (6.5, 6.0, 4.6, 7.6, 10.2, 9.4, 5)); deep = np.interp(t, (0, .12, .28, .45, .65, .85, 1), (5.5, 5.2, 5.0, 8.6, 11.4, 10.0, 5))
    under = np.array([unit(np.cross(a, across)) for a in T])
    if under[N // 2] @ V(1, 0, -1) < 0: under = -under
    C = S + under * (deep - 1.2)[:, None]
    def trunk(u, a):
        back = math.sin(a) > .72
        return HIDE if back or u < .22 or u > .9 else FLESH
    tube(m, C, np.stack([wide, deep], 1), trunk, up=-under[N // 2], seg=20)
    for side in (-1, 1):                                    # ribs, both flanks: from the spine round to the breastbone
        for i, u in enumerate((.36, .48, .60, .72, .84)):
            k = int(u * (N - 1)); w, d = wide[k] + .5, deep[k] + .5; c = C[k]
            a = np.linspace(.92, -1.12 + (.35 if i == 0 else 0), 9); lean = np.linspace(1.5, -2.5, 9)[:, None] * T[k]
            tube(m, c + np.outer(np.cos(a) * w * side, across) - np.outer(np.sin(a) * d, under[k]) + lean, np.linspace(1.0, .85, 9), BONE, up=T[k], seg=6, grain=.4)
    for i, u in enumerate(np.linspace(.10, .92, 8)):        # spines down the back
        p, d = at(u); o = -under[int(u * (N - 1))]; L = 4.0 + 3.6 * math.sin(math.pi * min(1, u * 1.05))
        tube(m, [p + o * .2, p + o * (L * .5) - d * .5, p + o * L - d * 2.6], (1.5, 1.05, .3), BONE, seg=6, grain=.4)
    ball(m, S[2] + V(1, 0, -2), (4.6, 6.4, 4.2), HIDE, ax=T[2])                                    # pelvis
    for side in (-1, 1):
        p = V(*P['armR' if side < 0 else 'armL'][0])
        ball(m, p + V(-.5, -side * .8, 0), (3.9, 3.6, 4.4), HIDE)                                   # shoulder
        tube(m, [p + V(-10, -side * 3.2, 1.5), p + V(-6.5, -side * .9, 2.6), p + V(-2, side * .9, 2.2), p + V(2, side * 1.6, -1.5)], [(1.6, .7), (3.2, .9), (3.0, .9), (1.4, .7)], BONE, up=(-.2, side * .75, .65), seg=8, smooth=2, grain=.6)   # shoulder blade: a bare flat plate on the outside
    tube(m, P['neck'], [(4.6, 5.0), (3.0, 3.6), (2.9, 3.0)], HIDE, smooth=4, seg=10)
    arm(m, P['armR'], P['reachR'], -1); arm(m, P['armL'], P['reachL'], 1, 1.08)
    ball(m, V(*P['armR2'][0]) + V(-1, .8, 0), (3.6, 3.4, 3.6), HIDE); arm(m, P['armR2'], P['reachR2'], -1, .92)
    leg(m, P['legR'], -1); leg(m, P['legL'], 1)
    head(m, V(*P['head']), unit(V(*P['look'])), P['jaw'])
    return m

def head(m, o, f, gape):
    """A bare deer skull, wide at the brow so it is a face from the front; o = back of the skull, f = where it points."""
    r = unit(np.cross(f, (0, 0, 1.))); u = np.cross(r, f); K = 1.16; at = lambda x, y, z: o + (f * x + r * y + u * z) * K     # x along, y to ITS right, z up
    t = [(-2.5, 0), (0, .4), (3.5, .9), (7, .8), (10.5, -.3), (15, -1.2), (20, -1.9), (22.5, -2.2)]; sz = [(2.8, 2.8), (5.0, 4.8), (6.8, 5.2), (6.9, 4.8), (4.2, 3.7), (3.1, 2.9), (3.0, 2.4), (2.1, 1.6)]
    def hole(q, a):                                          # eye sockets are painted on the bone, so they never stick out past the skull
        x = np.interp(q * (len(t) - 1), range(len(t)), [k[0] for k in t]); e = min(abs(a - .5), abs(a - math.pi + .5), abs(a - math.tau - .5))
        return DARK if ((x - 8.6) / 2.6) ** 2 + (e / .62) ** 2 < 1 else BONE
    tube(m, [at(x, 0, z) for x, z in t], sz, hole, up=u, seg=28, smooth=6, grain=.55)
    for s in (-1, 1):
        ball(m, at(8.9, s * 5.0, 2.4), .58, EYE, new=False, seg=6)
        tube(m, [at(3.8, s * 4.8, 3.6), at(6.2, s * 4.6, 4.9), at(8.4, s * 1.8, 5.2)], (.8, 1.0, .6), BONE, seg=6, grain=.3)         # brow ridge
        ball(m, at(21.6, s * 1.3, -1.0), (1.7, .9, 1.0), DARK, ax=f)
        for i, x in enumerate((8.5, 11, 13.5, 16, 18.5, 21)):                                                                    # upper teeth
            tube(m, [at(x, s * (3.5 - (x - 8) * .105), -2.6 - (x - 8) * .06), at(x + .2, s * (3.4 - (x - 8) * .1), -5.6 - (x - 8) * .06 - (1.4 if i == 4 else 0))], (.95, .35), BONE, seg=5, grain=.2, new=i == 0)
    # the lower jaw: two long bones from the cheeks to a chin, hanging open; the gullet and gore between
    jf = f * math.cos(gape) - u * math.sin(gape); ju = u * math.cos(gape) + f * math.sin(gape); jt = lambda x, y, z: at(2.5, 0, -3.6) + (jf * x + r * y + ju * z) * K
    tube(m, [at(1, 0, -2), at(3, 0, -5), jt(6, 0, 1.2), jt(12, 0, .6), jt(16.5, 0, .4)], [(3.4, 2.4), (3.6, 2.6), (3.8, 1.5), (3.2, 1.0), (1.9, .7)], GORE, up=ju, seg=10, smooth=2)
    ball(m, at(5.5, 0, -4.5), (3.6, 3.0, 2.2), DARK, ax=f)
    for s in (-1, 1):
        tube(m, [jt(-1, s * 4.6, 1.5), jt(4, s * 5.0, -.2), jt(11, s * 4.2, -.4), jt(17, s * 2.4, -.2), jt(19.5, s * .5, .6)], [(1.1, 2.1), (1.1, 1.9), (1.1, 1.6), (1.2, 1.4), (1.0, 1.0)], BONE, up=ju, seg=8, smooth=2, grain=.5)
        for i, x in enumerate((7, 9.8, 12.6, 15.4, 18)):
            tube(m, [jt(x, s * (4.6 - x * .13), .8), jt(x, s * (4.6 - x * .12), 4.0 + (1.0 if i > 2 else 0))], (.9, .3), BONE, seg=5, grain=.2, new=i == 0)
        tube(m, [at(1.5, s * 4.2, -2), jt(3, s * 4.0, 2.5), jt(7, s * 3.3, 1.4)], (1.0, .7, .5), GORE, seg=6)                    # torn cheek
    for x, y, L in ((9, 2.2, 7), (13, -1.6, 9), (17.5, .4, 6), (6, -2.8, 5)):                                                  # drips fall straight down
        p = jt(x, y, -1); tube(m, [p, p - V(0, 0, L * .6), p - V(0, 0, L)], (.75, .55, .7), GORE, seg=5)
    # antlers: up and back, spread wide so they frame the face head-on; not quite a pair
    for s, q, back in ((1, 1.0, 0), (-1, .9, 5)):
        A = lambda x, y, z: at(1 + x * q - z * back * .035, s * (2.6 + y * q), 4 + z * q)
        tube(m, [A(0, 0, 0), A(-5, 4.5, 2.5), A(-10, 10, 7.5), A(-10.5, 14, 15), A(-5, 13, 22)], (1.5, 1.25, 1.1, .95, .45), BONE, seg=6, smooth=3, grain=.7)
        for a, b, c in ((A(-3, 2.8, 1.6), A(1, 5, 5.5), A(2.5, 5.4, 11)), (A(-9.6, 9.6, 7), A(-15, 14, 9), A(-18, 17.5, 13.5)), (A(-10.6, 13.4, 13.4), A(-14.5, 11.5, 17.5), A(-15.5, 9, 22))):
            tube(m, [a, b, c], (1.05, .9, .4), BONE, seg=6, smooth=2, new=False, grain=.7)

# ------------------------------------------------------------ Blender: three data pictures of the model, then pixels are chosen here
SS = 4; SIZE = .95                                         # as tall on screen as today's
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
    s = .55 + 3.6 * avg(lit) + 2.6 * (avg(ao) - .45) + .75 * avg(info[..., 2] - 4)
    s = s - np.where(win == FLESH, 1.1, np.where(win == GORE, .7, 0)); step = np.clip(np.rint(s), 0, 5).astype(int); step = np.where(win == BONE, np.maximum(step, 1), step)
    pt = np.where(mine, part, 0).max(-1); pt[~full] = 0
    z = avg(blk(got['pos'][..., :1])[..., 0]); z[~full] = -1e9
    col = RAMP[win, step]; rgba = np.zeros((h, w, 4)); rgba[full] = np.c_[col[full], np.full(full.sum(), 255)]
    # an outer edge one px wide, near black in the colour of what it rims; inside, a line where one part passes over another
    for y in range(h):
        for x in range(w):
            nb = [(y + b, x + a) for a, b in ((0, -1), (-1, 0), (1, 0), (0, 1)) if 0 <= y + b < h and 0 <= x + a < w]
            if not full[y, x]:
                near = [q for q in nb if full[q]]
                if near: rgba[y, x] = [*(RAMP[win[near[0]], 0] * .42), 255]
            elif win[y, x] != EYE and any(full[q] and pt[q] != pt[y, x] and z[q] > z[y, x] + 2.6 for q in nb): rgba[y, x, :3] = RAMP[win[y, x], 0] * (.75 if win[y, x] != BONE else 1)
    return Image.fromarray(np.rint(rgba).astype(np.uint8), 'RGBA')

DIRS = [('right', 0), ('toward, right', -45), ('toward us', -90), ('toward, left', -135), ('left', 180), ('away, left', 135), ('away', 90), ('away, right', 45)]
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); m = body(POSE); print(len(m.f), 'faces')
    for cname, c in (('low', 28), ('shear', 'shear')):
        for i, (_, yaw) in enumerate(DIRS): view(m, yaw, c, 130, 166, 38).save(f'{out}/{cname}_{i}.png')
