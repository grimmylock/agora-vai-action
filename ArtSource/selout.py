"""Turn a sprite's black outline into a darkened copy of the body colour next to it (the hound look,
Yan 2026-12-17). Works on stills and animation strips (any RGBA PNG, incl. the .bytes clips).
  python3 ArtSource/selout.py preview          -> maps/renders/mutant_selout_preview.png (changes nothing)
  python3 ArtSource/selout.py apply <files...> -> rewrites those files in place
An outline pixel = opaque, near-black, touching transparency. It takes 35% of the brightest
non-outline opaque neighbour (8-way); pixels with no such neighbour stay as they are."""
import sys, glob, numpy as np
from PIL import Image
def selout(a):
    a=a.copy(); op=a[...,3]>0; lum=a[...,:3].astype(int).sum(2)
    p=np.pad(op,1); edge=op&~(p[:-2,1:-1]&p[2:,1:-1]&p[1:-1,:-2]&p[1:-1,2:])
    line=edge&(lum<110)
    body=op&~line
    best=np.zeros(a.shape[:2]+(3,),np.uint8); bl=np.full(a.shape[:2],-1)
    for dy in(-1,0,1):
        for dx in(-1,0,1):
            if dy==dx==0: continue
            sh=np.roll(a,(dy,dx),(0,1)); sb=np.roll(body,(dy,dx),(0,1)); sl=sh[...,:3].astype(int).sum(2)
            m=line&sb&(sl>bl); best[m]=sh[m,:3]; bl[m]=sl[m]
    m=line&(bl>=0); a[m,:3]=(best[m]*0.35).astype(np.uint8)
    return a
BOSSY=('boss_','elder_gaunt','gaunt','verger','orderly','ferryman')   # other sessions' fights: left out
def files():
    hd=[f for f in sorted(glob.glob('Assets/Resources/Sprites/Mutants/mutant_hd_*.png'))]
    an=sorted(glob.glob('Assets/Resources/Sprites/Mutants/anim/*.bytes'))
    return [f for f in hd+an if not any(b in f.split('/')[-1] for b in BOSSY)]
if __name__=='__main__':
    if sys.argv[1]=='preview':
        from PIL import ImageDraw
        names=['pallid_prowler','veil_prowler','blind_maw','dread_prowler','blight_brute','ward_hulk','ward_wretch','ward_crawler','choir','hatchery']
        ims=[Image.open(f'Assets/Resources/Sprites/Mutants/mutant_hd_{n}.png').convert('RGBA') for n in names]
        S=4; W=(sum(i.width for i in ims)+8*len(ims)+8)*S; H=(max(i.height for i in ims)*2+30)*S
        c=Image.new('RGB',(W,H),(74,70,58)); d=ImageDraw.Draw(c); hmax=max(i.height for i in ims)
        for row,f in enumerate((lambda a:a,selout)):
            x=8; base=(row+1)*(hmax+14)
            for i in ims:
                j=Image.fromarray(f(np.array(i)),'RGBA'); j=j.resize((j.width*S,j.height*S),Image.NEAREST)
                c.paste(j,(x*S,(base-i.height)*S),j); x+=i.width+8
            d.text((8,(base+2)*S),['now: black outline','after: darkened body colour'][row],fill=(235,230,210))
        c.save('maps/renders/mutant_selout_preview.png'); print(len(files()),'files would change')
    else:
        for f in sys.argv[2:]:
            Image.fromarray(selout(np.array(Image.open(f).convert('RGBA'))),'RGBA').save(f,format='PNG')
