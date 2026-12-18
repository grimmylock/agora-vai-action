import sys, numpy as np
from PIL import Image, ImageSequence
sys.path.insert(0,'/home/claude/agora-vai-action/ArtSource/hound'); import prep_picks as P
from scipy import ndimage
src=sys.argv[1]; gif=Image.open(src)
fr=[np.array(f.convert('RGB')) for f in ImageSequence.Iterator(gif)]
K=[P.key(a) for a in fr]
for k in K:   # keep biggest creature per frame
    lab,n=ndimage.label(ndimage.binary_dilation(k[...,3]>0,iterations=12))
    if n>1: k[lab!=1+np.argmax(ndimage.sum(k[...,3]>0,lab,range(1,n+1))),3]=0
al=np.array([k[...,3]>0 for k in K])
# loop period: frame most like frame 0 after a few frames
d=[(al[0]^al[i]).sum() for i in range(len(K))]; print('diff to f0',d)
u=al.any(0); ys,xs=np.where(u); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1
area=np.mean([a.sum() for a in al]); s=(P.TARGET_AREA/area)**0.5
W,H=round((x1-x0)*s),round((y1-y0)*s); print('cell',W,H,'scale',s)
out=[]
for k in K:
    c=k[y0:y1,x0:x1]; im=Image.fromarray(c,'RGBA').resize((W,H),Image.NEAREST); out.append(np.array(im))
# shared palette across frames so colours don't flicker
big=np.concatenate([o[...,:3] for o in out],1)
q=Image.fromarray(big).quantize(48,method=Image.Quantize.MAXCOVERAGE)
for i,o in enumerate(out):
    o[...,:3]=np.array(q.crop((i*W,0,(i+1)*W,H)).convert('RGB')); o[...,3]=np.where(o[...,3]>=128,255,0)
out=[P.outline(o) if False else o for o in out]
np.save('frames.npy',np.array(out)); print(len(out),'frames')
