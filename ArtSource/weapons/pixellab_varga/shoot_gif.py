"""Preview GIF: Marshal quickdraws, fans six rounds, then one aimed shot. Gun pose/kick from the game (heldframes "shot"), the gunslinger pose ported from
HeldPoseMath.ApplyGunslinger, hammer phase from parts_preview. Flash and tracer are drawn here, not the game's effects.
py ArtSource/weapons/pixellab_varga/shoot_gif.py frames.json"""
import json, math, os, sys
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(D, '..', '..', '..', 'Tools', 'render'))
import held_anim as H
import held_hires_preview as P
from parts_preview import phase, rot

S, DT, KEY = H.S, 1 / 30.0, 'VargaRevolver'
K, GRIP, MUZ, PIVOT, TRAVEL = 4.5, (3.8, 9.1), (28.2, 2.4), (36, 13), 38.0   # HeldWeapon.cs
H.W, H.BG = 58, (0, 0, 0, 0)

all_ = json.load(open(sys.argv[1]))
shot = next(a for a in all_ if a['key'] == KEY and a['style'] == 'shot')['frames']
rest = shot[-1]
W = os.path.join(H.SPR, 'Weapons')
gb, gp = [Image.open(os.path.join(W, f'weapon_{KEY}_{n}.png')).convert('RGBA') for n in ('body', 'part')]
body = Image.open(os.path.join(H.SPR, 'armor_unique_marshal_varga_x2.png')).convert('RGBA').crop((0, 0, 32, 32)).resize((16 * S, 16 * S), Image.NEAREST)
glove = H.glove('#5e4528', '#2a2a26')
ground = Image.open(os.path.join(H.SPR, 'tile_ground.png')).convert('RGBA').resize((16 * S, 16 * S), Image.NEAREST)

DRAW, TELL, GAP = 0.25, 0.6, 0.085            # tell shortened from the game's 0.9 s
FAN = [DRAW + TELL + i * GAP for i in range(6)]
SINGLE = FAN[-1] + 1.0
END = SINGLE + 0.9

def frame(t):
    fired = [s for s in FAN + [SINGLE] if s <= t + 1e-6]
    since = t - fired[-1] if fired else 99.0
    i = int(since / DT)
    f = shot[i] if i < len(shot) else rest
    gx, gy, deg, hx, hy, sx, sy, sup = f[:8]
    lean = -9.0
    if t < DRAW:                                                    # stage 2: the gun swings up from the hip
        k = t / DRAW; k = k * k * (3 - 2 * k); deg = -20 + (deg + 20) * k; gy += (1 - k) * 3
    elif FAN[0] <= t < FAN[-1] + 0.15:                              # stage 3: the free hand sweeps across the hammer
        ph = ((t - FAN[0]) / GAP) % 1.0; sweep = 1 - ph
        e = math.radians(deg); along = 2.1 + 4 * sweep - 2                     # rakes back across the hammer (ApplyGunslinger)
        sup = True; sx = round(gx + along * math.cos(e) - 3.1 * math.sin(e)); sy = round(gy - (along * math.sin(e) + 3.1 * math.cos(e)) - 0.5) + 0.5
        deg += 4 * math.sin(ph * 2 * math.pi); hy += 0.5 * math.sin(ph * math.pi)

    c = Image.new('RGBA', (H.W * S, H.H * S))
    for y in range(0, c.height, 16 * S):
        for x in range(0, c.width, 16 * S): c.paste(ground, (x, y))
    feet = (H.BX * S + 8 * S, H.BY * S + 16 * S)
    layer = Image.new('RGBA', c.size); layer.alpha_composite(body, (H.BX * S, H.BY * S))
    c.alpha_composite(layer.rotate(-lean, center=feet, resample=Image.NEAREST))
    grip = (GRIP[0] * K, GRIP[1] * K)
    ham = phase('hammer', since) * TRAVEL
    P.paste2(c, gb, grip[0], grip[1], gx, gy, deg, False, K)
    P.paste2(c, gp.rotate(ham, center=PIVOT, resample=Image.BICUBIC) if ham > 0.5 else gp, grip[0], grip[1], gx, gy, deg, False, K)
    for x, y, on in ((sx, sy, sup), (hx, hy, 1)):
        if on: c.alpha_composite(glove, (round((H.BX + x) * S - 2 * S), round((H.BY + y) * S - 1.5 * S)))
    if since < 0.07:                                                # flash and tracer from the picture's muzzle
        d = ImageDraw.Draw(c)
        mx, my = rot((MUZ[0] - GRIP[0]) / 2, (MUZ[1] - GRIP[1]) / 2, deg)
        X, Y = (H.BX + gx + mx) * S, (H.BY + gy + my) * S
        spread = (FAN.index(fired[-1]) - 2.5) * 8 if fired[-1] in FAN else 0      # the fan's 40 degree cone
        dx, dy = rot(1, 0, deg - spread)
        d.line((X + dx * 3 * S, Y + dy * 3 * S, X + dx * 30 * S, Y + dy * 30 * S), fill=(255, 225, 150, 255), width=3)
        r = 3.5 * S
        d.polygon([(X - r * 0.4, Y), (X + dx * r * 0.3, Y - r * 0.6), (X + dx * r * 1.6, Y + dy * r * 1.6), (X + dx * r * 0.3, Y + r * 0.6)], fill=(255, 190, 70, 255))
        d.ellipse((X - S, Y - S, X + S, Y + S), fill=(255, 250, 220, 255))
    return c.convert('RGB').crop((0, 0, H.W * S, H.H * S))

slow = [frame(FAN[0] - 0.1 + n / 120.0).crop((40, 0, 340, 220)).resize((900, 660), Image.NEAREST) for n in range(int((FAN[-1] - FAN[0] + 0.25) * 120))]
slow[0].save(os.path.join(D, 'fan_slow.gif'), save_all=True, append_images=slow[1:], duration=[40] * len(slow), loop=0)
sheet = Image.new('RGB', (900 * 3, 660))
for j, n in enumerate((13, 17, 21)): sheet.paste(slow[n], (j * 900, 0))       # start, middle and end of one pass
sheet.resize((1350, 330)).save(os.path.join(D, 'fan_strip.png'))
frames = [frame(n * DT) for n in range(int(END / DT))]
frames[0].save(os.path.join(D, 'shoot_preview.gif'), save_all=True, append_images=frames[1:], duration=[30] * len(frames), loop=0)
# a strip of key moments, to check by eye
picks = [2, int((DRAW + 0.3) / DT), int(FAN[0] / DT) + 1, int(FAN[3] / DT) + 1, int(SINGLE / DT) + 1, int(SINGLE / DT) + 6]
strip = Image.new('RGB', (frames[0].width * 2, frames[0].height * 3))
for j, p in enumerate(picks): strip.paste(frames[p], ((j % 2) * frames[0].width, (j // 2) * frames[0].height))
strip.save(os.path.join(D, 'shoot_strip.png')); print(len(frames), frames[0].size)
