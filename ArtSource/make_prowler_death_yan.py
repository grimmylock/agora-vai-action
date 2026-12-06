"""Pallid Prowler death on Yan's own dead pose (2026-12-06, Yan: "use this, start with the normal sprite and end in this one, try a code made one").
1. His image (ArtSource/refs/prowler/yan_dead_pose_gemini.jpg, 2596x1632, a pixel grid of 42.65 px, offset 6.5/16.5) is snapped to its grid: the median colour of
   each block centre; the background is removed by a flood fill from the edges; every colour close to one of the stand sprite's colours becomes that colour,
   the rest (blood reds, drool greens) merged to a few of their own. Nothing redrawn. -> death_pl_v2/pallid_prowler_dead_yan_48x21.png
2. Four cells on a 49x23 canvas (the stand sprite's 47x23 centred, the pose bottom-aligned on the same centre): the stand sprite; hit and buckling (the stand turned
   back a little, nearest neighbour, rump sagging, 1 px down); dropping (Yan's pose 3 px up and tipped 7 deg, front higher, just before it lands); Yan's pose.
   No generation, no credits. Writes anim/pallid_prowler_fall.bytes (4 cells) and anim/pallid_prowler_corpse.bytes (= the pose)."""
import os, math
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
V2 = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2')
ANIM = os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim')
stand = Image.open(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/mutant_hd_pallid_prowler.png')).convert('RGBA')

# --- 1. snap Yan's image to its pixel grid
src = np.asarray(Image.open(os.path.join(ROOT, 'ArtSource/refs/prowler/yan_dead_pose_gemini.jpg')).convert('RGB')).astype(float)
P, OX, OY = 42.65, 6.5, 16.5
nx, ny = int((src.shape[1] - OX) // P), int((src.shape[0] - OY) // P)
g = np.zeros((ny, nx, 3))
for j in range(ny):
    for i in range(nx):
        cx, cy = int(OX + (i + .5) * P), int(OY + (j + .5) * P)
        g[j, i] = np.median(src[cy - 10:cy + 10, cx - 10:cx + 10].reshape(-1, 3), axis=0)
bg = np.median(g.reshape(-1, 3), axis=0)
near = np.linalg.norm(g - bg, axis=2) < 22
out = np.zeros((ny, nx), bool); stack = [(j, i) for j in range(ny) for i in (0, nx - 1)] + [(j, i) for i in range(nx) for j in (0, ny - 1)]
while stack:                                   # background = bg-coloured cells connected to the edge
    j, i = stack.pop()
    if 0 <= j < ny and 0 <= i < nx and near[j, i] and not out[j, i]:
        out[j, i] = True; stack += [(j + 1, i), (j - 1, i), (j, i + 1), (j, i - 1)]
sp_cols = np.array(sorted({p[:3] for p in stand.get_flattened_data() if p[3]}), float)
own = []                                       # colours of the pose that the sprite does not have (blood, dark drool)
def snap(c):
    tinted = c[0] - c[1] > 12 or (c[1] - c[0] > 12 and c[1] - c[2] > 12)   # blood and drool keep their own colours
    d = np.linalg.norm(sp_cols - c, axis=1); k = d.argmin()
    if d[k] < 30 and not tinted: return tuple(int(v) for v in sp_cols[k])
    for o in own:
        if np.linalg.norm(np.array(o) - c) < 18: return o
    own.append(tuple(int(v) for v in c)); return own[-1]
ys, xs = np.where(~out)
y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
pose = Image.new('RGBA', (x1 - x0 + 1, y1 - y0 + 1), (0, 0, 0, 0)); pp = pose.load()
for j in range(y0, y1 + 1):
    for i in range(x0, x1 + 1):
        if not out[j, i]: pp[i - x0, j - y0] = snap(g[j, i]) + (255,)
pose.save(os.path.join(V2, 'pallid_prowler_dead_yan_%dx%d.png' % pose.size))
print('pose', pose.size, 'own colours', own)

# --- 2. the four cells
W, H = 49, 23
def on_canvas(im, dx=0, dy=0):
    c = Image.new('RGBA', (W, H), (0, 0, 0, 0)); c.alpha_composite(im, ((W - im.width) // 2 + dx, H - im.height + dy) if dy <= 0 else ((W - im.width) // 2 + dx, H - im.height)); return c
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
    o = Image.new('RGBA', im.size, (0, 0, 0, 0)); o.alpha_composite(im, (0, 0)) if (dx, dy) == (0, 0) else o.paste(im, (dx, dy), im); return o
c0 = on_canvas(stand)
c1 = shift(bend(rot_nn(on_canvas(stand), 5, (34, 20)), lambda x: 2 * max(0, (20 - x)) / 20.0), 0, 1)   # head thrown up, rump sagging
fly = on_canvas(pose).copy(); fp = fly.load()                                                          # no blood or drool on the ground before it lands
for y in range(H):
    for x in range(W):
        r, gg, b, a = fp[x, y]
        if a and y >= 17 and (r - gg > 12 or gg - r > 12): fp[x, y] = (0, 0, 0, 0)
c2 = shift(rot_nn(fly, -7, (24, 21)), 0, -3)                                                           # dropping onto its side
c3 = on_canvas(pose)
cells = [c0, c1, c2, c3]
strip = Image.new('RGBA', (W * 4, H), (0, 0, 0, 0))
for i, c in enumerate(cells): strip.alpha_composite(c, (i * W, 0))
strip.save(os.path.join(ANIM, 'pallid_prowler_fall.bytes'), 'PNG'); c3.save(os.path.join(ANIM, 'pallid_prowler_corpse.bytes'), 'PNG')
strip.save(os.path.join(V2, 'pallid_prowler_fall_strip.png')); c3.save(os.path.join(V2, 'pallid_prowler_corpse_49x23.png'))
print('strip', strip.size)
