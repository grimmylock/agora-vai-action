"""Roll Out preview from the harness's real numbers (`dotnet /tmp/test.dll rollframes roll.json`: a Professional dives, presses Space
0.2 s before landing, rolls). Drawn like TacticalGridView does (turn, squash, lift, shadow on the ground) on three real armor sprites
from armor_atlas.png. No held gun, no world render (flat ground), real time (no bullet time).
  python3 Tools/render/roll_anim.py roll.json out_dir   -> roll_preview.gif + roll_strip.png"""
import json, math, os, sys
from PIL import Image, ImageDraw, ImageFont
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
frames = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(out, exist_ok=True)
atlas = Image.open(os.path.join(R, "Assets/Resources/Sprites/armor_atlas.png")).convert("RGBA")
def cell(i): return atlas.crop((i % 16 * 16, i // 16 * 16, i % 16 * 16 + 16, i // 16 * 16 + 16))
ARMORS = [(30, "Leather Jacket"), (60, "armor 60"), (100, "armor 100")]
S, W, H = 5, 9, 3
font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 18)
def draw(body, dx, dy, lift, tilt, sx, sy, shadow, ox=1.0):
    img = Image.new("RGBA", (W * 16, H * 16), (74, 66, 54, 255)); d = ImageDraw.Draw(img)
    for x in range(0, W * 16, 16): d.line((x, 0, x, H * 16), fill=(66, 59, 48, 255))
    gx, gy = (ox + dx) * 16, 1.5 * 16
    feet = 7 * (1 - sy) * math.cos(math.radians(tilt)); cy = gy - lift * 16 + feet
    sw, sh = max(1, round(12 * shadow)), max(1, round(4 * shadow)); shy = gy + 7 * math.cos(math.radians(tilt))
    d.ellipse((gx - sw / 2, shy - sh / 2, gx + sw / 2, shy + sh / 2), fill=(40, 34, 28, 255))
    b = body.resize((max(1, round(16 * sx * 4)), max(1, round(16 * sy * 4))), Image.NEAREST).rotate(tilt, resample=Image.NEAREST, expand=True)
    b = b.resize((max(1, round(b.width / 4)), max(1, round(b.height / 4))), Image.NEAREST)
    img.alpha_composite(b, (round(gx - b.width / 2), round(cy - b.height / 2)))
    return img.resize((img.width * S, img.height * S), Image.NEAREST)
def panes(f): return [draw(cell(i), *f[1:8]) for i, _ in ARMORS]
def stack(ps, label):
    w = ps[0].width; im = Image.new("RGBA", (w, sum(p.height for p in ps) + 36), (24, 26, 28, 255))
    y = 36
    for p in ps: im.alpha_composite(p, (0, y)); y += p.height
    ImageDraw.Draw(im).text((8, 6), label, font=font, fill=(235, 220, 140)); return im
gif, t, end = [], 0.0, frames[-1][0]
while t <= end:
    f = min(frames, key=lambda r: abs(r[0] - t))
    ph = "crouch" if t < .1 else "dive" if t < .35 else "Space, late in the fall" if t < .55 else "ROLL (first 0.15 s untouchable)" if t < .85 else "up and moving"
    gif.append(stack(panes(f), f"{t:0.2f} s  {ph}").convert("P", palette=Image.ADAPTIVE, colors=128)); t += 1 / 30
gif[0].save(os.path.join(out, "roll_preview.gif"), save_all=True, append_images=gif[1:], duration=33, loop=0, disposal=2)
keys = [0.0, 0.1, 0.25, 0.4, 0.55, 0.62, 0.7, 0.78, 0.85, 0.95]
cs = [stack(panes(min(frames, key=lambda r: abs(r[0] - k))), f"{k:.2f} s") for k in keys]
w, h = cs[0].size; strip = Image.new("RGBA", (w * 5 + 40, h * 2 + 10), (24, 26, 28, 255))
for i, c in enumerate(cs): strip.alpha_composite(c, (i % 5 * (w + 10), i // 5 * (h + 10)))
strip.save(os.path.join(out, "roll_strip.png"))
