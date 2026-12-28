"""Blind Maw modelled in Blender (pip install bpy), rendered back to the game's pixel size and palette.
Preview only, nothing in the game.  python3 maw3d.py <outdir>      1 unit = 1 sprite pixel; +x nose, +z up."""
import bpy, bmesh, math, os, sys
import numpy as np
from mathutils import Vector, Matrix, noise
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SPRITE = Image.open(HERE + '/../stand_originals/mutant_hd_blind_maw.png').convert('RGBA')
_a = np.array(SPRITE).reshape(-1, 4)
PAL = np.unique(_a[_a[:, 3] == 255][:, :3], axis=0).astype(float)
PAL = PAL[PAL.sum(1) > 60]                                   # outline/shadow blacks are added by hand
CX = 22                                                      # model x that sits on the turn axis
OPEN = .3                                                    # standing gape, matched to the sprite
FLESH, DARK, HEAD, GUM, THROAT, TOOTH = (98, 34, 40), (62, 20, 28), (158, 74, 74), (112, 30, 44), (14, 4, 6), (222, 204, 184)

def lin(c): return tuple(((v / 255) / 12.92 if v <= 10 else (((v / 255) + .055) / 1.055) ** 2.4) for v in c)

def material():
    m = bpy.data.materials.new('toon'); m.use_nodes = True; T = m.node_tree; N = T.nodes; N.clear()
    geo = N.new('ShaderNodeNewGeometry'); dot = N.new('ShaderNodeVectorMath'); dot.operation = 'DOT_PRODUCT'
    T.links.new(geo.outputs['Normal'], dot.inputs[0]); dot.inputs[1].default_value = Vector((.15, -.65, .75)).normalized()
    ramp = N.new('ShaderNodeValToRGB'); ramp.color_ramp.interpolation = 'CONSTANT'; e = ramp.color_ramp.elements
    e[0].position, e[0].color = 0, (.22, .22, .22, 1); e[1].position, e[1].color = .25, (.45, .45, .45, 1)
    for p, k in ((.55, 1.0), (.9, 1.55)): e.new(p).color = (k, k, k, 1)
    T.links.new(dot.outputs['Value'], ramp.inputs['Fac'])
    col = N.new('ShaderNodeAttribute'); col.attribute_name = 'col'
    mul = N.new('ShaderNodeVectorMath'); mul.operation = 'MULTIPLY'
    T.links.new(col.outputs['Color'], mul.inputs[0]); T.links.new(ramp.outputs['Color'], mul.inputs[1])
    em = N.new('ShaderNodeEmission'); T.links.new(mul.outputs[0], em.inputs['Color'])
    out = N.new('ShaderNodeOutputMaterial'); T.links.new(em.outputs[0], out.inputs[0])
    return m

def finish(name, bm, paint):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.update()
    att = me.color_attributes.new('col', 'FLOAT_COLOR', 'POINT')
    for v, n in zip(me.vertices, me.vertex_normals): att.data[v.index].color = (*lin(paint(v.co, n.vector)), 1)
    o = bpy.data.objects.new(name, me); o.data.materials.append(MAT); bpy.context.scene.collection.objects.link(o)
    return o

def blob(name, chains, paint, voxel=.45):
    """chains: lists of (x, y, z, radius[, squash_y, squash_z]); spheres strung between them, then voxel-merged"""
    bm = bmesh.new()
    for chain in chains:
        for a, b in zip(chain, chain[1:]):
            a, b = [np.array((list(p) + [1, 1])[:6], float) for p in (a, b)]
            steps = max(2, int(np.linalg.norm(b[:3] - a[:3]) / (.3 * max(.8, min(a[3], b[3])))) + 1)
            for i in range(steps):
                p = a + (b - a) * i / (steps - 1)
                bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1, matrix=
                    Matrix.Translation(p[:3]) @ Matrix.Diagonal((p[3], p[3] * p[4], p[3] * p[5], 1)))
    me = bpy.data.meshes.new('tmp'); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new('tmp', me); bpy.context.scene.collection.objects.link(o)
    mod = o.modifiers.new('r', 'REMESH'); mod.mode = 'VOXEL'; mod.voxel_size = voxel
    s = o.modifiers.new('s', 'SMOOTH'); s.iterations = 4; s.factor = .6
    bm = bmesh.new(); bm.from_object(o, bpy.context.evaluated_depsgraph_get()); bpy.data.objects.remove(o)
    return finish(name, bm, paint)

def spike(name, base, tip, r, col):
    base, tip = Vector(base), Vector(tip); d = tip - base; bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=7, radius1=r, radius2=.05, depth=d.length, matrix=
        Matrix.Translation((base + tip) / 2) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4())
    return finish(name, bm, lambda p, n: col)

def mottle(base, hi, lo, co, f=.23):
    v = noise.noise(Vector(co) * f) + .5 * noise.noise(Vector(co) * f * 2.6)
    return hi if v > .34 else lo if v < -.26 else base

def ik(a, c, l1, l2, bend):
    """knee position in the x-z plane for a two-bone leg from hip a to ankle c"""
    ax, az, cx, cz = a[0], a[2], c[0], c[2]; dx, dz = cx - ax, cz - az
    d = min(math.hypot(dx, dz), l1 + l2 - .01); u = (l1 * l1 - l2 * l2 + d * d) / (2 * d); h = math.sqrt(max(0, l1 * l1 - u * u))
    ux, uz = dx / math.hypot(dx, dz), dz / math.hypot(dx, dz)
    return (ax + ux * u - uz * h * bend, (a[1] + c[1]) / 2, az + uz * u + ux * h * bend)

def build(walk=None, gape=0.0, lunge=0.0):
    """walk: cycle phase 0..1 or None (standing); gape: radians the jaws open past the sprite's; lunge: px forward"""
    for o in list(bpy.data.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
    bob = 0 if walk is None else .7 * math.sin(walk * 4 * math.pi)
    B = lambda x, y, z, r, *s: (x + lunge * min(1, max(0, (x - 4) / 20)), y, z + bob, r, *s)

    def body_paint(p, n):
        if p.z - bob > 21 and p.x < 28: return mottle(DARK, FLESH, (44, 14, 20), p, .3)
        return mottle(FLESH, (140, 56, 60), DARK, p)
    blob('body', [[B(9, 0, 14, 4.6), B(15, 0, 16.5, 6.2, 1.05), B(22, 0, 19, 8, 1.0), B(27, 0, 17.5, 6.6)],
                  [B(9, 0, 14, 3), B(3, 0, 16, 1.4), B(1.5, 0, 12, .9)],                     # stub tail
                  [B(26, 0, 18, 6), B(31, 0, 18, 5)]], body_paint)                            # neck
    for i, (x, z) in enumerate(((12, 19.5), (15.5, 22), (19, 25.2), (22.5, 26.6), (25.5, 24.6), (28, 22.6))):
        a, b = B(x, 0, z - 1, 1)[:3], B(x - 1.6, 0, z + 2.2 + (i % 2) * .8, 1)[:3]
        spike('ridge', a, b, 1.3, (132, 52, 56))

    # legs: (name, hip, hip half-width, standing foot x, gait offset, hind?)
    for side in (-1, 1):
        for hind in (True, False):
            hx, hz = (11, 14) if hind else (25, 16)
            rest = {(True, -1): 6, (True, 1): 13, (False, -1): 24, (False, 1): 32}[(hind, side)]
            fx, fz = rest, 1.3
            if walk is not None:
                ph = (walk + {(True, -1): 0, (False, 1): .08, (True, 1): .5, (False, -1): .58}[(hind, side)]) % 1
                mid = 10 if hind else 27
                if ph < .6: fx = mid + 5 - 10 * ph / .6                              # planted, sliding back
                else:                                                              # swinging forward
                    s = (ph - .6) / .4; fx = mid - 5 + 10 * (s * s * (3 - 2 * s)); fz += 3.2 * math.sin(s * math.pi)
            hip = B(hx, side * 4.6, hz, 1)[:3]; foot = (fx, side * 5.6, fz)
            if hind:
                hock = (fx - 1.8, side * 5.6, fz + 4.2)
                knee = ik(hip, hock, 7, 6.5, 1)
                chain = [(*hip, 4.2), (*knee, 2.6), (*hock, 1.6), (*foot, 1.5)]
            else:
                elbow = ik(hip, foot, 8.5, 8.5, -1)
                chain = [(*hip, 4), (*elbow, 2.5), (*foot, 1.6)]
            shade = (lambda p, n: mottle(FLESH, (138, 52, 56), DARK, p, .35)) if side < 0 else (lambda p, n: mottle(DARK, FLESH, (44, 14, 20), p, .35))
            blob('leg', [chain, [(*foot, 1.6), (fx + 1.8, side * 5.6, fz - .2, 1.2)]], shade, .4)
            for t in (-1.2, 0, 1.2):
                spike('claw', (fx + 2.2, side * 5.6 + t, fz), (fx + 4.4, side * 5.6 + t * 1.3, .1), .75, TOOTH)

    # the head: a skull and a jaw that swing apart round the same hinge; no eyes
    hinge = Vector(B(29, 0, 15, 1)[:3])
    for upper in (True, False):
        sgn = 1 if upper else -1
        def paint(p, n, upper=upper, sgn=sgn):
            if p.x > hinge.x + 2 and n.z * sgn < -.55: return mottle(GUM, (156, 60, 68), (74, 14, 26), p, .5)
            return mottle(HEAD, (182, 98, 92), (112, 40, 46), p, .3) if upper else mottle((136, 56, 62), HEAD, (92, 28, 38), p, .3)
        chain = [B(29, 0, 19.5, 5.8, 1.1), B(34.5, 0, 20.6, 4.2, 1.2, .9), B(38, 0, 20, 3.2, 1.35, .9), B(41.5, 0, 20.2, 2.7, 1.45, .95)] if upper else \
                [B(29, 0, 14, 3.6, 1.2, .9), B(34, 0, 9.4, 3.4, 1.4, .75), B(40.5, 0, 8.4, 2.4, 1.6, .8)]
        lumps = [[B(31.5, s * 3.4, 23.2, 2.2), B(34.5, s * 3, 23.4, 1.4)] for s in (-1, 1)] if upper else []   # brow knots where eyes would be
        if upper: lumps.append([B(42.3, 0, 21.6, 1.7, 1.6)])                                                    # nose
        parts = [blob('jaw', [chain] + lumps, paint, .35)]
        lip_z = 17.3 if upper else 10.4
        for i in range(-5, 6):                                                     # a horseshoe of teeth
            a = i / 5 * 1.75
            x, y = 36 + 7.4 * math.cos(a), (4.9 if upper else 4.3) * math.sin(a)
            if abs(a) > 1.57: x = 36 + (abs(a) - 1.57) * -18
            p = B(x, y, lip_z + (0 if upper else -.5 * math.cos(a)), 1)[:3]
            fang = abs(i) == 2
            parts.append(spike('tooth', (p[0], p[1], p[2] + sgn * .9), (p[0] + .4, p[1] * 1.02, p[2] - sgn * (3.4 if fang else 2.1)),
                               .85 if fang else .65, TOOTH))
        R = Matrix.Translation(hinge) @ Matrix.Rotation(-sgn * (gape + OPEN) / 2, 4, 'Y') @ Matrix.Translation(-hinge)
        for o in parts: o.data.transform(R)
    blob('throat', [[B(30, 0, 15, 4.2, 1.2), B(34, 0, 14.6, 2.6, 1.5)]], lambda p, n: THROAT, .5)

def scene(w, h, scale):
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = 8
    sc.cycles.use_denoising = False; sc.cycles.pixel_filter_type = 'BOX'; sc.cycles.filter_width = 1.0
    sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.dither_intensity = 0
    sc.render.resolution_x, sc.render.resolution_y = w * scale, h * scale

def render(yaw, pitch, scale=1, w=60, h=48):
    """yaw 0 = nose to the right, 90 = nose toward the camera's back; pitch = camera tilt down. Returns RGBA pixel art."""
    scene(w, h, scale); sc = bpy.context.scene
    Y = Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Translation((-CX, 0, 0))
    objs = [o for o in sc.collection.objects if o.type == 'MESH']
    for o in objs: o.matrix_world = Y
    cam = sc.camera
    if not cam:
        cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = 'ORTHO'; cam.data.ortho_scale = w
    p = math.radians(pitch); d = Vector((0, -math.cos(p), math.sin(p)))
    cam.location = Vector((0, 0, 14)) + d * 200; cam.rotation_euler = (math.pi / 2 - p, 0, 0)
    path = f'/tmp/maw_{os.getpid()}.png'; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
    a = np.array(Image.open(path).convert('RGBA'))
    solid = a[..., 3] > 127
    rgb = a[..., :3].astype(float)
    near = ((rgb[..., None, :] - PAL) ** 2 * (3, 4, 2)).sum(-1).argmin(-1)        # snap to the sprite's own colours
    out = np.zeros_like(a); out[solid, :3] = PAL[near][solid]; out[solid, 3] = 255
    grow = solid.copy()
    for ax in (0, 1):
        for s in (-1, 1): grow |= np.roll(solid, s, ax)
    out[grow & ~solid] = (20, 16, 18, 255)
    img = Image.fromarray(out)
    # ground shadow: the model's footprint projected on z=0
    from PIL import ImageDraw
    sh = Image.new('RGBA', img.size); dr = ImageDraw.Draw(sh)
    c = math.cos(math.radians(yaw)); s = math.sin(math.radians(yaw))
    pts = []
    for i in range(40):
        t = i / 40 * 2 * math.pi; x, y = 19 * math.cos(t), 8 * math.sin(t)
        X, Yw = x * c - y * s, x * s + y * c
        pts.append(((X + w / 2) * scale, (h / 2 - (Yw * math.sin(p) + (0 - 14) * math.cos(p))) * scale))
    dr.polygon(pts, fill=(12, 8, 10, 150)); sh.alpha_composite(img)
    return sh

MAT = None
def setup():
    global MAT
    bpy.ops.wm.read_factory_settings(use_empty=True); MAT = material()

BG = (104, 114, 88, 255)
def sheet(rows, k=6, gap=2):
    W = max(sum(i.width + gap for i in r) for r in rows); H = sum(max(i.height for i in r) + gap for r in rows)
    c = Image.new('RGBA', (W, H), BG); y = 0
    for r in rows:
        x = 0; hh = max(i.height for i in r)
        for i in r: c.alpha_composite(i, (x, y + hh - i.height)); x += i.width + gap
        y += hh + gap
    return c.resize((W * k, H * k), Image.NEAREST)

def gif(path, frames, ms, k=6):
    fr = [sheet([f] if isinstance(f, list) else [[f]], k).convert('RGB') for f in frames]
    fr[0].save(path, save_all=True, append_images=fr[1:], duration=ms, loop=0)

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); setup()
    build()
    if '--still' in sys.argv:
        sheet([[SPRITE, render(0, 8), render(0, 8, 2)]]).save(out + '/still.png')
        sheet([[render(a, 30, 2) for a in (0, -45, -90, -135)]], 4).save(out + '/angles.png'); sys.exit()
    sheet([[SPRITE, render(0, 8), render(0, 8, 2)]]).save(out + '/side_by_side.png')
    sheet([[render(a, 30) for a in (0, -45, -90, -135)], [render(a, 30) for a in (180, 135, 90, 45)]]).save(out + '/eight_directions.png')
    sheet([[render(a, 30, 2) for a in (0, -45, -90, -135)], [render(a, 30, 2) for a in (180, 135, 90, 45)]], 3).save(out + '/eight_directions_double.png')
    gif(out + '/turntable.gif', [[render(-a, 30), render(-a, 30, 2)] if False else render(-a, 30, 2) for a in range(0, 360, 10)], 90, 5)
    walk = {0: [], -45: [], -90: [], 90: []}
    for i in range(10):
        build(walk=i / 10)
        for yaw in walk: walk[yaw].append(render(yaw, 30, 2))
    gif(out + '/walk.gif', [[walk[y][i] for y in walk] for i in range(10)], 90, 4)
    bite = [(0, 0), (.1, -1), (.3, -2), (.55, -2), (.7, -1), (.45, 3), (-.8, 6), (-.85, 6), (-.6, 4), (-.2, 2), (0, 0)]
    frames = []
    for g, l in bite:
        build(gape=g, lunge=l); frames.append([render(0, 30, 2), render(-45, 30, 2)])
    gif(out + '/bite.gif', frames, [120, 110, 110, 220, 90, 50, 160, 90, 90, 90, 300], 4)
    build()
    m = bpy.data.materials.new('flesh'); m.use_nodes = True; T = m.node_tree          # a plain material any 3D viewer reads
    col = T.nodes.new('ShaderNodeAttribute'); col.attribute_name = 'col'
    T.links.new(col.outputs['Color'], T.nodes['Principled BSDF'].inputs['Base Color'])
    for o in bpy.data.objects:
        if o.type == 'MESH': o.data.materials[0] = m; o.matrix_world = Matrix.Translation((-CX, 0, 0))
    bpy.ops.export_scene.gltf(filepath=out + '/blind_maw.glb')
