"""Blood in a real fight (Yan, 2026-12-02: "i'd rather see it in game with the sprites and actual combat"): the harness plays a fight on the real starting map (`dotnet /tmp/test.dll bloodfight bf.json human|boss`: the real Gunplay,
RtAi, Ballistics, Blood code, one frame per 1/30 s) and this draws it over the REAL map render with the game's sprites (the armour cells, the guns, the hit, muzzle and splat strips), with Blood.cs's droplets and stains drawn the way
CombatFxView.DrawBlood draws them. Not Unity footage: no lighting, camera, sound or HUD; the guns are held in a fixed pose, the death is the lying cell, the tracers and puffs are re-drawn.
  python3 Tools/render/blood_combat.py bf.json out_base   ->  out_base.gif + out_base.mp4"""
import json, math, os, random, subprocess, sys, glob
from PIL import Image, ImageDraw, ImageFont
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); SPR = os.path.join(R, "Assets/Resources/Sprites")
d = json.load(open(sys.argv[1])); outb = sys.argv[2]; fr = d["frames"]; sx, sy = d["spot"]; who = d["who"]; DIR = d.get("dir", "right"); nx0, ny0 = d.get("npc", [sx + 5, sy])
Z = 5; PX = 16 * Z                                           # canvas px per tile
DV = {"right": (1, 0), "left": (-1, 0), "up": (0, -1), "down": (0, 1), "upright": (1, -1)}[DIR]
W, H = (9.0, 7.6) if DV[1] != 0 else (9.0, 5.2)
X0, Y0 = (sx + nx0) / 2 + 0.5 + 0.6 * DV[0] - W / 2, (sy + ny0) / 2 + 0.5 + 0.6 * DV[1] - H / 2          # the middle of the two of them, shifted toward the wall
world = Image.open(os.path.join(R, "Tools/render/_render/bonfire_village.png")).convert("RGBA")
BG = world.crop((int(X0 * 16), int(Y0 * 16), int(X0 * 16) + int(W * 16), int(Y0 * 16) + int(H * 16))).resize((int(W * PX), int(H * PX)), Image.NEAREST)
CW, CH = BG.size
atlas = Image.open(os.path.join(SPR, "armor_atlas.png")).convert("RGBA"); wa = Image.open(os.path.join(SPR, "armor_walk_a.png")).convert("RGBA"); wb = Image.open(os.path.join(SPR, "armor_walk_b.png")).convert("RGBA")
lying = Image.open(os.path.join(SPR, "armor_pose_lying.png")).convert("RGBA")
def cell(im, i): return im.crop(((i % 16) * 16, (i // 16) * 16, (i % 16) * 16 + 16, (i // 16) * 16 + 16)) if i >= 0 else Image.new("RGBA", (16, 16), (90, 90, 90, 255))
def strip(n, k): im = Image.open(os.path.join(SPR, "Fx", n + ".png")).convert("RGBA"); w = im.width // k; return [im.crop((i * w, 0, i * w + w, im.height)) for i in range(k)]
SPLAT, SPARK, BLOODP, MUZ = strip("fx_blood_splat", 4), strip("fx_hit_spark", 3), strip("fx_hit_blood", 3), strip("fx_muzzle_1", 2)
def gunimg(name):
    k = name.replace(" ", "")
    fs = glob.glob(os.path.join(SPR, "Weapons", "weapon_%s.png" % k)) or glob.glob(os.path.join(SPR, "Weapons", "weapon_*%s*.png" % k[:4]))
    return Image.open(fs[0]).convert("RGBA") if fs else None
GUN = {0: gunimg(d["gun"]), 1: gunimg(d["egun"]) if d.get("egun") else None}
BLOODC = (88, 9, 15)
def tinted(im, col, a):
    out = Image.new("RGBA", im.size, col + (0,)); out.putalpha(im.getchannel("A").point(lambda v: v * a // 255)); return out
def P(x, y, z=0.0): return ((x - X0) * PX, (y - Y0) * PX - z * PX)
def paste(cv, im, cx, cy, rot=0):
    if rot: im = im.rotate(rot, resample=Image.NEAREST, expand=True)
    cv.alpha_composite(im, (int(round(cx - im.width / 2)), int(round(cy - im.height / 2))))
CV = [None]; RUN = {}; RUNSCALE = {}
def WALLROW(s_):
    # the sort key of a wall stain: its wall's foot row + 3 px (WorldArt.SortBase + the foot row; the stain sorts just above): a south face's foot line is the contact's own row, an east or west face's is the row below it
    x, y, z, wall, size, nx, ny, born = s_[:8]
    return (round(y) if ny == 1 else math.floor(y) + 1) + 0.19
def wall_stain(sid, s_, t):
    x, y, z, wall, size, nx, ny, born = s_[:8]; cv = CV[0]; g = ImageDraw.Draw(cv, "RGBA")
    spr = SPLAT[sid % 4]; sc = min(0.6, max(0.12, size * 2.2)); side = nx != 0; wdt = sc * 0.4 if side else sc; push = wdt * 0.35
    px_, py_ = x - nx * push, y; rr = random.Random(sid)
    im = tinted(spr, BLOODC, 240).resize((max(2, int(spr.width * wdt * Z)), max(2, int(spr.height * sc * (1.0 if side else 0.85) * Z))), Image.NEAREST)
    cx, cy = P(px_, py_, z); paste(cv, im, cx, cy, rr.uniform(-20, 20))
    for k in range(4):
        along, up, ds = rr.uniform(-0.8, 0.8) * sc, rr.uniform(-0.5, 0.7) * sc, size * rr.uniform(0.12, 0.3)
        qx, qy = P(px_ + (0 if side else along), py_ + (along * 0.4 if side else 0), z + up); g.rectangle([qx - max(1, ds * PX * (0.25 if side else 0.5)), qy - max(1, ds * PX * 0.5), qx + max(1, ds * PX * (0.25 if side else 0.5)), qy + max(1, ds * PX * 0.5)], fill=BLOODC + (235,))
    if RUN.get(sid):
        grow = min(1.0, (t - born) / 1.5); ln = grow * min(0.3, z + 0.1) * RUNSCALE[sid] * PX; rw = (0.035 + size * 0.1) * PX / 2
        if ln > 1: g.rectangle([cx - rw, cy, cx + rw, cy + ln], fill=BLOODC + (225,))
FONT = ImageFont.load_default()
stains = {}                                                  # id -> [x, y, z, wall, size, nx, ny, born]
BSTAINS = {0: [], 1: [], 2: []}
out_frames = []; last = {"p": None, "e": None, "e2": None}; hurt = {}; puffs = []; tracers = []; muzzles = []
for i, f in enumerate(fr):
    t = f["t"]
    for s_ in f["stains"]: stains[s_[0]] = s_[1:8] + [t]; RUN[s_[0]] = s_[8]; RUNSCALE[s_[0]] = s_[9]
    for b_ in f["bs"]: BSTAINS[b_[1]].append(b_)
    for ev in f["ev"]:
        if ev[0] == "hit": puffs.append((t, ev[1], ev[2], ev[3])); hurt[ev[4]] = t
        elif ev[0] == "shot":
            if ev[6] == 0 and ev[7] == 0: muzzles.append((t, ev[5], ev[1], ev[2], ev[3], ev[4])) if ev[6] == 1 or True else None
            if ev[7] == 1: tracers.append((t, ev[1], ev[2], ev[3], ev[4]))
    cv = BG.copy(); CV[0] = cv; g = ImageDraw.Draw(cv, "RGBA")
    # ground stains (flat, under everything)
    for sid, s in stains.items():
        x, y, z, wall, size, nx, ny, born = s
        if wall: continue
        spr = SPLAT[sid % 4]; sc = min(0.6, max(0.12, size * 2.2)); im = tinted(spr, BLOODC, 215).resize((max(2, int(spr.width * sc * Z)), max(2, int(spr.height * sc * Z))), Image.NEAREST)
        cx, cy = P(x, y); paste(cv, im, cx, cy, (sid * 67) % 360)
    # the two bodies, back to front
    people = []
    for who_i, key, armor in ((0, "p", d["parmor"]), (1, "e", d["earmor"]), (2, "e2", d["earmor"])):
        if f.get(key) is None: continue
        x, y = f[key]; prev = last[key]; moving = prev is not None and abs(prev[0] - x) + abs(prev[1] - y) > 0.004; last[key] = (x, y)
        people.append((y, who_i, x, y, armor, moving))
    # draw order as the game sorts it: a wall stain is sorted at its wall's foot row + 3 px (over the wall, under anyone standing in front of it), a body at its feet
    items = [(y, 0, ("body", who_i, x, y, armor, moving)) for y, who_i, x, y, armor, moving in people]
    for sid, s_ in stains.items():
        if s_[3]: items.append((WALLROW(s_), 1, ("stain", sid, s_)))
    for key, _o, it in sorted(items, key=lambda q: (q[0], q[1])):
        if it[0] == "stain": wall_stain(it[1], it[2], t); continue
        _, who_i, x, y, armor, moving = it
        cx, cy = P(x, y); dead = who_i == 1 and f["dead"]
        if who_i == 1 and who == "boss":                                                  # the Visor wears his own suit strip (armor_unique_black_visor_suit.png), not an atlas cell
            vs = Image.open(os.path.join(SPR, "armor_unique_black_visor_suit.png")).convert("RGBA"); body = vs.crop((0, 0, 16, 16))
        else: body = cell(lying if dead else (wa if moving and (i // 4) % 2 == 0 else wb if moving else atlas), armor)
        if hurt.get(who_i, -9) > t - 0.15 and not dead:
            px = body.load(); body = body.copy(); px = body.load()
            for yy in range(16):
                for xx in range(16):
                    r_, g_, b_, a_ = px[xx, yy]
                    if a_: px[xx, yy] = (int(r_ + (255 - r_) * 0.45), int(g_ * 0.55), int(b_ * 0.55), a_)
        flip = (f["p"][0] > x) if who_i >= 1 else (f["e"][0] < f["p"][0])
        if flip: body = body.transpose(Image.FLIP_LEFT_RIGHT)
        sh = Image.new("RGBA", (int(0.8 * PX), int(0.28 * PX)), (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse([0, 0, sh.width - 1, sh.height - 1], fill=(20, 18, 16, 110)); paste(cv, sh, cx, cy + 0.02 * PX)
        paste(cv, body.resize((PX, PX), Image.NEAREST), cx, cy - 0.5 * PX)
        gun = GUN.get(1 if who_i == 2 else who_i)
        if gun is not None and not dead:
            tx, ty = (f["e"] if who_i == 0 else f["p"]); ang = math.degrees(math.atan2(-(ty - y), tx - x)); gi = gun.resize((int(gun.width / 32 * PX), int(gun.height / 32 * PX)), Image.NEAREST)
            if abs(ang) > 90: gi = gi.transpose(Image.FLIP_TOP_BOTTOM)
            gx, gy = cx + math.cos(math.radians(ang)) * 0.42 * PX, cy - 0.45 * PX - math.sin(math.radians(ang)) * 0.42 * PX
            paste(cv, gi, gx, gy, ang)
        for b_ in BSTAINS[who_i]:                                                         # blood that landed on this body rides on it (Blood.OnBody), drawn on his sprite
            spr = SPLAT[b_[0] % 4]; sc = min(0.3, max(0.08, b_[4] * 1.6)); im = tinted(spr, (80, 8, 13), 235).resize((max(2, int(spr.width * sc * Z)), max(2, int(spr.height * sc * Z))), Image.NEAREST)
            qx, qy = P(x + b_[2], y, b_[3]); paste(cv, im, qx, qy, (b_[0] * 67) % 360)
        if who_i == 1 and not dead:                                                      # his health bar, with the blood thresholds
            bw = int(0.9 * PX); bx0, by0 = cx - bw // 2, cy - 1.18 * PX
            g.rectangle([bx0, by0, bx0 + bw, by0 + 5], fill=(20, 20, 24, 200)); g.rectangle([bx0, by0, bx0 + int(bw * f["hp"]), by0 + 5], fill=(200, 60, 50, 255))
            for th in ((0.5, 0.2) if who == "boss" else (0.5,)): g.line([bx0 + bw * th, by0 - 2, bx0 + bw * th, by0 + 7], fill=(255, 255, 255, 255), width=1)
    # the droplets
    for dx_, dy_, dz, vx, vy, vz, size in f["drops"]:
        cx, cy = P(dx_, dy_, dz); sxv, syv = vx, -vy + vz; ln = min(0.17, max(0.035, math.hypot(sxv, syv) * 0.022)) * PX; size = max(0.045, size)
        im = Image.new("RGBA", (max(2, int(ln)), max(2, int(size * PX))), (122, 12, 20, 255)); paste(cv, im, cx, cy, -math.degrees(math.atan2(syv, sxv)) * -1 if False else math.degrees(math.atan2(-syv, sxv)))
    # tracers, muzzle flashes, hit puffs
    for tr in [q for q in tracers if t - q[0] < 0.07]:
        a, b = P(tr[1], tr[2], 0.5), P(tr[3], tr[4], 0.5); g.line([a, b], fill=(255, 238, 170, 200), width=2)
    for mz in [q for q in muzzles if t - q[0] < 0.07]:
        ang = math.degrees(math.atan2(-(mz[5] - mz[3]), mz[4] - mz[2])); x0, y0 = P(mz[2], mz[3], 0.45)
        mx, my = x0 + math.cos(math.radians(ang)) * 0.8 * PX, y0 - math.sin(math.radians(ang)) * 0.8 * PX
        spr = MUZ[int(t * 30) % 2]; paste(cv, spr.resize((spr.width * Z, spr.height * Z), Image.NEAREST), mx, my, ang)
    for pf in [q for q in puffs if t - q[0] < 0.2]:
        fi = min(2, int((t - pf[0]) / 0.07)); spr = (SPARK if pf[3] == 1 else BLOODP)[fi]; cx, cy = P(pf[1], pf[2], 0.55); paste(cv, spr.resize((spr.width * Z * 2, spr.height * Z * 2), Image.NEAREST), cx, cy)
    g = ImageDraw.Draw(cv)
    g.rectangle([0, 0, CW, 16], fill=(0, 0, 0, 150)); g.text((6, 3), "%s, shot %s with the %s   t=%.1fs   target %d%%   (game sprites, real fight logic; NOT Unity)" % ("human boss (Visor)" if who == "boss" else "ordinary human", DIR, d.get("gunname", d["gun"]), t, round(f["hp"] * 100)), fill=(255, 255, 255, 255), font=FONT)
    out_frames.append(cv.convert("RGB"))
os.makedirs(os.path.dirname(os.path.abspath(outb)), exist_ok=True)
p = [im.convert("P", palette=Image.ADAPTIVE, colors=128) for im in out_frames]; p[0].save(outb + ".gif", save_all=True, append_images=p[1:], duration=33, loop=0, optimize=False)
tmp = outb + "_frames"; os.makedirs(tmp, exist_ok=True)
for k, im in enumerate(out_frames): im.save(os.path.join(tmp, "f_%04d.png" % k))
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", "30", "-i", os.path.join(tmp, "f_%04d.png"), "-pix_fmt", "yuv420p", "-vf", "pad=ceil(iw/2)*2:ceil(ih/2)*2", outb + ".mp4"])
for fn in os.listdir(tmp): os.remove(os.path.join(tmp, fn))
os.rmdir(tmp); print("ok", len(out_frames), "frames")
