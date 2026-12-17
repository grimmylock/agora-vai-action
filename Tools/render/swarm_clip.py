# 2026-12-17: draws the swarm prototype from `dotnet /tmp/test.dll swarmclip out.json` (the real Swarm.cs sim) with the real Orderly walk sprite, the recoloured flame strip and code-flutter wings.
# Stand-ins: the floor (flat colour), the player (a box), the two big Orderlies (size reference only: they do not exist in the prototype). Usage: swarm_clip.py swarm.json out_prefix
import json, math, sys, os
from PIL import Image, ImageDraw, ImageOps
R = os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', 'Resources', 'Sprites')
J = json.load(open(sys.argv[1])); out = sys.argv[2]
x0, y0, x1, y1 = J['room']; TP = int(sys.argv[3]) if len(sys.argv) > 3 else 28; ZOOM = TP >= 48; W, H = (x1 - x0 + 1) * TP, (y1 - y0 + 1) * TP
walk = Image.open(f'{R}/Mutants/anim/boss_orderly_walk.bytes').convert('RGBA'); fw = 276; WF = [walk.crop((i * fw, 0, i * fw + fw, walk.height)) for i in range(walk.width // fw)]
bk = Image.open(f'{R}/Fx/px_orderly_bug.png').convert('RGBA'); BF = [bk.crop((i * 48, 0, i * 48 + 48, 48)) for i in range(bk.width // 48)]   # the baked small bug (ArtSource/make_orderly_bug.py), 55 px a tile
st = Image.open(f'{R}/Fx/px_flame_stream.png').convert('RGBA'); SF = [st.crop((i * 306, 0, i * 306 + 306, 306)) for i in range(st.width // 306)]
bug_s = TP / 55.0
mk = Image.open(f'{R}/Mutants/anim/orderly_walk.bytes').convert('RGBA'); MF = [mk.crop((i * 64, 0, i * 64 + 64, 64)) for i in range(mk.width // 64)]   # the real breakaway Orderly strip (64 px cells = 2 tiles, faces right); big_s = 0.34 * TP / 32
cache = {}
def bug(ph, rt, tilt, burn):
    k = (int(ph * 0.5) % len(BF), rt, int(tilt // 5), burn > 0)
    if k not in cache:
        im = BF[k[0]]; im = im.resize((max(1, int(im.width * bug_s)), max(1, int(im.height * bug_s))), Image.BILINEAR)
        if rt: im = ImageOps.mirror(im)                                          # (the art faces left)
        if burn > 0:
            px = im.load(); [px.__setitem__((x, y), (255, 130, 30, px[x, y][3])) for x in range(im.width) for y in range(im.height) if px[x, y][3]]
        cache[k] = im.rotate(k[2] * 5, expand=True, resample=Image.BILINEAR)
    return cache[k]
def frame(i, fr):
    b = Image.new('RGB', (W, H), (44, 46, 42)); d = ImageDraw.Draw(b)
    for x in range(0, W, TP): d.line((x, 0, x, H), fill=(50, 52, 48))
    for y in range(0, H, TP): d.line((0, y, W, y), fill=(50, 52, 48))
    bugs, fl, fuel, bites = fr; pxx, pyy = J['player']; cx, cy = (pxx - x0 + .5) * TP, (pyy - y0 + .5) * TP
    for ox in () if ZOOM else (-4, 4):                                                       # size reference: the real attacking Orderlies would be about this big (little-Gaunt size, 2 tiles)
        im = WF[(i // 3) % len(WF)]; im = ImageOps.mirror(im).resize((int(276 * big_s), int(178 * big_s)), Image.NEAREST); b.paste(im, (int(cx + ox * TP - im.width / 2), int(2 * TP)), im)
    d.text((8, 4), 'PROTOTYPE preview: real Swarm.cs sim + real Orderly walk sprite. Big pair = size reference only (not in the game yet). Player = box.', fill=(240, 240, 200))
    for (x, y, vx, vy, fire, ph, rt) in sorted(bugs, key=lambda q: q[1]):
        up = -vy; tilt = max(-15, min(15, up * 4)) * (1 if rt else -1); im = bug(ph, rt, tilt, fire); sx, sy = (x - x0) * TP, (y - y0) * TP
        fl_ = math.sin(ph); ang = math.radians((35 + 40 * fl_) * (1 if rt else -1) * -1); wl = 0.15 * TP; wx, wy = sx + (-0.08 if rt else 0.08) * TP, sy - 0.4 * TP * 0.6
        d.line((wx - math.cos(ang) * wl, wy + math.sin(ang) * wl, wx + math.cos(ang) * wl, wy - math.sin(ang) * wl), fill=(120, 120, 108) if fire <= 0 else (150, 90, 40), width=2)   # the wing blade, behind the body
        b.paste(im, (int(sx - im.width / 2), int(sy - im.height / 2)), im)
    if ZOOM:
        for k, (ox, oy) in enumerate(((-5.5, -2.0), (-4.0, 2.2), (-7.0, 0.3))):
            im = MF[(i // 3 + k * 2) % len(MF)].resize((int(64 * TP / 32), int(64 * TP / 32)), Image.NEAREST); b.paste(im, (int(cx + ox * TP - im.width / 2), int(cy + oy * TP - im.height + TP * .5)), im)
    d.rectangle((cx - TP * .25, cy - TP * .5, cx + TP * .25, cy + TP * .5), fill=(210, 180, 150))
    if fl:
        f = SF[(i // 1) % len(SF)]; k = TP / 16.0; f = f.resize((int(306 * k), int(306 * k)), Image.NEAREST); f = f.rotate(math.degrees(math.atan2(-fl[1], fl[0])), expand=True, resample=Image.NEAREST); b.paste(f, (int(cx - f.width / 2), int(cy - f.height / 2)), f)
    d.rectangle((8, H - 18, 8 + 100, H - 8), outline=(200, 200, 200)); d.rectangle((9, H - 17, 9 + int(98 * max(0, fuel) / 100), H - 9), fill=(255, 150, 40)); d.text((116, H - 20), f'fuel {fuel:.0f}  live bugs {len(bugs)}  bites {bites}', fill=(240, 240, 200))
    if ZOOM: b = b.crop((int(max(0, cx - 9 * TP)), int(max(0, cy - 5.5 * TP)), int(min(W, cx + 6 * TP)), int(min(H, cy + 5.5 * TP))))
    return b
frames = [frame(i, fr) for i, fr in enumerate(J['frames'])]
frames[0].save(out + '.gif', save_all=True, append_images=frames[1:], duration=66, loop=0)
for n in (60, 110, 150, 200): frames[n].save(f'{out}_still{n}.png')
print(len(frames), 'frames')
