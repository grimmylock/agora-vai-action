"""Yan's hound picks (Gemini, magenta background) -> game-size sprites.
python3 ArtSource/hound/prep_picks.py  : every file in picks/source/ -> picks/game/<name>.png
Keys out magenta, keeps the biggest creature (drops neighbours cut into the crop), scales to 1.3x a
Dread Prowler's area, 48 colours, hard alpha. File names are slot1_slot2 (Yan)."""
import os, glob, numpy as np
from PIL import Image
from scipy import ndimage
HERE=os.path.dirname(os.path.abspath(__file__)); ROOT=os.path.join(HERE,'..','..')
REF=os.path.join(ROOT,'Assets/Resources/Sprites/Mutants/mutant_hd_dread_prowler.png')
TARGET_AREA=(np.array(Image.open(REF).convert('RGBA'))[...,3]>0).sum()*1.3
def key(a):
    r,g,b=[a[...,i].astype(int) for i in range(3)]
    mag=(r>170)&(b>170)&(g<110)
    tint=(~mag)&(r-g>45)&(b-g>45)
    out=np.dstack([a[...,:3],np.full(a.shape[:2],255,np.uint8)])
    out[mag,3]=0
    light=tint&((r+b)/2>140); out[light,3]=0       # faint magenta haze: drop
    out[tint&~light,:3]=(46,40,52)                  # darker haze (smoke edges): smoke grey
    return out
OUTLINE=(18,18,22)   # the prowlers' outline colour
def outline(arr):
    """Hard 1-px dark outline like the prowlers: every transparent pixel touching (4-way) an opaque
    pixel that is not already dark becomes outline. Edges that are already dark stay 1 px."""
    arr=np.pad(arr,((1,1),(1,1),(0,0)))
    op=arr[...,3]>0; lum=arr[...,:3].astype(int).sum(2)
    light=op&(lum>60)                                  # opaque and not already black
    near=np.zeros_like(op)
    near[1:]|=light[:-1]; near[:-1]|=light[1:]; near[:,1:]|=light[:,:-1]; near[:,:-1]|=light[:,1:]
    add=near&~op; arr[add,:3]=OUTLINE; arr[add,3]=255
    ys,xs=np.where(arr[...,3]>0); return arr[ys.min():ys.max()+1,xs.min():xs.max()+1]
def prep(path,out):
    k=key(np.array(Image.open(path).convert('RGB')))
    lab,n=ndimage.label(ndimage.binary_dilation(k[...,3]>0,iterations=12))
    if n>1: k[lab!=1+np.argmax(ndimage.sum(k[...,3]>0,lab,range(1,n+1))),3]=0
    ys,xs=np.where(k[...,3]>0); k=k[ys.min():ys.max()+1,xs.min():xs.max()+1]
    s=(TARGET_AREA/(k[...,3]>0).sum())**0.5
    im=Image.fromarray(k,'RGBA').resize((max(1,round(k.shape[1]*s)),max(1,round(k.shape[0]*s))),Image.NEAREST)
    arr=np.array(im); arr[...,:3]=np.array(Image.fromarray(arr[...,:3]).quantize(48,method=Image.Quantize.MAXCOVERAGE).convert('RGB'))
    arr[...,3]=np.where(arr[...,3]>=128,255,0)
    while (arr[-1,:,3]>0).mean()>0.55: arr=arr[:-1]   # a ground line Gemini drew under the feet
    while not arr[-1,:,3].any(): arr=arr[:-1]
    cols=np.where(arr[...,3].any(0))[0]; arr=arr[:,cols.min():cols.max()+1]
    arr=outline(arr)
    Image.fromarray(arr,'RGBA').save(out); return arr.shape[1],arr.shape[0]
if __name__=='__main__':
    for p in sorted(glob.glob(os.path.join(HERE,'picks/source/*'))):
        n=os.path.splitext(os.path.basename(p))[0]
        print(n,prep(p,os.path.join(HERE,'picks/game',n+'.png')))
