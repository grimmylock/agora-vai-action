# 2026-12-16: the game art of the two new ordinary mutants, built in code from the recovered stand sprites (lurker_choir_recover.py) like brute_build.py: held poses, whole-pixel moves, nothing redrawn.
#  FERRYMAN (water lurker, faces right): one strip Sprites/Mutants/anim/ferryman_rise.bytes, 9 cells of FW x FH, the pivot 16 px above the bottom row (like a stand sprite):
#     0 under water (only the lantern above a ripple), 1-3 rising through the water line, 4 lunge, 5 the bite (contact), 6 hold (the drag), 7-8 sinking. The stand sprite (mutant_hd_ferryman.png) is cell 3:
#     surfaced, the legs under the water line - what can be shot is what shows (the hit profile is cut from it).
#  CHOIR (slow crawler, faces right): mutant_hd_choir.png, an 8-cell walk (choir_walk.bytes: the legs in two halves step in turn, the body bobs a pixel) and an 8-cell grab (choir_grab.bytes: it leans back,
#     a long arm shoots out at ground height and holds; the arm is drawn in code from the body's own colours).
#   python3 ArtSource/lurker_choir_build.py   (writes the game files and mutants_anim/lurker_choir/preview.png + .gif)
import os, json
import numpy as np
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); D = os.path.join(HERE, "mutants_anim", "lurker_choir")
GAME = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants"); ANIM = os.path.join(GAME, "anim")
DARK = (22, 16, 18, 255); RIP1 = (150, 172, 176, 255); RIP2 = (88, 108, 114, 255)


def load(n): return np.array(Image.open(os.path.join(D, n + "_stand.png")).convert("RGBA"))


def blit(canvas, a, x, y, clip_below=None):
    h, w = a.shape[:2]
    for yy in range(h):
        cy = y + yy
        if cy < 0 or cy >= canvas.shape[0] or (clip_below is not None and cy > clip_below): continue
        for xx in range(w):
            cx = x + xx
            if 0 <= cx < canvas.shape[1] and a[yy, xx, 3] > 0: canvas[cy, cx] = a[yy, xx]


def strip(cells): return Image.fromarray(np.concatenate(cells, axis=1), "RGBA")


def save_bytes(im, name): os.makedirs(ANIM, exist_ok=True); im.save(os.path.join(ANIM, name + ".bytes"), format="PNG")


# ------------------------------------------------------------------ the Ferryman
F = load("ferryman"); FH0, FW0 = F.shape[:2]; PADX, PADT = 12, 3
WL = PADT + int(FH0 * 0.74)                                                        # the water line (canvas row): below it the body is under water
FW, FH = FW0 + 2 * PADX, WL + 3                                                    # the canvas ends under the ripple: its bottom row is the ground line the pivot counts from
glow = (F[..., 1].astype(int) > F[..., 0].astype(int) + 45) & (F[..., 3] > 0)
gy, gx = np.where(glow); LX0, LX1, LY0, LY1 = gx.min() - 1, gx.max() + 2, gy.min() - 3, gy.max() + 2    # the lantern, its frame and a bit of the arc it hangs from
LANTERN = np.zeros_like(F); LANTERN[LY0:LY1, LX0:LX1] = F[LY0:LY1, LX0:LX1]


def ripple(c, x0, x1, row, seed):
    for x in range(x0, x1):
        if (x + seed) % 3 != 2: c[row, x] = RIP1 if (x + seed) % 5 else RIP2
        if (x + seed) % 4 == 0 and row + 1 < c.shape[0]: c[row + 1, x] = RIP2


def ferry_cell(k, dx=0, head_drop=0, lantern_only=False, seed=0):
    c = np.zeros((FH, FW, 4), np.uint8)
    if lantern_only:
        blit(c, LANTERN, PADX, WL - LY1 + 1)                                          # the lantern rides on the water, the body is under it
        ripple(c, PADX + LX0 - 2, PADX + LX1 + 2, WL + 1, seed); return c
    body = F.copy()
    if head_drop:                                                                      # the head end (right third) drops a pixel or two into the bite
        cut = int(FW0 * 0.6); body[:, cut:] = np.roll(body[:, cut:], head_drop, axis=0); body[:head_drop, cut:] = 0
    dy = int(round((1 - k) * (WL - PADT)))
    blit(c, body, PADX + dx, PADT + dy, clip_below=WL)
    xs = np.where(c[..., 3].any(0))[0]
    if len(xs): ripple(c, max(0, xs.min() - 2), min(FW, xs.max() + 3), WL + 1, seed)
    return c


FERRY = [ferry_cell(0, lantern_only=True), ferry_cell(0.35, seed=1), ferry_cell(0.7, seed=2), ferry_cell(1.0, seed=0), ferry_cell(1.0, dx=4, head_drop=1, seed=1),
         ferry_cell(1.0, dx=9, head_drop=3, seed=2), ferry_cell(1.0, dx=8, head_drop=2, seed=0), ferry_cell(0.6, seed=1), ferry_cell(0.25, seed=2)]
FERRY_MS = [0, 110, 110, 140, 90, 70, 260, 120, 120]                                   # (the game times its phases itself: Lurker.cs; these are the preview's)

# ------------------------------------------------------------------ the Choir
C = load("choir"); CH0, CW0 = C.shape[:2]; CPX, CPT = 3, 3; CW, CH = CW0 + 2 * CPX, CH0 + CPT
LEGS = CH0 - 14                                                                   # rows below this are legs
def piece(x0, x1, top):
    p = np.zeros_like(C); p[top:, x0:x1] = C[top:, x0:x1]; return p
FRONT, BACK = piece(CW0 // 2, CW0, LEGS), piece(0, CW0 // 2, LEGS)
BODY = C.copy(); BODY[LEGS:] = 0


def choir_cell(body_dy, f_dy, b_dy, dx=0, W=None, arm=0.0):
    W = W or CW; ox = (W - CW0) // 2 + dx; c = np.zeros((CH, W, 4), np.uint8)
    blit(c, BACK, ox + (1 if b_dy else 0), CPT + b_dy); blit(c, FRONT, ox + (1 if f_dy else 0), CPT + f_dy); blit(c, BODY, ox, CPT + body_dy)
    if arm > 0: draw_arm(c, ox, arm)
    return c


ys, xs = np.where(C[..., 3] > 0); FLESH = tuple(int(v) for v in np.percentile(C[C[..., 3] > 0][:, :3], 80, axis=0)) + (255,)
FLESH_DK = tuple(int(v * 0.62) for v in FLESH[:3]) + (255,)
def draw_arm(c, ox, k):
    """The long arm: from the front shoulder (40 % up the body, its front edge) out along the ground; k = 0..1 of its reach."""
    sx = ox + int(xs.max() * 0.86); sy = CPT + int(CH0 * 0.55); hx = sx + int(round(6 + 21 * k)); hy = CH - 3
    n = max(abs(hx - sx), abs(hy - sy)); pts = [(int(round(sx + (hx - sx) * t / n)), int(round(sy + (hy - sy) * t / n))) for t in range(n + 1)]
    for (x, y) in pts:                                                              # the outline first, then the arm 2 px thick over it
        for ddx in (-1, 0, 1, 2):
            for ddy in (-1, 0, 1, 2):
                if 0 <= x + ddx < c.shape[1] and 0 <= y + ddy < c.shape[0] and c[y + ddy, x + ddx, 3] == 0: c[y + ddy, x + ddx] = DARK
    for (x, y) in pts:
        for (ddx, ddy) in ((0, 0), (1, 0), (0, 1), (1, 1)):
            if 0 <= x + ddx < c.shape[1] and 0 <= y + ddy < c.shape[0]: c[y + ddy, x + ddx] = FLESH if ddy == 0 else FLESH_DK
    for f in range(3):                                                               # three fingers clawing at the ground
        fx, fy = hx + 2 + f % 2, hy - 1 + f
        if 0 <= fx < c.shape[1] and 0 <= fy < c.shape[0]: c[fy, fx] = FLESH
        if 0 <= fx + 1 < c.shape[1] and 0 <= fy < c.shape[0]: c[fy, fx + 1] = DARK


WALK = [choir_cell(*v) for v in [(0, 0, 0), (-1, -1, 0), (-1, -2, 0), (0, -1, 0), (0, 0, 0), (-1, 0, -1), (-1, 0, -2), (0, 0, -1)]]
GW = CW + 2 * 27
GRAB = [choir_cell(0, 0, 0, 0, GW), choir_cell(0, 0, 0, -1, GW), choir_cell(-1, 0, 0, -3, GW), choir_cell(0, -1, 0, 1, GW, 0.5), choir_cell(0, 0, 0, 3, GW, 1.0),
        choir_cell(0, 0, 0, 3, GW, 1.0), choir_cell(0, 0, 0, 1, GW, 0.45), choir_cell(0, 0, 0, 0, GW)]
GRAB_MS = [120, 140, 160, 70, 90, 180, 140, 120]; GRAB_CONTACT = 4


def main():
    os.makedirs(GAME, exist_ok=True)
    Image.fromarray(FERRY[3], "RGBA").save(os.path.join(GAME, "mutant_hd_ferryman.png"))
    save_bytes(strip(FERRY), "ferryman_rise")
    Image.fromarray(WALK[0], "RGBA").save(os.path.join(GAME, "mutant_hd_choir.png"))
    save_bytes(strip(WALK), "choir_walk"); save_bytes(strip(GRAB), "choir_grab")
    info = {"ferryman_rise": {"cells": len(FERRY), "W": FW, "H": FH, "pivotY": 16 / FH, "waterRow": WL},
            "choir_walk": {"cells": 8, "W": CW, "H": CH}, "choir_grab": {"cells": 8, "W": GW, "H": CH, "ms": GRAB_MS, "contact": GRAB_CONTACT, "contactMs": sum(GRAB_MS[:GRAB_CONTACT]), "totalMs": sum(GRAB_MS), "pivotY": round(16 / CH, 5)}}
    json.dump(info, open(os.path.join(D, "anims.json"), "w"), indent=1); print(json.dumps(info))
    # the review sheet: every cell at 4x on a water-and-mud ground, labelled
    k = 4; rows = [("Ferryman: under water, rising, lunge, BITE, drag, sinking", FERRY), ("Choir: walk (8)", WALK), ("Choir: grab (8), contact = 5th", GRAB)]
    Wd = max(sum(c.shape[1] * k + 8 for c in r) for _, r in rows) + 8; Hd = sum(r[0].shape[0] * k + 26 for _, r in rows) + 8
    sheet = Image.new("RGBA", (Wd, Hd), (36, 38, 34, 255)); dr = ImageDraw.Draw(sheet); y = 6
    for label, r in rows:
        dr.text((8, y), label, fill=(235, 230, 215, 255)); y += 16; x = 8
        for c in r:
            bg = Image.new("RGBA", (c.shape[1] * k, c.shape[0] * k), (54, 70, 74, 255) if r is FERRY else (62, 58, 50, 255)); bg.alpha_composite(Image.fromarray(c, "RGBA").resize((c.shape[1] * k, c.shape[0] * k), Image.NEAREST))
            sheet.alpha_composite(bg, (x, y)); x += c.shape[1] * k + 8
        y += r[0].shape[0] * k + 10
    sheet.save(os.path.join(D, "preview.png"))
    # the GIF: the Ferryman's whole cycle on water, the Choir walking then grabbing, 3x, the game's timings
    k = 3; W = (FW + GW) * k + 24; Hh = max(FH, CH) * k + 8; frames, durs = [], []
    fseq = [(0, 600), (0, 300)] + [(i, FERRY_MS[i]) for i in range(1, 9)] + [(0, 400)]
    cseq = [(WALK[i % 8], 110) for i in range(16)] + [(GRAB[i], GRAB_MS[i]) for i in range(8)]
    t_end = max(sum(d for _, d in fseq), sum(d for _, d in cseq)); t = 0
    def at(seq, t):
        acc = 0
        for c, d in seq:
            acc += d
            if t < acc: return c
        return seq[-1][0]
    while t < t_end:
        im = Image.new("RGBA", (W, Hh), (36, 38, 34, 255)); im.paste((54, 70, 74, 255), (4, 4, 4 + FW * k, 4 + FH * k))
        fc = FERRY[at(fseq, t)]; im.alpha_composite(Image.fromarray(fc, "RGBA").resize((FW * k, FH * k), Image.NEAREST), (4, 4))
        cc = at(cseq, t); im.alpha_composite(Image.fromarray(cc, "RGBA").resize((cc.shape[1] * k, CH * k), Image.NEAREST), (FW * k + 20, 4))
        frames.append(im.convert("P", palette=Image.ADAPTIVE)); durs.append(50); t += 50
    frames[0].save(os.path.join(D, "preview.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0)


if __name__ == "__main__":
    main()
