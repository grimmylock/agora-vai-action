#!/usr/bin/env python3
"""Does the cutting edge of the Verger's scythe LEAD during each strike, or does the back of the blade (the 'handle') hit? For every pose and facing (`dotnet /tmp/test.dll posedump pd.json`: the game's own HeldPoseMath.Frame
through the strike), the sprite's edge (the bright inner side of the blade) is moved with the pose exactly as HeldWeaponView does it (rotate by GunDeg about the grip, mirror vertically when Left xor FlipBlade) and the
motion of the edge is compared with the direction the edge faces. Prints one line per pose: LEADS or TRAILS with the flip the game uses now and the flip it should use.
  python3 Tools/render/blade_edge_check.py pd.json"""
import json, math, sys, os
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
im = np.array(Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Weapons/weapon_VergerScythe.png")).convert("RGBA")).astype(float); H, W = im.shape[:2]
lum = 0.3 * im[..., 0] + 0.59 * im[..., 1] + 0.11 * im[..., 2]; a = im[..., 3] > 0
ys, xs = np.nonzero(a & (np.arange(W)[None, :] >= 18))                     # the blade end of the sprite (the shaft runs along the bottom to the left)
bright = (lum > 150); by, bx = np.nonzero(a & bright & (np.arange(W)[None, :] >= 18)); dy, dx = np.nonzero(a & ~bright & (np.arange(W)[None, :] >= 18) & (np.arange(H)[:, None] < 14))
E = np.array([bx.mean(), by.mean()]); Bd = np.array([dx.mean(), dy.mean()]); n_local = (E - Bd); n_local /= np.linalg.norm(n_local)    # sprite coords (y down): from the blade body toward its bright edge
grip = np.array([7.0, 15.0])
d = json.load(open(sys.argv[1])); poses = sorted(set(r[0] for r in d))
def edge_world(deg, flip):
    e = E - grip; n = n_local.copy()
    if flip: e = np.array([e[0], -e[1]]); n = np.array([n[0], -n[1]])                    # mirrored across the shaft (flipY)
    r = math.radians(deg); R = np.array([[math.cos(r), -math.sin(r)], [math.sin(r), math.cos(r)]])
    ew = R @ np.array([e[0], -e[1]]); nw = R @ np.array([n[0], -n[1]])                    # y up
    return ew, nw
out = []
for pose in poses:
    row = []
    for left in (0, 1):
        fr = sorted([r for r in d if r[0] == pose and r[1] == left], key=lambda r: r[2]); lead = 0.0; use = 0
        for p, q in zip(fr, fr[1:]):
            flip = bool(p[6]) ^ bool(p[7]); e0, n0 = edge_world(p[5], flip); e1, _ = edge_world(q[5], flip)
            mv = e1 - e0
            if np.linalg.norm(mv) > 0.05: lead += float(np.dot(mv / np.linalg.norm(mv), n0)); use += 1
        row.append((lead / max(1, use), bool(fr[0][7])))
    out.append((pose, row))
names = ["reap", "sweep", "rising", "hook", "danse", "ankle reap", "backhand", "impale", "whirl", "throw", "catch"]
for pose, row in out:
    (l0, f0), (l1, f1) = row; ok = l0 > 0 and l1 > 0
    print(f"pose {pose:2d} {names[pose] if pose < len(names) else '':<10} facing right: edge {'LEADS ' if l0 > 0 else 'TRAILS'} ({l0:+.2f})   facing left: edge {'LEADS ' if l1 > 0 else 'TRAILS'} ({l1:+.2f})   game flips it now: {f0}/{f1}   {'ok' if ok else '<< the back of the blade hits'}")

# ---- a picture too: the scythe through each pose's strike (facing left, as he does against you from the right), the edge marked red, the motion of the blade's middle drawn as a yellow arrow
from PIL import ImageDraw
SC = 5
spr = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Weapons/weapon_VergerScythe.png")).convert("RGBA")
def draw_pose(pose, left, cell=170):
    fr = sorted([r for r in d if r[0] == pose and r[1] == left], key=lambda r: r[2]); tile = Image.new("RGBA", (cell * 3, cell), (50, 46, 38, 255)); dr = ImageDraw.Draw(tile)
    for ci, k in enumerate((0, 4, 8)):
        r = fr[k]; flip = bool(r[6]) ^ bool(r[7]); sp = spr.transpose(Image.FLIP_TOP_BOTTOM) if flip else spr; g = np.array([7.0, 15.0 if not flip else H - 15.0])
        big = sp.resize((sp.width * SC, sp.height * SC), Image.NEAREST); pad = Image.new("RGBA", (big.width * 3, big.height * 3)); c = (big.width * 3 // 2, big.height * 3 // 2)
        pad.alpha_composite(big, (int(c[0] - g[0] * SC), int(c[1] - g[1] * SC))); rot = pad.rotate(r[5], center=c, resample=Image.NEAREST)
        ox, oy = ci * cell + cell // 2 - c[0] // 2 + 20, cell // 2 - c[1] // 2; tile.alpha_composite(rot.resize((rot.width // 2, rot.height // 2), Image.NEAREST), (ox - 40, oy - 20))
        ew, nw = edge_world(r[5], flip); cx, cy = ci * cell + cell // 2 - 20, cell // 2 + 5
        ex, ey = cx + ew[0] * SC / 2 * 1.0, cy - ew[1] * SC / 2 * 1.0; dr.ellipse((ex - 3, ey - 3, ex + 3, ey + 3), fill=(255, 40, 40))
        if k < 8:
            e2, _ = edge_world(fr[k + 4 if k == 0 else 8][5], flip); mvv = e2 - ew; L = np.linalg.norm(mvv)
            if L > 0.01: u = mvv / L * 24; dr.line((ex, ey, ex + u[0], ey - u[1]), fill=(255, 220, 60), width=2)
    dr.text((4, 4), f"pose {pose} {names[pose]}  facing {'left' if left else 'right'}: edge (red dot) / its motion (yellow)", fill=(240, 220, 160)); return tile
rows = [draw_pose(p, 1) for p in (8, 4, 1, 6, 2, 0)]
sheet = Image.new("RGB", (rows[0].width, rows[0].height * len(rows))); [sheet.paste(r.convert("RGB"), (0, i * rows[0].height)) for i, r in enumerate(rows)]
os.makedirs(os.path.join(ROOT, "maps/renders/boss/verger"), exist_ok=True); sheet.save(os.path.join(ROOT, "maps/renders/boss/verger/blade_edge_check.png")); print("sheet saved")
