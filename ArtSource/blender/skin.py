"""The Hatch Tunnels' "Blender version" (Yan, 2026-12-28). Every wall, prop, door and floor of that map, modelled and rendered into a second small atlas
with the SAME sprite names, canvas sizes and pivots as today's, plus a normal map. The game swaps them in by name (GameCore/WorldArt.Skin.cs).
View = the game's: screen up = ground y + height (each mesh is sheared y += z, then seen straight down). Units = map pixels; most art is 2 px a map px.
Run:  python3.11 ArtSource/blender/skin.py <today's atlas dir: world_atlas.png+.txt>      (pip install bpy==4.5.* numpy pillow)"""
import os, sys, math, random, tempfile, zlib
import numpy as np, bpy, bmesh
from mathutils import Vector, Matrix
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, '..', '..', 'Assets', 'Resources', 'Sprites')
SRC = sys.argv[1]
TMP = tempfile.mkdtemp()
atlas = Image.open(f'{SRC}/world_atlas.png').convert('RGBA')
META = {l.split()[0]: [int(v) for v in l.split()[1:]] for l in open(f'{SRC}/world_atlas.txt') if l.strip()}
SUN = np.array((-.5, -.25, .82)); SUN /= np.linalg.norm(SUN)
PSUN = np.array((-.5, .25, .83)); PSUN /= np.linalg.norm(PSUN)                  # props and the door: the first test's light (the one Yan approved): bright tops and left faces, fronts and right sides dark
BAKE = (.62, .55)                                                 # props' baked light: ambient, sun
PROP = False

def today(n):
    x, y, w, h = META[n][:4]; return np.array(atlas.crop((x, y, x + w, y + h)))
def hx(s): return tuple(int(s[i:i + 2], 16) / 255 for i in (0, 2, 4))
def rgb(*h): return [hx(c) for c in h]
ROCK = rgb('33343a', '43454b', '55575c', '68696b', '7c7c7a')
CAP = rgb('45484a', '505354', '5b5d5c', '676864')
CONC = rgb('5c5d57', '6c6d65', '7c7c72', '8b8a7e', '9a9789')
RUST = rgb('4a2a1e', '6b3a24', '8a4d2a', '9c6236')
WOOD = rgb('2e2119', '4a3424', '6b4b30', '86603c', '9c7448')                 # warm, as the first test's crates
STEEL = rgb('2b2e31', '3d4246', '525a5e', '6a7276', '8a9294')
OLIVE = rgb('33352c', '46493b', '5a5d4c', '6b6e5c')
BRICK = rgb('4a2c24', '5c3529', '6c3f2f', '7a4a36', '56332c')
MOSS = rgb('3d4a2a', '4d5a32')
STONE = rgb('5a584e', '69665a', '787466')                        # loose boulders: warm grey, as today's
CAST = rgb('807e70', '8d8a79', '999584')                         # cast concrete (blocks, columns): pale, as today's
REBAR = rgb('8a3a3a', 'a04c48', '6c2e2a')

# ------------------------------------------------------------ Blender side
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = 'CYCLES'; scene.cycles.samples = 1; scene.cycles.filter_width = .01; scene.cycles.use_denoising = False
scene.render.film_transparent = True; scene.render.dither_intensity = 0; scene.view_settings.view_transform = 'Raw'
scene.render.image_settings.file_format = 'OPEN_EXR'; scene.render.image_settings.color_depth = '32'; scene.render.image_settings.color_mode = 'RGBA'
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.clip_end = 8000
co = bpy.data.objects.new('c', cam); scene.collection.objects.link(co); scene.camera = co
def mat(attr):
    m = bpy.data.materials.new(attr); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new('ShaderNodeOutputMaterial'); e = nt.nodes.new('ShaderNodeEmission'); a = nt.nodes.new('ShaderNodeAttribute'); a.attribute_name = attr
    nt.links.new(a.outputs['Color'], e.inputs['Color']); nt.links.new(e.outputs[0], o.inputs['Surface']); return m
MATS = {k: mat(k) for k in ('col', 'nrm', 'pos')}

rnd = random.Random(0)
def clear():
    for o in list(scene.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
def emit(bm, col, shade=True):
    """bm in map px (x east, y north, z up) -> a mesh with colour (sun baked in), true normal and height per corner, sheared into the game's view."""
    bm.normal_update()
    me = bpy.data.meshes.new('m'); bm.to_mesh(me); bm.free()
    A = {k: me.attributes.new(k, 'FLOAT_COLOR', 'CORNER') for k in ('col', 'nrm', 'pos')} if SINK is None else None
    for p in me.polygons:
        n = np.array(p.normal); c = col(p) if callable(col) else col
        if isinstance(c, list): c = rnd.choice(c)
        k = (BAKE[0] + BAKE[1] * max(0.0, float(n @ PSUN)) if PROP else max(.46, .66 + .45 * float(n @ SUN))) if shade else 1.0      # rock and floors: from the front left
        if SINK is not None:
            base = len(SINK['v']); face = []
            for li in p.loop_indices:
                co = me.vertices[me.loops[li].vertex_index].co; face.append(len(SINK['v'])); SINK['v'].append((co.x, co.y + co.z, co.z))
                SINK['col'].append((*[min(1, v * k) for v in c], 1)); SINK['nrm'].append((*(n * .5 + .5), 1)); SINK['pos'].append((co.z, 0, 0, 1))
            SINK['f'].append(face); continue
        for li in p.loop_indices:
            z = me.vertices[me.loops[li].vertex_index].co.z
            A['col'].data[li].color = (*[min(1, v * k) for v in c], 1); A['nrm'].data[li].color = (*(n * .5 + .5), 1); A['pos'].data[li].color = (z, 0, 0, 1)
    if SINK is not None: bpy.data.meshes.remove(me); return None
    for v in me.vertices: v.co.y += v.co.z
    o = bpy.data.objects.new('m', me); scene.collection.objects.link(o); return o
SINK = None
def gathered():
    me = bpy.data.meshes.new('all'); me.from_pydata(SINK['v'], [], SINK['f'])
    for k in ('col', 'nrm', 'pos'):
        a = me.attributes.new(k, 'FLOAT_COLOR', 'CORNER'); a.data.foreach_set('color', np.array(SINK[k], np.float32).ravel())
    scene.collection.objects.link(bpy.data.objects.new('all', me))

def box(x0, y0, z0, x1, y1, z1, col, jit=0.0, bev=0.0, rot=0.0, tilt=0.0, shade=True):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(x1 - x0, y1 - y0, z1 - z0), verts=bm.verts)
    if bev: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bev, segments=1, affect='EDGES')
    for v in bm.verts: v.co += Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-1, 1))) * jit
    if rot: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(rot, 3, 'Z'))
    if tilt: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(tilt, 3, 'Y'))
    bmesh.ops.translate(bm, verts=bm.verts, vec=((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2))
    return emit(bm, col, shade)
def rock(x, y, z, rx, ry, rz, col, rough=.28, sub=1, cuts=0):    # sub=0: 12 corners, flat facets
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub + 1, radius=1)
    for v in bm.verts: v.co *= 1 + rnd.uniform(-rough, rough)
    bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(rnd.uniform(0, 6.3), 3, 'Z'))
    for _ in range(cuts):                                            # broken faces: slice a cap off and close it flat
        n = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, .3), rnd.uniform(-.2, 1))).normalized()
        g = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=n * .62, plane_no=n, clear_outer=True)
        edges = [e for e in g['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.contextual_create(bm, geom=edges)
    bmesh.ops.scale(bm, vec=(rx, ry, rz), verts=bm.verts)
    for v in bm.verts:
        if v.co.z + z < 0: v.co.z = -z
    bmesh.ops.translate(bm, verts=bm.verts, vec=(x, y, z)); c = rnd.choice(col)
    return emit(bm, c)
def chunk(x, y, z0, w, dep, h, col, jit=.16, prof=None):
    """A faceted stone: the hull of three jittered rings (foot, shoulder, flat top), so its faces are few, big and flat."""
    bm = bmesh.new(); turn = rnd.uniform(0, 1)
    for k, r, n in prof or ((0, .9, 6), (rnd.uniform(.5, .68), 1.0, 6), (1.0, .6, 4)):
        for i in range(n):
            a = (i + turn + rnd.uniform(-.2, .2)) / n * math.tau
            bm.verts.new((x + math.cos(a) * w / 2 * r * rnd.uniform(1 - jit, 1 + jit), y + math.sin(a) * dep / 2 * r * rnd.uniform(1 - jit, 1 + jit), z0 + h * max(0, k + (rnd.uniform(-.1, .1) if k else 0))))
    g = bmesh.ops.convex_hull(bm, input=bm.verts[:])
    bmesh.ops.delete(bm, geom=[v for v in g['geom_interior'] if isinstance(v, bmesh.types.BMVert)], context='VERTS')
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    return emit(bm, rnd.choice(col))
def cyl(x, y, z0, z1, r, col, seg=18, ry=None):
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=z1 - z0)
    if ry: bmesh.ops.scale(bm, vec=(1, ry / r, 1), verts=bm.verts)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(x, y, (z0 + z1) / 2)); return emit(bm, col)

def render(w, h, s):
    """Canvas w x h map px at s px a map px, origin bottom left. -> (colour, normal, height, alpha) arrays, top row first."""
    pw, ph = round(w * s), round(h * s)                                # odd-sized canvases keep their last pixel row
    cam.ortho_scale = max(pw, ph) / s; co.location = (pw / s / 2, ph / s / 2, 3000)
    scene.render.resolution_x, scene.render.resolution_y = pw, ph
    got = {}
    for k in ('col', 'nrm', 'pos'):
        for o in scene.collection.objects:
            if o.type == 'MESH': o.data.materials.clear(); o.data.materials.append(MATS[k])
        scene.render.filepath = f'{TMP}/{k}.exr'; bpy.ops.render.render(write_still=True)
        im = bpy.data.images.load(scene.render.filepath); got[k] = np.array(im.pixels[:], dtype=np.float32).reshape(ph, pw, 4)[::-1].copy(); bpy.data.images.remove(im)
    a = got['col'][..., 3] > .5
    return got['col'][..., :3], got['nrm'][..., :3] * 2 - 1, got['pos'][..., 0], a

def noise(h, w, cell, seed):
    g = np.random.default_rng(seed).random((h // cell + 2, w // cell + 2))
    return np.kron(g, np.ones((cell, cell)))[:h, :w]
def normals_png(n, a, strong=False):
    if strong:                                                        # nearly the true normal: the torch picks out the lit side
        n = n * .92 + np.array((0, 0, .08)); n[..., 2] = np.maximum(n[..., 2], .18); n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6
        n[~a] = (0, 0, 1); return np.dstack([n * .5 + .5, a.astype(float)])
    n = n * .6 + np.array((0, 0, .4)); n[..., 2] = np.maximum(n[..., 2], .55); n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6   # softened: a face turned from the lamp dims, it must not go black
    n[~a] = (0, 0, 1)
    return np.dstack([n * .5 + .5, a.astype(float)])
def finish(col, n, z, a, seed, outline=True, grime=1.0, ao=True, rim=.5, grain=1, blots=True):
    """grain: picture px per grain cell. Props use one MAP px (2): finer grain reads as speckle and blurs the plank edges."""
    h, w = a.shape
    col = col * np.where(noise(h, w, 3 * grain, seed) > .74, 1 - .15 * grime * blots, 1.0)[..., None] * np.where(noise(h, w, grain, seed + 1) > .88, 1 - .13 * grime, 1.0)[..., None]
    col = col * np.where(noise(h, w, grain, seed + 2) > .965, 1 + .2 * grime, 1.0)[..., None]
    if ao: col = col * (.72 + .28 * np.clip(z / 7, 0, 1))[..., None]                    # darker at the foot
    if outline:                                                                       # a darker shade of its own colour round the shape (Yan's pick for the 3D guns)
        p = np.pad(a, 1, constant_values=True)
        edge = a & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:])
        col = np.where(edge[..., None], col * rim, col)
    return (np.dstack([np.clip(col, 0, 1), a.astype(float)]), normals_png(n, a))

def cast_shadow(c, n, m, reach=5):
    """The shadow the first test drew under its props, baked in: down and to the right of the shape, see-through (bullets and light ignore anything under half).
    Room is added on the right and below only, so the pivot stays."""
    a = c[..., 3] > .5; h, w = a.shape
    pa = np.pad(a, ((0, reach * 2), (0, reach))); cast = np.zeros_like(pa)
    for k in range(1, reach * 2 + 1): cast |= np.roll(np.roll(pa, k, 0), k // 2, 1)
    foot = np.nonzero(a.any(1))[0].max()                                              # only on the floor round the foot, not beside the top of a tall thing
    cast &= ~pa; cast[:max(0, foot - reach * 3)] = False
    out = np.pad(c, ((0, reach * 2), (0, reach), (0, 0))); on = pa.copy()
    out = np.where(cast[..., None], np.array((0., 0., 0., .36)), out)
    nn = np.pad(n, ((0, reach * 2), (0, reach), (0, 0))); flat = np.array((.5, .5, 1.0, 1.0)); nn[cast] = flat
    ys, xs = np.nonzero(out[..., 3] > 0)
    W, H = max(w, xs.max() + 1), max(h, ys.max() + 1)
    return out[:H, :W], nn[:H, :W], (W, H) + tuple(m[2:])

def sprite(name, build, s, seed=None):
    """Models `name` on today's canvas: build(map_w, map_h, pivot_x, ground_y, today's drawn box in map px from the pivot)."""
    x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]
    t = today(name)[..., 3] > 127; ys, xs = np.nonzero(t)
    mw, mh = w / sc, h / sc; ox, oy = (pvx + .5) / sc, (h - pvy - 1) / sc
    bb = (xs.min() / sc - ox, (xs.max() + 1) / sc - ox, (h - ys.max() - 1) / sc - oy, (h - ys.min()) / sc - oy)   # left, right, bottom, top
    global PROP, BAKE
    clear(); rnd.seed(seed if seed is not None else zlib.crc32(name.encode()))
    PROP = True
    lit = build in (b_pillar, b_crate, b_barrel)                      # trial (2026-12-29, Unity: columns looked flat under the torch): less light painted in, more left to the game
    BAKE = (.80, .28) if lit else (.62, .55)
    build(mw, mh, ox, oy, bb)
    col, nr, z, a = render(mw, mh, s)
    PROP = False
    if build is b_block: col = paint_block(col, nr, a, z)
    if build is b_rock: col, nr, a = trace(name, col, nr, a)
    c, n = finish(col, nr, z, a, seed=zlib.crc32(name.encode()) % 9999, rim=.4 if build in (b_block, b_rock, b_pillar) else .55, ao=False, grain=s, grime=.3 if build is b_pillar else 1.0)
    if lit: n = normals_png(nr, a, strong=True)
    W, H = round(mw * s), round(mh * s)
    if s == sc: meta = (W, H, pvx, pvy, shw, shh, shdx, shdy, tall, s)
    else: meta = (W, H, pvx * s + 1, pvy * s + 1, shw, shh, shdx, shdy, tall, s)
    c, n, meta = cast_shadow(c, n, meta)
    PACK.append((name, c, n, meta))
PACK = []
ALIAS = {}                      # PACK index -> more names that are windows into that picture: (name, x inside it, meta)

# ------------------------------------------------------------ cave walls: the whole map's rock as ONE curved mass, then cut into one picture a tile (w_rock_<x>_<y>)
WH = 16
CLIFF = rgb('4c4d52', '57585c', '636466')                                # one rock, sides and top: close tones, so the form reads and not each stone
ROCKMAP = [l for l in open(f'{HERE}/taken_rock.txt').read().split('\n') if l]     # Tools/render: DUMPROCK=ArtSource/blender/taken_rock.txt (# rock, D door)
MH, MW = len(ROCKMAP), len(ROCKMAP[0])
SOFT, WARP, LAP = 11.0, 3.0, 5.0                                                              # the same numbers as WorldArt.RockAt (GameCore/WorldArt.Skin.cs): drawn and solid agree
def rock_field(x, y):
    """How much rock is at map px (x east, y SOUTH): the tile grid blurred and bent. >= .5 is rock."""
    S = np.array([[c in '#D' for c in l] for l in ROCKMAP], float)
    def step(u): t = np.clip(.5 + u / (2 * SOFT), 0, 1); return t * t * (3 - 2 * t)
    x2 = x + WARP * (np.sin(y / 23) + .6 * np.sin(y / 9 + x / 31)); y2 = y + WARP * (np.sin(x / 27) + .6 * np.sin(x / 11 + y / 29))
    ti = np.floor(x2 / 16).astype(int); tj = np.floor(y2 / 16).astype(int); F = 0.0
    for dj in (-1, 0, 1):
        for di in (-1, 0, 1):
            i = ti + di; j = tj + dj; inside = (i >= 0) & (j >= 0) & (i < MW) & (j < MH)
            v = np.where(inside, S[np.clip(j, 0, MH - 1), np.clip(i, 0, MW - 1)], 1.0)
            F = F + v * (step(16 * (i + 1) - x2) - step(16 * i - x2)) * (step(16 * (j + 1) - y2) - step(16 * j - y2))
    return F
def lamp_spots():
    """The same rule as WorldArt.SkinLamp: (kind, col, row) for every ceiling light of the map."""
    out = []
    at = lambda i, j: ROCKMAP[j][i] if 0 <= j < MH and 0 <= i < MW else ' '
    for y, l in enumerate(ROCKMAP):
        for x, c in enumerate(l):
            if c != 'L': continue
            north = next((k for k in (1, 2, 3) if at(x, y - k) in '#D'), None)
            if north: out.append(('door' if at(x, y - north) == 'D' else 'north', x, y - north + 1)); continue
            west = next((k for k in (1, 2, 3) if at(x - k, y) == '#'), None)
            if west: out.append(('west', x - west + 1, y))
    return out
# ------------------------------------------------------------ lamps (Yan, 2026-12-28: wall lamp A and the plain beacon; both floodlights, "they need to light up the corridor")
def disc(x, y, z, rx, rz, depth, col, seg=16, shade=True):
    """An oval plate facing the camera: rx wide, rz tall, standing from y back to y - depth toward you."""
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=1, radius2=1, depth=1)
    bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(math.pi / 2, 3, 'X')); bmesh.ops.scale(bm, vec=(rx, depth, rz), verts=bm.verts)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(x, y - depth / 2, z)); return emit(bm, col, shade)
IRON, RIM, CAGE = hx('2b2e31'), hx('6e767c'), hx('17191b')
def lamp_oval(x, y, z, warm=True):
    """A: an oval bulkhead lamp - metal rim, domed glass, three cage bars, a cable box on top."""
    glass, core = (hx('ffe9a8'), hx('fffbe6')) if warm else (hx('b0241a'), hx('ff5a40'))
    cz = z + 3
    disc(x, y + 1.4, cz, 4.8, 3.9, 1.6, IRON); disc(x, y - .1, cz, 4.3, 3.4, .9, RIM)
    disc(x, y - 1.0, cz, 3.2, 2.4, .7, glass, shade=False); disc(x, y - 1.7, cz + .2, 1.7, 1.3, .3, core, shade=False)
    for dx in (-1.6, 1.6): box(x + dx - .28, y - 2.6, cz - 2.9, x + dx + .28, y - 2.1, cz + 2.9, CAGE, shade=False)
    box(x - 3.6, y - 2.6, cz - .3, x + 3.6, y - 2.1, cz + .3, CAGE, shade=False)
    box(x - 1.7, y - .6, z + 6.6, x + 1.7, y + 1.4, z + 9.0, RIM, bev=.35); box(x - .3, y - .9, z + 7.5, x + .3, y - .6, z + 8.1, CAGE, shade=False)   # the cable box
JUNCTION = 16.2                                                                                               # the height the cable meets each wall lamp at (its cable box)
FYEL, HOUS = hx('9d8434'), hx('26292c')
def head(cx, y, z, w, h, lit, grid=(3, 2)):
    """A floodlight head seen three quarters, aimed west: the lens face with its grid toward you and leaning out west of the mast, the housing running back
    to the east behind it, a hood over the glass. Every edge stays level: a really turned box reads as tipped toward the floor under the game's shear."""
    glass, hot = (hx('fff0b8'), hx('fffdf2')) if lit else (hx('8b9daa'), hx('b9c8d2'))
    x0, x1 = cx - w / 2, cx + w / 2
    box(x1 - .2, y + .6, z + .6, x1 + 2.0, y + 2.4, z + h - .8, IRON, bev=.4)                                          # the housing running back
    box(x1 + 1.9, y + 1.0, z + 1.5, x1 + 2.7, y + 2.2, z + h - 1.8, BLACK, bev=.25)                                    # its rear cap
    box(x0, y, z, x1, y + 2.6, z + h, HOUS, bev=.45)                                                                   # the bezel
    box(x0 + .6, y - .4, z + .6, x1 - .5, y, z + h - .8, glass, shade=False)
    box(x0 + .6, y - .5, z + .6, x0 + 1.6, y - .4, z + h - .8, hot, shade=False)                                       # brightest on the side it throws to
    nx, nz = grid; iw, ih = w - 1.1, h - 1.4
    for i in range(1, nx): box(x0 + .6 + iw * i / nx - .25, y - .8, z + .6, x0 + .6 + iw * i / nx + .25, y - .55, z + h - .8, HOUS, shade=False)
    for j in range(1, nz): box(x0 + .6, y - .8, z + .6 + ih * j / nz - .25, x1 - .5, y - .55, z + .6 + ih * j / nz + .25, HOUS, shade=False)
    box(x0 - 1.1, y - 1.6, z + h - .4, x1 - .4, y + .2, z + h + .8, hx('50585e'), bev=.15)                             # the hood, reaching west
    box(x0 - 1.1, y - 1.6, z + h - 1.4, x0 - .4, y - .9, z + h - .4, hx('50585e'))
def genset(lit):
    for x in (2.2, 11.8): box(x, 1.2, 0, x + 2, 3, 2.2, BLACK, bev=.6)                                        # wheels
    box(1.4, 1.6, 1.4, 14.6, 6.6, 7.6, FYEL, bev=.8)
    for i in range(4): box(2.8 + i * 1.3, 1.3, 2.8, 3.5 + i * 1.3, 1.6, 6.2, BLACK, shade=False)
    box(9.2, 1.2, 3.2, 13.2, 1.6, 6.4, IRON); box(10, 1.0, 4.4, 10.9, 1.2, 5.4, hx('5ad070') if lit else hx('33403a'), shade=False); box(11.6, 1.0, 4.4, 12.5, 1.2, 5.4, hx('8a2a20'), shade=False)
    rod((14.4, 5, 3), (15.6, 6, .3), .35, BLACK, 6)
def flood_tower(lit):
    def build():                                                     # A: 16 x 40: a light tower - a stout mast, a crossbar, two boxed heads side by side
        genset(lit)
        rod((9, 4.4, 7.4), (9, 4.4, 15), 1.4, STEEL[2], 10); rod((9, 4.4, 15), (9, 4.4, 27), 1.0, STEEL[3], 10)
        box(7.4, 3.2, 14.2, 10.6, 5.6, 15.8, IRON)
        box(2.6, 4.2, 26.4, 13.4, 4.9, 27.4, STEEL[2])
        for cx in (3.6, 11.2): head(cx, 2.6, 27.2, 4.6, 6.4, lit, grid=(2, 2))
    return build
def flood_panel(lit):
    def build():                                                     # B: 16 x 36: one big panel on a yoke and twin posts
        genset(lit)
        for x in (7, 11.6): rod((x, 4.4, 7.4), (x, 4.4, 18), .75, STEEL[2], 8)
        box(6.4, 3.8, 12, 12.2, 4.8, 13.2, STEEL[1])
        box(1.2, 3.6, 17.2, 2.2, 4.8, 23, STEEL[3]); box(1.4, 3.8, 17.2, 13.4, 4.6, 18.2, STEEL[2])                      # the yoke
        head(7.4, 2.4, 18.4, 10.4, 8.4, lit, grid=(4, 2))
    return build
def b_beacon(lit):
    def build():                                                     # 10 x 12: one plate, one bracket, a red dome in two guard hoops
        box(2.0, 3.8, .6, 8.0, 4.6, 7.4, hx('45494d'), bev=.35)                                                # base plate
        for x in (2.9, 7.1): box(x - .3, 3.5, 1.3, x + .3, 3.8, 1.9, RIM, shade=False)
        box(4.2, 1.4, 2.6, 5.8, 3.8, 4.4, IRON)                                                                # bracket
        cyl(5, 1.8, 3.6, 5.6, 2.9, hx('33373a'), 14)
        dome = hx('ff4a32') if lit else hx('74201a')
        cyl(5, 1.8, 5.6, 7.2, 2.4, dome, 14); rock(5, 1.8, 7.2, 2.4, 2.4, 2.0, [dome], rough=.01, sub=1)
        box(2.4, -.8, 5.6, 7.6, -.45, 6.1, CAGE, shade=False); box(4.75, -.8, 6.1, 5.25, -.45, 9.4, CAGE, shade=False)   # the guard
        box(3.4, -.8, 6.6, 4.2, -.5, 8.0, hx('ffd0c0') if lit else hx('a85a52'), shade=False)
    return build
RIB = rgb('5a3a2a', '6a4632')
def fittings(H):
    """What the diggers bolted to the rock: steel ribs along the corridor's north face, a caged lamp where each pool of light falls, one cable stapled from lamp to lamp."""
    north = sorted((x, row) for k, x, row in lamp_spots() if k == 'north')
    def Y(row): return H - row * 16 - 5                                  # 5 px in front of the tile edge: proud of the roughest stone
    for x, row in north:
        cx, y = x * 16 + 8, Y(row)
        box(cx - 3, y + 1.4, 9, cx + 3, y + 6, 12, STEEL[0])                       # the stud it is bolted on, hidden behind the lamp: anything showing above the hood catches the light as a block
        lamp_oval(cx, y - .6, 8.4)
    runs = []                                                             # lamps in one straight stretch of wall share a cable
    for x, row in north:
        if runs and runs[-1][-1][1] == row and x - runs[-1][-1][0] <= 14 and 'D' not in ROCKMAP[row - 1][runs[-1][-1][0]:x]: runs[-1].append((x, row))
        else: runs.append([(x, row)])
    for r in runs:
        row = r[0][1]; y = Y(row) - .4
        xs = [r[0][0] * 16 - 24] + [x * 16 + 8 for x, _ in r] + [r[-1][0] * 16 + 40]
        for i, c_ in enumerate(ROCKMAP[row - 1]):                          # and stops at the bulkhead's side, where it goes into the concrete
            if c_ == 'D':
                if xs[0] < i * 16 + 8 < xs[-1]: xs[-1] = min(xs[-1], (i - 1) * 16 - 2)
                elif 0 < xs[0] - (i * 16 + 8) < 64: xs[0] = (i + 2) * 16 + 2
                elif 0 < (i * 16 + 8) - xs[-1] < 64: xs[-1] = (i - 1) * 16 - 2
        for a_, b_ in zip(xs, xs[1:]):
            n = max(2, int((b_ - a_) // 8))
            pts = [(a_ + (b_ - a_) * t / n, y, JUNCTION - (2.6 + JUNCTION - 13.6) * math.sin(math.pi * t / n)) for t in range(n + 1)]
            for p, q in zip(pts, pts[1:]): rod(p, q, .5, hx('141516'), 5)
        for a_, b_ in zip(r, r[1:]):                                      # a steel rib between each pair of lamps
            cx = (a_[0] + b_[0]) * 8 + 8
            box(cx - 2, y + 1.6, 0, cx + 2, y + 6, 15.6, RIB[0], bev=.4)
            box(cx - .6, y + 1, 0, cx + .6, y + 1.8, 15.6, RIB[1])
            box(cx - 3.4, y + 1.2, 14.6, cx + 3.4, y + 6.4, 16.4, RIB[1], bev=.4)
            box(cx - 3, y + 1.4, 0, cx + 3, y + 6, 1.2, RIB[0], bev=.3)
            for z in (3, 11.5): box(cx - .4, y + .7, z - .4, cx + .4, y + 1.1, z + .4, STEEL[4], shade=False)
    for k, x, row in lamp_spots():                                        # a lamp on a bracket over a side wall
        if k != 'west': continue
        ex, y = x * 16, H - row * 16 - 9
        box(ex - 9, y, 16, ex - 4, y + 4, 19, STEEL[1], bev=.5); rod((ex - 6, y + 2, 19), (ex - 6, y + 2, 23), .7, STEEL[2])
        rod((ex - 6, y + 2, 23), (ex + 2, y + 2, 23), .7, STEEL[2]); lamp_oval(ex + 2, y + 2, 18.4)
        for p, q in (((ex - 6, y + 2, 19), (ex - 14, y + 9, 16)), ((ex - 14, y + 9, 16), (ex - 15, y + 22, 16))): rod(p, q, .45, hx('141516'), 5)
FRONT = 6                                                                           # map px of floor a south wall may cover
def walls():
    global SINK
    from scipy import ndimage
    W, H = MW * 16, MH * 16                                                         # map px; row 0 of these arrays is the NORTH edge
    X, Y = np.meshgrid(np.arange(W) + .5, np.arange(H) + .5)
    tiles = np.array([[c in '#D' for c in l] for l in ROCKMAP], bool).repeat(16, 0).repeat(16, 1)
    solid = (rock_field(X, Y) >= .5) & (ndimage.distance_transform_edt(~tiles) <= LAP)          # never more than LAP px onto an open tile: no way through is pinched
    for j, l in enumerate(ROCKMAP):                                              # a tile with a prop on it keeps the rock off (WorldArt.HoldsProp)
        for i, c in enumerate(l):
            if c == 'P': solid[j * 16: j * 16 + 16, i * 16: i * 16 + 16] = False
    doors = [(i, j) for j, l in enumerate(ROCKMAP) for i, c in enumerate(l) if c == 'D']
    for i, j in doors: solid[j * 16 - 6: j * 16 + 24, (i - 1) * 16 - 4: (i + 2) * 16 + 4] = False       # the bulkhead stands here; the stones line its sides
    deep = ndimage.distance_transform_edt(solid)                                    # how far into the rock from any floor
    edge = ndimage.gaussian_filter(np.random.default_rng(5).random((H, W)), 18); edge = (edge - edge.mean()) / edge.std()
    band = 52 + 4 * edge                                                            # the rock fades into the dark along a wandering line, not a tile edge
    cap = solid & (deep > 3.2) & (deep < band)
    clear(); rnd.seed(77); SINK = {k: [] for k in ('v', 'f', 'col', 'nrm', 'pos')}
    # ---- the top: the SAME stones as the sides (same ramp, size and relief), lying on the mass and sinking into the dark further in
    def mix(c, f): return tuple(v * f + d * (1 - f) for v, d in zip(c, hx('121213')))
    def fade(j, i): return min(1.0, max(0.0, (band[j, i] - deep[j, i]) / 30))
    for j, i in zip(*[a.tolist() for a in np.nonzero(cap)]):                        # the bed under them, so a gap reads as a crevice
        base = len(SINK['v']); y0 = H - 1 - j; z = WH - 6.5
        SINK['v'] += [(i, y0 + z, z), (i + 1, y0 + z, z), (i + 1, y0 + 1 + z, z), (i, y0 + 1 + z, z)]; SINK['f'].append([base, base + 1, base + 2, base + 3])
        c = (*mix(CLIFF[0], fade(j, i)), 1); SINK['col'] += [c] * 4; SINK['nrm'] += [(.5, .5, 1, 1)] * 4; SINK['pos'] += [(z, 0, 0, 1)] * 4
    for gj in range(0, H, 10):
        for gi in range(0, W, 12):
            j = min(H - 1, max(0, gj + rnd.randrange(-3, 4))); i = min(W - 1, max(0, gi + (gj // 10 % 2) * 6 + rnd.randrange(-3, 4)))
            if not solid[j, i] or deep[j, i] < 4 or deep[j, i] > band[j, i] + 3: continue
            f = fade(j, i); w = rnd.uniform(13, 19); z0 = WH - 7 + rnd.uniform(-1, 1)
            chunk(i + .5, H - j - .5, z0, w, rnd.uniform(11, 15), rnd.uniform(4.5, 7.5), [mix(tuple(v * .86 for v in c), f) for c in CLIFF], jit=.2)   # (x .86: the sun lights a top harder than a side)
    # ---- behind the stones: dark, so no gap shows the floor through the wall
    dark = len(SINK['v'])
    for j, i in zip(*[a.tolist() for a in np.nonzero(solid & (deep > 6) & (deep < 9))]):
        box(i, H - 1 - j, 0, i + 1, H - j, WH - 7, hx('232327'), shade=False)
    dark = range(dark, len(SINK['v']))
    # ---- the face and the ragged rim: broken stones of many sizes stood along the curve
    gy, gx = np.gradient(ndimage.gaussian_filter(solid.astype(float), 3))
    beacons = [(x * 16 + 40, row * 16) for k, x, row in lamp_spots() if k == 'north']          # a beacon hangs two tiles along from a wall lamp
    border = solid & (deep <= 1.5)
    order = np.argwhere(border); np.random.default_rng(3).shuffle(order); taken = np.zeros((H, W), bool)
    for j, i in order.tolist():
        if taken[j, i]: continue
        sp = rnd.uniform(4.0, 7.5); r = int(sp)
        yy, xx = np.ogrid[-r:r + 1, -r:r + 1]; disc = xx * xx + yy * yy <= sp * sp
        a0, a1, b0, b1 = max(0, j - r), min(H, j + r + 1), max(0, i - r), min(W, i + r + 1)
        taken[a0:a1, b0:b1] |= disc[a0 - j + r:a1 - j + r, b0 - i + r:b1 - i + r]
        nx, ny = gx[j, i], -gy[j, i]; L = math.hypot(nx, ny) or 1; nx /= L; ny /= L          # into the rock, y north
        x, y = i + .5, H - j - .5
        w = rnd.uniform(7.5, 14); d = rnd.uniform(7.5, 10); hh = rnd.uniform(.62, 1.0) * 13.5   # upright broken slabs, steep sides: a face, not a heap
        chunk(x + nx * 3.6, y + ny * 3.6, 0, w, d, hh, CLIFF, jit=.13, prof=((0, 1.0, 6), (rnd.uniform(.72, .85), .97, 6), (1.0, .72, 4)))
        chunk(x + nx * 5.5 + rnd.uniform(-2.5, 2.5), y + ny * 5.5, 9, w * rnd.uniform(1.1, 1.4), d, 14.8 - 9 - rnd.uniform(0, 1.5), CLIFF)      # the rolled-over edge
        if rnd.random() < .1 and not any(abs(i - bx) < 14 and abs(j - by) < 24 for bx, by in beacons): chunk(x - nx * 1.2, y - ny * 1.2, 0, rnd.uniform(2.5, 4.5), 3, rnd.uniform(1.8, 4), ROCK[1:4])
    # a wall south of a floor is cut down where it would stand over whoever is there (2026-12-29, Unity: it hid two barrels and the player):
    # no stone rises more than FRONT px above the floor edge north of it. Its footprint, and so walking and bullets, stays.
    north = np.zeros((H, W))                                                        # px of rock between a point and the floor north of it
    for j in range(1, H): north[j] = np.where(solid[j], north[j - 1] + 1, 0)
    north[np.logical_and.accumulate(solid, axis=0)] = 1e3                           # nothing but rock to the map's edge: no floor there to hide
    for k in range(1, 9): north[k:] = np.where((north[k:] == 0) & ~solid[k:], north[:-k], north[k:])   # a stone leaning out over a floor keeps its wall's height
    for k, (x, ys, z) in enumerate(SINK['v']):
        gy = ys - z; d = north[min(H - 1, max(0, int(H - gy))), min(W - 1, max(0, int(x)))]
        top = d + FRONT - (5 if k in dark else 0)                                     # (the dark backing stays under the stones it backs)
        if z > top: SINK['v'][k] = (x, gy + top, top); SINK['pos'][k] = (top, 0, 0, 1)
    fittings(H)
    gathered(); SINK = None

    S = 2
    col, n, z, a = render(W, H, S)                                                  # (the rock's far north rows are deep dark: nothing is lost above the map)
    side = 1 - np.clip((n[..., 2] - .15) / .55, 0, 1)                                # 0 on a top, 1 on an upright face (the true normal, before softening)
    col = col * (1 - side * (.52 - .30 * np.clip(z / (WH - 3), 0, 1)))[..., None]    # faces in shade, darkest at the foot: that is what gives the height
    lip = a & (z > 9) & (side < .3) & np.roll((side > .5) | ~a, -3, 0)               # the edge where top turns to side catches the light
    col = np.where(lip[..., None], col * 1.2, col)
    n = n * .55 + np.array((0, 0, .45))
    c, nn = finish(col, n, z, a, seed=4242, ao=False)
    # a soft shadow on the floor at the foot
    sol2 = solid.repeat(S, 0).repeat(S, 1)
    near = ndimage.distance_transform_edt(~sol2)
    shadow = (~a) & (~sol2) & (near < 9)
    c = np.where(shadow[..., None], np.dstack([np.zeros((H * S, W * S, 3)), .42 * np.clip(1 - near / 9, 0, 1)]), c)
    ground_row = np.arange(H * S)[:, None] + np.where(a, z, 0) * S                   # the row of floor under each picture pixel: which tile it belongs to
    owner_y = ((ground_row + 1) // 32).astype(int); owner_x = ((np.arange(W * S)[None, :] + 1) // 32) + np.zeros((H * S, 1), int)
    have = c[..., 3] > 0
    cut = []                                                                        # (tx, ty, picture, normals, lift) per tile, in reading order
    for ty in range(MH):
        r0, r1 = ty * 32 - 57, ty * 32 + 31
        if r1 <= 0: continue
        for tx in range(MW):
            c0, c1 = tx * 32 - 1, tx * 32 + 31
            a0, b0 = max(r0, 0), max(c0, 0); a1, b1 = min(r1, H * S), min(c1, W * S)
            mine = have[a0:a1, b0:b1] & (owner_y[a0:a1, b0:b1] == ty) & (owner_x[a0:a1, b0:b1] == tx)
            if not mine.any() or ROCKMAP[ty][tx] in 'DP' or ty and ROCKMAP[ty - 1][tx] == 'D': continue   # a door draws itself, and no rock in front of it
            pc = np.zeros((88, 32, 4)); pn = np.zeros((88, 32, 4)); pn[...] = (.5, .5, 1, 0)
            pc[a0 - r0:a1 - r0, b0 - c0:b1 - c0] = np.where(mine[..., None], c[a0:a1, b0:b1], 0)
            pn[a0 - r0:a1 - r0, b0 - c0:b1 - c0] = np.where(mine[..., None], nn[a0:a1, b0:b1], pn[a0 - r0:a1 - r0, b0 - c0:b1 - c0])
            assert not (have[:a0, b0:b1] & (owner_y[:a0, b0:b1] == ty) & (owner_x[:a0, b0:b1] == tx)).any(), f'rock slice {tx},{ty} is cut off at the top'
            rows = np.nonzero((mine & a[a0:a1, b0:b1]).any(1))[0]
            low = (int(ground_row[a0:a1, b0:b1][mine & a[a0:a1, b0:b1]].max()) - (ty * 32 - 1)) if len(rows) else 0      # sorted by its southmost rock: a unit south of it stands in front
            lift = -(15 - min(15, max(0, low // 2)))
            cut.append((tx, ty, pc, pn, lift))
    # one picture per RUN of tiles, not per tile: Unity keeps a GPU buffer for every sprite it draws, and 4,300 of them cost ~500 MB (measured 2026-12-29).
    # A run shares one sort line (the lowest lift), so its tiles' lifts stay within 3 px. Each tile keeps its own entry, a window into the run.
    runs = []
    def top(u): return int(np.nonzero(u[2][..., 3].any(1))[0].min())          # first drawn row: a run stores all its rows from the highest tile's
    def spread(v): return max(v) - min(v)
    TOPS = 12                                                                 # (more joins, but the atlas passes 4096)
    for t in cut:
        r = runs[-1] if runs else None
        if r and r[-1][1] == t[1] and r[-1][0] == t[0] - 1 and len(r) < 16 and spread([u[4] for u in r + [t]]) <= 3 and spread([top(u) for u in r + [t]]) <= TOPS: r.append(t)
        else: runs.append([t])
    for r in runs:
        pc = np.concatenate([u[2] for u in r], 1); pn = np.concatenate([u[3] for u in r], 1)
        full = np.nonzero(pc[..., 3].any(1))[0]; t0, t1 = int(full.min()), int(full.max()) + 1     # (empty rows are not stored: most slices are flat top)
        def meta(w, lift): return (w, t1 - t0, 17, 87 - t0, 0, 0, 0, lift, 0, 2)
        head = f'{r[0][0]}_{r[0][1]}'
        if len(r) > 1: ALIAS[len(PACK)] = [(f'w_rock_{u[0]}_{u[1]}', 32 * k, meta(32, u[4])) for k, u in enumerate(r)]
        PACK.append((f'r_rock_{head}' if len(r) > 1 else f'w_rock_{head}', pc[t0:t1], pn[t0:t1], meta(32 * len(r), min(u[4] for u in r))))

# ------------------------------------------------------------ props
def parts(mask, least):
    """Connected pieces of a mask -> [(x0, y0, x1, y1)] picture px, far to near."""
    H, W = mask.shape; seen = ~mask; out = []
    for j in range(H):
        for i in range(W):
            if seen[j, i]: continue
            todo = [(i, j)]; seen[j, i] = True; xs = []; ys = []
            while todo:
                x, y = todo.pop(); xs.append(x); ys.append(y)
                for a, b in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= a < W and 0 <= b < H and not seen[b, a]: seen[b, a] = True; todo.append((a, b))
            if len(xs) >= least: out.append((min(xs), min(ys), max(xs) + 1, max(ys) + 1))
    return sorted(out, key=lambda r: r[3])
def lum(t): return t[..., :3].astype(float) @ (.3, .59, .11)
def dark(t):
    """Today's crevices and cracks: pixels clearly darker than the stone round them, inside the shape."""
    a = t[..., 3] > 127; L = lum(t); p = np.pad(a, 1)
    inside = a & p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]
    return inside & (L < np.median(L[a]) * .68)
def b_rock(mw, mh, ox, oy, bb):
    t = today(f'p_rock_{VAR}'); H, W = t.shape[:2]; S = META[f'p_rock_{VAR}'][11]
    for x0, y0, x1, y1 in parts((t[..., 3] > 127) & ~dark(t), 10):
        w = (x1 - x0 + 2) / S; hi = (y1 - y0 + 2) / S; base = (H - y1 - 1) / S
        d = min(hi * .48, w * .8); chunk((x0 + x1) / 2 / S, base + d / 2, 0, w, d, max(1.2, hi - d * .75), STONE, jit=.13)

def b_block(mw, mh, ox, oy, bb):
    """Precast concrete blocks, two courses laid like bricks, rusty lifting loops; cracked, stained, mossy or painted like today's variant."""
    l, r, b, t = bb; wid = r - l - .4; hi = t - b; base = oy + b; x0 = ox + l + .2
    d = 4.2; hz = hi - d - .9; lo = hz * .5
    def course(z0, z1, cuts, y):
        xs = [x0] + [x0 + wid * c for c in cuts] + [x0 + wid]
        for a, e in zip(xs, xs[1:]):
            box(a + .3, y, z0, e - .3, base + d + .2, z1, rnd.choice(CAST), jit=.14, bev=.75)
            box(a + .6, y + .5, z0 - .2, e - .6, base + d, z1 - .5, CONC[0])                       # the dark joint behind
    for sx in (x0 + wid * .14, x0 + wid * .74): box(sx, base - .5, 0, sx + wid * .12, base + d + .8, 1.5, WOOD[2], jit=.08, bev=.3)      # the sleepers
    course(1.5, lo + .7, (rnd.uniform(.3, .4), rnd.uniform(.66, .74)) if VAR % 3 == 0 else (rnd.uniform(.42, .58),), base + .35)
    course(lo + 1.15, hz + .7, (rnd.uniform(.45, .55),), base + .55)
    for lx in (x0 + wid * .2, x0 + wid * .72):                              # lifting loops
        for px in (lx, lx + 1.6): box(px, base + 1.6, hz - .3, px + .6, base + 2.2, hz + 1.3, RUST[1])
        box(lx, base + 1.6, hz + .9, lx + 2.2, base + 2.2, hz + 1.5, RUST[2])
        heavy = VAR in (5, 15)
        if heavy or VAR in (3, 12) or rnd.random() < .3:
            for k in range(6 if heavy else 2):
                sx = lx + rnd.uniform(-1.4, 2.8) if heavy else lx + rnd.uniform(-.3, 1.8)
                box(sx, base, hz - rnd.uniform(2, 8 if heavy else 5), sx + rnd.choice((.5, 1.0)), base + .5, hz - .6, RUST[rnd.randrange(3)], shade=False)
            if heavy: box(lx - .6, base, hz - 2.2, lx + 2.8, base + .5, hz - .5, RUST[1], jit=.35, shade=False)
    for _ in range(3 if VAR in (3, 10, 11, 14) else 1):                    # cracks
        x = x0 + rnd.uniform(3, wid - 3); z = rnd.choice((lo - .3, hz - .4)); lean = rnd.choice((-.7, .7))
        for k in range(7):
            box(x, base, z - .9, x + .55, base + .5, z, hx('37362f'), shade=False); x += lean + rnd.uniform(-.4, .4); z -= .75
            if z < 1.2: break
    for _ in range(4): rock(x0 + rnd.uniform(0, wid), base + rnd.uniform(-.2, .4), .3, rnd.uniform(.7, 1.5), .9, rnd.uniform(.6, 1.1), CAST, sub=0)   # chips at the foot
    if VAR in (2, 8, 12):                                                   # moss
        for _ in range(9): rock(x0 + rnd.uniform(1, wid - 1), base + rnd.choice((.5, d * .5)), rnd.choice((.4, hz)), rnd.uniform(.8, 2.2), .6, rnd.uniform(.4, .9), MOSS, sub=0)

def paint_block(col, n, a, z):
    """Painted variants: hazard stripes (6) and red-white bands (13) on the face."""
    if VAR not in (6, 13): return col
    yy, xx = np.nonzero(a); H, W = a.shape; X = np.arange(W)[None, :] + np.zeros((H, 1)); Z = z * 2          # picture px
    if VAR == 6: m = ((X + Z) % 14 < 7); tone = np.where(m[..., None], np.array(hx('9c7c40')), np.array(hx('38362f')))
    else: m = (Z % 12 < 6); tone = np.where(m[..., None], np.array(hx('8a4a46')), np.array(hx('a5a092')))
    on = a & (n[..., 1] < -.6) & (z > 1.5) & (noise(H, W, 2, VAR) < .86)
    return np.where(on[..., None], tone * (col.mean(-1, keepdims=True) / .5), col)

def b_pillar(mw, mh, ox, oy, bb):
    """A roof support ('+' in the plan): a broken concrete column on its footing - fractured top, chunks knocked out of the shaft, bent rebar, its own debris. 16 variants differ."""
    base = oy + 1; cx, cy = ox, base + 4.4
    top = max(9.0, min(mh - oy - 13, 17 + rnd.uniform(0, 7)))                       # short variants have short canvases
    R = 5.6; N = 12; turn = rnd.uniform(0, 1); slant = rnd.uniform(3.0, 5.0); high = rnd.uniform(2.0, 4.4)   # the break slopes down toward the front
    bites = [(rnd.uniform(3.6, 5.8), rnd.uniform(.3, .75) * top, rnd.uniform(.9, 1.3), rnd.uniform(3.0, 4.6)) for _ in range(1)]   # angle, height, width, depth: on the faces you see
    CORE = [hx('625f53'), hx('737062'), hx('36342d')]; SKINC = [CAST[1], CAST[1], CAST[0], CAST[2]]
    def sided(c, n): k = 1 + .22 * max(0.0, -n.x) - .34 * max(0.0, n.x); return tuple(min(1, v * k) for v in c)   # lit from the left, dark on the right
    def off(a, b): return abs((a - b + math.pi) % math.tau - math.pi)
    bm = bmesh.new(); levels = [2.4] + [2.4 + (top - 2.4) * k / 6 for k in range(1, 6)]; rings = []
    hurt = set()
    for li, z in enumerate(levels + [None]):
        ring = []
        for i in range(N):
            an = (i + turn) / N * math.tau
            zz = z if z is not None else top + math.cos(an - high) * slant * .5 + rnd.uniform(-1.6, 1.6)
            r = R * rnd.uniform(.98, 1.02)
            for ba, bz, bw, bd in bites:
                if off(an, ba) < bw and abs(zz - bz) < bd: r *= rnd.uniform(.4, .5)
            v = bm.verts.new((cx + math.cos(an) * r, cy + math.sin(an) * r * .8, zz)); ring.append(v)
            if r < R * .75: hurt.add(v.index if v.index >= 0 else len(bm.verts) - 1)
        rings.append(ring)
    bm.verts.index_update()
    for lo, hi in zip(rings, rings[1:]):
        for i in range(N):
            j = (i + 1) % N; bm.faces.new((lo[i], lo[j], hi[j], hi[i]))
    mid = bm.verts.new((cx + rnd.uniform(-1, 1), cy, top - rnd.uniform(.5, 2)))
    for i in range(N): bm.faces.new((rings[-1][i], rings[-1][(i + 1) % N], mid))
    bm.verts.index_update(); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    def paint(f):
        m = f.calc_center_median() if hasattr(f, 'calc_center_median') else f.center
        d = math.hypot(m.x - cx, (m.y - cy) / .8)
        if m.z > top - 3 and f.normal.z > .45: return sided(rnd.choice([CAST[2], CORE[1], CORE[0], CAST[0]]), f.normal)   # the broken surface: lumps of stone in the mix
        if d < R * .8: return sided(rnd.choice(CORE), f.normal)                                                      # where a chunk came out
        return sided(rnd.choice(SKINC) if rnd.random() < .06 else CAST[1], f.normal)
    emit(bm, paint)
    for _ in range(6):                                                              # stones standing proud of the break
        an = rnd.uniform(0, math.tau); r = rnd.uniform(0, R * .7)
        rock(cx + math.cos(an) * r, cy + math.sin(an) * r * .8, top - 1.2 + math.cos(an - high) * slant * r / R * .5, rnd.uniform(.9, 1.7), 1.1, rnd.uniform(.8, 1.6), [CAST[2], CAST[0], CORE[1]], sub=0)
    for k in range(3):                                                              # bent rebar out of the break
        an = high + (k - 1) * 1.5 + rnd.uniform(-.4, .4); r = R * .6
        p0 = (cx + math.cos(an) * r, cy + math.sin(an) * r * .8, top - 1); h = rnd.uniform(3.4, 6)
        dx = math.cos(an) * rnd.uniform(.8, 1.3); dz = min(mh - oy - 7.5 - p0[2], h)
        pts = [p0, (p0[0] + dx * .25, p0[1], p0[2] + dz * .55), (p0[0] + dx, p0[1] - .4, p0[2] + dz * .9), (p0[0] + dx * 2.3, p0[1] - rnd.uniform(.6, 1.4), p0[2] + dz * rnd.uniform(.65, 1.0))]
        for q0, q1 in zip(pts, pts[1:]): rod(q0, q1, .5, RUST[1], 6)
    ba, bz, bw, bd = bites[0]                                                       # a bar laid bare in the first wound, bowed out
    x, y = cx + math.cos(ba) * R * .7, cy + math.sin(ba) * R * .7 * .8 - .2
    bow = [(x, y, bz - bd - .6), (x + .2, y - .9, bz - bd * .4), (x + .5, y - 1.2, bz + bd * .2), (x, y - .2, bz + bd + .4)]
    for q0, q1 in zip(bow, bow[1:]): rod(q0, q1, .5, RUST[2], 5)
    a_ = rnd.uniform(-2.3, -.9); z = top - rnd.uniform(3, 5)                        # a crack running down from the break
    for k in range(7):
        a2 = a_ + rnd.uniform(-.16, .16); z2 = z - rnd.uniform(.9, 1.5)
        if z2 < 3: break
        rod((cx + math.cos(a_) * (R + .02), cy + math.sin(a_) * (R + .02) * .8, z), (cx + math.cos(a2) * (R + .02), cy + math.sin(a2) * (R + .02) * .8, z2), .17, CORE[2], 4)
        a_, z = a2, z2
    # ---- the footing, a corner broken off, and what fell from above
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(13, 8, 2.8), verts=bm.verts)
    n = Vector((rnd.choice((-1, 1)), -1, .6)).normalized()
    g = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=n * 4.6, plane_no=n, clear_outer=True)
    edges = [e for e in g['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
    if edges: bmesh.ops.contextual_create(bm, geom=edges)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(cx, cy, 1.4)); emit(bm, lambda f: sided(CAST[0], f.normal))
    side = rnd.choice((-1, 1))
    chunk(cx + side * rnd.uniform(4.5, 6), base - .6, 0, rnd.uniform(3.6, 5.4), 3.4, rnd.uniform(2.6, 4.4), [CAST[1], CORE[1]])
    for _ in range(5): rock(cx + rnd.uniform(-7, 7), base - rnd.uniform(-.4, 1.4), .4, rnd.uniform(.6, 1.3), .9, rnd.uniform(.5, 1), CAST[:2] + CORE[:1], sub=0)

def trace(name, col, n, a):
    """Cracks and crevices put where today's picture has them (same canvas, same pivot)."""
    t = today(name)
    return np.where((dark(t) & a)[..., None], col * .58, col), n, a

def b_crate(mw, mh, ox, oy, bb):
    l, r, b, t = bb; x0, x1, base = ox + l + .3, ox + r - .3, oy + b; hi = t - b; d = hi * .3; hz = hi - d - .3
    box(x0 + .5, base + .9, 0, x1 - .5, base + d - .5, hz - .6, WOOD[0])
    n = 3
    for i in range(n): box(x0 + .5, base + .45, i * hz / n + .5, x1 - .5, base + 1, (i + 1) * hz / n - .4, WOOD[2:], jit=.05, bev=.2)
    for x in (x0, x1 - 2): box(x, base + .2, 0, x + 2, base + d, hz, WOOD[3], jit=.05, bev=.35)
    box(x0, base + .2, 0, x1, base + 1.1, 1.7, WOOD[3], bev=.3); box(x0, base + .2, hz - 1.7, x1, base + 1.1, hz, WOOD[4], bev=.3)
    ang = math.atan2(hz - 3.4, x1 - x0 - 4); L = math.hypot(hz - 3.4, x1 - x0 - 4)
    box((x0 + x1) / 2 - L / 2, base + .15, hz / 2 - .8, (x0 + x1) / 2 + L / 2, base + .5, hz / 2 + .8, WOOD[4], tilt=-ang)
    w = (x1 - x0) / 4
    for i in range(4): box(x0 + i * w + .15, base + .2, hz - .5, x0 + (i + 1) * w - .15, base + d, hz + rnd.uniform(.1, .4), WOOD[2:], jit=.08, bev=.2)
    for x in (x0 + 1, x1 - 1):
        for z in (.9, hz - .9): box(x - .4, base, z - .4, x + .4, base + .3, z + .4, STEEL[3])

def b_barrel(mw, mh, ox, oy, bb):
    l, r, b, t = bb; cx = ox + (l + r) / 2; R = (r - l) / 2 - .25; base = oy + b; hi = t - b; ry = R * .55; hz = hi - 2 * ry
    cy = base + ry + .2
    px = today(f'p_rustbarrel_{VAR}'); o = px[px[..., 3] > 127][:, :3] / 255
    lum = o.sum(1); ramp = [tuple(o[np.argsort(lum)[int(len(o) * q)]]) for q in (.3, .55, .75)]      # today's paint colour for this drum
    cyl(cx, cy, 0, hz, R, lambda p: ramp[1] if rnd.random() < .7 else rnd.choice(RUST[1:]), 20, ry=ry)
    for z in (.3, hz * .33, hz * .66, hz - 1.1): cyl(cx, cy, z, z + .9, R + .35, ramp[2], 20, ry=ry + .3)
    cyl(cx, cy, hz - .1, hz + .15, R - .8, ramp[0], 20, ry=ry - .5); cyl(cx + R * .4, cy - ry * .2, hz, hz + .7, 1.1, STEEL[1], 8)

def b_footlocker(opened):
    def build(mw, mh, ox, oy, bb):
        base = oy - META['p_stash_footlocker_0'][5] * 0 + bb[2]; x0, x1 = ox + bb[0] + .3, ox + bb[1] - .3
        closed = today('p_stash_footlocker_0')[..., 3] > 127; ys, _ = np.nonzero(closed); hi = (ys.max() + 1 - ys.min()) / 2
        d = hi * .45; hz = hi - d - .3
        box(x0, base + .2, 0, x1, base + d, hz, OLIVE[2], bev=.5)
        for x in (x0 + 2, x1 - 3): box(x, base, hz * .35, x + 1.1, base + .4, hz, STEEL[3])
        box((x0 + x1) / 2 - 1.6, base, hz * .3, (x0 + x1) / 2 + 1.6, base + .3, hz * .55, CONC[4])
        for x in (x0, x1 - 1.2): box(x, base + .05, 0, x + 1.2, base + d + .1, hz + .1, STEEL[1], bev=.2)
        if not opened:
            box(x0, base + .2, hz, x1, base + d, hz + .9, OLIVE[3], bev=.45)
            box(x0, base, hz - .25, x1, base + d, hz + .1, STEEL[0])
        else:
            box(x0 + 1.2, base + 1.2, hz - .1, x1 - 1.2, base + d - .8, hz + .15, STEEL[0], shade=False)
            for i in range(4): box(x0 + 2 + i * 3, base + 2, hz, x0 + 4 + i * 3, base + d - 1.5, hz + .7, rnd.choice((CONC[4], STEEL[3], OLIVE[1], RUST[2])), bev=.2)
            box(x0, base + d, hz, x1, base + d + 1, hz + d * .8, OLIVE[2], bev=.3)
            box(x0 + 1.5, base + d - .15, hz + 1.2, x1 - 1.5, base + d + .1, hz + d * .65, OLIVE[0])
    return build

def b_rubble(mw, mh, ox, oy, bb):
    l, r, b, t = bb; base = oy + b
    for _ in range(14):
        rock(ox + rnd.uniform(l + 1, r - 1), base + rnd.uniform(.5, max(1.5, t - b - 2)), .5, rnd.uniform(.8, 2.4), rnd.uniform(.7, 1.8), rnd.uniform(.6, 1.8), CONC[1:4] + ROCK[2:4], sub=0)
    for _ in range(2): x = ox + rnd.uniform(l + 2, r - 2); box(x, base + rnd.uniform(.5, 3), .8, x + 5, base + rnd.uniform(.5, 3) + .6, 1.4, RUST[2], rot=rnd.uniform(-.8, .8))

def rod(a, b, r, col, seg=8):
    a, b = Vector(a), Vector(b); d = b - a; bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=d.length)
    bmesh.ops.rotate(bm, verts=bm.verts, matrix=Vector((0, 0, 1)).rotation_difference(d).to_matrix())
    bmesh.ops.translate(bm, verts=bm.verts, vec=(a + b) / 2); return emit(bm, col)
# ------------------------------------------------------------ the lab's bulkhead: a concrete collar three tiles wide cast between the two rock faces, a steel frame, the door recessed in it
CAST2 = rgb('585a55', '5e605a', '535550')
def door(kind):
    """Canvas 56 x 48 map px, 2 px a map px; the ground line at the bottom, the door's tile centred. All three faces share one seed: only what differs between closed and open may move."""
    global PROP
    name = 'w_wall_10_' + kind; clear(); rnd.seed(11); PROP = True
    X, yf = 28, 2                                                     # the door's centre; the collar's front
    for x0, x1 in ((4, 20), (36, 52)):                                # jambs: each covers one wall tile
        for z0, z1 in ((0, 8), (8.3, 16), (16.3, 24)):                # poured in three lifts
            box(x0, yf, z0, x1, yf + 12, z1, rnd.choice(CAST2), jit=.08, bev=.45)
        box(x0 + .5, yf + .6, 0, x1 - .5, yf + 11, 24, hx('44463f'))
        for z in (4, 12, 20):
            for px_ in (x0 + 3.5, x1 - 3.5): box(px_ - .4, yf - .2, z - .4, px_ + .4, yf + .1, z + .4, hx('3a3b37'), shade=False)     # form-tie holes
    box(4, yf - .8, 24, 52, yf + 7, 31, CAST2[1], bev=1.4)                                                                       # the header beam
    box(4.6, yf, 23.6, 51.4, yf + 11, 24.4, hx('34352f'), shade=False)
    for i in range(16): box(20 + i, yf - 1.1, 24.4, 21 + i, yf - .8, 26, hx('c89a28') if i % 4 < 2 else hx('26251f'), shade=False)   # hazard band over the opening
    for x0 in (19.2, 35.2): box(x0, yf - .6, 0, x0 + 1.6, yf + 5, 23.6, STEEL[2], bev=.25)                                          # steel frame
    box(19.2, yf - .6, 22.2, 36.8, yf + 5, 23.8, STEEL[3], bev=.25)
    for z in (2, 7, 12, 17, 21):
        for px_ in (20, 36): box(px_ - .3, yf - 1, z - .3, px_ + .3, yf - .6, z + .3, STEEL[4], shade=False)
    box(19.2, yf - 2, 0, 36.8, yf + 5, .8, STEEL[3], bev=.2)                                                                       # threshold plate
    for i in range(6): box(21.5 + i * 2.4, yf - 1.5, .8, 22.5 + i * 2.4, yf + 3, 1.0, STEEL[1])
    if kind == 'dooropen':
        box(20.8, yf + 9, .8, 35.2, yf + 10, 22.2, hx('0c0d0e'), shade=False)                                                       # the dark of the lab's stair
        box(20.8, yf + 3, .8, 35.2, yf + 9, 1.4, hx('2a2c2d'))
        for i in range(3): box(22, yf + 4 + i * 1.6, 1.4, 34, yf + 4.6 + i * 1.6, 1.8, STEEL[1])
    else:
        box(20.8, yf + 2.4, .8, 35.2, yf + 4, 22.2, STEEL[2])
        for z0, z1 in ((2, 8), (10, 14), (16, 21)): box(22, yf + 2, z0, 34, yf + 2.5, z1, STEEL[1], bev=.3)
        box(27.6, yf + 1.7, .8, 28.4, yf + 2.2, 22.2, STEEL[0])
        box(23.5, yf + 1.4, 16.8, 27, yf + 2, 19.6, hx('15191c'), shade=False); box(23.9, yf + 1.3, 18.4, 26.6, yf + 1.5, 19.2, hx('37505c'), shade=False)     # a small window
        for x0 in (23, 31.6): box(x0, yf + .9, 9.5, x0 + 1.4, yf + 2, 14.5, STEEL[4], bev=.3)                                      # handles
    lit = hx('4ae070') if kind != 'badgedoor' else hx('4aa8ff')
    box(41.4, yf - .9, 3.6, 46.6, yf + .2, 11.8, hx('8a9094'), bev=.4); box(42.2, yf - 1.3, 4.8, 45.8, yf - .9, 10, hx('2b3033'))   # the card reader on the right jamb
    box(43.6, yf - 1.6, 5.6, 44.4, yf - 1.3, 9, hx('08090a'), shade=False); box(42.8, yf - 1.6, 10.4, 45.2, yf - 1.3, 11.3, lit, shade=False)
    box(41.6, yf - .8, 17, 46.4, yf + .2, 20.4, STEEL[0], bev=.4); box(42.4, yf - 1.3, 17.8, 45.6, yf - .8, 19.6, lit, bev=.5, shade=False)    # locked / open lamp
    for x_ in (7, 13, 43, 49): rod((x_, yf + 4, 30.5), (x_, yf + 4, 33.5), .8, STEEL[1], 6)                                       # anchor bolts
    lamp_oval(X, yf - 1.4, 26)                                                                                                  # the lamp over the door
    conduit = hx('1d1f21')
    for p, q in (((X + 2.6, yf - 1.1, 28.5), (48.5, yf - 1.1, 28.5)), ((48.5, yf - 1.1, 28.5), (48.5, yf - 1.1, 8)), ((48.5, yf - 1.1, 8), (46.6, yf - 1.1, 8))): rod(p, q, .45, conduit, 6)
    col, n, z, a = render(56, 48, 2); PROP = False
    c, nn = finish(col, n, z, a, seed=311, rim=.55, grain=2)
    PACK.append((name, c, nn, (112, 96, 57, 95, 0, 0, 0, 0, 0, 2)))

# ------------------------------------------------------------ floor marks: today's footprint, given shape (1 px a map px: the ground is painted at that)
def shaped(name):
    """Blood, oil, scratches, cracks, scraps: a height field over the mark's own pixels, so a lamp rakes across it. Bones: real little bones along the drawn ones."""
    t = today(name); h, w = t.shape[:2]; a = t[..., 3] > 0; L = lum(t); kind = name.split('_')[1]
    clear(); rnd.seed(zlib.crc32(name.encode()))
    if kind in ('bones', 'oldbones'):
        bone = a & (L > 60)
        for j, i in zip(*np.nonzero(bone)):
            c = tuple(t[j, i, :3] / 255); n = bone[max(0, j - 1):j + 2, max(0, i - 1):i + 2].sum()       # an end of a bone has few neighbours: a knob
            r = 1.05 if n <= 2 else .74
            rock(i + .5, h - j - .5, .6, r, r, r, [c], rough=.06, sub=1)
        col, nr, z, got = render(w, h, 1)
        shadow = a & ~got
        col = np.where(shadow[..., None], t[..., :3] / 255.0, col); nr = np.where(shadow[..., None], np.array((0., 0., 1.)), nr)
        al = np.where(got, 1.0, np.where(shadow, t[..., 3] / 255.0, 0))
    else:
        from scipy import ndimage
        d = ndimage.distance_transform_edt(np.pad(a, 1))[1:-1, 1:-1]
        if kind in ('clawmarks', 'crack'): height = np.where(a, np.where(L < 45, -1.3, 1.0), 0.0)        # a trench, its thrown-up lip
        else: height = np.where(a, np.minimum(d, 3.0) * (.9 if kind in ('blood', 'bloodtrail', 'pebbles', 'litter') else .25), 0.0)
        hp = np.pad(height, 1, mode='edge'); corner = (hp[:-1, :-1] + hp[1:, :-1] + hp[:-1, 1:] + hp[1:, 1:]) / 4
        bm = bmesh.new(); tone = []
        for j, i in zip(*np.nonzero(a)):
            v = [bm.verts.new((i + x, h - j - 1 + y, corner[j + 1 - y, i + x])) for x, y in ((0, 0), (1, 0), (1, 1), (0, 1))]
            bm.faces.new(v); tone.append(tuple(t[j, i, :3] / 255))
        bm.normal_update(); me = bpy.data.meshes.new('m'); bm.to_mesh(me); bm.free()
        A = {k: me.attributes.new(k, 'FLOAT_COLOR', 'CORNER') for k in ('col', 'nrm', 'pos')}
        for p_, c in zip(me.polygons, tone):
            n = np.array(p_.normal); k = 1 + .35 * float(n @ SUN - SUN[2])                                # flat paint stays its own colour; a slope lights or shades
            if kind in ('blood', 'bloodtrail') and float(n @ SUN) > .9: k += .25                           # wet: a small gleam on the side of the lamp
            for li in p_.loop_indices: A['col'].data[li].color = (*[min(1, v * k) for v in c], 1); A['nrm'].data[li].color = (*(n * .5 + .5), 1); A['pos'].data[li].color = (0, 0, 0, 1)
        scene.collection.objects.link(bpy.data.objects.new('m', me))
        col, nr, z, got = render(w, h, 1)
        al = np.where(a, t[..., 3] / 255.0, 0)
        nr = np.where(got[..., None], nr, np.array((0., 0., 1.)))
        col = np.where(got[..., None], col, t[..., :3] / 255.0)
    c = np.dstack([np.clip(col, 0, 1), al]); n = normals_png(nr, al > 0)
    PACK.append((name, c, n, tuple(META[name][2:])))

# ------------------------------------------------------------ lamps: the game draws these itself (not from the atlas), so each gets its own file
def own(name, build, w, h, s=2):
    global PROP
    clear(); rnd.seed(zlib.crc32(name.encode())); PROP = True; build()
    col, n, z, a = render(w, h, s); PROP = False
    c, _ = finish(col, n, z, a, seed=7, grime=.6, ao=False, rim=.45, grain=s)
    Image.fromarray((c * 255 + .5).astype(np.uint8), 'RGBA').save(f'{OUT}/Props/blender_{name}.bytes', 'PNG')
YELLOW = hx('d9ad1c'); BLACK = hx('232326')
# ------------------------------------------------------------ floors: 128 x 128 map px, wraps both ways, 1 px a map px (the ground is painted at that)
G = 128
def tile(n):
    global G
    G = n
def wrap(f, x, y, r):
    for dx in (-G, 0, G):
        for dy in (-G, 0, G):
            if -r < x + dx < G + r and -r < y + dy < G + r: f(x + dx, y + dy)
def ground(name, build):
    clear(); rnd.seed(zlib.crc32(name.encode())); build()
    for o in [o for o in scene.collection.objects if o.type == 'MESH']:  # floors are seen flat: undo the shear (their few px of height would break the wrap)
        for v in o.data.vertices: v.co.y -= v.co.z
    col, n, z, a = render(G, G, 1)
    c, nn = finish(col, n, z, a, seed=zlib.crc32(name.encode()) % 999, outline=False, grime=.8, ao=False, blots=False)     # no 3 px blots on a floor: flat ground shows them as squares
    PACK.append((name, c, nn, (G, G, 0, 0, 0, 0, 0, 0, 0, 1)))
DIRT = rgb('2a2622', '302b26', '37312a', '3f382f')
def g_cave():
    box(-20, -20, -4, G + 20, G + 20, 0, DIRT[1])
    def stone(rx, rz, cols, sub=0):
        def f(x, y):
            keep = rnd.getstate(); rnd.seed(int(x % G * 977 + y % G * 131))
            rock(x, y, rz * .2, rx * rnd.uniform(.8, 1.3), rx * rnd.uniform(.6, 1), rz, cols, rough=.3, sub=sub)
            rnd.setstate(keep)
        return f
    for _ in range(G * G // 130): x, y = rnd.uniform(0, G), rnd.uniform(0, G); wrap(stone(rnd.uniform(.6, 1.5), .8, DIRT[1:] + rgb('4a4339')), x, y, 3)
    for _ in range(G * G // 1400): x, y = rnd.uniform(0, G), rnd.uniform(0, G); wrap(stone(rnd.uniform(1.6, 2.8), 1.5, rgb('45413a', '4e4942', '3b3732')), x, y, 6)
def g_concrete():
    box(-20, -20, -6, G + 20, G + 20, -1, hx('34332f'))
    S = 32; tones = rgb('575955', '5c5d59', '60625c', '54554f')
    for j in range(4):
        off = (0, 14, 6, 22)[j]
        for i in range(4):
            tone = rnd.choice(tones); broken = rnd.random() < .12
            def slab(x, y):
                keep = rnd.getstate(); rnd.seed(i * 31 + j)
                box(x + .5, y + .5, -2, x + S - .5, y + S - .5, rnd.uniform(-.1, .2), tone, bev=.7)
                if broken:                                              # cracked across, a few chips
                    cxx, cyy = x + rnd.uniform(8, S - 8), y
                    while cyy < y + S: box(cxx, cyy, .2, cxx + 1.1, cyy + 1.6, .35, hx('35342f'), shade=False); cxx += rnd.uniform(-1.2, 1.2); cyy += 1.3
                    for k in range(5): rock(cxx + rnd.uniform(-7, 7), y + rnd.uniform(3, S - 3), .1, rnd.uniform(.7, 1.6), 1.1, .8, [tone], sub=0)
                rnd.setstate(keep)
            wrap(slab, i * S + off, j * S, S)
    for _ in range(14):
        x, y = rnd.uniform(0, G), rnd.uniform(0, G)
        for k in range(rnd.randrange(8, 20)):
            wrap(lambda a, b: box(a, b, .15, a + 1.1, b + .8, .3, hx('2f2e2a'), shade=False), x, y, 2); x += rnd.uniform(.3, 1.1); y += rnd.uniform(-.9, .9)
    for _ in range(120):
        x, y = rnd.uniform(0, G), rnd.uniform(0, G); r = rnd.uniform(.4, 1.3); c = rnd.choice(tones)
        wrap(lambda a, b: box(a, b, 0, a + r, b + r, r * .7, c, bev=r * .25), x, y, 3)

# ------------------------------------------------------------ build it all
walls()
def family(prefix, build):
    global VAR
    for n in sorted(k for k in META if k.startswith(prefix) and k[len(prefix):].isdigit()):
        VAR = int(n[len(prefix):]); sprite(n, build, 2)
family('p_rock_', b_rock); family('p_block_', b_block); family('p_pillar_', b_pillar); family('p_crate_', b_crate)
family('p_rustbarrel_', b_barrel); family('p_rubble_', b_rubble)
sprite('p_stash_footlocker_0', b_footlocker(False), 2); sprite('p_stash_footlocker_open_0', b_footlocker(True), 2)
for k in ('badgedoor', 'badgedoor_on', 'dooropen'): door(k)
for n in sorted(k for k in META if k.startswith('d_') and k.split('_')[1] in ('blood', 'bloodtrail', 'oldblood', 'clawmarks', 'bones', 'oldbones', 'crack', 'litter', 'oil', 'pebbles')): shaped(n)
own('worklight_off', flood_tower(False), 16, 40); own('worklight_on', flood_tower(True), 16, 40)     # two floodlights, mixed down the corridor (Beacon.LampVariant)
own('worklightb_off', flood_panel(False), 16, 36); own('worklightb_on', flood_panel(True), 16, 36)
own('walllamp_red', lambda: lamp_oval(5, 2.6, 1.5, False), 10, 16); own('beacon_off', b_beacon(False), 10, 12); own('beacon_on', b_beacon(True), 10, 12)
tile(256); ground('g_cavefloor_pl', g_cave); tile(128); ground('g_concrete_pl', g_concrete)

# pack: shelves, 1024 wide; meta lines as ArtSource/world/pack.py writes them
order = sorted(range(len(PACK)), key=lambda i: -PACK[i][1].shape[0])
x = y = rowh = 0; pos = {}
AW = 2048
for i in order:
    h, w = PACK[i][1].shape[:2]
    if x + w > AW: x = 0; y += rowh + 1; rowh = 0
    pos[i] = (x, y); x += w + 1; rowh = max(rowh, h)
AH = (y + rowh + 3) // 4 * 4                                       # as tall as it needs: a power of two wasted 8 MB a texture
assert AH <= 4096, AH
col = np.zeros((AH, AW, 4), np.float32); nrm = np.zeros((AH, AW, 4), np.float32); nrm[..., :] = (.5, .5, 1, 0)
lines = []
for i, (name, c, n, m) in enumerate(PACK):
    x, y = pos[i]; h, w = c.shape[:2]
    col[y:y + h, x:x + w] = c; nrm[y:y + h, x:x + w] = n
    for nm, dx, meta_ in [(name, 0, m)] + ALIAS.get(i, []):
        lines.append(' '.join(map(str, (nm, x + dx, y, *meta_))))
nrm[..., 3] = 1
Image.fromarray((col * 255 + .5).astype(np.uint8)).save(f'{OUT}/skin_blender.bytes', 'PNG')
Image.fromarray((nrm * 255 + .5).astype(np.uint8)).save(f'{OUT}/skin_blender_n.bytes', 'PNG')
open(f'{OUT}/skin_blender_meta.txt', 'w').write('\n'.join(lines) + '\n')
print('skin', len(PACK), 'sprites', AW, AH)
