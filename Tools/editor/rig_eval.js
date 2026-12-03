// The rig evaluator (2026-12-03): the same maths as ArtSource/pallid_elder/rig.py (and, later, the game's C#): a part turns about its pivot (picture px, degrees clockwise on screen) and shifts by (dx, dy);
// a child inherits its parent's whole transform: M(part) = M(parent) . Translate(dx, dy) . Rotate(rot, pivot). A clip is keys {t, p: {part: [rot, dx, dy]}}, linear between keys, looping or clamped.
(function (root, factory) { if (typeof module === 'object' && module.exports) module.exports = factory(); else root.RigEval = factory(); })(this, function () {
  const mul = (a, b) => [a[0] * b[0] + a[1] * b[3], a[0] * b[1] + a[1] * b[4], a[0] * b[2] + a[1] * b[5] + a[2], a[3] * b[0] + a[4] * b[3], a[3] * b[1] + a[4] * b[4], a[3] * b[2] + a[4] * b[5] + a[5]];   // 2x3 affine, row-major [a b tx; c d ty]
  const rot = (deg, c) => { const r = deg * Math.PI / 180, ca = Math.cos(r), sa = Math.sin(r); return [ca, -sa, c[0] - ca * c[0] + sa * c[1], sa, ca, c[1] - sa * c[0] - ca * c[1]]; };
  const trans = (dx, dy) => [1, 0, dx, 0, 1, dy];
  function fk(rig, params) {
    const M = {}; const get = n => { if (M[n]) return M[n]; const info = rig.parts[n], pr = params[n] || [0, 0, 0], m = mul(trans(pr[1], pr[2]), rot(pr[0], info.pivot)); return M[n] = info.parent ? mul(get(info.parent), m) : m; };
    for (const n of rig.order) get(n); return M;
  }
  const apply = (m, p) => [m[0] * p[0] + m[1] * p[1] + m[2], m[3] * p[0] + m[4] * p[1] + m[5]];
  function sample(clip, t) {
    const k = clip.keys, d = clip.duration; if (clip.loop) t = ((t % d) + d) % d; else t = Math.max(0, Math.min(d, t));
    let i = 0; while (i < k.length - 2 && t >= k[i + 1].t) i++; const a = k[i], b = k[Math.min(i + 1, k.length - 1)], u = b.t > a.t ? Math.max(0, Math.min(1, (t - a.t) / (b.t - a.t))) : 0, out = {};
    for (const n of new Set([...Object.keys(a.p), ...Object.keys(b.p)])) { const x = a.p[n] || [0, 0, 0], y = b.p[n] || [0, 0, 0]; out[n] = [x[0] + (y[0] - x[0]) * u, x[1] + (y[1] - x[1]) * u, x[2] + (y[2] - x[2]) * u]; }
    return out;
  }
  return { mul, rot, trans, fk, apply, sample };
});
