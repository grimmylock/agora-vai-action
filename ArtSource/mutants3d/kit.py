"""Shared tools for the mutants in 3D: anatomy built from joints, the Gaunt's pixel pass (gaunt3d/gaunt.py), sculpting laid over, a walk, pictures.
A creature is mutants3d/<name>/model.py with: SPRITE, RAMPS (7 materials, dark to light), CANVAS (w, h, pivot), POSE, body(P) -> Mesh, LIMBS (for the brushes), WALK.
python3.11 kit.py base <name> <out.npz>                 the body cut fine, for sculpt.py
python3.11 kit.py stills|walk <name> <sculpt.npz or -> <out dir> [sides]"""
import sys, os, math, importlib.util, time
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE + '/../gaunt3d')
import gaunt as G
from gaunt import *
import sharp as K
HERE = os.path.dirname(os.path.abspath(__file__)); SPR = HERE + '/../../Assets/Resources/Sprites/Mutants/'
P2 = math.pi / 2
def ramps(*r): G.RAMP[:] = np.array([[hx(c) for c in x.split()] for x in r], float)          # HIDE BONE FLESH DARK EYE GORE HORN
ELEV = 14                                                    # the drawings are seen from eye level; at 28 degrees we looked down on skulls and the feet stood on four lines
def blot(p, size):
    """Soft blotches in space, about -1..1, `size` px across and half that."""
    out = np.zeros(len(p))
    for k, w in ((size, .65), (size * .55, .45)):
        q = p / k + 50; i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f)
        for c in np.ndindex(2, 2, 2): j = i + c; h = np.sin(j @ (127.1, 311.7, 74.7)) * 43758.5453; out += w * ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, f, 1 - f), axis=1)
    return out * 1.6
def lerp(a, b, t): return V(*a) + (V(*b) - V(*a)) * t
def ns(seed, amp=1.0, f=3):
    """Blotches along and round a shape."""
    return lambda q, a: amp * (math.sin(q * 7 * f + seed) * math.sin(a * 3 + seed * 1.7 + q * 5) + .6 * math.sin(q * 13 * f - a * 5 + seed * 2.3))
def skin(mat=0, seed=1, amp=.8, f=3, tone=0, belly=0, back=0):
    """A hide with blotches; belly / back shift the tone of the under and upper side."""
    n = ns(seed, amp, f); return lambda q, a: (mat, tone + n(q, a) + (belly if math.sin(a) < -.45 else back if math.sin(a) > .6 else 0))
def loft(m, rows, mat, smooth=5, seg=20, up=(0, 0, 1), grain=.7, new=True): r = np.array(rows, float); tube(m, r[:, :3], r[:, 3:5], mat, up=up, smooth=smooth, seg=seg, grain=grain, new=new)      # rows: x y z halfwidth halfheight
def leg(m, J, R, mat, smooth=4, seg=10, grain=1.2):
    """One limb in one skin. J: 4 joints; R: thickness at root, muscle, knee, calf, ankle, shank, foot."""
    a, b, c, d = J; pts = [a, lerp(a, b, .4), b, lerp(b, c, .38), c, lerp(c, d, .5), d]; d_ = V(*d) - V(*a); up = (0, 1, 0) if abs(d_[1]) < .6 * np.linalg.norm(d_) else (1, 0, 0); tube(m, pts, np.array(R, float), mat, up=up, smooth=smooth, seg=seg, grain=grain)      # measured from sideways, not from up: a leg swinging past the vertical must not spin in its skin
def paw(m, p, r, side=0, n=3, L=3.0, claw=2.0, mat=0, clawmat=1, fan=.45, yaw=0, tone=0):
    p = V(*p)
    for i in range(n):
        t = i - (n - 1) / 2; f = turn(yaw + side * .15) @ unit(V(1, t * fan, 0)); a = p + V(0, t * r * .75, 0); a[2] = r * .8; b = a + f * L; b[2] = r * .55; tube(m, [a, (a + b) / 2 + V(0, 0, r * .25), b], (r * .8, r * .75, r * .55), (mat, tone), seg=6, new=i == 0)
        if claw: e = b + f * claw; e[2] = .15; tube(m, [b, (b + e) / 2 + V(0, 0, r * .15), e], (r * .5, r * .38, .12), (clawmat, .5), seg=5, new=False)
def spike(m, p, d, L, r, mat, bend=(0, 0, 0), seg=6, new=True): p, d = V(*p), unit(V(*d)); tube(m, [p, p + d * L * .5 + V(*bend) * .3, p + d * L + V(*bend)], (r, r * .7, .12), mat, seg=seg, smooth=2, new=new, grain=.4)
def row(m, a, b, n, L, r, d, mat=1, jit=.25, seed=0):
    """A row of teeth from a to b, pointing d."""
    g = np.random.default_rng(seed)
    for i in range(n): spike(m, lerp(a, b, (i + .5) / n), d, L * (1 + g.uniform(-jit, jit)), r, (mat, .4), new=i == 0, seg=5)
def legs(m, P, R, mat, paws, balls):
    """Four legs from P['FR' 'FL' 'HR' 'HL']. R, paws, balls: one entry for the front pair, one for the hind pair: thickness (7), paw (radius, toes, toe length, claw), shoulder or haunch (3 radii)."""
    for k, s in (('FR', -1), ('FL', 1), ('HR', -1), ('HL', 1)):
        i = k[0] != 'F'; m.tag = k; J = P[k]; ball(m, V(*J[0]) - V(0, s * balls[i][1] * .25, 0), balls[i], mat); leg(m, J, R[i], mat); r, n, L, c = paws[i]; paw(m, J[3], r, s, n, L, c)
def eyes(m, p, r, socket=1.5):
    """An eye each side of p = (x, y, z), sunk in a dark socket."""
    for s in (-1, 1):
        if socket: ball(m, (p[0], s * p[1], p[2]), (r * socket, r * .7, r * socket), (3, 0), seg=8)
        ball(m, (p[0] + r * .2, s * (p[1] + r * .35), p[2]), r, (4, 0), seg=8)
def reach(J, root, foot, tilt=0.0):
    """The limb J moved to a new root and foot, bones keeping their length; bends the way it bends at rest. tilt turns the last bone about the sideways axis."""
    J = [V(*q) for q in J]; l = [np.linalg.norm(b - a) for a, b in zip(J, J[1:])]; last = turn(0, tilt) @ unit(J[3] - J[2]); root, foot = V(*root), V(*foot); c = foot - last * l[2]; d = c - root; D = np.linalg.norm(d); M = min(max(D, abs(l[0] - l[1]) + .2), l[0] + l[1] - .1); d /= D + 1e-9; c = root + d * M
    x = (l[0] ** 2 - l[1] ** 2 + M * M) / (2 * M); r = unit(J[2] - J[0]); p = J[1] - J[0]; p = p - r * (p @ r); p = p - d * (p @ d); return [root, root + d * x + unit(p) * math.sqrt(max(0, l[0] ** 2 - x * x)), c, c + last * l[2]], max(0, D - M)
def gait(C, i, N):
    """Frame i of a rough walk. C.WALK: legs {name: when it steps 0..1}, step (px carried while down), lift, bob, sway; every other point rides the body."""
    W = C.WALK; q = i / N; s = lambda f=0, k=1: math.sin(math.tau * (q * k + f)); P = dict(C.POSE); up = V(0, W.get('sway', 0) * s(.1), W.get('bob', 1) * s(.15, 2) - W.get('bob', 1) * .6); pitch = W.get('pitch', .02) * s(.3, 2); mid = V(*C.POSE.get('mid', (0, 0, 0)))
    ride = lambda p: mid + turn(0, pitch) @ (V(*p[:3]) - mid) + up
    for k, v in C.POSE.items():
        if k in W['legs'] or k in W.get('still', ()) or k == 'mid' or not isinstance(v, (list, tuple)) or not hasattr(v[0], '__len__'): continue
        P[k] = [tuple(ride(r)) + tuple(r[3:]) for r in v]
    head = V(0, 0, W.get('nod', .6) * s(-.05, 2)); 
    if 'head' in C.POSE: P['head'] = [tuple(ride(r) + head) + tuple(r[3:]) for r in C.POSE['head']]
    miss = 0
    for k, ph in W['legs'].items():
        J = C.POSE[k]; ph = (q + ph) % 1; duty = W.get('duty', .5); st = W['step'] * W.get('scale', {}).get(k, 1); foot = V(*J[3])
        if ph < duty: x = st / 2 - st * ph / duty; z = 0; tilt = W.get('roll', .5) * (-x / st)
        else: u = (ph - duty) / (1 - duty); x = -st / 2 + st * u * u * (3 - 2 * u); z = W['lift'] * math.sin(math.pi * u); tilt = W.get('roll', .5) * (.5 + .9 * math.sin(math.pi * u) - u)
        P[k], e = reach(J, ride(J[0]), foot + V(x, 0, z), tilt)
        if e > .2 and ph < duty: P[k], e = min((reach(J, ride(J[0]), foot + V(x, 0, z), t) for t in np.linspace(tilt - 1.3, tilt + 1.3, 27)), key=lambda r: r[1])      # out of reach: the ankle gives, the foot stays on its mark
        if e > .2 and ph < duty: r = ride(J[0]); to = foot + V(x, 0, z); k2 = min(1, (e + .3) / np.linalg.norm(to - r), 4 / np.linalg.norm(to - r)); P[k], e = min((reach(J, r + (to - r) * k2, to, t) for t in np.linspace(tilt - 1.3, tilt + 1.3, 27)), key=lambda r: r[1])      # and the shoulder slides after it, 4 px at most
        miss = max(miss, e if ph < duty else 0)
    for k, (ph, amp) in W.get('swing', {}).items(): d = amp * s(ph); J = C.POSE[k]; P[k] = [tuple(ride(J[0]))] + [tuple(ride(p) + V(d * f, 0, abs(d) * f * .15)) for p, f in zip(J[1:], (.45, .85, 1.0))]      # arms that hang and swing
    P['q'] = q; return P, miss
def load(name): sp = importlib.util.spec_from_file_location(name, f'{HERE}/{name}/model.py'); C = importlib.util.module_from_spec(sp); C.__dict__.update({k: v for k, v in globals().items() if not k.startswith('__')}); sp.loader.exec_module(C); ramps(*C.RAMPS) if hasattr(C, 'RAMPS') else None; k = getattr(C, 'SCALE', 1.0); G.FAR[:] = [28 * k, 30 * k]; G.LINE[0] = getattr(C, 'LINES', 1.0); G.MATS['ao'].node_tree.nodes['Ambient Occlusion'].inputs['Distance'].default_value = 14 * k; return C
def refined(C, P, level=1):
    """body(P) with every face cut in four `level` times. -> corners, faces, (material, part, grain) a face, the piece each face belongs to"""
    G.rng = np.random.default_rng(3); m = Mesh(); C.body(m, P); me = bpy.data.meshes.new('b'); me.from_pydata(np.vstack(m.v).tolist(), [], m.f); a = me.attributes.new('src', 'INT', 'FACE'); a.data.foreach_set('value', np.arange(len(m.f)))
    o = bpy.data.objects.new('b', me); sc.collection.objects.link(o); d = o.modifiers.new('s', 'SUBSURF'); d.subdivision_type = 'SIMPLE'; d.levels = level; bpy.context.view_layer.update(); e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    v = np.empty(len(e.vertices) * 3); e.vertices.foreach_get('co', v); f = np.empty(len(e.loops), int); e.loops.foreach_get('vertex_index', f); src = np.empty(len(e.polygons), int); e.attributes['src'].data.foreach_get('value', src); bpy.data.objects.remove(o)
    A = np.array(m.a); return v.reshape(-1, 3), f.reshape(-1, 4), A[src], np.array([m.tags[int(p)] for p in A[src][:, 1]])
def frames(v, f):
    """At every corner: outward, along an edge that is the same edge in every pose, and across."""
    fn = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); n = np.zeros_like(v)
    for k in range(4): np.add.at(n, f[:, k], fn)
    n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9; nb = np.zeros(len(v), int)
    for k in (3, 2, 1, 0): nb[f[:, k]] = f[:, k - 1] if k else f[:, 1]
    t = v[nb] - v; t -= n * (t * n).sum(1, keepdims=True); t /= np.linalg.norm(t, axis=1, keepdims=True) + 1e-9; return np.stack([n, t, np.cross(n, t)], 1)
def sprite(C): p = SPR + C.SPRITE; return p if os.path.exists(p) else f'{HERE}/{C.SPRITE}'
class Dressed:
    """The body of C, wearing what the brushes did to it (sculpt.py), in any pose."""
    def __init__(s, C, path):
        s.C = C; s.v, s.f, s.a, s.tag = refined(C, C.POSE); s.d = None; s.flat = s.a.copy(); s.lv = {}; s.pal = K.palette(sprite(C)); s.T = K.table(s.pal); s.rest = K.outward(s.v, s.f, s.a[:, 1])
        for m, row in getattr(C, 'PICK', {}).items(): s.T[m] = [((s.pal - np.array(hx(c))) ** 2).sum(1).argmin() for c in row.split()]                 # a material's five levels named outright, still colours of the sprite
        if hasattr(C, 'INK'): s.inks()
        if path != '-':
            z = np.load(path); assert z['base'].shape == s.v.shape and np.allclose(z['base'], s.v, atol=1e-2), 'sculpted on another body: run sculpt.py again'
            s.d = np.einsum('nij,nj->ni', frames(s.v, s.f), z['v'] - s.v); c = z['col'][s.f[:, 0]]; s.a = s.a.copy()
            for key, mt, tone in (((1, 0, 0), FLESH, .3), ((1, 0, 1), None, -1.9), ((.214, .214, .214), None, 1.5), ((1, 1, 1), BONE, -.3), ((0, 0, 1), DARK, 0)):
                on = (np.abs(c - np.array(key)) < .1).all(1)
                if mt is not None: s.flat[on, 0] = mt; s.flat[on, 2] = 0
                if mt is None: on &= s.a[:, 0] == HIDE; s.a[on, 2] = s.a[on, 2] * .4 + tone
                else: s.a[on, 0] = mt; s.a[on, 2] = s.a[on, 2] * .5 + tone
    def pose(s, P):
        v, f, _, _ = refined(s.C, P); v = v if s.d is None else v + np.einsum('nij,ni->nj', frames(v, f), s.d); m = Mesh(); m.v, m.n, m.f, m.a, m.count = [v], [frames(v, f)[:, 0]], f.tolist(), s.a, len(v); return m
    def inks(s):
        """The drawing's own colours, and how much of it each one covers. INK: {material: 'hex:weight ...' dark to light}."""
        ink = {m: [(hx(c.split(':')[0]), float(c.split(':')[1])) for c in r.split()] for m, r in s.C.INK.items()}; pal = [(3, 3, 4)]; s.T = np.zeros((7, 8), int); s.share = {}
        for m, r in ink.items():
            for c, _ in r: pal.append(tuple(c)) if tuple(c) not in pal else None
            s.T[m] = [pal.index(tuple(r[min(k, len(r) - 1)][0])) for k in range(8)]; w = np.array([q for _, q in r]); s.share[m] = np.cumsum(w / w.sum())[:-1]
        s.pal = np.array(pal, float); assert len(pal) <= 17, 'more than 16 colours and black'
        c = s.v[s.f].mean(1); n = s.rest / (np.linalg.norm(s.rest, axis=1, keepdims=True) + 1e-9); s.mid = c; s.nrm = n; from mathutils.bvhtree import BVHTree; bvh = BVHTree.FromPolygons(s.v.tolist(), s.f.tolist()); g = np.random.default_rng(4); R = g.normal(size=(14, 3)); R /= np.linalg.norm(R, axis=1, keepdims=True); far = getattr(s.C, 'DEEP', 11.0); ao = np.empty(len(c))
        for i in range(0, len(c), 4):                         # a face was cut in four: one answer for the four
            hit = 0
            for r in R: d = r if r @ n[i] > 0 else -r; h = bvh.ray_cast(c[i] + n[i] * .35, d, far)[3]; hit += 0 if h is None else 1 - h / far
            ao[i:i + 4] = 1 - hit / len(R)
        s.ao = ao; s.area = np.linalg.norm(s.rest, axis=1)
    def light(s, yaw):
        """Tone of every face, decided once on the resting body: light from above, dark where the body closes on itself, blotched hide; then the drawing's shares of dark and light laid over it."""
        a = math.radians(yaw); n = s.nrm @ np.array([[math.cos(a), -math.sin(a), 0], [math.sin(a), math.cos(a), 0], [0, 0, 1]]).T; C = s.C; gr = getattr(C, 'GRAIN', (3.4, .5)); v = .62 * (n @ unit(V(-.45, -.35, .82))) + 1.0 * s.ao + np.array([getattr(C, 'GRAINS', {}).get(k, gr[1]) for k in range(7)])[s.flat[:, 0].astype(int)] * blot(s.mid, gr[0]) + .17 * s.flat[:, 2]; lv = np.zeros(len(v), int); see = s.area * np.maximum(0, -n[:, 1] * .97 + n[:, 2] * .25) * s.ao ** 2 + 1e-9; mt = s.flat[:, 0].astype(int)
        for m, sh in s.share.items():
            on = np.flatnonzero(mt == m)
            if len(on) and len(sh): o = on[v[on].argsort()]; q = np.cumsum(see[o]); lv[o] = np.searchsorted(sh, q / q[-1])
        return lv
    def sharp(s, m, d, w, h, pv):
        """The Gaunt's sharp pixel step (gaunt3d/sharp.py): light decided once at rest, whole patches, dark lines where pieces cross, far limbs a step down."""
        yaw, C, k = DIRS[d][1], s.C, getattr(s.C, 'SCALE', 1.0); t = getattr(C, 'TURN', 0); yaw += {0: -t, 1: -t / 3, 3: t / 3, 4: t}.get(d, 0)      # TURN: drawn from the front, so its side view is turned toward us as in the drawing
        if hasattr(C, 'INK'):
            if d not in s.lv: s.lv[d] = s.light(yaw)
            return K.draw(m.v[0] * getattr(C, 'SIZE', 1.0), s.f, s.flat[:, 0].astype(int), s.lv[d], s.tag, s.flat[:, 1], K.far_tags({t: C.POSE[j][0] for j, t, _, _ in C.LIMBS if j not in getattr(C, 'NEVER_FAR', ())}, yaw, k), yaw, w, h, pv, s.T, s.pal, line=getattr(C, 'LINES', 1.0), soft=getattr(C, 'SOFT', ()), elev=ELEV, tiny=1, farstep=getattr(C, 'FARSTEP', 1), ink=True)
        if d not in s.lv: s.lv[d] = K.bake(s.rest, s.f, s.flat, yaw)
        z = getattr(C, 'SIZE', 1.0); return K.draw(m.v[0] * z, s.f, s.flat[:, 0].astype(int), s.lv[d], s.tag, s.flat[:, 1], K.far_tags({t: C.POSE[j][0] for j, t, _, _ in C.LIMBS if j not in getattr(C, 'NEVER_FAR', ())}, yaw, k), yaw, w, h, pv, s.T, s.pal, line=getattr(C, 'LINES', 1.0) * z, soft=getattr(C, 'SOFT', ()))
if __name__ == '__main__':
    kind, name = sys.argv[1:3]; C = load(name); W, H, PV = C.CANVAS
    if kind == 'size':                                          # how much to shrink so the side view is as big as today's
        a = Image.open(sprite(C)).convert('RGBA').getbbox(); b = Dressed(C, '-').sharp(refined and Dressed(C, '-').pose(C.POSE), 0, W, H, PV).getbbox(); print('SIZE', name, 'today', a[2] - a[0], a[3] - a[1], 'now', b[2] - b[0], b[3] - b[1], 'x %.2f' % ((((a[2] - a[0]) * (a[3] - a[1])) / ((b[2] - b[0]) * (b[3] - b[1]))) ** .5 * getattr(C, 'SIZE', 1))); sys.exit()
    if kind == 'base':
        v, f, a, t = refined(C, C.POSE); L = C.LIMBS; np.savez(sys.argv[3], v=v, f=f, tag=t, limbs=np.array([(k, tg, sd, *np.ravel(C.POSE[k])[:12], *th) for k, tg, sd, th in L], dtype=object), strokes=np.array(getattr(C, 'STROKES', []), dtype=object), raw=getattr(C, 'TORN', True)); print('corners', len(v)); sys.exit()
    src, out = sys.argv[3:5]; os.makedirs(out, exist_ok=True); D = Dressed(C, src); dirs = [int(x) for x in sys.argv[5:]] or (0, 1, 2, 5, 6); N = C.WALK.get('frames', 6) if C.WALK else 0
    if kind == 'stills':
        m = D.pose(C.POSE); z = m.v[0]; feet = [k for k in (C.WALK or {}).get('legs', {})]
        low = {k: z[np.hypot(z[:, 0] - C.POSE[k][3][0], z[:, 1] - C.POSE[k][3][1]) < 5 * getattr(C, 'SCALE', 1) + 2][:, 2].min().round(1) for k in feet}; print(name, 'lowest points', low, 'overall %.1f' % z[:, 2].min()); assert all(abs(x) < 1 for x in low.values()), 'a foot is off the ground'
        for d in dirs: D.sharp(m, d, W, H, PV).save(f'{out}/low_{d}.png')
    else:
        ps = [gait(C, i, N) for i in range(N)]; print(name, 'planted feet miss their mark by at most %.1f px' % max(e for _, e in ps), 'px a cycle %.1f' % (C.WALK['step'] / C.WALK.get('duty', .5) * getattr(C, 'SIZE', 1))); ms = [D.pose(p) for p, _ in ps]
        for d in dirs:
            strip = Image.new('RGBA', (W * N, H)); [strip.paste(D.sharp(m, d, W, H, PV), (i * W, 0)) for i, m in enumerate(ms)]; strip.save(f'{out}/walk_{d}.png')
