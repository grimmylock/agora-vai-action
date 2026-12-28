import os, tempfile
from PIL import Image
from live_lib import ART
import numpy as np
from scipy import ndimage
from live_skin import slab
# The first three melee weapons (2026-12-28, Yan: "and melee?"), the guns' method: rough polygons say which part a pixel is and how thick, live_skin.py traces the outline off the drawing.
# Drawing pixels of weapon_<key>_hd.png. Blades stay thin (Yan), heads and hafts have real thickness.
from live_lib import R
from live_rifles import placing

MELEE = {
    'FireAxe': [('knob', R(1, 13, 6, 22), 2.3), ('haft', R(6, 13, 50, 20), 1.8), ('head', [(49, 11), (55, 10), (56, 3), (59, 3), (62, 11), (63, 14), (62, 22), (63, 25), (49, 25), (50, 22), (52, 19), (49, 19)], 2.4),
                ('edge', R(49, 25, 63, 28), .6)],
    'Sledgehammer': [('grip', R(1, 13, 21, 20), 2.2), ('haft', R(21, 13, 50, 19), 1.9), ('collar', R(48, 12, 50, 20), 2.6), ('head', R(49, 5, 63, 26), 5.0), ('wedge', R(62, 13, 64, 19), 1.6)],
    'HuntingKnife': [('handle', R(3, 11, 30, 22), 1.8), ('guard', R(29, 9, 33, 24), 2.6), ('blade', [(33, 10), (56, 11), (60, 13), (68, 15), (64, 19), (60, 22), (33, 22)], .6)],
    'SpetsnazSwitchblade': [('pommel', R(3, 12, 7, 20), 2.0), ('handle', R(6, 13, 29, 19), 1.7), ('guard', [(29, 11), (31, 11), (32, 14), (32, 18), (31, 21), (29, 21)], 2.0),
                            ('blade', [(31, 13), (63, 13), (68, 15), (66, 17), (60, 19), (31, 19)], .5)],
    'SteppeMachete': [('handle', [(1, 14), (3, 12), (19, 12), (19, 18), (3, 18), (1, 17)], 1.8), ('guard', [(19, 11), (20, 11), (20, 20), (17, 20), (17, 18), (19, 17)], 2.2),
                      ('blade', [(20, 13), (36, 13), (36, 11), (63, 11), (61, 16), (54, 19), (46, 19), (46, 20), (26, 20), (26, 19), (20, 19)], .55)],
    'SerratedTrenchKnife': [('pommel', R(2, 12, 6, 18), 1.6), ('grip', R(6, 11, 25, 18), 1.8), ('guard', [(25, 7), (28, 7), (26, 12), (27, 23), (25, 23)], 2.2),
                            ('knuckle bar', R(5, 21, 27, 24), 1.6), ('post a', R(5, 17, 8, 22), 1.3), ('post b', R(10, 18, 12, 22), 1.3), ('post c', R(15, 18, 17, 22), 1.3), ('post d', R(20, 18, 22, 22), 1.3),
                            ('blade', [(26, 9), (54, 9), (60, 12), (69, 15), (63, 17), (55, 19), (26, 19)], .55)],
    'ObeliskRitualBlade': [('handle', R(1, 13, 14, 20), 1.9), ('red collar', R(14, 12, 17, 21), 2.4), ('guard', [(16, 11), (17, 8), (19, 8), (19, 22), (17, 22), (17, 20), (16, 20)], 1.6),
                           ('blade', [(19, 14), (22, 13), (25, 12), (29, 11), (32, 13), (36, 12), (40, 12), (42, 13), (46, 12), (53, 12), (56, 14), (60, 12), (64, 13), (67, 15), (72, 15), (70, 17),
                                      (68, 16), (66, 18), (63, 16), (59, 17), (55, 19), (52, 19), (48, 17), (44, 19), (41, 19), (38, 17), (34, 19), (31, 19), (27, 17), (23, 19), (20, 19), (19, 20)], .55)],
    'Hatchet': [('haft', [(1, 9), (8, 7), (34, 7), (35, 6), (39, 5), (50, 5), (50, 13), (39, 13), (39, 15), (10, 15), (9, 17), (6, 19), (3, 16), (1, 13)], 1.9),
                ('head', [(49, 4), (59, 3), (60, 19), (61, 23), (62, 26), (54, 28), (48, 26), (43, 24), (46, 19), (47, 16), (49, 13)], 2.4), ('tip', [(59, 7), (62, 8), (62, 13), (59, 13)], 1.6)],
    'Hammer': [('grip', R(3, 12, 27, 21), 2.3), ('haft', R(27, 13, 49, 20), 1.8), ('head', R(48, 12, 60, 21), 3.4), ('claw', [(50, 13), (50, 8), (48, 6), (46, 4), (47, 3), (52, 3), (56, 6), (58, 8), (59, 13)], 2.0),
               ('neck', R(52, 20, 58, 24), 2.2), ('face', R(50, 23, 59, 29), 3.4)],
    'TacticalHatchet': [('haft', [(11, 14), (13, 11), (16, 10), (45, 10), (45, 16), (18, 16), (16, 18), (14, 16), (12, 15)], 1.7),
                        ('head', [(44, 11), (50, 10), (52, 12), (53, 24), (48, 25), (40, 23), (42, 20), (46, 17), (44, 15)], 2.0), ('spike', [(46, 11), (46, 7), (48, 6), (50, 11)], 1.1)],
    'BarbedWireBat': [('knob', [(1, 14), (3, 12), (5, 13), (5, 19), (3, 20), (1, 18)], 2.8), ('handle', R(4, 14, 18, 19), 2.1), ('taper', [(17, 14), (26, 12), (26, 21), (17, 19)], 3.0),
                      ('loose end', [(12, 18), (15, 18), (16, 23), (13, 23)], .7)]
                     # the wire: small barbs only (Yan: the big wire was "way too big")
                     + [(f'barb {x} {v}', [(x, v+3), (x+1.5, v), (x+3, v+3)] if v < 16 else [(x, v), (x+3, v), (x+1.5, v+3)], 1.0) for x in range(29, 58, 6) for v in (9, 20)],
}
# the two boss weapons the players never carry (2026-12-28): the Verger's scythe and the Visor's longer knife
MELEE['VergerScythe'] = [('butt cap', R(1, 29, 4, 35), 2.3), ('haft', R(3, 30, 58, 34), 1.7), ('spur', R(31, 34, 33, 39), 1.2), ('collar', R(57, 29, 65, 36), 2.7),
                         ('blade', [(32, 2), (40, 2), (46, 6), (54, 12), (60, 19), (66, 26), (70, 30), (65, 31), (55, 31), (53, 24), (48, 18), (42, 11), (34, 5)], .6)]
MELEE['KingHammer'] = []
MELEE['VisorKnife'] = [(n, [(x+9 if x >= 54 else x, v) for x, v in p], hw) for n, p, hw in MELEE['SerratedTrenchKnife']]
PLACE = dict(VisorKnife=(2.86, (5, 4.5)), VergerScythe=(2, (7, 15)))      # as make_duel_art.py places them
ROUND = {'WoodenBaseballBat': (1, 62, 16)}      # turned on a lathe: the drawing's own outline all the way round
MELEE['WoodenBaseballBat'] = []
ROUND_PINS = dict(VergerScythe=(33, 32, 2.2), VisorKnife=(15, 14.5, 1.8), SpetsnazSwitchblade=(10, 16, 1.7), SteppeMachete=(7, 15, 1.8), SerratedTrenchKnife=(15, 14.5, 1.8), ObeliskRitualBlade=(8, 16.5, 1.9), Hatchet=(54, 8, 2.4),
                  WoodenBaseballBat=(9, 16, 2.6), Hammer=(54, 16, 3.4), TacticalHatchet=(22, 13, 1.7), BarbedWireBat=(9, 16, 2.1))
RIVET = dict(FireAxe=(25, 16.5, 1.8), Sledgehammer=(56, 15, 5.0), HuntingKnife=(16, 16, 1.8))      # a pin on the LEFT side only: the two sides are not mirrors

def king_hammer(Model):
    """the Scrap King's new-moves hammer, built as today's baked one is (make_duel_art.py): head 13 px thick, round haft, the drawing's black line kept and a black rim round it, so his wind-ups read"""
    m = Model('KingHammer', 1.94, (5, 8)); m.traced = True; m.ink = True
    on = m.g.A[..., 3] > 110; rgb = m.g.A[..., :3].astype(int); xs = np.arange(on.shape[1])[None, :]
    for name, mask, hw in (('haft', on & (xs < 49), 3.4), ('head', on & (xs >= 49), 6.5)):
        px = rgb[mask & (rgb.sum(2) >= 90)]; m.g.add(name, slab(m.g, mask, hw), (80, 80, 80)); m.meta[name] = (0, True, np.median(px, 0))
        o = m.g.add(name+' rim', slab(m.g, ndimage.binary_dilation(mask), hw+1), (20, 22, 23)); o.data.flip_normals()      # inside out: only its far side shows, as a rim
        m.meta[name+' rim'] = (0, False, np.array((20, 22, 23), float))
    m.ball('left rivet', 56, 15, 6.5, 1.0, (150, 150, 158))
    return m.export()

def scythe_art():
    """the scythe's blade as the game's flat picture draws it (the small one, twice the size): the hd blade came out thinner in the model (2026-12-28, first Unity run)"""
    root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Sprites/Weapons/weapon_VergerScythe')
    art = Image.open(root+'_hd.png').convert('RGBA'); small = Image.open(root+'.png').convert('RGBA').resize(art.size, Image.NEAREST)
    art.paste(small.crop((0, 0, art.width, 28)), (0, 0)); out = os.path.join(tempfile.gettempdir(), 'live_scythe.png'); art.save(out); return out

def build(Model, key):
    if key == 'VergerScythe': ART[key] = scythe_art()
    if key == 'KingHammer': return king_hammer(Model)
    m = Model(key, *(PLACE.get(key) or placing(key)))
    for name, poly, hw in MELEE[key]: m.prism(name, poly, hw, None, 0, True, .6)
    if key == 'BarbedWireBat':      # the drawing's black line round the barbs would read as a thick band of wire: cut it, the barbs stay
        A = m.g.A; rows = [y for y in range(A.shape[0]) if y < 12 or y > 20]
        for y in rows: A[y, 26:][(A[y, 26:, :3] @ [.3, .59, .11]) < 35, 3] = 0
    if key in ROUND: m.lathe('body', *ROUND[key])
    x, v, hw = {**ROUND_PINS, **RIVET}[key]; m.ball('left rivet', x, v, hw, 1.0, (150, 150, 158))
    return m.export()
