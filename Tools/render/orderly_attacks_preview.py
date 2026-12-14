"""Orderly attack preview: draws the REAL hazard geometry the game computes (harness command `orderlyhaz`), top-down.
python3 Tools/render/orderly_attacks_preview.py orderly.json out.gif   (make the json: dotnet /tmp/test.dll orderlyhaz orderly.json)"""
import json, math, sys
from PIL import Image, ImageDraw, ImageFont
d = json.load(open(sys.argv[1])); S = 34; W, H = 14, 7; PW, PH = W * S, H * S + 26
COL = {"telegraph": (255, 240, 200), "danger": (230, 40, 40), "recovery": (120, 120, 120)}
def panel(m, i):
    fr = m["frames"][min(i, len(m["frames"]) - 1)]; im = Image.new("RGBA", (PW, PH), (24, 26, 28, 255)); dr = ImageDraw.Draw(im, "RGBA")
    cx, cy = m["frames"][0]["boss"]; ox, oy = cx - (W - 2.5), cy - H / 2
    P = lambda x, y: ((x - ox) * S, (y - oy) * S + 26)
    for gx in range(W + 1): dr.line([P(ox + gx, oy), P(ox + gx, oy + H)], fill=(40, 42, 44, 255))
    for gy in range(H + 1): dr.line([P(ox, oy + gy), P(ox + W, oy + gy)], fill=(40, 42, 44, 255))
    for z in fr["hz"]:
        c = COL[z["state"]]; a = int(40 + 90 * z["k"]) if z["state"] == "telegraph" else (190 if z["state"] == "danger" else 60); fill = c + (a,); line = c + (255,)
        if z["shape"] == 0:
            (x0, y0), (x1, y1) = z["a"], z["b"]; L = math.hypot(x1 - x0, y1 - y0) or 1; nx, ny = -(y1 - y0) / L * z["w"] / 2, (x1 - x0) / L * z["w"] / 2
            poly = [P(x0 + nx, y0 + ny), P(x1 + nx, y1 + ny), P(x1 - nx, y1 - ny), P(x0 - nx, y0 - ny)]; dr.polygon(poly, fill=fill, outline=line)
        elif z["shape"] == 1:
            x, y = z["a"]; r = z["r"]; (u0, v0), (u1, v1) = P(x - r, y - r), P(x + r, y + r); dr.ellipse([u0, v0, u1, v1], fill=fill, outline=line)
        elif z["shape"] == 3:
            x, y = z["a"]; r = z["r"]; pts = [P(x, y)] + [P(x + r * math.cos(math.radians(z["ang"] + z["span"] * (k / 20 - .5))), y + r * math.sin(math.radians(z["ang"] + z["span"] * (k / 20 - .5)))) for k in range(21)]; dr.polygon(pts, fill=fill, outline=line)
    bx, by = P(*fr["boss"]); dr.ellipse([bx - 12, by - 12, bx + 12, by + 12], fill=(190, 200, 190, 255), outline=(0, 0, 0, 255))
    px, py = P(*fr["pl"]); dr.ellipse([px - 7, py - 7, px + 7, py + 7], fill=(80, 150, 255, 255), outline=(0, 0, 0, 255))
    states = [z["state"] for z in fr["hz"]]; lab = "BRIGHT: hits now" if "danger" in states else "telegraph: move!" if "telegraph" in states else "recovery: he is open (x2)" if "recovery" in states else ""
    dr.text((6, 6), f'{m["name"]}   t={fr["t"]:.2f}s   {lab}', fill=(255, 255, 255, 255)); return im
n = max(len(m["frames"]) for m in d); cols = 2; rows = (len(d) + 1) // 2; frames = []
for i in range(n):
    sheet = Image.new("RGBA", (PW * cols, PH * rows), (0, 0, 0, 255))
    for k, m in enumerate(d): sheet.paste(panel(m, i), ((k % cols) * PW, (k // cols) * PH))
    frames.append(sheet.convert("P", palette=Image.ADAPTIVE))
frames += [frames[-1]] * 10; frames[0].save(sys.argv[2], save_all=True, append_images=frames[1:], duration=66, loop=0)
# a still: the frame of each move where its hazard is brightest
stills = []
for m in d:
    j = max(range(len(m["frames"])), key=lambda i: sum(1 for z in m["frames"][i]["hz"] if z["state"] == "danger")); stills.append(panel(m, j))
sh = Image.new("RGBA", (PW * cols, PH * rows), (0, 0, 0, 255))
for k, im in enumerate(stills): sh.paste(im, ((k % cols) * PW, (k // cols) * PH))
sh.convert("RGB").save(sys.argv[2].replace(".gif", "_hit.png"))
