"""The sculpt laid over the F body (gaunt.py), in any pose. The F body has the same corners in every pose, so what the brushes did to each one is kept in its own little frame
(outward, along, across) and put back on the posed body: the walk of clips.py moves the sculpted skin, and no tear or crease can swim.
python3.11 skinned.py base <base.npz>                                   -> the F body, refined, for over.py to sculpt on
python3.11 skinned.py stills|walk <sculpt.npz or -> <out dir> <sides>    -> pictures (- = the plain F body)"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gaunt import *
def refined(P, level=2):
    """body(P) with every face cut in 4, `level` times. -> corners, faces, (material, part, grain) a face, the piece each face belongs to"""
    m = body(P); me = bpy.data.meshes.new('b'); me.from_pydata(np.vstack(m.v).tolist(), [], m.f); a = me.attributes.new('src', 'INT', 'FACE'); a.data.foreach_set('value', np.arange(len(m.f)))
    o = bpy.data.objects.new('b', me); sc.collection.objects.link(o); d = o.modifiers.new('s', 'SUBSURF'); d.subdivision_type = 'SIMPLE'; d.levels = level; bpy.context.view_layer.update(); e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    v = np.empty(len(e.vertices) * 3); e.vertices.foreach_get('co', v); f = np.empty(len(e.loops), int); e.loops.foreach_get('vertex_index', f); src = np.empty(len(e.polygons), int); e.attributes['src'].data.foreach_get('value', src); bpy.data.objects.remove(o)
    A = np.array(m.a); return v.reshape(-1, 3), f.reshape(-1, 4), A[src], np.array([m.tags[int(p)] for p in A[src][:, 1]])
def frames(v, f):
    """At every corner: outward, along an edge that is the same edge in every pose, and across."""
    fn = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); n = np.zeros_like(v)
    for k in range(4): np.add.at(n, f[:, k], fn)
    n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9; nb = np.zeros(len(v), int); nb[f[:, 3]] = f[:, 2]; nb[f[:, 2]] = f[:, 1]; nb[f[:, 1]] = f[:, 0]; nb[f[:, 0]] = f[:, 1]
    t = v[nb] - v; t -= n * (t * n).sum(1, keepdims=True); t /= np.linalg.norm(t, axis=1, keepdims=True) + 1e-9; return np.stack([n, t, np.cross(n, t)], 1)
class Dressed:
    def __init__(s, path):
        s.v, s.f, s.a, s.tag = refined(POSE); s.d = None; s.flat = s.a.copy()
        if path != '-':
            z = np.load(path); assert np.allclose(z['base'], s.v, atol=1e-3), 'sculpted on another body: run over.py again'
            s.flat = s.a.copy(); s.d = np.einsum('nij,nj->ni', frames(s.v, s.f), z['v'] - s.v); c = z['col'][s.f[:, 0]]; s.a = s.a.copy()          # what the paint brush laid over the body's own colours
            for key, mt, tone in (((1, 0, 0), FLESH, -.4), ((1, 0, 1), None, -2.4), ((.214, .214, .214), None, 1.7), ((1, 1, 1), BONE, -.3), ((0, 0, 1), FLESH, 1.8)):
                on = (np.abs(c - np.array(key)) < .1).all(1)
                if mt is not None: s.flat[on, 0] = mt; s.flat[on, 2] = 0                      # the sharp step takes torn flesh and bone from the paint, not the fine cords
                if mt is None: on &= s.a[:, 0] == HIDE; s.a[on, 2] = tone
                else: s.a[on, 0] = mt; s.a[on, 2] = s.a[on, 2] * .5 + tone
    def pose(s, P):
        v, f, _, _ = refined(P); v = v if s.d is None else v + np.einsum('nij,ni->nj', frames(v, f), s.d); m = Mesh(); m.v, m.n, m.f, m.a, m.count = [v], [frames(v, f)[:, 0]], f.tolist(), s.a, len(v); return m
ROOTS = {t: POSE[k][0] for t, k in (('armR', 'armR'), ('armL', 'armL'), ('legR', 'legR'), ('legL', 'legL'))}
class Sharp:
    """Pictures through sharp.py."""
    def __init__(s, D, sprite): import sharp; s.k, s.D, s.pal = sharp, D, sharp.palette(sprite); s.T = sharp.table(s.pal); s.tag = np.array(['ribs' if t.startswith('ribs') else t for t in D.tag]); s.lv = {}
    def __call__(s, P, rest, d, w, h, pv):
        yaw = DIRS[d][1]
        if d not in s.lv: v, f, _, _ = refined(rest); s.lv[d] = s.k.bake(s.k.outward(v, f, s.D.flat[:, 1]), f, s.D.flat, yaw)
        m = s.D.pose(P); return s.k.draw(m.v[0], s.D.f, s.D.flat[:, 0].astype(int), s.lv[d], s.tag, s.D.flat[:, 1], s.k.far_tags(ROOTS, yaw), yaw, w, h, pv, s.T, s.pal, soft=(('ribs', 'trunk'), ('rags', 'trunk'), ('head', 'jaw'), ('pelvis', 'trunk'), ('pelvis', 'legR'), ('pelvis', 'legL'), ('spikes', 'trunk'), ('neck', 'trunk')))
if __name__ == '__main__':
    if sys.argv[1] == 'base': v, f, a, t = refined(POSE); np.savez(sys.argv[2], v=v, f=f, tag=np.array([f'ribs{int(p)}' if k == 'ribs' else k for k, p in zip(t, a[:, 1])])); print('corners', len(v)); sys.exit()
    from clips import walk, BACK, W, H, PIVOT, N
    kind, src, out = sys.argv[1:4]; os.makedirs(out, exist_ok=True); D = Dressed(src); sharp_ = Sharp(D, TODAY) if os.environ.get('SHARP') else None
    for d in [int(x) for x in sys.argv[4:]]:
        rest = BACK if d in (5, 6, 7) else POSE
        if kind == 'stills' and sharp_: sharp_(rest, rest, d, 130, 166, 38).save(f'{out}/low_{d}.png'); continue
        if kind == 'stills': view(D.pose(BACK if d in (5, 6, 7) else POSE), DIRS[d][1], 28, 130, 166, 38).save(f'{out}/low_{d}.png'); continue
        strip = Image.new('RGBA', (W * N, H))
        for i in range(N):
            P = walk(i, d in (5, 6, 7)); im = sharp_(P, rest, d, W, H, PIVOT) if sharp_ else view(D.pose(P), DIRS[d][1], 28, W, H, PIVOT); b = im.getbbox(); strip.paste(im, (i * W, 0))
            if b[0] < 1 or b[1] < 1 or b[2] > W - 1 or b[3] > H - 1: print('CLIPPED', d, i, b)
        strip.save(f'{out}/walk_{d}.png')
