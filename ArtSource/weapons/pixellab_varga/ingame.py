"""Mock of two Marshals holding the two revolver candidates, placed with the game's numbers (body px: grip hand (12,10), cup (13,11), glove design B).
Not a Unity render. py ArtSource/weapons/pixellab_varga/ingame.py"""
import os
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__)); SPR = os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites')
P = 24                      # working px per body px (5x the 4.8 screen px a body px gets at 1080p)
GUN_LEN = 13.5              # body px: 27 virtual, a long single-action next to the Service Revolver's 23
GRIP = (26, 72)             # texture px in both candidates

def load(*p): return Image.open(os.path.join(*p)).convert('RGBA')
def up(im, w, h, how=Image.NEAREST): return im.resize((round(w), round(h)), how)

def glove():
    col = {'K': (20, 22, 23), 'c': (0x5e, 0x45, 0x28), 'l': (61, 61, 55), 'g': (0x2a, 0x2a, 0x26), 'd': (27, 27, 25)}   # Marshal Varga's cuff / glove
    im = Image.new('RGBA', (5, 4))
    for y, row in enumerate(['.KKK.', 'KcllK', 'KcgdK', '.KKK.']):
        for x, ch in enumerate(row):
            if ch != '.': im.putpixel((x, y), col[ch] + (255,))
    return up(im, 5 * P, 4 * P)

body = load(SPR, 'armor_unique_marshal_varga_x2.png').crop((0, 0, 32, 32))
ground = load(SPR, 'tile_ground.png')
W, H = 76, 24                # scene size, body px
scene = Image.new('RGBA', (W * P, H * P))
for y in range(0, H, 16):
    for x in range(0, W, 16): scene.paste(up(ground, 16 * P, 16 * P), (x * P, y * P))
for name, ox in (('candidate_c', 6), ('candidate_d', 44)):
    oy = 4
    def put(im, x, y): scene.alpha_composite(im, (round((ox + x) * P), round((oy + y) * P)))
    put(up(body, 16 * P, 16 * P), 0, 0)
    gun = load(D, name + '.png'); b = gun.getbbox(); k = GUN_LEN / (b[2] - b[0])          # body px per texture px
    put(up(gun, gun.width * k * P, gun.height * k * P, Image.BILINEAR), 12.5 - GRIP[0] * k, 11 - GRIP[1] * k)
    put(glove(), 13.5 - 2.5, 12 - 2)    # support hand cups, in front-below
    put(glove(), 12.5 - 2.5, 11 - 2)

true = scene.resize((round(W * 4.8), round(H * 4.8)), Image.LANCZOS)
cam = up(true, true.width * 4, true.height * 4)                     # game camera at 1080p, magnified 4x
close = up(scene, cam.width, scene.height * cam.width / scene.width, Image.LANCZOS)
sheet = Image.new('RGBA', (cam.width, cam.height + close.height + 90), (27, 29, 31, 255)); d = ImageDraw.Draw(sheet)
d.text((12, 8), 'A: Pixel Lab version (game camera, 1080p, magnified 4x)', fill=(230, 230, 230), font_size=26)
d.text((cam.width // 2 + 12, 8), 'B: flat recolour', fill=(230, 230, 230), font_size=26)
sheet.alpha_composite(cam, (0, 45)); d.text((12, cam.height + 54), 'closer look', fill=(184, 188, 192), font_size=24)
sheet.alpha_composite(close, (0, cam.height + 90))
sheet.save(os.path.join(D, 'ingame_preview.png')); print(sheet.size)
