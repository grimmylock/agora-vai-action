# The first three melee weapons (2026-12-28, Yan: "and melee?"), the guns' method: rough polygons say which part a pixel is and how thick, live_skin.py traces the outline off the drawing.
# Drawing pixels of weapon_<key>_hd.png. Blades stay thin (Yan), heads and hafts have real thickness.
from live_lib import R
from live_rifles import placing

MELEE = {
    'FireAxe': [('knob', R(1, 13, 6, 22), 2.3), ('haft', R(6, 13, 50, 20), 1.8), ('head', [(49, 11), (55, 10), (56, 3), (59, 3), (62, 11), (63, 14), (62, 22), (63, 25), (49, 25), (50, 22), (52, 19), (49, 19)], 2.4),
                ('edge', R(49, 25, 63, 28), .6)],
    'Sledgehammer': [('grip', R(1, 13, 21, 20), 2.2), ('haft', R(21, 13, 50, 19), 1.9), ('collar', R(48, 12, 50, 20), 2.6), ('head', R(49, 5, 63, 26), 5.0), ('wedge', R(62, 13, 64, 19), 1.6)],
    'HuntingKnife': [('handle', R(3, 11, 30, 22), 1.8), ('guard', R(29, 9, 33, 24), 2.6), ('blade', [(33, 10), (56, 11), (60, 13), (68, 15), (64, 19), (60, 22), (33, 22)], .6)],
}
RIVET = dict(FireAxe=(25, 16.5, 1.8), Sledgehammer=(56, 15, 5.0), HuntingKnife=(16, 16, 1.8))      # a pin on the LEFT side only: the two sides are not mirrors

def build(Model, key):
    m = Model(key, *placing(key))
    for name, poly, hw in MELEE[key]: m.prism(name, poly, hw, None, 0, True, .6)
    x, v, hw = RIVET[key]; m.ball('left rivet', x, v, hw, 1.0, (150, 150, 158))
    return m.export()
