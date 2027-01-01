// 2027-01-01 (Yan: "build the pipe mouth attacks and the tail whip"), the live eel's rules:
//  PIPES  he goes through the wall under the water and shoots out of one of the two mouths in the north wall, straight down the deck; back in, and out of the mouth nearer to somebody. Each lunge can be parried; a standing pole in his way stops and shocks him; after the last he lies open.
//  WHIP   the tail lies down on the deck on the west or east side and sweeps it low, as far as a standing pole lets it: dive over it, or stand behind the pole. Late in the fight it comes back once.
using System;
using System.Collections.Generic;

namespace GameCore
{
    public sealed partial class EelDeck
    {
        public const float PipeY = -6.2f, PipeWest = 4.5f, PipeEast = 16.5f, PipeReach = 30f, PipeLock = 0.8f, PipeGap = 1.75f, WhipReach = 14.5f, WhipHalf = 0.55f, WhipTurn = 2.3f, WhipBack = 1.1f; const float WhipDmg = 20f, PipeDmg = 28f; int _quick, _putOff;
        /// <summary>He is behind the north wall: what there is of him comes out of a mouth.</summary>
        public bool InPipe => HomeYNow < -5f;
        static float PipeFor(float x) => x < (PipeWest + PipeEast) * 0.5f ? PipeWest : PipeEast;
        /// <summary>Where a lunge ends: on its prey, or as far as he reaches, or at the first pole that stands in the way.</summary>
        (float x, float y, int pole) Lunges(DeckPlayer t)
        {
            float dx = t.X - HomeX, dy = (Math.Max(1f, t.Y) - HomeYNow) * 2f, l = (float)Math.Sqrt(dx * dx + dy * dy), len = Math.Min(PipeReach, l + 0.6f); int hit = -1; dx /= l; dy /= l;
            for (int i = 0; i < EelFightSpec.Poles.Length; i++) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; float px = p.x + 0.5f, py = p.y + 0.5f, a = (px - HomeX) * dx + (py - HomeYNow) * 2f * dy; if (a < 2f || a - 1.4f > len || GameCore.Hazards.SegDist(px, py, HomeX, HomeYNow, HomeX + dx * 40f, HomeYNow + dy * 20f) > 0.8f) continue; len = a - 1.4f; hit = i; }
            return (HomeX + dx * len, HomeYNow + dy * len * 0.5f, hit);
        }
        void Pipes(IList<DeckPlayer> ps, Tell c, float now)
        {
            if (now < c.Hit - PipeLock) { var t = Prey(ps, c.Who); if (t != null) { c.Who = t.Id; (c.X, c.Y, c.Pole) = Lunges(t); } return; } if (now < c.Hit) return;
            foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < StrikeHalf + 0.5f && p.PressAt >= c.Hit - ParryWindow && p.PressAt <= now) { p.PressAt = -99f; Events.Add(new Ev("deflect") { Who = p.Id, X = c.X, Y = c.Y }); Down(c, c.X, c.Y, 1, now); Cur = null; return; }
            bitten.Clear(); Blow(ps, c.X, c.Y, now, "head", "crush", PipeDmg); if (c.Pole >= 0 || ++c.Done >= c.Hits) { Down(c, c.X, c.Y, c.Pole >= 0 ? 5 : 1, now); Cur = null; return; }
            Events.Add(new Ev("snap") { X = c.X, Y = c.Y }); c.Start = now; c.Hit = now + PipeGap; var q = Prey(ps, R.Next(2) == 0 ? c.Who : -1); if (q != null) { c.Who = q.Id; HomeX = R.Next(4) == 0 ? PipeWest + PipeEast - HomeX : PipeFor(q.X); (c.X, c.Y, c.Pole) = Lunges(q); } Events.Add(new Ev("tell:pipes") { X = c.X, Y = c.Y });
        }

        /// <summary>The tail's end at an angle from straight in.</summary>
        public static (float x, float y) WhipTip(int side, float at, float angle, float reach = WhipReach) { var g = Gate(side, at); return (g.x + (side == 1 ? -1f : 1f) * reach * (float)Math.Cos(angle), g.y + reach * (float)Math.Sin(angle)); }
        static float WhipTakes(Tell c) => 0.05f + Math.Abs(c.Y - c.X) / Fine / WhipTurn;
        /// <summary>The angle the tail lies at now.</summary>
        public static float WhipAngle(Tell c, float now) { float u = Math.Min(1f, Math.Max(0f, (now - c.Hit) / WhipTakes(c))); return (c.X + (c.Y - c.X) * u) / Fine; }
        /// <summary>From where to where it can sweep: between the poles that stand, begun at the end farther from the player. False: too narrow, or he stands out of its reach or close behind a pole.</summary>
        public bool Fanned(Tell c, DeckPlayer t)
        {
            var g = Gate(c.Side, c.Centre); float lo = -0.72f, hi = 0.72f, w = c.Side == 1 ? -1f : 1f, me = (float)Math.Atan2(t.Y - g.y, (t.X - g.x) * w); if (Dist(t.X, t.Y, g.x, g.y) > WhipReach - 0.5f) return false;
            foreach (var p in EelFightSpec.Poles) { if (!PoleBlocked(p.x, p.y)) continue; float dx = (p.x + 0.5f - g.x) * w, dy = p.y + 0.5f - g.y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > WhipReach) continue; float a = (float)Math.Atan2(dy, dx), room = (WhipHalf + 0.35f) / d; if (a < me) lo = Math.Max(lo, a + room); else hi = Math.Min(hi, a - room); }
            if (hi - lo < 0.45f || me < lo || me > hi) return false; bool down = me > (lo + hi) * 0.5f; c.X = (down ? lo : hi) * Fine; c.Y = (down ? hi : lo) * Fine; return true;
        }
        void Whip(IList<DeckPlayer> ps, Tell c, float dt, float now)
        {
            if (now < c.Hit) return; var g = Gate(c.Side, c.Centre); float a = WhipAngle(c, now), was = WhipAngle(c, now - dt), lo = Math.Min(a, was), hi = Math.Max(a, was), w = c.Side == 1 ? -1f : 1f;
            foreach (var p in ps) { if (!Stands(p) || p.Leaps || bitten.Contains(p.Id)) continue; float dx = (p.X - g.x) * w, dy = p.Y - g.y, d = Dist(dx, dy, 0f, 0f), at = (float)Math.Atan2(dy, dx), room = (WhipHalf + Foot * 0.5f) / Math.Max(1f, d); if (d > WhipReach + 0.3f || at < lo - room || at > hi + room) continue; Hurt(p, WhipDmg, "whip", now); bitten.Add(p.Id); }
            if (now < c.Hit + WhipTakes(c)) return; if (++c.Done < c.Hits) { (c.X, c.Y) = (c.Y, c.X); c.Start = now; c.Hit = now + WhipBack; bitten.Clear(); Events.Add(new Ev("tell:whip")); return; }
            var (x, y) = WhipTip(c.Side, c.Centre, a); Down(c, x, y, 2, now); Cur = null;
        }
    }
}
