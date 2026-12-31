"""A four-legged one as a model the game poses itself (Assets/Scripts/GameCore/LiveProwler.cs).
python3 export_prowler.py <painted.npz> <skin.png> <key, e.g. veil_prowler>      writes Assets/Resources/Models/live_<key>_mesh.bytes and _skin.bytes
As export_maw.py (corners with their bone, triangles with their place on the skin, the legs' joints, the jaw's hinge, the scale), then: where trunk, neck and back half turn, the tail's joints, and every quill's tip with the point it turns about."""
import sys, os, struct, shutil, math
import numpy as np
LIMB = ('FR', 'FL', 'HR', 'HL'); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/'); z = np.load(sys.argv[1]); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a)); K = float(z['k'])
NAMED = dict(neck=1, head=2, bL=21, bR=22, tail0=23, tail1=24, tail2=25, hind=26)          # 0 trunk, 4 the lower jaw, from 5 on four a leg
def bone(p, moves, digit=-1): return 27 + digit if digit >= 0 else 5 + LIMB.index(p[:-1]) * 4 + int(p[-1]) if p[:-1] in LIMB else (4 if moves else 2) if p == 'jaw' else NAMED.get(p, 0)
put('ii', len(z['v']), len(z['f'])); assert len(z['v']) <= 2048 and len(z['f']) <= 4000
digits = z['digit'] if 'digit' in z else np.full(len(z['v']), -1)          # (the Elder's fingers: 27 on, fifteen a hand)
for v, p, m, h, d in zip(z['v'], z['part'], z['moves'], z['hinge'], digits): put('fffBB', *v, bone(str(p), bool(m), int(d)), int(h))
for t, q in zip(z['f'], z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
for k in LIMB: put('12f', *z['J_' + k].ravel())
h = z['head']; c, s = math.cos(h[3]), math.sin(h[3]); put('5f', h[0], h[2], h[0] + h[4] * c - h[5] * s, h[2] + h[4] * s + h[5] * c, K)
put('9f', *z['J_spine'].ravel()); put('12f', *(z['J_tail'].ravel() if 'J_tail' in z else [0.] * 12)); tips = np.flatnonzero(z['quill']) if 'quill' in z else []; put('i', len(tips))
for i in tips: near = np.setdiff1d(z['f'][(z['f'] == i).any(1)], [i]); put('H3f', int(i), *z['v'][near].mean(0))
if 'J_digits' in z: put('i', len(z['J_digits'])); put('90f', *z['J_digits'].ravel())
key = sys.argv[3]; open(OUT + f'live_{key}_mesh.bytes', 'wb').write(b); shutil.copy(sys.argv[2], OUT + f'live_{key}_skin.bytes'); print(len(b), 'bytes,', len(z['v']), 'corners,', len(z['f']), 'triangles,', len(tips), 'quills')
