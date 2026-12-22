"""All 16 hound forms as a slot1 x slot2 grid next to the prowlers -> maps/renders/hound_all16.png"""
from PIL import Image, ImageDraw
G='ArtSource/hound/picks/game/'; M='Assets/Resources/Sprites/Mutants/mutant_hd_'
K=['pallid','veil','maw','dread']; NM={'pallid':'Pallid','veil':'Veil','maw':'Maw','dread':'Dread'}
REF={'pallid':'pallid_prowler','veil':'veil_prowler','maw':'blind_maw','dread':'dread_prowler'}
S=3; CW=128; RH=84; LW=80; GR=(74,70,58)
img=Image.new('RGB',((LW+CW*5)*S,(RH*5+16)*S),GR); d=ImageDraw.Draw(img)
def put(p,col,row):
    sp=Image.open(p).convert('RGBA'); sp=sp.resize((sp.width*S,sp.height*S),Image.NEAREST)
    img.paste(sp,((LW+col*CW)*S+(CW*S-sp.width)//2,(row+1)*RH*S+8*S-sp.height),sp)
d.text((8,8),'slot 1 (row) + slot 2 (column), all 3x, feet on one line',fill=(235,230,210))
for c,k in enumerate(K):
    put(M+REF[k]+'.png',c+1,0); d.text(((LW+(c+1)*CW)*S+8,RH*S+10*S),NM[k]+' (prowler)',fill=(200,195,175))
for r,a in enumerate(K):
    put(M+REF[a]+'.png',0,r+1); d.text((8,(r+2)*RH*S+10*S),NM[a]+' first',fill=(235,230,210))
    for c,b in enumerate(K):
        put(G+f'{a}_{b}.png',c+1,r+1); d.text(((LW+(c+1)*CW)*S+8,(r+2)*RH*S+10*S),f'{NM[a]} + {NM[b]}',fill=(235,230,210))
img.save('maps/renders/hound_all16.png')
