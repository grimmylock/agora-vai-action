#!/usr/bin/env python3
"""Preview of the Taken door scene (Cine, Tier2Story.BuildDoorScene), 2026-12-07 (Yan: the character walks up to the door, back to the camera, and swipes his hand at the reader a few times).
NOT a Unity capture: the world is the real map render (render.sh taken_tunnels) with the game's own armour/weapon sprites (the player from the BACK atlas), no lighting/shadows/camera glide. The reader, lamp, hand, bars,
timing and positions are ported 1:1 from DoorReader.cs, TacticalGridView.CineProps and Tier2Story.BuildDoorScene. Usage: python3 Tools/render/door_scene_preview.py out.gif"""
import sys, os, math
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import taken_stills as T
S = T.S
def smooth(x): x = max(0.0, min(1.0, x)); return x * x * (3 - 2 * x)
def blend(im, box, rgba):                                   # PIL's RGBA draw REPLACES pixels: composite a translucent rectangle properly
    layer = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(layer).rectangle(box, fill=rgba); im.alpha_composite(layer)
def lerp(a, b, k): return (a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k)
SW = [3.2, 4.4, 5.6]; DOWN, BACK, BUZZ, RED = 0.35, 0.3, 0.5, 6.1
REST, TOP, BOT = (-0.3, 0.32), (0.0, -0.26), (0.0, 0.1)
RW, RH, SLOT = 0.3, 0.46, 0.26
def hand(t):                                                      # (position relative to the reader, reach 0..1): as DoorReader.HandReach
    for s_ in SW:
        if t < s_ - 0.3: return TOP, 0.0
        if t < s_: return TOP, smooth((t - (s_ - 0.3)) / 0.3)
        if t < s_ + DOWN: return lerp(TOP, BOT, (t - s_) / DOWN), 1.0
        if t < s_ + DOWN + BACK: return BOT, 1.0 - smooth((t - s_ - DOWN) / BACK)
    return TOP, 0.0
def lamp(t):
    red = t >= RED or any(s + BUZZ <= t < s + BUZZ + 0.6 and math.sin(t * 40) > 0 for s in SW)
    return (255, 38, 25) if red else (217, 140, 25)
D = (40, 15); RX, RY = D[0] + 1.5, D[1] + 0.55; SPOT = (RX - 0.3, RY + 0.72); START = (39.2, 19.2)   # the Door tile is (40,15); the 'Lab Door' landmark (40,17) stands in front of it
CAMX, CAMY = RX - 0.3, RY + 1.4; tw, th = 16, 9; X0, Y0 = CAMX - tw / 2, CAMY - th / 2
base = T.mapcrop('taken_tunnels', CAMX, CAMY, tw, th)
for (x, y, a, w, c, ang) in [(38, 19, 63, 'BR86Bulldog', 'assault', 0), (37, 21, 64, 'Corvan57', 'assault', 10), (41, 21, 63, 'BayouPump', 'shotgun', 0), (44, 19, 63, 'BlackHarrier', 'smg', 10), (35, 18, 63, 'BR86Bulldog', 'assault', 0)]:
    T.person(base, T.tile(base, tw, th, CAMX, CAMY, x, y), a, w, c, ang)
base = base.resize((base.width * 2, base.height * 2), Image.NEAREST); W, H = base.size; PX = 64.0
def backf(n): return S.img(n).crop((45 % 16 * 32, 45 // 16 * 32, 45 % 16 * 32 + 32, 45 // 16 * 32 + 32)).resize((64, 64), Image.NEAREST)
STAND, WA, WB = backf('armor_back_atlas_x2.png'), backf('armor_back_walk_a_x2.png'), backf('armor_back_walk_b_x2.png')   # the game's own back-facing stand and walk frames
def scr(x, y): return ((x - X0) * PX, (y - Y0) * PX)
f = T.font; sg = scr(38.5, 19.5); sg = (sg[0], sg[1] - 100)
LINES = [(0.4, 3.2, 'bark', "That's it. The lock. Card - now."), (3.2, 3.7, 'log', 'The passcard goes down the reader.'), (3.7, 4.4, 'log', 'The reader blinks once. A flat buzz.'), (4.9, 5.6, 'bark', "Why isn't it opening? Again!"), (6.1, 7.0, 'bark', 'Again!')]
frames = []
for i in range(0, 76):
    t = i / 10.0; im = base.copy().convert('RGBA'); d = ImageDraw.Draw(im, 'RGBA')
    k = smooth((t - 0.3) / 1.9); pos = lerp(START, SPOT, k)                         # he walks up to the reader (the game walks him by input at about this pace, then snaps if slow)
    foot = scr(pos[0], pos[1] + 0.5); bob = 0; back = [STAND, WA, STAND, WB][int(t * 7) % 4] if 0 < k < 1 else STAND
    d.ellipse((foot[0] - 18, foot[1] - 6, foot[0] + 18, foot[1] + 6), fill=(0, 0, 0, 90)); im.alpha_composite(back, (int(foot[0] - 32), int(foot[1] - 60 - bob)))
    d = ImageDraw.Draw(im, 'RGBA')
    def R(cx, cy, w, h, col): a = scr(RX + cx, RY + cy); d.rectangle((a[0] - w * PX / 2, a[1] - h * PX / 2, a[0] + w * PX / 2, a[1] + h * PX / 2), fill=col)
    p1 = 1 / 16
    R(0, 0, RW + 2 * p1, RH + 2 * p1, (20, 20, 23, 255)); R(0, 0, RW, RH, (128, 133, 133, 255)); R(0, 0.02, RW - 2 * p1, RH - 3 * p1, (56, 61, 64, 255)); R(0, 0, p1, SLOT, (0, 0, 0, 255)); R(0, -RH / 2 + 2.2 * p1, p1, p1, lamp(t) + (255,))
    (hp, reach) = hand(t); hx = pos[0] + 0.28 + (RX + hp[0] - (pos[0] + 0.28)) * reach; hy = pos[1] + 0.05 + (RY + hp[1] - (pos[1] + 0.05)) * reach    # from his own side to the reader and back
    if reach > 0.02:
        a_ = scr(hx, hy); d.rectangle((a_[0] - 2 * 4 / 2 * 1, a_[1] - 3 * 4 / 2 + 1, a_[0] + 4, a_[1] + 3 * 4 / 2 - 1), fill=(219, 212, 184, 255))
        cuff, glove = (0x6a, 0x9a, 0xb2), (0x3d, 0x41, 0x48); lit = tuple(min(255, int(c * 1.45)) for c in glove); dk = tuple(int(c * .65) for c in glove); pal = {'K': (20, 22, 23), 'c': cuff, 'l': lit, 'g': glove, 'd': dk}
        gx, gy = scr(hx, hy + 0.17)
        for ry_, row in enumerate([".KKK.", "KcllK", "KcgdK", ".KKK."]):
            for rx_, ch in enumerate(row):
                if ch in pal: d.rectangle((gx + (rx_ - 2.5) * 4, gy + (ry_ - 2) * 4, gx + (rx_ - 1.5) * 4 - 1, gy + (ry_ - 1) * 4 - 1), fill=pal[ch] + (255,))
    if t >= RED:                                                  # the corridor beacons (TacticalGridView.BeaconProps): dome on a cream base over a black horn, highlight sweeping, glow pulsing
        for bi, (bx, by) in enumerate([(34, 16), (46, 16)]):
            c = scr(bx + 0.5, by - 0.35); ang = t * 3.4 + bi * 1.7; lens = 0.5 + 0.5 * math.cos(ang - math.pi / 2)
            def Pt(cx, cy, w, h, col, al=255): blend(im, (c[0] + (cx - w / 2) * 4, c[1] - (cy + h / 2) * 4, c[0] + (cx + w / 2) * 4 - 1, c[1] - (cy - h / 2) * 4 - 1), col + (al,))
            dome = tuple(int(a_ + (b_ - a_) * lens) for a_, b_ in zip((140, 15, 13), (255, 64, 46)))
            Pt(0, 2.5, 11, 11, (255, 25, 13), int(255 * (0.08 + 0.14 * lens))); Pt(0, -3, 8, 4, (18, 18, 20)); Pt(0, -3, 2, 2, (69, 77, 87)); Pt(0, 0, 5, 2, (219, 214, 199)); Pt(0, 0, 3, 1, (179, 26, 26))
            Pt(0, 2.5, 4, 3, dome); Pt(0, 4.5, 2, 1, dome); Pt(round(math.cos(ang)), 3, 1, 1, (255, 204, 179))
    for (a, b, kind, text) in LINES:
        if a <= t < b:
            if kind == 'bark':
                tx = d.textlength(text, font=f(22)); d.rectangle((sg[0] - tx / 2 - 8, sg[1] - 8, sg[0] + tx / 2 + 8, sg[1] + 30), fill=(0, 0, 0, 170)); d.text((sg[0] - tx / 2, sg[1]), text, fill=(255, 235, 150, 255), font=f(22))
            else: d.text((18, H - 125), text, fill=(235, 225, 200, 255), font=f(20))
    if t >= 7.0 - 0.0: pass
    if t >= 6.4: blend(im, (0, 0, W, H), (190, 20, 14, int(40 * smooth((t - 6.4) / 0.6))))
    e = smooth(t / 0.45); bh = int(H * 0.115 * e); d.rectangle((0, 0, W, bh), fill=(0, 0, 0, 255)); d.rectangle((0, H - bh, W, H), fill=(0, 0, 0, 255))
    d.text((W // 2 - 70, H - bh + 6), 'Hold ESC to skip', fill=(240, 230, 210, 255), font=f(18))
    d.text((12, 6), 'PREVIEW (map render + game sprites; not a Unity capture)  t=%.1fs' % t, fill=(200, 200, 200, 255), font=f(14))
    frames.append(im.convert('P', palette=Image.ADAPTIVE, colors=128))
frames[0].save(sys.argv[1], save_all=True, append_images=frames[1:], duration=100, loop=0)
