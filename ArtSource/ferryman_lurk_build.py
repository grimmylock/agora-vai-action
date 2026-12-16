# 2026-12-16 (Yan: "the ferryman had plenty of already made animations, search for them, focus on him first"): the ordinary Ferryman (Lurker.cs) is built from the BOSS's own Pixel Lab clips
# (Assets/Resources/Sprites/Mutants/anim/boss_ferryman_<clip>.bytes, 256x176 cells facing left: idle 8, bite 13, hurt 9, death 13), not from the drawing. Every frame goes through the same steps:
#   area-averaged down by one factor (the creature 84 px wide), snapped to one palette made from the idle frames (the lantern's green kept as it is), a dark outline, flipped to face right,
#   and cut at the WATER LINE (74 % down the body) with a ripple under it - it lives in water, its legs are never seen.
# One strip, Sprites/Mutants/anim/ferryman_lurk.bytes, CELLS x (W x H), pivot 16 px above the bottom row; the cell ranges are in RANGES (Lurker.cs reads the same numbers):
#   sub 0 (only the lantern on the water) | rise 1-2 (then idle 0) | idle 3-10 | bite 11-23 (contact = bite frame 8) | hurt 24-32 | death 33-45 (it sinks)
# The stand sprite mutant_hd_ferryman.png is idle 0 (surfaced): the hit profile is cut from it.
#   python3 ArtSource/ferryman_lurk_build.py   (also writes mutants_anim/lurker_choir/ferryman_preview.gif / .png)
import os, json
import numpy as np, cv2
from PIL import Image, ImageDraw
from scipy import ndimage
HERE = os.path.dirname(os.path.abspath(__file__)); GAME = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants"); ANIM = os.path.join(GAME, "anim")
OUT = os.path.join(HERE, "mutants_anim", "lurker_choir"); os.makedirs(OUT, exist_ok=True)
CLIPS = {"idle": 8, "bite": 13, "hurt": 9, "death": 13}
MS = {"idle": [150] * 8, "bite": [110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168], "hurt": [126, 132, 138, 144, 150, 156, 162, 168, 174],
      "death": [124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175]}       # BossArt.cs's timings for these clips
WIDE = 84; DARK = np.array([22, 16, 18]); RIP1 = (150, 172, 176, 255); RIP2 = (88, 108, 114, 255)


def clip(name):
    s = np.array(Image.open(os.path.join(ANIM, f"boss_ferryman_{name}.bytes")).convert("RGBA")); w = s.shape[1] // CLIPS[name]
    return [s[:, i * w:(i + 1) * w] for i in range(CLIPS[name])]


RAW = {k: clip(k) for k in CLIPS}
a0 = RAW["idle"][0]; ys, xs = np.where(a0[..., 3] > 0); F = WIDE / (xs.max() - xs.min() + 1)
TOP, FEET = ys.min() * F, (ys.max() + 1) * F


def shrink(a):
    al = a[..., 3].astype(np.float32) / 255; h, w = al.shape; nw, nh = round(w * F), round(h * F)
    pm = cv2.resize(a[..., :3].astype(np.float32) * al[..., None], (nw, nh), interpolation=cv2.INTER_AREA); m = cv2.resize(al, (nw, nh), interpolation=cv2.INTER_AREA)
    out = np.zeros((nh, nw, 4), np.uint8); out[..., :3] = np.clip(pm / np.maximum(m[..., None], 1e-3), 0, 255); out[..., 3] = (m > 0.45) * 255; return out


SMALL = {k: [shrink(a) for a in v] for k, v in RAW.items()}
PAL = Image.fromarray(np.concatenate([f[..., :3] for f in SMALL["idle"]], axis=1)).quantize(14, method=Image.MEDIANCUT)


def finish(o):
    o = o.copy(); sol = o[..., 3] > 0
    glow = (o[..., 1].astype(int) > o[..., 0].astype(int) + 35) & (o[..., 1] > 110) & sol       # the lantern keeps its own green
    q = np.array(Image.fromarray(o[..., :3]).quantize(palette=PAL, dither=Image.NONE).convert("RGB")); o[~glow, :3] = q[~glow]
    rim = sol & ~ndimage.binary_erosion(sol); rr = rim & ~glow; o[rr, :3] = (o[rr, :3] * 0.25 + DARK * 0.75).astype(np.uint8)
    return np.ascontiguousarray(o[:, ::-1])                                                     # the clips face left; mutants are drawn facing right


H0, W0 = SMALL["idle"][0].shape[:2]
WL = int(round(TOP + (FEET - TOP) * 0.74)); H = WL + 3                                          # the water line, and the canvas ends under the ripple (its bottom row is the ground line)


def ripple(c, x0, x1, row, seed):
    for x in range(max(0, x0), min(c.shape[1], x1)):
        if (x + seed) % 3 != 2: c[row, x] = RIP1 if (x + seed) % 5 else RIP2
        if (x + seed) % 4 == 0 and row + 1 < c.shape[0]: c[row + 1, x] = RIP2


def in_water(f, sink=0, seed=0):
    """a finished frame put on the canvas `sink` px lower, everything under the water line cut, a ripple where it meets the water."""
    c = np.zeros((H, W0, 4), np.uint8); src = f[:max(0, WL + 1 - sink)]
    c[sink:sink + src.shape[0]] = src[:H - sink] if sink + src.shape[0] > H else src
    c[WL + 1:] = 0
    xs = np.where(c[..., 3].any(0))[0]
    if len(xs): ripple(c, xs.min() - 2, xs.max() + 3, WL + 1, seed)
    return c


FIN = {k: [finish(f) for f in v] for k, v in SMALL.items()}
idle0 = FIN["idle"][0]; g = (idle0[..., 1].astype(int) > idle0[..., 0].astype(int) + 35) & (idle0[..., 1] > 110) & (idle0[..., 3] > 0)
gy, gx = np.where(g); LAN = np.zeros_like(idle0); y0, y1, x0, x1 = gy.min() - 4, gy.max() + 3, gx.min() - 2, gx.max() + 3
LAN[y0:y1, x0:x1] = idle0[y0:y1, x0:x1]                                                       # the lantern, its cap and the end of the arc


def sub_cell():
    c = np.zeros((H, W0, 4), np.uint8); dy = WL - y1 + 1; part = LAN[y0:y1]
    c[y0 + dy:y1 + dy] = np.where(part[..., 3:4] > 0, part, c[y0 + dy:y1 + dy]); ripple(c, x0 - 3, x1 + 3, WL + 1, 0); return c


span = int(FEET - TOP)
CELLS = [sub_cell(), in_water(idle0, int(span * 0.6), 1), in_water(idle0, int(span * 0.3), 2)]
CELLS += [in_water(f, 0, i) for i, f in enumerate(FIN["idle"])]
CELLS += [in_water(f, 0, i) for i, f in enumerate(FIN["bite"])]
CELLS += [in_water(f, 0, i) for i, f in enumerate(FIN["hurt"])]
CELLS += [in_water(f, i * 2, i) for i, f in enumerate(FIN["death"])]                           # it dies sinking
CELLS = [c if c[..., 3].any() and (c[:H - 3, :, 3] > 0).sum() > 20 else sub_cell() for c in CELLS]   # once the body is gone under, its lantern still floats
RANGES = {"sub": [0, 1], "rise": [1, 2], "idle": [3, 8], "bite": [11, 13], "hurt": [24, 9], "death": [33, 13]}


def main():
    strip = Image.fromarray(np.concatenate(CELLS, axis=1), "RGBA"); strip.save(os.path.join(ANIM, "ferryman_lurk.bytes"), format="PNG")
    Image.fromarray(CELLS[3], "RGBA").save(os.path.join(GAME, "mutant_hd_ferryman.png"))
    old = os.path.join(ANIM, "ferryman_rise.bytes")
    if os.path.exists(old): os.remove(old)
    info = {"cells": len(CELLS), "W": W0, "H": H, "pivotY": round(16 / H, 5), "waterRow": WL, "ranges": RANGES, "ms": MS, "factor": round(F, 4)}
    json.dump(info, open(os.path.join(OUT, "ferryman_anims.json"), "w"), indent=1); print(json.dumps({k: info[k] for k in ("cells", "W", "H", "pivotY", "factor")}))
    # previews: every clip at 4x, and a GIF of the hunt (lantern, rise, bite, hurt/blind, sink, death) at the game's timings
    k = 4; rows = [("under water + rising", CELLS[0:3]), ("idle (surfaced, blind)", CELLS[3:11]), ("bite (contact = 9th)", CELLS[11:24]), ("hurt (the lantern hit)", CELLS[24:33]), ("death (sinks)", CELLS[33:46])]
    Wd = max(len(r) for _, r in rows) * (W0 * k + 6) + 10; Hd = len(rows) * (H * k + 22) + 6
    sh = Image.new("RGBA", (Wd, Hd), (36, 38, 34, 255)); d = ImageDraw.Draw(sh); y = 4
    for lab, r in rows:
        d.text((6, y), lab, fill=(235, 230, 215, 255)); y += 14; x = 6
        for c in r:
            bg = Image.new("RGBA", (W0 * k, H * k), (54, 70, 74, 255)); bg.alpha_composite(Image.fromarray(c, "RGBA").resize((W0 * k, H * k), Image.NEAREST)); sh.alpha_composite(bg, (x, y)); x += W0 * k + 6
        y += H * k + 8
    sh.save(os.path.join(OUT, "ferryman_preview.png"))
    seq = [(0, 900), (0, 600), (1, 100), (2, 100)] + [(11 + i, int(MS["bite"][i] * 0.7)) for i in range(13)] + [(2, 100), (1, 100), (0, 700), (1, 100), (2, 100)] + \
          [(24 + i, MS["hurt"][i]) for i in range(9)] + [(3 + i % 8, 150) for i in range(10)] + [(33 + i, MS["death"][i]) for i in range(13)] + [(45, 900)]
    frames = []; durs = []
    for ci, ms in seq:
        im = Image.new("RGBA", (W0 * 3 + 20, H * 3 + 20), (54, 70, 74, 255)); im.alpha_composite(Image.fromarray(CELLS[ci], "RGBA").resize((W0 * 3, H * 3), Image.NEAREST), (10, 10))
        frames.append(im.convert("P", palette=Image.ADAPTIVE)); durs.append(max(40, ms))
    frames[0].save(os.path.join(OUT, "ferryman_preview.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0)


if __name__ == "__main__":
    main()
