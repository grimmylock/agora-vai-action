"""The furniture set in Blender, worn by EVERY map while the Blender version is on (WorldArt.Skin.cs): the pieces Yan picked on 2026-12-29 ("Use your picks", twice) and the Medic's House ones,
with the sides, backs and variants the game asks for, under today's names. Models stand on clinic.py (which stands on skin.py): soft boxes, blankets, bottles, the one soft shadow.
Run:  python3.11 ArtSource/blender/furniture.py <today's atlas dir>      -> Assets/Resources/Sprites/skin_furniture{.bytes,_n.bytes,_meta.txt}
The models not picked are in git at 'Furniture set in Blender: twelve pieces' and 'Rest of the furniture in Blender: twenty pieces'."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
exec(open(f'{HERE}/clinic.py').read().split('# ---- its own atlas')[0])

LEATHER, LEATHER2 = rgb('7c5038', '74492f'), rgb('8a5b40', '835539'); FELT = rgb('5d6a50', '57644b'); FELT2 = rgb('6b785c', '657256')
LSTEEL, LSTEEL2 = two('77878f', '6f7f87'), two('6a7a82', '637279'); LOLIVE, LOLIVE2 = two('767a58', '6f7352'), two('686c4d', '626648')
CAST_, CAST_L = rgb('33373a', '2f3336'), rgb('474c50', '43484b'); EMBER, EMBER2 = hx('d8722a'), hx('f0b050'); BRASS = hx('b8924a')
PAPER = rgb('cfc8ae', 'c5bea4'); GREY_WOOL = rgb('70756e', '6a6f68'); BROWN_WOOL = rgb('7a5a45', '735440')
def bottle(x, y, z, h, c): box(x, y, z, x + 1, y + 1, z + h * .65, tuple(v * 1.4 for v in hx(c))); box(x + .25, y + .2, z + h * .65, x + .75, y + .7, z + h, tuple(v * 1.2 for v in hx(c)))
def mug(x, y, z, c='c8c2ae'): cyl(x + .75, y + .75, z, z + 1.3, .8, hx(c), 8); cyl(x + .75, y + .75, z + 1.3, z + 1.35, .5, hx('3a2a20'), 8)
def lamp(x, y, z, c='4d6a4a'):                                          # a desk lamp: foot, stem, a shade over a warm bulb
    cyl(x, y, z, z + .6, 1.2, CAST_, 10); rod((x, y, z), (x, y, z + 4), .35, BRASS, 6); box(x - 1.8, y - 1, z + 3.8, x + 1.8, y + 1, z + 5.2, [hx(c)], bev=.5); flat(x - 1.3, y - 1, z + 3.6, x + 1.3, z + 4, hx('ecd9a0'))
def legs(x0, x1, y, d, h, col, w=1):
    for x in (x0, x1 - w): box(x, y, 0, x + w, y + w, h, col); box(x, y + d - w, 0, x + w, y + d, h, col)
def rusty(x0, x1, y, z0, z1, n):
    for _ in range(n): x = round(rnd.uniform(x0, x1 - 1) * 2) / 2; z = round(rnd.uniform(z0, z1) * 2) / 2; flat(x, y, z, x + rnd.choice((.5, 1)), z + .5, rnd.choice(CHIP))

# f(x0, x1, y, hi): left, right, front on the floor, today's height + depth
def locker_box(x0, x1, y, hi, opened=False):                                         # the army footlocker without the medic's cross: olive boards, steel corners, a stencilled plate
    d = 6; hz = 7.5; x0 += .5; x1 -= .5; m = (x0 + x1) / 2
    box(x0, y, .5, x1, y + d, hz - 2, OLV)
    if opened:                                                         # the lid up behind it, what is left of a kit inside
        box(x0 + .8, y + .8, hz - 2, x1 - .8, y + d - .6, hz - 1.9, hx('1c1d16'), shade=False); box(x0, y + d - .6, hz - 2, x1, y + d + .6, hz + 3.5, OLV[1], bev=.3); box(x0 + 1, y + d - .8, hz - 1, x1 - 1, y + d - .5, hz + 2.7, hx('3c402c'))
        soft(x0 + 1.5, y + 1.2, hz - 2, x0 + 6, y + d - 1, hz - 1, GREY_WOOL, .4, 2); box(x0 + 7, y + 1.5, hz - 2, x0 + 9.5, y + 4, hz - 1.2, hx('a08a62')); box(x0 + 10.5, y + 2, hz - 2, x1 - 1.5, y + 3, hz - 1.4, STEEL[3])
        for x in (x0, x1 - 1.5): box(x - .2, y - .3, .5, x + 1.7, y + 1, 2, STEEL[3]); box(x - .2, y - .3, hz - 3.4, x + 1.7, y + 1, hz - 1.9, STEEL[3])
        flat(m - 2, y, 2, m + 2, 4, hx('b8b296')); flat(m - 1.5, y - .2, 2.7, m + 1.5, 3.2, hx('4a4a3a'), .15); return
    box(x0, y, hz - 1.5, x1, y + d, hz, OLV[1], bev=.5); box(x0 + .3, y + .3, hz - 2.2, x1 - .3, y + d, hz - 1.4, STEEL[0])
    for k in (1, 2): box(x0 + 1.5, y + k * 2, hz, x1 - 1.5, y + k * 2 + .5, hz + .05, hx('4a4e34'), shade=False)
    for x in (x0, x1 - 1.5):
        for z in (.5, hz - 1.5): box(x - .2, y - .3, z, x + 1.7, y + 1, z + 1.5, STEEL[3])
        box(x, y + d - 1.5, hz - .5, x + 1.5, y + d + .1, hz + .2, STEEL[3]); box(x, y, hz - .5, x + 1.5, y + 1.2, hz + .2, STEEL[3])
    for x in (x0 + 3.5, x1 - 4.5): box(x, y - .4, hz - 3, x + 1, y, hz - 1, STEEL[4])
    flat(m - 2, y, 2, m + 2, 4, hx('b8b296')); flat(m - 1.5, y - .2, 2.7, m + 1.5, 3.2, hx('4a4a3a'), .15)
def chair_club(x0, x1, y, hi, LEATHER=LEATHER, LEATHER2=LEATHER2):                                         # a worn leather club chair
    d = 8; x0 += .5; x1 -= .5
    for x in (x0 + .5, x1 - 1.5): box(x, y + .5, 0, x + 1, y + 1.5, 1.5, WOOD[0])
    soft(x0 + 1, y + 4.5, 1, x1 - 1, y + d, 10.5, LEATHER, 1.6)                                    # back
    soft(x0 + 2.5, y + 4.2, 4.5, x1 - 2.5, y + 5.6, 9.8, LEATHER2, .8, 2)
    soft(x0 + 2, y + .4, 1, x1 - 2, y + 5, 4, LEATHER, .5, 2); soft(x0 + 2.4, y, 3.6, x1 - 2.4, y + 5, 5.6, LEATHER2, .9)        # seat
    for a, b in ((x0, x0 + 3), (x1 - 3, x1)): soft(a, y, 1, b, y + 6.5, 7, LEATHER, 1.2)              # arms
    for x, z in ((x0 + 4, 7.5), (x0 + 9, 8)): flat(x, y + 4.2, z, x + 1.5, z + .5, hx('a87c58'))
    flat(x0 + 6, y, 4.4, x0 + 8, 4.9, hx('b0a080')); flat(x1 - 2.2, y, 4, x1 - 1.7, 6, hx('4e3020'))
def chair_wood(x0, x1, y, hi):                                         # a sixties armchair: bent wooden arms, two green cushions
    d = 8; x0 += .5; x1 -= .5
    for x in (x0, x1 - 1): box(x, y, 0, x + 1, y + 1, 6.5, WOOD[3]); box(x, y + d - 1.5, 0, x + 1, y + d - .5, 10, WOOD[2]); box(x - .3, y - .3, 6.3, x + 1.3, y + d - 1, 7.2, WOOD[4], bev=.3)
    box(x0, y + .2, 2.4, x1, y + .8, 3.4, WOOD[2])
    soft(x0 + 1.3, y + 4.6, 4, x1 - 1.3, y + 6.8, 11, FELT, 1.0); soft(x0 + 1.2, y + .2, 3.2, x1 - 1.2, y + 5.6, 5.6, FELT2, 1.0)
    for x in (x0 + 4.5, x0 + 9): flat(x, y + 4.6, 8, x + .5, 8.5, hx('3f4a35'))
    flat(x0 + 3, y + .2, 4, x0 + 5, 4.5, hx('8a8a6a'))
def lockers_3(x0, x1, y, hi):                                          # three narrow steel doors, vents, plates, one a hand's width open
    d = 5; hz = hi - d; w = (x1 - x0) / 3; m0 = (x0 + x1) / 2
    for z in (4, 10, 15.5): box(x0 + 1, y + d - .2, z, x1 - 1, y + d + .3, z + .8, LSTEEL)                                                      # its back, ribbed
    box(m0 - 1.5, y + d - .2, 12, m0 + 1.5, y + d + .2, 13.5, hx('b8b296'))
    box(x0, y + 1, 1, x1, y + d, hz, LSTEEL2)
    for x in (x0 + .5, x1 - 1.5): box(x, y + .5, 0, x + 1, y + 1.5, 1.2, STEEL[0])
    for i in range(3):
        a, b = x0 + i * w, x0 + (i + 1) * w
        if i == 1: flat(a + .3, y + 1, 1.5, b - .3, hz - .5, hx('14181a')); box(a + .3, y - .6, 1.5, b - 1.2, y - .1, hz - .5, LSTEEL)
        else: box(a + .3, y + .3, 1.5, b - .3, y + 1, hz - .5, LSTEEL)
        f = y + (-.6 if i == 1 else .3); bb = b - (1.2 if i == 1 else .3)
        for z in (hz - 2.5, hz - 3.5, hz - 4.5, 3, 4): flat(a + 1.2, f, z, bb - 1, z + .5, hx('33434a'), .05)
        flat(a + 1.5, f, hz - 7, bb - 1.2, hz - 5.5, hx('cfc9b2')); flat(bb - 1, f, 8.5, bb - .5, 11, STEEL[4])
    rusty(x0 + .5, x1 - .5, y + .3, 1.5, 5, 5); box(x0 + 2, y + 2, hz, x0 + 7, y + 4.5, hz + 1.2, hx('8a7450'))
def lockers_2(x0, x1, y, hi):                                          # two wide olive doors, the right one open on a coat and a pair of boots
    d = 5; hz = hi - d; m = m0 = (x0 + x1) / 2
    for z in (4, 10, 15.5): box(x0 + 1, y + d - .2, z, x1 - 1, y + d + .3, z + .8, LOLIVE)                                                      # its back, ribbed
    box(m0 - 1.5, y + d - .2, 12, m0 + 1.5, y + d + .2, 13.5, hx('b8b296'))
    box(x0, y + 1.5, 1, x1, y + d, hz, LOLIVE2); box(x0, y + .3, hz - 1, x1, y + d, hz, LOLIVE)
    for x in (x0 + .5, x1 - 1.5): box(x, y + .5, 0, x + 1, y + 1.5, 1.2, STEEL[0])
    box(x0 + .3, y + .3, 1.5, m - .2, y + 1.5, hz - 1, LOLIVE)
    for z in (hz - 3.5, hz - 4.5, hz - 5.5): flat(x0 + 2, y + .3, z, m - 2, z + .5, hx('3c402c'), .05)
    flat(x0 + 2.5, y + .3, 11, m - 2.5, 12.5, hx('c9c3a8')); flat(m - 1.2, y + .3, 7.5, m - .7, 10, STEEL[4])
    flat(m + .3, y + 1.5, 1.5, x1 - 1.5, hz - 1, hx('17190f')); box(m + .3, y + .7, 15.2, x1 - 1.5, y + 1.4, 15.7, LOLIVE2); box(m + 1, y + .6, 15.7, m + 4.5, y + 1.4, 17.5, hx('a08a62'))
    soft(m + 1, y + .5, 5.5, x1 - 2.3, y + 1.6, 14.4, rgb('8a7a58', '82734f'), .6, 2); flat(m + 3, y + .5, 6, m + 3.5, 13.5, hx('4a4028')); box(m + 2, y + .8, 14.2, m + 4, y + 1.2, 15.2, STEEL[3])
    for x in (m + 1.2, m + 3.6): box(x, y + .4, 1.5, x + 1.8, y + 1.4, 4, hx('4a3a2c')); box(x, y, 1.5, x + 1.8, y + .5, 2.4, hx('4a3a2c'))
    box(x1 - 1.3, y - 1.5, 1.5, x1 - .5, y + 1.5, hz - 1, LOLIVE); rusty(x0 + .5, m, y + .3, 1.5, 4, 3)
def bunk(iron):
    def f(x0, x1, y, hi):                                              # two cots over each other: 1 iron tube, grey wool; 2 a timber frame, brown wool and a ladder
        d = 7; x0 += .5; x1 -= .5; fr = IRONW if iron else WOOD[2:4]; hi_ = rgb('565d60', '5d6467') if iron else WOOD[3:]; wool = GREY_WOOL if iron else BROWN_WOOL; w = 1 if iron else 1.5
        dim = lambda c: [tuple(v * .72 for v in q) for q in c]                       # the lower bed lies in the upper one's shade
        box(x0 + .5, y + d - .4, 5, x1 - .5, y + d, 15, hx('1d1a18'), shade=False)
        for b, z in ((0, 2), (1, 13.5)):
            if not b: box(x0 + .5, y + d - .6, z, x1 - .5, y + d, z + .8, fr[0])
            soft(x0 + .8, y + .3, z + .8, x1 - .8, y + d - .3, z + 3, TICK, .8, 2)
            for k in range(9): x = x0 + 2 + k * 1.9; box(x, y + .15, z + 1.2, x + .5, y + .35, z + 2.6, hx('7d8a96'), shade=False)
            box(x0, y - .1, z, x1, y + .5, z + (.8 if iron else 1.6), fr)
            soft(x0 + 1.2, y + 1.1, z + 2.7, x0 + 4.9, y + d - 1, z + 4.4, two('d8d4c3', 'cdc9b8') if b else two('a8a598', '9b988b'), 1.0, 3)
            cloth(x0 + 6.5, x1 - 1.6, y - .2, y + d - (.4 if b else 1.2), z + .6, z + 3.5, wool if b else dim(wool), 51 + b + 2 * iron)
            soft(x0 + 6, y - .4, z + 1.2, x0 + 7.6, y + d - .4, z + 3.9, two('9a9c90', '94968a') if iron else two('a5866a', '9e8065'), .5, 2)
        for x in (x0 - .3, x1 - w + .3):
            for yy in (y - .3, y + d - .7): box(x, yy, 0, x + w, yy + 1, 19, fr)
            for z in (6, 18): box(x, y - .3, z, x + w, y + d + .3, z + 1, hi_)
        if not iron:
            for x in (x1 - 6.5, x1 - 3.5): box(x, y - 1.2, 0, x + .8, y - .5, 16, WOOD[4])
            for z in (3, 6, 9, 12, 14.5): box(x1 - 6.2, y - 1.1, z, x1 - 3, y - .6, z + .8, WOOD[3])
    return f
bunk_iron = bunk(True)
def goods(x0, x1, y, n, st, z0):
    """Trade goods on shelves n high, st apart."""
    for k in range(n):
        z = z0 + k * st; x = x0
        while x < x1 - 1.5:
            t = rnd.random()
            if t < .3: q = min(rnd.choice((3, 4)), int(x1 - x)); [box(x + i, y + .3, z, x + i + .9, y + 1.6, z + 1.8, rnd.choice((two('8a4a3c', 'a09a88'), two('5d7484', 'a09a88'), two('8a8a5a', 'a09a88')))) for i in range(q)]; x += q + .5      # tins
            elif t < .55: q = min(rnd.choice((3.5, 4.5)), x1 - x); box(x, y, z, x + q, y + 2.4, z + st - 1.7, tuple(v * 1.3 for v in hx('94744c'))); flat(x + .8, y, z + .6, x + q - 1, z + 1.4, hx('c4b48e')); x += q + .5   # a box
            elif t < .7: [bottle(x + i * 1.2, y + .4, z, st - 1.6, rnd.choice(('6e4a2a', '4a6350', '8a9490'))) for i in range(2)]; x += 3
            elif t < .85: soft(x, y, z, min(x + 3.5, x1), y + 2.5, z + 2.4, two('a4977a', '9a8d70'), .8, 2); x += 4                                                                                                       # a sack
            else: x += 1.5
def shelf_wood(x0, x1, y, hi):                                         # rough boards nailed up, stocked
    d = 4.5; hz = 16.5; x0 += .5; x1 -= .5
    box(x0 + .5, y + d - .5, 0, x1 - .5, y + d, hz, hx('2a201a')); st = 5
    for k in range(4): box(x0, y, .8 + k * st, x1, y + d, 1.6 + k * st, WOOD[3 - k % 2:], bev=.1)
    goods(x0 + 1.3, x1 - 1, y + .4, 3, st, 1.6)
    for x in (x0, x1 - 1): box(x, y - .1, 0, x + 1, y + d, hz + .8, WOOD[3])
    box(x0 + 2, y + 1, hz + .1, x0 + 7, y + 3.5, hz + 2, hx('8a6a42')); soft(x1 - 7, y + 1, hz, x1 - 3, y + 3.6, hz + 2, two('a4977a', '9a8d70'), .8, 2)
def stove_pot(x0, x1, y, hi):                                          # a pot-bellied stove: cast drum on legs, a glowing door, the pipe, a kettle, split logs beside it
    cx = (x0 + x1) / 2 - 1; cy = y + 4
    for x in (cx - 3, cx + 2.2): box(x, y + 2, 0, x + .8, y + 2.8, 2, CAST_)
    for z0, z1, r in ((1.8, 3, 3.6), (3, 6.5, 4.4), (6.5, 9, 4.0), (9, 9.8, 4.6)): cyl(cx, cy, z0, z1, r, CAST_L if r > 4.3 else CAST_, 18, ry=r * .72)
    f = cy - 4.4 * .72; box(cx - 2, f - .4, 3.2, cx + 2, f + .6, 6.4, CAST_L); flat(cx - 1.3, f - .4, 3.8, cx + 1.3, 5.6, EMBER); flat(cx - .8, f - .5, 3.8, cx + .8, 4.6, EMBER2, .2)
    for x in (cx - .7, cx + .4): flat(x, f - .7, 3.8, x + .3, 5.6, hx('2a2422'), .1)
    rod((cx + .5, cy + 1.6, 9.5), (cx + .5, cy + 1.6, 22), 1.2, STEEL[1:3], 10); cyl(cx + .5, cy + 1.6, 15, 15.8, 1.5, STEEL[3], 10)
    cyl(cx - 1.8, cy - .8, 9.8, 12, 1.7, two('9aa0a0', 'a8aeae'), 12, ry=1.3); rod((cx - 3.4, cy - .8, 10.8), (cx - 4.6, cy - .8, 11.9), .35, STEEL[4], 6)
    for dx, z in ((0, 0), (2.5, 0), (1.2, 2.1)): disc(x1 - 3.4 + dx, y + 1.6, z + 1.2, 1.25, 1.2, 3, WOOD[2]); disc(x1 - 3.4 + dx, y - 1.4, z + 1.2, .8, .8, .1, hx('c09a68'), shade=False)
def bench_plain(x0, x1, y, hi):                                        # two thick planks on trestle legs
    d = 5; x0 += .5; x1 -= .5
    for x in (x0 + 2, x1 - 3.5): box(x, y + .5, 0, x + 1.5, y + d - .5, 5, WOOD[1:3]); box(x - .3, y + .3, 0, x + 1.8, y + d - .3, .8, WOOD[1])
    box(x0 + 3, y + 2, 2, x1 - 3, y + 2.6, 3, WOOD[1])
    for k in range(2): box(x0, y + k * 2.55, 5, x1, y + k * 2.55 + 2.4, 6.4, WOOD[3 - k:5 - k], bev=.2)
    for x in (x0 + 2.5, x1 - 3): box(x, y + 1, 6.4, x + .5, y + 1.5, 6.45, WOOD[0], shade=False); box(x, y + 3.6, 6.4, x + .5, y + 4.1, 6.45, WOOD[0], shade=False)
    box(x0 + 9, y + 1.8, 6.4, x0 + 14, y + 2.1, 6.45, WOOD[1], shade=False)
def stool_round(x0, x1, y, hi):                                        # a three-legged milking stool, its seat worn pale
    cx = (x0 + x1) / 2; cy = y + 3
    for a, b in (((cx - 2.5, cy - 1, 7), (cx - 4.6, cy - 2, 0)), ((cx + 2.5, cy - 1, 7), (cx + 4.6, cy - 2, 0)), ((cx, cy + 1.5, 7), (cx, cy + 2.8, 0))): rod(a, b, .75, WOOD[2:4], 7)
    rod((cx - 3.4, cy - 1.4, 3.2), (cx + 3.4, cy - 1.4, 3.2), .4, WOOD[2], 6)
    cyl(cx, cy, 7, 8.6, 5, WOOD[3], 20, ry=3.5); cyl(cx, cy, 8.6, 8.7, 4.4, WOOD[4], 20, ry=3); cyl(cx + .5, cy, 8.7, 8.75, 2, hx('b08a5a'), 14, ry=1.2)
def drawers(a, b, y, z0, z1, n, col, knob):
    h = (z1 - z0) / n
    for i in range(n): box(a, y - .3, z0 + i * h + .2, b, y, z0 + (i + 1) * h - .2, col); flat((a + b) / 2 - .75, y - .3, z0 + i * h + h / 2 - .2, (a + b) / 2 + .75, z0 + i * h + h / 2 + .3, knob)
def desk_wood(x0, x1, y, hi):                                          # a clerk's desk: drawers, a green blotter, a lamp, papers
    d = 9; hz = 8; x0 += .5; x1 -= .5
    box(x0 + .5, y + d - 1, 0, x1 - .5, y + d, hz - 1, WOOD[1]); box(x0 + .5, y + .5, 0, x0 + 6, y + d, hz - 1, WOOD[2]); drawers(x0 + 1, x0 + 5.5, y + .5, .5, hz - 1.2, 3, WOOD[3], BRASS)
    box(x1 - 2, y + .5, 0, x1 - .5, y + d, hz - 1, WOOD[2]); box(x0, y, hz - 1, x1, y + d, hz, WOOD[3:], bev=.2)
    box(x0 + 6, y + 1, hz, x0 + 13, y + 6, hz + .1, hx('4c6650')); box(x0 + 7.5, y + 1.8, hz + .1, x0 + 11, y + 5, hz + .2, PAPER); [box(x0 + 8, y + 2.4 + k * .8, hz + .2, x0 + 10.5, y + 2.7 + k * .8, hz + .25, hx('7a7666'), shade=False) for k in range(3)]
    lamp(x0 + 3, y + 6.5, hz); box(x1 - 4.5, y + 4.5, hz, x1 - 1, y + 7.5, hz + 1.6, BOOKS[1]); box(x1 - 4.3, y + 4.6, hz + 1.6, x1 - 1.3, y + 7.4, hz + 2.4, BOOKS[0]); mug(x1 - 3.5, y + 1.5, hz)
def desk_steel(x0, x1, y, hi):                                         # a guard room's steel desk: grey-green, two drawer stacks, a field telephone, a folder
    d = 9; hz = 8; x0 += .5; x1 -= .5; c = two('86917f', '7d8876'); c2 = two('78836f', '707b68')
    box(x0 + .5, y + d - 1, 1, x1 - .5, y + d, hz - 1, hx('2a302a'))
    for a, b in ((x0 + .5, x0 + 5.5), (x1 - 5.5, x1 - .5)): box(a, y + .5, .8, b, y + d, hz - 1, c2); drawers(a + .4, b - .4, y + .5, 1, hz - 1.2, 2, c, STEEL[0]); box(a, y + .8, 0, a + 1, y + 1.8, .8, STEEL[0]); box(b - 1, y + .8, 0, b, y + 1.8, .8, STEEL[0])
    box(x0, y, hz - 1, x1, y + d, hz, c, bev=.3); box(x0 + 1, y + 1, hz, x1 - 1, y + d - 1, hz + .05, hx('66705e'))
    box(x0 + 1.5, y + 4, hz, x0 + 6.5, y + 7.5, hz + 2.2, hx('3a3d38'), bev=.4); box(x0 + 1.2, y + 5.2, hz + 2.4, x0 + 6.8, y + 6.4, hz + 3.4, hx('23262a'), bev=.4); flat(x0 + 3, y + 4, hz + .6, x0 + 5, hz + 1.6, hx('b8b29a'))
    box(x0 + 8, y + 1.8, hz, x0 + 12.5, y + 6, hz + .3, hx('a88a5a')); box(x0 + 8.6, y + 2.4, hz + .3, x0 + 12, y + 5.6, hz + .4, PAPER); mug(x1 - 4, y + 5, hz, '5d7f8c'); box(x1 - 4.5, y + 1.5, hz, x1 - 1.5, y + 3.5, hz + .5, hx('3f4a3a')); rusty(x0 + .5, x0 + 5, y + .2, 1, 5, 2); rusty(x1 - 5, x1 - .5, y + .2, 1, 5, 2)
def bench_tools(x, y, z):
    box(x, y, z, x + 4, y + .8, z + .6, STEEL[4]); box(x + 3.5, y - .5, z, x + 4.5, y + 1.3, z + .8, STEEL[2]); box(x - 2, y + .2, z, x, y + .7, z + .6, WOOD[4])      # hammer
    rod((x + 6, y - .5, z + .4), (x + 9, y + 1.8, z + .4), .4, STEEL[3], 6)
def vise(x, y, z): box(x, y, z, x + 3, y + 3, z + 1.2, STEEL[1]); box(x + .3, y - 1, z + 1, x + 2.7, y + .2, z + 3, [hx('4f6a78')]); box(x + .3, y + 1, z + 1, x + 2.7, y + 2.4, z + 3, [hx('4f6a78')]); rod((x + 1.5, y - 2, z + 1.8), (x + 1.5, y, z + 1.8), .4, STEEL[4], 6)
def work_steel(x0, x1, y, hi):                                         # a garage bench: steel frame, a board of tools behind it, a lamp, a jar of screws
    d = 7; hz = 8.5; x0 += .5; x1 -= .5
    box(x0, y + d - .5, hz, x1, y + d, hz + 8.5, rgb('6b5a42', '64543d')); box(x0, y + d - .7, hz + 8, x1, y + d, hz + 8.8, WOOD[3])
    b = y + d - .5
    for k, x in enumerate((x0 + 2, x0 + 4.2, x0 + 6.4)): flat(x, b, hz + 2.5 + k * .5, x + .6, hz + 6.5, STEEL[4]); flat(x - .4, b, hz + 6, x + 1, hz + 7, STEEL[3])          # spanners
    flat(x0 + 9.5, b, hz + 5.5, x0 + 15, hz + 7, STEEL[3]); flat(x0 + 15, b, hz + 4.8, x0 + 16.5, hz + 7.2, WOOD[4]); flat(x0 + 19, b, hz + 2.5, x0 + 19.6, hz + 6, WOOD[4]); flat(x0 + 18, b, hz + 6, x0 + 20.6, hz + 7.2, STEEL[2])          # a saw, a hammer
    legs(x0 + .3, x1 - .3, y + .3, d - .3, hz - .8, STEEL[2:4]); box(x0 + 1, y + 1, 2, x1 - 1, y + d, 2.6, STEEL[2]); box(x0 + 3, y + 1.5, 2.6, x0 + 9, y + 5, 5.6, OLV); box(x0 + 11, y + 1.6, 2.6, x0 + 14.5, y + 4.4, 5.4, rgb('8a3f30')); cyl(x1 - 5, y + 3, 2.6, 6, 1.9, two('6a7a82', '637279'), 12, ry=1.4)
    box(x0, y, hz - .9, x1, y + d - .5, hz, two('8b9396', '80888b')); box(x0 + 6, y + 1, hz, x0 + 14, y + 4, hz + .05, hx('5a6164'), shade=False)
    vise(x1 - 5, y + .3, hz); bench_tools(x0 + 8, y + 2, hz); cyl(x0 + 3, y + 3.5, hz, hz + 2.2, 1.2, two('9ab0b0', '8a5a40'), 10)
def the_map(x0, x1, y0, y1, z):
    """A field map: folds, a river, contour lines, a wood, three pencilled crosses."""
    nx, ny = round((x1 - x0) * 2), round((y1 - y0) * 2); f = field(nx, ny, 12, 71); g = field(nx, ny, 9, 72); tone = np.ones((ny, nx, 3)) * np.array(hx('cbc3a2')); tone[g > .66] = np.array(hx('a9b088'))
    ln = (np.abs((f * 5) % 1 - .5) < .09); tone[ln] = np.array(hx('b5a680')); X, Y = np.meshgrid(np.arange(nx), np.arange(ny)); riv = np.abs(Y - (ny * .45 + 3 * np.sin(X / 4.5))) < .8; tone[riv] = np.array(hx('6f93a0'))
    for q in (1, 2): tone[:, nx * q // 3] *= .86
    for a, b in ((.25, .72), (.72, .3)): i, j = int(nx * a), int(ny * b); tone[j, i] = tone[j - 1, i - 1] = tone[j - 1, i + 1] = tone[j + 1, i - 1] = tone[j + 1, i + 1] = np.array(hx('9a3a30')) if 0 < i < nx - 1 and 0 < j < ny - 1 else tone[j, i]
    P = np.zeros((ny + 1, nx + 1, 3)); P[..., 0] = x0 + np.arange(nx + 1) / 2; P[..., 1] = y0 + (np.arange(ny + 1) / 2)[:, None]; P[..., 2] = z; sheet(P, tone, np.ones((ny, nx), bool))
def map_trestle(x0, x1, y, hi):                                        # a door laid over two crates, the map held down by whatever was at hand
    d = 11; hz = 8; x0 += .5; x1 -= .5
    for a, b in ((x0 + 1, x0 + 7), (x1 - 7, x1 - 1)): box(a + .3, y + 1.3, 0, b - .3, y + d - 1, hz - 1, WOOD[0]); [box(a, y + 1, k * 2.4 + .2, b, y + 1.5, k * 2.4 + 2.3, WOOD[2:4]) for k in range(3)]; [box(x, y + .7, 0, x + 1, y + 1.5, hz - 1, WOOD[3]) for x in (a, b - 1)]
    for k in range(4): box(x0, y + k * 2.75, hz - 1, x1, y + k * 2.75 + 2.6, hz, rgb('6f7f78', '687871', '76867f'), bev=.1)
    the_map(x0 + 2.5, x1 - 3, y + 1.2, y + d - 1.6, hz + .1); mug(x0 + 2.5, y + d - 3.4, hz + .1); box(x1 - 6, y + 1.4, hz + .1, x1 - 3.4, y + 3.8, hz + 1.2, OLV); rod((x0 + 3, y + 2, hz + .5), (x0 + 6.5, y + 1.6, hz + .5), .3, STEEL[4], 6); box(x0 + 2, y + 1.7, hz + .1, x0 + 3.2, y + 2.3, hz + .8, WOOD[1]); cyl(x1 - 4.5, y + d - 3, hz, hz + 2.6, 1, two('a8966a', 'd8b060'), 8)
def bar_things(x0, x1, y, z):
    for x, h, c in ((x0 + 2, 4.2, '4a6350'), (x0 + 3.5, 3.6, '6e4a2a'), (x1 - 6, 4.4, '6e4a2a'), (x1 - 4.4, 3.8, '8a9490')): bottle(x, y + 2.8, z, h, c)
    for x in (x0 + 8, x0 + 10, x0 + 15): cyl(x, y + 2, z, z + 1.5, .7, two('a4b4b4', 'b8c6c6'), 8)
    box(x0 + 17.5, y + 1.4, z, x0 + 20, y + 3, z + .3, hx('8a8a7a'))
def bar_tin(x0, x1, y, hi):                                            # a bar knocked together: corrugated tin front, a plank top, a crate at one end
    d = 5.5; hz = 11; x0 += .5; x1 -= .5
    box(x0 + .5, y + 1, 0, x1 - .5, y + d, hz - 1.2, hx('2c2622')); k = 0; x = x0 + .5
    while x < x1 - .6: box(x, y + (.4 if k % 2 else .7), .3, x + 1, y + 1.2, hz - 1.4, two('7f8a88', '76817f') if k % 2 else two('626d6b', '5b6664')); x += 1; k += 1
    rusty(x0 + 1, x1 - 1, y + .4, .5, 8, 16); [flat(a, y + .4, .3, a + 2.5, 1 + rnd.choice((0, .5, 1)), rnd.choice(CHIP)) for a in (x0 + 2, x0 + 11, x0 + 19)]
    for x in (x0, x1 - 1.4, (x0 + x1) / 2 - .7): box(x, y + .1, 0, x + 1.4, y + 1, hz - 1.2, WOOD[3])
    for q in range(2): box(x0 - .3, y - .5 + q * 3, hz - 1.2, x1 + .3, y + 2.4 + q * 3, hz, WOOD[3 + q % 2:5], bev=.15)
    bar_things(x0, x1, y, hz)

# ------------------------------------------------------------ the rest of the household (second round)
def chair(x, y, c, back=True, w=5):
    for q in (x, x + w - .8): box(q, y, 0, q + .8, y + .8, 4.5, c); box(q, y + 3.6, 0, q + .8, y + 4.4, 10 if back else 4.5, c)
    box(x - .2, y - .2, 4.5, x + w + .2, y + 4.4, 5.3, c, bev=.2)
    if back: box(x, y + 3.7, 7, x + w, y + 4.3, 8.2, c); box(x, y + 3.7, 9, x + w, y + 4.3, 10.4, c)
def plate(x, y, z, r=1.5): cyl(x, y, z, z + .25, r, two('c6c4b6', 'cfcdc0'), 12, ry=r * .7); cyl(x, y, z + .25, z + .3, r * .6, hx('a8a698'), 10, ry=r * .42)
def candle(x, y, z): cyl(x, y, z, z + .4, 1, STEEL[2], 10); box(x - .4, y - .4, z + .4, x + .4, y + .4, z + 2.4, two('d8d0b4', 'e0d8bc')); flat(x - .25, y - .4, z + 2.4, x + .25, z + 3.2, EMBER2)
def sheet_paper(x0, y, z0, x1, z1, c='cfc8ae', n=3):                   # a paper on an upright board
    flat(x0, y, z0, x1, z1, hx(c)); [flat(x0 + .5, y - .3, z1 - 1 - k, x1 - .5, z1 - .6 - k, hx('8a8470'), .05) for k in range(n) if z1 - 1 - k > z0 + .2]

def dining_plank(x0, x1, y, hi):                                       # a plank table laid for two, a candle, chairs that do not match
    m = (x0 + x1) / 2; chair(m - 2.5, y + 9, WOOD[2:4]); chair(x0 + .5, y + 4.5, WOOD[1:3], False, 4); chair(x1 - 4.5, y + 4.5, WOOD[2:4], False, 4)
    a, b, d = x0 + 3, x1 - 3, 10; legs(a + .4, b - .4, y + .4, d - .6, 7, WOOD[1:3], 1.4); [box(a, y + k * 3.35, 7, b, y + k * 3.35 + 3.2, 8.2, WOOD[2 + k % 2:4 + k % 2], bev=.15) for k in range(3)]
    plate(m - 3.4, y + 3.2, 8.2); plate(m + 3.2, y + 4.2, 8.2); candle(m, y + 6.5, 8.2); box(m - 1, y + 2, 8.2, m + .8, y + 3.2, 9.2, two('9a7a4a', 'b08a58'))
def boxes_crate(x0, x1, y, hi):                                        # depot crates, stencilled, half under a tarpaulin
    d = 7
    def crate_(a, b, z, h, yy):
        box(a, yy, z, b, yy + 5.5, z + h, WOOD[1]); n = max(2, round(h / 2)); [box(a, yy - .3, z + k * h / n + .1, b, yy, z + (k + 1) * h / n - .1, WOOD[2:4]) for k in range(n)]; [box(q, yy - .6, z, q + 1.2, yy - .2, z + h, WOOD[3]) for q in (a, b - 1.2)]; [box(a, yy + k * 1.4, z + h, b, yy + k * 1.4 + 1.3, z + h + .2, WOOD[3:]) for k in range(4)]
    crate_(x0 + .5, x0 + 11, 0, 7, y + .8); crate_(x0 + 11.5, x1 - .5, 0, 6, y + .8); crate_(x0 + 3, x0 + 13, 7.2, 6, y + 1.4); flat(x0 + 3, y + .5, 2.6, x0 + 8.5, 4, hx('3a2c20'), .15); flat(x0 + 13.5, y + .5, 2.4, x0 + 17.5, 3.4, hx('3a2c20'), .15)
    cloth(x0 + 9, x1 + .2, y + .3, y + 6.4, 3.4, 7, rgb('5f6650', '59604a'), 81, .4)
def rifle(x, y, z, h, wood):                                           # long guns as they stand in a rack: butt, receiver, magazine, fore-end, barrel. No model of anything
    gun = hx('454d52'); box(x, y, z, x + 2, y + .8, z + h * .28, wood); box(x + .5, y, z + h * .28, x + 1.8, y + .8, z + h * .54, gun); box(x + 1.8, y + .2, z + h * .34, x + 2.6, y + .7, z + h * .46, gun)
    box(x + .5, y + .1, z + h * .54, x + 1.6, y + .7, z + h * .74, wood); box(x + .8, y + .2, z + h * .74, x + 1.3, y + .6, z + h, hx('5c666c'))
def rack_wood(x0, x1, y, hi):                                          # a wooden gun rack: four long guns, a drawer
    d = 4; x0 += .5; x1 -= .5
    flat(x0, y + d - .8, 3, x1, 17, hx('9a8c6c')); box(x0, y + d - .8, 0, x1, y + d, 17, WOOD[2]); box(x0, y, 0, x1, y + d, 3.4, WOOD[2]); drawers(x0 + 1, x1 - 1, y, .5, 3, 1, WOOD[3], BRASS); box(x0, y + 1.8, 9.6, x1, y + 2.6, 10.6, WOOD[3])
    for k in range(4): rifle(x0 + 1.3 + k * 3.2, y + 1.4, 3.4, (13.4, 12, 13.4, 11)[k], (hx('8a5a34'), hx('3c4448'), hx('7a4c2c'), hx('4f5a40'))[k])
    for x in (x0 - .2, x1 - 1): box(x, y, 0, x + 1.2, y + d, 17.5, WOOD[3])
def typewriter(x, y, z): box(x, y, z, x + 6, y + 3, z + 1.4, hx('3c4246'), bev=.4); box(x + .3, y + 2.6, z, x + 5.7, y + 5, z + 3, hx('454c50'), bev=.5); box(x - .4, y + 3.4, z + 3, x + 6.4, y + 4.4, z + 4, hx('25292b')); box(x + 1.2, y + 3.8, z + 3.8, x + 4.8, y + 4.2, z + 6.6, two('d0cab2', 'd0cab2')); [box(x + .8 + i * .9, y + .5 + j * .9, z + 1.4, x + 1.3 + i * .9, y + 1 + j * .9, z + 1.6, hx('b8b4a4'), shade=False) for i in range(5) for j in range(2)]
def office_type(x0, x1, y, hi):                                        # the officer's desk: dark wood, a typewriter, a stack of files
    d = 9; hz = 8; x0 += .5; x1 -= .5; c = rgb('5a3c28', '624330')
    box(x0 + .5, y + d - 1, 0, x1 - .5, y + d, hz - 1, WOOD[0])
    for a, b in ((x0 + .5, x0 + 5.5), (x1 - 5.5, x1 - .5)): box(a, y + .5, 0, b, y + d, hz - 1, c[0]); drawers(a + .4, b - .4, y + .5, .5, hz - 1.2, 3, c, BRASS)
    box(x0, y, hz - 1, x1, y + d, hz, rgb('6e4c34', '755239'), bev=.3); typewriter(x0 + 6, y + 1.5, hz); box(x1 - 5, y + 2, hz, x1 - 1.2, y + 5.5, hz + .4, PAPER); [box(x0 + 1 + k * .2, y + 4, hz + k * .8, x0 + 4.8 - k * .1, y + 7.5, hz + .7 + k * .8, BOOKS[k]) for k in range(3)]; mug(x1 - 3, y + 6.5, hz)
def lamp_cloth(x0, x1, y, hi):                                         # a sitting-room lamp: turned stand, a yellowed shade
    m = (x0 + x1) / 2; cy = y + 2.5; cyl(m, cy, 0, 1.2, 3, WOOD[1], 14, ry=2.1); rod((m, cy, 1), (m, cy, 15), .6, WOOD[2], 8); cyl(m, cy, 5, 6, 1, WOOD[3], 8); cyl(m, cy, 9, 9.8, .9, BRASS, 8)
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=4, radius2=2.4, depth=5); bmesh.ops.scale(bm, vec=(1, .7, 1), verts=bm.verts); bmesh.ops.translate(bm, verts=bm.verts, vec=(m, cy, 16.5)); emit(bm, two('d8c08a', 'cdb47e')); flat(m - 3.4, cy - 2.8, 14, m + 3.4, 14.6, hx('8a6a44'), .1)
def board_roof(x0, x1, y, hi):                                         # a village board under a little shingle roof
    x0 += 1; x1 -= 1
    for x in (x0 + .3, x1 - 1.8): box(x, y + 1, 0, x + 1.5, y + 2.6, 15, WOOD[1])
    box(x0 + 1.5, y + 1.2, 5, x1 - 1.5, y + 1.9, 14, rgb('4e5c4c', '485646')); box(x0 + 1.2, y + .9, 4.4, x1 - 1.2, y + 2, 5.2, WOOD[3]); [box(x0 - 1 + k * .3, y - .8 + k * 1.3, 14 + k * 1.1, x1 + 1 - k * .3, y + .8 + k * 1.3, 15 + k * 1.1, WOOD[2 + k % 2:4 + k % 2]) for k in range(3)]
    sheet_paper(x0 + 2.5, y + 1.2, 7.5, x0 + 6, 12.8, 'd0caae', 4); sheet_paper(x0 + 7, y + 1.2, 6.2, x0 + 11.5, 10, 'c8b48a', 3); sheet_paper(x0 + 7.4, y + 1.2, 10.6, x0 + 10.4, 13, 'b8b496', 2); sheet_paper(x1 - 5, y + 1.2, 7.2, x1 - 2.2, 12.4, 'd0caae', 4)
def leaf(x, y, z, a, L, c, w=1.2):
    for k in range(4): t = k / 3; rock(x + math.cos(a) * L * t, y + .5 * math.sin(a) * L * t, z + L * .55 * math.sin(t * 2.2), w * (1.1 - .5 * t), .8, .55, [c], rough=.08, sub=0)
def plant_clay(x0, x1, y, hi):                                         # a broad-leaved house plant in a clay pot
    m = (x0 + x1) / 2; cy = y + 3; bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=14, radius1=2.4, radius2=3.3, depth=5.5); bmesh.ops.scale(bm, vec=(1, .75, 1), verts=bm.verts); bmesh.ops.translate(bm, verts=bm.verts, vec=(m, cy, 2.75)); emit(bm, rgb('a5684a', '9c6145')); cyl(m, cy, 5, 6, 3.7, hx('b0724f'), 14, ry=2.8); cyl(m, cy, 6, 6.1, 2.9, hx('2e241c'), 12, ry=2)
    for k in range(11): leaf(m, cy, 6.2, k * 2.4, rnd.uniform(3.6, 5.8), hx(('5c7a44', '4d6b3a', '6d8a4e')[k % 3]))
def night_crate(x0, x1, y, hi):                                        # an ammunition crate stood on end, a paraffin lamp, a mug
    d = 6; hz = 9; x0 += .5; x1 -= .5
    box(x0, y + .8, 0, x1, y + d, hz, OLV[2]); flat(x0 + 1, y + .8, 1, x1 - 1, hz - 1, hx('1f2118')); [box(x0, y, z, x1, y + .9, z + 1, OLV) for z in (0, 4.2, hz - 1)]; [box(x, y, 0, x + 1, y + .9, hz, OLV) for x in (x0, x1 - 1)]; box(x0, y, hz - .4, x1, y + d, hz, OLV[1]); box(x0 + 1.5, y + .9, 1, x0 + 5, y + 2, 2.4, BOOKS[1]); box(x0 + 1.8, y + .9, 5.2, x1 - 2, y + 2, 7, GREY_WOOL)
    cyl(x0 + 3, y + 3.5, hz, hz + 1.6, 1.4, rgb('7a4a34'), 10); cyl(x0 + 3, y + 3.5, hz + 1.6, hz + 4, 1, [hx('e8cf86')], 10); cyl(x0 + 3, y + 3.5, hz + 4, hz + 4.8, 1.2, STEEL[1], 10); mug(x1 - 3, y + 2, hz)
def ward_paint(x0, x1, y, hi):                                         # a painted country wardrobe, one door ajar on coats
    d = 5; hz = 17; x0 += .3; x1 -= .3; m = (x0 + x1) / 2; c, c2 = two('7f93a0', '899daa'), two('6c808c', '75899a')
    box(x0 + .3, y + .8, 1, x1 - .3, y + d, hz - 1, c2); box(x0 - .1, y, hz - 1.2, x1 + .1, y + d, hz, c, bev=.3); box(x0, y, 0, x1, y + d, 1.4, c2); box(x0 + .6, y + .2, 1.8, m - .1, y + .8, hz - 1.6, c); box(x0 + 1.7, y, 3, m - 1.2, y + .3, 8, c2); box(x0 + 1.7, y, 9, m - 1.2, y + .3, hz - 2.8, c2); flat(m - .9, y, 8, m - .4, 9.2, BRASS)
    flat(m + .1, y + .8, 1.8, x1 - 1, hz - 1.6, hx('1c1814')); [soft(m + .5 + k * 1.7, y + .1, 4 + k * .6, m + 2.2 + k * 1.7, y + 1, hz - 2.6, hx(q), .5, 2) for k, q in enumerate(('6a5a44', '4f5a48', '5a4a4a'))]; box(x1 - 1, y - 2.4, 1.8, x1 - .4, y + .8, hz - 1.6, c)
    for x, z in ((x0 + .8, 2), (x0 + 3, 1.9), (m - 1, 5)): flat(x, y + .2, z, x + 1, z + .5, WOOD[2])
def bed_double(headw):
    def f(x0, x1, y, hi):                                              # a double bed, its head to the north: 1 a carved headboard, a quilt; 2 iron, a patchwork blanket
        d = 14; x0 += .3; x1 -= .3; fr = WOOD[2:4] if headw else IRONW
        if headw: box(x0, y + d - 1, 0, x1, y + d, 11, fr, bev=.3); box(x0 + 2, y + d - 1.3, 6, x1 - 2, y + d - .8, 10, WOOD[3])
        else:
            for x in (x0, x1 - 1): box(x, y + d - 1, 0, x + 1, y + d, 11, fr)
            box(x0, y + d - 1, 10, x1, y + d, 11, rgb('565d60')); [box(x, y + d - .8, 3, x + .5, y + d - .4, 10, fr) for x in np.arange(x0 + 2.5, x1 - 2, 2.6)]
        soft(x0 + .5, y + .8, 2.4, x1 - .5, y + d - 1, 5, TICK, .8, 2); m = (x0 + x1) / 2
        for a, b in ((x0 + 1.4, m - .4), (m + .4, x1 - 1.4)): soft(a, y + d - 5, 4.7, b, y + d - 1.6, 6.6, two('d8d4c3', 'cdc9b8'), 1.0, 3)
        cloth(x0, x1, y + 1, y + d - 5.6, 3, 5.7, rgb('6b4f4a', '65494a') if headw else rgb('66705c', '606a56'), 91, .5); soft(x0 - .1, y + d - 7, 5, x1 + .1, y + d - 5.2, 6.2, two('b8a894', 'ada08c') if headw else two('a8ab9a', '9c9f8e'), .5, 2)
        if not headw:
            for i in range(4):
                for j in range(2): cc = ('7a6a50', '5a6a70', '74564a', '7a7a5c')[(i + j * 2) % 4]; soft(x0 + 1.2 + i * 4.4, y + 2 + j * 2.7, 5.4, x0 + 5.2 + i * 4.4, y + 4.4 + j * 2.7, 6.3, hx(cc), .3, 1)
        box(x0, y, 0, x0 + 1.2, y + 1, 5, fr); box(x1 - 1.2, y, 0, x1, y + 1, 5, fr); box(x0, y, 1.6, x1, y + .8, 4.4 if headw else 2.6, fr)
    return f
bed_iron = bed_double(False)
def dial(x, y, z, r, c='c8c2a8'): disc(x, y, z, r, r, .3, hx(c), 12, shade=False); flat(x - .15, y - .3, z, x + .2, z + r * .8, hx('2a2a24'), .1)
def radio_army(x0, x1, y, hi):                                         # a signals table: a green set, a receiver, headphones, an aerial
    d = 8; hz = 8; x0 += .5; x1 -= .5
    [rod((a, y + yy, 0), (b, y + yy, hz - 1), .5, STEEL[2], 6) for yy in (1, d - 1) for a, b in ((x0 + 1.5, x0 + 4), (x1 - 1.5, x1 - 4))]; box(x0, y, hz - 1, x1, y + d, hz, OLV[:2], bev=.2)
    box(x0 + 1.5, y + 3, hz, x0 + 12, y + d - .4, hz + 6, OLV, bev=.4); dial(x0 + 4, y + 3, hz + 4, 1.4); dial(x0 + 8, y + 3, hz + 4, 1.4); [disc(x0 + 3 + k * 2, y + 3, hz + 1.4, .7, .7, .5, STEEL[1], 8) for k in range(4)]; flat(x0 + 10, y + 3, hz + 3.6, x0 + 11, hz + 4.4, hx('6fc07c'))
    box(x0 + 13.5, y + 3.4, hz, x0 + 20, y + d - .4, hz + 4.4, OLV[:2], bev=.4); [flat(x0 + 14.3, y + 3.4, hz + 1 + k * .9, x0 + 17.4, hz + 1.4 + k * .9, hx('2a2c20'), .1) for k in range(3)]; dial(x0 + 18.6, y + 3.4, hz + 2.6, .9); rod((x0 + 2.4, y + d - 1, hz + 6), (x0 + 1.6, y + d - 1, hz + 13), .25, STEEL[4], 5)
    box(x0 + 5, y + .8, hz, x0 + 10, y + 2.6, hz + .3, PAPER); rod((x1 - 3.6, y + 1.6, hz + .7), (x1 - 1.2, y + 1.6, hz + .7), .8, hx('25282a'), 8); box(x1 - 4, y + 1.2, hz + 1.2, x1 - 1, y + 1.8, hz + 1.7, STEEL[1])
def wc_low(x0, x1, y, hi):                                             # a stained white pan, a wooden seat, the tank behind
    m = (x0 + x1) / 2; cy = y + 4; cyl(m, cy, 0, 3.6, 2.2, ENAMEL2, 12, ry=2); cyl(m, cy - .4, 3.6, 5.4, 3.7, ENAMEL, 16, ry=3.3); cyl(m, cy - .4, 5.4, 6, 3.9, WOOD[3], 16, ry=3.5); cyl(m, cy - .4, 6, 6.05, 2.4, hx('4a5a58'), 14, ry=2)
    box(m - 4.4, y + 7, 5.5, m + 4.4, y + 9.4, 12, ENAMEL, bev=.4); box(m - 4.8, y + 6.8, 12, m + 4.8, y + 9.6, 12.8, ENAMEL2, bev=.2); flat(m + 2.4, y + 7, 10, m + 3.8, 10.5, STEEL[3]); [flat(m - 3 + k * 2, y + 7, 6 + k * .5, m - 2.5 + k * 2, 8, hx('a89a78'), .1) for k in range(2)]
def basin_ped(x0, x1, y, hi):                                          # a porcelain basin on its pedestal, two taps
    m = (x0 + x1) / 2; w = min(6, (x1 - x0) / 2 - .3); cyl(m, y + 4, 0, 6, 1.7, ENAMEL2, 12, ry=1.4); soft(m - w, y + .5, 6, m + w, y + 7, 9.4, ENAMEL, 1.3); box(m - w + 1.4, y + 1.6, 9.4, m + w - 1.4, y + 5, 9.45, hx('7f8279')); box(m - w + 1.4, y + 3.2, 9.45, m + w - 1.4, y + 5, 9.5, hx('5d6059')); box(m - w, y + 6.4, 9, m + w, y + 7, 11.6, ENAMEL)
    for q in (-2, 2): rod((m + q, y + 6.4, 10.6), (m + q, y + 5, 10.6), .45, STEEL[4], 6)
    flat(m - .4, y + .5, 6.8, m + .2, 8.4, hx('a89a78'), .1); flat(m - w + .8, y + .5, 7, m - w + 1.8, 7.5, CHIP[1])
def counter_goods(x0, x1, y, z):
    box(x0 + 1.5, y + 2, z, x0 + 6, y + 6, z + 2.6, rgb('5f4330'), bev=.3); flat(x0 + 2.2, y + 2, z + .6, x0 + 5.3, z + 1.6, hx('b8b296')); m = (x0 + x1) / 2 + 2; box(m - 2, y + 2.6, z, m + 2, y + 5.4, z + 1.4, hx('7a3f34'), bev=.3); rod((m, y + 4, z + 1.4), (m, y + 4, z + 3), .4, STEEL[3], 6); cyl(m, y + 4, z + 3, z + 3.6, 2.6, STEEL[4], 14, ry=1.8); box(x1 - 4.5, y + 3, z, x1 - 1.5, y + 5.5, z + 1.6, two('94744c', '94744c'))
def shop_barrel(x0, x1, y, hi):                                        # a trader's counter: planks over two drums, wire mesh between, the same till and scale
    d = 7; hz = 11; x0 += .5; x1 -= .5
    box(x0 + 5, y + 4, 0, x1 - 5, y + 4.4, hz - 1.2, hx('2a2622')); goods(x0 + 7, x1 - 7, y + 2, 1, 6, 0)
    for cx, c in ((x0 + 3.8, ('6a7a5c', '62725a')), (x1 - 3.8, ('8a4a34', '80452f'))): cyl(cx, y + 3.6, 0, hz - 1.2, 3.6, rgb(*c), 18, ry=2.8); [cyl(cx, y + 3.6, z, z + .6, 3.8, tuple(v * 1.2 for v in hx(c[0])), 18, ry=3) for z in (3, 6.4)]
    [box(x, y + 1.6, .5, x + .25, y + 1.8, hz - 1.4, STEEL[3]) for x in np.arange(x0 + 8, x1 - 7.5, 1.5)]; [box(x0 + 7.4, y + 1.6, z, x1 - 7.4, y + 1.8, z + .25, STEEL[3]) for z in np.arange(1.5, hz - 1.5, 1.8)]
    for q in range(2): box(x0 - .3, y - .4 + q * 3.7, hz - 1.2, x1 + .3, y + 3.1 + q * 3.7, hz, WOOD[3 - q:5 - q], bev=.15)
    counter_goods(x0, x1, y, hz)
def pots(x0, x1, y, z): cyl(x0 + 4, y + 4.4, z, z + 2.6, 2.1, two('5f7f8c', '54727e'), 14, ry=1.5); cyl(x0 + 4, y + 4.4, z + 2.6, z + 3, 2.2, STEEL[3], 14, ry=1.6); bottle(x0 + 7.4, y + 4.6, z, 3.8, '4a6350'); box(x1 - 8, y + 1.6, z, x1 - 3, y + 4.4, z + .5, WOOD[4]); soft(x1 - 7.4, y + 2, z + .5, x1 - 4, y + 4, z + 2, hx('b08a52'), .7, 2)
def kit_paint(x0, x1, y, hi):                                          # painted kitchen cupboards under a worn wooden top
    d = 7.5; hz = 8.5; x0 += .5; x1 -= .5; c, c2 = two('a8a488', 'a09c80'), two('928e74', '8a866c'); w = (x1 - x0) / 3
    box(x0, y + .6, .8, x1, y + d, hz - 1, c2); box(x0 + .4, y + 1.2, 0, x1 - .4, y + d, .8, WOOD[0]); [(box(x0 + i * w + .25, y, 1.2, x0 + (i + 1) * w - .25, y + .6, 5.4, c, bev=.15), box(x0 + i * w + .25, y, 5.7, x0 + (i + 1) * w - .25, y + .6, hz - 1.2, c), flat(x0 + (i + .5) * w - .8, y, 6.4, x0 + (i + .5) * w + .8, 6.8, STEEL[2]), flat(x0 + (i + 1) * w - 1.6, y, 3.4, x0 + (i + 1) * w - 1.1, 4.6, STEEL[2])) for i in range(3)]; box(x0 - .2, y - .3, hz - 1, x1 + .2, y + d, hz, WOOD[3:], bev=.2); pots(x0, x1, y, hz); rusty(x0 + 1, x1 - 2, y, 1.4, 3, 3)
def cook_range(x0, x1, y, hi):                                         # a brick stove with an iron plate and a fire door, wood beside the fire
    d = 8; hz = 9; x0 += 1; x1 -= 1; m = (x0 + x1) / 2
    for j in range(4):
        n = 5; off = (j % 2) * (x1 - x0) / n / 2; xs = [x0] + [x0 + off + k * (x1 - x0) / n for k in range(0 if off else 1, n)] + [x1]; [box(a + .15, y + .2, j * 2.1 + .1, b - .15, y + d, j * 2.1 + 2, rgb('8d6a56', '9a7760', '7f5e4c'), bev=.1) for a, b in zip(xs, xs[1:]) if b - a > .4]
    box(x0 + .2, y + .5, 0, x1 - .2, y + d, hz - .6, hx('8a8272')); box(x0 - .3, y - .2, hz - .7, x1 + .3, y + d, hz, STEEL[1], bev=.2); [cyl(m + q, y + 3.6, hz, hz + .1, 2.4, STEEL[2], 14, ry=1.6) for q in (-4, 4)]
    box(m - 6, y - .3, 2, m - .6, y + .3, 6.4, CAST_L); [flat(m - 5, y - .3, 3 + k * 1.1, m - 1.6, 3.5 + k * 1.1, EMBER if k else EMBER2) for k in range(3)]; box(m + 1.4, y - .3, 1, m + 6.4, y + .3, 6.4, hx('1c1816')); [disc(m + 2.6 + k * 1.3 % 3.6, y - .3, 1.9 + (k // 3) * 1.6, .75, .75, .2, WOOD[4], 8) for k in range(5)]
    cyl(m + 4, y + 3.6, hz + .1, hz + 2.8, 2.1, two('5f7f8c', '3a4a50'), 14, ry=1.5); rod((x0 + 2.4, y + d - 1.4, hz), (x0 + 2.4, y + d - 1.4, hz + 12), 1.2, STEEL[1:3], 10)
def bottles_row(x0, x1, y, z, h, seed=0):
    x = x0; k = seed
    while x < x1 - .9: bottle(x, y, z, h * (1, .85, .95, .75)[k % 4], ('4a6350', '6e4a2a', '8a9490', '5a4a30', '4f6a70')[(k * 3 + seed) % 5]); x += 1.4; k += 1
def bottle_wood(x0, x1, y, hi):                                        # the bar's back shelf: three rows of bottles, a lamp-lit look
    d = 4; hz = 18; x0 += .3; x1 -= .3
    box(x0 + .5, y + d - .5, 0, x1 - .5, y + d, hz, hx('2a201a')); box(x0, y, 0, x1, y + d, 3.4, WOOD[2]); drawers(x0 + 1, x1 - 1, y, .5, 3, 1, WOOD[3], BRASS); [(box(x0, y + .3, z, x1, y + d, z + .7, WOOD[3]), bottles_row(x0 + 1.4, x1 - 1, y + 1.2, z + .7, 4, k)) for k, z in enumerate((3.2, 8.2, 13.2))]; [box(x, y, 0, x + 1, y + d, hz, WOOD[3]) for x in (x0, x1 - 1)]; box(x0 - .3, y - .3, hz, x1 + .3, y + d, hz + 1, WOOD[4], bev=.2)
def sofa_leather(x0, x1, y, hi):                                       # the leather armchair's sofa
    d = 7.5; m = (x0 + x1) / 2; x0 += .3; x1 -= .3
    [box(x, y + .5, 0, x + 1, y + 1.5, 1.5, WOOD[0]) for x in (x0 + 1, x1 - 2)]; soft(x0 + 1, y + 4.6, 1, x1 - 1, y + d, 9.6, LEATHER, 1.5); [soft(a, y + 4.3, 4.6, b, y + 5.6, 9, LEATHER2, .8, 2) for a, b in ((x0 + 2.8, m - .1), (m + .1, x1 - 2.8))]; soft(x0 + 2, y + .4, 1, x1 - 2, y + 5, 4, LEATHER, .5, 2); [soft(a, y, 3.6, b, y + 5, 5.5, LEATHER2, .8) for a, b in ((x0 + 2.6, m), (m, x1 - 2.6))]
    [soft(a, y, 1, b, y + 6.4, 6.8, LEATHER, 1.2) for a, b in ((x0, x0 + 3), (x1 - 3, x1))]; soft(x0 + 3.2, y + 3, 5.2, x0 + 7.4, y + 4.8, 8.4, hx('8a8468'), .8, 2); flat(m + 3, y, 4.3, m + 5, 4.8, hx('b0a080'))
def file_steel(x0, x1, y, hi, LSTEEL=LSTEEL, LSTEEL2=LSTEEL2):                                         # a four-drawer steel cabinet, one drawer left out
    d = 5; hz = 18; x0 += .3; x1 -= .3; c, c2 = LSTEEL, LSTEEL2; box(x0, y + .4, .6, x1, y + d, hz, c2); h = (hz - 1.4) / 4
    for i in range(4): f = y - (2.6 if i == 2 else 0); z = 1 + i * h; (box(x0 + .8, f + .4, z + .3, x1 - .8, y + .6, z + h - .9, c2), box(x0 + 1.2, f + .6, z + h - 1.2, x1 - 1.2, y + .4, z + h - .7, PAPER)) if i == 2 else None; box(x0 + .4, f, z + .15, x1 - .4, f + .4, z + h - .15, c); flat((x0 + x1) / 2 - 1.5, f, z + h - 1.8, (x0 + x1) / 2 + 1.5, z + h - .9, hx('cfc9b2')); flat((x0 + x1) / 2 - 1.2, f, z + 1.2, (x0 + x1) / 2 + 1.2, z + 1.7, STEEL[1])
    rusty(x0 + .5, x1 - .5, y, 1, 4, 3); box(x0 + 1.5, y + 1.5, hz, x0 + 6, y + 4.4, hz + .8, BOOKS[1]); box(x0 + 2, y + 1.7, hz + .8, x0 + 6.2, y + 4.3, hz + 1.5, BOOKS[3])
def cards(x, y, z): [box(x + a, y + b, z, x + a + 1, y + b + 1.4, z + .06, hx(c), shade=False) for a, b, c in ((0, 0, 'd8d4c4'), (1.2, .3, 'd8d4c4'), (4, 2.2, 'a85a4c'), (5, 2, 'd8d4c4'), (2.4, 3.4, 'd8d4c4'), (-1.6, 2.6, 'a85a4c'))]
def card_spool(x0, x1, y, hi):                                         # a cable drum on its side for a table, ammunition boxes to sit on
    m = (x0 + x1) / 2; bx = lambda x, yy, c: (box(x, yy, 0, x + 5.4, yy + 4, 4.6, c, bev=.2), box(x - .1, yy - .1, 3.4, x + 5.5, yy + .1, 3.8, STEEL[1])); bx(x0 + 2, y + 11, OLV); bx(x1 - 7.4, y + 11, WOOD[2:4])
    cyl(m, y + 7.5, 0, 1.4, 6.6, WOOD[2], 22, ry=4.6); cyl(m, y + 7.5, 1.4, 7, 3.4, WOOD[1], 16, ry=2.4); [rod((m + math.cos(a) * 3.4, y + 7.5 + math.sin(a) * 2.4, 1.4), (m + math.cos(a) * 3.4, y + 7.5 + math.sin(a) * 2.4, 7), .5, WOOD[3], 5) for a in (4, 4.4, 4.8, 5.2)]; cyl(m, y + 7.5, 7, 8.4, 8, WOOD[3], 24, ry=5.4); [box(m - 6.8 + k * 2.7, y + 3.4 + abs(k - 2.5) * .5, 8.4, m - 6.6 + k * 2.7, y + 11.6 - abs(k - 2.5) * .5, 8.42, WOOD[1], shade=False) for k in range(6)]; cyl(m, y + 7.5, 8.4, 8.45, 1.3, hx('1c1612'), 10, ry=.9)
    cards(m - 4, y + 4.6, 8.46); bottle(m + 3.4, y + 9, 8.4, 4, '6e4a2a'); mug(m + 4, y + 5.4, 8.4); box(m - 5.6, y + 8.4, 8.4, m - 3.6, y + 9.6, 9.2, hx('8a6a44')); bx(x0 + .4, y, WOOD[2:4]); bx(x1 - 5.8, y, OLV)

def tub(x0, x1, y, hi):                                                # a cast bath on claw feet, stained under the taps
    d = 9; x0 += .5; x1 -= .5; m = (x0 + x1) / 2; L = (x1 - x0) / 2
    for a in (x0 + 2.5, x1 - 4): box(a, y + 1.4, 0, a + 1.5, y + 2.8, 2.6, CAST_L, bev=.3); box(a, y + d - 2.5, 0, a + 1.5, y + d - 1.2, 2.6, CAST_)
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=26, radius1=.8, radius2=1, depth=6.4); bmesh.ops.scale(bm, vec=(L, d / 2, 1), verts=bm.verts); bmesh.ops.translate(bm, verts=bm.verts, vec=(m, y + d / 2, 5)); emit(bm, ENAMEL)
    cyl(m, y + d / 2, 8.2, 9, L + .2, ENAMEL, 26, ry=d / 2 + .2); cyl(m, y + d / 2, 9, 9.05, L - 1.2, hx('8b8e84'), 26, ry=d / 2 - 1.1); cyl(m + .6, y + d / 2 + .5, 9.05, 9.1, L - 2.6, hx('6c6f66'), 24, ry=d / 2 - 2)
    for q in (0, 1.8): rod((x0 + 1.6 + q, y + d - 1.6, 9), (x0 + 1.6 + q, y + d - 1.6, 11.4), .45, STEEL[4], 6)
    rod((x0 + 2.5, y + d - 1.6, 11), (x0 + 3.8, y + d - 3, 10.4), .4, STEEL[4], 6); [flat(x0 + 3.4 + k * .7, y + .45 + k * .02, 3.4 + k, x0 + 3.9 + k * .7, 7, hx('a89a78'), .1) for k in range(3)]; flat(x1 - 6, y + .6, 3, x1 - 5, 3.5, CHIP[0])
# ------------------------------------------------------------ sides and backs: the same model turned where it stands
TURN = None                                                            # (which way its front looks, left end, right end, front, depth, middle on the canvas, how much its length is shortened)
_flip = emit
def emit(bm, col, shade=True):
    if TURN:
        way, a, b, y, d, cx, sq, sl, wd = TURN; mid = sl * (b - a) * sq / 2
        for v in bm.verts:
            px, py = v.co.x, v.co.y - y
            if way != 'n': py = (py - d / 2) * wd + d / 2
            if way == 'e': v.co.x, v.co.y = cx + d / 2 - py + sl * (px - a) * sq - mid, y + (px - a) * sq
            elif way == 'w': v.co.x, v.co.y = cx - d / 2 + py - sl * (b - px) * sq + mid, y + (b - px) * sq
            else: v.co.x, v.co.y = a + b - px, y + d - py
    return _flip(bm, col, shade)
def turned(f, front, way, d, sq=1.0, slant=0.0, wide=1.0):
    """f seen from another side. front = its sprite seen from the front (its length); sq shortens the length lying away from you, so it keeps to its tile and does not hide the wall behind;
    slant leans it so a slice of its front shows (as today's side views do: a true side is a bare post);
    wide makes it that much deeper than it is, for the same reason."""
    x, y_, w, h = META[front][:4]; t = today(front)[..., 3] > 127; ys, xs = np.nonzero(t); L, hi0 = (xs.max() + 1 - xs.min()) / 2, (ys.max() + 1 - ys.min()) / 2
    def g(x0, x1, y, hi):
        global TURN
        if way == 'n': TURN = (way, x0, x1, y, d, 0, 1, 0, 1); f(x0, x1, y, hi)
        else: TURN = (way, 0, L, y, d, (x0 + x1) / 2, sq, slant, wide); f(0, L, y, hi0)
        TURN = None
    ROOM[g] = 16; SIDE[g] = 3 if slant else 0; return g
def desk_back(f, d, col):                                              # seen from behind a desk shows its panel, and what stands on it
    def g(x0, x1, y, hi): f(x0, x1, y, hi); box(x0 + 1, y + d - .2, .8, x1 - 1, y + d, 7, col); box(x0 + 2, y + d - .2, 2, x1 - 2, y + d + .3, 6, col)
    return g

chair_dark = lambda *a: chair_club(*a, rgb('5e4a38', '574431'), rgb('6b5542', '644e3b'))
dw, ds = desk_back(desk_wood, 9, WOOD[2]), desk_back(desk_steel, 9, two('78836f', '707b68'))
SET = {'p_footlocker_0': locker_box, 'p_stash_footlocker_0': locker_box, 'p_stash_footlocker_open_0': lambda *a: locker_box(*a, True), 'p_armchair_0': chair_club, 'p_armchair_1': chair_wood, 'p_armchair_2': chair_dark,
       'p_lockers_0': lockers_3, 'p_lockers_1': lockers_2, 'p_bunkbed_0': bunk_iron, 'p_goodsshelf_0': shelf_wood, 'p_stove_0': stove_pot, 'p_bench_0': bench_plain, 'p_stool_0': stool_round, 'p_desk_0': desk_wood, 'p_desk_1': desk_steel,
       'p_workbench_0': work_steel, 'p_maptable_0': map_trestle, 'p_barcounter_0': bar_tin, **PIECES}
for way in 'enw':
    for v, f in enumerate((lockers_3, lockers_2)): SET[f'p_lockers_f{way}_{v}'] = turned(f, 'p_lockers_0', way, 5, .65, .26, 1.6)
    for v, f in enumerate((dw, ds)): SET[f'p_desk_f{way}_{v}'] = turned(f, 'p_desk_0', way, 9, .75, .15)
for way in 'ew': SET[f'p_bunkbed_{way}_0'] = turned(bunk_iron, 'p_bunkbed_0', way, 7, .72, .18, 1.1); SET[f'p_goodsshelf_{way}_0'] = turned(shelf_wood, 'p_goodsshelf_0', way, 4.5, .62, .28, 1.5)

def dyed(f, wool):                                                     # the same bed under another blanket
    def g(*a):
        global WOOL
        keep = WOOL; WOOL = wool; f(*a); WOOL = keep
    ROOM[g] = 9; return g
PLUM = rgb('6e5a5c', '685457'); file_olive = lambda *a: file_steel(*a, LOLIVE, LOLIVE2)
MORE = {'p_diningset_0': dining_plank, 'p_boxstack_0': boxes_crate, 'p_weaponrack_0': rack_wood, 'p_officedesk_0': office_type, 'p_floorlamp_0': lamp_cloth, 'p_noticeboard_0': board_roof, 'p_plant_0': plant_clay, 'p_nightstand_0': night_crate,
        'p_wardrobe_0': ward_paint, 'p_wardrobe2_s_0': ward_paint, 'p_bed_0': bed_iron, 'p_bed2_s_0': dyed(cot_a_n, PLUM), 'p_bed2_e_0': dyed(cot_a, PLUM), 'p_bed2_w_0': dyed(cot_a_w, PLUM), 'p_radiotable_0': radio_army, 'p_toilet_0': wc_low, 'p_wc_s_0': wc_low,
        'p_washbasin_0': basin_ped, 'p_basin_s_0': basin_ped, 'p_bathtub2_s_0': tub, 'p_shopcounter_0': shop_barrel, 'p_kitchencounter_0': kit_paint, 'p_kcounter_s_0': kit_paint, 'p_kstove_s_0': cook_range, 'p_ksink_s_0': sink_a, 'p_kfridge_s_0': fridge_b,
        'p_bottleshelf_0': bottle_wood, 'p_sofa_0': sofa_leather, 'p_cabinet_0': file_steel, 'p_cabinet_1': file_olive, 'p_cardtable_0': card_spool, 'p_bathtub2_e_0': turned(tub, 'p_bathtub2_s_0', 'e', 9, .6), 'p_kcounter_e_0': turned(kit_paint, 'p_kcounter_s_0', 'e', 7.5, .6, .1)}
for v, f in enumerate((file_steel, file_olive)): MORE[f'p_cabinet_fn_{v}'] = turned(f, 'p_cabinet_0', 'n', 5)
for way in 'ew':
    MORE[f'p_cabinet_f{way}_0'] = turned(file_steel, 'p_cabinet_0', way, 5, .9, .2, 1.6)                       # (the game has one side view of it)
    for name, f, front, d, sq, slant, wide in (('wardrobe2', ward_paint, 'p_wardrobe2_s_0', 5, .8, .26, 1.5), ('sofa', sofa_leather, 'p_sofa_0', 7.5, .6, .1, 1.2), ('kstove', cook_range, 'p_kstove_s_0', 8, .6, .15, 1.3), ('ksink', sink_a, 'p_ksink_s_0', 7, .7, .12, 1.3),
                                               ('kfridge', fridge_b, 'p_kfridge_s_0', 5, .9, .2, 1.7), ('wc', wc_low, 'p_wc_s_0', 9.6, .85, 0, 1.1), ('basin', basin_ped, 'p_basin_s_0', 7, .8, 0, 1.1)): MORE[f'p_{name}_{way}_0'] = turned(f, front, way, d, sq, slant, wide)
for f in MORE.values(): ROOM.setdefault(f, 13); SIDE.setdefault(f, 2)
SET.update(MORE)
for f in SET.values(): ROOM.setdefault(f, 6)
ROOM.update({stove_pot: 11, bunk_iron: 9, work_steel: 7})
for name, f in SET.items(): piece(name, f)
# its sheet is written by props/pack_game.py now: every prop, these redone among them (2026-12-29). Writing it here would put back the 92 old pictures
