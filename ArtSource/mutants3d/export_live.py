"""The little Gaunt as a model the game poses itself (Assets/Scripts/GameCore/LiveGaunt.cs): the same body, skin and attack poses as his pictures.
python3 export_live.py <painted.npz, made with FLAT=1>      writes Assets/Resources/Models/live_gaunt_mesh.bytes and live_gaunt_atlas.bytes
Mesh: corners, which bone each follows and whether it sits on the ring round a joint; triangles with their place on the skin; edges with the two triangles that share them (the outline is drawn softly along them) and a shade;
the five limbs' joints; the head's hinge; then both attacks, cell by cell. Atlas: the skin, and below it the shades of the outline, each fading out from left to right."""
import sys, os, struct
import numpy as np
from PIL import Image
from render import lin, srgb
import gaunt_walk
from dog_walk import attack
LIMB = ('FR', 'FL', 'HR', 'HL', 'X'); PART = {'neck': 1, 'head': 2, 'jaw': 3}; OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Resources/Models/'); SHADES = 24; HIGH = 304
def number(p):
    if p in PART: return PART[p]
    return 4 + LIMB.index(p[:-1]) * 4 + int(p[-1]) if p[:-1] in LIMB else 0
if __name__ == '__main__':
    g = gaunt_walk.Gaunt(sys.argv[1]); z = g.z; f, uv, tex = g.f, z['uv'], z['tex']; N = len(tex); b = bytearray(); put = lambda fmt, *a: b.extend(struct.pack('<' + fmt, *a))
    at = lambda q: tex[np.clip((q[..., 1] * N).astype(int), 0, N - 1), np.clip((q[..., 0] * N).astype(int), 0, N - 1)]; mid = uv.mean(1, keepdims=True); skin = lin(at(uv * .7 + mid * .3)); own = {}
    for t, tri in enumerate(f):
        for i in range(3): own.setdefault(tuple(sorted((int(tri[i]), int(tri[(i + 1) % 3])))), []).append((t, i))
    edges = [(e, ts) for e, ts in own.items() if len(ts) == 2]; print(len(own) - len(edges), 'open edges'); col = np.array([np.mean([(skin[t, i] + skin[t, (i + 1) % 3]) / 2 for t, i in ts], 0) for _, ts in edges]) * .6
    rng = np.random.RandomState(3); K = col[rng.choice(len(col), SHADES, False)]
    for _ in range(30): near = ((col[:, None] ** .5 - K[None] ** .5) ** 2).sum(-1).argmin(1); K = np.array([col[near == k].mean(0) if (near == k).any() else K[k] for k in range(SHADES)])
    put('iii', len(g.v), len(f), len(edges))
    for v, p, h in zip(g.v, g.part, g.hinge): put('fffBB', *v, number(str(p)), int(h))
    for tri, q in zip(f, uv): put('HHH', *map(int, tri)); put('6f', *(c for i in range(3) for c in (q[i, 0], 1 - q[i, 1] * N / HIGH)))
    for (e, ts), k in zip(edges, near): put('HHHHB', *e, ts[0][0], ts[1][0], int(k))
    for k in LIMB: put('12f', *g.J[k].ravel())
    put('3f', *z['head'][:3])
    for clip in ('stab', 'swipe'):
        n = gaunt_walk.ATTACKS[clip][0]; put('i', n)
        for i in range(n): a = attack(clip, i, gaunt_walk.ATTACKS); put('17f', *(float(a.get(k, 0)) for k in ('fwd', 'low', 'hx', 'hz', 'jaw')), *(float(x) for k in ('FR', 'FL', 'X') for x in a.get(k, (0, 0, 0, 0))))
    A = np.zeros((HIGH, N, 4)); A[:N, :, :3] = tex; A[:N, :, 3] = 255
    for k in range(SHADES): y, x = N + 8 + k // 8 * 12, k % 8 * 32; A[y:y + 12, x:x + 32, :3] = srgb(K[k]); A[y:y + 12, x:x + 32, 3] = 255 * np.clip(1 - (np.arange(32) - 5) / 21, 0, 1)
    A[N:N + 8, :, :3] = tex[-1]; open(OUT + 'live_gaunt_mesh.bytes', 'wb').write(b); Image.fromarray(A.round().astype(np.uint8), 'RGBA').save(OUT + 'live_gaunt_atlas.bytes', 'PNG'); print(len(b), 'bytes,', len(g.v), 'corners,', len(f), 'triangles,', len(edges), 'edges')
