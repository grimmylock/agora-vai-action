#!/usr/bin/env python3
"""Preview of the Taken door scene (Cine, Tier2Story.BuildDoorScene), 2026-12-07. NOT a Unity capture: the world is the real map render (render.sh taken_tunnels) with the game's own armour/weapon sprites,
the bars, the reader inset and the timing follow the code (HudView.Cine.cs CardAt/LampAt are ported 1:1 here), no lighting or shadows. Usage: python3 Tools/render/door_scene_preview.py out.gif"""
import sys, os
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import taken_stills as T
S = T.S
def smooth(x): x = max(0.0, min(1.0, x)); return x * x * (3 - 2 * x)
def lerp(a, b, k): return (a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k)
def card_at(t):
    win = [(2.4, 3.3), (5.2, 6.0)]; rest = (140, 190); top = (0, 190); end = (0, -20)
    if t < win[0][0] - 0.5: return rest
    for i, (s, e) in enumerate(win):
        if t < s: return lerp(rest, top, smooth((t - (s - 0.5)) / 0.5))
        if t < e: return lerp(top, end, smooth((t - s) / (e - s)))
        if i + 1 < len(win):
            if t < e + 0.4: return lerp(end, rest, smooth((t - e) / 0.4))
            if t < win[i + 1][0] - 0.5: return rest
    return end
def lamp_at(t):
    import math
    return (255, 38, 25) if t >= 6.0 or (3.8 <= t < 4.6 and math.sin(t * 40) > 0) else (217, 140, 25)
tw, th, cx, cy = 18, 10, 40.5, 18.5
base = T.mapcrop('taken_tunnels', cx, cy, tw, th)
T.person(base, T.tile(base, tw, th, cx, cy, 40, 18), 45)
for (x, y, a, w, c, ang) in [(37, 18, 63, 'BR86Bulldog', 'assault', 0), (35, 19, 64, 'Corvan57', 'assault', 10), (34, 17, 63, 'BayouPump', 'shotgun', 0), (33, 20, 63, 'BlackHarrier', 'smg', 10), (31, 18, 63, 'BR86Bulldog', 'assault', 0)]:
    T.person(base, T.tile(base, tw, th, cx, cy, x, y), a, w, c, ang)
base = base.resize((base.width * 2, base.height * 2), Image.NEAREST); W, H = base.size; K = W / 1920.0
f = T.font; sarge = (T.tile(base, tw, th, cx, cy, 37, 18)); sarge = (sarge[0] * 2, sarge[1] * 2 - 80)
LINES = [(0.4, 2.4, 'bark', "That's it. The lock. Card - now."), (2.4, 3.8, 'log', 'You run the passcard through the reader.'), (3.8, 4.9, 'log', 'The reader blinks once. A flat buzz.'), (4.9, 6.2, 'bark', "Why isn't it opening? Again!")]
frames = []
for i in range(0, 69):
    t = i / 10.0; im = base.copy().convert('RGBA'); d = ImageDraw.Draw(im, 'RGBA')
    for (a, b, kind, text) in LINES:
        if a <= t < b:
            if kind == 'bark':
                tx = d.textlength(text, font=f(22)); d.rectangle((sarge[0] - tx / 2 - 8, sarge[1] - 8, sarge[0] + tx / 2 + 8, sarge[1] + 30), fill=(0, 0, 0, 170)); d.text((sarge[0] - tx / 2, sarge[1]), text, fill=(255, 235, 150, 255), font=f(22))
            else: d.text((18, H - 125), text, fill=(235, 225, 200, 255), font=f(20))
    if t >= 1.4:                                                  # the reader inset (HudView.Cine.cs): body 216x316 at (+380, 0) from the centre in 1920x1080 units
        cxp, cyp = W / 2 + 380 * K, H / 2
        def box(w, h, dx, dy, col): d.rectangle((cxp + (dx - w / 2) * K, cyp - (dy + h / 2) * K, cxp + (dx + w / 2) * K, cyp - (dy - h / 2) * K), fill=col)
        box(216, 316, 0, 0, (107, 110, 102, 255)); box(204, 304, 0, 0, (43, 46, 46, 255)); box(156, 14, 0, 80, (0, 0, 0, 255)); box(34, 34, 0, -100, lamp_at(t) + (255,))
        x, y = card_at(t); box(120, 76, x, y, (219, 212, 184, 255)); box(120, 14, x, y + 24, (38, 33, 31, 255))
    if t >= 6.2: d.rectangle((0, 0, W, H), fill=(190, 20, 14, int(90 * smooth((t - 6.2) / 0.4))))
    e = smooth(t / 0.45); bh = int(H * 0.115 * e); d.rectangle((0, 0, W, bh), fill=(0, 0, 0, 255)); d.rectangle((0, H - bh, W, H), fill=(0, 0, 0, 255))
    d.text((14, 8), 'Hold ESC to skip   1/2', fill=(240, 230, 210, 255), font=f(18)) if False else None
    d.text((W // 2 - 180, H - bh + 6), 'Hold ESC to skip', fill=(240, 230, 210, 255), font=f(18))
    d.text((12, 6), 'PREVIEW (map render + game sprites; not a Unity capture)  t=%.1fs' % t, fill=(200, 200, 200, 255), font=f(14))
    frames.append(im.convert('P', palette=Image.ADAPTIVE, colors=128))
frames[0].save(sys.argv[1], save_all=True, append_images=frames[1:], duration=100, loop=0)
