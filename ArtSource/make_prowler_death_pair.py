"""Dread Prowler and Veil Prowler deaths on Yan's own dead poses (2026-12-06, Yan: "Here it is for both, separate them and do both"), same recipe as the Pallid Prowler's
(make_prowler_death_yan.py): zero credits, nothing redrawn.
1. His one image (ArtSource/refs/prowler/yan_dead_poses_dread_veil_gemini.jpg, 2624x1632: the brown spiked dog with orange eyes on the left = Dread Prowler, the blue-black one with a red eye
   on the right = Veil Prowler; checked against mutant_hd_dread_prowler.png and mutant_hd_veil_prowler.png) is cut in two and each half snapped to its pixel grid (about 20.9 px a block,
   measured per half): the median colour of each block centre, the background removed by a flood fill from the edges, every colour close to one of that stand sprite's colours becomes that colour,
   the rest (blood reds, drool) merged to a few of their own.
2. Four cells on a canvas as wide as the pose needs (the stand sprite centred, the pose bottom-aligned on the same centre): the stand sprite; hit and buckling (the stand thrown back 5 degrees,
   nearest neighbour, rump sagging, 1 px down); dropping (his pose 3 px up and tipped 7 degrees, without the ground blood, just before it lands); his pose.
Writes anim/<key>_fall.bytes (4 cells) and anim/<key>_corpse.bytes (= the pose); previews in ArtSource/mutants_anim/death_pl_v2/."""
import os, math, sys
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
V2 = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2'); ANIM = os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim')
SRC = np.asarray(Image.open(os.path.join(ROOT, 'ArtSource/refs/prowler/yan_dead_poses_dread_veil_gemini.jpg')).convert('RGB')).astype(float)
# key: (x range of the half, grid px, grid origin x, grid origin y)
JOBS = {'dread_prowler': ((40, 1330), 20.9, 43.5, 400.0), 'veil_prowler': ((1350, 2600), 20.9, 1367.4, 400.0)}

def snap_pose(key, stand):
    (xa, xb), P, OX, OY = JOBS[key]
    nx, ny = int((xb - OX) // P), int((SRC.shape[0] - OY) // P)
    g = np.zeros((ny, nx, 3))
    for j in range(ny):
        for i in range(nx):
            cx, cy = int(OX + (i + .5) * P), int(OY + (j + .5) * P)
            if cx + 6 < SRC.shape[1] and cy + 6 < SRC.shape[0] and cx < xb: g[j, i] = np.median(SRC[cy - 6:cy + 6, cx - 6:cx + 6].reshape(-1, 3), axis=0)
            else: g[j, i] = (-1, -1, -1)
    ok = g[:, :, 0] >= 0
    bg = np.median(g[ok].reshape(-1, 3), axis=0)
    near = (np.linalg.norm(g - bg, axis=2) < 24) | ~ok
    out = np.zeros((ny, nx), bool); stack = [(j, i) for j in range(ny) for i in (0, nx - 1)] + [(j, i) for i in range(nx) for j in (0, ny - 1)]
    while stack:
        j, i = stack.pop()
        if 0 <= j < ny and 0 <= i < nx and near[j, i] and not out[j, i]:
            out[j, i] = True; stack += [(j + 1, i), (j - 1, i), (j, i + 1), (j, i - 1)]
    sp_cols = np.array(sorted({p[:3] for p in stand.get_flattened_data() if p[3]}), float)
    own = []
    def snap(c):
        tinted = c[0] - c[1] > 14 and c[0] - c[2] > 10 and c[0] > 60          # blood keeps its own colour
        d = np.linalg.norm(sp_cols - c, axis=1); k = d.argmin()
        if d[k] < 26 and not tinted: return tuple(int(v) for v in sp_cols[k])
        for o in own:
            if np.linalg.norm(np.array(o) - c) < 16: return o
        own.append(tuple(int(v) for v in c)); return own[-1]
    ys, xs = np.where(~out)
    y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
    pose = Image.new('RGBA', (x1 - x0 + 1, y1 - y0 + 1), (0, 0, 0, 0)); pp = pose.load()
    for j in range(y0, y1 + 1):
        for i in range(x0, x1 + 1):
            if not out[j, i]: pp[i - x0, j - y0] = snap(g[j, i]) + (255,)
    return pose, own

def rot_nn(im, deg, pivot):
    o = Image.new('RGBA', im.size, (0, 0, 0, 0)); s = im.load(); d = o.load(); a = math.radians(deg); c, sn = math.cos(a), math.sin(a)
    for y in range(im.height):
        for x in range(im.width):
            dx, dy = x + .5 - pivot[0], y + .5 - pivot[1]
            ix, iy = int(math.floor(pivot[0] + dx * c - dy * sn)), int(math.floor(pivot[1] + dx * sn + dy * c))
            if 0 <= ix < im.width and 0 <= iy < im.height: d[x, y] = s[ix, iy]
    return o
def bend(im, f):
    o = Image.new('RGBA', im.size, (0, 0, 0, 0)); s = im.load(); d = o.load()
    for x in range(im.width):
        k = int(round(f(x)))
        for y in range(im.height):
            if s[x, y][3] and 0 <= y + k < im.height: d[x, y + k] = s[x, y]
    return o
def shift(im, dx, dy):
    o = Image.new('RGBA', im.size, (0, 0, 0, 0)); o.paste(im, (dx, dy), im); return o

def build(key):
    stand = Image.open(os.path.join(ROOT, f'Assets/Resources/Sprites/Mutants/mutant_hd_{key}.png')).convert('RGBA')
    pose, own = snap_pose(key, stand); pose.save(os.path.join(V2, f'{key}_dead_yan_{pose.width}x{pose.height}.png'))
    W = max(stand.width, pose.width) + 2; W += W % 2 == 0 and 0 or 1; H = max(stand.height, pose.height + 3)
    def on_canvas(im):
        c = Image.new('RGBA', (W, H), (0, 0, 0, 0)); c.alpha_composite(im, ((W - im.width) // 2, H - im.height)); return c
    c0 = on_canvas(stand)
    c1 = shift(bend(rot_nn(c0, 5, (W * .7, H - 3)), lambda x: 3 * max(0, (W * .42 - x)) / (W * .42)), 0, 1)
    fly = on_canvas(pose).copy(); fp = fly.load()
    for y in range(H):
        for x in range(W):
            r, gg, b, a = fp[x, y]
            if a and y >= H - pose.height * .45 and (r - gg > 14 and r - b > 10 and r > 60): fp[x, y] = (0, 0, 0, 0)          # no blood on the ground before it lands
    c2 = shift(rot_nn(fly, -7, (W / 2, H - 2)), 0, -3)
    c3 = on_canvas(pose)
    strip = Image.new('RGBA', (W * 4, H), (0, 0, 0, 0))
    for i, c in enumerate([c0, c1, c2, c3]): strip.alpha_composite(c, (i * W, 0))
    strip.save(os.path.join(ANIM, f'{key}_fall.bytes'), 'PNG'); c3.save(os.path.join(ANIM, f'{key}_corpse.bytes'), 'PNG')
    strip.save(os.path.join(V2, f'{key}_fall_strip.png')); c3.save(os.path.join(V2, f'{key}_corpse_{W}x{H}.png'))
    print(key, 'stand', stand.size, 'pose', pose.size, 'canvas', (W, H), 'own colours', own)

if __name__ == '__main__':
    for k in (sys.argv[1:] or JOBS): build(k)
