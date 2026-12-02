// 2026-12-02: the execution poses in JavaScript - a port of ExecData.cs (DataSample, DataMove, EvalHands) and of the part of HeldPoseMath.MeleeFrame that turns a scripted pose into where the weapon and
// the two hands are. Used by exec_editor.html and checked against the game's own frames by test_exec_eval.js (harness command `execframes`). Keep it in step with those two files.
(function (root, factory) { if (typeof module === 'object' && module.exports) module.exports = factory(); else root.ExecEval = factory(); })(typeof self !== 'undefined' ? self : this, function () {
  const DEG = Math.PI / 180, RAD = 180 / Math.PI;
  const sm = x => { x = Math.min(1, Math.max(0, x)); return x * x * (3 - 2 * x); };
  const lerp = (a, b, u) => a + (b - a) * u;
  const roundEven = x => { const f = Math.floor(x), d = x - f; if (d < 0.5) return f; if (d > 0.5) return f + 1; return f % 2 === 0 ? f : f + 1; };   // Mathf.Round: halves go to the even number
  const deltaAngle = (a, b) => { let d = ((b - a) % 360 + 360) % 360; return d > 180 ? d - 360 : d; };

  function shk(s, t) {
    const to = s.to === undefined ? 99 : s.to;
    if (t < s.from || t >= to) return 0;
    let env = 1; if (s.in > 0) env *= sm((t - s.from) / s.in); if (s.out > 0) env *= sm((to - t) / s.out);
    return s.shape === 'bump' ? s.amp * Math.sin((t - s.from) / (to - s.from) * Math.PI) * env : s.amp * env * Math.sin(t * s.freq + (s.phase || 0));
  }
  const shakeSum = (list, ch, t) => { let v = 0; for (const s of (list || [])) if (s.ch === ch) v += shk(s, t); return v; };

  // what a hand key's numbers are added to: nothing (the unit's own cell), the other unit's cell, or the other unit's hands (mirrored)
  function anchorBase(anchor, relX, relY, other) {
    if (anchor === 'cell') return [relX, relY, relX, relY];
    if (anchor === 'hand' && other) return [relX + (16 - other.Fx), relY + other.Fy, relX + (16 - other.Sx), relY + other.Sy];
    return [0, 0, 0, 0];
  }
  function evalHands(tr, t, relX, relY, other) {
    const hk = tr.hands || []; const r = { K: 0, Fx: 0, Fy: 0, Sx: 0, Sy: 0, Sup: false };
    if (!hk.length || t < hk[0].t) return r;
    let i = 0; while (i < hk.length - 1 && t >= hk[i + 1].t) i++;
    const a = hk[i], b = i + 1 < hk.length ? hk[i + 1] : a;
    const resolve = (k, ctrl) => {
      const f = ctrl ? k.c : k.f, s = ctrl ? k.cs : k.s, bs = anchorBase(k.anchor, relX, relY, other);
      return [bs[0] + f[0], bs[1] + f[1], bs[2] + s[0], bs[3] + s[1]];
    };
    const u = b.t > a.t ? sm((t - a.t) / (b.t - a.t)) : 0;
    const pa = resolve(a, false), pb = resolve(b, false); let p;
    if (b.c && b.t > a.t) { const pc = resolve(b, true), v = 1 - u; p = [0, 1, 2, 3].map(j => v * v * pa[j] + 2 * v * u * pc[j] + u * u * pb[j]); }
    else p = [0, 1, 2, 3].map(j => lerp(pa[j], pb[j], u));
    r.K = lerp(a.k === undefined ? 1 : a.k, b.k === undefined ? 1 : b.k, u); r.Sup = !!(a.sup || b.sup);
    r.Fx = p[0] + shakeSum(tr.shake, 'fx', t); r.Fy = p[1] + shakeSum(tr.shake, 'fy', t); r.Sx = p[2] + shakeSum(tr.shake, 'sx', t); r.Sy = p[3] + shakeSum(tr.shake, 'sy', t);
    return r;
  }

  // the pose a unit is in `t` seconds into the execution (ExecData.DataSample)
  function sample(def, victim, t, relX, relY) {
    relX = relX === undefined ? 13.6 : relX; relY = relY || 0;
    const tr = victim ? def.victim : def.exec, k = tr.pose; t = Math.max(0, t);
    let i = 0; while (i < k.length - 1 && t >= k[i + 1].t) i++;
    const a = k[i], n = i + 1 < k.length ? k[i + 1] : a, u = n.t > a.t ? sm((t - a.t) / (n.t - a.t)) : 0;
    const b = { Off: lerp(a.off, n.off, u) + shakeSum(tr.shake, 'off', t), Hx: lerp(a.hx, n.hx, u) + shakeSum(tr.shake, 'hx', t), Hy: lerp(a.hy, n.hy, u) + shakeSum(tr.shake, 'hy', t), Lean: lerp(a.lean, n.lean, u) + shakeSum(tr.shake, 'lean', t),
      Wx: lerp(a.wx || 0, n.wx || 0, u) + shakeSum(tr.shake, 'wx', t), Wy: lerp(a.wy || 0, n.wy || 0, u) + shakeSum(tr.shake, 'wy', t),
      Body: a.body, HideWeapon: !!a.hide, AbsK: 0, FistX: 0, FistY: 0, SupX: 0, SupY: 0, Sup: false };
    const ls = tr.limbs || []; b.Limbs = ls;   // parts cut out of the body sprite: each limb's [dx, dy, rot] eased between the keys (a key that does not mention a limb counts 0)
    b.Lm = ls.map(l => { const g = q => (q.limbs && q.limbs[l.id]) || [0, 0, 0], A = g(a), N = g(n); return [0, 1, 2].map(j => lerp(A[j], N[j], u)); });
    let h;
    if (victim) h = evalHands(tr, t, relX, relY, null);
    else h = evalHands(tr, t, relX, relY, evalHands(def.victim, t, relX, relY, null));
    if (h.K > 0 || h.Sup) { b.AbsK = h.K; b.FistX = h.Fx; b.FistY = h.Fy; b.SupX = h.Sx; b.SupY = h.Sy; b.Sup = h.Sup; }
    return b;
  }

  function move(def, t) {
    const k = def.feet.keys; if (!k.length) return [0, 0]; t = Math.max(0, t);
    let i = 0; while (i < k.length - 1 && t >= k[i + 1][0]) i++;
    const a = k[i], n = i + 1 < k.length ? k[i + 1] : a, u = n[0] > a[0] ? sm((t - a[0]) / (n[0] - a[0])) : 0;
    return [lerp(a[1], n[1], u) + shakeSum(def.feet.shake, 'along', t), lerp(a[2], n[2], u) + shakeSum(def.feet.shake, 'side', t)];
  }

  // the victim's own body path (tiles from where he stood: along = away from the executor, side = to the right of that line); none unless the data has `vfeet`
  function moveV(def, t) {
    const vf = def.vfeet; if (!vf || !vf.keys.length) return [0, 0]; const k = vf.keys; t = Math.max(0, t);
    let i = 0; while (i < k.length - 1 && t >= k[i + 1][0]) i++;
    const a = k[i], n = i + 1 < k.length ? k[i + 1] : a, u = n[0] > a[0] ? sm((t - a[0]) / (n[0] - a[0])) : 0;
    return [lerp(a[1], n[1], u) + shakeSum(vf.shake, 'along', t), lerp(a[2], n[2], u) + shakeSum(vf.shake, 'side', t)];
  }

  const SIDED = new Set(['lunge', 'lunge_h', 'stagger', 'stagger_h', 'lean', 'lean_h', 'sit', 'sit_h']);
  const bodyKey = (key, left) => key == null ? null : SIDED.has(key) ? key + (left ? '_l' : '_r') : key;
  // HeldPoseMath.Stances: where the weapon rests per style (the arm arc is measured from it)
  const STANCES = { knife: [45, 1, -1, 0], chop: [-5, 0, -2, 0], heavy: [-35, -1, -1, 0] };

  // HeldPoseMath.MeleeFrame for a scripted pose (no swing, no throw): where the weapon, the fist and the other hand are, in the 16 x 16 cell
  function heldFrame(beat, left, style) {
    style = style || 'chop'; const side = left ? -1 : 1, stance = STANCES[style];
    let off = beat.Off, hx = beat.Hx, hy = beat.Hy; const lean = beat.Lean;
    const a = (65 - off) * DEG, a0 = (65 - stance[0]) * DEG;
    hx += 3 * (Math.cos(a) - Math.cos(a0)); hy -= 3 * (Math.sin(a) - Math.sin(a0));
    const turn = deltaAngle(stance[0], off);
    const ChestX = 8, ChestY = 9.5, WaistTopRow = 10, RestTilt = 25;
    const right = ChestX + 3;
    const gx = (left ? 13 - right : right) + side * roundEven(hx);
    const gy = Math.min(roundEven(ChestY + 0.5 + hy), WaistTopRow + 2);
    const cx = left ? 1 : 2, deg = 90 - side * (RestTilt + off);
    let sx, sy;
    if (style === 'heavy') { const r = deg * DEG; sx = gx + cx + 4 * Math.cos(r); sy = gy + 1.5 - 4 * Math.sin(r); }
    else { const fx = ChestX + 3 - 0.3 * hx; sx = (left ? 13 - fx : fx) + cx; sy = ChestY - 1.5 - (style === 'knife' ? 0 : 1) + 0.5 * hy; }
    const f = { GunX: gx + cx, GunY: gy + 1.5, GunDeg: deg, GripX: gx + cx, GripY: gy + 1.5, SupX: roundEven(sx), SupY: roundEven(sy - 0.5) + 0.5, HandDeg: -side * turn * 0.6, Lean: side * lean, Left: left,
      Body: bodyKey(beat.Body, left), Sup: true, Hide: !!beat.HideWeapon, Length: 1 };
    if (beat.AbsK > 0) {
      const k = Math.min(1, beat.AbsK), fx2 = left ? 16 - beat.FistX : beat.FistX;
      f.GunX = f.GripX = lerp(f.GripX, fx2, k); f.GunY = f.GripY = lerp(f.GripY, beat.FistY, k);
      if (beat.Sup) { const sx2 = left ? 16 - beat.SupX : beat.SupX; f.SupX = lerp(f.SupX, sx2, k); f.SupY = lerp(f.SupY, beat.SupY, k); f.Sup = true; }
    }
    if (beat.Wx || beat.Wy) { f.GunX += left ? -beat.Wx : beat.Wx; f.GunY += beat.Wy; }   // the weapon moved off the fist (the grip and the hands stay)
    return f;
  }

  const timing = def => def.timing;
  const gushing = (def, t) => def.gushLen > 0 && t >= def.timing.cut && t < def.timing.cut + def.gushLen;
  const weaponWithExecutor = (def, t) => !!def.weaponMoves && t >= def.timing.cut;

  return { evalHands, anchorBase, shakeSum, sample, move, moveV, heldFrame, bodyKey, timing, gushing, weaponWithExecutor, sm, lerp, STANCES, roundEven };
});
