"""Mock-up: the Pallid Elder's lob using the HOWL clip (Yan: head up, fires, head back down; the blob leaves along the mouth's direction). The blob is a ballistic
arc whose launch direction is the mouth direction (head -> nose of the howl skeleton), lands in px_acid_splash then px_elder_puddle. Writes /tmp/g/pallid_elder_lob_howl.gif. Not game code."""
import json, math
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]; FX = f'{HERE}/../../Assets/Resources/Sprites/Fx/'
el = [Image.open(f'{HERE}/pixellab_howl/f_0{i}.png').convert('RGBA') for i in range(10)]
kp = json.load(open(f'{HERE}/pixellab_skel/howl_keypoints.json'))
def strip(n):
    im = Image.open(FX + f'px_{n}.png').convert('RGBA'); S = im.height; return [im.crop((i * S, 0, (i + 1) * S, S)) for i in range(im.width // S)], S
blob, SB = strip('elder_blob'); splash, SS = strip('acid_splash'); pud, SP = strip('elder_puddle')
order = [0, 1, 2, 3, 4, 5, 7, 8, 9]; ms = [60, 50, 50, 70, 90, 60, 70, 70, 100]; LAUNCH = 4     # blob leaves as frame 4 (head fully up) starts
W, H, OX, TOP = 520, 260, 10, 70
def mouth(i):
    d = {j['label']: (j['x'] * 192, j['y'] * 152) for j in kp[i]}; return d['nose'], d['head']
(nx, ny), (hx, hy) = mouth(4); ang = math.degrees(math.atan2(ny - hy, nx - hx))        # the direction the mouth points (screen, y down)
print('mouth angle', round(ang, 1))
start = (OX + nx, TOP + ny); land = (OX + nx + 170, TOP + 134); T = 0.8
vx = (land[0] - start[0]) / T; vy = vx * math.tan(math.radians(ang)); g = 2 * ((land[1] - start[1]) - vy * T) / (T * T)
t_launch = sum(ms[:LAUNCH]) / 1000; t_land = t_launch + T
frames = []; durs = []
for tick in range(0, 3400, 40):
    t = tick / 1000; a = 0; i = order[-1]
    for k, d in enumerate(ms):
        if t * 1000 < a + d: i = order[k]; break
        a += d
    c = Image.new('RGBA', (W, H), (34, 32, 40, 255)); c.alpha_composite(el[i], (OX, TOP))
    if t >= t_land:
        e = t - t_land; pi = int(e * 15)
        if e < 2.4: c.alpha_composite(pud[pi % len(pud)], (int(land[0] - SP // 2), int(land[1] - SP // 2)))
        if pi < len(splash): c.alpha_composite(splash[pi], (int(land[0] - SS // 2), int(land[1] - SS // 2)))
    elif t >= t_launch:
        e = t - t_launch; x = start[0] + vx * e; y = start[1] + vy * e + g * e * e / 2
        x2 = start[0] + vx * (e + .02); y2 = start[1] + vy * (e + .02) + g * (e + .02) ** 2 / 2; r = math.degrees(math.atan2(y2 - y, x2 - x))
        f = blob[int(e * 15) % len(blob)].rotate(-r, resample=Image.NEAREST, center=(SB // 2, SB // 2)); c.alpha_composite(f, (int(x - SB // 2), int(y - SB // 2)))
    frames.append(c.resize((W * 2, H * 2), Image.NEAREST).convert('P')); durs.append(40)
frames[0].save('/tmp/g/pallid_elder_lob_howl.gif', save_all=True, append_images=frames[1:], duration=durs, loop=0)
g = frames; sh = Image.new('RGBA', (W * 2 * 3, H * 2 * 2))
for k, n in enumerate((6, 9, 12, 17, 22, 28)): sh.paste(g[n].convert('RGBA'), ((k % 3) * W * 2, (k // 3) * H * 2))
sh.save('/tmp/g/lob_howl_sheet.png')
