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
home = (10.5, -6.5); mid = (7.5, -6.2); player = [4.5, 7.5]
pin = Image.open(os.path.join(B.FX, "boss_eel_pinned.png")).convert("RGBA")
def spine(head, hz, tail=None, tz=.25, arch=0.0):
    tail = tail or (home[0] - 12, home[1] - 1)
    cps = [head, lerp(head, mid, .5), mid, lerp(mid, tail, .5), tail]; zs = [hz, (hz + .3) / 2, .25, (.25 + tz) / 2, tz]; key = []
    for s in range(37):
        u = s / 36 * 4; a = min(3, int(u)); f = u - a; p = lerp(cps[a], cps[a + 1], f); z = zs[a] + (zs[a + 1] - zs[a]) * f
        key.append(B.P(p[0], p[1], z + math.sin(math.pi * s / 36) * arch))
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
# 1 lurking, 2 s
for i in range(2 * FPS):
    im = scene(); t = i / FPS; B.eel(im, spine((home[0] + 1.2 * math.sin(t * 1.3), home[1] + .6 + .3 * math.sin(t * 2.1)), .5)); add(im, "1  The eel lurks in the pit north of the deck")
# 2 head slam at the player's position: 0.95 s telegraph, slam, hold, back
tgt = tuple(player)
for i in range(int(.95 * FPS)):
    k = (i + 1) / (.95 * FPS); im = scene(); tele_disc(im, tgt, 1.8, k); h = lerp(home, tgt, sm(0, .8, k)); hz = (.5 + 2.5 * sm(0, .6, k)) * (1 - sm(.86, 1, k)) + .15 * sm(.86, 1, k)
    B.eel(im, spine(h, hz, arch=.6)); add(im, f"2  HEAD SLAM: a faint circle fills in on the ground ({int(k * 100)} %); the head rises over it and crashes down")
for i in range(int(.9 * FPS)):
    t = i / FPS; back = sm(.45, .9, t); im = scene(); B.eel(im, spine(lerp(tgt, home, back), .15 + .35 * back)); add(im, "2  ...it stays down a moment, then draws back (a player standing in the circle is hit)")
# 3 serpentine: 1.5 s telegraph, then the run at 10 tiles/s
c, ph = 6.5, math.pi
for i in range(int(1.5 * FPS)):
    k = (i + 1) / (1.5 * FPS); im = scene(); tele_band(im, c, ph, k); B.eel(im, spine((home[0] + math.sin(i / 6), home[1] + .6), .5)); add(im, "3  SERPENTINE: a faint band shows across the deck, the player must get out of it")
y = lambda x: c + 3.2 * math.sin(2 * math.pi * (x + 2) / 12 + ph)
for i in range(int(2.4 * FPS)):
    hx = -3 + 10 * (i / FPS); im = scene(); B.eel(im, [B.P(hx - j * .9, y(max(hx - j * .9, -3)), .5) for j in range(40)]); add(im, "3  ...then the head runs the band west to east, the body following (only the head bites)")
# 4 tail slam from the east
for i in range(int(1.2 * FPS)):
    k = (i + 1) / (1.2 * FPS); im = scene(); tele_strip(im, 4.5, k); tip = lerp((home[0] - 12, home[1] - 1), (CW - 6 * .85, 4.5), sm(0, .8, k)); tz = (.25 + 3 * sm(0, .6, k)) * (1 - sm(.86, 1, k)) + .15 * sm(.86, 1, k)
    B.eel(im, spine((home[0] + math.sin(i / 6), home[1] + .6), .5, tail=tip, tz=tz)); add(im, "4  TAIL SLAM: a faint strip fills in; the TAIL rears and crashes on it")
for i in range(int(.9 * FPS)):
    t = i / FPS; back = sm(.45, .9, t); im = scene(); B.eel(im, spine((home[0], home[1] + .6), .5, tail=lerp((CW - 6 * .85, 4.5), (home[0] - 12, home[1] - 1), back), tz=.15 + .1 * back)); add(im, "4  ...and a small electric eel is flung onto the deck from the water (see juvenile.gif)")
# 5 pinned at the NW pole, shield grounded
for i in range(2 * FPS):
    im = scene(); pole = (2, 2); ax, ay = (ox + pole[0] + .5 + 273.4 / 32) * 32, (oy + pole[1] + .5 + 73.9 / 32) * 32; fr = pin.crop(((i * 15 // FPS % 10) * 620, 0, (i * 15 // FPS % 10 + 1) * 620, 340))
    im.alpha_composite(fr, (int(ax - 450), int(ay - 235))); add(im, "5  PINNED: parry a head slam beside a pole and the head is slammed into it; shocked for 5 s, takes double damage")
small = [f.resize((800, 480), Image.NEAREST).convert("P", palette=Image.ADAPTIVE, colors=96) for f in frames[::2]]
small[0].save(os.path.join(ROOT, "maps/renders/eel/fight_sequence.gif"), save_all=True, append_images=small[1:], duration=int(1000 / FPS * 2), loop=0, optimize=True); print(len(frames), frames[0].size)
