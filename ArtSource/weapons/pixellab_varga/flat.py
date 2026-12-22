"""candidate_c.png (Pixel Lab shapes) -> candidate_d.png in the gun pictures' style: 4 flat tones a part, black seams, lit top edges. Free.
py ArtSource/weapons/pixellab_varga/flat.py"""
import os
from collections import Counter
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
K = (0, 0, 0, 255)
RAMPS = {  # dark, mid, base, light: taken from the .45 Service (steel) and the Service Revolver (wood, frame)
    'steel': ('212a33', '35424c', '44545f', '6e8291'),
    'cyl':   ('1d2126', '2e343b', '454d55', '8b98a3'),
    'frame': ('2f2829', '463b3a', '5c4d49', '8a7568'),
    'wood':  ('41211d', '512b25', '5d322b', '7a4438'),
}
PARTS = [  # drawn over one another; everything not listed is 'frame'
    ('steel', [(119, 11), (243, 11), (243, 25), (119, 25)]),                       # barrel
    ('steel', [(119, 25), (192, 25), (192, 33), (119, 33)]),                       # ejector rod housing
    ('cyl',   [(78, 13), (108, 13), (108, 43), (78, 43)]),
    ('wood',  [(0, 103), (0, 92), (20, 62), (38, 46), (50, 42), (62, 43), (62, 62), (52, 65), (46, 76), (46, 103)]),
]

src = Image.open(os.path.join(D, 'candidate_c.png')).convert('RGBA'); W, H = src.size
px = src.load()
body = {(x, y) for x in range(W) for y in range(H) if px[x, y][3] and px[x, y][:3] != (0, 0, 0)}
label = Image.new('L', (W, H), 0); ld = ImageDraw.Draw(label)
names = ['frame'] + [p[0] for p in PARTS]
for i, (_, poly) in enumerate(PARTS, 1): ld.polygon(poly, fill=i)
part = {q: label.getpixel(q) for q in body}

def around(x, y): return [(x + i, y + j) for j in (-1, 0, 1) for i in (-1, 0, 1)]
for _ in range(2):                                                                   # round off stair noise in the silhouette
    body -= {q for q in body if sum(n in body for n in around(*q)) <= 3}
part = {q: part[q] for q in body}

out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
def edge_at(q, dx, dy, depth): return any(part.get((q[0] + dx * k, q[1] + dy * k)) != part[q] for k in range(1, depth + 1))
for q in body:                                                                       # flat fill and the pictures' bevel: lit top/left, shaded bottom/right
    r = RAMPS[names[part[q]]]; colour = c(r[2])
    if edge_at(q, 0, 1, 4): colour = c(r[1])
    if edge_at(q, 0, 1, 2) or edge_at(q, 1, 0, 2): colour = c(r[0])
    if edge_at(q, 0, -1, 2) or edge_at(q, -1, 0, 1): colour = c(r[3])
    if any(n in part and part[n] > part[q] for n in ((q[0] + 1, q[1]), (q[0] - 1, q[1]), (q[0], q[1] + 1), (q[0], q[1] - 1))): colour = K
    out.putpixel(q, colour)
for q in [(x, y) for x in range(W) for y in range(H) if (x, y) not in body]:
    if any(n in body for n in ((q[0] + 1, q[1]), (q[0] - 1, q[1]), (q[0], q[1] + 1), (q[0], q[1] - 1))): out.putpixel(q, K)

d = ImageDraw.Draw(out); S, C, F, Wd = RAMPS['steel'], RAMPS['cyl'], RAMPS['frame'], RAMPS['wood']
def line(pts, col, width=1): d.line(pts, fill=c(col) if col else K, width=width)
line([(121, 16), (237, 16)], S[3]); line([(121, 20), (237, 20)], S[1])                 # barrel reflection and belly
line([(120, 24), (190, 24)], None)                                                     # barrel / ejector seam
d.rectangle((171, 30, 180, 32), fill=K); line([(172, 30), (179, 30)], S[3])            # ejector button
for y in (17, 27):                                                                     # two flutes
    d.rounded_rectangle((86, y, 107, y + 7), 3, fill=c(C[0]), outline=K); line([(89, y + 6), (106, y + 6)], C[3]); line([(89, y + 1), (106, y + 1)], C[1])
for y in (20, 31): d.rectangle((80, y, 82, y + 3), fill=K)                             # bolt notches
d.arc((63, 18, 79, 50), 280, 80, fill=K)                                               # loading gate
for x, y in [(68, 47), (100, 50), (70, 32)]:                                           # screws
    d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=c(F[3]), outline=K); line([(x - 1, y + 1), (x + 1, y - 1)], None)
line([(112, 14), (112, 45)], None); line([(113, 15), (113, 44)], F[3])
d.ellipse((27, 68, 34, 75), fill=c(F[2]), outline=K); d.point((29, 70), fill=c(F[3]))  # grip screw
line([(48, 47), (38, 52), (30, 60), (22, 72), (16, 86), (12, 97)], Wd[3], 2)           # grip highlight
# trigger guard and trigger, redrawn whole: the thin ring breaks up under the bevel
for x in range(62, 96):
    for y in range(58, 76): out.putpixel((x, y), (0, 0, 0, 0))
ring = [(65, 56), (66, 66), (70, 71), (75, 73), (84, 73), (90, 69), (93, 63), (93, 56)]
d.line(ring, fill=K, width=5, joint='curve'); d.line(ring, fill=c(F[2]), width=3, joint='curve'); line([(70, 70), (75, 72), (84, 72), (89, 69)], F[3])
trig = [(75, 56), (75, 62), (77, 66), (81, 68)]
d.line(trig, fill=K, width=4, joint='curve'); d.line(trig, fill=c(F[2]), width=2)
line([(63, 56), (96, 56)], None)
out.save(os.path.join(D, 'candidate_d.png'))

ref = Image.open(os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons', 'weapon_HaldenServiceRevolver_hd.png')).convert('RGBA')
sheet = Image.new('RGBA', (W * 5 + ref.width * 5 + 40, max(H, ref.height) * 5 + 40), (27, 29, 31, 255)); d = ImageDraw.Draw(sheet)
d.text((10, 8), 'recoloured candidate', fill=(184, 188, 192), font_size=20); d.text((W * 5 + 30, 8), 'existing Halden Service', fill=(184, 188, 192), font_size=20)
sheet.alpha_composite(out.resize((W * 5, H * 5), 0), (0, 40)); sheet.alpha_composite(ref.resize((ref.width * 5, ref.height * 5), 0), (W * 5 + 30, 40))
sheet.save(os.path.join(D, 'candidate_d_preview.png'))
