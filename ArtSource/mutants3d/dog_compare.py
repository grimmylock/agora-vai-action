"""Pallid Prowler, clean pixels, the old console look, and the mix of both: same walk, same lamp. python3 dog_compare.py <work dir> <out.gif>"""
import sys
from draw import *
from dog_walk import Dog, FR, MS, STRIDE
from ps1_sheet import ground
from mix import LOOK
from PIL import ImageDraw, ImageFont
S, OUT = sys.argv[1:3]; b = Dog(S + '/rig.npz'); cuts = b.cuts(); V = ('side', 'tq', 'front', 'tqa', 'back'); P = [b.points(i) for i in range(FR)]; big = dict(W=56, H=34, foot=6); w, h = 112, 68
C = {(v, i): cells(P[i], v, 2, **big) for v in V for i in range(FR)}; A, M = ({(v, l, i): draw(C[v, i], 2, v, L, cuts, look)[0] for v in V for i in range(FR) for l, L in (('lamp', ('beam', None)), ('day', DAY))} for look in (None, LOOK)); B = {(v, l, i): Image.open(f'{S}/ps1/{v}_2_{l}.png').crop((i * w, 0, i * w + w, h)) for v in V for i in range(FR) for l in ('lamp', 'day')}
def shimmer(pic, l):
    """Share of the trunk's pixels that change colour from one frame to the next, once the body's own step up or down is taken out."""
    out = []
    for v in V:
        for i in range(FR):
            j = (i + 1) % FR; a, c = (np.array(pic[v, l, q]).astype(int)[..., :3] for q in (i, j)); s0, s1 = ((C[v, q]['trunk'] > .9) & (C[v, q]['al'] > .95) for q in (i, j)); out.append(min(((np.abs(a - np.roll(c, k, 0)).max(-1) > 0) & s0 & np.roll(s1, k, 0)).sum() / max(1, (s0 & np.roll(s1, k, 0)).sum()) for k in range(-3, 4)))
    return np.mean(out)
print('TRUNK PIXELS CHANGING A FRAME', {n: {l: f'{shimmer(p, l):.0%}' for l in ('lamp', 'day')} for n, p in (('clean', A), ('ps1', B), ('mix', M))}); print('COLOURS', {n: len(set().union(*[set(map(tuple, np.unique(np.array(q)[np.array(q)[..., 3] > 0], axis=0))) for q in p.values()])) for n, p in (('clean', A), ('mix', M))})
F, FB = ImageFont.load_default(18), ImageFont.load_default(26); CW = 660; box = (4, 8, 110, 68); Z = 6; q = 77 / 64; fr = []
fl = np.array(Image.open('maps/renders/floors_1.png').convert('RGB').crop((900, 200, 1156, 264)).resize((512, 128), 0)).astype(float); fl = np.hstack([fl, fl[:, ::-1]])
def floor(n, lamp):                                                       # the lab floor at 64 px a tile, scrolled under him at the pace of his feet
    f = fl[:, int(round(per * n / LAPS)):][:, :int(CW / q)]; x = np.arange(f.shape[1]); k = (.10 + .75 * np.exp(-((x - f.shape[1] * .56) / 105.) ** 2)) if lamp else np.ones(len(x)) * .9; return Image.fromarray((f * k[None, :, None] * ((1, .95, .82) if lamp else (1, 1, 1))).clip(0, 255).astype(np.uint8)).convert('RGBA')
LAPS = 3; per = round(STRIDE * 2 * LAPS)                                    # the floor repeats after three of his strides, mirrored in the middle, so the loop has no jump
half = fl[:, 60:60 + per // 2]; one = np.hstack([half, half[:, ::-1]]); per = one.shape[1]; fl = np.tile(one, (1, 10, 1))
for n in range(FR * LAPS):
    i = n % FR; o = Image.new('RGB', (CW * 3 + 12, 40 + 30 + 60 * Z + 30 + 180 + 30 + 170 + 30 + 154 * 2), (24, 24, 28)); d = ImageDraw.Draw(o)
    for c, (T, src, ps) in enumerate((('CLEAN PIXELS', A, False), ('PS1', B, True), ('THE MIX', M, False))):
        X = c * (CW + 6); d.text((X + 12, 6), T, fill=(255, 226, 140), font=FB); y = 40; lab = lambda t: d.text((X + 12, y + 5), t, fill=(200, 198, 186), font=F); lab('flashlight'); y += 30
        g = ground(CW // Z, 60, ps); s = src['side', 'lamp', i].crop(box); g.alpha_composite(s, ((g.width - s.width) // 2, 0)); o.paste(g.convert('RGB').resize((CW, 60 * Z), 0), (X, y)); y += 60 * Z + 30
        for k, v in enumerate(V[1:]): g = ground(55, 60, ps); s = src[v, 'lamp', i]; x0 = 28 if v in ('front', 'back') else 26; g.alpha_composite(s.crop((x0, 8, x0 + 55, 68)) if v in ('front', 'back') else s.crop((x0 - (10 if v == 'tq' else 0), 8, x0 - (10 if v == 'tq' else 0) + 55, 68)), (0, 0)) if False else None; e = Image.new('RGBA', (CW // 4, 180), (15, 15, 16, 255)); m = s.resize((w * 2 if v in ('tq', 'tqa') else w * 3, h * 2 if v in ('tq', 'tqa') else h * 3), 0); bb = max((src[v, 'lamp', 0].getbbox()[0] + src[v, 'lamp', 0].getbbox()[2]) // 2, 1) * (2 if v in ('tq', 'tqa') else 3); e.paste(m, (CW // 8 - bb, 172 - m.height + (8 if v in ('front', 'back') else 0)), m); o.paste(e.convert('RGB'), (X + k * (CW // 4), y - 30 + 30))
        y += 180; lab('daylight'); y += 30; e = Image.new('RGBA', (CW, 170), (112, 116, 104, 255)); x = 6
        for v in V: m = src[v, 'day', i]; bb = src[v, 'day', 0].getbbox(); m = m.resize((w * 2, h * 2), 0); wd = {'side': 190, 'tq': 150, 'front': 80, 'tqa': 158, 'back': 76}[v]; e.paste(m, (x + wd // 2 - bb[0] - bb[2], 24), m); x += wd
        o.paste(e.convert('RGB'), (X, y)); y += 170; lab('real size on a 1080p screen'); y += 30
        for l in ('lamp', 'day'): g = floor(n / FR, l == 'lamp'); yy, xx = np.mgrid[0:128, 0:g.width]; sh_ = Image.fromarray((np.where(((xx - g.width * .52) / 36) ** 2 + ((yy - 88) / 9) ** 2 < 1, 90, 0)).astype(np.uint8)); g.paste((0, 0, 0, 255), (0, 0), sh_); g.alpha_composite(src['side', l, i], (int(g.width * .52) - 56, 88 - 56)); o.paste(g.convert('RGB').resize((CW, 154), 0), (X, y)); y += 154
    fr.append(o)
p = Image.new('RGB', (fr[0].width, fr[0].height * 2)); p.paste(fr[0], (0, 0)); p.paste(fr[4], (0, fr[0].height)); p = p.quantize(160, dither=0); qs = [f.quantize(palette=p, dither=0) for f in fr]; qs[0].save(OUT, save_all=True, append_images=qs[1:], duration=MS, loop=0); fr[3].save(OUT.replace('.gif', '.png')); print(OUT, fr[0].size, len(fr))
