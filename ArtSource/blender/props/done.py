"""After a batch: README with the counts, ticks in PROPS_LIST.md, a line in the work log.  python3 done.py <batch number>"""
import json, glob, os, re, sys
P = os.path.dirname(os.path.abspath(__file__)); R = os.path.abspath(f'{P}/../../..'); num = int(sys.argv[1]); V = json.load(open(f'{P}/verdicts.json')); C = json.load(open(f'{P}/counts.json')) if os.path.exists(f'{P}/counts.json') else {}
c = json.load(open(f"{os.environ.get('PROPS_RAW', R + '/Tools/render/_render/props')}/{num:02d}/count.json")); new = str(num) not in C; C[str(num)] = c; json.dump(C, open(f'{P}/counts.json', 'w'), indent=1)
forms = {k for k in V[str(num)]}; L = open(f'{P}/PROPS_LIST.md').read(); i = L.index(f'## Batch {num}.'); j = L.find('\n## ', i + 5); part = L[i:j]; part = '\n'.join(l.replace('| [ ] |', '| [x] |', 1) if l.startswith('| [ ] |') and not any(q in V[str(num)].get('_skip', []) for q in [l.split('|')[2].strip()]) else l for l in part.split('\n')); open(f'{P}/PROPS_LIST.md', 'w').write(L[:i] + part + L[j:])
q = [l for l in open(f'{P}/QUESTIONS.md') if l.startswith('- ')] if os.path.exists(f'{P}/QUESTIONS.md') else []; t = [sum(C[k][w] for k in C) for w in ('pictures', 'keep', 'fix', 'redo')]
rows = '\n'.join(f"| [{k}](batch_{int(k):02d}.png) | {C[k]['title']} | {C[k]['pictures']} | {C[k]['keep']} | {C[k]['fix']} | {C[k]['redo']} | {V[k].get('_note', '')} |" for k in sorted(C, key=int))
open(f'{R}/maps/renders/props/README.md', 'w').write(f"""# Every prop in Blender: where it stands

Style of the first preview (`ArtSource/blender/props/style.py`). **In the game behind the Blender switch (Testing Ground > "BLENDER PROPS ON EVERY MAP"), packed by `pack_game.py`; not run in Unity yet.** Counts are pictures (variants, sides and states each count). The verdicts are Claude's own, prop by prop, under each sheet. The whole set at a glance: [`overview.png`](overview.png).

**{len(C)} of 23 batches done: {t[0]} pictures, {t[1]} keep, {t[2]} fix, {t[3]} redo.** Open questions: {len(q)}, in [`QUESTIONS.md`](../../../ArtSource/blender/props/QUESTIONS.md).

| Batch | What | Pictures | Keep | Fix | Redo | Note |
|-|-|-|-|-|-|-|
{rows}
""")
if new: open(f'{R}/ArtSource/WORK_LOG.md', 'a').write(f"\n- **Props batch {num}, {c['title'].lower()}** (pictures only): {c['pictures']} pictures, {c['keep']} keep, {c['fix']} fix, {c['redo']} redo. `maps/renders/props/batch_{num:02d}.png`.\n")
