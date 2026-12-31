// THE BULLET KIT (2026-12-15, boss remake step 1: project files boss_rework/BRIEF_BULLET_KIT.md, BOSS_REMAKE_ASSESSMENT_2026-12-15.md section 5).
// What every remade mutant boss shoots. Lifted from BrainBoss.Act/FlyOrbs (BrainBoss.cs itself is untouched: it stays the reference).
// A bullet is a pure function of time from its pattern's spawn event (Pos): origin, angle, speed, acceleration, turn, wave, an optional hold
// (hanging or circling before it lets go) and a life. Walls, doors and cover stop it (the brain's test, Blocks), checked on a fixed grid of
// times from its birth (Step) so every machine stops it at the same moment whatever its frame rate.
// A pattern is ONE event: {seq, pattern, start, origin, angle, target, seed, phase, look} (29 bytes on the wire: floats, so host and client expand exactly the same numbers). Expand turns it into bullets
// with its own seeded random, so host and clients make the same bullets. Co-op: the host emits; the snapshot carries the events of the last
// ResendFor seconds (NetWorld.WriteBullets); a client expands them itself and fast-forwards by the event's age. HITS ARE THE HOST'S: player
// bodies are simulated on the host (Net.OnSnapshot only places them), so the host has the true position; a bullet that hits sends a Pop event
// so it vanishes on every screen. Cover that the frame's pulse wears (Pulse) is an event too: both sides apply the same wear.
// Pooled structs, no allocation per bullet per frame (perf rules 1 and 3). Pure logic, no Unity types except Time/Mathf/Random: the harness runs it.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public enum Pat : byte { Ring = 1, GapRing, Fan, Spiral, Wave, Split, Orbit, Close, Rain, Laser, Pulse, Curtain, Spores, Curl, Slick, Hose, Cross, Rake, Fall, Pop = 255 }

    public struct Bullet
    {
        public int Id;                                   // seq * 4096 + n * 16 + child (n < 256 per event, child < 15)
        public float Born;                               // local clock: it exists (holding or flying) from here
        public float Ox, Oy, Ang, Speed, Acc, Turn, WaveA, WaveF;
        public float Hold, OrbitR, OrbitW, Tx, Ty;       // Hold > 0: it hangs at Ox,Oy + OrbitR at Ang (turning OrbitW deg/s) until Hold, then flies (at Tx,Ty when Aimed)
        public float Life, Radius, SplitSpeed;           // Life: seconds after it lets go. At the end of its life it splits into SplitN shards (if any)
        public byte Kind, Look, SplitN; public bool Aimed, Dead, Landed;
        public int Checked, Worn;                        // wall test grid points done; seconds of acid the cover under a Pool has had
        public float Next;                               // host: a Pool's next tick of damage
    }

    public struct PatternEvent { public int Seq, PopId; public Pat Pattern; public float Start, Ox, Oy, Angle, Tx, Ty; public ushort Seed; public byte Phase, Look; }

    public static class BulletKit
    {
        public const byte Blood = 3;                                                                            // Look 3 (the Orderly): red slashes and blood; its hits make you bleed
        public const byte Orb = 0, Bolt = 1, Shard = 2, Drop = 3, Spore = 4, Puddle = 5, Stone = 6;                     // kinds (how it hurts); Look is the boss's skin for the view
        public static readonly int[] KindDamage = { 100, 130, 90, 170, 100, 55, 170 };
        public const float Step = 1f / 30f, Grace = 0.25f, ResendFor = 1.0f, HitR = 0.3f;
        public const float PulseSpeed = 8f, PulseReach = 16f; public const int PulseDamage = 150, PulseCover = 3, LaserDamage = 120;
        public const float PoolR = 1.35f, PoolFor = 7f, PoolTick = 0.7f, SlickFlight = 1.4f; public const int PoolSplash = 110;      // a Puddle (the Elder's Slick): the puddle's radius, how long it lies, its damage tick
        public const int Cap = 1024, NetCap = 16;

        public static readonly Bullet[] Pool = new Bullet[Cap];
        public static int Count;
        public struct Wave { public float X, Y, Start, Done; public int Wear; public List<Player> Struck; }          // Struck: hit once each (2026-12-31: it threw you back 1.2 tiles and then hit you again)
        public static readonly List<Wave> Waves = new List<Wave>();
        public static readonly List<PatternEvent> Sent = new List<PatternEvent>();   // host: the events of the last ResendFor seconds
        public static readonly List<PatternEvent> Pulses = new List<PatternEvent>(); // every cover pulse of this fight (both sides): the snapshot resends them all, so a late or unlucky client wears the same cover
        static int _seq, _high;                                                        // host: the next seq; client: the highest seq applied
        public static bool Shelter;                                                        // 2026-12-31: the cover pulse breaks on hard cover: whoever stands close behind a rock is safe (the Pallid Elder: it was the one hit nobody could walk away from)
        public const float StoneFall = 0.45f, StoneR = 1.1f;                              // how long a stone from the roof is seen falling; how wide it hits
        public static string Tint = "psy";                                             // the laser's colour key (Hazards.Tints), set by the boss
        static readonly List<Player> _buf = new List<Player>();

        static Player _cutWho; static float _cutAt = -9f;
        public static void Reset() { _cutWho = null; Tint = "psy"; Shelter = false; Count = 0; Waves.Clear(); Sent.Clear(); Pulses.Clear(); _high = 0; }

        // ---------------- the host ----------------

        /// <summary>Host: start a pattern now. It is expanded here and sent to clients as one event.</summary>
        public static PatternEvent Emit(Pat p, float ox, float oy, float angle, float tx, float ty, int phase, byte look = 0)
        {
            var e = new PatternEvent { Seq = ++_seq, Pattern = p, Start = Time.time, Ox = ox, Oy = oy, Angle = angle, Tx = tx, Ty = ty, Seed = (ushort)Random.Range(1, 65535), Phase = (byte)phase, Look = look };
            Sent.Add(e); Expand(e, true); return e;
        }

        /// <summary>Client: an event from the snapshot (start already turned into the local clock). Each seq once, in order.</summary>
        public static void Apply(PatternEvent e)
        {
            if (e.Seq <= _high) return; _high = e.Seq;
            if (e.Pattern == Pat.Pop) { Kill(e.PopId); return; }
            Expand(e, false);
        }

        /// <summary>A pulse, from the event stream or the snapshot's list of every pulse so far: applied once per seq (an old one finishes at once: its age is past the reach).</summary>
        public static void ApplyPulse(PatternEvent e)
        {
            for (int i = 0; i < Pulses.Count; i++) if (Pulses[i].Seq == e.Seq) return;
            Pulses.Add(e); Waves.Add(new Wave { X = e.Ox, Y = e.Oy, Start = e.Start, Wear = e.Phase > 0 ? e.Phase : PulseCover });   // (a pulse event's Phase byte = how much cover it wears)
        }

        static void Kill(int id) { for (int i = 0; i < Count; i++) if (Pool[i].Id == id) { Pool[i].Dead = true; return; } }

        // ---------------- the pattern library (deterministic from the event) ----------------

        static uint _r;
        static float Rnd() { _r ^= _r << 13; _r ^= _r >> 17; _r ^= _r << 5; return (_r & 0xFFFFFF) / 16777216f; }

        static int _n; static PatternEvent _e;
        static ref Bullet New(float delay, float x, float y, float ang, float speed, byte kind)
        {
            if (Count >= Cap) Count = Cap - 1;                                               // shortcut: a full pool overwrites the last; Cap is 4x the densest test fight
            ref var b = ref Pool[Count++]; b = default;
            b.Id = _e.Seq * 4096 + (_n++ & 255) * 16; b.Born = _e.Start + delay; b.Ox = x; b.Oy = y; b.Ang = ang; b.Speed = speed; b.Kind = kind; b.Look = _e.Look; b.Life = 9f; b.Radius = 0.3f;
            return ref b;
        }

        public static void Expand(PatternEvent e, bool host)
        {
            _e = e; _n = 0; _r = e.Seed * 2654435761u | 1u; int ph = e.Phase;
            float aim = Mathf.Atan2(e.Ty - e.Oy, e.Tx - e.Ox) * Mathf.Rad2Deg;
            switch (e.Pattern)
            {
                case Pat.Ring:                                                                // 10 + 2 per phase, a second offset ring from phase 2
                    for (int v = 0; v < (ph >= 2 ? 2 : 1); v++) { int n = 10 + 2 * ph; for (int k = 0; k < n; k++) New(v * 0.5f, e.Ox, e.Oy, e.Angle + (k + v * 0.5f) * 360f / n, 3.2f + 0.3f * ph, Orb); }
                    break;
                case Pat.GapRing:                                                             // a dense ring with a 3-orb gap where the seed says
                    { int n = 18 + 2 * ph; int gap = (int)(Rnd() * n); for (int k = 0; k < n; k++) if (System.Math.Abs(k - gap) > 1 && System.Math.Abs(k - gap) < n - 1) New(0f, e.Ox, e.Oy, e.Angle + k * 360f / n, 3.0f + 0.25f * ph, Orb); }
                    break;
                case Pat.Fan:                                                                 // aimed fans of bolts, 2 + phase/2 volleys
                    { int arms = ph >= 2 ? 5 : 3; for (int v = 0; v < 2 + ph / 2; v++) for (int k = 0; k < arms; k++) New(v * 0.45f, e.Ox, e.Oy, aim + (k - arms / 2) * 11f, 4.6f, Bolt); }
                    break;
                case Pat.Spiral:                                                              // one orb every 0.09 s turning 11 degrees: an arm sweeping out for 3 s (two arms from phase 3)
                    { float dir = Rnd() < 0.5f ? 1f : -1f; for (int k = 0; k < 34; k++) { New(k * 0.09f, e.Ox, e.Oy, e.Angle + k * 11f * dir, 3.2f + 0.2f * ph, Orb); if (ph >= 3) New(k * 0.09f, e.Ox, e.Oy, e.Angle + 180f - k * 11f * dir, 3.2f + 0.2f * ph, Orb); } }
                    break;
                case Pat.Wave:                                                                // three snaking streams at you
                    for (int s = -1; s <= 1; s++) for (int k = 0; k < 6; k++) { ref var b = ref New(k * 0.16f, e.Ox, e.Oy, aim + s * 28f, 3.4f, Orb); b.WaveA = 0.9f; b.WaveF = 1.1f * (k % 2 == 0 ? 1f : -1f); }
                    break;
                case Pat.Split:                                                               // slow fat ones that burst into shards after 1.1 s
                    for (int k = -1; k <= 1; k++) { ref var b = ref New(0f, e.Ox, e.Oy, aim + k * 25f, 3.0f, Orb); b.Life = 1.1f; b.Radius = 0.45f; b.SplitN = (byte)(6 + ph); b.SplitSpeed = 4.2f; }
                    break;
                case Pat.Orbit:                                                               // orbs circle the boss, then each is thrown at where you stood when it began
                    { int n = 8 + 2 * ph; for (int k = 0; k < n; k++) { ref var b = ref New(0f, e.Ox, e.Oy, e.Angle + k * 360f / n, 5.2f, Orb); b.Hold = 1.3f + k * 0.11f; b.OrbitR = 2.6f; b.OrbitW = 170f; b.Aimed = true; b.Tx = e.Tx; b.Ty = e.Ty; } }
                    break;
                case Pat.Close:                                                               // 22 orbs hang round the target, then close on it; one gap; none behind a wall (the brain's 12-11 fix)
                    {
                        const int n = 22; float gap = Rnd() * 360f, step = 360f / n;
                        for (int k = 0; k < n; k++)
                        {
                            float ang = k * step; if (Mathf.Abs(Mathf.DeltaAngle(ang, gap)) < step * 1.1f) continue;
                            float c = Mathf.Cos(ang * Mathf.Deg2Rad), s = Mathf.Sin(ang * Mathf.Deg2Rad), rr = 8f; bool ok = false;
                            for (; rr >= 3f && !ok; rr -= 0.5f) ok = !Blocks(e.Tx + c * rr, e.Ty + s * rr) && Clear(e.Tx, e.Ty, e.Tx + c * rr, e.Ty + s * rr);
                            if (!ok) continue; rr += 0.5f;
                            ref var b = ref New(0f, e.Tx, e.Ty, ang, 2.6f, Orb); b.Hold = 0.9f; b.OrbitR = rr; b.Aimed = true; b.Tx = e.Tx; b.Ty = e.Ty;
                        }
                    }
                    break;
                case Pat.Rain:                                                                // marked landing spots: the first on you, the rest round you, landing one after another
                    for (int k = 0; k < 5 + ph; k++)
                    {
                        float a = Rnd() * 360f, d = k == 0 ? 0f : 1.5f + Rnd() * 3f;
                        ref var b = ref New(0f, e.Tx + Mathf.Cos(a * Mathf.Deg2Rad) * d, e.Ty + Mathf.Sin(a * Mathf.Deg2Rad) * d, 0f, 0f, Drop); b.Hold = 1.0f + k * 0.15f; b.Life = 0.3f; b.Radius = 1.2f;
                    }
                    break;
                case Pat.Fall:                                                                // 2026-12-31: stones shaken out of the roof: marked, they fall one after another; the first over the target bursts, the others stay standing as new cover
                    for (int k = 0; k < 3 + (ph >= 2 ? 1 : 0); k++)
                    {
                        float x = e.Tx, y = e.Ty; bool ok = k == 0; for (int tries = 0; tries < 24 && !ok; tries++) { float a = Rnd() * 6.2832f, d = 3.5f + Rnd() * 6f; x = Mathf.Floor(e.Tx + Mathf.Cos(a) * d) + 0.5f; y = Mathf.Floor(e.Ty + Mathf.Sin(a) * d) + 0.5f; ok = Roomy(x, y) && (x - e.Ox) * (x - e.Ox) + (y - e.Oy) * (y - e.Oy) > 9f; for (int q = Count - 1; q >= 0 && ok; q--) ok = Pool[q].Kind != Stone || (Pool[q].Ox - x) * (Pool[q].Ox - x) + (Pool[q].Oy - y) * (Pool[q].Oy - y) > 9f; }
                        if (!ok) continue; ref var b = ref New(0f, x, y, 0f, 0f, Stone); b.Hold = 2.1f + k * 0.3f; b.Life = 0.3f; b.Radius = StoneR; b.SplitSpeed = k == 0 ? 0f : 1f;          // (SplitSpeed 1: it stays)
                    }
                    break;
                case Pat.Laser:                                                               // a sweeping beam through the hazard kit (it syncs itself: NetWorld.WriteHazards)
                    if (host) Laser(e, ph >= 3 ? 2 : 1);
                    break;
                case Pat.Pulse:
                    ApplyPulse(e);
                    break;
                case Pat.Curtain:                                                             // a wall of orbs 28 wide sweeping along Angle from the room's edge behind the target, two 4-wide gaps (a second wall 1.8 s later, gaps elsewhere, from phase 2): cover is the pocket, the gap the way through
                    {
                        var (sx, sy) = Edge(e.Tx, e.Ty, e.Angle); float r = e.Angle * Mathf.Deg2Rad, px = -Mathf.Sin(r), py = Mathf.Cos(r);
                        for (int w = 0; w < (ph >= 2 ? 2 : 1); w++)
                        {
                            int g1 = 2 + (int)(Rnd() * 9) + w * 3, g2 = 17 + (int)(Rnd() * 9) - w * 3;
                            for (int k = 0; k < 28; k++) if (System.Math.Abs(k - g1) > 2 && System.Math.Abs(k - g2) > 2) New(w * 1.8f, sx + px * (k - 13.5f), sy + py * (k - 13.5f), e.Angle, 2.4f + 0.15f * ph, Orb);
                        }
                    }
                    break;
                case Pat.Spores:                                                              // lobbed to spots round the target (the first on it), they slow to a stop, sit as mines, then burst into shards
                    for (int k = 0; k < 4 + ph; k++)
                    {
                        float a = Rnd() * 360f, d = k == 0 ? 0f : 1.5f + Rnd() * 3.5f, sx = e.Tx + Mathf.Cos(a * Mathf.Deg2Rad) * d, sy = e.Ty + Mathf.Sin(a * Mathf.Deg2Rad) * d;
                        if (Blocks(sx, sy) || !Clear(e.Ox, e.Oy, sx, sy)) continue;
                        float dist = Mathf.Max(1f, Mathf.Sqrt((sx - e.Ox) * (sx - e.Ox) + (sy - e.Oy) * (sy - e.Oy))); const float v0 = 4.2f;
                        ref var b = ref New(k * 0.12f, e.Ox, e.Oy, Mathf.Atan2(sy - e.Oy, sx - e.Ox) * Mathf.Rad2Deg, v0, Spore); b.Acc = -v0 * v0 / (2f * dist); b.Radius = 0.4f; b.Life = 2f * dist / v0 + 2.2f; b.SplitN = (byte)(6 + ph); b.SplitSpeed = 3.4f;
                    }
                    break;
                case Pat.Slick:                                                               // acid lobbed over everything to spots round the target (the first on it): each lands with a splash, then lies as a pool that burns whoever stands in it and eats the cover under it
                    for (int k = 0; k < 3 + ph; k++)
                    {
                        float a = Rnd() * 360f, d = k == 0 ? 0f : 1.8f + Rnd() * 3.5f, sx = e.Tx + Mathf.Cos(a * Mathf.Deg2Rad) * d, sy = e.Ty + Mathf.Sin(a * Mathf.Deg2Rad) * d;
                        if (Blocks(sx, sy)) continue;
                        float dist = Mathf.Max(1.5f, Mathf.Sqrt((sx - e.Ox) * (sx - e.Ox) + (sy - e.Oy) * (sy - e.Oy))), v0 = 2f * dist / SlickFlight;     // it lands SlickFlight s after it leaves, whatever the distance
                        ref var b = ref New(k * 0.25f, e.Ox, e.Oy, Mathf.Atan2(sy - e.Oy, sx - e.Ox) * Mathf.Rad2Deg, v0, Puddle); b.Acc = -v0 / SlickFlight; b.Radius = PoolR; b.Life = SlickFlight + PoolFor;
                    }
                    break;
                case Pat.Hose:                                                                // a jet: one fast bolt every 0.07 s while the aim sweeps 55 degrees across you (either way), with one 5-bolt gap somewhere in it
                    {
                        float dir = Rnd() < 0.5f ? 1f : -1f; int n = 22, gap = 4 + (int)(Rnd() * 12);
                        for (int k = 0; k < n; k++) if (k < gap || k >= gap + 5) New(k * 0.07f, e.Ox, e.Oy, aim + dir * (-27.5f + k * 55f / (n - 1)), 5.4f, Bolt);
                    }
                    break;
                case Pat.Cross:                                                               // the Orderly's cross-cut: two sheets of slashes (a row of bolts side by side) sweep in at +-28 degrees and cross on the target, 0.35 s apart; each sheet has a 2-bolt gap; a third straight one from phase 2
                    {
                        float[] arms = ph >= 2 ? new[] { 28f, -28f, 0f } : new[] { 28f, -28f }; int n = 9;
                        for (int a = 0; a < arms.Length; a++)
                        {
                            float ang = aim + arms[a], rad = ang * Mathf.Deg2Rad, px = -Mathf.Sin(rad), py = Mathf.Cos(rad); int gap = 1 + (int)(Rnd() * (n - 3));
                            for (int k = 0; k < n; k++) if (k < gap || k > gap + 1) { float o = (k - n / 2) * 0.55f; New(a * 0.35f, e.Ox + px * o, e.Oy + py * o, ang, 4.4f, Bolt); }
                        }
                    }
                    break;
                case Pat.Rake:                                                                // a blade dragged along the lane (Ox,Oy to Tx,Ty): slashes thrown off both sides of it, one pair every 0.1 s as he passes
                    {
                        float len = Mathf.Max(1f, Mathf.Sqrt((e.Tx - e.Ox) * (e.Tx - e.Ox) + (e.Ty - e.Oy) * (e.Ty - e.Oy))), ux = (e.Tx - e.Ox) / len, uy = (e.Ty - e.Oy) / len; int n = 6 + ph; if (e.Look == Blood) for (float d = 0f; d <= len; d += 0.4f) WearCover(e.Ox + ux * d, e.Oy + uy * d, 0.75f, 9);          // (2026-12-31: the saw goes through whatever stands in the lane, tables too)
                        for (int k = 1; k <= n; k++) { float d = len * k / n, x = e.Ox + ux * d, y = e.Oy + uy * d, a = Mathf.Atan2(uy, ux) * Mathf.Rad2Deg; New(k * 0.1f, x, y, a + 90f, 4.8f, Bolt); New(k * 0.1f, x, y, a - 90f, 4.8f, Bolt); }
                    }
                    break;
                case Pat.Curl:                                                                // a fountain of arcing tears, half curling each way
                    for (int k = 0; k < 10 + 2 * ph; k++) { ref var b = ref New(k * 0.09f, e.Ox, e.Oy, e.Angle + k * 31f, 3.6f, Orb); b.Turn = (k % 2 == 0 ? 1f : -1f) * 36f; b.Life = 4f; }
                    break;
            }
        }

        static void Laser(PatternEvent e, int beams)
        {
            for (int k = 0; k < beams; k++)
            {
                float a0 = e.Angle + k * 180f, ox = e.Ox, oy = e.Oy;
                var h = Hazards.Add(HazardShape.Line, "beam", Tint, e.Start, 0.9f, 3.4f, LaserDamage); h.Ax = ox; h.Ay = oy; h.Width = 0.8f;
                h.Upd = (z, t) => { float a = (a0 + 105f * Mathf.Max(0f, t - z.TautAt)) * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), len = 0.5f; while (len < 20f && !Wall(ox + c * len, oy + s * len)) len += 0.25f; z.Bx = ox + c * len; z.By = oy + s * len; };
                h.Upd(h, e.Start); h.Say = "The beam sears across you";
            }
        }

        // ---------------- motion (pure) ----------------

        /// <summary>Where a bullet is t seconds after it was born. False before it exists. Turn and Acc don't mix (Acc is ignored when it turns).</summary>
        public static bool Pos(in Bullet b, float t, out float x, out float y)
        {
            x = b.Ox; y = b.Oy; if (t < 0f) return false;
            float hx = b.Ox, hy = b.Oy, h = b.Ang;
            if (b.Hold > 0f)
            {
                float a = (b.Ang + b.OrbitW * Mathf.Min(t, b.Hold)) * Mathf.Deg2Rad;
                hx = b.Ox + Mathf.Cos(a) * b.OrbitR; hy = b.Oy + Mathf.Sin(a) * b.OrbitR;
                if (t <= b.Hold) { x = hx; y = hy; return true; }
                h = b.Aimed ? Mathf.Atan2(b.Ty - hy, b.Tx - hx) * Mathf.Rad2Deg : b.Ang + b.OrbitW * b.Hold;
            }
            float u = t - b.Hold, r = h * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            if (b.Turn != 0f)
            {
                float w = b.Turn * Mathf.Deg2Rad, th = r + w * u;
                x = hx + b.Speed / w * (Mathf.Sin(th) - s); y = hy - b.Speed / w * (Mathf.Cos(th) - c); return true;
            }
            if (b.Acc < 0f) u = Mathf.Min(u, -b.Speed / b.Acc);                          // it slows to a stop, never back
            float d = b.Speed * u + 0.5f * b.Acc * u * u, off = b.WaveA == 0f ? 0f : b.WaveA * Mathf.Sin(u * b.WaveF * 2f * Mathf.PI);
            x = hx + c * d - s * off; y = hy + s * d + c * off; return true;
        }

        /// <summary>Released and not yet gone: it can hurt and be stopped.</summary>
        public static bool Live(in Bullet b, float t) => !b.Dead && t > b.Hold && t <= b.Hold + b.Life;

        // ---------------- the world ----------------

        static TerrainTile Tile(float x, float y) => TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y));
        /// <summary>The brain's FlyOrbs test: walls, doors, hard cover and the room's breakable cover stop a bullet.</summary>
        public static bool Blocks(float x, float y) { var t = Tile(x, y); return t == null || t.Type == TileType.Solid || t.Type == TileType.HardCover || t.Type == TileType.Door || BrainBoss.CoverHp(t.Look) > 0; }
        /// <summary>Open floor with open floor round it: a stone may stay there and nobody is walled in.</summary>
        static bool Roomy(float x, float y) { for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { var t = Tile(x + dx, y + dy); if (t == null || t.Type == TileType.Solid || t.Type == TileType.HardCover || t.Type == TileType.Door || dx == 0 && dy == 0 && t.Type != TileType.Empty) return false; } return true; }
        static bool Wall(float x, float y) { var t = Tile(x, y); return t == null || t.Type == TileType.Solid || t.Type == TileType.Door; }
        /// <summary>The last open point walking back from (x, y) against `angle` until a wall (at least 2 tiles back): where a wall of bullets sweeping along `angle` starts.</summary>
        public static (float x, float y) Edge(float x, float y, float angle)
        {
            float c = Mathf.Cos(angle * Mathf.Deg2Rad), s = Mathf.Sin(angle * Mathf.Deg2Rad), l = 2f;
            while (l < 40f && !Wall(x - c * (l + 0.5f), y - s * (l + 0.5f))) l += 0.5f;
            return (x - c * l, y - s * l);
        }
        static bool Clear(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
            for (float l = 0.5f; l < d; l += 0.5f) if (Wall(x0 + dx / d * l, y0 + dy / d * l)) return false;
            return true;
        }

        /// <summary>Every frame, host and client (Rt.WorldTick). Walls stop bullets on the time grid; shards split off; pulses wear cover. Only the host hurts.</summary>
        public static void Tick(float dt)
        {
            if (Count == 0 && Waves.Count == 0 && Sent.Count == 0) return;
            float now = Time.time; bool host = !Net.Client;
            var players = host ? Hazards.Standing(_buf) : null;
            for (int i = 0; i < Count; i++)
            {
                ref var b = ref Pool[i]; if (b.Dead) continue;
                float t = now - b.Born; if (t < 0f) continue;
                int upTo = Mathf.Min(Mathf.FloorToInt(t / Step), Mathf.CeilToInt((b.Hold + b.Life) / Step));
                for (; b.Checked <= upTo && !b.Dead; b.Checked++)                            // walls, on the grid (same moments on every machine)
                {
                    float g = b.Checked * Step; if (g <= b.Hold + (b.Kind == Drop ? 0f : Grace) || b.Kind == Drop || b.Kind == Stone || b.Kind == Puddle) continue;   // (a lob flies over cover and walls alike; it lands on open floor)
                    Pos(b, g, out var gx, out var gy); if (Blocks(gx, gy)) b.Dead = true;
                }
                if (b.Dead) continue;
                if (t > b.Hold + b.Life) { if (b.SplitN > 0) Split(i); Pool[i].Dead = true; continue; }
                if (b.Kind == Puddle && PuddleTick(ref b, t, now, host, players)) continue;
                if (b.Kind == Stone) { if (t > b.Hold && !b.Landed) { b.Landed = true; Drops(ref b, host, players); } continue; }
                if (!host || t <= b.Hold) continue;
                Pos(b, t, out var x, out var y);
                if (b.Kind == Drop) { if (!b.Landed) { b.Landed = true; HurtIn(players, x, y, b.Radius, KindDamage[Drop], "Something lands on you"); } continue; }
                for (int k = 0; k < players.Count; k++)
                {
                    var p = players[k]; if (Rt.Untouchable(p)) continue;
                    var (px, py) = Ballistics.Pos(p); float rr = b.Radius + HitR;
                    if ((px - x) * (px - x) + (py - y) * (py - y) > rr * rr) continue;
                    int id = b.Id; b.Dead = true;
                    if (b.Look == Blood) { if (_cutWho == p && now - _cutAt < 0.35f && now >= _cutAt) { Sent.Add(new PatternEvent { Seq = ++_seq, Pattern = Pat.Pop, Start = now, PopId = id }); break; } _cutWho = p; _cutAt = now; p.StatusEffects.Bleeding = true; }          // (2026-12-31: a sheet of slashes side by side is one cut, not two or three at once)
                    BrainBoss.Hurt(p, KindDamage[b.Kind], b.Look == Blood ? "A blade of blood cuts you" : b.Kind == Shard ? "A shard hits you" : "A bullet of the Zone hits you");
                    Sent.Add(new PatternEvent { Seq = ++_seq, Pattern = Pat.Pop, Start = now, PopId = id });
                    break;
                }
                if (i >= Count) break;                                                       // a hit that ended the fight may have reset the pool (the brain's 11-22 crash)
            }
            int keep = 0; for (int i = 0; i < Count; i++) if (!Pool[i].Dead) Pool[keep++] = Pool[i]; Count = keep;   // compact in place, order kept
            TickWaves(now, players);
            if (host) for (int i = Sent.Count - 1; i >= 0; i--) if (now - Sent[i].Start > ResendFor) { Sent.RemoveRange(0, i + 1); break; }
        }

        /// <summary>A Puddle (the Elder's acid): while it flies it is harmless; where it lands it splashes (host), then lies: every second the cover under it wears (both sides: same timeline, same tiles), and the host burns whoever stands in it. True: handled.</summary>
        static bool PuddleTick(ref Bullet b, float t, float now, bool host, List<Player> players)
        {
            float flight = b.Acc < 0f ? -b.Speed / b.Acc : 0f; Pos(b, t, out var x, out var y);
            if (t < flight) return true;
            if (!b.Landed) { b.Landed = true; b.Next = now + PoolTick; if (host) { HurtIn(players, x, y, 1.0f, PoolSplash, "Acid lands on you"); CombatFx.PxAt("acid_splash", Mathf.FloorToInt(x), Mathf.FloorToInt(y)); } }
            while (b.Worn < 5 && t - flight >= b.Worn * 1.2f) { b.Worn++; WearCover(x, y, PoolR, 1); }   // 1 a 1.2 s: a crate (3) is gone in 3.6 s, a table (6) outlasts a pool
            if (host) for (int k = 0; k < players.Count; k++) { var p = players[k]; var (px, py) = Ballistics.Pos(p); if (now >= b.Next && !Rt.Untouchable(p) && (px - x) * (px - x) + (py - y) * (py - y) <= (PoolR + HitR) * (PoolR + HitR)) { b.Next = now + PoolTick; BrainBoss.Hurt(p, KindDamage[Puddle], b.Look == Blood ? "The blood on the floor soaks into you" : "The acid burns you"); if (b.Look == Blood) p.StatusEffects.Bleeding = true; } }
            return true;
        }
        /// <summary>A stone is down: whoever stands under it is hurt and pushed out (host); then, on every machine alike, it stays as cover, or is rubble.</summary>
        static void Drops(ref Bullet b, bool host, List<Player> players)
        {
            bool him = b.Look == Blood; float x = b.Ox, y = b.Oy; bool stays = b.SplitSpeed > 0f && Roomy(x, y); if (host)
            {
                HurtIn(players, x, y, b.Radius, KindDamage[Stone], him ? "A piece of the ceiling hits you" : "A stone from the roof hits you"); for (int k = 0; k < players.Count; k++) { var p = players[k]; var (px, py) = Ballistics.Pos(p); float dx = px - x, dy = py - y, d = Mathf.Sqrt(dx * dx + dy * dy); if (stays && d < 1.1f) { if (d < 0.05f) { dx = 1f; d = 1f; } Rt.MoveBy(p, dx / d * (1.2f - d), dy / d * (1.2f - d)); } }
                for (int i = 0; i < EncounterState.Enemies.Count; i++) { var u = EncounterState.Enemies[i]; if (!u.IsAlive() || BossFrame.Is(u)) continue; var (ux, uy) = Ballistics.Pos(u); if ((ux - x) * (ux - x) + (uy - y) * (uy - y) < b.Radius * b.Radius) u.Hp = System.Math.Max(0, u.Hp - KindDamage[Stone]); }          // (it does not ask whose brood it is)
            }
            if (TerrainMap.UnitAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), null) is ICombatant on && !(on is Player)) stays = false; TerrainMap.SetTileType(Mathf.FloorToInt(x), Mathf.FloorToInt(y), stays ? TileType.HardCover : TileType.Difficult, stays ? him ? "debris" : "rock" : "rubble"); if (him) OrderlyFrame.Fallen(x, y, stays); else MotherHollow.Fallen(x, y, stays);
        }
        /// <summary>Hard cover between the wave and somebody close behind it.</summary>
        internal static bool Sheltered(float wx, float wy, float px, float py)
        {
            float dx = wx - px, dy = wy - py, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); for (float l = 0.3f; l < Mathf.Min(d - 0.5f, 2.2f); l += 0.2f) { var t = Tile(px + dx / d * l, py + dy / d * l); if (t != null && (t.Type == TileType.HardCover || t.Type == TileType.Solid || BrainBoss.CoverHp(t.Look) > 0)) return true; } return false;
        }
        static void WearCover(float x, float y, float r, int by)
        {
            int R = Mathf.CeilToInt(r), cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y);
            for (int ty = cy - R; ty <= cy + R; ty++) for (int tx = cx - R; tx <= cx + R; tx++)
            {
                if ((tx + 0.5f - x) * (tx + 0.5f - x) + (ty + 0.5f - y) * (ty + 0.5f - y) > r * r) continue;
                var t = TerrainMap.GetTile(tx, ty); if (t == null || BrainBoss.CoverHp(t.Look) <= 0) continue;
                t.Damage += by; if (t.Damage >= BrainBoss.CoverHp(t.Look)) Worn(tx, ty, t.Look);
            }
        }

        internal static void Break(int x, int y, string look) => Worn(x, y, look);
        static void Worn(int x, int y, string look) { bool rock = look == "rock" || OrderlyFrame.Active; LiveOrderly.Broke(x + 0.5f, y + 0.5f); TerrainMap.SetTileType(x, y, rock ? TileType.Difficult : TileType.Empty, rock ? "rubble" : "papers"); }

        static void Split(int i)
        {
            var p = Pool[i]; float t = p.Hold + p.Life; Pos(p, t, out var x, out var y);
            for (int j = 0; j < p.SplitN && Count < Cap; j++)
            {
                ref var b = ref Pool[Count++]; b = default;
                b.Id = p.Id + 1 + j; b.Born = p.Born + t; b.Ox = x; b.Oy = y; b.Ang = p.Ang + j * 360f / p.SplitN; b.Speed = p.SplitSpeed; b.Kind = Shard; b.Look = p.Look; b.Life = 9f; b.Radius = 0.25f;
            }
        }

        static void HurtIn(List<Player> players, float x, float y, float r, int dmg, string what)
        {
            for (int k = 0; k < players.Count; k++) { var p = players[k]; var (px, py) = Ballistics.Pos(p); if (!Rt.Untouchable(p) && (px - x) * (px - x) + (py - y) * (py - y) <= (r + HitR) * (r + HitR)) BrainBoss.Hurt(p, dmg, what); }
        }

        /// <summary>The cover pulse: a ring rolling out at PulseSpeed; cover it passes loses PulseCover (broken when worn through); a player it passes is hurt and shoved (host).</summary>
        static void TickWaves(float now, List<Player> players)
        {
            for (int i = 0; i < Waves.Count; i++)
            {
                var w = Waves[i]; float r = Mathf.Min(PulseReach, (now - w.Start) * PulseSpeed); if (r <= w.Done) continue;
                int R = Mathf.CeilToInt(r), cx = Mathf.FloorToInt(w.X), cy = Mathf.FloorToInt(w.Y);
                for (int y = cy - R; y <= cy + R; y++) for (int x = cx - R; x <= cx + R; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - w.X) * (x + 0.5f - w.X) + (y + 0.5f - w.Y) * (y + 0.5f - w.Y)); if (d <= w.Done || d > r) continue;
                    var t = TerrainMap.GetTile(x, y); if (t == null || BrainBoss.CoverHp(t.Look) <= 0) continue;
                    t.Damage += w.Wear > 0 ? w.Wear : PulseCover; if (t.Damage >= BrainBoss.CoverHp(t.Look)) Worn(x, y, t.Look);
                }
                if (players != null)
                    for (int k = 0; k < players.Count; k++)
                    {
                        var p = players[k]; var (px, py) = Ballistics.Pos(p); float d = Mathf.Sqrt((px - w.X) * (px - w.X) + (py - w.Y) * (py - w.Y));
                        if (d <= w.Done || d > r || Rt.Untouchable(p) || w.Struck != null && w.Struck.Contains(p) || Shelter && Sheltered(w.X, w.Y, px, py)) continue;
                        (w.Struck ??= new List<Player>()).Add(p); BrainBoss.Hurt(p, PulseDamage, "The wave of force throws you back"); Rt.MoveBy(p, (px - w.X) / Mathf.Max(0.1f, d) * 1.2f, (py - w.Y) / Mathf.Max(0.1f, d) * 1.2f);
                    }
                w.Done = r; if (r >= PulseReach) Waves.RemoveAt(i--); else Waves[i] = w;
            }
        }
    }
}
