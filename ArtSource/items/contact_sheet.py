# Contact sheet as the pack draws it (HudView.Pack.cs ItemImage/IconSize): 56 px cells, each icon fitted into (w*56-8) x (h*56-8)
# with preserveAspect and point filtering, on the case's dark lining. Real PNGs, real cell maths; not a Unity screenshot.
import sys, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', 'Resources', 'Sprites')
CELL = 56
def fit(im, bw, bh):
    s = min(bw / im.width, bh / im.height); return im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.NEAREST)
def item(sheet, im, cx, cy, w, h):
    d = ImageDraw.Draw(sheet)
    for i in range(w):
        for j in range(h): d.rectangle([cx + i * CELL, cy + j * CELL, cx + (i + 1) * CELL - 1, cy + (j + 1) * CELL - 1], outline=(70, 58, 44), fill=(34, 30, 27))
    f = fit(im.convert('RGBA'), w * CELL - 8, h * CELL - 8); sheet.alpha_composite(f, (cx + (w * CELL - f.width) // 2, cy + (h * CELL - f.height) // 2))
def armor(i):
    at = Image.open(f'{R}/armor_icon_atlas.png').convert('RGBA'); return at.crop(((i % 16) * 48, at.height - (i // 16 + 1) * 48, (i % 16) * 48 + 48, at.height - (i // 16) * 48))
def sheet(icons, out, label):
    S = Image.new('RGBA', (20 + 2 * CELL + 16 + 3 * CELL + 16 + 2 * (CELL + 8) + 20, 20 + 3 * CELL + 40), (24, 21, 19, 255))
    item(S, Image.open(f'{R}/Weapons/weapon_PSh18Pchela_hd.png'), 20, 20, 2, 2)
    item(S, armor(3), 20 + 2 * CELL + 16, 20, 3, 3)
    x0 = 20 + 5 * CELL + 32
    for k, ic in enumerate(icons): item(S, ic, x0 + (k % 2) * (CELL + 8), 20 + (k // 2) * (CELL + 8), 1, 1)
    ImageDraw.Draw(S).text((20, S.height - 24), label, fill=(220, 200, 170))
    S.save(out); return S
if __name__ == '__main__':
    out, label, files = sys.argv[1], sys.argv[2], sys.argv[3:]
    sheet([Image.open(f) for f in files], out, label)
