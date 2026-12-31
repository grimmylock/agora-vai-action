"""The Elder's moves at their fullest wind-up, side by side, from what the game's own code builds (dotnet /tmp/test.dll elderposes <file.bin>): in plain black from the side, a quarter turn, the front and the back, and once painted.
python3 show_windups.py <file.bin> <out.png> [painted]"""
import sys, os, struct
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); RES = HERE + '/../../../Assets/Resources/'; A, OUT, *R = sys.argv[1:]; U = 52; SS = 4; F = ImageFont.load_default(15); G = ImageFont.load_default(18)
LABEL = {'stand': 'standing', 'claw': 'CLAW 1', 'claw left': 'CLAW 2', 'lunge': 'CLAW 3, lunge', 'slam': 'CLAW 4, slam', 'rake': 'BONE RAKE', 'crouch': 'CHARGE', 'pound': 'DOUBLE RING', 'press': 'FLOOR BURST', 'scream': 'CALL: scream', 'point': 'CALL: point', 'roar': 'ROAR', 'crash': 'into the wall', 'smash': 'through a rock', 'rise': 'rising', 'death': 'dead'}
def read():
    b = open(A, 'rb').read(); at = 0; n, k = struct.unpack_from('<ii', b); at = 8; out = []
    for _ in range(n):
        l = b[at]; name = b[at + 1:at + 1 + l].decode(); at += 1 + l; views = []
        for _ in range(k): t, = struct.unpack_from('<i', b, at); views.append(np.frombuffer(b, '<f4', t * 4, at + 4).reshape(-1, 3, 4)); at += 4 + t * 16
        out.append((name, views))
    return out
W, H, FOOT = 250, 300, 50
SKIN = np.array(Image.open(RES + 'Models/live_elder_gaunt_skin.bytes').convert('RGB'))
def black(tr, k=U, w=W, h=H): i = Image.new('L', (w * SS, h * SS), 0); D = ImageDraw.Draw(i); P = tr[..., :2] * (k * SS, -k * SS) + (w * SS / 2, (h - FOOT) * SS); [D.polygon([tuple(q) for q in t], fill=255) for t in P]; return i.resize((w, h), 1)
def paint(tr, k=U, w=W, h=H):
    s = 2; im = np.zeros((h * s, w * s, 4), np.uint8); P = tr[..., :2] * (k * s, -k * s) + (w * s / 2, (h - FOOT) * s); N = len(SKIN)
    for p, uv in zip(P, tr[..., 2:]):
        x0, y0 = np.maximum(np.floor(p.min(0)).astype(int), 0); x1, y1 = np.minimum(np.ceil(p.max(0)).astype(int) + 1, (w * s, h * s)); a, b, c = p; ar = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if x1 <= x0 or y1 <= y0 or abs(ar) < 1e-6: continue
        yy, xx = np.mgrid[y0:y1, x0:x1] + .5; u = ((b[0] - xx) * (c[1] - yy) - (c[0] - xx) * (b[1] - yy)) / ar; v = ((c[0] - xx) * (a[1] - yy) - (a[0] - xx) * (c[1] - yy)) / ar; q = 1 - u - v; on = (u >= 0) & (v >= 0) & (q >= 0); t = np.stack([u[on], v[on], q[on]], 1) @ uv; Y, X = np.nonzero(on); im[Y + y0, X + x0, :3] = SKIN[np.clip(((1 - t[:, 1]) * N).astype(int), 0, N - 1), np.clip((t[:, 0] * N).astype(int), 0, N - 1)]; im[Y + y0, X + x0, 3] = 255
    return Image.fromarray(im, 'RGBA').resize((w, h), 1)
def job(a): n, v, p = a; return paint(ALL[n][1][v]) if p else black(ALL[n][1][v])
ALL = read()
if __name__ == '__main__':
    order = [n for n, _ in ALL]; first = [order.index(q) for q in ('claw', 'claw left', 'lunge', 'slam', 'rake', 'crouch', 'pound', 'press')]; second = [order.index(q) for q in ('scream', 'point', 'roar', 'crash', 'smash', 'rise', 'death', 'stand')]; rows = [('side', 0, 0), ('quarter', 1, 0), ('front', 2, 0), ('back', 3, 0), ('painted', 0, 1)]
    jobs = [(n, v, p) for block in (first, second) for _, v, p in rows for n in block]
    with Pool(4) as Q: S = Q.map(job, jobs)
    HR = 262; o = Image.new('RGB', (70 + 8 * W, 2 * (30 + 5 * HR)), (150, 150, 154)); D = ImageDraw.Draw(o); i = 0
    for b, block in enumerate((first, second)):
        y0 = b * (30 + 5 * HR)
        for r, (t, v, p) in enumerate(rows):
            y = y0 + 30 + r * HR; D.text((6, y + HR // 2), t, fill=(20, 20, 20), font=F)
            for k in range(8): s = S[i]; i += 1; X = 70 + k * W; Y = y + HR - H; o.paste(s, (X, Y), s) if p else o.paste((8, 8, 10), (X, Y), s)
        D.rectangle((0, y0, o.width, y0 + 28), fill=(30, 30, 34)); [D.text((70 + k * W + W // 2 - 5 * len(LABEL[order[n]]), y0 + 5), LABEL[order[n]], fill=(240, 220, 150), font=G) for k, n in enumerate(block)]
    o.save(OUT); print(o.size)
