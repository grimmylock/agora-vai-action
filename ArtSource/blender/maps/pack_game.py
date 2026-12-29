"""The village's sheet, worn by the Tier 1 map with the Blender switch on (WorldArt.Skin.cs): skin_village{,_n}.bytes + _meta.txt.
First: kit.py (every part) and village.py. Then: python pack_game.py <atlas dir>"""
import glob, json, os, sys
from PIL import Image
K = sys.argv[1] + '/kit/'; R = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../..'); OUT = R + '/Assets/Resources/Sprites/skin_village'; W = 2048
AREA = '100_240_58_54'                                                # where the ground is laid: the village and a few tiles round it (its edge is ragged, WorldArt.PlaceGround)
E = []; two = lambda n: (Image.open(f'{K}{n}.png').convert('RGBA'), Image.open(f'{K}{n}_n.png').convert('RGBA'))
for g in ('dirt', 'grass', 'darkgrass', 'mud', 'asphalt'): E.append((f'g_{g}_at_{AREA}', *two('g_' + g), (0, 0, 0, 0, 0, 0, 0, 1)))
for r in json.load(open(K + 'roofs.json')): c, n = two('roof_' + r['name']); b = c.getbbox(); E.append((r['at'], c.crop(b), n.crop(b), (r['pvx'] - b[0], r['pvy'] - b[1], 0, 0, 0, 0, 0, 2)))
walls = [os.path.basename(p)[:-4] for p in sorted(glob.glob(K + '*_*_*_[0-9].png'))]; assert len(walls) > 280, f'{len(walls)} wall pieces: a part of kit.py is missing'
for w in walls: stem, v = w.rsplit('_', 1); E.append((f'w_{stem}~{v}', *two(w), (17, 87, 0, 0, 0, 0, 0, 2)))
E.sort(key=lambda e: (-e[1].height, e[0])); at = []; x = y = row = 0
for e in E:
    if x + e[1].width > W: x = 0; y += row + 1; row = 0
    at.append((x, y)); x += e[1].width + 1; row = max(row, e[1].height)
H = (y + row + 3) // 4 * 4; assert H <= 4096; col = Image.new('RGBA', (W, H)); nrm = Image.new('RGBA', (W, H), (128, 128, 255, 255))
for e, p in zip(E, at): col.paste(e[1], p); nrm.paste(e[2], p)
col.save(OUT + '.bytes', 'PNG', optimize=True); nrm.save(OUT + '_n.bytes', 'PNG', optimize=True)
open(OUT + '_meta.txt', 'w').write(''.join(f"{e[0]} {p[0]} {p[1]} {e[1].width} {e[1].height} {' '.join(map(str, e[3]))}\n" for e, p in zip(E, at))); print(len(E), 'pictures', len(walls), 'walls', W, H)
