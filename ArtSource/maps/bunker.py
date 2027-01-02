"""The Obelisk Deep (2027-01-02, Yan: the obelisks' base, a big bunker under the middle of the Epicenter): a room plan to judge, not game data.
python3 bunker.py OUT.png"""
import sys
from PIL import Image, ImageDraw, ImageFont
S = 11; FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'
F = lambda s, b=False: ImageFont.truetype(FONT % ('-Bold' if b else ''), s)
ROOMS = [   # x, y, w, h (tiles, on a 96 x 72 floor), name, why
    (42, 64, 12, 8, 'Stair Head', 'the only way in, down from the blockhouse'),
    (38, 52, 20, 8, "Pilgrims' Gate", 'a guarded checkpoint behind sandbags'),
    (18, 52, 16, 8, 'Robing Room', 'where they dress; a side way to the dormitories'),
    (6, 36, 20, 12, 'Dormitories', 'where they sleep; quiet if you are'),
    (6, 20, 20, 12, 'Refectory + Kitchen', 'where most of them are at once'),
    (70, 52, 18, 10, 'Armory', 'side room, locked; the key is on the gate sergeant'),
    (34, 24, 28, 22, 'Hymn Hall', 'the middle of it all: the core under a gallery'),
    (70, 34, 20, 12, 'Listening Rooms', 'where people are "converted"'),
    (70, 16, 20, 12, 'Archive', 'who gave them the core: proof about "those"'),
    (38, 8, 20, 10, 'The Wound Shaft', 'a lit pit: they draw the Zone up from here'),
    (6, 4, 22, 10, "Keeper's Sanctum (boss)", 'a Master with the Obelisk Ritual Blade'),
]
WAYS = [(0, 1), (1, 2), (2, 3), (3, 4), (1, 5), (1, 6), (6, 7), (7, 8), (6, 9), (9, 10), (4, 6), (10, 4)]
im = Image.new('RGB', (96 * S + 700, 72 * S + 150), (22, 23, 20)); d = ImageDraw.Draw(im)
d.text((30, 20), 'THE OBELISK DEEP (under the middle of the Epicenter)', font=F(32, True), fill=(245, 242, 230))
d.text((30, 64), 'A room plan, 96 x 72 tiles, one floor. Nothing in the game changed.', font=F(18), fill=(190, 188, 178))
P = lambda x, y: (30 + x * S, 110 + y * S)
mid = lambda r: P(r[0] + r[2] / 2, r[1] + r[3] / 2)
d.rectangle([*P(0, 0), *P(96, 72)], fill=(52, 50, 46))
for a, b in WAYS:
    (ax, ay), (bx, by) = mid(ROOMS[a]), mid(ROOMS[b])
    d.line([(ax, ay), (ax, by), (bx, by)], fill=(176, 164, 130), width=3 * S, joint='curve')
for i, (x, y, w, h, name, why) in enumerate(ROOMS, 1):
    d.rectangle([*P(x, y), *P(x + w, y + h)], fill=(138, 132, 118) if 'boss' not in name else (150, 92, 80), outline=(20, 18, 14), width=4)
    cx, cy = mid((x, y, w, h)); d.ellipse([cx - 17, cy - 17, cx + 17, cy + 17], fill=(245, 242, 230), outline=(0, 0, 0), width=3)
    d.text((cx, cy), str(i), font=F(19, True), fill=(16, 16, 12), anchor='mm')
    ty = 118 + (i - 1) * 62
    d.text((96 * S + 70, ty), f'{i}. {name}', font=F(20, True), fill=(245, 242, 230)); d.text((96 * S + 100, ty + 28), why, font=F(16), fill=(190, 188, 178))
im.save(sys.argv[1]); print('ok')
