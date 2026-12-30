"""Does detail hold still in the walk? Follows spots of skin from frame to frame and counts how often their colour jumps, for the soft and the sharp pixel step.
python3.11 flicker.py <sculpt.npz> <soft strips dir> <sharp strips dir> [sides]"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from skinned import *
from clips import walk, BACK, W, H, PIVOT, N
D = Dressed(sys.argv[1]); g = np.random.default_rng(0); pick = g.choice(len(D.f), 30000, replace=False); a = math.radians(28)
for d in [int(x) for x in sys.argv[4:]] or (0, 1, 2, 6):
    yaw = math.radians(DIRS[d][1]); R = np.array([[math.cos(yaw), -math.sin(yaw), 0], [math.sin(yaw), math.cos(yaw), 0], [0, 0, 1]]); at = []
    for i in range(N):
        p = (D.pose(walk(i, d in (5, 6, 7))).v[0] @ R.T)[D.f].mean(1); x = np.floor(p[:, 0] + W / 2).astype(int); y = np.floor(H - PIVOT - (p[:, 2] * math.cos(a) + p[:, 1] * math.sin(a))).astype(int); z = p[:, 2] * math.sin(a) - p[:, 1] * math.cos(a); zb = np.full((H, W), -1e9); np.maximum.at(zb, (y, x), z); at.append((x[pick], y[pick], z[pick] > zb[y[pick], x[pick]] - .8))
    for name, src in (('soft', sys.argv[2]), ('sharp', sys.argv[3])):
        s = np.array(Image.open(f'{src}/walk_{d}.png').convert('RGBA')).astype(int); jump = step = seen = 0; eye = []
        for i in range(N):
            j = (i + 1) % N; f0, f1 = s[:, i * W:(i + 1) * W], s[:, j * W:(j + 1) * W]; c0, c1 = f0[at[i][1], at[i][0]], f1[at[j][1], at[j][0]]; ok = at[i][2] & at[j][2] & (c0[:, :3].max(1) > 12) & (c1[:, :3].max(1) > 12); df = np.abs(c0 - c1)[ok].max(1); seen += ok.sum(); jump += (df > 0).sum(); step += (df > 40).sum()
        n = [len(np.unique(s[:, i * W:(i + 1) * W].reshape(-1, 4), axis=0)) - 1 for i in range(N)]; print(f'side {d} {name}: colour changed on {jump / seen:.0%} of the skin a frame, clearly (over 40) on {step / seen:.1%}; colours {max(n)}')
