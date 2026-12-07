# Death strips for the HD mutants that had none (2026-12-02, Yan: "create a death animation for the mutants that still do not have one, excluding bosses"). Zero credits:
# the original sprite is only ever moved and turned whole (nearest-neighbour rotation about its middle, no stretching), never redrawn.
#   biped  (Blight Brute, Ward Hulk, Ward Wretch): a stagger, a dip onto the knees, then it topples backwards to lie flat, a small bounce on landing.
#   beast  (Blind Maw, Pallid/Veil/Dread Prowler, Ward Crawler): a knock-back hop, then it is flipped onto its back, legs in the air, a bounce, and it settles.
# Output: Assets/Resources/Sprites/Mutants/anim/<key>_death.bytes (8 equal cells, feet/body resting on the bottom row, pivot x = cell middle) + MUTANT_DEATH_MS in MutantDeath.cs's table.
#   python3 make_mutant_deaths.py [preview_dir]
import os, sys, json, math
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
SPR = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants")
OUT = os.path.join(SPR, "anim")
# key: (kind, drawn_left)  - the Ward mutants are drawn facing LEFT, the rest face right (UnitSprites.DrawnLeft)
KINDS = {"blight_brute": ("biped", False), "ward_hulk": ("biped", True), "ward_wretch": ("biped", True),
         "blind_maw": ("beast", False), "pallid_prowler": ("beast", False), "veil_prowler": ("beast", False), "dread_prowler": ("beast", False), "ward_crawler": ("beast", True)}
MS = [90, 80, 80, 80, 80, 70, 70, 400]       # per cell; the last cell is held

def tight(im):
    bb = im.getbbox(); return im.crop(bb)

def turned(im, deg):
    # nearest-neighbour rotation of the whole sprite about its middle, canvas grown to fit (counter-clockwise for positive deg)
    return im.rotate(deg, resample=Image.NEAREST, expand=True)

def frames_for(im, kind, left):
    im = tight(im); w, h = im.size; s = -1 if left else 1       # s: +1 = faces right
    poses = []                                                   # (angle, dx, dy_up) per cell
    if kind == "biped":
        back = -s                                                # falls backwards: away from where it faces (right-facing: toward the left = counter-clockwise = positive)
        back = 1 if not left else -1
        a = [0, 6, 14, 34, 62, 88, 84, 90]
        dx = [0, -2, -3, -6, -9, -12, -12, -12]
        dy = [0, 0, -3, -2, 0, 0, 3, 0]
        poses = [(back * a[i], (dx[i] if not left else -dx[i]) , dy[i]) for i in range(8)]
    else:
        back = 1 if not left else -1
        a = [0, 4, 24, 70, 130, 170, 176, 180]
        dx = [0, -3, -5, -8, -9, -9, -9, -9]
        dy = [0, 1, 7, 9, 5, 0, 2, 0]
        poses = [(back * a[i], (dx[i] if not left else -dx[i]), dy[i]) for i in range(8)]
    out = []
    for ang, dx, dy in poses:
        f = turned(im, ang); out.append((f, dx, dy))
    W = max(max(f.size[0] for f, _, _ in out) + 2 * abs(min(dx for _, dx, _ in out)) + 4, w + 8) 
    W += W % 2
    H = max(f.size[1] + max(0, dy) for f, _, dy in out)
    cells = []
    for f, dx, dy in out:
        c = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        x = (W - f.size[0]) // 2 + dx; y = H - f.size[1] - max(0, dy)   # the body rests on the bottom row; dy is a hop
        c.alpha_composite(f, (x, y)); cells.append(c)
    return cells

def main():
    prev = sys.argv[1] if len(sys.argv) > 1 else None
    if prev: os.makedirs(prev, exist_ok=True)
    table = {}
    for key, (kind, left) in KINDS.items():
        im = Image.open(os.path.join(SPR, f"mutant_hd_{key}.png")).convert("RGBA")
        cells = frames_for(im, kind, left); W, H = cells[0].size
        strip = Image.new("RGBA", (W * 8, H), (0, 0, 0, 0))
        for i, c in enumerate(cells): strip.alpha_composite(c, (i * W, 0))
        tmp = os.path.join(OUT, f"{key}_death.png"); strip.save(tmp); os.replace(tmp, os.path.join(OUT, f"{key}_death.bytes"))
        table[key] = (W, H); print(key, kind, "cell", W, "x", H)
        if prev:
            g = Image.new("RGBA", (W * 8 + 16, H + 8), (60, 70, 60, 255)); g.alpha_composite(strip, (8, 4))
            g = g.resize((g.width * 2, g.height * 2), Image.NEAREST); g.save(os.path.join(prev, f"{key}_death_strip.png"))
            gif = [Image.alpha_composite(Image.new("RGBA", (W, H), (60, 70, 60, 255)), c).resize((W * 4, H * 4), Image.NEAREST).convert("P") for c in cells]
            gif[0].save(os.path.join(prev, f"{key}_death.gif"), save_all=True, append_images=gif[1:], duration=MS, loop=0)
    json.dump({k: list(v) for k, v in table.items()}, open(os.path.join(OUT, "mutant_death_cells.json"), "w"))
main()
