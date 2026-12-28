# Live models of the other test guns for the game (GameCore/LiveGun.cs): Resources/Models/live_<key>_mesh.bytes + _atlas.bytes. Run here: python3 live_parts.py [preview.png]
# Each moving piece is the game's own cut picture (the slide or bolt, the magazine, the charging handle), so it moves exactly as the flat gun's does; model3.py's part outlines give the widths.
import sys as _s, struct, os
from collections import defaultdict
PREVIEW = _s.argv[1] if len(_s.argv) > 1 else None
exec(open('model3.py').read().split("def build(key):")[0])
import bpy, bmesh, numpy as np
from mathutils import Vector
from mathutils.geometry import tessellate_polygon
from PIL import Image, ImageDraw
from scipy import ndimage
import live_lib as L
ART = '../../../Assets/Resources/Sprites/Weapons/'; OUT = '../../../Assets/Resources/Models/'
GUNSET = {'SteppeEagle': (6.26, (5.1, 9.3)), 'VK74': (5.79, (14.2, 9.0)), 'Kaban12': (6.03, (11.9, 5.8)), 'M91Trekhlineyka': (5.22, (13.3, 5.7))}   # HeldWeapon.cs Dense, Grips
def outline(mask):
    """the pixel edges around a mask, as loops with the staircases smoothed out"""
    m = np.pad(mask, 1); nxt = defaultdict(list)
    for y, x in zip(*np.nonzero(m)):
        if not m[y-1, x]: nxt[(x, y)].append((x+1, y))
        if not m[y, x+1]: nxt[(x+1, y)].append((x+1, y+1))
        if not m[y+1, x]: nxt[(x+1, y+1)].append((x, y+1))
        if not m[y, x-1]: nxt[(x, y+1)].append((x, y))
    loops = []
    while nxt:
        start = next(iter(nxt)); loop = [start]; p = start
        while True:
            q = nxt[p].pop()
            if not nxt[p]: del nxt[p]
            if q == start: break
            loop.append(q); p = q
        P = np.array(loop, float)-1
        def dp(a, b):                                  # Douglas-Peucker on the open run a..b
            if b-a < 2: return [a]
            d = P[b % len(P)]-P[a]; r = P[a+1:b]-P[a]; n = np.hypot(*d)
            dist = np.abs(d[0]*r[:, 1]-d[1]*r[:, 0])/n if n else np.hypot(r[:, 0], r[:, 1])
            i = int(dist.argmax())
            return dp(a, a+1+i)+dp(a+1+i, b) if dist[i] > .8 else [a]
        far = int(np.hypot(*(P-P[0]).T).argmax())
        keep = dp(0, far)+dp(far, len(P))
        if len(keep) >= 3: loops.append([P[i] for i in keep])
    return loops
def alpha(path):
    im = Image.open(path).convert('RGBA'); return im, np.array(im)[..., 3] > 110
def layers(key):
    """-> [(group, picture)]: 0 the gun, 10 the moving part, 11 the magazine, 12 the second part"""
    size = Image.open(ART+f'weapon_{key}_hd.png').size; out = []
    for group, names in ((0, ('hdbody', 'body', 'hd')), (10, ('part',)), (11, ('hdmag',)), (12, ('part2',))):
        for n in names:
            p = ART+f'weapon_{key}_{n}.png'
            if os.path.exists(p) and Image.open(p).size == size: out.append((group, Image.open(p).convert('RGBA'))); break
    return out
def export(key):
    dense, g = GUNSET[key]; gx, gy = g[0]*dense, g[1]*dense; L.setup(); lay = layers(key); W, H = lay[0][1].size
    parts = []; swatches = []; tops = []
    for row, (group, art) in enumerate(lay):
        a = np.array(art); on = a[..., 3] > 110; label = np.full(on.shape, -1)
        for n, (_, poly, *_r) in enumerate(GUNS[key]):
            m = Image.new('1', (W, H)); ImageDraw.Draw(m).polygon([tuple(p) for p in poly], fill=1); label[np.array(m) & on] = n
        loose = on & (label < 0)
        if loose.any():
            iy, ix = ndimage.distance_transform_edt(label < 0, return_distances=False, return_indices=True); label[loose] = label[iy[loose], ix[loose]]
        _, (iy, ix) = ndimage.distance_transform_edt(~on, return_indices=True); tops.append(a[iy, ix][..., :3])     # clear pixels filled from the nearest drawn one
        for n, (name, _, sec, hw, _ax) in enumerate(GUNS[key]):
            mask = label == n
            if mask.sum() < 6: continue
            px = a[mask][:, :3].astype(float); lum = px@[.3, .59, .11]; mid = px[(lum > 30) & (lum <= np.percentile(lum, 85))]
            col = np.median(mid if len(mid) else px, 0)
            if sec == 'round': hw = min(hw, np.median(mask.sum(0)[mask.any(0)])/2)      # a barrel or a tube is as wide as it is tall
            half = max(1.2, hw*(1.0 if group == 0 else 1.12 if group != 11 or any(g == 0 and a.size == art.size and os.path.exists(ART+f'weapon_{key}_hdbody.png') for g, a in lay) else .8))   # a moving piece a touch wider than what it slides over; a magazine inside a pistol grip narrower
            loops = outline(mask)
            if not loops: continue
            pts = [Vector((p[0]-W/2, -half, H/2-p[1])) for l in loops for p in l]
            bm = bmesh.new(); vs = [bm.verts.new(p) for p in pts]; faces = []
            for tri in tessellate_polygon([[Vector((p[0], p[1], 0)) for p in l] for l in loops]):
                try: faces.append(bm.faces.new([vs[i] for i in tri]))
                except ValueError: pass
            if not faces: bm.free(); continue
            ext = [v for v in bmesh.ops.extrude_face_region(bm, geom=faces)['geom'] if isinstance(v, bmesh.types.BMVert)]
            bmesh.ops.translate(bm, verts=ext, vec=(0, 2*half, 0))
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            for _i in range(4):     # small triangles sort properly far-to-near
                long = [e for e in bm.edges if e.calc_length() > 9]
                if not long: break
                bmesh.ops.subdivide_edges(bm, edges=long, cuts=1)
            bmesh.ops.triangulate(bm, faces=bm.faces); bm.normal_update(); tris = []
            for f in bm.faces:
                nr = f.normal; side = abs(nr.y) > .8
                k = 1.0 if nr.z > .7 else .62 if nr.z < -.7 else .85 if abs(nr.x) > .7 else 1.14
                c = tuple(int(v) for v in np.clip(col*k+(8 if k > 1 else 0), 0, 255))
                if not side and c not in swatches: swatches.append(c)
                tris.append(([v.co.copy() for v in f.verts], None if side else swatches.index(c)))
            bm.free(); parts.append((group, row, tris))
    per = W//4; AH = H*len(lay)+4*((len(swatches)+per-1)//per)
    atlas = np.zeros((AH, W, 4), np.uint8); atlas[..., 3] = 255
    for row, t in enumerate(tops): atlas[row*H:(row+1)*H, :, :3] = t
    for i, c in enumerate(swatches): x, y = (i % per)*4, H*len(lay)+(i//per)*4; atlas[y:y+4, x:x+4, :3] = c
    Image.fromarray(atlas).save(OUT+f'live_{key}_atlas.bytes', 'PNG')
    cx, cz = gx-W/2, H/2-gy; out = []
    for group, row, tris in parts:
        v5 = []
        for vs, sw in tris:
            for v in vs:
                uv = ((v.x+W/2)/W, 1-(row*H+H/2-v.z)/AH) if sw is None else (((sw % per)*4+2)/W, 1-(H*len(lay)+(sw//per)*4+2)/AH)
                v5.append((v.x-cx, v.y, v.z-cz, *uv))
        out.append((group, np.array(v5, np.float32)))
    with open(OUT+f'live_{key}_mesh.bytes', 'wb') as f:
        f.write(struct.pack('<i6f', len(out), 0, 0, 0, 0, 0, 0))
        for group, v5 in out: f.write(struct.pack('<ii', group, len(v5)//3)); f.write(v5.tobytes())
    print(key, 'layers', [gp for gp, _ in lay], 'parts', len(out), 'triangles', sum(len(v)//3 for _, v in out))
    return out, atlas
def draw(model, deg, z, size):
    """the way LiveGun draws it (at rest, magazine in)"""
    out, atlas = model; AH, AW = atlas.shape[:2]; left = np.cos(np.radians(deg)) < -1e-6; roll = np.radians(90*np.sin(np.radians(deg))**2); a = np.radians(deg-180 if left else deg); tri = []
    for group, v5 in out:
        for t in v5.reshape(-1, 3, 5):
            p = t[:, :3].copy()
            if left: p[:, :2] *= -1
            y = p[:, 1]*np.cos(roll)-p[:, 2]*np.sin(roll); h = p[:, 1]*np.sin(roll)+p[:, 2]*np.cos(roll); x = p[:, 0]
            if (x[1]-x[0])*(h[2]-h[0])-(x[2]-x[0])*(h[1]-h[0]) <= 0: continue
            X = (x*np.cos(a)+h*np.sin(a))*z+size/2; Y = (x*np.sin(a)-h*np.cos(a))*z+size/2
            tri.append((y.mean(), X, Y, t[:, 3:]))
    im = np.zeros((size, size, 3), np.uint8); im[:] = (110, 113, 109)      # textured per pixel, far first
    for _, X, Y, T in sorted(tri, key=lambda q: -q[0]):
        x0, x1, y0, y1 = max(0, int(X.min())), min(size, int(X.max())+2), max(0, int(Y.min())), min(size, int(Y.max())+2)
        d = (Y[1]-Y[2])*(X[0]-X[2])+(X[2]-X[1])*(Y[0]-Y[2])
        if x1 <= x0 or y1 <= y0 or abs(d) < 1e-6: continue
        qy, qx = np.mgrid[y0:y1, x0:x1]+.5
        l0 = ((Y[1]-Y[2])*(qx-X[2])+(X[2]-X[1])*(qy-Y[2]))/d; l1 = ((Y[2]-Y[0])*(qx-X[2])+(X[0]-X[2])*(qy-Y[2]))/d; l2 = 1-l0-l1
        m = (l0 >= -.002) & (l1 >= -.002) & (l2 >= -.002)
        u = l0*T[0, 0]+l1*T[1, 0]+l2*T[2, 0]; v = l0*T[0, 1]+l1*T[1, 1]+l2*T[2, 1]
        im[y0:y1, x0:x1][m] = atlas[np.clip(((1-v)*AH).astype(int), 0, AH-1)[m], np.clip((u*AW).astype(int), 0, AW-1)[m], :3]
    return Image.fromarray(im)
models = {k: export(k) for k in GUNSET}
if PREVIEW:
    degs = (0, 45, 90, 180, -135); s = 640
    sheet = Image.new('RGB', (len(degs)*s, len(models)*s))
    for r, k in enumerate(models):
        for c, d in enumerate(degs): sheet.paste(draw(models[k], d, 2.4, s), (c*s, r*s))
    sheet.save(PREVIEW)
