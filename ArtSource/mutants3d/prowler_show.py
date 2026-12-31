"""The live Veil or Dread Prowler from what the game's own code draws (harness: LIVEKIND=Veil LIVEPROWLER=<film.bin> ... only LiveProwlerChecks). Real size, real speed; maw_show.py with the skin named, and the cloak: 30% of him left, holes while it fades.
python3 prowler_show.py <veil_prowler|dread_prowler> <film.bin> <floor.png> <out> list | sheet <s> [<s> ...] | gif <from s> <to s> [close] ..."""
import sys, os
import numpy as np
from PIL import Image
KIND = sys.argv.pop(1) if len(sys.argv) > 1 else 'veil_prowler'
import live_show as L, maw_show as S
S.SKIN = np.array(Image.open(L.RES + f'Models/live_{KIND}_skin.bytes').convert('RGBA')).astype(np.float32); L.SKIN = S.SKIN; WHOLE = S.SKIN
def holes(step):
    h, w = WHOLE.shape[:2]; y, x = np.mgrid[0:h, 0:w]; y = h - 1 - y; q = lambda n: n & 0xffffffff; a = q((x // 2).astype(np.uint64) * 73856093) ^ q((y // 2).astype(np.uint64) * 19349663); a ^= a >> np.uint64(13); a = q(a * np.uint64(1274126177)); a ^= a >> np.uint64(16); s = WHOLE.copy(); s[..., 3][(a & np.uint64(1023)) < 1024 * (step + .5) / 6 * .7] = 0; return s
draw0 = L.draw
def draw(im, nm, m, ox, oy, k=L.U):
    f = NOW[0]; fade, step = (float(f[1]), int(f[2])) if len(f) > 1 else (0., -1); S.SKIN = holes(step) if step >= 0 else WHOLE
    if fade > 0: S.SKIN = S.SKIN.copy(); S.SKIN[..., 3] *= 1 - .7 * fade
    draw0(im, nm, m, ox, oy, k); S.SKIN = WHOLE
NOW = [['']]; scene0 = S.scene
def scene(f): NOW[0] = f['hit'].split('|'); return scene0(f)
L.draw = draw; S.scene = scene
frame0 = S.frame
def frame(a): f = S.FILM[a[0]]; return frame0(a)
def names(film): return film
if __name__ == '__main__':
    A, FL, OUT, MODE, *R = sys.argv[1:]; S.init(A, FL); film = S.FILM
    if MODE == 'list':
        last = None
        for i, f in enumerate(film):
            n = f['hit'].split('|')[0]
            if n != last: print(round(i * S.DT, 2), n or '-', end=' | '); last = n
        print(round(len(film) * S.DT, 2))
    elif MODE == 'gif':
        from multiprocessing import Pool
        close = 'close' in R; R = [float(r) for r in R if r != 'close']; N = [(n, close) for a, b in zip(R[::2], R[1::2]) for n in range(round(a / S.DT), min(len(film), round(b / S.DT)), 2)]
        with Pool(4) as P: Q = P.map(frame, N, 12)
        pal = Q[len(Q) // 2].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in Q]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=40, loop=0); print(OUT, Q[0].size, len(Q), os.path.getsize(OUT) // 1000, 'kB')
    else:
        from PIL import ImageDraw
        k = 240; cols = 7; o = Image.new('RGB', (cols * k, -(-len(R) // cols) * 200))
        for i, t in enumerate(R): f = film[min(len(film) - 1, round(float(t) / S.DT))]; im = Image.fromarray(scene(f).clip(0, 255).astype(np.uint8)); cx, cy = f['g'][0] * L.U, (f['g'][1] + L.GROUND) * L.U - 40; c = im.crop((round(cx - k / 2), round(cy - 100), round(cx + k / 2), round(cy + 100))); ImageDraw.Draw(c).text((4, 2), f"{t} {f['hit'][:9]}", fill=(255, 255, 0), font=L.F); o.paste(c, (i % cols * k, i // cols * 200))
        o.save(OUT)
