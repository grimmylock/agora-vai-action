// Golden test: rig_eval.js against rig.py (the same rig, 40 poses of the walk): every part's transform must agree to 1e-6. Usage: node Tools/editor/test_rig_eval.js golden.json
// golden.json from: python3 ArtSource/pallid_elder/dump_golden.py golden.json
const fs = require('fs'), E = require('./rig_eval.js'); const g = JSON.parse(fs.readFileSync(process.argv[2], 'utf8')), rig = JSON.parse(fs.readFileSync(g.rig, 'utf8'));
let worst = 0, n = 0;
for (const c of g.cases) { const M = E.fk(rig, c.params); for (const [name, m] of Object.entries(c.matrices)) { for (let i = 0; i < 6; i++) worst = Math.max(worst, Math.abs(M[name][i] - m[i])); n++; } }
console.log(`matrices compared: ${n}; worst difference: ${worst.toExponential(2)}`); if (worst > 1e-6) { console.log('RIG EVAL MISMATCH'); process.exit(1); } console.log('RIG EVAL MATCHES');
