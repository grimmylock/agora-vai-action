"""The other looks of a creature (VAR=1, 2 ... paint.py): only skins, the body and its unwrapping are the first look's.
python3 export_looks.py <live_<key>, e.g. live_maw> <first look painted.npz> <look 1 painted.npz> [<look 2> ...]      writes Assets/Resources/Models/<live_key>_skin1.bytes ... (the little Gaunt: _atlas1.bytes, his skin over the lines kept below it)"""
import sys, os
import numpy as np
from PIL import Image
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/'); key, first, *looks = sys.argv[1:]; uv = np.load(first)['uv']; at = OUT + key + ('_atlas' if os.path.exists(OUT + key + '_atlas.bytes') else '_skin'); base = np.array(Image.open(at + '.bytes').convert('RGBA'))
for i, p in enumerate(looks, 1):
    z = np.load(p); assert (z['uv'] == uv).all(), 'not the same unwrapping'; t = z['tex'].clip(0, 255).round().astype(np.uint8); a = base.copy(); q = t if at.endswith('_atlas') else t[::-1]; assert a.shape[1] == t.shape[1]
    if i == 1: d = np.abs(np.load(first)['tex'].astype(float) - a[:len(t), :, :3][::1 if at.endswith('_atlas') else -1]); print(key, 'first look against the skin in the game:', d[np.load(first)['tex'].sum(-1) > 0].mean().round(2))
    a[:len(t), :, :3] = q; Image.fromarray(a, 'RGBA').save(at + f'{i}.bytes', 'PNG')
print(len(looks), 'more looks')
