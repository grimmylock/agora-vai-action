"""The two growths of Secret Lab Gamma (2027-01-01; Yan: "one of them blocks a door completely and attacks with the little tentacles, maybe small tentacle-like mutant growths attack the player too"), sculpted (rule 11) with Blender's own brushes over clay (gaunt3d/clay.py). They are buds of the Specimen: nerve run wild, folds like his, one of his eyes each.
nerveling: a knot of ganglion the size of a fist and a half, flat, an eye pushed up in front, a ring of hooks round a mouth underneath, six legs that are only thick nerves. knot: the heap that has grown over the door: ropes of it lying over each other, a socket in the middle. arm: one of its ropes, free, hooked along the underside.
xvfb-run -a -s "-screen 0 1600x1000x24" /opt/bl45/blender --factory-startup --python sculpt.py -- <out dir> nerveling|knot|arm      writes <name>_hi.npz and pictures. x forward, y to its left, z up"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT, WHAT = sys.argv[sys.argv.index('--') + 1:][:2]; r = np.random.default_rng(6); N3 = lambda *a: V(a).normalized()
def smooth(s, k, n=1):
    for _ in range(n):
        with s.ctx(): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=k, start_mouse=(0, 0))
def chain(P, R, step=.55):
    """Balls strung along a line, touching: a rope of clay."""
    P = [V(p) for p in P]; out = []; L = [0]
    for a, b in zip(P, P[1:]): L.append(L[-1] + (b - a).length)
    n = max(2, int(L[-1] / step))
    for i in range(n + 1): d = L[-1] * i / n; k = min(len(P) - 2, max(0, sum(l <= d for l in L) - 1)); t = (d - L[k]) / max(1e-6, L[k + 1] - L[k]); out.append((tuple(P[k].lerp(P[k + 1], t)), R[k] + (R[k + 1] - R[k]) * t))
    return out
def save(s, o, name, span, at):
    s.end(); me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); me.calc_loop_triangles(); f = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', f); np.savez(f'{OUT}/{name}_hi.npz', v=v.reshape(-1, 3), f=f.reshape(-1, 3)); print(name, len(v) // 3, 'corners', s.count, 'strokes')
    for k, d in (('a', (1, .35, .6)), ('b', (.1, .3, 1))): s.shot(f'{OUT}/{name}_{k}.png', d, at, span)
def socket(s, p, d, q):
    """A hole an eye has pushed through: swollen round the rim, torn a little."""
    d = V(d).normalized(); side = d.cross(V((0, 0, 1)) if abs(d.z) < .9 else V((1, 0, 0))).normalized(); up = side.cross(d); ring = lambda w, m=13: [V(p) + (side * math.cos(t) + up * math.sin(t)) * w for t in np.linspace(0, math.tau, m)]
    for _ in range(3): s.dab('Draw', p, q * 1.15, 1., d, minus=True, n=6)
    s.stroke('Draw', ring(q * 1.3), q * .5, .9, frm=d); s.stroke('Inflate/Deflate', ring(q * 1.25), q * .4, .5, frm=d)
    for a in (.3, 1.4, 2.5, 3.9, 5.1): s.stroke('Draw', [V(p) + (side * math.cos(a) + up * math.sin(a)) * q * 1.1, V(p) + (side * math.cos(a + .15) + up * math.sin(a + .15)) * q * 2.1], q * .18, .7, frm=d, minus=True, taper=(1, .3))
def ropes(s, P, rad, n=3, frm=(0, 0, 1)):
    """Strands wound round a rope: dark lines that turn about it as they run."""
    for k in range(n):
        q = [V(p) + V((0, 0, rad[i] * .7)) + V((V(P[min(i + 1, len(P) - 1)]) - V(P[max(0, i - 1)])).cross(V((0, 0, 1)))).normalized() * rad[i] * .75 * math.sin(i * 1.1 + k * 2.1) for i, p in enumerate(P)]
        s.stroke('Draw', q, max(.09, rad[0] * .20), .42, frm=frm, minus=True, taper=(1, .5))
def nerveling(s):
    LEG = [.52, 1.42, 2.5, 3.78, 4.86, 5.77]; items = [((0, 0, .9), (2.75, 2.35, 1.5)), ((1.5, 0, 1.25), (1.5, 1.45, 1.15)), ((-1.2, .75, 1.4), (1.45, 1.2, 1.0)), ((-1.1, -.95, 1.25), (1.35, 1.25, .95))]; legs = []
    for k, a in enumerate(LEG): P = [(t * math.cos(a + w), t * math.sin(a + w), z) for t, z, w in ((1.7, .7, 0), (2.9, .5, .05), (4.1, .34, -.05), (5.3, .2, .05), (6.5, .1, -.03), (7.4, .05, .04))]; legs.append(P); items += chain(P, (1.0, .66, .50, .36, .22, .09), .24) + [(P[q], w_) for q, w_ in ((2, .62), (3, .47), (4, .31))]
    for a in np.arange(8) / 8 * math.tau: items += chain([(1.0 * math.cos(a), 1.0 * math.sin(a), -.35), (.72 * math.cos(a), .72 * math.sin(a), -1.0), (.35 * math.cos(a), .35 * math.sin(a), -1.25)], (.26, .17, .06), .14)          # the hooks round his mouth
    o = s.balls('n', items); s.begin(o, 12.); smooth(s, .6)
    top = lambda x, y: 2.35 - .17 * x * x - .2 * y * y
    for q in ([(2.2, -1.2), (1.1, -.7), (0, -1.1), (-1.0, -.55), (-2.1, -.9)], [(2.1, 1.25), (1.2, .7), (.2, 1.15), (-.8, .6), (-2.0, 1.1)], [(.9, -.1), (.2, .35), (-.6, -.2), (-1.5, .25), (-2.3, 0)], [(1.2, -2.0), (.3, -1.75), (-.6, -2.0), (-1.5, -1.6)], [(1.1, 2.0), (.2, 1.8), (-.7, 1.9), (-1.6, 1.7)], [(.6, -.75), (.55, .2), (.75, .8)], [(-.35, -1.1), (-.2, -.5)], [(-1.2, .55), (-1.1, 1.2)]):          # the folds: his, in small
        q = [(x, y, top(x, y)) for x, y in q]; m = sum((V(p) for p in q), V()) / len(q); d = N3(m.x * .35, m.y * .5, 1); [s.stroke('Draw', q, w, .85, frm=d, minus=True) for w in (.40, .26, .17)]
    for x, y in ((1.2, -1.5), (1.1, 1.5), (-.3, -1.55), (-.2, 1.5), (-1.6, -1.2), (-1.6, 1.35), (-1.4, -.2), (-.2, .05), (.3, -1.0)): s.dab('Inflate/Deflate', (x, y, top(x, y)), .7, .55, N3(x * .35, y * .5, 1), n=5)
    for P in legs:          # each leg drawn tight where it leaves him, knuckled, its strands showing
        d = (V(P[-1]) - V(P[0])).normalized(); s.stroke('Draw', [V(P[0]) + V((0, 0, .7)) - d * .9, V(P[1]) + V((0, 0, .5)), V(P[2]) + V((0, 0, .4))], .26, .5, frm=(0, 0, 1)); ropes(s, P, (1., .66, .5, .36, .22, .1), 2)
    socket(s, (2.45, 0, 1.75), (.8, 0, .6), .78); smooth(s, .25); save(s, o, 'nerveling', 17, (0, 0, .6))
def knot(s):
    items = [((0, 0, .3), (3.9, 6.2, 1.5)), ((-.5, .2, 1.3), (2.7, 4.2, 1.8))]; R_ = []; hill = lambda x, y: 3.5 * math.exp(-(x / 3.9) ** 2 - (y / 5.6) ** 2)
    for k in range(17):          # ropes of it, lying over each other in loops like a nest of snakes: each wanders off, turns, goes under the next
        a = r.uniform(0, math.tau); f = r.uniform(.25, .95); x, y = 4.3 * f * math.cos(a), 6.8 * f * math.sin(a); h = a + r.choice((-1, 1)) * r.uniform(1.0, 2.0); turn = r.uniform(.28, .6) * r.choice((-1, 1)); w = r.uniform(.45, .95); P = []; n = int(r.integers(9, 15))
        for i in range(n):
            lift = w * (.55 + .5 * math.sin(i * 1.25 + k)); P.append((x, y, hill(x, y) + lift)); h += turn + .35 * math.sin(i * .9 + k); x += 1.15 * math.cos(h); y += 1.3 * math.sin(h)
            if (x / 5.2) ** 2 + (y / 8.0) ** 2 > 1: h += .9 * (1 if turn > 0 else -1); x *= .9; y *= .93
        R_.append((P, w)); items += chain(P, [w * (.3 + .8 * math.sin(math.pi * min(1, .12 + i / (n - 1) * .84))) for i in range(n)], .3)
    for k in range(9): a = k / 9 * math.tau + .3; P = [((3.6 + 2.0 * t) * math.cos(a + .25 * math.sin(3 * t + k)), (5.6 + 3.0 * t) * math.sin(a + .25 * math.sin(3 * t + k)), .55 * (1 - t) + .06) for t in np.linspace(0, 1, 5)]; items += chain(P, (.7, .55, .4, .24, .08), .24)          # roots feeling out over the floor
    o = s.balls('k', items); s.begin(o, 8.); smooth(s, .5)
    for P, w in R_:
        ropes(s, P, [w] * len(P), 2, N3(.2, 0, 1))
        for k in (1, -1): s.stroke('Draw', [V(P[i]) + (V(P[i + 1]) - V(P[i - 1])).cross(V((0, 0, 1))).normalized() * k * w * 1.1 - V((0, 0, w * .3)) for i in range(1, len(P) - 1)], .2, .7, frm=(0, 0, 1), minus=True)          # a dark line where it lies on the next
    for k in range(16): a, f = r.uniform(0, math.tau), r.uniform(.3, .8); s.dab('Inflate/Deflate', (4.8 * f * math.cos(a), 7.2 * f * math.sin(a), 2.6 - 1.9 * f), r.uniform(.5, .95), .5, N3(.6 * math.cos(a), .6 * math.sin(a), 1), n=5)
    q = (.9, 1.9); q = s.feel((*q, hill(*q) + .9), 1.0, (.3, 0, .95)); np.save(OUT + '/knot_eye.npy', np.array(q)); s.dab('Smooth', q, 2.2, 1., (.3, 0, .95), n=12); socket(s, q, (.3, 0, .95), 1.35); smooth(s, .25); save(s, o, 'knot', 19, (0, 0, 1))
def arm(s):
    L = 17.; P = [(x, .25 * math.sin(x * .5), 0) for x in np.linspace(0, L, 9)]; R_ = [1.45, 1.25, 1.1, .96, .82, .68, .54, .38, .12]; o = s.balls('a', chain(P, R_, .3)); s.begin(o, 9.); smooth(s, .5); ropes(s, P, R_, 3); ropes(s, [(x, y, z - .2) for x, y, z in P], R_, 2, (0, -1, .1)); ropes(s, [(x, y, z - .2) for x, y, z in P], R_, 2, (0, 1, .1))
    for i, x in enumerate(np.linspace(1.2, 14.6, 15)): w = float(np.interp(x, np.linspace(0, L, 9), R_)); s.dab('Inflate/Deflate', (x, .25 * math.sin(x * .5), w * .6), w * .8, .45, (0, 0, 1), n=4)
    for i, x in enumerate(np.linspace(5., 15.4, 9)): w = float(np.interp(x, np.linspace(0, L, 9), R_)); y = (.35, -.35)[i % 2] * w; s.pull([(x, y, -w * .7), (x - .35, y * 1.3, -w - .55), (x - .9, y * 1.4, -w - .8)], .34, (0, 1 if y > 0 else -1, -.3), taper=(1, .7, .25))          # hooks, turned back: what it has it keeps
    smooth(s, .2); save(s, o, 'arm', 20, (8.5, 0, 0))
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    dict(nerveling=nerveling, knot=knot, arm=arm)[WHAT](s)
go(main)
