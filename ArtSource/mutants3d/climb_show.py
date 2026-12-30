"""The climbing test, step 1, from what the game's own code draws (harness: LIVEGAUNT_CLIMB=<path> ... only LiveGauntClimbChecks writes <path>0.bin and <path>1.bin). Real size (77 px a tile), real speed, the game's 30 degrees.
python3 climb_show.py <film.bin> <scene 0|1|2> <floor.png, 32 px a tile> <out> gif | sheet <s> [<s> ...] | close <s> [<s> ...]"""
import sys, math, os
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw
import live_show as L
from live_show import U, F, RES, GROUND, DT
# as in Program.cs (ClimbRoute.Things): x, y (the Gaunt's own place: drawn GROUND lower), width, depth, drawn height; the prop
THINGS = [[(6, 3.5, 1, .375, .78, 'p_crate_1')], [(2.6, 3.5, 1.44, .12, .70, 'p_jersey_0'), (4.04, 3.5, 1.44, .12, .70, 'p_jersey_10'), (7, 3.5, 1.22, .31, .30, 'p_sandbags_0'), (8.2, 3.5, 1.22, .31, .30, 'p_sandbags_3'), (10.7, 3.5, 1, .30, .14, 'body')],
    [(6, 2.02 + y, 1, .375, .78, 'p_crate_1') for y in range(3)]]          # 2: a hunt by the game's own rules (LIVEGAUNT_COVER)
def prop(name):
    if name == 'body': s = Image.open(RES + 'Sprites/armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).rotate(90, expand=True).resize((U, round(U * .62)), 0); return s, 0, .44
    q = next(l.split() for l in open(RES + 'Sprites/skin_furniture_meta.txt') if l.startswith(name + ' ')); x, y, w, h = map(int, q[1:5]); s = Image.open(RES + 'Sprites/skin_furniture.bytes').convert('RGBA').crop((x, y, x + w, y + h)); base = (37 if 'crate' in name else 26 if 'jersey' in name else 20)
    return s.resize((round(w * U / 32), round(h * U / 32)), 0), 1 / 32, base / 32
def put(im, s, x, y): q = Image.fromarray(im.clip(0, 255).astype(np.uint8)); q.paste(s, (round(x), round(y)), s); im[:] = np.asarray(q)
def scene(f, what):
    im = L.floor.copy(); gx, gy = f['g'][0] * U, (f['g'][1] + GROUND) * U; px, py = f['p'][0] * U, (f['p'][1] + .45) * U; m = f['mesh']; n = f['behind']; wide = np.ptp(m[:, 0]) * U * .40
    def man(): L.shadow(im, px, py, 24, 9, .45); put(im, L.MAN, px - U / 2, py - U * .97)
    L.shadow(im, gx, gy, wide, wide * .42, .42 if f['top'] < .05 else .16)
    if py < gy: man()
    if n: L.draw(im, None, m[:n], gx, gy)
    for x, y, w, d, h, name in THINGS[what]:
        s, left, base = PROP[name]; put(im, s, (x - left) * U, (y + d + GROUND - base) * U)
        # his shadow on the top of what he is on, and nowhere else
        x0, x1, y0, y1 = [round(q * U) for q in (x, x + w, y + GROUND - h, y + d + GROUND - h)]; on = 1 - min(1., math.hypot(max(0, x - f['g'][0], f['g'][0] - x - w), 1.4 * max(0, y - f['g'][1], f['g'][1] - y - d)) / 1.1)
        if on > 0: part = im[y0:y1, x0:x1]; yy, xx = np.mgrid[y0:y1, x0:x1]; q = np.clip(1.3 - ((xx - gx) / wide) ** 2 - ((yy - gy + h * U) / (wide * .5)) ** 2, 0, 1) * .5 * on; part *= 1 - q[..., None]
    L.draw(im, None, m[n:], gx, gy)
    if py >= gy: man()
    return im
def init(film, what, path):
    global FILM, WHAT, PROP; WHAT = what; fl = Image.open(path).convert('RGB'); L.floor = np.asarray(fl.resize((round(fl.width * U / 32), round(fl.height * U / 32)), 0)).astype(np.float32); FILM = L.film(film); PROP = {t[5]: prop(t[5]) for t in THINGS[what]}
def frame(n):
    im = Image.fromarray(scene(FILM[n], WHAT).clip(0, 255).astype(np.uint8)); ImageDraw.Draw(im).text((8, 6), f"{n * (.05 if WHAT == 2 else DT):4.1f} s   {FILM[n]['hit']}", fill=(240, 220, 150), font=F); return im
if __name__ == '__main__':
    A, B, FL, OUT, MODE, *R = sys.argv[1:]; init(A, int(B), FL)
    if MODE == 'gif':
        with Pool(4, init, (A, int(B), FL)) as P: S = P.map(frame, range(0, len(FILM), 1 if B == '2' else 2), 20)
        pal = S[len(S) // 2].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=50 if B == '2' else 40, loop=0); print(S[0].size, len(S), os.path.getsize(OUT) // 1000, 'kB')
    else:
        k, z = (260, 1) if MODE == 'sheet' else (190, 3); cols = 7 if z == 1 else 3; o = Image.new('RGB', (cols * k * z, -(-len(R) // cols) * (k - 30) * z))
        for i, t in enumerate(R): n = min(len(FILM) - 1, round(float(t) / DT)); im = Image.fromarray(scene(FILM[n], WHAT).clip(0, 255).astype(np.uint8)); cx, cy = FILM[n]['g'][0] * U, (FILM[n]['g'][1] + GROUND) * U - 45; c = im.crop((round(cx - k / 2), round(cy - (k - 30) / 2), round(cx + k / 2), round(cy + (k - 30) / 2))).resize((k * z, (k - 30) * z), 0); ImageDraw.Draw(c).text((4, 2), t, fill=(255, 255, 0), font=F); o.paste(c, (i % cols * k * z, i // cols * (k - 30) * z))
        o.save(OUT)
