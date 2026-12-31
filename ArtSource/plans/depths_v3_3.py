#!/usr/bin/env python3
"""The plan (2026-12-31, Yan: "arena should be remade just like the orderlies was, to fit the fight"): the eel's arena, Depths level 3, made from today's (depths_v2_plans.l3). Writes depths_v3_3.txt; --write puts it into the game (LabPlans, TierDungeons.Sump.cs). Pictures: ../blender/rooms/sump.py.
What moves: the way in goes to the north-west corner (booth -> generator room -> ledge -> 2 wide gantry), the north side is open water under a high pit wall (▓, 4 rows, you see over it from the booth) with two outfall mouths (◯, 3 x 3), the middle
is 2 x 1 (the pump 6 and the valve). What stays: the 21 x 13 floor, the four poles, the ring, the pump key, the lift, the bottom, map size.   python3 ArtSource/plans/depths_v3_3.py [picture.png | --write]"""
import sys
from depths_v2_plans import l3, write, load, reach, WALK
CX, CY, CW, CH = 17, 21, 21, 13                                             # the floor (EelArena.Origin = its north-west tile)
old = l3.rows()
l3.rect(14, 11, 28, 1, "#"); l3.put(27, 10, "n"); l3.rect(2, 12, 52, 7, "W")   # ledge, door and gantry of today go
l3.rect(17, 11, 25, 4, "▓")                                                 # the high pit wall
for x in (20, 32): l3.rect(x, 12, 3, 3, "◯")                                # outfalls, their mouths over the water
l3.put(9, 11, "D"); l3.rect(3, 12, 14, 2, ","); l3.rect(15, 14, 2, 5, "=")  # the door out of the generator room, the ledge, the gantry on the ring's corner
l3.rect(26, 27, 3, 2, ","); l3.put(27, 27, "6"); l3.put(28, 27, "Π")        # the middle, 2 x 1
clear = lambda x0, y0, x1, y1: [l3.put(x, y, ",") for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if l3.g[y][x] in "mpbeiodcu]*"]
clear(3, 3, 12, 10); clear(15, 3, 40, 9); clear(43, 3, 52, 10); clear(8, 43, 47, 45)     # what stands in the rooms is a list of its own now, below
PIECES = []                                                                 # (x, y, wide, deep, tile type, look): what blocks; every look here has a picture baked into its tiles
def piece(x, y, w, h, kind, look): PIECES.append((x, y, w, h, kind, look))
for y in (17, 23, 29, 35): piece(3, y, 2, 2, "HardCover", "pit_pump")       # four drowned pumps along the west wall
piece(48, 14, 5, 2, "HardCover", "pit_crane"); piece(55, 24, 1, 6, "HardCover", "pit_rack")      # the fallen crane; the rack before the drain
piece(4, 4, 3, 2, "HardCover", "pit_genset"); piece(9, 3, 2, 1, "HardCover", "pit_fuel"); piece(12, 3, 1, 2, "HardCover", "pit_board"); piece(3, 7, 2, 1, "ScatterCover", "pit_barrels"); piece(12, 7, 1, 1, "ScatterCover", "pit_crates")
piece(19, 7, 4, 1, "HardCover", "pit_console"); piece(33, 7, 4, 1, "HardCover", "pit_console"); piece(26, 5, 3, 1, "ScatterCover", "pit_table"); piece(20, 3, 3, 1, "HardCover", "pit_panel"); piece(31, 3, 3, 1, "HardCover", "pit_panel"); piece(38, 3, 2, 1, "HardCover", "pit_lockers")
for x in (44, 47, 50): piece(x, 4, 2, 2, "HardCover", "pit_cage")
piece(45, 7, 1, 1, "HardCover", "pit_vat"); piece(49, 7, 1, 1, "HardCover", "pit_vat"); piece(52, 7, 1, 1, "ScatterCover", "pit_crates")
piece(3, 12, 2, 1, "ScatterCover", "pit_crates"); piece(13, 12, 1, 1, "ScatterCover", "pit_barrels"); piece(16, 12, 1, 1, "ScatterCover", "pit_coil")
piece(12, 43, 2, 1, "ScatterCover", "pit_crates"); piece(31, 44, 4, 2, "HardCover", "pit_boat"); piece(40, 43, 2, 1, "ScatterCover", "pit_barrels")
for x, y, look in [(20, 5, "light"), (36, 5, "light"), (7, 7, "light"), (47, 7, "light"), (6, 12, "light"), (17, 21, "redlight"), (37, 21, "redlight"), (17, 33, "redlight"), (37, 33, "redlight"), (9, 43, "redlight"), (47, 43, "redlight"), (21, 6, "blood"), (32, 6, "blood")]: piece(x, y, 1, 1, "Empty", look)
BLOCK = {(x + i, y + j) for x, y, w, h, k, _ in PIECES if k != "Empty" for i in range(w) for j in range(h)}

write("depths_v3_3.txt", l3)

rows = load("depths_v3_3.txt"); H, W = len(rows), len(rows[0]); at = lambda x, y: rows[y][x] if x < W else "#"; find = lambda c: [(x, y) for y in range(H) for x in range(W) if rows[y][x] == c]
seen = ["".join("#" if (x, y) in BLOCK else c for x, c in enumerate(r)) for y, r in enumerate(rows)]; bad = []      # as you can walk it
r1, r2 = reach(seen, "U", WALK), reach(seen, "U", WALK, "W")
def need(ok, what): print(("ok    " if ok else "FAIL  ") + what); ok or bad.append(what)
need(len(rows) == 48 and all(len(r) == 56 for r in rows), "same map size, 56 x 48")
need(find("Ξ") == [(CX + a, CY + b) for a, b in ((2, 2), (18, 2), (2, 10), (18, 10))], "poles at (2,2) (18,2) (2,10) (18,10): the origin is found as today")
need([p for p in ((x, y) for y in range(CY, CY + CH) for x in range(CX, CX + CW)) if at(*p) not in ",e"] == sorted(find("Ξ") + find("6") + find("Π"), key=lambda p: p[::-1]), "nothing on the floor but the poles and the 2 x 1 middle")
beside = lambda p, r: any((p[0] + a, p[1] + b) in r for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))
need(beside(find("6")[0], r1) and not any(p in r1 for p in find("G") + find("Y")), "the pump is in reach, the bottom and the lift are under water")
need(all(p in r2 for p in find("G") + find("Y") + find("J") + find("K")), "pumped: the bottom, the lift and both caches are open")
lost = [(x, y) for y in range(H) for x in range(W) if (seen[y][x] in WALK or seen[y][x] == "W") and (x, y) not in r2]; need(not lost, f"nothing cut off after the drain {lost[:4]}")
ring = [(x, y) for y in range(CY - 2, CY + CH + 2) for x in range(CX - 2, CX + CW + 2) if at(x, y) == "="]; need(len(ring) == 152, f"the ring is whole, two wide ({len(ring)} tiles)")
def open_water(pts, dx, dy):                                                # the fewest tiles of deep water straight out from a side
    n = []
    for x, y in pts:
        k = 0
        while at(x + dx * (k + 1), y + dy * (k + 1)) == "W" and (x + dx * (k + 1), y + dy * (k + 1)) not in BLOCK: k += 1
        n.append(k)
    return min(n)
w = {"west": open_water([(CX - 2, y) for y in range(CY, CY + CH)], -1, 0), "east": open_water([(CX + CW + 1, y) for y in range(CY, CY + CH)], 1, 0), "north": open_water([(x, CY - 2) for x in range(CX, CX + CW)], 0, -1), "south": open_water([(x, CY + CH + 1) for x in range(CX, CX + CW)], 0, 1)}
need(w["west"] >= 5 and w["east"] >= 5 and w["north"] >= 3 and w["south"] >= 3, f"open water beyond the grating, whole length of every side: {w}")
need(all(rows[y][x] in ",W" for x, y in BLOCK), "every piece stands on free floor or in the water, none on a mark " + str([(p, rows[p[1]][p[0]]) for p in BLOCK if rows[p[1]][p[0]] not in ",W"])); need(not any(CX - 2 <= x < CX + CW + 2 and CY - 2 <= y < CY + CH + 2 for x, y in BLOCK), "no piece on the deck")
gone = [list(r) for r in seen]
for x, y in ring:
    if not (x <= 16 and y <= 20): gone[y][x] = "W"                          # everything he can break is broken; the 2 x 2 corner at the gantry only bends
g = ["".join(r) for r in gone]; a = reach(g, "U", WALK); need(not beside(find("6")[0], a), "(with every breakable piece gone the floor IS cut off from the gantry: so 3 more tiles only bend)")
for x, y in ((17, 19), (17, 20), (18, 20)): gone[y][x] = "="
g = ["".join(r) for r in gone]; a = reach(g, "U", WALK); need(beside(find("6")[0], a), "with those kept, the way in and out holds however much he breaks")
print("RESULT:", "FAIL" if bad else "PASS")

if "--write" in sys.argv:
    import os, re
    if bad: sys.exit(1)
    P = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Scripts", "GameCore", "TierDungeons."); s = open(P + "LabPlans.cs", encoding="utf-8").read()
    s, k = re.subn(r'(\["sub_station_depths_3"\] = new\[\]\s*\{\n).*?(\n            \},)', lambda m: m.group(1) + "\n".join(f'                "{r}",' for r in rows) + m.group(2), s, count=1, flags=re.S); assert k == 1; open(P + "LabPlans.cs", "w", encoding="utf-8").write(s)
    open(P + "Sump.cs", "w", encoding="utf-8").write("""// Written by ArtSource/plans/depths_v3_3.py --write: what stands in Sub-Station Depths, level 3 (the eel's arena). Do not edit by hand.
namespace GameCore
{
    public static partial class TierDungeons
    {
        internal static readonly (int x, int y, int w, int h, TileType type, string look)[] SumpPieces =
        {
""" + "".join(f'            ({x}, {y}, {w}, {h}, TileType.{k}, "{l}"),\n' for x, y, w, h, k, l in PIECES) + """        };
        static void Sump(TerrainCanvas c) { foreach (var (x, y, w, h, type, look) in SumpPieces) for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) c.Put(x + i, y + j, type, look); }
    }
}
"""); print("written")
elif len(sys.argv) > 1:
    from PIL import Image, ImageDraw, ImageFont
    f = lambda s, b=True: ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf" % ("-Bold" if b else ""), s)
    C = {"#": "#26272b", "▓": "#4b4f57", "◯": "#08080a", "W": "#10202a", "w": "#1d3a44", "=": "#7d8a90", "n": "#7fb4c4", "D": "#b5803c", "Ξ": "#e8b23a", "6": "#c8503c", "Π": "#c8503c", "m": "#56616a", "U": "#74b36a", "Y": "#74b36a", "G": "#c9b98a"}
    def draw(rs, T, d, ox, oy):
        for y, r in enumerate(rs):
            for x, ch in enumerate(r): q = (ox + x * T, oy + y * T, ox + x * T + T - 1, oy + y * T + T - 1); d.rectangle(q, fill=C.get(ch, "#5d6058" if ch in ",epcBdoi*.bu]JK" else "#5d6058"))
    T = 30; im = Image.new("RGB", (W * T + 760, H * T + 90), "#141416"); d = ImageDraw.Draw(im, "RGBA"); ox, oy = 0, 70; draw(rows, T, d, ox, oy); P = lambda x, y: (ox + x * T, oy + y * T)
    def lab(x, y, t, s=19, c="#fff", a="mm"): d.text(P(x, y), t, font=f(s), fill=c, anchor=a, stroke_width=3, stroke_fill="#000")
    d.text((12, 16), "The eel's arena: the plan (no art yet)", font=f(32), fill="#f2ead8")
    for x, y in ((15, 19), (16, 19), (15, 20), (16, 20), (17, 19), (17, 20), (18, 20)): d.rectangle((*P(x, y), *P(x + 1, y + 1)), fill="#b9c4c8", outline="#26272b")
    for x, y in find("Ξ"): d.ellipse((*P(x - 1.6, y - 1.6), *P(x + 2.6, y + 2.6)), outline=(240, 200, 90, 150), width=3); lab(x + .5, y - .5, "pole", 16, "#ffd777")
    # him: a fall from the north, one from the west, the tail out of an outfall
    for (ax, ay), (bx, by), wd in (((28.5, 17.6), (25.5, 25), 2.1), ((13.4, 27.2), (23.2, 28), 2.1), ((33.5, 14.2), (32.5, 19.5), 1.4)): d.line((*P(ax, ay), *P(bx, by)), fill=(70, 160, 190, 120), width=int(wd * T)); d.ellipse((*P(bx - wd * .7, by - wd * .7), *P(bx + wd * .7, by + wd * .7)), fill=(70, 160, 190, 150))
    lab(27.2, 22, "falls from the north", 16, "#a8e4f4"); lab(19.6, 26.9, "falls from the west", 16, "#a8e4f4"); lab(35.6, 17, "tail from a pipe", 16, "#a8e4f4")
    route = [(17.5, 5.5), (13.5, 6.5), (9.5, 6.5), (9.5, 12.8), (16, 12.8), (16, 20.5), (18.5, 22)]; d.line([P(*p) for p in route], fill="#8fe07a", width=5, joint="curve")
    vx, vy = 27.5 - 12.4, 27 - 7; d.rectangle((*P(vx, vy), *P(vx + 24.8, vy + 14)), outline=(255, 255, 255, 170), width=3); lab(39.6, 33.4, "what your screen shows", 15, "#fff", "rm")
    lab(28, 6.6, "Control booth: windows over the pit"); lab(8, 5, "Generator room", 17); lab(48, 7.6, "Cage store"); lab(28.8, 11.6, "high pit wall", 17); lab(21.5, 13.6, "pipe", 17); lab(33.5, 12.9, "pipe", 17)
    lab(10, 15, "ledge and\nwalkway in", 16, "#b8f0a8"); lab(28, 26, "valve", 16, "#ffb0a0"); lab(27.5, 29.4, "Safe floor, 21 x 13"); lab(27.5, 34.9, "live grating, 2 wide: bends and breaks", 17); lab(50.5, 16.7, "fallen crane", 16); lab(6, 26, "drowned\npumps", 16); lab(27.5, 39, "black water: he comes up on all four sides"); lab(27.5, 44, "The bottom: opens when you drain the pit (loot, lift up)", 18); lab(46.5, 27, "drain", 16)
    X = W * T + 30; y = 76
    def para(t, s=20, b=False, c="#d8d4c8", gap=8):
        global y
        line = ""
        for wd in t.split() + [None]:
            if wd is None or d.textlength((line + " " + wd).strip(), font=f(s, b)) > 690: d.text((X, y), line, font=f(s, b), fill=c); y += s + 7; line = wd or ""
            else: line = (line + " " + wd).strip()
        y += gap
    para("Today", 24, True, "#f2ead8"); draw(old, 11, d, X, y); y += 48 * 11 + 22
    para("What changes", 24, True, "#f2ead8")
    for t in ("The way in moves from the middle of the north side to its corner (green line), so he can come up anywhere along the north.", "The north wall comes close: 4 tiles of water, then a high wall with two big pipes. He can come out of them.", "The valve block shrinks from 3 wide and 2 deep to 2 x 1.", "Grating has three looks: whole, bent, gone (black water, broken ends). The 7 pale pieces at the walkway only bend, so nobody gets cut off."): para("- " + t)
    para("What stays", 24, True, "#f2ead8"); para("- Floor size, the four poles, the pump and its key, the loot at the bottom, the lift, saves.")
    para("Three looks of the grating", 24, True, "#f2ead8"); s = 100
    for i, n in enumerate(("whole", "bent", "gone")):
        x0 = X + i * 230; d.rectangle((x0, y, x0 + 2 * s, y + s), fill="#0b161d")
        for k in range(0, 2 * s + 1, 14):
            if i == 0: d.line((x0 + k, y, x0 + k, y + s), fill="#95a2a8", width=4)
            elif i == 1: m = 1 - abs(k - s) / s; d.line((x0 + k, y + 34 * m, x0 + k, y + s - 6 * m), fill="#6f7b81" if m > .4 else "#95a2a8", width=4)
            elif k < 40 or k > 165: d.line((x0 + k, y, x0 + k, y + s), fill="#95a2a8", width=4)
            elif k < 60 or k > 145: d.line((x0 + k, y, x0 + k + 5, y + 22), fill="#8a5a3a", width=4)
        d.rectangle((x0, y, x0 + 2 * s, y + s), outline="#c8c8c8", width=2); d.text((x0 + s, y + s + 16), n, font=f(18), fill="#d8d4c8", anchor="mm")
    im.save(sys.argv[1])
sys.exit(1 if bad else 0)
