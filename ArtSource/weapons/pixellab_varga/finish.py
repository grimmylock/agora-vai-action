"""Free hand finish of the Marshal's revolver: flat ramps and black outline like the other gun pictures, traced over raw_b.png (Pixel Lab, from Yan's photo).
py ArtSource/weapons/pixellab_varga/finish.py   -> weapon_VargaRevolver_hd / _body / _part in Resources/Sprites/Weapons."""
import os
from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..'))
OUT = os.path.join(ROOT, 'Assets', 'Resources', 'Sprites', 'Weapons')
K = (0, 0, 0, 255)
def c(h): return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
HI, BASE, MID, DARK = c('6e8291'), c('44545f'), c('35424c'), c('212a33')            # blued steel, the .45 Service ramp
F_HI, FRAME, F_DK, BLUE, AMBER = c('786a62'), c('574b49'), c('3a3133'), c('3c6079'), c('80603f')   # case-hardened frame
W_HI, WOOD, W_DK = c('7a4438'), c('5d322b'), c('41211d')                            # the Service Revolver's grip

def new(): return Image.new('RGBA', (128, 64), (0, 0, 0, 0))

def gun():
    im = new(); d = ImageDraw.Draw(im)
    def poly(pts, fill): d.polygon(pts, fill=fill, outline=K)
    def line(x0, y0, x1, y1, col): d.line((x0, y0, x1, y1), fill=col)
    # trigger guard and trigger
    d.line([(34, 30), (35, 36), (38, 39), (45, 39), (48, 36), (48, 30)], fill=K, width=3)
    d.line([(35, 30), (36, 36), (39, 38), (44, 38), (47, 35), (47, 30)], fill=BASE, width=1)
    d.line([(40, 30), (40, 34), (43, 37)], fill=K, width=2); line(40, 30, 40, 33, BASE)
    # plow-handle grip
    poly([(24, 24), (34, 24), (34, 34), (28, 35), (25, 38), (23, 43), (23, 53), (3, 53), (6, 47), (9, 42), (12, 35), (16, 29), (20, 25)], WOOD)
    d.line([(25, 26), (21, 27), (17, 30), (13, 36), (10, 43), (7, 49), (5, 52)], fill=W_HI, width=2)
    d.line([(32, 33), (27, 34), (24, 38), (22, 43), (22, 51)], fill=W_DK, width=2); line(5, 52, 22, 52, W_DK)
    d.rectangle((17, 37, 19, 39), fill=K); d.point((18, 38), fill=HI)
    # frame: top strap, recoil shield, breech, lower frame
    poly([(36, 8), (63, 8), (63, 21), (59, 25), (56, 28), (48, 30), (33, 31), (32, 24), (30, 23), (32, 20), (32, 12), (36, 11)], FRAME)
    line(37, 9, 62, 9, F_HI); line(33, 13, 33, 21, F_HI); line(34, 29, 47, 29, F_DK); line(48, 29, 55, 27, F_DK); line(62, 11, 62, 20, F_DK)
    for x, y, col in [(36, 25, BLUE), (37, 25, BLUE), (37, 26, BLUE), (38, 26, BLUE), (48, 25, BLUE), (49, 25, BLUE), (49, 26, BLUE), (50, 26, BLUE),
                      (59, 11, BLUE), (60, 11, BLUE), (60, 12, BLUE), (35, 27, AMBER), (36, 27, AMBER), (44, 27, AMBER), (45, 27, AMBER), (45, 26, AMBER),
                      (60, 18, AMBER), (61, 18, AMBER), (61, 19, AMBER), (34, 15, AMBER), (35, 15, AMBER), (35, 16, AMBER), (55, 26, AMBER)]:
        d.point((x, y), fill=col)
    for x, y in [(37, 20), (53, 27)]: d.rectangle((x - 1, y - 1, x + 1, y + 1), fill=K); d.point((x, y), fill=HI)   # screws
    # loading gate groove
    d.arc((32, 13, 40, 25), 270, 90, fill=K)
    # long barrel, ejector rod housing under it, blade front sight
    poly([(62, 9), (124, 9), (124, 15), (62, 15)], BASE); line(63, 10, 123, 10, HI); line(63, 13, 123, 13, MID); line(63, 14, 123, 14, DARK)
    poly([(62, 15), (98, 15), (99, 16), (99, 18), (62, 18)], MID); line(63, 16, 98, 16, HI)
    d.rectangle((88, 17, 92, 18), fill=K); line(89, 17, 91, 17, HI)                                    # the rod's button
    poly([(116, 9), (117, 6), (120, 6), (121, 9)], MID); line(117, 7, 119, 7, HI)
    # fluted cylinder
    d.rectangle((40, 11, 57, 24), fill=BASE, outline=K)
    line(41, 12, 56, 12, HI); line(41, 13, 56, 13, HI); line(41, 23, 56, 23, DARK); line(41, 22, 56, 22, MID)
    for y in (15, 19):                                                                                 # two flutes
        d.rectangle((44, y, 56, y + 2), fill=DARK); line(45, y + 2, 56, y + 2, HI); d.point((44, y), fill=BASE); d.point((44, y + 2), fill=BASE)
    for y in (16, 20): d.rectangle((41, y, 42, y + 1), fill=K)                                         # bolt notches
    return im

def hammer():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon([(26, 8), (29, 8), (33, 11), (36, 11), (37, 16), (33, 18), (32, 14), (29, 11)], fill=BASE, outline=K)
    d.line((28, 9, 31, 11), fill=HI); d.line((33, 12, 35, 12), fill=HI)
    return im

def dynamite():
    """One stick, waxed red paper, two paper bands, a curled lit fuse."""
    im = Image.new('RGBA', (56, 28), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle((4, 12, 43, 23), 3, fill=WOOD, outline=K)
    d.line((6, 13, 41, 13), fill=W_HI); d.line((6, 14, 41, 14), fill=c('9a4a3a')); d.line((5, 21, 42, 21), fill=W_DK); d.line((6, 22, 41, 22), fill=W_DK)
    for x in (11, 34):                                                                                 # paper bands
        d.rectangle((x, 12, x + 3, 23), fill=c('9b875f'), outline=K); d.line((x + 1, 13, x + 2, 13), fill=c('c2ad7e')); d.line((x + 1, 21, x + 2, 22), fill=c('6e5d3f'))
    d.rectangle((43, 15, 45, 20), fill=DARK, outline=K)
    d.line([(46, 17), (49, 16), (50, 13), (49, 10), (50, 8)], fill=c('9b875f'), width=2)
    for x, y, col in [(50, 6, 'fff0b0'), (51, 6, 'fff0b0'), (50, 7, 'ffb83c'), (51, 7, 'ffb83c'), (48, 5, 'ffb83c'), (53, 5, 'ffb83c'), (52, 8, 'e8641e'), (50, 3, 'e8641e')]:
        d.point((x, y), fill=c(col))
    return im

def edge(im):
    """1 px black rim round the whole silhouette."""
    a = im.getchannel('A'); out = im.copy()
    for y in range(im.height):
        for x in range(im.width):
            if not a.getpixel((x, y)) and any(0 <= x + i < im.width and 0 <= y + j < im.height and a.getpixel((x + i, y + j)) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                out.putpixel((x, y), K)
    return out

if __name__ == '__main__':
    body, part = gun(), hammer()
    full = body.copy(); full.alpha_composite(part)
    pics = {'hd': edge(full), 'body': edge(body), 'part': edge(part)}
    box = pics['hd'].getbbox(); box = (box[0] - 4, box[1] - 4, box[2] + 4, box[3] + 4)
    for name, im in pics.items():
        im.crop(box).save(os.path.join(OUT, f'weapon_VargaRevolver_{name}.png'))
    edge(dynamite()).save(os.path.join(OUT, 'weapon_DynamiteStick_hd.png'))
    print(pics['hd'].crop(box).size)
