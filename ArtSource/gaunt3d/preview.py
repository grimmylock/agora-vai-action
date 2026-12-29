"""The rough walk next to today's, at game pixels x3 and the game's timing, over ground specks moving at the Gaunt's real speed. python3 preview.py <strips dir> <out.gif> [frames.png]"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from clips import W, H, PIVOT, N, MS, STEP
D, OUT = sys.argv[1:3]; Z = 3; CW, CH, GY = 156, 152, 108; F = ImageFont.load_default(20); BG = (96, 100, 88, 255)
old = Image.open(os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/Resources/Sprites/Mutants/anim/gaunt_walk.bytes').convert('RGBA'); ow = old.width // 8
COLS = [('TODAY', None, 0), ('side', 0, 0), ('three-quarter', 1, 45), ('toward us', 2, 90), ('away', 6, -90)]     # name, strip, heading on screen (degrees down from right)
rng = np.random.default_rng(1); dots = np.c_[rng.uniform(0, STEP * 2, 26), rng.uniform(-110, 110, 26)]; frames = []
for f in range(N):
    im = Image.new('RGBA', (CW * 5, CH), BG); d = ImageDraw.Draw(im)
    for c, (name, k, deg) in enumerate(COLS):
        cell = Image.new('RGBA', (CW, CH), BG); e = ImageDraw.Draw(cell); a = np.radians(deg); u = np.array((np.cos(a), np.sin(a))); v = np.array((-u[1], u[0]))
        for x, y in dots:
            for r in range(-2, 3):
                p = np.array((CW / 2, GY)) + u * (x + r * STEP * 2 - STEP * 2 * f / N) + v * y; e.rectangle((*p.round(), *(p.round() + 1)), fill=(80, 83, 72, 255))
        if k is None: cell.alpha_composite(old.crop((f * ow, 0, f * ow + ow, old.height)), (CW // 2 - ow // 2, GY + 16 - old.height))
        else: cell.alpha_composite(Image.open(f'{D}/walk_{k}.png').crop((f * W, 0, f * W + W, H)), (0, 0), (W // 2 - CW // 2, H - PIVOT - GY, W // 2 + CW // 2, H - PIVOT - GY + CH))
        im.paste(cell, (c * CW, 0))
    im = im.resize((CW * 5 * Z, CH * Z), 0).convert('RGB'); d = ImageDraw.Draw(im)
    for c, (name, _, _) in enumerate(COLS): d.text((c * CW * Z + 10, 8), name, fill=(255, 226, 140) if c == 0 else 'white', font=F)
    frames.append(im)
frames[0].save(OUT, save_all=True, append_images=frames[1:], duration=[90 if i % 2 else 80 for i in range(N)], loop=0)      # GIF counts in 10 ms: 85 on average
if len(sys.argv) > 3:
    s = Image.new('RGB', (CW * 5 * 2, CH * 2 * 4))
    for i, f in enumerate(frames[::2]): s.paste(f.resize((CW * 10, CH * 2), 0), (0, i * CH * 2))
    s.save(sys.argv[3])
