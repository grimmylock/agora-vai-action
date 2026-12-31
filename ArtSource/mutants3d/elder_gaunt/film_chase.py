"""The Elder hunting a player in his cavern, from what the game's own code does (dotnet /tmp/test.dll elderchase <file.bin>). Fixed camera, real speed, 25 pictures a second; the fight's floor marks and effects are not drawn.
python3 film_chase.py <file.bin> <cavern.png, 16 px a tile> <out folder> [strip]"""
import sys, os, struct
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
A, FL, OUT, *R = sys.argv[1:]; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE + '/..']; import live_show as L
U = 66; CX, CY = 12, 7; VX, VY, VW, VH = 4, 1, 17, 12.5; SEE = 11, 7.8; F = ImageFont.load_default(18); SKIN = np.array(Image.open(HERE + '/../../../Assets/Resources/Models/live_elder_gaunt_skin.bytes').convert('RGB').resize((256, 256), 4)); floor = Image.open(FL).convert('RGB').resize((26 * U, 14 * U), 0).crop((int(VX * U), int(VY * U), int((VX + VW) * U), int((VY + VH) * U))).point(lambda z: min(255, int(z * 1.35))); D0 = ImageDraw.Draw(floor); [D0.rectangle(tuple(int(q * U) for q in (a - VX, b - VY, c - VX, d - VY)), fill=(13, 12, 13)) for a, b, c, d in ((0, 0, CX - 6, 14), (CX + 7, 0, 26, 14), (0, 0, 26, CY - 4), (0, CY + 5, 26, 14))]          # the walls he can hit
CAM = {}
def read():
    b = np.memmap(A, np.uint8, 'r'); at = 0; out = []
    while at < len(b): last = bool(b[at]); n = int(b[at + 1]); name = bytes(b[at + 2:at + 2 + n]).decode(); at += 2 + n; *q, t = struct.unpack('<4fi', bytes(b[at:at + 20])); out.append((last, name, q, at + 20, t)); at += 20 + t * 16
    return b, out
B, FILM = read(); SAY = {'': 'hunting', 'combo2': 'two claws', 'combo4': 'four blows', 'roar': 'ROAR', 'rise': 'rising', 'crouch': 'about to charge', 'run': 'CHARGE', 'crash': 'into the wall', 'smash': 'through', 'pound': 'double ring', 'rake': 'bone rake', 'scream': 'the call'}
def cams():
    c = None; k = None
    for i, (last, _, (px, py, x, y), _, _) in enumerate(FILM):
        want = np.array([(px + x) / 2 + CX - VX, (py + y) / 2 + CY - VY]); c = want if last != k or c is None else c + (want - c) * .06; k = last; CAM[i] = np.clip(c, (SEE[0] / 2, SEE[1] / 2), (VW - SEE[0] / 2, VH - SEE[1] / 2))
def frame(i):
    last, name, (px, py, x, y), at, n = FILM[i]; im = floor.copy(); to = lambda x, y: ((x + CX - VX) * U, (y + CY - VY) * U); gx, gy = to(x, y + L.GROUND); mx, my = to(px, py + .45); D = ImageDraw.Draw(im, 'RGBA'); D.ellipse((gx - 74, gy - 24, gx + 74, gy + 24), fill=(0, 0, 0, 90)); D.ellipse((mx - 18, my - 7, mx + 18, my + 7), fill=(0, 0, 0, 90)); man = L.MAN.resize((U, U), 0)
    if my < gy: im.paste(man, (int(mx - U / 2), int(my - U * .97)), man)
    t = np.frombuffer(B, '<f4', n * 4, at).reshape(-1, 3, 4); s = 2; lo = np.floor(t[..., :2].min((0, 1)) * U).astype(int) - 2; hi = np.ceil(t[..., :2].max((0, 1)) * U).astype(int) + 2; w, h = (hi - lo); big = np.zeros((h * s, w * s, 4), np.uint8); P = np.stack([(t[..., 0] * U - lo[0]) * s, (hi[1] - t[..., 1] * U) * s], -1); N = len(SKIN)
    for p, uv in zip(P, t[..., 2:]):
        a, b, c = p; r = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if abs(r) < 1e-6: continue
        x0, y0 = np.floor(p.min(0)).astype(int); x1, y1 = np.ceil(p.max(0)).astype(int) + 1; yy, xx = np.mgrid[y0:y1, x0:x1] + .5; u = ((b[0] - xx) * (c[1] - yy) - (c[0] - xx) * (b[1] - yy)) / r; v = ((c[0] - xx) * (a[1] - yy) - (a[0] - xx) * (c[1] - yy)) / r; q = 1 - u - v; Y, X = np.nonzero((u >= 0) & (v >= 0) & (q >= 0))
        if len(Y): T = u[Y, X, None] * uv[0] + v[Y, X, None] * uv[1] + q[Y, X, None] * uv[2]; big[Y + y0, X + x0, :3] = SKIN[np.clip(((1 - T[:, 1]) * N).astype(int), 0, N - 1), np.clip((T[:, 0] * N).astype(int), 0, N - 1)]; big[Y + y0, X + x0, 3] = 255
    e = Image.fromarray(big, 'RGBA').resize((int(w), int(h)), 1); im.paste(e, (int(gx + lo[0]), int(gy - hi[1])), e)
    if my >= gy: im.paste(man, (int(mx - U / 2), int(my - U * .97)), man)
    cx, cy = CAM[i]; im = im.crop((int((cx - SEE[0] / 2) * U), int((cy - SEE[1] / 2) * U), int((cx - SEE[0] / 2) * U) + int(SEE[0] * U), int((cy - SEE[1] / 2) * U) + int(SEE[1] * U))); D = ImageDraw.Draw(im)
    D.text((10, 8), SAY.get(name, name) + (' (enraged)' if last and not name else ''), fill=(255, 235, 170), font=F); return im
cams()
if __name__ == '__main__':
    with Pool(4) as Q:
        if R: t0 = float(R[1]) if len(R) > 1 else 0; ids = [int(t0 * 25) + 3 * i for i in range(40)] if t0 or len(R) > 1 else list(range(0, len(FILM), len(FILM) // 40))[:40]; S = Q.map(frame, ids, 4); o = Image.new('RGB', (8 * 330, 5 * 234)); [o.paste(q.resize((330, 234), 1), (i % 8 * 330, i // 8 * 234)) for i, q in enumerate(S)]; o.save(OUT + '/chase_strip.png')
        else:
            for k in (0, 1): S = Q.map(frame, [i for i, f in enumerate(FILM) if f[0] == bool(k)], 4); S = S; S = [q.resize((q.width * 5 // 6, q.height * 5 // 6), 1) for q in S]; pal = S[40].quantize(110, method=2); S = [q.quantize(palette=pal, dither=0) for q in S]; S[0].save(f'{OUT}/elder_chase_{k + 1}.gif', save_all=True, append_images=S[1:], duration=40, loop=0, optimize=False)
