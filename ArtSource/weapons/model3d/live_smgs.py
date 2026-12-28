# 2026-12-28 (Yan: "continue but make sure the parts are movable, like the magazines for reloads"): the five SMGs. The polygons are rough on purpose: they say which part a pixel is and
# how thick (live_skin.py traces the real outline from the drawing). Groups: 2 trigger, 11 magazine, 12 charging handle.
from live_lib import R

def _m(Model, key, dense, grip):
    m = Model(key, dense, grip)
    def S(name, poly, hw, group=0): m.prism(name, poly, hw, (40, 42, 48), group, True, .6)
    return m, S

def _trigger(m, S, x, v0, v1):
    S('trigger', R(x, v0, x+5, v1), 1.2, 2); m.pivots[2:] = [x+2.5, v0]

def _left(m, x, v):                                    # the selector: LEFT side only
    m.ball('selector pin', x, v, 6.6, 1.4, (60, 62, 70))

def vosa(Model):
    m, S = _m(Model, 'VosaVz62', 8.92, (10.9, 6.2))
    S('stock', R(3, 15, 88, 52), 1.6); S('receiver', R(90, 9, 190, 28), 6.0); S('lower', [(88, 27), (175, 27), (160, 38), (88, 38)], 5.0)
    S('grip', [(87, 37), (114, 37), (114, 52), (106, 62), (109, 85), (83, 85), (88, 55)], 6.4); S('guard', R(114, 38, 136, 54), 1.8)
    S('nose', R(188, 13, 199, 27), 4.0); m.tube('muzzle', 197, 218, 20, 3.0, (40, 42, 48), tex=True)
    S('top wire', R(86, 4, 202, 9), 1.2); S('front loop', R(199, 9, 216, 42), 1.2)
    _trigger(m, S, 118, 39, 50); _left(m, 100, 31)
    S('magazine', [(140, 36), (159, 36), (163, 60), (176, 85), (163, 93), (150, 75), (143, 55)], 3.2, 11)
    S('charging handle', R(174, 11, 184, 21), 7.4, 12)
    return m.export()

def zubr(Model):
    m, S = _m(Model, 'PPZZubr', 7.97, (9.8, 7))
    S('stock', R(3, 22, 66, 60), 1.8); S('receiver', [(68, 22), (78, 9), (148, 9), (148, 35), (68, 36)], 5.6)
    S('rear sight', R(138, 4, 162, 13), 3.0); S('handguard', R(147, 10, 214, 30), 5.6)
    S('grip', [(72, 35), (92, 35), (92, 46), (85, 60), (82, 76), (66, 73), (70, 55)], 4.6); S('guard', R(92, 35, 110, 49), 1.8)
    m.tube('barrel', 205, 242, 24.5, 3.6, (50, 54, 64), tex=True); S('front sight', R(213, 3, 223, 29), 2.4)
    S('mag catch', R(108, 34, 122, 48), 3.0)
    _trigger(m, S, 95, 36, 45); _left(m, 90, 28)
    m.tube('magazine', 119, 219, 40, 9.4, (55, 60, 72), 11, tex=True)
    S('charging handle', [(113, 19), (124, 19), (124, 25), (113, 25)], 7.4, 12)
    return m.export()

def wasp(Model):
    m, S = _m(Model, 'CorvanWasp9', 6.91, (14.2, 9.6))
    S('buttstock', [(4, 27), (30, 27), (30, 40), (16, 50), (16, 73), (4, 73)], 4.6); S('stock rails', R(30, 31, 78, 41), 3.6)
    S('end cap', R(76, 17, 93, 42), 6.0); S('receiver', R(92, 17, 150, 42), 5.6); S('trigger group', [(76, 41), (150, 41), (136, 58), (96, 58), (90, 48)], 4.6)
    S('grip', [(96, 57), (112, 57), (106, 75), (101, 96), (85, 87), (90, 70)], 4.8); S('guard', R(108, 58, 130, 74), 1.6)
    S('rear sight', R(94, 8, 107, 18), 3.0); S('handguard', [(150, 25), (208, 25), (208, 40), (150, 47)], 6.4)
    S('cocking tube', R(150, 15, 208, 25), 3.2); S('front sight', R(207, 3, 215, 38), 3.4); m.tube('muzzle', 214, 225, 32.5, 3.0, (45, 45, 48), tex=True)
    S('mag well', R(136, 42, 148, 58), 4.4); _trigger(m, S, 114, 59, 70); _left(m, 106, 49)
    S('magazine', [(136, 56), (148, 53), (152, 80), (162, 104), (152, 111), (142, 88)], 3.2, 11)
    m.tube('charging handle', 166, 174, 20, 2.4, (70, 70, 74), 12, y=5.4)
    return m.export()

def hornet(Model):
    m, S = _m(Model, 'CorvanHornet45', 6.94, (13, 7.4))
    S('stock', [(3, 20), (70, 14), (84, 14), (84, 34), (60, 34), (15, 55), (3, 55)], 3.4)
    S('upper', R(82, 6, 205, 34), 5.8); S('lower', [(84, 33), (152, 33), (150, 44), (96, 44)], 5.0)
    S('grip', [(94, 41), (110, 41), (99, 73), (84, 66)], 4.6); S('guard', R(108, 42, 134, 54), 1.6)
    S('mag well', R(137, 33, 153, 47), 4.4); S('foregrip', R(176, 34, 188, 71), 3.6); m.tube('muzzle', 204, 227, 27, 3.4, (45, 47, 55), tex=True)
    _trigger(m, S, 113, 43, 52); _left(m, 104, 37)
    S('magazine', [(140, 46), (153, 46), (156, 70), (164, 97), (149, 100), (144, 70)], 3.4, 11)
    m.tube('charging handle', 172, 182, 17, 2.4, (70, 72, 80), 12, y=6.4)
    return m.export()

def gnat(Model):
    m, S = _m(Model, 'CorvanGnatPDW', 6.79, (17.6, 7.2))
    S('stock', [(3, 16), (62, 16), (73, 12), (73, 33), (60, 34), (15, 57), (3, 57)], 3.4)
    S('receiver', R(72, 8, 190, 34), 5.6); S('rail sights', R(82, 3, 175, 10), 2.6)
    S('grip', R(106, 33, 129, 63), 4.6); S('guard', R(128, 29, 147, 42), 1.6)
    S('foregrip', R(163, 31, 178, 66), 3.6); m.tube('muzzle', 186, 202, 24, 3.2, (50, 50, 52), tex=True)
    _trigger(m, S, 130, 31, 38); _left(m, 92, 26)
    S('magazine', [(111, 62), (127, 62), (136, 89), (118, 92)], 3.4, 11)
    S('charging handle', R(73, 8, 82, 16), 6.6, 12)
    return m.export()

SMGS = dict(VosaVz62=vosa, PPZZubr=zubr, CorvanWasp9=wasp, CorvanHornet45=hornet, CorvanGnatPDW=gnat)
