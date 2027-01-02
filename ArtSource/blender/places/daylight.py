"""One rendered place under the game's own light: python daylight.py <albedo.png> <normals.png> <lamps.txt> <out prefix>   (inputs from Tools/render: RENDER_X4, NORMALS=1, LAMPS=file)
The numbers are read from Atmosphere.Look()'s table, Light2DRig.cs (global light, lamp posts and fires) and Render.cs's GRADE; the falloff curve is a guess at URP's.
Not Unity: no cast shadows from the 2D lights, no rain streaks, no vignette, no flashlight."""
import os, sys; import numpy as np; from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); ROOT = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../..')
# time: night, wash colour, wash alpha, saturation, filter, haze   (Atmosphere.Day + the weather switch, worked out by hand)
def mix(a, b, t): return tuple(x + (y - x) * t for x, y in zip(a, b))
LOOKS = {'midday, clear': (0, (150, 152, 142), .08, .82, (1, 1, .98), .04), 'dusk, 19:00, clear': (.233, mix((226, 172, 112), (96, 58, 92), 2 / 3), .223, .823, mix((1.1, 1.02, .88), (.94, .90, 1), 2 / 3), .033),
         'night, 22:00, clear, lamps and fire': (.78, (12, 16, 32), .30, .68, (.88, .92, 1.04), 0), 'midday, rain': (0, mix((150, 152, 142), (70, 82, 96), .6), .22, .705, (.86, .89, .941), .04)}
def lamps_light(path, w, h, N, night):
    out = np.zeros((h, w, 3), np.float32); yy, xx = np.mgrid[:h, :w].astype(np.float32)
    for line in open(path):
        X, Y, H, R, cr, cg, cb, power, d = map(float, line.split())
        if d: continue
        if cg > .6: power *= min(1, night / .35)      # an electric lamp is out by day (Atmosphere.LampLevel); a fire is not
        lx, ly, r = (round(X / 16) * 16) * 4, (round(Y / 16) * 16) * 4, R * 4; dx, dy = lx - xx, yy - ly; dist = np.hypot(dx, dy)
        att = np.clip((1 - dist / r) / .88, 0, 1) ** 1.6; z = 4 * 64.; ndl = np.clip((N[..., 0] * dx + N[..., 1] * dy + N[..., 2] * z) / np.sqrt(dx * dx + dy * dy + z * z), 0, 1)
        out += (att * ndl * .9 * power)[..., None] * np.array((cr, cg, cb), np.float32)
    return out
def look(alb, lit, k):
    night, wash, wa, sat, filt, haze = LOOKS[k]; dark = min(1, night / .85); amb = np.array(mix((1, 1, 1), (.62, .70, 1), dark)) * (1 + (.10 - 1) * dark)
    c = np.clip(alb * (amb + lit), 0, 1); c += (np.array(wash) / 255 - c) * wa * .5; lum = c.mean(-1, keepdims=True); c = (lum + (c - lum) * sat) * np.array(filt); return np.clip(c + haze * (1 - c), 0, 1)
if __name__ == '__main__':
    import kit; alb, nrm, lamps, pre = sys.argv[1:5]; img = Image.open(alb).convert('RGBA'); N = np.asarray(Image.open(nrm).convert('RGB'), np.float32) / 127.5 - 1
    flat = img.copy()
    for who, x, y in (('you', 22, 26), ('pallid_prowler', 31, 27)):              # for scale, standing in the light like everything else; tiles from the crop's top left
        u = kit.figure(who); img.alpha_composite(u, (x * 64 - u.width // 2, y * 64 - u.height)); ImageDraw.Draw(flat).rectangle((x * 64, y * 64, x * 64, y * 64), fill=(0, 0, 0, 0))
    A = np.asarray(img.convert('RGB'), np.float32) / 255; F = ImageFont.truetype(kit.F, 34)
    for i, k in enumerate(LOOKS):
        p = Image.fromarray((look(A, lamps_light(lamps, img.width, img.height, N, LOOKS[k][0]), k) * 255 + .5).astype(np.uint8)); p.save(f'{pre}_{i}.png'); v = np.asarray(p, float) @ (.299, .587, .114); print(k, 'middle grey', round(float(np.median(v))))
