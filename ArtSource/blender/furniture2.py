"""The rest of the household furniture in Blender: twenty pieces, two models of each for Yan to pick from. CHOICE STAGE (2026-12-29), not in the game.
Run:  python3.11 ArtSource/blender/furniture2.py <today's atlas dir> <out dir> <1|2>      -> <out dir>/skin_furniture2{.bytes,_n.bytes,_meta.txt}"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); DEST, PICK = sys.argv[2], int(sys.argv[3]) - 1
exec(open(f'{HERE}/furniture.py').read().split('\nSET = {')[0])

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
def dining_cloth(x0, x1, y, hi):                                       # a kitchen table under oilcloth, tube steel chairs
    m = (x0 + x1) / 2; chair(m - 2.5, y + 9, STEEL[2:4]); a, b, d = x0 + 2, x1 - 2, 10
    legs(a + .6, b - .6, y + .6, d - 1, 7, STEEL[2:4], 1); box(a, y, 7.2, b, y + d, 8, two('8fa39c', '95a9a2')); box(a, y - .2, 5.4, b, y + .2, 7.8, two('7d928b', '7d928b'))
    for k in range(1, 6): box(a + k * (b - a) / 6 - .25, y, 8, a + k * (b - a) / 6 + .25, y + d, 8.02, hx('87998f'), shade=False)
    for k in range(1, 4): box(a, y + k * 2.5 - .25, 8, b, y + k * 2.5 + .25, 8.02, hx('87998f'), shade=False)
    cyl(m - 2.5, y + 5, 8, 10.8, 1.6, two('5f7f8c', '6f8f9c'), 12, ry=1.2); mug(m + 2, y + 2, 8); mug(m + 3.4, y + 6, 8, '8a5a40'); plate(m - 3.5, y + 2, 8, 1.4); chair(x0 + .8, y - 1, STEEL[2:4], False, 4) if False else None
def carton(x0, y, z, x1, d, h, c='9a7a50'):
    box(x0, y, z, x1, y + d, z + h, two(c, c)); flat(x0, y, z + h - .5, x1, z + h, tuple(v * .8 for v in hx(c)), .1); box((x0 + x1) / 2 - .5, y, z + h, (x0 + x1) / 2 + .5, y + d, z + h + .05, hx('c8b48a'), shade=False); flat((x0 + x1) / 2 - .5, y, z + h - 1.6, (x0 + x1) / 2 + .5, z + h, hx('b8a478'), .15)
def boxes_card(x0, x1, y, hi):                                         # cartons and folded blankets on a pallet
    d = 7; [box(x0 + .5 + k * (x1 - x0 - 3.5) / 2, y + .3, 0, x0 + 3 + k * (x1 - x0 - 3.5) / 2, y + d, 1.5, WOOD[1]) for k in range(3)]; [box(x0, y + k * 2.4, 1.5, x1, y + k * 2.4 + 2.1, 2.2, WOOD[2:4]) for k in range(3)]
    carton(x0 + .8, y + .6, 2.2, x0 + 10.5, 6, 6.5); carton(x0 + 4, y + 1.6, 8.7, x0 + 12, 5, 5.2, 'a5855a'); flat(x0 + 2, y + .6, 4, x0 + 5, 6, hx('d0c8ae'), .2)
    for k, c in enumerate(('6f7468', '7a6a50', '686e72')): soft(x0 + 11.6, y + .8, 2.2 + k * 2, x1 - .8, y + 6.4, 4.4 + k * 2, hx(c), .7, 2)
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
def rack_steel(x0, x1, y, hi):                                         # an armoury cage: steel frame, mesh doors half open, ammunition at the foot
    d = 5; hz = 17; x0 += .5; x1 -= .5
    flat(x0, y + d - .4, 1, x1, hz, hx('76827f')); box(x0, y + .5, .8, x1, y + d, 1.6, STEEL[2]); box(x0, y, hz - 1, x1, y + d, hz, STEEL[3])
    for k in range(4): rifle(x0 + 1.4 + k * 3.2, y + 2.4, 4.4, (11.4, 10.4, 11.4, 9.6)[k], (hx('3c4448'), hx('8a5a34'), hx('4f5a40'), hx('3c4448'))[k])
    box(x0 + 1.5, y + 1.2, 1.6, x0 + 6.5, y + 3.4, 4.6, OLV); box(x0 + 7.5, y + 1.2, 1.6, x0 + 12.5, y + 3.4, 4, OLV); flat(x0 + 2.3, y + 1.2, 2.6, x0 + 5.7, 3.2, hx('c8bf90'))
    m = (x0 + x1) / 2; [box(x, y, 1.6, x + .3, y + .3, hz - 1, STEEL[2]) for x in np.arange(x0 + 1.4, m - .6, 2.4)]; [box(x0 + .5, y, z, m - .5, y + .3, z + .3, STEEL[2]) for z in np.arange(5, hz - 1, 5)]
    for x in (x0, x1 - 1, m - .6): box(x, y - .1, 0, x + 1, y + .8, hz, STEEL[3] if x != m - .6 else STEEL[2])
def typewriter(x, y, z): box(x, y, z, x + 6, y + 3, z + 1.4, hx('3c4246'), bev=.4); box(x + .3, y + 2.6, z, x + 5.7, y + 5, z + 3, hx('454c50'), bev=.5); box(x - .4, y + 3.4, z + 3, x + 6.4, y + 4.4, z + 4, hx('25292b')); box(x + 1.2, y + 3.8, z + 3.8, x + 4.8, y + 4.2, z + 6.6, two('d0cab2', 'd0cab2')); [box(x + .8 + i * .9, y + .5 + j * .9, z + 1.4, x + 1.3 + i * .9, y + 1 + j * .9, z + 1.6, hx('b8b4a4'), shade=False) for i in range(5) for j in range(2)]
def office_type(x0, x1, y, hi):                                        # the officer's desk: dark wood, a typewriter, a stack of files
    d = 9; hz = 8; x0 += .5; x1 -= .5; c = rgb('5a3c28', '624330')
    box(x0 + .5, y + d - 1, 0, x1 - .5, y + d, hz - 1, WOOD[0])
    for a, b in ((x0 + .5, x0 + 5.5), (x1 - 5.5, x1 - .5)): box(a, y + .5, 0, b, y + d, hz - 1, c[0]); drawers(a + .4, b - .4, y + .5, .5, hz - 1.2, 3, c, BRASS)
    box(x0, y, hz - 1, x1, y + d, hz, rgb('6e4c34', '755239'), bev=.3); typewriter(x0 + 6, y + 1.5, hz); box(x1 - 5, y + 2, hz, x1 - 1.2, y + 5.5, hz + .4, PAPER); [box(x0 + 1 + k * .2, y + 4, hz + k * .8, x0 + 4.8 - k * .1, y + 7.5, hz + .7 + k * .8, BOOKS[k]) for k in range(3)]; mug(x1 - 3, y + 6.5, hz)
def office_term(x0, x1, y, hi):                                        # an institute desk: steel, an old screen still glowing, a keyboard
    d = 9; hz = 8; x0 += .5; x1 -= .5; c, c2 = two('949a94', '8b918b'), two('7f867f', '787f78')
    box(x0 + .5, y + d - 1, 1, x1 - .5, y + d, hz - 1, hx('2b2f2f')); box(x1 - 6, y + .5, .8, x1 - .5, y + d, hz - 1, c2); drawers(x1 - 5.6, x1 - .9, y + .5, 1, hz - 1.2, 3, c, STEEL[0]); legs(x0 + .5, x0 + 2, y + .5, d - 1, hz - 1, STEEL[2])
    box(x0, y, hz - 1, x1, y + d, hz, c, bev=.3); box(x0 + 4, y + 4, hz, x0 + 12, y + d - .3, hz + 6.4, two('b0ac98', 'a6a28e'), bev=.6); flat(x0 + 4.8, y + 4, hz + 1.4, x0 + 10, hz + 5.6, hx('16241c')); [flat(x0 + 5.3, y + 3.7, hz + 4.6 - k, x0 + 5.3 + w, hz + 5 - k, hx('5fbf7c'), .1) for k, w in enumerate((3.6, 2.4, 3, 1.2))]; flat(x0 + 10.6, y + 4, hz + 1.6, x0 + 11.4, hz + 2.2, hx('c04a38'))
    box(x0 + 4, y + 1, hz, x0 + 11.5, y + 3, hz + .7, two('a6a28e', 'b4b09c')); [box(x0 + 4.6 + i, y + 1.4 + j * .8, hz + .7, x0 + 5.1 + i, y + 1.8 + j * .8, hz + .75, hx('6a685c'), shade=False) for i in range(7) for j in range(2)]; box(x1 - 5, y + 2, hz, x1 - 1.5, y + 5, hz + .4, PAPER); mug(x1 - 3, y + 6, hz, '8a5a40')
def lamp_cloth(x0, x1, y, hi):                                         # a sitting-room lamp: turned stand, a yellowed shade
    m = (x0 + x1) / 2; cy = y + 2.5; cyl(m, cy, 0, 1.2, 3, WOOD[1], 14, ry=2.1); rod((m, cy, 1), (m, cy, 15), .6, WOOD[2], 8); cyl(m, cy, 5, 6, 1, WOOD[3], 8); cyl(m, cy, 9, 9.8, .9, BRASS, 8)
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=4, radius2=2.4, depth=5); bmesh.ops.scale(bm, vec=(1, .7, 1), verts=bm.verts); bmesh.ops.translate(bm, verts=bm.verts, vec=(m, cy, 16.5)); emit(bm, two('d8c08a', 'cdb47e')); flat(m - 3.4, cy - 2.8, 14, m + 3.4, 14.6, hx('8a6a44'), .1)
def lamp_work(x0, x1, y, hi):                                          # a photographer's stand with a tin work lamp clipped on it
    m = (x0 + x1) / 2; cy = y + 3
    for q in (-3.4, 3.4): rod((m, cy, 7), (m + q, cy - 1.5, 0), .4, STEEL[3], 6)
    rod((m, cy, 7), (m, cy + 2.2, 0), .4, STEEL[2], 6); rod((m, cy, 5), (m, cy, 15.5), .5, STEEL[3], 8); cyl(m, cy, 7, 8, .9, STEEL[1], 8)
    box(m - 3, cy - 1.6, 14, m + 3, cy + 1.2, 18.6, two('8a7a34', '9a8a40'), bev=.6); flat(m - 2.3, cy - 1.6, 14.8, m + 2.3, 17.8, hx('e8dca8')); [flat(m + q, cy - 1.9, 14.8, m + q + .3, 17.8, hx('3a3a30'), .1) for q in (-1, .7)]
def board_plain(x0, x1, y, hi):                                        # a board on two posts, papers over papers
    x0 += .5; x1 -= .5
    for x in (x0 + 1.5, x1 - 3): box(x, y + 1, 0, x + 1.5, y + 2.4, 15, WOOD[2])
    box(x0, y + .5, 5.5, x1, y + 1.4, 16, rgb('8a6e4c', '826746')); [box(x0 - .2, y, z, x1 + .2, y + 1.6, z + 1.2, WOOD[3]) for z in (5, 15.4)]; [box(x, y, 5, x + 1.2, y + 1.6, 16.6, WOOD[3]) for x in (x0 - .2, x1 - 1)]
    sheet_paper(x0 + 2, y + .5, 8.5, x0 + 6, 14.5, 'd0caae', 5); sheet_paper(x0 + 6.8, y + .5, 10.5, x0 + 10, 14.8, 'b8b496', 3); sheet_paper(x0 + 7, y + .5, 7, x0 + 11, 9.8, 'c8b48a', 2); sheet_paper(x0 + 11.6, y + .5, 8, x0 + 16, 14.2, 'd0caae', 4); flat(x0 + 12.6, y + .2, 10.4, x0 + 15, 13, hx('8a8878'), .1); [flat(q, y, z, q + .5, z + .5, hx('a04838')) for q, z in ((x0 + 3.8, 14.2), (x0 + 13.6, 13.8), (x0 + 8.2, 14.4))]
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
def plant_bucket(x0, x1, y, hi):                                       # a leggy fern in a dented enamel bucket, half its fronds brown
    m = (x0 + x1) / 2; cy = y + 3; cyl(m, cy, 0, 5.5, 3.2, ENAMEL, 14, ry=2.4); cyl(m, cy, 5, 5.7, 3.5, hx('38506a'), 14, ry=2.6); cyl(m, cy, 5.7, 5.8, 2.8, hx('2e241c'), 12, ry=2); flat(m - 2, cy - 2.4, 1, m - 1, 2, CHIP[0])
    for k in range(9):
        a = k * .7 + .3; h = rnd.uniform(7, 11); ex = m + math.cos(a) * 5; rod((m, cy, 5.8), (m + (ex - m) * .5, cy + math.sin(a) * 1.5, 5.8 + h * .75), .3, hx('6a6a3a'), 5); rod((m + (ex - m) * .5, cy + math.sin(a) * 1.5, 5.8 + h * .75), (ex, cy + math.sin(a) * 2, 5.8 + h * .6), .55, hx(('6d8048', '8a7a44', '5c7040')[k % 3]), 5)
def night_wood(x0, x1, y, hi):                                         # a bedside cupboard, a candle, a book
    d = 6; hz = 8.5; x0 += .5; x1 -= .5
    box(x0 + .3, y + .3, 1, x1 - .3, y + d, hz - .8, WOOD[2]); legs(x0 + .3, x1 - .3, y + .3, d - .3, 1.2, WOOD[1]); drawers(x0 + 1, x1 - 1, y + .3, 5, hz - 1, 1, WOOD[3], BRASS); box(x0 + 1, y, 1.5, x1 - 1, y + .3, 4.8, WOOD[3]); flat(x1 - 2.3, y, 3, x1 - 1.8, 3.8, BRASS); box(x0, y, hz - .8, x1, y + d, hz, WOOD[4], bev=.2); candle(x0 + 2.5, y + 3.5, hz); box(x0 + 5, y + 1.5, hz, x1 - .8, y + 4.5, hz + .8, BOOKS[0])
def night_crate(x0, x1, y, hi):                                        # an ammunition crate stood on end, a paraffin lamp, a mug
    d = 6; hz = 9; x0 += .5; x1 -= .5
    box(x0, y + .8, 0, x1, y + d, hz, OLV[2]); flat(x0 + 1, y + .8, 1, x1 - 1, hz - 1, hx('1f2118')); [box(x0, y, z, x1, y + .9, z + 1, OLV) for z in (0, 4.2, hz - 1)]; [box(x, y, 0, x + 1, y + .9, hz, OLV) for x in (x0, x1 - 1)]; box(x0, y, hz - .4, x1, y + d, hz, OLV[1]); box(x0 + 1.5, y + .9, 1, x0 + 5, y + 2, 2.4, BOOKS[1]); box(x0 + 1.8, y + .9, 5.2, x1 - 2, y + 2, 7, GREY_WOOL)
    cyl(x0 + 3, y + 3.5, hz, hz + 1.6, 1.4, rgb('7a4a34'), 10); cyl(x0 + 3, y + 3.5, hz + 1.6, hz + 4, 1, [hx('e8cf86')], 10); cyl(x0 + 3, y + 3.5, hz + 4, hz + 4.8, 1.2, STEEL[1], 10); mug(x1 - 3, y + 2, hz)
def ward_mirror(x0, x1, y, hi):                                        # a dark wardrobe, a clouded mirror in one door
    d = 5; hz = 17; x0 += .3; x1 -= .3; m = (x0 + x1) / 2
    box(x0 + .3, y + .5, 1, x1 - .3, y + d, hz - 1, WOOD[1]); box(x0, y, hz - 1.2, x1, y + d, hz, WOOD[3], bev=.3); box(x0, y, 0, x1, y + d, 1.2, WOOD[2]); box(x0 + .6, y + .2, 3.6, m - .15, y + .6, hz - 1.6, WOOD[2]); box(m + .15, y + .2, 3.6, x1 - .6, y + .6, hz - 1.6, WOOD[2]); drawers(x0 + .6, x1 - .6, y + .5, 1.3, 3.4, 1, WOOD[3], BRASS)
    flat(m + 1.1, y + .2, 5, x1 - 1.5, hz - 2.6, hx('6f8488')); [flat(m + 1.6 + k * .5, y, 9 + k, m + 2.1 + k * .5, 10 + k, hx('93a6a8'), .1) for k in range(4)]; box(x0 + 1.6, y, 9.5, m - 1.2, y + .3, hz - 2.8, WOOD[3]); box(x0 + 1.6, y, 4.8, m - 1.2, y + .3, 8.6, WOOD[3]); [flat(q, y, 8.6, q + .4, 9.6, BRASS) for q in (m - .8, m + .4)]; soft(x0 + 2, y + 1.5, hz, x1 - 4, y + 4.5, hz + 2, hx('7a6a50'), .7, 2)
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
bed_wood, bed_iron = bed_double(True), bed_double(False)
def dial(x, y, z, r, c='c8c2a8'): disc(x, y, z, r, r, .3, hx(c), 12, shade=False); flat(x - .15, y - .3, z, x + .2, z + r * .8, hx('2a2a24'), .1)
def radio_army(x0, x1, y, hi):                                         # a signals table: a green set, a receiver, headphones, an aerial
    d = 8; hz = 8; x0 += .5; x1 -= .5
    [rod((a, y + yy, 0), (b, y + yy, hz - 1), .5, STEEL[2], 6) for yy in (1, d - 1) for a, b in ((x0 + 1.5, x0 + 4), (x1 - 1.5, x1 - 4))]; box(x0, y, hz - 1, x1, y + d, hz, OLV[:2], bev=.2)
    box(x0 + 1.5, y + 3, hz, x0 + 12, y + d - .4, hz + 6, OLV, bev=.4); dial(x0 + 4, y + 3, hz + 4, 1.4); dial(x0 + 8, y + 3, hz + 4, 1.4); [disc(x0 + 3 + k * 2, y + 3, hz + 1.4, .7, .7, .5, STEEL[1], 8) for k in range(4)]; flat(x0 + 10, y + 3, hz + 3.6, x0 + 11, hz + 4.4, hx('6fc07c'))
    box(x0 + 13.5, y + 3.4, hz, x0 + 20, y + d - .4, hz + 4.4, OLV[:2], bev=.4); [flat(x0 + 14.3, y + 3.4, hz + 1 + k * .9, x0 + 17.4, hz + 1.4 + k * .9, hx('2a2c20'), .1) for k in range(3)]; dial(x0 + 18.6, y + 3.4, hz + 2.6, .9); rod((x0 + 2.4, y + d - 1, hz + 6), (x0 + 1.6, y + d - 1, hz + 13), .25, STEEL[4], 5)
    box(x0 + 5, y + .8, hz, x0 + 10, y + 2.6, hz + .3, PAPER); rod((x1 - 3.6, y + 1.6, hz + .7), (x1 - 1.2, y + 1.6, hz + .7), .8, hx('25282a'), 8); box(x1 - 4, y + 1.2, hz + 1.2, x1 - 1, y + 1.8, hz + 1.7, STEEL[1])
def radio_scrap(x0, x1, y, hi):                                        # a listener's bench: a wooden household radio, a bare chassis, a tape reel, wire everywhere
    d = 8; hz = 8; x0 += .5; x1 -= .5; legs(x0 + .5, x1 - .5, y + .5, d - 1, hz - 1, WOOD[1:3], 1.5); box(x0 + 1, y + 1, 2.4, x1 - 1, y + d - 1, 3, WOOD[1]); [box(x0, y + k * 2.7, hz - 1, x1, y + k * 2.7 + 2.55, hz, WOOD[2:4]) for k in range(3)]; carton(x0 + 3, y + 1.6, 3, x0 + 10, 4, 3)
    soft(x0 + 1, y + 3, hz, x0 + 10, y + d - .4, hz + 6, rgb('7a4a30', '734529'), .8, 2); flat(x0 + 2, y + 3, hz + 1, x0 + 6.4, hz + 5, hx('a8946a')); [flat(x0 + 2, y + 2.7, hz + 1.6 + k, x0 + 6.4, hz + 1.9 + k, hx('86744f'), .1) for k in range(4)]; flat(x0 + 7, y + 3, hz + 3.6, x0 + 9.4, hz + 4.8, hx('e0c070')); disc(x0 + 8.2, y + 3, hz + 2, .8, .8, .5, BRASS, 8)
    box(x0 + 11.5, y + 3, hz, x0 + 18, y + 6.8, hz + 1.2, STEEL[3]); [cyl(x0 + 12.6 + k * 1.7, y + 5, hz + 1.2, hz + 3.8, .6, two('a8bcb8', 'c0d0cc') if k % 2 else hx('c86a38'), 8) for k in range(4)]; disc(x1 - 3.4, y + 5.5, hz + 3.4, 2.4, 2.4, .8, hx('8a8474'), 14); disc(x1 - 3.4, y + 4.6, hz + 3.4, .8, .8, .3, hx('2a2824'), 8); box(x1 - 5, y + 4.8, hz, x1 - 1.6, y + 6.4, hz + 1.2, hx('4a4a44'))
    p = [(x0 + 10, y + 2, hz + .3), (x0 + 12, y + 1.2, hz + .3), (x0 + 15, y + 2.2, hz + .3), (x0 + 18, y + 1.4, hz + .3), (x1 - 2, y + 2.4, hz + .3)]; [rod(a, b, .25, hx('a04838') if k % 2 else hx('2a2a2c'), 5) for k, (a, b) in enumerate(zip(p, p[1:]))]
def wc_low(x0, x1, y, hi):                                             # a stained white pan, a wooden seat, the tank behind
    m = (x0 + x1) / 2; cy = y + 4; cyl(m, cy, 0, 3.6, 2.2, ENAMEL2, 12, ry=2); cyl(m, cy - .4, 3.6, 5.4, 3.7, ENAMEL, 16, ry=3.3); cyl(m, cy - .4, 5.4, 6, 3.9, WOOD[3], 16, ry=3.5); cyl(m, cy - .4, 6, 6.05, 2.4, hx('4a5a58'), 14, ry=2)
    box(m - 4.4, y + 7, 5.5, m + 4.4, y + 9.4, 12, ENAMEL, bev=.4); box(m - 4.8, y + 6.8, 12, m + 4.8, y + 9.6, 12.8, ENAMEL2, bev=.2); flat(m + 2.4, y + 7, 10, m + 3.8, 10.5, STEEL[3]); [flat(m - 3 + k * 2, y + 7, 6 + k * .5, m - 2.5 + k * 2, 8, hx('a89a78'), .1) for k in range(2)]
def wc_high(x0, x1, y, hi):                                            # an iron cistern up on the wall, its pipe and chain
    m = (x0 + x1) / 2; cy = y + 4; cyl(m, cy, 0, 3.6, 2.4, ENAMEL2, 12, ry=2); cyl(m, cy - .4, 3.6, 5.6, 3.8, ENAMEL, 16, ry=3.4); cyl(m, cy - .4, 5.6, 5.65, 2.8, hx('4a5a58'), 14, ry=2.4); rod((m, y + 8, 4), (m, y + 8, 15), .6, STEEL[3], 8); box(m - 4, y + 6.6, 15, m + 4, y + 9.4, 20, rgb('4f5a56', '4a5551'), bev=.4); box(m - 4.4, y + 6.4, 19.6, m + 4.4, y + 9.6, 20.4, STEEL[1]); rod((m + 3.6, y + 6.3, 17), (m + 3.6, y + 6.3, 9.5), .22, BRASS, 5); box(m + 3.1, y + 6, 8.3, m + 4.1, y + 6.6, 9.6, WOOD[3])
def basin_ped(x0, x1, y, hi):                                          # a porcelain basin on its pedestal, two taps
    m = (x0 + x1) / 2; w = min(6, (x1 - x0) / 2 - .3); cyl(m, y + 4, 0, 6, 1.7, ENAMEL2, 12, ry=1.4); soft(m - w, y + .5, 6, m + w, y + 7, 9.4, ENAMEL, 1.3); box(m - w + 1.4, y + 1.6, 9.4, m + w - 1.4, y + 5, 9.45, hx('7f8279')); box(m - w + 1.4, y + 3.2, 9.45, m + w - 1.4, y + 5, 9.5, hx('5d6059')); box(m - w, y + 6.4, 9, m + w, y + 7, 11.6, ENAMEL)
    for q in (-2, 2): rod((m + q, y + 6.4, 10.6), (m + q, y + 5, 10.6), .45, STEEL[4], 6)
    flat(m - .4, y + .5, 6.8, m + .2, 8.4, hx('a89a78'), .1); flat(m - w + .8, y + .5, 7, m - w + 1.8, 7.5, CHIP[1])
def basin_trough(x0, x1, y, hi):                                       # an army washing trough: a zinc tank with a tap over a bucket on a box
    m = (x0 + x1) / 2; w = min(5.5, (x1 - x0) / 2 - .3); box(m - w + .5, y + 1, 0, m + w - .5, y + 6, 5, WOOD[2]); [box(m - w + .5, y + .6, .2 + k * 1.7, m + w - .5, y + 1, 1.7 + k * 1.7, WOOD[2:4]) for k in range(3)]; cyl(m, y + 3.4, 5, 8, 4, two('8a9698', '7f8b8d'), 16, ry=2.6); cyl(m, y + 3.4, 8, 8.05, 3.3, hx('6d8c94'), 14, ry=2.1)
    box(m - .8, y + 6, 0, m + .8, y + 7, 17, WOOD[2]); box(m - 3.4, y + 4.6, 12.5, m + 3.4, y + 7, 17.6, two('8a9698', '95a1a3'), bev=.7); box(m - 3.6, y + 4.4, 17.2, m + 3.6, y + 7.2, 18, STEEL[2]); rod((m, y + 4.6, 13.2), (m, y + 3.2, 13), .4, BRASS, 6); box(m + 2.6, y + 6.4, 9, m + 5, y + 6.9, 12.5, two('b0a890', 'b0a890'))
def counter_goods(x0, x1, y, z):
    box(x0 + 1.5, y + 2, z, x0 + 6, y + 6, z + 2.6, rgb('5f4330'), bev=.3); flat(x0 + 2.2, y + 2, z + .6, x0 + 5.3, z + 1.6, hx('b8b296')); m = (x0 + x1) / 2 + 2; box(m - 2, y + 2.6, z, m + 2, y + 5.4, z + 1.4, hx('7a3f34'), bev=.3); rod((m, y + 4, z + 1.4), (m, y + 4, z + 3), .4, STEEL[3], 6); cyl(m, y + 4, z + 3, z + 3.6, 2.6, STEEL[4], 14, ry=1.8); box(x1 - 4.5, y + 3, z, x1 - 1.5, y + 5.5, z + 1.6, two('94744c', '94744c'))
def shop_glass(x0, x1, y, hi):                                         # a shop counter: goods behind glass, a till, a scale
    d = 7; hz = 11; x0 += .5; x1 -= .5
    box(x0, y + .8, 0, x1, y + d, hz - 1, WOOD[1]); box(x0, y, 0, x1, y + 1, 2.4, WOOD[2]); flat(x0 + 1, y + .8, 2.4, x1 - 1, hz - 1.6, hx('26302f')); box(x0 + 1, y + .5, 5.6, x1 - 1, y + .8, 6.1, two('8a9a98', '8a9a98')); goods(x0 + 1.6, x1 - 1.6, y + .3, 2, 3.7, 2.4); [flat(x0 + 5 + k * .5 + j * 9, y + .1, 4 + k, x0 + 5.5 + k * .5 + j * 9, 5 + k, hx('9fb4b4'), .05) for k in range(4) for j in range(2)]
    for x in (x0, (x0 + x1) / 2 - .5, x1 - 1): box(x, y - .1, 0, x + 1, y + .9, hz - 1, WOOD[3])
    box(x0 - .3, y - .4, hz - 1, x1 + .3, y + d, hz, WOOD[3:], bev=.2); counter_goods(x0, x1, y, hz)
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
def kit_shelf(x0, x1, y, hi):                                          # a farm dresser: an open shelf of jars behind a curtain, a tiled top
    d = 7.5; hz = 8.5; x0 += .5; x1 -= .5
    box(x0, y + d - .6, 0, x1, y + d, hz - 1, WOOD[0]); [box(x, y + .3, 0, x + 1.2, y + d, hz - 1, WOOD[2]) for x in (x0, x1 - 1.2, (x0 + x1) / 2 - .6)]; box(x0, y + .5, .8, x1, y + d, 1.6, WOOD[2]); [bottle(x0 + 1.8 + k * 1.5, y + 2, 1.6, 3.4 + k % 2, ('8a9490', '6e4a2a', '4a6350', '8a9490')[k]) for k in range(4)]
    m = (x0 + x1) / 2; [box(m + .8 + k * .7, y + .3 + (k % 2) * .3, .8, m + 1.5 + k * .7, y + .9, hz - 1.2, two('9a7a68', '9a7a68') if k % 3 else two('86685a', '86685a')) for k in range(int((x1 - m - 2) / .7))]; box(x0 - .2, y - .2, hz - 1, x1 + .2, y + d, hz, WOOD[3])
    n = 6; [box(x0 + .3 + i * (x1 - x0 - .6) / n + .1, y + .3 + j * 2.4, hz, x0 + .3 + (i + 1) * (x1 - x0 - .6) / n - .1, y + 2.5 + j * 2.4, hz + .2, two('b4b8ae', 'aeb2a8')) for i in range(n) for j in range(3)]; pots(x0, x1, y, hz + .2)
def cook_enamel(x0, x1, y, hi):                                        # a white enamel cooker: four rings, knobs, a glass oven door
    d = 8; hz = 9.5; x0 += 1.5; x1 -= 1.5; m = (x0 + x1) / 2
    box(x0, y + .4, 1, x1, y + d, hz - .6, ENAMEL2); legs(x0 + .3, x1 - .3, y + .6, d - 1, 1.2, STEEL[1], 1); box(x0 + .5, y, 1.4, x1 - .5, y + .5, 7, ENAMEL, bev=.2); flat(x0 + 2.6, y, 2.8, x1 - 2.6, 5.4, hx('242c2e')); box(x0 + 2, y - .6, 6, x1 - 2, y - .1, 6.5, STEEL[4]); [disc(x0 + 2 + k * (x1 - x0 - 4) / 4, y + .4, 8.1, .6, .6, .5, hx('2e3234'), 8) for k in range(5)]
    box(x0 - .2, y, hz - .6, x1 + .2, y + d, hz, ENAMEL); [(cyl(m + q, y + yy, hz, hz + .15, 2.2, hx('3a3f42'), 14, ry=1.5), cyl(m + q, y + yy, hz + .15, hz + .2, 1, hx('6a7072'), 10, ry=.7)) for q in (-4, 4) for yy in (2.2, 5.6)]; box(x0, y + d - .5, hz, x1, y + d, hz + 4, ENAMEL); cyl(m + 4, y + 5.6, hz + .2, hz + 2.8, 2, two('8a4438', '7c3d32'), 14, ry=1.4); box(m + 1.2, y + 5.3, hz + 1.8, m + 6.8, y + 5.9, hz + 2.2, STEEL[1]); rusty(x0 + 1, x1 - 1, y, 1.5, 2.5, 4); flat(m - 4.6, y - .1, 1.6, m - 4, 3, hx('a89a78'), .1)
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
def bottle_crates(x0, x1, y, hi):                                      # bottle crates stacked on their sides
    d = 5; x0 += .3; x1 -= .3
    for j, (dx, c) in enumerate(((0, ('6a7a5c', '62725a')), (.6, ('8a5a40', '80533a')), (-.3, ('5f7480', '586d79')))):
        z = j * 6; a, b = x0 + .8 + dx, x1 - .8 + dx; box(a, y + d - .5, z, b, y + d, z + 5.8, hx('1f1c19')); bottles_row(a + 1.2, b - 1, y + 1.6, z + .7, 4.4, j * 2)
        for z0, z1 in ((z, z + .8), (z + 5, z + 5.8)): box(a, y, z0, b, y + d, z1, rgb(*c))
        [box(q, y, z, q + .9, y + d, z + 5.8, rgb(*c)) for q in (a, b - .9)]; box(a, y - .1, z + 1.6, b, y + .3, z + 2.6, rgb(*c))
def sofa_leather(x0, x1, y, hi):                                       # the leather armchair's sofa
    d = 7.5; m = (x0 + x1) / 2; x0 += .3; x1 -= .3
    [box(x, y + .5, 0, x + 1, y + 1.5, 1.5, WOOD[0]) for x in (x0 + 1, x1 - 2)]; soft(x0 + 1, y + 4.6, 1, x1 - 1, y + d, 9.6, LEATHER, 1.5); [soft(a, y + 4.3, 4.6, b, y + 5.6, 9, LEATHER2, .8, 2) for a, b in ((x0 + 2.8, m - .1), (m + .1, x1 - 2.8))]; soft(x0 + 2, y + .4, 1, x1 - 2, y + 5, 4, LEATHER, .5, 2); [soft(a, y, 3.6, b, y + 5, 5.5, LEATHER2, .8) for a, b in ((x0 + 2.6, m), (m, x1 - 2.6))]
    [soft(a, y, 1, b, y + 6.4, 6.8, LEATHER, 1.2) for a, b in ((x0, x0 + 3), (x1 - 3, x1))]; soft(x0 + 3.2, y + 3, 5.2, x0 + 7.4, y + 4.8, 8.4, hx('8a8468'), .8, 2); flat(m + 3, y, 4.3, m + 5, 4.8, hx('b0a080'))
def sofa_wood(x0, x1, y, hi):                                          # the wooden armchair's sofa, a blanket thrown over one end
    d = 7.5; m = (x0 + x1) / 2; x0 += .3; x1 -= .3
    for x in (x0, x1 - 1): box(x, y, 0, x + 1, y + 1, 6, WOOD[3]); box(x, y + d - 1.5, 0, x + 1, y + d - .5, 9.4, WOOD[2]); box(x - .3, y - .3, 5.8, x + 1.3, y + d - 1, 6.7, WOOD[4], bev=.3)
    box(x0, y + .2, 2.2, x1, y + .8, 3.2, WOOD[2]); [(soft(a, y + 4.4, 3.8, b, y + 6.6, 10, FELT, 1.0), soft(a, y + .2, 3, b, y + 5.4, 5.4, FELT2, 1.0)) for a, b in ((x0 + 1.2, m - .05), (m + .05, x1 - 1.2))]; cloth(x1 - 7.6, x1 - 2.4, y - .1, y + 5, 3.4, 6, BROWN_WOOL, 95, .4)
def file_steel(x0, x1, y, hi):                                         # a four-drawer steel cabinet, one drawer left out
    d = 5; hz = 18; x0 += .3; x1 -= .3; c, c2 = LSTEEL, LSTEEL2; box(x0, y + .4, .6, x1, y + d, hz, c2); h = (hz - 1.4) / 4
    for i in range(4): f = y - (2.6 if i == 2 else 0); z = 1 + i * h; (box(x0 + .8, f + .4, z + .3, x1 - .8, y + .6, z + h - .9, c2), box(x0 + 1.2, f + .6, z + h - 1.2, x1 - 1.2, y + .4, z + h - .7, PAPER)) if i == 2 else None; box(x0 + .4, f, z + .15, x1 - .4, f + .4, z + h - .15, c); flat((x0 + x1) / 2 - 1.5, f, z + h - 1.8, (x0 + x1) / 2 + 1.5, z + h - .9, hx('cfc9b2')); flat((x0 + x1) / 2 - 1.2, f, z + 1.2, (x0 + x1) / 2 + 1.2, z + 1.7, STEEL[1])
    rusty(x0 + .5, x1 - .5, y, 1, 4, 3); box(x0 + 1.5, y + 1.5, hz, x0 + 6, y + 4.4, hz + .8, BOOKS[1]); box(x0 + 2, y + 1.7, hz + .8, x0 + 6.2, y + 4.3, hz + 1.5, BOOKS[3])
def file_wood(x0, x1, y, hi):                                          # an archive's card cabinet: rows of small wooden drawers
    d = 5; hz = 18; x0 += .3; x1 -= .3; box(x0, y + .4, 0, x1, y + d, hz - .8, WOOD[2]); box(x0 - .2, y, hz - .9, x1 + .2, y + d, hz, WOOD[4], bev=.2); w = (x1 - x0 - 1) / 2
    for i in range(6):
        for j in range(2): f = y - (1.8 if (i, j) == (3, 1) else 0); a = x0 + .5 + j * w; box(a + .15, f, 1 + i * 2.65, a + w - .15, f + (.4 if f == y else 2.3), 3.3 + i * 2.65, WOOD[3:]); flat(a + w / 2 - 1, f, 2.1 + i * 2.65, a + w / 2 + 1, 2.9 + i * 2.65, hx('d0c8ae')); flat(a + w / 2 - .3, f, 1.4 + i * 2.65, a + w / 2 + .3, 1.8 + i * 2.65, BRASS)
    lamp(x0 + 3, y + 3, hz, '5a4a34')
def cards(x, y, z): [box(x + a, y + b, z, x + a + 1, y + b + 1.4, z + .06, hx(c), shade=False) for a, b, c in ((0, 0, 'd8d4c4'), (1.2, .3, 'd8d4c4'), (4, 2.2, 'a85a4c'), (5, 2, 'd8d4c4'), (2.4, 3.4, 'd8d4c4'), (-1.6, 2.6, 'a85a4c'))]
def card_round(x0, x1, y, hi):                                         # a round table with a game left on it, four stools
    m = (x0 + x1) / 2; st = lambda x, yy: (cyl(x, yy, 0, 4.4, 1, WOOD[1], 8), cyl(x, yy, 4.4, 5.4, 2.9, WOOD[3], 14, ry=2.1), cyl(x, yy, 5.4, 5.45, 2.2, WOOD[4], 12, ry=1.5)); [st(x, y + 13) for x in (x0 + 4, x1 - 4)]
    cyl(m, y + 7.5, 0, 1, 4, WOOD[1], 12, ry=2.8); cyl(m, y + 7.5, 1, 7, 1.2, WOOD[2], 10); cyl(m, y + 7.5, 7, 8.2, 8.6, WOOD[2], 26, ry=5.6); cyl(m, y + 7.5, 8.2, 8.3, 7.8, rgb('56694f'), 26, ry=4.9); cards(m - 2.4, y + 5, 8.3); bottle(m + 4, y + 8.6, 8.3, 4, '4a6350'); mug(m - 5.4, y + 7.4, 8.3); mug(m + 4, y + 5, 8.3, '8a5a40'); [st(x, y + 2.2) for x in (x0 + 3.2, x1 - 3.2)]
def card_spool(x0, x1, y, hi):                                         # a cable drum on its side for a table, ammunition boxes to sit on
    m = (x0 + x1) / 2; bx = lambda x, yy, c: (box(x, yy, 0, x + 5.4, yy + 4, 4.6, c, bev=.2), box(x - .1, yy - .1, 3.4, x + 5.5, yy + .1, 3.8, STEEL[1])); bx(x0 + 2, y + 11, OLV); bx(x1 - 7.4, y + 11, WOOD[2:4])
    cyl(m, y + 7.5, 0, 1.4, 6.6, WOOD[2], 22, ry=4.6); cyl(m, y + 7.5, 1.4, 7, 3.4, WOOD[1], 16, ry=2.4); [rod((m + math.cos(a) * 3.4, y + 7.5 + math.sin(a) * 2.4, 1.4), (m + math.cos(a) * 3.4, y + 7.5 + math.sin(a) * 2.4, 7), .5, WOOD[3], 5) for a in (4, 4.4, 4.8, 5.2)]; cyl(m, y + 7.5, 7, 8.4, 8, WOOD[3], 24, ry=5.4); [box(m - 6.8 + k * 2.7, y + 3.4 + abs(k - 2.5) * .5, 8.4, m - 6.6 + k * 2.7, y + 11.6 - abs(k - 2.5) * .5, 8.42, WOOD[1], shade=False) for k in range(6)]; cyl(m, y + 7.5, 8.4, 8.45, 1.3, hx('1c1612'), 10, ry=.9)
    cards(m - 4, y + 4.6, 8.46); bottle(m + 3.4, y + 9, 8.4, 4, '6e4a2a'); mug(m + 4, y + 5.4, 8.4); box(m - 5.6, y + 8.4, 8.4, m - 3.6, y + 9.6, 9.2, hx('8a6a44')); bx(x0 + .4, y, WOOD[2:4]); bx(x1 - 5.8, y, OLV)

SET2 = {'p_diningset_0': (dining_plank, dining_cloth), 'p_boxstack_0': (boxes_card, boxes_crate), 'p_weaponrack_0': (rack_wood, rack_steel), 'p_officedesk_0': (office_type, office_term), 'p_floorlamp_0': (lamp_cloth, lamp_work), 'p_noticeboard_0': (board_plain, board_roof), 'p_plant_0': (plant_clay, plant_bucket),
        'p_nightstand_0': (night_wood, night_crate), 'p_wardrobe_0': (ward_mirror, ward_paint), 'p_bed_0': (bed_wood, bed_iron), 'p_radiotable_0': (radio_army, radio_scrap), 'p_toilet_0': (wc_low, wc_high), 'p_washbasin_0': (basin_ped, basin_trough), 'p_shopcounter_0': (shop_glass, shop_barrel),
        'p_kitchencounter_0': (kit_paint, kit_shelf), 'p_kstove_s_0': (cook_enamel, cook_range), 'p_bottleshelf_0': (bottle_wood, bottle_crates), 'p_sofa_0': (sofa_leather, sofa_wood), 'p_cabinet_0': (file_steel, file_wood), 'p_cardtable_0': (card_round, card_spool)}
for name, fs in SET2.items(): ROOM[fs[PICK]] = 12; SIDE[fs[PICK]] = 2; piece(name, fs[PICK])
os.makedirs(DEST, exist_ok=True); OUT = DEST; write('skin_furniture2')
