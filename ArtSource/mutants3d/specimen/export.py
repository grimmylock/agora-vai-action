"""The Specimen for the game (GameCore/LiveSpecimen.cs): python3 export.py <painted.npz> <key> <skin0.png> [<skin1.png> ...]      writes Assets/Resources/Models/live_<key>_mesh.bytes and _skin(1..).bytes, as LiveRig reads them."""
import sys, os, struct, shutil
import numpy as np
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'); z = np.load(sys.argv[1]); key = sys.argv[2]; b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a)); v, f = z['v'], z['f']; assert len(v) < 2950 and len(f) < 4950
put('ii', len(v), len(f)); body = np.zeros(len(v), bool); body[np.unique(f[z['tagt'] == 0])] = True
for q, i, j, w, s in zip(v, z['a'], z['b'], z['w'], body): put('fffBBBB', *q, int(i), int(j), round(w * 255), int(s))
for t, q in zip(f, z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
put('f', 1.); put('i', len(z['J'])); [put('3f', *q) for q in z['J']]; put('6f', *[0.] * 6); open(OUT + f'live_{key}_mesh.bytes', 'wb').write(b); np.savetxt(OUT + f'live_{key}_eyes.txt', np.c_[z['eyes3'], z['way']], '%.4f')
for i, q in enumerate(sys.argv[3:]): shutil.copy(q, OUT + f'live_{key}_skin{i or ""}.bytes')
print(key, len(b), 'bytes', len(v), 'corners', len(f), 'triangles', len(sys.argv) - 3, 'skins')
