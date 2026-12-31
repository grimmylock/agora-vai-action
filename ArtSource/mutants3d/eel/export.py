"""The eel for the game (GameCore/LiveEel.cs): python3 export.py <folder with h0..h3.png, b0..b3.png and h.npz>      writes Assets/Resources/Models/live_eel_head_mesh/_skin(1..3).bytes and live_eel_body_skin(1..3).bytes. Bones: 0 skull, 1 the lower jaw."""
import sys, os, struct, shutil
import numpy as np
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'); D = sys.argv[1]; z = np.load(D + '/h.npz'); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a)); keep = ~z['cap'][z['f']].any(1); z = dict(z); z['f'], z['uv'] = z['f'][keep], z['uv'][keep]; put('ii', len(z['v']), len(z['f']))          # (without the lid at the neck: the body begins there)
for q, m in zip(z['v'], z['moves']): k = 1 if m else 0; put('fffBBBB', *q, k, k, 0, 0)
for t, q in zip(z['f'], z['uv']): put('HHH', *map(int, t)); put('6f', *q.ravel())
put('f', 1.); put('i', 2); put('3f', 0, 0, 0); put('3f', z['head'][4], 0, z['head'][5]); put('6f', *z['throat'], 115.5, 0, 3.5); open(OUT + 'live_eel_head_mesh.bytes', 'wb').write(b)
for i in range(4): shutil.copy(f'{D}/h{i}.png', OUT + f'live_eel_head_skin{i or ""}.bytes'); shutil.copy(f'{D}/b{i}.png', OUT + f'live_eel_body_skin{i or ""}.bytes')
print(len(b), 'bytes', len(z['v']), 'corners')
