"""The Pallid Elder's walk as SKELETON poses I write (2026-12-03), for Pixel Lab's animate_with_skeleton_v3 (it redraws his picture along each pose).
A four-beat walk (near hind, near fore, far hind, far fore), duty 0.75 (three paws always down), stride D px, a lift, one body dip per footfall; each leg solved by 2-bone IK on the joints Pixel Lab estimated on his picture,
the paw (ankle -> foot) kept at its rest angle with a push-off and a swing tilt. Writes walk_keypoints.json (8 skeletons, fractions 0-1) and a preview of the skeletons."""
import json, math, os, sys
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); W, H = 192, 112
F0 = json.load(open(HERE + '/frame0.json')); P0 = {j['label']: (j['x'] * W, j['y'] * H) for j in F0}; Z = {j['label']: j['z_index'] for j in F0}
D = float(sys.argv[1]) if len(sys.argv) > 1 else 48.0; DUTY = 0.75; LIFT = 9.0; N = 8
LEGS = {'hind_near': ('hind_near_hip', 'hind_near_knee', 'hind_near_ankle', 'hind_near_foot', 0.0), 'front_near': ('front_near_shoulder', 'front_near_elbow', 'front_near_wrist', 'front_near_foot', 0.25),
        'hind_far': ('hind_far_hip', 'hind_far_knee', 'hind_far_ankle', 'hind_far_foot', 0.5), 'front_far': ('front_far_shoulder', 'front_far_elbow', 'front_far_wrist', 'front_far_foot', 0.75)}
def sm(x): x = min(1.0, max(0.0, x)); return x * x * (3 - 2 * x)
def foot(name, ph):
    top, kn, an, ft, off = LEGS[name]; hx, hy = P0[ft]; u = (ph + off) % 1.0; half = D * DUTY / 2
    if u < DUTY: return (hx + half - D * DUTY * (u / DUTY), hy, 14.0 * sm((u / DUTY - 0.8) / 0.2))
    s = (u - DUTY) / (1 - DUTY); return (hx - half + D * DUTY * sm(s), hy - LIFT * math.sin(math.pi * s), -18.0 * math.sin(math.pi * s) + 14.0 * (1 - sm(s * 2)))
def two_bone(a, b, c, target, bend_sign):   # hip a, knee b, ankle c at rest; place the ankle at target keeping the segment lengths; the knee on the same side as at rest
    l1 = math.dist(a, b); l2 = math.dist(b, c); dx, dy = target[0] - a[0], target[1] - a[1]; d = max(1e-6, min(l1 + l2 - 1e-3, math.hypot(dx, dy)))
    ca = max(-1, min(1, (l1 * l1 + d * d - l2 * l2) / (2 * l1 * d))); ang = math.atan2(dy, dx) + bend_sign * math.acos(ca); return (a[0] + l1 * math.cos(ang), a[1] + l1 * math.sin(ang))
def side(a, b, c):   # which side of the hip->ankle line the knee is on at rest
    return 1 if ((c[0] - a[0]) * (b[1] - a[1]) - (c[1] - a[1]) * (b[0] - a[0])) > 0 else -1
def frame(i):
    ph = i / N; a = 2 * math.pi * ph; bob = 1.2 * math.cos(4 * a); pts = {k: (v[0], v[1] + bob) for k, v in P0.items()}
    # head and tail sway a little; the neck follows the chest
    for k, amp in (('head', 1.0), ('nose', 1.4), ('head_base', 0.6)): pts[k] = (pts[k][0], pts[k][1] + amp * math.cos(2 * a + 0.5))
    for j, k in enumerate(('tail_1', 'tail_2', 'tail_3')): pts[k] = (pts[k][0], pts[k][1] + (j + 1) * 1.1 * math.sin(a + 0.8))
    for name, (top, kn, an, ft, off) in LEGS.items():
        a0, b0, c0, f0 = P0[top], P0[kn], P0[an], P0[ft]; fx, fy, tilt = foot(name, ph); pv = (f0[0] - c0[0], f0[1] - c0[1]); t = math.radians(tilt)
        pr = (pv[0] * math.cos(t) - pv[1] * math.sin(t), pv[0] * math.sin(t) + pv[1] * math.cos(t)); ankle = (fx - pr[0], fy - pr[1]); hip = pts[top]
        knee = two_bone(hip, (b0[0], b0[1] + bob), (c0[0], c0[1] + bob), ankle, side(a0, b0, c0)); pts[kn] = knee; pts[an] = ankle; pts[ft] = (fx, fy)
    return pts
if __name__ == '__main__':
    frames = [frame(i) for i in range(N)]
    out = [[{'label': j['label'], 'x': round(min(0.999, max(0.001, f[j['label']][0] / W)), 4), 'y': round(min(0.999, max(0.001, f[j['label']][1] / H)), 4), 'z_index': Z[j['label']]} for j in F0] for f in frames]
    json.dump(out, open(HERE + '/walk_keypoints.json', 'w'))
    # preview: the skeletons (bones: the chains), the ground line, ticks scrolling back at the walking speed
    bones = [('pelvis', 'chest'), ('chest', 'neck'), ('neck', 'head_base'), ('head_base', 'head'), ('head', 'nose'), ('pelvis', 'tail_1'), ('tail_1', 'tail_2'), ('tail_2', 'tail_3')] + [(l[0], l[1]) for l in LEGS.values()] + [(l[1], l[2]) for l in LEGS.values()] + [(l[2], l[3]) for l in LEGS.values()]
    col = {'near': (255, 220, 120), 'far': (120, 160, 255), 'mid': (230, 230, 230)}
    tiles = []
    for i, f in enumerate(frames):
        im = Image.new('RGB', (W, H), (36, 34, 40)); d = ImageDraw.Draw(im); d.line([(0, 94), (W, 94)], fill=(80, 80, 110))
        for x in range(-int(D), W, 12): d.point((int(x - i * D / N) % W, 95), fill=(100, 100, 130))
        for a, b in bones:
            c = col['near'] if 'near' in a else col['far'] if 'far' in a else col['mid']; d.line([f[a], f[b]], fill=c, width=1)
        for k, p in f.items(): d.point(p, fill=(255, 80, 80))
        d.text((2, 2), str(i), fill=(255, 255, 120)); tiles.append(im.resize((W * 3, H * 3), Image.NEAREST))
    sh = Image.new('RGB', (W * 3 * 4, H * 3 * 2))
    for i, t in enumerate(tiles): sh.paste(t, ((i % 4) * W * 3, (i // 4) * H * 3))
    sh.save(HERE + '/walk_skeletons.png')
    # planted paws: the foot x between consecutive frames while down should move back by D/N
    for name in LEGS:
        xs = [(frames[i][LEGS[name][3]][0], ((i / N + LEGS[name][4]) % 1.0)) for i in range(N)]
    print('skeleton walk written: D=%.0f px (%.2f tiles) per cycle, %d frames' % (D, D / 32, N))
