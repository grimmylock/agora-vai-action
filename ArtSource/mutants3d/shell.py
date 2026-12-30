"""Building a creature as one closed skin: rings of corners, joined. Needs Blender's Python (/tmp/bl/bin/python)."""
import sys, math
import numpy as np, bpy, bmesh          # bpy first: bmesh lives inside it
bm = bmesh.new(); PART = {}; JOINT = {}
INNER = set()          # the roof of the mouth, the tongue and the throat
def put(p, part): v = bm.verts.new(p); PART[v] = part; return v
HINGE = set()          # corners in a ring round a joint: they turn half with the bone above, half with the bone below
def face(*v): return bm.faces.new(v)
def ring8(x, top, blade, wide, low, bottom, part, lean=0):
    """Round the trunk: spine, then on each side the upper edge, the widest point and the lower edge (y, z), then the breastbone. lean: how far the bottom sits ahead of the top."""
    at = lambda y, z: put((x + lean * (top - z) / max(top - bottom, .1), y, z), part); L = [at(*blade), at(*wide), at(*low)]; R = [at(-y, z) for y, z in (low, wide, blade)]; return [at(0, top)] + L + [at(0, bottom)] + R
def loft(a, b, skip=()):
    for i in range(len(a)):
        if i not in skip: j = (i + 1) % len(a); face(a[i], a[j], b[j], b[i])
def bridge(a, b, out=None):
    """Close the gap between two loops of different counts, taking the shorter diagonal, neither loop running far ahead of the other.
    out: (which way loop a faces, which way b does), when the line between their middles does not say it."""
    A, B = [v.co for v in a], [v.co for v in b]; n, m = len(a), len(b); ca, cb = sum(A, A[0] * 0) / n, sum(B, B[0] * 0) / m; s = min(range(m), key=lambda k: ((B[k] - cb).normalized() - (A[0] - ca).normalized()).length); i = j = 0
    # both loops must run the same way round the line that joins them, or the limb turns inside out
    way = lambda L, c, o: sum(((L[k] - c).cross(L[(k + 1) % len(L)] - c) for k in range(len(L))), L[0] * 0).dot(type(ca)(o) if o is not None else cb - ca)
    if way(A, ca, out and out[0]) * way(B, cb, out and out[1]) < 0: b = [b[(s - k) % m] for k in range(m)]
    else: b = [b[(s + k) % m] for k in range(m)]
    while i < n or j < m:
        if j >= m or (i < n and i / n - j / m < .3 and (j / m - i / n > .3 or (a[(i + 1) % n].co - b[j % m].co).length <= (b[(j + 1) % m].co - a[i % n].co).length)): face(a[i % n], a[(i + 1) % n], b[j % m]); i += 1
        else: face(a[i % n], b[(j + 1) % m], b[j % m]); j += 1
def square(line):
    """For a tail given as (middle, radius, tilt, ...): the tilt that sets each slice square across it (degrees), worked out from its middles."""
    C = [np.array(q[0], float) for q in line]; return [(q[0], q[1], math.degrees(math.atan2(-d[0], d[2])), *q[3:]) for q, d in zip(line, [C[min(i + 1, len(C) - 1)] - C[max(i - 1, 0)] for i in range(len(C))])]
def finish(path, most, **extra):
    """Turn the skin right side out, cut it into triangles, make sure it is one closed piece of the right size, and save it."""
    [bm.verts.remove(v) for v in bm.verts[:] if not v.link_faces]                                   # the point in the middle of each leg's opening
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
    if bm.calc_volume(signed=True) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)          # (consistent, but turned inside)
    bmesh.ops.triangulate(bm, faces=bm.faces, quad_method='SHORT_EDGE'); bm.verts.index_update()
    open_ = [e for e in bm.edges if len(e.link_faces) != 2]; seen, st = set(), [bm.verts[:][0]]
    while st: v = st.pop(); seen.add(v) or st.extend(w for e in v.link_edges for w in e.verts if w not in seen)
    print('TRIANGLES', len(bm.faces), 'CORNERS', len(bm.verts), 'volume', round(bm.calc_volume(signed=True)))
    for e in open_[:8]: print('BAD EDGE', len(e.link_faces), [(PART[v], tuple(round(c, 1) for c in v.co)) for v in e.verts])
    assert not open_, f'the skin has {len(open_)} open edges'
    assert len(seen) == len(bm.verts), 'more than one piece'
    assert 400 <= len(bm.faces) <= most and bm.calc_volume(signed=True) > 0
    # inside out? step a hair off each face: a limb that was joined on wrongly has its faces looking inward
    from mathutils.bvhtree import BVHTree
    from mathutils import Vector
    bm.normal_update(); tree = BVHTree.FromBMesh(bm); wrong = {}
    for f in bm.faces:
        if f.calc_area() < .3 or any(v in INNER for v in f.verts): continue
        o, d, n = f.calc_center_median() + f.normal * 1e-3, Vector((.213, .377, .901)).normalized(), 0
        while n < 60:
            hit = tree.ray_cast(o, d)[0]
            if hit is None: break
            n += 1; o = hit + d * 1e-3
        k = PART[f.verts[0]]; w = wrong.setdefault(k, [0, 0]); w[0] += n % 2; w[1] += 1
    bad = {k: w for k, w in wrong.items() if w[1] > 5 and w[0] > .5 * w[1]}
    assert not bad, f'inside out: {bad}'
    np.savez(path, v=np.array([v.co[:] for v in bm.verts]), f=np.array([[v.index for v in f.verts] for f in bm.faces]), part=np.array([PART[v] for v in bm.verts]), hinge=np.array([v in HINGE for v in bm.verts]), inner=np.array([v in INNER for v in bm.verts]), **{'J_' + k: np.array(j) for k, j in JOINT.items()}, **{k: np.array([v in q for v in bm.verts]) if isinstance(q, set) else np.array([q.get(v, -1) for v in bm.verts]) if isinstance(q, dict) else np.array(q) for k, q in extra.items()})
def scale(path, long):
    """Bring a saved body to its length in tiles, tail not counted; k: how much it grew (the painters work at the size it was drawn)."""
    z = dict(np.load(path)); body = ~np.char.startswith(z['part'], 'tail'); k = long * 32 / np.ptp(z['v'][body][:, 0]); z['v'] *= k; z['throat'] = z['throat'] * k; [z.__setitem__(q, z[q] * k) for q in z if q.startswith('J_')]; h = z['head'].astype(float); h[[i for i in range(len(h)) if i not in (3, 6)]] *= k; z['head'] = h; z['k'] = k; np.savez(path, **z); print('SIZE in tiles: long, wide, high', (np.ptp(z['v'][body], axis=0) / 32).round(2), 'with the tail', round(np.ptp(z['v'][:, 0]) / 32, 2))
