# 2026-12-28 (Yan, of the three redone pistols: "it looks a lot better actually, can you apply the improvements to all of them?"):
# the hand-written part outlines only say WHICH part a pixel belongs to and how thick it is; each part's real outline is then traced from the drawing
# and its sides wear the drawing, so seen from the side the model is the drawing. live_hand.py runs this for every gun not traced by hand.
import re
import numpy as np, bmesh
from mathutils import Vector
from mathutils.geometry import tessellate_polygon
from PIL import Image, ImageDraw
from scipy import ndimage

from live_rifles import RIFLES
SHOWN_MAG = {*RIFLES, 'VK74', 'Kaban12', 'VosaVz62', 'PPZZubr', 'CorvanWasp9', 'CorvanHornet45', 'CorvanGnatPDW'}                        # their magazine is in the drawing; a pistol's is hidden in the grip and stays plain metal
FLAT = re.compile('^chamber')                          # end faces seen only at an angle: kept plain

def loops(mask):
    """the pixel edges round a mask, as closed loops of (x, y)"""
    m = np.pad(mask, 1); nxt = {}
    for y, x in zip(*np.nonzero(m)):
        x0, y0 = x-1, y-1
        for out, a, b in ((not m[y-1, x], (x0, y0), (x0+1, y0)), (not m[y, x+1], (x0+1, y0), (x0+1, y0+1)),
                          (not m[y+1, x], (x0+1, y0+1), (x0, y0+1)), (not m[y, x-1], (x0, y0+1), (x0, y0))):
            if out: nxt.setdefault(a, []).append(b)
    found = []
    while nxt:
        start = p = next(iter(nxt)); loop = []; came = None
        while True:
            to = nxt[p]
            if came and len(to) > 1: to.sort(key=lambda q: came[0]*(q[1]-p[1])-came[1]*(q[0]-p[0]), reverse=True)     # turn right at a pinch
            q = to.pop(0)
            if not nxt[p]: del nxt[p]
            loop.append(p); came = (q[0]-p[0], q[1]-p[1]); p = q
            if p == start: break
        found.append(loop)
    return found

def simplify(pts, eps=1.0):
    def rdp(a):
        if len(a) < 3: return a
        p0, p1 = np.array(a[0], float), np.array(a[-1], float); d = p1-p0; n = np.hypot(*d); rel = np.array(a, float)-p0
        dist = np.abs(d[0]*rel[:, 1]-d[1]*rel[:, 0])/n if n else np.hypot(rel[:, 0], rel[:, 1])
        i = int(dist.argmax())
        return rdp(a[:i+1])[:-1]+rdp(a[i:]) if dist[i] > eps else [a[0], a[-1]]
    far = max(range(len(pts)), key=lambda i: (pts[i][0]-pts[0][0])**2+(pts[i][1]-pts[0][1])**2)
    out = rdp(pts[:far+1])[:-1]+rdp(pts[far:]+pts[:1])[:-1]
    return out if len(out) >= 3 else pts

def area(l): return .5*sum(a[0]*b[1]-b[0]*a[1] for a, b in zip(l, l[1:]+l[:1]))

def slab(g, mask, hw):
    """the mask's own outline, hw to each side: flat faces (they wear the drawing) and straight walls"""
    bm = bmesh.new(); comps, n = ndimage.label(mask)
    for c in range(1, n+1):
        ls = sorted((simplify(l) for l in loops(comps == c)), key=lambda l: -abs(area(l)))
        flat = [p for l in ls for p in l]
        tris = tessellate_polygon([[Vector((x, v, 0)) for x, v in l] for l in ls])
        sides = [[bm.verts.new((x-g.CX, y, g.CY-v)) for x, v in flat] for y in (-hw, hw)]
        for t in tris:
            for side in sides:
                if len(set(t)) == 3 and not bm.faces.get([side[i] for i in t]): bm.faces.new([side[i] for i in t])
        at = 0
        for l in ls:
            for i in range(len(l)):
                a, b = at+i, at+(i+1) % len(l)
                bm.faces.new((sides[0][a], sides[0][b], sides[1][b], sides[1][a]))
            at += len(l)
    return bm

def opening(m, on):
    """the drawing's pixels within 3 of the hole the trigger sits in"""
    if 'trigger' not in m.raw: return np.zeros(on.shape, bool)
    im = Image.new('1', (on.shape[1], on.shape[0])); ImageDraw.Draw(im).polygon([tuple(p) for p in m.raw['trigger'][1]['poly']], fill=1)
    holes, _ = ndimage.label(ndimage.binary_fill_holes(on) & ~on); near = ndimage.binary_dilation(np.array(im), iterations=3)
    ids = [i for i in np.unique(holes[near]) if i]
    return ndimage.binary_dilation(np.isin(holes, ids), iterations=3) & on if ids else np.zeros(on.shape, bool)

def loft(g, mask, top, bottom):
    """a grip: each row of the drawing becomes a rounded ring, narrow at the top and fuller toward the butt; from the side it is still the drawing"""
    rows = np.nonzero(mask.any(1))[0]; v0, v1 = rows[0], rows[-1]+1; bm = bmesh.new(); rings = []
    ends = np.array([(np.nonzero(mask[y])[0][0], np.nonzero(mask[y])[0][-1]+1) for y in rows], float)
    ends = ndimage.uniform_filter1d(ends, 5, axis=0, mode='nearest')      # the drawing's pixel steps would ripple along a round side
    for y in [*rows[:-1:2], rows[-1]]:
        a, b = ends[y-rows[0]]; v = v0 if y == v0 else v1 if y == rows[-1] else y+.5
        t = (v-v0)/(v1-v0); hw = top+(bottom-top)*t*t*(3-2*t)
        if y == rows[-1]: hw *= .7
        ring = []
        for q in np.linspace(0, 2*np.pi, 14, endpoint=False)+np.pi/14:
            c, s = np.cos(q), np.sin(q)
            ring.append(bm.verts.new(g.pt((a+b)/2+(b-a)/2*np.sign(c)*abs(c)**.4, v, hw*np.sign(s)*abs(s)**.7)))
        rings.append(ring)
    for p, q in zip(rings, rings[1:]):
        for i in range(14): bm.faces.new((p[i], p[(i+1) % 14], q[(i+1) % 14], q[i]))
    bm.faces.new(rings[0]); bm.faces.new(rings[-1][::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm

def skin(m):
    g = m.g; on = g.A[..., 3] > 110; regions = []; tubes = []; keep = set()
    for name, (kind, a) in m.raw.items():
        group = m.meta[name][0]
        hidden = group == 11 and m.key not in SHOWN_MAG or name.startswith('under ')
        twin = any(b and b.get('y') == -a.get('y', 0) and {**b, 'y': a.get('y')} == a for _, b in m.raw.values())
        if hidden or FLAT.match(name) or a.get('y', 0) > 0 and not twin and name != 'crane latch': keep.add(name)     # LEFT-only pins and levers stay; the right's are in the drawing
        elif kind == 'lathe': keep.add(name); regions.append((group, 99, name, a['poly']))      # already its own shape: it only claims its pixels
        elif kind == 'prism' and a['y'] == 0: regions.append((group, a['hw'], name, a['poly']))
        elif kind == 'tube' and a['y'] == 0 and a['x1']-a['x0'] >= 2: tubes.append((group, a['r'], name, a))
    label = np.zeros(on.shape, int); names = []
    for group, hw, name, what in sorted(regions+tubes, key=lambda q: (q[0] != 0, q[1])):      # moving pieces and then the thicker part win a shared pixel
        im = Image.new('1', (g.W, g.H)); d = ImageDraw.Draw(im)
        if isinstance(what, dict): d.rectangle([what['x0'], what['v']-what['r'], what['x1']-1, what['v']+what['r']-1], fill=1)
        else: d.polygon([tuple(p) for p in what], fill=1)
        names.append(name); label[np.array(im) & on] = len(names)
    iy, ix = ndimage.distance_transform_edt(label == 0, return_distances=False, return_indices=True)
    label = np.where(on, label[iy, ix], 0)                                                    # no pixel of the drawing is left out
    ring = opening(m, on) & ~np.isin(label, [i for i, n in enumerate(names, 1) if m.meta[n][0] != 0])
    if ring.any():      # the metal round the trigger opening is thin, or its walls close the hole seen at an angle
        names.append('guard ring'); label[ring] = len(names); m.raw['guard ring'] = ('prism', dict(hw=1.6, y=0)); m.meta['guard ring'] = (0, True, np.zeros(3))
    drop = [n for n in g.parts if n not in keep]                                   # (bores too: the drawing has its own muzzle)
    old = {n: g.parts.pop(n) for n in drop}
    for n, o in old.items(): bpy_remove(o)
    wall = {}
    for i, name in enumerate(names, 1):
        mask = label == i
        if not mask.any(): continue
        group = m.meta[name][0]
        if group == 0: mask = ndimage.binary_dilation(mask) & on & (True if name == 'guard ring' else ~ring)        # still parts lap a pixel over their neighbours: no hairline gaps
        if name.startswith('front sight'):      # it reaches down into the barrel, or it floats a hair above it
            for _ in range(2): mask[1:] |= mask[:-1] & on[1:]
        kind, a = m.raw[name]
        if kind == 'lathe': continue
        px = g.A[mask][:, :3].astype(float); lum = px @ [.3, .59, .11]
        inner = px[(lum > 30) & (lum < np.percentile(lum, 80))]; col = tuple(np.median(inner if len(inner) else px, 0))
        if name == 'charging handle': g.add(name+' slot', slab(g, mask, 1.0), (16, 16, 20)); m.meta[name+' slot'] = (0, False, np.array((16, 16, 20), float))     # what shows when it runs back
        if kind == 'tube': g.tube(name, a['x0'], a['x1'], a['v'], a['r'], col, seg=max(a['seg'], 10))
        else: g.add(name, loft(g, mask, *m.loft[name]) if name in m.loft else slab(g, mask, a['hw']), col)
        m.meta[name] = (group, True, np.array(col, float))

def bpy_remove(o):
    import bpy
    bpy.data.objects.remove(o)
