"""The two mutants for the game, behind the Testing Ground's switch (Assets/Scripts/GameCore/LiveMutants.cs): no light painted in, a normal map beside every picture. Sixteen directions to stand and go in, eight to strike in.
python3 export_game.py <dog_walk|gaunt_walk> <painted.npz, made with FLAT=1> <file key> <camera degrees> <pixels a tile> <smooth|hard>      writes Assets/Resources/Sprites/Mutants/live/<key>_<n>.bytes (colours), <key>_<n>_n.bytes (normals, half size), <key>.txt, and Tools/compile_check/live_feet_<key>.txt for the harness (where every planted foot is in every picture: clip direction picture leg x y, in tiles from the ground under him, y up)
Table, one picture a line: clip direction picture sheet x y w h, then where the ground under him is, in pixels from the picture's lower left corner. Directions: 0 right, then counter-clockwise. A line `cycle clip pictures t0 ... t15` says how many tiles one cycle covers in each direction, and in which pictures (1) it may turn."""
import sys, os, math
import numpy as np
from multiprocessing import Pool
from PIL import Image
from render import shot, frame, creature, unit, heading
from dog_walk import attack
import importlib
EL, TILE, EDGE = float(sys.argv[4]), int(sys.argv[5]), sys.argv[6]; SIDE = 2048; PAD = 4; HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Sprites/Mutants/live/'); WAYS = lambda clip: 8 if clip in ('bite', 'bite2', 'spit', 'stab', 'swipe') else 16; PICS = lambda clip, g: g.n // 2 if clip == 'open' else g.n          # the arm opens in half a cycle, then it is `near`
def bleed(c, a):
    """Carry the edge's colour out into the clear pixels, so a smoothed edge does not pick up black."""
    c = c.copy(); have = a > 0
    for _ in range(3):
        s = np.zeros_like(c); n = np.zeros(a.shape)
        for d in ((0, 1), (0, -1), (1, 0), (-1, 0)): h = np.roll(have, d, (0, 1)); s += np.roll(c, d, (0, 1)) * h[..., None]; n += h
        q = ~have & (n > 0); c[q] = s[q] / n[q][:, None]; have = have | q
    return c
def one(job):
    who, path, clip, i, d = job; dog = creature(who, path); mod = importlib.import_module(who); big = who != 'dog_walk'; dog.canvas = (470, 470, 190) if big else (230, 220, 90); view, share = heading(d * 360 / WAYS(clip), EL); gait = mod.GAITS.get(clip); gait = gait and gait.along(share); dog.gait = gait or mod.GAITS['walk']; dog.act = attack(clip, i, mod.ATTACKS) if clip in mod.ATTACKS else None; still = gait is None
    m, v = frame(dog, i if gait else 0, still); W, H, FOOT = dog.canvas; im, nm = shot(m, v, view, None, TILE); 
    if EDGE == 'hard': im[..., 3] = np.where(im[..., 3] >= 128, 255, 0)
    a = im[..., 3]; h, w = a.shape; ys, xs = np.nonzero(a > 2); x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1; assert x0 > 0 and y0 > 0 and x1 < w and y1 < h, (job, 'cut off by the canvas')
    x0 -= x0 % 2; y0 -= y0 % 2; x1 += (x1 - x0) % 2; y1 += (y1 - y0) % 2; gx, gy = w / 2 - x0, y1 - (h - int(FOOT * TILE / 77 * 4) / 4)
    c = np.dstack([bleed(im[..., :3], a), a])[y0:y1, x0:x1]; b = nm[y0:y1, x0:x1]; b = unit(b.reshape(b.shape[0] // 2, 2, b.shape[1] // 2, 2, 3).mean((1, 3)))
    feet = []
    if gait:
        y, e = math.radians(view[0]), math.sin(math.radians(view[1]))
        for k in ('FR', 'FL', 'HR', 'HL'):
            if gait.foot(k, gait.t(i))[2]: q = np.flatnonzero([p == k + '3' for p in dog.part]); t = v[q[np.argmax(dog.v[q, 0])]]; feet.append((k, (t[0] * math.cos(y) - t[1] * math.sin(y)) / 32, (t[0] * math.sin(y) + t[1] * math.cos(y)) * e / 32))
    return job[2:], c.clip(0, 255).round().astype(np.uint8), (b * 127.5 + 127.5).round().astype(np.uint8), gx, gy, feet
if __name__ == '__main__':
    who, path, key = sys.argv[1:4]; mod = importlib.import_module(who); os.makedirs(OUT, exist_ok=True); [os.remove(OUT + f) for f in os.listdir(OUT) if f.startswith(key)]
    jobs = [(who, path, 'stand', 0, d) for d in range(16)] + [(who, path, k, i, d) for k, g in mod.GAITS.items() for i in range(PICS(k, g)) for d in range(16)] + [(who, path, c, i, d) for c, (n, _, _) in mod.ATTACKS.items() for i in range(n) for d in range(8)]
    with Pool(4) as P: pics = P.map(one, jobs, 4)
    order = sorted(range(len(pics)), key=lambda k: -pics[k][1].shape[0]); sheets, at = [], {}; x = y = row = 0; n = 0
    for k in order:
        h, w = pics[k][1].shape[:2]
        if x + w > SIDE: x, y, row = 0, y + row + PAD, 0
        if y + h > SIDE: sheets.append(SIDE); n += 1; x = y = row = 0
        at[k] = (n, x, y); x += w + PAD; row = max(row, h); last = y + row
    sheets.append((last + 7) // 8 * 8); col = [np.zeros((h, SIDE, 4), np.uint8) for h in sheets]; nrm = [np.zeros((h // 2, SIDE // 2, 3), np.uint8) + np.array((128, 128, 255), np.uint8) for h in sheets]; lines = []
    for k, ((clip, i, d), c, b, gx, gy, _) in enumerate(pics):
        s, x, y = at[k]; h, w = c.shape[:2]; col[s][y:y + h, x:x + w] = c; nrm[s][y // 2:y // 2 + h // 2, x // 2:x // 2 + w // 2] = b; lines.append(f'{clip} {d} {i} {s} {x} {sheets[s] - y - h} {w} {h} {gx:g} {gy:g}')
    for s in range(len(sheets)): Image.fromarray(col[s], 'RGBA').save(f'{OUT}{key}_{s}.bytes', 'PNG', optimize=False); Image.fromarray(np.dstack([nrm[s], np.full(nrm[s].shape[:2], 255, np.uint8)]), 'RGBA').save(f'{OUT}{key}_{s}_n.bytes', 'PNG')
    open(OUT + key + '.txt', 'w').write(f'tile {TILE} {len(sheets)}\n' + ''.join(f'cycle {k} {g.n} ' + ' '.join(f'{g.along(heading(d * 22.5, EL)[1]).tiles * heading(d * 22.5, EL)[1]:.4f}' for d in range(16)) + f' {(mod.GAITS["run"] if k == "start" else g).turns()}\n' for k, g in mod.GAITS.items()) + '\n'.join(lines) + '\n'); print(key, len(pics), 'pictures on', sheets, f'{sum(SIDE * h * 5 for h in sheets) / 1e6:.0f} MB when loaded')
    open(f'{HERE}/../../Tools/compile_check/live_feet_{key}.txt', 'w').write(''.join(f'{c} {d} {i} {k} {fx:.4f} {fy:.4f}\n' for (c, i, d), *_, feet in pics for k, fx, fy in feet))
