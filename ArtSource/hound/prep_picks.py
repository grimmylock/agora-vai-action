"""Yan's hound picks (Gemini, magenta background) -> game-size sprites.
python3 ArtSource/hound/prep_picks.py  : every file in picks/source/ -> picks/game/<name>.png
Keys out magenta, keeps the biggest creature (drops neighbours cut into the crop), scales to 1.3x a
Dread Prowler's area, 48 colours, hard alpha. File names are slot1_slot2 (Yan)."""
import os, glob, numpy as np
from PIL import Image
from scipy import ndimage
HERE=os.path.dirname(os.path.abspath(__file__)); ROOT=os.path.join(HERE,'..','..')
REF=os.path.join(ROOT,'Assets/Resources/Sprites/Mutants/mutant_hd_dread_prowler.png')
TARGET_AREA=(np.array(Image.open(REF).convert('RGBA'))[...,3]>0).sum()*1.3*1.65   # ~95 px wide, Gemini's own pixel size (Yan, 2026-12-17: "lets go with your suggestion")
def key(a):
    r,g,b=[a[...,i].astype(int) for i in range(3)]
    mag=(r>170)&(b>170)&(g<110)
    tint=(~mag)&(r-g>45)&(b-g>45)
    out=np.dstack([a[...,:3],np.full(a.shape[:2],255,np.uint8)])
    out[mag,3]=0
    light=tint&((r+b)/2>140); out[light,3]=0       # faint magenta haze: drop
    out[tint&~light,:3]=(46,40,52)                  # darker haze (smoke edges): smoke grey
    return out
def outline(arr):
    """1-px outline in a darkened copy of the body colour it touches (Yan, 2026-12-17: option D,
    "darkened body color seems best"), round the whole creature."""
    arr=np.pad(arr,((1,1),(1,1),(0,0))); src=arr.copy(); op=src[...,3]>0
    for dy,dx in((1,0),(-1,0),(0,1),(0,-1)):
        sh=np.roll(src,(dy,dx),(0,1)); m=(~op)&(sh[...,3]>0)&(arr[...,3]==0)
        arr[m,:3]=(sh[m,:3]*0.35).astype(np.uint8); arr[m,3]=255
    ys,xs=np.where(arr[...,3]>0); return arr[ys.min():ys.max()+1,xs.min():xs.max()+1]
def prep(path,out):
    k=key(np.array(Image.open(path).convert('RGB')))
    lab,n=ndimage.label(ndimage.binary_dilation(k[...,3]>0,iterations=12))
    if n>1: k[lab!=1+np.argmax(ndimage.sum(k[...,3]>0,lab,range(1,n+1))),3]=0
    ys,xs=np.where(k[...,3]>0); k=k[ys.min():ys.max()+1,xs.min():xs.max()+1]
    s=(TARGET_AREA/(k[...,3]>0).sum())**0.5
    import cv2
    W,H=max(1,round(k.shape[1]*s)),max(1,round(k.shape[0]*s))
    rgb=k[...,:3].copy(); rgb[k[...,3]==0]=0                       # nothing magenta left to smear in
    rgb=np.array(Image.fromarray(cv2.medianBlur(np.ascontiguousarray(rgb),3)).resize((W,H),Image.NEAREST))
    al=np.array(Image.fromarray(k[...,3]).resize((W,H),Image.BOX))
    arr=np.dstack([rgb,al]).astype(np.uint8); im=Image.fromarray(arr,'RGBA')
    arr[...,:3]=np.array(Image.fromarray(arr[...,:3]).quantize(48,method=Image.Quantize.MAXCOVERAGE).convert('RGB'))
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
