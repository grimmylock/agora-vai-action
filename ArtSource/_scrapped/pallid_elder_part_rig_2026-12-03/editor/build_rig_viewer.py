#!/usr/bin/env python3
"""Builds Tools/editor/rig_viewer.html: a rig (ArtSource/<name>/rig/<name>.rig.json) plus its part pictures inlined. python3 Tools/editor/build_rig_viewer.py [pallid_elder]"""
import base64, json, os, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..')); name = sys.argv[1] if len(sys.argv) > 1 else 'pallid_elder'
rig = json.load(open('%s/ArtSource/%s/rig/%s.rig.json' % (ROOT, name, name)))
imgs = {n: 'data:image/png;base64,' + base64.b64encode(open('%s/ArtSource/%s/parts/%s' % (ROOT, name, rig['parts'][n]['file']), 'rb').read()).decode() for n in rig['order']}
tpl = open(ROOT + '/Tools/editor/rig_viewer.template.html', encoding='utf8').read(); ev = open(ROOT + '/Tools/editor/rig_eval.js', encoding='utf8').read()
open(ROOT + '/Tools/editor/rig_viewer.html', 'w', encoding='utf8').write(tpl.replace('__EVAL__', ev).replace('__RIG__', json.dumps(rig)).replace('__IMAGES__', json.dumps(imgs)))
print('rig_viewer.html:', os.path.getsize(ROOT + '/Tools/editor/rig_viewer.html') // 1024, 'KB,', len(rig['order']), 'parts,', list(rig['clips']))
