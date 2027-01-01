"""A boss's body for Assets/Scripts/GameCore/LiveRig.cs: every corner follows two bones, by a weight, so a long neck bends in a curve.
python3 export_boss.py <painted.npz> <skin.png> <key>      writes Assets/Resources/Models/live_<key>_mesh.bytes and _skin.bytes
Bones: 0 chest, 1 pelvis (both turn about the waist), 2-4 neck, 5 head, 6 jaw, 7-9 tail, from 10 on four a leg (FR, FL, HR, HL: upper, lower, cannon, foot)."""
import sys, os, struct, shutil, math
import numpy as np
LIMB = ('FR', 'FL', 'HR', 'HL'); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/'); z = np.load(sys.argv[1]); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a)); K = float(z['k'])
v, part, moves, hinge = z['v'], z['part'], z['moves'], z['hinge']; S, N, T = z['J_spine'], z['J_neck'], z['J_tail']; soft = lambda q: float(np.clip(q, 0, 1) ** 2 * (3 - 2 * np.clip(q, 0, 1)))
def along(x, at, first, wide):
    """Where along a chain of bones a corner is: the bone it follows, the one before it and how much of that one is left."""
    i = int(np.searchsorted(at, x)); lo, hi = (at[i - 1] if i else -1e9), (at[i] if i < len(at) else 1e9)
    if i and x - lo < wide and (x - lo) <= (hi - x): return first + i, first + i - 1, .5 - .5 * soft((x - lo) / wide)
    if i < len(at) and hi - x < wide: return first + i, first + i + 1, .5 - .5 * soft((hi - x) / wide)
    return first + i, first + i, 0.
def bone(i):
    p, x = str(part[i]), v[i][0]
    if p[:-1] in LIMB: k = 10 + LIMB.index(p[:-1]) * 4 + int(p[-1]); return (k, k - 1, .5) if hinge[i] and p[-1] != '0' else (k, k, 0.)
    if p == 'jaw': return (6, 6, 0.) if moves[i] else (5, 5, 0.)
    if p == 'head': return 5, 5, 0.
    if p.startswith('tail'): q = along(-x, [-T[1][0], -T[2][0]], 7, 1.6 * K); return q if x < T[0][0] + 1.5 * K else (7, 1, .5)
    if p.startswith('neck'): bone_, other, w = along(x, [N[0][0], N[1][0], N[2][0]], 1, 5 * K); f = lambda q: 0 if q == 1 else q; return (5, 4, .5) if x > N[3][0] - 1.2 * K else (f(bone_), f(other), w)
    w = soft((x - S[0][0]) / (13 * K) + .5); return (0, 1, 1 - w) if w >= .5 else (1, 0, w)
put('ii', len(v), len(z['f'])); assert len(v) <= 2048 and len(z['f']) <= 4000; sac = z['sac'] if 'sac' in z else np.zeros(len(v), bool)
for i, q in enumerate(v): a, c, w = bone(i); put('fffBBBB', *q, a, c, round(w * 255), int(sac[i]))
for t, q in zip(z['f'], z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
h = z['head']; c, s = math.cos(h[3]), math.sin(h[3]); jaw = (h[0] + h[4] * c - h[5] * s, 0, h[2] + h[4] * s + h[5] * c); J = [S[0], S[0], N[0], N[1], N[2], N[3], jaw, T[0], T[1], T[2]] + [q for k in LIMB for q in z['J_' + k]]; put('f', K); put('i', len(J))
for q in J: put('3f', *map(float, q))
at = np.array([len(z['throat']) and z['throat']]).ravel(); tip = v[(part == 'head')][np.argmax(v[part == 'head'][:, 0])]; put('6f', *map(float, at), *map(float, tip))          # the throat, the nose
key = sys.argv[3]; open(OUT + f'live_{key}_mesh.bytes', 'wb').write(b); shutil.copy(sys.argv[2], OUT + f'live_{key}_skin.bytes'); print(len(b), 'bytes,', len(v), 'corners,', len(z['f']), 'triangles')
