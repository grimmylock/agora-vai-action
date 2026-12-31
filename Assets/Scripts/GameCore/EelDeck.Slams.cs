// 2026-12-31 (Yan: "copying the sprite attacks from the eel doesn't look good, we need to make it fit the new model ... it slams around, keep the tail grab and bite-parry", "the eel needs to interact with the environment, the power pole scenes and stuff"):
// the live eel's own fight. Everything is a blow of his body: he stands out of the water on one side of the deck and FALLS across it with his whole neck, one to three times ("fall"); lays the neck down and SWEEPS the deck until a pole stops him ("sweep");
// the tail comes up on another side and GRABS ("grab"); behind the shield he BITES (EelDeck.BiteTick, the parry), and pinned at a pole his jaws lock on it, he tears it out and HURLS it ("hurl"). A pole in the way of a fall or a sweep stops it and shocks him: he
// lies longer. Between blows he swims, under the deck too, to the side he comes from next. With today's sprites (LiveEel.On off) the old attacks stay.
// Measures: the deck's tiles; the floor is seen at a slant, so distances across it count y double, like his body (Far).
using System;
using System.Collections.Generic;

namespace GameCore
{
    public sealed partial class EelDeck
    {
        public static bool Live => LiveEel.On;
        public const float Out = 3.6f, AimLock = 0.80f, HeadHalf = 2.1f, SweepReach = 14.5f, Longest = 21f, SwimSpeed = 15f, Fine = 32f, GrabReach = 1.3f, PoleReach = 1.7f, Shocked = 3.4f, DragSpeed = 7f, BodyHalf = 1.5f;
        const float BodyDmg = 28f, SweepDmg = 25f, PoleDmg = 35f;
        Tell _plan; int _bagOf; readonly List<string> _bag = new List<string>(); float _nearX = 10.5f, _nearY = 6.5f;

        /// <summary>Where he (or his tail) comes out of the water: side 0 west, 1 east, 2 north, 3 south, `at` along it.</summary>
        public static (float x, float y) Gate(int side, float at) => side == 0 ? (-Out, at) : side == 1 ? (EelFightSpec.CoreW + Out, at) : side == 2 ? (at, -3.4f) : (at, EelFightSpec.CoreH + 3.6f);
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
            for (int i = 0; i < EelFightSpec.Poles.Length; i++) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float off = OffLane(p.x + 0.5f, p.y + 0.5f, rx, ry, x, y, out float a); if (off < 1.3f && a > 2f && a - 1.4f < len) { len = a - 1.4f; hit = i; } }
            return (rx + dx * len, ry + dy * len * 0.5f, hit);
        }
        /// <summary>The tip of the sweeping neck at an angle from straight in (radians, clockwise on the map).</summary>
        public static (float x, float y) SweepTip(int side, float rx, float ry, float angle) { float w = side == 1 ? -1f : 1f; return (rx + w * SweepReach * (float)Math.Cos(angle), ry + SweepReach * (float)Math.Sin(angle) * 0.5f); }

        /// <summary>His neck as it lies or sweeps on the deck now: from the gate to the head. False: he is not on the deck.</summary>
        public bool Lane(float now, out float x, out float y)
        {
            x = LastSlamX; y = LastSlamY; if (!Live || Dead || Pinned) return false; if (Cur != null && Cur.Kind == "sweep" && now >= Cur.Hit) { (x, y) = SweepTip(Cur.Side, HomeX, HomeYNow, Cur.Centre / Fine); return true; } return HeadUp(now);
        }
        /// <summary>How long what fell lies there.</summary>
        public float Lies => LastSlamKind == 5 ? Shocked : EelFightSpec.Expose;

        static bool Stands(DeckPlayer p) => !p.Dead && !p.Dragged;
        DeckPlayer Prey(IList<DeckPlayer> ps, int id) { DeckPlayer any = null; float bd = 1e9f; foreach (var p in ps) { if (!Stands(p)) continue; if (p.Id == id) return p; float d = Far(p.X, p.Y, HomeX, HomeYNow); if (d < bd) { bd = d; any = p; } } return any; }

        /// <summary>What he does next and from where, chosen while he still lies there, so that he can swim to it.</summary>
        void Choose(DeckPlayer t)
        {
            bool fresh = Phase != _bagOf; if (fresh || _bag.Count == 0) { _bagOf = Phase; _bag.Clear(); _bag.Add("fall"); if (Phase >= 2) { _bag.Add("sweep"); _bag.Add("grab"); } if (Phase >= 3) { _bag.Add("whole"); _bag.Add("fall"); } for (int i = _bag.Count - 1; i > 0; i--) { int j = R.Next(i + 1); (_bag[i], _bag[j]) = (_bag[j], _bag[i]); } if (fresh && Phase > 1) _bag.Insert(0, Phase == 2 ? "sweep" : Phase == 3 ? "whole" : "grab"); }          // (a new stretch of the fight opens with its new blow)
            float up = Shielded ? Now - _heldAt : 0f; string k; if (up > 14f || up > 7f && R.Next(2) == 0) k = "bite"; else { k = _bag[0]; _bag.RemoveAt(0); }          // behind the shield he fights on a while, then he bites: the chance to parry
            int near = t.X > EelFightSpec.CoreW / 2f ? 1 : 0; var c = new Tell { Kind = k, Who = t.Id, Side = near, X = t.X, Y = t.Y };
            if (k == "grab")
            {
                float bd = 13f; int side = -1; for (int s = 0; s < 4; s++) { float at = At(s, s < 2 ? t.Y : t.X); var g = Gate(s, at); float d = Far(g.x, g.y, t.X, t.Y) + 2f * (float)R.NextDouble(); if (d < bd) { bd = d; side = s; c.Centre = at; } }
                if (side < 0) k = c.Kind = "fall"; else { c.Side = side; _plan = c; c.X = HomeX; c.Y = HomeYNow; var g = Gate(side, c.Centre); if (Far(g.x, g.y, HomeX, HomeYNow) < 16f) (c.X, c.Y) = Gate(side == 0 ? 1 : 0, side < 2 ? t.Y > 6.5f ? 3.5f : 9.5f : 6.5f); return; }          // (the head stays where it is, unless the tail comes up beside it: then it goes to the other side)
            }
            if (k == "sweep") { c.Centre = Math.Max(4.5f, Math.Min(8.5f, t.Y)); var g = Gate(near, c.Centre); if (Far(g.x, g.y, t.X, t.Y) > SweepReach + 1f || !Arc(near, g.x, g.y, t, c)) { k = c.Kind = "fall"; if (_bag.Count > 0) _bag.Add("sweep"); } }
            if (k == "fall")
            {   // any side he reaches the player from; seldom one with a pole between them
                float best = -1f; for (int s = 0; s < 4; s++) { float at = At(s, (s < 2 ? t.Y : t.X) + 6f * (float)(R.NextDouble() - 0.5)); var g = Gate(s, at); if (Far(g.x, g.y, t.X, t.Y) > Longest) continue; float hx = HomeX, hy = HomeYNow; HomeX = g.x; HomeYNow = g.y; bool shut = Lands(t.X, t.Y, false).pole >= 0; HomeX = hx; HomeYNow = hy; float w = (float)R.NextDouble() * (shut ? 0.35f : 1f); if (w > best) { best = w; c.Side = s; c.Centre = at; } }
                if (best < 0f) { c.Side = near; c.Centre = At(near, t.Y); }
            }
            else if (k != "sweep") c.Centre = k == "whole" ? Math.Max(4.6f, Math.Min(8.4f, t.Y)) : At(near, t.Y);          // (the whole length of him: between the poles)
            (c.X, c.Y) = Gate(c.Side, c.Centre); _plan = c;
        }
        /// <summary>A place along a side that is open water (the gantry stands in the middle of the north).</summary>
        static float At(int side, float v) { if (side < 2) return Math.Max(1.5f, Math.Min(EelFightSpec.CoreH - 1.5f, v)); v = Math.Max(1f, Math.Min(EelFightSpec.CoreW - 1f, v)); return side == 2 && v > 7f && v < 14f ? v < 10.5f ? 7f : 14f : v; }
        /// <summary>From where to where the neck can sweep: between the poles that stand, starting at the end farther from the player. False: too narrow, or he is behind a pole.</summary>
        public bool Arc(int side, float rx, float ry, DeckPlayer t, Tell c)
        {
            float lo = -0.92f, hi = 0.92f, w = side == 1 ? -1f : 1f, me = (float)Math.Atan2((t.Y - ry) * 2f, (t.X - rx) * w); int pl = -1, ph = -1; for (int i = 0; i < EelFightSpec.Poles.Length; i++)
            { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float dx = (p.x + 0.5f - rx) * w, dy = (p.y + 0.5f - ry) * 2f, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > SweepReach + 1f || dx < 0f) continue; float a = (float)Math.Atan2(dy, dx), room = 1.4f / d; if (a < 0f && a + room > lo) { lo = a + room; pl = i; } if (a >= 0f && a - room < hi) { hi = a - room; ph = i; } }
            if (hi - lo < 0.9f || me < lo - 0.1f || me > hi + 0.1f) return false; bool down = me > (lo + hi) / 2f; c.X = (down ? lo : hi) * Fine; c.Y = (down ? hi : lo) * Fine; c.Pole = down ? ph : pl; return c.Pole >= 0 || Math.Abs(c.Y / Fine - me) > 1.0f;
        }          // (last test: with no pole to stop it he would be swept into the corner)
        /// <summary>Seconds between the first sign of a blow and the blow.</summary>
        public static float Warns(string kind) => kind == "whole" ? 2.0f : kind == "sweep" ? 1.6f : 1.7f;
        float Rest => Phase <= 1 ? 1.0f : Phase == 2 ? 0.7f : Phase == 3 ? 0.4f : 0.2f;

        void LiveTick(float dt, IList<DeckPlayer> ps, float now)
        {
            var c = Cur; if (c == null)
            {
                if (HeadUp(now) || now - LastSlamAt < Lies + 0.7f && (LastSlamKind == 1 || LastSlamKind == 5)) return; var t = Prey(ps, _plan?.Who ?? -1); if (t == null) return; if (_plan != null && _plan.Kind == "bite" && !Shielded) _plan = null; if (_plan == null) Choose(R.Next(3) == 0 ? t : Prey(ps, -1));
                float dx = _plan.X - HomeX, dy = _plan.Y - HomeYNow, d = Dist(dx, dy, 0f, 0f), step = SwimSpeed * dt; if (_plan.Kind != "sweep") { if (d > step) { HomeX += dx / d * step; HomeYNow += dy / d * step; return; } HomeX = _plan.X; HomeYNow = _plan.Y; }
                else { var g = Gate(_plan.Side, _plan.Centre); dx = g.x - HomeX; dy = g.y - HomeYNow; d = Dist(dx, dy, 0f, 0f); if (d > step) { HomeX += dx / d * step; HomeYNow += dy / d * step; return; } HomeX = g.x; HomeYNow = g.y; }
                HomeSide = HomeX > EelFightSpec.CoreW / 2f ? 1 : -1; if (now < NextAttack) return; c = Cur = _plan; _plan = null; c.Start = now; c.Pole = c.Kind == "sweep" ? c.Pole : -1; bitten.Clear();
                if (c.Kind == "sweep") { if (!Arc(c.Side, HomeX, HomeYNow, t, c)) { c.Kind = "fall"; } else { c.Hit = now + Warns("sweep"); c.Centre = c.X; } }          // (he may have gone behind a pole since)
                if (c.Kind == "fall" || c.Kind == "whole") { c.Hits = c.Kind == "whole" || Phase < 2 ? 1 : Phase == 2 ? 1 + R.Next(2) : 2 + R.Next(2); c.Hit = now + Warns(c.Kind); }
                if (c.Kind == "grab") { c.X = t.X; c.Y = t.Y; c.Hit = now + Warns("grab"); c.SerpPhase = 0f; } if (c.Kind == "bite") { c.Side = 0; c.Who = t.Id; c.X = t.X; c.Y = t.Y; c.Hit = now + BiteTell; }
                Events.Add(new Ev("tell:" + c.Kind) { X = c.X, Y = c.Y }); return;
            }
            switch (c.Kind)
            {
                case "bite": BiteTick(dt, ps, now); if (Cur == null) NextAttack = now + EelFightSpec.Expose + Rest; return;
                case "fall": case "whole":
                    if (now < c.Hit - AimLock) { var t = Prey(ps, c.Who); if (t != null) (c.X, c.Y, c.Pole) = Lands(t.X, t.Y, c.Kind == "whole"); }          // he turns with his prey until just before he comes down
                    if (now < c.Hit) return; Blow(ps, c.X, c.Y, now, "head", "crush", BodyDmg); Down(c, c.X, c.Y, c.Pole >= 0 ? 5 : 1, now); if (c.Pole >= 0) { Cur = null; return; }
                    if (++c.Done < c.Hits) { c.Start = now; c.Hit = now + 1.35f; bitten.Clear(); var t = Prey(ps, -1); if (t != null) c.Who = t.Id; Events.Add(new Ev("tell:fall") { X = c.X, Y = c.Y }); return; }
                    Cur = null; return;
                case "sweep":
                    if (now < c.Hit) return; float span = (c.Y - c.X) / Fine, takes = Math.Abs(span) / 1.05f + 0.25f, u = Math.Min(1f, (now - c.Hit) / takes); c.Centre = c.X + (c.Y - c.X) * u * (0.45f + 0.55f * u); { var (x, y) = SweepTip(c.Side, HomeX, HomeYNow, c.Centre / Fine); Blow(ps, x, y, now, "sweep", "sweep", SweepDmg); if (u >= 1f) { Down(c, x, y, c.Pole >= 0 && PoleBlocked(EelFightSpec.Poles[c.Pole].x, EelFightSpec.Poles[c.Pole].y) ? 5 : 1, now); Cur = null; } } return;
                case "grab": Grab(ps, c, now); return;
                case "hurl":
                    if (now < c.Hit - 0.9f) { var t = Prey(ps, c.Who); if (t != null) { c.X = t.X; c.Y = t.Y; } } if (now < c.Hit) return;
                    foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < PoleReach) Hurt(p, PoleDmg, "pole", now); Down(c, c.X, c.Y, 4, now); { int x = Math.Max(0, Math.Min(EelFightSpec.CoreW - 1, (int)c.X)), y = Math.Max(0, Math.Min(EelFightSpec.CoreH - 1, (int)c.Y)); Hazards.Add((x, y, now + EelFightSpec.CableLife * 0.6f, true)); } Cur = null; NextAttack = now + 0.6f + Rest; return;
                default: Cur = null; return;          // (an old attack, when the switch is thrown in the middle of it)
            }
        }
        void Down(Tell c, float x, float y, int kind, float now) { LastSlamAt = now; LastSlamX = x; LastSlamY = y; LastSlamKind = kind; if (kind == 5 && c.Pole >= 0) { var p = EelFightSpec.Poles[c.Pole]; Events.Add(new Ev("polehit") { X = p.x, Y = p.y }); } Events.Add(new Ev("slam") { X = x, Y = y }); NextAttack = now + Lies + 0.7f + Rest; }
        /// <summary>His neck comes down (or passes) here: everybody under it once, unless he is diving over a sweep.</summary>
        void Blow(IList<DeckPlayer> ps, float x, float y, float now, string head, string body, float dmg)
        {
            foreach (var p in ps) { if (!Stands(p) || bitten.Contains(p.Id) || p.Leaps && head == "sweep") continue; float off = OffLane(p.X, p.Y, HomeX, HomeYNow, x, y, out float a), len = Far(HomeX, HomeYNow, x, y); if (Far(p.X, p.Y, x, y) < HeadHalf) Hurt(p, head == "sweep" ? dmg : HeadDmg, head, now); else if (off < BodyHalf && a > 0f && a < len) Hurt(p, dmg, body, now); else continue; bitten.Add(p.Id); }
        }
        /// <summary>The tail: it hangs over its prey (SerpPhase 0), stops following (1), lashes down; whom it catches it winds round and drags into the water (2), and throws back.</summary>
        void Grab(IList<DeckPlayer> ps, Tell c, float now)
        {
            if (c.SerpPhase >= 2f) { DeckPlayer who = null; foreach (var p in ps) if (p.Id == c.Who) who = p; if (who != null && who.Dragged && !who.Flies) { c.X = who.X; c.Y = who.Y; } if (who != null && who.Dragged) return; Cur = null; NextAttack = now + 0.5f + Rest; return; }
            if (now < c.Hit - AimLock) { var t = Prey(ps, c.Who); if (t != null) { c.Who = t.Id; var g = Gate(c.Side, c.Centre); float d = Far(g.x, g.y, t.X, t.Y), k = Math.Min(1f, 13f / Math.Max(0.1f, d)); c.X = g.x + (t.X - g.x) * k; c.Y = g.y + (t.Y - g.y) * k; } return; }
            c.SerpPhase = 1f; if (now < c.Hit) return; DeckPlayer got = null; float bd = GrabReach; foreach (var p in ps) { float d = Dist(p.X, p.Y, c.X, c.Y); if (Stands(p) && now >= p.SafeUntil && d < bd) { bd = d; got = p; } }
            if (got == null) { Down(c, c.X, c.Y, 2, now); Cur = null; return; }
            Hurt(got, TailDmg, "tail", now); if (got.Dead) { Cur = null; NextAttack = now + Rest; return; } Drag(got, now); var to = Gate(c.Side, c.Centre); got.DragToX = Math.Max(-2.8f, Math.Min(EelFightSpec.CoreW + 2.8f, to.x)); got.DragToY = Math.Max(-2.8f, Math.Min(EelFightSpec.CoreH + 2.8f, to.y)); got.UnderUntil = now + 1.5f + Dist(got.X, got.Y, got.DragToX, got.DragToY) / DragSpeed; got.SafeUntil = got.UnderUntil + ThrownSafe; c.Who = got.Id; c.SerpPhase = 2f; c.Start = now; c.Hit = got.UnderUntil;
        }
        /// <summary>The pole his jaws are driven onto: of those on his own side of the deck the nearest; if none stands there, the nearest.</summary>
        int PoleFor(float x, float y) { if (!Live) return NearestPole(x, y); int best = -1; float bd = 1e9f; for (int i = 0; i < EelFightSpec.Poles.Length; i++) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float d = Dist(x, y, p.x + 0.5f, p.y + 0.5f) + (p.x > EelFightSpec.CoreW / 2 == HomeX > EelFightSpec.CoreW / 2f ? 0f : 100f); if (d < bd) { bd = d; best = i; } } return best; }
    }
}
