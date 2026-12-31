"""As export_boss.py, for the Orderly: two arms with saws (bones 26 to 31: AR upper, lower, saw; AL the same), the pole (7) and the two wings of the body bag (8 left, 9 right) in the place of a tail.
python3 export_boss2.py <painted.npz> <skin.png> <skin with the bag burst.png> <key>"""
import sys, os, struct, shutil, math
import numpy as np
LIMB = ('FR', 'FL', 'HR', 'HL'); ARM = ('AR', 'AL'); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/'); z = np.load(sys.argv[1]); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a)); K = float(z['k']); v, part, hinge = z['v'], z['part'], z['hinge']; S, N, T = z['J_spine'], z['J_neck'], z['J_tail']; soft = lambda q: float(np.clip(q, 0, 1) ** 2 * (3 - 2 * np.clip(q, 0, 1)))
def bone(i):
    p, x, h = str(part[i]), v[i][0], v[i][2]
    if p[:-1] in LIMB: k = 10 + LIMB.index(p[:-1]) * 4 + int(p[-1]); return (k, k - 1, .5) if hinge[i] and p[-1] != '0' else (k, k, 0.)
    if p[:-1] in ARM: k = 26 + ARM.index(p[:-1]) * 3 + min(int(p[-1]), 2); return (k, k - 1, .5) if hinge[i] and p[-1] != '0' else (k, k, 0.)
    if p == 'pole': return 7, 7, 0.
    if p.startswith('wing'): return 8 + (p[-1] == 'R'), 1, 0.
    if p == 'head': return 5, 5, 0.
    if p.startswith('neck'): t = soft((N[0][2] - h) / (N[0][2] - N[3][2])); return (0, 2, t) if t < .5 else (2, 0, 1 - t)
    w = soft((x - S[0][0]) / (22 * K) + .5); return (0, 1, 1 - w) if w >= .5 else (1, 0, w)
put('ii', len(v), len(z['f'])); assert len(v) <= 2048 and len(z['f']) <= 4000
for i, q in enumerate(v): a, c, w = bone(i); put('fffBBBB', *q, a, c, round(w * 255), int(z['bag'][i]))
for t, q in zip(z['f'], z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
J = [S[0], S[0], N[0], N[1], N[2], N[3], N[3], T[0], T[1], T[2]] + [q for k in LIMB for q in z['J_' + k]] + [q for k in ARM for q in z['J_' + k][:3]]; put('f', K); put('i', len(J)); [put('3f', *map(float, q)) for q in J]; put('6f', *map(float, z['throat']), *map(float, z['J_AR'][3]))          # the mouth; the tip of the right saw
key = sys.argv[4]; open(OUT + f'live_{key}_mesh.bytes', 'wb').write(b); shutil.copy(sys.argv[2], OUT + f'live_{key}_skin.bytes'); shutil.copy(sys.argv[3], OUT + f'live_{key}_skin1.bytes'); print(len(b), 'bytes,', len(v), 'corners,', len(z['f']), 'triangles')
