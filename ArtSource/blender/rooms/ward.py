"""The morgue outside the theatre: pieces that repeat (Yan, 2027-01-01: "Start the rest of the morgue"). Floors are patches a room is cut out of, walls and caps a handful of tiles, furniture one picture a kind. Look: ../style.py; theatre kit: hospital.py.
python ward.py <work dir> [job ...]   -> <job>.npz each (no job: lists them). Map px, 16 a tile; props as in hospital.py: x = 0 the middle of their tile (or pair), y = 0 its south edge."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]
import numpy as np
import style, hospital as H, boxes; from style import Model
OUT = sys.argv[1] if len(sys.argv) > 1 else '.'; WALL, DADO = H.WALL, H.DADO
def keep(job, r, **k): np.savez_compressed(f'{OUT}/{job}.npz', c=r['c'], n=r['n'], y=r['y'].astype(np.float32), z=r['z'].astype(np.float32), m=r['m'].astype(np.int8), at=np.array(r['at'], float), **k)
# ---------------------------------------------------------------- floors: patches 12 x 8 tiles
def floor(job):
    m = Model(); g = random.Random(3)
    if job == 'floor_tile':
        for y in range(-1, 9):
            for x in range(-1, 13): m.xf = lambda v, y=y: (v[0], v[1] - (y + 1) * 16, v[2]); H.floor_tile(m, (x % 12) * 16 + 8 + (x - x % 12) * 16, g.choice(('plain_a', 'plain_b', 'plain_c')) if 0 <= x < 12 and 0 <= y < 8 else 'plain_a', 1)
    else:                                                                   # lino in rolls a tile and a half wide, laid along the corridor; seams welded, a corner lifting
        m.solid('gap').box(-16, -144, -2, 208, 16, -.35)
        for r in range(-1, 7): a = -24 * r; m.solid(('lino', 'lino_b')[r % 2]).box(-16, a - 23.8, -1, 208, a - .1, 0)
        for x, r in ((40, 0), (150, 1), (88, 3), (176, 4)): m.solid('gap', True).box(x, -24 * r - 23.8, -.1, x + .5, -24 * r - .1, .03)
    m.xf = None; keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
# ---------------------------------------------------------------- walls
HALL = ['hall0', 'hall1', 'hall2', 'hallchip0', 'hallchip1', 'hallpipe', 'hallboard', 'hallcall']
def hall_face(m, cx, name, v):
    """The corridor: gloss paint to the shoulder, a bump rail where the trolleys hit, plaster above, two pipes under the ceiling."""
    g = random.Random(name + str(v)); x0 = cx - 8; m.solid('gloss').box(x0, .3, 3, x0 + 16, 15, DADO); m.solid('base').box(x0, -.9, 0, x0 + 16, 1, 3); m.solid('band').box(x0, -.1, DADO, x0 + 16, 1, DADO + 1.6); m.solid('plaster').box(x0, .35, DADO + 1.6, x0 + 16, 1, WALL - 2)
    m.solid('wood').box(x0, -1.7, 11, x0 + 16, .3, 14, bev=.25); m.solid('iron', True).box(x0 + 7.4, -1.9, 11.6, x0 + 8.6, -1.6, 13.4)
    if 'chip' in name: cz, r = (18 if name[-1] == '0' else 31), 4; P = [(x0 + 8 + r * 1.5 * g.uniform(.6, 1.2) * math.cos(a), cz + r * g.uniform(.5, 1.1) * math.sin(a)) for a in np.linspace(0, math.tau, 10)[:-1]]; m.solid('brick').mesh([(x, .18, z) for x, z in P], [tuple(range(9))]); m.solid('mortar', True); [m.box(x0 + 4, .12, cz + q, x0 + 12, .17, cz + q + .35) for q in (-1.4, .9)]
    if name == 'hallboard': m.solid('wood').box(x0 + 1, -.5, 19, x0 + 15, .4, 32, bev=.2); m.solid('sheet', True); [m.box(x0 + a, -.7, b, x0 + a + w, -.5, b + h, rot=0) for a, b, w, h in ((2.4, 24.6, 4, 5.4), (7.4, 26, 5.4, 4), (7.8, 20.6, 3.4, 4.4))]
    if name == 'hallcall': m.solid('steel_dark').box(x0 + 5, -1, 17, x0 + 11, .4, 26, bev=.3); m.solid('buoy', True).box(x0 + 7, -1.5, 18.6, x0 + 9, -.9, 20.6); m.solid('hole', True); [m.box(x0 + 6.2, -1.15, 22 + k, x0 + 9.8, -1, 22.4 + k) for k in range(4)]
    m.solid('iron'); m.rod((x0, -1.6, 35.4), (x0 + 16, -1.6, 35.4), 1.1, seg=10); m.solid('rust'); m.rod((x0, -1.3, 32.8), (x0 + 16, -1.3, 32.8), .7, seg=8)
    if name == 'hallpipe': m.solid('iron').rod((x0 + 11, -1.6, 35.4), (x0 + 11, -1.6, 3), .9, seg=8); m.solid('steel_dark'); [m.box(x0 + 9.4, -2, z, x0 + 12.6, .3, z + 1.2) for z in (8, 22)]
    m.solid('cap').box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
def wall_rooms(job):
    m = Model(); K = H.WALLS
    for k in range(-1, len(K) + 1): H.wall_face(m, k * 16 + 8, K[min(max(k, 0), len(K) - 1)], k)
    keep(job, style.render(m, 0, len(K) * 16, -1, 57, ground=False))
def wall_hall(job):
    m = Model()
    for k in range(-1, len(HALL) + 1): hall_face(m, k * 16 + 8, HALL[min(max(k, 0), len(HALL) - 1)], k)
    keep(job, style.render(m, 0, len(HALL) * 16, -4, 57, ground=False))
def caps(job):
    m = Model(); [H.wall_top(m, x * 16 + 8, y * 16) for x in range(-1, 5) for y in range(-1, 5)]; keep(job, style.render(m, 0, 64, 40, 104, ground=False))
def door(m, side):
    """A ward door in a steel frame, a porthole, a kick plate; the wall goes on over it. side: what the wall is made of there."""
    m.solid('steel').box(-8, -.8, 0, -6.6, 15, 31); m.solid('steel').box(6.6, -.8, 0, 8, 15, 31); m.solid('steel').box(-8, -.8, 29.6, 8, 15, 31); m.solid('enamel').box(-6.6, 1, .4, 6.6, 2.6, 29.6, bev=.15); m.solid('steel_dark', True).box(-6, .8, 1, 6, 1.05, 7); m.solid('steel').turn((0, 1, 21.4), [(3.3, 0), (3.3, .5)], seg=18, axis=(0, -1, 0)); m.solid('glass').turn((0, .6, 21.4), [(2.6, 0), (2.6, .15)], seg=18, axis=(0, -1, 0)); m.solid('steel', True).box(3.6, .6, 13, 5.4, 1, 18); m.solid('band', True).box(-6.3, .82, 8.4, 6.3, 1.02, 11)
    m.solid('plaster').box(-8, .35, 31, 8, 15, WALL - 2); m.solid('iron'); m.rod((-8, -1.6, 35.4), (8, -1.6, 35.4), 1.1, seg=10); m.solid('rust'); m.rod((-8, -1.3, 32.8), (8, -1.3, 32.8), .7, seg=8); m.solid('cap').box(-8, -.5, WALL - 2, 8, 16, WALL)
# ---------------------------------------------------------------- furniture
def drawers(m, v=0):
    """A bay of the cold cabinet: three doors one over the other, long lever handles, a number on each. v 1: the middle one open, its tray run out; v 2: one hangs ajar."""
    m.solid('steel_dark').box(-8, 4, 0, 8, 15.4, 37); m.solid('iron').box(-8, 3.6, 0, 8, 4.4, 2); m.solid('steel_dark').box(-8, 3.2, 34.4, 8, 15.4, 37.6, bev=.2); m.solid('porcelain', True).turn((-4.6, 3.1, 36), [(1.1, 0), (1.1, .1)], seg=12, axis=(0, -1, 0)); m.solid('buoy' if v else 'glass', True).box(3.4, 2.95, 35.4, 4.6, 3.2, 36.6)
    for k in range(3):
        z = 2.4 + 10.7 * k; op = v == 1 and k == 1
        if op:
            m.solid('hole', True).box(-7, 3.5, z + .4, 7, 3.95, z + 9.8); m.solid('steel').box(7, -7.5, z, 8, 3.6, z + 10.2, bev=.2); m.solid('steel_dark').box(-6, -9, z + 2, 5.6, 3.8, z + 2.9); m.solid('steel'); [m.box(*q) for q in ((-6, -9, z + 2.6, -5, 3.8, z + 4), (4.6, -9, z + 2.6, 5.6, 3.8, z + 4), (-6, -9.6, z + 2, 5.6, -8.6, z + 4.4))]; m.solid('sheet').cloth(lambda u, v_: (-4.6 + 8.6 * u, -8.2 + 10 * v_, z + 3.3 + .8 * math.sin(u * 7 + v_ * 4) * math.sin(v_ * 6)), 10, 10); continue
        d = 1.1 if v == 2 and k == 0 else 0; m.solid('steel').mesh([(-7.4, 3.7 - d * 3, z), (7.4, 3.7, z), (7.4, 3.7, z + 10), (-7.4, 3.7 - d * 3, z + 10), (-7.4, 2.6 - d * 3, z), (7.4, 2.6, z), (7.4, 2.6, z + 10), (-7.4, 2.6 - d * 3, z + 10)], [(4, 5, 6, 7), (3, 7, 6, 2), (0, 4, 7, 3), (5, 1, 2, 6), (0, 1, 5, 4)])
        m.solid('steel_dark').box(-6, 1.4 - d * 2.4, z + 4, 1.4, 2.4 - d * 1.6, z + 5.4, bev=.3); m.solid('sheet', True).box(3, 2.3, z + 5.4, 6, 2.58, z + 8); m.solid('iron', True); [m.box(6.4, 2.2, z + q, 7.8, 3.6, z + q + 1.4) for q in (1, 7.4)]
def slab(m):
    """The dissection table, two tiles: a fireclay top with a lip and a channel, on a thick pedestal."""
    m.solid('porcelain').box(-7, 3.4, 0, 7, 12.6, 9.2, bev=1.2); m.solid('tide' if False else 'rust', True).box(-3, 3.3, .2, 1.4, 3.42, 1); m.solid('iron').rod((8, 8, 0), (8, 8, 9), 1); m.solid('porcelain').box(-15, 2, 9, 15, 14, 12, bev=.9); m.solid('porcelain'); [m.box(*q, bev=.35) for q in ((-15, 1.8, 11.4, 15, 3.2, 13.2), (-15, 12.8, 11.4, 15, 14.2, 13.2), (-15, 1.8, 11.4, -13.6, 14.2, 13.2), (13.6, 1.8, 11.4, 15, 14.2, 13.2))]; m.solid('steel_dark', True); [m.box(-11, y, 12, 10, y + .5, 12.12) for y in (5.4, 10)]; m.solid('hole', True).turn((11.4, 8, 12), [(1.2, 0), (1.2, .1)], seg=12); m.solid('rubber').box(-13, 5.4, 12, -10.4, 10.6, 14.2, bev=.5)
    m.solid('blood', True); g = random.Random(6); [m.slab([(cx + q * math.cos(a) * g.uniform(.7, 1.25), cy + q * .5 * math.sin(a) * g.uniform(.7, 1.25)) for a in np.linspace(0, math.tau, 12)[:-1]], 12, 12.18) for cx, cy, q in ((2, 8, 4.6), (6.4, 7.2, 2.6), (-3.4, 9, 2), (9, 8.6, 1.2), (-6, 7, .9))]; m.box(1, 1.66, 7.4, 2, 1.85, 12.6); m.box(3, 1.66, 9.8, 3.7, 1.85, 12.6); m.solid('steel'); m.rod((12.6, 14, 12), (12.6, 14, 19), .6); m.rod((12.6, 14, 19), (12.6, 10.6, 18), .6)
def bag(m, v=0):
    """A zipped bag, something heavy in it."""
    g = (.5, .82)[v]; f = lambda u, w: (-13 + 26 * u, 2.6 + (8.4 - 2.4 * u) * w + 1.2 * u, .15 + (4.4 * math.sin(math.pi * w) ** .6) * (.42 + .46 * math.exp(-((u - .12) / .08) ** 2) + .44 * math.exp(-((u - .38) / .17) ** 2) + .22 * math.exp(-((u - .66) / .1) ** 2) + .5 * math.exp(-((u - .93) / .05) ** 2)) * min(1, u / .04, (1 - u) / .04) + .25 * math.sin(u * 23 + w * 9 + v)); m.solid('vinyl').cloth(f, 34, 14); m.solid('steel', True).cloth(lambda u, w: tuple(np.array(f(.04 + .92 * u, g - .02 + .045 * w)) + (0, 0, .14)), 34, 1); m.solid('rubber'); [m.rod((x, 3, .6), (x + 2.4, 1.6, .5), .4, seg=6) for x in (-7, 5)]; m.solid('sheet', True).box(-12.4, 1.2, .1, -9.8, 2.8, .4, rot=.3)
def gurney(m):
    """A mortuary trolley left where it stopped: cracked leather, straps undone, a sheet half off."""
    m.solid('steel'); [m.rod((x, y, 2.4), (-x * .7, y, 9.4), .6, seg=7) for x in (-8, 8) for y in (3, 12)]; m.solid('rubber'); [m.turn((x, y - .6, 1.6), [(1.6, 0), (1.6, 1.2)], seg=10, axis=(0, 1, 0)) for x in (-8, 8) for y in (3, 12)]; m.solid('steel').box(-11.6, 2, 9, 11.6, 13, 10, bev=.3); m.solid('vinyl').box(-11, 2.6, 10, 11, 12.4, 12.4, bev=.8); m.solid('vinyl').box(-11, 3.4, 12.2, -6.4, 11.6, 13.8, bev=.7); m.solid('steel'); m.rod((-12.4, 2.6, 13), (-12.4, 12.4, 13), .5); m.rod((12.4, 2.6, 13), (12.4, 12.4, 13), .5)
    f = lambda u, w: (-3.6 + 11.6 * u + .6 * math.sin(w * 8), 12.2 - 11.6 * min(w / .66, 1) + .5 * math.sin(u * 13) * (w > .6), 12.9 + .5 * math.sin(u * 8 + w * 5) - (0 if w < .66 else (w - .66) / .34 * (7.4 + 1.4 * math.sin(u * 6)))); m.solid('sheet').cloth(f, 24, 22); m.solid('blood', True); g = random.Random(8); [m.mesh([tuple(np.array(f(cu + q * math.cos(a) * g.uniform(.6, 1.2), cw + q * .8 * math.sin(a) * g.uniform(.6, 1.2))) + (0, -.06, .16)) for a in np.linspace(0, math.tau, 12)[:-1]], [tuple(range(11))]) for cu, cw, q in ((.44, .3, .15), (.62, .42, .07), (.34, .5, .05))]; m.solid('rubber'); m.rod((-4.6, 1.8, 10), (-5.4, .6, 4), .45, seg=6)
def basin(m):
    """A washbasin on the wall, elbow taps, the pipe under it, years of drips."""
    m.solid('porcelain').box(-6, 6.4, 13, 6, 15.4, 16, bev=.9); m.solid('porcelain'); [m.box(*q, bev=.4) for q in ((-6.2, 6, 15, 6.2, 7.6, 18), (-6.2, 6, 15, -4.8, 15.4, 18), (4.8, 6, 15, 6.2, 15.4, 18), (-6.2, 13.4, 15, 6.2, 15.6, 22))]; m.solid('hole', True).turn((0, 10.4, 16), [(1, 0), (1, .1)], seg=12); m.solid('rust', True).box(-.8, 10.6, 16, .8, 13.2, 16.08); m.solid('steel'); m.rod((0, 10.4, 13), (0, 10.4, 5), .9); m.rod((0, 10.4, 5), (0, 15, 5), .9); [(m.rod((x, 13.6, 19.6), (x, 11.4, 19.6), .6), m.rod((x, 11.6, 20.2), (x + s * 2.6, 9.4, 20.2), .5)) for x, s in ((-3, -1), (3, 1))]
def desk(m):
    """The attendant's desk: steel, a register, a telephone off its hook, a dead terminal."""
    m.solid('steel_dark').box(-7.4, 4, 0, -2.6, 14, 10.4, bev=.2); m.solid('steel_dark').box(6, 4, 0, 7.4, 14, 10.4); m.solid('wood').box(-8, 3.2, 10.4, 8, 15, 11.8, bev=.25); m.solid('iron', True); [m.box(-6.4, 3.6, z, -3.6, 4.1, z + .6) for z in (2, 5.4, 8.6)]; m.solid('enamel').box(.6, 8, 11.8, 7, 14.4, 18.6, bev=.6); m.solid('hole', True).box(1.4, 7.7, 13, 6.2, 8.05, 17.8); m.solid('sheet').box(-6.6, 4.6, 11.8, -.6, 9.4, 12.5, rot=.12); m.solid('iron', True).box(-3.8, 4.6, 12.4, -3.4, 9.4, 12.6, rot=.12); m.solid('rubber').box(-6.8, 10.8, 11.8, -2.6, 14, 13.6, bev=.4); m.solid('rubber'); m.rod((-1.4, 4.2, 12.4), (1.6, 5.4, 12.4), .7); m.rod((-2.6, 11.6, 12.2), (-1.2, 4.6, 12.2), .25, seg=5)
def bulkhead(m):
    """The corridor's lamp: a caged glass on the wall two tiles north of its mark, high enough to hang over a door."""
    y = 31.6; m.solid('iron').box(-4.4, y - 1, 30.4, 4.4, y, 36.4, bev=.4); m.solid('lit').box(-3.4, y - 2.8, 31.2, 3.4, y - .8, 35.6, bev=.8); m.solid('iron', True); [m.box(x - .25, y - 3.2, 30.8, x + .25, y - .8, 36) for x in (-2.2, 0, 2.2)]; m.box(-3.8, y - 3.2, 33.1, 3.8, y - 2.8, 33.7)
def drain(m): H.floor_tile(m, 0, 'drain', 1)
WIDE = (-20, 30, -14, 34)
PROPS = {**{f'fridge_lab_{v}': (lambda m, v=v: drawers(m, v), (-8, 8, -14, 54), 1) for v in range(3)}, 'labtable_0': (slab, WIDE, 1), 'bodybag_0': (bag, (-16, 22, -6, 20), 1), 'bodybag_1': (lambda m: bag(m, 1), (-16, 22, -6, 20), 1), 'gurney_0': (gurney, (-16, 28, -8, 30), 1), 'basin_s_0': (basin, (-9, 9, -4, 42), 0), 'desk_0': (desk, (-11, 24, -6, 36), 1), 'door_0': (lambda m: door(m, 'hall'), (-8, 8, -4, 57), 0), 'floordrain_0': (drain, (-8, 8, 0, 16), 0), 'ivstand_0': (H.stand, (-10, 26, -8, 40), 1), 'medcabinet_0': (H.cabinet, (-9, 28, -14, 50), 1), 'light_0': (H.pendant, (-8, 8, 38, 64), 0), 'light_hall_0': (bulkhead, (-8, 8, 56, 72), 0), 'stash_footlocker_0': boxes.BOXES['stash_footlocker'] + (1,)}
def prop(job):
    f, (x0, x1, v0, v1), sh = PROPS[job]; m = Model(); f(m); edge = job.startswith(('fridge', 'door'))
    if edge:                                                                # one of a row: its neighbours stand beside it while it is drawn
        own = list(m.parts); q = Model(); drawers(q) if job[0] == 'f' else None; [m.parts.append((V + np.array((16 * s, 0, 0)), *r)) for s in (-1, 1) for V, *r in q.parts]
    keep(job, style.render(m, x0, x1, v0, v1, ground=bool(sh), wall=16 if job.startswith('medcabinet') else None, quality=48))
JOBS = {'floor_tile': floor, 'floor_lino': floor, 'wall_rooms': wall_rooms, 'wall_hall': wall_hall, 'caps': caps, **{k: prop for k in PROPS}}
if __name__ == '__main__':
    if len(sys.argv) < 3: print('\n'.join(JOBS))
    for j in sys.argv[2:]: JOBS[j](j); print('done', j, flush=True)
