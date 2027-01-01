// 2026-12-31 (Yan: "copying the sprite attacks from the eel doesn't look good, we need to make it fit the new model ... it slams around, keep the tail grab and bite-parry", "the eel needs to interact with the environment, the power pole scenes and stuff"):
// the live eel's own fight. Everything is a blow of his body: he stands out of the water on one side of the deck and FALLS across it with his whole neck, one to three times ("fall"); lays the neck down and SWEEPS the deck until a pole stops him ("sweep");
// the tail comes up on another side and GRABS ("grab"); behind the shield he BITES (EelDeck.BiteTick, the parry), and pinned at a pole his jaws lock on it, he tears it out and HURLS it ("hurl"). A pole in the way of a fall or a sweep stops it and shocks him: he
// lies longer. Between blows he swims, under the deck too, to the side he comes from next. With today's sprites (LiveEel.On off) the old attacks stay.
// While he lies there after a blow the tail comes down on the other side ("slap", Also). What hurts is exactly what the warnings mark (EelArena.Mark*): lanes, discs and one fan, in map tiles.
// Measures: the deck's tiles; the floor is seen at a slant, so his own length counts y double (Far).
using System;
using System.Collections.Generic;

namespace GameCore
{
    public sealed partial class EelDeck
    {
        public static bool Live => LiveEel.On;
        public const float Out = 3.6f, AimLock = 1.00f, SweepReach = 13f, Longest = 21f, SwimSpeed = 15f, Fine = 32f, GrabReach = 1.3f, PoleReach = 2.0f, Shocked = 3.4f, DragSpeed = 7f, LaneHalf = 1.05f, HeadHalf = 1.5f, SlapReach = 10.6f, SlapHalf = 0.95f, Foot = GameCore.Hazards.HalfFoot;          // (LaneHalf and the others: what is marked on the deck and what hurts, one and the same)
        const float BodyDmg = 28f, SweepDmg = 25f, PoleDmg = 35f;
        Tell _plan; int _bagOf; bool _heavy = true;          // (the strikes, and from the second stretch on the tail's whip and its grab in turn with them, come between any two of the others)
        readonly List<string> _bag = new List<string>(); float _nearX = 10.5f, _nearY = 6.5f;

        /// <summary>Where he (or his tail) comes out of the water: side 0 west, 1 east, 2 north, 3 south, 4 a pipe in the north wall, `at` along it.</summary>
        public static (float x, float y) Gate(int side, float at) => side == 0 ? (-Out, at) : side == 1 ? (EelFightSpec.CoreW + Out, at) : side == 2 ? (at, -3.4f) : side == 4 ? (at, PipeY) : (at, EelFightSpec.CoreH + 3.6f);
        /// <summary>Distance over the floor as his body counts it.</summary>
        public static float Far(float ax, float ay, float bx, float by) => Dist(ax, ay * 2f, bx, by * 2f);
        /// <summary>How far a place is from the line of his neck, root to head; `along` it.</summary>
        public static float OffLane(float px, float py, float rx, float ry, float x, float y, out float along)
        {
            float dx = x - rx, dy = (y - ry) * 2f, l = Math.Max(0.01f, (float)Math.Sqrt(dx * dx + dy * dy)), qx = px - rx, qy = (py - ry) * 2f; dx /= l; dy /= l; along = qx * dx + qy * dy; return Math.Abs(qx * dy - qy * dx);
        }
        /// <summary>Where the head lies when he falls from his gate towards (x, y): no farther than he reaches; a standing pole in the way stops him (its number, or -1).</summary>
        public (float x, float y, int pole) Lands(float x, float y, bool whole)
        {
            float rx = HomeX, ry = HomeYNow, dx = x - rx, dy = (y - ry) * 2f, l = Math.Max(0.01f, (float)Math.Sqrt(dx * dx + dy * dy)), len = whole ? Longest + 2f : Math.Max(6f, Math.Min(Longest, l)); int hit = -1; dx /= l; dy /= l;
            for (int i = 0; i < EelFightSpec.Poles.Length; i++) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float px = p.x + 0.5f, py = p.y + 0.5f, a = (px - rx) * dx + (py - ry) * 2f * dy; if (a < 2f || a - 1.4f > len || GameCore.Hazards.SegDist(px, py, rx, ry, rx + dx * 60f, ry + dy * 30f) > 0.8f) continue; len = a - 1.4f; hit = i; }
            return (rx + dx * len, ry + dy * len * 0.5f, hit);
        }
        /// <summary>The tip of the sweeping neck at an angle from straight in (radians, clockwise on the map).</summary>
        public static (float x, float y) SweepTip(int side, float rx, float ry, float angle) { float w = side == 1 ? -1f : 1f; return (rx + w * SweepReach * (float)Math.Cos(angle), ry + SweepReach * (float)Math.Sin(angle)); }

        /// <summary>His neck as it lies or sweeps on the deck now: from the gate to the head. False: he is not on the deck.</summary>
        public bool Lane(float now, out float x, out float y)
        {
            x = LastSlamX; y = LastSlamY; if (!Live || Dead || Pinned) return false; if (Cur != null && Cur.Kind == "sweep" && now >= Cur.Hit) { (x, y) = SweepTip(Cur.Side, HomeX, HomeYNow, Cur.Centre / Fine); return true; } return HeadUp(now);
        }
        /// <summary>How long what fell lies there.</summary>
        public float Lies => LastSlamKind == 5 ? Shocked : EelFightSpec.Expose;

        static bool Stands(DeckPlayer p) => !p.Dead && !p.Dragged;
        DeckPlayer Prey(IList<DeckPlayer> ps, int id) { DeckPlayer any = null; float bd = 1e9f; foreach (var p in ps) { if (!Stands(p)) continue; if (p.Id == id) return p; float d = Far(p.X, p.Y, HomeX, HomeYNow); if (d < bd) { bd = d; any = p; } } return any; }

        void Next(string k) { _bag.Remove(k); _bag.Insert(0, k); }
        /// <summary>What he does next and from where, chosen while he still lies there, so that he can swim to it.</summary>
        void Choose(DeckPlayer t)
        {
            if (_bag.Count == 0) { _bag.Add(Phase >= 3 ? "whole" : "fall"); _bag.Add("sweep"); if (Phase >= 2) { _bag.Add("hunt"); _bag.Add("pipes"); } if (Phase >= 3) _bag.Add("coil"); for (int i = _bag.Count - 1; i > 0; i--) { int j = R.Next(i + 1); (_bag[i], _bag[j]) = (_bag[j], _bag[i]); } }
            for (; _bagOf < Phase; _bagOf++) { if (_bagOf == 1) { Next("hunt"); Next("pipes"); } else if (_bagOf == 2) Next("coil"); else if (_bagOf == 3) Next("whole"); }          // (a new stretch of the fight opens with its new blows; what he has not shown yet stays to come)
            float up = Shielded ? Now - _heldAt : 0f; string k; if (up > 14f || up > 7f && R.Next(2) == 0) k = "bite"; else if (_heavy) { _heavy = false; k = Phase < 2 ? "strike" : (_quick++ % 3) == 0 ? "whip" : _quick % 3 == 2 ? "strike" : "grab"; } else { k = _bag[0]; _bag.RemoveAt(0); _heavy = true; }          // behind the shield he fights on a while, then he bites: the chance to parry
            if (k == "pipes") { if (t.Y > 7f && _putOff++ < 2) { if (_bag.Count == 0) _bag.Add("hunt"); k = _bag[0]; _bag[0] = "pipes"; } else _putOff = 0; }          // (from the southern half nobody sees the mouths: the view widens to 14 tiles)
            int near = t.X > EelFightSpec.CoreW / 2f ? 1 : 0; var c = new Tell { Kind = k, Who = t.Id, Side = near, X = t.X, Y = t.Y };
            if (k == "whip") { c.Centre = Math.Max(4f, Math.Min(9f, t.Y)); if (!Fanned(c, t)) k = c.Kind = "grab"; else { _plan = c; c.X = HomeX; c.Y = HomeYNow; if (InPipe || HomeX < EelFightSpec.CoreW / 2f == (c.Side == 0)) (c.X, c.Y) = Gate(1 - c.Side, 6.5f); return; } }          // (his head looks on from the other side)
            if (k == "pipes") { c.Side = 4; c.Centre = PipeFor(t.X); (c.X, c.Y) = Gate(4, c.Centre); _plan = c; return; }
            if (k == "grab")
            {
                float bd = 15.5f; int side = -1; for (int s = 0; s < 4; s++) { float at = At(s, s < 2 ? t.Y : t.X); var g = Gate(s, at); float d = Far(g.x, g.y, t.X, t.Y) + 2f * (float)R.NextDouble(); if (d < bd) { bd = d; side = s; c.Centre = at; } }
                if (side < 0) { k = c.Kind = "strike"; } else { c.Side = side; _plan = c; c.X = HomeX; c.Y = HomeYNow; var g = Gate(side, c.Centre); if (Far(g.x, g.y, HomeX, HomeYNow) < 16f) (c.X, c.Y) = Gate(side == 0 ? 1 : 0, side < 2 ? t.Y > 6.5f ? 3.5f : 9.5f : 6.5f); return; }          // (the head stays where it is, unless the tail comes up beside it: then it goes to the other side)
            }
            if (k == "sweep") { c.Centre = Math.Max(4.5f, Math.Min(8.5f, t.Y)); var g = Gate(near, c.Centre); if (Dist(g.x, g.y, t.X, t.Y) > SweepReach + 1f || !Arc(near, g.x, g.y, t, c)) { k = c.Kind = "fall"; if (_bag.Count > 0) _bag.Add("sweep"); } }
            if (k == "strike" || k == "hunt" || k == "coil")
            {   // from the side nearest to them (a hunt: seldom the same twice)
                float bd = 1e9f; for (int s = 0; s < 4; s++) { float at = At(s, s < 2 ? t.Y : t.X); var g = Gate(s, at); float d = Far(g.x, g.y, t.X, t.Y) + (k == "hunt" ? 9f : 3f) * (float)R.NextDouble(); if (d < bd) { bd = d; c.Side = s; c.Centre = at; } }
            }
            else if (k == "fall")
            {   // any side he reaches the player from; seldom one with a pole between them
                float best = -1f; for (int s = 0; s < 4; s++) { float at = At(s, (s < 2 ? t.Y : t.X) + 6f * (float)(R.NextDouble() - 0.5)); var g = Gate(s, at); if (Far(g.x, g.y, t.X, t.Y) > Longest) continue; float hx = HomeX, hy = HomeYNow; HomeX = g.x; HomeYNow = g.y; bool shut = Lands(t.X, t.Y, false).pole >= 0; HomeX = hx; HomeYNow = hy; float w = (float)R.NextDouble() * (shut ? 0.35f : 1f); if (w > best) { best = w; c.Side = s; c.Centre = at; } }
                if (best < 0f) { c.Side = near; c.Centre = At(near, t.Y); }
            }
            else if (k != "sweep") c.Centre = k == "whole" ? Math.Max(4.6f, Math.Min(8.4f, t.Y)) : At(near, t.Y);          // (the whole length of him: between the poles)
            (c.X, c.Y) = Gate(c.Side, c.Centre); _plan = c;
        }
        /// <summary>A place along a side, clear of the corners (and, in the north, of the walkway at the west corner).</summary>
        static float At(int side, float v) => side < 2 ? Math.Max(1.5f, Math.Min(EelFightSpec.CoreH - 1.5f, v)) : Math.Max(side == 2 ? 2f : 1f, Math.Min(EelFightSpec.CoreW - 1f, v));
        /// <summary>From where to where the neck can sweep: between the poles that stand, starting at the end farther from the player. False: too narrow, or he is behind a pole.</summary>
        public bool Arc(int side, float rx, float ry, DeckPlayer t, Tell c)
        {
            float lo = -0.62f, hi = 0.62f, w = side == 1 ? -1f : 1f, me = (float)Math.Atan2(t.Y - ry, (t.X - rx) * w); int pl = -1, ph = -1; for (int i = 0; i < EelFightSpec.Poles.Length; i++)
            { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float dx = (p.x + 0.5f - rx) * w, dy = p.y + 0.5f - ry, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > SweepReach + 1f || dx < 0f) continue; float a = (float)Math.Atan2(dy, dx), room = 0.75f / d; if (a < 0f && a + room > lo) { lo = a + room; pl = i; } if (a >= 0f && a - room < hi) { hi = a - room; ph = i; } }
            if (hi - lo < 0.6f || me < lo - 0.1f || me > hi + 0.1f) return false; bool down = me > (lo + hi) / 2f; c.X = (down ? lo : hi) * Fine; c.Y = (down ? hi : lo) * Fine; c.Pole = down ? ph : pl; return c.Pole >= 0 || Math.Abs(c.Y / Fine - me) > 0.66f;
        }          // (last test: with no pole to stop it he would be swept into the corner)
        /// <summary>Seconds between the first sign of a blow and the blow.</summary>
        public static float Warns(string kind) => kind == "whole" ? 2.5f : kind == "sweep" ? 2.1f : kind == "fall" ? 2.1f : kind == "bite" ? 1.9f : kind == "again" ? 1.55f : kind == "strike" ? 1.25f : kind == "hunt" ? 1.3f : kind == "coil" ? 2.2f : kind == "pipes" ? 2.3f : kind == "whip" ? 1.6f : 1.7f;
        float Rest => Phase <= 1 ? 0.6f : Phase == 2 ? 0.45f : Phase == 3 ? 0.3f : 0.15f;

        void LiveTick(float dt, IList<DeckPlayer> ps, float now)
        {
            SlapTick(ps, now); var c = Cur; if (c == null)
            {
                if (HeadUp(now) || now - LastSlamAt < Lies + 0.7f && (LastSlamKind == 1 || LastSlamKind == 5)) return; var t = Prey(ps, _plan?.Who ?? -1); if (t == null) return; if (_plan != null && _plan.Kind == "bite" && !Shielded) _plan = null; if (_plan == null) Choose(R.Next(3) == 0 ? t : Prey(ps, -1));
                float dx = _plan.X - HomeX, dy = _plan.Y - HomeYNow, d = Dist(dx, dy, 0f, 0f), step = SwimSpeed * dt; if (_plan.Kind != "sweep") { if (d > step) { HomeX += dx / d * step; HomeYNow += dy / d * step; return; } HomeX = _plan.X; HomeYNow = _plan.Y; }
                else { var g = Gate(_plan.Side, _plan.Centre); dx = g.x - HomeX; dy = g.y - HomeYNow; d = Dist(dx, dy, 0f, 0f); if (d > step) { HomeX += dx / d * step; HomeYNow += dy / d * step; return; } HomeX = g.x; HomeYNow = g.y; }
                HomeSide = HomeX > EelFightSpec.CoreW / 2f ? 1 : -1; if (now < NextAttack) return; c = Cur = _plan; _plan = null; c.Start = now; c.Pole = c.Kind == "sweep" ? c.Pole : -1; bitten.Clear();
                if (c.Kind == "sweep") { if (!Arc(c.Side, HomeX, HomeYNow, t, c)) { c.Kind = "fall"; } else { c.Hit = now + Warns("sweep"); c.Centre = c.X; } }          // (he may have gone behind a pole since)
                if (c.Kind == "fall" || c.Kind == "whole") { c.Hits = 1; c.Hit = now + Warns(c.Kind); }          // (the great slam comes alone: it is rare now)
                if (c.Kind == "strike") { c.Hits = 3; c.Hit = now + Warns("strike"); } if (c.Kind == "hunt" || c.Kind == "coil") { c.SerpPhase = 0f; c.Hit = now + Warns(c.Kind); }
                if (c.Kind == "pipes") { c.Hits = Phase >= 3 ? 3 : 2; c.Hit = now + Warns("pipes"); (c.X, c.Y, c.Pole) = Lunges(t); } if (c.Kind == "whip") { if (Fanned(c, t)) { c.Hits = Phase >= 3 ? 2 : 1; c.Hit = now + Warns("whip"); } else c.Kind = "grab"; }
                if (c.Kind == "grab") { c.X = t.X; c.Y = t.Y; c.Hit = now + Warns("grab"); c.SerpPhase = 0f; } if (c.Kind == "bite") { c.Side = 0; c.Who = t.Id; c.X = t.X; c.Y = t.Y; c.Hit = now + Warns("bite"); }
                Events.Add(new Ev("tell:" + c.Kind) { X = c.X, Y = c.Y }); return;
            }
            switch (c.Kind)
            {
                case "bite": BiteTick(dt, ps, now); if (Cur == null) NextAttack = now + EelFightSpec.Expose + Rest; return;
                case "fall": case "whole":
                    if (now < c.Hit - AimLock) { var t = Prey(ps, c.Who); if (t != null) (c.X, c.Y, c.Pole) = Lands(t.X, t.Y, c.Kind == "whole"); }          // he turns with his prey until just before he comes down
                    if (c.Done == c.Hits - 1 && now >= c.Hit - 0.6f && c.Kind == "fall") Slap(ps, c.Hit + 1.0f, now); if (now < c.Hit) return; Blow(ps, c.X, c.Y, now, "head", "crush", BodyDmg); Down(c, c.X, c.Y, c.Pole >= 0 ? 5 : 1, now); Events.Add(new Ev("breaks") { X = HomeX, Y = HomeYNow, X2 = c.X, Y2 = c.Y, Dur = c.Kind == "whole" ? 1f : 0f }); if (c.Pole >= 0) { Cur = null; return; }
                    if (++c.Done < c.Hits) { c.Start = now; c.Hit = now + Warns("again"); bitten.Clear(); var t = Prey(ps, -1); if (t != null) c.Who = t.Id; Events.Add(new Ev("tell:fall") { X = c.X, Y = c.Y }); return; }
                    Cur = null; return;
                case "sweep":
                    if (now < c.Hit) return; float span = (c.Y - c.X) / Fine, takes = Math.Abs(span) / 0.75f + 0.25f, u = Math.Min(1f, (now - c.Hit) / takes); c.Centre = c.X + (c.Y - c.X) * u * (0.45f + 0.55f * u); { var (x, y) = SweepTip(c.Side, HomeX, HomeYNow, c.Centre / Fine); Blow(ps, x, y, now, "sweep", "sweep", SweepDmg); if (u > 0.5f) Slap(ps, now + SlapWarns, now); if (u >= 1f) { Down(c, x, y, c.Pole >= 0 && PoleBlocked(EelFightSpec.Poles[c.Pole].x, EelFightSpec.Poles[c.Pole].y) ? 5 : 1, now); Cur = null; } } return;
                case "grab": Grab(ps, c, now); return; case "strike": Strike(ps, c, now); return; case "hunt": Hunt(dt, ps, c, now); return; case "coil": Coil(ps, c, now); return; case "pipes": Pipes(ps, c, now); return; case "whip": Whip(ps, c, dt, now); return;
                case "hurl":
                    if (now < c.Hit - 0.9f) { var t = Prey(ps, c.Who); if (t != null) { c.X = t.X; c.Y = t.Y; } } if (now < c.Hit) return;
                    foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < PoleReach) Hurt(p, PoleDmg, "pole", now); Down(c, c.X, c.Y, 4, now); { int x = Math.Max(0, Math.Min(EelFightSpec.CoreW - 1, (int)c.X)), y = Math.Max(0, Math.Min(EelFightSpec.CoreH - 1, (int)c.Y)); Hazards.Add((x, y, now + EelFightSpec.CableLife * 0.6f, true)); } Cur = null; NextAttack = now + 0.6f + Rest; return;
                default: Cur = null; return;          // (an old attack, when the switch is thrown in the middle of it)
            }
        }
        /// <summary>The fan a sweep crosses, as it is marked: from the gate, its middle direction and how wide it opens (degrees, clockwise on the map).</summary>
        public static (float angle, float span) Fan(Tell c) { float mid = (c.X + c.Y) / 2f / Fine, open = Math.Abs(c.Y - c.X) / Fine + 2f * LaneHalf / SweepReach; float deg = mid * 57.29578f; return (c.Side == 1 ? 180f - deg : deg, open * 57.29578f); }
        bool InFan(Tell c, float x, float y) { if (c == null) return false; var (angle, span) = Fan(c); float dx = x - HomeX, dy = y - HomeYNow, d = Dist(dx, dy, 0f, 0f); if (d > SweepReach + HeadHalf + Foot) return false; if (d < 0.5f) return true; float da = Math.Abs(((float)Math.Atan2(dy, dx) * 57.29578f - angle) % 360f); if (da > 180f) da = 360f - da; return da <= span / 2f + (float)Math.Asin(Math.Min(1f, Foot / d)) * 57.29578f; }

        /// <summary>The second threat: while he lies there, the tail falls on the other side of the deck. Its own warning; Kind "slap", Side and Centre where it comes up, (X, Y) where its tip lands. Gone at Hit + SlapStays.</summary>
        public Tell Also; public const float SlapWarns = 1.6f, SlapStays = 1.2f;
        void Slap(IList<DeckPlayer> ps, float at, float now)
        {
            if (Also != null || Phase < 2 && R.Next(2) == 0 || Far(HomeX, HomeYNow, Cur.X, Cur.Y) > 17f && Cur.Kind != "sweep") return; var t = Prey(ps, -1); if (t == null) return; int own = HomeYNow < -1f ? 2 : HomeYNow > EelFightSpec.CoreH + 1f ? 3 : HomeX < 0f ? 0 : 1, best = -1; float bd = 1e9f;
            for (int s = 0; s < 4; s++) { if (s == own) continue; var g = Gate(s, At(s, s < 2 ? t.Y : t.X)); float d = Far(g.x, g.y, t.X, t.Y) + (s == (own ^ 1) ? 0f : 4f); if (d < bd) { bd = d; best = s; } } Also = new Tell { Kind = "slap", Who = t.Id, Side = best, Centre = At(best, best < 2 ? t.Y : t.X), Start = now, Hit = Math.Max(at, now + SlapWarns) }; Aim(Also, t); Events.Add(new Ev("tell:slap") { X = Also.X, Y = Also.Y });
        }
        static void Aim(Tell c, DeckPlayer t) { var g = Gate(c.Side, c.Centre); float dx = t.X - g.x, dy = t.Y - g.y, l = Math.Max(0.1f, Far(t.X, t.Y, g.x, g.y)); float k = (c.Side < 2 ? SlapReach : 13f) / l; c.X = g.x + dx * k; c.Y = g.y + dy * k; }
        void SlapTick(IList<DeckPlayer> ps, float now)
        {
            var c = Also; if (c == null) return; if (now >= c.Hit + SlapStays || Pinned || Dead) { Also = null; return; } if (now < c.Hit - AimLock) { var t = Prey(ps, c.Who); if (t != null) Aim(c, t); return; } if (now < c.Hit || c.Done > 0) return; c.Done = 1; var g = Gate(c.Side, c.Centre);
            foreach (var p in ps) if (Stands(p) && GameCore.Hazards.SegDist(p.X, p.Y, g.x, g.y, c.X, c.Y) <= SlapHalf + Foot) Hurt(p, TailDmg, "slap", now); Events.Add(new Ev("slam") { X = c.X, Y = c.Y });
        }
        void Down(Tell c, float x, float y, int kind, float now) { LastSlamAt = now; LastSlamX = x; LastSlamY = y; LastSlamKind = kind; if (kind == 5 && c.Pole >= 0) { var p = EelFightSpec.Poles[c.Pole]; Events.Add(new Ev("polehit") { X = p.x, Y = p.y }); } Events.Add(new Ev("slam") { X = x, Y = y }); NextAttack = now + Lies + 0.7f + Rest; }
        /// <summary>His neck comes down (or passes) here: everybody under it once, unless he is diving over a sweep.</summary>
        void Blow(IList<DeckPlayer> ps, float x, float y, float now, string head, string body, float dmg)
        {
            foreach (var p in ps) { if (!Stands(p) || bitten.Contains(p.Id) || p.Leaps && head == "sweep") continue; bool onHead = head != "sweep" && Dist(p.X, p.Y, x, y) <= HeadHalf + Foot; if (!onHead && !(GameCore.Hazards.SegDist(p.X, p.Y, HomeX, HomeYNow, x, y) <= LaneHalf + Foot && (head != "sweep" || InFan(Cur, p.X, p.Y)))) continue; Hurt(p, onHead ? HeadDmg : dmg, onHead ? head : body, now); bitten.Add(p.Id); }
        }
        /// <summary>Everybody on the way of a blow whose end has its own rules (the jaws, the coil): on the lane, but not within `end` of its mark.</summary>
        void Along(IList<DeckPlayer> ps, float rx, float ry, float x, float y, float half, float end, float dmg, string kind, float now) { foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, x, y) >= end && GameCore.Hazards.SegDist(p.X, p.Y, rx, ry, x, y) <= half + Foot) Hurt(p, dmg, kind, now); }
        /// <summary>The tail: it hangs over its prey (SerpPhase 0), stops following (1), lashes down; whom it catches it winds round and drags into the water (2), and throws back.</summary>
        void Grab(IList<DeckPlayer> ps, Tell c, float now)
        {
            if (c.SerpPhase >= 2f) { DeckPlayer who = null; foreach (var p in ps) if (p.Id == c.Who) who = p; if (who != null && who.Dragged && !who.Flies) { c.X = who.X; c.Y = who.Y; } if (who != null && who.Dragged) return; Cur = null; NextAttack = now + 0.5f + Rest; return; }
            if (now < c.Hit - AimLock) { var t = Prey(ps, c.Who); if (t != null) { c.Who = t.Id; var g = Gate(c.Side, c.Centre); float d = Far(g.x, g.y, t.X, t.Y), k = Math.Min(1f, 15f / Math.Max(0.1f, d)); c.X = g.x + (t.X - g.x) * k; c.Y = g.y + (t.Y - g.y) * k; } return; }
            c.SerpPhase = 1f; if (now < c.Hit) return; DeckPlayer got = null; float bd = GrabReach; foreach (var p in ps) { float d = Dist(p.X, p.Y, c.X, c.Y); if (Stands(p) && now >= p.SafeUntil && d < bd) { bd = d; got = p; } }
            { var g = Gate(c.Side, c.Centre); Along(ps, g.x, g.y, c.X, c.Y, SlapHalf, GrabReach, TailDmg, "slap", now); }
            if (got == null) { Down(c, c.X, c.Y, 2, now); Cur = null; return; }
            Hurt(got, TailDmg, "tail", now); if (got.Dead) { Cur = null; NextAttack = now + Rest; return; } Drag(got, now); var to = Gate(c.Side, c.Centre); got.DragToX = Math.Max(-2.8f, Math.Min(EelFightSpec.CoreW + 2.8f, to.x)); got.DragToY = Math.Max(-2.8f, Math.Min(EelFightSpec.CoreH + 2.8f, to.y)); got.UnderUntil = now + 1.5f + Dist(got.X, got.Y, got.DragToX, got.DragToY) / DragSpeed; got.SafeUntil = got.UnderUntil + ThrownSafe; c.Who = got.Id; c.SerpPhase = 2f; c.Start = now; c.Hit = got.UnderUntil;
        }
        /// <summary>The pole his jaws are driven onto: of those on his own side of the deck the nearest; if none stands there, the nearest.</summary>
        int PoleFor(float x, float y) { if (!Live) return NearestPole(x, y); int best = -1; float bd = 1e9f; for (int i = 0; i < EelFightSpec.Poles.Length; i++) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float d = Dist(x, y, p.x + 0.5f, p.y + 0.5f) + (p.x > EelFightSpec.CoreW / 2 == HomeX > EelFightSpec.CoreW / 2f ? 0f : 100f); if (d < bd) { bd = d; best = i; } } return best; }
    }
}
