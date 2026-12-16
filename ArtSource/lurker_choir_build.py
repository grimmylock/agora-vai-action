# 2026-12-16: the game art of the two new ordinary mutants, built in code from the recovered stand sprites (lurker_choir_recover.py) like brute_build.py: held poses, whole-pixel moves, nothing redrawn.
#  (2026-12-16: the Ferryman moved to ferryman_lurk_build.py, built from the boss's own clips.) FERRYMAN was: one strip Sprites/Mutants/anim/ferryman_rise.bytes, 9 cells of FW x FH, the pivot 16 px above the bottom row (like a stand sprite):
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
    Image.fromarray(WALK[0], "RGBA").save(os.path.join(GAME, "mutant_hd_choir.png"))
    save_bytes(strip(WALK), "choir_walk"); save_bytes(strip(GRAB), "choir_grab")
    info = {"choir_walk": {"cells": 8, "W": CW, "H": CH}, "choir_grab": {"cells": 8, "W": GW, "H": CH, "ms": GRAB_MS, "contact": GRAB_CONTACT, "contactMs": sum(GRAB_MS[:GRAB_CONTACT]), "totalMs": sum(GRAB_MS), "pivotY": round(16 / CH, 5)}}
    json.dump(info, open(os.path.join(D, "anims.json"), "w"), indent=1); print(json.dumps(info))
    # the review sheet: every cell at 4x on a water-and-mud ground, labelled
    k = 4; rows = [("Choir: walk (8)", WALK), ("Choir: grab (8), contact = 5th", GRAB)]
    Wd = max(sum(c.shape[1] * k + 8 for c in r) for _, r in rows) + 8; Hd = sum(r[0].shape[0] * k + 26 for _, r in rows) + 8
    sheet = Image.new("RGBA", (Wd, Hd), (36, 38, 34, 255)); dr = ImageDraw.Draw(sheet); y = 6
    for label, r in rows:
        dr.text((8, y), label, fill=(235, 230, 215, 255)); y += 16; x = 8
        for c in r:
            bg = Image.new("RGBA", (c.shape[1] * k, c.shape[0] * k), (62, 58, 50, 255)); bg.alpha_composite(Image.fromarray(c, "RGBA").resize((c.shape[1] * k, c.shape[0] * k), Image.NEAREST))
            sheet.alpha_composite(bg, (x, y)); x += c.shape[1] * k + 8
        y += r[0].shape[0] * k + 10
    sheet.save(os.path.join(D, "preview.png"))
    # the GIF: the Choir walking then grabbing, 3x, the game's timings
    k = 3; frames, durs = [], []
    for c, ms in [(WALK[i % 8], 110) for i in range(16)] + [(GRAB[i], GRAB_MS[i]) for i in range(8)]:
        im = Image.new("RGBA", (GW * k + 8, CH * k + 8), (36, 38, 34, 255)); im.alpha_composite(Image.fromarray(c, "RGBA").resize((c.shape[1] * k, CH * k), Image.NEAREST), (4 + (GW - c.shape[1]) * k // 2, 4))
        frames.append(im.convert("P", palette=Image.ADAPTIVE)); durs.append(ms)
    frames[0].save(os.path.join(D, "preview.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0)

if __name__ == "__main__":
    main()
