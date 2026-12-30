"""The live Gaunt's strikes and moves up close, twice the game's size, real speed, the newest version alone (films: harness, LIVEGAUNT_HITS and LIVEGAUNT_MOVES, only LiveGauntChecks).
python3 live_close.py <hits.bin> <moves.bin> <floor.png, 32 px a tile> <strikes.gif> <moves.gif>"""
import sys, math, os
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw
import live_show as L
from live_show import U, F, DT, GROUND
K = 250; TAKES = [(2, 'stab, from the side'), (0, 'stab, toward the camera'), (5, 'swipe, from the side'), (3, 'swipe, toward the camera')]
def init(a, b, fl): global HITS, MOVES; L.floor = L.ground(fl); HITS, MOVES = L.film(a), L.film(b)
def close(f, text):
    im = Image.fromarray(L.scene(f, True).clip(0, 255).astype(np.uint8)); cx, cy = f['g'][0] * U + (40 if 'side' in text else 0), (f['g'][1] + GROUND) * U - 40; c = im.crop((round(cx - K / 2), round(cy - K / 2), round(cx + K / 2), round(cy + K / 2))).resize((K * 2, K * 2), 0); ImageDraw.Draw(c).text((8, 6), text, fill=(255, 235, 150), font=F); return c
def strike(n): o = Image.new('RGB', (K * 8 + 24, K * 2)); [o.paste(close(HITS[t * 160 + n], s), (i * (K * 2 + 8), 0)) for i, (t, s) in enumerate(TAKES)]; return o
def move(n): return close(MOVES[n], MOVES[n]['hit'])
def gif(S, out): pal = S[len(S) // 3].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; q[0].save(out, save_all=True, append_images=q[1:], duration=40, loop=0); print(out, S[0].size, len(S), os.path.getsize(out) // 1000, 'kB')
if __name__ == '__main__':
    A, B, FL, O1, O2 = sys.argv[1:]; init(A, B, FL)
    with Pool(4, init, (A, B, FL)) as P: gif(P.map(strike, range(16, 160, 2), 8), O1); gif(P.map(move, range(0, len(MOVES), 2), 12), O2)
    s = Image.new('RGB', (2000, 1500))
    for i, (t, n) in enumerate(((0, 44), (0, 56), (0, 62), (0, 66), (1, 10), (1, 44), (1, 62), (1, 90))): s.paste(close(HITS[t * 160 + n], TAKES[t][1] + f' {n * DT:.2f}'), (i % 4 * 500, i // 4 * 500))
    for i, n in enumerate((25, 45, 65, 95)): s.paste(close(MOVES[n], f"{MOVES[n]['hit']} {n * DT:.2f}"), (i * 500, 1000))
    s.save(O1.replace('.gif', '.png'))
