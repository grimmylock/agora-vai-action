// Golden test: exec_eval.js against the game's own frames. Usage: node Tools/editor/test_exec_eval.js executions.json execframes.json
// (execframes.json: `dotnet /tmp/test.dll execframes execframes.json` - HeldPoseMath.Frame of every kind at 60 fps, the data loaded from Assets/Resources/Data/executions.json)
const fs = require('fs'), E = require('./exec_eval.js');
const data = JSON.parse(fs.readFileSync(process.argv[2], 'utf8')), dump = JSON.parse(fs.readFileSync(process.argv[3], 'utf8'));
const names = ['GunX', 'GunY', 'GunDeg', 'GripX', 'GripY', 'SupX', 'SupY', 'HandDeg', 'Lean', 'Left', 'Body', 'Sup', 'Hide', 'Length'];
let worst = {}, bad = 0, n = 0, bodyMis = 0, flagMis = 0;
for (const kind of Object.keys(dump)) {
  if (kind === 'armor' || kind === 'gunadapt') continue; const dk = dump[kind], def = data.kinds[kind];
  dk.frames.forEach((fr, idx) => {
    const t = idx / 60, [mA, mS] = E.move(def, t), [vA, vS] = E.moveV(def, t);       // (the dump rounds t to 3 decimals: use the exact frame time)
    if (Math.abs(mA - fr.mv[0]) > 0.002 || Math.abs(mS - fr.mv[1]) > 0.002) { bad++; }
    if (Math.abs(vA - fr.vmv[0]) > 0.002 || Math.abs(vS - fr.vmv[1]) > 0.002) { bad++; }
    const relX = 13.6 - mA * 16 + vA * 16, relY = (vS - mS) * 16;
    for (const [role, arr, style] of [['e', fr.e, dk.styleE], ['v', fr.v, dk.styleV]]) {
      const victim = role === 'v', b = E.sample(def, victim, t, relX, relY), left = victim, f = E.heldFrame(b, left, style); n++;
      for (let i = 0; i < 9; i++) {
        let d = Math.abs(f[names[i]] - arr[i]); if (names[i] === 'GunDeg') d = Math.abs(((f.GunDeg - arr[i]) % 360 + 540) % 360 - 180);
        if (names[i] === 'Sup' || names[i] === 'Left') continue;
        const key = kind + '/' + role + '/' + names[i]; worst[key] = Math.max(worst[key] || 0, d); if (d > 0.01) bad++;
      }
      { const lj = (b.Lm || []).flat(), lc = arr[14] || []; if (lj.length !== lc.length || lj.some((v, i) => Math.abs(v - lc[i]) > 0.01)) { bad++; worst[kind + '/' + role + '/limbs'] = 9; } }
      if ((f.Body === null ? 'None' : f.Body) !== arr[10] && !(f.Body === null && (arr[10] === 'None' || arr[10] === ''))) bodyMis++;
      if ((f.Hide ? 1 : 0) !== arr[12] || (f.Sup ? 1 : 0) !== arr[11] || Math.abs(f.Length - arr[13]) > 0.01) flagMis++;
    }
    if (E.gushing(def, t) !== (fr.gush === 1) || E.weaponWithExecutor(def, t) !== (fr.wex === 1)) flagMis++;
  });
}
let gunBad = 0, gunN = 0;
for (const c of (dump.gunadapt || [])) { const def = data.kinds[c.kind], refG = dump.gunadapt.find(q => q.key === def.gunRef.key); gunN++;
  const ref = { g: refG ? refG.g : null, boost: 1.17 }, gun = { g: c.g, boost: 1.17 }, d = E.gunSupportDelta(def, gun, ref, c.deg, !!c.left), r0 = E.reachDelta(def, 0.4, gun, ref), r1 = E.reachDelta(def, 1, gun, ref);
  if (Math.abs(d[0] - c.sup[0]) > 0.01 || Math.abs(d[1] - c.sup[1]) > 0.01 || Math.abs(r0 - c.reach[0]) > 0.001 || Math.abs(r1 - c.reach[1]) > 0.001) gunBad++; }
console.log(`gun adaptation cases compared: ${gunN}; off: ${gunBad}`); if (gunBad) process.exitCode = 1;
const top = Object.entries(worst).sort((a, b) => b[1] - a[1]).slice(0, 3).map(([k, v]) => k + ' ' + v.toFixed(4)).join(', ');
console.log(`frames compared: ${n}; values off by more than 0.01: ${bad}; body keys off: ${bodyMis}; flags off: ${flagMis}; worst: ${top}`);
process.exit(bad === 0 && bodyMis === 0 && flagMis === 0 ? 0 : 1);
