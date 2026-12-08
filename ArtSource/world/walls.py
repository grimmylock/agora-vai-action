# 3/4 walls and natural masses as per-cell autotiles (Batch 30).
# A wall cell's sprite is 16 wide x (16 + H) tall; its bottom 16 rows sit on the cell itself.
#   footprint - what the wall covers seen from straight above, inside the 16x16 cell: built walls are a
#               T px band through the centre with arms to the connected sides; masses fill the cell
#   cap       - the footprint lifted up by H (the top of the wall, light)
#   face      - under the cap's bottom edge, H px of front face down to the ground (textured, darker)
# Connected sides run to the canvas edge with no outline, so neighbouring cells join seamlessly; the
# south neighbour's cap (drawn later, it sorts in front) covers this cell's lower rows. Masks are
# NESW bits: N=1 E=2 S=4 W=8.
import numpy as np
from PIL import Image, ImageDraw
from worldlib import *

C = 16

def valid_corners(mask):
    """corner bits (NE=1 SE=2 SW=4 NW=8) that can be filled: both sides next to the corner connect"""
    v = 0
    if mask & 1 and mask & 2: v |= 1
    if mask & 4 and mask & 2: v |= 2
    if mask & 4 and mask & 8: v |= 4
    if mask & 1 and mask & 8: v |= 8
    return v

def footprint(mask, T, seed, organic, corners=0):
    f = np.zeros((C, C), bool)
    if T >= C: f[:, :] = True
    else:
        a, b = (C - T) // 2, (C - T) // 2 + T
        f[a:b, a:b] = True
        if mask & 1: f[:b, a:b] = True
        if mask & 4: f[a:, a:b] = True
        if mask & 8: f[a:b, :b] = True
        if mask & 2: f[a:b, a:] = True
        if corners & 1: f[:a, b:] = True                 # solid blocks: the diagonal is wall too -> fill the corner
        if corners & 2: f[b:, b:] = True
        if corners & 4: f[b:, :a] = True
        if corners & 8: f[:a, :a] = True
    if organic:
        # Batch 127 (Yan: "does everything need to be squared like that? we need some natural shapes"): each open side is a
        # wavy edge (a few random harmonics, pinned to the same depth at the cell's ends so neighbours still join), and a
        # corner between two open sides is rounded off, so a hedge or a cliff reads as one lumpy mass, not a row of squares.
        import math
        r = rng(seed)
        PIN, R = 2, 6
        for side in range(4):
            if mask & (1 << side): continue
            a = [r.uniform(-2.6, 2.6) for _ in range(3)]
            for k in range(C):
                t = k / (C - 1)
                d = PIN + sum(a[i] * math.sin(math.pi * (i + 1) * t) for i in range(3)) + r.uniform(-0.5, 0.5)
                for dd in range(max(0, min(6, int(round(d))))):
                    if side == 0: f[dd, k] = False
                    elif side == 2: f[C - 1 - dd, k] = False
                    elif side == 3: f[k, dd] = False
                    else: f[k, C - 1 - dd] = False
        for bit_a, bit_b, cx, cy in ((1, 2, C - 1, 0), (4, 2, C - 1, C - 1), (4, 8, 0, C - 1), (1, 8, 0, 0)):
            if mask & bit_a or mask & bit_b: continue
            ox, oy = (R if cx == 0 else C - 1 - R), (R if cy == 0 else C - 1 - R)   # the rounding circle's centre
            for y in range(C):
                for x in range(C):
                    if (x - ox) * (cx - ox) > 0 and (y - oy) * (cy - oy) > 0 and (x - ox) ** 2 + (y - oy) ** 2 > R * R: f[y, x] = False
    return f

# ---------------- surface painters: (x, y) cell-local / face-local -> RGBA
def dk(c, k=0.45):
    """Batch 31 outline: a darker shade of the pixel's own colour instead of flat black"""
    return (int(c[0] * k), int(c[1] * k), int(c[2] * k), 255)

def weather(face):
    """Batch 31: wet, dirty walls - darker damp band at the foot, moss, rain streaks down the face"""
    def f(x, k, H, r):
        c = face(x, k, H, r)
        if k >= H - 5 and r.random() < (k - H + 6) / 6: c = tuple(int(v * .72) for v in c[:3]) + (255,)
        if k >= H - 3 and r.random() < .28: c = P["moss"][r.randrange(2)] if "moss" in P else c
        if (x * 13 + 5) % 17 == 0 and k < H - 4 and r.random() < .8: c = tuple(int(v * .8) for v in c[:3]) + (255,)
        return c
    return f

def brick_face(pal):
    def f(x, k, H, r):
        row = k // 4; off = 4 if row % 2 else 0
        if k % 4 == 3: return pal[1]                                    # mortar line
        if (x + off) % 8 == 7: return pal[1]
        v = pal[3] if (x + off) % 8 in (0, 1) and k % 4 == 0 else pal[2]
        return pal[1] if r.random() < .05 else v
    return f

def plaster_face(pal, under):
    def f(x, k, H, r):
        if k == 0: return pal[2]
        if k >= H - 3: return pal[0] if (x + k) % 3 else pal[1]                 # damp/dirt band at the foot
        return pal[1] if (x * 7 + k * 3) % 29 else pal[2]
    return f

def panel_face(pal):
    def f(x, k, H, r):
        if x % 8 == 7: return pal[0]
        if k == 0: return pal[3]
        if k % 9 == 8: return pal[1]
        return pal[2] if r.random() > .06 else pal[1]
    return f

def plank_face(pal):
    """Batch 33: marsh huts - vertical weathered boards, dark gaps, a few boards a shade off"""
    def f(x, k, H, r):
        if x % 4 == 3: return pal[0]                                    # gap between boards
        board = x // 4
        v = pal[2] if (board * 5) % 3 else pal[3] if x % 4 == 0 else pal[2]
        if (board * 7) % 5 == 0: v = pal[1]                             # an older, darker board
        if k == 0: return pal[4]
        return pal[1] if r.random() < .06 else v
    return f

def corrugated_face(pal):
    def f(x, k, H, r):
        v = (pal[3], pal[2], pal[2], pal[1])[x % 4]
        if r.random() < .05: return P["rust"][2]
        return v
    return f

def container_face(pal):
    """Batch 101: a shipping container's side - ribs every 3 px, top and bottom rails, rust runs"""
    def f(x, k, H, r):
        if k <= 1: return pal[3] if k == 0 else pal[1]                    # top rail
        if k >= H - 2: return pal[1] if k == H - 2 else pal[0]            # bottom rail
        v = (pal[3], pal[2], pal[1])[x % 3]
        if (x * 7) % 23 == 0 and r.random() < .7: v = P["rust"][1]        # a rust run down the ribs
        return v
    return f

def rock_face(pal):
    def f(x, k, H, r):
        n = ((x * 5 + (k // 3) * 11) % 7)
        v = pal[2] if n > 2 else pal[1]
        if k % 5 == 4 and n > 1: v = pal[0]
        if x % 6 == 0 and r.random() < .5: v = pal[3]
        return v
    return f

SAND = ramp("#46341f", "#6b5336", "#8c6f46", "#b08d57", "#d0ad72")
def strata_face(pal):
    """Sandstone: horizontal beds of slightly different tone, wind-smoothed (no joints), a dark undercut line at the foot, a pale lit lip."""
    def f(x, k, H, r):
        bed = (k // 3 + (x // 7) % 2) % 3                       # beds shift a little across the wall, like a real cut face
        v = (pal[2], pal[1], pal[3])[bed]
        if k == 0: return pal[4]
        if k % 6 == 5 and (x * 3 + k) % 5 > 1: v = pal[0]       # a crack along a bed
        if k > H - 3: v = pal[0] if k == H - 1 else pal[1]
        if r.random() < .06: v = pal[3] if r.random() < .5 else pal[1]
        return v
    return f

def leaf_face(pal, seed=11):
    """Batch 127: the canopy's front - the same leaf clusters as the top, lit at the rim and darker down into the shade,
    with trunks showing under it (was flat speckle, which read as a clipped box)."""
    tex = leaf_tex(pal, seed)
    def f(x, k, H, r):
        c = tex[(k + 5) % C, x]
        if not c[3]: c = pal[1]
        s = 1.08 if k < 2 else 1.0 - 0.38 * k / H                     # lit rim, then into the shade
        v = tuple(min(255, int(ch * s)) for ch in c[:3]) + (255,)
        if k > H - 6 and (x * 5) % 11 in (2, 3) and r.random() < .85: v = P["bark"][1]   # trunks under the canopy
        return v
    return f

def junk_face(pal):
    def f(x, k, H, r):
        return r.choice((P["rust"][1], P["rust"][2], P["tin"][1], P["tin"][2], P["steel"][1], P["wood"][2]))
    return f

def plain_cap(pal, speck=None):
    def f(x, y, r):
        v = pal[0]
        if speck and r.random() < .08: v = speck
        return v
    return f

def tile16(draw, seed):
    """a 16x16 tileable texture: draw(img3x3, rng) paints on a 48x48 canvas, the centre is kept
    after folding the 8 surrounding copies back in (so shapes wrap across cell edges)"""
    big = blank(48, 48); draw(big, rng(seed))
    out = blank(16, 16)
    for oy in (0, 16, 32):
        for ox in (0, 16, 32): out.alpha_composite(big.crop((ox, oy, ox + 16, oy + 16)))
    return np.array(out)

def leaf_tex(pal, seed):
    def draw(im, r):
        for y in range(16, 32):
            for x in range(16, 32): px(im, x, y, pal[0])
        for _ in range(60):                                     # Batch 31: scrubby small leaf clusters, not round puffs
            cx, cy, rad = r.uniform(4, 44), r.uniform(4, 44), r.uniform(1.4, 2.6)
            for yy in range(int(cy - rad), int(cy + rad) + 1):
                for xx in range(int(cx - rad), int(cx + rad) + 1):
                    if ((xx - cx) / rad) ** 2 + ((yy - cy) / rad) ** 2 <= 1 and r.random() > .2:
                        px(im, xx, yy, pal[3 if (xx - cx) + (yy - cy) < -0.5 else 2 if r.random() > .4 else 1])
    return tile16(draw, seed)

def rock_tex(pal, seed):
    def draw(im, r):
        for y in range(16, 32):
            for x in range(16, 32): px(im, x, y, pal[2])
        for _ in range(12): px(im, r.randrange(48), r.randrange(48), pal[3])
        for _ in range(8): px(im, r.randrange(48), r.randrange(48), pal[1])
        for _ in range(4): px(im, r.randrange(48), r.randrange(48), P["grass"][2])
    return tile16(draw, seed)

def junk_tex(seed):
    def draw(im, r):
        d = ImageDraw.Draw(im)
        d.rectangle([16, 16, 31, 31], fill=P["rust"][1])
        for _ in range(26):
            pal = r.choice((P["rust"], P["tin"], P["steel"], P["wood"], P["olive"]))
            x, y = r.uniform(0, 44), r.uniform(0, 44); w, h = r.randint(3, 8), r.randint(2, 5)
            d.rectangle([x, y, x + w, y + h], fill=pal[2]); d.line([(x, y), (x + w, y)], fill=pal[3])
            d.line([(x, y + h), (x + w, y + h)], fill=pal[0])
    return tile16(draw, seed)

def tex_cap(tex):
    return lambda x, y, r: tuple(tex[y, x]) if tex[y, x][3] else K

def rock_cap(pal): return tex_cap(rock_tex(pal, 5))
def leaf_cap(pal): return tex_cap(leaf_tex(pal, 7))


# ---------------- 2026-11-20 the cathedral (MISSION_CHOIR.md): a cool dark ashlar wall with a pointed blind arch in every bay, a lit string course, a damp foot. P["gothic"] is its own ramp.
P["gothic"] = ramp("#1c1e24", "#272a31", "#353941", "#474c56", "#5f6570")
def gothic_face(pal):
    def f(x, k, H, r):
        cx = x - 7.5; ax = abs(cx)
        stone = pal[2] if (x * 5 + k * 3) % 11 else pal[1]
        course = 6; row = k // course; off = 5 if row % 2 else 0
        if k % course == course - 1: return pal[0]                                      # mortar line between courses
        if (x + off) % 10 == 9 and k % course != 0: return pal[0]                       # staggered joints
        # the string courses: a lit moulding under the sill line and at the springing
        if k in (H // 2 - 2,): return pal[4]
        if k in (H // 2 - 1,): return pal[0]
        # the blind arch: a recess between k=8 and the sill, a pointed head, jambs lit on the left
        top, spring = 6, 15
        if k >= top:
            if k < spring: w = 5.5 * (1 - ((spring - k) / (spring - top)) ** 1.7)      # the pointed head narrows to the apex
            else: w = 5.5
            if k < H // 2 - 3 or k > H // 2 + 1:
                if k < H - 6 and ax <= w:
                    edge = ax > w - 1.1
                    if edge: return pal[4] if cx < 0 else pal[0]
                    return pal[0] if (k + x) % 7 else pal[1]                             # the dark recess, a little grain
        if k > H - 7: return pal[1]                                                     # the plinth
        return stone if r.random() > .06 else pal[3]
    return f

# name: (H, T, organic, cap(x,y,r)->c, face(x,k,H,r)->c, cap_edge_light)
STOREY2 = 40  # Batch 119 (Yan: buildings "go with the concept"): brick, plaster and concrete buildings are two storeys, 20 px a floor
def stucco_face(x, k, H, r):
    """2026-11-26 (place 1, gas station): painted stucco - a red fascia band under the roof line, a cream body, a grey concrete foot"""
    if k <= 1: return hx("#b2453a") if k == 0 else hx("#9a382f")
    if k <= 4: return hx("#a63e34") if k < 4 else hx("#7d2c26")
    if k >= H - 3: return hx("#8a857a") if (x + k) % 3 else hx("#767168")
    v = hx("#d1c9b1") if r.random() > .10 else hx("#bdb59b")
    if (x * 11 + 3) % 19 == 0: v = hx("#b4ac94")
    if ((x // 5) * 7 + (k // 6) * 13) % 11 == 0 and r.random() < .6: v = hx("#8b6a55") if r.random() < .5 else hx("#7e7b72")   # fallen plaster: patches of brick and block showing through
    if (x * 5 + k * 3) % 29 < 2 and k > 6: v = hx("#6f6a5e")                                                              # long damp stains
    return v

def driftwood_face(pal):
    """2026-11-26 (place 2, fishing village): grey sea-bleached boards, a tarred black foot"""
    inner = plank_face(pal)
    def f(x, k, H, r):
        if k >= H - 4: return hx("#1b1917") if x % 4 != 3 else hx("#0e0d0c")
        return inner(x, k, H, r)
    return f
DRIFT = ramp("#26231f", "#3d3a34", "#5c5750", "#7a756b", "#948e82")

STOREY = 28   # Batch 106: a built wall is one real storey (3 m; a 16 px person is 1.8 m). Was 18 (2 m). RoofView.Lift matches.
MATERIALS = {
    "wall":       (STOREY2, 10, False, plain_cap([P["concrete"][3]], P["concrete"][2]), weather(brick_face(P["brick"])), P["concrete"][4]),
    "plaster":    (STOREY2, 10, False, plain_cap([P["plaster"][3]], P["plaster"][2]), weather(plaster_face(P["plaster"], P["brick"])), P["plaster"][4]),
    "concrete":   (STOREY2, 10, False, plain_cap([P["concrete"][3]], P["concrete"][2]), weather(panel_face(P["concrete"])), P["concrete"][4]),
    "gothic":     (STOREY2, 10, False, plain_cap([P["gothic"][3]], P["gothic"][2]), weather(gothic_face(P["gothic"])), P["gothic"][4]),
    "brick":      (STOREY, 10, False, plain_cap([P["concrete"][3]], P["concrete"][2]), weather(brick_face(P["brick"])), P["concrete"][4]),   # 2026-11-26: the brick wall at ONE storey (the two-storey wall hid most of a house's rooms)
    "driftwood":  (STOREY, 10, False, plain_cap([DRIFT[3]], DRIFT[2]), weather(driftwood_face(DRIFT)), DRIFT[4]),
    "slab":       (STOREY, 10, False, plain_cap([P["concrete"][3]], P["concrete"][2]), weather(panel_face(P["concrete"])), P["concrete"][4]),   # 2026-11-28: the concrete panel wall at ONE storey (two-storey concrete hid most of a guard post's room)
    "stucco":     (STOREY, 10, False, plain_cap([hx("#d8d0b8")], hx("#c9c1a8")), weather(stucco_face), hx("#efe9d8")),
    "hull":       (STOREY, 10, False, plain_cap([P["steel"][3]], P["rust"][2]), corrugated_face(P["steel"]), P["steel"][4]),
    "metal":      (STOREY, 10, False, plain_cap([P["tin"][2]], P["rust"][2]), corrugated_face(P["tin"]), P["tin"][3]),
    "plank":      (STOREY, 10, False, plain_cap([P["wood"][3]], P["wood"][2]), weather(plank_face(P["wood"])), P["wood"][4]),
    "cliff":      (16, 16, True, rock_cap(P["rock"]), rock_face(P["rock"]), P["rock"][4]),
    "sandstone":  (16, 16, True, rock_cap(SAND), strata_face(SAND), SAND[4]),   # 2026-12-08 (Yan, "like the Dune movie"): the sand cave's wall: wind-cut sandstone, bedded in strata
    "foliage":    (20, 16, True, leaf_cap(P["foliage"]), leaf_face(P["foliage"]), None),
    "redfoliage": (20, 16, True, leaf_cap(P["redleaf"]), leaf_face(P["redleaf"]), None),
    "junk":       (12, 16, True, tex_cap(junk_tex(9)), junk_face(None), None),
    "container":  (20, 10, False, plain_cap([hx("#7f4a35")], hx("#6a3a29")), weather(container_face(ramp("#4a2a20", "#6b3a2a", "#874a33", "#9c5c40"))), hx("#9c5c40")),   # Batch 101
}
try:     # 2026-11-21: Pixel Lab wall faces (tiles_pl/pl_ground.py WALL_FACES); NO_PL=1 keeps the procedural ones
    import sys as _sys, os as _os
    if not _os.environ.get("NO_PL"):
        _sys.path.insert(0, _os.path.join(_os.path.dirname(_os.path.abspath(__file__)), "tiles_pl")); import pl_ground; pl_ground.apply_walls(MATERIALS)
except ImportError:
    pass
WALL_H = {k: v[0] for k, v in MATERIALS.items()}

def roof_mask(f, mask, corners, edge=5):
    """footprint pixels at least `edge` px from any open side: a roof, with a parapet around it"""
    E = edge; big = np.zeros((C + 2 * E, C + 2 * E), bool)
    big[E:E + C, E:E + C] = f
    if mask & 1: big[:E, E:E + C] = f[0][None, :]
    if mask & 4: big[E + C:, E:E + C] = f[-1][None, :]
    if mask & 8: big[E:E + C, :E] = f[:, 0][:, None]
    if mask & 2: big[E:E + C, E + C:] = f[:, -1][:, None]
    if corners & 1: big[:E, E + C:] = True
    if corners & 2: big[E + C:, E + C:] = True
    if corners & 4: big[E + C:, :E] = True
    if corners & 8: big[:E, :E] = True
    roof = np.zeros((C, C), bool)
    for y in range(C):
        for x in range(C):
            roof[y, x] = big[y:y + 2 * E + 1, x:x + 2 * E + 1].all()
    return roof

TAR = ramp("#2f2c2a", "#3a3634", "#45403c", "#57524b")
def roof_px(mat, x, y, r):
    if mat in ("hull", "metal", "plank"):
        return (P["tin"][1], P["tin"][2], P["tin"][2], P["tin"][3])[x % 4] if r.random() > .04 else P["rust"][2]
    if mat in ("concrete", "slab"):
        return P["concrete"][1] if x % 16 == 15 or y % 16 == 15 else P["concrete"][2] if r.random() > .08 else P["concrete"][1]
    v = r.random()
    return TAR[3] if v < .05 else TAR[1] if v < .3 else TAR[2]

NEW_DOORS = ('x_curtain', 'x_glass', 'x_barred', 'x_roller', 'x_cell', 'x_lab', 'x_arched', 'x_plank', 'x_gothic_l', 'x_gothic_r', 'x_barn_l', 'x_barn_r', 'x_steel_l', 'x_steel_r', 'x_glassd_l', 'x_glassd_r', 'x_gate_l', 'x_gate_r')   # 2026-11-20 door variety (doors_new.py)
NEW_DOOR_MATS = ('concrete', 'plaster', 'wall', 'gothic', 'brick', 'stucco', 'slab')   # 2026-11-27: + the one-storey brick and stucco walls

def build(mat, mask, variant=0, extra=None, corners=0):
    """extra: None | 'window' | 'door' | 'metaldoor' | 'crack'"""
    import zlib
    H, T, organic, cap, face, lip = MATERIALS[mat]
    r = rng(zlib.crc32(f"{mat}{mask}{variant}{extra}{corners}".encode()))
    f = footprint(mask, T, 1000 * variant + mask * 7 + len(mat), organic, corners)
    roof = roof_mask(f, mask, corners) if not organic else np.zeros((C, C), bool)
    im = np.zeros((C + H, C, 4), np.uint8)
    if extra == "door" and (mask & 5) == 5 and not (mask & 10):      # door in a N-S wall: an open doorway (2026-11-29, Yan: "why is the top of some parts of the structure wood"): the floor shows through, two wooden jamb posts at the north and south ends, a thin plank (the leaf swung open) along the west side
        for y in range(C):
            for x in range(C):
                if f[y, x] and (y < 3 or y >= C - 3): im[y, x] = P["wood"][3] if x % 2 else P["wood"][2]
                elif f[y, x] and x == np.where(f[y, :])[0].min(): im[y, x] = P["wood"][1]
    else:
        for y in range(C):
            for x in range(C):
                if roof[y, x]:
                    shade = (x > 0 and f[y, x - 1] and not roof[y, x - 1]) or (y > 0 and f[y - 1, x] and not roof[y - 1, x])
                    im[y, x] = TAR[0] if shade else roof_px(mat, x, y, r)       # parapet throws a shadow onto the roof
                elif f[y, x]:
                    im[y, x] = cap(x, y, r)
    # face below every column's bottom edge (unless the footprint runs on into the south cell)
    face_top, cuts = {}, {}
    for x in range(C):
        ys = np.where(f[:, x])[0]
        if len(ys) == 0: continue
        yb = ys.max()
        if yb == C - 1 and mask & 4: continue
        face_top[x] = yb + 1
        if organic:   # Batch 127: the front rounds off at an open east/west side too (no box-like vertical sides)
            e = min(x if not mask & 8 else C, C - 1 - x if not mask & 2 else C)
            cut = int(round(7 - (49 - (7 - e) ** 2) ** 0.5)) if e < 7 else 0
            cuts[x] = cut
        for k in range(H - cuts.get(x, 0)):
            im[yb + 1 + k, x] = face(x, k, H, r)
        if H >= 36 and mat in ("wall", "plaster", "concrete"):          # Batch 119: the floor band between the two storeys
            for k in (H // 2 - 1, H // 2):
                c = im[yb + 1 + k, x]; im[yb + 1 + k, x] = tuple(min(255, int(v * (1.18 if k == H // 2 - 1 else 0.72))) for v in c[:3]) + (255,)
        if lip is not None: im[yb, x] = lip                         # sunlit top edge of the wall
    # openings on a horizontal stretch of built wall
    fx = [x for x in face_top]
    LOCKS = ("badgedoor", "badgedoor_on", "powerdoor", "powerdoor_on", "keypaddoor", "keypaddoor_on", "steamdoor", "steamdoor_on")   # Boss 2: the lab's lock faces (LabLocks): one lock type, one look; 2026-11-11: + the keypad door (a code) and the steam door (a coolant valve)
    if extra in NEW_DOORS and fx and T < C and (mask & 10) == 10 and H >= 28:                       # 2026-11-20: a door of a new kind, pasted into the lower storey of a horizontal wall
        import doors_new
        art = doors_new.face(extra); ft = min(face_top[x] for x in fx); r0 = ft + H - 19
        for yy in range(19):
            for xx in range(16):
                if art[yy, xx, 3] and r0 + yy < im.shape[0]: im[r0 + yy, xx] = art[yy, xx]
    if extra in ("window", "uwin", "door", "dooropen", "metaldoor", "blastdoor") + LOCKS and fx and T < C and not ((mask & 5) == 5 and not (mask & 10)):
        ft = min(face_top[x] for x in fx)
        two = H >= 36                                                    # Batch 119: two storeys - the top half is the upper floor
        if extra in ("window", "uwin") and mat == "gothic":
            # a tall pointed stained-glass window (the tracery idea from the CC0 Gothic Window Tileset by mokalux): leaded diamond panes in deep blue, ruby, amber and green, a rose of glass at the head, a stone sill, light glowing behind
            GL = {0: hx("#2a56a8"), 1: hx("#b02a32"), 2: hx("#d8a032"), 3: hx("#2a8a4c"), 4: hx("#36a0ac"), 5: hx("#8a3a9c")}
            LEAD = hx("#121317"); STN = P["gothic"]
            k0, k1, spring = 3, H - 6, 13
            for k in range(k0, k1):
                w = 6.3 if k >= spring else 6.3 * (1 - ((spring - k) / (spring - k0)) ** 1.8)
                for x in range(16):
                    ax = abs(x - 7.5)
                    if ax > w + 1.2: continue
                    if ax > w: im[ft + k, x] = STN[4] if x < 8 else STN[0]; continue                # the stone reveal around the opening
                    if k >= k1 - 1: im[ft + k, x] = STN[3]; continue
                    cell = ((x + k) // 4, (x - k) // 4); lead = (x + k) % 4 == 0 or (x - k) % 4 == 0 or ax > w - 0.9 or abs(x - 7.5) < 0.6
                    if lead: im[ft + k, x] = LEAD; continue
                    col = GL[(cell[0] * 3 + cell[1] * 5 + (1 if k < spring else 0)) % 6 if k >= spring + 5 else (cell[0] + cell[1] * 2) % 6]
                    glow = 1.18 if (x + k) % 5 == 0 else 1.0                                       # a little light coming through
                    im[ft + k, x] = tuple(min(255, int(v * glow)) for v in col[:3]) + (255,)
            for dx in (-1, 0, 1):                                                                    # the rose at the head
                for dy in range(-1, 2): im[ft + 8 + dy, 7 + dx] = hx("#d8b0a0") if (dx, dy) == (0, 0) else hx("#c8584c")
            for x in range(2, 14): im[ft + k1 - 1, x] = STN[4]; im[ft + k1, x] = STN[0]               # the sill
        elif extra in ("window", "uwin") and mat == "stucco":                    # a shop front: one wide pane with a steel frame and a mullion, a glint
            for k in range(6, H - 4):
                for x in range(1, 15):
                    edge = x in (1, 14) or k in (6, H - 5) or x in (7, 8)
                    c = P["steel"][2] if edge else (hx("#4f7c86") if (x - k) % 7 == 0 else hx("#1d3034"))
                    if k == H - 5: c = P["steel"][3]
                    im[ft + k, x] = c
        elif extra in ("window", "uwin"):
            for k0 in ([3] if extra == "uwin" else [3, H // 2 + 3]) if two else [2]:
                boarded = False   # 2026-11-25 (Yan: the wooden windows never made sense): no boards
                for k in range(k0, k0 + 11):
                    for x in range(3, 13):
                        edge = k in (k0, k0 + 10) or x in (3, 12)
                        if edge: c = P["steel"][1]                                 # a stone/concrete frame, not wood
                        elif boarded: c = P["wood"][3] if (k - k0 - 2) % 3 else P["wood"][1]
                        else: c = hx("#1d2629") if (x - k) % 6 else hx("#4f6468")
                        if edge and k == k0 + 10: c = P["steel"][3]         # sill
                        im[ft + k, x] = c
        else:
            pal = P["wood"] if extra in ("door", "dooropen") else P["steel"]
            if extra == "blastdoor":                                     # 2026-11-10 (Yan: "all doors are wooden doors, even a blast door"): a heavy steel double door, thick dark frame, hazard
                top0 = H - 19 if two else 1                              # stripes along the lintel, a seam down the middle, a valve wheel on one leaf, a lamp
                for k in range(top0, H):
                    for x in range(2, 14):
                        frame = x in (2, 13) or k == top0 or k == top0 + 1
                        c = P["steel"][0] if frame else P["steel"][3] if (k % 5 == 0) else P["steel"][2] if x < 8 else P["steel"][1]
                        if x in (7, 8) and not frame: c = P["steel"][0]
                        im[ft + k, x] = c
                for x in range(3, 13): im[ft + top0 + 1, x] = hx("#c8a02a") if (x + 1) % 4 < 2 else hx("#1c1c1c")   # hazard chevrons on the lintel
                cx, cy = 5, ft + (H - 9 if two else H // 2 + 1)
                for dx, dy in ((0, -2), (1, -2), (-1, -1), (2, -1), (-2, 0), (-2, 1), (3, 0), (3, 1), (-1, 2), (2, 2), (0, 3), (1, 3)): im[cy + dy, cx + dx] = P["steel"][4]   # the wheel's rim
                for dx, dy in ((0, 0), (1, 0), (0, 1), (1, 1)): im[cy + dy, cx + dx] = P["steel"][0]
                im[ft + top0 + 3, 11] = hx("#e0503a")                    # a red lamp: sealed
            else:
              for k in range(H - 19 if two else 1, H):                     # a door is one floor tall
                  for x in range(3, 13):
                      edge = x in (3, 12) or k == (H - 19 if two else 1)
                      c = pal[0] if edge else pal[2] if (x % 3) else pal[1]
                      if extra in ("metaldoor",) + LOCKS and not edge: c = pal[3] if k in (5, 12) else pal[2]
                      if mat == "stucco" and extra == "door": c = P["steel"][1] if edge else (hx("#4f7c86") if (x + k) % 6 == 0 else hx("#1d3034"))   # a glass shop door in a steel frame
                      im[ft + k, x] = c
            if extra == "dooropen":     # 2026-11-29 (Yan: doors open the entire wall): an opened door keeps the wall above it; only the door's own opening goes dark, with a sliver of lit floor and the leaf swung against the east jamb
                d0 = H - 19 if two else 1
                for k in range(d0, H):
                    for x in range(3, 13):
                        edge = x in (3, 12) or k == d0
                        im[ft + k, x] = pal[0] if edge else hx("#2a2723") if k >= H - 3 else hx("#0f0d0c")
                for k in range(d0 + 2, H - 1): im[ft + k, 11] = pal[2]
            elif extra != "blastdoor": im[ft + (H - 9 if two else H // 2 + 1), 10] = P["steel"][4] if extra == "door" else P["rust"][3]
            if extra in LOCKS:
                on = extra.endswith("_on"); badge = extra.startswith("badge")
                lamp = hx("#5ee07a") if on else hx("#4aa8ff") if badge else hx("#e0503a")   # green once it's unlocked; blue badge reader; red dead power
                d0 = H - 19 if two else 1                                    # the door's own top row (on a two-storey wall the door is the bottom 19 rows)
                if extra.startswith("keypad"):                              # an amber strip on the lintel and a keypad beside the door: a dark panel, a red/green LED, three rows of pale keys (ref: sci-fi wall panels, CC0 tech-lab tilesets)
                    for x in range(4, 12): im[ft + max(0, d0 - 1), x] = hx("#d09a2a") if not on else hx("#3aa860")
                    for k in range(d0 + 5, d0 + 14):
                        for x in (13, 14): im[ft + k, x] = hx("#14181b")
                    im[ft + d0 + 6, 13] = lamp; im[ft + d0 + 6, 14] = hx("#2a3338")
                    for k in (d0 + 8, d0 + 10, d0 + 12):
                        im[ft + k, 13] = hx("#cfd6d8"); im[ft + k, 14] = hx("#9aa4a8")
                    for k in (d0 + 3, d0 + 4):                              # a small dark window in the door
                        for x in (7, 8): im[ft + k, x] = hx("#10161a")
                elif extra.startswith("steam"):                             # a pressure door: a rust pipe along the lintel with flanges, a gauge on the door, a cold-blue hazard band, and (locked) white steam leaking from the seams
                    for x in range(3, 13): im[ft + max(0, d0 - 2), x] = P["rust"][2]; im[ft + max(1, d0 - 1), x] = P["rust"][1]
                    im[ft + max(0, d0 - 2), 5] = P["rust"][3]; im[ft + max(0, d0 - 2), 10] = P["rust"][3]
                    for x in (7, 8): im[ft + d0 + 3, x] = hx("#e8ecee"); im[ft + d0 + 4, x] = hx("#1a1e22")   # the gauge
                    im[ft + d0 + 4, 7] = lamp
                    for k in range(H - 8, H - 3):
                        for x in range(4, 12): im[ft + k, x] = hx("#7fb6c8") if (x + k) % 4 < 2 else hx("#1c2428")
                    if not on:                                              # steam: three soft puffs (a pale core, a greyer rim) at the door's lower corners and one from the top seam
                        A, Bc = hx("#eef4f5"), hx("#b4c4c8")
                        for (cx, cy) in ((3, H - 3), (12, H - 4), (10, d0 + 1)):
                            for (dx, dy, c) in ((0, 0, A), (1, 0, A), (0, -1, A), (1, -1, Bc), (-1, 0, Bc), (0, 1, Bc), (2, -1, Bc), (1, -2, A), (0, -2, Bc), (-1, -3, Bc), (1, -4, Bc)):
                                x2, y2 = cx + dx, ft + cy + dy
                                if 0 <= x2 < 16 and 0 <= y2 < im.shape[0]: im[y2, x2] = c
                elif badge:                                                   # a blue strip over the door and a card reader beside it (dark box, lit LED, a white slot)
                    for x in range(4, 12): im[ft + 3, x] = hx("#3a7fd0") if not on else hx("#3aa860")
                    for k in range(11, 17):
                        for x in (13, 14): im[ft + k, x] = hx("#1a1e22")
                    im[ft + 12, 13] = lamp; im[ft + 12, 14] = lamp
                    im[ft + 14, 13] = hx("#e8ecee"); im[ft + 14, 14] = hx("#e8ecee")
                else:                                                       # hazard stripes low on the door, a big lamp over it, a lit panel beside it
                    for k in range(H - 9, H - 3):
                        for x in range(4, 12):
                            if (x + k) % 4 < 2: im[ft + k, x] = hx("#c8a02a")
                            else: im[ft + k, x] = hx("#1c1c1c")
                    for k in (2, 3):
                        for x in (7, 8): im[ft + k, x] = lamp
                    for k in range(11, 16):
                        for x in (13, 14): im[ft + k, x] = hx("#1a1e22")
                    im[ft + 12, 13] = lamp; im[ft + 12, 14] = lamp
    if extra == "crack" and fx:
        x = r.randrange(3, 13); ft = face_top.get(x, None)
        if ft is not None:
            for k in range(2, H - 2):
                im[ft + k, x] = P["rock"][0]; x = max(1, min(14, x + r.choice((-1, 0, 0, 1))))
    # inner outline: opaque pixels touching transparency (canvas edges count as "continues"),
    # plus the ground line at the bottom of each face
    al = im[..., 3] > 0; out = im.copy()
    for y in range(C + H):
        for x in range(C):
            if not al[y, x]: continue
            nb = [(x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)]
            if y == C - 1 and mask & 4 and f[y, x]: nb = nb[:3]                  # cap runs on into the south cell
            if any(0 <= nx < C and 0 <= ny < C + H and not al[ny, nx] for nx, ny in nb) or y == C + H - 1 and not (mask & 4 and T >= C):
                out[y, x] = dk(im[y, x])
    for x, ft in face_top.items():
        fb = ft + H - 1 - cuts.get(x, 0)
        if fb < C + H: out[fb, x] = dk(im[fb, x])
        if ft - 1 >= 0 and lip is None and al[ft - 1, x]: out[ft - 1, x] = dk(im[ft - 1, x]) if T < C else out[ft - 1, x]
    # cap/face seam: one dark row so the top reads as a separate plane
    for x, ft in face_top.items():
        if ft < C + H and out[ft, x][3]: out[ft, x] = tuple(int(v * .7) for v in out[ft, x][:3]) + (255,)
    return Image.fromarray(out, "RGBA")

def ruinify(im, seed, maxcut=11):
    """Batch 97 (Yan: "walls look too neat for a decaying building"): a roofless ruin's wall - each column sunk by a ragged
    amount so the top is broken and uneven, the broken edge rough and dark, bricks knocked out of the face, moss at the foot."""
    a = np.array(im); h, w = a.shape[:2]; r = rng(seed)
    cut, c = [], r.randint(2, 7)
    for x in range(w):
        c = max(0, min(maxcut, c + r.choice((-2, -1, 0, 0, 1, 2)) + (3 if r.random() < 0.08 else 0)))
        cut.append(c)
    out = np.zeros_like(a)
    for x in range(w):
        ys = np.where(a[:, x, 3] > 0)[0]
        if len(ys) == 0: continue
        top, bot = ys.min(), ys.max(); k = min(cut[x], max(0, bot - top - 4))
        out[top + k:bot + 1, x] = a[top:bot + 1 - k, x]                  # the column sunk by k: a lower, ragged top
        t = top + k
        out[t, x, :3] = (out[t, x, :3] * 0.55).astype(np.uint8)           # broken edge
        if r.random() < 0.3 and t + 1 <= bot: out[t + 1, x, :3] = (out[t + 1, x, :3] * 0.7).astype(np.uint8)
    for _ in range(r.randint(2, 5)):                                       # knocked-out bricks
        x, y = r.randrange(1, w - 2), r.randrange(h // 2, h - 3)
        for dx in range(2):
            if out[y, x + dx, 3]: out[y, x + dx, :3] = (out[y, x + dx, :3] * 0.45).astype(np.uint8)
    moss = P["moss"]
    for x in range(w):                                                     # moss creeping up from the foot
        ys = np.where(out[:, x, 3] > 0)[0]
        if len(ys) == 0: continue
        for y in range(ys.max() - r.randint(0, 3), ys.max()):
            if r.random() < 0.5: out[y, x, :3] = moss[r.randrange(2)][:3]
    return Image.fromarray(out, "RGBA")

def wear(im, seed, mat):
    """Batch 98 (Yan: "walls look too neat for a decaying building"): an intact wall that has stood thirty years - chips out of
    the top edge, water stains running down from it, plaster fallen off in patches showing the brick, a crack."""
    a = np.array(im); h, w = a.shape[:2]; r = rng(seed); H = MATERIALS[mat][0]
    face0 = h - H
    for _ in range(r.randint(2, 4)):                                       # chips out of the top edge
        x = r.randrange(1, w - 3)
        for dx in range(r.randint(1, 3)):
            ys = np.where(a[:, x + dx, 3] > 0)[0]
            if len(ys): a[ys.min():ys.min() + r.randint(1, 2), x + dx, 3] = 0
    for _ in range(r.randint(2, 4)):                                       # rain stains down the face
        x = r.randrange(w - 1); y0 = face0 + r.randint(0, 2); sw = r.randint(1, 2)
        for y in range(y0, min(h - 1, y0 + r.randint(6, 13))):
            for dx in range(sw):
                if a[y, x + dx, 3]: a[y, x + dx, :3] = (a[y, x + dx, :3] * 0.66).astype(np.uint8)
    if mat == "plaster":                                                   # plaster fallen off: brick underneath
        for _ in range(r.randint(2, 3)):
            x0, y0 = r.randrange(0, w - 6), r.randrange(face0 + 1, h - 6)
            pw, ph = r.randint(4, 6), r.randint(3, 5)
            for y in range(y0, y0 + ph):
                for x in range(x0 + (y - y0) % 2, x0 + pw - (y - y0) % 2):
                    if a[y, x, 3]: a[y, x, :3] = P["brick"][2 if (x + y) % 4 else 1][:3]
    if r.random() < 0.6:                                                   # a crack
        x = r.randrange(2, w - 2)
        for y in range(face0 + 1, min(h - 2, face0 + r.randint(5, H - 3))):
            if a[y, x, 3]: a[y, x, :3] = (a[y, x, :3] * 0.5).astype(np.uint8)
            x = max(1, min(w - 2, x + r.choice((-1, 0, 0, 1))))
    return Image.fromarray(a, "RGBA")

RUBBLE_TOP = {"brick": P["brick"], "wall": P["brick"], "plaster": P["brick"], "plank": P["wood"], "driftwood": DRIFT}
def ruin_wall(mat, mask, cs, key):
    """the cap of a broken wall is exposed core (brick under the plaster, splintered boards), not a clean concrete top"""
    import zlib
    pal = RUBBLE_TOP[mat]
    def rubble_cap(x, y, r):
        v = r.random()
        return pal[1] if v < .3 else pal[2] if v < .7 else pal[3] if v < .9 else P["concrete"][2]
    H, T, organic, cap, face, lip = MATERIALS[mat]
    MATERIALS[mat] = (H, T, organic, rubble_cap, face, None)
    try: im = build(mat, mask, 0, None, cs)
    finally: MATERIALS[mat] = (H, T, organic, cap, face, lip)
    return ruinify(im, zlib.crc32(f"{mat}{key}".encode()), 1 if mask & 1 else 11)   # a run from the north only loses a little, or it breaks apart

def all_tiles():
    """name -> image. w_<mat>_<mask>_<v>; built walls also get _window/_door/_metaldoor/_crack faces"""
    t = {}
    for mat, (H, T, organic, *_r) in MATERIALS.items():
        nv = 3 if organic else 1
        for mask in range(16):
            for v in range(nv): t[f"w_{mat}_{mask}_{v}"] = build(mat, mask, v)
            if organic: continue
            vc = valid_corners(mask)
            for cs in range(16):
                if cs & ~vc: continue
                key = f"{mask}c{cs}" if cs else f"{mask}"
                if cs: t[f"w_{mat}_{key}_0"] = build(mat, mask, 0, None, cs)
                for ex in ("window", "door", "dooropen", "metaldoor", "blastdoor", "crack"): t[f"w_{mat}_{key}_{ex}"] = build(mat, mask, 0, ex, cs)
                if mat in ("concrete", "plaster", "hull", "wall"):          # Boss 2: the lab's lock doors; 2026-11-11: every wall material a lock-and-key dungeon is built of (the ferry's hull, the morgue's and Beta's plaster, the crypts' brick fell back to a plain steel door)
                    for ex in ("badgedoor", "badgedoor_on", "powerdoor", "powerdoor_on", "keypaddoor", "keypaddoor_on", "steamdoor", "steamdoor_on"): t[f"w_{mat}_{key}_{ex}"] = build(mat, mask, 0, ex, cs)
                if H >= 36: t[f"w_{mat}_{key}_uwin"] = build(mat, mask, 0, "uwin", cs)   # Batch 119: an upper-floor window on a plain wall
                if mat in ("wall", "plaster", "plank", "driftwood", "brick"): t[f"w_{mat}_{key}_ruin"] = ruin_wall(mat, mask, cs, key)   # Batch 97
                if mat in NEW_DOOR_MATS and (mask & 10) == 10:
                    for ex in NEW_DOORS: t[f"w_{mat}_{key}_{ex}"] = build(mat, mask, 0, ex, cs)
                if mat in ("wall", "plaster", "plank", "concrete", "gothic", "stucco", "driftwood", "brick", "slab"):   # Batch 98: worn, for intact walls
                    t[f"w_{mat}_{key}_worn"] = wear(build(mat, mask, 0, None, cs), __import__("zlib").crc32(f"worn{mat}{key}".encode()), mat)
    return t

if __name__ == "__main__":
    # preview: a small compound - a room with a door and window, a cliff, a hedge, a junk pile
    import sys
    sys.path.insert(0, "/home/claude/push/ArtSource")
    import ground
    lay = [
        "..........................",
        ".WWWWWWWW.....CCCCC.......",
        ".W......W....CCCCCCC..FF..",
        ".W......n....CCCCCC..FFFF.",
        ".W......W.....CCCC....FF..",
        ".WWWDWWWW.................",
        "..........PPPPPP..JJ......",
        "..........P....P.JJJ......",
        "..KKKK....P....D..J.......",
        "..K..K....PPwPPP..........",
        "..KKdK....................",
        "..........................",
    ]
    mats = {"W": "wall", "C": "cliff", "F": "foliage", "P": "plaster", "J": "junk", "K": "concrete"}
    h, w = len(lay), len(lay[0])
    def cellmat(x, y):
        if not (0 <= x < w and 0 <= y < h): return None
        ch = lay[y][x]
        if ch in mats: return mats[ch]
        if ch in "Dnwd": return "door"
        return None
    def wallish(x, y): return cellmat(x, y) is not None
    g = ground.GROUNDS["grass"](3); fl = ground.GROUNDS["floor"](4)
    can = blank(w * C, h * C + 40)
    for ty in range(0, can.height, 64):
        for tx in range(0, can.width, 64): can.paste(g, (tx, ty))
    for (x0, y0, x1, y1) in ((2, 2, 8, 5), (11, 7, 15, 9), (3, 9, 5, 10)):
        for y in range(y0, y1):
            for x in range(x0, x1): can.paste(fl.crop((0, 0, 16, 16)), (x * C, y * C + 40))
    import random
    for y in range(h):
        for x in range(w):
            m = cellmat(x, y)
            if not m: continue
            mask = sum(b for b, (dx, dy) in ((1, (0, -1)), (2, (1, 0)), (4, (0, 1)), (8, (-1, 0))) if wallish(x + dx, y + dy))
            ch = lay[y][x]
            if m == "door":
                # door: material of a neighbouring wall
                for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                    mm = cellmat(x + dx, y + dy)
                    if mm and mm != "door": base = mm; break
                ex = {"D": "door", "n": "door", "w": "window", "d": "metaldoor"}[ch]
                tile = build(base, mask, 0, ex)
            else:
                organic = MATERIALS[m][2]
                tile = build(m, mask, (x * 7 + y * 3) % 3 if organic else 0)
            Hh = tile.height - C
            can.alpha_composite(tile, (x * C, y * C + 40 - Hh))
    can = can.resize((can.width * 3, can.height * 3), Image.NEAREST)
    can.save("/tmp/claude-0/walls_test.png"); print(can.size, len(all_tiles()))
