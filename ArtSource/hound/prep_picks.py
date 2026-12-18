import numpy as np, sys
from PIL import Image
SRC='/mnt/user-data/uploads/'
PICKS=[('561fa6aa','pallid_maw_a'),('a4bfbbaf','pallid_maw_b'),('dfae53c9','pallid_veil_a'),('97ece179','pallid_veil_b'),
       ('0f4bcf05','pallid_pallid'),('3726dda4','veil_veil'),('0aa048f5','veil_maw'),('306e6120','veil_dread'),('c8aa570e','maw_maw')]
REF='/home/claude/agora-vai-action/Assets/Resources/Sprites/Mutants/mutant_hd_dread_prowler.png'
ref=np.array(Image.open(REF).convert('RGBA')); ref_area=(ref[...,3]>0).sum()
TARGET_AREA=ref_area*1.3  # evolved hound a bit bigger than a Dread Prowler
def key(a):
    r,g,b=[a[...,i].astype(int) for i in range(3)]
    mag=(r>170)&(b>170)&(g<110)                       # background
    tint=(~mag)&(r-g>45)&(b-g>45)                     # magenta-tinted smoke edges
    out=np.dstack([a[...,:3],np.full(a.shape[:2],255,np.uint8)])
    out[mag,3]=0
    light=tint&((r+b)/2>140); out[light,3]=0           # faint haze: drop
    dark=tint&~light; out[dark,:3]=(46,40,52)          # darker haze: smoke grey
    return out
for src,name in PICKS:
    a=np.array(Image.open(SRC+src+'-image.jpg').convert('RGB'))
    k=key(a); ys,xs=np.where(k[...,3]>0)
    k=k[ys.min():ys.max()+1, xs.min():xs.max()+1]
    area=(k[...,3]>0).sum(); s=(TARGET_AREA/area)**0.5
    w,h=max(1,round(k.shape[1]*s)),max(1,round(k.shape[0]*s))
    im=Image.fromarray(k,'RGBA').resize((w,h),Image.NEAREST)
    arr=np.array(im); rgb=Image.fromarray(arr[...,:3]).quantize(48,method=Image.Quantize.MAXCOVERAGE).convert('RGB')
    arr[...,:3]=np.array(rgb); arr[arr[...,3]<128,3]=0; arr[arr[...,3]>0,3]=255
    Image.fromarray(arr,'RGBA').save(f'{name}.png'); print(name,w,h)
