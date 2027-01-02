"""The farm's plots as ploughed ground: furrows that run east-west, stubble and weeds in some, on a sheet of their own (WorldArt.Lay.cs takes every lay_ entry).
python fields.py perimeter_test   (the plots are the Field() calls in TierMaps.PerimeterTest.cs; run again if they move)"""
import os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, sheet; from cavewall import noise, chips
def plot(x, y, w, h):
    Wp, Hp = w * 16, h * 16; X, Y = np.meshgrid(np.arange(0, Wp + 1.), np.arange(0, Hp + 1.)); WX, WY = X + x * 16, Y + y * 16; ix = style.NAMES.index
    v = WY + 1.6 * noise(WX, WY, 31, 2); ridge = .5 + .5 * np.cos(v * 2 * np.pi / 9); z = 2.6 * ridge + .5 * chips(WX, WY, 4, 3)
    mat = np.where(ridge > .35, ix('mud'), ix('under')); weed = (ridge > .6) & (noise(WX, WY, 23, 5) + .5 * chips(WX, WY, 3, 6) > .9); mat = np.where(weed, ix('scrub'), mat); z = z + .8 * weed
    edge = np.minimum.reduce([X, Wp - X, Y, Hp - Y]); own = edge + 5 * noise(WX, WY, 17, 7) + 3 * chips(WX, WY, 5, 8) > 6; z = z * np.clip(edge / 10, 0, 1)
    n, k = z.shape; P = np.stack([X.ravel(), (Hp - Y).ravel(), z.ravel()], 1); j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); ok = own[:-1, :-1].ravel(); F = np.stack([a, a + k, a + k + 1, a + 1], 1)[ok]
    m = style.Model(); m.solid('mud').mesh(P, [tuple(q) for q in F.tolist()], mat[:-1, :-1].ravel()[ok]); q = style.render(m, 0, Wp, 0, Hp, ground=False, quality=10, plain=True)
    return q['c'], q['n']
if __name__ == '__main__':
    zone = sys.argv[1]; S = style.PX; src = open(H_ + '/../../../Assets/Scripts/GameCore/TierMaps.PerimeterTest.cs', encoding='utf-8').read()
    for k, f in enumerate(re.findall(r'Field\(c, (\d+), (\d+), (\d+), (\d+)\)', src)):
        x, y, w, h = map(int, f); c, nn = plot(x, y, w, h); assert c.shape[:2] == (h * 16 * S, w * 16 * S), c.shape
        sheet.world(f'lay_{900000 + k}', c, np.concatenate([nn[..., :3], np.full(c.shape[:2] + (1,), 255, np.uint8)], -1), x * 16 * S, y * 16 * S, (y + h) * 16 - 1)
    sheet.write(f'skin_lay_{zone}_4')      # shortcut: number 4 is the plots'; pack_lay.py fills 1 to 3, move this up if it ever needs a fourth
