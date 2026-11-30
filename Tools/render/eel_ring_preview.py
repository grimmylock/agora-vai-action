#!/usr/bin/env python3
"""Preview of the eel deck's electrified ring: the REAL map render (map renderer, not Unity) with a faithful Python port of CombatFxView.Ring.cs's DrawRing drawn over it
(same tile set from EelArena.BuildGrid, same arcs re-rolled 18x a second, same glow). The port is a stand-in for the Unity view, so colours/blending are approximate.
  python3 Tools/render/eel_ring_preview.py   -> maps/renders/eel/ring_preview.gif + arena_overview.png"""
import os, math, random
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
base = Image.open(os.path.join(ROOT, "Tools/render/_render/sub_station_depths_3.png")).convert("RGB")
rows = [l.rstrip("\n") for l in open(os.path.join(ROOT, "ArtSource/plans/depths_v2_3.txt"), encoding="utf-8")]
T = base.size[0] // len(rows[0]); S = 3                          # px per tile in the render, preview scale
poles = [(x, y) for y, r in enumerate(rows) for x, c in enumerate(r) if c == "Ξ"]
ox, oy = min(p[0] for p in poles) - 2, min(p[1] for p in poles) - 2; CW, CH = 21, 13
def cat(x, y): return 0 <= y < len(rows) and 0 <= x < len(rows[y]) and rows[y][x] == "="
grid = set(); q = []
for y in range(oy - 2, oy + CH + 2):
    for x in range(ox - 2, ox + CW + 2):
        if ox <= x < ox + CW and oy <= y < oy + CH: continue
        if cat(x, y): grid.add((x, y)); q.append((x, y))
while q:
    x, y = q.pop()
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        n = (x + dx, y + dy)
        if cat(*n) and n not in grid: grid.add(n); q.append(n)
def h(x, y, k):
    v = (x * 73856093) ^ (y * 19349663) ^ (k * 83492791) & 0xFFFFFFFF; v &= 0xFFFFFFFF; v ^= v >> 13; v = (v * 0x5bd1e995) & 0xFFFFFFFF; v ^= v >> 15; return v
def r01(v, salt): u = (v * 2654435761 + salt * 40503) & 0xFFFFFFFF; u ^= u >> 16; return (u & 0xFFFF) / 65535
def frame(roll, t, player, pinned):
    im = base.resize((base.size[0] * S, base.size[1] * S), Image.NEAREST).convert("RGBA"); ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov)
    px, py = player; tp = T * S
    def P(x, y): return (x * tp, y * tp)
    for (tx, ty) in grid:
        hot = abs(tx + .5 - px) < .9 and abs(ty + .5 - py) < .9
        breath = .5 + .5 * math.sin(t * 5 + tx * .7 + ty * 1.3); fl = r01(h(tx, ty, roll), 1)
        a = int(255 * ((.20 if hot else .07) + .05 * breath + .05 * fl)); d.rectangle([P(tx, ty), P(tx + 1, ty + 1)], fill=(115, 204, 255, a))
    for (tx, ty) in grid:
        hot = abs(tx + .5 - px) < .9 and abs(ty + .5 - py) < .9; hv = h(tx, ty, roll)
        if r01(hv, 2) > (.95 if hot else .30): continue
        for k in range(2 if hot else 1):
            x, y = tx + r01(hv, 10 + k), ty + r01(hv, 20 + k); ang = r01(hv, 30 + k) * math.tau; segs = 3 + int(r01(hv, 40 + k) * 3)
            for s in range(segs):
                ang += (r01(hv, 50 + k * 7 + s) - .5) * 2.2; ln = .18 + .30 * r01(hv, 70 + k * 7 + s); nx, ny = x + math.cos(ang) * ln, y + math.sin(ang) * ln
                d.line([P(x, y), P(nx, ny)], fill=(102, 190, 255, int(255 * (.45 if hot else .28))), width=S * 2 + 1); d.line([P(x, y), P(nx, ny)], fill=(238, 250, 255, 242), width=max(1, S - 1)); x, y = nx, ny
    if pinned is not None:
        pxx, pyy = ox + poles_core[pinned][0] + .5, oy + poles_core[pinned][1] + .5; hv = h(poles_core[pinned][0], poles_core[pinned][1], roll)
        for k in range(5):
            ang = r01(hv, 90 + k) * math.tau; r1 = .4 + .5 * r01(hv, 100 + k); r2 = r1 + .5 + .6 * r01(hv, 110 + k)
            a0 = (pxx + math.cos(ang) * r1, pyy + math.sin(ang) * r1 * .6 - .5 * r01(hv, 120 + k)); am = (a0[0] + math.cos(ang + .5) * .3, a0[1] + math.sin(ang + .5) * .3); a1 = (pxx + math.cos(ang) * r2, pyy + math.sin(ang) * r2 * .6 - .4 - .5 * r01(hv, 130 + k))
            for u, v in ((a0, am), (am, a1)): d.line([P(*u), P(*v)], fill=(102, 190, 255, 128), width=S * 3); d.line([P(*u), P(*v)], fill=(255, 255, 255, 255), width=S)
    px_, py_ = P(px, py); d.ellipse([px_ - 5, py_ - 5, px_ + 5, py_ + 5], fill=(255, 190, 60, 255), outline=(0, 0, 0, 255))      # the player marker
    return Image.alpha_composite(im, ov).convert("RGB")
poles_core = [(2, 2), (18, 2), (2, 10), (18, 10)]
frames = []; route = [(ox - 1.2, oy + 6), (ox - 1.2, oy + 6)]
for i in range(36):
    roll = 100 + i // 1; t = i / 18; px = ox - 1.0 if i < 24 else ox + 3; py = oy + 6 if i < 24 else oy + 3
    frames.append(frame(roll, t, (px, py), 0 if i >= 24 else None))
out = os.path.join(ROOT, "maps/renders/eel"); frames[0].save(os.path.join(out, "ring_preview.gif"), save_all=True, append_images=frames[1:], duration=55, loop=0)
# a still: crop to the arena, annotate
im = frames[8]; tp = T * S; box = ((ox - 4) * tp, (oy - 14) * tp, (ox + CW + 4) * tp, (oy + CH + 3) * tp); im = im.crop(box); dr = ImageDraw.Draw(im)
im.save(os.path.join(out, "ring_still.png")); print("grid tiles", len(grid), "origin", ox, oy, "frames", len(frames))

# ---- second still: the telegraphs, the shield and a juvenile in flight (port of CombatFxView.EelDeck.cs; the Unity view is the real thing)
import math
fx = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/juv_flail.png")).convert("RGBA"); fly = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/juv_fly.png")).convert("RGBA")
im = base.resize((base.size[0] * S, base.size[1] * S), Image.NEAREST).convert("RGBA"); ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov); tp = T * S
def Pt(cx, cy): return ((ox + cx) * tp, (oy + cy) * tp)
# head slam circle (filling 60 %), tail strip from the east (40 %), serpentine band
r = 1.8; cx, cy = 5.5, 8.5; k = .6; (px_, py_) = Pt(cx, cy)
d.ellipse([px_ - r * tp, py_ - r * tp, px_ + r * tp, py_ + r * tp], fill=(255, 64, 51, 30), outline=(255, 140, 115, 200), width=3); rr = r * k; d.ellipse([px_ - rr * tp, py_ - rr * tp, px_ + rr * tp, py_ + rr * tp], fill=(255, 64, 51, 80))
L, hw = 6, .9; cyy = 4.5; x0 = CW - L * .4; d.rectangle([Pt(CW - L, cyy - hw), Pt(CW, cyy + hw)], fill=(255, 64, 51, 28), outline=(255, 140, 115, 140)); d.rectangle([Pt(x0, cyy - hw), Pt(CW, cyy + hw)], fill=(255, 64, 51, 85))
pts_u = []; pts_d = []
for i in range(-6, CW * 2 + 6):
    x = i / 2; y = 6.5 + 3.2 * math.sin(2 * math.pi * (x + 2) / 12.0 + math.pi); pts_u.append(Pt(x, y - 1.2)); pts_d.append(Pt(x, y + 1.2))
d.polygon(pts_u + pts_d[::-1], fill=(255, 64, 51, 40)); d.line(pts_u, fill=(255, 140, 115, 190), width=2); d.line(pts_d, fill=(255, 140, 115, 190), width=2)
for pole in poles_core: d.ellipse([Pt(pole[0] + .5 - .8, pole[1] + .5 - .8)[0], Pt(pole[0] + .5 - .8, pole[1] + .5 - .8)[1], Pt(pole[0] + .5 + .8, pole[1] + .5 + .8)[0], Pt(pole[0] + .5 + .8, pole[1] + .5 + .8)[1]], fill=(115, 204, 255, 60))
for (a, b) in ((-1, -1), (CW + 1, CH + 1)): pass
d.rectangle([Pt(-1, -1), Pt(CW + 1, CH + 1)], outline=(150, 210, 255, 160), width=3)                    # the shield's rim
im = Image.alpha_composite(im, ov)
def put(frame, cxy, scale=3, rot=0):          # a juvenile frame (48 px) at the deck point, 1 px of the sheet = 1 world px at the render's scale
    f = frame.resize((48 * S * T // 32 * 1, 48 * S * T // 32 * 1), Image.NEAREST).rotate(rot, expand=True, resample=Image.NEAREST); p = Pt(*cxy); im.alpha_composite(f, (int(p[0] - f.width / 2), int(p[1] - f.height / 2)))
put(fly.crop((0, 0, 48, 48)), (11, 2.6), rot=-20); put(flail.crop((48 * 3, 0, 48 * 4, 48)) if (flail := fx) else None, (14.5, 10.5)) if False else None
put(fx.crop((48 * 2, 0, 48 * 3, 48)), (14.5, 10.5)); put(fx.crop((48 * 6, 0, 48 * 7, 48)), (7.5, 2.5))
ds = ImageDraw.Draw(im); pp = Pt(17.5, 4.5); ds.ellipse([pp[0] - 14, pp[1] - 14, pp[0] + 14, pp[1] + 14], fill=(255, 190, 60, 255), outline=(0, 0, 0, 255))
box = ((ox - 4) * tp, (oy - 6) * tp, (ox + CW + 4) * tp, (oy + CH + 3) * tp); im.crop(box).convert("RGB").save(os.path.join(ROOT, "maps/renders/eel/telegraph_preview.png")); print("telegraph preview")
