// 2026-12-31 (Yan: "moves like a cockroach, fast, jumps into the walls, flies over", "have the orderly use ventilation tunnels to move around"): how the live Orderly gets about. His way is a chain of legs, each from A to B in a set time: he scuttles far faster than anybody runs and stops dead,
// runs up a wall and along it and drops off it, flies across the room on the body bag, goes into a vent and comes out of another. The host chooses the legs; where he is, how high and on what follows from the leg and the clock alone, so a friend's machine gets the leg (NetWorld.WriteRoach) and shows the same.
// Tiles, y down. Lift: tiles above the floor. With today's sprite (LiveOrderly.On off) nothing of this runs and he walks as before.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class OrderlyRoach
    {
        public enum Way : byte { Stop, Run, Up, Wall, Cling, Drop, Fly, In, Pipe, Out, Coil, Land, Wind, Cut, Rush, Stuck }
        public struct Leg { public Way Kind; public float Ax, Ay, Az, Bx, By, Bz, Born, Long; public byte Side, Hole; }          // Side: the wall he is on (0 west, 1 east, 2 north); Hole: the vent he goes into, is heading for, or comes out of
        public struct Vent { public float X, Y; public byte Side; public int Tx, Ty; public string Look; }          // X, Y: the middle of its mouth on the floor line; Side 3: a grate in the floor
        public const float Speed = 9.5f, WallSpeed = 7.5f, FlySpeed = 8.5f, PipeSpeed = 11f, High = 2.3f, FlyHigh = 2.4f, Depth = 2.6f;
        public static Leg Now; public static bool On; public static readonly List<Vent> Vents = new List<Vent>(); static readonly List<Leg> Next = new List<Leg>(); static float _x0, _y0, _x1, _y1; static int _seed; static string _zone; public static float Since;
        static float Rnd() => LiveElder.Roll(_seed += 7, 5);
        static float Rnd(float a, float b) => a + (b - a) * Rnd();

        /// <summary>The room round the theatre's mark: its walls, and the vents the map has in it.</summary>
        public static bool Room()
        {
            if (_zone == TerrainMap.ZoneId && Vents.Count > 0) return true; Vents.Clear(); _zone = TerrainMap.ZoneId; var l = OrderlyBoss.InRoom(); if (l == null) return false; _x0 = l.Value.x0; _y0 = l.Value.y0; _x1 = l.Value.x1 + 1f; _y1 = l.Value.y1 + 1f;
            for (int y = l.Value.y0; y <= l.Value.y1; y++) for (int x = l.Value.x0; x <= l.Value.x1; x++) { string k = TerrainMap.GetTile(x, y)?.Look; if (k == null || !k.StartsWith("vent_")) continue; char c = k[5]; Vents.Add(new Vent { Side = (byte)(c == 'w' ? 0 : c == 'e' ? 1 : c == 'n' ? 2 : 3), X = c == 'n' ? x + 1f : c == 'w' ? x : c == 'e' ? x + 1f : x + 0.5f, Y = c == 'n' ? y : c == 'f' ? y + 0.5f : y, Tx = x, Ty = y, Look = k }); } return true;
        }

        // ---- where he is ----
        public static float K(float now) => Now.Long <= 0f ? 1f : Mathf.Clamp01((now - Now.Born) / Now.Long);
        public static (float x, float y, float z) At(float now)
        {
            // up a wall: thrown at it, then it slows him; off it: he hangs for an instant and comes down like a weight; flying: a kick off the floor, the middle labouring on the wings, then a dive that gathers speed; landed: he skids and the floor stops him
            float k = K(now), e = Stays(Now.Kind) ? 0f : Now.Kind == Way.Up || Now.Kind == Way.Land ? 1f - (1f - k) * (1f - k) : Now.Kind == Way.Cut ? LiveGaunt.Ease(k * Now.Long / CutHits) : Now.Kind == Way.Fly && Now.Hole != Swoop ? k * (1.4f - k * (1.5f - 1.1f * k)) : k, z = Mathf.Lerp(Now.Az, Now.Bz, e); if (Now.Kind == Way.Drop) z = Now.Az * (1f - k * k * k) + (Now.Hole == Pin ? 4.6f : 2.2f) * k * (1f - k);
            if (Now.Kind == Way.Fly && Now.Hole == Swoop) z = 0.7f * Mathf.Clamp01(Mathf.Min(k * 9f, (1f - k) * 7f)) + 1.3f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(k / 0.34f)) + 0.05f * Mathf.Sin(Beat(now)); else if (Now.Kind == Way.Fly) { float up = Mathf.Clamp01(k / 0.24f), down = Mathf.Clamp01((k - 0.68f) / 0.32f); z = FlyHigh * (1f - (1f - up) * (1f - up)) * (1f - down * down) + 0.16f * Mathf.Sin(Beat(now)) * up * (1f - down); } if (Now.Kind == Way.Out) z += (Now.Side == 3 ? 1.6f : 0.8f) * Mathf.Sin(Mathf.PI * k); return (Mathf.Lerp(Now.Ax, Now.Bx, e), Mathf.Lerp(Now.Ay, Now.By, e), z);
        }
        /// <summary>Bunched up he stays where he is; B is the place he is about to leap at, so every machine sees him turn to it.</summary>
        public static (float x, float y) Ahead => (Now.Bx, Now.By);
        static bool Stays(Way k) => k == Way.Coil || k == Way.Wind || k == Way.Stuck;
        static (float x, float y, float z) EndOf(in Leg a) => Stays(a.Kind) ? (a.Ax, a.Ay, a.Az) : (a.Bx, a.By, a.Bz);
        /// <summary>The beat of his wings: five a second, up on the stroke down.</summary>
        public static float Beat(float now) => (now - Now.Born) * 31.4f;
        /// <summary>On a wall, also while he bunches up to come off it.</summary>
        public static bool Walled => Now.Kind == Way.Up || Now.Kind == Way.Wall || Now.Kind == Way.Cling || Now.Kind == Way.Coil && Now.Az > 0.5f;
        /// <summary>Nobody can see or hit him: he is in the pipes.</summary>
        public static bool Hidden => On && Now.Kind == Way.Pipe;
        public static bool Hides(ICombatant u) => Hidden && u is Mutant m && m.Db == OrderlyFrame.Def;
        public static float LiftOf(ICombatant u) => On && u is Mutant m && m.Db == OrderlyFrame.Def ? Mathf.Max(0f, At(Time.time).z) : 0f;

        // ---- the host's choices ----
        public static void Begin(Mutant u) { On = false; Next.Clear(); if (!LiveOrderly.On || !Room()) return; var (x, y) = Ballistics.Pos(u); _seed = u.X * 31 + u.Y * 17; On = true; Now = new Leg { Kind = Way.Stop, Ax = x, Ay = y, Bx = x, By = y, Born = Time.time, Long = 1.2f }; Rt.HoldSlide(u); _me = u; Fresh(Time.time); }
        public static void End() { On = false; Next.Clear(); _held = null; _mark = null; Hazards.ClearOwner(Def); }
        public static void Tick(Mutant u, Player t, float now)
        {
            if (!On || u == null) return; while (now >= Now.Born + Now.Long) { float born = Now.Born + Now.Long; if (_mark != null && (Now.Kind == Way.Wind || Now.Kind == Way.Coil)) Loose(); if (Now.Kind == Way.Cling && Now.Hole == Drip) OrderlyFrame.DripEnds(); if (Next.Count == 0 && _blow) Rested(now); if (Next.Count == 0) Plan(t, now); Now = Next[0]; Next.RemoveAt(0); Now.Born = now - born > 0.2f ? now : born; _struck = false; Begun(); } Blows(now); Put(u, now);
        }
        /// <summary>A blow is winding up or being struck: he stands where the unit is.</summary>
        public static void Rest(Mutant u, float now) { if (!On) return; var (x, y) = Ballistics.Pos(u); Now = new Leg { Kind = Way.Stop, Ax = x, Ay = y, Bx = x, By = y, Born = now, Long = 0.3f }; Next.Clear(); _held = null; if (_blow) { Hazards.ClearOwner(Def); Rested(now); } }
        /// <summary>Puts the unit where the leg has him (host and friend).</summary>
        public static void Put(Mutant u, float now) { Tables(now); var (x, y, _) = At(now); x = Mathf.Clamp(x, _x0 + 0.3f, _x1 - 0.3f); y = Mathf.Clamp(y, _y0 + 0.3f, _y1 - 0.3f); u.X = Mathf.FloorToInt(x); u.Y = Mathf.FloorToInt(y); Rt.SetOffset(u, x - u.X - 0.5f, y - u.Y - 0.5f); Rt.SetSlide(u, 0f, 0f); }          // (every frame: the walk's smoothing would draw him up to 4 tiles behind himself and let him drift on after he has landed)
        /// <summary>A leg has begun (host and friend): the grille of a vent he uses for the first time is gone.</summary>
        public static void Begun()
        {
            if (Now.Kind != Way.In && Now.Kind != Way.Out || Now.Hole >= Vents.Count) return; var v = Vents[Now.Hole]; var t = TerrainMap.GetTile(v.Tx, v.Ty); if (t == null || t.Look != v.Look) return; TerrainMap.SetTileType(v.Tx, v.Ty, t.Type, v.Look + "_open"); LiveOrderly.Torn(v.X, v.Y, v.Side);
        }

        static void Add(Way k, float bx, float by, float bz, float seconds, int side = 0, int hole = 0) { var a = Next.Count > 0 ? Next[Next.Count - 1] : Now; var (ax, ay, az) = EndOf(a); Next.Add(new Leg { Kind = k, Ax = ax, Ay = ay, Az = az, Bx = bx, By = by, Bz = bz, Long = Mathf.Max(0.05f, seconds), Side = (byte)side, Hole = (byte)hole }); }
        static (float x, float y) Last() { var (x, y, _) = EndOf(Next.Count > 0 ? Next[Next.Count - 1] : Now); return (x, y); }
        static float Far(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        static bool Inside(float x, float y) => x > _x0 + 0.9f && y > _y0 + 0.9f && x < _x1 - 0.9f && y < _y1 - 0.9f;
        /// <summary>Can he run straight there? Over low things, not through hard walls, and he stops on open floor.</summary>
        static bool Clear(float ax, float ay, float bx, float by) { float d = Far(ax, ay, bx, by); for (float s = 0f; s <= d; s += 0.3f) { int x = Mathf.FloorToInt(ax + (bx - ax) * s / Mathf.Max(0.01f, d)), y = Mathf.FloorToInt(ay + (by - ay) * s / Mathf.Max(0.01f, d)); var t = TerrainMap.GetTile(x, y); if (t == null || t.Type == TileType.Solid && TerrainMap.BlocksSight(x, y) || t.Type == TileType.HardCover && BrainBoss.CoverHp(t.Look) <= 0) return false; } return TerrainMap.CanEnterTile(Mathf.FloorToInt(bx), Mathf.FloorToInt(by)); }
        static void RunTo(float x, float y) { var (ax, ay) = Last(); Add(Way.Run, x, y, 0f, Far(ax, ay, x, y) / Speed); }
        /// <summary>A burst: one to three crooked legs round the player, never straight at them.</summary>
        static void Burst(float px, float py, int legs, float near, float far)
        {
            float way = Rnd() < 0.5f ? 1f : -1f; for (int i = 0; i < legs; i++) { var (x, y) = Last(); float a = Mathf.Atan2(y - py, x - px), bx = x, by = y; bool ok = false; for (int k = 0; k < 14 && !ok; k++) { float to = a + way * Rnd(0.5f, 1.5f) * (k > 7 ? -1f : 1f), r = Rnd(near, far); bx = px + Mathf.Cos(to) * r; by = py + Mathf.Sin(to) * r * 0.8f; ok = Inside(bx, by) && (k > 6 || !Seen(bx, by)) && Far(x, y, bx, by) > 2.2f && Far(x, y, bx, by) < 9f && Clear(x, y, bx, by); } if (ok) RunTo(bx, by); if (Rnd() < 0.35f) way = -way; }
        }
        static void Stop(float seconds) { var (x, y) = Last(); Add(Way.Stop, x, y, 0f, seconds); }
        /// <summary>He comes down: bent flat, sliding on the way he came, before he can do anything else.</summary>
        static void Land(float slide, float seconds) { var a = Next.Count > 0 ? Next[Next.Count - 1] : Now; float dx = a.Bx - a.Ax, dy = a.By - a.Ay, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), bx = a.Bx + dx / d * slide, by = a.By + dy / d * slide; if (!Inside(bx, by) || !Clear(a.Bx, a.By, bx, by)) { bx = a.Bx; by = a.By; } Add(Way.Land, bx, by, 0f, seconds); }
        static void Coil(float tx, float ty, float seconds, float z = 0f, int side = 0) => Add(Way.Coil, tx, ty, z, seconds, side);
        /// <summary>To the nearest wall, up it, along it, a stop up there, and off it at the player's side.</summary>
        static bool Climb(float px, float py, bool leap = false, bool drink = false)
        {
            var (x, y) = Last(); float dw = x - _x0, de = _x1 - x, dn = y - _y0; if (leap) { dw += 1.5f * (px - _x0); de += 1.5f * (_x1 - px); dn += 1.5f * (py - _y0); } int best = drink || dn < dw && dn < de ? 2 : dw < de ? 0 : 1, side = best; float fx = 0f, fy = 0f; bool ok = false;          // (the hive covers a good part of the walls: a few places on the best wall, then the others)
            int each = drink ? 20 : 6; for (int k = 0; k < 3 * each && !ok; k++) { side = (best + k / each) % 3; float to = Rnd(-3f, 3f) * (1f + k % each); fx = side == 0 ? _x0 + 0.45f : side == 1 ? _x1 - 0.45f : Mathf.Clamp(x + to, _x0 + 2f, _x1 - 2f); fy = side == 2 ? _y0 + 0.55f : Mathf.Clamp(y + to, _y0 + 2.5f, _y1 - 2.5f); ok = Wall(side, fx, fy) && Far(x, y, fx, fy) <= (leap || drink ? 24f : 13f) && Clear(x, y, fx, fy) && (!leap || (side == 2 ? py - fy : Mathf.Abs(px - fx)) < 12f); }
            if (!ok) return false; RunTo(fx, fy); Add(Way.Up, fx, fy, High, High / WallSpeed, side); float want = side == 2 ? px - fx : py - fy, go = Mathf.Clamp(want * (leap ? 1f : Rnd(0.7f, 1.3f)), -10f, 10f); if (Mathf.Abs(go) < 3f) go = go < 0f ? -4f : 4f;
            float gx = side == 2 ? Mathf.Clamp(fx + go, _x0 + 1.5f, _x1 - 1.5f) : fx, gy = side == 2 ? fy : Mathf.Clamp(fy + go, _y0 + 2f, _y1 - 2f), h = Rnd(1.9f, 2.7f); if (!Wall(side, gx, gy)) { gx = fx; gy = fy; } Add(Way.Wall, gx, gy, h, Mathf.Max(0.2f, Far(fx, fy, gx, gy) / WallSpeed), side); if (leap) { if (Far(gx, gy, px, py) > 12.5f) { Next.Clear(); return false; } Add(Way.Cling, gx, gy, h, 0.45f, side); Add(Way.Coil, px, py, h, 0.75f, side, Leap); return true; } if (drink) { h = side == 2 ? 2.3f : 3.0f; Add(Way.Up, gx, gy, h, 0.18f, side); Add(Way.Cling, gx, gy, h, SipLong, side, Drip); Add(Way.Cling, gx, gy, h, 0.3f, side); } Add(Way.Cling, gx, gy, h, Rnd(0.4f, 0.9f), side);
            for (int k = 0; k < 16; k++) { float a = Rnd(0f, 6.283f), r = Rnd(2.6f, 5f), bx = px + Mathf.Cos(a) * r, by = py + Mathf.Sin(a) * r; if (!Inside(bx, by) || Far(gx, gy, bx, by) > 9f || Far(gx, gy, bx, by) < 2f || !TerrainMap.CanEnterTile(Mathf.FloorToInt(bx), Mathf.FloorToInt(by))) continue; Coil(bx, by, 0.26f, h, side); Add(Way.Drop, bx, by, 0f, 0.36f + 0.03f * Far(gx, gy, bx, by)); Land(0.8f, 0.5f); return true; } var off = side == 0 ? (gx + 2.5f, gy) : side == 1 ? (gx - 2.5f, gy) : (gx, gy + 2.5f); Coil(off.Item1, off.Item2, 0.26f, h, side); Add(Way.Drop, off.Item1, off.Item2, 0f, 0.42f); Land(0.8f, 0.5f); return true;
        }
        /// <summary>Is there wall to hang on (not a door or a gap)?</summary>
        static bool Wall(int side, float x, float y) { var t = side == 2 ? TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(_y0) - 1) : TerrainMap.GetTile(side == 0 ? Mathf.FloorToInt(_x0) - 1 : Mathf.FloorToInt(_x1), Mathf.FloorToInt(y)); return t != null && t.Type == TileType.Solid; }
        static bool Flies(float px, float py) { var (x, y) = Last(); for (int k = 0; k < 14; k++) { float a = Mathf.Atan2(py - y, px - x) + Rnd(-0.5f, 0.5f), r = Rnd(8f, 15f), bx = x + Mathf.Cos(a) * r, by = y + Mathf.Sin(a) * r * 0.8f; if (!Inside(bx, by) || !TerrainMap.CanEnterTile(Mathf.FloorToInt(bx), Mathf.FloorToInt(by))) continue; Coil(bx, by, 0.34f); Add(Way.Fly, bx, by, 0f, r / FlySpeed + 0.35f); Land(1.7f, 0.55f); return true; } return false; }
        /// <summary>Into the nearest vent he can run to, through the pipes, and out of one that is near the player but not where they look for him.</summary>
        static bool Pipes(float px, float py)
        {
            var (x, y) = Last(); int a = -1; float bd = 15f; for (int i = 0; i < Vents.Count; i++) { var (mx, my) = Mouth(i, 1.6f); float d = Far(x, y, mx, my); if (d < bd && Clear(x, y, mx, my)) { bd = d; a = i; } } if (a < 0) return false; int b = -1; float best = -1e9f; for (int i = 0; i < Vents.Count; i++) { if (i == a) continue; float d = Far(Vents[i].X, Vents[i].Y, px, py), s = -Mathf.Abs(d - 6f) + 4f * Rnd(); if (s > best) { best = s; b = i; } }
            var (ix, iy) = Mouth(a, 1.6f); if (Far(x, y, ix, iy) > 0.3f) RunTo(ix, iy); var v = Vents[a]; var w = Vents[b]; var (jx, jy) = Mouth(a, -1.2f); Add(Way.In, jx, jy, v.Side == 3 ? -Depth : 0f, 0.42f, v.Side, a); Add(Way.Pipe, w.X, w.Y, 0f, Mathf.Min(2.4f, 0.5f + (Mathf.Abs(v.X - w.X) + Mathf.Abs(v.Y - w.Y)) / PipeSpeed), w.Side, b); var (kx, ky) = Mouth(b, -1.2f); var c = Next[Next.Count - 1]; c.Bx = kx; c.By = ky; c.Bz = w.Side == 3 ? -Depth : 0f; Next[Next.Count - 1] = c; var (ox, oy) = Mouth(b, 2.0f); Add(Way.Out, ox, oy, 0f, 0.36f, w.Side, b); Land(0.6f, 0.34f); return true;
        }
        /// <summary>A place `d` tiles out of a vent's mouth into the room (below nothing: inside).</summary>
        public static (float x, float y) Mouth(int i, float d) { var v = Vents[i]; return v.Side == 0 ? (v.X + d, v.Y) : v.Side == 1 ? (v.X - d, v.Y) : v.Side == 2 ? (v.X, v.Y + d) : d > 0f ? (v.X, v.Y + d * 0.8f) : (v.X, v.Y); }
        static string _was;
        static void Plan(Player t, float now)
        {
            if (Blow(now)) { _blow = true; return; } var (px, py) = t != null ? Ballistics.Pos(t) : ((_x0 + _x1) / 2f, (_y0 + _y1) / 2f); int phase = OrderlyFrame.Shown?.Phase ?? 0; float r = Rnd(); string did = "run"; bool ok = false;
            if (r < 0.26f && _was != "pipe") { ok = Pipes(px, py); did = "pipe"; } else if (r < 0.50f && _was != "wall") { ok = Climb(px, py); did = "wall"; } else if (r < 0.62f && _was != "fly") { ok = Flies(px, py); did = "fly"; }
            if (!ok) { did = "run"; Burst(px, py, 1 + (int)(Rnd() * 2.99f), 3.5f, 8f); } _was = did; Stop(phase >= 3 ? Rnd(0.25f, 0.5f) : Rnd(0.45f, 1.1f));
        }
        // ---- the friend's side ----
        public static void Set(Leg l, bool on) { bool other = l.Kind != Now.Kind || l.Hole != Now.Hole || !Stays(l.Kind) && Mathf.Abs(l.Bx - Now.Bx) + Mathf.Abs(l.By - Now.By) > 0.3f || Mathf.Abs(l.Born - Now.Born) > 0.25f; if (on && !Room()) return; if (on && !other) { l.Born = Now.Born + (l.Born - Now.Born) * 0.2f; } On = on; Now = l; if (on && other) Begun(); }
        /// <summary>For the checks: what is wrong with a vent for him (null: nothing): he must be able to stand before it, to run up to it, and to land 2 tiles out of it.</summary>
        public static string VentFault(int i) { var v = Vents[i]; var (x, y) = Mouth(i, 1.6f); var (ox, oy) = Mouth(i, 2f); if (!Inside(x, y) || !TerrainMap.CanEnterTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y))) return "nowhere to stand before it"; if (!TerrainMap.CanEnterTile(Mathf.FloorToInt(ox), Mathf.FloorToInt(oy))) return "nowhere to land"; int free = 0; for (int k = 0; k < 16; k++) { float a = k * 0.3927f; if (Clear(x + Mathf.Cos(a) * 5f, y + Mathf.Sin(a) * 5f, x, y) && Inside(x + Mathf.Cos(a) * 5f, y + Mathf.Sin(a) * 5f)) free++; } return free < 3 ? $"only {free} of 16 ways to run up to it" : null; }
        public static void ForTest(int seed) { _seed = seed; _was = null; Next.Clear(); }
        public static void ForTest(bool blows) { if (!blows) _nextBlow = Time.time + 9f; }
        public static void Force(string what, Player t) { Next.Clear(); var (px, py) = Ballistics.Pos(t); if (what == "pipe") Pipes(px, py); else if (what == "wall") Climb(px, py); else if (what == "fly") Flies(px, py); else if (what == "run") Burst(px, py, 3, 3.5f, 8f); else if (what == "drip") { _nextBlow = 1e9f; if (Climb(_x0 + _x1 - Now.Bx, Now.By, false, true)) { _blow = true; Now.Long = 0f; return; } } else { _prey = t; byte b = (byte)(what == "pin" ? Pin : what == "pass" ? Pass : what == "combo" ? Combo : what == "leap" ? Leap : what == "swoop" ? Swoop : Rail); Hazards.ClearOwner(Def); _mark = null; _nextBlow = 1e9f; if (Setup(b, px, py)) { _blow = true; Now.Long = 0f; return; } } Stop(0.7f); Now.Long = 0f; }
    }
}
