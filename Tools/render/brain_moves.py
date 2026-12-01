"""Top-down GIFs of the vat brain's new moves from the harness dump (dotnet /tmp/test.dll brainmoves bm.json): the real move code against a player who stands still.
Plain shapes, not the game's sprites (not Unity).   python3 Tools/render/brain_moves.py bm.json out_dir"""
import json, math, sys, os
from PIL import Image, ImageDraw
d = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(out, exist_ok=True)
S = 22; X0, Y0, X1, Y1 = 69, 161, 92, 179; vx, vy = d['vat']
W, H = int((X1 - X0) * S), int((Y1 - Y0) * S) + 16
def P(x, y): return ((x - X0) * S, (y - Y0) * S + 16)
def draw(fr, title):
    im = Image.new('RGBA', (W, H), (24, 24, 32, 255)); g = ImageDraw.Draw(im, 'RGBA')
    ax, ay = P(vx - 14.5, 162.5); bx, by = P(vx + 5.5, 177.5); g.rectangle([ax, ay, bx, by], fill=(40, 42, 54, 255))
    for c in fr['cones']:
        a, l = c; pts = [P(vx, vy)]
        for k in range(0, 17):
            r = math.radians(a + (k / 16 * 2 - 1) * 22); pts.append(P(vx + math.cos(r) * l, vy + math.sin(r) * l))
        g.polygon(pts, fill=(230, 200, 255, 60), outline=(245, 225, 255, 200))
    for b in fr['bursts']:
        x, y, fired, k = b; cx, cy = P(x, y); R = 1.8 * S
        if fired: g.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(255, 245, 255, 220))
        else: g.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(230, 100, 200, int(30 + 80 * k)), outline=(255, 150 + int(60 * k), 230, 230))
    for q in fr['throws']:
        cx, cy = P(*q); g.rectangle([cx - 8, cy - 8, cx + 8, cy + 8], fill=(150, 110, 70, 255))
    for o in fr['orbs']:
        x, y, k = o; cx, cy = P(x, y)
        if k == 3: g.rectangle([cx - 4, cy - 2, cx + 4, cy + 2], fill=(160, 115, 70, 255))
        elif k == 4: g.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(170, 110, 255, 90), outline=(210, 170, 255, 255))
        else: g.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(200, 140, 255, 255), outline=(255, 255, 255, 255))
    cx, cy = P(vx, vy); g.ellipse([cx - 14, cy - 14, cx + 14, cy + 14], fill=(90, 160, 120, 255), outline=(255, 255, 255, 255))
    px, py = fr['p']; cx, cy = P(px, py); g.ellipse([cx - 7, cy - 7, cx + 7, cy + 7], fill=(255, 220, 90, 255))
    g.text((4, 2), title + '   player hp %d' % fr['hp'], fill=(255, 255, 255, 255)); return im
names = {'spiral_3': 'SPIRAL (last crack: two arms), player stands still', 'close_3': 'CLOSING RING (last crack: two rings), player stands still', 'orbit_3': 'ORBIT AND RELEASE, player stands still',
         'shatter_1': 'COVER SHATTER: the crate is torn up, then bursts at the player', 'scan_3': 'EYE SCAN (last crack: two cones); the marked spot goes off a second after the cone leaves'}
for k, t in names.items():
    fr = d['moves'][k]['frames']; ims = [draw(f, t).convert('P', palette=Image.ADAPTIVE) for f in fr]
    ims[0].save(os.path.join(out, k + '.gif'), save_all=True, append_images=ims[1:], duration=60, loop=0, disposal=2)
print('ok')
