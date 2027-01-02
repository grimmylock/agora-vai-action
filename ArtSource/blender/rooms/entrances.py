"""Ways down that a person would believe (Yan, 2027-01-02: never a bare hole). The layout thread's list of 2027-01-02, one function a piece, in style.py's look.
python entrances.py <out dir> [name ...] -> entr_<name>.npz each and entrances.png, all of them side by side with their names. Pictures only: none is wired into a map yet."""
import math, os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; import style
def box(m, mat, x0, y0, z0, x1, y1, z1, **k): m.solid(mat).box(x0, y0, z0, x1, y1, z1, **k)
def rod(m, mat, a, b, r=.8): m.solid(mat, True); m.rod(a, b, r, seg=6)
def rail(m, pts, h=15, mat='iron'):
    for a, b in zip(pts, pts[1:]):
        n = max(1, round(math.dist(a, b) / 11))
        for k in range(n + 1): x, y = a[0] + (b[0] - a[0]) * k / n, a[1] + (b[1] - a[1]) * k / n; rod(m, mat, (x, y, 0), (x, y, h), .9)
        for z in (h, h * .55): rod(m, mat, (*a, z), (*b, z), .7)
def mound(m, x0, x1, y0, y1, h, cut=0, seed=1):
    """An earth bank: a lumpy rise with turf on it, its face left open over the doorway (|x| < cut)."""
    X, Y = np.meshgrid(np.linspace(x0, x1, int(x1 - x0) // 2 + 1), np.linspace(y0, y1, int(y1 - y0) // 2 + 1)); u = (X - (x0 + x1) / 2) / ((x1 - x0) / 2); v = (Y - y0) / (y1 - y0)
    z = h * np.clip(1 - np.abs(u) ** 3, 0, 1) * np.clip(v * 3.5, 0, 1) ** .7 * np.clip((1 - v) * 2, 0, 1) ** .7 + 1.6 * np.sin(X * .31 + seed) * np.sin(Y * .23 + seed) * (1 - u * u); z = np.where((np.abs(X) < cut) & (v < .35), 0, np.maximum(z, 0))
    n, k = z.shape; j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); F = np.stack([a, a + 1, a + k + 1, a + k], 1); F = F[(z.ravel()[F] > .3).any(1)]; m.solid('grass', True).mesh(np.stack([X.ravel(), Y.ravel(), z.ravel()], 1), [tuple(q) for q in F.tolist()])
def down(m, x0, x1, y0, y1, lip='conc_wall'):
    """A flight going down and away from you: treads that shorten into the dark, inside a kerb."""
    d = (y1 - y0) / 7
    for k, mat in enumerate(('cap', 'cap', 'conc_wall', 'conc_wall', 'under', 'gap', 'hole')): box(m, mat, x0 + k * .6, y0 + k * d, 0, x1 - k * .6, y0 + (k + 1) * d, .35); box(m, 'hole', x0 + k * .6, y0 + (k + 1) * d - 1.1, .35, x1 - k * .6, y0 + (k + 1) * d, .5)
    for a, b in ((x0 - 4, x0), (x1, x1 + 4)): box(m, lip, a, y0, 0, b, y1 + 4, 5, bev=.5)
    box(m, lip, x0, y1, 0, x1, y1 + 4, 5, bev=.5)
def stairwell(m): down(m, -13, 13, 2, 40, 'stonework'); rail(m, [(-17, 6), (-17, 46), (17, 46), (17, 6)])
def hatch_ladder(m):
    box(m, 'timber', -15, 2, 0, 15, 28, 7, bev=.6); box(m, 'hole', -11, 6, 7, 11, 24, 7.4)
    for x in (-5, 5): rod(m, 'iron', (x, 20, 5), (x, 22, 24), 1)
    for z in (10, 14.5, 19): rod(m, 'iron', (-5, 21, z), (5, 21, z), .7)
    m.solid('wood').mesh([(-15, 28, 7), (15, 28, 7), (15, 38, 27), (-15, 38, 27)], [(0, 1, 2, 3), (3, 2, 1, 0)])
    for x in (-8, 8): rod(m, 'rust', (x, 28.5, 8), (x, 37.5, 26), 1.1)
def pavilion(m):
    box(m, 'plaster', -34, 34, 0, 34, 40, 40, bev=.5); [box(m, 'plaster', a, 4, 0, b, 34, 40, bev=.5) for a, b in ((-34, -29), (29, 34))]; down(m, -20, 20, 6, 30)
    for x in (-31, -11, 11, 31): box(m, 'conc_wall', x - 2.5, 0, 0, x + 2.5, 5, 40, bev=.4)
    box(m, 'conc_wall', -38, -3, 40, 38, 43, 46, bev=.8); box(m, 'tar', -34, 1, 46, 34, 39, 48, bev=1); [box(m, 'rusttin', x, 20, 48, x + 9, 31, 49, bev=.3) for x in (8,)]; box(m, 'bluepaint', -18, -4, 40.5, 18, -3, 45.5); box(m, 'porcelain', -13, -4.6, 42, 13, -4, 44)
def lift_cage(m):
    box(m, 'steel_dark', -20, 2, 0, 20, 34, 1.5); box(m, 'hole', -15, 6, 1.5, 15, 30, 1.8)
    for x in np.arange(-15, 16, 5): rod(m, 'steel', (x, 6, 2), (x, 30, 2), .35)
    for x in (-19, 19):
        for y in (3, 33): box(m, 'iron', x - 1.8, y - 1.8, 0, x + 1.8, y + 1.8, 52, bev=.4)
        for z in (14, 30, 48): rod(m, 'iron', (x, 3, z), (x, 33, z), .8)
        rod(m, 'iron', (x, 3, 14), (x, 33, 30), .5); rod(m, 'iron', (x, 33, 14), (x, 3, 30), .5)
    for x in np.arange(-19, 20, 4.8): rod(m, 'steel_dark', (x, 33, 2), (x, 33, 48), .45)
    for x in np.arange(-19, -3, 3.6): rod(m, 'steel', (x, 2.4, 2), (x, 2.4, 34), .55)      # the gate, slid half open
    for z in (2, 18, 34): rod(m, 'steel', (-19, 2.4, z), (-5, 2.4, z), .6)
    for y in (3, 33): box(m, 'iron', -20, y - 2, 52, 20, y + 2, 56, bev=.4)
    box(m, 'iron', -3, 3, 52, 3, 33, 55); m.solid('rust', True).turn((-9, 18, 60), [(6, 0), (6, 18)], seg=14, axis=(1, 0, 0)); rod(m, 'steel_dark', (-2, 18, 60), (-2, 18, 2), .6); rod(m, 'steel_dark', (3, 18, 60), (3, 18, 2), .6)
    for k in range(10): box(m, 'ochre' if k % 2 else 'hole', -20 + 4 * k, .4, 0, -16 + 4 * k, 2, 2.2)
    box(m, 'tin', 23, 2, 0, 29, 6, 20, bev=.4); box(m, 'brass', 24.5, 1.4, 13, 27.5, 2, 17)
def headframe(m):
    lift_cage(m); m.solid('timber')
    for s in (-1, 1):
        for a, b in (((30 * s, 0, 0), (9 * s, 14, 96)), ((30 * s, 40, 0), (9 * s, 22, 96))): m.rod(a, b, 2.4, seg=8)
        m.rod((24 * s, 4, 27), (24 * s, 36, 27), 1.4, seg=6); m.rod((17 * s, 9, 61), (17 * s, 31, 61), 1.4, seg=6)
    m.rod((-24, 4, 27), (24, 4, 27), 1.4, seg=6); m.rod((-17, 9, 61), (17, 9, 61), 1.4, seg=6); box(m, 'iron', -13, 12, 95, 13, 24, 99, bev=.4)
    m.solid('rust', True).turn((-2, 18, 108), [(10, 0), (10, 4)], seg=18, axis=(1, 0, 0)); m.solid('steel_dark', True).turn((-3, 18, 108), [(3, 0), (3, 6)], seg=8, axis=(1, 0, 0))
def ramp(m):
    for k, mat in enumerate(('conc', 'conc', 'conc_wall', 'under', 'gap', 'hole')): box(m, mat, -13, 2 + 9 * k, 0, 13, 11 + 9 * k, .3)
    for a, b in ((-19, -13), (13, 19)):
        for k in range(6): box(m, 'conc_wall', a, 2 + 9 * k, 0, b, 11 + 9 * k, 6 + 4 * k, bev=.5)
    box(m, 'conc_wall', -19, 56, 0, 19, 62, 40, bev=.5); box(m, 'hole', -13, 55.4, 0, 13, 56, 24); box(m, 'tin', -22, 50, 40, 22, 66, 43, bev=.8); [box(m, 'iron', x, 50, 43, x + 1.4, 66, 44.4) for x in range(-20, 22, 8)]
def intake_tower(m):
    m.solid('conc_wall', True).turn((0, 26, 0), [(28, 0), (24, 6), (22, 70), (26, 74), (26, 80)], seg=12); m.solid('tin').turn((0, 26, 80), [(29, 0), (2, 16)], seg=12); m.solid('iron').turn((0, 26, 94), [(2.4, 0), (2.4, 6), (.2, 8)], seg=8)
    box(m, 'stonework', -11, -2, 0, 11, 6, 30, bev=.6); box(m, 'hole', -7, -2.6, 0, 7, -2, 24); box(m, 'steel_dark', 4, -3.4, 0, 8, -2.6, 24)
    for k in range(3): box(m, 'cap', -9 + k, -8 + 2 * k, 0, 9 - k, -6 + 2 * k, 1.5 + 1.5 * k)
    [box(m, 'hole', x - 2.5, 3.4, z, x + 2.5, 4.4, z + 8) for x, z in ((-8, 40), (8, 58))]
def culvert_portal(m):
    mound(m, -56, -20, 4, 32, 38); mound(m, 20, 56, 4, 32, 38, seed=4); mound(m, -24, 24, 12, 32, 40, seed=2)
    box(m, 'old_brick', -22, 4, 0, -11, 14, 34, bev=.5); box(m, 'old_brick', 11, 4, 0, 22, 14, 34, bev=.5); box(m, 'old_brick', -22, 4, 26, 22, 14, 36, bev=.5); box(m, 'hole', -11, 12, 0, 11, 13, 26)
    for k in range(9): a = math.pi * k / 8; x, z = 13 * math.cos(a), 15 + 12 * math.sin(a); box(m, 'brick', x - 2.6, 2.6, z - 2.6, x + 2.6, 5, z + 2.6, bev=.5)
    box(m, 'stonework', -25, 2, 36, 25, 16, 40, bev=.7)
    for x in (-40, -14, 14, 40): box(m, 'timber', x - 3, 18, 40, x + 3, 34, 42, bev=.3)
    for y in (22, 30): box(m, 'rust', -46, y - .8, 42, 46, y + .8, 44)
def blast_door(m):
    mound(m, -54, 54, 2, 62, 40, cut=19)
    box(m, 'conc_wall', -19, 2, 0, 19, 12, 36, bev=.7); box(m, 'hole', -12, 1.4, 0, 12, 2, 28); box(m, 'steel', -11, -.4, 0, 3, .8, 27, bev=.6); [box(m, 'iron', -9, -1, z, 1, -.4, z + 2) for z in (6, 13, 20)]
    m.solid('rust').turn((-4, -1.6, 15), [(3.4, 0), (3.4, .8)], seg=10, axis=(0, -1, 0))
    for k in range(6): box(m, 'ochre' if k % 2 else 'hole', -12 + 4 * k, .6, 29, -8 + 4 * k, 2, 31.5)
    for a, b in ((-19, -13), (13, 19)): box(m, 'conc_wall', a, -12, 0, b, 2, 10, bev=.5)
def sunken_mouth(m):
    box(m, 'shoal', -30, -8, 0, 30, 24, .3); down(m, -13, 13, 2, 30)
    for k in range(3): box(m, 'shoal', -13, 10 + 6 * k, .6, 13, 16 + 6 * k, .7) if k == 2 else None
    box(m, 'stream', -13, 17, .55, 13, 30, .8); box(m, 'conc_wall', -22, 34, 0, 22, 42, 24, bev=.8); box(m, 'hole', -11, 33.4, 0, 11, 34, 16); box(m, 'conc_wall', -26, 30, 24, 26, 46, 30, bev=1.5)
def vault_door(m):
    box(m, 'old_brick', -34, 10, 0, 34, 36, 40, bev=.5); box(m, 'conc_wall', -37, 7, 40, 37, 39, 44, bev=.6); box(m, 'steel_dark', -16, 9, 0, 6, 10, 30, bev=.4); box(m, 'hole', -14, 8.4, 0, 4, 9, 28)
    m.solid('steel').mesh([(4, 9, 0), (12, -4, 0), (12, -4, 28), (4, 9, 28)], [(0, 1, 2, 3), (3, 2, 1, 0)])
    for z in (6, 11): rod(m, 'rust', (-14, 8, z), (-30, 2, 1), 1.2)
    m.solid('timber').turn((-27, 0, 7), [(7, 0), (7, 10)], seg=12, axis=(1, 0, 0)); box(m, 'tin', 18, 8, 12, 30, 10, 28, bev=.4); rod(m, 'iron', (24, 24, 44), (24, 24, 74), 1); [rod(m, 'iron', (17, 24, z), (31, 24, z), .6) for z in (62, 69, 74)]
def slipway_door(m):
    box(m, 'conc_wall', -44, 12, 0, 44, 22, 46, bev=.6); box(m, 'hole', -24, 11.4, 0, 24, 12, 36)
    for a, b in ((-23, -9), (10, 23)): box(m, 'rusttin', a, 9.5, 0, b, 11.4, 35, bev=.3); [box(m, 'iron', a, 9, z, b, 9.5, z + 1.6) for z in (8, 22)]
    box(m, 'iron', -28, 8, 36, 28, 12, 40, bev=.3)
    for x in (-9, 9): box(m, 'rust', x - 1, -20, 0, x + 1, 12, 1.5)
    for k in range(6): box(m, 'timber', -16, -18 + 5 * k, 0, 16, -15.5 + 5 * k, .8)
def blockhouse(m):
    box(m, 'conc_wall', -30, 8, 0, 30, 48, 30, bev=2.5); box(m, 'cap', -33, 5, 30, 33, 51, 37, bev=2.5); box(m, 'hole', -9, 7.4, 0, 9, 8, 24); box(m, 'steel_dark', -13, 6.6, 0, -9, 8, 27); box(m, 'steel_dark', 9, 6.6, 0, 13, 8, 27); box(m, 'steel_dark', -13, 6.6, 24, 13, 8, 27)
    [box(m, 'hole', a, 7.4, 17, a + 11, 8, 20) for a in (-26, 15)]; down(m, -8, 8, -18, 4); rail(m, [(-13, -14), (-13, 4)], 11); rail(m, [(13, -14), (13, 4)], 11)
    m.solid('iron').turn((18, 30, 37), [(4, 0), (4, 5), (5.5, 6), (.5, 8)], seg=10)
def wood_stairs(m):
    for k in range(9): box(m, 'wood' if k % 2 else 'boards', -12, 2 + 5 * k, 0, 12, 7 + 5 * k, 3.6 * (k + 1), bev=.4)
    for x in (-13.5, 13.5):
        rod(m, 'timber', (x, 3, 18), (x, 45, 48), 1.2)
        for k in (0, 4, 8): rod(m, 'timber', (x, 4.5 + 5 * k, 3.6 * (k + 1)), (x, 4.5 + 5 * k, 3.6 * (k + 1) + 15), 1)
ALL = dict(stairwell=stairwell, wood_stairs=wood_stairs, hatch_ladder=hatch_ladder, station_pavilion=pavilion, lift_cage=lift_cage, mine_headframe=headframe, walled_ramp=ramp, intake_tower=intake_tower,
    culvert_portal=culvert_portal, blast_door=blast_door, sunken_mouth=sunken_mouth, vault_door=vault_door, slipway_door=slipway_door, blockhouse=blockhouse)
def draw(name, out):
    m = style.Model(); ALL[name](m); q = style.render(m, -56, 56, -26, 132, ground=True, quality=24, plain=True); np.savez_compressed(f'{out}/entr_{name}.npz', c=q['c'], n=q['n'], at=np.array(q['at'], float))
if __name__ == '__main__':
    from PIL import Image, ImageDraw, ImageFont
    out = sys.argv[1]
    for n in sys.argv[2:] or ALL: draw(n, out); print('done', n, flush=True)
    F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 20); cells = [(n, Image.fromarray(np.load(f'{out}/entr_{n}.npz')['c'])) for n in ALL if os.path.exists(f'{out}/entr_{n}.npz')]
    w, h = cells[0][1].size; S = Image.new('RGB', (w * 5, (h + 30) * ((len(cells) + 4) // 5)), (62, 60, 48)); d = ImageDraw.Draw(S)
    for i, (n, c) in enumerate(cells): x, y = i % 5 * w, i // 5 * (h + 30); S.paste(c, (x, y + 30), c); d.text((x + 10, y + 5), n.replace('_', ' '), (240, 234, 216), F)
    S.save(f'{out}/entrances.png')
