"""Roofs for a map's own buildings, in the shared look (style.py): real courses of slate, tin, felt and boards on a height field, flat ones with a parapet and what stands on them.
python roofs.py <list> <work dir> [n ...]: list = Tools/render with ROOFLIST=<file>; roof_<n>.npz each. Put on a sheet by pack_roofs.py. WorldArt.RoofPic finds them by place."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, ward; from cavewall import noise, chips
OVER = 5                                                                     # how far the eaves stand out, map px
TURBINE, BOILER = (178, 197, 18, 8), (167, 197, 9, 8)      # shortcut: map 2's plant, by place, like the chapel
CHAPELS = {(141, 183, 9, 12)}      # shortcut: by its place on perimeter_test; a second chapel gets its own line
def roof(line, n, out):
    f = line.split(); x0, y0, w, h = map(int, f[:4]); wall, form, cover, ns, lift, front = f[4], f[5], f[6], f[7] == '1', int(f[8]), int(f[9]); cover = 'TinBare' if form == 'Tin' and w * h <= 90 or form == 'Saw' else cover; cell = np.array(list(f[10])) == '1'; cell = cell.reshape(h - 2, w - 2); g = random.Random(n * 31 + 7); seed = n * 3.7; ix = style.NAMES.index; paint = 'schoolpaint' if (x0, y0, w, h) in CHAPELS else ('tin', 'schoolpaint', 'tin', 'shippaint', 'schoolpaint')[n % 5]      # each tin roof its own paint
    on = np.zeros((h, w), bool); on[1:-1, 1:-1] = cell; on = ndimage.binary_dilation(on, np.ones((3, 3)))                                        # the walls too
    P = 24; r = 1 if w * h > 600 else 2; M = np.pad(on.repeat(16 * r, 0).repeat(16 * r, 1), P * r); flat = form in ('Tar', 'Slab') or form == 'Tin' and cover == 'Tile' and w * h > 90; ov = 1 if flat else OVER; M = ndimage.distance_transform_edt(~M) <= ov * r if not flat else ndimage.binary_erosion(M, iterations=r)
    Y, X = np.mgrid[:M.shape[0], :M.shape[1]] / r; X -= P; Y -= P; WX, WY = X + x0 * 16, Y + y0 * 16; z = np.full(X.shape, 0.); mat = np.full(X.shape, ix('slate' if 'slate' in style.NAMES else 'stonework')); Wp, Hp = w * 16, h * 16; m = style.Model(); base = lift - .8
    def grid(course, width, u, v, stag=.5):
        """courses up the slope (u from the eave), pieces along it (v): row, piece, where in each, 0..1"""
        row = np.floor(u / course); q = v / width + np.where(row % 2 == 1, stag, 0) + .17 * np.sin(row * 3.1 + seed); return row, np.floor(q), u / course - row, q - np.floor(q)
    h1 = lambda a, b, k: np.mod(np.sin(a * 127.1 + b * 311.7 + k * 74.7 + seed) * 43758.5453, 1)
    saw = form == 'Saw'; T = Hp / 4      # saw-tooth: four slopes rising southward, each ending in a wall of glass
    if saw:
        t = np.mod(np.clip(Y, 0, Hp - .01), T) / T; z = base + 2 + 20 * t + .7 * np.where(np.mod(X, 4) < 2, 1, 0) + .3 * noise(WX, WY, 30, 3); mat = np.where(noise(WX * 2.4, WY * .55, 24, 5) + .35 * chips(WX * 2, WY * .6, 7, 6) > 1.25, ix('rusttin'), ix('tin')); mat = np.where(t > .93, ix('steel_dark'), mat)
        for k in range(4):
            y = -(T * (k + 1)) + .2; m.solid('steel_dark').box(3, y - 1.2, base + 2, Wp - 3, y, base + 20); m.solid('glass'); [m.box(e, y - 1.9, base + 5, e + 11, y - 1.1, base + 18) for e in np.arange(6, Wp - 16, 15) if g.random() < .88]; m.solid('iron').box(1, y - 2, base + 19.5, Wp - 1, y + .5, base + 22)
    elif not flat:
        rect = on.all(); span = Wp if ns else Hp
        if rect and form != 'Hip': s, v = (X, Y) if ns else (Y, X); side = s > span / 2; u = np.where(side, span + OVER - s, s + OVER)
        else:                                                                # a wing at a right angle: every slope runs down to its own wall
            d, i = ndimage.distance_transform_edt(M, return_indices=True); u = d / r; s, v = Y, np.where(np.abs(i[0] - np.mgrid[:M.shape[0], :M.shape[1]][0]) > np.abs(i[1] - np.mgrid[:M.shape[0], :M.shape[1]][1]), X, Y)
        L = max(u[M].max(), 1); rise = min(24, 8 + 2 * L * .13); sag = -1.5 * np.sin(np.pi * np.clip((v + 5) / ((Hp if ns else Wp) + 10), 0, 1)) + .6 * noise(WX, WY, 40, 3); z = base + (u / L) * (rise + sag)
        if cover in ('Slate', 'Tile'):
            row, pc, fu, fv = grid(9.5, 11.5, u, v); k = h1(row, pc, 1); a, b = ('stonework', 'boulder') if cover == 'Slate' else ('old_brick', 'brick'); z += 1.9 * (1 - fu) + .9 * (k - .5); z -= 1.3 * ((fv < .07) | (fv > .95)); gone = k > .972; z -= 2.2 * gone; mat = np.where(gone, ix('under'), np.where(h1(row, pc, 2) < .78, ix(a), ix(b)))
        elif cover.startswith('Tin'):
            row, pc, fu, fv = grid(27, 15, u, v, .33); k = h1(row, pc, 1); z += 1.0 * (1 - fu) + .7 * (k - .5) + .75 * np.where(np.mod(v, 4) < 2, 1, 0); streak = noise(WX * 2.4, WY * .55, 24, 5) + .35 * chips(WX * 2, WY * .6, 7, 6); mat = np.where(streak > 1.36 - .22 * h1(0, 0, 9) - .95 * ((x0, y0, w, h) == (22, 204, 31, 6)), ix('rusttin'), ix(paint))
        else:                                                                # felt in strips, nailed down with battens
            row, pc, fu, fv = grid(13, 46, u, v); k = h1(row, pc, 1); z += 1.3 * (1 - fu) + .6 * (k - .5) + .35 * chips(WX, WY, 9, 7); mat = np.where(k > .74, ix('tar'), ix('grayboards')); bat = np.mod(v, 31) < 1.6; z += 1.1 * bat; mat = np.where(bat, ix('timber'), mat)
        ridge = u > L - 2.4; z += 1.6 * ridge; mat = np.where(ridge, ix(('rusttin' if h1(0, 0, 13) > .6 else paint) if cover.startswith('Tin') else 'timber' if cover == 'Felt' else 'stonework'), mat); eave = M & ~ndimage.binary_erosion(M, iterations=2 * r // 2 + 1); z -= 1.2 * eave; low = np.clip(1 - u / 20, 0, 1)
        moss = (noise(WX, WY, 17, 8) + .6 * chips(WX, WY, 4, 9) + .8 * low > 1.35) & ~ridge; z += .5 * moss; mat = np.where(moss, ix('darkgrass'), mat)
        if ns and rect:                                                      # the gable end looks at you
            a, b = 1, Wp - 1; gm = dict(plank='boards', plaster='plaster', brick='old_brick', wall='old_brick').get(wall, 'plaster'); yy = P - 0; m.solid(gm).mesh([(a, 0, lift - 2), (b, 0, lift - 2), (b, 0, base + rise * .12), (Wp / 2, 0, base + rise - 1), (a, 0, base + rise * .12)], [(0, 1, 2, 3, 4)])
    else:
        rim = ndimage.distance_transform_edt(M) / r; par = rim < 3.4; z = base + np.where(par, 3.2 if lift > 30 or form != 'Slab' else 1.8, 0) + .25 * noise(WX, WY, 30, 3); mat = np.full(X.shape, ix('conc_wall' if form == 'Slab' else paint if form == 'Tin' else 'tar'))
        if form == 'Tin': z += np.where(~par, .7 * (np.mod(X, 4) < 2) + 1.0 * (1 - np.mod(Y, 30) / 30), 0); mat = np.where(noise(WX * 2.4, WY * .55, 24, 5) + .35 * chips(WX * 2, WY * .6, 7, 6) > 1.2 - .22 * h1(0, 0, 9), ix('rusttin'), mat)
        elif form == 'Tar':
            sx, sy = np.floor(X / 34), np.floor(Y / 21); k = h1(sx, sy, 1); z += np.where(~par, .5 * (k - .5) + .7 * (np.mod(Y, 21) < 1.6), 0); mat = np.where(~par & (k > .82), ix('asphalt'), mat)
        else: sx, sy = np.floor(X / 48), np.floor(Y / 48); z -= np.where(~par & ((np.mod(X, 48) < 1) | (np.mod(Y, 48) < 1)), .8, 0)
        mat = np.where(par, ix('cap' if form != 'Slab' else 'conc_wall'), mat); pool = ~par & (noise(WX, WY, 26, 4) + .3 * chips(WX, WY, 5, 5) > .95); z -= .4 * pool; mat = np.where(pool, ix('wet'), mat); moss = (noise(WX, WY, 15, 8) + .6 * chips(WX, WY, 4, 9) + .9 * np.clip(1 - (rim - 3) / 9, 0, 1) > 1.45) & ~par; z += .6 * moss; mat = np.where(moss, ix('darkgrass'), mat)
    hz = lambda x, y: float(z[int(np.clip((y + P) * r, 0, z.shape[0] - 1)), int(np.clip((x + P) * r, 0, z.shape[1] - 1))]); inside = lambda x, y, q: M[int((y - q + P) * r):int((y + q + P) * r), int((x - q + P) * r):int((x + q + P) * r)].all()
    def spot(q):
        for _ in range(60):
            x, y = g.uniform(14, Wp - 14), g.uniform(12, Hp - 12)
            if inside(x, y, q) and all(abs(x - a) + abs(y - b) > 40 for a, b in used): used.append((x, y)); return x, y
    used = []; tall = 0
    if flat and (w * h > 600 or (x0, y0, w, h) == TURBINE):                    # a works' hall: lanterns along its roof, their glass half gone, and a duct across
        for k in range(3):
            y = Hp * (k + .5) / 3; Z = base; a, b = 34, Wp - 34; m.solid('iron').box(a, -y - 17, Z, b, -y + 17, Z + 11); m.solid('glass'); [m.box(e, -y - 17.6, Z + 2, e + 11, -y - 16.9, Z + 9.5) for e in np.arange(a + 3, b - 12, 14) if g.random() < .6]; m.solid('hole'); [m.box(e, -y - 17.4, Z + 2, e + 11, -y - 16.8, Z + 9.5) for e in np.arange(a + 3, b - 12, 14)]
            for e in np.arange(a - 2, b, 26): m.solid('rusttin' if g.random() < .2 else 'tin').box(e, -y - 20, Z + 11 + .3 * (e % 2), min(b + 2, e + 25.4), -y + 20, Z + 13)
            used += [(e, y) for e in np.arange(a, b, 30)]
        m.solid('steel_dark').turn((Wp * .72, -8, base + 15.5), [(5, 0), (5, Hp - 16)], seg=12, axis=(0, -1, 0)); [m.solid('iron').box(Wp * .72 - 6, -e - 2, base, Wp * .72 + 6, -e + 2, base + 12) for e in np.arange(20, Hp - 10, 46)]
    if (x0, y0, w, h) == BOILER:      # three iron flues with their caps, a duct between them
        tall = 44; Z = base
        for x in (Wp * .22, Wp * .5, Wp * .78): used.append((x, Hp * .38)); m.solid('iron').turn((x, -Hp * .38, Z), [(9, 0), (7, 4), (7, 30), (8.6, 31), (8.6, 34)], seg=14); m.solid('hole').turn((x, -Hp * .38, Z + 34.2), [(5.6, 0), (.1, .2)], seg=12); m.solid('rusttin').turn((x, -Hp * .38, Z + 18), [(8, 0), (8, 2.4)], seg=14)
        m.solid('steel_dark').turn((Wp * .16, -Hp * .68, Z + 9), [(6, 0), (6, Wp * .68)], seg=12, axis=(1, 0, 0))
    if flat:
        for _ in range(max(1, w * h // 60)):
            p = spot(9)
            if not p: break
            x, y = p; Z = hz(x, y); k = g.random()
            if k < .45: m.solid('tin').box(x - 7, -y - 5, Z, x + 7, -y + 5, Z + 7, bev=.6); [m.solid('hole').box(x - 5.5, -y - 5.3, Z + 1.3 + 1.7 * j, x + 5.5, -y - 4.9, Z + 2.2 + 1.7 * j) for j in range(3)]
            elif k < .75: m.solid('iron').turn((x, -y, Z), [(3.2, 0), (3.2, 1), (2.1, 1.2), (2.1, 8)], seg=10); m.solid('tin').turn((x, -y, Z + 9), [(3.8, 0), (.3, 2.2)], seg=10)
            else: m.solid('conc_wall').box(x - 8, -y - 7, Z, x + 8, -y + 7, Z + 3, bev=.4); m.solid('rusttin').box(x - 7, -y - 6, Z + 3, x + 7, -y + 6, Z + 4)
    elif cover in ('Slate', 'Tile') or w * h > 60:                           # a chimney on a house, a stove pipe on a hut
        p = spot(8)
        if p:
            x, y = p; Z = hz(x, y)
            if cover in ('Slate', 'Tile'): m.solid('old_brick').box(x - 5, -y - 4, Z - 6, x + 5, -y + 4, Z + 11, bev=.3); m.solid('conc_wall').box(x - 6, -y - 5, Z + 11, x + 6, -y + 5, Z + 12.6); m.solid('hole').box(x - 3, -y - 2, Z + 12.6, x + 3, -y + 2, Z + 12.9)
            else: m.solid('iron').turn((x, -y, Z - 1), [(3.2, 0), (2.3, 1.5), (2.1, 1.8), (2.1, 12)], seg=10); m.solid('tin').turn((x, -y, Z + 12.4), [(3.6, 0), (.2, 2.2)], seg=10)
    if (x0, y0, w, h) in CHAPELS:      # (Yan OK'd it, 2027-01-02: it read as a shed) a small bell tower over its door, with a cross
        tall = 60; cx, cy, T = Wp / 2, -(Hp - 16), base + 40
        m.solid('plaster').box(cx - 14, cy - 11, base - 6, cx + 14, cy + 11, T, bev=.5); m.solid('hole', True).box(cx - 6, cy - 11.6, T - 17, cx + 6, cy - 10.9, T - 6); m.solid('brass').turn((cx, cy - 11.4, T - 15), [(4.2, 0), (3, 3), (1.6, 6)], seg=10)
        m.solid('timber').box(cx - 16, cy - 13, T, cx + 16, cy + 13, T + 3, bev=.4); m.solid('rusttin').turn((cx, cy, T + 3), [(19, 0), (.6, 20)], seg=4)
        m.solid('porcelain').box(cx - 1.7, cy - 1.7, T + 20, cx + 1.7, cy + 1.7, T + 40); m.box(cx - 9, cy - 1.7, T + 30, cx + 9, cy + 1.7, T + 33.4)
    N, K = z.shape; V = np.stack([X.ravel(), -Y.ravel(), np.where(M, z, 0).ravel()], 1); j, i = np.mgrid[:N - 1, :K - 1]; a = (j * K + i).ravel(); ok = (M[:-1, :-1] & M[1:, :-1] & M[:-1, 1:] & M[1:, 1:]).ravel(); F = np.stack([a, a + K, a + K + 1, a + 1], 1)[ok]; fm = mat[:-1, :-1].ravel()[ok]
    V[:, 1] += Hp; m.parts = [(np.asarray(v, float) + np.array((0, Hp, 0)), f_, mm, sm, k, t) for v, f_, mm, sm, k, t in m.parts] if not (ns and not flat and on.all()) else [(np.asarray(v, float) + np.array((0, Hp if abs(np.asarray(v)[:, 1]).max() > 0 else 0, 0)), f_, mm, sm, k, t) for v, f_, mm, sm, k, t in m.parts]
    m.solid('tin').mesh(V, [tuple(q) for q in F.tolist()], fm); q = style.render(m, -P, Wp + P, -P, Hp + lift + 30 + tall, ground=False, quality=16, plain=True); c = q['c'].astype(float); l_ = c[..., :3].mean(-1, keepdims=True); c[..., :3] = (l_ + (c[..., :3] - l_) * .72) * 1.12; q['c'] = c.clip(0, 255).astype(np.uint8); ward.OUT = out; ward.keep(f'roof_{n}', q, place=np.array((x0, y0, w, h)))
if __name__ == '__main__':
    L = open(sys.argv[1]).read().split('\n'); L = [l for l in L if l.strip()]
    for n in (map(int, sys.argv[3:]) if sys.argv[3:] else range(len(L))): roof(L[n], n, sys.argv[2]); print('done', n, flush=True)
