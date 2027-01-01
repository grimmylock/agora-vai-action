"""Grey, untextured pictures of the wall mass. Run: python show_grey.py <out dir> <game|front|side|low> [voxel]"""
import bpy, sys, math, os
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import pieces
OUT, VIEW = sys.argv[1:3]; H = float(sys.argv[3]) if len(sys.argv) > 3 else .4
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; cache = f'{OUT}/mass_{H}.npz'
if os.path.exists(cache): d = np.load(cache); V, Q = d['V'], d['Q']
else: V, Q, M = pieces.wall_mass(h=H).mesh(); np.savez(cache, V=V, Q=Q, M=M)
def mat(v, rough=.75): m = bpy.data.materials.new('m'); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (v, v, v, 1); b.inputs['Roughness'].default_value = rough; return m
def obj(V, Q, m, smooth=True):
    me = bpy.data.meshes.new('o'); me.from_pydata(V.tolist() if hasattr(V, 'tolist') else V, [], Q.tolist() if hasattr(Q, 'tolist') else Q); me.materials.append(m); me.polygons.foreach_set('use_smooth', [smooth] * len(me.polygons)); o = bpy.data.objects.new('o', me); sc.collection.objects.link(o); return o
o = obj(V, Q, mat(.42, .6)); s = o.modifiers.new('s', 'SMOOTH'); s.factor = .5; s.iterations = 2
MAN = (57, -30)
B = lambda x0, y0, z0, x1, y1, z1: ([(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)])
obj(*B(-200, -300, -4, 200, 10, 0), mat(.3), False); obj(*B(-200, 0, 0, 200, 12, 28), mat(.36), False)
for x in range(-192, 200, 16): obj(*B(x - .15, -300, 0, x + .15, 0, .04), mat(.2), False)
for y in range(-288, 0, 16): obj(*B(-200, y - .15, 0, 200, y + .15, .04), mat(.2), False)
bpy.ops.mesh.primitive_cylinder_add(radius=.7, depth=30, location=(*pieces.POLE, 15)); bpy.context.object.data.materials.append(mat(.6)); bpy.ops.mesh.primitive_cylinder_add(radius=3.4, depth=1, location=(*pieces.POLE, .5)); bpy.context.object.data.materials.append(mat(.6))
for z, r, d in ((8.5, 4.2, 17), ): bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=d, location=(*MAN, z), vertices=48); bpy.context.object.data.materials.append(mat(.7))       # a marker as tall and wide as a person
bpy.ops.mesh.primitive_uv_sphere_add(radius=4.2, location=(*MAN, 18.5), segments=48, ring_count=24); bpy.context.object.data.materials.append(mat(.7))
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.8, .85, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .32
L = bpy.data.lights.new('sun', 'SUN'); L.energy = 3.4; L.angle = .06; l = bpy.data.objects.new('sun', L); l.rotation_euler = Vector((-.5, -.42, .72)).to_track_quat('Z', 'Y').to_euler(); sc.collection.objects.link(l)      # from the upper left, as the Taken's
cam = bpy.data.cameras.new('c'); k = bpy.data.objects.new('c', cam); sc.collection.objects.link(k); sc.camera = k
def look(frm, at): k.location = frm; k.rotation_euler = (Vector(frm) - Vector(at)).to_track_quat('Z', 'Y').to_euler()
sc.render.engine = 'CYCLES'; sc.cycles.samples = 40; sc.cycles.use_denoising = False; sc.cycles.max_bounces = 3; sc.view_settings.view_transform = 'Standard'; r = sc.render; r.resolution_x, r.resolution_y = 1300, 760
if VIEW == 'game': cam.type = 'ORTHO'; cam.ortho_scale = 130; look((0, -200, 184), (0, -26, 10)); r.resolution_x, r.resolution_y = 1300, 640       # drawn as the game draws: straight from the south, floor and height both at full length (stretched below)
elif VIEW == 'front': cam.lens = 40; look((-78, -118, 62), (0, -14, 9))
elif VIEW == 'side': cam.lens = 45; look((-116, -66, 30), (-4, -16, 10))
else: cam.lens = 38; look((34, -112, 30), (4, -16, 13))
r.filepath = f'{OUT}/grey_{VIEW}.png'; bpy.ops.render.render(write_still=True)
if VIEW == 'game': from PIL import Image; i = Image.open(r.filepath).convert('RGB'); i.resize((i.width, int(i.height * 2 ** .5)), 3).save(r.filepath)
print(len(V), len(Q), V.min(0), V.max(0))
