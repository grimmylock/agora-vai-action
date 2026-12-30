"""The live Blind Maw from what the game's own code draws (harness: LIVEMAW=<film.bin> ... only LiveMawChecks). Real size (77 px a tile), real speed; its skin with crisp texels, as in the game.
python3 maw_show.py <film.bin> <floor.png, 32 px a tile> <out> list | sheet <s> [<s> ...] | gif <from s> <to s> [close]"""
import sys, os
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw
import live_show as L
from live_show import U, F, RES, GROUND
SKIN = np.array(Image.open(RES + 'Models/live_maw_skin.bytes').convert('RGBA')).astype(np.float32)
def crisp(uv, scale): h, w = SKIN.shape[:2]; return SKIN[np.clip(((1 - uv[:, 1]) * h).astype(int), 0, h - 1), np.clip((uv[:, 0] * w).astype(int), 0, w - 1)]
L.sample = crisp; DT = .02
def put(im, s, x, y): q = Image.fromarray(im.clip(0, 255).astype(np.uint8)); q.paste(s, (round(x), round(y)), s); im[:] = np.asarray(q)
def scene(f):
    im = FLOOR.copy(); gx, gy = f['g'][0] * U, (f['g'][1] + GROUND) * U; px, py = f['p'][0] * U, (f['p'][1] + .45) * U; m = f['mesh']; wide = np.ptp(m[:, 0]) * U * .42
    def man():
        if 0 < px < im.shape[1] and 60 < py < im.shape[0]: L.shadow(im, px, py, 24, 9, .45); put(im, L.MAN, px - U / 2, py - U * .97)
    L.shadow(im, gx, gy, wide, wide * .42, .42)
    if py < gy: man()
    L.draw(im, None, m, gx, gy)
    if py >= gy: man()
    return im
def init(film, fl): global FILM, FLOOR; i = Image.open(fl).convert('RGB'); FLOOR = np.asarray(i.resize((round(i.width * U / 32), round(i.height * U / 32)), 0)).astype(np.float32); FILM = L.film(film)
def frame(a):
    n, close = a; f = FILM[n]; im = Image.fromarray(scene(f).clip(0, 255).astype(np.uint8))
    if close: k = 125; cx, cy = f['g'][0] * U, (f['g'][1] + GROUND) * U - 40; im = im.crop((round(cx - k), round(cy - k), round(cx + k), round(cy + k))).resize((k * 4, k * 4), 0)
    ImageDraw.Draw(im).text((8, 6), f['hit'], fill=(255, 235, 150), font=F); return im
if __name__ == '__main__':
    A, FL, OUT, MODE, *R = sys.argv[1:]; init(A, FL)
    if MODE == 'list':
        last = None
        for i, f in enumerate(FILM):
            if f['hit'] != last: print(round(i * DT, 2), f['hit'] or '-', end=' | '); last = f['hit']
        print(round(len(FILM) * DT, 2))
    elif MODE == 'gif':
        N = [(n, 'close' in R) for n in range(round(float(R[0]) / DT), min(len(FILM), round(float(R[1]) / DT)), 2)]
        with Pool(4, init, (A, FL)) as P: S = P.map(frame, N, 12)
        pal = S[len(S) // 2].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=40, loop=0); print(OUT, S[0].size, len(S), os.path.getsize(OUT) // 1000, 'kB')
    else:
        k = 240; cols = 7; o = Image.new('RGB', (cols * k, -(-len(R) // cols) * 200))
        for i, t in enumerate(R):
            f = FILM[min(len(FILM) - 1, round(float(t) / DT))]; im = Image.fromarray(scene(f).clip(0, 255).astype(np.uint8)); cx, cy = f['g'][0] * U, (f['g'][1] + GROUND) * U - 40; c = im.crop((round(cx - k / 2), round(cy - 100), round(cx + k / 2), round(cy + 100))); ImageDraw.Draw(c).text((4, 2), f"{t} {f['hit'][:9]}", fill=(255, 255, 0), font=F); o.paste(c, (i % cols * k, i // cols * 200))
        o.save(OUT)
