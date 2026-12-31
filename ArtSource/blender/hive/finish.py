"""The hive's pieces at game pixels (2 a map px) under the Taken's light: every tone comes from the geometry (sun, sky, folds, ridges), then 4 calm tones a material and a wet highlight. No noise, no texture.
Run: python finish.py <work dir> [voxel]   -> <work dir>/mass.png, mass_n.png (normal map, as skin.py's), mass.txt (where the wall's foot at x = 0 lies in it)"""
import bpy, sys, math, os
import numpy as np
from mathutils import Matrix, Vector
from scipy import ndimage
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import pieces
OUT = sys.argv[1]; HV = float(sys.argv[2]) if len(sys.argv) > 2 else .33; S = 2; X0, X1, V0, V1 = -70, 86, -64, 44                  # canvas, map px: x, and y + z (the game draws height straight up the picture)
PSUN = np.array((-.5, .25, .83)); PSUN /= np.linalg.norm(PSUN)          # skin.py's light for props
hx = lambda s: np.array([int(s[i:i + 2], 16) / 255 for i in (0, 2, 4)]); tones = lambda s: np.array([hx(c) for c in s.split()])
PAL = {0: tones('1c120e 3c2519 5f3d26 80573a c9ac80'), 1: tones('341a14 73432a 97643a b98a54 ecd6aa'), 2: tones('2e1c14 6b4a30 947550 b59a70 ebdcb8'), 3: tones('24282b 4d565b 7b878c a5b0b3 e4ecec')}      # dark fold, shade, body, light, wet
cache = f'{OUT}/mass_{HV}.npz'
if os.path.exists(cache): d = np.load(cache); V, Q, M = d['V'], d['Q'], d['M']
else: V, Q, M = pieces.wall_mass(h=HV).mesh(); np.savez(cache, V=V, Q=Q, M=M)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; r = sc.render
def add(V, Q, m, smooth):
    me = bpy.data.meshes.new('o'); me.from_pydata(np.asarray(V).tolist(), [], np.asarray(Q).tolist()); me.polygons.foreach_set('use_smooth', [smooth] * len(me.polygons)); o = bpy.data.objects.new('o', me); sc.collection.objects.link(o)
    a = me.attributes.new('part', 'FLOAT_COLOR', 'POINT'); c = np.ones((len(me.vertices), 4), np.float32); c[:, :3] = np.asarray(m, np.float32).reshape(-1, 1) / 8; a.data.foreach_set('color', c.ravel()); return o
mass = add(V, Q, M, True); q = mass.modifiers.new('s', 'SMOOTH'); q.factor = .5; q.iterations = 2; things = [mass]
x, y = pieces.POLE; ring = lambda rad, z: [(x + rad * math.cos(t), y + rad * math.sin(t), z) for t in np.linspace(0, math.tau, 17)[:-1]]
def steel(rad, z0, z1): things.append(add(ring(rad, z0) + ring(rad, z1), [], np.full(32, 3), False)); me = things[-1].data; [(me.clear_geometry(), me.from_pydata(ring(rad, z0) + ring(rad, z1), [], [(i, (i + 1) % 16, 16 + (i + 1) % 16, 16 + i) for i in range(16)] + [tuple(range(16, 32))]))]; me.attributes.new('part', 'FLOAT_COLOR', 'POINT').data.foreach_set('color', np.tile((3 / 8, 3 / 8, 3 / 8, 1), 32).astype(np.float32))
def bar(x0, x1, z0, z1): things.append(add([(x + a, y + b, z) for a in (x0, x1) for b in (-.7, .7) for z in (z0, z1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], np.full(8, 3), False))
steel(.8, 0, 30); steel(3.4, 0, 1.4); steel(1.7, 1.4, 3); bar(-4.6, 4.6, 29, 30.4); bar(-4.8, -3.6, 26, 29); bar(3.6, 4.8, 26, 29)      # the drip stand
floor = add([(-300, -300, 0), (300, -300, 0), (300, 0, 0), (-300, 0, 0)], [(0, 1, 2, 3)], np.full(4, 8), False); wall = add([(-300, 0, 0), (300, 0, 0), (300, 0, 22), (-300, 0, 22)], [(0, 1, 2, 3)], np.full(4, 8), False)      # they take the shadow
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
    L.energy = sun * math.pi; bg.inputs[1].default_value = sky; cy.samples = n; cy.use_denoising = n > 1; m = material(kind); floor.hide_render = wall.hide_render = hide
    for o in things + [floor, wall]: o.data.materials.clear(); o.data.materials.append(m)
    r.filepath = f'{OUT}/_p.exr'; bpy.ops.render.render(write_still=True); i = bpy.data.images.load(r.filepath); p = np.array(i.pixels[:], np.float32).reshape(Hh, W, 4)[::-1].copy(); bpy.data.images.remove(i); return p
ids = shot('id', hide=True); a = ids[..., 3] > .5; m = np.rint(ids[..., 0] * 8).astype(int); n = shot('nrm', hide=True)[..., :3] * 2 - 1; pos = (shot('pos', hide=True)[..., :3] - .5) * 1000; sun = shot('white', sun=1, n=48)[..., 0]; sky = shot('white', sky=1, n=96)[..., 0]
for o in things: o.hide_render = True
sun0 = shot('white', sun=1, n=8)[..., 0]; sky0 = shot('white', sky=1, n=96)[..., 0]      # floor and wall without the mass: the difference is its shadow
sl = lambda f, s: ndimage.gaussian_filter(np.where(a, f, 0), s) / np.maximum(ndimage.gaussian_filter(a.astype(float), s), 1e-3)
near = pos @ np.array((0, -1, 1)) / 2 ** .5; ridge = np.clip((near - sl(near, 3)) * .5, -1, 1)                                         # stands out from what lies round it (+), or lies in a fold (-)
light = .62 * np.clip(sky, 0, 1) ** 1.25 + .5 * np.clip(sun, 0, 1) + .30 * ridge + .10 * np.clip(-n[..., 1], 0, 1); light = np.where((m == 1) & (sky > .42), light * .72 + .30, np.where(m == 1, light * .6, light)); light = ndimage.gaussian_filter(light, .55)      # the sac is thin skin over something warm: never dark, a little lit from inside
T = np.select([light < .27, light < .50, light < .80], [0, 1, 2], 3)
half = np.array((-.36, -.42, .84)); half /= np.linalg.norm(half); wet = (np.clip(n @ half, 0, 1) ** 26 > .62) & (ridge > .03) & (sky > .4) & (m != 3)
lab, cnt = ndimage.label(wet, np.ones((3, 3))); size = ndimage.sum(wet, lab, range(cnt + 1)); wet &= size[lab] >= 4
for t in range(1, 5):                                                    # no loose pixels: a patch of a tone smaller than 5 px takes its neighbours' tone
    lab, cnt = ndimage.label((T == t - 1) & a); size = ndimage.sum(np.ones_like(lab), lab, range(cnt + 1)); T = np.where((size[lab] < 5) & (lab > 0), ndimage.median_filter(T, 5), T)
T[wet] = 4; col = np.zeros((Hh, W, 3))
for q, p in PAL.items(): col = np.where((m == q)[..., None], p[T], col)
p = np.pad(a, 1, constant_values=False); edge = a & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]); col = np.where(edge[..., None], col * .5, col)        # its own colour, darker, round the shape: as every Taken piece
sh = .34 * np.clip(1 - sun / np.maximum(sun0, .05), 0, 1) * (sun0 > .05) + .34 * np.clip(1 - sky / np.maximum(sky0, .05), 0, 1) * (sky0 > .05); sh = np.rint(np.clip(sh, 0, .46) * 12) / 12 * (sh > .06)
out = np.dstack([col, np.where(a, 1., sh)]); out[~a, :3] = 0
nn = n * .92 + np.array((0, 0, .08)); nn[..., 2] = np.maximum(nn[..., 2], .18); nn /= np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-6; nn[~a] = (0, 0, 1)      # skin.py's strong normals: the torch picks out the lit side
save = lambda f, x: Image.fromarray((np.clip(x, 0, 1) * 255 + .5).astype(np.uint8)).save(f)
save(f'{OUT}/mass.png', out); save(f'{OUT}/mass_n.png', np.dstack([nn * .5 + .5, a])); open(f'{OUT}/mass.txt', 'w').write(f'{-X0 * S} {V1 * S}'); print('done', W, Hh, [int((T[a] == t).sum()) for t in range(5)])
