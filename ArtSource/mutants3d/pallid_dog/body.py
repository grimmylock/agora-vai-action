"""The Pallid Prowler, a plain body: one closed skin of 400 to 800 triangles, made of rings, as a starved dog is built. Everything finer is paint.
/tmp/bl/bin/python body.py <out.npz>      v corners, f triangles, part (the piece of body each corner was made for). x forward, y to his left, z up; 32 = one tile"""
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
def bridge(a, b):
    """Close the gap between two loops of different counts, always taking the shorter diagonal."""
    A, B = [v.co for v in a], [v.co for v in b]; n, m = len(a), len(b); ca, cb = sum(A, A[0] * 0) / n, sum(B, B[0] * 0) / m; s = min(range(m), key=lambda k: ((B[k] - cb).normalized() - (A[0] - ca).normalized()).length); i = j = 0
    if sum(((B[(s + round(k * m / n)) % m] - cb).normalized() - (A[k] - ca).normalized()).length for k in range(n)) > sum(((B[(s - round(k * m / n)) % m] - cb).normalized() - (A[k] - ca).normalized()).length for k in range(n)): b = [b[(s - k) % m] for k in range(m)]
    else: b = [b[(s + k) % m] for k in range(m)]
    while i < n or j < m:
        if j >= m or (i < n and (a[(i + 1) % n].co - b[j % m].co).length <= (b[(j + 1) % m].co - a[i % n].co).length): face(a[i % n], a[(i + 1) % n], b[j % m]); i += 1
        else: face(a[i % n], b[(j + 1) % m], b[j % m]); j += 1
def ring6(c, a, b, tilt, part, s=1, roll=0):
    """Round a leg: a fore and aft, b sideways, tilt in degrees off level, roll lifts its outer edge."""
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def leg(rings, foot, hole, name, s):
    R = [ring6(c, a, b, t, f'{name}{k}', s, *roll) for c, a, b, t, k, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in ((rings[0][0][0] + .4, rings[0][0][1], rings[0][0][2] + 1.2), rings[1][0], rings[3][0], foot)]; HINGE.update(R[1] + R[3]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    # a paw: heel, then four toes with a cleft between each two; a row along the top, a row on the ground
    x0, y0, z0 = foot; toes = ((-1.0, .62), (.85, 1.22), (.75, .70), (1.95, .60), (1.15, 0), (1.95, -.60), (.75, -.70), (.85, -1.22), (-1.0, -.62)); top = [put((x0 + fx - (.45 if i in (1, 3, 5, 7) else .30 if 0 < i < 8 else -.1), y0 * s + fy * .86, (1.25 if i in (0, 8) else .72 if i in (1, 3, 5, 7) else .60)), name + '3') for i, (fx, fy) in enumerate(toes)]; sole = [put((x0 + fx, y0 * s + fy, 0), name + '3') for fx, fy in toes]; bridge(R[-1], top); loft(top, sole); face(*sole)
# ---- trunk, tail end to neck: x, spine, upper edge, widest, lower edge, belly
T = [ring8(-12.6, 17.0, (1.4, 16.7), (2.2, 15.4), (1.4, 14.0), 13.6, 'trunk'),
     ring8(-10.6, 18.5, (2.2, 18.2), (3.1, 16.2), (2.0, 14.0), 13.7, 'trunk'),                  # croup
     ring8(-7.8, 19.6, (2.7, 19.7), (2.9, 16.6), (1.7, 14.7), 14.4, 'trunk'),                   # hip bones push up under the skin
     ring8(-5.6, 20.2, (1.5, 19.2), (2.0, 17.1), (1.3, 15.2), 14.9, 'trunk'),                   # the loin, hollow
     ring8(-3.4, 20.3, (1.8, 19.2), (2.9, 16.7), (1.8, 14.1), 13.7, 'trunk'),                   # three ribs, a bump and a dip each
     ring8(-2.3, 20.2, (1.8, 19.1), (2.6, 16.4), (1.7, 13.5), 13.1, 'trunk'),
     ring8(-1.1, 20.1, (2.1, 19.1), (3.4, 16.2), (2.2, 12.8), 12.3, 'trunk'),
     ring8(.1, 20.0, (1.9, 19.0), (3.0, 16.0), (2.1, 12.4), 11.8, 'trunk'),
     ring8(1.3, 20.0, (2.2, 19.1), (3.8, 15.8), (2.5, 11.8), 11.1, 'trunk'),
     ring8(3.0, 20.1, (2.0, 20.0), (3.8, 16.0), (2.7, 11.5), 10.6, 'trunk'),                   # behind the shoulder
     ring8(5.4, 20.2, (1.9, 21.0), (4.0, 16.8), (2.8, 11.6), 10.6, 'trunk'),                   # withers: the blades stand a little above the spine
     ring8(8.0, 19.3, (1.9, 18.9), (3.7, 15.9), (2.4, 12.4), 11.3, 'trunk', .6),
     ring8(10.2, 17.2, (1.8, 16.6), (2.8, 14.0), (1.8, 11.6), 10.9, 'neck', .3)]               # thick neck, out of a deep chest
FORE, HIND = (9, 10), (0, 1)
for k, (a, b) in enumerate(zip(T, T[1:])): loft(a, b, (1, 2, 5, 6) if k in FORE + HIND else ())
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
for s in (1, -1):
    n = 'L' if s > 0 else 'R'
    leg([((6.0, 3.6, 14.3), 2.2, 1.25, 4, 0, 44), ((3.7, 4.15, 11.2), 1.45, 1.15, 0, 1, 12), ((4.4, 4.4, 7.9), 1.1, .9, 10, 1), ((5.2, 4.6, 4.4), .85, .8, 0, 2), ((5.8, 4.7, 2.0), .72, .72, -8, 2)], (6.2, 4.75, 1.3), hole(9, s > 0), 'F' + n, s)
    leg([((-9.3, 3.05, 14.9), 2.5, 1.3, 14, 0, 50), ((-7.6, 3.65, 10.9), 1.85, 1.2, -6, 1, 12), ((-9.9, 3.85, 8.3), 1.2, .9, -38, 1), ((-12.3, 3.95, 5.7), .95, .75, -22, 2), ((-12.0, 4.05, 2.2), .72, .68, 2, 2)], (-11.6, 4.1, 1.3), hole(0, s > 0), 'H' + n, s)
# ---- tail: thin, let down
def ring4(c, r, tilt, part): t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); c = np.array(c, float); return [put(c + u * r, part), put(c + (0, r, 0), part), put(c - u * r, part), put(c - (0, r, 0), part)]
tail = [ring4((-13.6, 0, 16.6), .85, 60, 'tail0'), ring4((-15.5, 0, 14.8), .6, 45, 'tail0'), ring4((-16.9, 0, 12.2), .48, 25, 'tail1'), ring4((-17.7, 0, 9.6), .36, 10, 'tail2')]; bridge(T[0], tail[0]); [loft(a, b) for a, b in zip(tail, tail[1:])]; tip = put((-18.7, 0, 7.8), 'tail2'); [face(tail[-1][i], tail[-1][(i + 1) % 4], tip) for i in range(4)]
# ---- head: x runs from the back of the skull to the nose, h up from the mouth line; hung on the neck, tipped down
HO, HA = np.array((12.8, 0, 11.7)), math.radians(-12)
def H(x, y, h): return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, blade, wide, low, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in (blade, wide, low)] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in (low, wide, blade)]
throat = hring(-.4, 2.7, (1.5, 2.3), (2.3, .3), (1.5, -1.9), -2.6); skull = hring(1.7, 3.2, (1.9, 3.0), (2.9, .9), (1.6, -1.7), -2.2)
cheek = hring(3.6, 2.5, (1.0, 2.1), (1.95, -.3), (1.4, -1.8), -2.1)                              # the corner of the mouth is as far back as the eye
loft(T[-1], throat); loft(throat, skull, (0, 7)); loft(skull, cheek, (1, 6))
for s in (1, -1):                                                                                # an eye sits in a hollow under the brow
    pit = put(H(3.0, .95 * s, 1.2), 'head'); i, j = (1, 2) if s > 0 else (7, 6); q = [skull[i], skull[j], cheek[j], cheek[i]]; [face(q[k], q[(k + 1) % 4], pit) for k in range(4)]
for a, b, s in ((0, 1, 1), (0, 7, -1)):                                                          # an ear grows out of the skin between spine and side
    tip = put(H(-.7, 3.7 * s, 3.8), 'head'); q = [throat[a], throat[b], skull[b], skull[a]]; [face(q[i], q[(i + 1) % 4], tip) for i in range(4)]
gape = put(H(4.4, 0, -.9), 'head'); OPEN = math.radians(-52); JO = np.array((3.2, -.5))
def J(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
# the roof and the tongue bulge past the lips: that is what glows
up = [[cheek[0], cheek[1], cheek[2], gape, cheek[6], cheek[7]]] + [[put(H(x, 0, t), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head')] for x, t, y1, h1, y2, h2, p in ((5.2, 1.75, .85, 1.45, 1.5, -.35, -1.0), (8.0, 1.5, .85, 1.25, 1.35, -.45, -.9))]
dn = [[cheek[2], cheek[3], cheek[4], cheek[5], cheek[6], gape]] + [[put(J(x, y1, h1), 'jaw'), put(J(x, y2, h2), 'jaw'), put(J(x, 0, b), 'jaw'), put(J(x, -y2, h2), 'jaw'), put(J(x, -y1, h1), 'jaw'), put(J(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in ((5.2, 1.35, -.4, .95, -1.7, -1.95, .45), (7.7, 1.05, -.35, .7, -1.35, -1.5, .25))]
for L in (up, dn): [loft(a, b) for a, b in zip(L, L[1:])]
INNER.update([gape] + [r[3] for r in up[1:]] + [r[5] for r in dn[1:]])
nose = put(H(8.7, 0, .8), 'head'); chin = put(J(8.2, 0, -.8), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % 6], c) for i in range(6)]
[bm.verts.remove(v) for v in bm.verts[:] if not v.link_faces]                                   # the point in the middle of each leg's opening
bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=bm.faces, quad_method='SHORT_EDGE'); bm.verts.index_update()
for v, n in ((T[10][1], 'bL'), (T[10][7], 'bR'), (T[9][1], 'bL'), (T[9][7], 'bR')): PART[v] = n                    # the tops of the shoulder blades ride with the front legs
open_ = [e for e in bm.edges if len(e.link_faces) != 2]; seen, st = set(), [bm.verts[:][0]]
while st: v = st.pop(); seen.add(v) or st.extend(w for e in v.link_edges for w in e.verts if w not in seen)
print('TRIANGLES', len(bm.faces), 'CORNERS', len(bm.verts), 'volume', round(bm.calc_volume(signed=True)))
assert not open_, f'the skin has {len(open_)} open edges'
assert len(seen) == len(bm.verts), 'more than one piece'
assert 400 <= len(bm.faces) <= 800 and bm.calc_volume(signed=True) > 0
np.savez(sys.argv[1], v=np.array([v.co[:] for v in bm.verts]), f=np.array([[v.index for v in f.verts] for f in bm.faces]), part=np.array([PART[v] for v in bm.verts]), hinge=np.array([v in HINGE for v in bm.verts]), inner=np.array([v in INNER for v in bm.verts]), tips=np.array([v in (nose, chin) for v in bm.verts]), head=np.array([*HO, HA, *JO, OPEN]), throat=np.array(gape.co[:]), **{'J_' + k: np.array(j) for k, j in JOINT.items()})
