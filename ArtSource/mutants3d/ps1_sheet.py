"""Clean pixels over the old console look, the same walk and flashlight. python3 ps1_sheet.py <dog work dir> <wretch work dir> <out.gif>"""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
V = ('side', 'tq', 'front', 'tqa', 'back'); F = ImageFont.load_default(20); Z = 3; CW = 300; fr = []; BAY = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16 - .47
def ground(w, h, ps):                                              # a pool of light under each, on a dark floor
    y, x = np.mgrid[0:h, 0:w]; g = np.random.default_rng(3).normal(0, .5, (h // 2 + 1, w // 2 + 1)).repeat(2, 0).repeat(2, 1)[:h, :w]; k = np.exp(-(((x - w * .5) / (w * .46)) ** 2 + ((y - h * .9) / (h * .26)) ** 2)); c = (14 + 46 * k)[..., None] * (1, .95, .82) + g[..., None] * (1 + 3 * k[..., None])
    if ps: c = np.clip(np.rint(c / 255 * 31 + np.tile(BAY, (h // 4 + 1, w // 4 + 1))[:h, :w, None]), 0, 31) / 31 * 255
    return Image.fromarray(c.clip(0, 255).astype(np.uint8)).convert('RGBA')
if __name__ == '__main__':
    A, B, OUT = sys.argv[1:4]
    rows = [(A, 'walk', 112, 68, 'Pallid Prowler, clean pixels'), (A, 'ps1', 112, 68, 'Pallid Prowler, PS1'), (B, 'walk', 96, 144, 'Ward Wretch, clean pixels'), (B, 'ps1', 96, 144, 'Ward Wretch, PS1')]; box = {112: (6, 6, 106, 68), 96: (2, 12, 94, 142)}
    st = {(r[0], r[1], v): Image.open(f'{r[0]}/{r[1]}/{v}_2_lamp.png') for r in rows for v in V}; hs = [(box[r[2]][3] - box[r[2]][1]) * Z + 30 for r in rows]
    for i in range(8):
        o = Image.new('RGB', (CW * 5, sum(hs)), (24, 24, 28)); d = ImageDraw.Draw(o); y = 0
        for (D, f, w, h, name), hh in zip(rows, hs):
            d.text((10, y + 4), name, fill=(255, 226, 140), font=F); b = box[w]
            for k, v in enumerate(V): c = ground(CW // Z, b[3] - b[1], f == 'ps1'); s = st[D, f, v].crop((i * w + b[0], b[1], i * w + b[2], b[3])); c.alpha_composite(s, ((CW // Z - s.width) // 2, 0)); o.paste(c.convert('RGB').resize((CW, c.height * Z), 0), (k * CW, y + 30))
            y += hh
        fr.append(o)
    p = Image.new('RGB', (fr[0].width, fr[0].height * 2)); p.paste(fr[0], (0, 0)); p.paste(fr[4], (0, fr[0].height)); p = p.quantize(256, dither=0); q = [f.quantize(palette=p, dither=0) for f in fr]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=int(sys.argv[4]) if len(sys.argv) > 4 else 125, loop=0); fr[2].save(OUT.replace('.gif', '.png')); print(OUT, fr[0].size)
