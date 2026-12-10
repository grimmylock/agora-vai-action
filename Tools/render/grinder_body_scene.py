#!/usr/bin/env python3
"""2026-12-10: the Grinder's body (GrinderBody.cs) in its real Gallery, at three moments, from the harness's own geometry:
    dotnet /tmp/test.dll grinderbody /tmp/gb.json; Tools/render/render.sh underground_labyrinth
    python3 Tools/render/grinder_body_scene.py /tmp/gb.json maps/renders/grinder/grinder_body_gallery.png
The map is the renderer's (16 px a tile, doubled to the game's 32); the body is the game's texture laid along the harness's path, the head turned as CombatFxView.GrinderBody.cs does.
Not a Unity frame: no lighting, no ripple, no hazard markers."""
import sys, os, json, importlib.util
import numpy as np
from PIL import Image, ImageDraw
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
spec = importlib.util.spec_from_file_location("gbt", os.path.join(ROOT, "ArtSource/grinder_body_test.py")); gbt = importlib.util.module_from_spec(spec); spec.loader.exec_module(gbt)
d = json.load(open(sys.argv[1])); out = sys.argv[2]
mp = Image.open(os.path.join(ROOT, "Tools/render/_render/underground_labyrinth.png")).convert("RGBA")
body = np.array(Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/boss_grinder_body.png")).convert("RGBA")); head = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/boss_grinder_head.png")).convert("RGBA")
lx, ly = d["lair"]; X0, Y0, W, H = lx - 22, ly - 15, 45, 30; P = 32
panels = []
for s in d["shots"]:
    img = mp.crop((X0 * 16, Y0 * 16, (X0 + W) * 16, (Y0 + H) * 16)).resize((W * P, H * P), Image.NEAREST); dr = ImageDraw.Draw(img)
    for cx, cy in s["cover"]: dr.rectangle(((cx - X0) * P, (cy - Y0) * P, (cx - X0 + 1) * P - 1, (cy - Y0 + 1) * P - 1), outline=(240, 200, 60, 255))
    pts = [(x - X0, y - Y0) for x, y in s["pts"]]
    u0 = 0; strip = body[:, : max(2, int(round((s["head"] - s["from"]) * P)))]      # u = 0 at the head, by distance
    gbt.lay(strip, pts, img, (0, 0), SCALE=1, HALF=strip.shape[0] // 2)
    gbt.place_head(img, head, pts)
    pl = gbt.player(); px, py = d["player"]; img.alpha_composite(pl, ((px - X0) * P, (py - Y0) * P))
    for hx, hy in d["holes"]: dr.ellipse(((hx - X0) * P + 4, (hy - Y0) * P + 4, (hx - X0 + 1) * P - 4, (hy - Y0 + 1) * P - 4), outline=(200, 80, 60, 255), width=2)
    dr.rectangle((0, 0, img.width, 20), fill=(20, 20, 22, 255)); dr.text((6, 4), s["name"] + ("   (yellow squares: the low-wall tiles)" if s["cover"] else "") + "   red rings: the 8 burrow holes", fill=(235, 225, 205))
    panels.append(img)
o = Image.new("RGBA", (panels[0].width, sum(p.height for p in panels)), (20, 20, 22, 255)); y = 0
for p in panels: o.paste(p, (0, y)); y += p.height
os.makedirs(os.path.dirname(out), exist_ok=True); o.save(out); print(out, o.size)
