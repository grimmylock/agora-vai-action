"""Height of every picture pixel of the Blender skin, for the height shadows (GameCore/HeightShadows.cs). Runs skin.py unchanged, with its painting step swapped for "write the height",
so the result has the same sprites and pivots. Grey value = height above the floor in map px. Writes Resources/Sprites/skin_blender_h.bytes + _h_meta.txt and nothing else.
Run:  python3.11 ArtSource/blender/heights.py <today's atlas dir>      (re-run after skin.py changes a model)"""
import os, sys, shutil, tempfile
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, '..', '..', 'Assets', 'Resources', 'Sprites')
tmp = tempfile.mkdtemp(); os.makedirs(f'{tmp}/Props')
src = open(f'{HERE}/skin.py', encoding='utf-8').read()
mark = '# ------------------------------------------------------------ build it all'
hook = '''def finish(col, n, z, a, *args, **kw):
    return np.dstack([np.repeat(np.clip(z / 255, 0, 1)[..., None], 3, -1) * a[..., None], a.astype(float)]), np.zeros(a.shape + (4,))
'''
assert mark in src and "OUT = os.path.join(HERE, '..', '..', 'Assets', 'Resources', 'Sprites')" in src
src = src.replace("OUT = os.path.join(HERE, '..', '..', 'Assets', 'Resources', 'Sprites')", f'OUT = {tmp!r}').replace(mark, hook + mark)
exec(compile(src, f'{HERE}/skin.py', 'exec'), {'__file__': f'{HERE}/skin.py', '__name__': 'skin'})
shutil.copy(f'{tmp}/skin_blender.bytes', f'{OUT}/skin_blender_h.bytes')
shutil.copy(f'{tmp}/skin_blender_meta.txt', f'{OUT}/skin_blender_h_meta.txt')
