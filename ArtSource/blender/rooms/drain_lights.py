"""The storm drain's two light pictures, added to its packed sheet: the barred patch under a grating (skygrate) and the working lamp (light).
python drain_lights.py <work dir>   (light_hall_0 rendered there by ward.py). Run again after pack_map.py packs storm_drain."""
import os, sys; from PIL import Image; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); import numpy as np; import sheet, repiece; from sheet import S, put
work = sys.argv[1]; sheet_dir = H_ + '/../../../Assets/Resources/Sprites/'; repiece.load('skin_storm_drain'); sheet.E[:] = [e for e in sheet.E if e[0] not in ('p_skygrate_0', 'p_light_0', 'p_lamprig_0')]
w, h = 104, 80; Y, X = np.mgrid[:h, :w].astype(float); fade = np.clip(1.6 - 1.6 * np.hypot((X - w / 2) / (w / 2), (Y - h / 2) / (h / 2)), 0, 1); bars = (np.mod(X + Y * .35, 17) > 5) & (np.abs(Y - h / 2) > 3)
c = np.zeros((h, w, 4), np.uint8); c[..., :3] = (196, 210, 218); c[..., 3] = (95 * fade * bars).astype(np.uint8)
put('p_skygrate_0', c, np.zeros((h, w, 4), np.uint8) + np.array((128, 128, 255, 255), np.uint8), w // 2, h // 2 + 5 * S)
d = np.load(f'{work}/light_hall_0.npz'); x0, v1 = d['at']; put('p_light_0', d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=1)
t = Image.open(sheet_dir + 'skin_theatre.bytes').convert('RGBA'); tn = Image.open(sheet_dir + 'skin_theatre_n.bytes').convert('RGBA').resize(t.size, Image.NEAREST); q = next(l.split() for l in open(sheet_dir + 'skin_theatre_meta.txt') if l.startswith('r_lamprig_0 ')); bx = (int(q[1]), int(q[2]), int(q[1]) + int(q[3]), int(q[2]) + int(q[4]))      # the theatre's lamp on its stand
put('p_lamprig_0', np.array(t.crop(bx)), np.array(tn.crop(bx)), int(q[3]) // 2, int(q[4]) - 3 * S, tall=1)
for look, of, tall, places in (('light', 'p_light_0', 1, ((28, 21), (38, 5))), ('skygrate', 'p_skygrate_0', 0, ((38, 47), (35, 35), (29, 26), (31, 11))), ('lamprig', 'p_lamprig_0', 1, ((25, 11), (37, 11)))):
    sheet.LIKE[:] = [q for q in sheet.LIKE if not q[0].startswith(f'a_{look}_')]
    for x, y in places: sheet.also(f'a_{look}_{x}_{y}', of, (x * 16 + 8, y * 16 + 13), tall)      # (the places: plans/storm_drain.py and DrainDress)
sheet.write('skin_storm_drain')
