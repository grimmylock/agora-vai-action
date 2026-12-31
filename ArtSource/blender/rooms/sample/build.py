# part of the theatre corner sample (2026-12-31, ../README.md); needs SCRATCH=<work folder>
import os
# build.py <what>: one group of pictures for the sample -> $S/new/*.npz-like pngs + meta
import sys, os, json; sys.path[:0]=['/home/user/agora-vai-action/ArtSource/blender','/home/user/agora-vai-action/ArtSource/blender/rooms','/home/user/agora-vai-action/ArtSource/blender/hive']
import style, hospital as H, numpy as np; from PIL import Image
O=os.environ['SCRATCH'] + '/new/'; os.makedirs(O,exist_ok=True); w=sys.argv[1]
def save(name,c,n,meta): Image.fromarray(c).save(O+name+'.png'); Image.fromarray(n).save(O+name+'_n.png'); open(O+name+'.txt','w').write(' '.join(map(str,meta)))
if w=='floor':
    N=len(H.FLOOR); m=style.Model(); [H.floor_tile(m,i*16,n) for i,n in enumerate(H.FLOOR)]; H.floor_tile(m,-16,'plain_a'); H.floor_tile(m,N*16,'plain_a')
    r=style.render(m,-8,N*16-8,0,16,ground=False)
    for i,n in enumerate(H.FLOOR): save(f'kit_{n}',r['c'][:,i*32:i*32+32],r['n'][:,i*32:i*32+32],(0,))
elif w=='wall':
    L=['plain0']+[x for n in H.WALLS for x in (n,'plain0')]; m=style.Model(); [H.wall_face(m,i*16,n,i if n=='plain0' else 0) for i,n in enumerate(L)]; r=style.render(m,-8,len(L)*16-8,-1,57,ground=False)
    for i,n in enumerate(H.WALLS): k=(i*2+1)*32; save(f'wall_{n}',r['c'][:,k:k+32],r['n'][:,k:k+32],(17,2*57-1))
    m=style.Model(); [H.wall_top(m,0,y) for y in (-16,0,16)]; r=style.render(m,-8,8,40,56,ground=False); save('wall_top',r['c'],r['n'],(17,2*56-1))
else:
    # name, builder, canvas x0 x1 v0 v1, wall plane, hung?
    J=dict(duct=[(f'p_duct_n_{v}',(lambda m,v=v:H.duct_n(m,v)),-8,8,14,40,0,1) for v in range(3)]+[('p_duct_nw_0',H.duct_nw,-8,8,0,40,0,1)]+[(f'p_duct_w_{v}',(lambda m,v=v:H.duct_w(m,v)),-8,8,20,54,None,0) for v in range(2)],
      vent=[('p_vent_w_0',H.vent_w,-10,24,-12,66,None,0)],table=[('p_steeltable_0',H.table,-22,34,-14,38,None,0)],stand=[(f'p_ivstand_{v}',H.stand,-12,26,-8,42,None,0) for v in range(2)],lamp=[('p_lamprig_0',H.lamp,-20,20,8,60,None,0)])
    for name,f,x0,x1,v0,v1,wall,hung in J[w]:
        m=style.Model(); f(m); cut=name.startswith('p_duct')
        r=style.render(m,x0-(8 if cut else 0),x1+(8 if cut else 0),v0,v1,ground=w not in('lamp','duct'),wall=wall); c,n=r['c'],r['n']
        if cut:
            c,n=c[:,16:-16],n[:,16:-16]
            if '_w_' in name: k=2*(v1-(16+36.5)); 
        save(name,c,n,(1-2*x0,2*v1+(1 if hung else -5)))
