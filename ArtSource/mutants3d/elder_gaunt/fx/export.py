"""What the game needs to break the ground live (GameCore/LiveElder.Ground.cs) and to throw things (LiveElder.Floor.cs), out of ground.py and pieces.py:
  Resources/Models/live_elder_ground.bytes    the plates: a round field and a long lane, each plate with its broken corners and a number of its own; his claw's gouge, face by face. Units: tiles, y north, z up.
  Resources/Models/live_elder_ground_skin.bytes    512 x 512: the cavern's dirt in eight shades (upper half), every plain colour in eight shades below (16 px squares, a row a colour)
  Resources/Models/live_elder_fx.bytes + live_elder_fx_places.txt    the flying pieces in one picture: name x y w h, and where its foot is (px from the left, px from the bottom); 96 px a tile
python(bpy) export.py <skin_blender.png> <its meta> <folder with pieces.py's pictures at 256 px a tile>"""
import sys, os, math, struct
PIECES = sys.argv[3]; HERE = os.path.dirname(os.path.abspath(__file__)); RES = HERE + '/../../../../Assets/Resources/Models/'; exec(open(HERE + '/ground.py').read().split("if __name__ == '__main__':")[0])
PALETTE = EARTH + FRESH + [RAW] + PIT + [hx(c) for c in ('5a4c39', '655640', '83725a', '93816a', 'ab9875')]          # 1 to 3 earth, 4 to 6 freshly broken, 7 raw, 8 to 10 the dark below, 11 and 12 the faint edge, 13 and 14 the medium one, 15 its brightest crumbs
LEVELS = [.40 + .84 * i / 7 for i in range(8)]
def skin():
    d = np.asarray(Image.open(TMP + '/dirt.png').convert('RGB')).astype(float)[:128, :128]; o = np.zeros((512, 512, 3))
    for i, k in enumerate(LEVELS):
        o[i // 4 * 128:i // 4 * 128 + 128, i % 4 * 128:i % 4 * 128 + 128] = d * k
        for j, c in enumerate(PALETTE): o[256 + j * 16:272 + j * 16, i * 16:i * 16 + 16] = np.array(c) * 255 * (k if j < 7 else 1.)
    Image.fromarray(o.clip(0, 255).astype(np.uint8)).save(RES + 'live_elder_ground_skin.png'); os.replace(RES + 'live_elder_ground_skin.png', RES + 'live_elder_ground_skin.bytes')
def broken(poly):          # one broken point an edge, the same for both neighbours (ragged() has two: more than is needed at this size)
    out = []
    for a, b in zip(poly, np.roll(poly, -1, 0)): lo, hi = (a, b) if tuple(a) < tuple(b) else (b, a); h = math.sin(lo[0] * 12.9 + lo[1] * 78.2 + hi[0] * 37.7 + hi[1] * 4.1) * 43758.5; h -= math.floor(h); d = hi - lo; out += [a, lo + d * (.35 + .3 * ((h * 7.3) % 1)) + np.array((-d[1], d[0])) * (h - .5) * .5]
    return np.array(out)
def put_cells(w, cs):
    w.write(struct.pack('<i', len(cs)))
    for i, (c, poly) in enumerate(cs): q = broken(poly); w.write(struct.pack('<3fB', c[0] / T, c[1] / T, (math.sin(i * 127.1 + c[0] * 3.3) * 43758.5) % 1, len(q))); [w.write(struct.pack('<2f', p[0] / T, p[1] / T)) for p in q]
def main():
    skin(); w = open(RES + 'live_elder_ground.bytes', 'wb'); half = 7.0 * T; clear(12); cs = [(c, p) for c, p in cells(scatter(half, lambda p: 5.0, lambda p: math.hypot(*p) < 6.7 * T, 20000), half * 2) if np.ptp(p, 0).max() < 26 and math.hypot(*c) < 6.65 * T]; cs.sort(key=lambda t: math.hypot(*t[0])); put_cells(w, cs); print('field', len(cs))
    L = 21 * T; clear(20); P = []          # the lane: along x from 0, its split at y = 0
    for _ in range(30000):
        p = np.array((rnd.uniform(-6, L), rnd.uniform(-22, 22))); d = 3.6 + abs(p[1]) * .42
        if all(abs(p[0] - o[0]) > d or np.hypot(*(p - o)) > d for o in P[-4000:]): P.append(p)
    Q = np.array(P); m = np.concatenate([Q, Q * (1, -1) + (0, -60), Q * (1, -1) + (0, 60), Q * (-1, 1) + (-20, 0), Q * (-1, 1) + (2 * L + 20, 0)]); v = Voronoi(m); lane = []
    for i in range(len(Q)): r = v.regions[v.point_region[i]]; c = v.vertices[r]; a = np.arctan2(*(c - c.mean(0)).T[::-1]); c = c[np.argsort(a)]; lane.append((c.mean(0), c))
    lane = [(c, p) for c, p in lane if 0 < c[0] < L - 4 and abs(c[1]) < 17 and np.ptp(p, 0).max() < 24]; lane.sort(key=lambda t: t[0][0]); put_cells(w, lane); print('lane', len(lane))
    global face; faces = []; face = lambda pts, col, tex=0., shade=True, n=None: faces.append(([tuple(float(q) for q in p) for p in pts], 0 if tex > .5 else 1 + min(range(10), key=lambda j: sum((a - b) ** 2 for a, b in zip(PALETTE[j], col))))); globals()['shoot'] = lambda *a: None; gouge('x'); w.write(struct.pack('<i', len(faces))); print('gouge', len(faces))
    for pts, c in faces: w.write(struct.pack('<BB', c, len(pts))); [w.write(struct.pack('<3f', *(q / T for q in p))) for p in pts]
    w.close(); names = [f'spike_{i}' for i in range(4)] + [f'rock_{i}' for i in range(4)] + [f'clod_{i}' for i in range(3)] + [f'chip_{i}' for i in range(3)]; K = 96 / 256; A = Image.new('RGBA', (512, 512)); x = y = h = 0; txt = []
    for n in names:
        i = Image.open(f'{PIECES}/{n}.png').convert('RGBA'); foot = (i.width / 2, {'s': 12, 'r': 12, 'c': 8 if n[1] == 'l' else 7}[n[0]] * 256 / 32); b = i.getbbox(); b = (max(0, b[0] - 2), max(0, b[1] - 2), min(i.width, b[2] + 2), min(i.height, b[3] + 2)); fx, fy = foot[0] - b[0], b[3] - (i.height - foot[1]); i = i.crop(b); s = (max(2, round(i.width * K)), max(2, round(i.height * K))); i = i.resize(s, 1)
        if x + s[0] + 2 > 512: x, y, h = 0, y + h + 2, 0
        A.paste(i, (x, y)); txt.append(f'{n} {x} {512 - y - s[1]} {s[0]} {s[1]} {fx * K:.1f} {fy * K:.1f}'); x += s[0] + 2; h = max(h, s[1])
    assert y + h <= 512; A.save(RES + 'live_elder_fx.png'); os.replace(RES + 'live_elder_fx.png', RES + 'live_elder_fx.bytes'); open(RES + 'live_elder_fx_places.txt', 'w').write('\n'.join(txt) + '\n')
main()
