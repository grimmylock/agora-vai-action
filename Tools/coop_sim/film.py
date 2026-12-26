# Side by side film of one session, lined up by the clock: python film.py <host shots dir> <friend shots dir> <out.mp4> <label>
import sys, os, glob, subprocess, bisect
from PIL import Image, ImageDraw
h, c, out, label = sys.argv[1:]
def load(d): return sorted((os.path.getmtime(f), f) for f in glob.glob(d + '/f_*.png'))
H, C = load(h), load(c)
start = next(t for t, _ in C)   # the friend's first frame
ff = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', '1280x504', '-r', '4', '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '24', out], stdin=subprocess.PIPE)
def at(L, t): return Image.open(L[max(0, bisect.bisect_right([x[0] for x in L], t) - 1)][1]).convert('RGB')
t = start
while t <= C[-1][0]:
    im = Image.new('RGB', (1280, 504))
    im.paste(at(H, t), (0, 24)); im.paste(at(C, t), (640, 24))
    d = ImageDraw.Draw(im); d.text((8, 6), f'HOST  ({label})', fill=(255, 220, 90)); d.text((648, 6), f'FRIEND   {t - start:5.1f} s', fill=(255, 220, 90))
    ff.stdin.write(im.tobytes()); t += 0.25
ff.stdin.close(); ff.wait(); print(out, os.path.getsize(out))
