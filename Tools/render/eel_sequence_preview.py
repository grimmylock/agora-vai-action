#!/usr/bin/env python3
"""One animated sequence of the redone fight on the real arena render (a Python stand-in for the Unity drawing: eel slicing, faint telegraphs, ring crackle; NOT Unity): the eel lurks, a head slam
(telegraph fills, head rises, crashes, draws back), a serpentine run, a tail slam, then the eel pinned at the north-west pole. A caption says what is happening. -> maps/renders/eel/fight_sequence.gif"""
import os, sys, math, json
import numpy as np
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__)); import eel_body_preview as B
sys.path.insert(0, os.path.dirname(__file__))
ROOT = B.ROOT; ox, oy = B.ox, B.oy; CW, CH = 21, 13
def sm(a, b, x): x = min(1, max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x)
def lerp(a, b, t): return (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
home = [-6.5, 6.5]; player = [4.5, 7.5]      # it rests in the water BESIDE the deck (west; east for the tail slam from the east)
pin = Image.open(os.path.join(B.FX, "boss_eel_pinned.png")).convert("RGBA")
def bez(p0, p1, p2, p3, u):
    v = 1 - u; return tuple(v**3 * p0[i] + 3 * v * v * u * p1[i] + 3 * v * u * u * p2[i] + u**3 * p3[i] for i in (0, 1))
def plen(l): return sum(math.dist(l[i], l[i - 1]) for i in range(1, len(l)))
T_NOW = [0.0]; HEADSLAM = [False]
def spine(head, hz, tail=None, tz=.25, arch=0.0, amp=0.3):
    t = T_NOW[0]; sg = 1 if home[0] > CW / 2 else -1; tail = tail or (home[0] + sg * 12 + 2 * math.sin(t * .9), home[1] - 1); A = (home[0] + sg * 3, home[1] + .3)
    d = (A[0] - head[0], A[1] - head[1]); L = max(.5, math.hypot(*d)); perp = (-d[1] / L, d[0] / L); bend = .16 * L * math.sin(t * 1.7 + .8) + (.08 * L if HEADSLAM[0] else 0)
    c1 = (head[0] + d[0] * .33 + perp[0] * bend, head[1] + d[1] * .33 + perp[1] * bend); c2 = (A[0] - d[0] * .3 - perp[0] * bend * .6, A[1] - d[1] * .3 - perp[1] * bend * .6)
    neck = [bez(head, c1, c2, A, i / 18) for i in range(19)]; nz = [hz + (.25 - hz) * (lambda x: x * x * (3 - 2 * x))(min(1, i / 18 * 1.3)) for i in range(19)]
    ex = (A[0] + sg * 1.6, A[1] + .9); td = (tail[0] - ex[0], tail[1] - ex[1]); TL = max(.5, math.hypot(*td)); tp = (-td[1] / TL, td[0] / TL)
    t1 = (ex[0] + td[0] * .33 + tp[0] * .12 * TL * math.sin(t * 1.4), ex[1] + td[1] * .33 + tp[1] * .12 * TL * math.sin(t * 1.4)); t2 = (tail[0] - td[0] * .3 - tp[0] * .12 * TL * math.sin(t * 1.4 + 1), tail[1] - td[1] * .3 - tp[1] * .12 * TL * math.sin(t * 1.4 + 1))
    tailp = [bez(ex, t1, t2, tail, i / 14) for i in range(15)]; tzs = [.25 + (tz - .25) * (lambda x: x * x * (3 - 2 * x))(min(1, max(0, (i / 14 - .2) * 1.25))) for i in range(15)]
    rest = max(0, 35 - plen(neck) - plen(tailp)); key = []
    for i, q in enumerate(neck):
        u = i / 18; r = amp * math.sin(u * 11 - t * 4.2) * (lambda x: x * x * (3 - 2 * x))(min(1, u * 2)); key.append(B.P(q[0] - d[1] / L * r, q[1] + d[0] / L * r, nz[i]))
    th = 0; acc = 0; last = A; g = 0
    while acc < rest and g < 400:
        g += 1; th += .28; r = max(.5, 2.1 - .1 * th); q = (A[0] + sg * math.cos(th + 3.14) * r, A[1] + math.sin(th + 3.14) * .55 * r); acc += math.dist(q, last); last = q; key.append(B.P(q[0], q[1], .2))
    for i, q in enumerate(tailp):
        u = i / 14; r = amp * math.sin(u * 9 - t * 4.2) * (lambda x: x * x * (3 - 2 * x))(min(1, u * 2)); key.append(B.P(q[0] + tp[0] * r, q[1] + tp[1] * r, tzs[i]))
    return key
def tele_disc(im, c, r, k):
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov); cx, cy = B.P(*c)[0], B.P(*c)[1]
    d.ellipse([cx - r * 32, cy - r * 32, cx + r * 32, cy + r * 32], fill=(255, 64, 51, int(255 * .045)))
    rr = r * k; d.ellipse([cx - rr * 32, cy - rr * 32, cx + rr * 32, cy + rr * 32], fill=(255, 64, 51, int(255 * (.05 + .11 * k)))); im.alpha_composite(ov)
def tele_band(im, c, ph, k):
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov); up = []; dn = []
    for i in range(-6, CW * 2 + 6):
        x = i / 2; y = c + 3.2 * math.sin(2 * math.pi * (x + 2) / 12 + ph); up.append(tuple(B.P(x, y - 1.2))); dn.append(tuple(B.P(x, y + 1.2)))
    d.polygon(up + dn[::-1], fill=(255, 64, 51, int(255 * (.05 + .07 * k)))); im.alpha_composite(ov)
def tele_strip(im, row, k):
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov); L, hw = 6, .9
    d.rectangle([tuple(B.P(CW - L, row - hw)), tuple(B.P(CW, row + hw))], fill=(255, 64, 51, int(255 * .045))); d.rectangle([tuple(B.P(CW - L * k, row - hw)), tuple(B.P(CW, row + hw))], fill=(255, 64, 51, int(255 * (.05 + .11 * k)))); im.alpha_composite(ov)
def juv_marker(im, c): pass
def player_dot(im):
    d = ImageDraw.Draw(im); p = B.P(*player); d.ellipse([p[0] - 7, p[1] - 7, p[0] + 7, p[1] + 7], fill=(255, 190, 60, 255), outline=(0, 0, 0, 255))
frames = []; caps = []
def add(im, cap, n=1):
    im = im.copy(); player_dot(im); im = im.crop(((ox - 14) * 32, (oy - 9) * 32, (ox + 26) * 32, (oy + 15) * 32)).convert("RGB"); d = ImageDraw.Draw(im)
    d.rectangle([0, 0, im.width, 30], fill=(0, 0, 0)); d.text((10, 10), cap, fill=(255, 255, 255)); frames.extend([im] * n)
FPS = 20
def scene(): return B.base.copy()
def tick(t, hs=False): T_NOW[0] = t; HEADSLAM[0] = hs
# 1 lurking, 2 s
for i in range(2 * FPS):
    im = scene(); t = i / FPS; tick(t); B.eel(im, spine((home[0] + .8 * math.sin(t * 1.3), home[1] + .9 * math.sin(t * 2.1)), .5)); add(im, "1  The eel lurks in the pit north of the deck")
# 2 head slam at the player's position: 0.95 s telegraph, slam, hold, back
SPOTS = [(3.5,3),(7,3),(10.5,3),(14,3),(17.5,3),(3.5,6.5),(7,6.5),(14,6.5),(17.5,6.5),(3.5,10),(7,10),(10.5,10),(14,10),(17.5,10),(10.5,4.8),(10.5,8.3),(1.2,6.5),(19.8,6.5),(1.2,10.5),(19.8,10.5),(1.2,2.5),(19.8,2.5)]
tgt = min(SPOTS, key=lambda q: (q[0]-player[0])**2 + (q[1]-player[1])**2)      # option 2: the slam lands on the nearest FIXED spot
for i in range(int(.95 * FPS)):
    tick(2 + i / FPS, True); k = (i + 1) / (.95 * FPS); im = scene(); tele_disc(im, tgt, 1.8, k); h = lerp(tuple(home), tgt, sm(0, .8, k)); hz = (.5 + 2.5 * sm(0, .6, k)) * (1 - sm(.86, 1, k)) + .15 * sm(.86, 1, k)
    B.eel(im, spine(h, hz, arch=.6)); add(im, f"2  HEAD SLAM: a faint circle fills in on the ground ({int(k * 100)} %); the head rises over it and crashes down")
for i in range(int(.9 * FPS)):
    tick(3 + i / FPS, True); t = i / FPS; back = sm(.45, .9, t); im = scene(); B.eel(im, spine(lerp(tgt, tuple(home), back), .15 + .35 * back)); add(im, "2  ...it stays down a moment, then draws back (a player standing in the circle is hit)")
# 3 serpentine: 1.5 s telegraph, then the run at 10 tiles/s
c, ph = 6.5, math.pi
for i in range(int(1.5 * FPS)):
    tick(4 + i / FPS); k = (i + 1) / (1.5 * FPS); im = scene(); tele_band(im, c, ph, k); B.eel(im, spine((home[0] + .8 * math.sin(i / 6), home[1] + .5), .5)); add(im, "3  SERPENTINE: a faint band shows across the deck, the player must get out of it")
y = lambda x: c + 3.2 * math.sin(2 * math.pi * (x + 2) / 12 + ph)
for i in range(int(2.4 * FPS)):
    hx = -3 + 10 * (i / FPS); im = scene(); B.eel(im, [B.P(hx - j * .9, y(max(hx - j * .9, -3)), .5) for j in range(40)]); add(im, "3  ...then the head runs the band west to east, the body following (only the head bites)")
# 4 tail slam from the east: it rests on the east side for this one
home[0] = CW + 6.5
for i in range(int(1.2 * FPS)):
    tick(8 + i / FPS); k = (i + 1) / (1.2 * FPS); im = scene(); tele_strip(im, 4.5, k); tip = lerp((home[0] + 12, home[1] - 1), (CW - 6 * .85, 4.5), sm(0, .8, k)); tz = (.25 + 3 * sm(0, .6, k)) * (1 - sm(.86, 1, k)) + .15 * sm(.86, 1, k)
    B.eel(im, spine((home[0] + .8 * math.sin(i / 6), home[1] + .5), .5, tail=tip, tz=tz)); add(im, "4  TAIL SLAM: a faint strip fills in; the TAIL rears and crashes on it")
for i in range(int(.9 * FPS)):
    tick(9 + i / FPS); t = i / FPS; back = sm(.45, .9, t); im = scene(); B.eel(im, spine((home[0], home[1] + .5), .5, tail=lerp((CW - 6 * .85, 4.5), (home[0] + 12, home[1] - 1), back), tz=.15 + .1 * back)); add(im, "4  ...and a small electric eel is flung onto the deck from the water (see juvenile.gif)")
home[0] = -6.5
# 5 pinned at the NW pole: the head against the pole, the body arching back to the pit, shocked (flicker)
for i in range(2 * FPS):
    t = 10 + i / FPS; tick(t); im = scene(); pole = (2, 2); hd = (pole[0] + .5 + 1.4 + .07 * math.sin(t * 60), pole[1] + .9 + .05 * math.cos(t * 53))
    sp = B.resample(spine(hd, .25, amp=.5)) if False else None
    key = spine(hd, .25, amp=.5); B.eel(im, key); add(im, "5  PINNED: parry a head slam beside a pole and the head is slammed into it; shocked for 5 s, takes double damage")
small = [f.resize((800, 480), Image.NEAREST).convert("P", palette=Image.ADAPTIVE, colors=256) for f in frames[::2]]
small[0].save(os.path.join(ROOT, "maps/renders/eel/fight_sequence.gif"), save_all=True, append_images=small[1:], duration=int(1000 / FPS * 2), loop=0, optimize=True); print(len(frames), frames[0].size)
