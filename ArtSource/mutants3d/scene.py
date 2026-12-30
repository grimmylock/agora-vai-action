"""The walk as the game would show it: dark floor, the player's flashlight, today's Blind Maw for size. At 1080p a tile is 77 screen pixels, so this GIF is real size.
python3 scene.py <strips dir> <out.gif> <2|1: pixels per art px> <art px a cycle> <ms a frame> <name>      (work done at 64 px a tile)"""
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFont
S, OUT, T, CYC, MS, NAME = sys.argv[1:7]; T, CYC, MS = int(T), float(CYC), int(MS); U = 64; Q = 77 / 64; PW, PH = 6 * U, 4 * U + 16; R = 'Assets/Resources/Sprites/'; F = ImageFont.load_default(15); g = np.random.default_rng(2)
fl = Image.open('maps/renders/floors_1.png').convert('RGB').crop((900, 200, 1156, 328)).resize((512, 256), 0); fl = np.array(fl)[:PH if PH < 256 else 256, :PW]; fl = np.vstack([fl, fl[::-1]])[:PH].astype(float)
pl = Image.open(R + 'armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).resize((64, 64), 0); mw = Image.open(R + 'Mutants/mutant_hd_blind_maw.png').convert('RGBA'); mw = mw.crop(mw.getbbox()).resize((84, 64), 0)
X, Y = np.meshgrid(np.arange(PW) + .5, np.arange(PH) + .5); RIGHT = NAME.startswith('The Pallid'); px, py = (5.3 if RIGHT else .75) * U, 2.35 * U                                  # where the lamp is held
def beam(x, y): dx, dy = (x - px) / U, (y - py) / U; r = np.hypot(dx, dy) + .05; a = np.abs(np.arctan2(dy, -dx if RIGHT else dx)); return np.clip(1.25 - a / math.radians(34), 0, 1) ** 1.2 * np.clip(1.25 - r / 7.5, 0, 1) * np.clip(r * 1.6, 0, 1)
B = .10 + .82 * beam(X, Y) + .10 * np.clip(1 - np.hypot(X - px, Y - py) / U / 1.3, 0, 1); floor = fl * B[..., None] * (1, .95, .82) + 3; floor = floor.clip(0, 255).astype(np.uint8)
def lit(im, k): a = np.array(im).astype(float); a[..., :3] *= k * np.array((1, .96, .86)); return Image.fromarray(a.clip(0, 255).astype(np.uint8), 'RGBA')
def shadow(im, x, y, w): d = Image.new('RGBA', im.size); ImageDraw.Draw(d).ellipse((x - w, y - w * .28, x + w, y + w * .28), fill=(0, 0, 0, 110)); im.alpha_composite(d)
VIEWS = dict(side=((1.5, 2.7), (1, 0), 'side'), tq=((1.7, 1.8), (.707, .707), 'three-quarter'), front=((3.0, 1.3), (0, 1), 'toward us'), tqa=((1.6, 3.6), (.707, -.707), 'three-quarter, away'), back=((3.0, 3.7), (0, -1), 'away')); LAPS = 4; strips = {v: Image.open(f'{S}/{v}_{T}_lamp.png') for v in VIEWS}; h = strips['side'].height; w = strips['side'].width // 8; k = U // (32 * T); foot = int(sys.argv[7]) if len(sys.argv) > 7 else 4; frames = []
for i in range(8 * LAPS):
    sheet = Image.new('RGB', (PW * 3 + 8, PH * 2 + 4), (30, 30, 34))
    for n, (v, ((x0, y0), (dx, dy), label)) in enumerate(VIEWS.items()):
        im = Image.fromarray(floor).convert('RGBA'); go = CYC / 32 * U * i / 8; x, y = round(x0 * U + dx * go), round(y0 * U + dy * go); mx, my = (.8 if RIGHT else 5.1) * U, 1.2 * U if RIGHT else 1.75 * U; things = [(my, 'maw'), (y, 'it'), (py + 26, 'player')]
        for yy, t in sorted(things):
            if t == 'maw': shadow(im, mx, my, 36); im.alpha_composite(lit(mw if RIGHT else mw.transpose(0), .25 + .75 * float(beam(mx, my))), (int(mx - 42), int(my - 62)))
            elif t == 'player': o_ = 14 if RIGHT else -14; shadow(im, px + o_, py + 26, 20); im.alpha_composite(lit(pl.transpose(0) if RIGHT else pl, .62), (int(px + o_ - 32), int(py - 36)))
            else: shadow(im, x, y, dict(side=34, front=15, back=15).get(v, 26)); f = strips[v].crop((i % 8 * w, 0, i % 8 * w + w, h)).resize((w * k, h * k), 0); im.alpha_composite(f, (0, 0)) if False else im.paste(f, (x - w * k // 2, y - (h - foot * T) * k), f)
        ImageDraw.Draw(im).text((6, 4), label, fill=(190, 186, 170), font=F); sheet.paste(im.convert('RGB'), ((n % 3) * (PW + 4), (n // 3) * (PH + 4)))
    d = ImageDraw.Draw(sheet); X0 = 2 * (PW + 4) + 14; Y0 = PH + 20
    for j, t in enumerate((NAME, 'real size at 1080p (77 px a tile)', '') + (("left: today's Blind Maw", 'right: the player with the flashlight') if RIGHT else ('left: the player with the flashlight', "right: today's Blind Maw"))): d.text((X0, Y0 + 22 * j), t, fill=(230, 214, 150) if j == 0 else (190, 186, 170), font=F)
    frames.append(sheet.resize((round(sheet.width * Q), round(sheet.height * Q)), 0))
pal = frames[len(frames) // 2].quantize(255, dither=0); q = [f.quantize(palette=pal, dither=0) for f in frames]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=MS, loop=0); frames[10].save(OUT.replace('.gif', '_frame.png')); print(OUT, frames[0].size, len(frames))
