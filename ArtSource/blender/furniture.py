"""The furniture set in Blender: the twelve pieces the maps use most (PROP_USE=1), two models of each for Yan to pick from. CHOICE STAGE (2026-12-29), not in the game.
Everything it stands on comes from clinic.py (which stands on skin.py): soft boxes, blankets, bottles, the one soft shadow.
Run:  python3.11 ArtSource/blender/furniture.py <today's atlas dir> <out dir> <1|2>      -> skin_clinic.png, _n.png, _meta.txt (the names the village map's atlas uses, to try them on it)"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); DEST, PICK = sys.argv[2], int(sys.argv[3]) - 1
exec(open(f'{HERE}/clinic.py').read().split('for name, f in PIECES.items(): piece(name, f)')[0])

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
def locker_box(x0, x1, y, hi):                                         # the army footlocker without the medic's cross: olive boards, steel corners, a stencilled plate
    d = 6; hz = 7.5; x0 += .5; x1 -= .5; m = (x0 + x1) / 2
    box(x0, y, .5, x1, y + d, hz - 2, OLV); box(x0, y, hz - 1.5, x1, y + d, hz, OLV[1], bev=.5); box(x0 + .3, y + .3, hz - 2.2, x1 - .3, y + d, hz - 1.4, STEEL[0])
    for k in (1, 2): box(x0 + 1.5, y + k * 2, hz, x1 - 1.5, y + k * 2 + .5, hz + .05, hx('4a4e34'), shade=False)
    for x in (x0, x1 - 1.5):
        for z in (.5, hz - 1.5): box(x - .2, y - .3, z, x + 1.7, y + 1, z + 1.5, STEEL[3])
        box(x, y + d - 1.5, hz - .5, x + 1.5, y + d + .1, hz + .2, STEEL[3]); box(x, y, hz - .5, x + 1.5, y + 1.2, hz + .2, STEEL[3])
    for x in (x0 + 3.5, x1 - 4.5): box(x, y - .4, hz - 3, x + 1, y, hz - 1, STEEL[4])
    flat(m - 2, y, 2, m + 2, 4, hx('b8b296')); flat(m - 1.5, y - .2, 2.7, m + 1.5, 3.2, hx('4a4a3a'), .15)
def chair_club(x0, x1, y, hi):                                         # a worn leather club chair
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
    d = 5; hz = hi - d; w = (x1 - x0) / 3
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
    d = 5; hz = hi - d; m = (x0 + x1) / 2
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
bunk_iron, bunk_wood = bunk(True), bunk(False)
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
def shelf_steel(x0, x1, y, hi):                                        # a depot rack: ammunition boxes, a jerrycan, cartons
    d = 4.5; hz = 16.5; x0 += .5; x1 -= .5; st = 5
    box(x0 + .5, y + d - .3, 1, x1 - .5, y + d, hz, hx('23282a'))
    for k in range(4): box(x0, y, .8 + k * st, x1, y + d, 1.4 + k * st, STEEL[3])
    z = 1.4; box(x0 + 1.5, y + .3, z, x0 + 7, y + 3, z + 3.2, OLV); flat(x0 + 2.5, y + .3, z + 1, x0 + 5.5, z + 1.6, hx('c8bf90')); box(x0 + 7.5, y + .3, z, x0 + 13, y + 3, z + 3.2, OLV); flat(x0 + 8.5, y + .3, z + 1, x0 + 11.5, z + 1.6, hx('c8bf90')); box(x0 + 14, y + .4, z, x0 + 17.5, y + 2.4, z + 3.8, rgb('6a3a2c')); flat(x0 + 14.8, y + .4, z + 1, x0 + 16.8, z + 1.4, hx('8a5240'))
    goods(x0 + 1.5, x1 - 1, y + .4, 1, st, 1.4 + st)
    z = 1.4 + 2 * st; box(x0 + 1.5, y + .3, z, x0 + 6, y + 3, z + 3, tuple(v * 1.3 for v in hx('94744c'))); box(x0 + 6.5, y + .3, z, x0 + 11.5, y + 3, z + 2.2, tuple(v * 1.3 for v in hx('8a6a44'))); [bottle(x0 + 12.5 + i * 1.3, y + .5, z, 3.2, c) for i, c in enumerate(('4a6350', '6e4a2a', '4a6350', '8a9490'))]
    for x in (x0, x1 - 1): box(x, y - .2, 0, x + 1, y + .5, hz + .6, STEEL[4]); box(x, y + d - .5, 0, x + 1, y + d, hz + .6, STEEL[2])
    soft(x0 + 3, y + 1, hz - .1, x0 + 12, y + 3.5, hz + 1.6, OLV, .7, 2)
def stove_pot(x0, x1, y, hi):                                          # a pot-bellied stove: cast drum on legs, a glowing door, the pipe, a kettle, split logs beside it
    cx = (x0 + x1) / 2 - 1; cy = y + 4
    for x in (cx - 3, cx + 2.2): box(x, y + 2, 0, x + .8, y + 2.8, 2, CAST_)
    for z0, z1, r in ((1.8, 3, 3.6), (3, 6.5, 4.4), (6.5, 9, 4.0), (9, 9.8, 4.6)): cyl(cx, cy, z0, z1, r, CAST_L if r > 4.3 else CAST_, 18, ry=r * .72)
    f = cy - 4.4 * .72; box(cx - 2, f - .4, 3.2, cx + 2, f + .6, 6.4, CAST_L); flat(cx - 1.3, f - .4, 3.8, cx + 1.3, 5.6, EMBER); flat(cx - .8, f - .5, 3.8, cx + .8, 4.6, EMBER2, .2)
    for x in (cx - .7, cx + .4): flat(x, f - .7, 3.8, x + .3, 5.6, hx('2a2422'), .1)
    rod((cx + .5, cy + 1.6, 9.5), (cx + .5, cy + 1.6, 22), 1.2, STEEL[1:3], 10); cyl(cx + .5, cy + 1.6, 15, 15.8, 1.5, STEEL[3], 10)
    cyl(cx - 1.8, cy - .8, 9.8, 12, 1.7, two('9aa0a0', 'a8aeae'), 12, ry=1.3); rod((cx - 3.4, cy - .8, 10.8), (cx - 4.6, cy - .8, 11.9), .35, STEEL[4], 6)
    for dx, z in ((0, 0), (2.5, 0), (1.2, 2.1)): disc(x1 - 3.4 + dx, y + 1.6, z + 1.2, 1.25, 1.2, 3, WOOD[2]); disc(x1 - 3.4 + dx, y - 1.4, z + 1.2, .8, .8, .1, hx('c09a68'), shade=False)
def stove_range(x0, x1, y, hi):                                        # a cast kitchen range: hotplates, an oven, a fire door with light behind its slots
    d = 7; hz = 9; x0 += .5; x1 -= .5; m = (x0 + x1) / 2
    for x in (x0 + .5, x1 - 1.7): box(x, y + .3, 0, x + 1.2, y + 1.5, 1.5, CAST_)
    box(x0, y + .2, 1.3, x1, y + d, hz - .7, CAST_L); box(x0 - .4, y - .3, hz - .8, x1 + .4, y + d, hz, STEEL[1])
    box(x0 + 5, y - .2, 2.3, x1 - .8, y + .2, 7.2, CAST_); box(x0 + 6, y - .8, 6, x1 - 1.8, y - .3, 6.5, BRASS); flat(x0 + 6.5, y - .2, 3.3, x1 - 2.3, 5, hx('4e5458'))
    box(x0 + .8, y - .2, 4.4, x0 + 4.3, y + .2, 7.2, CAST_); [flat(x0 + 1.4, y - .2, z, x0 + 3.7, z + .4, EMBER2 if z < 5.3 else EMBER) for z in (5, 5.8, 6.5)]; box(x0 + .8, y - .2, 2.3, x0 + 4.3, y + .2, 3.8, CAST_)
    for x in (x0 + 3, x1 - 3.6): cyl(x, y + 3, hz, hz + .1, 2, CAST_, 14, ry=1.5); cyl(x, y + 3, hz + .1, hz + .15, 1.1, STEEL[2], 12, ry=.8)
    cyl(x1 - 3.6, y + 3, hz + .1, hz + 2.6, 2, two('5f7f8c', '3a4a50'), 14, ry=1.5); box(x1 - 6.2, y + 2.7, hz + 1.8, x1 - 1, y + 3.2, hz + 2.2, CAST_)
    box(x0, y + d - .8, hz, x1, y + d, hz + 3, CAST_L); rod((x0 + 2.5, y + d - 1, hz), (x0 + 2.5, y + d - 1, hz + 11), 1.1, STEEL[1:3], 10)
def bench_plain(x0, x1, y, hi):                                        # two thick planks on trestle legs
    d = 5; x0 += .5; x1 -= .5
    for x in (x0 + 2, x1 - 3.5): box(x, y + .5, 0, x + 1.5, y + d - .5, 5, WOOD[1:3]); box(x - .3, y + .3, 0, x + 1.8, y + d - .3, .8, WOOD[1])
    box(x0 + 3, y + 2, 2, x1 - 3, y + 2.6, 3, WOOD[1])
    for k in range(2): box(x0, y + k * 2.55, 5, x1, y + k * 2.55 + 2.4, 6.4, WOOD[3 - k:5 - k], bev=.2)
    for x in (x0 + 2.5, x1 - 3): box(x, y + 1, 6.4, x + .5, y + 1.5, 6.45, WOOD[0], shade=False); box(x, y + 3.6, 6.4, x + .5, y + 4.1, 6.45, WOOD[0], shade=False)
    box(x0 + 9, y + 1.8, 6.4, x0 + 14, y + 2.1, 6.45, WOOD[1], shade=False)
def bench_back(x0, x1, y, hi):                                         # a waiting-room bench: slats on an iron frame, with a back
    d = 5.5; x0 += .5; x1 -= .5
    for x in (x0 + 1.5, x1 - 2.5): box(x, y, 0, x + 1, y + 1, 5, IRONW); box(x, y + d - 1, 0, x + 1, y + d, 10.5, IRONW); box(x, y, 4.4, x + 1, y + d, 5, IRONW)
    for k in range(3): box(x0, y + k * 1.6, 5, x1, y + k * 1.6 + 1.2, 5.8, rgb('7a8a70', '718168') if k != 1 else rgb('8a7a5c'), bev=.1)
    for k in range(2): box(x0, y + d - 1.5, 7 + k * 2, x1, y + d - .9, 8.5 + k * 2, two('7a8a70', '718168'))
    rusty(x0 + 2, x1 - 2, y + d - 1.5, 7, 9.5, 4)
def stool_round(x0, x1, y, hi):                                        # a three-legged milking stool, its seat worn pale
    cx = (x0 + x1) / 2; cy = y + 3
    for a, b in (((cx - 2.5, cy - 1, 7), (cx - 4.6, cy - 2, 0)), ((cx + 2.5, cy - 1, 7), (cx + 4.6, cy - 2, 0)), ((cx, cy + 1.5, 7), (cx, cy + 2.8, 0))): rod(a, b, .75, WOOD[2:4], 7)
    rod((cx - 3.4, cy - 1.4, 3.2), (cx + 3.4, cy - 1.4, 3.2), .4, WOOD[2], 6)
    cyl(cx, cy, 7, 8.6, 5, WOOD[3], 20, ry=3.5); cyl(cx, cy, 8.6, 8.7, 4.4, WOOD[4], 20, ry=3); cyl(cx + .5, cy, 8.7, 8.75, 2, hx('b08a5a'), 14, ry=1.2)
def stool_steel(x0, x1, y, hi):                                        # a canteen stool: steel tube, a square painted seat
    m = (x0 + x1) / 2; a, b, d = m - 4.5, m + 4.5, 6
    legs(a + .3, b - .3, y + .3, d - .6, 7, STEEL[2:4]); box(a + .5, y + .4, 2.5, b - .5, y + .9, 3.1, STEEL[3])
    box(a, y, 7, b, y + d, 8.3, two('6d8a94', '66828c'), bev=.4); box(m - 1.5, y + d / 2 - .3, 8.3, m + 1.5, y + d / 2 + .3, 8.35, hx('2c383c'), shade=False)
    for x, z in ((a + 1, 8.35), (b - 2.5, 8.35)): box(x, y + 1, 8.3, x + 1, y + 1.5, z, WOOD[3], shade=False)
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
def work_wood(x0, x1, y, hi):                                          # a joiner's bench: a thick scarred top, a vise, drawers, a shelf with a toolbox under
    d = 8; hz = 8.5; x0 += .5; x1 -= .5
    box(x0 + .5, y + d - 1, 0, x1 - .5, y + d, hz, WOOD[0]); legs(x0 + .3, x1 - .3, y + .3, d - .3, hz - 1.5, WOOD[2:4], 1.8)
    box(x0 + 1.5, y + .8, 1, x1 - 1.5, y + d, 1.8, WOOD[2]); box(x1 - 9, y + 1.5, 1.8, x1 - 3, y + 5, 4.6, rgb('8a3f30')); box(x1 - 7.5, y + 1.8, 4.6, x1 - 4.5, y + 2.4, 5.4, STEEL[3]); box(x0 + 3, y + .5, 3, x0 + 9, y + d, hz - 1.5, WOOD[1]); drawers(x0 + 3.3, x0 + 8.7, y + .5, 3.1, hz - 1.6, 2, WOOD[3], STEEL[4])
    for k in range(3): box(x0, y + k * 2.7, hz - 1.5, x1, y + k * 2.7 + 2.6, hz, WOOD[2 + k % 2:4 + k % 2], bev=.15)
    vise(x0 + 1, y + .3, hz); bench_tools(x0 + 9, y + 3, hz); box(x1 - 6, y + 4.5, hz, x1 - 2, y + 7, hz + 2, hx('6a5a3a')); [box(x1 - 5.6 + k, y + 5, hz + 2, x1 - 5.1 + k, y + 5.5, hz + 3.6, (WOOD[4], STEEL[4], hx('a04838'), STEEL[3])[k]) for k in range(4)]
    box(x0 + 7, y + 1, hz, x0 + 10, y + 1.5, hz + .05, WOOD[0], shade=False)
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
def map_table(x0, x1, y, hi):                                          # a staff table: heavy legs, the map pinned flat, a lamp, a mug
    d = 11; hz = 8; x0 += .5; x1 -= .5
    legs(x0 + .5, x1 - .5, y + .5, d - 1, hz - 1, WOOD[1:3], 1.8); box(x0 + 1.5, y + .7, hz - 2.6, x1 - 1.5, y + 1.3, hz - 1, WOOD[2]); box(x0, y, hz - 1, x1, y + d, hz, WOOD[2:4], bev=.2)
    the_map(x0 + 1.5, x1 - 1.5, y + 1, y + d - 1, hz + .1); lamp(x1 - 3, y + d - 2.4, hz, '6a3a30'); mug(x0 + 1, y + d - 3, hz)
def map_trestle(x0, x1, y, hi):                                        # a door laid over two crates, the map held down by whatever was at hand
    d = 11; hz = 8; x0 += .5; x1 -= .5
    for a, b in ((x0 + 1, x0 + 7), (x1 - 7, x1 - 1)): box(a + .3, y + 1.3, 0, b - .3, y + d - 1, hz - 1, WOOD[0]); [box(a, y + 1, k * 2.4 + .2, b, y + 1.5, k * 2.4 + 2.3, WOOD[2:4]) for k in range(3)]; [box(x, y + .7, 0, x + 1, y + 1.5, hz - 1, WOOD[3]) for x in (a, b - 1)]
    for k in range(4): box(x0, y + k * 2.75, hz - 1, x1, y + k * 2.75 + 2.6, hz, rgb('6f7f78', '687871', '76867f'), bev=.1)
    the_map(x0 + 2.5, x1 - 3, y + 1.2, y + d - 1.6, hz + .1); mug(x0 + 2.5, y + d - 3.4, hz + .1); box(x1 - 6, y + 1.4, hz + .1, x1 - 3.4, y + 3.8, hz + 1.2, OLV); rod((x0 + 3, y + 2, hz + .5), (x0 + 6.5, y + 1.6, hz + .5), .3, STEEL[4], 6); box(x0 + 2, y + 1.7, hz + .1, x0 + 3.2, y + 2.3, hz + .8, WOOD[1]); cyl(x1 - 4.5, y + d - 3, hz, hz + 2.6, 1, two('a8966a', 'd8b060'), 8)
def bar_things(x0, x1, y, z):
    for x, h, c in ((x0 + 2, 4.2, '4a6350'), (x0 + 3.5, 3.6, '6e4a2a'), (x1 - 6, 4.4, '6e4a2a'), (x1 - 4.4, 3.8, '8a9490')): bottle(x, y + 2.8, z, h, c)
    for x in (x0 + 8, x0 + 10, x0 + 15): cyl(x, y + 2, z, z + 1.5, .7, two('a4b4b4', 'b8c6c6'), 8)
    box(x0 + 17.5, y + 1.4, z, x0 + 20, y + 3, z + .3, hx('8a8a7a'))
def bar_panel(x0, x1, y, hi):                                          # a proper bar: panelled front, a dark polished top, a brass rail
    d = 5.5; hz = 11; x0 += .5; x1 -= .5; n = 4; w = (x1 - x0 - 1) / n
    box(x0 + .5, y + .8, 0, x1 - .5, y + d, hz - 1.2, WOOD[2]); box(x0 + .3, y + .3, 0, x1 - .3, y + 1, 1.4, WOOD[1])
    for i in range(n): a = x0 + .5 + i * w; box(a + .6, y + .4, 2.2, a + w - .6, y + .8, hz - 2.2, WOOD[3], bev=.2); box(a + 1.6, y + .1, 3.2, a + w - 1.6, y + .5, hz - 3.2, WOOD[2])
    box(x0 - .3, y - .5, hz - 1.2, x1 + .3, y + d, hz, rgb('6a3e2a', '633a27'), bev=.3); rod((x0 + .5, y - .9, 2.6), (x1 - .5, y - .9, 2.6), .4, BRASS, 6); bar_things(x0, x1, y, hz)
def bar_tin(x0, x1, y, hi):                                            # a bar knocked together: corrugated tin front, a plank top, a crate at one end
    d = 5.5; hz = 11; x0 += .5; x1 -= .5
    box(x0 + .5, y + 1, 0, x1 - .5, y + d, hz - 1.2, hx('2c2622')); k = 0; x = x0 + .5
    while x < x1 - .6: box(x, y + (.4 if k % 2 else .7), .3, x + 1, y + 1.2, hz - 1.4, two('7f8a88', '76817f') if k % 2 else two('626d6b', '5b6664')); x += 1; k += 1
    rusty(x0 + 1, x1 - 1, y + .4, .5, 8, 16); [flat(a, y + .4, .3, a + 2.5, 1 + rnd.choice((0, .5, 1)), rnd.choice(CHIP)) for a in (x0 + 2, x0 + 11, x0 + 19)]
    for x in (x0, x1 - 1.4, (x0 + x1) / 2 - .7): box(x, y + .1, 0, x + 1.4, y + 1, hz - 1.2, WOOD[3])
    for q in range(2): box(x0 - .3, y - .5 + q * 3, hz - 1.2, x1 + .3, y + 2.4 + q * 3, hz, WOOD[3 + q % 2:5], bev=.15)
    bar_things(x0, x1, y, hz)

SET = {'p_footlocker_0': (locker_box, chest_b), 'p_armchair_0': (chair_club, chair_wood), 'p_lockers_0': (lockers_3, lockers_2), 'p_bunkbed_0': (bunk_iron, bunk_wood), 'p_goodsshelf_0': (shelf_wood, shelf_steel), 'p_stove_0': (stove_pot, stove_range),
       'p_bench_0': (bench_plain, bench_back), 'p_stool_0': (stool_round, stool_steel), 'p_desk_0': (desk_wood, desk_steel), 'p_workbench_0': (work_wood, work_steel), 'p_maptable_0': (map_table, map_trestle), 'p_barcounter_0': (bar_panel, bar_tin)}
ROOM.update({f: 5 for fs in SET.values() for f in fs}); ROOM.update({stove_pot: 11, stove_range: 9, bunk_iron: 9, bunk_wood: 9, work_steel: 7})
for name, fs in SET.items(): piece(name, fs[PICK])
if DEST != '-': os.makedirs(DEST, exist_ok=True); OUT = DEST; write()
