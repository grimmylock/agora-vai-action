"""Pallid Elder attack poses as skeletons for Pixel Lab animate_with_skeleton_v3 (2026-12-03): lob (rear up, gulp, snap forward) and stream (lower the head, hold the spray, taper, sputter).
Feet stay planted (2-bone IK from the rest pose); the chain chest->neck->head_base->head->nose is bent by angles (deg, + = tip down); body dips and leans. Writes lob_keypoints.json, stream_keypoints.json, attack_skeletons.png."""
import json, math, os
from PIL import Image, ImageDraw
import make_skeleton_walk as W
P0, Z, F0, WW, HH = W.P0, W.Z, W.F0, W.W, W.H
def rot(v, a): a = math.radians(a); return (v[0]*math.cos(a)-v[1]*math.sin(a), v[0]*math.sin(a)+v[1]*math.cos(a))
def add(p, v): return (p[0]+v[0], p[1]+v[1])
def sub(a, b): return (a[0]-b[0], a[1]-b[1])
def pose(neck, hb, head, dip=0.0, lean=0.0, shake=0.0, tail=0.0, paw=None, reach=1.0):   # paw = (dx, dy, tilt deg) moves the near fore paw
    pts = {k: v for k, v in P0.items()}
    for k in ('pelvis','chest','tail_1','tail_2','tail_3'): pts[k] = (P0[k][0] + lean*0.4, P0[k][1] + dip)
    pts['chest'] = (P0['chest'][0] + lean*0.6, P0['chest'][1] + dip*0.7)
    ch = pts['chest']; pts['neck'] = add(ch, rot(sub(P0['neck'], P0['chest']), neck)); a = neck
    def sc(v): return (v[0]*reach, v[1]*reach)
    pts['head_base'] = add(pts['neck'], rot(sc(sub(P0['head_base'], P0['neck'])), neck + hb)); b = neck + hb
    pts['head'] = add(pts['head_base'], rot(sub(P0['head'], P0['head_base']), b + head)); c = b + head
    pts['nose'] = add(pts['head'], rot(sub(P0['nose'], P0['head']), c + head*0.3))
    for k in ('head_base','head','nose'): pts[k] = (pts[k][0], pts[k][1] + shake)
    for j, k in enumerate(('tail_1','tail_2','tail_3')): pts[k] = (pts[k][0], pts[k][1] + (j+1)*tail)
    for name, (top, kn, an, ft, off) in W.LEGS.items():
        pts[top] = (P0[top][0] + (lean*0.6 if 'front' in name else lean*0.4), P0[top][1] + dip*(0.7 if 'front' in name else 1.0))
        ankle = P0[an]; pts[an] = ankle; pts[ft] = P0[ft]
        if paw and name == 'front_near':
            ankle = (P0[an][0] + paw[0], P0[an][1] + paw[1]); pv = rot(sub(P0[ft], P0[an]), paw[2]); pts[an] = ankle; pts[ft] = add(ankle, pv)
        pts[kn] = W.two_bone(pts[top], P0[kn], P0[an], ankle, W.side(P0[top], P0[kn], P0[an]))
    return pts
# (neck, head_base, head, dip, lean, shake, tail)  angles in deg, dip px (+ down), lean px (+ forward)
LOB = [(-8,-10,-8,0.5,-1,0,0.5), (-20,-22,-18,1.5,-2,0,1), (-30,-26,-20,2.5,-3,0,1.5), (-34,-30,-22,3,-3,-1,1.5), (-34,-30,-22,3,-3,1,1.5),
       (6,10,8,-0.5,3,0,-1), (14,18,14,-1.5,5,0,-1.5), (10,12,8,-1,4,0,-1), (3,4,3,0,1.5,0,-0.5), (0,0,0,0,0,0,0)]
STREAM = [(-14,-14,-10,1,-1,0,1), (6,10,8,-1,2,0,0), (14,18,12,-2,4,0,-1), (15,19,13,-2,4,-1.2,-1), (13,17,11,-2,4,1.2,-1), (15,19,13,-2,4,-1.2,-1),
          (13,17,11,-2,4,1.2,-1), (8,10,6,-1,2,0,-0.5), (-2,-2,0,0,0.5,0,0), (0,0,0,0,0,0,0)]
PAD = 40; HP = HH + PAD   # canvas padded on top so the rear-up fits
SWIPE = [(-4,-4,-2,1,-2,0,0.5,(-4,-10,-20)), (-8,-8,-4,2,-3,0,1,(-9,-24,-35)), (-8,-8,-4,2.5,-3,0,1,(-10,-30,-45)), (4,6,4,0,3,0,-1,(10,-30,10)),
         (8,10,6,-1.5,5,0,-1.5,(26,-18,50)), (8,10,6,-1.5,5,0,-1.5,(30,-8,60)), (5,6,4,-1,4,0,-1,(24,-2,35)), (2,2,2,0,2,0,-0.5,(12,-2,15)), (0,0,0,0,0.5,0,0,(3,0,3)), (0,0,0,0,0,0,0,(0,0,0))]
HOWL = [(-6,-6,-4,0.5,-1,0,0.5), (-18,-16,-12,1,-2,0,1), (-30,-26,-24,1.5,-3,0,1.5), (-36,-30,-30,2,-3,-1,1.5), (-36,-30,-30,2,-3,1,1.5), (-36,-30,-30,2,-3,-1,1.5),
        (-36,-30,-30,2,-3,1,1.5), (-30,-26,-24,1.5,-3,0,1), (-12,-10,-8,0.5,-1,0,0.5), (0,0,0,0,0,0,0)]
# v2 (Yan: lob and stream both read as puking on the ground, the swipe as asking for pets)
BEAM = [(-10,-6,-12,0.5,-2,0,0.5,None,1.0), (-4,-2,-24,1,-3,0,1,None,1.05), (-2,0,-30,1.5,-2,0,1.5,None,1.25), (-2,0,-32,1.5,-3,1.0,1.5,None,1.28), (-2,0,-32,1.5,-4,-1.0,1.5,None,1.28),
        (-2,0,-32,1.5,-3,1.0,1.5,None,1.28), (-2,0,-32,1.5,-4,-1.0,1.5,None,1.28), (-2,0,-30,1.5,-3,0.5,1.5,None,1.25), (-6,-2,-16,1,-1,0,1,None,1.1), (0,0,0,0,0,0,0,None,1.0)]
LOB2 = [(12,10,6,1.5,-2,0,0.5,None,1.0), (18,14,8,3,-4,0,1,None,1.0), (18,14,8,3,-4,0,1,None,1.0), (-4,-10,-16,0,3,0,-1,None,1.15), (-14,-18,-18,-2.5,5,0,-2,None,1.3),
        (-20,-22,-22,-3,6,0,-2,None,1.35), (-16,-18,-18,-2,4,0,-1.5,None,1.25), (-8,-10,-10,-0.5,2,0,-0.5,None,1.1), (0,0,0,0,0,0,0,None,1.0)]
SWIPE2 = [(8,10,12,3,-5,0,1,(-14,-6,-30),1.0), (4,6,8,2,-3,0,0.5,(-6,-34,-60),1.0), (6,8,10,-1,7,0,-1.5,(30,-36,20),1.15), (8,10,8,-2,8,0,-2,(24,-6,50),1.2), (4,4,4,-1,4,0,-1,(14,2,25),1.05), (0,0,0,0,0,0,0,(0,0,0),1.0)]
# v3 swipe (Yan chose 'redo with a better pose'): the head is held HIGH and forward in a snarl, the paw swings in front of the chest below it, so the arm never crosses the neck or face
SWIPE3 = [(-12,-8,-4,2,-3,0,0.5,(-6,-4,-12),1.0), (-18,-12,-6,2.5,-4,0,1,(20,-24,25),1.0), (-14,-8,-4,-1,7,0,-1.5,(34,-10,50),1.1), (-10,-6,-2,-2,8,0,-2,(30,-2,45),1.15), (-6,-4,-2,-1,4,0,-1,(14,2,18),1.05), (0,0,0,0,0,0,0,(0,0,0),1.0)]
# hurt flinch (3 frames, 2 generations): the hit snaps his head up and back, the body shoves back and drops, then he rights himself
HURT = [(-24,-22,-16,2.5,-6,0,1.5,None,1.0), (-30,-26,-20,3.5,-8,1.0,2,None,1.0), (-8,-6,-4,1,-2,0,0.5,None,1.0)]
def out(frames):
    return [[{'label': j['label'], 'x': round(min(0.999, max(0.001, f[j['label']][0]/WW)), 4), 'y': round(min(0.999, max(0.001, (f[j['label']][1] + PAD)/HP)), 4), 'z_index': Z[j['label']]} for j in F0] for f in frames]
if __name__ == '__main__':
    here = os.path.dirname(os.path.abspath(__file__)); sets = {'lob': [pose(*p) for p in LOB], 'stream': [pose(*p) for p in STREAM], 'swipe': [pose(*p) for p in SWIPE], 'howl': [pose(*p) for p in HOWL], 'beam': [pose(*p) for p in BEAM], 'lob2': [pose(*p) for p in LOB2], 'swipe2': [pose(*p) for p in SWIPE2], 'swipe3': [pose(*p) for p in SWIPE3], 'hurt': [pose(*p) for p in HURT]}
    for n, fr in sets.items(): json.dump(out(fr), open(f'{here}/{n}_keypoints.json', 'w'))
    bones = [('pelvis','chest'),('chest','neck'),('neck','head_base'),('head_base','head'),('head','nose'),('pelvis','tail_1'),('tail_1','tail_2'),('tail_2','tail_3')] + [(l[0],l[1]) for l in W.LEGS.values()] + [(l[1],l[2]) for l in W.LEGS.values()] + [(l[2],l[3]) for l in W.LEGS.values()]
    sh = Image.new('RGB', (WW*2*5, HP*2*22))
    for r, (n, fr) in enumerate(sets.items()):
        for i, f in enumerate(fr):
            im = Image.new('RGB', (WW, HP), (36,34,40)); d = ImageDraw.Draw(im); d.line([(0,94+PAD),(WW,94+PAD)], fill=(80,80,110))
            for a, b in bones: d.line([(f[a][0], f[a][1]+PAD), (f[b][0], f[b][1]+PAD)], fill=(255,220,120) if 'near' in a else (120,160,255) if 'far' in a else (230,230,230))
            d.text((2,2), f'{n} {i}', fill=(255,255,120)); sh.paste(im.resize((WW*2, HP*2), Image.NEAREST), ((i%5)*WW*2, (r*2+i//5)*HP*2))
    import json as _j; _j.dump(out([P0]), open(here+'/frame0_pad_one.json','w'))
    im0 = Image.open(here+'/../concepts/cand3_seed31.png').convert('RGBA'); pad = Image.new('RGBA', (WW, HP)); pad.paste(im0, (0, PAD)); pad.save(here+'/first_frame_pad.png')
    sh.save(here + '/attack_skeletons.png'); print('ok')
