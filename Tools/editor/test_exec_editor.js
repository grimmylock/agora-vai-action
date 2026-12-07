// Smoke test of exec_editor.html in headless Chromium (Playwright): it loads without errors, every execution scrubs, the playback advances, and screenshots are written for a look.
// Usage: node Tools/editor/test_exec_editor.js [out_dir]   (the page must be built first: python3 Tools/editor/build_exec_editor.py)
const path = require('path'), fs = require('fs'); const { chromium } = require('playwright');
const out = process.argv[2] || '/tmp'; const url = 'file://' + path.resolve(__dirname, 'exec_editor.html');
(async () => {
  const browser = await chromium.launch(); const page = await browser.newPage({ viewport: { width: 1400, height: 1000 }, deviceScaleFactor: 1 });
  const errors = []; page.on('pageerror', e => errors.push('pageerror: ' + e.message)); page.on('console', m => { if (m.type() === 'error') errors.push('console: ' + m.text()); });
  await page.goto(url); await page.waitForFunction('window.__ready === true', null, { timeout: 15000 });
  const kinds = await page.evaluate(() => Object.keys(DATA.kinds)); let ok = kinds.length === 5;
  for (const k of kinds) {
    await page.evaluate(k => window.__exec.setKind(k), k); const total = await page.evaluate(k => DATA.kinds[k].timing.total, k);
    for (let t = 0; t <= total + 0.5; t += 0.05) await page.evaluate(t => window.__exec.setT(t), t);   // every step renders without throwing
    for (const [label, t] of [['a', 0.3], ['b', 'cut'], ['c', 'death']]) {
      const tt = t === 'cut' ? await page.evaluate(k => DATA.kinds[k].timing.cut + 0.05, k) : t === 'death' ? await page.evaluate(k => DATA.kinds[k].timing.death + 0.3, k) : t;
      await page.evaluate(t => window.__exec.setT(t), tt); await page.locator('#stage').screenshot({ path: path.join(out, `viewer_${k}_${label}.png`) });
    }
  }
  // playback advances
  await page.evaluate(() => { window.__exec.setKind('slash'); window.__exec.setT(0); document.getElementById('play').click(); }); await page.waitForTimeout(700);
  const t1 = await page.evaluate(() => window.__exec.state.t); await page.evaluate(() => document.getElementById('play').click());
  if (!(t1 > 0.15)) { ok = false; errors.push('playback did not advance (t=' + t1 + ')'); }
  await page.evaluate(() => window.__exec.setT(0.9)); await page.screenshot({ path: path.join(out, 'viewer_page.png') });
  await browser.close();
  console.log(errors.length ? errors.join('\n') : 'no console or page errors'); console.log('playback after 0.7 s real at 1/2 speed: t = ' + t1.toFixed(2)); process.exit(ok && !errors.length ? 0 : 1);
})();
