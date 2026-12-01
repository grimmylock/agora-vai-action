"""Blood slice preview: a shot into a man at 42 % health in front of a wall (frame 10), then he walks away dripping, then a second hit (frame 220). From the real Blood.cs logic (dotnet /tmp/test.dll bloodslice bs.json),
drawn as plain shapes in two views (top-down and from the side), NOT Unity.   python3 Tools/render/blood_slice.py bs.json out.gif"""
import json, sys
from PIL import Image, ImageDraw
d = json.load(open(sys.argv[1])); px, py = d['px'], d['py']; fr = d['frames']
S = 52; X0, X1 = px - 4, px + 8; Y0, Y1 = py - 4, py + 4
W = (X1 - X0) * S; H1 = (Y1 - Y0) * S; H2 = int(2.0 * S)
def top(x, y): return ((x - X0) * S, (y - Y0) * S + 18)
def side(x, z): return ((x - X0) * S, H1 + 36 + int(1.7 * S) - z * S)
frames = []
for i, f in enumerate(fr):
    im = Image.new('RGBA', (W, H1 + H2 + 60), (24, 24, 32, 255)); g = ImageDraw.Draw(im, 'RGBA')
    g.text((4, 3), 'TOP VIEW   (shot at frame 10, walks away, hit again at 220)   t=%.1fs' % (i * 0.03), fill=(255, 255, 255, 255))
    g.rectangle([top(X0, Y0)[0], top(X0, Y0)[1], top(X1, Y1)[0], top(X1, Y1)[1]], fill=(44, 46, 58, 255))
    g.rectangle([top(px + 5, Y0)[0], top(px + 5, Y0)[1], top(px + 6, Y1)[0], top(px + 6, Y1)[1]], fill=(96, 98, 110, 255))
    g.rectangle([top(px + 3, py - 2)[0], top(px + 3, py - 2)[1], top(px + 4, py - 1)[0], top(px + 4, py - 1)[1]], fill=(120, 90, 60, 255))
    g.text((4, H1 + 22), 'SIDE VIEW (x across, height up)', fill=(255, 255, 255, 255))
    g.line([side(X0, 0), side(X1, 0)], fill=(120, 120, 130, 255)); g.rectangle([side(px + 5, 1.7)[0], side(px + 5, 1.7)[1], side(px + 6, 0)[0], side(px + 6, 0)[1]], fill=(96, 98, 110, 255))
    for s in f['stains']:
        x, y, z, wall, size = s; r = max(2, size * S * 0.9)
        cx, cy = top(x, y); g.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(130, 18, 24, 230 if wall else 190))
        if wall: sx, sy = side(x, z); g.ellipse([sx - r, sy - r, sx + r, sy + r], fill=(150, 20, 28, 240))
        else: sx, sy = side(x, 0); g.ellipse([sx - r, sy - r * 0.4, sx + r, sy + r * 0.4], fill=(130, 18, 24, 190))
    ux, uy = f['u']; cx, cy = top(ux, uy); g.ellipse([cx - 9, cy - 9, cx + 9, cy + 9], fill=(230, 200, 90, 255)); sx, sy = side(ux, 0); g.rectangle([sx - 8, sy - 1.0 * S, sx + 8, sy], fill=(230, 200, 90, 255))
    for x, y, z in f['drops']:
        cx, cy = top(x, y); g.ellipse([cx - 3, cy - 3, cx + 3, cy + 3], fill=(235, 40, 50, 255)); sx, sy = side(x, z); g.ellipse([sx - 3, sy - 3, sx + 3, sy + 3], fill=(235, 40, 50, 255))
    frames.append(im.convert('RGB').convert('P', palette=Image.ADAPTIVE))
frames[0].save(sys.argv[2], save_all=True, append_images=frames[1:], duration=40, loop=0)
print('ok', len(frames))
