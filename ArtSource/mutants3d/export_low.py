"""The old console body of a finished creature: few triangles and small textures with the shadows, dirt and wounds painted in. blender --background <file.blend> --python export_low.py -- <out.npz>"""
import bpy, sys, math
import numpy as np
OUT = sys.argv[sys.argv.index('--') + 1]; sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 12; D = {}; TRIS = dict(body=850, cloth=260, acid=130, teeth=90, nose=40, claws=80, gums=40, tongue=16); FLAT = dict(acid=(.36, .82, .06), teeth=(.66, .58, .38), nose=(.02, .02, .02), claws=(.06, .05, .045), gums=(.26, .06, .05), tongue=(.30, .10, .08))
def only(o): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
for nm, k in TRIS.items():
    if nm not in bpy.data.objects: continue
    hi = bpy.data.objects[nm]; lo = bpy.data.objects.new('lo', hi.data.copy()); sc.collection.objects.link(lo); only(lo); d = lo.modifiers.new('d', 'DECIMATE'); d.ratio = k / (len(lo.data.polygons) * 2); bpy.ops.object.modifier_apply(modifier='d'); d = lo.modifiers.new('t', 'TRIANGULATE'); bpy.ops.object.modifier_apply(modifier='t'); me = lo.data
    if nm in ('body', 'cloth'):
        TEX = 128 if nm == 'body' else 64; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(80), island_margin=.012); bpy.ops.object.mode_set(mode='OBJECT'); img = bpy.data.images.new('t' + nm, TEX, TEX, float_buffer=True)
        m = bpy.data.materials.new('hi' + nm); m.use_nodes = True; n, l = m.node_tree.nodes, m.node_tree.links; a = n.new('ShaderNodeAttribute'); a.attribute_name = 'Col'; q = n.new('ShaderNodeAttribute'); q.attribute_name = 'mark'; se = n.new('ShaderNodeSeparateColor'); l.new(q.outputs['Color'], se.inputs[0]); mw = n.new('ShaderNodeMix'); mw.data_type = 'RGBA'; l.new(se.outputs['Blue'], mw.inputs['Factor']); l.new(a.outputs['Color'], mw.inputs['A']); mw.inputs['B'].default_value = (.17, .025, .02, 1); ao = n.new('ShaderNodeAmbientOcclusion'); ao.inputs['Distance'].default_value = 3; l.new(mw.outputs['Result'], ao.inputs['Color'])
        no = n.new('ShaderNodeTexNoise'); no.inputs['Scale'].default_value = .55 if nm == 'cloth' else .9; no.inputs['Detail'].default_value = 9; r = n.new('ShaderNodeMapRange'); r.inputs['From Min'].default_value = .36; r.inputs['From Max'].default_value = .62; r.inputs['To Min'].default_value = .38; r.inputs['To Max'].default_value = 1.1; l.new(no.outputs[0], r.inputs['Value']); mu = n.new('ShaderNodeVectorMath'); mu.operation = 'SCALE'; l.new(ao.outputs['Color'], mu.inputs[0]); l.new(r.outputs[0], mu.inputs['Scale']); e = n.new('ShaderNodeEmission'); l.new(mu.outputs[0], e.inputs[0]); l.new(e.outputs[0], n['Material Output'].inputs[0]); hi.data.materials.clear(); hi.data.materials.append(m)
        m = bpy.data.materials.new('lo' + nm); m.use_nodes = True; t = m.node_tree.nodes.new('ShaderNodeTexImage'); t.image = img; m.node_tree.nodes.active = t; me.materials.clear(); me.materials.append(m); bpy.ops.object.select_all(action='DESELECT'); hi.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo; bpy.ops.object.bake(type='EMIT', use_selected_to_active=True, cage_extrusion=.7, max_ray_distance=1.8, margin=3)
        px = np.array(img.pixels[:]).reshape(TEX, TEX, 4)[..., :3]
        if 'acid' in bpy.data.objects and nm == 'body':                    # a skin this broken shreds at this size: scraps are evened out inside their own piece
            k = (px.sum(-1) > .01).astype(float); acc, cnt = np.zeros_like(px), np.zeros_like(k)
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1): g_ = 4 if dy == dx == 0 else 1.5; acc += g_ * np.roll(px * k[..., None], (dy, dx), (0, 1)); cnt += g_ * np.roll(k, (dy, dx), (0, 1))
            px = np.where(k[..., None] > 0, (acc / np.maximum(cnt, 1e-6)[..., None]), px); lum = np.median(px[k > 0].mean(-1)); px = np.where(k[..., None] > 0, np.clip(px, lum * .30, 1), px)
        X = px.reshape(-1, 3); X = X[X.sum(1) > .01]; g = np.random.default_rng(0); C = X[g.choice(len(X), 48)]
        for _ in range(10): z = ((X[:, None] - C[None]) ** 2).sum(-1).argmin(1); C = np.array([X[z == i].mean(0) if (z == i).any() else C[i] for i in range(48)])
        D[nm + '_tex'] = C[((px.reshape(-1, 1, 3) - C[None]) ** 2).sum(-1).argmin(1)].reshape(TEX, TEX, 3); u = np.empty(len(me.loops) * 2, np.float32); me.uv_layers.active.data.foreach_get('uv', u); D[nm + '_uv'] = u.reshape(-1, 3, 2)
    else: D[nm + '_flat'] = np.array(FLAT[nm])
    v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); D[nm + '_v'] = v.reshape(-1, 3); D[nm + '_t'] = np.array([p.vertices[:] for p in me.polygons], np.int32); print('LOW', nm, len(me.polygons)); lo.hide_render = True
np.savez(OUT, **D)
