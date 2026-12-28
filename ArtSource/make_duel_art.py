"""The duel bosses' new-look art (2026-12-25, Yan: "yes, the verger too"; the Visor 2026-12-26): what DuelPose.cs / DuelBody.cs pose in the game.
  duel_<who>_weapon.bytes  his own double-size weapon picture turned in 3D: 5 tilts (columns, shaft -35..35 deg out of the picture) x 9 rolls (rows, -44..44 deg about the shaft), 64 px a tile.
                           The hammer has thickness; the scythe is the flat picture, foreshortened (thickness and a second outline made the blade chunky).
  duel_<who>_body.bytes    his own sprite, 16 px cells: row 0 head + chest for each (back, side -1/0/1, twist), row 1 the same for a plain sideways aim, row 2 the six leg cells; the Verger again bare-headed in rows 3-5.
                           The Visor: row 0 the same heads and chests, row 1 / 3 his crouch, lunge and stagger legs from the front / back (make_poses.py), row 2 the six leg cells.
python3 ArtSource/make_duel_art.py"""
import io, math, os
import numpy as np
from PIL import Image
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Sprites'); OUT = os.path.join(ROOT, 'Duel')
S, K = 4, (20, 22, 23)
TILTS, ROLLS = (-35, -17.5, 0, 17.5, 35), (-44, -33, -22, -11, 0, 11, 22, 33, 44)
HERE = os.path.dirname(os.path.abspath(__file__)); load = lambda p: Image.open(os.path.join(ROOT, p)).convert('RGBA')
def save(im, name): b = io.BytesIO(); im.save(b, 'PNG'); open(os.path.join(OUT, name + '.bytes'), 'wb').write(b.getvalue()); print(name, im.size, len(b.getvalue()))

def solid(name, grip, scale, dense, depth):
    """points (shaft, blade, normal) in sprite pixels and their colours; depth(x, y) = half thickness in picture pixels, None = flat"""
    im = np.array(load(name if name.endswith('.png') else f'Weapons/weapon_{name}_hd.png')); on = im[..., 3] > 110; k = .5 * scale / dense; ys, xs = np.nonzero(on); P, C = [], []; n = 4
    side = im[..., :3].copy(); dark = on & (im[..., :3].astype(int).sum(2) < 90); inner = np.argwhere(on & ~dark)
    for y, x in np.argwhere(dark): q = inner[np.argmin(((inner - (y, x)) ** 2).sum(1))]; side[y, x] = im[q[0], q[1], :3]      # the sides take the colour next to the outline
    for zz in np.linspace(-1, 1, 15) if depth else (0,):
        for a in range(n):
            for b in range(n):
                P.append(np.stack([(xs + (a + .5) / n - grip[0] * dense) * k, -(ys + (b + .5) / n - grip[1] * dense) * k, zz * k * (depth(xs, ys) if depth else 0 * xs)], 1).astype(float))
                C.append(im[ys, xs, :3] if not depth or abs(zz) > .95 else (side[ys, xs] * .7).astype(np.uint8))
    return np.concatenate(P), np.concatenate(C)

def weapon(who, model, w, h, px, py, rim):
    """w x h: the cell; (px, py): the grip in it (from the top left)"""
    P, C = model; sheet = Image.new('RGBA', (w * len(TILTS), h * len(ROLLS)))
    for j, r in enumerate(ROLLS):
        for i, t in enumerate(TILTS):
            t_, r_ = math.radians(t), math.radians(r); d = np.array([math.cos(t_), 0, math.sin(t_)]); f0 = np.array([0, 1, 0]); n0 = np.cross(d, f0); f = f0 * math.cos(r_) + n0 * math.sin(r_); Q = P @ np.stack([d, f, np.cross(d, f)])
            x, y = np.floor(Q[:, 0] * S + px).astype(int), np.floor(py - Q[:, 1] * S).astype(int); o = np.argsort(Q[:, 2], kind='stable'); assert x.min() > 0 and y.min() > 0 and x.max() < w - 1 and y.max() < h - 1, (who, t, r, x.min(), y.min(), x.max(), y.max())
            im = np.zeros((h, w, 4), np.uint8); im[y[o], x[o]] = np.c_[C[o], np.full(len(o), 255)]; on = im[..., 3] > 0
            if rim: nb = np.roll(on, 1, 0) | np.roll(on, -1, 0) | np.roll(on, 1, 1) | np.roll(on, -1, 1); im[nb & ~on] = (*K, 255)
            sheet.paste(Image.fromarray(im, 'RGBA'), (i * w, j * h))
    save(sheet, f'duel_{who}_weapon')

def turned(im, back, head, chest):
    """his outline, what is inside slid toward the aim (the Verger)"""
    out = im.copy(); p, b = im.load(), back.load(); KK = (*K, 255); at = lambda x, y: 0 <= x < 16 and 0 <= y < 16
    def edge(x, y): return p[x, y][3] == 0 or (p[x, y] == KK and any(not at(x+u, y+v) or p[x+u, y+v][3] == 0 for u, v in ((1, 0), (-1, 0), (0, 1), (0, -1))))
    for y in range(3, 12):
        n = head if y < 7 else chest; xs = [x for x in range(16) if not edge(x, y)]
        if n: [out.putpixel((x, y), p[x-n, y] if x-n in xs else b[x, y] if y < 7 and b[x, y][3] and b[x, y] != KK else p[xs[0], y]) for x in xs]
    return out

CODE = dict(K="141617", a="7a7f84", b="9a6a3a", c="cf8f4e", d="c8916a", e="231e16", f="9e6e4f", g="ff8c3a", h="2a2420", j="d4a62a", l="b8642a", i="211c19", m="433933", n="dc7832", o="cc702e", q="3d3226", r="9a7a4e", s="2a2218", y="3a2a22")
KING = {"FR": ["..K.K.KKKK.K.K..", "....KaaabbaK....", "...KaabccccbK...", "...KybbddddbK...", "....KyddedeK....", "....KydddffK....", ".....KydddK.....", "...KgggghhigK...", "...KjjlhmnnoK...", "...KlllhhlhlK...", "...KqqrqqssqK..."],      # his turned head and chest, drawn by hand (the approved ground pound)
        "R": ["....K.KKKK.K....", "....KaabbaaK....", "....KabbcccbK...", "....KyybbddbK...", "....KyyddedK....", "....KyydddfK....", ".....KyddfK.....", "....KggggghK....", "....KjjlllmK....", "....KlllllhK....", "....KqrrqqsK...."]}
def king(back, side, tw, lvl, fr):
    if back or not side: return fr[3 if back else 0]
    im = fr[0].copy(); im.paste((0, 0, 0, 0), (0, 0, 16, 11)); t = Image.new('RGBA', (16, 11))
    for y, row in enumerate(KING["R" if lvl else "FR"]):
        for x, ch in enumerate(row):
            if ch != '.': v = CODE[ch]; t.putpixel((x, y), (int(v[:2], 16), int(v[2:4], 16), int(v[4:], 16), 255))
    im.alpha_composite(t if side > 0 else t.transpose(Image.FLIP_LEFT_RIGHT)); return im
def verger(back, side, tw, lvl, fr): return turned(fr[3 if back else 0], fr[0 if back else 3], side, side * (1 if tw else -1))

def body(who, sheets, part):
    out = Image.new('RGBA', (16 * 12, 48 * len(sheets)))
    for s, name in enumerate(sheets):
        src = load(name); fr = [src.crop((x * 16, 0, x * 16 + 16, 16)) for x in range(6)]
        for lvl in (0, 1):
            for back in (0, 1):
                for side in (-1, 0, 1):
                    for tw in (0, 1): out.paste(part(back, side, tw, lvl, fr), ((back * 6 + (side + 1) * 2 + tw) * 16, s * 48 + lvl * 16))
        for i in range(6): out.paste(fr[i], (i * 16, s * 48 + 32))
    save(out, f'duel_{who}_body')

def visor_body():
    import sys; sys.path.insert(0, HERE); import make_poses
    src = load('armor_unique_black_visor_suit.png'); fr = [src.crop((x * 16, 0, x * 16 + 16, 16)) for x in range(6)]; out = Image.new('RGBA', (16 * 12, 64))
    for back in (0, 1):
        for side in (-1, 0, 1):
            for tw in (0, 1): out.paste(verger(back, side, tw, 0, fr), ((back * 6 + (side + 1) * 2 + tw) * 16, 0))
        P = make_poses.cell_poses(fr[3 * back])
        for i, k in enumerate(('crouch', 'crouch_h', 'lunge_l', 'lunge_r', 'lunge_h_l', 'lunge_h_r', 'stagger_l', 'stagger_r', 'stagger_h_l', 'stagger_h_r')): out.paste(P[k], (i * 16, 16 + 32 * back))
    for i in range(6): out.paste(fr[i], (i * 16, 32))
    save(out, 'duel_visor_body')

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    weapon('king', solid('Sledgehammer', (5, 8), 1.15, 1.94, lambda x, y: np.where(x < 49, np.sqrt(np.maximum(1, 12 - (y - 15.5) ** 2)), 6.5)), 88, 60, 16, 30, True)
    weapon('verger', solid('VergerScythe', (7, 15), 1.4, 2, None), 108, 62, 24, 44, False)
    weapon('visor', solid(os.path.join(HERE, 'weapons', 'hand', 'visor_knife_long.png'), (5, 4.5), 1.15, 2.86, None), 72, 40, 14, 20, False)      # his own longer blade; the trench knife everyone else carries is unchanged
    visor_body()
    body('king', ['armor_unique_the_scrap_king.png'], king)
    body('verger', ['armor_unique_verger_coat.png', 'armor_unique_verger_coat_bare.png'], verger)
