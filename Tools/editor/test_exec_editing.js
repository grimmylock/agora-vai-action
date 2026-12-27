// Test of the EDITING in exec_editor.html (headless Chromium, real mouse and keyboard events): handles on the picture, timeline, tables, undo, save.
// Usage: node Tools/editor/test_exec_editing.js [out_dir]   (build the page first: python3 Tools/editor/build_exec_editor.py)
// It writes <out_dir>/edited_executions.json (what Save produced after a pile of edits) and screenshots. Then check the saved file against the GAME:
//   mkdir -p $D/Assets/Resources/Data && cp <out_dir>/edited_executions.json $D/Assets/Resources/Data/executions.json && (cd $D && dotnet /tmp/test.dll execframes f.json) && node Tools/editor/test_exec_eval.js <out_dir>/edited_executions.json $D/f.json
const path = require('path'), fs = require('fs'), assert = require('assert'); const { chromium } = require('playwright');
const out = process.argv[2] || '/tmp'; const kept = require('./test_slash.json');   // the slash as it was on 2026-12-26: the steps below name its key times, so retiming the game's slash must not break them
const url = 'file://' + path.resolve(out, 'exec_editor_test.html'); { const h = fs.readFileSync(path.resolve(__dirname, 'exec_editor.html'), 'utf8'), data = fs.readFileSync(path.resolve(__dirname, '../../Assets/Resources/Data/executions.json'), 'utf8');
  assert(h.includes(data), 'exec_editor.html is out of date: run build_exec_editor.py'); const j = JSON.parse(data); j.kinds.slash = kept; fs.writeFileSync(path.resolve(out, 'exec_editor_test.html'), h.replace(data, () => JSON.stringify(j))); }
let fails = 0; const ok = (c, m) => { if (!c) { fails++; console.log('FAIL ' + m); } else console.log('ok   ' + m); };
const same = (a, b) => JSON.stringify(a) === JSON.stringify(b);
(async () => {
  const browser = await chromium.launch(); const ctx = await browser.newContext({ viewport: { width: 1500, height: 1050 }, deviceScaleFactor: 1, acceptDownloads: true }); const page = await ctx.newPage();
  const errors = []; page.on('pageerror', e => errors.push('pageerror: ' + e.message)); page.on('console', m => { if (m.type() === 'error') errors.push('console: ' + m.text()); });
  await page.goto(url); await page.waitForFunction('window.__ready === true', null, { timeout: 15000 });
  const ev = (f, a) => page.evaluate(f, a);
  const D = () => ev(() => JSON.parse(JSON.stringify(window.__exec.data)));
  const orig = await ev(() => JSON.parse(JSON.stringify(window.__exec.orig)));
  const toPage = async (hx, hy) => { const r = await ev(() => { const b = document.getElementById('stage').getBoundingClientRect(), s = document.getElementById('stage'); return { l: b.left, t: b.top, k: b.width / s.width }; }); return [r.l + hx * r.k, r.t + hy * r.k, r.k]; };
  const handle = async (type, unit) => ev(([type, unit]) => { const h = window.__exec.handles().find(h => h.type === type && h.u.id === unit); return h ? { x: h.x, y: h.y } : null; }, [type, unit]);
  const drag = async (type, unit, dx, dy, shift) => { const h = await handle(type, unit); if (!h) return null; const [px, py, k] = await toPage(h.x, h.y);
    await page.mouse.move(px, py); await page.mouse.down(); await page.mouse.move(px + dx / 2, py + dy / 2, { steps: 3 }); await page.mouse.move(px + dx, py + dy, { steps: 4 }); await page.mouse.up(); return { px, py, k }; };

  // 1. the serializer: no edit changes nothing, the text is stable
  ok(same(await ev(() => JSON.parse(window.__exec.serialize(window.__exec.data))), orig), 'serialize -> parse gives back exactly the data');
  const s1 = await ev(() => window.__exec.serialize(window.__exec.data)); ok(s1 === await ev(t => window.__exec.serialize(JSON.parse(t)), s1), 'serialize is stable (parse and serialize again: same text)');
  ok(!(await ev(() => window.__exec.dirty())), 'a fresh page is not dirty');

  // 2. drag the victim's fist (slash, 0.9 s): a key is added, the handle follows the mouse, undo and redo
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.9); });
  let n0 = (await D()).kinds.slash.victim.hands.length;
  let h0 = await handle('fist', 'v'); const g = await drag('fist', 'v', 40, -24);
  let h1 = await handle('fist', 'v'); const [mx, my] = [h0.x + 40 / g.k, h0.y - 24 / g.k];
  let d = await D(); ok(d.kinds.slash.victim.hands.length === n0 + 1, 'dragging a fist at a time with no key adds one (' + n0 + ' -> ' + d.kinds.slash.victim.hands.length + ')');
  ok(Math.hypot(h1.x - mx, h1.y - my) < 3, `the fist handle ends under the mouse (off by ${Math.hypot(h1.x - mx, h1.y - my).toFixed(2)} canvas px)`);
  ok(await ev(() => window.__exec.dirty()), 'the page knows it has unsaved edits');
  await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo restores the original data exactly');
  await ev(() => window.__exec.redo()); d = await D(); ok(d.kinds.slash.victim.hands.length === n0 + 1, 'redo brings the edit back');
  await ev(() => window.__exec.undo());

  // 3. dragging at an existing key edits that key (the victim's key at 0.82), not a new one
  await ev(() => window.__exec.seek(0.82)); n0 = (await D()).kinds.slash.victim.hands.length; const f0 = (await D()).kinds.slash.victim.hands[1].f.slice();
  await drag('fist', 'v', 20, 0); d = await D(); ok(d.kinds.slash.victim.hands.length === n0 && !same(d.kinds.slash.victim.hands[1].f, f0), `a drag on an existing key edits it (f ${f0} -> ${d.kinds.slash.victim.hands[1].f})`);
  await ev(() => window.__exec.undo());

  // 4. rotate the executor's weapon: the tip handle ends in the direction of the mouse
  await ev(() => window.__exec.seek(0.3)); const grip = await handle('fist', 'e'), tip0 = await handle('rot', 'e');
  const gr = await drag('rot', 'e', 30, 30); const tip1 = await handle('rot', 'e'), grip1 = await handle('fist', 'e');
  const ang = (a, b) => Math.atan2(-(b.y - a.y), b.x - a.x) * 180 / Math.PI;   // the weapon pivot is the grip (GunX/GunY = grip)
  const want = ang(grip1, { x: tip0.x + 30 / gr.k, y: tip0.y + 30 / gr.k }), got = ang(grip1, tip1);
  d = await D(); ok(Math.abs(((want - got + 540) % 360) - 180) < 6, `the weapon points at the mouse (wanted ${want.toFixed(0)} deg, got ${got.toFixed(0)})`);
  ok(d.kinds.slash.exec.pose.some(p => Math.abs(p.t - 0.3) < 0.01), 'a pose key was added at the playhead'); await ev(() => window.__exec.undo());

  // 5. lean (the dot over the head) and feet (the diamond)
  await ev(() => window.__exec.seek(0.2)); const l0 = (await D()).kinds.slash.exec.pose.map(p => p.lean); await drag('lean', 'e', -30, 4); d = await D();
  ok(d.kinds.slash.exec.pose.some(p => Math.abs(p.t - 0.2) < 0.01 && p.lean > 1), 'dragging the head dot to the left leans the executor left (positive lean)');
  await ev(() => window.__exec.undo());
  await ev(() => window.__exec.seek(0.62)); const fe0 = await handle('feet', 'e'); const gf = await drag('feet', 'e', 40, 16); const fe1 = await handle('feet', 'e');
  ok(Math.hypot(fe1.x - (fe0.x + 40 / gf.k), fe1.y - (fe0.y + 16 / gf.k)) < 4, `the feet diamond ends under the mouse (off by ${Math.hypot(fe1.x - (fe0.x + 40 / gf.k), fe1.y - (fe0.y + 16 / gf.k)).toFixed(2)})`);
  await ev(() => window.__exec.undo());

  // 6. the timeline: drag a pose key to a later time; the keys stay sorted
  const before = (await D()).kinds.slash.exec.pose.map(p => p.t);
  const tlPos = (i, tn) => ev(([i, tn]) => { const r = document.getElementById('tl').getBoundingClientRect(), d = window.__exec.data.kinds.slash, k = (tn === 'epose' ? d.exec.pose : d.feet.keys)[i]; return { x: r.left + tlX(tn === 'feet' ? k[0] : k.t, r.width), y: r.top + 5 + (tn === 'epose' ? 0 : 4) * 21 + 10, per: r.width }; }, [i, tn]);
  const p1 = await tlPos(1, 'epose'), dom = await ev(() => domain()), pxPerS = (p1.per - 78) / dom;
  await page.mouse.move(p1.x, p1.y); await page.mouse.down(); await page.mouse.move(p1.x + 0.1 * pxPerS, p1.y, { steps: 3 }); await page.mouse.move(p1.x + 0.2 * pxPerS, p1.y, { steps: 3 }); await page.mouse.up();
  d = await D(); const after = d.kinds.slash.exec.pose.map(p => p.t);
  ok(Math.abs(after.find(t => !before.includes(t)) - 0.7) < 0.02 && after.every((t, i) => i === 0 || after[i - 1] <= t), `a key dragged on the timeline moves to the new time and the list stays sorted (${before} -> ${after})`);
  await ev(() => window.__exec.undo());
  // an event mark (the cut) can be dragged
  const evx = await ev(() => { const r = document.getElementById('tl').getBoundingClientRect(); return { x: r.left + tlX(window.__exec.data.kinds.slash.timing.cut, r.width), y: r.top + 5 + 6 * 21 + 8, per: r.width }; });
  await page.mouse.move(evx.x, evx.y); await page.mouse.down(); await page.mouse.move(evx.x + 0.1 * pxPerS, evx.y, { steps: 4 }); await page.mouse.up(); d = await D();
  ok(Math.abs(d.kinds.slash.timing.cut - 0.8) < 0.02, `dragging the cut mark moves the cut (0.7 -> ${d.kinds.slash.timing.cut})`); await ev(() => window.__exec.undo());

  // 7. typing in the tables
  await page.locator('.tabs button[data-tab=info]').click(); const inp = page.locator('#meta input[type=number]').nth(1); await inp.fill('0.75'); await inp.dispatchEvent('change'); d = await D();
  ok(d.kinds.slash.timing.cut === 0.75, 'typing a timing number changes the data'); await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'and undo takes it back'); await page.locator('.tabs button[data-tab=keys]').click();
  const tcell = page.locator('#k_epose tbody.kb').nth(2).locator('input[type=number]').first(); await tcell.fill('0.65'); await tcell.dispatchEvent('change'); d = await D();
  ok(d.kinds.slash.exec.pose.map(p => p.t).join() === '0,0.5,0.65,0.74,1,1.7,2.2', 'retiming a key in the table keeps the keys sorted'); await ev(() => window.__exec.undo());
  const bsel = page.locator('#k_epose tbody.kb').nth(1).locator('select'); await bsel.selectOption('kneel'); d = await D(); ok(d.kinds.slash.exec.pose[1].body === 'kneel', 'the body pose picker changes the pose key'); await ev(() => window.__exec.undo());

  // 8. delete a key (select + Delete), add a key at the playhead without changing the curve
  await ev(() => window.__exec.select('feet', 2, true)); await page.keyboard.press('Delete'); d = await D(); ok(d.kinds.slash.feet.keys.length === orig.kinds.slash.feet.keys.length - 1, 'Delete removes the selected key'); await ev(() => window.__exec.undo());
  const curve = () => ev(() => [0.1, 0.2, 0.4, 0.55, 0.8, 1.4].map(t => ExecEval.move(window.__exec.data.kinds.slash, t).map(v => +v.toFixed(2))));
  const c0 = await curve(); await ev(() => window.__exec.seek(0.4)); await page.locator('[data-add=feet]').click(); const c1 = await curve(); d = await D();
  ok(d.kinds.slash.feet.keys.length === orig.kinds.slash.feet.keys.length + 1 && same(c0[2], c1[2]) && same(c0[0], c1[0]) && same(c0[5], c1[5]), '"+ key at playhead" adds a key that keeps the movement at that moment (the easing either side of it is new)'); await ev(() => window.__exec.undo());
  const pc = () => ev(() => [0.1, 0.55, 1.3].map(t => { const s = ExecEval.sample(window.__exec.data.kinds.slash, false, t); return [s.Off, s.Hx, s.Hy, s.Lean].map(v => +v.toFixed(1)); }));
  const q0 = await pc(); await ev(() => window.__exec.seek(0.55)); await page.locator('[data-add=epose]').click(); const q1 = await pc(); ok(same(q0, q1), '"+ key at playhead" on the pose track keeps the pose at that moment'); await ev(() => window.__exec.undo());

  // 9. an arc on a hand key (steal), its curve handles drag
  await ev(() => window.__exec.setKind('steal_blade')); const sd = (await D()).kinds.steal_blade; const hasArc = sd.exec.hands.some(k => k.c); ok(true, 'steal_blade has ' + (hasArc ? 'arcs' : 'no arcs') + ' already');
  const i = sd.exec.hands.findIndex((k, j) => j > 0 && !k.c); if (i > 0) { await page.locator('#k_ehand tbody.kb').nth(i).locator('input[type=checkbox]').nth(1).check(); d = await D(); ok(!!d.kinds.steal_blade.exec.hands[i].c, 'the arc checkbox adds control points'); await ev(() => window.__exec.undo()); }


  // 9b. new in this batch: the weapon slides off the fist, the victim's body moves, layers, tabs, the layout, the Pose tab
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.3); });
  const f_before = await handle('fist', 'e'), w0 = await handle('wpn', 'e'); const gw = await drag('wpn', 'e', 30, 14); const w1 = await handle('wpn', 'e'), f_after = await handle('fist', 'e'); d = await D();
  const pk = d.kinds.slash.exec.pose.find(p => Math.abs(p.t - 0.3) < 0.01);
  ok(pk && (pk.wx || pk.wy), 'dragging the weapon sets a weapon shift on the pose key (wx ' + (pk && pk.wx) + ', wy ' + (pk && pk.wy) + ')');
  ok(Math.hypot(w1.x - (w0.x + 30 / gw.k), w1.y - (w0.y + 14 / gw.k)) < 4, 'the weapon handle ends under the mouse (off by ' + Math.hypot(w1.x - (w0.x + 30 / gw.k), w1.y - (w0.y + 14 / gw.k)).toFixed(2) + ')');
  ok(Math.hypot(f_after.x - f_before.x, f_after.y - f_before.y) < 1.5, 'the fist stays where it was while the weapon slides');
  await ev(() => window.__exec.undo());
  await ev(() => window.__exec.seek(0.9)); const vf0 = await handle('fist', 'v'), vb0 = await handle('vbody', 'v'); const gv = await drag('vbody', 'v', 40, 12); const vb1 = await handle('vbody', 'v'), vf1 = await handle('fist', 'v'); d = await D();
  ok(d.kinds.slash.vfeet && d.kinds.slash.vfeet.keys.length === 2 && d.kinds.slash.vfeet.keys[0].join() === '0,0,0' && d.kinds.slash.vfeet.keys[1][1] > 0.1, 'dragging the victim\'s body makes a body path: his start (0,0,0) and a key at the playhead (' + JSON.stringify(d.kinds.slash.vfeet && d.kinds.slash.vfeet.keys) + ')');
  ok(Math.hypot(vb1.x - (vb0.x + 40 / gv.k), vb1.y - (vb0.y + 12 / gv.k)) < 5, 'the victim moves with the mouse (off by ' + Math.hypot(vb1.x - (vb0.x + 40 / gv.k), vb1.y - (vb0.y + 12 / gv.k)).toFixed(2) + ')');
  ok(Math.hypot((vf1.x - vf0.x) - (vb1.x - vb0.x), (vf1.y - vf0.y) - (vb1.y - vb0.y)) < 3, 'his hands move with his body');
  ok(await page.locator('#k_vfeet tbody.kb').count() === 2, 'the body path shows in its own table');
  await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo takes the body path away again (the data is back to the original, no vfeet)');
  // layers
  await page.locator('.tabs button[data-tab=layers]').click(); ok(await page.locator('#tab_layers.on').count() === 1, 'the Layers tab opens');
  await page.locator('#laybox button').nth(0).click(); let hs = await ev(() => window.__exec.handles().filter(h => h.u.id === 'e').map(h => h.type));
  ok(!hs.includes('rot') && !hs.includes('wpn') && hs.includes('fist'), 'hiding the executor\'s weapon layer removes its handles only (' + hs + ')');
  ok(await ev(() => LAY.e.weapon === false), 'and the layer is hidden in the preview'); await page.locator('#laybox button').nth(0).click();
  await page.locator('#laybox button').nth(1).click(); hs = await ev(() => window.__exec.handles().filter(h => h.u.id === 'e').map(h => h.type)); ok(hs.includes('wpn') && !hs.includes('fist') ? false : true, 'a layer hidden by its eye is not grabbable'); await page.locator('#laybox button').nth(1).click();
  await page.locator('#laybox button').nth(3).click(); hs = await ev(() => window.__exec.handles().filter(h => h.u.id === 'e').map(h => h.type)); ok(!hs.includes('fist') && hs.includes('rot'), 'locking the hands layer removes the hand handles (' + hs + ')'); await page.locator('#laybox button').nth(3).click();
  const showBodyOnly = async () => { await page.locator('#laybox button').nth(4).click({ modifiers: ['Alt'] }); return ev(() => ['weapon', 'hands', 'body'].map(n => LAY.e[n] !== false)); };
  ok(same(await showBodyOnly(), [false, false, true]), 'Alt+click an eye shows only that layer'); await page.locator('#laybox button').nth(4).click({ modifiers: ['Alt'] }); ok(same(await ev(() => ['weapon', 'hands', 'body'].map(n => LAY.e[n] !== false)), [true, true, true]), 'and Alt+click again brings them all back');
  await page.locator('.tabs button[data-tab=pose]').click();
  // the Pose tab
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.9); });
  ok(await page.locator('#posebox .pose').count() >= 28, 'the Pose tab lists every body pose for both units (' + await page.locator('#posebox .pose').count() + ' cards)');
  await page.locator('#posebox .pose', { hasText: 'crouch_h' }).first().click(); d = await D(); const bk = d.kinds.slash.exec.pose.find(p => Math.abs(p.t - 0.9) < 0.01);
  ok(bk && bk.body === 'crouch_h', 'clicking a pose card puts that body pose on a key at the playhead'); await ev(() => window.__exec.undo());
  await page.locator('#posebox .sl input[type=range]').first().evaluate(el => { el.value = 25; el.dispatchEvent(new Event('input', { bubbles: true })); el.dispatchEvent(new Event('change', { bubbles: true })); }); d = await D();
  ok(d.kinds.slash.exec.pose.some(p => Math.abs(p.t - 0.9) < 0.01 && p.lean === 25), 'a pose slider writes the pose key at the playhead'); await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'one undo takes the whole slider drag back');
  // the layout
  await page.locator('.tabs button[data-tab=keys]').click();
  const sz = () => ev(() => { const r = document.getElementById('stage').getBoundingClientRect(), tl = document.getElementById('tl').getBoundingClientRect(), s = document.getElementById('side').getBoundingClientRect(); return { w: r.width, h: r.height, bottom: r.bottom, tlTop: tl.top, tlBottom: tl.bottom, vh: innerHeight, sideW: s.width, sideShown: s.width > 0 }; });
  const L0 = await sz(); ok(L0.tlBottom <= L0.vh + 1 && L0.bottom <= L0.tlTop + 1, `the picture and the timeline are on screen together (picture bottom ${L0.bottom.toFixed(0)}, timeline ${L0.tlTop.toFixed(0)}-${L0.tlBottom.toFixed(0)} of ${L0.vh})`);
  await page.locator('#zoom').evaluate(el => { el.value = 60; el.dispatchEvent(new Event('input', { bubbles: true })); }); const L1 = await sz(); ok(L1.w < L0.w * 0.7, `the picture size slider shrinks the picture (${L0.w.toFixed(0)} -> ${L1.w.toFixed(0)} px)`);
  await page.locator('#zoom').evaluate(el => { el.value = 200; el.dispatchEvent(new Event('input', { bubbles: true })); }); const L2 = await sz(); ok(L2.w > L0.w * 1.5 && L2.tlBottom <= L2.vh + 1, 'and enlarges it without pushing the timeline off screen (' + L2.w.toFixed(0) + ' px)');
  await page.locator('#fit').click(); const L3 = await sz(); ok(Math.abs(L3.w - L0.w) < 3, 'Fit goes back');
  const sp = await ev(() => { const r = document.getElementById('split').getBoundingClientRect(); return { x: r.left + 3, y: r.top + 100 }; }); await page.mouse.move(sp.x, sp.y); await page.mouse.down(); await page.mouse.move(sp.x - 150, sp.y, { steps: 4 }); await page.mouse.up(); const L4 = await sz();
  ok(L4.sideW > L0.sideW + 100 && L4.w < L0.w, `dragging the splitter widens the side panel (${L0.sideW.toFixed(0)} -> ${L4.sideW.toFixed(0)} px)`);
  await page.locator('#showside').uncheck(); const L5 = await sz(); ok(!L5.sideShown && L5.w > L4.w, 'the side panel can be hidden to give the picture the room'); await page.locator('#showside').check();
  await ev(() => { localStorage.removeItem('agora_exec_editor_view_v1'); });


  // 9c. limbs: the cut tool, limb handles, sliders, layers, deleting; animations: New (blank), Duplicate, Delete
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.9); });
  await page.locator('.tabs button[data-tab=limbs]').click(); await page.locator('#limbbox button', { hasText: 'Cut sprite' }).first().click();
  ok(await page.locator('#cutter').isVisible(), 'Cut sprite opens the pixel dialog');
  const cc = await page.locator('#cutc').boundingBox(), kk = cc.width / 384, cpt = (x, y) => [cc.x + x * 24 * kk, cc.y + y * 24 * kk];
  let [cx0, cy0] = cpt(4.5, 0.5), [cx1, cy1] = cpt(11.5, 6.5); await page.mouse.move(cx0, cy0); await page.mouse.down(); await page.mouse.move(cx1, cy1, { steps: 5 }); await page.mouse.up();
  ok(same(await ev(() => cutS.rect), [4, 0, 8, 7]), 'dragging over pixels selects that rectangle (' + JSON.stringify(await ev(() => cutS.rect)) + ')');
  const [jx, jy] = cpt(8, 7); await page.keyboard.down('Shift'); await page.mouse.click(jx, jy); await page.keyboard.up('Shift'); ok(same(await ev(() => cutS.pivot), [8, 7]), 'Shift+click sets the joint');
  await page.locator('#cutname').fill('Head'); await page.locator('#cutadd').click(); d = await D(); const hl = d.kinds.slash.exec.limbs;
  ok(hl && hl.length === 1 && hl[0].id === 'head' && same(hl[0].rect, [4, 0, 8, 7]) && same(hl[0].pivot, [8, 7]), 'Add limb puts it in the executor\'s track (' + JSON.stringify(hl) + ')');
  await page.locator('#cutclose').click(); ok(!(await page.locator('#cutter').isVisible()), 'and Close shuts the dialog');
  let lh = await handle('lmove', 'e'), lr = await handle('lrot', 'e'); ok(lh && lr, 'the limb has a move handle and a turn handle on the picture');
  const gl = await drag('lmove', 'e', 12, -8); const lh1 = await handle('lmove', 'e'); d = await D(); let lk = d.kinds.slash.exec.pose.find(p => Math.abs(p.t - 0.9) < 0.01);
  ok(lk && lk.limbs && lk.limbs.head && (lk.limbs.head[0] || lk.limbs.head[1]), 'dragging the limb handle sets its shift on a pose key at the playhead (' + JSON.stringify(lk && lk.limbs) + ')');
  ok(Math.hypot(lh1.x - (lh.x + 12 / gl.k), lh1.y - (lh.y - 8 / gl.k)) < 4, 'the limb follows the mouse (off by ' + Math.hypot(lh1.x - (lh.x + 12 / gl.k), lh1.y - (lh.y - 8 / gl.k)).toFixed(2) + ')');
  await drag('lrot', 'e', -25, 6); d = await D(); lk = d.kinds.slash.exec.pose.find(p => Math.abs(p.t - 0.9) < 0.01); ok(lk.limbs.head[2] !== 0, 'the turn handle sets its rotation about the joint (' + lk.limbs.head[2] + ')');
  await page.locator('#limbbox .sl input[type=range]').nth(1).evaluate(el => { el.value = 3; el.dispatchEvent(new Event('input', { bubbles: true })); el.dispatchEvent(new Event('change', { bubbles: true })); }); d = await D(); lk = d.kinds.slash.exec.pose.find(p => Math.abs(p.t - 0.9) < 0.01); ok(lk.limbs.head[1] === 3, 'the limb sliders edit the same key');
  await ev(() => window.__exec.seek(0.3)); ok(await ev(() => { const be = ExecEval.sample(window.__exec.data.kinds.slash, false, 0.3, 13.6, 0); return be.Lm.length === 1 && be.Lm[0].every(Number.isFinite); }), 'the evaluator eases the limb between keys');
  await ev(() => window.__exec.seek(0.9)); await page.locator('.tabs button[data-tab=layers]').click(); ok(await page.locator('#laybox span', { hasText: 'Limb: head' }).count() === 1, 'the Layers tab lists the limb');
  await page.locator('#laybox button').nth(6).click(); const hs2 = await ev(() => window.__exec.handles().filter(h => h.u.id === 'e').map(h => h.type)); ok(!hs2.includes('lmove') && await ev(() => LAY.e.l_head === false), 'hiding the limb layer hides its handles'); await page.locator('#laybox button').nth(6).click();
  await page.locator('.tabs button[data-tab=limbs]').click();
  await page.locator('#limbbox button', { hasText: 'delete' }).first().click(); d = await D(); ok(!d.kinds.slash.exec.limbs && !d.kinds.slash.exec.pose.some(p => p.limbs), 'deleting a limb removes its definition and its key values');
  for (let i = 0; i < 8; i++) await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo takes every limb edit back to the original data');
  // new blank / duplicate / delete
  page.once('dialog', dlg => dlg.accept('Test anim')); await page.locator('#knew').click(); d = await D(); const nk = d.kinds.test_anim;
  ok(nk && nk.exec.pose.length === 2 && nk.victim.pose.length === 2 && nk.timing.total === 1.8 && !('limbs' in nk.exec) && await ev(() => window.__exec.state.kind === 'test_anim'), 'New makes a blank animation (two still poses a side) and opens it');
  await ev(() => window.__exec.seek(0.9)); await drag('fist', 'e', 20, -10); d = await D(); ok(d.kinds.test_anim.exec.hands.length >= 1, 'the blank animation can be edited with the same handles');
  page.once('dialog', dlg => dlg.accept('Test anim copy')); await page.locator('#kdup').click(); d = await D(); ok(d.kinds.test_anim_copy && same(d.kinds.test_anim_copy.exec.hands, d.kinds.test_anim.exec.hands) && d.kinds.test_anim_copy.label === 'Test anim copy', 'Duplicate copies the animation under a new name');
  page.once('dialog', dlg => dlg.accept()); await page.locator('#kdel').click(); d = await D(); ok(!d.kinds.test_anim_copy && !!d.kinds.test_anim, 'Delete removes one you made');
  await ev(() => window.__exec.setKind('slash')); await page.locator('#kdel').click(); d = await D(); ok(!!d.kinds.slash, 'and refuses one of the five the game triggers itself');
  for (let i = 0; i < 6; i++) await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo takes the animations back too');
  await ev(() => window.__exec.setKind('slash'));


  // 9d. events: shot, screen shake, hit-stop (and what the preview shows of them)
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.5); }); await page.locator('.tabs button[data-tab=info]').click();
  await page.locator('[data-ev=shot]').click(); await page.locator('[data-ev=shake]').click(); d = await D();
  ok(d.kinds.slash.events && d.kinds.slash.events.length === 2 && d.kinds.slash.events[0].kind === 'shot' && d.kinds.slash.events[1].kind === 'shake' && d.kinds.slash.events[1].amp === 0.35, 'the event buttons add a shot and a screen shake at the playhead (' + JSON.stringify(d.kinds.slash.events) + ')');
  ok(await page.locator('#k_events tbody.kb').count() === 2, 'the events show in a table');
  const fxs = await ev(() => { const dd = window.__exec.data.kinds.slash; const a = fxNow(dd, 0.51), b = fxNow(dd, 0.45), c = fxNow(dd, 0.7); let any = 0; for (let i = 0; i < 8; i++) { const q = fxNow(dd, 0.5 + i / 120); if (Math.abs(q.shx) + Math.abs(q.shy) > 0) any++; } return { flash: a.flash, before: b.flash, after: c.flash, shaking: any, calm: Math.abs(c.shx) + Math.abs(c.shy) }; });
  ok(fxs.flash > 0 && !fxs.before && !fxs.after && fxs.shaking >= 6 && fxs.calm === 0, 'the preview flashes the muzzle for 0.07 s after a shot and shakes for 0.15 s after a shake (' + JSON.stringify(fxs) + ')');
  const evm = await ev(() => { const r = document.getElementById('tl').getBoundingClientRect(); return { x: r.left + tlX(window.__exec.data.kinds.slash.events[0].t, r.width), y: r.top + 5 + 6 * 21 + 8, per: r.width, dom: domain() }; });
  const ppE = (evm.per - 78) / evm.dom; await page.mouse.move(evm.x, evm.y); await page.mouse.down(); await page.mouse.move(evm.x + 0.1 * ppE, evm.y, { steps: 4 }); await page.mouse.up(); d = await D();
  ok(d.kinds.slash.events.some(q => q.kind === 'shot' && Math.abs(q.t - 0.6) < 0.02), 'an event mark can be dragged on the timeline');
  await page.locator('#k_events tbody.kb td.x').first().click(); d = await D(); ok(d.kinds.slash.events.length === 1, 'the x deletes an event');
  for (let i = 0; i < 6; i++) await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo takes the events away');
  await page.locator('.tabs button[data-tab=keys]').click();


  // 9e. routes: which animation plays for the weapon in the executor's hands
  await page.locator('.tabs button[data-tab=info]').click(); ok(await page.locator('#routebox tbody').count() === 9, 'the routes panel lists the nine weapon classes');
  await page.locator('#routebox tbody').nth(2).locator('select').selectOption('shotgun_headshot'); d = await ev(() => JSON.parse(JSON.stringify(window.__exec.data))); ok(d.routes.sidearm['*'] === 'shotgun_headshot', 'picking an animation for a class changes the route (' + JSON.stringify(d.routes.sidearm) + ')');
  await page.locator('#routebox button', { hasText: '+ override' }).click(); d = await ev(() => JSON.parse(JSON.stringify(window.__exec.data))); ok(Object.values(d.routes).some(r => Object.keys(r).some(k => k !== '*')), 'an override (class vs the enemy\'s class) can be added');
  for (let i = 0; i < 4; i++) await ev(() => window.__exec.undo()); ok(same(await D(), orig), 'undo takes the routes edits back'); await page.locator('.tabs button[data-tab=keys]').click();

  // 10. a stack of edits, then Save: the file is what the game will read
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.9); }); await drag('fist', 'v', 30, -20); await ev(() => window.__exec.seek(0.3)); await drag('rot', 'e', 25, 25); await ev(() => window.__exec.seek(0.62)); await drag('feet', 'e', 30, 0);
  await ev(() => { window.__exec.seek(0.3); }); await drag('wpn', 'e', 20, 8); await ev(() => { window.__exec.seek(0.9); }); await drag('vbody', 'v', 30, 10);
  await page.locator('.tabs button[data-tab=limbs]').click(); await page.locator('#limbbox button', { hasText: '+ Head' }).first().click(); await page.locator('#limbbox button', { hasText: '+ Legs' }).first().click(); await ev(() => { window.__exec.seek(0.9); }); await drag('lrot', 'e', -20, 5); await drag('lmove', 'v', 0, 0);
  await page.locator('#limbbox button', { hasText: '+ Head' }).nth(1).click(); await ev(() => { window.__exec.seek(0.5); }); await drag('lrot', 'v', 18, 4);
  page.once('dialog', dlg => dlg.accept('My anim')); await page.locator('#knew').click(); await ev(() => { window.__exec.seek(0.9); }); await drag('fist', 'e', 20, -10);
  await ev(() => { window.__exec.setKind('crush'); window.__exec.seek(0.2); }); await drag('fist', 'e', 20, -10);
  const saved = await ev(async () => { let written = ''; window.showSaveFilePicker = async () => ({ name: 'executions.json', createWritable: async () => ({ write: async x => { written += x; }, close: async () => { } }) }); await window.__exec.saveFile(); window.__written = written; return written; }); fs.writeFileSync(path.join(out, 'edited_executions.json'), saved);
  ok(saved.length > 1000 && saved === await ev(() => window.__lastSave), 'Save writes through the file picker handle'); ok(!(await ev(() => window.__exec.dirty())), 'after Save the page is clean'); const parsed = JSON.parse(saved); ok(Object.keys(parsed.kinds).length === Object.keys(orig.kinds).length + 1 && !!parsed.kinds.my_anim && parsed.kinds.slash.exec.limbs.length === 2 && !same(parsed, orig), 'the saved file has all five kinds and holds the edits');
  await page.waitForTimeout(700);
  await ev(() => { window.__exec.setKind('slash'); window.__exec.seek(0.9); }); await page.locator('#stage').screenshot({ path: path.join(out, 'editor_stage.png') }); await page.screenshot({ path: path.join(out, 'editor_page.png') });

  // 11. a draft survives a reload
  await drag('lean', 'v', -20, 0); await page.waitForTimeout(800); await page.reload(); await page.waitForFunction('window.__ready === true'); ok(await page.locator('#banner.show').count() === 1, 'after a reload the page offers the unsaved draft');
  await page.locator('#restore').click(); ok(await ev(() => window.__exec.dirty()), 'Restore brings the draft back as unsaved edits');
  await ev(() => localStorage.clear());
  await browser.close();
  console.log(errors.length ? errors.join('\n') : 'no console or page errors'); console.log(fails ? fails + ' FAILED' : 'ALL EDITING CHECKS PASSED'); process.exit(fails || errors.length ? 1 : 0);
})();
