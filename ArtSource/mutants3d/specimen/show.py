"""Stills of a painted model, for the eye: /tmp/bl/bin/python show.py <painted.npz> <skin.png> <out.png> [open 0..1]      four views, lids turned up by `open`"""
import sys, math
import numpy as np, bpy
from mathutils import Matrix, Vector
z = dict(np.load(sys.argv[1], allow_pickle=True)); OPEN = float(sys.argv[4]) if len(sys.argv) > 4 else 1.; v = z['v'].copy()
for i, (d, e) in enumerate(zip(z['way'], z['eyes3'])):
    s = Vector(np.cross((0, 0, 1), d)).normalized()
    for k, a in ((4, -1.15), (5, .75)): m = z['a'] == k + 3 * i; R = np.array(Matrix.Rotation(a * OPEN, 3, s)); v[m] = (v[m] - e[:3]) @ R.T + e[:3]
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; me = bpy.data.meshes.new('m'); me.from_pydata(v.tolist(), [], z['f'].tolist()); uv = me.uv_layers.new(); uv.data.foreach_set('uv', z['uv'].reshape(-1)); o = bpy.data.objects.new('m', me); S.collection.objects.link(o); M = bpy.data.materials.new('m'); M.use_nodes = True; t = M.node_tree; im = t.nodes.new('ShaderNodeTexImage'); im.image = bpy.data.images.load(sys.argv[2]); b = t.nodes['Principled BSDF']; t.links.new(im.outputs[0], b.inputs['Base Color']); b.inputs['Roughness'].default_value = .55; me.materials.append(M); [setattr(q, 'use_smooth', True) for q in me.polygons]
W = bpy.data.worlds.new('w'); S.world = W; W.use_nodes = True; W.node_tree.nodes['Background'].inputs[0].default_value = (.5, .52, .56, 1); W.node_tree.nodes['Background'].inputs[1].default_value = .75; sun = bpy.data.lights.new('s', 'SUN'); sun.energy = 3.2; so = bpy.data.objects.new('s', sun); so.rotation_euler = (math.radians(35), math.radians(-30), 0); S.collection.objects.link(so)
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.ortho_scale = 56; co = bpy.data.objects.new('c', cam); S.collection.objects.link(co); S.camera = co; S.render.engine = 'CYCLES'; S.cycles.samples = 24; S.cycles.device = 'CPU'; S.render.resolution_x = S.render.resolution_y = 470; S.view_settings.view_transform = 'Standard'; out = []
for k, d in enumerate(((.87, 0, .5), (.72, .5, .5), (.1, .87, .5), (-.87, .1, .5))): d = Vector(d).normalized(); co.location = Vector((0, 0, -4)) + d * 200; co.rotation_euler = d.to_track_quat('Z', 'Y').to_euler(); S.render.filepath = f'{sys.argv[3]}.{k}.png'; bpy.ops.render.render(write_still=True); out.append(S.render.filepath)
from PIL import Image
P = Image.new('RGB', (1880, 470)); [P.paste(Image.open(q).convert('RGB'), (i * 470, 0)) for i, q in enumerate(out)]; P.save(sys.argv[3])
