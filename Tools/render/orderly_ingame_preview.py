"""Orderly attacks, composited from the game's real assets and the real hazard numbers (a faithful composite, NOT an in-engine capture; nothing here has run in Unity).
  dotnet /tmp/test.dll orderlyhaz /tmp/orderly.json        (real geometry, clip and timing per frame, from the harness)
  bash Tools/render/render.sh hospital_morgue              (the real Autopsy Theatre tiles)
  python3 Tools/render/orderly_ingame_preview.py /tmp/orderly.json maps/renders/orderly/
Real: the tile render, the Orderly's Pixel Lab clips (frame picked by the game's own clip timing, BossArt scale 0.85), the player sprite, the pixelfx strips (sized and aimed like CombatFxView.PxAimed),
the hazard look (CombatFxView.Hazards.cs style B: tint 'pale', faint soft-edged fills, the same alphas per state), and every hazard's geometry/timing. NOT drawn: lighting, floor lights from hazards, the HUD, shadows of the world."""
import json, math, os, re, sys
import numpy as np
from PIL import Image, ImageDraw
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
d = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(out, exist_ok=True)
T = 32; VW, VH = 17, 9; X0, Y0 = 155, 11           # view: tiles; the theatre
BX, BY = 167.0, 16.0                               # where the harness' boss start (px+6,py) sits in the theatre
world = Image.open(os.path.join(R, "Tools/render/_render/hospital_morgue.png")).convert("RGBA")
bg = world.crop((X0 * 16, Y0 * 16, (X0 + VW) * 16, (Y0 + VH) * 16)).resize((VW * T, VH * T), Image.NEAREST)
src = open(os.path.join(R, "Assets/Scripts/GameCore/BossArt.cs")).read()
CL = {m.group(1): (m.group(2), int(m.group(3)), [int(x) for x in m.group(4).split(",")], int(m.group(5))) for m in re.finditer(r'\["(\w+)"\] = new VergerBoss\.Clip \{ Name = "(boss_orderly_\w+)", Frames = (\d+), Ms = new float\[\] \{ ([^}]*) \}, Hit = (-?\d+)', src)}
_strips = {}
def strip(path, n):
    if path not in _strips:
        im = Image.open(path).convert("RGBA"); w = im.width // n; _strips[path] = [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
    return _strips[path]
def boss_frame(clip, ct, cs, p2):
    if clip and clip + ("_b" if p2 else "") in CL: clip += "_b" if p2 else ""
    if clip in CL and ct >= 0:
        name, n, ms, hit = CL[clip]; t = ct / cs * 1000; acc = 0
        for i, m in enumerate(ms):
            acc += m
            if t < acc: return strip(os.path.join(R, "Assets/Resources/Sprites/Mutants/anim/%s.bytes" % name), n)[i]
    idle = CL["idle_b" if p2 else "idle"]; return strip(os.path.join(R, "Assets/Resources/Sprites/Mutants/anim/%s.bytes" % idle[0]), idle[1])[0]
S = 0.85
pl = Image.open(os.path.join(R, "Assets/Resources/Sprites/armor_atlas_x2.png")).convert("RGBA").crop((32, 0, 64, 32))
def smooth(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
YY, XX = np.mgrid[0:VH * T, 0:VW * T].astype(np.float32); XX = (XX + .5) / T; YY = (YY + .5) / T
def wx(x): return x - 0 + (BX - D0[0])     # harness tile space -> world tile space
TINT = (0.92, 0.92, 0.92)
def put(img, mask, rgb, a):
    m = (mask * a)[..., None]; img[..., :3] = img[..., :3] * (1 - m) + np.array(rgb, np.float32) * 255 * m
def lane_mask(ax, ay, bx, by, w):                  # the 1x1 quad fading across its width, solid along its length (LaneSprite)
    dx, dy = bx - ax, by - ay; L = math.hypot(dx, dy)
    if L < .01: return np.zeros_like(XX)
    ux, uy = dx / L, dy / L; px, py = XX - (ax + bx) / 2, YY - (ay + by) / 2; u = px * ux + py * uy; v = -px * uy + py * ux
    return (np.abs(u) <= L / 2) * (1 - smooth(.55, 1, np.abs(v) / (w / 2)))
def disc_mask(cx, cy, r):
    dx, dy = XX - cx, YY - cy; dd = np.sqrt(dx * dx + dy * dy) / max(r, .01); ang = np.arctan2(dy, dx); rim = .94 + .03 * np.sin(ang * 5 + 1.3) + .02 * np.sin(ang * 11)
    return 1 - smooth(rim - .22, rim, dd)
def hazard_layer(img, z, W, D):
    st = z["state"]; u = z["k"]; fade = z.get("fade", 1)
    col = (TINT[0], TINT[1], TINT[2], .05 + .11 * u) if st == "telegraph" else (*TINT, .22) if st == "danger" else (.55, .55, .55, .15 * fade)
    a = col[3]; rgb = col[:3]; (ax, ay), (bx, by) = [(W(*p)) for p in (z["a"], z["b"])]
    if z["shape"] == 0: put(img, lane_mask(ax, ay, bx, by, z["w"] * 1.25), rgb, a)
    elif z["shape"] == 1: put(img, disc_mask(ax, ay, z["r"] * (.35 + .65 * u if st == "telegraph" else 1) * 1.06), rgb, a)
    elif z["shape"] == 3:
        for k in range(9):
            t = math.radians(z["ang"] - z["span"] / 2 + z["span"] * k / 8); put(img, lane_mask(ax, ay, ax + math.cos(t) * z["r"], ay + math.sin(t) * z["r"], .45), rgb, a * .7)
def fx_sprite(img, name, n, ppu, frm, age, at, to=None):
    fr = strip(os.path.join(R, "Assets/Resources/Sprites/Fx/px_%s.png" % name), n); i = int(age * 15)
    if i >= n: return
    f = fr[i]; sz = f.width / ppu * T; f = f.resize((max(1, int(sz)), max(1, int(sz * f.height / f.width))), Image.NEAREST)
    if to is not None:
        dx, dy = to[0] - at[0], to[1] - at[1]
        if dx < 0: f = f.transpose(Image.FLIP_TOP_BOTTOM)
        f = f.rotate(math.degrees(math.atan2(-dy, dx)), expand=True, resample=Image.NEAREST)
    img.alpha_composite(f, (int(at[0] * T - f.width / 2), int(at[1] * T - f.height / 2)))
FXN = {"ord_saw": 32, "ord_chop": 29, "ord_lash": 14, "ord_slash": 13}
def render(m):
    global D0
    fr0 = m["frames"][0]; D0 = (fr0["boss"][0], fr0["boss"][1]); W = lambda x, y: (x - D0[0] + BX - X0, y - D0[1] + BY - Y0)   # view tile space
    p2 = m["name"] == "Saw Rush"; frames = list(m["frames"]); last = frames[-1]
    for k in range(1, 36): frames.append(dict(last, t=last["t"] + k / 30, ct=last["ct"] + k / 30, hz=[dict(z, state=("recovery" if z["state"] == "recovery" else z["state"]), fade=max(0, 1 - k / 24)) for z in last["hz"] if z["state"] != "telegraph"]))
    events = []; seen = set(); prev = None; ims = []
    for fi, f in enumerate(frames):
        for zi, z in enumerate(f["hz"]):
            key = (zi, z["shape"], round(z["a"][0], 1)) if False else None
        states = tuple((z["shape"], z["state"]) for z in f["hz"])
        if prev is not None:      # a hazard that just went bright = the strike (Boss.Land): lay the strip
            for z in f["hz"]:
                if z["state"] == "danger" and not any(p["shape"] == z["shape"] and p["state"] == "danger" and abs(p["a"][0] - z["a"][0]) < 3 for p in prev["hz"]):
                    bx, by = f["boss"]; px, py = f["pl"]; l = max(.01, math.hypot(px - bx, py - by)); ux, uy = (px - bx) / l, (py - by) / l; reach = m["reach"]
                    if z["shape"] == 3: events.append(("ord_saw", f["t"], (bx, by), (bx + ux * reach, by + uy * reach), 69))
                    elif z["shape"] == 1: events.append(("ord_chop", f["t"], (bx, by), (bx + ux * reach, by + uy * reach), 102))
                    elif m["name"] == "Tube Lash": events.append(("ord_lash", f["t"], (bx, by), (px + .5, py + .5), 155))
                    elif m["name"] == "Grab": events.append(("ord_slash", f["t"], (px, py), None, 64 * 1.0))
        prev = f
        img = np.array(bg, np.float32)
        for z in f["hz"]: hazard_layer(img, z, W, D0)
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).convert("RGBA")
        (bx, by), (px, py) = W(*f["boss"]), W(*f["pl"]); left_of_boss = px < bx
        bf = boss_frame(f["clip"], f["ct"], f["cs"], p2); bf = bf.resize((int(bf.width * S), int(bf.height * S)), Image.NEAREST)
        if not left_of_boss: bf = bf.transpose(Image.FLIP_LEFT_RIGHT)          # Art.Facing = "left": drawn facing left, mirrored when the target is on the right
        sh = Image.new("RGBA", im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse([bx * T - 50, (by + .5) * T - 9, bx * T + 50, (by + .5) * T + 9], fill=(0, 0, 0, 90)); ImageDraw.Draw(sh).ellipse([px * T - 11, (py + .5) * T - 4, px * T + 11, (py + .5) * T + 4], fill=(0, 0, 0, 90)); im.alpha_composite(sh)
        for who in sorted(["b", "p"], key=lambda w: by if w == "b" else py):
            if who == "b": im.alpha_composite(bf, (int(bx * T - bf.width / 2), int((by + .5) * T - bf.height + 6 * S)))
            else: im.alpha_composite(pl, (int(px * T - 16), int((py + .5) * T - 32)))
        for name, t0, a, b, ppu_len in events:
            age = f["t"] - t0
            if age < 0: continue
            if b is None: fx_sprite(im, name, FXN[name], ppu_len, None, age, W(*a))
            else:
                (ax_, ay_), (bx_, by_) = W(*a), W(*b); fx_sprite(im, name, FXN[name], ppu_len / max(.6, math.hypot(bx_ - ax_, by_ - ay_)), None, age, (ax_, ay_), (bx_, by_))
        dr = ImageDraw.Draw(im); sts = [z["state"] for z in f["hz"]]; lab = "BRIGHT: hits now" if "danger" in sts else "tell: move!" if "telegraph" in sts else "he is open (x2)"
        dr.rectangle([0, 0, 300, 16], fill=(0, 0, 0, 150)); dr.text((4, 2), "%s   %.2fs   %s" % (m["name"], f["t"], lab), fill=(255, 255, 255, 255)); ims.append(im.resize((im.width * 2, im.height * 2), Image.NEAREST))
    return ims
allf = {}
for m in d:
    ims = render(m); allf[m["name"]] = ims; fn = os.path.join(out, "orderly_%s.gif" % m["name"].lower().replace(" ", "_"))
    pal = [i.convert("RGB").quantize(128, dither=Image.NONE) for i in ims]; pal[0].save(fn, save_all=True, append_images=pal[1:], duration=33, loop=0, optimize=False)
    # a still at the first bright frame
    j = next((i for i, f in enumerate(m["frames"]) if any(z["state"] == "danger" for z in f["hz"])), 0); ims[min(j + 3, len(ims) - 1)].convert("RGB").save(fn.replace(".gif", "_hit.png")); print(fn, len(ims))
