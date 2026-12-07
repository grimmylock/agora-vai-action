# Boss art audit contact sheets (2026-12-07): one PNG per boss, a row per clip in Assets/Resources/Sprites/Mutants/anim, up to 7 frames sampled evenly, nearest-neighbour 1x or 0.5x only.
import sys, glob, os
from PIL import Image, ImageDraw
A = "Assets/Resources/Sprites/Mutants/anim/"
OUT = sys.argv[1] if len(sys.argv) > 1 else "/mnt/project-files/boss_audit"
BOSSES = {"pallid_elder": (160,145), "choir": (256,152), "ferryman": (256,176), "grinder": (224,136), "specimen_v2": (152,152), "specimen_eye": (60,68), "orderly": (276,178)}
for key, (w, h) in BOSSES.items():
    clips = sorted(os.path.basename(p)[len("boss_"+key+"_"):-6] for p in glob.glob(A+"boss_"+key+"_*.bytes"))
    clips = [c for c in clips if not c.endswith("_b")] if key == "orderly" else clips
    if key == "specimen_v2": clips = [c for c in clips if not c.startswith("eye")]
    cell = 0.5 if w > 150 else 1
    cw, ch = int(w*cell), int(h*cell); cols = 7; lab = 70
    sheet = Image.new("RGBA", (lab + cols*cw, len(clips)*(ch+4)), (38,40,44,255)); d = ImageDraw.Draw(sheet)
    for r, c in enumerate(clips):
        im = Image.open(A+f"boss_{key}_{c}.bytes").convert("RGBA"); n = im.width // w
        d.text((3, r*(ch+4)+3), f"{c}\n{n} fr", fill=(255,255,255,255))
        idx = sorted(set(round(i*(n-1)/(cols-1)) for i in range(cols))) if n > cols else list(range(n))
        for k, i in enumerate(idx):
            f = im.crop((i*w, 0, (i+1)*w, h)); f = f.resize((cw, ch), Image.NEAREST) if cell != 1 else f
            sheet.alpha_composite(f, (lab + k*cw, r*(ch+4)))
    sheet.convert("RGB").save(f"{OUT}/strips_{key}.png"); print(key, clips, sheet.size)
