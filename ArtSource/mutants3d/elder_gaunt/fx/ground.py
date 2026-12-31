"""The Elder's broken ground, step 1 (test sheet): pieces of the cavern floor modelled as plates of earth that crack, lift and tilt, with the map's own dirt picture on top, the map's light (skin.py's SUN) and its texel size for props (2 px a map px, 32 a tile).
Units = map px (16 a tile), as in ArtSource/blender/skin.py. Drawn as the game sees the floor: height goes up the screen.   python(bpy) ground.py <skin_blender.png> <its meta> <out folder>"""
import bpy, bmesh, sys, os, math, random, tempfile
import numpy as np
from scipy.spatial import Voronoi
from PIL import Image
SKIN, META, OUT = sys.argv[1:4]; T = 16; S = 2; TMP = tempfile.mkdtemp(); SUN = np.array((-.5, -.25, .82)); SUN /= np.linalg.norm(SUN)
q = next(l.split() for l in open(META) if l.startswith('g_cavefloor_pl ')); x, y, w, h = map(int, q[1:5]); Image.open(SKIN).convert('RGB').crop((x, y, x + w, y + h)).save(TMP + '/dirt.png')
hx = lambda s: tuple(int(s[i:i + 2], 16) / 255 for i in (0, 2, 4)); EARTH = [hx(c) for c in ('2b2219', '33291e', '3a2f22')]; FRESH = [hx(c) for c in ('6f5f48', '7d6c52', '8a785c')]; PIT = [hx(c) for c in ('0c0a08', '100d0a', '15110d')]; RAW = hx('4a3c2b')
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 1; sc.cycles.filter_width = .01; sc.cycles.use_denoising = False; sc.render.film_transparent = True; sc.render.dither_intensity = 0; sc.view_settings.view_transform = 'Raw'; sc.render.image_settings.file_format = 'OPEN_EXR'; sc.render.image_settings.color_depth = '32'; sc.render.image_settings.color_mode = 'RGBA'
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.clip_end = 9000; co = bpy.data.objects.new('c', cam); sc.collection.objects.link(co); sc.camera = co; IMG = bpy.data.images.load(TMP + '/dirt.png'); IMG.colorspace_settings.name = 'Non-Color'
def mat(k):
    m = bpy.data.materials.new(k); m.use_nodes = True; n = m.node_tree; n.nodes.clear(); L = n.links.new; o = n.nodes.new('ShaderNodeOutputMaterial'); e = n.nodes.new('ShaderNodeEmission'); a = n.nodes.new('ShaderNodeAttribute'); a.attribute_name = k; L(e.outputs[0], o.inputs['Surface'])
    if k != 'col': L(a.outputs['Color'], e.inputs['Color']); return m
    g = n.nodes.new('ShaderNodeAttribute'); g.attribute_name = 'gp'; t = n.nodes.new('ShaderNodeTexImage'); t.image = IMG; t.interpolation = 'Closest'; mx = n.nodes.new('ShaderNodeMixRGB'); mx.inputs[1].default_value = (1, 1, 1, 1); L(g.outputs['Vector'], t.inputs['Vector']); L(g.outputs['Alpha'], mx.inputs[0]); L(t.outputs['Color'], mx.inputs[2]); ml = n.nodes.new('ShaderNodeMixRGB'); ml.blend_type = 'MULTIPLY'; ml.inputs[0].default_value = 1; L(a.outputs['Color'], ml.inputs[1]); L(mx.outputs[0], ml.inputs[2]); L(ml.outputs[0], e.inputs['Color']); return m
MATS = {k: mat(k) for k in ('col', 'nrm')}; rnd = random.Random(0); V, F = [], []
def face(pts, col, tex=0., shade=True, n=None):
    p = [np.array(a, float) for a in pts]; n = np.cross(p[1] - p[0], p[2] - p[0]) if n is None else n; n = n / (np.linalg.norm(n) + 1e-9); k = max(.40, .62 + .50 * float(n @ SUN)) if shade else 1.; F.append((len(V), len(p), tuple(min(1, c * k) for c in col), tuple(n * .5 + .5), tex)); V.extend(p)
def clear(seed): V.clear(); F.clear(); rnd.seed(seed); np.random.seed(seed)
def shoot(name, half_w, half_h):
    for o in list(sc.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
    me = bpy.data.meshes.new('m'); me.from_pydata([(p[0], p[1] + p[2], p[2]) for p in V], [], [list(range(a, a + n)) for a, n, *_ in F]); me.validate(); A = {k: me.attributes.new(k, 'FLOAT_COLOR', 'CORNER') for k in ('col', 'nrm', 'gp')}; i = 0
    for f, (a, n, c, nn, tex) in zip(me.polygons, F):
        for li in f.loop_indices: p = V[me.loops[li].vertex_index]; A['col'].data[li].color = (*c, 1); A['nrm'].data[li].color = (*nn, 1); A['gp'].data[li].color = (p[0] / 256 + 3, p[1] / 256 + 3, 0, tex)
    ob = bpy.data.objects.new('m', me); sc.collection.objects.link(ob); W, H = int(half_w * 2 * S), int(half_h * 2 * S); cam.ortho_scale = max(W, H) / S; co.location = (0, 0, 4000); sc.render.resolution_x, sc.render.resolution_y = W, H; g = {}
    for k in ('col', 'nrm'):
        me.materials.clear(); me.materials.append(MATS[k]); sc.render.filepath = f'{TMP}/{k}.exr'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); g[k] = np.array(im.pixels[:], np.float32).reshape(H, W, 4)[::-1]; bpy.data.images.remove(im)
    a = g['col'][..., 3] > .5; Image.fromarray((np.dstack([np.clip(g['col'][..., :3], 0, 1), a]) * 255).astype(np.uint8), 'RGBA').save(f'{OUT}/{name}.png'); n = g['nrm'][..., :3].copy(); n[~a] = (.5, .5, 1); Image.fromarray((n * 255).clip(0, 255).astype(np.uint8)).save(f'{OUT}/{name}_n.png'); print(name, W, H, len(F))

def cells(pts, half):
    """Voronoi plates of the points: [(centre, corners counter-clockwise)]."""
    p = np.array(pts); m = np.concatenate([p, p * (-1, 1) + (-4 * half, 0), p * (-1, 1) + (4 * half, 0), p * (1, -1) + (0, -4 * half), p * (1, -1) + (0, 4 * half)]); v = Voronoi(m); out = []
    for i in range(len(p)): r = v.regions[v.point_region[i]]; c = v.vertices[r]; a = np.arctan2(*(c - c.mean(0)).T[::-1]); out.append((c.mean(0), c[np.argsort(a)]))
    return out
def scatter(half, dist, keep, tries=9000):
    """Points no nearer than dist(p) to each other, where keep(p)."""
    P = []; big = lambda p: .62 + .75 * (.5 + .5 * math.sin(p[0] * .31 + 1.7 * math.sin(p[1] * .23)) * math.cos(p[1] * .29))
    for _ in range(tries):
        p = np.array((rnd.uniform(-half, half), rnd.uniform(-half, half)))
        if keep(p) and all(np.hypot(*(p - o)) > dist(p) * big(p) for o in P): P.append(p)
    return P
def ragged(poly):
    """Its edges broken, not cut: each gets two points pushed aside, by an amount that only depends on where it is, so that two neighbours still fit."""
    out = []
    for a, b in zip(poly, np.roll(poly, -1, 0)):
        lo, hi = (a, b) if tuple(a) < tuple(b) else (b, a); h = math.sin(lo[0] * 12.9 + lo[1] * 78.2 + hi[0] * 37.7 + hi[1] * 4.1) * 43758.5; h -= math.floor(h); g = math.sin(h * 91.7) * 9973.1; g -= math.floor(g); d = b - a; n = np.array((-d[1], d[0])) * (1 if tuple(a) < tuple(b) else -1); f = [(.34, h - .5), (.68, g - .5)]; f = f if tuple(a) < tuple(b) else [(1 - .68, g - .5), (1 - .34, h - .5)]; out.append(a); out += [a + d * t + n * k * .42 for t, k in f]
    return np.array(out)
def plate(c, poly, gap, lift, tilt, fresh=1., raw=0.):
    """One plate of crust: drawn in by `gap`, raised by `lift`, tilted (its slope), with a broken, paler edge and raw sides. raw: the crust is gone and the earth under it shows."""
    poly = ragged(poly); q = c + (poly - c) * max(.2, 1 - gap); z = lambda p: max(.05, lift + float((p - c) @ tilt));
    top = [(*p, z(p)) for p in q]; n = len(q); inner = [(*(c + (p - c) * (1 - .10 * fresh)), z(c + (p - c) * (1 - .10 * fresh))) for p in q] if fresh > 0 and gap > .02 else None; col = (1.12, 1.10, 1.06)
    up = np.array((-tilt[0], -tilt[1], 1.))          # (lit by its slope: the jagged corners cannot tell)
    if inner is None: face(top, col, 1. - raw, n=up); return
    face(inner, col if raw < .5 else RAW, 1. - raw, n=up)
    for i in range(n): j = (i + 1) % n; face([top[i], top[j], inner[j], inner[i]], rnd.choice(FRESH) if rnd.random() < .75 * fresh + .1 else RAW); face([(*q[i], 0), (*q[j], 0), top[j], top[i]], rnd.choice(EARTH))
def clod(x, y, z, r, cols=None):
    a0 = rnd.uniform(0, 6.3); n = rnd.choice((4, 5, 6)); c = rnd.choice(cols or EARTH + [RAW] + FRESH[:1]); lo = [(x + math.cos(a0 + i / n * 6.283) * r * rnd.uniform(.8, 1.2), y + math.sin(a0 + i / n * 6.283) * r * .8, z) for i in range(n)]; up = [(x + (p[0] - x) * .62, y + (p[1] - y) * .62, z + r * rnd.uniform(.7, 1.1)) for p in lo]
    [face([lo[i], lo[(i + 1) % n], up[(i + 1) % n], up[i]], c) for i in range(n)]; face(up, tuple(min(1, k * 1.15) for k in c))
def pit(pts, z=-3.):          # what is under the plates
    face([(*p, z) for p in pts], rnd.choice(PIT), 0., False)
def blob(r, n=40, rough=.12): return [(math.cos(i / n * 6.283) * r * (1 + rnd.uniform(-rough, rough)), math.sin(i / n * 6.283) * r * (1 + rnd.uniform(-rough, rough))) for i in range(n)]

# ---- a disc: the warning. u: how near the blow is (0 to 1). rim: how pale and wide the edge is (0 none, 1-3)
RIMS = {1: (('5a4c39', '655640'), .55), 2: (('83725a', '93816a'), .75), 3: (('b3a384', 'c6b797'), 1.0)}
def warning(name, R, rim, u=.8, inner=None):
    clear(7); half = R + 12; near = lambda p: abs(np.hypot(*p) - R); P = scatter(half, lambda p: 4.2 + min(8, near(p) * .55), lambda p: near(p) < 17 and np.hypot(*p) < R + 10); [pit(b) for b in ([(math.cos(a) * r_, math.sin(a) * r_) for a, r_ in ((i / 60 * 6.283, R - 2.8), (i / 60 * 6.283, R + 1.2), ((i + 1) / 60 * 6.283, R + 1.2), ((i + 1) / 60 * 6.283, R - 2.8))] for i in range(60))]
    for c, poly in cells(P, half * 2):
        d = np.hypot(*c) - R
        if abs(d) > 7.5 or len(poly) > 12 or np.ptp(poly, 0).max() > 24: continue
        k = math.exp(-(d / 3.4) ** 2) * u
        if k < .12: continue
        out = c / (np.hypot(*c) + 1e-6); plate(c, poly, .05 + .22 * k, 1.8 * k * rnd.uniform(.4, 1.2), out * (.30 * k if d < 0 else -.30 * k) + np.array((rnd.uniform(-.08, .08), rnd.uniform(-.08, .08))), fresh=.6 * k)
    if rim: clear(8)          # the edge is a picture of its own: the game draws it so that the night does not swallow it
    if rim:
        cols, wide = [hx(c) for c in RIMS[rim][0]], RIMS[rim][1]; n = int(R * 6.283 / 1.9)
        for i in range(n): a = (i + rnd.uniform(-.2, .2)) / n * 6.283; clod(math.cos(a) * R, math.sin(a) * R, .6 * u, wide * rnd.uniform(.75, 1.35), cols)
    if not rim: [clod(math.cos(a) * r, math.sin(a) * r, 0, rnd.uniform(.5, 1.1)) for a, r in ((rnd.uniform(0, 6.283), R + rnd.gauss(0, 3.5)) for _ in range(int(R * 1.6)))]
    shoot(name, half, half + 4)
# ---- after a slam: the crust thrown up round a pit, plates standing outward like petals
def crater(name, R, seed=3):
    clear(seed); half = R * 1.7; P = scatter(half, lambda p: 3.4 + np.hypot(*p) * .17, lambda p: np.hypot(*p) < half * .98); pit(blob(R * .98, 46, .10))
    for r_, col in ((R * .62, '1b1510'), (R * .36, '100c09')): face([(x_, y_, -2.6 + .1 * (R - r_) / R) for x_, y_ in blob(r_, 26, .16)], hx(col), 0., False)
    for c, poly in sorted(cells(P, half * 2), key=lambda t: -t[0][1]):
        r = np.hypot(*c); ang = math.atan2(c[1], c[0]); edge = R * (.80 + .16 * math.sin(ang * 3 + seed) + .10 * math.sin(ang * 7 + 2))
        if r < edge * .72 or np.ptp(poly, 0).max() > 30: continue
        k = math.exp(-((r - edge) / (R * .36)) ** 2) if r > edge * .9 else .8
        if k < .10: continue
        out = c / (r + 1e-6); plate(c, poly, .04 + .16 * k, 5.2 * k * rnd.uniform(.6, 1.25), out * -.62 * k + np.array((rnd.uniform(-.12, .12), rnd.uniform(-.12, .12))), fresh=k, raw=1. if r < edge and rnd.random() < .5 else 0.)
    for _ in range(int(R * 2.2)): a = rnd.uniform(0, 6.283); r = R * rnd.uniform(.15, 1.6); clod(math.cos(a) * r, math.sin(a) * r, 0, rnd.uniform(.6, 2.0))
    shoot(name, half, half + 4)
# ---- a split along a line: the rake's lanes, the crack that runs from his hand
def split(name, L, wide, seed, bow=5., lift=2.6):
    clear(seed); ph = rnd.uniform(0, 6); mid = lambda x_: bow * math.sin(x_ / 21 + ph) + bow * .5 * math.sin(x_ / 8.3 + ph * 2); w_ = lambda x_: wide * min(1, (x_ + L / 2) / 14 + .15) * min(1, (L / 2 - x_) / 30) * (1 + .35 * math.sin(x_ / 5 + ph)); half = L / 2 + 6; P = [p for p in scatter(half, lambda p: 3.6 + abs(p[1] - mid(p[0])) * .5, lambda p: abs(p[1]) < 24, 16000)]; xs = np.linspace(-L / 2, L / 2, 90)
    for a, b in zip(xs, xs[1:]): face([(a, mid(a) - w_(a) * .5 - 1, -3), (b, mid(b) - w_(b) * .5 - 1, -3), (b, mid(b) + w_(b) * .5 + 1, -3), (a, mid(a) + w_(a) * .5 + 1, -3)], rnd.choice(PIT), 0., False)
    for c, poly in sorted(cells(P, half * 2), key=lambda t: -t[0][1]):
        if abs(c[0]) > L / 2 or np.ptp(poly, 0).max() > 26: continue
        d = c[1] - mid(c[0]); w = w_(c[0]); k = math.exp(-((abs(d) - w * .5) / 5.) ** 2) * min(1, w / wide + .1)
        if abs(d) < w * .42 or k < .12: continue
        s = 1 if d > 0 else -1; plate(c, poly, .05 + .15 * k, lift * k * rnd.uniform(.5, 1.3), np.array((rnd.uniform(-.1, .1), -s * .42 * k)), fresh=k * .9)
    for _ in range(int(L * .5)): x_ = rnd.uniform(-L / 2, L / 2); clod(x_, mid(x_) + rnd.gauss(0, wide * .9 + 1), 0, rnd.uniform(.5, 1.3))
    shoot(name, half, 26)
def lane(name, L, wide, rim=2):          # the pale edge of a lane, both sides
    clear(4); cols, w_ = [hx(c) for c in RIMS[rim][0]], RIMS[rim][1]
    for s in (1, -1):
        for i in range(int(L / 1.9)): clod(-L / 2 + i * 1.9 + rnd.uniform(-.4, .4), s * wide / 2 + rnd.gauss(0, .25), .4, w_ * rnd.uniform(.75, 1.3), cols)
    shoot(name, L / 2 + 4, wide / 2 + 5)
# ---- his claw: four furrows, earth piled where the nails came out
def gouge(name, seed=5, L=24.):
    clear(seed)
    for i in range(4):
        y0 = (i - 1.5) * 5.6; l = L * (.74, 1., .92, .66)[i]; ph = rnd.uniform(0, 6); pts = []
        for j in range(17): t = j / 16; pts.append((-l / 2 + l * t + (i == 1) * 1.5, y0 + 1.1 * math.sin(t * 2.4 + ph) + .35 * math.sin(t * 9 + ph) - (i - 1.5) * t * 1.6, 1.25 * math.sin(min(1., .16 + t * .92) * math.pi) ** .6 * rnd.uniform(.8, 1.15) + .12))
        for a, b in zip(pts, pts[1:]):
            face([(a[0], a[1] - a[2], .1), (b[0], b[1] - b[2], .1), (b[0], b[1] + b[2], .1), (a[0], a[1] + a[2], .1)], PIT[0], 0., False)
            for s in (1, -1):          # the pale broken lip, then a low bank of thrown-up earth
                e, g = rnd.uniform(.35, .8), rnd.uniform(.9, 1.9); up = .9 * rnd.uniform(.5, 1.2); A = lambda p, k, z: (p[0], p[1] + s * (p[2] + k), z); face([A(a, 0, .15), A(b, 0, .15), A(b, e, up), A(a, e, up)][::s], rnd.choice(FRESH)); face([A(a, e, up), A(b, e, up), A(b, e + g, .06), A(a, e + g, .06)][::s], (1.02, .98, .92), .85)
        for _ in range(9): clod(-l / 2 + rnd.uniform(-4.5, 1.), y0 + rnd.gauss(0, 1.5), 0, rnd.uniform(.5, 1.5))
    for _ in range(16): clod(rnd.uniform(-L / 2 - 6, L / 2), rnd.gauss(0, 10), 0, rnd.uniform(.4, .8))
    shoot(name, L / 2 + 10, 19)
# ---- the ground heaving before it bursts
def bulge(name, R, seed=9):
    clear(seed); half = R + 7; P = scatter(half, lambda p: 2.6 + np.hypot(*p) * .16, lambda p: np.hypot(*p) < half); pit(blob(R * .93, 40, .06))
    for c, poly in sorted(cells(P, half * 2), key=lambda t: -t[0][1]):
        r = np.hypot(*c)
        if r > R * 1.12 or np.ptp(poly, 0).max() > 22: continue
        a = math.atan2(c[1], c[0]); k = max(0, 1 - (r / R / (1 + .10 * math.sin(a * 3 + 1) + .06 * math.sin(a * 5))) ** 2); plate(c, poly, .03 + .15 * k, 7.5 * k * rnd.uniform(.75, 1.25), c / R * -(15. / R) * .9 + np.array((rnd.uniform(-.28, .28), rnd.uniform(-.28, .28))) * k, fresh=.25 + .6 * k, raw=1. if rnd.random() < .22 * k and np.ptp(poly, 0).max() < 6 else 0.)
    for _ in range(26): a = rnd.uniform(0, 6.283); q_ = R * math.sqrt(rnd.random()); clod(math.cos(a) * q_, math.sin(a) * q_, 7.5 * max(0, 1 - (q_ / R) ** 2), rnd.uniform(.5, 1.5))
    shoot(name, half, half + 8)
if __name__ == '__main__':
    for k in (0, 1, 2, 3): warning(f'warn_{k}', 1.5 * T, k)          # 0: the cracked ground; 1 to 3: only its edge, fainter to stronger
    warning('warn_big', 3.8 * T, 0); warning('rim_big', 3.8 * T, 2); crater('crater', 1.35 * T); crater('burst', 1.0 * T, 11); gouge('gouge'); bulge('bulge', 1.45 * T); [split(f'rake_{i}', 7 * T, 6., 20 + i) for i in range(3)]; lane('rim_lane', 7 * T, .8 * T); split('run', 5 * T, 3., 31, 4., 1.8)
