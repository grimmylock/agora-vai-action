"""Throwaway test: today's atlas art vs the same layout built in Blender, in the game's projection
(screen y = ground y + height). Usage: python scene.py <repo> <out_dir>"""
import sys, math, random
import numpy as np, bpy, bmesh
from mathutils import Vector, Matrix
from PIL import Image, ImageDraw, ImageFont

REPO, OUT = sys.argv[1], sys.argv[2]
COLS, ROWS, TOP, D = 13, 8, 40, 2            # cells, cells, head room in map px, render density
W, H = COLS * 16, ROWS * 16 + TOP
rnd = random.Random(7)
def hx(s): return tuple(int(s[i:i+2], 16) / 255 for i in (1, 3, 5))

atlas = Image.open(f'{REPO}/Assets/Resources/Sprites/world_atlas.bytes').convert('RGBA')
meta = {l.split()[0]: l.split()[1:] for l in open(f'{REPO}/Assets/Resources/Sprites/world_atlas_meta.txt') if l.strip()}
def spr(n):
    v = meta[n]; x, y, w, h, px, py = map(int, v[:6]); s = int(v[-1])
    return atlas.crop((x, y, x + w, y + h)), px, py, s

LAYOUT = ["BBBBBBB......",
          "B.....B......",
          "B.....w......",
          "B............",
          "BwBBDBB......",
          ".............",
          ".............",
          "............."]
def is_wall(x, y): return 0 <= x < COLS and 0 <= y < ROWS and LAYOUT[y][x] != '.'
PROPS = [('crate', 140, 62), ('crate', 158, 70), ('barrel', 185, 66), ('barrel', 128, 24),
         ('jersey', 150, 30), ('jersey', 176, 30), ('sandbags', 40, 14), ('sandbags', 58, 14)]   # x, y of the ground contact (y up)

# ---------------- today ----------------
def today():
    g = spr('g_dirt')[0]
    can = Image.new('RGBA', (W * D, H * D))
    big = g.resize((g.width * D, g.height * D), 0)
    for ty in range(0, can.height, big.height):
        for tx in range(0, can.width, big.width): can.paste(big, (tx, ty))
    items = []                                              # (foot y from top in map px, image at density D, left, top)
    for cy in range(ROWS):
        for cx in range(COLS):
            ch = LAYOUT[cy][cx]
            if ch == '.': continue
            m = sum(b for b, (dx, dy) in ((1, (0, -1)), (2, (1, 0)), (4, (0, 1)), (8, (-1, 0))) if is_wall(cx + dx, cy + dy))
            c = 0
            if (m & 3) == 3 and is_wall(cx + 1, cy - 1): c |= 1
            if (m & 6) == 6 and is_wall(cx + 1, cy + 1): c |= 2
            if (m & 12) == 12 and is_wall(cx - 1, cy + 1): c |= 4
            if (m & 9) == 9 and is_wall(cx - 1, cy - 1): c |= 8
            key = str(m) + (f'c{c}' if c else '')
            name = f'w_brick_{key}_' + {'w': 'window', 'D': 'door'}.get(ch, '0')
            if name not in meta: name = f'w_brick_{key}_0'
            im, px, py, s = spr(name)
            foot = TOP + (cy + 1) * 16
            items.append((foot, im, cx * 16, foot - im.height))
    for kind, x, y in PROPS:
        im, px, py, s = spr({'crate': 'p_crate_0', 'barrel': 'p_rustbarrel_0', 'jersey': 'p_jersey_0', 'sandbags': 'p_sandbags_0'}[kind])
        foot = H - y
        items.append((foot, im.resize((im.width * D // s, im.height * D // s), 0), x - px / s, foot - py / s) if True else None)
        items[-1] = items[-1] + (True,)
    for it in sorted(items, key=lambda i: i[0]):
        foot, im, left, top = it[:4]
        if len(it) == 4: im = im.resize((im.width * D, im.height * D), 0)
        can.alpha_composite(im, (int(round(left * D)), int(round(top * D))))
    return np.array(can)[..., :3] / 255

# ---------------- blender ----------------
import mathutils
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
def mesh_obj(name, bm, col, oid):
    """bm in map px (x east, y north, z up). Stores colour + true normal per corner, then shears into the game's view."""
    bm.normal_update()
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    cols = me.attributes.new('col', 'FLOAT_COLOR', 'CORNER'); nrm = me.attributes.new('nrm', 'FLOAT_COLOR', 'CORNER')
    for p in me.polygons:
        n = p.normal.copy(); c = col(p) if callable(col) else col
        for li in p.loop_indices:
            cols.data[li].color = (*c, 1); nrm.data[li].color = (n.x * .5 + .5, n.y * .5 + .5, n.z * .5 + .5, oid)
    for v in me.vertices: v.co.y += v.co.z
    o = bpy.data.objects.new(name, me); scene.collection.objects.link(o); return o

def box(x0, y0, z0, x1, y1, z1, col, oid, jitter=0.0, rot=0.0, bevel=0.0):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
    bmesh.ops.scale(bm, vec=(x1 - x0, y1 - y0, z1 - z0), verts=bm.verts)
    if bevel: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bevel, segments=2, affect='EDGES', profile=0.5)
    for v in bm.verts:
        v.co += Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-1, 1))) * jitter
    if rot: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(rot, 3, 'Z'))
    bmesh.ops.translate(bm, verts=bm.verts, vec=((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2))
    return mesh_obj('b', bm, col, oid)

BRICK = [hx(c) for c in ('#6b3b30', '#7d4636', '#8a4f3b', '#74463a', '#94603f')]
MORTAR, CAP, CAPD = hx('#8d8576'), hx('#85827a'), hx('#706d65')
WOOD = [hx(c) for c in ('#4a3424', '#6b4b30', '#86603c', '#9c7448')]
OID = [0.1]
def nid(): OID[0] = OID[0] + 0.0037; return OID[0]

HEIGHT, CH = 28, 4
def wall_run(x0, x1, y0, y1, horiz, ruin=None, holes=()):
    """A run of single bricks. ruin(along) -> height left there; holes = (a0, a1, z0, z1) openings."""
    a0, a1 = (x0, x1) if horiz else (y0, y1)
    wid = nid()
    for k in range(HEIGHT // CH):
        z = k * CH; a = a0 - (4 if k % 2 else 0)
        while a < a1:
            s, e = max(a, a0), min(a + 8, a1); a += 8
            if e - s < 1.5: continue
            top = ruin((s + e) / 2) if ruin else HEIGHT
            if z >= top: continue
            segs = [(s, e)]
            for h0, h1, hz0, hz1 in holes:
                if z + CH > hz0 and z < hz1:
                    segs = [p for u, v in segs for p in ((u, min(v, h0)), (max(u, h1), v)) if p[1] - p[0] > 1]
            for s, e in segs:
                c = rnd.choice(BRICK)
                if horiz:
                    box(s + .5, y0, z, e - .5, y1, z + CH - .8, c, wid, jitter=.25, bevel=.35)
                    box(s, y0 + .7, z, e, y1 - .7, z + CH, MORTAR, wid)
                else:
                    box(x0, s + .5, z, x1, e - .5, z + CH - .8, c, wid, jitter=.25, bevel=.35)
                    box(x0 + .7, s, z, x1 - .7, e, z + CH, MORTAR, wid)
    a = a0
    while a < a1:                                             # concrete cap stones, only where the wall is whole
        e = min(a + 12, a1); m = (a + e) / 2
        if not ruin or ruin(m) >= HEIGHT:
            c = rnd.choice((CAP, CAP, CAPD)); i = nid()
            if horiz: box(a + .3, y0 - .6, HEIGHT, e - .3, y1 + .6, HEIGHT + 2, c, i, jitter=.3, bevel=.6)
            else: box(x0 - .6, a + .3, HEIGHT, x1 + .6, e - .3, HEIGHT + 2, c, i, jitter=.3, bevel=.6)
        a = e

def cy_y(cy): return (ROWS - 1 - cy) * 16                     # south edge of grid row, y up
front, back = cy_y(4), cy_y(0)
wall_run(3, 109, back + 3, back + 13, True)
wall_run(3, 13, front + 13, back + 3, False)
ruin = lambda a: 28 if a > cy_y(1) + 10 else max(8, 28 - (cy_y(1) + 10 - a) * 1.1 + rnd.choice((-4, 0, 0, 4)))
wall_run(99, 109, cy_y(2) - 2, back + 3, False, ruin=ruin, holes=((cy_y(2) + 3, cy_y(2) + 14, 10, 22),))
wall_run(3, 109, front + 3, front + 13, True, holes=((19, 29, 10, 22), (66, 78, 0, 22)))
wid = nid()
for z0, z1 in ((8, 10), (22, 24)): box(18, front + 2, z0, 30, front + 12, z1, CAP, wid)          # sill and lintel
box(19, front + 9, 10, 29, front + 11, 22, hx('#1d2a30'), nid())
for x in (19, 23.5, 28): box(x, front + 7, 10, x + 1, front + 9, 22, WOOD[2], wid)
box(19, front + 7, 15.5, 29, front + 9, 17, WOOD[2], wid)
box(64, front + 2, 22, 80, front + 14, 24, CAPD, nid())                                           # door lintel
for x in (66, 76.5): box(x, front + 3, 0, x + 1.5, front + 13, 22, WOOD[1], nid())
for i in range(4):                                                                               # a plank door left ajar
    a = -1.0; px_, py_ = 67.5 + math.cos(a) * (i * 2.4 + 1.2), front + 5 + math.sin(a) * (i * 2.4 + 1.2)
    box(px_ - 1.1, py_ - .9, 0, px_ + 1.1, py_ + .9, 21, WOOD[1 + i % 3], nid(), rot=a)
for _ in range(34):                                                                              # spilled bricks
    x, y = rnd.gauss(112, 8), rnd.uniform(cy_y(3), cy_y(1))
    if x > 109 or y < cy_y(2): box(x, y, 0, x + rnd.choice((4, 6)), y + 3.5, 2.6, rnd.choice(BRICK), nid(), jitter=.4, rot=rnd.uniform(-1.2, 1.2), bevel=.3)

def cyl(cx, cy, r, z0, z1, col, oid, seg=20):
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=z1 - z0)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(cx, cy, (z0 + z1) / 2)); return mesh_obj('c', bm, col, oid)

def crate(x, y):
    i = nid(); box(x - 7, y, 0, x + 7, y + 9, 11, WOOD[1], i)
    for z in (0, 3.8, 7.6): box(x - 6, y - .5, z + .4, x + 6, y, z + 3.2, rnd.choice(WOOD[2:]), i, jitter=.15)
    for dx in (-7.6, 5.6): box(x + dx, y - 1, 0, x + dx + 2, y + 9.4, 11.6, WOOD[2], i, bevel=.3)
    for k in range(4): box(x - 7 + k * 3.5, y + .2, 11, x - 7 + k * 3.5 + 3, y + 8.8, 12, rnd.choice(WOOD[2:]), i, jitter=.15)
def barrel(x, y):
    i = nid(); R = 6.3; cy = y + R
    rust = [hx(c) for c in ('#5d3a2a', '#7a4a2e', '#8f5a32', '#6a4330')]
    cyl(x, cy, R, 0, 15, lambda p: rnd.choice(rust) if rnd.random() < .35 else rust[1], i)
    for z in (1, 5, 10, 14): cyl(x, cy, R + .6, z, z + 1.2, hx('#47302a'), i)
    cyl(x, cy, R - 1.2, 15, 15.4, hx('#55372a'), i); cyl(x + 2.5, cy - 1, 1.2, 15.4, 16, hx('#2c2420'), i, 8)
def jersey(x, y):
    i = nid(); bm = bmesh.new()
    prof = [(0, 0), (0, 2), (2.2, 4), (3.2, 12), (5.8, 12), (6.8, 4), (9, 2), (9, 0)]           # (depth, height)
    a = [bm.verts.new((x - 12, y + d, z)) for d, z in prof]; b = [bm.verts.new((x + 12, y + d, z)) for d, z in prof]
    n = len(prof)
    for k in range(n): bm.faces.new((a[k], b[k], b[(k + 1) % n], a[(k + 1) % n]))
    bm.faces.new(a); bm.faces.new(b[::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.bevel(bm, geom=bm.edges[:], offset=.5, segments=1, affect='EDGES')
    mesh_obj('j', bm, hx('#8f8c80'), i)
    for dx in (-8, -2, 4): box(x + dx, y + 1.6, 4.5, x + dx + 3, y + 3.4, 10, hx('#b8922e'), i)
    box(x - 4, y - .3, 0, x + 4, y + 1.5, 2.2, hx('#35342f'), i)
def sandbags(x, y):
    sand = [hx(c) for c in ('#8a7a52', '#99885c', '#7d6e4a')]
    for row, (off, cnt) in enumerate(((0, 3), (3, 2), (0, 3))):
        for k in range(cnt):
            x0 = x - 9 + off + k * 6
            box(x0, y, row * 3.4, x0 + 6.4, y + 7, row * 3.4 + 4, rnd.choice(sand), nid(), jitter=.35, bevel=1.7)
def squash(o, y0, k=.6):
    for v in o.data.vertices:
        g = v.co.y - v.co.z; v.co.y = y0 + (g - y0) * k + v.co.z
for kind, x, y in PROPS:
    before = set(scene.collection.objects); {'crate': crate, 'barrel': barrel, 'jersey': jersey, 'sandbags': sandbags}[kind](x, y)
    for o in set(scene.collection.objects) - before: squash(o, y)

# ---------------- passes ----------------
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.ortho_scale = max(W, H); cam.clip_end = 4000
co = bpy.data.objects.new('c', cam); co.location = (W / 2, H / 2, 2000); scene.collection.objects.link(co); scene.camera = co
scene.render.engine = 'CYCLES'; scene.cycles.samples = 1; scene.cycles.filter_width = .01; scene.cycles.use_denoising = False
scene.render.resolution_x, scene.render.resolution_y = W * D, H * D
scene.render.film_transparent = True; scene.render.dither_intensity = 0
scene.view_settings.view_transform = 'Raw'
scene.render.image_settings.file_format = 'OPEN_EXR'; scene.render.image_settings.color_depth = '32'; scene.render.image_settings.color_mode = 'RGBA'
def material(src):
    m = bpy.data.materials.new(src); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial'); em = nt.nodes.new('ShaderNodeEmission')
    if src == 'pos':
        g = nt.nodes.new('ShaderNodeNewGeometry'); nt.links.new(g.outputs['Position'], em.inputs['Color'])
    else:
        a = nt.nodes.new('ShaderNodeAttribute'); a.attribute_name = src.split(':')[0]
        nt.links.new(a.outputs['Alpha' if src.endswith(':a') else 'Color'], em.inputs['Color'])
    nt.links.new(em.outputs[0], out.inputs['Surface']); return m
def render(src):
    m = material(src)
    for o in scene.collection.objects:
        if o.type == 'MESH': o.data.materials.clear(); o.data.materials.append(m)
    scene.render.filepath = f'{OUT}/{src.replace(":", "_")}.exr'; bpy.ops.render.render(write_still=True)
    im = bpy.data.images.load(scene.render.filepath); a = np.array(im.pixels[:], dtype=np.float32).reshape(H * D, W * D, 4)[::-1]
    bpy.data.images.remove(im); return a
col, nr, pos, oid = render('col'), render('nrm'), render('pos'), render('nrm:a')

# ---------------- composite and light ----------------
def ground():
    g = spr('g_dirt')[0]; g = g.resize((g.width * D, g.height * D), 0)
    can = Image.new('RGBA', (W * D, H * D))
    for ty in range(0, can.height, g.height):
        for tx in range(0, can.width, g.width): can.paste(g, (tx, ty))
    return np.array(can)[..., :3] / 255
gr = ground()
solid = col[..., 3] > .5
n = nr[..., :3] * 2 - 1; n[~solid] = (0, 0, 1)
yy, xx = np.mgrid[0:H * D, 0:W * D]
sx, sy = (xx + .5) / D, H - (yy + .5) / D
z = np.where(solid, pos[..., 2], 0); wy = np.where(solid, pos[..., 1] - z, sy)
P = np.stack([sx, wy, z], -1)
alb = np.where(solid[..., None], col[..., :3], gr)
ids = np.where(solid, np.round(oid[..., 0] * 1000), 0)
edge = np.zeros_like(solid)
for ax, s in ((0, 1), (0, -1), (1, 1), (1, -1)):
    other = np.roll(ids, s, ax); oz = np.roll(z + wy * 0, s, ax)
    edge |= solid & (other != ids) & ((other == 0) | (np.roll(wy - z, s, ax) > wy - z + 2))
alb = np.where(edge[..., None], alb * .55, alb)                 # the darker-own-colour edge Yan picked for the guns
g_ = np.random.default_rng(3)
blot = np.kron(g_.random((H // 3 + 1, W // 3 + 1)), np.ones((3 * D, 3 * D)))[:H * D, :W * D]
fine = np.kron(g_.random((H, W)), np.ones((D, D)))
streak = np.kron(g_.random((H // 7 + 1, W)), np.ones((7 * D, D)))[:H * D, :W * D]
grime = np.where(blot > .72, .84, 1.0) * np.where(fine > .9, .86, 1.0) * np.where(streak > .86, .88, 1.0)
alb = np.where(solid[..., None], alb * grime[..., None], alb)
sun = np.array((-.5, .25, .83)); sun /= np.linalg.norm(sun)
day = np.clip(alb * (.62 + .55 * np.clip(n @ sun, 0, 1))[..., None], 0, 1)
contact = np.zeros_like(solid)
for k in range(1, 5 * D): contact |= np.roll(np.roll(solid, k, 1), k // 2, 0)
day = np.where((contact & ~solid)[..., None], day * .7, day)    # stand-in for the game's sun shadows

def lamp(albedo, normals, points, lx, ly, lz=24, radius=95):
    L = np.array((lx, ly, lz)) - points; dist = np.linalg.norm(L, axis=-1); L /= dist[..., None]
    ndl = np.clip(((normals * L).sum(-1) + .45) / 1.45, 0, 1) if normals is not None else .65
    k = np.clip(1 - dist / radius, 0, 1) ** 1.1 * 2.3 * ndl
    return np.clip(albedo * (np.array((.2, .22, .3)) + k[..., None] * np.array((1.0, .86, .62))), 0, 1)

td = today()
flatP = np.stack([sx, sy, np.zeros_like(sx)], -1)
LEFT, RIGHT = (60, 40), (168, 52)
def img(a): return Image.fromarray((a * 255 + .5).astype(np.uint8)).resize((W * 4, H * 4), 0)
rows = [("TODAY (game's own sprites)", img(td), "BLENDER (built by a script, no hand painting)", img(day)),
        ("Today, night, lamp on the left", img(lamp(td, None, flatP, *LEFT)), "Blender + normal map, same lamp", img(lamp(alb, n, P, *LEFT))),
        ("Today, night, lamp on the right", img(lamp(td, None, flatP, *RIGHT)), "Blender + normal map, same lamp", img(lamp(alb, n, P, *RIGHT)))]
font = ImageFont.load_default(size=22)
def sheet(sel, path):
    cw, ch = W * 4, H * 4
    s = Image.new('RGB', (cw * 2 + 16, len(sel) * (ch + 36)), (18, 18, 20)); d = ImageDraw.Draw(s)
    for i, (la, a, lb, b) in enumerate(sel):
        y = i * (ch + 36)
        d.text((8, y + 6), la, font=font, fill=(235, 235, 225)); d.text((cw + 24, y + 6), lb, font=font, fill=(235, 235, 225))
        s.paste(a, (0, y + 36)); s.paste(b, (cw + 16, y + 36))
    s.save(path)
sheet(rows[:1], f'{OUT}/blender_day.png'); sheet(rows[1:], f'{OUT}/blender_night.png')
nm = np.where(solid[..., None], nr[..., :3], np.array((.5, .5, 1.0)))
img(nm).save(f'{OUT}/normals.png')
print('ok')
