# 2026-12-28 (Yan: "the top of the weapons still look a bit underbaked"): the faces seen from above get their own picture, one band a part: the drawing's colour under each column,
# a lit ridge, darker edges (no black lines), then the gun's real top features as a few big shapes. Coordinates: x = drawing px, y = sideways px from the middle (+ = the left side).
import math, numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
from live_rifles import RIFLES

DARK, HOLE, LIT, BRASS = .5, .28, 1.45, None
# (part, x0, x1, y0, y1, k): that rectangle of the part's top is its own colour x k
TOPS = {
    'Halden45Service': [('slide', 30, 112, -.9, .9, .72), ('slide', 56, 74, -4.6, -1, HOLE), ('slide', 119, 124, -5, 5, LIT), ('slide', 17, 24, -4, 4, .75),
                        ('rear sight', 25, 30, -.9, .9, HOLE), ('front sight', 115, 120, -.6, .6, 1.9)],
    'CorvanWasp9': [('cocking tube', 153, 198, -.8, .8, DARK), ('receiver', 96, 101, -6, 6, .7), ('receiver', 141, 146, -6, 6, .7), ('receiver', 118, 140, -5, -1.6, HOLE),
                    ('rear sight', 98, 103, -1.4, 1.4, HOLE), ('front sight', 208, 214, -1.4, 1.4, HOLE), ('stock rails', 30, 76, -1.2, 1.2, .62), ('buttstock', 4, 10, -5, 5, .6),
                    ('end cap', 80, 84, -6, 6, .7), ('handguard', 156, 162, -2, 2, DARK), ('handguard', 170, 176, -2, 2, DARK), ('handguard', 184, 190, -2, 2, DARK)],
    'VK74': [('top cover', 92, 96, -5, 5, LIT), ('top cover', 106, 110, -5, 5, LIT), ('top cover', 120, 124, -5, 5, LIT), ('receiver', 117, 137, -5, -2.4, HOLE),
             ('sight leaf', 138, 143, -.7, .7, HOLE), ('upper wood', 162, 167, -1.6, 1.6, HOLE), ('upper wood', 172, 177, -1.6, 1.6, HOLE), ('front post', 225, 228, -1, 1, 1.8),
             ('brake', 234, 236, -4, 4, DARK), ('brake', 240, 242, -4, 4, DARK)],
    'RK12Kuvalda': [('top strap', 46, 86, -1, 1, .6)] + [('shroud', x, x+3, -5, 5, DARK) for x in range(98, 162, 8)] + [('rear sight', 34, 44, -1.2, 1.2, HOLE),
                    ('front sight', 160, 165, -.8, .8, 1.8), ('hammer', 16, 24, -1, 1, .7)],
}

def _slide(x0, x1, hw, port, rear, front):        # a self-loader from above: the port on the right, a notched rear sight, a bright front post
    return [('slide', port, port+16, -hw+.6, -.6, HOLE), ('slide top', port, port+16, -2, -.4, HOLE), ('rear base', rear, rear+8, -.9, .9, HOLE), ('slide', rear, rear+8, -.9, .9, HOLE),
            ('front blade', front, front+10, -1, 1, 1.9), ('slide', x1-6, x1, -hw, hw, LIT), ('slide', x0, x0+4, -hw, hw, .7)]

def _gaps(part, x0, x1, step, w, y, k=DARK): return [(part, x, x+w, -y, y, k) for x in range(x0, x1, step)]

TOPS.update({
    'WaldenP9': _slide(4, 117, 5.8, 55, 8, 106), 'SR21Gadyuka': _slide(8, 108, 5.8, 52, 18, 96), 'Corvan57': _slide(4, 91, 4.8, 40, 9, 80), 'PSh18Pchela': _slide(6, 100, 5.4, 46, 18, 90),
    'SteppeEagle': [('slide', 42, 60, -8, -3, HOLE), ('slide rib', 42, 60, -1, 1, .65), ('rear sight base', 27, 33, -1.2, 1.2, HOLE), ('front sight', 138, 146, -.7, .7, 1.9),
                    ('barrel crown', 142, 148, -7, 7, LIT)] + _gaps('top rib', 92, 134, 10, 4, 1.4),
    'BlackHarrier': [('slide', 44, 60, -5.4, -1, HOLE), ('slide', 17, 22, -6, 6, .7), ('rear sight', 22, 29, -.9, .9, HOLE), ('rib', 130, 136, -.8, .8, 1.8)] + _gaps('rib', 74, 128, 14, 7, 1.0),
    'SperlingS96': [('barrel extension', 46, 66, -2.4, 2.4, HOLE), ('sight leaf', 28, 33, -.6, .6, HOLE), ('front sight', 112, 117, -.6, .6, 1.9), ('bolt', 16, 26, -1, 1, .7)],
    'HaldenServiceRevolver': [('top strap', 50, 78, -.8, .8, DARK), ('front sight', 123, 132, -.8, .8, 1.8), ('barrel', 128, 135, -4, 4, LIT), ('recoil shield', 44, 50, -1, 1, HOLE)],
    'RinaldiR6': [('top strap', 50, 88, -1, 1, DARK), ('red bead', 149, 153, -1, 1, 1.5)] + _gaps('upper shroud', 96, 150, 16, 10, 1.3),
    'VargaRevolver': [('top strap', 60, 90, -.9, .9, DARK), ('front sight', 170, 179, -.8, .8, 1.8), ('barrel', 177, 184, -5.3, 5.3, LIT), ('recoil shield', 52, 58, -1, 1, HOLE)],
    'Kaban12': [('receiver', 100, 126, -5, -2.4, HOLE), ('receiver', 70, 74, -5, 5, .6), ('front sight', 185, 188, -.8, .8, 1.8)] + _gaps('upper wood', 150, 170, 9, 4, 1.6),
    'M91Trekhlineyka': [('rear sight leaf', 122, 127, -.6, .6, HOLE), ('receiver', 108, 132, -.8, .8, .6), ('front sight', 236, 240, -.6, .6, 1.8)],
    'VosaVz62': [('receiver', 130, 150, -3, 3, HOLE), ('receiver', 92, 96, -6, 6, .7), ('receiver', 180, 184, -6, 6, LIT)],
    'PPZZubr': _gaps('receiver', 86, 140, 18, 4, 5.6, LIT) + _gaps('handguard', 170, 206, 16, 8, 1.4) + [('rear sight', 144, 149, -.8, .8, HOLE), ('front sight', 216, 221, -.6, .6, 1.8)],
    'CorvanHornet45': _gaps('upper', 100, 160, 10, 4, 3, .6) + [('upper', 86, 92, -1.2, 1.2, HOLE), ('upper', 195, 201, -1.2, 1.2, HOLE)],
    'CorvanGnatPDW': _gaps('rail sights', 92, 166, 10, 4, 2.6, .55) + [('receiver', 120, 142, -5.6, -2.2, HOLE), ('rail sights', 84, 90, -.9, .9, HOLE)],
})

# the rifles, from their own part boxes: port on the right of the receiver, notched rear sight, bright front post, vents on the handguard, ribs on an AK top cover, teeth on a rail
for key, rows in RIFLES.items():
    f = TOPS[key] = []
    for name, what, *_ in rows:
        kind, name = name.split(' ', 1)
        if kind != 'b': continue
        x0, _, x1, _ = what; n = x1-x0; mid = (x0+x1)//2
        if name == 'receiver': f += [(name, mid, mid+n//4, -5, -2.4, HOLE)] + ([(name, x, x+4, -5.4, 5.4, LIT) for x in range(x0+10, mid-4, 13)] if key in ('VKS74U', 'VK103', 'VKM', 'NA94Yenisei') else [])
        elif name == 'rear sight': f.append((name, mid-2, mid+2, -.8, .8, HOLE))
        elif name == 'front sight': f.append((name, mid-1, mid+2, -.7, .7, 1.9))
        elif name in ('handguard', 'wood', 'upper wood', 'forend'): f += [(name, x, x+5, -1.6, 1.6, HOLE if n < 40 else DARK) for x in range(x0+6, x1-8, 11)]
        elif name in ('rail', 'carry rail', 'carry handle'): f += [(name, x, x+4, -3, 3, .6) for x in range(x0+4, x1-5, 9)]

def band(g, name, bm, col, features):
    """(rgb picture, ymin, ymax) for the top of one part, as wide as the drawing"""
    W, H = g.W, g.H; A = g.A; on = A[..., 3] > 110
    ys = [v.co.y for v in bm.verts]; lo, hi = min(ys), max(ys); xs = [v.co.x+g.CX for v in bm.verts]; x0, x1 = min(xs), max(xs)
    im = Image.new('1', (W, H)); d = ImageDraw.Draw(im)
    for f in bm.faces: d.polygon([(v.co.x+g.CX, g.CY-v.co.z) for v in f.verts], fill=1, outline=1)
    mask = np.array(im) & on; lum = A[..., :3] @ np.array([.3, .59, .11])
    base = np.tile(np.array(col, float), (W, 1)); have = np.zeros(W, bool)
    for x in range(W):
        rows = np.nonzero(mask[:, x] & (lum[:, x] > 30))[0][:7]
        if len(rows): base[x] = np.median(A[rows, x, :3], 0); have[x] = True
    if have.any():
        i = ndimage.distance_transform_edt(~have, return_distances=False, return_indices=True)[0]; base = base[i]
    base = ndimage.median_filter(base, size=(7, 1), mode='nearest')
    base *= np.maximum(1, 56/np.maximum(base @ np.array([.3, .59, .11]), 1))[:, None]      # black guns: the top still has to show its shading
    n = max(3, int(math.ceil(hi-lo))+1); pic = np.zeros((n, W, 3))
    for r in range(n):
        t = abs(r/(n-1)*2-1)                  # 0 on the ridge, 1 at the edge
        pic[r] = base*1.28+9 if t < .28 else base*1.06+3 if t < .68 else base*.72
    for x in (int(x0), int(x0)+1, int(x1)-1): pic[:, min(W-1, max(0, x))] *= .7          # a seam where the part ends
    mid = (lo+hi)/2
    for part, fx0, fx1, fy0, fy1, k in features:
        if part != name: continue
        r0, r1 = sorted(int(round((hi-(mid+y))/(hi-lo+1e-6)*(n-1))) for y in (fy0, fy1))
        flat = np.median(base[fx0:fx1], 0); pic[max(0, r0):r1+1, fx0:fx1] = flat*k+(6 if k > 1 else 0)
    return np.clip(pic, 0, 255).astype(np.uint8), lo, hi
