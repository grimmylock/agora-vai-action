"""Mock-up: the Pallid Elder's second ranged attack: the beam clip played fast (mouth opens, closes), the acid blob (px_elder_blob) lobbed on an arc, landing in
px_acid_splash then px_elder_puddle. Writes /tmp/g/pallid_elder_blob_fx.gif. Not game code."""
import math, numpy as np
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]; FX = f'{HERE}/../../Assets/Resources/Sprites/Fx/'
el = [Image.open(f'{HERE}/pixellab_beam/f_0{i}.png').convert('RGBA') for i in range(10)]
def strip(n):
    im = Image.open(FX + f'px_{n}.png').convert('RGBA'); S = im.height; return [im.crop((i * S, 0, (i + 1) * S, S)) for i in range(im.width // S)], S
blob, SB = strip('elder_blob'); splash, SS = strip('acid_splash'); pud, SP = strip('elder_puddle')
# elder frames and ms: wind back, mouth opens, hold open, closes (the blob leaves as it snaps shut), recover
order = [0, 1, 2, 3, 7, 8, 9]; ms = [60, 50, 60, 70, 60, 70, 90]
W, H, OX = 520, 190, 10; GY = 8
mouth = (OX + 150, 82 + GY); land = (OX + 150 + 190, 95 + GY + 10)
fly = 0.55; t_launch = sum(ms[:5]) / 1000; t_land = t_launch + fly
frames = []; durs = []
def pos(u): x = mouth[0] + (land[0] - mouth[0]) * u; y = mouth[1] + (land[1] - mouth[1]) * u - 45 * 4 * u * (1 - u); return x, y
for tick in range(0, 3200, 40):
    t = tick / 1000
    a = 0; i = order[-1]
    for k, d in enumerate(ms):
        if t * 1000 < a + d: i = order[k]; break
        a += d
    c = Image.new('RGBA', (W, H), (34, 32, 40, 255)); c.alpha_composite(el[i], (OX, GY))
    if t >= t_land:
        e = t - t_land
        pi = int(e * 15)
        if e < 2.4: c.alpha_composite(pud[(int(e * 15)) % len(pud)], (int(land[0] - SP // 2), int(land[1] - SP // 2)))
        if pi < len(splash): c.alpha_composite(splash[pi], (int(land[0] - SS // 2), int(land[1] - SS // 2)))
    elif t >= t_launch:
        u = (t - t_launch) / fly; x, y = pos(u); x2, y2 = pos(min(1, u + 0.02)); ang = math.degrees(math.atan2(y2 - y, x2 - x))
        f = blob[int((t - t_launch) * 15) % len(blob)].rotate(-ang, resample=Image.NEAREST, center=(SB // 2, SB // 2))
        c.alpha_composite(f, (int(x - SB // 2), int(y - SB // 2)))
    frames.append(c.resize((W * 3 // 2 * 2 // 2, H * 3 // 2 * 2 // 2), Image.NEAREST).convert('P')); durs.append(40)
frames[0].save('/tmp/g/pallid_elder_blob_fx.gif', save_all=True, append_images=frames[1:], duration=durs, loop=0)
frames[14].convert('RGBA').save('/tmp/g/blob_fx_still.png'); print(len(frames))
