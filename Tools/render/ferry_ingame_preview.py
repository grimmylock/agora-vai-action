"""The new Ferryman fight (dark deck, lantern light, flood zones, dive and surface), composited from the game's real assets and the harness' real timing. NOT an in-engine capture; nothing here has run in Unity.
  bash Tools/render/render.sh stranded_ferry ; dotnet /tmp/test.dll ferryfight /tmp/ferry.json ; python3 Tools/render/ferry_ingame_preview.py /tmp/ferry.json <outdir>
Real: the Stranded Ferry car-deck tiles and wrecks, the Ferryman's Pixel Lab clips (scale 0.75), the player sprite, every hazard's geometry/timing, the hazard drawing of CombatFxView.Hazards.cs (flood water, wreck lees, soft lanes/discs/cones).
Approximated (unit-tested nowhere): the lighting. Light2DRig's global light at full dark = 0.10 x (0.62,0.70,1.0); the lantern is a point light (radius 8, intensity ~1.3, green, flicker), lit by a simple falloff (1-d/R)^1.3, not URP's real falloff;
the player's flashlight is OFF; hazards are drawn unlit on top. Not drawn: shadows, the HUD, the pixelfx strips of the Lure."""
import json, math, os, re, sys
import numpy as np
from PIL import Image, ImageDraw
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
d = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(out, exist_ok=True)
T = 24; X0, Y0, VW, VH = 34, 22, 28, 19
world = Image.open(os.path.join(R, "Tools/render/_render/stranded_ferry.png")).convert("RGBA")
bg = world.crop((X0 * 16, Y0 * 16, (X0 + VW) * 16, (Y0 + VH) * 16)).resize((VW * T, VH * T), Image.NEAREST)
src = open(os.path.join(R, "Assets/Scripts/GameCore/BossArt.cs")).read()
CL = {m.group(1): (m.group(2), int(m.group(3)), [int(x) for x in m.group(4).split(",")], int(m.group(5))) for m in re.finditer(r'\["(\w+)"\] = new VergerBoss\.Clip \{ Name = "(boss_ferryman_\w+)", Frames = (\d+), Ms = new float\[\] \{ ([^}]*) \}, Hit = (-?\d+)', src)}
_s = {}
def strip(path, n):
    if path not in _s:
        im = Image.open(path).convert("RGBA"); w = im.width // n; _s[path] = [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
    return _s[path]
def boss_frame(clip, ct, cs, t):
    if clip in CL and ct >= 0:
        name, n, ms, hit = CL[clip]; tt = ct / max(cs, .01) * 1000; acc = 0
        for i, m in enumerate(ms):
            acc += m
            if tt < acc: return strip(os.path.join(R, "Assets/Resources/Sprites/Mutants/anim/%s.bytes" % name), n)[i]
    name, n, ms, hit = CL["idle"]; return strip(os.path.join(R, "Assets/Resources/Sprites/Mutants/anim/%s.bytes" % name), n)[int(t * 1000 / 150) % n]
S = 0.75
pl = Image.open(os.path.join(R, "Assets/Resources/Sprites/armor_atlas_x2.png")).convert("RGBA").crop((32, 0, 64, 32)).resize((24, 24), Image.NEAREST)
def smooth(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
YY, XX = np.mgrid[0:VH * T, 0:VW * T].astype(np.float32); XX = (XX + .5) / T; YY = (YY + .5) / T
def put(img, mask, rgb, a): m = (mask * a)[..., None]; img[..., :3] = img[..., :3] * (1 - m) + np.array(rgb, np.float32) * 255 * m
def lane_mask(ax, ay, bx, by, w):
    dx, dy = bx - ax, by - ay; L = math.hypot(dx, dy)
    if L < .01: return np.zeros_like(XX)
    ux, uy = dx / L, dy / L; px, py = XX - (ax + bx) / 2, YY - (ay + by) / 2; u = px * ux + py * uy; v = -px * uy + py * ux
    return (np.abs(u) <= L / 2) * (1 - smooth(.55, 1, np.abs(v) / (w / 2)))
def disc_mask(cx, cy, r):
    dx, dy = XX - cx, YY - cy; dd = np.sqrt(dx * dx + dy * dy) / max(r, .01); ang = np.arctan2(dy, dx); rim = .94 + .03 * np.sin(ang * 5 + 1.3) + .02 * np.sin(ang * 11)
    return 1 - smooth(rim - .22, rim, dd)
TINT = {"tide": (.15, .45, .85), "lantern": (.3, .9, .85), "flood": (.1, .5, .6)}
def light_map(lights):
    L = np.zeros(XX.shape + (3,), np.float32)
    for (x, y, r, I, c) in lights:
        dd = np.sqrt((XX - x) ** 2 + (YY - y) ** 2) / r; f = np.clip(1 - dd, 0, 1) ** 1.3 * I; L += f[..., None] * np.array(c, np.float32)
    return L
def render(m):
    W = lambda x, y: (x - X0, y - Y0); frames = m["frames"][::2]; ims = []; wrecks = m["wrecks"]; tick = 0
    for fi, f in enumerate(frames):
        t = f["t"]; img = bg.copy()
        flood_on = any(z["tint"] == "flood" and z["state"] != "recovery" for z in f["hz"]) or any(z["tint"] == "tide" and z["state"] != "recovery" for z in f["hz"])
        (bx, by), (px, py), (lx, ly) = W(*f["boss"]), W(*f["pl"]), W(*f["lamp"]); fl = 0.5 + 0.5 * math.sin(t * 7)
        sh = Image.new("RGBA", img.size, (0, 0, 0, 0)); dr = ImageDraw.Draw(sh)
        if f["alpha"] > .05: dr.ellipse([bx * T - 40 * f["alpha"], (by + .5) * T - 7, bx * T + 40 * f["alpha"], (by + .5) * T + 7], fill=(0, 0, 0, int(90 * f["alpha"])))
        dr.ellipse([px * T - 9, (py + .5) * T - 3, px * T + 9, (py + .5) * T + 3], fill=(0, 0, 0, 90)); img.alpha_composite(sh)
        left = px < bx; bf = boss_frame(f["clip"], f["ct"], f["cs"], t); bf = bf.resize((int(bf.width * S * T / 32), int(bf.height * S * T / 32)), Image.NEAREST)
        if not left: bf = bf.transpose(Image.FLIP_LEFT_RIGHT)
        if f["alpha"] < 1: a = np.array(bf); a[..., 3] = (a[..., 3] * f["alpha"]).astype(np.uint8); bf = Image.fromarray(a)
        for who in sorted("bp", key=lambda w: by if w == "b" else py):
            if who == "b" and f["alpha"] > .02: img.alpha_composite(bf, (int(bx * T - bf.width / 2), int((by + .5) * T - bf.height + 6 * S * T / 32)))
            elif who == "p": img.alpha_composite(pl, (int(px * T - 12), int((py + .5) * T - 24)))
        # lighting: ambient (global 0.10 x cool tint) + the lantern (+ the brightest hazards, FxLights.FromHazards)
        lc = (.75, 1, .9) if f["p2"] else (.45, 1, .55)
        lights = [(lx, ly, 5 if f["under"] else 8, (.9 if f["under"] else 1.3) + .15 * fl, lc)]
        for z in sorted(f["hz"], key=lambda z: z["state"] != "danger")[:3]:
            if z["state"] == "danger":
                cx, cy = W(*z["a"]);
                if z["shape"] == 0: (a0, b0) = (W(*z["a"]), W(*z["b"])); cx, cy = (a0[0] + b0[0]) / 2, (a0[1] + b0[1]) / 2
                lights.append((cx, cy, 3, .5, TINT.get(z["tint"], (.8, .8, .8))))
        amb = np.array([.62, .70, 1.0], np.float32) * .10; arr = np.array(img.convert("RGB"), np.float32) / 255
        lit = np.clip(arr * (amb + light_map(lights)), 0, 1)
        im = np.concatenate([lit * 255, np.full(lit.shape[:2] + (1,), 255, np.float32)], axis=2)
        # wreck lees while water is up, then hazards (unlit, on top)
        if flood_on:
            bands = any(z["tint"] == "tide" and z["shape"] == 0 for z in f["hz"])
            for (wx, wy) in wrecks:
                if not bands and not any(z["tint"] == "flood" and abs(wx + .5 - z["a"][0]) <= z["w"] / 2 + 1.4 for z in f["hz"]): continue
                x, y = W(wx + .5, wy + .5)
                if -2 < x < VW + 2 and -2 < y < VH + 2: put(im, disc_mask(x, y, 1.4 * 1.06), (.75, .7, .6), .3)
        for z in f["hz"]:
            st = z["state"]; u = z["k"]; tint = TINT.get(z["tint"], (.9, .9, .9)); (ax, ay), (cx, cy) = W(*z["a"]), W(*z["b"])
            if z["tint"] == "flood":
                wa = .06 + .16 * u if st == "telegraph" else .34 if st == "danger" else .14 * max(0, 1 - 0)
                col = (.35, .5, .55) if st == "recovery" else (.08, .38, .5); put(im, lane_mask(ax, ay, cx, cy, z["w"] * 1.1), col, wa)
                if st != "recovery":
                    for k in range(6):
                        yy = ay + (k + .5) * (cy - ay) / 6; sway = math.sin(t * 1.3 + k * 1.7) * 1.5; put(im, np.clip(np.abs(YY - yy) < .06, 0, 1) * (np.abs(XX - (ax + sway)) < 3.5), (.6, .9, .95), wa * .8)
                continue
            col = (*tint, .05 + .11 * u) if st == "telegraph" else (*tint, .22) if st == "danger" else (.55, .55, .55, .15)
            if z["tint"] == "ember" and st != "recovery": col = (*col[:3], min(.6, col[3] * 2.6))
            if z["shape"] == 0: put(im, lane_mask(ax, ay, cx, cy, z["w"] * 1.25), col[:3], col[3])
            elif z["shape"] == 1: put(im, disc_mask(ax, ay, z["r"] * (.35 + .65 * u if st == "telegraph" else 1) * 1.06), col[:3], col[3])
            elif z["shape"] == 3:
                for k in range(9): a = math.radians(z["ang"] - z["span"] / 2 + z["span"] * k / 8); put(im, lane_mask(ax, ay, ax + math.cos(a) * z["r"], ay + math.sin(a) * z["r"], .45), col[:3], col[3] * .7)
        if f["under"]:      # the lantern alone, bobbing across the water
            put(im, disc_mask(lx, ly, .9), lc, .15); put(im, disc_mask(lx, ly, .28), lc, .95)
        pim = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)); dr = ImageDraw.Draw(pim)
        lab = "UNDER: only the lantern shows (hits count x0.15)" if f["under"] else "water rising / up" if flood_on else "the dark deck, the lantern is the light"
        if f["slow"]: lab += "   [wading: slowed]"
        dr.rectangle([0, 0, 430, 15], fill=(0, 0, 0, 160)); dr.text((4, 2), "%s   %.1fs   %s" % (m["name"], t, lab), fill=(255, 255, 255, 255)); ims.append(pim)
    return ims
for m in d:
    ims = render(m); fn = os.path.join(out, "ferry_dive_%s.gif" % m["name"].replace(" ", "_")); pal = [i.quantize(96, dither=Image.NONE) for i in ims]
    pal[0].save(fn, save_all=True, append_images=pal[1:], duration=67, loop=0, optimize=False)
    ts = [i for i, f in enumerate(m["frames"][::2]) if f["under"]]; marks = [("water up", 90), ("dive: under", ts[len(ts) // 3] if ts else 150), ("surfacing", (ts[-1] + 2) if ts else 190)]
    for nm, j in marks: ims[min(j, len(ims) - 1)].save(fn.replace(".gif", "_%s.png" % nm.replace(" ", "_").replace(":", "")))
    print(fn, len(ims))
