#!/usr/bin/env python3
"""The Pallid Elder (formerly "Mother Hollow v2"; Yan chose candidate 3 and renamed him, 2026-12-03): cut the picture into rig parts.
Every opaque pixel of `cand3_seed31.png` goes to exactly ONE part (a partition), so the assembled parts equal the original pixel for pixel (checked). A leg is cut along its bones (each pixel goes to the nearest bone
segment: thigh / shin / metatarsal / paw, the cuts fall on the joints); near legs are the light ones and far legs the dark ones of the same zone; the outline pixels go to the nearest part. The neck, head, lower jaw and tail are polygons.
Outputs (ArtSource/pallid_elder/parts/): one PNG per part (cropped, transparent), parts.json (the pivot of every part in picture px, its parent, its draw order), a coloured map and an exploded view.
Run: python3 ArtSource/pallid_elder/make_parts.py"""
import json, math, os
from PIL import Image, ImageDraw
SRC = 'ArtSource/pallid_elder/concepts/cand3_seed31.png'; OUT = 'ArtSource/pallid_elder/parts'
os.makedirs(OUT, exist_ok=True)
im = Image.open(SRC).convert('RGBA'); W, H = im.size; px = im.load()
def lum(p): return 0.3 * p[0] + 0.59 * p[1] + 0.11 * p[2]
# ---- bones (absolute picture px): hip / shoulder, knee / elbow, hock / wrist, ankle, toe
LEGS = {
    'near_hind': dict(joints=[(55, 43), (46, 57), (34, 71), (34, 87), (44, 92)], zone=[(36, 38), (66, 36), (68, 60), (50, 66), (44, 78), (44, 98), (26, 98), (26, 66)], near=True),
    'far_hind':  dict(joints=[(70, 45), (68, 58), (62, 71), (67, 86), (78, 91)], zone=[(60, 40), (80, 40), (80, 64), (74, 80), (84, 96), (60, 96), (56, 70)], near=False),
    'near_fore': dict(joints=[(103, 46), (97, 60), (104, 76), (106, 86), (116, 92)], zone=[(90, 44), (112, 44), (110, 62), (112, 80), (122, 98), (96, 98), (88, 62)], near=True),
    'far_fore':  dict(joints=[(112, 46), (113, 62), (125, 78), (127, 86), (138, 91)], zone=[(106, 42), (122, 44), (126, 62), (134, 80), (146, 96), (118, 94), (106, 64)], near=False),
}
SEG = ['thigh', 'shin', 'metatarsal', 'paw']   # fore: upper arm, forearm, pastern, paw (same bones, same names)
def inpoly(p, poly):
    x, y = p; n = len(poly); c = False; j = n - 1
    for i in range(n):
        xi, yi = poly[i]; xj, yj = poly[j]
        if ((yi > y) != (yj > y)) and (x < (xj - xi) * (y - yi) / (yj - yi + 1e-9) + xi): c = not c
        j = i
    return c
def dist_seg(p, a, b):
    ax, ay = a; bx, by = b; dx, dy = bx - ax, by - ay; t = max(0, min(1, ((p[0] - ax) * dx + (p[1] - ay) * dy) / (dx * dx + dy * dy + 1e-9))); return math.hypot(p[0] - ax - t * dx, p[1] - ay - t * dy)
# ---- polygons for the rest
POLY = {
    'tail': [(35, 57), (35, 46), (40, 39), (46, 37), (49, 40), (47, 46), (43, 52), (41, 59)],
    'jaw':  [(131, 44), (153, 48), (154, 53), (151, 59), (150, 66), (139, 66), (138, 57), (133, 49)],
    'head': [(126, 24), (141, 27), (155, 40), (157, 52), (153, 53), (131, 44), (126, 46)],
    'neck': [(106, 22), (127, 24), (127, 47), (119, 49), (105, 44)],
}
label = {}
for y in range(H):
    for x in range(W):
        p = px[x, y]
        if p[3] == 0 or lum(p) < 28: continue         # outline pixels later
        q = (x + .5, y + .5); name = None
        for k in ('jaw', 'head', 'neck', 'tail'):
            if inpoly(q, POLY[k]): name = k; break
        if name is None:
            best = None
            inz = [ln for ln, L in LEGS.items() if inpoly(q, L['zone'])]
            near_in = [ln for ln in inz if LEGS[ln]['near']]; far_in = [ln for ln in inz if not LEGS[ln]['near']]
            if near_in and far_in: cand = near_in if lum(p) >= 118 else far_in      # where a near and a far leg overlap the light pixel is the near leg's, the dark one the far leg's
            else: cand = inz                                                           # a zone nothing else shares: every pixel of it (the dark grooves too) is that leg's
            for ln in cand:
                L = LEGS[ln]
                d, s = min((dist_seg(q, L['joints'][i], L['joints'][i + 1]), i) for i in range(4)); d = d
                if best is None or d < best[0]: best = (d, '%s_%s' % (ln, SEG[s]))
            name = best[1] if best else 'torso'
        label[(x, y)] = name
# outline (near black) pixels: the nearest labelled pixel within 3 px, else the torso
for y in range(H):
    for x in range(W):
        p = px[x, y]
        if p[3] == 0 or (x, y) in label: continue
        best = None
        for dy in range(-3, 4):
            for dx in range(-3, 4):
                l = label.get((x + dx, y + dy))
                if l is not None and px[x + dx, y + dy][3] and lum(px[x + dx, y + dy]) >= 28:
                    d = dx * dx + dy * dy
                    if best is None or d < best[0]: best = (d, l)
        label[(x, y)] = best[1] if best else 'torso'
def clean(label):
    for _ in range(2):
        for n in sorted(set(label.values())):
            pts = {k for k, l in label.items() if l == n}; comps = []
            while pts:
                seed = pts.pop(); comp = {seed}; stack = [seed]
                while stack:
                    x, y = stack.pop()
                    for dx in (-1, 0, 1):
                        for dy in (-1, 0, 1):
                            q = (x + dx, y + dy)
                            if q in pts: pts.discard(q); comp.add(q); stack.append(q)
                comps.append(comp)
            comps.sort(key=len, reverse=True)
            for comp in comps[1:]:
                votes = {}
                for (x, y) in comp:
                    for dx in (-1, 0, 1):
                        for dy in (-1, 0, 1):
                            l = label.get((x + dx, y + dy))
                            if l and l != n: votes[l] = votes.get(l, 0) + 1
                if votes:
                    to = max(votes, key=votes.get)
                    for k in comp: label[k] = to
clean(label)
names = sorted(set(label.values()))
# ---- parts
order = ['far_hind_thigh', 'far_hind_shin', 'far_hind_metatarsal', 'far_hind_paw', 'far_fore_thigh', 'far_fore_shin', 'far_fore_metatarsal', 'far_fore_paw', 'tail', 'torso', 'neck', 'head', 'jaw',
         'near_hind_thigh', 'near_hind_shin', 'near_hind_metatarsal', 'near_hind_paw', 'near_fore_thigh', 'near_fore_shin', 'near_fore_metatarsal', 'near_fore_paw']
assert set(order) == set(names), (set(names) ^ set(order))
PAD = 3
parent0 = {'torso': None, 'neck': 'torso', 'head': 'neck', 'jaw': 'head', 'tail': 'torso'}
for ln in LEGS:
    for i, sg in enumerate(SEG): parent0['%s_%s' % (ln, sg)] = 'torso' if i == 0 else '%s_%s' % (ln, SEG[i - 1])
pivot0 = {'torso': (88, 40), 'neck': (112, 40), 'head': (128, 38), 'jaw': (134, 46), 'tail': (44, 44)}
for ln, L in LEGS.items():
    for i, sg in enumerate(SEG): pivot0['%s_%s' % (ln, sg)] = L['joints'][i]
padded = {}
for n in order:
    pr = parent0[n]
    if pr is None: continue
    cx, cy = pivot0[n]
    for (x, y), l in list(label.items()):
        if l == pr and math.hypot(x + .5 - cx, y + .5 - cy) <= PAD: padded.setdefault(n, []).append((x, y))
# belly fill: where a thigh covers the body, a body-coloured pixel under it (the nearest torso pixel's colour), drawn at the very back: hidden at rest (the thighs cover it), it shows when a thigh swings away
torso_px = [(x, y) for (x, y), l in label.items() if l == 'torso' and lum(px[x, y]) >= 28]
fill = {}
for ln, L in LEGS.items():
    hx, hy = L['joints'][0]
    for (x, y), l in label.items():
        if l == '%s_thigh' % ln and math.hypot(x - hx, y - hy) <= 8:
            d, c = min(((x - a) ** 2 + (y - b) ** 2, (a, b)) for a, b in torso_px)
            if d <= 36: fill[(x, y)] = px[c]
if fill:
    fx0, fx1 = min(k[0] for k in fill), max(k[0] for k in fill); fy0, fy1 = min(k[1] for k in fill), max(k[1] for k in fill)
    fi = Image.new('RGBA', (fx1 - fx0 + 1, fy1 - fy0 + 1), (0, 0, 0, 0))
    for (x, y), c in fill.items(): fi.putpixel((x - fx0, y - fy0), c)
    fi.save(OUT + '/belly_fill.png'); belly = dict(file='belly_fill.png', origin=[fx0, fy0], size=[fi.width, fi.height], pixels=0, pad=len(fill), parent='torso', pivot=[88, 40], draw=-1)
# the mouth: a dark cavity and a few upper fangs on the jaw's own footprint, drawn between the head and the jaw, so they are hidden at rest (the jaw covers them) and show when the jaw opens. No teeth at rest: his face is "Toothless"-like (Yan).
jaw_px = {k for k, l in label.items() if l == 'jaw'}
mouth = {}
if jaw_px:
    top = {}
    for (x, y) in jaw_px: top[x] = min(top.get(x, 999), y)
    for (x, y) in jaw_px:
        d = y - top[x]; mouth[(x, y)] = (22, 10, 14, 255) if d >= 2 else (92, 34, 38, 255)          # the cavity, a lighter wet lip along its top
    for fx in (139, 142, 145, 148, 151):                                                           # upper fangs hanging from the lip into the cavity
        for dy, col in ((0, (222, 214, 186, 255)), (1, (222, 214, 186, 255)), (2, (196, 186, 160, 255)), (3, (150, 140, 118, 255))):
            k = (fx, top.get(fx, 999) + dy) if top.get(fx) is not None else None
            if k in mouth: mouth[k] = col
    mx0, mx1 = min(k[0] for k in mouth), max(k[0] for k in mouth); my0, my1 = min(k[1] for k in mouth), max(k[1] for k in mouth)
    mi = Image.new('RGBA', (mx1 - mx0 + 1, my1 - my0 + 1), (0, 0, 0, 0))
    for (x, y), c in mouth.items(): mi.putpixel((x - mx0, y - my0), c)
    mi.save(OUT + '/mouth.png'); mouth_info = dict(file='mouth.png', origin=[mx0, my0], size=[mi.width, mi.height], pixels=0, pad=len(mouth), parent='head', pivot=[128, 38], draw=0)
info = {}
for n in order:
    own = [(x, y) for (x, y), l in label.items() if l == n]; pts = own + padded.get(n, []); x0, x1 = min(p[0] for p in pts), max(p[0] for p in pts); y0, y1 = min(p[1] for p in pts), max(p[1] for p in pts)
    part = Image.new('RGBA', (x1 - x0 + 1, y1 - y0 + 1), (0, 0, 0, 0))
    for (x, y) in pts: part.putpixel((x - x0, y - y0), px[x, y])
    part.save('%s/%s.png' % (OUT, n)); info[n] = dict(file=n + '.png', origin=[x0, y0], size=[part.width, part.height], pixels=len(own), pad=len(padded.get(n, [])))
# pivots (joints) and parents
parent = {'torso': None, 'neck': 'torso', 'head': 'neck', 'jaw': 'head', 'tail': 'torso'}
pivot = {'torso': (88, 40), 'neck': (112, 40), 'head': (128, 38), 'jaw': (134, 46), 'tail': (44, 44)}
for ln, L in LEGS.items():
    j = L['joints']
    for i, s in enumerate(SEG): n = '%s_%s' % (ln, s); pivot[n] = j[i]; parent[n] = 'torso' if i == 0 else '%s_%s' % (ln, SEG[i - 1])
for n in order: info[n].update(parent=parent[n], pivot=[pivot[n][0], pivot[n][1]], draw=order.index(n))
info['belly_fill'] = belly; order = ['belly_fill'] + order
if mouth: info['mouth'] = mouth_info; order.insert(order.index('jaw'), 'mouth')
for i, n in enumerate(order): info[n]['draw'] = i
legs_out = {ln: [list(j) for j in L['joints']] for ln, L in LEGS.items()}
json.dump(dict(source=SRC, size=[W, H], parts=info, order=order, legs=legs_out, ground=93), open(OUT + '/parts.json', 'w'), indent=1)
# ---- check: composited in order equals the original; coloured map; exploded view
chk = Image.new('RGBA', (W, H), (0, 0, 0, 0))
for n in order:
    pi = Image.open('%s/%s.png' % (OUT, n)); chk.alpha_composite(pi, tuple(info[n]['origin']))
same = all(chk.getpixel((x, y)) == im.getpixel((x, y)) for y in range(H) for x in range(W) if im.getpixel((x, y))[3])
print('assembled == original:', same, '| parts:', len(order), '| pixels:', sum(v['pixels'] for v in info.values()))
import colorsys
cm = Image.new('RGBA', (W, H), (30, 28, 34, 255))
for (x, y), l in label.items():
    i = order.index(l); r, g, b = colorsys.hsv_to_rgb((i * 0.173) % 1, 0.55 + 0.4 * ((i // 6) % 2) * 0, 0.95 if i % 2 else 0.65); cm.putpixel((x, y), (int(r * 255), int(g * 255), int(b * 255), 255))
cm.crop((24, 8, 160, 100)).resize((136 * 8, 92 * 8), Image.NEAREST).convert('RGB').save(OUT + '/_map.png')
