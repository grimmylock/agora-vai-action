"""Him in the game's own setting at real size (1080p, 77 px a tile), flashlight and daylight, beside the player's sprite and today's Blind Maw.
python3 show.py <dog_walk|gaunt_walk> <strips dir> <painted.npz> <out dir> <name>      (from the repo root)      walk_<light>.gif, four.png, stills_<light>.png"""
import sys, math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import importlib
from render import TILE as U, VIEWS, shot, frame
WHO, S, NPZ, OUT, NAME = sys.argv[1:6]; walk = importlib.import_module(WHO); FR, MS, STRIDE = walk.FR, walk.MS, walk.STRIDE; body = walk.Body(NPZ); W, H, FOOT = body.canvas; BIG = W > 160; R = 'Assets/Resources/Sprites/'; F = ImageFont.load_default(15); strips = {(v, l): Image.open(f'{S}/{v}_{l}.png') for v in VIEWS for l in ('day', 'lamp')}
floor = Image.open('maps/renders/floors_1.png').convert('RGB').crop((900, 200, 1156, 328)); game = lambda im, w, h: im.resize((w, h), 0)
def ground(w, h): a = np.array(game(floor, 8 * U, 4 * U)); a = np.hstack([a, a[:, ::-1]]); a = np.vstack([a, a[::-1]]); return np.tile(a, (h // len(a) + 1, w // a.shape[1] + 1, 1))[:h, :w].astype(float)
# the game draws a 32 px armour cell one tile wide and the Blind Maw at 32 px a tile (UnitSprites.cs), both with hard pixels
player = game(Image.open(R + 'armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)), U, U); maw = Image.open(R + 'Mutants/mutant_hd_blind_maw.png').convert('RGBA'); maw = maw.crop(maw.getbbox()); maw = game(maw, round(maw.width * U / 32), round(maw.height * U / 32))
def beam(x, y, px, py): dx, dy = (px - x) / U, (y - py) / U; r = np.hypot(dx, dy) + .05; a = np.abs(np.arctan2(dy, dx)); return np.clip(1.25 - a / math.radians(36), 0, 1) ** 1.2 * np.clip(1.25 - r / 8.5, 0, 1) * np.clip(r * 1.6, 0, 1)
def dim(im, k): a = np.array(im).astype(float); a[..., :3] *= np.array(k); return Image.fromarray(a.clip(0, 255).astype(np.uint8), 'RGBA')
def shadow(im, x, y, w, a=100): q = 4; d = Image.new('L', (int(w * 2 + 8) * q, int(w * .7 + 8) * q)); ImageDraw.Draw(d).ellipse((4 * q, 4 * q, d.width - 4 * q, d.height - 4 * q), fill=a); d = d.resize((d.width // q, d.height // q), 1); im.paste((0, 0, 0), (int(x - d.width / 2), int(y - d.height / 2)), d)
LIMBS = [k for k in ('FR', 'FL', 'HR', 'HL')]; _feet = {}
def feet(v, i):
    """Where each hand and foot is on the ground on screen, from the point under him, and how high it is held."""
    if (v, i) not in _feet:
        P = body.pose(i); yaw, el = map(math.radians, VIEWS[v]); out = []
        for k in LIMBS: q = P[[p == k + '3' for p in body.part]]; m = q.mean(0); out.append(((m[0] * math.cos(yaw) - m[1] * math.sin(yaw)) * U / 32, -(m[0] * math.sin(yaw) + m[1] * math.cos(yaw)) * math.sin(el) * U / 32, q[:, 2].min()))
        _feet[v, i] = out
    return _feet[v, i]
def under(im, v, i, x, y):
    """His shadow: a soft one across the ground between his feet, and a dark one under each foot that stands."""
    f = feet(v, i % FR); xs, ys = [a[0] for a in f], [a[1] for a in f]; cx, cy = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2; q = 4; w, h = 300, 160; d = Image.new('L', (w * q, h * q)); rx, ry = (max(xs) - min(xs)) / 2 + (12 if BIG else 9), (max(ys) - min(ys)) / 2 + (8 if BIG else 6); e = ImageDraw.Draw(d)
    e.ellipse(((w / 2 - rx) * q, (h / 2 - ry) * q, (w / 2 + rx) * q, (h / 2 + ry) * q), fill=55)
    for fx, fy, up in f: r = (11 if BIG else 7) * (1 - min(up, 5) / 9); e.ellipse(((w / 2 + fx - cx - r) * q, (h / 2 + fy - cy - r * .45) * q, (w / 2 + fx - cx + r) * q, (h / 2 + fy - cy + r * .45) * q), fill=int(125 * (1 - min(up, 5) / 6)))
    d = d.filter(ImageFilter.GaussianBlur(5)).resize((w, h), 1); im.paste((0, 0, 0), (round(x + cx - w / 2), round(y + cy - h / 2)), d)
def scene(w, h, light, px, py, mx, my, dogs):
    """dogs: (view, frame, x, y of the ground under him)"""
    g = ground(w, h); X, Y = np.meshgrid(np.arange(w) + .5, np.arange(h) + .5); lamp = light == 'lamp'
    if lamp: g = g * (.10 + .82 * beam(X, Y, px, py) + .10 * np.clip(1 - np.hypot(X - px, Y - py) / U / 1.3, 0, 1))[..., None] * (1, .95, .82) + 3
    im = Image.fromarray(g.clip(0, 255).astype(np.uint8)).convert('RGB')
    for y, what in sorted([(py + .42 * U, 'player'), (my, 'maw')] + [(d[3], d) for d in dogs], key=lambda t: t[0]):
        if what == 'player': shadow(im, px + 14, y, 22); p = dim(player.transpose(0), (.62, .60, .53) if lamp else (1, 1, 1)); im.paste(p, (int(px + 14 - U / 2), int(y - U * .97)), p)
        elif what == 'maw': k = .25 + .75 * float(beam(mx, my, px, py)); shadow(im, mx, y, 44); p = dim(maw, (k, k * .96, k * .86) if lamp else (1, 1, 1)); im.paste(p, (int(mx - p.width / 2), int(y - p.height + 3)), p)
        else: v, i, x, y = what; under(im, v, i, x, y); s = strips[v, light].crop((i % FR * W, 0, i % FR * W + W, H)); k = min(1, .22 + 1.0 * float(beam(x, y - 12, px, py))) if lamp else 1; s = s if k == 1 else dim(s, (k, k, k));  im.paste(s, (round(x - W / 2), round(y - H + FOOT)), s)
    return im
PATH = dict(side=((1.7, 2.75), (1, 0), 'side'), tq=((1.9, 2.0), (.707, .5), 'three-quarter'), front=((3.1, 1.5), (0, 1), 'toward us'), tqa=((1.9, 3.5), (.707, -.5), 'three-quarter, away'), back=((3.1, 3.5), (0, -1), 'away')); PW, PH, LAPS = 6 * U, 4 * U, 3
if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    for l in ('lamp', 'day'):
        frames = []
        for n in range(FR * LAPS):
            o = Image.new('RGB', (PW * 3 + 8, PH * 2 + 4), (30, 30, 34)); d = ImageDraw.Draw(o)
            for a, (v, ((x, y), (dx, dy), name)) in enumerate(PATH.items()): go = STRIDE / 32 * n / FR; im = scene(PW, PH, l, 5.3 * U, 2.3 * U, .95 * U, 1.35 * U, [(v, n, (x + dx * go) * U, (y + dy * go) * U)]); ImageDraw.Draw(im).text((6, 4), name, fill=(235, 230, 210) if l == 'lamp' else (20, 20, 20), font=F); o.paste(im, (a % 3 * (PW + 4), a // 3 * (PH + 4)))
            for j, t in enumerate((NAME, 'flashlight' if l == 'lamp' else 'daylight', 'real size at 1080p (77 px a tile)', "left: today's Blind Maw", "right: the player's sprite from the game")): d.text((2 * (PW + 4) + 16, PH + 20 + 24 * j), t, fill=(240, 220, 150) if j == 0 else (190, 186, 170), font=F)
            frames.append(o)
        # a GIF has 256 colours: half are kept for him, half for the rest of the scene
        him = np.concatenate([np.array(s)[np.array(s)[..., 3] > 200][:, :3] for (v, q), s in strips.items() if q == l]); far = np.abs(him.astype(int) - him.mean(1, keepdims=True)).max(1) > 28; him = np.concatenate([him] + [him[far]] * 3); him = him[:len(him) // 400 * 400].reshape(-1, 400, 3); cols = lambda im, n: np.array(im.quantize(n, method=0, kmeans=2).getpalette()[:n * 3], np.uint8); pal = Image.new('P', (1, 1)); pal.putpalette(np.concatenate([cols(Image.fromarray(him), 120), cols(frames[4], 136)]).tolist())
        q = [f.quantize(palette=pal, dither=0) for f in frames]; q[0].save(f'{OUT}/walk_{l}.gif', save_all=True, append_images=q[1:], duration=MS, loop=0)
    w, h = (12 if BIG else 10) * U, (8 if BIG else 6) * U; pack = [('side', 1, 4.0, 5.0), ('tq', 5, 4.2, 2.8), ('tqa', 3, 6.4, 7.4), ('side', 6, 7.4, 4.0)] if BIG else [('side', 1, 3.6, 4.0), ('tq', 5, 3.3, 2.2), ('tqa', 3, 4.6, 5.3), ('side', 6, 6.0, 2.8)]; o = Image.new('RGB', (w * 2 + 6, h), (30, 30, 34))
    for k, l in enumerate(('lamp', 'day')): o.paste(scene(w, h, l, (11.0 if BIG else 9.0) * U, (4.6 if BIG else 3.5) * U, 1.3 * U, 3.2 * U, [(v, i, x * U, y * U) for v, i, x, y in pack]), (k * (w + 6), 0))
    o.save(f'{OUT}/four.png')
    # the eight frames, side and three-quarter larger: the same drawing made at a larger size, not an enlarged picture
    dog = body; Z = 2 if BIG else 4
    for l, bg in (('day', (118, 120, 117)), ('lamp', (24, 24, 23))):
        o = Image.new('RGB', (W * Z * 4, H * Z * 4), bg); d = ImageDraw.Draw(o); f = ImageFont.load_default(22)
        for a, v in enumerate(('side', 'tq')):
            for i in range(FR): s = shot(*frame(dog, i), v, l, U * Z); x, y = i % 4 * W * Z, (a * 2 + i // 4) * H * Z; o.paste(s, (x, y), s); d.text((x + 10, y + 8), f'{i + 1}', fill=(235, 220, 160), font=f)
        o.save(f'{OUT}/stills_{l}.png')
