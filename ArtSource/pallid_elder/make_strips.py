"""The Pallid Elder's walk and idle frames for the exporter (ArtSource/export_boss_clips.py), from the Pixel Lab frames in pixellab_skel/ and the chosen picture.
Cleans each frame (a piece cut off from the body by a gap, such as a detached drool drip, is removed), pads all frames to ONE canvas (the union of their silhouettes, the lowest pixel 6 px above the bottom: the exporter's convention),
and writes bosses_v3/pallid_elder/{walk,idle,hurt,beam,howl,death}/f_*.png (the walk's 9th frame repeats the first: the exporter drops a loop's last frame). Run: python3 ArtSource/pallid_elder/make_strips.py && python3 ArtSource/export_boss_clips.py"""
import glob, os
import numpy as np
from PIL import Image
from scipy import ndimage as ndi
H = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(H, '..', 'mutants_anim', 'bosses_v3', 'pallid_elder')
def clean(im, min_keep=40):
    a = np.array(im.convert('RGBA')); m = a[..., 3] >= 128; lab, n = ndi.label(m, structure=np.ones((3, 3)))
    if n > 1:
        sizes = ndi.sum(m, lab, range(1, n + 1)); keep = {i + 1 for i, s in enumerate(sizes) if s >= min_keep}
        for i in range(1, n + 1):
            if i not in keep: a[lab == i] = 0
    a[..., 3] = np.where(a[..., 3] >= 128, 255, 0); a[a[..., 3] == 0] = 0; return Image.fromarray(a, 'RGBA')
def load(d, pat='f_0?.png'): return [clean(Image.open(f)) for f in sorted(glob.glob(os.path.join(H, d, pat)))]
walk = load('pixellab_skel')
CLIPS = {'hurt': load('pixellab_hurt'), 'beam': load('pixellab_beam'), 'howl': load('pixellab_howl'), 'death': load('pixellab_death')[:5]}     # 2026-12-04: death = frames 1-5 only (Yan: 6-8 do not fit)
stand = clean(Image.open(os.path.join(H, 'concepts', 'cand3_seed31.png')))
allims = walk + [stand] + [i for v in CLIPS.values() for i in v]
x0 = min(np.where(np.array(i)[..., 3].any(0))[0].min() for i in allims); x1 = max(np.where(np.array(i)[..., 3].any(0))[0].max() for i in allims)
y0 = min(np.where(np.array(i)[..., 3].any(1))[0].min() for i in allims); y1 = max(np.where(np.array(i)[..., 3].any(1))[0].max() for i in allims)
w = (x1 - x0 + 1) + 8; w += w % 2; h = (y1 - y0 + 1) + 6 + 4
def put(im): c = Image.new('RGBA', (w, h), (0, 0, 0, 0)); c.alpha_composite(im.crop((x0, y0, x1 + 1, y1 + 1)), (4, 4)); return c
for d in ['walk', 'idle'] + list(CLIPS): os.makedirs(os.path.join(OUT, d), exist_ok=True)
for i, im in enumerate(walk): put(im).save(os.path.join(OUT, 'walk', 'f_%02d.png' % i))
put(walk[0]).save(os.path.join(OUT, 'walk', 'f_08.png'))
for i in range(9): put(stand).save(os.path.join(OUT, 'idle', 'f_%02d.png' % i))
for name, fr in CLIPS.items():
    for f in glob.glob(os.path.join(OUT, name, 'f_*.png')): os.remove(f)
    for i, im in enumerate(fr): put(im).save(os.path.join(OUT, name, 'f_%02d.png' % i))
put(stand).save(os.path.join(OUT, 'stand.png')); print('canvas', w, h, {k: len(v) for k, v in CLIPS.items()})
