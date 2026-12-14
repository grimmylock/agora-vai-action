"""The installed Varga revolver in a line-up with other guns: the game's own aim pose (heldframes), grip rows and densities.
py ArtSource/weapons/pixellab_varga/lineup.py frames.json"""
import json, os, sys
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(D, '..', '..', '..', 'Tools', 'render'))
import held_anim as H
import held_hires_preview as P
from held_hires_check import dense

S = H.S
SHOW = [('VargaRevolver', 'marshal_varga', ('#5e4528', '#2a2a26'), 'NEW: Varga revolver'),
        ('HaldenServiceRevolver', 'bogdan', ('#1c1c1e', '#2a2a2a'), 'Halden Service Revolver'),
        ('RinaldiR6', 'voss', ('#6a5c42', '#2a2a28'), 'Rinaldi R6'),
        ('Halden45Service', 'konrad_hale', ('#586038', '#3a3a2a'), 'Halden .45 Service'),
        ('RK12Kuvalda', 'the_scrap_king', ('#2a2420', '#6a4a2a'), 'RK-12 Kuvalda'),
        ('VK74', 'the_runner', ('#4a3a2a', '#2e2a26'), 'VK-74 rifle')]

D_ = dense()
anims = {}
for a in json.load(open(sys.argv[1])):
    if a['style'] not in ('jam', 'shot'): anims.setdefault(a['key'], a)
ground = Image.open(os.path.join(H.SPR, 'tile_ground.png')).convert('RGBA').resize((16 * S, 16 * S), Image.NEAREST)
cells = []
for key, unit, (cuff, gl), name in SHOW:
    a, k = anims[key], D_[key]
    body = Image.open(os.path.join(H.SPR, f'armor_unique_{unit}_x2.png')).convert('RGBA').crop((0, 0, 32, 32)).resize((16 * S, 16 * S), Image.NEAREST)
    gun = Image.open(os.path.join(H.SPR, 'Weapons', f'weapon_{key}_hd.png')).convert('RGBA')
    H.BG = (0, 0, 0, 0)
    held = P.frame_new(a, a['frames'][-1], body, gun, H.glove(cuff, gl), (a['gx'] * k, a['gy'] * k), k)
    cell = Image.new('RGBA', held.size)
    for y in range(0, cell.height, 16 * S):
        for x in range(0, cell.width, 16 * S): cell.paste(ground, (x, y))
    cell.alpha_composite(held)
    cells.append((name, cell.crop((2 * S, 2 * S, 34 * S, 22 * S))))

cw, ch = cells[0][1].size
big = Image.new('RGBA', (cw * 3 + 16, (ch + 30) * 2), (27, 29, 31, 255)); d = ImageDraw.Draw(big)
for i, (name, cell) in enumerate(cells):
    x, y = (i % 3) * (cw + 8), (i // 3) * (ch + 30)
    d.text((x + 8, y + 4), name, fill=(255, 230, 90) if i == 0 else (230, 230, 230), font_size=20); big.alpha_composite(cell, (x, y + 30))
# the same sheet at the size the camera shows it at 1080p (4.8 screen px a character pixel), then magnified 2x to be viewable
true = big.resize((round(big.width * 4.8 / S), round(big.height * 4.8 / S)), Image.LANCZOS)
cam = true.resize((true.width * 2, true.height * 2), Image.NEAREST)
sheet = Image.new('RGBA', (big.width, big.height + cam.height + 70), (27, 29, 31, 255)); d = ImageDraw.Draw(sheet)
sheet.alpha_composite(big, (0, 0)); d.text((8, big.height + 20), 'same line-up at game camera size (1080p, magnified 2x)', fill=(184, 188, 192), font_size=22)
sheet.alpha_composite(cam, (0, big.height + 60)); sheet.save(os.path.join(D, 'lineup_preview.png')); print(sheet.size)
