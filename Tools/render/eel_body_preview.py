#!/usr/bin/env python3
"""Preview of the eel's body view (port of CombatFxView.EelBody.cs's slicing: Yan's baked straight strip cut into 6 px slices laid along a spine) over the real map render, plus the pinned clip with its
head on a pole. A Python stand-in for the Unity view, so smoothing/sorting differ a little. python3 Tools/render/eel_body_preview.py -> maps/renders/eel/eel_body_preview.png"""
import os, math, json
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FX = os.path.join(ROOT, "Assets/Resources/Sprites/Fx")
base = Image.open(os.path.join(ROOT, "Tools/render/_render/sub_station_depths_3.png")).convert("RGBA"); base = base.resize((base.width * 2, base.height * 2), Image.NEAREST)   # 32 px a tile
rows = [l.rstrip("\n") for l in open(os.path.join(ROOT, "ArtSource/plans/depths_v2_3.txt"), encoding="utf-8")]
poles = [(x, y) for y, r in enumerate(rows) for x, c in enumerate(r) if c == "Ξ"]; ox, oy = min(p[0] for p in poles) - 2, min(p[1] for p in poles) - 2
body = Image.open(os.path.join(FX, "boss_eel_body_s0.png")).convert("RGBA"); head = Image.open(os.path.join(FX, "boss_eel_head_s0.png")).convert("RGBA"); N = 140
def P(cx, cy, z=0): return np.array([(ox + cx) * 32.0, (oy + cy) * 32.0 - z * 32.0])
def resample(key):
    key = [np.array(k) for k in key]; cum = [0.0]
    for i in range(1, len(key)): cum.append(cum[-1] + np.linalg.norm(key[i] - key[i - 1]))
    out = []; k = 0
    for i in range(N):
        s = cum[-1] * i / (N - 1)
        while k < len(key) - 2 and cum[k + 1] < s: k += 1
        seg = max(1e-4, cum[k + 1] - cum[k]); out.append(key[k] + (key[k + 1] - key[k]) * min(1, max(0, (s - cum[k]) / seg)))
    sp = np.array(out)
    for _ in range(4):
        t = sp.copy(); t[1:-1] = sp[1:-1] * .5 + (sp[:-2] + sp[2:]) * .25; sp = t
    return sp
def draw(im, sp):
    for i in range(N - 2, -1, -1):
        i0, i1 = max(0, i - 2), min(N - 1, i + 2); ang = math.degrees(math.atan2(sp[i1][1] - sp[i0][1], sp[i1][0] - sp[i0][0])); left = sp[min(N - 1, i + 1)][0] < sp[max(0, i - 1)][0]
        seg = np.linalg.norm(sp[i + 1] - sp[i])
        for kq in range(2):
            q = i * 2 + kq; x0 = min(max(q * 4 - 1, 0), 1120 - 6); sl = body.crop((x0, 0, x0 + 6, 80))
            if left: sl = sl.transpose(Image.FLIP_LEFT_RIGHT)
            w = int(max(6, min(36, seg / 2 * 1.5 / (6 / 32) * 6 / 6 * (6 / 6)))) if False else int(min(36, max(6, round(seg / 2 * 1.5 * 32 / 6 * 6 / 1))))
            sl = sl.resize((max(1, int(round(6 * min(6, max(1, seg / 2 * 1.5 / (6 / 32)) )))), 80), Image.NEAREST)
            rot = ang + 180 if left else ang; sl = sl.rotate(-rot, expand=True, resample=Image.NEAREST); pos = sp[i] + (sp[i + 1] - sp[i]) * (kq / 2)
            im.alpha_composite(sl, (int(pos[0] - sl.width / 2), int(pos[1] - sl.height / 2)))
def head_at(im, sp, flip):
    h = head.transpose(Image.FLIP_LEFT_RIGHT) if flip else head; ax = (117 - 116) if flip else 116
    im.alpha_composite(h, (int(sp[0][0] - ax), int(sp[0][1] - 52)))
def eel(im, key):
    sp = resample(key); draw(im, sp); head_at(im, sp, not (sp[6][0] >= sp[0][0]))
if __name__ == "__main__":
    imA = base.copy()
    # lurking in the pit
    key = [P(10.5 - 1.2, -6.2, .5), P(8, -6.6, .3), P(7.5, -6.2, .25), P(2, -6.6, .25), P(-4, -7.5, .25)]; eel(imA, key)
    # a head slam: the head over the target, rising, with the body arching back to the pit
    tgt = (6.5, 6.5); key = [P(*tgt, 2.6), P(8, 0, 2.0), P(9.5, -4, 1.0), P(8, -6.2, .3), P(2, -6.6, .25), P(-4, -7.5, .25)]; eel(imA, key)
    # a serpentine run: the head at x = 12 on the sine, the body behind it
    c, ph = 6.5, math.pi; y = lambda x: c + 3.2 * math.sin(2 * math.pi * (x + 2) / 12 + ph); hx = 13; key = [P(hx - i * .9, y(max(hx - i * .9, -3)), .5) for i in range(40)]; eel(imA, key)
    # pinned at the NW pole: the clip, head on the pole
    cl = json.load(open(os.path.join(FX, "boss_eel_anims.json")))["pinned"]; strip = Image.open(os.path.join(FX, "boss_eel_pinned.png")).convert("RGBA"); fr = strip.crop((2 * 620, 0, 3 * 620, 340))
    pole = (2, 2); ax, ay = (ox + pole[0] + .5 + 273.4 / 32) * 32, (oy + pole[1] + .5 + 73.9 / 32) * 32; imA.alpha_composite(fr, (int(ax - 450), int(ay - 235)))
    box = ((ox - 14) * 32, (oy - 9) * 32, (ox + 26) * 32, (oy + 15) * 32); out = imA.crop(box).convert("RGB"); out.save(os.path.join(ROOT, "maps/renders/eel/eel_body_preview.png")); print(out.size)
