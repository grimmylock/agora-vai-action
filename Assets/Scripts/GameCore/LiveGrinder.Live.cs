// Yan, 2027-01-01: "could it turn it's mouth down? like it was trying to eat whatever was there", "make his teeth rotate all the time", "Make his body rotate while he's sliding around, he's the grinder".
// 2027-01-01 (Yan: "Paint and animate it"; GRINDER_PLAN.md step 2): what the live Grinder does. View only: the fight keeps its rules (ExcavatorBoss.cs, GrinderBody.cs). Everything is read from what a friend's machine has too: how far the head is along its path, the holes, and the marks on the floor with their times.
//  waiting: reared out of his hole, weaving, the mouth half shut | bite: rears and draws back, the mouth opens wide, then he drives along the floor and lies there panting | slam: up over the spot with the mouth turned down, then straight down on it, and he chews there
//  cross: head low, mouth open, sand at his sides, all of him after it | held on somebody's blade: he grinds on it, sparks fly | stunned: flat, the jaws hanging | burrow: down his hole, a hump of sand runs to the spot, he bursts up out of it | dead: he drops where he is and stays. He comes out of a burrow's mouth and goes back into it: what is behind its rim is cut off there (the rims are pictures of the map, one layer behind him and one in front).
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveGrinder
    {
        /// <summary>The live Grinder instead of the old ribbon (the Testing Ground switches it); the host's rides to a friend with the body (GrinderBody.Write).</summary>
        public static bool On; public const string Zone = "underground_labyrinth"; const float Lies = Thick / Unit, Deep = -2.3f;
        enum Does : byte { Waits, Bite, Slam, Cross, Burrow }
        struct Pose { public float Rise, Dip, Open, Shake, Down, Lift; }          // (Down: the mouth turned to the floor, 0..1; Lift: how far over it then)
        static bool _live, _dead, _flat; static Pose _p; static float _frameAt = -9f, _spin, _turning, _wasS, _fast, _diedAt, _stillAt, _lookX, _lookY, _struckAt = -9f, _dustAt; static Does _did; static int _wasHp, _wasA = -9, _wasB = -9; static string _zone; static readonly List<P> Line = new List<P>(96); static readonly Splashes Sand = new Splashes("blood"); static readonly List<float> Done = new List<float>(8);
        static readonly P[] Shown = new P[Most_], Off = new P[Most_]; static int _shown; static float _offAt; const int Most_ = 130;
        static void ForgetLive() { _shown = 0; _offAt = 0f; _live = _dead = _flat = false; _a = _b = default; _p = default; _frameAt = -9f; _zone = null; _wasA = _wasB = -9; _did = Does.Waits; _struckAt = -9f; Sand.Clear(); Done.Clear(); _taper = 0f; _fast = 0f; _wasHp = 0; }
        public static bool Owns => On && _live && Time.time - _frameAt < 0.3f;
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        static float Ease(float t) => LiveGaunt.Ease(t);

        /// <summary>The mark of the blow that is coming, or has just landed.</summary>
        static Hazard Mark(float now, out Does does)
        {
            does = Does.Waits; Hazard best = null; for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (now > h.TautAt + 0.25f || h.Tint != "bone") continue; var d = What(h); if (d == Does.Waits || best != null && h.TautAt >= best.TautAt) continue; best = h; does = d; } return best;
        }
        static Does What(Hazard h) => h.Kind == "lane" ? h.Width > 1.4f ? Does.Bite : Does.Waits : h.Kind == "rush" ? Does.Cross : h.Kind == "erupt" ? Does.Burrow : h.Kind == "disc" ? Does.Slam : Does.Waits;
        static Mutant Unit_() { for (int i = 0; i < Boss.Fights.Count; i++) if (Boss.Fights[i].Def == ExcavatorBoss.Def && !Boss.Fights[i].Gone) return Boss.Fights[i].Unit; return null; }

        /// <summary>Once a picture (CombatFxView, or a film).</summary>
        internal static void Frame(float now)
        {
            if (_frameAt == now) return; if (!On || !Rt.On || !GrinderBody.Active || GrinderBody.PathLen <= 0f || !Load()) { if (_live) { ForgetLive(); Pieces.Clear(); } return; } if (_zone != TerrainMap.ZoneId) { ForgetLive(); _zone = TerrainMap.ZoneId; System.Array.Clear(_built, 0, _built.Length); }
            float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; _live = true; _turn++; LiveElder.GroundNow(now); BossScene.Begin(now); Sand.Pictures();
            var u = Unit_(); float s = GrinderBody.HeadS; bool dead = GrinderBody.Dead; if (dead && !_dead) { _dead = true; _diedAt = now; BossScene.Sound("hz_slam_heavy", Lip(s).x, Lip(s).y, 1f, 0.7f, 0.5f); } _dead = dead; var m = Mark(now, out var does); if (dead) { does = Does.Waits; m = null; }
            float v = dt > 0f ? (s - _wasS) / dt : 0f; if (GrinderBody.HoleA != _wasA) v = 0f; _wasS = s; _fast = Mathf.Lerp(_fast, Mathf.Abs(v), Soft(dt, 0.06f)); if (u != null && LiveMutants.Prey(u, Lip(s).x, Lip(s).y, out float px, out float py)) { _lookX = px; _lookY = py; }
            Blows(now, s); Act(m, does, now, dt, s); Path(s, now, dt); bool lies = dead && now - _diedAt > 1.6f; if (!lies) _stillAt = now; _flat = lies && now - _stillAt > 0.7f;
            bool held = GrinderBody.Held, dazed = GrinderBody.Stunned; float roll = dead || dazed ? 0f : held ? 9f : _p.Down > 0.5f && _last_ == Does.Slam && now - _struckAt < ExcavatorBoss.BiteWindow ? 7f : _fast > 1.2f ? Mathf.Min(9f, 2f + 0.5f * _fast) : 0f; _turning += (roll - _turning) * Soft(dt, 0.14f); _roll += dt * _turning;          // the whole of him turns as he slides, like a drill
            _spin += dt * (dead ? 0f : dazed ? 1.2f : held ? 15f : 3.2f + 6f * _p.Open * _p.Open + (_fast > 8f ? 4f : 0f)); Build(Mathf.Clamp01(_p.Open), _spin, now, _fast > 1.2f || _turning > 0.3f || held || _p.Shake > 0.3f || now - _struckAt < 0.6f || dead, _flat); Traces(m, does, now, s, v); if (u != null) { if (u.Hp < _wasHp && !dead && _hurtAt > now - 0.2f) Sand.Splash(_hurtX, _hurtY, _hurtZ, 0.7f, now); _wasHp = u.Hp; } Sand.Draw(now); _wasA = GrinderBody.HoleA; _wasB = GrinderBody.HoleB; _did = does;
        }
        static Vector2 Lip(float s) => GrinderBody.At(s);

        // ---- how he holds himself ----
        static void Act(Hazard m, Does does, float now, float dt, float s)
        {
            float b = now * 1.3f; var w = new Pose { Rise = 1.5f + 0.18f * Mathf.Sin(b), Dip = 0.45f, Open = 0.22f + 0.07f * Mathf.Sin(b * 1.7f) }; float slow = 0.18f, since = now - _struckAt; float u = m == null ? 0f : Mathf.Clamp01((now - m.Born) / Mathf.Max(0.05f, m.TautAt - m.Born)); bool before = m != null && now < m.TautAt;
            if (_dead) { w = new Pose { Open = 0.55f }; slow = 0.16f; }
            else if (GrinderBody.Held) { w = new Pose { Rise = 0.1f, Open = 0.8f, Shake = 1.6f }; slow = 0.06f; }
            else if (GrinderBody.Stunned) { w = new Pose { Open = 0.5f + 0.06f * Mathf.Sin(now * 2.3f) }; slow = 0.15f; if (GrinderBody.Pinned) { w.Open = 0.6f + 0.35f * Mathf.Sin(now * 7f); w.Shake = 1.1f; w.Rise = 0.25f * Mathf.Max(0f, Mathf.Sin(now * 3.1f)); } }          // (pinned he heaves at the stone)
            else if (GrinderBody.Shifting) { w = new Pose { Rise = 0.12f, Open = 0.15f }; slow = 0.12f; }
            else if (GrinderBody.HoleB >= 0 || does == Does.Cross && !before) { w = new Pose { Rise = 0.15f, Open = 1f }; slow = 0.07f; }
            else if (before) switch (does)
            {
                case Does.Bite: w.Rise = 1.5f + 1.0f * Ease(u * 1.6f); w.Dip = 0.45f + 0.7f * Ease(u * 1.4f); w.Open = u < 0.35f ? 0.1f : Ease((u - 0.35f) / 0.4f); w.Shake = u > 0.7f ? 1f : 0f; slow = 0.12f; break;
case Does.Slam: w.Rise = 1.5f + 0.4f * u; w.Down = Ease((u - 0.05f) / 0.6f); w.Lift = 1.5f + 0.9f * Ease((u - 0.3f) / 0.5f); w.Open = 0.3f + 0.7f * Ease(u / 0.7f); w.Shake = u > 0.75f ? 0.7f : 0f; slow = 0.10f; break;
                case Does.Cross: w = new Pose { Rise = 0.5f, Dip = 0.2f, Open = 0.2f + 0.8f * Ease((u - 0.3f) / 0.5f), Shake = u > 0.4f ? 1f : 0f }; slow = 0.12f; break;
                case Does.Burrow: w.Rise = 0.8f; w.Open = 0.1f; break;
            }
            else if (does == Does.Bite || _last_ == Does.Bite && since < ExcavatorBoss.BiteWindow) { w = new Pose { Rise = 0.05f, Open = since < 0.10f ? 1f : since < 0.35f ? 0f : 0.35f + 0.25f * Mathf.Sin(now * 5f) }; slow = since < 0.15f ? 0.035f : 0.10f; }
            else if (does == Does.Slam || _last_ == Does.Slam && since < ExcavatorBoss.BiteWindow + 0.4f) { bool eats = since < ExcavatorBoss.BiteWindow; w = new Pose { Down = 1f, Lift = eats ? since < 0.2f ? 0f : 0.14f + 0.14f * Mathf.Sin(now * 13f) : 1.2f, Open = since < 0.15f ? 1f : 0.5f + 0.45f * Mathf.Sin(now * 13f), Shake = eats ? 0.7f : 0f }; slow = since < 0.2f ? 0.04f : 0.07f; }          // he eats his way into the spot
            float k = Soft(dt, slow); _p.Rise += (w.Rise - _p.Rise) * k; _p.Dip += (w.Dip - _p.Dip) * k; _p.Open += (w.Open - _p.Open) * k; _p.Down += (w.Down - _p.Down) * k; _p.Lift += (w.Lift - _p.Lift) * k; _p.Shake += (w.Shake - _p.Shake) * Soft(dt, 0.08f);
        }
        static Does _last_;

        // ---- the line of his body, from the fight's path ----
        static bool Upright => GrinderBody.HoleA < 0 && Mathf.Abs(GrinderBody.ToX - GrinderBody.FromX) < 0.01f && GrinderBody.FromY - GrinderBody.ToY < 5f && GrinderBody.ToY < GrinderBody.FromY;
        const float Stands = 1.2f, Bend = 2.9f;
        /// <summary>The mouth straight down: d tiles up from the lip, how far back that is over the floor, and how high.</summary>
        static void Arch(float d, out float back, out float high)
        {
            float foot = _p.Lift - 0.35f, top = foot + Stands + Bend; if (d < Stands) { back = 0f; high = foot + d; return; } float a = (d - Stands) / Bend; if (a < 0.5f * Mathf.PI) { back = Bend * (1f - Mathf.Cos(a)); high = foot + Stands + Bend * Mathf.Sin(a); return; }
            back = Bend + d - Stands - Bend * 0.5f * Mathf.PI; high = Mathf.Lerp(top, Lies, Ease((back - Bend) / 6f));
        }
        static void Add(float x, float y, float high) { Line.Add(Place(x, y, high)); }
        static void Path(float s, float now, float dt)
        {
            Line.Clear(); _taper = 0f; _lead = 0f; float tail = s - GrinderBody.Length; if (GrinderBody.HoleB >= 0 && s > GrinderBody.PathLen) { var far = GrinderBody.At(GrinderBody.PathLen - 0.5f); var end = GrinderBody.At(GrinderBody.PathLen); _lead = (s - GrinderBody.PathLen) * Unit * (Mathf.Abs(end.y - far.y) > Mathf.Abs(end.x - far.x) ? 2f : 1f); s = GrinderBody.PathLen; } if (_did == Does.Burrow && !Upright && Mark(now, out _) is Hazard bm && now < bm.TautAt) s *= 1f - Ease((now - bm.Born) / Mathf.Max(0.05f, bm.TautAt - bm.Born) / 0.45f); float sh = _p.Shake * 0.05f, jx = sh * Mathf.Sin(now * 61f), jz = sh * Mathf.Sin(now * 47f); if (Upright)
            {   // out of the floor itself: he stands up out of it and leans at whoever is near
                float x = GrinderBody.FromX, y = GrinderBody.FromY, dx = _lookX - x, dy = _lookY - y, d = Mathf.Max(0.5f, Mathf.Sqrt(dx * dx + dy * dy)), up = -1.9f + 2.0f * s, lean = Mathf.Clamp01(s / 3f) * (1.5f + 0.25f * Mathf.Sin(now * 1.9f)); dx /= d; dy /= d; for (int i = 0; i <= 9; i++) Add(x, y, up - 11f + i * 0.9f); for (int i = 1; i <= 6; i++) { float k = i / 6f, q = k * k * lean; Add(x + dx * q + jx * k, y + dy * q * 0.7f, up - 2.9f + 2.9f * (k - 0.22f * k * k)); } _shown = 0; _offAt = 0f; Lay(Line); return;
            }
            float from = GrinderBody.VisibleFrom, len = GrinderBody.PathLen; _a = MouthOf(GrinderBody.HoleA); _b = MouthOf(GrinderBody.HoleB); bool hole = GrinderBody.HoleA >= 0, into = GrinderBody.HoleB >= 0; var a = GrinderBody.At(0f); if (_a.On) s = Mathf.Lerp(-_a.Far - 0.4f, s, Ease(s / 2f)); if (_b.On) { s += (_b.Far + 3.4f) * Ease((s - len + 3.5f) / 3.5f); if (from > 0.05f) from += (_b.Far + 3.6f) * Ease((from - len + 3.5f) / 3.5f); } if (tail > -14f) { _taper = 7f * Unit; _past = tail > 0.05f ? 0f : ((_a.On ? -7f : -6f) - tail) * Unit; } if (from < 0.05f && _a.On) from = -7f; else if (from < 0.05f) { var b = GrinderBody.At(1f); float bx = a.x - b.x, by = a.y - b.y; for (int i = 6; i >= 1; i--) Add(a.x + bx * 0.10f * i, a.y + by * 0.10f * i, Deep - 0.95f * i); }
            bool idle = GrinderBody.Idling; float down = _p.Down < 0.01f || into ? 0f : _p.Down, all = s - from + down * (Stands + Bend * 0.5f * Mathf.PI - Bend); int n = Mathf.Max(3, Mathf.FloorToInt(all / 0.5f)); int first = Line.Count; float rise = _p.Rise * Ease(s / 3.2f); for (int i = 0; i <= n; i++)
            {
                float d = (n - i) * Mathf.Min(0.5f, all / n), back = d, over = 0f; if (down > 0f) { Arch(d, out back, out over); back = Mathf.Lerp(d, back, down); } float at = s - back; var q = Along(at, len); float high = Lies + rise * Ease((5.6f - d) / 4f) - _p.Dip * Ease((2.1f - d) / 2.1f) + jz * Ease((4f - d) / 4f); if (down > 0f) high = Mathf.Lerp(high, over, down);
                if (_a.On && at < 2f) high = Mathf.Lerp(Bore, high, Ease((at + 0.5f) / 2.5f)); else if (!_a.On && from < 2.4f) high = Mathf.Lerp(Deep, high, Ease((at + 0.15f) / 2.4f)); if (_b.On) high = Mathf.Lerp(Bore, high, Ease((len - at + 0.5f) / 2.5f)); else if (into) high = Mathf.Lerp(Deep, high, Ease((len - at + 0.1f) / 2.4f)); float side = idle ? 0.45f * Ease((5f - d) / 5f) * Mathf.Sin(now * 1.3f + d * 0.25f) : 0f; if (side != 0f || jx != 0f) { var t = Along(at + 0.3f, len); var t0 = Along(at - 0.3f, len); float tx = t.x - t0.x, ty = t.y - t0.y, tl = Mathf.Max(0.05f, Mathf.Sqrt(tx * tx + ty * ty)); side += jx * Ease((3f - d) / 3f); q.x -= ty / tl * side; q.y += tx / tl * side; } Add(q.x, q.y, high);
            }
            for (int pass = 0, end = Line.Count - (down > 0f ? 13 : 2); pass < 16; pass++) { var was = Line[first]; for (int i = first + 1; i <= end; i++) { var q = Line[i]; var next = Line[i + 1]; Line[i] = new P(q.x * 0.5f + (was.x + next.x) * 0.25f, q.y * 0.5f + (was.y + next.y) * 0.25f, q.z); was = q; } }          // he is too thick for a corner: the turn out of a burrow is rounded
            // a new path (he turns to another mark, or sets off for another hole): he swings over from where he was, he does not jump
            bool turned = GrinderBody.HoleA != _wasA || GrinderBody.HoleB != _wasB || Mathf.Abs(GrinderBody.ToX - _wasX) + Mathf.Abs(GrinderBody.ToY - _wasY) > 0.05f; _wasX = GrinderBody.ToX; _wasY = GrinderBody.ToY; int last = Line.Count - 1, have = Mathf.Min(Line.Count - first, Most_); bool gone = _lipIn; { var q = Line[last]; _lipIn = InRock(q.x / Unit, -q.y / (2f * Unit)); } if (turned && !gone && _shown > 0 && Shown[0].z > -0.4f * Unit) { for (int k = 0; k < Most_; k++) { int a_ = Mathf.Min(k, _shown - 1), b_ = Mathf.Min(k, have - 1); Off[k] = Shown[a_] - Line[last - b_]; if (k >= have) Off[k] = Off[have - 1]; } _offAt = 1f; _offFrom = now; float far = Off[0].Length / Unit; _offLong = Mathf.Clamp(far * 0.035f, 0.18f, 0.45f); } else if (turned) _offAt = 0f;
            if (_offAt > 0f) _offAt = 1f - Ease((now - _offFrom) / _offLong); for (int k = 0; k < have; k++) { var q = Line[last - k]; if (_offAt > 0f) { float root = from < 0.05f && GrinderBody.HoleA == _wasA ? Ease((have - k) / 5f) : 1f; q = q + Off[k] * (_offAt * root); Line[last - k] = q; } Shown[k] = q; } _shown = have;
            Lay(Line);
        }
        // ---- the burrows (ArtSource/blender/rooms/burrow.py: HOLES): which way each opens, and the line behind which he is inside the rock ----
        /// <summary>Ox, Oy: from the hole's middle out through the rock (away from the room); Far: how far from there to the rim.</summary>
        internal struct Mouth { public bool On; public float X, Y, Ox, Oy, Far; }
        static Mouth _a, _b; const float Bore = 1.30f;
        internal static Mouth MouthOf(int i)
        {
            var hs = GrinderBody.Holes(); if (i < 0 || i >= hs.Count) return default; var (mx, my) = GrinderBody.Mouth(i); float x = hs[i].x + 0.5f, y = hs[i].y + 0.5f, dx = x - mx, dy = y - my; bool up = Mathf.Abs(dy) > Mathf.Abs(dx); if (up && dy > 0f) return default;          // (the south ones open away from us: he comes up through the floor behind their ridge)
            var m = new Mouth { On = true, X = x, Y = y, Ox = up ? 0f : Mathf.Sign(dx), Oy = up ? Mathf.Sign(dy) : 0f, Far = 0.5f }; if (up && dy < 0f) m.Far = 1.5f; return m;
        }
        static Vector2 Along(float at, float len) { if (at < 0f && _a.On) return new Vector2(_a.X - _a.Ox * at, _a.Y - _a.Oy * at); if (at > len && _b.On) return new Vector2(_b.X + _b.Ox * (at - len), _b.Y + _b.Oy * (at - len)); return GrinderBody.At(at); }
        /// <summary>Is this stretch (its middle at hold) near a rim? Then the plane it is cut at: what has n.p + d below nothing is inside the rock.</summary>
        /// <summary>Wholly inside the rock there?</summary>
        static bool InRock(float x, float y) => In(_a, x, y) || In(_b, x, y);
        static bool In(in Mouth m, float x, float y) => m.On && (x - m.X) * m.Ox + (y - m.Y) * m.Oy > m.Far && Mathf.Abs((x - m.X) * m.Oy) + Mathf.Abs((y - m.Y) * m.Ox) < 4.5f;
        static bool Cut(P hold, out P n, out float d) { n = default; d = 0f; return Cut(_a, hold, ref n, ref d) || Cut(_b, hold, ref n, ref d); }
        static bool Cut(in Mouth m, P hold, ref P n, ref float d)
        {
            if (!m.On) return false; float x = hold.x / Unit, y = -hold.y / (2f * Unit); if ((x - m.X) * m.Ox + (y - m.Y) * m.Oy < -5f || Mathf.Abs((x - m.X) * m.Oy) + Mathf.Abs((y - m.Y) * m.Ox) > 4.5f) return false; n = new P(-m.Ox, m.Oy, 0f); var at = Place(m.X + m.Ox * m.Far, m.Y + m.Oy * m.Far, 0f); d = -n.Dot(at); return true;
        }
        static bool _lipIn; static float _wasX, _wasY, _offFrom, _offLong = 0.2f;

        // ---- the sand, the rocks, what stays ----
        /// <summary>A blow lands (told by its mark, so every machine sees it at once).</summary>
        static void Blows(float now, float s)
        {
            for (int i = Done.Count - 1; i >= 0; i--) if (now - Done[i] > 2f) Done.RemoveAt(i); for (int i = 0; i < Hazards.All.Count; i++)
            {
                var h = Hazards.All[i]; if (h.Tint != "bone" || now < h.TautAt || now > h.TautAt + 0.2f) continue; var d = What(h); if (d == Does.Waits) continue; float id = h.TautAt + h.Ax * 0.0001f; if (Mathf.Abs(now - _struckAt) < 0.25f && _last_ == d) continue; bool known = false; for (int k = 0; k < Done.Count && !known; k++) known = Mathf.Abs(Done[k] - id) < 0.0002f; if (known) continue; Done.Add(id); _struckAt = now; _last_ = d;
                switch (d)
                {
                    case Does.Bite: { float dx = h.Bx - h.Ax, dy = h.By - h.Ay, l = Mathf.Max(0.1f, Mathf.Sqrt(dx * dx + dy * dy)); for (float q = 1f; q < l; q += 1.3f) Sand.Dust(h.Ax + dx / l * q, h.Ay + dy / l * q, 0.9f, 5, 1.8f, now); Sand.Dust(h.Bx, h.By, 1.3f, 12, 2.6f, now); Sand.Chips(h.Bx, h.By, 8, 2.4f, now); LiveElder.Crack(LiveElder.Dig.Crater, h.Bx, h.By, 0.5f, now); BossScene.Sound("pounce_land", h.Bx, h.By, 1f, 0.7f, 0.25f); BossScene.Sound("hit_flesh", h.Bx, h.By, 0.7f, 0.6f); int st = Stalagmites.At(h.Bx, h.By, 1.9f); if (st >= 0) { Sand.Chips(Stalagmites.All[st].Cx, Stalagmites.All[st].Cy + 0.1f, 14, 3f, now); BossScene.Sound("hz_slam_rock", h.Bx, h.By, 1f, 0.9f, 0.3f); } break; }          // (into a stalagmite)
                    case Does.Slam: LiveElder.Crack(LiveElder.Dig.Crater, h.Ax, h.Ay, 1.5f, now); Sand.Dust(h.Ax, h.Ay, 2.2f, 30, 5f, now); Sand.Dust(h.Ax, h.Ay, 1.4f, 14, 2f, now); Sand.Chips(h.Ax, h.Ay, 20, 3.4f, now); BossScene.Sound("hz_slam_heavy", h.Ax, h.Ay, 1f, 0.85f, 0.6f); break;
                    case Does.Cross: Sand.Dust(h.Ax, h.Ay, 1.8f, 20, 4f, now); BossScene.Sound("hz_slam_heavy", h.Ax, h.Ay, 0.8f, 1.2f, 0.35f); break;
                    case Does.Burrow: LiveElder.Crack(LiveElder.Dig.Crater, h.Ax, h.Ay, 1.9f, now); Sand.Dust(h.Ax, h.Ay, 2.4f, 34, 5.5f, now); Sand.Chips(h.Ax, h.Ay, 26, 4f, now); BossScene.Sound("hz_slam_heavy", h.Ax, h.Ay, 1f, 0.75f, 0.65f); break;
                }
            }
        }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);
        /// <summary>Sand thrown up round the edge of a hole he goes through (not in the middle: one looks down his throat there).</summary>
        static void Rim(in Mouth m, float x, float y, int beat, float now) { if (m.On) { x -= m.Ox * 2f; y -= m.Oy * 0.8f; }          // out into the room, not behind the rock
            for (int k = 0; k < 3; k++) { float a = Roll(beat, k) * 6.2832f; Sand.Dust(x + Mathf.Cos(a) * 1.9f, y + Mathf.Sin(a) * 1.2f, 1.0f, 2, 1.1f, now); } }
        static void Hole(float x, float y, float r, float a) { LiveGrowths.Shade(x, y, r, a); LiveGrowths.Shade(x, y + 0.05f, r * 0.8f, a); }
        static void Traces(Hazard m, Does does, float now, float s, float v)
        {
            bool tick = now - _dustAt > 0.06f; if (tick) _dustAt = now; var at = Lip(s); int beat = (int)(now * 17f); if (GrinderBody.HoleA >= 0 && !_a.On) { var q = GrinderBody.At(0f); Hole(q.x, q.y + 0.1f, 1.7f, 0.85f); } if (GrinderBody.HoleB >= 0 && !_b.On) { var q = GrinderBody.At(GrinderBody.PathLen); Hole(q.x, q.y + 0.1f, 1.7f, 0.85f); } if (Upright && s > 0.1f) Hole(GrinderBody.FromX, GrinderBody.FromY + 0.1f, 1.8f, 0.85f);
            for (int i = 0; i < Line.Count; i += 2) { var q = Line[i]; float high = q.z / Unit; if (high < 0.4f) continue; float far = high - Lies; LiveGrowths.Shade(q.x / Unit, -q.y / (2f * Unit) + 0.12f, 1.55f - 0.10f * Mathf.Clamp(far, 0f, 4f), 0.34f - 0.05f * Mathf.Clamp(far, 0f, 4f)); }          // his shadow: wider apart from him, and fainter, the higher he is
            if (tick && Mathf.Abs(v) > 5f && s > 1.5f && s < GrinderBody.PathLen) { var b = GrinderBody.At(s - 1f); float dx = at.x - b.x, dy = at.y - b.y; Sand.Dust(at.x - dy * 1.2f, at.y + dx * 1.2f, 1f, 3, 1.8f, now); Sand.Dust(at.x + dy * 1.2f, at.y - dx * 1.2f, 1f, 3, 1.8f, now); } if (tick && GrinderBody.HoleA >= 0 && Mathf.Abs(v) > 1.5f && s < 3f) { var q = GrinderBody.At(0.3f); Rim(_a, q.x, q.y, beat, now); } if (GrinderBody.HoleB >= 0 && tick && GrinderBody.PathLen - s < 3f && Mathf.Abs(v) > 1.5f) { var q = GrinderBody.At(GrinderBody.PathLen); Rim(_b, q.x, q.y, beat, now); }
            if (_last_ == Does.Slam && now - _struckAt < ExcavatorBoss.BiteWindow && _p.Down > 0.7f && tick) { float a = Roll(beat, 1) * 6.2832f; Sand.Dust(at.x + Mathf.Cos(a) * 1.3f, at.y + Mathf.Sin(a) * 0.9f, 0.9f, 3, 1.8f, now); Sand.Chips(at.x + Mathf.Cos(a) * 1.2f, at.y + Mathf.Sin(a) * 0.8f, 3, 2.6f, now); if (beat % 4 == 0) BossScene.Sound("saw_scrape", at.x, at.y, 0.5f, 0.6f, 0.08f); }
            if (GrinderBody.Held && GrinderGrind.Holder() is Player who) Grinds(who, at, now, tick);
            if (m == null) return; float u = Mathf.Clamp01((now - m.Born) / Mathf.Max(0.05f, m.TautAt - m.Born)); if (does == Does.Cross && u > 0.3f && tick && now < m.TautAt) { Sand.Dust(m.Bx, m.By, 1.2f, 3, 0.8f, now); }          // dust pours from the hole he is going for
            if (does == Does.Burrow && now < m.TautAt) for (int i = 0; i < Hazards.All.Count; i++)
            {   // a hump of sand runs from his hole to the spot; over it the ground heaves
                var h = Hazards.All[i]; if (h.Tint != "bone" || h.Kind != "lane" || h.Width > 1.4f || now >= h.TautAt) continue; float k = Ease(u / 0.78f), x = Mathf.Lerp(h.Ax, h.Bx, k), y = Mathf.Lerp(h.Ay, h.By, k); LiveGrowths.Shade(x, y + 0.25f, 1.2f, 0.45f); for (int q = 0; q < 9; q++) { float an = Roll(beat / 2, q) * 6.2832f, r = 0.9f * Roll(beat / 2, q + 20); BossScene.Lay(BossScene.Floor, BossScene.Of(Stones[q % 5]), x + Mathf.Cos(an) * r, y + Mathf.Sin(an) * r * 0.6f, 0.18f + 0.14f * Roll(beat, q + 40), 0.42f, 0.38f, 60f * q, BossScene.See(1f)); } if (tick) Sand.Dust(x, y, 1.1f, 3, 0.9f, now); if (k > 0.98f && tick) Sand.Chips(x, y, 2, 1.4f, now); break;
            }
            if (does == Does.Slam && now < m.TautAt) LiveGrowths.Shade(m.Ax, m.Ay, m.R * (0.5f + 0.5f * u), 0.10f + 0.45f * u);
        }
        static float _scrapeAt; static BossScene.Pic _white, _glow;
        /// <summary>The blade against the turning teeth: a white-hot spot and sparks off the wheel.</summary>
        static void Grinds(Player who, Vector2 lip, float now, bool tick)
        {
            if (_white.W <= 0f) { _white = BossScene.Of("white"); _glow = BossScene.Of("glow"); } var (px, py) = Ballistics.Pos(who); float dx = px - lip.x, dy = py - lip.y, l = Mathf.Max(0.1f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= l; dy /= l; float cx = px - dx * 0.45f, cy = py - dy * 0.45f; const float High = 0.75f; var A = BossScene.Air;
            float f = 0.7f + 0.3f * Mathf.Sin(now * 71f) * Mathf.Sin(now * 43f); BossScene.Lay(A, _glow, cx, cy, High, 2.6f * f, 2.2f * f, 0f, BossScene.Tint(1f, 0.55f, 0.18f, 0.42f)); BossScene.Lay(A, _glow, cx, cy, High, 0.7f * f, 0.6f * f, 0f, BossScene.Tint(1f, 0.95f, 0.75f, 0.95f));
            for (int k = 0; k < 46; k++)
            {
                float life = 0.28f + 0.30f * Roll(k, 3), run = now / life + Roll(k, 4); int seed = (int)run % 9973 * 50 + k; float a = (run - (int)run) * life, side = (Roll(seed, 1) - 0.25f) * 5.5f, on = (Roll(seed, 2) - 0.35f) * 3f, vx = -dy * side + dx * on, vy = dx * side + dy * on, vz = 1.2f + 3.6f * Roll(seed, 5), z = High + vz * a - 6f * a * a; if (z < 0f) continue;
                float sx = vx, sy = -vy + (vz - 12f * a), fast = Mathf.Sqrt(sx * sx + sy * sy), k_ = a / life; BossScene.Lay(A, _white, cx + vx * a, cy + vy * a, z, 0.05f + 0.045f * fast, 0.045f, Mathf.Atan2(sy, sx) * Mathf.Rad2Deg, BossScene.Tint(1f, 0.92f - 0.5f * k_, 0.62f - 0.55f * k_, 1f - k_ * k_));
            }
            if (now - _scrapeAt > 0.28f || now < _scrapeAt) { _scrapeAt = now; BossScene.Sound("saw_scrape", cx, cy, 0.9f, 1.1f + 0.3f * Roll((int)(now * 9f), 7), 0.14f); } if (tick) Sand.Dust(lip.x, lip.y + 0.2f, 1.1f, 2, 1.6f, now);
        }
        static readonly string[] Stones = { "stone0", "stone1", "stone2", "stone3", "stone4" };

        // ---- where he is hit: on the drawn pieces; the head in full, the body through the first of its units (GrinderBody passes half on) ----
        static float _hurtAt = -9f, _hurtX, _hurtY, _hurtZ; static bool IsHead(ICombatant u) => Boss.Of(u as Mutant)?.Def == ExcavatorBoss.Def;
        internal static bool Hits(ICombatant u) => On && _live && !_dead && Time.time - _frameAt < 0.3f && u != null && (GrinderBody.IsProxy(u) || IsHead(u));
        static bool Body(ICombatant u) => GrinderBody.Proxies.Count > 0 && GrinderBody.Proxies[0] == u;
        static bool Range(ICombatant u, out int from, out int to) { bool head = IsHead(u); from = head ? 0 : 1; to = head ? 0 : Body(u) ? Slots - 1 : -1; return to >= from; }
        internal static float Clear(ICombatant u, float x, float y) { float d = 99f; if (Range(u, out int a, out int b)) for (int i = a; i <= b; i++) if (_built[i]) d = Mathf.Min(d, _hit[i].Clear(x, y)); return d; }
        static float FloorAt(float x) { float best = 99f, y = Lip(GrinderBody.HeadS).y; for (int i = 0; i < Line.Count; i++) { if (Line[i].z < 0f) continue; float d = Mathf.Abs(Line[i].x / Unit - x); if (d < best) { best = d; y = -Line[i].y / (2f * Unit); } } return y; }
        internal static bool Aimed(ICombatant u, float ax, float ay, out float fx, out float fy, out float high) { float cy = IsHead(u) ? Lip(GrinderBody.HeadS).y : FloorAt(ax); fx = ax; fy = Mathf.Max(cy, ay - Ballistics.FeetBelow + 0.05f); high = fy + Ballistics.FeetBelow - ay; return Clear(u, ax, ay) < 0.08f; }
        internal static bool Struck(ICombatant u, float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part)
        {
            side = 0f; part = "Body"; at = 1e9f; if (!Range(u, out int a, out int b)) return false; bool hit = false; for (int i = a; i <= b; i++) if (_built[i] && _hit[i].Struck(x0, y0, dx, dy, range, h, behind, pad, out float q, null, out _) && q < at) { at = q; hit = true; } if (hit) { _hurtAt = Time.time; _hurtX = x0 + dx * at; _hurtY = y0 + dy * at; _hurtZ = h; } return hit;
        }
        /// <summary>The nearest place a blade can reach: along the floor line of the head, or of the rest of him.</summary>
        internal static (float x, float y) Near(ICombatant u, float px, float py)
        {
            if (!Range(u, out _, out int to)) return (-999f, -999f); bool head = to == 0; float s = GrinderBody.HeadS, a = head ? Mathf.Max(GrinderBody.VisibleFrom, s - 3.5f) : GrinderBody.VisibleFrom, b = head ? s : s - 3.5f, bd = 1e9f, bx = -999f, by = -999f; for (float q = a; q <= b; q += 0.4f) { var c = GrinderBody.At(q); float d = (c.x - px) * (c.x - px) + (c.y - py) * (c.y - py); if (d < bd) { bd = d; bx = c.x; by = c.y; } } if (bx < -900f) return (bx, by); bd = Mathf.Sqrt(bd); float k = Mathf.Min(1f, 1.2f / Mathf.Max(0.01f, bd)); return (bx + (px - bx) * k, by + (py - by) * k);
        }
        /// <summary>For the checks: a place on its skin in the picture, and how he holds himself.</summary>
        internal static (float x, float y)? SkinAt(ICombatant u, int f) { if (!Range(u, out int a, out int b)) return null; int i = a + f % (b - a + 1); if (!_built[i]) return null; var h = _hit[i]; f = f / 7 % (h.F.Length / 3) * 3; return ((h.X[h.F[f]] + h.X[h.F[f + 1]] + h.X[h.F[f + 2]]) / 3f, (h.Y[h.F[f]] + h.Y[h.F[f + 1]] + h.Y[h.F[f + 2]]) / 3f); }
        internal static (string does, float rise, float open, P lip) StateOf() => (_dead ? "dead" : GrinderBody.Held ? "held" : GrinderBody.Pinned ? "pinned" : GrinderBody.Stunned ? "stunned" : GrinderBody.Shifting ? "train" : Upright && GrinderBody.HeadS > 1f ? "up" : _did == Does.Waits ? GrinderBody.Idling ? "waits" : "moves" : _did.ToString().ToLowerInvariant(), _p.Rise, _p.Open, Line.Count == 0 || _lipIn ? new P(0f, 0f, -99f) : Line[Line.Count - 1]);

        static LiveSpecimen.View _one; static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { if (!On && !_live) return; using (Perf.Sec("live grinder")) Frame(Time.time); if (Pieces.Count == 0) return; if (_one == null) { _one = new GameObject("LiveGrinder").AddComponent<LiveSpecimen.View>(); _one.L = Pieces; _one.Fresh = Fresh; } BossScene.Need(); }
    }
}
