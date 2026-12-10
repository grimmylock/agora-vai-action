#!/usr/bin/env python3
"""2026-12-10: the eel body, OLD slices vs NEW ribbon, on the same test spines (an S-bend, a body that turns back, a body running straight up the screen, a tight coil).
NEW = EelRibbon.cs's real geometry from the harness (dotnet /tmp/test.dll eelribbon out.json) textured with Yan's strip; OLD = a port of the slice drawing it replaces
(CombatFxView.EelBody.cs before 2026-12-10: 6 px slices, each turned on its own, flipped when running left). Not a Unity frame: the lighting, the head and the water tint are left out.
    python3 Tools/render/eel_ribbon_preview.py /tmp/eelribbon.json maps/renders/eel/eel_ribbon_old_vs_new.png"""
import sys, os, json, math
import numpy as np
from PIL import Image, ImageDraw
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
TEX = np.array(Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/boss_eel_body_s0.png")).convert("RGBA"))
TH, TW = TEX.shape[:2]; PPU = 32
cases = json.load(open(sys.argv[1])); out = sys.argv[2]

def frame(pts):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]; return min(xs) - 2, max(xs) + 2, min(ys) - 2, max(ys) + 2

def to_px(x, y, box):
    x0, x1, y0, y1 = box; return (x - x0) * PPU, (y1 - y) * PPU

def new_img(c):
    v = c["v"]; box = frame([(a[0], a[1]) for a in v]); W = int((box[1] - box[0]) * PPU); H = int((box[3] - box[2]) * PPU)
    img = np.zeros((H, W, 4), np.uint8)
    P = [to_px(a[0], a[1], box) + ((a[2] * TW), ((1 - a[3]) * (TH - 1))) for a in v]
    n = len(P) // 2
    for i in range(n - 1):
        q = [P[2 * i], P[2 * i + 2], P[2 * i + 1], P[2 * i + 1], P[2 * i + 2], P[2 * i + 3]]
        for t in (q[:3], q[3:]):
            (ax, ay, au, av), (bx, by, bu, bv), (cx, cy, cu, cv) = t
            den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
            if abs(den) < 1e-9: continue
            mnx, mxx = int(max(0, min(ax, bx, cx))), int(min(W - 1, max(ax, bx, cx) + 1)); mny, mxy = int(max(0, min(ay, by, cy))), int(min(H - 1, max(ay, by, cy) + 1))
            if mnx > mxx or mny > mxy: continue
            gx, gy = np.meshgrid(np.arange(mnx, mxx + 1) + 0.5, np.arange(mny, mxy + 1) + 0.5)
            l1 = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / den; l2 = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / den; l3 = 1 - l1 - l2
            m = (l1 >= -1e-4) & (l2 >= -1e-4) & (l3 >= -1e-4)
            u = np.clip((l1 * au + l2 * bu + l3 * cu).astype(int), 0, TW - 1); vv = np.clip((l1 * av + l2 * bv + l3 * cv).astype(int), 0, TH - 1)
            s = TEX[vv, u]; sel = m & (s[..., 3] > 0)
            blk = img[mny:mxy + 1, mnx:mxx + 1]; blk[sel] = s[sel]
    return Image.fromarray(img), box

def old_img(c, box):
    sp = c["spine"]; W = int((box[1] - box[0]) * PPU); H = int((box[3] - box[2]) * PPU); img = Image.new("RGBA", (W, H)); N = len(sp)
    sm = [list(p) for p in sp]
    for _ in range(4):
        t = [p[:] for p in sm]
        for i in range(1, N - 1): t[i] = [sm[i][0] * .5 + (sm[i - 1][0] + sm[i + 1][0]) * .25, sm[i][1] * .5 + (sm[i - 1][1] + sm[i + 1][1]) * .25]
        sm = t
    for i in range(N - 1):
        i0, i1 = max(0, i - 2), min(N - 1, i + 2); ang = math.degrees(math.atan2(sm[i1][1] - sm[i0][1], sm[i1][0] - sm[i0][0])); left = sm[min(N - 1, i + 1)][0] < sm[max(0, i - 1)][0]
        seg = math.dist(sm[i], sm[i + 1])
        for kq in range(2):
            q = i * 2 + kq; x0 = min(max(q * 4 - 1, 0), TW - 6); sl = Image.fromarray(TEX[:, x0:x0 + 6])
            sx = min(max(seg / 2 * 1.5 / (6 / PPU), 1), 6); sl = sl.resize((max(1, int(round(6 * sx))), TH), Image.NEAREST)
            if left: sl = sl.transpose(Image.FLIP_LEFT_RIGHT)
            r = sl.rotate(ang + 180 if left else ang, expand=True, resample=Image.NEAREST)
            px, py = to_px(sm[i][0] + (sm[i + 1][0] - sm[i][0]) * kq / 2, sm[i][1] + (sm[i + 1][1] - sm[i][1]) * kq / 2, box)
            img.alpha_composite(r, (int(px - r.width / 2), int(py - r.height / 2)))
    return img

rows = []
for c in cases:
    nw, box = new_img(c); ol = old_img(c, box); rows.append((c["name"], ol, nw))
S = 0.5; bg = (22, 26, 30, 255)
Wt = int(max(r[1].width for r in rows) * S * 2 + 60); Ht = int(sum(r[1].height * S + 40 for r in rows) + 40)
sheet = Image.new("RGBA", (Wt, Ht), bg); d = ImageDraw.Draw(sheet); y = 10
d.text((20, y), "eel body: OLD slices (left)  vs  NEW ribbon (right), same spines, Yan's strip; harness geometry, not a Unity frame", fill=(230, 220, 200)); y += 24
for name, ol, nw in rows:
    d.text((20, y), name, fill=(220, 200, 170)); y += 16
    a = ol.resize((int(ol.width * S), int(ol.height * S)), Image.NEAREST); b = nw.resize((int(nw.width * S), int(nw.height * S)), Image.NEAREST)
    sheet.alpha_composite(a, (20, y)); sheet.alpha_composite(b, (40 + a.width, y)); y += a.height + 20
os.makedirs(os.path.dirname(out), exist_ok=True); sheet.save(out); print(out, sheet.size)
