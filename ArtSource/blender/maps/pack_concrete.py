"""One style of the concrete set as the game's sheet: skin_concrete_<style> (plaster, works, theatre: skin_plaster ...){,_n}.bytes + _meta.txt. First concrete.py for that style. Then: python pack_concrete.py <atlas dir> <style> [out dir]"""
import glob, os, sys
from PIL import Image
ROCK = sys.argv[2] in ('smuggler', 'cave', 'mine', 'cavern', 'cut')      # cliff.py's looks: their stones lean 6 map px out over the floor
K = f'{sys.argv[1]}/conc_{sys.argv[2]}/'; R = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../..'); OUT = (sys.argv[3] if len(sys.argv) > 3 else R + '/Assets/Resources/Sprites') + '/skin_' + ('' if sys.argv[2] in ('plaster', 'works', 'theatre') else 'concrete_') + sys.argv[2]; W = 1024; E = []
for p in sorted(glob.glob(K + '*_n.png')):
    n = os.path.basename(p)[:-6]; c = Image.open(f'{K}{n}.png').convert('RGBA')
    f = (17, c.height - 1 - (12 if ROCK else 0), 0, 0, 0, 0, 0, 2) if n[0] == 'w' else (0, 0, 0, 0, 0, 0, 0, 1) if n[0] in 'gf' else (*map(int, open(f'{K}{n}.txt').read().split()), *((0, 0) if n[2:].startswith(('duct', 'vent', 'lamprig_0')) else (1, 1)), 0, 0, 1 if 'light' in n else 0, 2); E.append((n, c, Image.open(p).convert('RGBA'), f))
assert len(E) > (60 if ROCK or sys.argv[2] == 'works' else 20 if sys.argv[2] == 'theatre' else 140), f'{len(E)} pictures: a part of concrete.py is missing'
E.sort(key=lambda e: (-e[1].height, e[0])); at = []; x = y = row = 0
for e in E:
    if x + e[1].width > W: x = 0; y += row + 1; row = 0
    at.append((x, y)); x += e[1].width + 1; row = max(row, e[1].height)
H = (y + row + 3) // 4 * 4; assert H <= 4096; col = Image.new('RGBA', (W, H)); nrm = Image.new('RGBA', (W, H), (128, 128, 255, 255))
for e, p in zip(E, at): col.paste(e[1], p); nrm.paste(e[2], p)
col.save(OUT + '.bytes', 'PNG', optimize=True); nrm.save(OUT + '_n.bytes', 'PNG', optimize=True); open(OUT + '_meta.txt', 'w').write(''.join(f"{e[0]} {p[0]} {p[1]} {e[1].width} {e[1].height} {' '.join(map(str, e[3]))}\n" for e, p in zip(E, at))); print(len(E), 'pictures', W, H)
