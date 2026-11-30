#!/usr/bin/env python3
"""The juvenile eel's two clips, bent from the generated still (settle_pl/raw_juvenile_eel.png; 0 credits). Yan, 2026-11-30: the little eels fly out of the water, land, and flail.
  juv_fly    4 frames, loop: a fast shallow ripple down the eel while it is in the air (the game rotates it along the arc), a few trailing blue sparks
  juv_flail  10 frames, loop: thrashing on the deck: a travelling wave plus a flip, the head whipping side to side, sparks jumping off it
Row-shift only (each pixel row slides sideways, nothing is resampled). Strips: Assets/Resources/Sprites/Fx/juv_fly.png / juv_flail.png (48 px frames side by side; pivot = the middle of the frame).
  python3 ArtSource/bosses/juvenile_anim.py   -> strips + maps/renders/eel/juvenile.gif"""
import os, math, random
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
src = Image.open(os.path.join(ROOT, "ArtSource/world/settle_pl/raw_juvenile_eel.png")).convert("RGBA"); N = 48
box = src.getbbox(); sp = np.array(src.crop(box)); h, w = sp.shape[:2]
SPARK = [(150, 220, 255, 255), (235, 250, 255, 255), (90, 170, 255, 255)]
def render(shift_amp, phase, flip, sparks, rng, vsquash=0):
    out = np.zeros((N, N, 4), np.uint8); oy = (N - h) // 2
    for y in range(h):
        dx = int(round(shift_amp * math.sin(2 * math.pi * (y / h * 1.3 - phase)) * (0.4 + 0.6 * (1 - y / h))))      # the tail end whips more than the head
        row = sp[y][::-1] if flip else sp[y]
        for x in range(w):
            if row[x][3] == 0: continue
            tx = (N - w) // 2 + x + dx; ty = oy + y - (vsquash if y > h // 2 else 0)
            if 0 <= tx < N and 0 <= ty < N: out[ty, tx] = row[x]
    for _ in range(sparks):
        x, y = rng.randrange(8, N - 8), rng.randrange(6, N - 6); out[y, x] = SPARK[rng.randrange(3)]
        if rng.random() < .5 and x + 1 < N: out[y, x + 1] = SPARK[1]
    return out
def rot(a, deg):
    im = Image.fromarray(a, "RGBA").rotate(deg, resample=Image.NEAREST, center=(N // 2, N // 2)); return np.array(im)
def strip(frames): return Image.fromarray(np.concatenate(frames, axis=1), "RGBA")
rng = random.Random(7)
fly = [render(2.4, i / 4, False, 3, rng) for i in range(4)]
ANG = [-35, 22, -12, 38, -28, 14, -40, 26, -18, 32]       # the whole eel whips side to side
flail = [rot(render(8.0 if i % 2 == 0 else 5.0, i / 10 * 1.5, i % 3 == 1, 2 + i % 3, rng, vsquash=i % 2), ANG[i]) for i in range(10)]
fx = os.path.join(ROOT, "Assets/Resources/Sprites/Fx"); strip(fly).save(os.path.join(fx, "juv_fly.png")); strip(flail).save(os.path.join(fx, "juv_flail.png"))
frames = []
for f in flail * 2 + fly * 3:
    bg = Image.new("RGBA", (N, N), (60, 64, 66, 255)); bg.alpha_composite(Image.fromarray(f, "RGBA")); frames.append(bg.resize((N * 5, N * 5), Image.NEAREST).convert("RGB"))
os.makedirs(os.path.join(ROOT, "maps/renders/eel"), exist_ok=True)
frames[0].save(os.path.join(ROOT, "maps/renders/eel/juvenile.gif"), save_all=True, append_images=frames[1:], duration=70, loop=0); print("ok", len(fly), len(flail))
