"""The Medic's House in Bonfire Village, modelled in Blender (map `perimeter`, tiles 138-146 x 250-257; Yan's pick 2026-12-28: house B). Models and light come from
skin.py; the walls are one model cut a picture a tile (w_at_<x>_<y>, WorldArt.StandingAt), so only THIS stucco house changes. Its chest with the
medic's cross is by place too; the rest of its furniture is modelled here but written by furniture.py, which every map wears.
Run:  python3.11 ArtSource/blender/clinic.py <today's atlas dir>      -> Assets/Resources/Sprites/skin_clinic{.bytes,_n.bytes,_meta.txt}
The houses not picked (A whitewash with the red band, C limewashed brick) are in git at 'Medic's House in Blender: three styles'."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
exec(open(f'{HERE}/skin.py').read().split('# ------------------------------------------------------------ build it all')[0])
from scipy import ndimage

def two(front, top):                                                  # a pale thing's front is lit at 62 %: give it a lighter paint than its top, or it turns grey
    f, t = [tuple(v * 1.3 for v in hx(front))], [hx(top)]
    return lambda p: rnd.choice(t if p.normal.z > .5 else f)
ENAMEL, ENAMEL2 = two('dcdcd0', 'd2d2c6'), two('c2c4b8', 'b4b6aa')
CHIP = rgb('5a3324', '7a4630')
GLASS, GLINT = hx('24383c'), hx('5f8288')
GREEN = two('6f8a78', '7b9482'); GREEN2 = two('5a7264', '647c6c')
BLANKET = rgb('5c6660', '66716a'); OLV = rgb('4f5438', '5a6042', '474c32')
SHEET = two('d6d4c6', 'cfcdbf'); BOTTLE = rgb('6e4a2a', '4a6350', 'bdb8a2', '54707c', '9c9884', '6e4a2a', 'bdb8a2', '7c4238')
BOOKS = rgb('643630', '3f505e', '4c563f', '7c6540', '8c846e', '403d44', '6c4836')
_emit, MIRROR = emit, None
def emit(bm, col, shade=True):                                        # MIRROR = the x to flip a model about (a bed with its head to the east, still lit from the left)
    if MIRROR is not None:
        for v in bm.verts: v.co.x = 2 * MIRROR - v.co.x
        bmesh.ops.reverse_faces(bm, faces=bm.faces[:])
    return _emit(bm, col, shade)
def flat(x0, y, z0, x1, z1, c, t=.3): box(x0, y - t, z0, x1, y, z1, c, shade=False)           # paint on a front
def soft(x0, y0, z0, x1, y1, z1, col, r=1.0, seg=3):                                          # a box with rounded edges
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(x1 - x0, y1 - y0, z1 - z0), verts=bm.verts)
    bmesh.ops.bevel(bm, geom=bm.edges[:], offset=r, segments=seg, affect='EDGES', profile=.5)
    bmesh.ops.translate(bm, verts=bm.verts, vec=((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)); return emit(bm, col)
def cross(x, y, z, r, c, plate=None):
    if plate: flat(x - r - .5, y, z - r - .5, x + r + .5, z + r + .5, plate)
    flat(x - r, y - .3, z - .5, x + r, z + .5, c); flat(x - .5, y - .3, z - r, x + .5, z + r, c)
def bottles(x0, x1, y, z, tall):
    x = x0
    while x < x1 - .4:
        w = rnd.choice((.5, 1, 1)); h = rnd.uniform(.45, 1) * tall
        if rnd.random() < .85: box(x, y, z, min(x + w, x1), y + .8, z + h, tuple(v * 1.35 for v in rnd.choice(BOTTLE)), shade=True)
        x += w + rnd.choice((0, .5))

# ------------------------------------------------------------ furniture: f(x0, x1, y, hi) = left, right, front on the floor, room above it (depth + height)
def med_a(x0, x1, y, hi):                                              # white enamelled steel: glass doors over two drawers, on legs
    d = 4.5; hz = hi - d; m = (x0 + x1) / 2; x0 += .5; x1 -= .5
    for x in (x0 + .5, x1 - 1.5): box(x, y + .5, 0, x + 1, y + 1.5, 2, STEEL[2]); box(x, y + d - 1, 0, x + 1, y + d, 2, STEEL[1])
    box(x0, y + 1.5, 1.5, x1, y + d, hz, ENAMEL2); box(x0, y, 1.5, x1, y + d, 5, ENAMEL)
    box(x0, y, hz - 1.5, x1, y + d, hz, ENAMEL)
    for x in (x0, m - .5, x1 - 1): box(x, y, 5, x + 1, y + d, hz - 1, ENAMEL)
    for a, b in ((x0 + 1, m - .5), (m + .5, x1 - 1)):
        flat(a, y + 1.5, 5, b, hz - 1.5, GLASS)
        for z in (5, 7.5, 10):
            if z < hz - 2.5: box(a, y + .5, z, b, y + 1.4, z + .5, ENAMEL2); bottles(a, b, y + .6, z + .5, 1.8)
        for k in range(3): flat(a + .5 + k * .5, y + .4, 8 + k * .5, a + 1 + k * .5, 8.5 + k * .5, GLINT, .1)
        flat(a, y, 2.5, b, 3, hx('6e7068')); flat((a + b) / 2 - .5, y, 3.5, (a + b) / 2 + .5, 4, STEEL[1])
    flat(m - 1, y, 8, m - .5, 9.5, STEEL[1]); flat(m + .5, y, 8, m + 1, 9.5, STEEL[1])
    for x, z in ((x0, 3), (x0 + .5, 2), (x1 - 1, 1.5), (x1 - .5, 6), (x0, hz - 2)): flat(x, y, z, x + .5, z + rnd.choice((.5, 1)), rnd.choice(CHIP))
    box(x0 + 2, y + 1.5, hz, x0 + 6, y + 3.5, hz + 1, hx('8a7450')); box(x0 + 8, y + 2, hz, x0 + 9.5, y + 3.5, hz + 1.5, ENAMEL2)
def med_b(x0, x1, y, hi):                                              # an old apothecary cupboard: painted wood, glass on top, a chest of small drawers under
    d = 4.5; hz = hi - d; m = (x0 + x1) / 2
    box(x0 + .5, y + 1.5, 0, x1 - .5, y + d, hz - .5, GREEN2); box(x0 + .5, y, 0, x1 - .5, y + d, 6, GREEN); box(x0, y - .5, 6, x1, y + d, 6.5, WOOD[3])
    for r in range(2):
        for c in range(4):
            a = x0 + 1 + c * 3.5; z = 1 + r * 2.5; box(a, y - .3, z, a + 3, y, z + 2, two('7f9a86', '8aa492')); flat(a + 1, y - .3, z + .5, a + 2, z + 1, hx('d8c48a')); flat(a, y - .3, z, a + 3, z + .3, hx('33443a'))
    for a, b in ((x0 + 1.5, m - .5), (m + .5, x1 - 1.5)):
        flat(a, y + 1.4, 7, b, hz - 1.5, GLASS)
        for z in (6.5, 9.5): bottles(a, b, y + .5, z, 2.2); box(a, y + .5, z - .5, b, y + 1.2, z, WOOD[2])
    for x in (x0 + .5, m - .5, x1 - 1.5): box(x, y + .4, 6.5, x + 1, y + d, hz - .5, GREEN)
    box(x0 + .5, y + .4, hz - 1.5, x1 - .5, y + d, hz - .5, GREEN); box(x0, y, hz - .5, x1, y + d, hz, GREEN)
    for x, z in ((x0 + .5, 9), (x1 - 1, 8), (x0 + 1, 0), (x1 - 2, .5)): flat(x, y + .3, z, x + .5, z + 1, WOOD[2])
def shelf_a(x0, x1, y, hi):                                            # a dark bookcase, books leaning, a jar, ledgers on top
    d = 4; hz = hi - d - 1; x0 += .5; x1 -= .5
    box(x0, y + 2, 0, x1, y + d, hz, WOOD[0])
    for x in (x0, x1 - 1): box(x, y, 0, x + 1, y + d, hz, WOOD[2])
    n = 4; st = (hz - 1.5) / n
    for k in range(n):
        z = 1 + k * st; box(x0 + 1, y + .3, z - .5, x1 - 1, y + 2, z, WOOD[3]); x = x0 + 1
        while x < x1 - 1.4:
            if rnd.random() < .12: x += 1; continue
            w = rnd.choice((.5, 1, 1)); h = st - 1 - rnd.choice((0, 0, .5, 1)); c = tuple(v * 1.3 for v in rnd.choice(BOOKS))
            box(x, y + .7, z, x + w, y + 2, z + h, c)
            if w == 1 and rnd.random() < .5: flat(x, y + .7, z + h - 1, x + 1, z + h - .5, hx('c0a868'))
            x += w
    box(x0 - .5, y - .5, hz, x1 + .5, y + d, hz + 1, WOOD[3]); box(x0, y, 0, x1, y + 1, .5, WOOD[1])
    box(x0 + 1.5, y + 1, hz + 1, x0 + 5, y + 3, hz + 1.5, BOOKS[1]); box(x0 + 2, y + 1.3, hz + 1.5, x0 + 5, y + 3, hz + 2, BOOKS[0])
def shelf_b(x0, x1, y, hi):                                            # open steel rack: folders, card boxes, enamel tins
    d = 4; hz = hi - d; x0 += .5; x1 -= .5
    box(x0 + .5, y + d - .3, 1, x1 - .5, y + d, hz, hx('23282a'))
    n = 4; st = (hz - 1) / n
    for k in range(n + 1):
        z = 1 + k * st; box(x0, y, z - .5, x1, y + d, z, STEEL[3])
        if k == n: break
        x = x0 + 1
        while x < x1 - 2:
            t = rnd.random()
            if t < .45: w = 1; [box(x + i, y + .8, z, x + i + 1, y + 3, z + st - 1.2, tuple(v * 1.35 for v in rnd.choice(rgb('7a6a48', '8c8468', '4a5c66', '6e3a30')))) for i in range(3) if x + i + 1 <= x1 - 1]; [flat(x + i, y + .8, z + 1, x + i + .5, z + 2, hx('d0cbb4')) for i in range(3) if x + i + 1 <= x1 - 1]; x += 3.5
            elif t < .8: w = min(4, x1 - 1 - x); box(x, y + .6, z, x + w, y + 3, z + st - 1.6, tuple(v * 1.3 for v in hx('9a7a50'))); flat(x + .5, y + .6, z + .5, x + w - 1, z + 1.5, hx('b8a888')); x += w + .5
            else: box(x, y + 1, z, x + 2, y + 3, z + 2, ENAMEL); flat(x, y + 1, z + 1.5, x + 2, z + 2, hx('38506a')); x += 2.5
    for x in (x0, x1 - 1): box(x, y - .2, 0, x + 1, y + .5, hz + .5, STEEL[4]); box(x, y + d - .5, 0, x + 1, y + d, hz + .5, STEEL[2])
def chest_a(x0, x1, y, hi):                                            # an army field medical chest: olive, steel corners, a painted white cross
    d = 6; hz = hi - d; x0 += .5; x1 -= .5; m = (x0 + x1) / 2
    box(x0, y, .5, x1, y + d, hz - 2, OLV); box(x0, y, hz - 1.5, x1, y + d, hz, OLV[1], bev=.5); box(x0 + .3, y + .3, hz - 2.2, x1 - .3, y + d, hz - 1.4, STEEL[0])
    for x in (x0, x1 - 1.5):
        for z in (.5, hz - 1.5): box(x - .2, y - .3, z, x + 1.7, y + 1, z + 1.5, STEEL[3])
        box(x, y + d - 1.5, hz - .5, x + 1.5, y + d + .1, hz + .2, STEEL[3])
    for x in (x0 + 3, x1 - 4): box(x, y - .4, hz - 3, x + 1, y, hz - 1, STEEL[4])
    cross(m, y, 3.2, 1.5, hx('d8d4c0')); cross_top = [box(m - 2, y + d / 2 - .5, hz, m + 2, y + d / 2 + .5, hz + .1, hx('cfcbb8')), box(m - .5, y + 1, hz, m + .5, y + d - 1, hz + .1, hx('cfcbb8'))]
    for x in (x0 + 2, x1 - 5): box(x, y - .5, 1.5, x + 3, y, 2, WOOD[1])
def chest_b(x0, x1, y, hi):                                            # a wooden trunk: boards, iron straps, a folded blanket on the lid
    d = 6; hz = hi - d - 1; x0 += .5; x1 -= .5
    for k in range(3): box(x0, y, .3 + k * (hz - 2) / 3, x1, y + d, (k + 1) * (hz - 2) / 3, WOOD[2:4], bev=.2)
    for k in range(3): box(x0 - .3, y - .3 + k * 2.1, hz - 1.8, x1 + .3, y + 1.7 + k * 2.1, hz, WOOD[3:], bev=.2)
    for x in (x0 + 2.5, x1 - 3.5): box(x, y - .5, 0, x + 1, y + .2, hz + .2, STEEL[1]); box(x, y - .3, hz, x + 1, y + d, hz + .3, STEEL[2])
    box((x0 + x1) / 2 - 1, y - .6, hz - 3, (x0 + x1) / 2 + 1, y, hz - 1, STEEL[3]); flat((x0 + x1) / 2 - .25, y - .6, hz - 2.5, (x0 + x1) / 2 + .25, hz - 2, STEEL[0])
    soft(x0 + 5, y + 1, hz + .1, x1 - 5, y + d - 1, hz + 1.6, BLANKET[1], .5, 2); flat(x0 + 5.5, y + 1, hz + .6, x1 - 5.5, hz + .9, hx('8d9a92'))
def sink_a(x0, x1, y, hi):                                             # an enamel basin let into a painted cupboard, tiles behind, a brass tap
    d = 7; hz = hi - d - 3; x0 += .5; x1 -= .5; m = (x0 + x1) / 2
    box(x0 + .5, y + .5, .0, x1 - .5, y + d, hz - 1, WOOD[1])
    for a, b in ((x0 + .5, m - .25), (m + .25, x1 - .5)): box(a, y, 1, b, y + .6, hz - 1, GREEN, bev=.2); box(a + 1, y - .1, 2, b - 1, y, hz - 2, GREEN2)
    flat(m - 1.5, y, hz - 4, m - 1, hz - 3, STEEL[4]); flat(m + 1, y, hz - 4, m + 1.5, hz - 3, STEEL[4])
    box(x0, y - .3, hz - 1, x1, y + d, hz, WOOD[4])
    box(m - 5.5, y + .7, hz, m + 5.5, y + d - .8, hz + .5, ENAMEL, bev=.2); box(m - 4.5, y + 1.6, hz + .5, m + 4.5, y + d - 1.7, hz + .55, hx('80837a')); box(m - 4.5, y + 3.6, hz + .55, m + 4.5, y + d - 1.7, hz + .6, hx('5f625b')); box(m - .5, y + 2.6, hz + .6, m + .5, y + 3.1, hz + .65, hx('2a2c2a'))
    for k in range(6): box(x0 + k * (x1 - x0) / 6 + .25, y + d - .5, hz, x0 + (k + 1) * (x1 - x0) / 6 - .1, y + d, hz + 3, ENAMEL)
    box(x0, y + d - .3, hz, x1, y + d - .1, hz + 2.9, hx('6a6c64')); rod((m, y + d - .8, hz + 2.2), (m, y + 3.6, hz + 2.2), .5, hx('b08a48'), 6); rod((m, y + 3.7, hz + 2.4), (m, y + 3.7, hz + 1.2), .5, hx('b08a48'), 6)
    box(x1 - 2.5, y + 1, hz, x1 - 1, y + 2.5, hz + 1, hx('b89a5a')); box(x0 + .5, y + 1, hz, x0 + 1.5, y + 2, hz + 2, hx('476a80'))
def sink_b(x0, x1, y, hi):                                             # a washstand: a cast enamel basin on iron legs, the pipe and a bucket under it, a mirror over it (8 px taller)
    d = 7; hz = 9; x0 += 1; x1 -= 1; m = (x0 + x1) / 2
    for x in (x0 + .5, x1 - 1.5):
        box(x, y + 1, 0, x + 1, y + 2, hz - 2, STEEL[1]); box(x, y + d - 1, 0, x + 1, y + d, hz - 2, STEEL[0])
    box(x0 + .5, y + 1.2, 2.5, x1 - .5, y + 1.8, 3, STEEL[1])
    rod((m, y + 4, hz - 2), (m, y + 4, 3), .7, STEEL[3], 8); rod((m, y + 4, 3.3), (m, y + d, 3.3), .7, STEEL[3], 8)
    cyl(x0 + 4, y + 3, 0, 3.6, 2, STEEL[3], 14, ry=1.5); cyl(x0 + 4, y + 3, 3.6, 3.7, 1.5, STEEL[0], 14, ry=1); cyl(x0 + 4, y + 3, 2.2, 2.7, 2.1, STEEL[4], 14, ry=1.6)
    soft(x0, y, hz - 3, x1, y + d, hz, ENAMEL, 1.2); box(x0 + 1.5, y + 1.4, hz, x1 - 1.5, y + d - 2, hz + .1, hx('83867d'), bev=0); box(x0 + 1.5, y + 3.2, hz + .1, x1 - 1.5, y + d - 2, hz + .15, hx('5d6059')); box(m - .5, y + 2.2, hz + .2, m + .5, y + 2.7, hz + .3, hx('2a2c2a'))
    box(x0, y + d - .6, hz - .5, x1, y + d, hz + 2.5, ENAMEL)
    for dx, c in ((-2, 'a04038'), (2, '3a5c80')): rod((m + dx, y + d - .6, hz + 1.5), (m + dx, y + d - 2, hz + 1.5), .5, STEEL[4], 6); flat(m + dx - .5, y + d - 2, hz + 1, m + dx + .5, hz + 1.5, hx(c))
    rod((m, y + d - .6, hz + 1.7), (m, y + 3.6, hz + 1.7), .5, STEEL[4], 6)
    flat(x0 + .5, y, hz - 2.5, x0 + 1, hz - 1.5, CHIP[0]); flat(x1 - 2, y, hz - 3, x1 - 1, hz - 2.5, CHIP[1])
    z = hz + 5; box(m - 4, y + d - .3, z, m + 4, y + d + .3, z + 7, WOOD[2]); flat(m - 3.5, y + d - .3, z + .5, m + 3.5, z + 6.5, hx('7d959a'))
    for k in range(5): flat(m - 2.5 + k * .5, y + d - .6, z + 2 + k * .5, m - 1.5 + k * .5, z + 2.5 + k * .5, hx('b8ccce'), .1)
    box(m - 4.5, y + d - 1.5, z - 1, m + 4.5, y + d + .3, z - .5, WOOD[4]); box(m + 2, y + d - 1.2, z - .5, m + 3, y + d - .2, z + 1, hx('c8c2a4')); box(m - 3.5, y + d - 1.2, z - .5, m - 2.5, y + d - .2, z + .5, hx('476a80'))
def fridge_a(x0, x1, y, hi):                                           # one door, cream, rounded shoulders, a long lever, rust round the foot
    d = 5; hz = hi - d; c, c2 = two('d6cfb4', 'cbc4aa'), two('c2ba9e', 'b8b196')
    for x in (x0 + 1, x1 - 2): box(x, y + .5, 0, x + 1, y + 2, 1.5, STEEL[0])
    soft(x0, y + .8, 1, x1, y + d, hz, c2, 1.4); soft(x0, y, 2, x1, y + 2, hz - .3, c, 1.3)
    box(x1 - 2.5, y - .8, 7.5, x1 - 1.5, y, 11.5, STEEL[4]); flat(x1 - 2.5, y - .8, 7.5, x1 - 1.5, 8, STEEL[2])
    flat(x0 + 2, y, hz - 3.5, x0 + 5, hz - 3, STEEL[2]); flat(x0 + 1.5, y, 4.5, x1 - 1.5, 5, tuple(v * .8 for v in hx('c2ba9e')))
    for x, z, w in ((x0 + .5, 2.5, 1.5), (x0 + 1, 3, .5), (x1 - 2, 2.5, 1), (x1 - 1, 3.5, .5), (x0 + .5, 9, .5)): flat(x, y, z, x + w, z + .5, rnd.choice(CHIP))
    box(x0 + 2.5, y + 2, hz, x0 + 6.5, y + 4, hz + 1.2, hx('8a7450')); box(x1 - 4, y + 2.5, hz, x1 - 2.5, y + 4, hz + 1.7, hx('54765e'))
def fridge_b(x0, x1, y, hi):                                           # two doors, pale blue, a little freezer on top, notes held by a magnet
    d = 5; hz = hi - d; c, c2 = two('9db4b4', '93abab'), two('86a0a0', '7d9696')
    for x in (x0 + 1, x1 - 2): box(x, y + .5, 0, x + 1, y + 2, 1.5, STEEL[0])
    soft(x0, y + .8, 1, x1, y + d, hz, c2, 1.0); box(x0 + .5, y + .4, 1.5, x1 - .5, y + 1, hz - .5, hx('3c4a4a'))
    soft(x0, y, 1.5, x1, y + 1.6, 9.7, c, .8); soft(x0, y, 10.3, x1, y + 1.6, hz - .2, c, .8)
    for a, b in ((6, 9), (10.8, 12.5)): box(x0 + 1, y - .7, a, x0 + 2, y, b, STEEL[4])
    flat(x0 + 5, y, 5, x0 + 8, 8.5, hx('d6cfb2')); flat(x0 + 5.5, y - .3, 7, x0 + 7.5, 7.3, hx('6a6650'), .1); flat(x0 + 5.5, y - .3, 6, x0 + 7, 6.3, hx('6a6650'), .1); flat(x0 + 6, y - .3, 8, x0 + 7, 8.5, hx('a03c30'))
    for x, z, w in ((x0 + 1, 2, 1), (x1 - 2, 2, 1.5), (x1 - 1, 2.5, .5), (x1 - 1.5, 10.5, .5)): flat(x, y, z, x + w, z + .5, rnd.choice(CHIP))
WOOL = rgb('6a6a45', '65653f'); TICK = two('cdc6ae', 'c6bfa6'); IRONW = rgb('34393c', '3b4144')
def cloth(x0, x1, y0, y1, zhem, ztop, col, seed, sag=.5):
    """A blanket lying on a bed: its front edge hangs from ztop down to an uneven hem, the rest lies soft over the mattress. No straight ribs: only low broad folds."""
    nx = round((x1 - x0) * 2); path = [(y0, zhem + k * (ztop - .7 - zhem) / 5) for k in range(6)] + [(y0 + .25, ztop - .25), (y0 + .7, ztop)]
    path += [(y, ztop) for y in np.arange(y0 + 1.2, y1 + .01, .5)]; ny = len(path) - 1; n = field(nx + 1, ny + 1, 6, seed)
    P = np.zeros((ny + 1, nx + 1, 3)); P[..., 0] = x0 + np.arange(nx + 1) / 2; hem = field(nx + 1, 2, 5, seed + 3)[0]
    for j, (y, z) in enumerate(path): P[j, :, 1] = y - (.35 * n[j] if j < 6 else 0); P[j, :, 2] = z + (sag * 1.6 * (n[j] - .5) if j > 6 else 0) + (.9 * (hem - .5) if j == 0 else 0)
    base = np.array(col[0]) * (1 + .16 * (field(nx, ny, 5, seed + 1) - .5))[..., None]; base[:6] *= 1.18                      # the hanging side gets little light: woven a touch paler
    base[0] *= .8; sheet(P, base, np.ones((ny, nx), bool))
def cot_a(x0, x1, y, hi):                                              # a ward cot: a dark iron frame on four legs, a striped mattress, a plump pillow, a wool blanket turned back
    d = 7; x0 += .5; x1 -= .5
    box(x0 + .5, y + d - .6, 2, x1 - .5, y + d, 2.8, IRONW[0])                                                      # far rail
    for x in (x0 + 5.5, x0 + 11.5): box(x, y + .3, 2.0, x + .5, y + d, 2.4, IRONW[0])                               # the slats
    soft(x0 + .8, y + .3, 2.8, x1 - .8, y + d - .3, 5, TICK, .8, 2)                                                 # the mattress
    for k in range(9): x = x0 + 2 + k * 1.9; box(x, y + .15, 3.2, x + .5, y + .35, 4.6, hx('7d8a96'), shade=False)  # its ticking
    box(x0, y, 2, x1, y + .5, 2.8, IRONW)                                                                           # near rail
    soft(x0 + 1.2, y + 1.1, 4.7, x0 + 4.9, y + d - 1, 6.5, two('e4e0d0', 'dcd8c8'), 1.0, 3); box(x0 + 4.9, y + 1.3, 5, x0 + 5.2, y + d - 1.2, 5.1, hx('8f8a78'))
    cloth(x0 + 6.5, x1 - 1.6, y - .2, y + d - .4, 2.2, 5.5, WOOL, 41)
    soft(x0 + 6, y - .4, 3.2, x0 + 7.6, y + d - .4, 5.9, two('8f8c62', '8a875c'), .5, 2)                            # turned back at the chest: its paler inside
    for x, h in ((x0 - .3, 7.5), (x1 - .7, 6)):                                                                       # head and foot
        for yy in (y - .3, y + d - .7): box(x, yy, 0, x + 1, yy + 1, h, IRONW)
        box(x, y - .3, h - 1, x + 1, y + d + .3, h, rgb('565d60', '5d6467')); box(x + .2, y + 3, 3, x + .8, y + 3.5, h - 1, IRONW[0])
def cot_a_w(x0, x1, y, hi):
    global MIRROR
    MIRROR = (x0 + x1) / 2; cot_a(x0, x1, y, hi); MIRROR = None
def cot_a_n(x0, x1, y, hi):                                            # the same cot with its head to the north, seen from the foot
    d = 13; x0 += .5; x1 -= .5
    def end(yy, h):
        for x in (x0, x1 - 1): box(x, yy, 0, x + 1, yy + 1, h, IRONW)
        box(x0, yy, h - 1, x1, yy + 1, h, rgb('565d60', '5d6467')); box(x0, yy + .2, 2, x1, yy + .8, 2.8, IRONW)
        for k in range(1, 4): x = x0 + k * (x1 - x0 - .5) / 4; box(x, yy + .2, 2.8, x + .5, yy + .7, h - 1, IRONW)
    end(y + d - 1, 9)
    soft(x0 + .5, y + .8, 2.8, x1 - .5, y + d - 1, 5, TICK, .8, 2)
    for k in range(5): x = x0 + 1.5 + k * 1.9; box(x, y + .65, 3.2, x + .5, y + .85, 4.6, hx('7d8a96'), shade=False)
    soft(x0 + 1.8, y + d - 5, 4.7, x1 - 1.8, y + d - 1.4, 6.5, two('e4e0d0', 'dcd8c8'), 1.0, 3)
    cloth(x0 + .2, x1 - .2, y + 1.8, y + d - 5.6, 5.2, 5.6, WOOL, 43)
    soft(x0 + .1, y + d - 6.6, 5, x1 - .1, y + d - 5.2, 6, two('8f8c62', '8a875c'), .4, 2)
    end(y, 6)
def cot_b(x0, x1, y, hi):                                              # a folding camp bed: canvas on crossed wooden legs, a rolled coat for a pillow, an olive blanket kicked aside
    d = 6.5; x0 += .5; x1 -= .5
    for x in (x0 + 2, (x0 + x1) / 2 - 1.5, x1 - 5): rod((x, y + .5, 0), (x + 3, y + .5, 3.2), .5, WOOD[3], 6); rod((x + 3, y + .8, 0), (x, y + .8, 3.2), .5, WOOD[2], 6)
    for yy in (y, y + d - 1): box(x0, yy, 3, x1, yy + 1, 4, WOOD[4])
    box(x0 + .5, y + .7, 3.4, x1 - .5, y + d - .7, 3.9, two('a09a7a', '99936f'))
    soft(x0 + .8, y + 1, 3.8, x0 + 3.8, y + d - 1, 5.4, hx('6a5a44'), .8, 2); box(x0 + 2, y + .9, 3.9, x0 + 2.5, y + d - .9, 5.5, hx('3e3428'))
    soft(x0 + 8, y - .2, 2.4, x1 - 1.5, y + d - 1.2, 4.7, OLV, .5, 2)
    for k in range(3): box(x0 + 9.5 + k * 2, y + .4, 4.7, x0 + 10 + k * 2, y + d - 2, 4.85, OLV[2], rot=.12 * (k - 1))
    box(x1 - 4.5, y - .3, 2.5, x1 - 3.5, y + d - 1.2, 4.8, hx('8a8a62'))

PIECES = {'p_medcabinet_0': med_b, 'p_bookshelf_0': shelf_b, 'p_kitchensink_0': sink_b, 'p_fridge_0': fridge_b, 'p_cot_e_0': cot_a, 'p_cot_w_0': cot_a_w, 'p_cot_0': cot_a_n}      # the other model of each (med_a ...) is one word away
ROOM = {sink_b: 14, cot_a: 6, cot_a_w: 6, cot_a_n: 7, shelf_a: 1, med_a: 1, fridge_a: 1, cot_b: 0}   # map px a model stands taller than today's canvas
def soft_shadow(c, n, reach=4, dark=.26):
    """The furniture's one shadow: down and to the right at the foot, fading out. The game would paint its own 50 % patch under it as well: piece() shrinks that to a pixel behind the foot
    (not to nothing: the flashlight only casts shadows from things that have one)."""
    a = c[..., 3] > .5; h, w = a.shape; pa = np.pad(a, ((0, reach * 2), (0, reach))); al = np.zeros(pa.shape)
    for k in range(1, reach * 2 + 1): al = np.maximum(al, np.roll(np.roll(pa, k, 0), k // 2, 1) * dark * (1 - (k - 1) / (reach * 2)))
    foot = np.nonzero(a.any(1))[0].max(); al[pa] = 0; al[:max(0, foot - reach * 3)] = 0
    out = np.pad(c, ((0, reach * 2), (0, reach), (0, 0))); out[..., 3] = np.where(pa, out[..., 3], al); out[~pa, :3] = 0
    nn = np.pad(n, ((0, reach * 2), (0, reach), (0, 0))); nn[~pa] = (.5, .5, 1, 1); return out, nn
SIDE = {}                                                               # and how much wider, each side
def piece(name, f):
    """Like skin.py's sprite(), with room above today's canvas. The ground point stays where it is, so nothing moves on the map."""
    global PROP
    x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]; up = ROOM.get(f, 0) + 1; rx = SIDE.get(f, 0)
    t = today(name)[..., 3] > 127; ys, xs = np.nonzero(t); mw, mh = w / 2 + 2 * rx, h / 2 + up
    clear(); rnd.seed(zlib.crc32(name.encode())); PROP = True
    f(rx + xs.min() / 2, rx + (xs.max() + 1) / 2, (h - ys.max() - 1) / 2, (ys.max() + 1 - ys.min()) / 2)
    col, nr, z, a = render(mw, mh, 2); PROP = False
    assert not a[0].any(), f'{name} {f.__name__} touches the top of its canvas'
    c, n = finish(col, nr, z, a, seed=zlib.crc32(name.encode()) % 9999, rim=.5, ao=False, grain=2, grime=.7)
    c, n = soft_shadow(c, n); PACK.append((name, c, n, (c.shape[1], c.shape[0], pvx + rx * 2, pvy + up * 2, 1, 1, 0, 0, tall, 2)))

# ------------------------------------------------------------ the house: one model, 11 x 11 tiles round it, then cut per tile
HX, HY, TW, TH = 138, 250, 9, 8                                          # its north-west tile and size
WALLH, HALF = 28, 5                                                      # one storey, 10 px thick, as every built wall (ArtSource/world/walls.py)
WINDOWS, DOOR = (2, 6), 4                                                # tiles along the north wall / the south wall
def field(w, h, cell, seed):
    g = np.random.default_rng(seed).random((h // cell + 3, w // cell + 3)); f = ndimage.zoom(g, cell, order=3)[:h, :w]; return f
def sheet(P, tone, keep):
    """A surface from a grid of points P[j, i] = (x, y, z), one flat colour a cell."""
    J, I = np.nonzero(keep); bm = bmesh.new(); V = {}
    def v(j, i):
        if (j, i) not in V: V[j, i] = bm.verts.new(P[j, i])
        return V[j, i]
    for j, i in zip(J.tolist(), I.tolist()): bm.faces.new((v(j, i), v(j, i + 1), v(j + 1, i + 1), v(j + 1, i)))
    cols = [tuple(c) for c in tone[J, I]]; emit(bm, lambda p: cols[p.index])
GAIN = 1.42                                                              # an upright face gets 62 % of the light: painted lighter, so it reads as the same plaster as the top
def face(x0, x1, y, holes, seed, broken):
    """An upright wall from x0 to x1 facing you at y: a grid of half map px cells whose depth and paint make the plaster, the bricks and the bands."""
    nx, nz = round((x1 - x0) * 2), WALLH * 2; X = x0 + np.arange(nx) / 2 + .25; Z = np.arange(nz) / 2 + .25
    r = np.random.default_rng(seed); big = field(nx, nz, 16, seed); mid = field(nx, nz, 5, seed + 1); fine = r.random((nz, nx))
    XX, ZZ = np.meshgrid(X, Z)
    course = np.floor(ZZ / 2.5).astype(int); bx = (XX + (course % 2) * 2.75) % 5.5; bz = ZZ % 2.5
    joint = (bz < .5) | (bx < .5); bid = (course * 131 + np.floor((XX + (course % 2) * 2.75) / 5.5).astype(int) * 17) % 97
    brick = np.array([hx(c) for c in ('8d6a56', '9a7760', '7f5e4c', 'a5836a')])[bid % 4]; brick = np.where(joint[..., None], np.array(hx('c2b89f')), brick)
    # the village clinic: whitewash over, blue-green oil paint to shoulder height with a thin dark line, worn through where people rub past
    tone = np.array(hx('e0dac6')) * (1.0 + .10 * (big - .5) + .07 * (mid - .5))[..., None]; depth = .35 * mid
    low = ZZ < 13; tone[low] = (np.array(hx('5f8a86')) * (1.12 + .22 * (big - .5) + .14 * (mid - .5))[..., None])[low]
    worn = low & (mid * .75 + fine * .25 > .74); tone[worn] = np.array(hx('b3ad98')); tone[(ZZ >= 13) & (ZZ < 13.5)] = np.array(hx('6d3a30'))
    rough = np.zeros((nz, nx), bool)                                      # broken = the few places the plaster has come off, (x, z, half width, half height): edges follow whole bricks here and there
    for cx, cz, rx, rz in broken:
        xb = np.where(bid % 3 == 0, np.floor((XX + (course % 2) * 2.75) / 5.5) * 5.5 - (course % 2) * 2.75 + 2.75, XX); q = (np.abs(xb - cx) / rx) ** 2.4 + (np.abs(ZZ - cz) / rz) ** 2.4
        rough |= q + 1.5 * (big - .5) + .7 * (mid - .5) < 1
    bare = rough; depth[bare] = .3; lip = ndimage.binary_dilation(bare) & ~bare; tone[lip] = np.array(hx('b5ab95'))
    foot = ZZ < 2; tone[foot] = np.array(hx('6f6c62')); depth[foot] = -.4
    tone = np.where(bare[..., None], brick, tone); depth = np.where(bare & joint, depth + .3, depth)
    streak = np.zeros((nz, nx), bool)                                    # rain and damp: thin runs down from the top, darker toward the foot
    for _ in range(nx // 22):
        i = r.integers(1, nx - 1); L = r.integers(8, 26); streak[nz - 6 - L:nz - 6, i] = True
    tone = np.where(streak[..., None], tone * .82, tone); tone *= (1 - .22 * np.clip(1 - ZZ / 5, 0, 1))[..., None]; tone[ZZ > 27] *= .62; tone[(ZZ > 26.5) & (ZZ <= 27)] *= .8
    moss = (ZZ < 1.2 + 3 * (big - .45)) & (fine > .45); tone[moss] = np.array(hx('56663c')) * 1.1
    tone = tone * np.where(fine > .97, .86, 1.0)[..., None]
    D = np.pad(depth, ((0, 1), (0, 1)), mode='edge'); P = np.zeros((nz + 1, nx + 1, 3)); P[..., 0] = x0 + np.arange(nx + 1) / 2; P[..., 2] = (np.arange(nz + 1) / 2)[:, None]; P[..., 1] = y + D
    keep = np.ones((nz, nx), bool)
    for a, b, za, zb in holes: keep &= ~((XX > a) & (XX < b) & (ZZ > za) & (ZZ < zb))
    sheet(P, np.minimum(tone * GAIN, 1.5), keep)
def window(cx, y):                                                      # seen from the room
    a, b, z0, z1 = cx - 5.5, cx + 5.5, 10, 23
    fr = two('5d86a0', '6b94ae')
    box(a, y + 2, z0, b, y + 3, z1, hx('0f1a1e'), shade=False)
    pane = hx('3f4d51')                                                   # neither day nor night: dull old glass with a faint reflection, so it is right at any hour (the night darkens it like the wall)
    flat(a, y + 2, z0, b, z1, pane)
    for k in range(7): flat(cx - 4 + k * .5, y + 1.6, z0 + 3 + k, cx - 3 + k * .5, z0 + 4 + k, tuple(min(1, v * 1.35) for v in pane), .1)
    for x in (a, b - 1): box(x, y - .3, z0, x + 1, y + 2, z1, fr)
    box(a, y - .3, z1 - 1, b, y + 2, z1, fr); box(a, y - .3, z0, b, y + 2, z0 + 1, fr); box(cx - .5, y + .6, z0, cx + .5, y + 2, z1, fr); box(a, y + .8, z1 - 5, b, y + 2, z1 - 4.5, fr)
    for k in range(20): box(a + 1 + k * .45, y + .9 + (k % 2) * .3, z0 + 1, a + 1.45 + k * .45, y + 1.6, z0 + 6, two('d8d2ba', 'd8d2ba') if k % 4 else two('b4ae98', 'b4ae98'))     # a half curtain on a string
    box(a - 1, y - 1.8, z0 - 1.2, b + 1, y + 1, z0, two('cfc8b2', 'd8d2bc'))                                          # the sill
    box(cx + 1.5, y - 1.5, z0, cx + 3.5, y - .2, z0 + 1.8, hx('a85a3c'))  # someone lives here: a geranium in a pot
    for _ in range(9): rock(cx + 2.5 + rnd.uniform(-1.4, 1.4), y - .8, z0 + 2.8 + rnd.uniform(-.7, 1.2), .7, .5, .6, rgb('4a6a3a', '5a7c44', '3d5932'), sub=0)
    for _ in range(3): rock(cx + 2.5 + rnd.uniform(-1.2, 1.2), y - 1.4, z0 + 3.4 + rnd.uniform(-.4, 1), .5, .4, .45, rgb('c0483c'), sub=0)
def housedoor(cx, y, opened):                                            # a joiner's door in the window's blue: a pane of glass over two panels, a cross on a plate above
    a, b, h = cx - 5, cx + 5, 18.5; l, r = a + 1, b - 1; c, c2 = two('5d86a0', '5d86a0'), two('476c84', '476c84'); fr = two('4a7088', '5a809a')
    for x in (a, b - 1): box(x, y - .6, 0, x + 1, y + 3, h, fr)
    box(a - .5, y - .8, h - 1.2, b + .5, y + 3, h, fr)
    if not opened:
        box(l, y + .5, .5, r, y + 1.5, h - 1.2, c)
        flat(l + 1, y + .5, 11, r - 1, 16, hx('2a4048')); flat(cx - .25, y + .3, 11, cx + .25, 16, hx('6f98b2'))
        for k in range(4): flat(l + 1.5 + k * .5, y + .2, 12 + k * .5, l + 2 + k * .5, 13 + k * .5, hx('7d9aa2'), .1)
        for u, v in ((l + 1, cx - .5), (cx + .5, r - 1)): box(u, y + .2, 2, v, y + .5, 9.5, c2)
        box(r - 1.5, y - .6, 8, r - .7, y + .5, 9.5, hx('c09a4c'))
    else:                                                                # swung into the room against the west jamb: its narrow, foreshortened face; the way through stays clear (the floor shows, house() dims it)
        for k in range(6):
            x, yy = l + k * .5, y + 1 + k * 1.1; box(x, yy, .5, x + .5, yy + 1.1, h - 1.2, c)
            if 1 <= k <= 4: box(x, yy - .2, 2, x + .5, yy, 9.5, c2); flat(x, yy, 11, x + .5, 16, hx('2a4048'))
        box(l + 2.5, y + 5.6, 8, l + 3, y + 6.4, 9.5, hx('c09a4c'))
    if opened: box(l, y - .2, 0, r, y + 2.5, .4, WOOD[2])                                             # the threshold
    box(a - 2, y - 2.8, 0, b + 2, y + .2, 1.2, rgb('8d897e'), jit=.12, bev=.3)                       # the step
    box(cx - 7.5, y - 1.2, h + .6, cx + 7.5, y, h + 9, hx('2c5a41'), bev=.3); flat(cx - 6.8, y - 1.2, h + 1.4, cx + 6.8, h + 8.2, tuple(v * .84 for v in hx('e2dfd0')))      # the medic's sign: a framed board, a big green cross
    g = hx('2f7a52'); flat(cx - 3, y - 1.5, h + 3.8, cx + 3, h + 5.8, g); flat(cx - 1, y - 1.5, h + 1.8, cx + 1, h + 7.8, g)
    for x in (cx - 6.3, cx + 5.8):
        for z in (h + 1.7, h + 7.4): flat(x, y - 1.5, z, x + .5, z + .5, hx('6b6f6a'))
def house(opened):
    global PROP, SINK
    clear(); rnd.seed(50); PROP = True; SINK = {'v': [], 'col': [], 'nrm': [], 'pos': [], 'f': []}
    W, H = (TW + 2) * 16, (TH + 2) * 16                                  # one spare tile all round; map px, y north from the bottom
    at = lambda tx: (tx + 1) * 16 + 8                                    # middle of a tile of the house
    row = lambda ty: H - (ty + 1) * 16 - 8
    xa, xb, yn, ys = at(0), at(TW - 1), row(0), row(TH - 1); T = HALF
    # the wall's top: one plaster mass with worn edges and rounded corners
    nx, ny = W * 2, H * 2; X, Y = np.meshgrid(np.arange(nx) / 2 + .25, np.arange(ny) / 2 + .25)
    dx = np.abs(np.abs(X - (xa + xb) / 2) - (xb - xa) / 2); dy = np.abs(np.abs(Y - (yn + ys) / 2) - (yn - ys) / 2)
    qx, qy = np.abs(X - (xa + xb) / 2) - (xb - xa) / 2, np.abs(Y - (yn + ys) / 2) - (yn - ys) / 2
    outer = np.hypot(np.maximum(qx - T + 2.5, 0), np.maximum(qy - T + 2.5, 0)) - 2.5; ring = np.maximum(outer, -np.minimum(np.maximum(qx, qy) + T, 99))
    big, mid = field(nx, ny, 20, 5), field(nx, ny, 5, 6); keep = ring < .9 * (big - .5) + .2
    tone = np.array(hx('bfbaa9')) * (1 + .14 * (big - .5) + .12 * (mid - .5))[..., None]
    edge = ring > -1.0; tone[edge] *= 1.07; r = np.random.default_rng(9); worn = (big * .6 + mid * .4 > .74); tone[worn] = np.array(hx('a39b88'))
    for _ in range(10):                                                  # cracks across the top
        i, k = r.integers(20, nx - 20), r.integers(20, ny - 20)
        for s in range(30):
            if 0 <= k < ny and 0 <= i < nx: tone[k, i] *= .6
            i += r.integers(-1, 2); k += r.integers(0, 2)
    P = np.zeros((ny + 1, nx + 1, 3)); P[..., 0] = np.arange(nx + 1) / 2; P[..., 1] = (np.arange(ny + 1) / 2)[:, None]; P[..., 2] = WALLH + .22 * np.pad(mid, ((0, 1), (0, 1)), mode='edge')
    sheet(P, tone, keep)
    face(xa - T, xb + T, ys - T, [(at(DOOR) - 5, at(DOOR) + 5, 0, 18.5)], 21, [(at(6) + 2, 21, 9, 4.6), (at(6) + 11, 17, 9, 5), (at(0) + 4, 5, 9, 8), (at(0) + 13, 3, 8, 3.4)]); housedoor(at(DOOR), ys - T, opened)
    face(xa + T - 1, xb - T + 1, yn - T, [(at(w) - 5.5, at(w) + 5.5, 10, 23) for w in WINDOWS], 22, [(at(4) - 7, 21, 9, 4.6), (at(4) + 5, 18, 10, 4.2)])
    for w in WINDOWS: window(at(w), yn - T)
    gathered(); SINK = None
    col, n, z, a = render(W, H + 32, 2); PROP = False; PH = (H + 32) * 2
    c, nn = finish(col, n, z, a, seed=77, ao=False, grain=2, grime=.45, rim=.55)
    gr = np.arange(PH)[:, None] + np.where(a, np.round(z * 2), 0).astype(int) - 64    # the floor row under each pixel, 0 = top of the spare tile row
    oy = (gr + 1) // 32; ox = (np.arange(W * 2)[None, :] + 1) // 32 + np.zeros((PH, 1), int); cut = 0
    if opened:                                                           # through the doorway: the room's floor in the wall's shade (under half opacity, so light and bullets pass)
        X2, Z2 = np.arange(W * 2)[None, :] / 2 + .25, (PH - np.arange(PH)[:, None]) / 2 - .25 - (ys - T)
        way = ~a & (abs(X2 - at(DOOR)) < 5) & (Z2 > 0) & (Z2 < 18.5); c = np.where(way[..., None], np.dstack([np.zeros((PH, W * 2, 3)), .08 + .24 * np.clip(Z2 / 18, 0, 1) + np.zeros((PH, W * 2))]), c); oy = np.where(way, TH, oy)
    else: way = np.zeros_like(a)
    for ty in range(1, TH + 1):
        for tx in range(1, TW + 1):
            if not (tx in (1, TW) or ty in (1, TH)) or opened and (tx, ty) != (DOOR + 1, TH): continue
            c0, r0 = tx * 32 - 1, ty * 32 + 64 - 57                      # the canvas of today's built walls (16 x 44 map px, WorldArt reads face and top off it) at 2 px a map px
            box_ = (slice(r0, r0 + 88), slice(c0, c0 + 32)); mine = (a | way)[box_] & (oy[box_] == ty) & (ox[box_] == tx); cut += mine.sum()
            PACK.append((f'w_at_{HX + tx - 1}_{HY + ty - 1}' + ('_open' if opened else ''), np.where(mine[..., None], c[box_], 0), np.where(mine[..., None], nn[box_], np.array((.5, .5, 1, 0))), (32, 88, 17, 87, 0, 0, 0, 0, 0, 2)))
    assert opened or cut > .995 * a.sum(), f'the cut lost part of the house: {cut} of {a.sum()}'

# ------------------------------------------------------------ floors, 128 map px, wrapping
def tiles(size, pick, grout, wear):
    def f():
        box(-20, -20, -6, G + 20, G + 20, -.6, hx(grout)); n = G // size
        for j in range(n):
            for i in range(n):
                q = rnd.random(); k = rnd.uniform(.93, 1.04); c = tuple(v * k for v in hx(pick(i, j)))
                if q < .02: continue                                      # lifted: the bed shows
                box(i * size + .5, j * size + .5, -2, (i + 1) * size - .5, (j + 1) * size - .5, rnd.uniform(-.08, .08), c, tilt=rnd.uniform(-.02, .02))
                if q < .10:                                               # a crack from edge to edge
                    y = j * size + rnd.uniform(1.5, size - 1.5)
                    for k in range(size): box(i * size + k, y, .1, i * size + k + 1, y + .8, .3, hx(grout), shade=False); y = min(max(y + rnd.choice((-1, 0, 0, 1)), j * size + 1), (j + 1) * size - 1.5)
        for _ in range(int(wear)): x, y = rnd.uniform(0, G - 2), rnd.uniform(0, G - 2); box(x, y, .1, x + rnd.choice((1, 1, 2)), y + 1, .2, hx(grout), shade=False)
    return f
def write(atlas):
    order = sorted(range(len(PACK)), key=lambda i: -PACK[i][1].shape[0]); AW, AH = 1024, 512 if sum(p[1].shape[0] * p[1].shape[1] for p in PACK) < 380000 else 1024; x = y = rowh = 0
    col = np.zeros((AH, AW, 4)); nrm = np.zeros((AH, AW, 4)); nrm[...] = (.5, .5, 1, 1); lines = []
    for i in order:
        name, c, n, m = PACK[i]; h, w = c.shape[:2]
        if x + w > AW: x = 0; y += rowh + 1; rowh = 0
        assert y + h <= AH, 'atlas full'
        col[y:y + h, x:x + w] = c; nrm[y:y + h, x:x + w, :3] = n[..., :3]; lines.append(' '.join(map(str, (name, x, y) + tuple(m)))); x += w + 1; rowh = max(rowh, h)
    for a, f in ((col, atlas), (nrm, atlas + '_n')): Image.fromarray((a * 255 + .5).astype(np.uint8)).save(f'{OUT}/{f}.bytes', 'PNG')
    open(f'{OUT}/{atlas}_meta.txt', 'w').write('\n'.join(lines) + '\n'); print(atlas, len(PACK), 'sprites', AW, AH)

# ---- its own atlas
piece('p_footlocker_0', chest_a); PACK[-1] = (f'p_footlocker_0_at_{HX + 4}_{HY + 1}',) + PACK[-1][1:]
house(False); house(True)
tile(128); ground(f'g_kitchentile_at_{HX}_{HY}_{TW}_{TH}', tiles(8, lambda i, j: '9c9484' if (i + j) % 2 else '8d7f72', '786e61', 40))    # only inside these walls (WorldArt.Skin.cs PlaceFloor): the map has other kitchen floors, the station shop's among them. A faded check, close in tone: blood, loot and red warnings have to stand out on it
c = PACK[-1][1]; r = np.random.default_rng(12); dirt = lambda k: (lambda f: (f - f.min()) / np.ptp(f))(ndimage.gaussian_filter(r.random((G, G)), k, mode='wrap'))
d = .6 * dirt(9) + .4 * dirt(3); c[..., :3] *= (1.06 - .26 * np.clip((d - .42) / .3, 0, 1))[..., None]          # trodden-in dirt, in patches
write('skin_clinic')
