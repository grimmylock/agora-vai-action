"""The hive's pieces at game pixels (2 a map px) under the Taken's light: every tone comes from the geometry (sun, sky, folds, ridges), then 4 calm tones a material and a wet highlight. No noise, no texture.
Run: python finish.py <work dir> <piece[:burning|:burnt]> ...   -> <work dir>/<piece>_<state>.npz (colour, normals, the floor row under each pixel, height) and .png to look at; pack.py cuts them up for the game."""
import bpy, sys, math, os, json
import numpy as np
from mathutils import Vector
from scipy import ndimage
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import pieces
OUT = sys.argv[1]; HV = .33; S = 2
PSUN = np.array((-.5, .25, .83)); PSUN /= np.linalg.norm(PSUN)          # skin.py's light for props
hx = lambda s: np.array([int(s[i:i + 2], 16) / 255 for i in (0, 2, 4)]); tones = lambda s: np.array([hx(c) for c in s.split()])
PAL = {0: tones('1c120e 3c2519 5f3d26 80573a c9ac80'), 1: tones('341a14 73432a 97643a b98a54 ecd6aa'), 2: tones('2b2326 5c4f4a 8e8176 aea294 ddd4c4'), 3: tones('24282b 4d565b 7b878c a5b0b3 e4ecec'), 4: tones('2a0c10 551a20 7c2428 a03430 e0907c'),
       5: tones('2a2123 5a4543 84786e aea294 dcd2c4'), 6: tones('0f0c10 1f1a1f 352c34 4e424c 8a7a84'), 7: tones('2c2e2c 6a6c64 a2a296 cfcdbe f0eee2'), 8: tones('4a1408 a83410 e8741c ffb43c fff0a8')}      # dark fold, shade, body, light, wet (pieces.py says what the numbers are)
CHAR = tones('0b0a0b 191617 2a2526 413a39 6d6460'); HOT = {0: tones('1a0c08 45200f 8a4418 c87828 ffd080'), 1: tones('4a1408 a83a12 e07a24 ffb648 fff2b0')}      # burnt; lit by its own fire
def draw(name, state):
    ax, ay, side = pieces.AT[name]; c = pieces.build(name, HV, state == 'burnt'); V, Q, M = c.mesh(); top = np.where(c.F < 0, c.Z[None, None, :], 0).max(2); hx_, hy_ = np.meshgrid(c.X, c.Y, indexing='ij'); H = np.c_[hx_.ravel(), hy_.ravel(), top.ravel()]
    turn = {'w': math.pi / 2, 'e': -math.pi / 2}.get(side, 0); R = np.array(((math.cos(turn), -math.sin(turn), 0), (math.sin(turn), math.cos(turn), 0), (0, 0, 1))); flip = name in pieces.MIRROR
    if flip: V = V * (-1, 1, 1); H = H * (-1, 1, 1); Q = Q[:, ::-1]
    V = V @ R.T; H = H @ R.T; H = H[{'w': H[:, 0] > 0, 'e': H[:, 0] < 0}.get(side, H[:, 1] < 0)]
    pole = (-pieces.POLE[0], pieces.POLE[1]) if name == 'n0' else None; far = np.vstack([V[:, :2], [[pole[0], pole[1]]]]) if pole else V[:, :2]
    X0, X1 = int(far[:, 0].min()) - 6, int(far[:, 0].max()) + 26; lift = V[:, 1] + V[:, 2]; V0, V1 = int(min(V[:, 1].min(), 0)) - 24, int(lift.max()) + 6 + (26 if state == 'burning' else 0)
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; r = sc.render; things = []
    def add(V, Q, m, smooth=False):
        me = bpy.data.meshes.new('o'); me.from_pydata(np.asarray(V).tolist(), [], np.asarray(Q).tolist() if not isinstance(Q, list) else Q); me.polygons.foreach_set('use_smooth', [smooth] * len(me.polygons)); o = bpy.data.objects.new('o', me); sc.collection.objects.link(o)
        m = np.asarray(m, np.float32); f = np.array([p.vertices[0] for p in me.polygons]); a = me.attributes.new('part', 'FLOAT_COLOR', 'FACE'); k = np.ones((len(f), 4), np.float32); k[:, :3] = m[f].reshape(-1, 1) / 10; a.data.foreach_set('color', k.ravel()); return o
    BOX = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    def box(x0, y0, z0, x1, y1, z1, m): things.append(add([(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)], BOX, np.full(8, m)))
    def post(x, y, rad, z0, z1, m=3): things.append(add([(x + rad * math.cos(t), y + rad * math.sin(t), z) for z in (z0, z1) for t in np.linspace(0, math.tau, 17)[:-1]], [(i, (i + 1) % 16, 16 + (i + 1) % 16, 16 + i) for i in range(16)] + [tuple(range(16, 32))], np.full(32, m)))
    mass = add(V, Q, M, True); q = mass.modifiers.new('s', 'SMOOTH'); q.factor = .5; q.iterations = 2; things.append(mass)
    if pole: x, y = pole; post(x, y, .8, 0, 30); post(x, y, 3.4, 0, 1.4); post(x, y, 1.7, 1.4, 3); box(x - 4.6, y - .7, 29, x + 4.6, y + .7, 30.4, 3); box(x - 4.8, y - .7, 26, x - 3.6, y + .7, 29, 3); box(x + 3.6, y - .7, 26, x + 4.8, y + .7, 29, 3)      # the drip stand
    if name == 'e0':                                                     # furniture the resin has half swallowed: built things, exact shapes
        x, y = -15.5, 3; box(x, y, 0, x + 12, y + 8, 30, 7); box(x + .8, y - .3, 3, x + 11.2, y, 27.6, 3); box(x + 1.4, y - .5, 15.4, x + 10.6, y - .3, 27, 0); [box(x + 1.4, y - .9, z, x + 10.6, y - .5, z + .8, 3) for z in (19, 23)]; [box(x + q, y - 1.2, z, x + q + 1.5, y - .5, z + e, k) for q, z, e, k in ((2, 19.8, 2.4, 4), (5, 19.8, 1.8, 2), (7.6, 23.8, 2.2, 2), (3.4, 23.8, 2.6, 4))]
    if name == 'w0': x, y = 7, -9; [post(x + a, y + b, .7, 0, 13) for a in (0, 13) for b in (0, 9)]; box(x - .8, y - .8, 12, x + 13.8, y + 9.8, 13, 3); box(x - .8, y - .8, 5, x + 13.8, y + 9.8, 5.8, 3); [box(x + a, y + b, 13, x + a + 4, y + b + .8, 13.5, k) for a, b, k in ((1, 1.5, 7), (2, 4, 4), (7, 2, 7), (7.6, 5.4, 7))]
    if name == 's0':                                                     # the end of a students' bench, with a rope of it over the seat
        x, y = -44, -9; box(x - 16, y, 6, x + 14, y + 6, 7.4, 9); box(x - 16, y + 5, 7.4, x + 14, y + 6.4, 14.5, 9); [box(x + a, y, 0, x + a + 2, y + 6, 6, 9) for a in (-15, 10)]
    floor = add([(-400, -400, 0), (400, -400, 0), (400, 0 if side in ('n', 'nw') else 400, 0), (-400, 0 if side in ('n', 'nw') else 400, 0)], [(0, 1, 2, 3)], np.full(4, 0)); catch = [floor]
    if side in ('n', 'nw'): catch.append(add([(-400, 0, 0), (400, 0, 0), (400, 0, 22), (-400, 0, 22)], [(0, 1, 2, 3)], np.full(4, 0)))      # they take the shadow
    def material(kind):
        m = bpy.data.materials.new(kind); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); o = t.nodes.new('ShaderNodeOutputMaterial')
        if kind == 'white': b = t.nodes.new('ShaderNodeBsdfDiffuse'); b.inputs[0].default_value = (1, 1, 1, 1)
        else:
            b = t.nodes.new('ShaderNodeEmission')
            if kind == 'id': a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = 'part'; t.links.new(a.outputs['Color'], b.inputs[0])
            else:
                g = t.nodes.new('ShaderNodeNewGeometry'); k = t.nodes.new('ShaderNodeVectorMath'); k.operation = 'MULTIPLY_ADD'; n = kind == 'nrm'; t.links.new(g.outputs['Normal' if n else 'Position'], k.inputs[0]); k.inputs[1].default_value = (.5,) * 3 if n else (.001,) * 3; k.inputs[2].default_value = (.5,) * 3; t.links.new(k.outputs[0], b.inputs[0])
        t.links.new(b.outputs[0], o.inputs[0]); return m
    sc.render.engine = 'CYCLES'; cy = sc.cycles; cy.filter_width = .01; cy.max_bounces = 0; sc.view_settings.view_transform = 'Raw'; r.dither_intensity = 0; r.film_transparent = True; I = r.image_settings; I.file_format = 'OPEN_EXR'; I.color_depth = '32'; I.color_mode = 'RGBA'
    W, Hh = (X1 - X0) * S, (V1 - V0) * S; r.resolution_x, r.resolution_y = W, Hh; r.pixel_aspect_x = 2 ** .5
    cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.sensor_fit = 'HORIZONTAL'; cam.ortho_scale = X1 - X0; cam.clip_end = 4000; k = bpy.data.objects.new('c', cam); sc.collection.objects.link(k); sc.camera = k; k.rotation_euler = (math.pi / 4, 0, 0); mid = (V0 + V1) / 2; k.location = ((X0 + X1) / 2, mid / 2 - 700, mid / 2 + 700)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (1, 1, 1, 1); L = bpy.data.lights.new('sun', 'SUN'); L.angle = .1; l = bpy.data.objects.new('sun', L); l.rotation_euler = Vector(PSUN).to_track_quat('Z', 'Y').to_euler(); sc.collection.objects.link(l)
    def shot(kind, sun=0., sky=0., n=1, hide=False):
        L.energy = sun * math.pi; bg.inputs[1].default_value = sky; cy.samples = n; cy.use_denoising = n > 1; m = material(kind); [setattr(o, 'hide_render', hide) for o in catch]
        for o in things + catch: o.data.materials.clear(); o.data.materials.append(m)
        r.filepath = f'{OUT}/_{name}{state}.exr'; bpy.ops.render.render(write_still=True); i = bpy.data.images.load(r.filepath); p = np.array(i.pixels[:], np.float32).reshape(Hh, W, 4)[::-1].copy(); bpy.data.images.remove(i); return p
    ids = shot('id', hide=True); a = ids[..., 3] > .5; m = np.rint(ids[..., 0] * 10).astype(int); n = shot('nrm', hide=True)[..., :3] * 2 - 1; pos = (shot('pos', hide=True)[..., :3] - .5) * 1000; sun = shot('white', sun=1, n=48)[..., 0]; sky = shot('white', sky=1, n=96)[..., 0]
    for o in things: o.hide_render = True
    sun0 = shot('white', sun=1, n=8)[..., 0]; sky0 = shot('white', sky=1, n=96)[..., 0]      # floor and wall without the mass: the difference is its shadow
    sl = lambda f, s: ndimage.gaussian_filter(np.where(a, f, 0), s) / np.maximum(ndimage.gaussian_filter(a.astype(float), s), 1e-3)
    near = pos @ np.array((0, -1, 1)) / 2 ** .5; ridge = np.clip((near - sl(near, 3)) * .5, -1, 1)                                         # stands out from what lies round it (+), or lies in a fold (-)
    light = .62 * np.clip(sky, 0, 1) ** 1.25 + .5 * np.clip(sun, 0, 1) + .30 * ridge + .10 * np.clip(-n[..., 1], 0, 1); light = np.where((m == 1) & (sky > .42), light * .72 + (.10 if state == 'burnt' else .30), np.where(m == 1, light * .6, light)); light = np.where(m == 8, .75 + .3 * sky, light); light = ndimage.gaussian_filter(light, .55)      # the sac is thin skin over something warm: never dark, a little lit from inside
    T = np.select([light < .27, light < .50, light < .80], [0, 1, 2], 3)
    half = np.array((-.36, -.42, .84)); half /= np.linalg.norm(half); wet = (np.clip(n @ half, 0, 1) ** 26 > .62) & (ridge > .03) & (sky > .4) & (m != 3)
    lab, cnt = ndimage.label(wet, np.ones((3, 3))); size = ndimage.sum(wet, lab, range(cnt + 1)); wet &= (size[lab] >= 4) & (size[lab] < 45)
    for t in range(1, 5):                                                    # no loose pixels: a patch of a tone smaller than 5 px takes its neighbours' tone
        lab, cnt = ndimage.label((T == t - 1) & a); size = ndimage.sum(np.ones_like(lab), lab, range(cnt + 1)); T = np.where((size[lab] < 5) & (lab > 0), ndimage.median_filter(T, 5), T)
    T[wet] = 4; col = np.zeros((Hh, W, 3)); PAL[9] = tones('20140e 3f2a1c 5d4029 7a583a a8845c')
    for q, p in PAL.items(): col = np.where((m == q)[..., None], p[T], col)
    if state != 'whole':                                                 # how far each spot lies from the fire decides what it has become, in steps, not a blur
        sx = (-1 if flip else 1) * np.array([s_[0] for s_ in pieces.HATCH[name].get('sacs', ((0, 1, 1),))]); d = np.min([np.hypot(pos[..., 0] - x, pos[..., 1] + 20 - (0 if x == sx[0] else 5)) for x in sx], 0) + 3 * np.sin(pos[..., 0] * .35) + 2.5 * np.sin(pos[..., 1] * .5 + 1); near_, mid_ = d < 30, d < 42; built = np.isin(m, (3, 7, 9))
        if state == 'burnt': col = np.where((near_ & ~built & (m != 8))[..., None], CHAR[np.minimum(T, 3 + (T == 4) * (ridge > .1))], np.where((mid_ & ~built & (m != 8))[..., None], col * .5, np.where((built | (m == 8))[..., None], col, col * .74)))
        else: col = np.where((m == 1)[..., None], HOT[1][T], np.where((near_ & ~built)[..., None], HOT[0][T], np.where((mid_ & ~built)[..., None], np.minimum(col * (1.25, 1.02, .8), 1), col)))
    p = np.pad(a, 1, constant_values=False); edge = a & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]); col = np.where(edge[..., None], col * .5, col)        # its own colour, darker, round the shape: as every Taken piece
    sh = .34 * np.clip(1 - sun / np.maximum(sun0, .05), 0, 1) * (sun0 > .05) + .34 * np.clip(1 - sky / np.maximum(sky0, .05), 0, 1) * (sky0 > .05); sh = np.rint(np.clip(sh, 0, .46) * 12) / 12 * (sh > .06)
    xs = X0 + (np.arange(W) + .5) / S; sh = sh * {'w': xs > 0, 'e': xs < 0, 'nw': xs > 0}.get(side, xs > -1e9)[None, :]; out = np.dstack([col, np.where(a, 1., sh)]); out[~a, :3] = 0
    nn = n * .92 + np.array((0, 0, .08)); nn[..., 2] = np.maximum(nn[..., 2], .18); nn /= np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-6; nn[~a] = (0, 0, 1)      # skin.py's strong normals: the torch picks out the lit side
    cover = {}
    for x, y, z in H: k_ = (math.floor(ax + x / 16 + 1e-6), math.floor(ay - y / 16 + 1e-6)); t = cover.setdefault(k_, [0, 0, 0]); t[0] += 1; t[1] += z > 7; t[2] += z > 15      # how much of each floor tile it fills, over the knee and over the chest
    n_ = max(t[0] for t in cover.values()); cover = {f'{x},{y}': [round(t[1] / n_, 2), round(t[2] / n_, 2)] for (x, y), t in cover.items() if t[1]}
    save = lambda f, x: Image.fromarray((np.clip(x, 0, 1) * 255 + .5).astype(np.uint8)).save(f)
    np.savez_compressed(f'{OUT}/{name}_{state}.npz', c=(np.clip(out, 0, 1) * 255 + .5).astype(np.uint8), n=(np.dstack([nn * .5 + .5, a]) * 255 + .5).astype(np.uint8), y=np.where(a, pos[..., 1], 0).astype(np.float32), z=np.where(a, pos[..., 2], 0).astype(np.float32), m=np.where(a, m, -1).astype(np.int8), at=np.array((X0, V1)))
    json.dump(cover, open(f'{OUT}/{name}_{state}.json', 'w')); save(f'{OUT}/{name}_{state}.png', out); print('done', name, state, W, Hh)
for job in sys.argv[2:]: draw(*(job.split(':') + ['whole'])[:2])
