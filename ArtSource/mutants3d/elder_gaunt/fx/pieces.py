"""The Elder's flying pieces, step 1 (test sheet): bone spikes, rocks, bone chips, spit and lumps of dust, low poly with a painted skin like his own body: smooth edges, no pixels, no outline; coloured in square-ish texels that belong to the shape.
Units = his model's (32 a tile), z up; seen as the game sees him: 30 degrees from above.   python(bpy) pieces.py <out folder> [px a tile]"""
import bpy, bmesh, sys, os, math, random, tempfile
import numpy as np
from mathutils import Vector, Matrix
from PIL import Image
OUT = sys.argv[1]; K = int(sys.argv[2]) if len(sys.argv) > 2 else 256; TMP = tempfile.mkdtemp(); hx = lambda s: tuple(int(s[i:i + 2], 16) / 255 for i in (0, 2, 4))
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 16; sc.cycles.use_denoising = False; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Raw'; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.render.dither_intensity = 0
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.clip_end = 5000; co = bpy.data.objects.new('c', cam); sc.collection.objects.link(co); sc.camera = co; co.rotation_euler = (math.radians(60), 0, 0); LIGHT = Vector((-.45, -.35, .82)).normalized(); rnd = random.Random(0)
def skin(name, ramp, cell=1.15, scale=.22, stretch=(1, 1, 1), tip=None, foot=None, wet=None):
    """His kind of paint: a palette (dark to light), chosen by noise read in cells `cell` wide in the shape's own space, by how the face lies to the light, and by height (foot, tip, wet: a colour that takes over from one z to another, raggedly)."""
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); L = t.links.new; N = lambda k, **a: (lambda n: [setattr(n, x, y) for x, y in a.items()] and n or n)(t.nodes.new(k))
    o = N('ShaderNodeOutputMaterial'); e = N('ShaderNodeEmission'); g = N('ShaderNodeTexCoord'); sn = N('ShaderNodeVectorMath', operation='SNAP'); sn.inputs[1].default_value = (cell,) * 3; L(g.outputs['Object'], sn.inputs[0]); mp = N('ShaderNodeVectorMath', operation='MULTIPLY'); mp.inputs[1].default_value = stretch; L(sn.outputs[0], mp.inputs[0])
    n1 = N('ShaderNodeTexNoise'); n1.inputs['Scale'].default_value = scale; n1.inputs['Detail'].default_value = 3; L(mp.outputs[0], n1.inputs['Vector']); n2 = N('ShaderNodeTexWhiteNoise'); L(sn.outputs[0], n2.inputs['Vector']); geo = N('ShaderNodeNewGeometry'); dot = N('ShaderNodeVectorMath', operation='DOT_PRODUCT'); dot.inputs[1].default_value = LIGHT; L(geo.outputs['Normal'], dot.inputs[0])
    def ma(op, a, b): x = N('ShaderNodeMath', operation=op); [L(v, x.inputs[i]) if hasattr(v, 'is_output') else setattr(x.inputs[i], 'default_value', v) for i, v in enumerate((a, b))]; return x.outputs[0]
    v = ma('ADD', ma('MULTIPLY', ma('SUBTRACT', n1.outputs[0], .5), 1.5), ma('ADD', ma('MULTIPLY', ma('SUBTRACT', n2.outputs['Value'], .5), .22), ma('ADD', .50, ma('MULTIPLY', dot.outputs['Value'], .30)))); cr = N('ShaderNodeValToRGB'); cr.color_ramp.interpolation = 'CONSTANT'
    while len(cr.color_ramp.elements) < len(ramp): cr.color_ramp.elements.new(.5)
    for i, c in enumerate(ramp): cr.color_ramp.elements[i].position = i / len(ramp); cr.color_ramp.elements[i].color = (*hx(c), 1)
    L(v, cr.inputs[0]); col = cr.outputs[0]; sep = N('ShaderNodeSeparateXYZ'); L(sn.outputs[0], sep.inputs[0])
    for spec in (foot, tip, wet):          # (colour, from z, to z, how ragged)
        if spec: f = ma('DIVIDE', ma('SUBTRACT', ma('ADD', sep.outputs[2], ma('MULTIPLY', ma('SUBTRACT', n1.outputs[0], .5), spec[3])), spec[1]), spec[2] - spec[1]); st = ma('GREATER_THAN', ma('ADD', f, ma('MULTIPLY', ma('SUBTRACT', n2.outputs['Value'], .5), .6)), .5); mx = N('ShaderNodeMixRGB'); L(st, mx.inputs[0]); L(col, mx.inputs[1]); mx.inputs[2].default_value = (*hx(spec[0]), 1); col = mx.outputs[0]
    sh = N('ShaderNodeMixRGB', blend_type='MULTIPLY'); sh.inputs[0].default_value = 1; k = ma('ADD', .74, ma('MULTIPLY', dot.outputs['Value'], .34)); cb = N('ShaderNodeCombineColor'); [L(k, cb.inputs[i]) for i in range(3)]; L(col, sh.inputs[1]); L(cb.outputs[0], sh.inputs[2]); L(sh.outputs[0], e.inputs[0]); L(e.outputs[0], o.inputs[0]); return m
BONE = ('6b5a42', '8d7a5b', 'b3a182', 'd2c5a5', 'e8dfc6', 'f3eedc'); ROCK = ('24221f', '35322c', '47433a', '5a554a', '6d675a', '7d766a'); DIRT = ('1f1913', '2c241b', '3b3024', '4b3e2e', '5d4d39'); DUST = ('4a4136', '5b5144', '6c6152', '7d7161', '8c8070'); SPIT = ('8a8468', 'a9a384', 'c8c3a4', 'e2decb')
def clear():
    for o in list(sc.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
def put(bm, m, at=(0, 0, 0), turn=None):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); me = bpy.data.meshes.new('m'); bm.to_mesh(me); bm.free(); me.materials.append(m); o = bpy.data.objects.new('m', me); sc.collection.objects.link(o); o.location = at; o.rotation_euler = turn or (0, 0, 0); return o
def shoot(name, half_w, up, down):
    """Seen from 30 degrees; the origin is `down` units (on the screen) above the picture's lower edge."""
    W, H = round(half_w * 2 * K / 32), round((up + down) * K / 32); cam.ortho_scale = max(W, H) * 32 / K; view = Vector((0, -math.cos(math.radians(30)), math.sin(math.radians(30)))); upv = Vector((0, math.sin(math.radians(30)), math.cos(math.radians(30)))); co.location = view * 1000 + upv * ((up - down) / 2); sc.render.resolution_x, sc.render.resolution_y = W, H; sc.render.filepath = f'{OUT}/{name}.png'; bpy.ops.render.render(write_still=True); n = sum(len(o.data.polygons) for o in sc.collection.objects if o.type == 'MESH'); print(name, W, H, 'faces', n)
def horn(L, r, bend, sides=6, rings=6, seed=0, broken=False):
    """A spike of bone: angular, thinning, bent, with ridges; the point sharp or snapped off."""
    rnd.seed(seed); bm = bmesh.new(); R = []; a0 = rnd.uniform(0, 6)
    for i in range(rings):
        t = i / rings; c = Vector((bend[0] * t * t, bend[1] * t * t, L * t)); w = r * (1 - t) ** .8 * (1 + .14 * math.sin(t * 17 + seed)) + .12; R.append([bm.verts.new(c + Vector((math.cos(a0 + k / sides * 6.283) * w * rnd.uniform(.78, 1.2), math.sin(a0 + k / sides * 6.283) * w * rnd.uniform(.78, 1.2), rnd.uniform(-.5, .5) if i else 0))) for k in range(sides)])
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k])) for k in range(sides)]
    p = bm.verts.new((bend[0], bend[1], L * (.9 if broken else 1.02))); [bm.faces.new((R[-1][k], R[-1][(k + 1) % sides], p)) for k in range(sides)]; return bm
def stone(rx, ry, rz, seed, n=15):
    rnd.seed(seed); bm = bmesh.new()
    for i in range(n): z = 1 - 2 * (i + .5) / n; q = math.sqrt(1 - z * z); a = i * 2.39996 + rnd.uniform(-.4, .4); k = rnd.uniform(.80, 1.12); bm.verts.new((math.cos(a) * q * rx * k, math.sin(a) * q * ry * k, z * rz * k))
    g = bmesh.ops.convex_hull(bm, input=bm.verts[:]); bmesh.ops.delete(bm, geom=[v for v in g['geom_interior'] if isinstance(v, bmesh.types.BMVert)], context='VERTS'); return bm
def lump(r, seed, squash=.8, sub=2, rough=.20):          # dust as a solid
    rnd.seed(seed); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=r)
    for v in bm.verts: v.co *= 1 + rnd.uniform(-rough, rough); v.co.z *= squash
    return bm
def strand(pts, w):
    bm = bmesh.new(); R = []
    for i, p in enumerate(pts): t = i / (len(pts) - 1); q = w * (.35 + abs(math.sin(t * 7.3 + 1))) * (1 - .5 * t); R.append([bm.verts.new((p[0] + math.cos(a) * q, p[1], p[2] + math.sin(a) * q)) for a in (0, 1.57, 3.14, 4.71)])
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k])) for k in range(4)]
    bm.faces.new(R[0]); bm.faces.new(R[-1][::-1]); return bm
if __name__ == '__main__':
    bone = skin('bone', BONE, 1.0, .16, (1, 1, .35)); spike = skin('spike', BONE, .9, .17, (1, 1, .26), tip=('571b17', 13, 3, 16), foot=('8a6f52', 22, 8, 26), wet=('260c0b', 5, -1, 9)); rock = skin('rock', ROCK, 1.25, .20); dirt = skin('dirt', DIRT, 1.0, .25); dust = skin('dust', DUST, 1.9, .09); spit = skin('spit', SPIT, .5, .5)          # (the spike: stained, bloody, then wet and dark where it came out of the ground)
    for i, (L, r, b) in enumerate(((46, 5.2, (8, 0)), (38, 4.6, (-7, 3)), (30, 4.0, (4, -3)), (52, 4.8, (-3, 2)))):
        clear(); put(horn(L, r, b, seed=i + 1, broken=i == 2), spike);
        for k in range(3): a = rnd.uniform(0, 6.3); put(horn(L * rnd.uniform(.16, .34), r * .5, (math.cos(a) * 4, math.sin(a) * 4), 5, 4, 30 + i * 5 + k), spike, (math.cos(a) * r * 1.3, math.sin(a) * r * 1.3, -1), (0, .25 * math.cos(a), 0))
        for k in range(7): a = k * .9 + i; put(stone(2.4, 2.1, 1.7, 70 + i * 9 + k, 10), dirt, (math.cos(a) * r * 1.7, math.sin(a) * r * 1.7, .4))
        shoot(f'spike_{i}', 22, 54, 12)
    for i, (x, y, z) in enumerate(((9, 7.5, 6.5), (6.5, 6, 5.5), (12, 8, 7), (4, 3.6, 3))): clear(); put(stone(x, y, z, 40 + i, 18), rock); shoot(f'rock_{i}', 15, 12, 12)
    for i in range(3): clear(); put(stone(5.5 - i, 4.5 - i * .6, 4 - i * .5, 60 + i, 13), dirt); shoot(f'clod_{i}', 9, 8, 8)
    for i, (L, w) in enumerate(((11, 1.7), (8, 1.3), (14, 1.2))): clear(); put(horn(L, w, (3, 1), 4, 3, 90 + i, True), bone, (-L / 2 + 1, 0, -1), (0, 1.35, .3 * i)); shoot(f'chip_{i}', 10, 7, 7)
    clear(); put(strand([(-13 + t * 2.6, 0, 3 * math.sin(t * .8) + (t / 3) ** 1.6 * -1) for t in range(11)], .75), spit); [put(stone(1.1 - .2 * k, 1., .9, 5 + k, 9), spit, (15 + k * 3.4, 0, -4.5 - k * 1.7)) for k in range(3)]; shoot('spit', 28, 10, 14)
    for i, (n, r, spread) in enumerate(((3, 5.5, 5), (6, 7.0, 11), (8, 4.6, 17))):          # dust as solid lumps: it bursts, swells, breaks apart
        clear(); rnd.seed(200 + i); S = [(rnd.uniform(-1, 1) * spread, rnd.uniform(-.7, .7) * spread, abs(rnd.gauss(0, .5)) * spread * .7 + r * .5, r * rnd.uniform(.6, 1.15)) for _ in range(n)]; [put(lump(q, 210 + i * 10 + k), dust, (x, y, z)) for k, (x, y, z, q) in enumerate(S)]; shoot(f'dust_{i}', 32, 32, 14)
