# 2026-12-16 (Yan: "yeah, choir next"): the ordinary Choir (ChoirSong.cs + MutantAttack's "grab") built from the BOSS's own Pixel Lab clips, like ferryman_lurk_build.py:
# Assets/Resources/Sprites/Mutants/anim/boss_choir_<clip>.bytes (256x152 cells facing left). Every frame: area-averaged down by one factor (the body 96 px wide), one palette from the idle frames,
# a dark outline, flipped to face right, the canvas cut at the feet line (its bottom row is the ground line the pivot counts from: 16 px above it).
#   mutant_hd_choir.png        idle 0 (the stand; the hit profile is cut from it)
#   anim/choir_walk.bytes      the boss walk, 8 frames (MutantWalk)
#   anim/choir_grab.bytes      the boss "grasp", 13 frames, contact = frame 6 (MutantAttackData["Choir"]["grab"])
#   anim/choir_sing.bytes      the boss "note" (every mouth opens), 13 frames: the song (ChoirSong.Frame loops its open frames)
#   anim/choir_death.bytes     the boss death, 13 frames (ChoirSong.DeathFrame)
#   python3 ArtSource/choir_build.py   (also mutants_anim/lurker_choir/choir_preview.gif / .png and choir_anims.json)
import os, json
import numpy as np, cv2
from PIL import Image, ImageDraw
from scipy import ndimage
HERE = os.path.dirname(os.path.abspath(__file__)); GAME = os.path.join(HERE, "..", "Assets", "Resources", "Sprites", "Mutants"); ANIM = os.path.join(GAME, "anim")
OUT = os.path.join(HERE, "mutants_anim", "lurker_choir"); os.makedirs(OUT, exist_ok=True)
CLIPS = {"idle": 8, "walk": 8, "grasp": 13, "note": 13, "death": 13}
MS = {"grasp": [110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171], "note": [110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173],
      "death": [124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175], "walk": [110] * 8}      # BossArt.cs's timings
WIDE = 96; DARK = np.array([22, 16, 18])


def clip(name):
    s = np.array(Image.open(os.path.join(ANIM, f"boss_choir_{name}.bytes")).convert("RGBA")); w = s.shape[1] // CLIPS[name]
    return [s[:, i * w:(i + 1) * w] for i in range(CLIPS[name])]


RAW = {k: clip(k) for k in CLIPS}
a0 = RAW["idle"][0]; ys, xs = np.where(a0[..., 3] > 0); F = WIDE / (xs.max() - xs.min() + 1)
FEET = int(round((ys.max() + 1) * F))


def shrink(a):
    al = a[..., 3].astype(np.float32) / 255; h, w = al.shape; nw, nh = round(w * F), round(h * F)
    pm = cv2.resize(a[..., :3].astype(np.float32) * al[..., None], (nw, nh), interpolation=cv2.INTER_AREA); m = cv2.resize(al, (nw, nh), interpolation=cv2.INTER_AREA)
    out = np.zeros((nh, nw, 4), np.uint8); out[..., :3] = np.clip(pm / np.maximum(m[..., None], 1e-3), 0, 255); out[..., 3] = (m > 0.45) * 255; return out


SMALL = {k: [shrink(a) for a in v] for k, v in RAW.items()}
PAL = Image.fromarray(np.concatenate([f[..., :3] for f in SMALL["idle"]], axis=1)).quantize(16, method=Image.MEDIANCUT)


def finish(o):
    o = o.copy(); sol = o[..., 3] > 0
    glow = (o[..., 0].astype(int) > 170) & (o[..., 1].astype(int) > 140) & (o[..., 2].astype(int) < 110) & sol   # the idle's yellow eye-lights keep their colour
    q = np.array(Image.fromarray(o[..., :3]).quantize(palette=PAL, dither=Image.NONE).convert("RGB")); o[~glow, :3] = q[~glow]
    rim = sol & ~ndimage.binary_erosion(sol); rr = rim & ~glow; o[rr, :3] = (o[rr, :3] * 0.25 + DARK * 0.75).astype(np.uint8)
    o = o[:FEET]                                                                                      # the canvas ends on the feet line
    return np.ascontiguousarray(o[:, ::-1])                                                          # the clips face left; mutants are drawn facing right


FIN = {k: [finish(f) for f in v] for k, v in SMALL.items()}
W, H = FIN["idle"][0].shape[1], FIN["idle"][0].shape[0]


def strip(cells): return Image.fromarray(np.concatenate(cells, axis=1), "RGBA")


def main():
    Image.fromarray(FIN["idle"][0], "RGBA").save(os.path.join(GAME, "mutant_hd_choir.png"))
    strip(FIN["walk"]).save(os.path.join(ANIM, "choir_walk.bytes"), format="PNG")
    strip(FIN["grasp"]).save(os.path.join(ANIM, "choir_grab.bytes"), format="PNG")
    strip(FIN["note"]).save(os.path.join(ANIM, "choir_sing.bytes"), format="PNG")
    strip(FIN["death"]).save(os.path.join(ANIM, "choir_death.bytes"), format="PNG")
    g = MS["grasp"]; info = {"W": W, "H": H, "pivotY": round(16 / H, 5), "factor": round(F, 4), "grab": {"frames": 13, "contact": 6, "contactMs": sum(g[:6]), "totalMs": sum(g), "ms": g}, "ms": MS}
    json.dump(info, open(os.path.join(OUT, "choir_anims.json"), "w"), indent=1); print(json.dumps({k: info[k] for k in ("W", "H", "pivotY", "factor", "grab")}))
    k = 3; rows = [("walk (8)", FIN["walk"]), ("grab = the boss grasp (13, contact 7th)", FIN["grasp"]), ("song = the boss note (13)", FIN["note"]), ("death (13)", FIN["death"])]
    sh = Image.new("RGBA", (13 * (W * k + 6) + 10, len(rows) * (H * k + 22) + 6), (36, 38, 34, 255)); d = ImageDraw.Draw(sh); y = 4
    for lab, r in rows:
        d.text((6, y), lab, fill=(235, 230, 215, 255)); y += 14; x = 6
        for c in r:
            bg = Image.new("RGBA", (W * k, H * k), (62, 58, 50, 255)); bg.alpha_composite(Image.fromarray(c, "RGBA").resize((W * k, H * k), Image.NEAREST)); sh.alpha_composite(bg, (x, y)); x += W * k + 6
        y += H * k + 8
    sh.save(os.path.join(OUT, "choir_preview.png"))
    seq = [(FIN["walk"][i % 8], 110) for i in range(16)] + [(FIN["note"][i], MS["note"][i]) for i in range(13)] + [(FIN["note"][5 + i % 7], 140) for i in range(10)] + \
          [(FIN["grasp"][i], MS["grasp"][i]) for i in range(13)] + [(FIN["death"][i], MS["death"][i]) for i in range(13)] + [(FIN["death"][-1], 900)]
    frames, durs = [], []
    for c, ms in seq:
        im = Image.new("RGBA", (W * 3 + 16, H * 3 + 16), (62, 58, 50, 255)); im.alpha_composite(Image.fromarray(c, "RGBA").resize((W * 3, H * 3), Image.NEAREST), (8, 8))
        frames.append(im.convert("P", palette=Image.ADAPTIVE)); durs.append(ms)
    frames[0].save(os.path.join(OUT, "choir_preview.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0)


if __name__ == "__main__":
    main()
