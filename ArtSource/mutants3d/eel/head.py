"""The eel's head, third build (Yan on the second: "still looks goofy and doesn't match the sprite"). Every line is measured off his sprite (ArtSource/refs/eel/eel_native.png, facing left there): the crown, the lips, the underside, the eye, each horn. x = 42 + 1.05 * (112 - px), z = 1.05 * (63.5 - py): the gills stand at x 42, the nose at 127;
behind the gills his throat pouch; the back end at x 0 is the body's first ring (the 16-sided tube of GameCore/LiveEel.cs). What he is: a wedge of a snout, a huge dead eye high and far forward, a mouth split far behind the eye that never shuts, a thin long jaw that juts and turns up, long separate fangs in raw gums, cheeks of loose plates, crooked horns.
The skin is one closed piece; eyes, fangs and horns are pieces of their own that stand in it. /tmp/bl/bin/python head.py <out.npz>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); N = 28; Q = N // 4; LIP = set(); at = lambda T, x: float(np.interp(x, [q[0] for q in T], [q[1] for q in T]))
TOP = ((0, 32), (30, 32), (42, 31.5), (63, 31.5), (70, 30.8), (76, 29), (84, 27), (91, 24), (97, 21), (104, 18.6), (109, 17.5), (114, 16), (118, 14.6), (122, 13), (125, 10.4), (127, 7))
LIPU = ((61, -8), (70, -5), (76, -3.2), (82, -2.8), (90, -2.4), (97, -1.6), (103, .8), (109, 2.4), (117, 1.6), (124, 2.2), (127, 3))
WIDE = ((0, 32), (20, 33.4), (38, 32), (43, 33.2), (52, 34.4), (61, 33.4), (72, 30.5), (84, 26), (97, 20), (109, 15.4), (118, 11.6), (124, 7.6), (127, 4))
LOWL = ((61, -9), (68, -12), (76, -16), (90, -22.4), (102, -25.7), (110, -27.4), (114, -27.6), (117, -27.6)); UNDER = ((61, -31.2), (70, -31), (84, -34), (97, -38.4), (105, -39.6), (111, -37.8), (114, -34.6), (117, -30.4)); JAWW = ((61, 33.4), (68, 30.5), (76, 27), (90, 21), (102, 15.5), (110, 11), (114, 7.6), (117, 3.6))
BOT = ((0, -32), (8, -34.6), (18, -37), (28, -36.6), (36, -33.4), (40, -32.2), (43, -34.2), (50, -33), (61, -31.2)); MID = ((0, 0), (42, -3), (61, -8.5))
EYE = A(84, 0, 15.2); ER = 7.7; JO = A(61, -8.5)
def skin_(p, s):          # the loose plates of the cheek, the folds round the eye: how far the skin stands out here
    x, z = p[0], p[2]; d = 0.
    for cx, cz, rx, rz, h in ((62, 14, 9, 8, 2.6), (50, 3, 8, 10, 3.0), (52, 21, 7, 6, 1.6), (67, -1, 7, 5, 1.8), (107, 11, 5, 4, 1.8)): r = math.hypot((x - cx) / rx, (z - cz) / rz); d += h * max(0, 1 - r ** 3)
    r = math.hypot(x - EYE[0], z - EYE[2]); d += 2.4 * math.exp(-((r - 10.5) / 2.4) ** 2) + (1.5 if z > EYE[2] else 0) * math.exp(-((r - 10) / 3) ** 2) - 3.4 * max(0, 1 - (r / 8.2) ** 2); return d
def push(p): s = np.sign(p[1]); k = min(1, abs(p[1]) / 12); q = p.copy(); q[1] += s * k * skin_(p, s); return q
def slice_(x):
    out = []; t, b, m, w = at(TOP, x), at(BOT, x), at(MID, x), at(WIDE, x)
    for i in range(N):
        a = i / N * math.tau; c, s = math.cos(a), math.sin(a); k = math.cos(math.pi / 16) / math.cos((a % (math.pi / 8)) - math.pi / 16); f = min(1, x / 14); k = k * (1 - f) + f; z_ = m + (t - m if c > 0 else m - b) * c * k; y = w * math.copysign(abs(s) ** (1 - .1 * f), s) * k; out.append(put(push(A(x, y, z_)) if x > 38 else (x, y, z_), 'head'))
    return out
XS = (0, 5, 10, 16, 22, 28, 34, 38, 39.5, 43, 46.5, 50, 53.5, 57, 61); R = [slice_(x) for x in XS]
for i in range(N):          # the edge of the gill cover hangs over the neck
    w_ = max(0, math.sin((i / N * 2 % 1) * math.pi)) ** .6; R[9][i].co.x -= 5.0 * w_; R[9][i].co.y *= 1 + .035 * w_; R[8][i].co.y *= 1 - .035 * w_
for a, b in zip(R, R[1:]): loft(a, b)
XU = np.r_[np.arange(64, 125, 3.0), 125.5]; XD = np.r_[np.arange(64, 115, 3.4), 115.6]
def upper(x):
    t, l, w = at(TOP, x), at(LIPU, x), at(WIDE, x); S = [push(A(x, w * math.sin(a) ** .86, l + (t - l) * math.cos(a) ** .92 if a < 1.57 else l)) for a in np.arange(1, Q + 1) / Q * math.pi / 2]; roof = l + 6 * min(1, (127 - x) / 14); G = [A(x, w * .80, l + .4)]
    return [put((x, 0, t), 'head')] + [put(p, 'head') for p in S] + [put(G[0], 'head'), put((x, 0, roof), 'head'), put(G[0] * (1, -1, 1), 'head')] + [put(p * (1, -1, 1), 'head') for p in S[::-1]]
def lower(x):
    b, l, w = at(UNDER, x), at(LOWL, x), at(JAWW, x); S = [A(x, w * math.sin(a) ** .8, l + (b - l) * -math.cos(a) if a > 1.58 else l) for a in np.arange(Q, 2 * Q) / Q * math.pi / 2]; floor = l - 4.5 * min(1, (117 - x) / 12); G = A(x, w * .78, l - .2)
    return [put(G, 'jaw')] + [put(p, 'jaw') for p in S] + [put((x, 0, b), 'jaw')] + [put(p * (1, -1, 1), 'jaw') for p in S[::-1]] + [put(G * (1, -1, 1), 'jaw'), put((x, 0, floor), 'jaw')]
U = [upper(x) for x in XU]; D = [lower(x) for x in XD]; C = R[-1]; cU = [put((60, s * 27, -7.6), 'head') for s in (1, -1)]; cD = [put((60, s * 27, -10), 'head') for s in (1, -1)]; gape = put((52, 0, -9), 'head')
loft(C[:Q + 1] + [cU[0], gape, cU[1]] + C[3 * Q:], U[0]); loft([cD[0]] + C[Q:3 * Q + 1] + [cD[1], gape], D[0]); face(cU[0], C[Q], cD[0]); face(cU[0], cD[0], gape); face(cU[1], cD[1], C[3 * Q]); face(cU[1], gape, cD[1])
for L in (U, D): [loft(a, b) for a, b in zip(L, L[1:])]
nose = put((127.4, 0, 5), 'head'); chin = put((117.6, 0, -29.6), 'jaw'); [face(U[-1][i], U[-1][(i + 1) % len(U[-1])], nose) for i in range(len(U[-1]))]; [face(D[-1][i], D[-1][(i + 1) % len(D[-1])], chin) for i in range(len(D[-1]))]
INNER.update([gape] + cU + cD + [r[i] for r in U for i in (Q + 1, Q + 2, Q + 3)] + [r[i] for r in D for i in (0, -2, -1)]); LIP.update([r[i] for r in U for i in (Q, Q + 4)] + [r[i] for r in D for i in (1, len(D[0]) - 3)])
back = put((-3, 0, 0), 'head'); [face(R[0][i], R[0][(i + 1) % N], back) for i in range(N)]; JOINT['spine'] = [(0, 0, 0)] * 3
finish(sys.argv[1], 5000, lip=LIP, cap={back}, moves={v for v in PART if PART[v] == 'jaw'}, throat=(52, 0, -9))
# ---- pieces that stand in the skin: each a closed little body ----
z = dict(np.load(sys.argv[1])); n = len(z['v']); Vx, Fx, Tag, Up, Jaw = [z['v']], [z['f']], [np.zeros(n)], [np.zeros(n)], [z['moves']]
def piece(v, f, tag, up, jaw=False): m = sum(map(len, Vx)); v = np.array(v, float); f = np.array(f); c = v.mean(0); t = v[f]; vol = np.einsum('ij,ij->i', t[:, 0] - c, np.cross(t[:, 1] - c, t[:, 2] - c)).sum(); f = f if vol > 0 else f[:, ::-1]; Vx.append(v); Fx.append(f + m); Tag.append(np.full(len(v), tag)); Up.append(np.array(up, float)); Jaw.append(np.full(len(v), jaw))
def stalk(way, radii, sides, tag, jaw=False):
    """A thing that grows along `way`: rings of `sides` corners, a point at the end."""
    way = [A(*q) for q in way]; v, up = [], []; prev = A(0, 1, .2)
    for k, (c, r) in enumerate(zip(way[:-1], radii)): d = unit(way[k + 1] - way[max(0, k - 1)]); a = unit(prev - d * (prev @ d)); b = np.cross(d, a); prev = a; v += [c + (a * math.cos(q) + b * math.sin(q)) * r for q in np.arange(sides) / sides * math.tau]; up += [k / (len(way) - 1)] * sides
    m = len(v); v += [way[-1], way[0]]; up += [1, 0]; f = [q for k in range(len(way) - 2) for i in range(sides) for q in ((k * sides + i, k * sides + (i + 1) % sides, (k + 1) * sides + (i + 1) % sides), (k * sides + i, (k + 1) * sides + (i + 1) % sides, (k + 1) * sides + i))]; o = (len(way) - 2) * sides; f += [(o + i, o + (i + 1) % sides, m) for i in range(sides)] + [((i + 1) % sides, i, m + 1) for i in range(sides)]; piece(v, f, tag, up, jaw)
for s in (1, -1):          # the eye: a ball that fills its socket and stands out of it
    c = A(EYE[0], s * (at(WIDE, 84) * .86 - 4.2), EYE[2]); b_ = bmesh.new(); bmesh.ops.create_icosphere(b_, subdivisions=3, radius=ER); b_.verts.index_update(); piece([c + A(*q.co) for q in b_.verts], [[q.index for q in g.verts] for g in b_.faces], 1, np.zeros(len(b_.verts))); z['eye' + ('L' if s > 0 else 'R')] = c
rng = np.random.default_rng(5)
UPT = ((122.5, 11, 2.0), (117.5, 9, 1.7), (112, 15, 2.3), (105.5, 10, 1.8), (100, 15.5, 2.3), (93.5, 11, 2.0), (88, 6, 1.4), (84, 8, 1.6), (79.5, 6.5, 1.4), (75, 5.5, 1.3), (71, 4, 1.1)); DNT = ((114, 11, 1.9), (110, 7, 1.5), (105.5, 13, 2.1), (100.5, 9.5, 1.8), (96, 12, 2.0), (90.5, 6, 1.4), (86, 8.5, 1.6), (82, 6, 1.4), (78, 6.5, 1.4), (74, 4.5, 1.1))
for s in (1, -1):
    for x, l, r in UPT: x += rng.normal(0, .7); l *= .85 + .3 * rng.random(); w = at(WIDE, x) * .90; b = A(x, s * w, at(LIPU, x) + 1.6); r *= 1.25; stalk((b, b + A(.6, s * .5, -l * .45), b + A(-.9, s * .2, -l * .8), b + A(-2.6, -s * .3, -l - 1.2)), (r, r * .82, r * .46), 5, 2)
    for x, l, r in DNT: x += rng.normal(0, .7); l *= .85 + .3 * rng.random(); w = at(JAWW, x) * .86; b = A(x, s * w, at(LOWL, x) - 1.6); r *= 1.25; stalk((b, b + A(.8, s * .6, l * .45), b + A(.2, s * .5, l * .8), b + A(-1.4, s * .1, l + 1.2)), (r, r * .82, r * .46), 5, 2, True)
P_ = lambda px, py, y: A(42 + 1.05 * (112 - px), y, 1.05 * (63.5 - py))
def horn(pts, r, y0, y1): w = [P_(px, py, y0 + (y1 - y0) * k / (len(pts) - 1)) for k, (px, py) in enumerate(pts)]; stalk(w, [r * 1.35 * q for q in np.linspace(1, .46, len(w) - 1)], 6, 3)
for pts, r, y0, y1 in (([(107, 36), (109, 30), (113, 28), (115, 24)], 2.2, 8, 13), ([(94, 36), (98, 27), (103, 22), (107, 17), (114, 12)], 3.4, 6, 14), ([(97, 36), (101, 28), (106, 24), (110, 20)], 2.7, -9, -17), ([(82, 37), (83, 29), (86, 25), (89, 20)], 2.7, -6, -12), ([(80, 37), (82, 31), (86, 28)], 2.2, 9, 15), ([(88, 36), (89, 31), (91, 28)], 1.9, 1, 2),
                       ([(65, 41), (65, 33), (67, 28), (69, 23)], 2.2, 4, 6), ([(67, 41), (68, 34), (71, 30)], 1.8, -6, -9), ([(55, 46), (56, 39), (57, 33)], 1.9, 0, 1), ([(45, 52), (42, 46), (38, 41), (37, 31)], 1.9, 6, 9), ([(44, 53), (40, 47), (37, 43), (33, 36)], 1.8, -7, -12), ([(37, 54), (31, 48), (27, 45), (24, 38)], 1.8, 4, 10), ([(36, 56), (30, 53), (26, 53), (20, 47)], 1.7, -5, -12), ([(34, 57), (28, 55), (24, 58), (18, 59)], 1.7, 3, 12), ([(35, 58), (29, 58), (25, 61), (20, 64)], 1.6, -4, -13)): horn(pts, r, y0, y1)
for s in (1, -1):
    for px, py, l in ((119, 55, 1.), (121, 61, .8)): x = 42 + 1.05 * (112 - px); zz = 1.05 * (63.5 - py); y = at(WIDE, x) * .93; stalk((A(x, s * y, zz), A(x - 6 * l, s * (y + 3.5), zz + 2.5), A(x - 13 * l, s * (y + 5), zz + 3.5), A(x - 20 * l, s * (y + 4.5), zz + 8)), (2.0, 1.5, .9), 5, 3)          # feelers behind the gills
v = np.vstack(Vx); m = len(v); o = m - n; pad = lambda q, w: np.r_[q, np.full(o, w)]; z.update(v=v, f=np.vstack(Fx), tag=np.concatenate(Tag).astype(int), up=np.concatenate(Up), moves=np.concatenate(Jaw).astype(bool), part=np.r_[z['part'], np.where(np.concatenate(Jaw)[n:].astype(bool), 'jaw', 'head')], hinge=pad(z['hinge'], False), inner=pad(z['inner'], False), lip=pad(z['lip'], False), cap=pad(z['cap'], False))
z['head'] = [0, 0, 0, 0, JO[0], JO[1], 0]; z['k'] = 1.; np.savez(sys.argv[1], **z); print('ALL', len(z['f']), 'triangles', len(v), 'corners')
