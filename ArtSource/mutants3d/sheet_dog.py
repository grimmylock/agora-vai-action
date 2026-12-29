"""The two sheets for Yan. python3 sheet_dog.py <work dir> <out dir>"""
import sys
from PIL import Image, ImageDraw, ImageFont
S, R = sys.argv[1:]; BG = (112, 116, 104, 255); F = ImageFont.load_default(24); V = ('side', 'tq', 'front', 'tqa', 'back'); cut = lambda p: (lambda i: i.crop(i.getbbox()))(Image.open(p).convert('RGBA'))
def px(o, i, x, y, z): i = i.resize((i.width * z, i.height * z), 0); o.alpha_composite(i, (x, y - i.height)); return i.width
def row(o, folder, y, end='', z=5, x=20):
    for v in V: x += px(o, cut(f'{S}/{folder}/{v}{end}.png'), x, y, z) + 24
    return x
today = cut('Assets/Resources/Sprites/Mutants/mutant_hd_pallid_prowler.png')
o = Image.new('RGBA', (1760, 1350), BG); d = ImageDraw.Draw(o); t = lambda x, y, s: d.text((x, y), s, fill=(255, 226, 140), font=F)
t(20, 8, 'Filter only'); row(o, 'f2', 300); t(20, 330, 'Filter plus rules'); row(o, 'r2', 620); t(1450, 330, 'Game size x2'); t(1450, 50, "Today's sprite x5"); px(o, today, 1450, 300, 5 if today.width * 10 > 300 else 10)
px(o, cut(f'{S}/r2/side.png'), 1450, 500, 2); px(o, cut(f'{S}/r2/tq.png'), 1450, 620, 2)
t(20, 660, 'Enlarged: filter only'); px(o, cut(f'{S}/f2/side.png'), 20, 1130, 10); t(890, 660, 'Enlarged: filter plus rules'); px(o, cut(f'{S}/r2/side.png'), 890, 1130, 10); px(o, today, 20, 1330, 4); px(o, cut(f'{S}/f2/side.png'), 240, 1330, 2); px(o, cut(f'{S}/r2/side.png'), 460, 1330, 2); t(660, 1270, 'on screen: today, filter only, filter plus rules'); o.convert('RGB').save(f'{R}/pallid_dog_rules.png')
o = Image.new('RGBA', (1760, 1500), BG); o.paste((13, 13, 15, 255), (0, 340, 1760, 1500)); d = ImageDraw.Draw(o); t(20, 8, 'Old console look: a body of about 900 polygons, one 128 x 128 texture, 15-bit colour, no outline'); row(o, 'oc', 310); i = Image.open(f'{S}/oc/texture.png').convert('RGBA'); px(o, i, 1470, 310, 2)
t(20, 352, 'The same, lit only by a flashlight'); row(o, 'ocl', 660, '_lamp'); px(o, cut(f'{S}/ocl/side_lamp.png'), 20, 1190, 10); px(o, cut(f'{S}/ocl/tq_lamp.png'), 960, 1190, 10); t(20, 1220, 'on screen, x2'); x = 20
for v in V: x += px(o, cut(f'{S}/ocl/{v}_lamp.png'), x, 1370, 2) + 40
o.crop((0, 0, 1760, 1400)).convert('RGB').save(f'{R}/pallid_dog_console.png')
o = Image.new('RGBA', (1900, 1240), BG); d = ImageDraw.Draw(o); t(30, 14, 'The creature: Pallid Prowler, the model itself (not pixels)'); fit = lambda i, w: i.resize((w, int(i.height * w / i.width)), 1)
i = fit(cut(f'{S}/p16/side.png'), 900); o.alpha_composite(i, (30, 80)); o.alpha_composite(fit(Image.open(f'{S}/p16/head.png').convert('RGBA'), 900), (1000, 0)); x = 30
for v, n in (('tq', 'three-quarter'), ('tqa', 'three-quarter, away'), ('front', 'toward us'), ('back', 'away')): i = cut(f'{S}/p16/{v}.png'); i = fit(i, int(i.width * 1.12)); o.alpha_composite(i, (x, 1190 - i.height)); d.text((x, 1200), n, fill='white', font=F); x += i.width + 60
o.convert('RGB').save(f'{R}/pallid_dog_model.png')
