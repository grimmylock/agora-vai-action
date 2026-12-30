# The pistols and revolvers as live models, read off each gun's drawing (px). Built by live_hand.py (it passes its Model class in).
# Groups as there: 1 hammer, 2 trigger, 3 cylinder, 10 slide, 11 magazine. +y = the left side.
import math
from live_lib import R

DARK = (30, 31, 36)

def sights(P, v, rear, front, hw, col, group):
    """a notched rear sight (two ears) and a thin front blade, standing on the top line v; rear/front = (x0, x1, height)"""
    for s in (-hw, hw): P(f'rear ear {s}', R(rear[0], v-rear[2], rear[1], v+.6), 1.0, col, group, rad=.3, y=s)
    P('rear base', R(rear[0]-1, v-1.2, rear[1]+1, v+1), hw+1, col, group, rad=.3)
    P('front blade', [(front[0], v+.6), (front[0]+1.5, v-front[2]), (front[1], v-front[2]), (front[1]+1, v+.6)], .8, col, group, rad=.2)

def serrations(P, x0, x1, v0, v1, hw, col, step=4, lean=0):
    for i, x in enumerate(range(x0, x1, step)):
        for s in (-hw, hw): P(f'cut {x} {s}', [(x+lean, v0), (x+lean+1.6, v0), (x+1.6, v1), (x, v1)], .45, col, 10, rad=0, y=s)

def guard(P, back, front, top, bottom, col):
    P('guard front', [(front-4, top), (front, top), (front-.5, bottom), (front-4.5, bottom)], 2.0, col, tex=True)
    P('guard bottom', R(back, bottom-3.2, front-2, bottom), 2.0, col, tex=True)

def trigger(P, m, x, v0, v1, col=DARK):
    P('trigger', [(x, v0), (x+4, v0), (x+3.5, v1-4), (x+6, v1-1), (x+3, v1), (x, v1-5)], 1.3, col, 2, rad=.5)
    m.pivots[2:] = [x+2, v0]

def hammer(P, m, poly, hinge, col, hw=1.9):
    P('hammer', poly, hw, col, 1, rad=.6); m.pivots[:2] = list(hinge)

def pin(m, name, x, v, hw, col, group=0, r=1.5):
    m.ball(name, x, v, hw, r, col, group)

def auto(m, a):
    """a self-loader. a: slide/frame/grip/panel/mag outlines and widths; the left side gets the slide stop, safety and pins, the right side the port and extractor"""
    P = m.prism; steel = m.col(*a['steel']); body = m.col(*a['body']); grip = m.col(*a['grip']); lit = tuple(min(255, v*1.18+8) for v in steel); hw = a['hw']
    sl = a['slide']; top = min(v for _, v in sl); x0 = min(x for x, _ in sl); x1 = max(x for x, _ in sl)
    P('slide', sl, hw, steel, 10, True, 1.8, 2, .68)
    P('slide top', R(x0+8, top-.8, x1-6, top+1), 1.6, lit, 10, rad=.4)
    sights(P, top, a['rear'], a['front'], 2.2, DARK, 10)
    serrations(P, *a['cuts'], hw+.1, tuple(v*.55 for v in steel), lean=a.get('lean', 0))
    px0, pv0, px1, pv1 = a['port']
    P('port', R(px0, pv0, px1, pv1), .45, (20, 21, 25), 10, rad=0, y=-hw*.93)
    P('extractor', R(px0-9, pv1-2, px0, pv1), .5, DARK, 10, rad=.2, y=-hw-.1)
    P('frame', a['frame'], hw*.8, body, 0, True, 1.2, 2)
    bore = a['bore']; m.tube('barrel end', x1-3, x1+.6, bore, a.get('br', 3.4), lit, 10); m.tube('bore', x1+.3, x1+1.2, bore, 1.9, (10, 10, 12), 10)
    P('grip frame', a['gripframe'], hw*.78, body, 0, True, 2, 2)
    P('grip panel', a['panel'], hw*.95, grip, 0, True, 3, 3)
    P('magazine', a['mag'], hw*.5, m.col(*a['steel']), 11)
    fx0, fx1, fv = a['floor']
    P('magazine floor', R(fx0, fv, fx1, fv+3), hw*.85, a.get('floorcol', DARK), 11, rad=.8)
    guard(P, *a['guard'], body)
    trigger(P, m, *a['trigger'])
    sx, sv = a['stop']
    P('slide stop', [(sx, sv), (sx+11, sv-1), (sx+13, sv+2), (sx+2, sv+3)], .6, DARK, rad=.3, y=hw*.82)
    pin(m, 'mag button', sx-4, sv+10, hw*.82, DARK, r=1.8)
    for i, (x, v) in enumerate(a['pins']): pin(m, f'pin {i}', x, v, hw*.8, lit, r=1.2)
    for i, (x, v) in enumerate(a.get('screws', ())):
        for s in (-hw*.97, hw*.97): m.ball(f'screw {i} {s}', x, v, s, 1.4, DARK)
    return P

def skinned(Model, key, dense, grip):
    """2026-12-28 (Yan: "bugged barrel", "lost some of the detail"): every part traced on the drawing's own outline and wearing the drawing, not a flat colour"""
    m = Model(key, dense, grip); m.skin = .3; m.traced = True
    def S(name, poly, hw, group=0, rad=1.6, seg=2, at=(20, 20)):
        m.prism(name, poly, hw, m.col(*at), group, group != 11, rad, seg)      # a magazine leaves the gun: plain metal, not the grip's pixels
    return m, S

def harrier(Model):
    m, S = skinned(Model, 'BlackHarrier', 5.78, (5.2, 9.3))
    S('slide', [(17, 23), (17, 19), (19, 13), (20, 9), (54, 9), (55, 10), (72, 10), (75, 11), (75, 23)], 6.2, 10, 2.4, at=(30, 17))
    S('rear sight', [(20, 10), (20, 4), (22, 5), (25, 6), (30, 7), (31, 10)], 3.2, 10, .6, at=(22, 6))
    S('rib', [(67, 9), (122, 9), (128, 7), (130, 6), (135, 6), (137, 9), (137, 11.5), (67, 11.5)], 2.4, 0, .8, at=(100, 9))
    for x0, x1 in ((71, 76), (91, 103), (130, 136)): S(f'post {x0}', [(x0, 10), (x1, 10), (x1, 15), (x0, 15)], 1.8, 0, .5, at=(92, 11))
    m.tube('barrel', 86, 137.2, 18.6, 4.6, m.col(100, 16, 24, 2), tex=True)
    S('collar', [(75, 12), (87, 12), (87, 14), (90, 15), (90, 23), (84, 25), (84, 27), (80, 28), (79, 24), (75, 23)], 5.6, 0, 3, 3, at=(77, 16))
    S('frame', [(15, 23), (76, 23), (75, 27), (72, 30), (45, 31), (17, 32)], 5.2, at=(50, 24))
    S('hammer', [(9, 19), (12, 19), (13, 21), (16, 21), (16, 30), (10, 30), (9, 29), (5, 30), (5, 27), (8, 23)], 2.0, 1, .6, at=(11, 23))
    m.pivots[:2] = [14, 27]
    S('grip frame', [(10, 30), (47, 30), (48, 33), (46, 40), (43, 50), (40, 62), (37, 74), (36, 76), (27, 77), (13, 74), (10, 73), (9, 63), (12, 56), (18, 44), (19, 38), (17, 34), (12, 32)], 5.0, at=(20, 50))
    S('grip panel', [(28, 27), (40, 27), (43, 29), (43, 32), (39, 50), (34, 68), (32, 73), (14, 72), (14, 67), (20, 52), (26, 32)], 6.2, 0, 3, 3, at=(24, 52))
    S('magazine', [(20, 33), (38, 35), (31, 74), (14, 74)], 3.0, 11, .5, at=(48, 24))
    m.prism('magazine floor', R(15, 72.5, 33, 75.5), 3.2, DARK, 11, rad=.6)
    S('guard front', [(65, 29.5), (70, 29.5), (69, 34), (69, 40), (65, 45), (62, 44), (66, 40), (66, 35)], 2.0, 0, .5, at=(48, 43))
    S('guard bottom', [(44, 41), (50, 43), (63, 42.5), (66, 45), (45, 45)], 2.0, 0, .5, at=(48, 43))
    S('trigger', [(50, 29.5), (55, 29.5), (54, 34), (55, 38), (57, 41), (54, 42), (51, 38), (50, 34)], 1.3, 2, .4, at=(51, 33))
    m.pivots[2:] = [53, 30]
    m.prism('slide stop', [(48, 26), (59, 25), (61, 28), (50, 29)], .5, DARK, rad=.3, y=5.4)          # LEFT side only
    return m.export()

def psh18(Model):
    m = Model('PSh18Pchela', 4.80, (6.3, 10.3))
    P = auto(m, dict(hw=5.4, steel=(60, 16, 24, 5), body=(48, 25, 8, 3), grip=(16, 54, 12, 12),
        slide=[(7, 23), (8, 15), (13, 12), (16, 8), (97, 8), (98, 21), (95, 23)], rear=(19, 23, 4), front=(91, 95, 4),
        cuts=(20, 42, 13, 23), port=(47, 8.5, 59, 13), frame=[(7, 23), (90, 23), (86, 26), (72, 28), (40, 31), (9, 28)],
        bore=16, gripframe=[(9, 26), (46, 28), (46, 40), (39, 50), (35, 62), (33, 74), (6, 73), (5, 62), (9, 50), (15, 32)],
        panel=[(17, 29), (38, 29), (41, 35), (36, 46), (30, 71), (8, 70), (6, 62), (13, 45)], mag=[(14, 34), (33, 36), (29, 73), (9, 73)], floor=(12, 37, 72),
        guard=(43, 72, 28, 45), trigger=(55, 28, 40), stop=(48, 24), pins=((64, 26), (14, 66)), screws=((27, 34),)))
    steel = m.col(60, 16, 24, 5)
    P('rear spur', [(8, 15), (13, 10), (15, 14), (11, 20)], 2.2, steel, 10, rad=.6)
    return m.export()

def walden(Model):
    m = Model('WaldenP9', 5.38, (5.7, 10.5))
    P = auto(m, dict(hw=5.8, steel=(60, 11, 24, 5), body=(90, 24, 20, 5), grip=(26, 58, 10, 12),
        slide=[(5, 22), (5, 13), (9, 8), (116, 8), (116, 22)], rear=(10, 15, 4), front=(108, 113, 4),
        cuts=(13, 36, 15, 22), port=(54, 8.5, 71, 15), frame=[(5, 22), (116, 22), (114, 30), (78, 32), (44, 34), (6, 30)],
        bore=15, br=3.8, gripframe=[(6, 28), (50, 31), (52, 45), (44, 50), (38, 66), (35, 84), (10, 84), (6, 70), (9, 58), (19, 40), (17, 32)],
        panel=[(22, 37), (42, 40), (37, 58), (33, 79), (13, 79), (12, 68), (17, 52)], mag=[(16, 38), (37, 40), (32, 83), (12, 83)], floor=(12, 38, 83),
        floorcol=(44, 45, 50), guard=(49, 83, 31, 50), trigger=(58, 31, 45), stop=(48, 25), pins=((68, 26), (14, 75), (34, 30))))
    black, green = m.col(60, 11, 24, 5), m.col(90, 24, 20, 5)
    P('backstrap', [(17, 40), (22, 41), (13, 68), (6, 70), (8, 58)], 4.9, m.col(10, 55, 6, 8), 0, True, 2, 2)
    m.teeth('rail', 80, 113, 30, 33, 3.6, tuple(v*.8 for v in green), 7)
    for s in (-5.9, 5.9): P(f'loaded plate {s}', R(91, 9, 116, 21), .3, tuple(v*.9 for v in black), 10, rad=0, y=s)
    return m.export()

def halden45(Model):
    m, S = skinned(Model, 'Halden45Service', 5.71, (5.2, 10))
    S('slide', [(17, 23), (17, 16), (19, 12), (20, 9), (22, 8), (54, 8), (55, 10), (70, 10), (71, 8), (122, 8), (122, 10), (124, 11), (124, 23)], 5.6, 10, 2.2, at=(60, 17))
    S('rear sight', [(25, 9), (25, 6), (27, 4), (29, 6), (30, 9)], 2.6, 10, .5, at=(27, 7))
    S('front sight', [(115, 9), (115, 6), (119, 6), (120, 9)], 1.0, 10, .3, at=(116, 7))
    S('under barrel', [(98, 23), (123, 23), (123, 27), (121, 29.5), (98, 29.5)], 4.6, 0, 2.6, 3, at=(110, 24))
    m.tube('barrel', 60, 122, 14.5, 3.2, (52, 58, 68), seg=12)                                  # seen when the slide runs back
    S('guard back', [(47, 32), (52, 32), (52, 45), (47, 46)], 3.0, 0, .5, at=(44, 50))
    S('frame', [(15, 23), (100, 23), (100, 30), (76, 30), (74, 32), (50, 33), (47, 36), (16, 34)], 4.8, at=(70, 25))
    S('beavertail', [(4, 29), (7, 27), (12, 26), (15, 25), (18, 30), (16, 33), (10, 33), (10, 32), (5, 31)], 2.6, 0, .7, at=(12, 29))
    S('hammer', [(9, 11), (14, 11), (15, 12), (20, 12), (20, 18), (16, 20), (14, 16), (10, 14)], 2.0, 1, .6, at=(13, 12))
    m.pivots[:2] = [17, 20]
    S('grip frame', [(15, 30), (49, 30), (51, 36), (48, 46), (43, 56), (39, 68), (36, 82), (29, 82), (29, 80), (10, 78), (10, 81), (7, 81), (6, 77), (4, 76), (4, 70), (6, 64), (11, 55), (15, 45), (16, 38)], 4.4, at=(44, 50))
    S('grip panel', [(27, 25), (39, 24), (43, 26), (44, 29), (37, 50), (31, 72), (29, 79), (22, 79), (12, 77), (11, 72), (16, 58), (22, 38), (24, 31)], 5.6, 0, 2.6, 3, at=(23, 52))
    S('magazine', [(22, 36), (38, 37), (28, 79), (12, 77)], 2.8, 11, .5, at=(70, 25))
    m.prism('magazine floor', R(13, 76.5, 29, 79.5), 3.0, DARK, 11, rad=.6)
    S('guard front', [(67, 31), (73, 31), (71, 36), (71, 41), (68, 45), (66, 43), (69, 38), (68, 34)], 2.0, 0, .5, at=(60, 44))
    S('guard bottom', [(49, 41), (56, 43), (65, 43), (68, 41), (70, 41), (67, 46), (50, 46)], 2.0, 0, .5, at=(60, 44))
    S('trigger', [(50, 31), (56, 31), (54, 36), (54, 41), (56, 43), (51, 44), (49, 39), (49, 35)], 1.6, 2, .4, at=(52, 38))
    m.pivots[2:] = [53, 32]
    m.prism('slide stop', [(52, 25.5), (63, 25), (65, 27), (54, 28.5)], .5, DARK, rad=.3, y=4.9)          # LEFT side only
    return m.export()

def gadyuka(Model):
    m = Model('SR21Gadyuka', 5.20, (4.8, 9.6))
    P = auto(m, dict(hw=5.8, steel=(50, 20, 30, 4), body=(30, 24, 30, 4), grip=(18, 58, 10, 8),
        slide=[(9, 22), (9, 16), (16, 8), (112, 8), (114, 11), (114, 22), (96, 22)], rear=(19, 24, 4), front=(103, 108, 2.5),
        cuts=(18, 42, 11, 21), lean=4, port=(45, 9, 59, 14), frame=[(9, 22), (96, 22), (95, 28), (72, 32), (40, 34), (10, 30)],
        bore=15, br=3.6, gripframe=[(12, 28), (40, 29), (41, 40), (35, 47), (32, 62), (33, 74), (6, 72), (5, 62), (9, 50), (14, 33)],
        panel=[(16, 32), (33, 33), (31, 48), (28, 69), (8, 68), (8, 60), (13, 45)], mag=[(14, 36), (30, 37), (28, 73), (9, 73)], floor=(12, 34, 71),
        guard=(39, 70, 28, 45), trigger=(48, 29, 40), stop=(50, 24), pins=((60, 25), (37, 37)), screws=((24, 48),)))
    black = m.col(50, 20, 30, 4)
    serrations(P, 74, 96, 10, 18, 5.9, tuple(v*.55 for v in black), lean=4)
    for i, v in enumerate((45, 50, 55, 60, 65)):
        for s in (-4.6, 4.6): P(f'ridge {i} {s}', R(7, v, 14, v+2), .8, tuple(v_*1.3 for v_ in black), rad=0, y=s)
    return m.export()

def corvan57(Model):
    m = Model('Corvan57', 4.14, (5.5, 10.9))
    P = auto(m, dict(hw=4.8, steel=(40, 9, 20, 4), body=(30, 19, 30, 3), grip=(12, 40, 8, 10),
        slide=[(5, 18), (7, 11), (10, 8), (91, 8), (91, 18)], rear=(11, 17, 4), front=(83, 88, 3),
        cuts=(11, 30, 11, 18), port=(41, 8.5, 55, 13), frame=[(5, 18), (90, 18), (84, 24), (60, 27), (30, 29), (5, 24)],
        bore=13, br=2.6, gripframe=[(6, 24), (34, 26), (33, 34), (29, 46), (27, 64), (6, 65), (4, 55), (8, 42), (13, 30)],
        panel=[(14, 30), (29, 31), (27, 45), (24, 60), (8, 60), (9, 50)], mag=[(12, 32), (27, 33), (23, 65), (7, 65)], floor=(7, 29, 63),
        guard=(33, 57, 27, 39), trigger=(41, 27, 37), stop=(36, 21), pins=((48, 22), (9, 60), (30, 30))))
    black = m.col(40, 9, 20, 4)
    m.teeth('rail', 64, 86, 24, 27.5, 2.8, black, 6)
    serrations(P, 66, 80, 11, 17, 4.9, tuple(v*.55 for v in black))
    return m.export()

def sperling(Model):
    m = Model('SperlingS96', 5.00, (4.8, 10.4)); P, T = m.prism, m.tube
    m.wear = True; m.mirror = (17, 40, 66); m.loft = {'grip': (3.3, 4.4)}      # 2026-12-29 (Yan, beside a real 3D C96: yes to these): slimmer, a tapered round grip, wear, the 9 right way round on the left
    steel = m.col(52, 30, 12, 6); lit = tuple(min(255, v*1.2+8) for v in steel); wood = m.col(10, 56, 8, 8); dk = tuple(v*.6 for v in steel)
    # barrel and bolt housing run back together (the flat gun's slide piece)
    P('barrel extension', [(24, 10), (72, 10), (74, 12), (74, 20), (24, 20)], 3.4, steel, 10, True, 1.4, 2, .7)
    T('barrel', 72, 118, 14.5, 2.9, steel, 10); T('barrel step', 72, 80, 14.5, 3.6, steel, 10); T('bore', 117.6, 118.6, 14.5, 1.4, (10, 10, 12), 10)
    P('front sight', [(112, 14), (113, 8), (116, 8), (117, 14)], .9, DARK, 10, rad=.2)
    T('bolt', 16, 26, 14.5, 2.6, lit, 10); T('bolt knob', 14, 17, 14.5, 3.1, steel, 10)
    P('port', R(58, 11, 71, 13.5), 1.5, (20, 21, 25), 10, rad=0)
    P('sight base', R(27, 8, 46, 11), 2.5, steel, 10, rad=.4)
    P('sight leaf', [(29, 6), (44, 7), (44, 8.5), (29, 8.5)], 1.6, DARK, 10, rad=.3)
    for s in (-1.8, 1.8): P(f'notch {s}', R(27.5, 4.5, 30, 8), .8, DARK, 10, rad=0, y=s)
    P('frame', [(15, 21), (68, 20), (68, 28), (44, 30), (40, 37), (16, 37)], 3.8, steel, 0, True, 1.4, 2)
    for s in (-3.9, 3.9):
        P(f'panel line {s}', R(22, 30, 36, 34), .35, dk, rad=0, y=s); P(f'upper line {s}', R(22, 23, 36, 27), .35, lit, rad=0, y=s)
    P('magazine well', [(44, 22), (68, 22), (68, 46), (46, 46), (44, 40)], 4.4, steel, 0, True, 1.8, 2)
    for s in (-4.5, 4.5): P(f'well flat {s}', R(49, 24, 64, 42), .35, lit, rad=0, y=s)
    P('tang', [(14, 30), (20, 32), (28, 37), (14, 39)], 2.5, steel, 0, True, 1, 2)
    P('grip', [(13, 37), (29, 37), (26, 52), (23, 62), (19, 70), (11, 71), (5, 66), (6, 57), (12, 48)], 4.4, wood, 0, True, 4.2, 3)
    for s in (-4.4, 4.4): m.ball(f'grip screw {s}', 17, 52, s, 1.5, (160, 150, 130))
    T('lanyard stud', 9, 13, 73, 2.4, DARK)
    P('guard front', [(49, 36), (53, 36), (52, 46), (48, 46)], 1.7, steel, tex=True); P('guard bottom', R(36, 43, 50, 46), 1.7, steel, tex=True)
    trigger(P, m, 40, 35, 43)
    hammer(P, m, [(13, 9), (18, 8), (22, 12), (21, 22), (17, 22), (16, 15), (13, 13)], (19, 20), steel, 2.2)
    for i, (x, v) in enumerate(((20, 24), (40, 33), (63, 31))): pin(m, f'pin {i}', x, v, 3.9, lit, r=1.2)          # LEFT side
    P('safety', [(18, 16), (25, 17), (24, 20), (18, 19)], .7, DARK, rad=.3, y=3.8)
    return m.export()

def drum(m, x0, x1, axis, r, col, crane):
    """a fluted cylinder (group 3): it turns on a shot and swings out to the left on a reload"""
    m.drum = (axis, crane); m.tube('cylinder', x0, x1, axis, r, col, 3); dk = tuple(v*.45 for v in col)
    for k in range(6):
        a = math.radians(k*60+30); y, v = (r-1)*math.cos(a), axis-(r-1)*math.sin(a)
        m.tube(f'flute {k}', x0+(x1-x0)*.3, x1+.3, v, 1.7, dk, 3, y=y, seg=8)
        a = math.radians(k*60); y, v = r*.6*math.cos(a), axis-r*.6*math.sin(a)
        m.tube(f'chamber {k}', x0-.4, x0+.6, v, 1.8, (16, 14, 12), 3, y=y, seg=8)
    m.tube('drum hub', x0-1, x1+1, axis, 1.6, tuple(min(255, c*1.3+10) for c in col), 3)

def revolver_guard(P, back, front, top, bottom, col):
    P('guard bow back', [(back, top), (back+3, top), (back+7, bottom-2), (back+4, bottom)], 2.0, col, tex=True)
    P('guard bow front', [(front-3, top), (front, top), (front-4, bottom), (front-7, bottom-2)], 2.0, col, tex=True)
    P('guard bottom', R(back+5, bottom-3, front-5, bottom), 2.0, col, tex=True)

def haldenrev(Model):
    m = Model('HaldenServiceRevolver', 5.26, (4.3, 10.1)); P, T = m.prism, m.tube
    steel = m.col(34, 32, 10, 5); lit = tuple(min(255, v*1.2+8) for v in steel); wood = m.col(12, 50, 10, 12); dk = m.col(52, 12, 16, 14)
    P('recoil shield', [(23, 24), (34, 20), (45, 8), (50, 8), (50, 34), (34, 42), (27, 32)], 5.4, steel, 0, True, 2.4, 2)
    P('top strap', R(46, 6.5, 80, 9.5), 3.4, steel, rad=1)
    P('bottom strap', [(46, 31), (80, 30), (80, 37), (66, 37), (44, 40), (33, 42)], 4.4, steel, 0, True, 1.6, 2)
    P('front frame', [(72, 7), (82, 8), (82, 27), (78, 37), (72, 37)], 4.6, steel, 0, True, 2, 2)
    drum(m, 50, 71.5, 20, 9.8, dk, 34)
    T('barrel', 81, 135, 12.5, 4.0, steel); T('barrel root', 81, 86, 12.5, 4.8, steel); T('bore', 134.6, 135.6, 12.5, 2.0, (10, 10, 12))
    P('barrel rib', R(84, 8, 134, 9.5), 1.4, lit, rad=.3)
    T('ejector rod', 81, 93, 19, 1.4, lit); T('ejector knob', 90, 95, 19, 2.2, steel)
    P('front sight', [(122, 9), (126, 4.5), (129, 4.5), (132, 9)], 1.2, steel, rad=.4)
    hammer(P, m, [(29, 9), (37, 9), (45, 13), (45, 21), (39, 18), (35, 13), (29, 11.5)], (41, 15), steel)
    P('grip', [(21, 28), (33, 30), (33, 39), (29, 46), (28, 71), (6, 71), (5, 62), (9, 50), (14, 38)], 6.0, wood, 0, True, 4.4, 3)
    P('butt frame', R(5, 70, 29, 73), 4.6, steel, rad=1)
    for s in (-6.1, 6.1): m.ball(f'grip screw {s}', 18, 54, s, 1.6, lit)
    P('lanyard loop', [(13, 72), (16, 72), (16, 75), (20, 75), (20, 72), (23, 72), (22, 77), (19, 78.5), (16, 78), (14, 76)], 1.2, steel, rad=.3)
    revolver_guard(P, 42, 66, 39, 52, steel)
    trigger(P, m, 50, 36, 47, lit)
    P('loading gate', R(41, 17, 48, 27), .6, lit, rad=.3, y=-5.5)                               # RIGHT side
    P('crane latch', [(35, 24), (43, 23), (43, 28), (37, 29)], .8, dk, rad=.4, y=5.6)          # LEFT side: the latch and side plate screws
    for i, (x, v) in enumerate(((36, 36), (47, 36), (75, 31))): pin(m, f'pin {i}', x, v, 5.0, lit, r=1.2)
    return m.export()

def rinaldi(Model):
    m = Model('RinaldiR6', 7.09, (4.1, 7.4)); P, T = m.prism, m.tube
    white = m.col(100, 27, 30, 3); black = m.col(32, 64, 10, 10); dk = m.col(54, 18, 14, 14); shade = tuple(v*.75 for v in white)
    P('rear frame', [(26, 27), (40, 22), (46, 12), (52, 12), (52, 45), (42, 50), (38, 33)], 6.2, white, 0, True, 2.6, 2)
    P('top strap', R(46, 10, 88, 14), 4.0, white, rad=1)
    P('lower frame', [(46, 38), (90, 37), (90, 42), (78, 44), (48, 45), (40, 49)], 4.8, white, 0, True, 1.8, 2)
    P('front frame', [(82, 12), (90, 12), (90, 42), (82, 42)], 5.2, white, 0, True, 1.6, 2)
    drum(m, 51, 82, 25, 11.8, dk, 38)
    # the barrel sits LOW in the shroud (it fires from the bottom chamber), the vented rib above it
    P('shroud', [(89, 24), (159, 24), (159, 34), (89, 34)], 6.0, white, 0, True, 3.4, 3)
    P('upper shroud', [(89, 11), (157, 11), (159, 24), (89, 24)], 4.0, white, 0, True, 1.4, 2, .7)
    for x0, x1 in ((91, 101), (107, 121), (124, 138), (142, 155)):
        for s in (-4.1, 4.1): P(f'vent {x0} {s}', [(x0, 17), (x0+2, 15.5), (x1-2, 15.5), (x1, 17), (x1, 19), (x1-2, 20.5), (x0+2, 20.5), (x0, 19)], .35, (30, 30, 36), rad=0, y=s)
    T('bore', 158.7, 159.7, 29, 2.4, (10, 10, 12)); T('crown', 158, 159.2, 29, 3.6, shade)
    P('under rail', R(124, 33.5, 157, 35.5), 4.4, black, rad=.5); m.teeth('rail', 125, 157, 35, 38.5, 4.0, black, 6)
    P('front sight', [(138, 11), (146, 6), (154, 5), (156, 11)], 1.5, black, rad=.4); T('red bead', 149, 153, 5.6, 1.0, (200, 50, 55))
    for s in (-2, 2): P(f'rear sight {s}', R(45.5, 4.5, 50, 10.5), 1.0, black, rad=.3, y=s)
    hammer(P, m, [(27, 17), (34, 17), (44, 22), (43, 29), (37, 27), (35, 21), (27, 20)], (40, 17), black, 2.0)
    P('grip', [(21, 29), (34, 32), (44, 42), (50, 54), (41, 59), (34, 72), (26, 86), (6, 82), (5, 72), (10, 57), (19, 44)], 7.0, black, 0, True, 4.6, 3)
    for s in (-7.1, 7.1): P(f'chequer {s}', [(23, 47), (39, 50), (34, 62), (25, 79), (10, 77), (12, 62)], .4, tuple(v*.7 for v in black), rad=0, y=s)
    for i, poly in enumerate(([(50, 44), (54, 44), (55, 53), (59, 58), (57, 61.5), (52, 55)], [(57, 58.5), (67, 58), (68, 61), (58, 62)],
                             [(65, 58), (71, 52), (73, 43), (76, 44), (74, 54), (68, 61)])):
        P(f'guard {i}', poly, 2.0, white, tex=True)
    trigger(P, m, 58, 43, 56, black)
    P('crane latch', [(42, 30), (49, 29), (49, 35), (43, 36)], .8, black, rad=.4, y=6.4)          # LEFT side
    P('side plate', R(56, 41, 76, 43), .4, shade, rad=0, y=4.9)
    for i, (x, v) in enumerate(((45, 44), (83, 39))): pin(m, f'pin {i}', x, v, -5.6, black, r=1.4)   # RIGHT side
    return m.export()

def varga(Model):
    m, S = skinned(Model, 'VargaRevolver', 6.53, (3.5, 8.8))
    blue = m.col(140, 10, 24, 6); brass = m.col(48, 43, 10, 5); m.drum = (21.5, 36)
    S('recoil shield', [(53, 10), (56, 8), (61, 9), (61, 41), (49, 42), (48, 34), (47, 26), (47, 19), (51, 16)], 5.6, 0, 2.6, at=(52, 36))
    S('top strap', [(58, 8), (91, 8), (91, 11.5), (58, 11.5)], 3.2, 0, 1, at=(65, 9))
    S('lower frame', [(47, 32), (93, 30), (90, 35), (84, 38), (77, 40), (70, 42), (48, 42)], 4.8, at=(52, 36))
    S('front frame', [(83, 9), (94, 9), (94, 25), (91, 30), (89, 35), (83, 37)], 4.8, 0, 2, at=(86, 14))
    m.tube('cylinder', 60, 84.5, 21.5, 11.4, blue, 3, seg=20, tex=True)
    m.tube('barrel', 93, 184, 13.8, 5.3, blue, seg=18, tex=True); m.tube('bore', 183.6, 184.4, 13.8, 2.0, (10, 10, 12))
    m.tube('ejector housing', 93, 147, 19.6, 3.3, blue, tex=True)
    S('front sight', [(170, 9.5), (170, 4), (175, 4), (176, 6), (179, 9.5)], 1.2, 0, .3, at=(172, 6))
    S('hammer', [(38, 8), (43, 7), (46, 11), (52, 11), (56, 10), (53, 16), (51, 20), (51, 26), (47, 26), (47, 18), (42, 12), (39, 11)], 2.0, 1, .6, at=(46, 14))
    m.pivots[:2] = [50, 22]
    S('grip', [(36, 31), (49, 31), (49, 47), (44, 48), (38, 55), (36, 60), (36, 70), (37, 72), (37, 76), (5, 76), (4, 74), (9, 65), (15, 52), (21, 42), (30, 33)], 5.8, 0, 4.2, 3, at=(20, 58))
    S('frame tang', [(38, 31), (45, 29), (49, 27), (50, 34), (40, 33)], 4.6, 0, 1, at=(44, 31))
    S('guard root', [(48, 40), (61, 40), (60, 44), (55, 47), (51, 49), (50, 46)], 3.0, 0, .8, at=(52, 43))
    S('guard back', [(51, 46), (55, 45), (55, 50), (59, 54), (55, 55), (53, 51)], 2.0, 0, .5, at=(52, 43))
    S('guard bottom', [(55, 52), (68, 52), (67, 55), (57, 55)], 2.0, 0, .5, at=(52, 43))
    S('guard front', [(66, 52), (70, 48), (70, 40), (75, 40), (73, 44), (73, 50), (69, 55), (66, 55)], 2.0, 0, .5, at=(52, 43))
    S('trigger', [(59, 41), (62, 41), (61, 47), (64, 50), (65, 51), (61, 51), (59, 47)], 1.3, 2, .4, at=(60, 45))
    m.pivots[2:] = [60, 42]
    for i, (x, v) in enumerate(((55, 37), (66, 38), (80, 36))): pin(m, f'pin {i}', x, v, 4.9, brass, r=1.3)   # LEFT side
    return m.export()

PISTOLS = {'BlackHarrier': harrier, 'PSh18Pchela': psh18, 'WaldenP9': walden, 'Halden45Service': halden45, 'SR21Gadyuka': gadyuka,
           'Corvan57': corvan57, 'SperlingS96': sperling, 'HaldenServiceRevolver': haldenrev, 'RinaldiR6': rinaldi, 'VargaRevolver': varga}
