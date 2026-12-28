# The RK-12 model for the game (GameCore/LiveGun.cs): Resources/Models/rk12_mesh.bytes + rk12_atlas.bytes.  python3 live_export.py
# 2026-12-28 (Yan asked to "try" it): the same drawing-faced look as the other guns. The body, hammer, trigger, crane and drum are traced on the drawing (live_skin.py);
# the chambers, brass, flutes and pin are added after, as built. Groups: 1 hammer, 2 trigger, 3 drum, 4 rounds, 5 crane, 6 pin.
import math, os
from live_lib import R, CYL_V, CHAMBER
from live_hand import Model, OUT
from live_skin import skin

m = Model('RK12Kuvalda', 7.17, (4.4, 8.8)); P = m.prism; m.pivots = [36, 30, 48, 41]; m.drum = (CYL_V, 38); m.skin = .3
def S(name, poly, hw, group=0): P(name, poly, hw, (60, 62, 66), group, True, .6)
S('frame rear', [(31, 17), (45, 17), (45, 40), (31, 40)], 6.5)
S('top strap', R(43, 6.5, 90, 9.5), 4.5)
S('frame low', [(31, 35), (92, 35), (99, 38), (99, 41), (31, 41)], 6.5)
S('frame front', R(83, 9, 92, 36), 6.5)
S('shroud', [(92, 6), (166, 6), (169, 14), (169, 30), (165, 37), (92, 37)], 7)
S('front sight', [(158, 9.5), (161, 4.5), (166, 5), (167, 9.5)], 1.8)
m.tube('thread', 169, 176.5, 27.5, 5, (66, 66, 70), tex=True)
S('rear sight', [(32, 4), (40, 5), (44, 8), (44, 17.5), (32, 17.5)], 4.5)
S('hammer', [(16, 16), (21, 16), (31, 19), (36, 25), (38, 31), (32, 31), (29, 24), (22, 20.5), (17, 18.5)], 2.5, 1)
S('guard front', [(62, 41), (67, 41), (65, 55), (61, 55)], 2.8); S('guard bottom', [(44, 55), (64, 54), (64, 57), (45, 58)], 2.8)
S('guard back', [(31, 50), (45, 55), (45, 58), (32, 54)], 2.8)
S('trigger', [(46, 41), (51, 41), (48.5, 47), (51.5, 54), (47.5, 54), (44.5, 47)], 2, 2)
S('grip', [(10, 31), (28, 31), (44, 40), (40, 52), (32, 55), (31, 85), (3, 85), (4, 68), (12, 48), (15, 36), (10, 35)], 7.5)
S('crane', R(80, 34, 86, 38), 6.8, 5)
m.tube('drum', 44.5, 82.5, CYL_V, 12.8, (90, 92, 98), 3, tex=True)
S('latch', [(35, 23), (44, 22), (45, 27), (37, 29)], 1.1); m.raw['latch'][1]['y'] = 7.4; m.g.parts['latch'].location.y = 7.4      # LEFT side only
skin(m); m.traced = True
def tube(name, x0, x1, v, r, col, y, group):
    m.g.tube(name, x0, x1, v, r, col, y=y); m._done(name, group, False, col)
for k in range(5):
    a = math.pi+2*math.pi*k/5; y = math.sin(a)*CHAMBER; v = CYL_V-math.cos(a)*CHAMBER
    tube(f'hole {k}', 44.0, 44.7, v, 3.6, (14, 14, 16), y, 3); tube(f'round {k}', 42.8, 44.4, v, 3.3, (196, 154, 72), y, 4)
    tube(f'mouth {k}', 82.3, 83.0, v, 3.0, (14, 14, 16), y, 3)
    tube(f'flute {k}', 52, 80, CYL_V-math.cos(a+math.pi/5)*12.6, .9, (40, 42, 48), math.sin(a+math.pi/5)*12.6, 3)
tube('pin', 82, 88, CYL_V, 2.4, (80, 82, 86), 0, 6)
out, atlas = m.export()
for kind in ('mesh', 'atlas'): os.replace(OUT+f'live_RK12Kuvalda_{kind}.bytes', OUT+f'rk12_{kind}.bytes')
