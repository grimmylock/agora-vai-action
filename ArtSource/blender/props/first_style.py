"""The wear of Yan's first preview (first_preview.py), on skin.py's builders. A starting point, not a finished match.
Run from the repo root:  python3.11 <this file> <today's atlas dir> <out.png>
Columns: today's sprite | Taken as built | first-preview wear | the same without the 3 map px blots."""
import os, sys
from PIL import Image, ImageDraw
OUTPNG = sys.argv[2]; __file__ = os.path.abspath('ArtSource/blender/skin.py'); HERE = os.path.dirname(__file__)
exec(open(__file__).read().split('# ------------------------------------------------------------ build it all')[0])
taken_finish = finish
BLOTS = True

def preview_finish(col, n, z, a, seed, outline=True, grime=1.0, ao=True, rim=.55, grain=2, blots=True):
    """grain = picture px per MAP px (2). Numbers from first_preview.py."""
    h, w = a.shape; g = np.random.default_rng(seed)
    cell = lambda ch, cw: np.kron(g.random((h // ch + 2, w // cw + 2)), np.ones((ch, cw)))[:h, :w]
    wear = np.where(cell(grain, grain) > .9, .86, 1.0) * np.where(cell(7 * grain, grain) > .86, .88, 1.0)     # 1 map px flecks; 1 x 7 vertical streaks
    if BLOTS: wear = wear * np.where(cell(3 * grain, 3 * grain) > .72, .84, 1.0)                                # 3 x 3 blots
    col = col * wear[..., None]
    p = np.pad(a, 1, constant_values=True); edge = a & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:])
    col = np.where(edge[..., None], col * .55, col)                                                             # own-colour dark edge
    return (np.dstack([np.clip(col, 0, 1), a.astype(float)]), normals_png(n, a))

def one(name, build, mode):
    global finish, BLOTS, VAR
    finish = taken_finish if mode == 0 else preview_finish; BLOTS = mode == 1; VAR = 0; PACK.clear()
    sprite(name, build, 2); c = PACK[-1][1]
    return Image.fromarray((c * 255 + .5).astype(np.uint8), 'RGBA')

rows = [('p_crate_0', b_crate), ('p_rustbarrel_0', b_barrel), ('p_stash_footlocker_0', b_footlocker(False))]
cw, ch, z = 56, 64, 6
sheet = Image.new('RGBA', (cw * 4 * z, len(rows) * ch * z + 30), (83, 71, 55, 255)); d = ImageDraw.Draw(sheet)
for i, t in enumerate(('today', 'Taken as built', 'first-preview wear', 'no blots')): d.text((i * cw * z + 10, 8), t, fill=(255, 255, 255))
for r, (name, build) in enumerate(rows):
    x, y, w, h, *_, sc = META[name]; old = Image.fromarray(today(name)); old = old.resize((old.width * 2 // sc, old.height * 2 // sc), 0)
    for i, im in enumerate([old] + [one(name, build, m) for m in (0, 1, 2)]):
        big = im.resize((im.width * z, im.height * z), 0); sheet.alpha_composite(big, (i * cw * z + 20, 30 + (r + 1) * ch * z - big.height - 10))
sheet.save(OUTPNG); print('wrote', OUTPNG)
