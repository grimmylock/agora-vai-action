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

def today(n):
    x, y, w, h = META[n][:4]; return np.array(atlas.crop((x, y, x + w, y + h)))
def hx(s): return tuple(int(s[i:i + 2], 16) / 255 for i in (0, 2, 4))
def rgb(*h): return [hx(c) for c in h]
ROCK = rgb('33343a', '43454b', '55575c', '68696b', '7c7c7a')
CAP = rgb('45484a', '505354', '5b5d5c', '676864')
CONC = rgb('5c5d57', '6c6d65', '7c7c72', '8b8a7e', '9a9789')
RUST = rgb('4a2a1e', '6b3a24', '8a4d2a', '9c6236')
WOOD = rgb('342a22', '473a2e', '594a3a', '6a5946', '796651')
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
    A = {k: me.attributes.new(k, 'FLOAT_COLOR', 'CORNER') for k in ('col', 'nrm', 'pos')}
    for p in me.polygons:
        n = np.array(p.normal); c = col(p) if callable(col) else col
        if isinstance(c, list): c = rnd.choice(c)
        k = max(.46, .66 + .45 * float(n @ SUN)) if shade else 1.0      # from the front left: faces read, right sides go dark
        for li in p.loop_indices:
            z = me.vertices[me.loops[li].vertex_index].co.z
            A['col'].data[li].color = (*[min(1, v * k) for v in c], 1); A['nrm'].data[li].color = (*(n * .5 + .5), 1); A['pos'].data[li].color = (z, 0, 0, 1)
    for v in me.vertices: v.co.y += v.co.z
    o = bpy.data.objects.new('m', me); scene.collection.objects.link(o); return o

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
def cyl(x, y, z0, z1, r, col, seg=18, ry=None):
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=z1 - z0)
    if ry: bmesh.ops.scale(bm, vec=(1, ry / r, 1), verts=bm.verts)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(x, y, (z0 + z1) / 2)); return emit(bm, col)

def render(w, h, s):
    """Canvas w x h map px at s px a map px, origin bottom left. -> (colour, normal, height, alpha) arrays, top row first."""
    pw, ph = w * s, h * s
    cam.ortho_scale = max(w, h); co.location = (w / 2, h / 2, 3000)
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
def normals_png(n, a):
    n = n * .6 + np.array((0, 0, .4)); n[..., 2] = np.maximum(n[..., 2], .55); n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6   # softened: a face turned from the lamp dims, it must not go black
    n[~a] = (0, 0, 1)
    return np.dstack([n * .5 + .5, a.astype(float)])
def finish(col, n, z, a, seed, outline=True, grime=1.0, ao=True, rim=.5):
    h, w = a.shape
    col = col * np.where(noise(h, w, 3, seed) > .74, 1 - .15 * grime, 1.0)[..., None] * np.where(noise(h, w, 1, seed + 1) > .88, 1 - .13 * grime, 1.0)[..., None]
    col = col * np.where(noise(h, w, 1, seed + 2) > .965, 1 + .2 * grime, 1.0)[..., None]
    if ao: col = col * (.72 + .28 * np.clip(z / 7, 0, 1))[..., None]                    # darker at the foot
    if outline:                                                                       # a darker shade of its own colour round the shape (Yan's pick for the 3D guns)
        p = np.pad(a, 1, constant_values=True)
        edge = a & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:])
        col = np.where(edge[..., None], col * rim, col)
    return (np.dstack([np.clip(col, 0, 1), a.astype(float)]), normals_png(n, a))

def sprite(name, build, s, seed=None):
    """Models `name` on today's canvas: build(map_w, map_h, pivot_x, ground_y, today's drawn box in map px from the pivot)."""
    x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]
    t = today(name)[..., 3] > 127; ys, xs = np.nonzero(t)
    mw, mh = w / sc, h / sc; ox, oy = (pvx + .5) / sc, (h - pvy - 1) / sc
    bb = (xs.min() / sc - ox, (xs.max() + 1) / sc - ox, (h - ys.max() - 1) / sc - oy, (h - ys.min()) / sc - oy)   # left, right, bottom, top
    clear(); rnd.seed(seed if seed is not None else zlib.crc32(name.encode()))
    build(mw, mh, ox, oy, bb)
    col, nr, z, a = render(int(mw), int(mh), s)
    if build is b_block: col = paint_block(col, nr, a, z)
    c, n = finish(col, nr, z, a, seed=zlib.crc32(name.encode()) % 9999, rim=.32 if build is b_block else .5)
    W, H = int(mw) * s, int(mh) * s
    if s == sc: meta = (W, H, pvx, pvy, shw, shh, shdx, shdy, tall, s)
    else: meta = (W, H, pvx * s + 1, pvy * s + 1, shw, shh, shdx, shdy, tall, s)
    PACK.append((name, c, n, meta))
PACK = []

# ------------------------------------------------------------ cave walls (w_cliff_<mask>_<variant>): mask bit set = the wall goes on that way (N1 E2 S4 W8)
WH = 16
def cliff(mask, v):
    name = f'w_cliff_{mask}_{v}'
    def build(mw, mh, ox, oy, bb):
        N, E, S, W = (mask & 1, mask & 2, mask & 4, mask & 8)
        inset = [0 if W else 2.5, 16 - (0 if E else 2.5), 1.5 if not S else 0, 16 - (0 if N else 3)]
        x0, x1, y0, y1 = inset
        # solid core under the rocks, so no ground shows through
        box(x0 + (1 if not W else -1), y0 + (5 if not S else 0), 0, x1 - (1 if not E else -1), y1 - (1.5 if not N else -1), WH - 3, ROCK[0])
        def at(x, y, z, rx, ry, rz, cols, key=None):
            keep = rnd.getstate()
            if key is not None: rnd.seed(zlib.crc32(key.encode()))     # stones on a joined edge are the same in every tile: neighbours meet
            rock(x, y, z, rx * rnd.uniform(.85, 1.2), ry * rnd.uniform(.85, 1.15), rz * rnd.uniform(.85, 1.15), cols, rough=.32, sub=0)
            if key is not None: rnd.setstate(keep)
        cy0 = y0 + (4.5 if not S else -1)
        box(x0 + (2 if not W else -1), cy0, WH - 3, x1 - (2 if not E else -1), y1 - (2 if not N else -1), WH - .5, CAP[1])     # the cap
        for _ in range(9): at(rnd.uniform(x0 + 1.5, x1 - 1.5), rnd.uniform(cy0 + 1, y1 - 1.5), WH - .9, 1.9, 1.6, .9, CAP[1:3])
        for side, open_, ex in (('w', not W, x0 + 2), ('e', not E, x1 - 2)):     # a ragged edge where the wall ends sideways
            if open_:
                for gy in (1.5, 5.5, 9.5, 13): at(ex + rnd.uniform(-.8, .8), min(max(gy, cy0 + .5), y1 - 1.5), WH - rnd.uniform(1.2, 2.6), 2.0, 2.4, 1.6, ROCK[2:4])
        if not N:
            for gx in (2, 6, 10, 14): at(min(max(gx, x0 + 2), x1 - 2), y1 - 2 + rnd.uniform(-.8, .8), WH - rnd.uniform(1.2, 2.6), 2.4, 1.7, 1.6, ROCK[2:4])
        if not S:                                                      # the face: tall stones side by side, broken ones at the foot, a pale lip on top
            x = -1.0 if W else x0 + 1.5
            while x <= (17 if E else x1 - 1):                          # boulders of uneven size, piled, not a row of posts
                key = f'face{int(x > 8)}' if (x < 1 and W) or (x > 15 and E) else None
                rx = rnd.uniform(2.2, 4.6); hh = rnd.uniform(.28, .72) * (WH - 1)
                at(x, y0 + 4.4 + rnd.uniform(-1.2, .8), hh * .6, rx, 2.6, hh * .75, ROCK[1:4], key)
                at(x + rnd.uniform(-2, 2), y0 + 4.8, hh + (WH - hh) * .4, rx * rnd.uniform(.6, 1.05), 2.2, (WH - hh) * .6, ROCK[1:4], key)
                x += rx * rnd.uniform(1.15, 1.7)
            if E: at(16, y0 + 4.2, 4, 3.2, 2.4, 5, ROCK[1:4], 'face0'); at(16, y0 + 4.6, 11, 2.7, 2.2, 5, ROCK[1:4], 'face0')
            box(x0 + (.5 if not W else -1), y0 + 3.2, WH - 1.4, x1 - (.5 if not E else -1), y0 + 5, WH - .2, CAP[3], jit=.3, bev=.4)
            for _ in range(rnd.randrange(2, 4)): at(rnd.uniform(x0 + 2, x1 - 2), y0 + 2.4, 1.0, 1.7, 1.4, 1.4, ROCK[1:4])
    t = today(name); S = 2
    x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]
    clear(); rnd.seed(zlib.crc32(name.encode()))
    build(16, h, 0, 0, None)
    col, n, z, a = render(16, h, S)
    a_in = a
    # anything a neighbour-less side would hang over the canvas is cut by the canvas itself; outline only inside it
    c, nn = finish(col, n, z, a_in, seed=zlib.crc32(name.encode()) % 9999, ao=True)
    PACK.append((name, c, nn, (16 * S, h * S, pvx * S + 1, pvy * S + 1, shw, shh, shdx, shdy, tall, S)))

# ------------------------------------------------------------ props
def b_rock(mw, mh, ox, oy, bb):
    l, r, b, t = bb; wid = r - l; hi = t - b
    cx = ox + (l + r) / 2; base = oy + b
    d, hz = hi * .55, hi * .52
    def stone(x, w, z, y, dep):
        rock(x, y, z * .45, w * .56, dep * .55, z * .7, STONE[:2], rough=.2, sub=1, cuts=4)
        rock(x + rnd.choice((-1, 1)) * w * .22, y - dep * .25, z * .3, w * .28, dep * .28, z * .4, STONE, rough=.2, sub=1, cuts=3)
        kx = x + rnd.uniform(-.2, .2) * w
        for k in range(int(z * .55)): h = z * .75 - k * 1.2; box(kx, y - dep * .5 - .15, h, kx + .4, y - dep * .5 + .1, h + 1.1, STONE[0], shade=False); kx += rnd.uniform(-.5, .5)
    if rnd.random() < .55:
        stone(cx - wid * .04, wid * .8, hz, base + d * .55, d)
        for side in rnd.sample((-1, 1), rnd.randrange(1, 3)): stone(cx + side * wid * .34, wid * .3, hz * .5, base + d * .25, d * .45)
    else:
        stone(cx - wid * .2, wid * .52, hz * .95, base + d * .65, d * .75); stone(cx + wid * .24, wid * .46, hz * .75, base + d * .5, d * .65)
        stone(cx + rnd.uniform(-.1, .1) * wid, wid * .38, hz * .5, base + d * .2, d * .45)
    if rnd.random() < .3: rock(cx - wid * .1, base + d * .6, hz * .95, wid * .14, d * .16, 1.0, MOSS, sub=0)

def b_block(mw, mh, ox, oy, bb):
    """Precast concrete blocks, two courses laid like bricks, rusty lifting loops; cracked, stained, mossy or painted like today's variant."""
    l, r, b, t = bb; wid = r - l - .4; hi = t - b; base = oy + b; x0 = ox + l + .2
    d = 4.2; hz = hi - d - .9; lo = hz * .5
    def course(z0, z1, cuts, y):
        xs = [x0] + [x0 + wid * c for c in cuts] + [x0 + wid]
        for a, e in zip(xs, xs[1:]):
            box(a + .3, y, z0, e - .3, base + d + .2, z1, rnd.choice(CAST), jit=.14, bev=.75)
            box(a + .6, y + .5, z0 - .2, e - .6, base + d, z1 - .5, CONC[0])                       # the dark joint behind
    course(0, lo, (rnd.uniform(.3, .4), rnd.uniform(.66, .74)) if VAR % 3 == 0 else (rnd.uniform(.42, .58),), base + .35)
    course(lo + .45, hz, (rnd.uniform(.45, .55),), base + .55)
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

def chop(o, cx, cy, z, sx, sy):
    """Breaks a column off along a slanted plane (positions are already sheared: y holds y + z)."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    n = Vector((-sx, -sy, 1 + sy)).normalized()
    g = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(cx, cy + z, z), plane_no=n, clear_outer=True)
    edges = [e for e in g['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
    if edges: bmesh.ops.contextual_create(bm, geom=edges)
    bm.to_mesh(o.data); bm.free()
def b_pillar(mw, mh, ox, oy, bb):
    """A broken concrete column on its plinth, snapped off at a slant, bent red rebar out of the break, rubble round it - round or square."""
    l, r, b, t = bb; wid = r - l; base = oy + b; cx = ox + (l + r) / 2; hi = t - b
    square = VAR in (1, 2, 3, 8, 10, 14); R = min(wid * .36, 6.2); d = R * 1.5
    hz = hi - d * .75 - 4
    cy = base + d * .62
    sx, sy = rnd.choice((-1, 1)) * rnd.uniform(.25, .75), rnd.uniform(-.2, .5)
    if square:
        box(cx - R * 1.25, cy - R * .8, 0, cx + R * 1.25, cy + R * .8, 3.6, CAST[0], jit=.15, bev=.7)
        o = box(cx - R * .9, cy - R * .6, 3.6, cx + R * .9, cy + R * .6, hz + 5, CAST[1], jit=.25, bev=.8)
    else:
        cyl(cx, cy, 0, 2.4, R * 1.18, CAST[0], 14, ry=R * .8); cyl(cx, cy, 2.4, 3.8, R, CAST[1], 14, ry=R * .68)
        o = cyl(cx, cy, 3.6, hz + 5, R * .82, lambda p: CAST[2], 11, ry=R * .6)
    chop(o, cx, cy, hz - 1.5, sx, sy)
    for _ in range(4):                                                  # jagged teeth left on the break
        dx = rnd.uniform(-R, R) * .6
        rock(cx + dx, cy + rnd.uniform(-R, R) * .25, hz - 1.5 + sx * dx, 1.3, 1.0, rnd.uniform(1, 2.6), CAST, rough=.45, sub=0)
    for _ in range(rnd.randrange(3, 6)):                                # rebar, bent over
        dx = rnd.uniform(-R, R) * .6; x = cx + dx; y = cy + rnd.uniform(-R, R) * .35; z = hz - 2.5 + sx * dx; bend = rnd.choice((-1, 1)) * rnd.uniform(.5, 1.1); c = REBAR[rnd.randrange(3)]
        for k in range(int(rnd.uniform(5, 8))): box(x, y, z + k * .9, x + .8, y + .8, z + k * .9 + 1.1, c, shade=False); x += bend * (k / 6.0)     # a bent strand
    front = cy - R * .62
    x = cx + rnd.uniform(-R, R) * .4; z = hz - 3
    for k in range(int(rnd.uniform(5, 11))):                              # a long crack down the face
        box(x, front - .5, z - 1.2, x + .8, front, z, hx('3a3a35'), shade=False); x += rnd.uniform(-.8, .8); z -= 1.05
        if z < 4: break
    z = rnd.uniform(6, max(7, hz - 6)); x = cx + rnd.uniform(-R, R) * .4   # a spall showing rebar
    rock(x, front, z, 1.9, .6, 2.6, CONC[:2], sub=0)
    for dx in (-.8, .5): box(x + dx, front - .9, z - 2, x + dx + .45, front - .5, z + 2, REBAR[1])
    for _ in range(6): rock(cx + rnd.uniform(-wid, wid) * .44, base + rnd.uniform(.3, 2.2), .8, rnd.uniform(.9, 2.3), 1.3, rnd.uniform(.8, 1.9), CAST, sub=0)

def b_crate(mw, mh, ox, oy, bb):
    l, r, b, t = bb; x0, x1, base = ox + l + .3, ox + r - .3, oy + b; hi = t - b; d = hi * .3; hz = hi - d - .3
    box(x0 + .5, base + .9, 0, x1 - .5, base + d - .5, hz - .6, WOOD[1])
    n = 3
    for i in range(n): box(x0 + .5, base + .45, i * hz / n + .25, x1 - .5, base + 1, (i + 1) * hz / n - .25, WOOD[2:4], jit=.1, bev=.25)
    for x in (x0, x1 - 2): box(x, base + .2, 0, x + 2, base + d, hz, WOOD[2], jit=.08, bev=.35)
    box(x0, base + .2, 0, x1, base + 1.1, 1.7, WOOD[2], bev=.3); box(x0, base + .2, hz - 1.7, x1, base + 1.1, hz, WOOD[3], bev=.3)
    ang = math.atan2(hz - 3.4, x1 - x0 - 4); L = math.hypot(hz - 3.4, x1 - x0 - 4)
    box((x0 + x1) / 2 - L / 2, base + .15, hz / 2 - .8, (x0 + x1) / 2 + L / 2, base + .5, hz / 2 + .8, WOOD[3], tilt=-ang)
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

# ------------------------------------------------------------ the lab door (1 px a map px: the game's swing frames need it)
def door(kind):
    name = 'w_wall_10_' + kind
    def build(mw, mh, ox, oy, bb):
        H = 40; yf = 3
        opening = (2.0, 14.0, 26.0)                                      # x0, x1, height
        def bricks(x0, x1, z0, z1):
            k = 0; z = z0
            while z < z1 - .5:
                x = x0 - (4 if k % 2 else 0)
                while x < x1:
                    a, e = max(x, x0), min(x + 8, x1)
                    if e - a > 1: box(a + .35, yf, z + .3, e - .35, yf + 10, min(z + 4, z1) - .3, BRICK, bev=.3);
                    x += 8
                box(x0, yf + .5, z, x1, yf + 9.5, min(z + 4, z1), CONC[0]); z += 4; k += 1
        bricks(0, opening[0], 0, H); bricks(opening[1], 16, 0, H); bricks(opening[0], opening[1], opening[2] + 3, H)
        box(0, yf - .3, H, 16, yf + 10.3, H + 1, CONC[3], bev=.3)
        box(opening[0] - 1.2, yf - 1, 0, opening[0], yf + 2, opening[2] + 1.5, STEEL[2], bev=.3); box(opening[1], yf - 1, 0, opening[1] + 1.2, yf + 2, opening[2] + 1.5, STEEL[2], bev=.3)
        box(opening[0] - 1.2, yf - 1, opening[2], opening[1] + 1.2, yf + 2, opening[2] + 3, STEEL[3], bev=.3)
        for i in range(6): box(opening[0] + i * 2, yf - 1.2, opening[2] + .6, opening[0] + i * 2 + 1, yf - .9, opening[2] + 2.4, hx('b89430'), shade=False)
        if kind == 'dooropen':
            box(opening[0], yf + 6, 0, opening[1], yf + 7, opening[2], hx('0b0a09'), shade=False)
            box(opening[1] - 2, yf + .5, 0, opening[1], yf + 5, opening[2], STEEL[1])
        else:
            box(opening[0], yf + 1.5, 0, opening[1], yf + 3, opening[2], STEEL[2])
            for z in (1, 9.5, 18, 24.5): box(opening[0], yf + 1, z, opening[1], yf + 1.6, z + 1, STEEL[3], bev=.2)
            box(7.7, yf + 1, 0, 8.3, yf + 1.5, opening[2], STEEL[0])
            light = hx('4ae070') if kind == 'badgedoor_on' else hx('4aa8ff')
            box(12.6, yf - 1.6, 11, 15, yf - .9, 17, STEEL[0]); box(13.2, yf - 1.9, 14.5, 14.6, yf - 1.6, 16, light, shade=False)
            box(3, yf - 1.6, opening[2] + 4.5, 13, yf - 1.1, opening[2] + 5.7, light, shade=False)
    sprite(name, build, 1)

# ------------------------------------------------------------ floors: 128 x 128 map px, wraps both ways, 1 px a map px (the ground is painted at that)
G = 128
def wrap(f, x, y, r):
    for dx in (-G, 0, G):
        for dy in (-G, 0, G):
            if -r < x + dx < G + r and -r < y + dy < G + r: f(x + dx, y + dy)
def ground(name, build):
    clear(); rnd.seed(zlib.crc32(name.encode())); build()
    for o in [o for o in scene.collection.objects if o.type == 'MESH']:  # floors are seen flat: undo the shear (their few px of height would break the wrap)
        for v in o.data.vertices: v.co.y -= v.co.z
    col, n, z, a = render(G, G, 1)
    c, nn = finish(col, n, z, a, seed=zlib.crc32(name.encode()) % 999, outline=False, grime=.8, ao=False)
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
    for _ in range(70): wrap(stone(rnd.uniform(5, 10), .3, DIRT[1:3], 1), rnd.uniform(0, G), rnd.uniform(0, G), 16)      # the lumpy earth
    for _ in range(260): x, y = rnd.uniform(0, G), rnd.uniform(0, G); wrap(stone(rnd.uniform(.7, 1.6), 1.0, DIRT[1:] + rgb('4a4339')), x, y, 3)
    for _ in range(36): x, y = rnd.uniform(0, G), rnd.uniform(0, G); wrap(stone(rnd.uniform(2, 3.4), 1.9, rgb('45413a', '4e4942', '3b3732')), x, y, 6)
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
for m in range(16):
    for v in range(3): cliff(m, v)
def family(prefix, build):
    global VAR
    for n in sorted(k for k in META if k.startswith(prefix) and k[len(prefix):].isdigit()):
        VAR = int(n[len(prefix):]); sprite(n, build, 2)
family('p_rock_', b_rock); family('p_block_', b_block); family('p_pillar_', b_pillar); family('p_crate_', b_crate)
family('p_rustbarrel_', b_barrel); family('p_rubble_', b_rubble)
sprite('p_stash_footlocker_0', b_footlocker(False), 2); sprite('p_stash_footlocker_open_0', b_footlocker(True), 2)
for k in ('badgedoor', 'badgedoor_on', 'dooropen'): door(k)
ground('g_cavefloor_pl', g_cave); ground('g_concrete_pl', g_concrete)

# pack: shelves, 1024 wide; meta lines as ArtSource/world/pack.py writes them
order = sorted(range(len(PACK)), key=lambda i: -PACK[i][1].shape[0])
x = y = rowh = 0; pos = {}
for i in order:
    h, w = PACK[i][1].shape[:2]
    if x + w > 1024: x = 0; y += rowh + 1; rowh = 0
    pos[i] = (x, y); x += w + 1; rowh = max(rowh, h)
AH = 1
while AH < y + rowh: AH *= 2
col = np.zeros((AH, 1024, 4)); nrm = np.zeros((AH, 1024, 4)); nrm[..., :] = (.5, .5, 1, 0)
lines = []
for i, (name, c, n, m) in enumerate(PACK):
    x, y = pos[i]; h, w = c.shape[:2]
    col[y:y + h, x:x + w] = c; nrm[y:y + h, x:x + w] = n
    w_, h_, pvx, pvy, shw, shh, shdx, shdy, tall, s = m
    lines.append(f'{name} {x} {y} {w_} {h_} {pvx} {pvy} {shw} {shh} {shdx} {shdy} {tall} {s}')
nrm[..., 3] = 1
Image.fromarray((col * 255 + .5).astype(np.uint8)).save(f'{OUT}/skin_blender.bytes', 'PNG')
Image.fromarray((nrm * 255 + .5).astype(np.uint8)).save(f'{OUT}/skin_blender_n.bytes', 'PNG')
open(f'{OUT}/skin_blender_meta.txt', 'w').write('\n'.join(lines) + '\n')
print('skin', len(PACK), 'sprites', 1024, AH)
