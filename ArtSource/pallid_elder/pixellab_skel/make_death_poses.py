"""Pallid Elder DEATH as 8 skeletons for animate_with_skeleton_v3 (2026-12-04). Beats: hit (head snaps back) -> hind legs buckle, rump drops -> front stilts splay -> chest slams down, neck whips forward, head hits
the ground -> a heap: long legs folded with the knees up above the back, neck flat along the ground, tail limp. Planted/sliding feet with 2-bone IK (the knee on its rest side). Writes death_keypoints.json, death_skeletons.png."""
import json, math, os
from PIL import Image, ImageDraw
import make_skeleton_walk as W
import make_attack_poses as A
HERE = os.path.dirname(os.path.abspath(__file__)); P0 = A.P0; Z = A.Z; F0 = A.F0; PAD = A.PAD; HP = A.HP
LEGS = W.LEGS
def rot(v, a): return A.rot(v, a)
def pose(neck, hb, head, dc, dp, lean, feet=None, tail=(0, 0, 0), reach=1.0, knee_flip=()):
    feet = feet or {}; pts = dict(P0)
    for k in ('pelvis', 'tail_1', 'tail_2', 'tail_3'): pts[k] = (P0[k][0] + lean * 0.4, P0[k][1] + dp)
    pts['chest'] = (P0['chest'][0] + lean * 0.6, P0['chest'][1] + dc)
    ch = pts['chest']; pts['neck'] = A.add(ch, rot(A.sub(P0['neck'], P0['chest']), neck))
    pts['head_base'] = A.add(pts['neck'], rot((lambda v: (v[0] * reach, v[1] * reach))(A.sub(P0['head_base'], P0['neck'])), neck + hb))
    pts['head'] = A.add(pts['head_base'], rot(A.sub(P0['head'], P0['head_base']), neck + hb + head))
    pts['nose'] = A.add(pts['head'], rot(A.sub(P0['nose'], P0['head']), neck + hb + head * 1.3))
    for j, k in enumerate(('tail_1', 'tail_2', 'tail_3')): pts[k] = (pts[k][0], pts[k][1] + tail[j])
    for name, (top, kn, an, ft, off) in LEGS.items():
        front = 'front' in name; d = dc if front else dp
        hip = (P0[top][0] + lean * (0.6 if front else 0.4), P0[top][1] + d); dx, dy = feet.get(name, (0, 0))
        ankle = (P0[an][0] + dx, P0[an][1] + dy); side = W.side(P0[top], P0[kn], P0[an]) * (-1 if name in knee_flip else 1)
        pts[top] = hip; pts[an] = ankle; pts[ft] = (P0[ft][0] + dx, P0[ft][1] + dy)
        pts[kn] = W.two_bone(hip, (P0[kn][0], P0[kn][1] + d), P0[an], ankle, side)
    return pts
HN, HF, FN, FF = 'hind_near', 'hind_far', 'front_near', 'front_far'
DEATH = [
    pose(-26, -22, -16, 1, 1, -4),                                                                                   # 0 the hit: head snapped up and back
    pose(-34, -30, -22, 3, 9, -6, {HN: (6, 0), HF: (6, 0)}, tail=(-2, -4, -6)),                                      # 1 head thrown back, the hind legs start to give
    pose(-14, -10, -8, 9, 18, 2, {HN: (14, 0), HF: (12, 0), FN: (12, 0), FF: (-6, 0)}, tail=(0, 2, 4)),             # 2 rump drops, the front stilts splay
    pose(6, 4, 2, 20, 26, 3, {HN: (18, -2), HF: (16, -2), FN: (20, 0), FF: (-10, 0)}, tail=(2, 6, 10)),             # 3 the chest comes down, the neck goes forward
    pose(16, 8, 4, 34, 30, 4, {HN: (22, -2), HF: (20, -3), FN: (26, 0), FF: (-8, -2)}, reach=1.1, tail=(4, 8, 12)), # 4 the chest slams down, the head swings to the ground
    pose(12, 6, 3, 42, 36, 4, {HN: (26, -4), HF: (22, -5), FN: (30, -2), FF: (-6, -4)}, reach=1.12, tail=(6, 10, 14)), # 5 head on the ground ahead of him
    pose(10, 4, 2, 44, 38, 4, {HN: (28, -7), HF: (24, -8), FN: (32, -4), FF: (-4, -6)}, reach=1.12, tail=(8, 12, 16)),  # 6 settles, small rebound
    pose(12, 5, 3, 45, 40, 4, {HN: (30, -10), HF: (26, -10), FN: (34, -7), FF: (-2, -8)}, reach=1.12, tail=(8, 14, 18)), # 7 the heap: legs folded, knees up, neck flat, tail limp
]
def out(frames):
    return [[{'label': j['label'], 'x': round(min(0.999, max(0.001, f[j['label']][0] / A.WW)), 4), 'y': round(min(0.999, max(0.001, (f[j['label']][1] + PAD) / HP)), 4), 'z_index': Z[j['label']]} for j in F0] for f in frames]
if __name__ == '__main__':
    json.dump(out(DEATH), open(HERE + '/death_keypoints.json', 'w'))
    bones = [('pelvis','chest'),('chest','neck'),('neck','head_base'),('head_base','head'),('head','nose'),('pelvis','tail_1'),('tail_1','tail_2'),('tail_2','tail_3')] + [(l[0],l[1]) for l in LEGS.values()] + [(l[1],l[2]) for l in LEGS.values()] + [(l[2],l[3]) for l in LEGS.values()]
    sh = Image.new('RGB', (A.WW * 2 * 4, HP * 2 * 2))
    for i, f in enumerate(DEATH):
        im = Image.new('RGB', (A.WW, HP), (36, 34, 40)); d = ImageDraw.Draw(im); d.line([(0, 94 + PAD), (A.WW, 94 + PAD)], fill=(80, 80, 110))
        for a, b in bones: d.line([(f[a][0], f[a][1] + PAD), (f[b][0], f[b][1] + PAD)], fill=(255, 220, 120) if 'near' in a else (120, 160, 255) if 'far' in a else (230, 230, 230))
        d.text((2, 2), 'death %d' % i, fill=(255, 255, 120)); sh.paste(im.resize((A.WW * 2, HP * 2), Image.NEAREST), ((i % 4) * A.WW * 2, (i // 4) * HP * 2))
    sh.save(HERE + '/death_skeletons.png'); print('ok')
