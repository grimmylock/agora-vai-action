"""Cameras and edges side by side, and the walk and run at real game speed, on a real map's floor at real size (1080p, 77 px a tile).
python3 compare.py <floor.png, 32 px a tile> <prowler flat.npz> <gaunt flat.npz> <out dir> [still|gif <camera> <smooth|hard>]      pictures are picked and placed as LiveMutants.cs does it"""
import sys, math, os
import numpy as np
from functools import lru_cache
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from render import shot, frame, heading, TILE as U
from feet import HOLD
import dog_walk, gaunt_walk
FLOOR, DOG, GAUNT, OUT, MODE, *REST = sys.argv[1:]; F = ImageFont.load_default(17); MOD = dict(dog=(dog_walk, DOG), gaunt=(gaunt_walk, GAUNT)); DIRS = 16
B = {}
def body(who):
    if who not in B: m, p = MOD[who]; B[who] = m.Body(p); B[who].canvas = (190, 170, 60) if who == 'dog' else (330, 360, 130)
    return B[who]
def shade(b, i, still, yaw, el, tile):
    """What lies on the ground under him: soft between his feet, darker under each one that stands."""
    P = b.pose(i, still); y, e = math.radians(yaw), math.sin(math.radians(el)); k = tile / 32; pts = []
    for leg in ('FR', 'FL', 'HR', 'HL'): q = P[[p == leg + '3' for p in b.part]]; m = q.mean(0); pts.append(((m[0] * math.cos(y) - m[1] * math.sin(y)) * k, -(m[0] * math.sin(y) + m[1] * math.cos(y)) * e * k, q[:, 2].min()))
    return pts
@lru_cache(None)
def pic(who, clip, i, d, el, edge):
    b = body(who); b.gait = MOD[who][0].GAITS[clip if clip != 'stand' else 'walk']; still = clip == 'stand'; (yaw, _), _ = heading(d * 360 / DIRS, el); tile = U if edge == 'smooth' else 32; im, _ = shot(*frame(b, i, still), (yaw, el), None, tile)
    if edge == 'hard': im[..., 3] = np.where(im[..., 3] >= 128, 255, 0)          # the player's own pixels: 32 a tile, on or off
    s = Image.fromarray(im.round().astype(np.uint8), 'RGBA'); foot = int(b.canvas[2] * tile / 77 * 4) / 4 * U / tile
    if edge == 'hard': s = s.resize((round(s.width * U / 32), round(s.height * U / 32)), 0)
    return s, foot, shade(b, i, still, yaw, el, U)
def put(im, who, clip, i, deg, el, edge, x, y):
    d = round(deg / (360 / DIRS)) % DIRS; tilt = (deg - d * 360 / DIRS + 180) % 360 - 180; s, foot, pts = pic(who, clip, i, d, el, edge); big = who == 'gaunt'
    xs, ys = [p[0] for p in pts], [p[1] for p in pts]; cx, cy = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2; w, h = 360, 320; q = 3; m = Image.new('L', (w * q, h * q)); D = ImageDraw.Draw(m); rx, ry = (max(xs) - min(xs)) / 2 + (12 if big else 9), (max(ys) - min(ys)) / 2 + (9 if big else 6); D.ellipse(((w / 2 - rx) * q, (h / 2 - ry) * q, (w / 2 + rx) * q, (h / 2 + ry) * q), fill=60)
    for fx, fy, up in pts: r = (11 if big else 7) * (1 - min(up, 6) / 12); D.ellipse(((w / 2 + fx - cx - r) * q, (h / 2 + fy - cy - r * .6) * q, (w / 2 + fx - cx + r) * q, (h / 2 + fy - cy + r * .6) * q), fill=int(135 * (1 - min(up, 6) / 6.5)) if up < 6 else 0)
    m = m.filter(ImageFilter.GaussianBlur(4)).resize((w, h), 1); im.paste((0, 0, 0), (round(x + cx - w / 2), round(y + cy - h / 2)), m)
    if abs(tilt) > .5: s = s.rotate(tilt, Image.BICUBIC, center=(s.width / 2, s.height - foot))
    im.paste(s, (round(x - s.width / 2), round(y - s.height + foot)), s)
floor = Image.open(FLOOR).convert('RGB')
def ground(x, y, w, h): return floor.crop((round(x * 32), round(y * 32), round((x + w) * 32), round((y + h) * 32))).resize((round(w * U), round(h * U)), 0)
player = Image.open('Assets/Resources/Sprites/armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).resize((U, U), 0)
def man(im, x, y): d = ImageDraw.Draw(im, 'RGBA'); d.ellipse((x - 22, y - 6, x + 22, y + 7), fill=(0, 0, 0, 80)); im.paste(player, (round(x - U / 2), round(y - U * .97)), player)
def panel(a):
    el, edge = a; W, H = 8, 6.2; im = ground(12.6, 5.4, W, H); things = [('gaunt', 'stand', 0, -45, 2.0, 2.75), ('dog', 'run', 5, 0, 5.3, 1.35), ('dog', 'walk', 2, -90, 4.55, 2.9), ('man', 0, 0, 0, 3.35, 5.5), ('dog', 'walk', 6, 90, 1.0, 5.4), ('gaunt', 'walk', 3, 0, 6.2, 5.6), ('gaunt', 'walk', 3, 90, 7.2, 3.3)]
    for t in sorted(things, key=lambda t: t[5]): man(im, t[4] * U, t[5] * U) if t[0] == 'man' else put(im, *t[:4], el, edge, t[4] * U, t[5] * U)
    return im
# ---- moving: each walks a straight line, over and over; the picture is the one for the distance gone
RUN = dict(dog=2.4, gaunt=3.0); CALM = .84
def moving(a):
    n, el, edge, clip = a; W, H = 14, 8.4; im = ground(8.6, 4.2, W, H); t = n / 50; draw = [('man', 0, 0, 0, 6.6, 4.6)]
    LINES = [('dog', 0, .4, 1.5, 6.2), ('dog', -90, 9.0, .8, 6.6), ('dog', 90, 10.4, 7.6, 6.0), ('dog', -30, .6, 3.0, 5.0), ('gaunt', 0, .6, 7.6, 7.4), ('gaunt', -90, 12.3, 1.9, 5.4)] if clip == 'run' else [('dog', 0, 1., 1.6, 2.6), ('dog', -90, 9.0, 1.2, 2.6), ('dog', 90, 10.4, 7.2, 2.6), ('dog', -30, 1.4, 3.4, 2.6), ('gaunt', 0, 2., 7.4, 2.6), ('gaunt', -90, 12.3, 3.2, 2.6)]
    for who, deg, x, y, far in LINES:
        g = MOD[who][0].GAITS[clip]; go = t * (RUN[who] if clip == 'run' else CALM); go = go % far; d = round(deg / (360 / DIRS)) % DIRS * 360 / DIRS; cyc = g.tiles * heading(d, el)[1]; f = go / cyc * g.n; i = int(f) % g.n; step = cyc / g.n; back = max(0., 1 - HOLD / step) * (f - int(f) - .5) * step; r = math.radians(deg); draw.append((who, clip, i, deg, x + math.cos(r) * (go - back), y - math.sin(r) * (go - back)))
    for q in sorted(draw, key=lambda q: q[5]): man(im, q[4] * U, q[5] * U) if q[0] == 'man' else put(im, *q[:4], el, edge, q[4] * U, q[5] * U)
    return im
if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    if MODE == 'still':
        els = (14, 30, 42); jobs = [(e, k) for k in ('smooth', 'hard') for e in els]
        with Pool(4) as P: S = P.map(panel, jobs)
        w, h = S[0].size; o = Image.new('RGB', (w * 3 + 12, (h + 28) * 2), (30, 30, 34)); D = ImageDraw.Draw(o)
        for q, ((e, k), s) in enumerate(zip(jobs, S)): x, y = q % 3 * (w + 6), q // 3 * (h + 28); o.paste(s, (x, y + 28)); D.text((x + 8, y + 4), f'CAMERA {e} DEGREES, ' + ('smooth edges' if k == 'smooth' else "hard edges, the player's pixel size"), fill=(240, 220, 150), font=F)
        o.save(f'{OUT}/cameras.png'); print(o.size)
    else:
        el, edge = float(REST[0]), REST[1]
        for clip, sec in (('run', 6), ('walk', 6)):
            with Pool(4) as P: S = P.map(moving, [(n, el, edge, clip) for n in range(sec * 50)], 25)
            pal = S[40].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; name = f'{OUT}/{clip}_{int(el)}_{edge}.gif'; q[0].save(name, save_all=True, append_images=q[1:], duration=20, loop=0); print(name, os.path.getsize(name) // 1000, 'kB')
