#!/usr/bin/env python3
"""The deck's power poles as LIGHTNING RODS (Yan, 2026-11-30: 'more like a lightning rod, something long and slim and maybe pointy'; the Pixel Lab capacitor bank is replaced). Hand-drawn, 0 credits.
References (BUILDING_REFERENCES.md, 'Lightning rods'): a Franklin air terminal = a slim pointed metal rod (brass/copper tip) on a stand, a glass/ceramic insulator section, a thick down-conductor
cable to a ground plate/rod; substations add ribbed porcelain insulators. Writes settle_pl/raw_pole.png (the registry maps look 'pole' to it). Then: delete Tools/render/_render/world_atlas.raw,
Tools/render/render.sh sub_station_depths_3  (and pack.py -> world_atlas.bytes only after Yan approves)."""
import os
import numpy as np
from PIL import Image
W, H = 22, 128; D = 40            # D: the extra mast below the insulator (a tall rod: about 4 tiles in the game)
A = np.zeros((H, W, 4), np.uint8)
def px(x, y, c):
    if 0 <= x < W and 0 <= y < H: A[y, x] = (*c, 255)
def rect(x0, y0, x1, y1, c):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): px(x, y, c)
ST = [(44, 48, 55), (74, 80, 90), (110, 118, 128), (160, 168, 178)]       # steel: dark, shade, body, highlight
BR = [(120, 88, 40), (176, 140, 64), (222, 190, 104)]                      # brass
PC = [(128, 124, 114), (178, 174, 162), (214, 210, 198)]                   # porcelain
CU = [(52, 84, 68), (86, 126, 100), (130, 168, 132)]                       # aged copper cable
CN = [(70, 70, 66), (104, 104, 98), (140, 138, 128)]                       # concrete
cx = 10
# plinth: a square concrete foot with four bolts, then a steel collar
rect(1, 76 + D, 20, 85 + D, CN[1]); rect(1, 76 + D, 20, 77 + D, CN[2]); rect(1, 84 + D, 20, 85 + D, CN[0]); rect(1, 76 + D, 1, 85 + D, CN[2]); rect(20, 76 + D, 20, 85 + D, CN[0])
for bx, by in ((3, 78 + D), (17, 78 + D), (3, 83 + D), (17, 83 + D)): px(bx, by, ST[0]); px(bx + 1, by, ST[3])
rect(7, 71 + D, 13, 76 + D, ST[1]); rect(7, 71 + D, 8, 76 + D, ST[2]); rect(13, 71 + D, 13, 76 + D, ST[0]); rect(6, 70 + D, 14, 71 + D, ST[2])
# the down-conductor: a thick aged-copper cable from the collar down and out across the plinth to the east edge, then off (ground)
for i, (x, y) in enumerate([(13, 74), (14, 75), (15, 76), (15, 77), (16, 78), (17, 79), (18, 80), (19, 80), (20, 81), (21, 81)]):
    y += D; px(x, y, CU[1]); px(x, y + 1, CU[0]); px(x, y - 1, CU[2]) if i % 2 == 0 else None
# main mast: a slim tube, 4 px wide, lit from the left
def tube(y0, y1, w, x=cx):
    h = w // 2
    for y in range(y0, y1 + 1):
        for k in range(-h, w - h):
            c = ST[3] if k == -h else ST[2] if k < w - h - 1 else ST[1]
            if k == w - h - 1 and w >= 4: c = ST[0]
            px(x + k, y, c)
tube(44, 69 + D, 4)
for y in (66 + D, 52 + D, 30 + D, 8 + D): rect(cx - 3, y, cx + 2, y + 1, ST[1]); px(cx - 3, y, ST[3]); px(cx - 2, y, ST[3])       # two clamp rings
# the ceramic insulator: ribbed porcelain discs, wider than the mast (the substation look), at the middle of the rod
for k in range(5):
    y = 33 + k * 2 + (k // 2) * 0; w = 9 if k % 2 == 0 else 7; x0 = cx - w // 2
    rect(x0, y, x0 + w - 1, y + 1, PC[1]); rect(x0, y, x0 + w - 1, y, PC[2]); rect(x0 + w - 1, y, x0 + w - 1, y + 1, PC[0]); rect(x0, y + 1, x0 + w - 1, y + 1, PC[0])
rect(cx - 1, 43, cx + 1, 43, ST[1])
# the air terminal: a thinner steel rod above the insulator, tapering to a brass point
tube(14, 32, 3, cx)
rect(cx - 2, 28, cx + 1, 29, BR[1]); px(cx - 2, 28, BR[2]); px(cx + 1, 29, BR[0])                           # a brass ferrule
for y in range(1, 14):                                                                                         # brass needle, 2 px then 1 px
    w = 2 if y > 9 else 1
    for k in range(w): px(cx - 1 + k + (0 if w == 2 else 1), y, BR[2] if k == 0 else BR[1])
    if y > 9: px(cx + 1, y, BR[0])
px(cx, 0, (220, 244, 255))                                                                                    # a cold glint on the tip
Image.fromarray(A, "RGBA").save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "settle_pl", "raw_pole.png")); print("raw_pole.png", W, H)
