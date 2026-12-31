"""The new effects in motion beside the old ones, on the real fight (fight.bin, `elderfight`): the same moment twice, old on the left, new on the right, by day above and by flashlight below.
python3 film_fx.py plan <pieces folder> <dirt.png> <fight.bin> <cavern.png> <arena.png> <out folder>          writes plan.json for moving.py
python3 film_fx.py film  ... the same ...   |   strip ... the same ... <rake|ring> <picture no> [...]"""
import sys, os, json, math, subprocess
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw
HOW, A, REST = sys.argv[1], sys.argv[2:8], sys.argv[8:]; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE]; sys.argv = ['x'] + A; import sheet as S
m = S.m; U = 64; P, OUT = A[0], A[5]; FILM = m.FILM; WIN = {'rake': (3.45, 6.3), 'ring': (38.3, 42.2)}; SEE = 11.6, 8.0
def first(t0, kind, n=1): return next((i, [h for h in FILM[i]['hz'] if h[0] == kind]) for i in range(int(t0 * 25), len(FILM)) if sum(h[0] == kind for h in FILM[i]['hz']) >= n)
def plan():
    i, h = first(3.4, 'rake', 3); born, taut, slack = h[0][8], h[0][9], h[0][10]; j = next(k for k in range(i, len(FILM)) if FILM[k]['now'] >= taut); L = [q for q in FILM[j]['hz'] if q[0] == 'rake']; a = range(int(WIN['rake'][0] * 25), int(WIN['rake'][1] * 25)); R = dict(at=(L[0][2], L[0][3]), lanes=[dict(ang=math.atan2(-(q[5] - q[3]), q[4] - q[2]), len=math.hypot(q[4] - q[2], q[5] - q[3])) for q in L], lock=taut - born - .6, taut=taut - born, run=slack - taut, born=born, times=[FILM[k]['now'] - born for k in a])
    i, h = first(38.0, 'ring'); r = h[0]; d = next(q for q in FILM[i]['hz'] if q[0] == 'disc' and q[6] > 3); a = range(int(WIN['ring'][0] * 25), int(WIN['ring'][1] * 25)); left = FILM[i]['p'][0] < r[2]; return dict(rake=R, ring=dict(at=(r[2], r[3]), t1=d[9] - d[8], t2=r[9] - r[8], born=r[8], hand=((-9 if left else 9), -4), times=[FILM[k]['now'] - r[8] for k in a]))
if HOW == 'plan': json.dump(plan(), open(OUT + '/plan.json', 'w')); print(open(OUT + '/plan.json').read()[:700]); sys.exit()
PL = json.load(open(OUT + '/plan.json')); X0, X1, Y0, Y1 = m.X0, m.X1, m.Y0, m.Y1; W_, H_ = m.VW * U, m.VH * U; floor = Image.new('RGB', (W_, H_), (13, 12, 13)); a_ = [int(v * U) for v in (X0 + m.CX - m.VX, Y0 + m.CY - m.VY, X1 + m.CX - m.VX, Y1 + m.CY - m.VY)]; floor.paste(S.ground((a_[2] - a_[0]) / U, (a_[3] - a_[1]) / U), a_[:2]); to = lambda x, y: ((x + m.CX - m.VX) * U, (y + m.CY - m.VY) * U)
META = {q[0]: list(map(int, q[1:5])) for q in (l.split() for l in open(os.environ['SKINMETA'])) if len(q) > 5}; SK = Image.open(P + '/skin.png'); ROCK = [(lambda q: SK.crop((q[0], q[1], q[0] + q[2], q[1] + q[3])))(META[f'p_rock_{i}']) for i in (0, 11, 2, 4)]
AIR = {n: S.get(n) for n in [f'spike_{i}' for i in range(4)] + ['rock_0', 'rock_1', 'rock_3', 'clod_0', 'clod_1', 'clod_2', 'chip_0', 'chip_1', 'chip_2']}; PALE = [(90, 76, 57), (101, 86, 64), (122, 104, 78)]
def rn(i, k=0): v = math.sin(i * 127.1 + k * 311.7) * 43758.5453; return v - math.floor(v)
def flying(im, n, x, y, high, k, turn):
    g = AIR[n]; z = U / 256 * k; g = g.resize((max(2, round(g.width * z)), max(2, round(g.height * z))), 1).rotate(turn, resample=2, expand=True); px, py = to(x, y); im.paste(g, (round(px - g.width / 2), round(py - high * U - g.height / 2)), g)
def stones(t, n, x, y, seed, speed, up, names, life=1.5, way=None, fan=6.283, r0=0.):
    """Thrown at t = 0 from round (x, y): they fly, land, bounce once, lie, sink away."""
    out = []
    for i in range(n):
        a = (way or 0) + (rn(i, seed) - .5) * fan if way is not None else rn(i, seed) * 6.283; v = speed * (.5 + .8 * rn(i, seed + 1)); u = up * (.6 + .7 * rn(i, seed + 2)); air = 2 * u / 9; f = min(t, air); z = u * f - 4.5 * f * f; d = r0 + v * f
        if t > air: u2 = u * .26; f2 = min(t - air, 2 * u2 / 9); z = u2 * f2 - 4.5 * f2 * f2; d += v * .3 * f2
        size = (.55 + .6 * rn(i, seed + 3)) * min(1, max(0, (air + life - t) / .4))
        if 0 <= t < air + life: out.append((y + math.sin(a) * d * .8, names[int(rn(i, seed + 4) * len(names))], x + math.cos(a) * d, max(0, z), size, rn(i, seed + 5) * 360 + min(t, air) * 500 * (rn(i, seed + 6) - .5)))
    return out
def edge(im, pts, t, u, dim):          # the pale edge: crumbs of fresh earth, hopping more and more
    D = ImageDraw.Draw(im)
    for i, (x, y) in enumerate(pts):
        if rn(i, 3) > .35 + .75 * u: continue
        hop = abs(math.sin(t * (13 + 5 * rn(i, 1)) + i * 1.7)) * (.03 + .20 * u * u) * (1 if rn(i, 2) > .45 else .15); px, py = to(x, y - hop); s = 2 if rn(i, 4) < .8 else 4; px, py = int(px) // 2 * 2, int(py) // 2 * 2; D.rectangle((px, py, px + s, py + s - 1), fill=tuple(int(c * dim) for c in PALE[i % 3]))
def circle(ax, ay, R): n = int(R * 6.283 * 9); return [(ax + math.cos(i / n * 6.283) * R + (rn(i) - .5) * .05, ay + math.sin(i / n * 6.283) * R + (rn(i, 9) - .5) * .05) for i in range(n)]
def new(name, i, f, im):
    """The floor of the new effects; gives what is to be drawn over the night, among the standing, and as dust."""
    D = PL[name]; k = i - int(WIN[name][0] * 25); t = D['times'][k]; g = Image.open(f'{OUT}/{name}_{k:03d}.png'); g = g.resize((g.width * 2, g.height * 2), 0); ax, ay = D['at']; px, py = to(ax, ay); q = Image.new('RGBA', im.size); q.paste(g, (round(px - g.width / 2), round(py - g.height / 2))); q = q.crop(a_); im.paste(q, a_[:2], q); rim, tall, dust = [], [], []          # (a wall does not break)
    if name == 'rake':
        L = [q for q in f['hz'] if q[0] == 'rake']; lock = t >= D['lock']; u = min(1, max(0, t / D['taut']))
        if 0 <= t < D['taut'] + D['run']:
            for j, (_, _, bx, by, ex, ey, *_r) in enumerate(L):
                ln = math.hypot(ex - bx, ey - by); dx, dy = (ex - bx) / max(ln, .1), (ey - by) / max(ln, .1); lo = max(.7, ln * (t - D['taut']) / D['run'])
                for s in (1, -1): rim += [(bx + dx * d + -dy * s * .4 + (rn(q, j) - .5) * .05, by + dy * d + dx * s * .4) for q, d in enumerate(np.arange(.7, ln, .115)) if d > lo]
                for q in range(9): d = (rn(q, j + 5) * ln + t * 1.5) % ln; dust.append((bx + dx * d, by + dy * d - .05, .5 + .3 * u, .10 + .10 * u))          # while he aims, only dust and pebbles move along the lanes
        for j, l in enumerate(D['lanes']):
            dx, dy = math.cos(l['ang']), -math.sin(l['ang']); front = (t - D['lock']) / .34 * l['len']
            if 0 < front < l['len'] + 1.5: dust += [(ax + dx * (front - q * .35), ay + dy * (front - q * .35), .8 + .12 * q, .30 - .05 * q) for q in range(5) if 0 < front - q * .35 < l['len']]
            for q in range(40):
                d = q * .62 + 1.0
                if d > l['len'] - .4: break
                age = t - D['taut'] - D['run'] * d / l['len']
                if age < 0: continue
                off = (.17 if q % 2 else -.17); x, y = ax + dx * d - dy * off, ay + dy * d + dx * off; up = min(1, age / .06) * (1 + .16 * math.exp(-age / .05) * (age > .06)); up *= 1 - S.m.sm(0, 1, (age - .55 - .25 * rn(q, j)) / .28)
                if up > .03: tall.append((y, 'spike', x, y, up, .60 + .30 * rn(q, j + 3), int(rn(q, j + 4) * 4), 9 * (rn(q, j + 6) - .5)))
                dust += [(x + .1 * z, y - .1 - .5 * age, .55 + 1.1 * age, .34 * (1 - age / .7)) for z in (-1, 1) if age < .7]
                if q % 2 == 0: tall += [(s_[0], 'fly') + s_[1:] for s_ in stones(age, 3, x, y, 60 + q * 7 + j * 50, 1.5, 2.6, ('clod_1', 'clod_2', 'chip_1', 'chip_2'), .9)]
    else:
        t1, t2 = D['t1'], D['t2']; R1, R2 = 3.8, 6.4; hx, hy = ax + D['hand'][0] / 16, ay - D['hand'][1] / 16
        if 0 <= t < t1: rim += circle(ax, ay, R1)
        if 0 <= t < t2 + .1: rim += circle(ax, ay, R2)
        u = min(1, max(0, t / (t1 if t < t1 else t2))); dust += [(ax + math.cos(a) * R, ay + math.sin(a) * R, .55, .07 + .10 * u) for R in ((R1, R2) if t < t1 else (R2,)) for a in (q / (R * 4) * 6.283 for q in range(int(R * 4))) if 0 <= t < t2]
        for t0, lo, hi, n in ((t1, .5, R1, 22), (t2, R1, R2, 40)):
            age = t - t0
            if 0 <= age < 1.3:
                go = 1 - math.exp(-age / .11); r = lo + (hi - lo) * go; dust += [(ax + math.cos(a) * r * (1 + .06 * rn(q, 8)), ay + math.sin(a) * r * (1 + .06 * rn(q, 9)) - .25 * age, 1.05 + .9 * age, .42 * (1 - age / 1.3) ** 1.3) for q, a in ((q, q / n * 6.283 + .1 * rn(q)) for q in range(n))]
                for q in range(n): a = (q + rn(q, 11)) / n * 6.283; rr = lo + (hi - lo) * (.35 + .6 * rn(q, 12)); b = age - .20 * (rr - lo) / (hi - lo); tall += [(s_[0], 'fly') + s_[1:] for s_ in stones(b, 1, ax + math.cos(a) * rr, ay + math.sin(a) * rr, 300 + q + int(t0 * 10), .9, 3.0, ('rock_1', 'rock_3', 'clod_0', 'clod_1', 'clod_2'), 1.2, a, .8)] if b >= 0 else []
                tall += [(s_[0], 'fly') + s_[1:] for s_ in stones(age, 12, hx, hy, 500 + int(t0 * 10), 2.4, 3.8, ('rock_0', 'rock_1', 'rock_3', 'clod_0', 'clod_1'), 1.4)]; dust += [(hx + (rn(q, 21) - .5) * 1.2, hy - .2 - 1.1 * age * rn(q, 22), 1.0 + age, .34 * (1 - age / 1.3)) for q in range(5)]
    return rim, tall, dust, t, u if 'u' in locals() else 0
def scene(name, i, fresh, torch):
    f = FILM[i]; im = floor.copy(); rim = []; tall = []; dust = []; old = Image.new('RGBA', im.size); t = u = 0
    if fresh: rim, tall, dust, t, u = new(name, i, f, im)
    if fresh: edge(im, rim, t, u, 1.) if not torch else None
    else: rb = Image.new('RGB', im.size); base = np.asarray(im).copy(); spikes = m.marks(im, f, to); marked = np.asarray(im).copy(); m.bits(im, f, False, to)
    before = np.asarray(im).copy(); D = ImageDraw.Draw(im, 'RGBA'); mx, my = to(f['p'][0], f['p'][1] + .45); man = m.L.MAN.resize((U, U), 0); D.ellipse((mx - 18, my - 7, mx + 18, my + 7), fill=(0, 0, 0, 90)); draw = [(my, lambda: im.paste(man, (int(mx - U / 2), int(my - U * .97)), man))]
    for j, (a, b, on) in enumerate(f['rocks']):
        if on: x, y = to(a + .5, b + .95); g = ROCK[j].resize((ROCK[j].width * 2, ROCK[j].height * 2), 0); draw.append((y, lambda g=g, x=x, y=y: im.paste(g, (int(x - g.width / 2), int(y - g.height)), g)))
    for k, x, y, at, n in f['who']:
        gx, gy = to(x, y + m.L.GROUND); w = 78 if k == 0 else 34; D.ellipse((gx - w, gy - w * .33, gx + w, gy + w * .33), fill=(0, 0, 0, 90))
        if n: draw.append((gy, lambda k=k, at=at, n=n, gx=gx, gy=gy: m.mesh(im, k, at, n, gx, gy)))
    def spike(x, y, up, k, v, lean):
        g = AIR[f'spike_{v}']; z = U / 256 * k; w, h = round(g.width * z), round(g.height * z); g = g.resize((w, h), 1).rotate(lean, resample=2, center=(w / 2, h * 54 / 66)); foot = h * 54 / 66; hide = int(foot * (1 - min(1, up))); g = g.crop((0, 0, w, max(1, h - hide))); px, py = to(x, y); im.paste(g, (round(px - w / 2), round(py - foot + hide - (up - 1) * 10 * (up > 1))), g)
    for q in tall: draw.append((to(0, q[0])[1], (lambda q=q: spike(*q[2:])) if q[1] == 'spike' else (lambda q=q: flying(im, q[2], q[3], q[0], q[4], q[5], q[6]))))
    if not fresh:
        for y, n, fr, x, yy_ in spikes: q = to(x, yy_); draw.append((q[1], lambda fr=fr, q=q: m.pasted(im, m.STRIP['spike'].crop((fr * 157, 0, fr * 157 + 157, 157)).resize((157 * U // 32,) * 2, 0), q[0] - 157, q[1] - 157)))
    [g() for _, g in sorted(draw, key=lambda q: q[0])]; stand = (np.asarray(im) != before).any(-1)
    if fresh:
        g = dict(f); g['bits'] = [q for q in f['bits'] if q[0] == 1]; m.bits(im, g, False, to); m.bits(im, g, True, to); [m.puff(im, *to(x, y), d * U, a) for x, y, d, a in dust if a > .01]          # soft dust: what his body raises, and what the ground does
    else: m.bits(im, f, True, to)
    if torch:
        px, py = to(*f['p']); ex, ey = to(*f['who'][0][1:3]); a = im; im = S.night(im, (px / U, py / U, math.degrees(math.atan2(ey - py, ex - px))), (ex / U, ey / U))
        if fresh: q = np.asarray(im).copy(); edge(im, rim, t, u, .8); r = np.asarray(im).copy(); r[stand] = q[stand]; im = Image.fromarray(r)
        else: r = np.asarray(im).astype(float); d = marked.astype(float) - base; hot = (np.abs(d).max(-1) > 26) & ~stand; r[hot] = marked[hot]; im = Image.fromarray(r.clip(0, 255).astype(np.uint8))
    if not fresh:
        for n, x, y, age in f['px']:
            n = n.replace('gaunt_', '')
            if n in ('pound', 'rock'):
                s = m.STRIP[n].height; fr = int(age * 15)
                if fr < m.STRIP[n].width // s: g = m.STRIP[n].crop((fr * s, 0, fr * s + s, s)).resize((s * U // 32,) * 2, 0); q = to(x, y); m.pasted(im, g, q[0] - g.width / 2, q[1] - g.height / 2)
    ax, ay = PL[name]['at']; ex, ey = (3.4 if PL[name]['lanes'][1]['ang'] ** 2 < 2.4 else -3.4, 0) if name == 'rake' else (0, 0); cx, cy = to(ax + ex, ay + ey - .3); k = f['shake'] * U * .55 * max(0, 1 - f['shook'] / .35); ox, oy = int(cx - SEE[0] * U / 2 + k * math.sin(f['now'] * 90)), int(cy - SEE[1] * U / 2 + k * math.cos(f['now'] * 73)); im = im.crop((ox, oy, ox + int(SEE[0] * U), oy + int(SEE[1] * U))); return im
def four(a):
    name, i = a; w, h = int(SEE[0] * U), int(SEE[1] * U); o = Image.new('RGB', (w * 2 + 6, h * 2 + 6), (24, 24, 28)); [o.paste(scene(name, i, bool(x), bool(y)), (x * (w + 6), y * (h + 6))) for x in (0, 1) for y in (0, 1)]; D = ImageDraw.Draw(o); [D.text((x * (w + 6) + 10, y * (h + 6) + 8), t, fill=(255, 235, 170), font=S.F) for x, y, t in ((0, 0, 'OLD, day'), (1, 0, 'NEW, day'), (0, 1, 'OLD, flashlight'), (1, 1, 'NEW, flashlight'))]; return o
if __name__ == '__main__':
    with Pool(4) as Q:
        if HOW == 'strip':
            I = Q.map(four, [(REST[0], int(WIN[REST[0]][0] * 25) + int(k)) for k in REST[1:]], 1); w, h = I[0].width * 2 // 3, I[0].height * 2 // 3; o = Image.new('RGB', (w * 2, h * -(-len(I) // 2))); [o.paste(q.resize((w, h), 1), (k % 2 * w, k // 2 * h)) for k, q in enumerate(I)]; o.save(OUT + '/fx_strip.png'); print(o.size)
        else:
            for name in ('rake', 'ring'):
                I = Q.map(four, [(name, k) for k in range(int(WIN[name][0] * 25), int(WIN[name][1] * 25))], 2); w, h = I[0].width // 2 * 2, I[0].height // 2 * 2; p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{w}x{h}', '-r', '25', '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '19', '-movflags', '+faststart', f'{OUT}/elder_fx_{name}.mp4'], stdin=subprocess.PIPE)
                for n in (1, 1, 3): [p.stdin.write(q.crop((0, 0, w, h)).tobytes()) for q in I for _ in range(n)]          # twice at real speed, then at a third of it
                p.stdin.close(); p.wait(); print(name, len(I))
