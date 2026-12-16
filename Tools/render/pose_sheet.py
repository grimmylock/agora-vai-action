"""Every pose of a boss's move set, wound up / mid-strike / end, facing right, drawn from the real HeldPoseMath frames (Tools/compile_check `poseframes`), with the same unit drawing as king_slam.py.
  dotnet /tmp/test.dll poseframes /tmp/pv.json VergerScythe @Verger
  python3 Tools/render/pose_sheet.py /tmp/pv.json VergerScythe verger_coat out.png"""
import sys, os, json
from PIL import Image, ImageDraw, ImageFont
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
d = json.load(open(sys.argv[1])); weapon, armor, out = sys.argv[2], sys.argv[3], sys.argv[4]; Z = 2
HAMMER = Image.open(f'{R}/Weapons/weapon_{weapon}.png').convert('RGBA'); BODY = Image.open(f'{R}/armor_unique_{armor}.png').convert('RGBA').crop((0, 0, 16, 16))
def hexc(h): h = h.lstrip('#'); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
def glove(cuff, gl, big=True):
    g = hexc(gl); lit = tuple(min(255, int(v * 1.45)) for v in g[:3]) + (255,); dark = tuple(int(v * 0.65) for v in g[:3]) + (255,)
    rows = ['.KKK.', 'KcllK', 'KcgdK', '.KKK.'] if big else ['.KK.', 'KcgK', '.KK.']
    img = Image.new('RGBA', (len(rows[0]), len(rows))); col = {'K': hexc('#141617'), 'c': hexc(cuff), 'l': lit, 'g': g, 'd': dark}
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != '.': img.putpixel((x, y), col[ch])
    return img.resize((img.width * Z, img.height * Z), Image.NEAREST)
KG, KS = glove(*d['ck']), glove(*d['ck'], False)
def unit(g, fr):
    gx, gy, deg, hx, hy, sx, sy, sup, left, lean, hdeg, length = fr[:12]; flip = left ^ (fr[12] if len(fr) > 12 else 0)
    L = Image.new('RGBA', (64 * Z, 64 * Z)); o = 24 * Z; L.alpha_composite(BODY.resize((16 * Z, 16 * Z), Image.NEAREST), (o, o))
    s = HAMMER.transpose(Image.FLIP_TOP_BOTTOM) if flip else HAMMER
    if length < 0.99: s = s.resize((max(1, round(s.width * length)), s.height), Image.NEAREST)
    s = s.resize((s.width * Z // 2, s.height * Z // 2), Image.NEAREST)
    pvx, pvy = g[0] * length * Z / 2, ((HAMMER.height - g[1]) if flip else g[1]) * Z / 2
    big = Image.new('RGBA', (64 * Z, 64 * Z)); big.alpha_composite(s, (int(32 * Z - pvx), int(32 * Z - pvy))); big = big.rotate(deg, resample=Image.NEAREST, center=(32 * Z, 32 * Z))
    L.alpha_composite(big, (int(o + gx * Z - 32 * Z), int(o + gy * Z - 32 * Z)))
    fz = (KG.transpose(Image.FLIP_LEFT_RIGHT) if left else KG).rotate(hdeg, expand=True, resample=Image.NEAREST); L.alpha_composite(fz, (int(o + hx * Z - fz.width / 2), int(o + hy * Z - fz.height / 2)))
    if sup: fr_ = KS.transpose(Image.FLIP_LEFT_RIGHT) if not left else KS; L.alpha_composite(fr_, (int(o + sx * Z - fr_.width / 2), int(o + sy * Z - fr_.height / 2)))
    return L.rotate(lean, center=(o + 8 * Z, o + 8 * Z), resample=Image.NEAREST)
P = d['poses']; cw = 64 * Z + 8; sheet = Image.new('RGBA', (cw * 3 + 40, (64 * Z + 22) * len(P)), (58, 52, 46, 255)); dr = ImageDraw.Draw(sheet)
for m, ph in enumerate(P):
    dr.text((4, m * (64 * Z + 22) + 4), f'pose {m}', fill=(255, 235, 200, 255))
    for k, fr in enumerate(ph): sheet.alpha_composite(unit(d['g'], fr), (40 + k * cw, m * (64 * Z + 22) + 18 - 8))
sheet.save(out); print(out, sheet.size)
