"""2026-12-07 (Yan: "i hate that ground tile, its green and weird, does not fit a lab"): four lab floors drawn in code (64x64 = 4x4 cells of 16 px), registered in ground.py as g_labconcrete / g_labsteel / g_lablino / g_labgrate. Which zone uses which: WorldArt.LabFloorFor. Usage: python3 lab_floors.py <outdir> writes previews."""
import sys, os, random
from PIL import Image
S = 64
def mk(base, seed, fn):
    r = random.Random(seed); im = Image.new("RGBA", (S, S), base + (255,)); p = im.load(); fn(im, p, r); return im
def sh(c, k): return tuple(max(0, min(255, int(v * k))) for v in c[:3])
def noise(p, r, cols, n):
    for _ in range(n): p[r.randrange(S), r.randrange(S)] = r.choice(cols) + (255,)
def crack(p, r, col):
    x, y = r.randrange(S), r.randrange(S)
    for _ in range(r.randrange(4, 9)):
        p[x % S, y % S] = col + (255,); x += r.choice((-1, 0, 1, 1)); y += r.choice((0, 1, 1))

def concrete(im, p, r):
    B = (112, 116, 120)
    # 2x2-tile slabs (32px), each slab slightly different shade, dark joints, lit top/left edge
    for sy in range(2):
        for sx in range(2):
            k = r.uniform(0.93, 1.07)
            for y in range(32):
                for x in range(32):
                    p[sx * 32 + x, sy * 32 + y] = sh(B, k) + (255,)
    noise(p, r, [sh(B, 1.12), sh(B, .88), sh(B, .8)], 260)
    for k in (0, 32):
        for i in range(S):
            p[k, i] = sh(B, .62) + (255,); p[i, k] = sh(B, .62) + (255,)
            p[(k + 1) % S, i] = sh(B, 1.14) + (255,); p[i, (k + 1) % S] = sh(B, 1.14) + (255,)
    for _ in range(2): crack(p, r, sh(B, .65))
def steel(im, p, r):
    B = (74, 84, 96)
    for ty in range(4):
        for tx in range(4):
            k = r.uniform(0.94, 1.06); x0, y0 = tx * 16, ty * 16
            for y in range(16):
                for x in range(16):
                    c = sh(B, k)
                    if x == 0 or y == 0: c = sh(B, k * 0.62)          # seam
                    elif x == 1 or y == 1: c = sh(B, k * 1.16)        # lit lip
                    p[x0 + x, y0 + y] = c + (255,)
            # diamond tread: little raised dashes in a staggered grid
            for dy in range(3, 15, 4):
                for dx in range(3 + (dy // 4 % 2) * 2, 15, 4):
                    for q in ((0, 0), (1, 0), (2, 0)): 
                        xx, yy = x0 + dx + q[0] - 1, y0 + dy
                        if xx < x0 + 15: p[xx, yy] = sh(B, k * 1.22) + (255,)
                    for q in ((0, 1), (1, 1), (2, 1)):
                        xx, yy = x0 + dx + q[0] - 1, y0 + dy + 1
                        if xx < x0 + 15 and yy < y0 + 16: p[xx, yy] = sh(B, k * .7) + (255,)
            for (bx, by) in ((2, 2), (13, 2), (2, 13), (13, 13)):           # bolts
                p[x0 + bx, y0 + by] = sh(B, 1.35) + (255,); p[x0 + bx + 1, y0 + by + 1] = sh(B, .55) + (255,)
    noise(p, r, [sh(B, .8), sh(B, 1.1)], 90)
def lino(im, p, r):
    A, Bc = (150, 154, 150), (132, 138, 138)
    for ty in range(4):
        for tx in range(4):
            c = A if (tx + ty) % 2 == 0 else Bc; k = r.uniform(.96, 1.04); x0, y0 = tx * 16, ty * 16
            for y in range(16):
                for x in range(16):
                    cc = sh(c, k)
                    if x == 0 or y == 0: cc = sh(c, .55)                   # grout
                    elif x == 1 or y == 1: cc = sh(c, 1.08)
                    p[x0 + x, y0 + y] = cc + (255,)
            for _ in range(r.randrange(2, 5)):                            # scuffs
                sx, sy = x0 + r.randrange(3, 13), y0 + r.randrange(3, 13)
                for d in range(r.randrange(2, 4)): p[sx + d, sy] = sh(c, .78) + (255,)
    noise(p, r, [sh(A, .85), sh(Bc, 1.1)], 120)
def grate(im, p, r):
    D = (30, 33, 38); M = (92, 98, 106)
    for ty in range(4):
        for tx in range(4):
            x0, y0 = tx * 16, ty * 16
            for y in range(16):
                for x in range(16):
                    c = D
                    if x in (0, 15) or y in (0, 15): c = sh(M, .7)         # frame
                    elif x in (1, 14) or y in (1, 14): c = sh(M, 1.15)
                    elif x % 3 == 2: c = M if y % 5 != 4 else sh(M, 1.1)   # bars with cross rods
                    elif x % 3 == 0 and x not in (3,): c = sh(M, .55)
                    p[x0 + x, y0 + y] = c + (255,)
            if r.random() < .25:                                           # a bent bar / debris
                bx = x0 + r.randrange(3, 12)
                for y in range(3, 13): p[bx, y0 + y] = sh(M, .45) + (255,)
    noise(p, r, [sh(M, .4)], 60)
V = {"A_cold_concrete": (concrete, (112, 116, 120)), "B_steel_plate": (steel, (74, 84, 96)), "C_linoleum": (lino, (150, 154, 150)), "D_grated_metal": (grate, (30, 33, 38))}
if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    for n, (fn, b) in V.items(): mk(b, 5, fn).save(os.path.join(out, n + ".png"))
