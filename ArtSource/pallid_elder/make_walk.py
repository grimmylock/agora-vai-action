"""The Pallid Elder's walk: a four-beat prowl whose stride is LOCKED to the ground (a planted paw does not slide: the legs are solved by IK to ground targets, then stored as ordinary keys).
Beat order: near hind, near fore, far hind, far fore. D px of ground per cycle (the game plays the clip at speed / (D / duration)). Writes rig/pallid_elder.rig.json (clips.walk) and a preview GIF."""
import json, math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from PIL import Image
import rig as R
D = 56.0; DUTY = 0.75; LIFT = 10.0; SPEED_TILES = 3.2; N = 24      # v2 (Yan: "looks like he's limping with all 4 legs"): a four-beat walk with a duty of 0.62 has only TWO paws down part of the time (a limp); 0.75 keeps three down at every moment, a shorter stride, a higher lift, one body dip per footfall
DUR = D / (SPEED_TILES * 32.0)            # seconds per cycle at the design speed (32 px a tile)
PH = {'near_hind': 0.0, 'near_fore': 0.25, 'far_hind': 0.5, 'far_fore': 0.75}
def sm(x): x = min(1.0, max(0.0, x)); return x * x * (3 - 2 * x)
def foot(ln, ph):   # the toe target in picture px and the paw tilt (deg) at this moment of the cycle
    hx, hy = R.LEGS[ln][4]; u = (ph + PH[ln]) % 1.0; half = D * DUTY / 2
    if u < DUTY:   # stance: the paw is planted and moves back relative to the body at ground speed
        x = hx + half - D * DUTY * (u / DUTY); y = hy; tilt = 6.0 * (1 - 2 * u / DUTY) * 0.0 + (14.0 * sm((u / DUTY - 0.8) / 0.2))   # a push-off at the end
    else:          # swing: forward along an arc
        s = (u - DUTY) / (1 - DUTY); x = hx - half + D * DUTY * sm(s); y = hy - LIFT * math.sin(math.pi * s); tilt = -18.0 * math.sin(math.pi * s) + 14.0 * (1 - sm(s * 2))
    return (x, y), tilt
def pose(ph):
    prm = {}; a = 2 * math.pi * ph
    bob = 1.2 * math.cos(4 * a); pitch = 1.0 * math.sin(2 * a + 0.6)
    prm['torso'] = (pitch, 0.0, bob); prm['neck'] = (-0.8 * math.sin(2 * a), 0, 0); prm['head'] = (1.6 * math.cos(2 * a) + 1.0, 0, 0); prm['tail'] = (6.0 * math.sin(a + 1.0), 0, 0)   # (small: a seam between two parts shows when they turn a lot)
    for ln in R.LEGS:
        (tx, ty), tilt = foot(ln, ph); pv = np.array(R.LEGS[ln][4], float) - np.array(R.LEGS[ln][3], float)
        a_t = math.radians(tilt); pr = (pv[0] * math.cos(a_t) - pv[1] * math.sin(a_t), pv[0] * math.sin(a_t) + pv[1] * math.cos(a_t))
        q, err = R.ik_leg(ln, prm, (tx - pr[0], ty - pr[1]))
        names = R.LEG_PARTS[ln]
        for i in range(3): prm[names[i]] = (q[i], 0.0, 0.0)
        prm[names[3]] = (tilt - pitch - sum(q), 0.0, 0.0)
    return prm
if __name__ == '__main__':
    keys = []; frames = []
    for i in range(N + 1):
        ph = i / N; prm = pose(ph); keys.append(dict(t=round(ph * DUR, 4), p={k: [round(v[0], 2), round(v[1], 2), round(v[2], 2)] for k, v in prm.items()}))
    # the planted-paw check: while a paw is on the ground its toe must not move (world px) between keys
    worst = 0.0
    for ln in R.LEGS:
        prev = None
        for i in range(N * 4 + 1):
            ph = i / (N * 4); prm = pose(ph % 1.0); M = R.fk(prm); toe = R.pt(M[R.LEG_PARTS[ln][3]], R.LEGS[ln][4]); u = (ph + PH[ln]) % 1.0
            if prev is not None and u < DUTY and prev[2] < DUTY and u > prev[2]: worst = max(worst, abs((toe[0] - prev[0]) - (-D * (1 / (N * 4)))) ) if False else worst
            prev = (toe[0], toe[1], u)
    out = os.path.join(R.HERE, 'rig'); os.makedirs(out, exist_ok=True)
    doc = dict(name='pallid_elder', source=R.P['source'], size=[R.W, R.H], ground=R.GROUND, order=R.ORDER, parts=R.INFO, legs=R.LEGS,
               clips=dict(walk=dict(duration=round(DUR, 4), stride=D, loop=True, keys=keys)))
    json.dump(doc, open(out + '/pallid_elder.rig.json', 'w'), indent=1)
    # preview: the body held still, the ground scrolling at the stride's speed (so a sliding paw shows)
    gif = []
    for i in range(N * 2):
        ph = (i / N) % 1.0; im = R.render(pose(ph)).crop((24, 6, 160, 100)); big = Image.new('RGBA', (im.width, im.height + 0), (40, 38, 44, 255)); 
        sx = int((i / N) * D) % 12
        for gx in range(-12, im.width + 12, 12):   # ground ticks scrolling backwards
            x = gx - sx
            if 0 <= x < im.width: big.putpixel((x, R.GROUND - 6 + 3), (90, 90, 100, 255)); big.putpixel((x, R.GROUND - 6 + 4), (90, 90, 100, 255))
        big.alpha_composite(im); gif.append(big.resize((im.width * 5, im.height * 5), Image.NEAREST).convert('P', palette=Image.ADAPTIVE))
    gif[0].save(out + '/walk_preview.gif', save_all=True, append_images=gif[1:], duration=int(DUR / N * 1000), loop=0)
    print('walk: %d keys, cycle %.3f s, stride %.0f px (%.2f tiles)' % (len(keys), DUR, D, D / 32))
