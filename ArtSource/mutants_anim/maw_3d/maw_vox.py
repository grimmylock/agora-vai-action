"""Blind Maw in 3D, built from the game sprite's own pixels: each part is the drawing, puffed out to a rounded
thickness. Seen from the side it IS the sprite. Preview only, nothing in the game.  python3 maw_vox.py <outdir>"""
import math, os, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import distance_transform_edt, binary_erosion

HERE = os.path.dirname(os.path.abspath(__file__))
SPRITE = Image.open(HERE + '/../stand_originals/mutant_hd_blind_maw.png').convert('RGBA')
A = np.array(SPRITE); H, W = A.shape[:2]
OUTLINE, SHADOW, TOOTH, GUM, THROAT = (22, 22, 24), (27, 16, 20), (212, 195, 178), (116, 30, 46), (6, 0, 2)
opaque = A[..., 3] > 200
solid = binary_erosion(opaque)                                     # the sprite without its 1 px outline
solid[29:] &= A[29:, :, :3].sum(-1) > 70                           # and without the ground shadow

def nearest_fill(rgb, ok):
    _, (iy, ix) = distance_transform_edt(~ok, return_indices=True)
    return rgb[iy, ix]
BASE = nearest_fill(A[..., :3], solid)

def mask(poly):
    m = Image.new('1', (W, H)); ImageDraw.Draw(m).polygon(poly, fill=1)
    return np.array(m) & solid

# name: (outline on the sprite, half thickness, sideways centre; -y = the side the sprite shows)
PARTS = {
    'body':  ([(19,3),(34,3),(36,6),(43,7),(46,9),(46,12),(37,13),(34,14),(33,18),(29,20),(23,19),(19,19),(13,20),(8,20),(6,15),(9,10),(14,8)], 7.0, 0),
    'jaw':   ([(33,17),(36,16),(39,16),(42,18),(45,20),(44,22),(43,24),(40,25),(36,24),(34,20)], 5.5, 0),
    'mouth': ([(33,12),(43,12),(43,19),(33,19)], 3.0, 0),
    'hindN': ([(8,15),(13,16),(13,21),(10,23),(7,25),(9,28),(9,30),(2,30),(3,24),(5,22),(6,17)], 2.6, -5.5),
    'hindF': ([(13,17),(19,18),(17,24),(17,28),(19,30),(13,30),(14,24)], 2.4, 4.5),
    'frontN':([(19,15),(23,15),(23,23),(23,26),(27,28),(27,30),(22,30),(22,27),(19,25),(18,21)], 2.6, -6.0),
    'frontF':([(27,16),(33,17),(33,22),(35,25),(37,29),(32,30),(32,26),(29,23),(28,19)], 2.4, 4.5),
}
S, YH = 2, 10                                                      # voxels per sprite pixel, half depth of the box

def volume(name, poly, half, cy):
    m = mask(poly)
    big = np.kron(m, np.ones((S, S), bool))
    d = distance_transform_edt(big) / S
    t = np.minimum(half, np.sqrt(np.maximum(0, d * (2 * half - d))) + .3) * big      # rounded cross-section
    ys = (np.arange(2 * YH * S) + .5) / S - YH
    return (np.abs(ys[:, None, None] - cy) <= t[None]) & big[None]                   # [y, row, col]

VOL = {n: volume(n, *p) for n, p in PARTS.items()}
NORM = {}
for n, v in VOL.items():
    f = v.astype(float)
    from scipy.ndimage import gaussian_filter
    g = np.stack(np.gradient(gaussian_filter(f, 1.6)), -1)         # d/dy, d/drow, d/dcol
    nv = -np.stack([g[..., 2], g[..., 0], -g[..., 1]], -1)         # model x (nose), y (depth), z (up)
    NORM[n] = (nv / (np.linalg.norm(nv, axis=-1, keepdims=True) + 1e-9)).astype(np.float32)
MIRROR = {'hindF': ('hindN', 10, -1), 'frontF': ('frontN', 9, -1)}  # a far leg seen from its own side wears the near leg's colours
SKIN = nearest_fill(A[..., :3], solid & (A[..., :3].sum(-1) > 90) & (A[..., 0] < 190))   # hide only, no holes or teeth
rng = np.random.default_rng(3)
JIT = rng.integers(-2, 3, (2 * YH * S, 64, 2))

def colours(name, iy, row, col, n, p, side):
    """colour of surface voxels: the sprite pixel straight behind them"""
    r, c = row // S, col // S
    rgb = BASE[r, c].astype(float)
    # tops, fronts and rumps aren't on the drawing: patch them with its hide, shifted across the width (never in side view)
    turned = (np.abs(n[:, 1]) < .55) & (not side)
    j = JIT[iy, (col // 4) % 64]
    jr = np.clip(r + j[:, 0], 0, H - 1); jc = np.clip(c + j[:, 1] + np.round(p[:, 1] / 2).astype(int), 0, W - 1)
    rgb[turned] = SKIN[jr[turned], jc[turned]]
    if name in MIRROR:
        src, dc, _ = MIRROR[name]
        far = n[:, 1] > .3
        rgb[far] = BASE[r[far], np.clip(c[far] - dc, 0, W - 1)]
    elif name.endswith('N'):
        rgb[n[:, 1] > .3] *= .6
    if name in ('body', 'jaw'):                                     # the inside of the mouth and a horseshoe of teeth
        upper = name == 'body'
        lip = (r >= 11) & (r <= 12) if upper else (r >= 17) & (r <= 18)
        inside = (c >= 35) & (lip | (((n[:, 2] < -.5) & (r >= 11)) if upper else ((n[:, 2] > .5) & (r <= 20))))
        unseen = turned
        rgb[inside & unseen] = GUM
        rim = (np.abs(p[:, 1]) > 2.6) | (c >= 42)
        tooth = inside & rim & ((np.floor((p[:, 1] + 20) / 1.0) % 2) == 0) & unseen
        rgb[tooth] = TOOTH
    if name == 'mouth': rgb[turned] = THROAT
    return rgb

def rot(a):
    return np.array([[math.cos(a), -math.sin(a)], [math.sin(a), math.cos(a)]])

def render(yaw, pitch=None, pose=None, w=64, h=48):
    """yaw 0 = the sprite's own side view. pose: part -> (angle, pivot(x, z), dx, dz) in the side plane"""
    pose = pose or {}
    if pitch is None: pitch = 0 if yaw % 180 == 0 else 15           # the two side views are the sprite, flat
    cy, sy = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    cp, sp = math.cos(math.radians(pitch)), math.sin(math.radians(pitch))
    fwd = np.array([0, cp, -sp]); up = np.array([0, sp, cp])        # camera looks toward +y, tilted down
    u = np.arange(w) + .5 - w / 2; v = h / 2 - (np.arange(h) + .5)
    org = np.array([0, 0, 14.]) - fwd * 60 + u[None, :, None] * np.array([1, 0, 0]) + v[:, None, None] * up
    org = org.reshape(-1, 3)
    depth = np.full(w * h, 1e9); out = np.zeros((w * h, 4), np.uint8)
    steps = np.arange(30, 95, .25)
    pts = org[:, None] + steps[None, :, None] * fwd                 # world points along every ray
    back = np.array([[cy, sy, 0], [-sy, cy, 0], [0, 0, 1]])         # world -> model (undo the turn)
    m = pts.reshape(-1, 3) @ back.T
    mx, my, mz = m[:, 0] + 23, m[:, 1], m[:, 2]                     # model: x = sprite column, z = 29 - sprite row
    for name, vol in VOL.items():
        ang, piv, dx, dz = pose.get(name, (0, (0, 0), 0, 0))
        R = rot(-ang)
        x, z = mx - dx - piv[0], mz - dz - piv[1]
        lx, lz = R[0, 0] * x + R[0, 1] * z + piv[0], R[1, 0] * x + R[1, 1] * z + piv[1]
        col = np.floor(lx * S).astype(int); row = np.floor((29 - lz) * S).astype(int); iy = np.floor((my + YH) * S).astype(int)
        inb = (col >= 0) & (col < W * S) & (row >= 0) & (row < H * S) & (iy >= 0) & (iy < 2 * YH * S)
        hit = np.zeros(len(mx), bool); hit[inb] = vol[iy[inb], row[inb], col[inb]]
        hit = hit.reshape(w * h, -1)
        any_ = hit.any(1); first = hit.argmax(1)
        win = any_ & (steps[first] < depth - .01)
        if not win.any(): continue
        idx = np.nonzero(win)[0] * len(steps) + first[win]
        n = NORM[name][iy[idx], row[idx], col[idx]].copy()
        p = np.stack([lx[idx], my[idx], lz[idx]], 1)
        rgb = colours(name, iy[idx], row[idx], col[idx], n, p, pitch == 0 and yaw % 180 == 0)
        if yaw % 360:                                               # a little light so turned views read as round
            nw = n @ back                                           # normal in world space
            lit = nw @ (np.array([.2, -.7, .68]) / 1.0)
            k = np.where(lit > .75, 1.12, np.where(lit > .25, 1.0, .75))
            rgb = np.where((rgb.sum(1) > 500)[:, None], rgb, rgb * k[:, None])
        out[win, :3] = np.clip(rgb, 0, 255); out[win, 3] = 255; depth[win] = steps[first[win]]
    out = out.reshape(h, w, 4); on = out[..., 3] > 0
    grow = on.copy()
    for ax in (0, 1):
        for s in (-1, 1): grow |= np.roll(on, s, ax)
    out[grow & ~on] = (*OUTLINE, 255)
    img = Image.fromarray(out)
    sh = Image.new('RGBA', img.size); d = ImageDraw.Draw(sh)
    ring = [(19 * math.cos(t), 7 * math.sin(t)) for t in np.linspace(0, 2 * math.pi, 40)]
    d.polygon([(w / 2 + x * cy - y * sy, h / 2 - ((x * sy + y * cy) * sp - 14 * cp + .5 * cp)) for x, y in ring], fill=(*SHADOW, 235))
    sh.alpha_composite(img)
    return sh

LEGS = {'hindN': (0, (10.5, 13)), 'frontF': (.08, (30, 12)), 'hindF': (.5, (15.5, 11)), 'frontN': (.58, (21, 13))}
def walk(t):
    pose = {}
    bob = .6 * math.sin(t * 4 * math.pi)
    for n, (off, piv) in LEGS.items():
        ph = (t + off) % 1
        if ph < .6: swing, lift = .26 - .52 * ph / .6, 0
        else:
            s = (ph - .6) / .4; swing, lift = -.26 + .52 * s * s * (3 - 2 * s), 2.2 * math.sin(s * math.pi)
        pose[n] = (swing, piv, 0, lift)
    for n in ('body', 'jaw', 'mouth'): pose[n] = (0, (0, 0), 0, bob)
    return pose

def bite(gape, lunge):
    head = (33, 15)
    return {'body': (gape * .25, (20, 14), lunge, 0), 'jaw': (-gape, head, lunge, 0), 'mouth': (0, (0, 0), lunge, 0),
            'frontN': (lunge * .03, (21, 13), lunge * .4, 0), 'frontF': (lunge * .03, (30, 12), lunge * .4, 0)}

BG = (104, 114, 88, 255)
def sheet(rows, k):
    cw = max(i.width for r in rows for i in r); ch = max(i.height for r in rows for i in r)
    c = Image.new('RGBA', (cw * max(map(len, rows)), ch * len(rows)), BG)
    for y, r in enumerate(rows):
        for x, i in enumerate(r): c.alpha_composite(i, (x * cw, y * ch + ch - i.height))
    return c.resize((c.width * k, c.height * k), Image.NEAREST)

def gif(path, frames, ms, k=8):
    fr = [sheet([f], k).convert('RGB') for f in frames]
    fr[0].save(path, save_all=True, append_images=fr[1:], duration=ms, loop=0)

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    sheet([[SPRITE, render(0, 0), render(-35)]], 10).save(out + '/side_by_side.png')
    sheet([[render(a) for a in (0, -45, -90, -135)], [render(a) for a in (180, 135, 90, 45)]], 6).save(out + '/eight_directions.png')
    gif(out + '/turntable.gif', [[render(-a, 15)] for a in range(0, 360, 10)], 90)
    gif(out + '/walk.gif', [[render(y, pose=walk(i / 10)) for y in (0, -45, -90)] for i in range(10)], 90, 6)
    seq = [(0, 0), (.1, -1), (.2, -2), (.35, -2), (.4, -1), (.25, 3), (-.22, 5), (-.25, 5), (-.15, 3), (-.05, 1), (0, 0)]
    gif(out + '/bite.gif', [[render(y, pose=bite(*g)) for y in (0, -45)] for g in seq], [120, 110, 110, 220, 90, 50, 160, 90, 90, 90, 300], 6)
