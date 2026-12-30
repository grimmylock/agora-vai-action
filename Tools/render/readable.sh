# readable.sh <map> <out.png> x,y [x,y...]   can you see who stands there? You, a soldier, a Prowler and a dropped gun on each spot: today's art left, the Blender version right; day over flashlight. Spots: TONES=1 RENDER_X2=1 prints a clear one a floor.
# Needs a built _render/render.dll (render.sh none), _render/cast.raw (cast.py) and python with numpy and pillow.
D=$(cd "$(dirname "$0")" && pwd); O=$D/_render; Z=$1; OUT=$2; shift 2; T=$(mktemp -d); CAST=$(IFS=';'; echo "$*")
one() { W=$T/$1; mkdir -p $W/Tools/render/_render $W/Assets; ln -s $O/* $W/Tools/render/_render/; rm -f $W/Tools/render/_render/render_*.raw; ln -s $D/../../Assets/Resources $W/Assets/Resources; (cd $W; env $2 CAST="$CAST" RENDER_X2=1 ART_DIR=$W/Tools/render/_render dotnet $O/render.dll $Z > $W/log 2>&1); }
for s in 0 1; do K=$([ $s = 1 ] && echo SKIN=1 || echo OLD=1); one d$s "$K" & for p in "$@"; do IFS=, read x y <<< "$p"; one t$s$p "$K GAME=1 LIGHTS=$((x>6?x-6:0)),$((y>7?y-7:0)),$((x+13)),$((y+5)) TORCH=$((x-1)),$y,0" & done; wait; done
python3 - $T $Z $OUT "$@" <<'P'
import sys, numpy as np; from PIL import Image, ImageDraw
T, Z, OUT, *P = sys.argv[1:]
def cut(d, p):
    f = f'{T}/{d}/Tools/render/_render/render_{Z}.raw'; h = np.fromfile(f, np.uint8, 12).view('<i4'); w, H = int(h[1]), int(h[2]); a = np.memmap(f, np.uint8, 'r', offset=12, shape=(H, w, 4)); x, y = p; c = np.zeros((12 * 32, 19 * 32, 3), np.uint8); X, Y = (x - 5) * 32, (y - 7) * 32
    ys = np.arange(Y, Y + 384); xs = np.arange(X, X + 608); ok = (ys >= 0) & (ys < H); ox = (xs >= 0) & (xs < w); c[np.ix_(ok, ox)] = np.array(a[H - 1 - ys[ok]])[:, xs[ox], :3]; return Image.fromarray(c)
S = Image.new('RGB', (1224, len(P) * 776 + 20), (12, 12, 12)); d = ImageDraw.Draw(S); d.text((4, 4), Z + ' - today', (235, 235, 225)); d.text((620, 4), 'Blender version', (235, 235, 225))
for i, p in enumerate(P):
    q = tuple(map(int, p.split(',')))
    for s in (0, 1): S.paste(cut(f'd{s}', q), (s * 616, 20 + i * 776)); S.paste(cut(f't{s}{p}', q), (s * 616, 408 + i * 776))
S.save(OUT)
P
rm -rf $T
