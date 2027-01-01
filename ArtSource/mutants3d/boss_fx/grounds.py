"""The skins of the ground that breaks (GameCore/LiveElder.Ground.cs), one for each kind of floor the live bosses fight on: the floor's own picture in eight shades, the plain colours of what is under it, and the same burnt by acid.
<cave|concrete|sump|gallery>: the sump is the eel's converted deck.
python3 grounds.py      reads the maps' floors, writes Assets/Resources/Models/live_ground_<cave|concrete>_skin.bytes; laid out as live_elder_ground_skin.bytes (elder_gaunt/fx/export.py), with a second set of colours to the right of the first"""
import os
import numpy as np
from PIL import Image
RES = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/'); hx = lambda s: [tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) for c in s.split()]; LEVELS = [.40 + .84 * i / 7 for i in range(8)]
# 1 to 3 sides, 4 to 6 freshly broken edges, 7 raw, 8 to 10 the dark below, 11 and 12 the faint mark, 13 and 14 the medium one, 15 its brightest crumbs
EARTH = hx('2b2723 332e28 3a342d 6f6659 7d7364 8a7f6e 4a4239 0a0908 0e0c0b 13110f 554e44 5f574c 7c7264 8b8172 a39885'); CONC = hx('35342f 3f3e38 494841 8b897f 9b998e aeaca0 5b5a52 090a0a 0d0e0e 131414 66655e 716f67 8c8a80 9c998e bab6a8'); BURNT = hx('1c1d14 262819 32341f 6a6748 767350 827e58 474731 080a05 0c0f08 12160b 4a5f22 587326 7ba02e 95c038 c6ec62')
def grown(d):
    """The theatre's floor: tiles under the hive's resin, in smears, so a broken slab belongs on the bare floor and on the resin alike."""
    r = np.random.default_rng(4); f = np.zeros((128, 128)); y, x = np.mgrid[0:128, 0:128] / 128 * 2 * np.pi
    for k in range(1, 9): a, b, c, e = r.integers(-k, k + 1), r.integers(-k, k + 1), *r.uniform(0, 6.3, 2); f += np.sin(a * x + b * y + c) / k ** .7 + np.sin(b * x - a * y + e) / k ** .7
    f = np.clip((f / f.std() + .35) / .5, 0, 1)[..., None]; g = d.mean(2, keepdims=True) / d.mean(); amber = np.array((92, 62, 24)) * (.55 + .45 * g) * (.8 + .35 * f); return d * .86 * (1 - f * .82) + amber * f * .82
def skin(name, sheet, ground, own, change=lambda d: d):
    meta = {l.split()[0]: list(map(int, l.split()[1:5])) for l in open(RES + f'Sprites/{sheet}_meta.txt') if l.startswith(('g_', 'p_', 'f_'))}; x, y, w, h = meta[ground]; x, y, w, h = (x + w // 4, y + h // 3, 256, 256) if ground[0] in 'pf' else (x, y, w, h); d = np.asarray(Image.open(RES + f'Sprites/{sheet}.bytes').convert('RGB').crop((x, y, x + w, y + h)).resize((128, 128), Image.BOX), float); d = change(d); o = np.zeros((512, 512, 3))
    for i, k in enumerate(LEVELS):
        o[i // 4 * 128:i // 4 * 128 + 128, i % 4 * 128:i % 4 * 128 + 128] = d * k
        for s, pal in enumerate((own, BURNT)):
            for j, c in enumerate(pal): o[256 + j * 16:272 + j * 16, s * 128 + i * 16:s * 128 + i * 16 + 16] = np.array(c) * (k if j < 7 else 1.)
    p = RES + f'Models/live_ground_{name}_skin'; Image.fromarray(o.clip(0, 255).astype(np.uint8)).save(p + '.png'); os.replace(p + '.png', p + '.bytes'); print(name, d.mean((0, 1)).round())
if __name__ == '__main__': skin('gallery', 'skin_underground_labyrinth', 'f_sandfloor', hx('2b2116 33281b 3a2e20 6e5a3c 7d6747 8b7453 4a3a27 0a0806 0e0b08 130f0b 574731 614f37 7d6848 8d7654 a68f6b')); skin('sump', 'skin_sump', 'p_pit_1', hx('25292a 2c3132 343a3b 565d5e 626a6b 6f7778 3d4344 070808 0a0b0c 0f1111 454b4c 4d5455 5c6465 6a7273 828b8c')); skin('cave', 'skin_concrete_cave', 'g_cavefloor', EARTH); skin('concrete', 'skin_concrete_electric', 'g_concrete', CONC); skin('morgue', 'skin_concrete_electric', 'g_concrete', hx('2f2c24 3a352b 474034 7d7660 8f866c a29a7e 53492f 090908 0d0c0b 131210 5a5038 6a5d3e 85754e 9a8659 c0a468'), grown)
