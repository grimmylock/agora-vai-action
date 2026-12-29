"""The finished creature as plain numbers for walk.py: corners, faces, colour, marks, bone weights, and how closed in each spot is (baked once at rest, so it never changes while it moves).
blender --background <file.blend> --python export_rig.py -- <out.npz>"""
import bpy, sys, json
import numpy as np
OUT = sys.argv[sys.argv.index('--') + 1]; sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.world = bpy.data.worlds.new('w'); sc.world.light_settings.distance = 5.0; D = {}
IDS = ['body', 'acid', 'teeth', 'eyes', 'nose', 'claws', 'gums', 'tongue', 'cloth']; o = bpy.data.objects['body']; me = o.data
for q in sc.objects: q.hide_render = q.name not in ('body', 'cloth')
def grab(o, name, n, kind='value'): a = np.empty(len(o.data.vertices) * n, np.float32); o.data.attributes[name].data.foreach_get(kind, a); return a.reshape(-1, n) if n > 1 else a
for nm in IDS:
    if nm not in bpy.data.objects: continue
    o = bpy.data.objects[nm]; me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); f = np.array([p.vertices[:] for p in me.polygons], np.int32); D[nm + '_v'] = v.reshape(-1, 3); D[nm + '_f'] = f
    if nm not in ('body', 'cloth'): continue
    assert 'Col' in me.attributes, f'{nm} was never painted: the creature script stopped early'
    a = me.color_attributes.new('ao', 'FLOAT_COLOR', 'POINT'); me.color_attributes.active_color = a; me.color_attributes.render_color_index = me.color_attributes.find('ao'); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    if not o.data.materials: m = bpy.data.materials.new('m'); m.use_nodes = True; o.data.materials.append(m)
    bpy.ops.object.bake(type='AO', target='VERTEX_COLORS'); D[nm + '_ao'] = grab(o, 'ao', 4, 'color')[:, 0]; D[nm + '_col'] = grab(o, 'Col', 4, 'color')[:, :3]; D[nm + '_mark'] = grab(o, 'mark', 4, 'color')[:, :3]; D[nm + '_even'] = grab(o, 'even', 1) if 'even' in me.attributes else np.zeros(len(me.vertices))
    for a in me.attributes:
        if a.name.startswith('w_'): D[f'{nm}_{a.name}'] = grab(o, a.name, 1)
D['joints'] = bpy.data.objects['body']['joints']; np.savez(OUT, **D); print('RIG', {k: x.shape for k, x in D.items() if hasattr(x, 'shape') and k.endswith('_v')}, 'ao %.2f..%.2f' % (D['body_ao'].min(), D['body_ao'].max()))
