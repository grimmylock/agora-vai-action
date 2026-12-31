# part of the theatre corner sample (2026-12-31, ../README.md); needs SCRATCH=<work folder>
import os
import sys; sys.path[:0]=['/home/user/agora-vai-action/ArtSource/blender','/home/user/agora-vai-action/ArtSource/blender/hive']
import style, pieces, numpy as np, pickle; from PIL import Image
S=os.environ['SCRATCH'] + '/'; n=sys.argv[1]; V,Q,M=pieces.build(n,.33).mesh(); Q=np.asarray(Q)
if n in pieces.MIRROR: V=V*(-1,1,1); Q=Q[:,::-1]
ax,ay,side=pieces.AT[n]
if side=='w': V=np.c_[-V[:,1],V[:,0],V[:,2]]
m=style.Model(); mats=np.array([style.NAMES.index(x) for x in pieces.MATS]); m.solid('resin').mesh(V,Q,mats[M[Q[:,0]]],smooth=True)
if n=='n0':
    x,y=-pieces.POLE[0],pieces.POLE[1]; m.solid('steel').rod((x,y,0),(x,y,30),.7); m.solid('steel').rod((x-4.4,y,29.6),(x+4.4,y,29.6),.5); m.solid('steel_dark').turn((x,y,0),[(3.4,0),(3.2,1.2),(1,2)])
if n=='w0':
    x,y=7,-9; m.solid('steel_dark'); [m.rod((x+a,y+b,0),(x+a,y+b,13),.6) for a in (0,13) for b in (0,9)]; m.solid('steel').box(x-.8,y-.8,12,x+13.8,y+9.8,13.2,bev=.3); m.solid('sheet').box(x+1,y+1,13.2,x+7,y+6,14,bev=.3); m.solid('blood',True).box(x+3,y+2,14,x+5.6,y+4,14.1)
lift=V[:,1]+V[:,2]; r=style.render(m,int(V[:,0].min())-6,int(V[:,0].max())+24,int(V[:,1].min())-22,int(lift.max())+6,wall=0 if side!='w' else None); np.savez_compressed(S+f'h_{n}.npz',**r); Image.fromarray(r['c']).save(S+f'k_{n}.png')
