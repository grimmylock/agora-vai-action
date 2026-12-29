"""The sculpt (sculpt.py's .blend) as game pixels: 8 sides through the low camera, with gaunt.py's palette and pixel rules. Skill: pixel-art-style.
python3.11 ArtSource/gaunt3d/pixels.py <in.blend> <out dir> [sides]"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gaunt import *
KEY = [((0, 0, 0), HIDE, -.1), ((1, 1, 1), BONE, -.2), ((1, 0, 0), FLESH, -1.2), ((0, 1, 0), HORN, 0), ((0, 0, 1), GORE, -.4), ((1, 1, 0), DARK, 0), ((0, 1, 1), EYE, 0), ((1, 0, 1), HIDE, -3.6), ((.214, .214, .214), HIDE, 3.2)]      # paint -> material, how much lighter or darker (the brush stores mid grey .5 as linear .214)
def load(path):
    """Every sculpted part in one mesh, with its painted material a face, in art px."""
    with bpy.data.libraries.load(path) as (a, b): b.objects = a.objects
    m = Mesh(); obs = [o for o in b.objects if o]; [sc.collection.objects.link(o) for o in obs]; bpy.context.view_layer.update()
    for part, o in enumerate(o for o in obs if o.type == 'MESH'):
        me = o.data; n = len(me.vertices); v = np.empty(n * 3); me.vertices.foreach_get('co', v); nr = np.empty(n * 3); me.vertices.foreach_get('normal', nr); M = np.array(o.matrix_world); v = np.c_[v.reshape(-1, 3), np.ones(n)] @ M.T; nr = nr.reshape(-1, 3) @ np.linalg.inv(M[:3, :3]); nr /= np.linalg.norm(nr, axis=1, keepdims=True) + 1e-9
        c = np.empty(n * 4, np.float32); me.color_attributes['Col'].data.foreach_get('color', c); key = ((c.reshape(-1, 4)[:, None, :3] - np.array([k[0] for k in KEY])) ** 2).sum(-1).argmin(1); mat = np.array([k[1] for k in KEY])[key]; tone = np.array([k[2] for k in KEY])[key]
        w = v[:, :3]; g = .55 * np.sin(w[:, 2] * 7 + 3 * np.sin(w[:, 0] * 2.3)) * np.sin(w[:, 0] * 9 + w[:, 1] * 8) + .35 * np.sin(w[:, 0] * 17 + w[:, 1] * 13 + w[:, 2] * 15)      # blotches in the hide, fixed to the clay
        for p in me.polygons: ix = p.vertices[:]; m.f.append(tuple(i + m.count for i in ix)); m.a.append((mat[ix[0]], part + 1, float(g[ix[0]] + tone[ix[0]])))
        m.v.append(w * 10); m.n.append(nr); m.count += n
    for o in obs: bpy.data.objects.remove(o)
    return m
if __name__ == '__main__':
    m = load(sys.argv[1]); os.makedirs(sys.argv[2], exist_ok=True); z = np.vstack(m.v)[:, 2].min(); print('lowest point %.1f px' % z)
    for d in [int(x) for x in sys.argv[3:]] or range(8): view(m, DIRS[d][1], 28, 130, 166, 38).save(f'{sys.argv[2]}/low_{d}.png')
