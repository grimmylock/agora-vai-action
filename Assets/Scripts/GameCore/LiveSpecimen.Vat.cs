// 2027-01-01: the Specimen's tank (ArtSource/mutants3d/specimen/vat.py: exact shapes in the map's own style; glass.py: its glass). Drawn in layers with him between them: the far side, the liquid behind him, his cords, himself, the liquid and the glass before him, the frame.
// Each crack (75, 50, 25 %) breaks the glass further and lets liquid out over the floor; at the last one the glass bursts and he sags in what is left. At the end he floats out over the rim, the giant eye slides out of a tear in the air beside the tank, and the tear takes him. The empty tank stays for good.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveSpecimen
    {
        sealed class Tank { public float Level = Full, Out, Rift, Side = 1f; public int Glass; public bool Set; public readonly Strand[] Feeds = new Strand[3]; public Strand Stem, Nerve; }
        const float Full = 66f, Px = 1f / 16f, FootDeep = 0.62f, DrumR = 14.6f; static Tank _v; static Dictionary<string, (BossScene.Pic p, float x, float y)> _tank; static Texture2D _tankSheet; static readonly (BossScene.Pic p, float x, float y)[] _glass = new (BossScene.Pic, float, float)[4];
        static readonly Quads Rear = new Quads(), Under = new Quads(), Over = new Quads(), Rims = new Quads(), Tears = new Quads(); static readonly float[] Levels = { Full, 55f, 41f, 23f }, Hangs = { 2.75f, 2.72f, 2.50f, 2.02f }, FeedAt = { -7f, 0.5f, 7f }; static BossScene.Pic _white, _soft, _rift; static BossScene.Pic[] _bubble, _pool; static readonly Splashes Green = new Splashes("acid");
        const float InTank = 1.02f;          // (2027-01-01, Yan's plan: he was wider than his own tank; the check in SpecimenFair measures it)
        const float RiftHigh = 2.7f, RiftBack = 0.9f, RiftAside = 3.1f, ScanBig = 1.9f;
        static bool TankPics()
        {
            if (_tank != null) return _tankSheet != null; _tankSheet = Sheet("live_vat", 1024f, FilterMode.Bilinear, _tank = new Dictionary<string, (BossScene.Pic, float, float)>()); if (_tankSheet == null) return false; for (int i = 0; i < 4; i++) _glass[i] = _tank["glass" + i]; return true;
        }
        /// <summary>A sheet of pictures and where each lies on it (name x y w h, from the bottom left; then its own two numbers, if it has any).</summary>
        static Texture2D Sheet(string name, float size, FilterMode filter, Dictionary<string, (BossScene.Pic p, float x, float y)> into)
        {
            var t = Resources.Load<TextAsset>("Models/" + name + "_places"); var skins = LiveMaw.Skins_("Models/" + name, filter); if (t == null || skins.Length == 0) return null; var c = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var line in t.text.Split('\n')) { var q = line.Trim().Split(' '); if (q.Length < 5) continue; float x = float.Parse(q[1], c), y = float.Parse(q[2], c), w = float.Parse(q[3], c), h = float.Parse(q[4], c); into[q[0]] = (new BossScene.Pic { U0 = x / size, V0 = y / size, U1 = (x + w) / size, V1 = (y + h) / size, W = w, H = h }, q.Length > 6 ? float.Parse(q[5], c) : 0f, q.Length > 6 ? float.Parse(q[6], c) : 0f); } return skins[0];
        }
        /// <summary>Lays one of the tank's pictures (64 pixels a tile) where it belongs on it; (ox, oy): the middle of its foot, y up.</summary>
        static void Part(Quads q, in (BossScene.Pic p, float x, float y) a, float ox, float oy) { float x0 = ox + a.x * Px, y0 = oy + a.y * Px, x1 = x0 + a.p.W / 64f, y1 = y0 + a.p.H / 64f; var c = BossScene.See(1f); q.Put(x0, y0, x0, y1, x1, y1, x1, y0, a.p.U0, a.p.V0, a.p.U1, a.p.V1, c, c); }
        static float Dip(float x) => FootDeep * Mathf.Sqrt(Mathf.Max(0f, DrumR * DrumR - x * x));
        /// <summary>The liquid as it is seen from the front, up to `level`, in columns and rows so its colour can go down into the dark.</summary>
        static void Liquid(Quads q, float ox, float oy, float level, float alpha, float now)
        {
            const int C = 10, R = 5; for (int i = 0; i < C; i++)
            {
                float a = -DrumR + 2f * DrumR * i / C, b = -DrumR + 2f * DrumR * (i + 1) / C, lo0 = 14.2f - Dip(a), lo1 = 14.2f - Dip(b), hi0 = level - Dip(a) + 0.35f * Mathf.Sin(now * 1.9f + a * 0.5f), hi1 = level - Dip(b) + 0.35f * Mathf.Sin(now * 1.9f + b * 0.5f); if (hi0 < lo0) hi0 = lo0; if (hi1 < lo1) hi1 = lo1; for (int k = 0; k < R; k++)
                {
                    float u = k / (float)R, v = (k + 1f) / R, side = Mathf.Abs(a + b) * 0.5f / DrumR, m = (u + v) * 0.5f; var c = BossScene.Tint(0.05f + 0.17f * m, 0.17f + 0.37f * m, 0.09f + 0.16f * m, alpha * (0.80f + 0.45f * side * side)); q.Put(ox + a * Px, oy + Mathf.Lerp(lo0, hi0, u) * Px, ox + a * Px, oy + Mathf.Lerp(lo0, hi0, v) * Px, ox + b * Px, oy + Mathf.Lerp(lo1, hi1, v) * Px, ox + b * Px, oy + Mathf.Lerp(lo1, hi1, u) * Px, _white.U0, _white.V0, _white.U1, _white.V1, c, c);
                }
            }
        }
        /// <summary>Its surface, the whole round of it (behind him) or only the near edge.</summary>
        static void Surface(Quads q, float ox, float oy, float level, bool whole, float now)
        {
            const int C = 14; for (int i = 0; i < C; i++) { float a = -DrumR + 2f * DrumR * i / C, b = -DrumR + 2f * DrumR * (i + 1) / C, w0 = 0.35f * Mathf.Sin(now * 1.9f + a * 0.5f), w1 = 0.35f * Mathf.Sin(now * 1.9f + b * 0.5f), lo0 = level - Dip(a) + w0, lo1 = level - Dip(b) + w1, hi0 = whole ? level + Dip(a) + w0 : lo0 + 0.9f, hi1 = whole ? level + Dip(b) + w1 : lo1 + 0.9f; var c = whole ? BossScene.Tint(0.24f, 0.50f, 0.28f, 0.70f) : BossScene.Tint(0.66f, 0.95f, 0.66f, 0.55f); q.Put(ox + a * Px, oy + lo0 * Px, ox + a * Px, oy + hi0 * Px, ox + b * Px, oy + hi1 * Px, ox + b * Px, oy + lo1 * Px, _white.U0, _white.V0, _white.U1, _white.V1, c, c); }
        }
        static void Vat(float now, float dt)
        {
            if (!TankPics()) return; if (_white.W <= 0f) { _white = BossScene.Of("white"); _soft = BossScene.Of("glow"); _rift = BossScene.Of("rift"); _bubble = BossScene.Row("acid_bubble", 3); _pool = BossScene.Row("acid_pool", 3); _nerve = BossScene.Of("nerve"); } Green.Pictures();
            var f = BrainBoss.Current; if (f != null && f.Gone) f = null; if (f != null && _b != null && _b.Of != f.Unit) { Forget(); _zone = TerrainMap.ZoneId; } float vx = BrainBoss.VatX + 0.5f, vy = BrainBoss.VatY + 0.5f; if (f != null) (vx, vy) = (f.HomeX + 0.5f, f.HomeY + 0.5f);          // (its tile, not the unit's own place: the walking code pushes that about a little)
            float ox = vx, oy = -vy; var v = _v ??= new Tank(); bool first = !v.Set; v.Set = true;
            if (first) { for (int i = 0; i < 3; i++) v.Feeds[i] = new Strand { Long = 1.2f, W0 = 0.05f, W1 = 0.045f, Seed = i * 2.3f }; v.Stem = new Strand { Long = 1.5f, W0 = 0.10f, W1 = 0.03f, Seed = 3.3f }; v.Nerve = new Strand { Long = 1.6f, W0 = 0.22f, W1 = 0.20f, Seed = 1.1f }; v.Glass = f?.Phase ?? 3; v.Level = f == null ? 14f : Levels[f.Phase]; }
            int glass = f?.Phase ?? 3; if (glass > v.Glass) { v.Glass = glass; Break(v, ox, oy, now); } float level = f == null || f.Stage != null ? 14f : Levels[f.Phase]; if (v.Level > level) v.Level = Mathf.Max(level, v.Level - dt * (v.Level - level > 12f && v.Glass == 3 ? 60f : 7f)); bool draining = v.Level > level + 0.2f;
            Rear.N = Under.N = Cords.N = Over.N = Rims.N = Tears.N = 0; Part(Rear, _tank["back"], ox, oy); bool wet = v.Level > 15f; if (wet) { Liquid(Under, ox, oy, v.Level, 0.62f, now); Surface(Under, ox, oy, v.Level, true, now); }
            // ---- the pool on the floor: wider with every crack ----
            float spill = Mathf.Clamp01((Full - v.Level) / (Full - 14f)); if (spill > 0.02f) { float s = Mathf.Sqrt(spill); BossScene.Lay(BossScene.Floor, _pool[1], vx - 0.5f, vy + 0.75f, 0f, 4.6f * s, 2.7f * s, 12f, BossScene.Tint(0.20f, 0.34f, 0.24f, 0.60f)); BossScene.Lay(BossScene.Floor, _pool[0], vx + 1.1f, vy + 1.1f, 0f, 3.4f * s, 2.0f * s, 140f, BossScene.Tint(0.20f, 0.34f, 0.24f, 0.46f)); }
            if (draining && v.Glass > 0) for (int k = 0; k < Mathf.Min(2, v.Glass); k++) { float cx = k == 0 ? -7.5f : 8f, cz = k == 0 ? 49f : 36f; if (v.Level < cz - 1f) cz = v.Level; float y = (cz - Dip(cx)) * Px, fall = Mathf.Repeat(now * 2.6f + k * 0.4f, 1f); for (int i = 0; i < 7; i++) { float u = (i + fall) / 7f, h = y * (1f - u * u); BossScene.Lay(Over, BossScene.Of("acid_drop1"), vx + cx * Px + (k == 0 ? -0.10f : 0.10f) - (k == 0 ? 0.5f : -0.5f) * u, vy, h, 0.15f, 0.24f, 0f, BossScene.Tint(0.6f, 0.9f, 0.6f, 0.9f)); } if (Roll((int)(now * 30f), k) < 0.35f) Green.Add(Splashes.Bit.Drop, vx + cx * Px + (k == 0 ? -0.6f : 0.6f), vy + 0.9f, 0.1f, (Roll((int)(now * 31f), 3) - 0.5f) * 1.6f, 0.5f, 1.3f, 0.10f, 0.8f, now); }

            // ---- himself ----
            Body b = null; int front = 0; if (f != null)
            {
                if (_b == null || _b.Of != f.Unit) _b = new Body { Of = f.Unit, X = vx, Y = vy, High = Hangs[f.Phase], Phase = f.Phase }; b = _b; var w = new Word { Of = f.Unit, Awake = f.Started, Phase = f.Phase, Still = f.Stage == "still" }; float until = 0f; for (int i = 0; i < f.Moves.Count; i++) { var m = f.Moves[i]; if (now < m.WindUntil && m.WindUntil > until) { until = m.WindUntil; w.Kind = m.Kind; } else if (m.Kind == "spiral" && m.Count > 0) w.Holds = "spiral"; } w.Winds = until > 0f; w.Left = until - now; if (!f.Drained && f.PulseAt >= 0f) { w.Winds = true; w.Kind = "pulse"; w.Left = BrainBoss.PulseWind; } if (BrainBoss.Beams.Count > 0) w.Holds = "laser"; else if (now < f.PullUntil) w.Holds = "pull"; else if (BrainBoss.Scanning(f)) w.Holds = "scan"; if (f.Stage != null) { w.Winds = false; w.Holds = null; }
                float at = now - f.StageAt, out_ = f.Stage == "rise" ? LiveGaunt.Ease(at / BrainBoss.RiseFor) : f.Stage == "eye" ? 1f : 0f, taken = f.Stage == "eye" ? LiveGaunt.Ease((at - 1.35f) / (BrainBoss.EyeFor - 1.45f)) : 0f; if (v.Out == 0f && out_ > 0f) { Green.Splash(vx, vy + 0.5f, 1.6f, 1.2f, now); BossScene.Sound("hz_splash", vx, vy, 0.8f, 0.9f, 0.1f); } v.Out = out_;
                float to = f.Stage == "still" ? 1.62f : Hangs[f.Phase]; if (b.Gone == 0f) b.Gone = b.High; b.Gone += (to - b.Gone) * Soft(dt, f.Phase == 3 ? 0.28f : 0.6f); Think(b, w, now, dt); b.High = Mathf.Lerp(b.Gone + b.Now.Up * 0.5f, 3.25f + 0.1f * Mathf.Sin(now * 2f), out_); b.Y = vy + 1.0f * out_; b.X = vx; b.Size = InTank + (1.15f - InTank) * Mathf.Clamp01((out_ - 0.3f) / 0.7f); if (taken > 0f) { b.High = Mathf.Lerp(b.High, RiftHigh + RiftBack + 1f, taken); b.X = Mathf.Lerp(vx, vx + v.Side * RiftAside, taken); b.Size *= 1f - 0.92f * taken; b.Now.Roll += 2.4f * taken; }
                bool sees = Prey(f.Unit, b.X, b.Y, out float tx, out float ty); Pose(b, _small, _way, tx, ty, sees, 0.75f, now, dt); front = out_ > 0.3f ? 6 : 0;
                for (int i = 0; i < 3; i++) { var (ax, ay) = Seen(b, _small, i == 2 ? 1 : i == 0 ? 2 : 0, new P(-3f, FeedAt[i] * 1.25f, 15.5f)); v.Feeds[i].Step(ox + FeedAt[i] * Px, oy + 71f * Px, out_ < 0.22f, ax, ay, oy + 0.9f, ox - 0.8f, ox + 0.8f, 0.8f, now, dt); } var (sx, sy) = Seen(b, _small, 0, new P(-9f, 0f, -24f)); v.Stem.Long = 1.5f * b.Size; v.Stem.Step(sx, sy, false, 0f, 0f, out_ > 0.3f ? oy - 1f : oy + 0.62f, out_ > 0.3f ? -999f : ox - 0.82f, out_ > 0.3f ? 999f : ox + 0.82f, 1.8f, now, dt); v.Stem.Lay(out_ > 0.3f ? Front : Cords, _nerve, BossScene.See(taken > 0.9f ? 0f : 1f));
            }
            else for (int i = 0; i < 3; i++) v.Feeds[i].Step(ox + FeedAt[i] * Px, oy + 71f * Px, false, 0f, 0f, oy + 0.9f, ox - 0.8f, ox + 0.8f, 0.8f, now, dt);
            for (int i = 0; i < 3; i++) v.Feeds[i].Lay(Cords, _nerve, BossScene.See(1f));

            // ---- before him: liquid, bubbles, glass, frame ----
            if (wet) { Liquid(Over, ox, oy, v.Level, 0.24f, now); Surface(Over, ox, oy, v.Level, false, now); for (int k = 0; k < 9; k++) { float p = now * (0.16f + 0.10f * Roll(k, 1)) + Roll(k, 2); int turn = (int)p; p -= turn; float x = (Roll(k + turn * 9, 3) - 0.5f) * 1.5f + 0.05f * Mathf.Sin(now * 3f + k), up = Mathf.Lerp(0.55f, v.Level * Px - 0.55f, p), s = 0.10f + 0.14f * Roll(k + turn * 9, 4); if (up > 0.6f) BossScene.Lay(Over, _bubble[0], vx + x, vy, up, s, s, 0f, BossScene.Tint(0.7f, 1f, 0.75f, 0.55f)); } }
            if (b != null) { FxPics(); Lit(b, now); } Part(Rims, _glass[v.Glass], ox, oy); Part(Rims, _tank["front"], ox, oy); Part(Rims, _tank["cap"], ox, oy); Torn(v, f, vx, vy, now, dt); float row = vy + 0.45f; if (f != null) VatFx(f, b, now, dt); else Shots_.N = Inside.N = Behind.N = OnGlass.N = OnFloor.N = 0;
            if (f == null || f.Stage != null) Marks(now); Gear(now, dt); Draw(Behind, _shotSheet, row, -5, false); Layer(OnFloor, 61); Layer(Shots_, WorldArt.SortTop + 10);
            Draw(Tears, BossScene.Sheet, vy - RiftBack, -2, false); if (v.Rift > 0.01f && _e != null) { Cords2(v, vx, vy, now, dt); Draw(_e.Mesh, _ball.Of.Skin, _e.X, -_e.Y + _e.High, vy - RiftBack, 0, true, Color.white); } Draw(Rear, _tankSheet, row, -4, true); Draw(Under, BossScene.Sheet, row, -3, false); Draw(Cords, BossScene.Sheet, row, -2, true);
            if (b != null) { if (Front.N > 0 && front > 0) Draw(Front, BossScene.Sheet, row, front - 1, true); Draw(b.Mesh, _small.Of.Looks[Mathf.Min(b.Phase, _small.Of.Looks.Length - 1)], b.X, -b.Y + b.High, row, front, true, now - b.TintAt < 0.2f ? b.Tint : Color.white); } Draw(Over, BossScene.Sheet, row, 1, false); Draw(Inside, _shotSheet, row, 2, false); Draw(Rims, _tankSheet, row, 3, true); Draw(OnGlass, _shotSheet, row, 4, false); Front.N = 0; Green.Draw(now);
        }
        /// <summary>A crack opens: splinters, a gush; the third time the whole front bursts.</summary>
        static void Break(Tank v, float ox, float oy, float now)
        {
            bool bursts = v.Glass == 3; float vx = ox, vy = -oy; int n = bursts ? 34 : 9; float cx = v.Glass == 1 ? -0.47f : 0.5f, cz = v.Glass == 1 ? 2.4f : 1.6f; for (int i = 0; i < n; i++) { float a = Mathf.PI * (0.10f + 0.80f * Roll(i, 5)), s = 0.8f + 2.6f * Roll(i, 6); Glass.Add(Splashes.Bit.Chip, vx + (bursts ? (Roll(i, 7) - 0.5f) * 1.7f : cx), vy + 0.6f, bursts ? 1f + 2.4f * Roll(i, 8) : cz, Mathf.Cos(a) * s, Mathf.Sin(a) * s, 1.0f + 1.6f * Roll(i, 9), 0.14f + 0.20f * Roll(i, 10), bursts ? 14f : 8f, now); }
            BossScene.Sound("weaver_crack", vx, vy, 1f, bursts ? 0.6f : 0.95f, bursts ? 0.5f : 0.25f); if (!bursts) return; BossScene.Sound("eel_splash_big", vx, vy, 1f, 1f); Green.Splash(vx, vy + 1.1f, 0f, 2.8f, now); Green.Splash(vx - 0.8f, vy + 1.5f, 0f, 1.6f, now); Green.Splash(vx + 0.9f, vy + 1.4f, 0f, 1.7f, now);
        }
        /// <summary>The tear in the air beside the tank and the giant eye in it: for the scan, and for his escape.</summary>
        static void Torn(Tank v, BrainBoss.Fight f, float vx, float vy, float now, float dt)
        {
            bool scan = BrainBoss.Scanning(f), flees = f != null && f.Stage == "eye"; float at = scan ? now - f.ScanAt : flees ? now - f.StageAt : 0f, all = scan ? BrainBoss.ScanOpen + BrainBoss.ScanFor + 0.4f : BrainBoss.EyeFor, out_ = scan || flees ? LiveGaunt.Ease((at - 0.25f) / 0.6f) * LiveGaunt.Ease((all - at) / 0.4f) : 0f, want = scan || flees ? Mathf.Clamp01(at / 0.35f) * (flees && at > 1.2f ? 1.45f : 1f) : 0f; if (v.Rift == 0f && want > 0f) { Prey(f.Unit, vx, vy, out float sx, out _); v.Side = sx < vx ? -1f : 1f; } if (v.Rift == 0f && want > 0f) BossScene.Sound("psi", vx, vy - 1f, 1f, 0.6f, 0.2f); v.Rift = Mathf.MoveTowards(v.Rift, want, dt * 4f); if (v.Rift <= 0.01f) { _e = null; return; }
            vx += v.Side * RiftAside; float fy = vy - RiftBack, s = 3.9f * v.Rift; BossScene.Lay(Tears, _soft, vx, fy, RiftHigh, s * 1.7f, s * 1.6f, 0f, BossScene.Tint(0.45f, 0.20f, 0.95f, 0.30f)); BossScene.Lay(Tears, _rift, vx, fy, RiftHigh, s * (1f + 0.03f * Mathf.Sin(now * 9f)), s * (0.92f + 0.03f * Mathf.Cos(now * 7f)), now * -26f, BossScene.See(1f));
            var e = _e ??= new Ball(); e.X = vx; e.Y = fy; e.Size = Mathf.Lerp(0.5f, ScanBig, out_) * (flees && at > 1.9f ? Mathf.Clamp01((all - at) / 0.5f) : 1f); e.High = RiftHigh - 0.15f * out_ + 0.06f * Mathf.Sin(now * 1.7f); float tx, ty; if (scan && (BrainBoss.Cones.Count > 0 || f.Moves.Count > 0)) { float a = (BrainBoss.Cones.Count > 0 ? BrainBoss.Cones[0].Angle : Aim(f)) * Mathf.Deg2Rad; tx = vx + Mathf.Cos(a) * 9f; ty = vy - 1f + Mathf.Sin(a) * 9f; } else Prey(f?.Unit, vx, vy, out tx, out ty); PoseBall(e, tx, ty, out_ < 0.55f ? 0f : 1.05f, 0.95f, now, dt);
        }
        static float Aim(BrainBoss.Fight f) { for (int i = 0; i < f.Moves.Count; i++) if (f.Moves[i].Kind == "scan") return f.Moves[i].A; return 90f; }
        static void Cords2(Tank v, float vx, float vy, float now, float dt) { Tears2.N = 0; var (rx, ry) = Root(_e); v.Nerve.Step(vx + v.Side * RiftAside, -vy + RiftBack + RiftHigh, true, rx, ry, -999f, -999f, 999f, 1f, now, dt); v.Nerve.Lay(Tears2, _nerve, BossScene.See(1f)); Draw(Tears2, BossScene.Sheet, vy - RiftBack, -1, true); } static readonly Quads Tears2 = new Quads();
        static readonly P[] Cleft = { new P(17f, 0f, -10f), new P(20f, 0f, -3f), new P(19f, 0f, 5f), new P(14f, 0f, 12f), new P(6f, 0f, 16f), new P(-4f, 0f, 17f), new P(-12f, 0f, 14f) };          // down the front and over the top, between the halves
        /// <summary>Light that gathers in him while he winds up, and out of the cleft when his halves part.</summary>
        static void Lit(Body b, float now)
        {
            var g = b.Grown ? _grown : _small; if (!b.Dead) for (int i = 0; i < Eyes; i++) { if (b.Open[i] < 0.3f) continue; var t = LiveGaunt.Turned(Turns[3 + i * 3] * b.Look[i], b.Yaw); float to = t.z * Sin - t.y * Cos; if (to < 0.15f) continue; var (ex, ey) = Seen(b, g, 3 + i * 3, g.J[3 + i * 3]); float s = b.Size * (i == 0 ? 0.56f : 0.38f) * Mathf.Min(1.2f, b.Open[i]); BossScene.Lay(Over, _soft, ex, -ey, 0f, s, s, 0f, BossScene.Tint(0.70f, 0.42f, 1f, (b.Grown ? 0.34f : 0.55f) * Mathf.Min(1f, to * 1.5f))); }          // his eyes shine, through the liquid too: when they go out he is about to do something
            float u = b.Winds ? Mathf.Clamp01((now - b.WindAt) / b.WindLong) : Mathf.Clamp01(1f - (now - b.LooseAt) / 0.3f); var q = Over; if (u > 0f) BossScene.Lay(q, _soft, b.X, b.Y, b.High, b.Size * (2.2f + 0.8f * u), b.Size * (2.0f + 0.8f * u), 0f, b.Grown ? BossScene.Tint(1f, 0.28f, 0.14f, 0.30f * u) : BossScene.Tint(0.62f, 0.32f, 1f, 0.34f * u)); float p = Mathf.Clamp01((b.Now.Part - 0.04f) / 0.35f); if (p <= 0f) return;
            if (b.Dead) return; int hot = b.Grown ? 1 : 0; float px = 0f, py = 0f, pnx = 0f, pny = 0f; BossScene.Lay(Over, _soft, b.X, b.Y, b.High + 0.1f, b.Size * 1.9f * p, b.Size * 2.2f * p, 0f, hot == 1 ? BossScene.Tint(1f, 0.35f, 0.15f, 0.45f * p) : BossScene.Tint(0.66f, 0.36f, 1f, 0.45f * p)); for (int k = 0; k < Cleft.Length; k++) { var (x, y) = Seen(b, g, 0, Cleft[k]); var (x1, y1) = Seen(b, g, 0, Cleft[Mathf.Min(k + 1, Cleft.Length - 1)]); var (x2, y2) = Seen(b, g, 0, Cleft[Mathf.Max(0, k - 1)]); float dx = x1 - x2, dy = y1 - y2, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-5f, w = b.Size * p * 0.26f * Mathf.Sin((k + 0.4f) / (Cleft.Length - 0.2f) * Mathf.PI) * (1f + 0.2f * Mathf.Sin(now * 53f + k)), nx = -dy / l * w, ny = dx / l * w; if (k > 0) { float run = Mathf.Repeat(k * 0.13f - now * 1.7f, 0.85f); BossScene.Band(Over, _beam[hot], px, py, pnx, pny, x, y, nx, ny, run, run + 0.13f, BossScene.See(p), BossScene.See(p)); } px = x; py = y; pnx = nx; pny = ny; }
        }
    }
}
