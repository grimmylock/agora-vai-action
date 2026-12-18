# Cut a Gemini GIF animation into a game strip: python3 cut_gif.py <gif> <still game sprite> <first frame> <end frame> <out strip>
# median-filters each frame (video noise), samples to game size, locks colours to the still sprite palette and holds a
# pixel's colour from the last frame unless it clearly changed (stops the TV-static boil), adds the darkened outline.
# Stable cut: average each game pixel's source block (no single noisy pixel), lock colours to the
# still sprite's palette, and keep a pixel's previous colour unless it really changed (no boiling).
import sys, numpy as np
from PIL import Image, ImageSequence
sys.path.insert(0,'/home/claude/agora-vai-action/ArtSource/hound'); import prep_picks as P
from scipy import ndimage
gif,still,a0,a1,out=sys.argv[1],sys.argv[2],int(sys.argv[3]),int(sys.argv[4]),sys.argv[5]
fr=[np.array(f.convert('RGB')) for f in ImageSequence.Iterator(Image.open(gif))]
K=[]
for a in fr:
    k=P.key(a); lab,n=ndimage.label(ndimage.binary_dilation(k[...,3]>0,iterations=12))
    if n>1: k[lab!=1+np.argmax(ndimage.sum(k[...,3]>0,lab,range(1,n+1))),3]=0
    K.append(k)
al=np.array([k[...,3]>0 for k in K]); u=al.any(0); ys,xs=np.where(u); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1
s=(P.TARGET_AREA/np.mean([a.sum() for a in al]))**0.5; W,H=round((x1-x0)*s),round((y1-y0)*s)
# palette = the approved still's colours (minus its outline)
st=np.array(Image.open(still).convert('RGBA')); pal=np.unique(st[st[...,3]>0][:,:3],axis=0).astype(int)
def small(k):
    import cv2
    c=k[y0:y1,x0:x1]; rgb=c[...,:3].copy(); rgb[c[...,3]==0]=0; rgb=cv2.medianBlur(np.ascontiguousarray(rgb),3)   # kill video noise, keep edges
    rgb=np.array(Image.fromarray(rgb).resize((W,H),Image.NEAREST)).astype(float)
    al=np.array(Image.fromarray(c[...,3]).resize((W,H),Image.BOX)); return rgb,al>127
prev=None; res=[]
for k in K[a0:a1]:
    rgb,m=small(k)
    d=((rgb[:,:,None,:]-pal[None,None])**2).sum(-1); idx=d.argmin(-1)
    if prev is not None:   # hysteresis: keep last frame's colour if it is still close enough
        pi,pm=prev; keep=m&pm&(np.take_along_axis(d,pi[...,None],-1)[...,0] < d.min(-1)+2500)
        idx=np.where(keep,pi,idx)
    prev=(idx,m)
    o=np.zeros((H,W,4),np.uint8); o[...,:3]=pal[idx]; o[...,3]=m*255
    o=np.pad(o,((1,1),(1,1),(0,0))); src=o.copy(); op=src[...,3]>0
    for dy,dx in((1,0),(-1,0),(0,1),(0,-1)):
        sh=np.roll(src,(dy,dx),(0,1)); mm=(~op)&(sh[...,3]>0)&(o[...,3]==0)
        o[mm,:3]=(sh[mm,:3]*0.35).astype(np.uint8); o[mm,3]=255
    res.append(o)
Hc,Wc=res[0].shape[:2]; strip=Image.new('RGBA',(Wc*len(res),Hc))
for i,o in enumerate(res): strip.paste(Image.fromarray(o,'RGBA'),(i*Wc,0))
strip.save(out); print(Wc,Hc,len(res))
