"""2026-12-11: preview of the boss tells that replaced text labels (RT 9mt). NOT a Unity capture: stand-in sprites from Assets/Resources, the game's own numbers
(TacticalGridView.DrawUnit heave/slump, Boss.BreatherSeconds, HudView.Boss pips, Gaunt shield tint, ChoirBoss toll ring). Writes maps/renders/tells/*.
  python3 Tools/render/tells_preview.py"""
import os, math
from PIL import Image, ImageDraw
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); S = os.path.join(R, "Assets/Resources/Sprites"); O = os.path.join(R, "maps/renders/tells"); os.makedirs(O, exist_ok=True)
Z = 8; BG = (38, 36, 34, 255)
verger = Image.open(S + "/armor_unique_verger_coat_x2.png").convert("RGBA").crop((0, 0, 32, 32))
def heave(t): return abs(math.sin(t * 2.2 * math.pi)) ** 3
# --- the breather: 0.4 s standing, 4 s rest (BreatherSeconds), 0.6 s standing again; 12 fps
frames = []; dur = 1000 // 12; T = 5.0; REST0, REST1 = 0.4, 4.4
for i in range(int(T * 12)):
    t = i / 12; im = Image.new("RGBA", (32 * Z * 2, 32 * Z + 70), BG); d = ImageDraw.Draw(im)
    rest = REST0 <= t < REST1; sp = verger; yoff = 0.0; sx = 0.0
    if rest:
        k = 0.10 + 0.03 * heave(t); w = round(32 * (1 + k * 0.4)); h = round(32 * (1 - k)); sp = verger.resize((w, h), Image.NEAREST)   # the squash (feet kept down)
        hv = heave(t); yoff = (0.07 - 0.05 * hv) * 32; sx = 0.012 * math.sin(t * 31) * hv * 32                                          # world offset in tiles x 32 px a tile
    big = sp.resize((sp.width * Z, sp.height * Z), Image.NEAREST); cx = im.width // 2; feet = 32 * Z - 8
    d.ellipse((cx - 14 * Z, feet - 2 * Z, cx + 14 * Z, feet + 3 * Z), fill=(20, 19, 18, 255))
    im.alpha_composite(big, (round(cx - big.width / 2 + sx * Z), round(feet - big.height + yoff * Z)))
    if rest:   # the breath cloud (7x5, bobbing)
        rows = [".kkk...", "kwwwkk.", "kwwwwwk", "kwwwwwk", ".kkkkk."]; by = 10 + round(0.06 * 32 * math.sin(t * 4) * Z / 8)
        for y, row in enumerate(rows):
            for x, c in enumerate(row):
                if c != ".": d.rectangle((cx - 28 + x * 8, by + y * 8, cx - 21 + x * 8, by + y * 8 + 7), fill=(200, 225, 255, 255) if c == "w" else (40, 34, 28, 255))
    # sound lane (annotation only; the game plays boss_wheeze at the start of the rest and boss_inhale 0.5 s before it ends)
    y0 = 32 * Z + 14; d.rectangle((10, y0, im.width - 10, y0 + 14), outline=(90, 86, 80, 255)); px = lambda tt: 10 + (im.width - 20) * tt / T
    d.rectangle((px(REST0), y0 + 2, px(REST0 + 2.45), y0 + 12), fill=(120, 150, 190, 255)); d.rectangle((px(REST1 - 0.5), y0 + 2, px(REST1), y0 + 12), fill=(230, 200, 110, 255))
    d.line((px(t), y0 - 4, px(t), y0 + 18), fill=(255, 255, 255, 255), width=2)
    d.text((10, y0 + 22), "blue: wheeze (2.45 s)   gold: sharp inhale (0.45 s)   preview, not a Unity capture", fill=(190, 185, 175, 255))
    frames.append(im.convert("RGB"))
frames[0].save(O + "/verger_breather.gif", save_all=True, append_images=frames[1:], duration=dur, loop=0)
for n, tt in (("a_standing", 0.1), ("b_heave_in", 1.0), ("c_heave_out", 1.25)): frames[int(tt * 12)].save(O + "/verger_breather_%s.png" % n)
# --- stills: guard pips, the Elder's shield tint, the bell's toll ring
W, H = 1180, 330; st = Image.new("RGBA", (W, H), BG); d = ImageDraw.Draw(st)
d.text((16, 8), "GUARD PIPS (HudView.Boss: 14x5 px, 18 px apart, yellow = parries landed)", fill=(220, 214, 200, 255))
for j, n in enumerate((0, 1, 2)):
    x0, y0 = 16, 30 + j * 62; d.rectangle((x0, y0, x0 + 360, y0 + 14), fill=(60, 52, 44, 255)); d.rectangle((x0 + 2, y0 + 2, x0 + 358, y0 + 12), fill=(20, 18, 18, 255)); d.rectangle((x0 + 2, y0 + 2, x0 + 250, y0 + 12), fill=(184, 48, 42, 255))
    for i in range(4): d.rectangle((x0 + 2 + i * 18, y0 + 16, x0 + 15 + i * 18, y0 + 20), fill=(232, 194, 90, 255) if i < n else (64, 56, 51, 255))
    d.text((x0 + 380, y0), "%d of 4 parries" % n, fill=(190, 185, 175, 255))
g = Image.open(S + "/Mutants/mutant_hd_elder_gaunt.png").convert("RGBA"); d.text((460, 8), "ELDER: horde shield tint (0.35 +/- 0.25 toward 8cd9ff)", fill=(220, 214, 200, 255))
for j, k in enumerate((0, 0.10, 0.60)):
    a = g.split()[3]; rgb = Image.blend(g.convert("RGB"), Image.new("RGB", g.size, (140, 217, 255)), k); im2 = rgb.convert("RGBA"); im2.putalpha(a); im2 = im2.resize((g.width, g.height)); st.alpha_composite(im2, (460 + j * 150, 40))
d.text((460, 180), "none                  low                   high (the pulse)", fill=(190, 185, 175, 255))
b = Image.open(S + "/Mutants/mutant_hd_the_great_bell.png").convert("RGBA"); d.text((16, 200), "GREAT BELL: the toll ring while it swings (radius 16 tiles, scaled down 1:4 here)", fill=(220, 214, 200, 255))
ring = Image.new("RGBA", (W, H), (0, 0, 0, 0)); rd = ImageDraw.Draw(ring); cx, cy, r = 180, 262, 64
for i, a in enumerate((50, 90)):
    rd.ellipse((cx + 330 * i - r, cy - r * 0.8, cx + 330 * i + r, cy + r * 0.8), fill=(214, 222, 235, 36 + i * 40), outline=(230, 236, 245, 200))
st.alpha_composite(ring)
for i in range(2): st.alpha_composite(b.resize((36, 44), Image.NEAREST), (cx + 330 * i - 18, cy - 40))
d.text((cx + 110, 238), "telegraph (fades in 1.2 s)", fill=(190, 185, 175, 255)); d.text((cx + 330 + 110, 238), "then it bites (danger 0.2 s)", fill=(190, 185, 175, 255))
st.convert("RGB").save(O + "/tells_stills.png"); print("ok", O)
