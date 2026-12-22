// 2026-12-02 (Yan: a mini editor for the animations - step 1): the executions as DATA. Assets/Resources/Data/executions.json holds, for every kind, both units' pose keyframes, their floating-hand keyframes
// (with anchors), shakes, the executor's feet path and the timings; ExecPose reads it when it is loaded (Resources, or LoadData in the harness) and falls back to its built-in tracks (the "legacy" ones, which the
// harness uses as the oracle: the JSON the exporter writes from them must give the same poses, see ExecutionChecks). The same JSON is read by Tools/editor/exec_editor.html (exec_eval.js is a port of DataSample).
// Anchors of a hand key (positions in the character cell, 16 x 16, y down, the unit facing RIGHT; a left-facing unit is mirrored by HeldPoseMath.MeleeFrame):
//   "own"  - (x, y) in the unit's own cell.
//   "cell" - (x, y) in the OTHER unit's cell as the executor sees it (x grows toward and past the victim): own = (relX + x, relY + y). Only meaningful for the executor.
//   "hand" - an OFFSET from the other unit's fist (for the fist) / support hand (for the support) in the executor's cell. Only for the executor, the victim's hands must be "own".
// A track may carry limbs [{id, rect:[x,y,w,h], pivot:[px,py], back}] (parts cut out of the body sprite, see UnitParts) and a pose key limbs {id:[dx,dy,rot]} (that limb's shift in px and turn in degrees about its pivot); a pose key may carry wx / wy (the weapon's shift from the fist, px, in the unit's facing frame). A kind may carry vfeet {keys:[[t, along, side]...], shake} (the victim's body path in tiles, see ExecPose.VictimMove).
// A hand key's k is how much of the pose's own fist/support the absolute position replaces (0 = none, 1 = all); between keys everything eases with a smoothstep, and a key's c/cs (optional) bend the way into
// that key through a control point (a quadratic Bezier): the arc of an overhead blow.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace GameCore
{
    public static partial class ExecPose
    {
        public class PKey { public float T, Off, Hx, Hy, Lean, Wx, Wy; public float[] Lm; public string Body; public bool Hide; }
        /// <summary>A part cut out of the body sprite: a rectangle of the 16 x 16 cell (x, y from the top left, as drawn; the same region is cut from whichever body sprite is showing) and the joint it turns about (cell px).</summary>
        public class Limb { public string Id; public int X, Y, W, H; public float Px, Py; public bool Back; }
        public class LimbSet { public Limb[] L = new Limb[0]; public string Key = ""; }
        public class HKey { public float T, K; public string Anchor = "own"; public float Fx, Fy, Sx, Sy; public bool Sup, HasC; public float Cx, Cy, Csx, Csy; }
        /// <summary>A moment of the animation that does something in the world (Execution.FireEvents): "shot" (the executor's real gun fires at the victim's head: muzzle flash, sound, casing, recoil, tracer, blood), "shake" (the camera shakes, amp in tiles), "hitstop" (the game freezes for amp seconds).</summary>
        public class Ev { public float T, Amp; public string Kind, Part; }
        public class Shake { public string Ch, Shape = "sin"; public float From, To, Amp, Freq, Phase, In, Out; }
        public class ETrack { public LimbSet Limbs; public PKey[] Pose = new PKey[0]; public HKey[] Hands = new HKey[0]; public Shake[] Shakes = new Shake[0]; }
        public class Def
        {
            public string Label; public (float Cut, float Death, float Total) Timing; public float Contact = -1f, GushLen; public bool Embeds, WeaponMoves, PassThrough, VictimKeepsFacing, HeadOff, VictimGun; public string GunRefCat, GunRefKey, VGunRefCat, VGunRefKey; public float ReachFrom;
            public Ev[] Events = new Ev[0]; public float[][] Feet = new float[0][]; public Shake[] FeetShakes = new Shake[0]; public float[][] VFeet = new float[0][]; public Shake[] VFeetShakes = new Shake[0]; public ETrack Exec = new ETrack(), Victim = new ETrack();
        }

        /// <summary>Set false to read the built-in tracks even when the data is loaded (the tests compare the two).</summary>
        public static bool UseData = true;
        static Dictionary<string, Def> _defs; static bool _triedLoad;
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetData() { _defs = null; _triedLoad = false; }   // 2026-12-10 (review E3): a new Play run re-reads executions.json (edits from the exec editor show without a domain reload)
        static bool Has(string kind)
        {
            if (!UseData || kind == null) return false;
            if (!_triedLoad) { _triedLoad = true; var ta = Resources.Load<TextAsset>("Data/executions"); if (ta != null) { try { LoadData(ta.text); } catch (System.Exception e) { Debug.LogWarning("executions.json: " + e.Message); } } }
            return _defs != null && _defs.ContainsKey(kind);
        }
        static Def Data(string kind) => _defs[kind];
        public static bool DataLoaded => _defs != null;
        public static IEnumerable<string> DataKinds => _defs != null ? _defs.Keys : (IEnumerable<string>)new string[0];
        public static void UnloadData() { _defs = null; _triedLoad = true; }

        // ================= loading =================
        public static void LoadData(string json)
        {
            var root = MiniJson.Parse(json) as Dictionary<string, object>; var kinds = root != null && root.ContainsKey("kinds") ? root["kinds"] as Dictionary<string, object> : null;
            if (kinds == null) throw new System.Exception("no kinds");
            var defs = new Dictionary<string, Def>();
            foreach (var kv in kinds)
            {
                var o = (Dictionary<string, object>)kv.Value; var d = new Def { Label = S(o, "label") };
                var tm = (Dictionary<string, object>)o["timing"]; d.Timing = (F(tm, "cut"), F(tm, "death"), F(tm, "total")); d.Contact = tm.ContainsKey("contact") ? F(tm, "contact") : -1f;
                d.Embeds = B(o, "embeds"); d.WeaponMoves = B(o, "weaponMoves"); d.PassThrough = B(o, "passThrough"); d.HeadOff = B(o, "headOff");
                if (o.ContainsKey("victimGunRef") && o["victimGunRef"] is Dictionary<string, object> vgr) { d.VGunRefCat = S(vgr, "cat"); d.VGunRefKey = S(vgr, "key"); }
                if (o.ContainsKey("gunRef") && o["gunRef"] is Dictionary<string, object> gr) { d.GunRefCat = S(gr, "cat"); d.GunRefKey = S(gr, "key"); d.ReachFrom = gr.ContainsKey("reachFrom") ? F(gr, "reachFrom") : 0f; }   // the gun the poses were tuned with (see ExecPose.GunSupportDelta / ReachDelta)
                d.VictimKeepsFacing = o.ContainsKey("victimTurns") && !B(o, "victimTurns"); d.VictimGun = o.ContainsKey("victimGun") && B(o, "victimGun"); d.GushLen = o.ContainsKey("gushLen") ? F(o, "gushLen") : 0f;
                var feet = (Dictionary<string, object>)o["feet"]; d.Feet = Rows((List<object>)feet["keys"]); d.FeetShakes = Shakes(feet);
                if (o.ContainsKey("events")) { var el = (List<object>)o["events"]; d.Events = new Ev[el.Count]; for (int i = 0; i < el.Count; i++) { var q = (Dictionary<string, object>)el[i]; d.Events[i] = new Ev { T = F(q, "t"), Kind = S(q, "kind"), Amp = F(q, "amp"), Part = q.ContainsKey("part") ? S(q, "part") : null }; } System.Array.Sort(d.Events, (a, b) => a.T.CompareTo(b.T)); }
                if (o.ContainsKey("vfeet")) { var vf = (Dictionary<string, object>)o["vfeet"]; d.VFeet = Rows((List<object>)vf["keys"]); d.VFeetShakes = Shakes(vf); }   // the victim's own body path (optional)
                d.Exec = ReadTrack((Dictionary<string, object>)o["exec"]); d.Victim = ReadTrack((Dictionary<string, object>)o["victim"]);
                defs[kv.Key] = d;
            }
            Routes = new Dictionary<string, Dictionary<string, string>>();
            if (root.ContainsKey("routes") && root["routes"] is Dictionary<string, object> rt)
                foreach (var rv in rt) if (rv.Value is Dictionary<string, object> rd) { var m = new Dictionary<string, string>(); foreach (var q in rd) if (q.Value is string qs) m[q.Key] = qs; Routes[rv.Key] = m; }
            _defs = defs; _triedLoad = true;
        }
        /// <summary>Which animation plays for an executor's weapon class ("melee_blade", "melee_blunt", "sidearm", "smg", "shotgun", "assault", "sniper", "heavy", "unarmed") and optionally the victim's: Routes[exec][victim or "*"] = a kind, or "generic" (the old E execution).</summary>
        public static Dictionary<string, Dictionary<string, string>> Routes = new Dictionary<string, Dictionary<string, string>>();
        static string S(Dictionary<string, object> o, string k) => o.ContainsKey(k) && o[k] != null ? (string)o[k] : null;
        static float F(Dictionary<string, object> o, string k) => o.ContainsKey(k) && o[k] != null ? (float)(double)o[k] : 0f;
        static bool B(Dictionary<string, object> o, string k) => o.ContainsKey(k) && o[k] is bool b && b;
        static float[][] Rows(List<object> l) { var r = new float[l.Count][]; for (int i = 0; i < l.Count; i++) { var row = (List<object>)l[i]; r[i] = new float[row.Count]; for (int j = 0; j < row.Count; j++) r[i][j] = (float)(double)row[j]; } return r; }
        static Shake[] Shakes(Dictionary<string, object> o)
        {
            if (!o.ContainsKey("shake")) return new Shake[0]; var l = (List<object>)o["shake"]; var r = new Shake[l.Count];
            for (int i = 0; i < l.Count; i++) { var s = (Dictionary<string, object>)l[i]; r[i] = new Shake { Ch = S(s, "ch"), Shape = S(s, "shape") ?? "sin", From = F(s, "from"), To = s.ContainsKey("to") ? F(s, "to") : 99f, Amp = F(s, "amp"), Freq = F(s, "freq"), Phase = F(s, "phase"), In = F(s, "in"), Out = F(s, "out") }; }
            return r;
        }
        static LimbSet ReadLimbs(Dictionary<string, object> o)
        {
            if (!o.ContainsKey("limbs")) return null; var l = (List<object>)o["limbs"]; if (l.Count == 0) return null; var set = new LimbSet { L = new Limb[l.Count] }; var sb = new StringBuilder();
            for (int i = 0; i < l.Count; i++)
            {
                var d = (Dictionary<string, object>)l[i]; var r = (List<object>)d["rect"]; var pv = d.ContainsKey("pivot") ? (List<object>)d["pivot"] : null;
                int x = Mathf.Clamp((int)(double)r[0], 0, 15), y = Mathf.Clamp((int)(double)r[1], 0, 15), w = Mathf.Clamp((int)(double)r[2], 1, 16 - x), h = Mathf.Clamp((int)(double)r[3], 1, 16 - y);
                set.L[i] = new Limb { Id = S(d, "id"), X = x, Y = y, W = w, H = h, Px = pv != null ? (float)(double)pv[0] : x + w * 0.5f, Py = pv != null ? (float)(double)pv[1] : y + h * 0.5f, Back = B(d, "back") };
                sb.Append(set.L[i].X).Append(',').Append(set.L[i].Y).Append(',').Append(set.L[i].W).Append(',').Append(set.L[i].H).Append(',').Append(set.L[i].Px.ToString(CultureInfo.InvariantCulture)).Append(',').Append(set.L[i].Py.ToString(CultureInfo.InvariantCulture)).Append(set.L[i].Back ? 'b' : 'f').Append(';');
            }
            set.Key = sb.ToString(); return set;
        }
        /// <summary>A pose key's "limbs": {"id": [dx, dy, rot]} as a flat array in the order of the limb definitions (zeros for a limb the key does not mention), or null when there are none.</summary>
        static float[] LimbValues(LimbSet set, Dictionary<string, object> p)
        {
            if (set == null) return null; var v = new float[set.L.Length * 3]; if (!p.ContainsKey("limbs")) return v;
            var d = (Dictionary<string, object>)p["limbs"];
            for (int i = 0; i < set.L.Length; i++) if (d.TryGetValue(set.L[i].Id, out var e)) { var a = (List<object>)e; for (int j = 0; j < 3 && j < a.Count; j++) v[i * 3 + j] = (float)(double)a[j]; }
            return v;
        }
        static ETrack ReadTrack(Dictionary<string, object> o)
        {
            var t = new ETrack(); t.Limbs = ReadLimbs(o); var pl = (List<object>)o["pose"]; t.Pose = new PKey[pl.Count];
            for (int i = 0; i < pl.Count; i++) { var p = (Dictionary<string, object>)pl[i]; t.Pose[i] = new PKey { T = F(p, "t"), Off = F(p, "off"), Hx = F(p, "hx"), Hy = F(p, "hy"), Lean = F(p, "lean"), Wx = F(p, "wx"), Wy = F(p, "wy"), Lm = LimbValues(t.Limbs, p), Body = S(p, "body"), Hide = B(p, "hide") }; }
            if (o.ContainsKey("hands")) { var hl = (List<object>)o["hands"]; t.Hands = new HKey[hl.Count]; for (int i = 0; i < hl.Count; i++) { var h = (Dictionary<string, object>)hl[i]; var k = new HKey { T = F(h, "t"), K = h.ContainsKey("k") ? F(h, "k") : 1f, Anchor = S(h, "anchor") ?? "own", Sup = B(h, "sup") };
                if (h.ContainsKey("f")) { var f = (List<object>)h["f"]; k.Fx = (float)(double)f[0]; k.Fy = (float)(double)f[1]; } if (h.ContainsKey("s")) { var s = (List<object>)h["s"]; k.Sx = (float)(double)s[0]; k.Sy = (float)(double)s[1]; }
                if (h.ContainsKey("c")) { var c = (List<object>)h["c"]; k.HasC = true; k.Cx = (float)(double)c[0]; k.Cy = (float)(double)c[1]; var cs = (List<object>)h["cs"]; k.Csx = (float)(double)cs[0]; k.Csy = (float)(double)cs[1]; }
                t.Hands[i] = k; } }
            t.Shakes = Shakes(o); return t;
        }

        // ================= evaluating =================
        static float Shk(Shake s, float t)
        {
            if (t < s.From || t >= s.To) return 0f; float env = 1f;
            if (s.In > 0f) env *= Sm((t - s.From) / s.In); if (s.Out > 0f) env *= Sm((s.To - t) / s.Out);
            return s.Shape == "bump" ? s.Amp * Mathf.Sin((t - s.From) / (s.To - s.From) * Mathf.PI) * env : s.Amp * env * Mathf.Sin(t * s.Freq + s.Phase);
        }
        static float ShakeSum(Shake[] sh, string ch, float t) { float v = 0f; foreach (var s in sh) if (s.Ch == ch) v += Shk(s, t); return v; }

        struct HandEval { public float K, Fx, Fy, Sx, Sy; public bool Sup; }
        /// <summary>The hands of a track at t, in the unit's own cell. `other` is the other unit's hands in ITS frame (for "hand" / "cell" anchors); relX / relY the offset from this unit's cell to the other's.</summary>
        static HandEval EvalHands(ETrack tr, float t, float relX, float relY, bool hasOther, HandEval other)
        {
            var hk = tr.Hands; var r = new HandEval(); if (hk.Length == 0 || t < hk[0].T) return r;
            int i = 0; while (i < hk.Length - 1 && t >= hk[i + 1].T) i++;
            var a = hk[i]; var b = i + 1 < hk.Length ? hk[i + 1] : a;
            (float fx, float fy, float sx, float sy) Resolve(HKey k, bool ctrl)
            {
                float fx = ctrl ? k.Cx : k.Fx, fy = ctrl ? k.Cy : k.Fy, sx = ctrl ? k.Csx : k.Sx, sy = ctrl ? k.Csy : k.Sy;
                if (k.Anchor == "cell") return (relX + fx, relY + fy, relX + sx, relY + sy);
                if (k.Anchor == "hand" && hasOther) return (relX + (16f - other.Fx) + fx, relY + other.Fy + fy, relX + (16f - other.Sx) + sx, relY + other.Sy + sy);
                return (fx, fy, sx, sy);
            }
            float u = b.T > a.T ? Sm((t - a.T) / (b.T - a.T)) : 0f;
            var pa = Resolve(a, false); var pb = Resolve(b, false);
            float fxv, fyv, sxv, syv;
            if (b.HasC && b.T > a.T) { var pc = Resolve(b, true); float v = 1f - u; fxv = v * v * pa.fx + 2f * v * u * pc.fx + u * u * pb.fx; fyv = v * v * pa.fy + 2f * v * u * pc.fy + u * u * pb.fy; sxv = v * v * pa.sx + 2f * v * u * pc.sx + u * u * pb.sx; syv = v * v * pa.sy + 2f * v * u * pc.sy + u * u * pb.sy; }
            else { fxv = Mathf.Lerp(pa.fx, pb.fx, u); fyv = Mathf.Lerp(pa.fy, pb.fy, u); sxv = Mathf.Lerp(pa.sx, pb.sx, u); syv = Mathf.Lerp(pa.sy, pb.sy, u); }
            r.K = Mathf.Lerp(a.K, b.K, u); r.Sup = a.Sup || b.Sup;
            r.Fx = fxv + ShakeSum(tr.Shakes, "fx", t); r.Fy = fyv + ShakeSum(tr.Shakes, "fy", t); r.Sx = sxv + ShakeSum(tr.Shakes, "sx", t); r.Sy = syv + ShakeSum(tr.Shakes, "sy", t);
            return r;
        }

        static bool DataSample(Def d, bool victim, float t, out Beat b, float relX, float relY)
        {
            var tr = victim ? d.Victim : d.Exec; var k = tr.Pose; b = default; if (k.Length == 0) return false;
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1].T) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a; float u = n.T > a.T ? Sm((t - a.T) / (n.T - a.T)) : 0f;
            b = new Beat { Off = Mathf.Lerp(a.Off, n.Off, u), Hx = Mathf.Lerp(a.Hx, n.Hx, u), Hy = Mathf.Lerp(a.Hy, n.Hy, u), Lean = Mathf.Lerp(a.Lean, n.Lean, u), Body = a.Body, HideWeapon = a.Hide, Wx = Mathf.Lerp(a.Wx, n.Wx, u), Wy = Mathf.Lerp(a.Wy, n.Wy, u),
                Limbs = tr.Limbs };
            if (tr.Limbs != null) { b.Lm = new float[tr.Limbs.L.Length * 3]; for (int li = 0; li < b.Lm.Length; li++) b.Lm[li] = Mathf.Lerp(a.Lm != null ? a.Lm[li] : 0f, n.Lm != null ? n.Lm[li] : 0f, u); }
            b.Wx += ShakeSum(tr.Shakes, "wx", t); b.Wy += ShakeSum(tr.Shakes, "wy", t);
            b.Off += ShakeSum(tr.Shakes, "off", t); b.Hx += ShakeSum(tr.Shakes, "hx", t); b.Hy += ShakeSum(tr.Shakes, "hy", t); b.Lean += ShakeSum(tr.Shakes, "lean", t);
            HandEval h;
            if (victim) h = EvalHands(tr, t, relX, relY, false, default);
            else { var vh = EvalHands(d.Victim, t, relX, relY, false, default); h = EvalHands(tr, t, relX, relY, true, vh); }
            if (h.K > 0f || h.Sup) { b.AbsK = h.K; b.FistX = h.Fx; b.FistY = h.Fy; b.SupX = h.Sx; b.SupY = h.Sy; b.Sup = h.Sup; }
            return true;
        }

        static (float, float) DataMove(Def d, float t)
        {
            var k = d.Feet; if (k.Length == 0) return (0f, 0f);
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1][0]) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a; float u = n[0] > a[0] ? Sm((t - a[0]) / (n[0] - a[0])) : 0f;
            return (Mathf.Lerp(a[1], n[1], u) + ShakeSum(d.FeetShakes, "along", t), Mathf.Lerp(a[2], n[2], u) + ShakeSum(d.FeetShakes, "side", t));
        }

        static (float, float) DataMoveV(Def d, float t)
        {
            var k = d.VFeet; if (k.Length == 0) return (0f, 0f);
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1][0]) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a; float u = n[0] > a[0] ? Sm((t - a[0]) / (n[0] - a[0])) : 0f;
            return (Mathf.Lerp(a[1], n[1], u) + ShakeSum(d.VFeetShakes, "along", t), Mathf.Lerp(a[2], n[2], u) + ShakeSum(d.VFeetShakes, "side", t));
        }

        // ================= the starting data, written from the built-in tracks =================
        static string Q(string s) => s == null ? "null" : "\"" + s + "\"";
        static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        static string Pt(float x, float y) => "[" + N(x) + "," + N(y) + "]";
        static void PoseJson(StringBuilder sb, K[] ks, string ind)
        {
            sb.Append(ind).Append("\"pose\": [\n");
            for (int i = 0; i < ks.Length; i++) { var k = ks[i]; sb.Append(ind).Append("  {\"t\":").Append(N(k.T)).Append(",\"off\":").Append(N(k.Off)).Append(",\"hx\":").Append(N(k.Hx)).Append(",\"hy\":").Append(N(k.Hy)).Append(",\"lean\":").Append(N(k.Lean)).Append(",\"body\":").Append(Q(k.Body)).Append(",\"hide\":").Append(k.Hide ? "true" : "false").Append("}").Append(i < ks.Length - 1 ? ",\n" : "\n"); }
            sb.Append(ind).Append("]");
        }
        static string HandKey(float t, float k, string anchor, float fx, float fy, float sx, float sy, bool sup, float[] c = null)
            => "{\"t\":" + N(t) + ",\"k\":" + N(k) + ",\"anchor\":" + Q(anchor) + ",\"f\":" + Pt(fx, fy) + ",\"s\":" + Pt(sx, sy) + ",\"sup\":" + (sup ? "true" : "false") + (c != null ? ",\"c\":" + Pt(c[0], c[1]) + ",\"cs\":" + Pt(c[2], c[3]) : "") + "}";
        static string ShakeJson(string ch, float from, float to, float amp, float freq, float phase = 0f, float fin = 0f, float fout = 0f, string shape = "sin")
            => "{\"ch\":" + Q(ch) + ",\"from\":" + N(from) + ",\"to\":" + N(to) + ",\"amp\":" + N(amp) + ",\"freq\":" + N(freq) + ",\"phase\":" + N(phase) + ",\"in\":" + N(fin) + ",\"out\":" + N(fout) + ",\"shape\":" + Q(shape) + "}";
        static void ListJson(StringBuilder sb, string name, List<string> items, string ind)
        {
            sb.Append(ind).Append("\"").Append(name).Append("\": [");
            if (items.Count > 0) { sb.Append("\n"); for (int i = 0; i < items.Count; i++) sb.Append(ind).Append("  ").Append(items[i]).Append(i < items.Count - 1 ? ",\n" : "\n"); sb.Append(ind); }
            sb.Append("]");
        }

        /// <summary>The built-in tracks as JSON (what Assets/Resources/Data/executions.json started as). The hand keyframes are written out here from the rules the built-in code computes them by.</summary>
        public static string ToJson()
        {
            bool was = UseData; UseData = false;
            try
            {
                var sb = new StringBuilder("{\n  \"version\": 1,\n  \"note\": \"Poses of the executions. See ExecData.cs for the anchors. Edited by Tools/editor/exec_editor.html.\",\n  \"kinds\": {\n");
                string[] kinds = { Slash, Crush, StealBlade, StealChop, StealBlunt };
                for (int ki = 0; ki < kinds.Length; ki++)
                {
                    string kind = kinds[ki]; var (cut, death, total) = Timing(kind); bool steal = IsSteal(kind);
                    sb.Append("    ").Append(Q(kind)).Append(": {\n");
                    sb.Append("      \"label\": ").Append(Q(kind == Slash ? "Blade: the throat slash" : kind == Crush ? "Blunt: the knee, then the head" : kind == StealBlade ? "Unarmed vs a knife: catch, take, stab" : kind == StealChop ? "Unarmed vs an axe: catch, take, chop" : "Unarmed vs a club: catch, take, over the head")).Append(",\n");
                    sb.Append("      \"timing\": {\"cut\":").Append(N(cut)).Append(",\"death\":").Append(N(death)).Append(",\"total\":").Append(N(total)).Append(",\"contact\":").Append(N(ContactAt(kind))).Append("},\n");
                    sb.Append("      \"weapons\": {\"exec\":").Append(Q(kind == Slash || kind == StealChop ? "TacticalHatchet" : kind == Crush || kind == StealBlunt ? "WoodenBaseballBat" : "HuntingKnife")).Append(",\"victim\":").Append(Q(kind == StealBlade ? "HuntingKnife" : kind == StealBlunt ? "WoodenBaseballBat" : "TacticalHatchet")).Append("},   \"_weapons\": \"what each unit holds in the editor's preview (the game uses the real weapons)\",\n");
                    sb.Append("      \"embeds\": ").Append(Embeds(kind) ? "true" : "false").Append(", \"weaponMoves\": ").Append(steal ? "true" : "false").Append(", \"gushLen\": ").Append(kind == Slash ? "1.0" : "0").Append(",\n");
                    // feet
                    var mv = kind == Slash ? SlashMove : kind == Crush ? CrushMove : StealMove; var feet = new List<string>(); foreach (var r in mv) feet.Add("[" + N(r[0]) + "," + N(r[1]) + "," + N(r[2]) + "]");
                    sb.Append("      \"feet\": {\n"); ListJson(sb, "keys", feet, "        "); sb.Append(",\n");
                    var fs = new List<string>(); if (steal) fs.Add(ShakeJson("along", 0.70f, 1.30f, 0.03f, 30f)); ListJson(sb, "shake", fs, "        "); sb.Append("\n      },\n");
                    // executor
                    var exK = Track(kind, false); var viK = Track(kind, true);
                    sb.Append("      \"exec\": {\n"); PoseJson(sb, exK, "        "); sb.Append(",\n");
                    var eh = new List<string>(); var es = new List<string>();
                    if (steal)
                    {
                        bool blade = kind == StealBlade, chop = kind == StealChop;
                        eh.Add(HandKey(0f, 1f, "own", 11f, 10f, 8.5f, 9.8f, true));
                        eh.Add(HandKey(0.55f, 1f, "hand", -1.5f, 0.8f, -3.1f, -0.6f, true));
                        eh.Add(HandKey(0.70f, 1f, "hand", -0.8f, 0.8f, -2.4f, -0.6f, true));
                        eh.Add(HandKey(cut, 1f, "hand", -0.8f, 0.8f, -2.4f, -0.6f, true));
                        if (blade) { eh.Add(HandKey(1.75f, 1f, "own", 4.0f, 9.0f, 2.6f, 9.6f, true)); eh.Add(HandKey(1.90f, 1f, "cell", -1.8f, 9.0f, -3.4f, 9.6f, true)); eh.Add(HandKey(2.05f, 1f, "cell", -1.8f, 9.0f, -3.4f, 9.6f, true)); }
                        else
                        {
                            float f1x = chop ? 0.4f : -1.4f, f1y = chop ? 0.4f : 3.5f, s1x = chop ? -1.2f : -3.0f, s1y = chop ? 1.2f : 3.9f;
                            float cx = (5.5f - RelX + f1x) / 2f + 3.0f, cy = Mathf.Min(0.5f, f1y) - 7.5f;
                            eh.Add(HandKey(1.75f, 1f, "own", 5.5f, 0.5f, 4.0f, 1.6f, true));
                            eh.Add(HandKey(1.90f, 1f, "cell", f1x, f1y, s1x, s1y, true, new[] { cx, cy, cx - 1.6f, cy + 1.1f }));
                            eh.Add(HandKey(2.05f, 1f, "cell", f1x, f1y, s1x, s1y, true));
                        }
                        eh.Add(HandKey(2.55f, 0f, "cell", blade ? -1.8f : kind == StealChop ? 0.4f : -1.4f, blade ? 9.0f : kind == StealChop ? 0.4f : 3.5f, blade ? -3.4f : kind == StealChop ? -1.2f : -3.0f, blade ? 9.6f : kind == StealChop ? 1.2f : 3.9f, true));
                        es.Add(ShakeJson("lean", cut - 0.3f, cut, 6f, 0f, 0f, 0f, 0f, "bump"));
                    }
                    ListJson(sb, "hands", eh, "        "); sb.Append(",\n"); ListJson(sb, "shake", es, "        "); sb.Append("\n      },\n");
                    // victim
                    sb.Append("      \"victim\": {\n"); PoseJson(sb, viK, "        "); sb.Append(",\n");
                    var vh = new List<string>(); var vs = new List<string>();
                    if (kind == Slash)
                    {
                        vh.Add(HandKey(cut, 0f, "own", 9.4f, 7.3f, 6.8f, 7.8f, true)); vh.Add(HandKey(cut + 0.12f, 1f, "own", 9.4f, 7.3f, 6.8f, 7.8f, true));
                        vs.Add(ShakeJson("fx", cut, 99f, 0.3f, 26f)); vs.Add(ShakeJson("sy", cut, 99f, 0.2f, 19f));
                    }
                    if (steal)
                    {
                        float[][] fist = { new[] { 0f, 12.5f, 4.0f }, new[] { 0.30f, 14.5f, 11.5f }, new[] { 0.70f, 14.5f, 11.5f }, new[] { 0.85f, 12.5f, 7.5f }, new[] { 1.30f, 12.5f, 7.5f }, new[] { 1.48f, 4.5f, 5.0f }, new[] { 1.50f, 4.5f, 5.0f }, new[] { 1.85f, 4.0f, 10.0f } };
                        float[][] supp = { new[] { 0f, 10.5f, 8.0f }, new[] { 0.30f, 10.5f, 10.5f }, new[] { 0.70f, 10.5f, 10.5f }, new[] { 0.85f, 10.2f, 9.4f }, new[] { 1.30f, 10.2f, 9.4f }, new[] { 1.48f, 6.0f, 6.0f }, new[] { 1.50f, 6.0f, 6.0f }, new[] { 1.85f, 5.0f, 10.5f } };
                        for (int i = 0; i < fist.Length; i++) vh.Add(HandKey(fist[i][0], 1f, "own", fist[i][1], fist[i][2], supp[i][1], supp[i][2], true));
                        vs.Add(ShakeJson("fx", 0.70f, 1.30f, 1.2f, 30f, 0f, 0.15f)); vs.Add(ShakeJson("fy", 0.70f, 1.30f, 1.4f, 23f, 1f, 0.15f));
                    }
                    ListJson(sb, "hands", vh, "        "); sb.Append(",\n"); ListJson(sb, "shake", vs, "        "); sb.Append("\n      }\n");
                    sb.Append("    }").Append(ki < kinds.Length - 1 ? ",\n" : "\n");
                }
                sb.Append("  }\n}\n"); return sb.ToString();
            }
            finally { UseData = was; }
        }
    }

    /// <summary>A small JSON reader (objects, arrays, strings, numbers, true, false, null): the harness's JsonUtility is not Unity's, and the editor's file is plain JSON.</summary>
    public static class MiniJson
    {
        public static object Parse(string s) { int i = 0; var v = Value(s, ref i); return v; }
        static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
        static object Value(string s, ref int i)
        {
            Ws(s, ref i); if (i >= s.Length) throw new System.Exception("unexpected end"); char c = s[i];
            if (c == '{') { i++; var d = new Dictionary<string, object>(); Ws(s, ref i); if (s[i] == '}') { i++; return d; } while (true) { Ws(s, ref i); var k = Str(s, ref i); Ws(s, ref i); if (s[i++] != ':') throw new System.Exception("expected :"); d[k] = Value(s, ref i); Ws(s, ref i); if (s[i] == ',') { i++; continue; } if (s[i] == '}') { i++; return d; } throw new System.Exception("expected , or } at " + i); } }
            if (c == '[') { i++; var l = new List<object>(); Ws(s, ref i); if (s[i] == ']') { i++; return l; } while (true) { l.Add(Value(s, ref i)); Ws(s, ref i); if (s[i] == ',') { i++; continue; } if (s[i] == ']') { i++; return l; } throw new System.Exception("expected , or ] at " + i); } }
            if (c == '"') return Str(s, ref i);
            if (s.Substring(i).StartsWith("true")) { i += 4; return true; } if (s.Substring(i).StartsWith("false")) { i += 5; return false; } if (s.Substring(i).StartsWith("null")) { i += 4; return null; }
            int j = i; while (j < s.Length && (char.IsDigit(s[j]) || s[j] == '-' || s[j] == '+' || s[j] == '.' || s[j] == 'e' || s[j] == 'E')) j++;
            var num = double.Parse(s.Substring(i, j - i), CultureInfo.InvariantCulture); i = j; return num;
        }
        static string Str(string s, ref int i)
        {
            if (s[i] != '"') throw new System.Exception("expected string at " + i); i++; var sb = new StringBuilder();
            while (s[i] != '"') { if (s[i] == '\\') { i++; char e = s[i]; sb.Append(e == 'n' ? '\n' : e == 't' ? '\t' : e); } else sb.Append(s[i]); i++; }
            i++; return sb.ToString();
        }
    }
}
