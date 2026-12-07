# Mother Hollow's walk by skeleton (2026-12-02, Yan: "fix the walk animation first, right now its broken": the old Pixel Lab walk hardly changes pose): the rig of estimate-custom-skeleton (a quadruped),
# a walking gait (diagonal pairs: near fore + far hind, far fore + near hind), the spine bobs, the head dips with each fore step, then animate-with-skeleton-v3.   python3 make_motion.py [seed] [stride]
import json, math, io, base64, copy, sys
from PIL import Image
r = json.load(open("est.json")); rig = r["rig"]; rest = r["frames"][0]; N = 8
idx = {j["name"]: i for i, j in enumerate(rig)}
SEED = int(sys.argv[1]) if len(sys.argv) > 1 else 3
STRIDE = float(sys.argv[2]) if len(sys.argv) > 2 else 0.12; LIFT = 0.07            # fractions of the canvas width / height
FWD = -1                                                                           # forward on screen is left
LIMBS = {"near_fore": (("near_elbow", .5), ("near_wrist", .9), ("near_paw", 1.0)), "far_fore": (("far_elbow", .5), ("far_wrist", .9), ("far_paw", 1.0)),
         "near_hind": (("near_knee", .5), ("near_ankle", .9), ("near_hind_paw", 1.0)), "far_hind": (("far_knee", .5), ("far_ankle", .9), ("far_hind_paw", 1.0))}
PHASE = {"near_fore": 0.0, "far_hind": 0.0, "far_fore": 0.5, "near_hind": 0.5}      # diagonal pairs
def frame(k):
    t = k / N; pts = copy.deepcopy(rest); bob = 0.012 * abs(math.sin(2 * math.pi * t)); dip = 0.012 * math.sin(2 * math.pi * t)
    for n in ("pelvis", "back", "chest", "neck", "head", "nose", "near_shoulder", "far_shoulder", "near_hip", "far_hip"):
        pts[idx[n]]["y"] = round(rest[idx[n]]["y"] - bob + (dip if n in ("neck", "head", "nose") else 0), 4)
    for limb, joints in LIMBS.items():
        ph = (t + PHASE[limb]) % 1.0
        if ph < 0.5: off = STRIDE / 2 - STRIDE * (ph / 0.5); lf = 0.0                   # stance: the foot goes back under the body
        else: u = (ph - 0.5) / 0.5; off = -STRIDE / 2 + STRIDE * u; lf = LIFT * math.sin(math.pi * u)   # swing: it lifts and reaches forward
        dx = -off if FWD < 0 else off
        for n, w in joints:
            p = pts[idx[n]]; p["x"] = round(rest[idx[n]]["x"] + dx * w, 4); p["y"] = round(rest[idx[n]]["y"] - lf * (1.0 if w == 1.0 else 0.8 if w == .9 else 0.4) - bob * (1 if w <= .5 else 0), 4)
    for p in pts: p["x"] = round(min(0.99, max(0.01, p["x"])), 4); p["y"] = round(min(0.99, max(0.01, p["y"])), 4)
    return pts
frames = [frame(k) for k in range(N)]
im = Image.open("stand_pad.png").convert("RGBA"); b = io.BytesIO(); im.save(b, "PNG")
body = {"description": "a horse-sized pale hairless quadruped hound with a ribbed grey body, a skull face and green glowing eyes, walking on four long thin limbs", "action": "walk", "direction": "west", "view": "side",
        "first_frame": {"type": "base64", "base64": base64.b64encode(b.getvalue()).decode()}, "first_frame_keypoints": rest, "keypoints": frames, "rig": rig, "seed": SEED, "no_background": True}
json.dump(body, open(f"anim_body_s{SEED}.json", "w")); print(len(frames), "frames")
