"""Every prop into the one sheet the game's Blender switch loads on every map (WorldArt.Skin.cs): skin_furniture{,_n}.bytes + _meta.txt.
Render the batches first (python batch_NN.py Tools/render/_render), then: python pack_game.py"""
import glob, os
from PIL import Image
P = os.path.dirname(os.path.abspath(__file__)); R = os.path.abspath(f'{P}/../../..'); RAW = os.environ.get('PROPS_RAW', R + '/Tools/render/_render/props'); OUT = R + '/Assets/Resources/Sprites/skin_furniture'; W = 2048
pics = {}
for m in sorted(glob.glob(RAW + '/*/meta.txt')):
    for l in open(m): n, *f = l.split(); pics[n] = (Image.open(f'{m[:-8]}{n}.png').convert('RGBA'), Image.open(f'{m[:-8]}{n}_n.png').convert('RGBA'), f)
assert len(pics) == 804, f'{len(pics)} pictures: a batch is missing from {RAW}'
order = sorted(pics, key=lambda n: (-pics[n][0].height, n)); at = {}; x = y = row = 0
for n in order:
    c = pics[n][0]
    if x + c.width > W: x = 0; y += row + 1; row = 0
    at[n] = (x, y); x += c.width + 1; row = max(row, c.height)
H = (y + row + 3) // 4 * 4; assert H <= 2048, 'one sheet is full'; col = Image.new('RGBA', (W, H)); nrm = Image.new('RGBA', (W, H), (128, 128, 255, 255))
for n in order: col.paste(pics[n][0], at[n]); nrm.paste(pics[n][1], at[n])
col.save(OUT + '.bytes', 'PNG', optimize=True); nrm.save(OUT + '_n.bytes', 'PNG', optimize=True); open(OUT + '_meta.txt', 'w').write(''.join(f"{n} {at[n][0]} {at[n][1]} {' '.join(pics[n][2])}\n" for n in order)); print(len(order), 'pictures', W, H)
