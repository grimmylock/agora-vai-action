# Writes the RK-12 model for the game (GameCore/LiveGun.cs): Resources/Models/rk12_mesh.bytes + rk12_atlas.bytes (the drawing plus colour swatches).
#   python3 live_export.py [preview.png]     preview = the file drawn the way LiveGun draws it (far triangles first, one sample a screen pixel)
import struct, sys
import numpy as np
from scipy import ndimage
from PIL import Image, ImageDraw
from live_lib import *
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../Assets/Resources/Models/')
GRIP=(4.4*7.17, 8.8*7.17)          # HeldWeapon.cs Grips / Dense of RK12Kuvalda, in drawing pixels: the mesh turns about it
setup(); g=rk12(); gx,gz=GRIP[0]-g.CX, g.CY-GRIP[1]
def group(n):
    if n in ('hammer','trigger'): return 1 if n=='hammer' else 2
    if n.startswith('round '): return 4
    if n=='crane': return 5
    if n=='pin': return 6
    return 3 if n=='drum' or n.split()[0] in ('hole','mouth','flute') else 0
dg=bpy.context.evaluated_depsgraph_get(); parts=[]; swatches=[]
for name,o in g.parts.items():
    col=[c for c in o.data.materials[0].node_tree.nodes if c.type=='VALTORGB'][0].color_ramp.elements[2].color[:3]
    col=np.array([255*(12.92*c if c<=.0031308 else 1.055*c**(1/2.4)-.055) for c in col])
    tex=any(n.type=='TEX_IMAGE' for n in o.data.materials[0].node_tree.nodes)
    me=o.evaluated_get(dg).to_mesh(); bm=bmesh.new(); bm.from_mesh(me); o.evaluated_get(dg).to_mesh_clear()
    for _ in range(4):     # small triangles sort properly far-to-near
        long=[e for e in bm.edges if e.calc_length()>9]
        if not long: break
        bmesh.ops.subdivide_edges(bm,edges=long,cuts=1)
    bmesh.ops.triangulate(bm,faces=bm.faces); bm.normal_update(); tris=[]
    for f in bm.faces:
        n=f.normal; side=tex and abs(n.y)>.8
        k=1.0 if n.z>.7 or abs(n.y)>.8 else .62 if n.z<-.7 else .85 if abs(n.x)>.7 else 1.14
        c=tuple(int(v) for v in np.clip(col*k+(8 if k>1 else 0),0,255))
        if not side and c not in swatches: swatches.append(c)
        tris.append(([v.co.copy() for v in f.verts], None if side else swatches.index(c)))
    bm.free(); parts.append((name,group(name),tris))
# atlas: the drawing on top (its clear pixels filled from the nearest drawn one, the mesh has its own outline), 4x4 swatches below
A=g.A; _,(iy,ix)=ndimage.distance_transform_edt(A[...,3]<=110,return_indices=True); fill=A[iy,ix][...,:3]
per=g.W//4; AH=g.H+4*((len(swatches)+per-1)//per)
atlas=np.zeros((AH,g.W,4),np.uint8); atlas[...,3]=255; atlas[:g.H,:,:3]=fill
for i,c in enumerate(swatches): x,y=(i%per)*4, g.H+(i//per)*4; atlas[y:y+4,x:x+4,:3]=c
Image.fromarray(atlas).save(OUT+'rk12_atlas.bytes','PNG')
def uv(co,sw):
    if sw is None: return ((co.x+g.CX)/g.W, 1-(g.CY-co.z)/AH)
    return (((sw%per)*4+2)/g.W, 1-(g.H+(sw//per)*4+2)/AH)
# pivots, from the grip, in drawing pixels: hammer x z, trigger x z, drum axis z, swing hinge z
piv=[36-g.CX-gx, g.CY-30-gz, 48-g.CX-gx, g.CY-41-gz, g.CY-CYL_V-gz, g.CY-38-gz]
with open(OUT+'rk12_mesh.bytes','wb') as f:
    f.write(struct.pack('<i6f',len(parts),*piv))
    for name,grp,tris in parts:
        f.write(struct.pack('<ii',grp,len(tris)))
        for vs,sw in tris:
            for v in vs: f.write(struct.pack('<5f',v.x-gx,v.y,v.z-gz,*uv(v,sw)))
print('parts',len(parts),'triangles',sum(len(t) for *_,t in parts),'swatches',len(swatches))
if len(sys.argv)>1:
    def draw(left,deg,z,size=(1150,1150)):
        roll=np.radians(90*np.sin(np.radians(deg))**2); a=np.radians(deg-180 if left else deg); tri=[]
        for name,grp,tris in parts:
            for vs,sw in tris:
                p=np.array([(v.x-gx,v.y,v.z-gz) for v in vs])
                if left: p[:,:2]*=-1
                y=p[:,1]*np.cos(roll)-p[:,2]*np.sin(roll); h=p[:,1]*np.sin(roll)+p[:,2]*np.cos(roll); x=p[:,0]
                if (x[1]-x[0])*(h[2]-h[0])-(x[2]-x[0])*(h[1]-h[0])<=0: continue
                X=(x*np.cos(a)+h*np.sin(a))*z+size[0]/2; Y=(x*np.sin(a)-h*np.cos(a))*z+size[1]/2
                tri.append((y.mean(),X,Y,np.array([uv(v,sw) for v in vs])))
        im=np.zeros((size[1],size[0],3),np.uint8); im[:]=(110,113,109)
        for _,X,Y,T in sorted(tri,key=lambda t:-t[0]):
            x0,x1,y0,y1=max(0,int(X.min())),min(size[0],int(X.max())+2),max(0,int(Y.min())),min(size[1],int(Y.max())+2)
            if x1<=x0 or y1<=y0: continue
            qy,qx=np.mgrid[y0:y1,x0:x1]+.5; d=(Y[1]-Y[2])*(X[0]-X[2])+(X[2]-X[1])*(Y[0]-Y[2])
            if abs(d)<1e-6: continue
            l0=((Y[1]-Y[2])*(qx-X[2])+(X[2]-X[1])*(qy-Y[2]))/d; l1=((Y[2]-Y[0])*(qx-X[2])+(X[0]-X[2])*(qy-Y[2]))/d; l2=1-l0-l1
            m=(l0>=-.002)&(l1>=-.002)&(l2>=-.002)
            u=l0*T[0,0]+l1*T[1,0]+l2*T[2,0]; v=l0*T[0,1]+l1*T[1,1]+l2*T[2,1]
            tx=np.clip((u*g.W).astype(int),0,g.W-1); ty=np.clip(((1-v)*AH).astype(int),0,AH-1)
            im[y0:y1,x0:x1][m]=atlas[ty[m],tx[m],:3]
        return Image.fromarray(im)
    s=Image.new('RGB',(2300,2300)); 
    for i,(l,deg) in enumerate(((False,0),(True,180),(False,40),(False,90))): s.paste(draw(l,deg,3.8),((i%2)*1150,(i//2)*1150))
    s.save(sys.argv[1])
