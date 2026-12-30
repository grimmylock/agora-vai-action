"""The Blind Maw as a model the game poses itself (Assets/Scripts/GameCore/LiveMaw.cs).
python3 export_maw.py <painted.npz> <maw_skin.png>      writes Assets/Resources/Models/live_maw_mesh.bytes and live_maw_skin.bytes
Corners with the bone each follows and whether it sits on the ring round a joint; triangles with their place on the skin; the four legs' joints; the hinges of the two jaws; the scale it was built at."""
import sys, os, struct, shutil
import numpy as np
LIMB = ('FR', 'FL', 'HR', 'HL'); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/')
z = np.load(sys.argv[1]); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a))
def bone(p, moves):          # 0 trunk, 1 neck, 2 skull, 3 upper jaw, 4 lower jaw, then four a leg
    if p[:-1] in LIMB: return 5 + LIMB.index(p[:-1]) * 4 + int(p[-1])
    return {'neck': 1, 'head': 3 if moves else 2, 'jaw': 4 if moves else 2}.get(p, 0)
put('ii', len(z['v']), len(z['f']))
for v, p, m, h in zip(z['v'], z['part'], z['moves'], z['hinge']): put('fffBB', *v, bone(str(p), bool(m)), int(h))
for t, q in zip(z['f'], z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
for k in LIMB: put('12f', *z['J_' + k].ravel())
h = z['head']; put('5f', h[0], h[1], h[3], h[4], float(z['k'])); open(OUT + 'live_maw_mesh.bytes', 'wb').write(b); shutil.copy(sys.argv[2], OUT + 'live_maw_skin.bytes'); print(len(b), 'bytes,', len(z['v']), 'corners,', len(z['f']), 'triangles')
