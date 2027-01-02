"""A map's roofs on a sheet of their own: python pack_roofs.py <roof list> <work dir> <map> -> Sprites/skin_roofs_<map>{,_n}.bytes, _meta.txt. 32 px a tile, as the village's (RoofView redraws them pixel by pixel when one opens).
Bonfire Village's approved roofs and the Medic's House were made for their places on the old Tier 1 map: HOMES says where each of those buildings stands on this one, and their pictures come along."""
import os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); R = H_ + '/../../../Assets/Resources/Sprites/'; import numpy as np; from PIL import Image
lst, work, zone = sys.argv[1:4]; HOMES = dict(perimeter_test={(112, 250, 14, 9): (25, 240), (138, 250, 9, 8): (45, 241), (140, 268, 8, 6): (26, 262), (136, 277, 7, 5): (36, 262), (122, 277, 6, 5): (45, 262), (112, 276, 8, 6): (54, 262)}).get(zone, {})
AREA = dict(perimeter_test='14_228_60_48'); E = []; here = [tuple(map(int, l.split()[:4])) for l in open(lst) if l.strip()]; done = set()
def sheet(n): c = Image.open(R + n + '.bytes').convert('RGBA'); nn = Image.open(R + n + '_n.bytes').convert('RGBA'); return c, nn.resize(c.size, Image.NEAREST) if nn.size != c.size else nn, [l.split() for l in open(R + n + '_meta.txt') if l.strip()]
take = lambda s, q: [i.crop((int(q[1]), int(q[2]), int(q[1]) + int(q[3]), int(q[2]) + int(q[4]))) for i in s[:2]]
V = sheet('skin_village')
for q in V[2]:
    if q[0].startswith('g_') and zone in AREA: E.append((q[0].split('_at_')[0] + '_at_' + AREA[zone], *take(V, q), q[5:]))      # and the ground it stands on
    if not q[0].startswith('roof_at_'): continue
    k = tuple(map(int, q[0].split('_')[2:]))
    if k in HOMES: n = HOMES[k] + k[2:]; assert n in here, (k, n, 'no such building: the layout moved it, HOMES must follow'); E.append((f'roof_at_{n[0]}_{n[1]}_{n[2]}_{n[3]}', *take(V, q), q[5:])); done.add(n)
C = sheet('skin_clinic'); k = next((k for k in HOMES if k[:2] == (138, 250)), None)
if k:
    dx, dy = HOMES[k][0] - 138, HOMES[k][1] - 250
    for q in C[2]:
        p = q[0].split('_'); i = p.index('at') + 1; p[i], p[i + 1] = str(int(p[i]) + dx), str(int(p[i + 1]) + dy); E.append(('_'.join(p), *take(C, q), q[5:]))
for n, k in enumerate(here):
    if k in done: continue
    d = np.load(f'{work}/roof_{n}.npz'); assert tuple(d['place']) == k, (n, k, 'made for another building'); c, nn = d['c'], d['n']; h, w = c.shape[0] // 2 * 2, c.shape[1] // 2 * 2; a = c[:h, :w, 3:].astype(float); f = lambda v: v.reshape(h // 2, 2, w // 2, 2, -1).sum((1, 3)); al = f(a); cc = f(c[:h, :w, :3] * a) / np.maximum(al, 1); nn = f(nn[:h, :w, :3].astype(float)) / 4; A = np.where(al / 4 > 127, 255, 0)
    im = Image.fromarray(np.concatenate([cc, A], -1).astype(np.uint8)); b = im.getbbox(); x0, v1 = d['at']; E.append((f'roof_at_{k[0]}_{k[1]}_{k[2]}_{k[3]}', im.crop(b), Image.fromarray(np.concatenate([nn, A * 0 + 255], -1).astype(np.uint8)).crop(b), [int(-x0 * 2) - b[0], int((v1 - k[3] * 16) * 2) - b[1], 0, 0, 0, 0, 0, 2]))
W = 2048; E.sort(key=lambda e: (-e[1].height, e[0])); at = []; x = y = row = 0
for e in E:
    if x + e[1].width > W: x = 0; y += row + 1; row = 0
    at.append((x, y)); x += e[1].width + 1; row = max(row, e[1].height)
H = (y + row + 3) // 4 * 4; assert H <= 4096; col = Image.new('RGBA', (W, H)); nrm = Image.new('RGBA', (W, H), (128, 128, 255, 255))
for e, p in zip(E, at): col.paste(e[1], p); nrm.paste(e[2], p)
O = R + 'skin_roofs_' + zone; col.save(O + '.bytes', 'PNG', optimize=True); nrm.save(O + '_n.bytes', 'PNG', optimize=True); open(O + '_meta.txt', 'w').write(''.join(f"{e[0]} {p[0]} {p[1]} {e[1].width} {e[1].height} {' '.join(map(str, e[3]))}\n" for e, p in zip(E, at))); print(len(E), 'pictures', W, H)
