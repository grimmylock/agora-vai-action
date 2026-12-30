"""Step 1: the plain grey body from eight sides, 30 degrees up, on a real floor at game size (77 px a tile), beside the player, the Prowler and today's Maw; and the same eight at three times the size.
python3 show_body.py <maw body.npz> <prowler painted.npz> <floor.png, 32 px a tile> <out.png> [<length in tiles>]"""
import sys, os, math
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from PIL import Image, ImageDraw, ImageFont
from render import raster, heading, creature, frame, shot, unit
RES = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Sprites/'); U = 77; F = ImageFont.load_default(17); SS = 4
def grey(z, yaw, el, tile, scale=1.):
    """Plain clay: one light from the upper left, a little sky, and the dark that gathers in hollows. -> picture, where the ground under him is in it."""
    v, f = z['v'] * scale, z['f']; k = tile / 32 * SS; yaw, el = math.radians(yaw), math.radians(el); c, s = math.cos(yaw), math.sin(yaw); X, Y = v[:, 0] * c - v[:, 1] * s, v[:, 0] * s + v[:, 1] * c; e = np.stack([X, v[:, 2] * math.cos(el) + Y * math.sin(el), v[:, 2] * math.sin(el) - Y * math.cos(el)], 1); w = h = int(2.9 * tile) * SS
    T, B, _ = raster(np.stack([w / 2 + e[:, 0] * k, h * .68 - e[:, 1] * k, -e[:, 2]], 1), f, w, h); on = T >= 0; t, b = T[on], B[on]; tri = e[f]; fn = np.cross(tri[:, 1] - tri[:, 0], tri[:, 2] - tri[:, 0]); vn = np.zeros_like(e); [np.add.at(vn, f[:, i], fn) for i in range(3)]; vn = unit(vn); n = unit(unit((vn[f[t]] * b[..., None]).sum(1)) * .45 + unit(fn)[t] * .55)
    d = unit(np.array((-.5, .72, .48))); r = unit(np.cross((0, 1, .01), d)); u = np.cross(d, r); S = 420; q = S / 95 / max(scale, .6); at = lambda P: np.stack([S / 2 + (P @ r) * q, S / 2 - (P @ u) * q, -(P @ d)], 1); L = raster(at(e), f, S, S)[2]; pos = (tri[t] * b[..., None]).sum(1); a = at(pos + n * .5); dark = np.mean([L[np.clip((a[:, 1] + j).astype(int), 0, S - 1), np.clip((a[:, 0] + i).astype(int), 0, S - 1)] < a[:, 2] - .8 for i in (-1.5, 0, 1.5) for j in (-1.5, 0, 1.5)], 0)
    deep = z['inner'].astype(float)[f[t]]; hollow = (deep * b).sum(1); lit = (.36 + .10 * n[:, 1] + .62 * np.clip(n @ d, 0, 1) * (1 - .8 * dark)) * (1 - .55 * hollow); im = np.zeros((h, w, 4)); im[on] = np.c_[np.repeat(lit[:, None], 3, 1) * 190, np.full(len(t), 255.)]; im = im.reshape(h // SS, SS, w // SS, SS, 4).mean((1, 3)); a = im[..., 3:]; im[..., :3] /= np.maximum(a / 255, 1e-3); return Image.fromarray(im.clip(0, 255).astype(np.uint8), 'RGBA'), (w // SS // 2, int(h * .68) // SS)
def put(o, s, at, x, y): o.paste(s, (round(x - at[0]), round(y - at[1])), s)
def shade(o, x, y, rx, ry): m = Image.new('L', (int(rx * 2) * 3, int(ry * 2) * 3)); ImageDraw.Draw(m).ellipse((0, 0, m.width - 1, m.height - 1), fill=95); m = m.resize((m.width // 3, m.height // 3), 1); o.paste((0, 0, 0), (round(x - rx), round(y - ry)), m)
if __name__ == '__main__':
    A, P, FL, OUT, *R = sys.argv[1:]; z = np.load(A); long = float(R[0]) if R else 1.31; k = long * 32 / np.ptp(z['v'][:, 0]); fl = Image.open(FL).convert('RGB'); names = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right'); W = 1640
    o = Image.new('RGB', (W, 1010), (30, 30, 34)); D = ImageDraw.Draw(o); g = fl.crop((60, 70, 60 + round(W / U * 32) if fl.width > 60 + W / U * 32 else fl.width, 236)); g = g.resize((round(g.width * U / 32), round(g.height * U / 32)), 0); o.paste(g, (0, 28)); o.paste(g, (g.width, 28)); D.rectangle((0, 28 + g.height, W, 1010), fill=(30, 30, 34))
    D.text((8, 5), f'GAME SIZE, 30 degrees, {long:.2f} tiles long. Plain grey: eight directions; then today\'s Maw, the player and the Prowler', fill=(240, 220, 150), font=F); y = 28 + 150
    for i in range(8):
        (yaw, el), _ = heading(i * 45, 30); s, at = grey(z, yaw, el, U, k); x = 95 + i % 8 * 140; shade(o, x, y, 40 * long / 1.31, 20 * long / 1.31); put(o, s, at, x, y); D.text((x - 34, y + 40), names[i], fill=(230, 230, 230), font=ImageFont.load_default(13))
    m = Image.open(RES + 'Mutants/mutant_hd_blind_maw.png').convert('RGBA'); m = m.resize((round(m.width * U / 32), round(m.height * U / 32)), 0); x = 95 + 8 * 140 + 10; shade(o, x, y, 48, 14); o.paste(m, (x - m.width // 2, y - m.height + 6), m); man = Image.open(RES + 'armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).resize((U, U), 0); shade(o, x + 120, y, 22, 7); o.paste(man, (x + 120 - U // 2, y - U + 4), man)
    dog = creature('dog_walk', P); dog.canvas = (190, 170, 60); (yaw, el), _ = heading(0, 30); s = shot(*frame(dog, 0, True), (yaw, el), 'day', U); shade(o, x + 230, y, 44, 12); put(o, s, (s.width / 2, s.height - 60), x + 230, y)
    D.text((8, y + 62), 'The same at 1.9 tiles long:', fill=(240, 220, 150), font=F)
    for i, a in enumerate((0, 45, 90, 180, 225, 270, 315)): s, at = grey(z, *heading(a, 30)[0], U, k * 1.9 / long); x = 100 + i * 195; shade(o, x, y + 185, 60, 27); put(o, s, at, x, y + 185)
    o.paste(man, (1480 - U // 2, y + 185 - U + 4), man)
    top = 28 + g.height + 8
    for i in range(8): (yaw, el), _ = heading(i * 45, 30); s, at = grey(z, yaw, el, 210, k * 1.0); s = s.crop((s.width // 2 - 200, at[1] - 215, s.width // 2 + 200, at[1] + 90)); o.paste(s, (i % 4 * 410, top + i // 4 * 285), s); D.text((i % 4 * 410 + 8, top + i // 4 * 285 + 4), names[i], fill=(240, 220, 150), font=F)
    o.save(OUT)
