// 2026-11-30: the NEW eel fight's logic (Yan's redo: four poles, four phases, pinned state; numbers in EelFightSpec.cs, rules in EEL_FIGHT_SPEC.md).
// Pure game logic with no Unity types, so the harness plays whole fights; the Unity view/net/hit-tracing hook up later (the old EelSump/EelBoss/EelRig still run the live game until the new maps are wired).
// Coordinates are CORE tiles (EelFightSpec). Players are DeckPlayer (co-op: any number; the nearest one is the target of each attack).
// States: HP 100 % .. 75 % phase 1 (it thrashes in the pit: no deck attacks, hazards only); at each threshold (75 / 50 / 25 %) its HP is held there ("Held") until a player PINS it at a pole
// (the game calls Pin when the parry-and-slam happens beside one): pinned for PinSeconds it takes extra damage and attacks nothing, then it wakes, tears that pole off (the pole tile opens, a sparking
// cable stays as a hazard) and the next phase begins. The last pole finishes it (dies pierced). Damage numbers are GUESSES for Yan's Unity tuning.
// 2026-12-10 (Yan: "a new bite move that replaces the parry-its-slam-beside-a-pole"; pin at a pole; parry only): while the shield is up it BITES (Kind "bite": rears back, glint, lunges at
// the nearest player); a parry-key press in the ParryWindow before the bite lands catches its jaws, mashing the key shuts them (GripPerPress, decaying), and the head is slammed into the nearest
// standing pole: PINNED. No parry, or too slow a mash: the bite lands (BiteDmg, dragged). The pole bait is gone; a pin needs the parry. Read the 2026-12-07 note below with that change.
// 2026-12-07 (deck eel audit, BOSS_HAZARD_REWORK.md): no parry. The pin is the POLE BAIT (a head slam aimed at a pole while the shield is up crashes into it); the head and tail LIE on the deck after a slam (EXPOSED, HitPos: that is where the
// game puts the hit target, so guns and blades both reach it); in the water a shot does SubmergedMult; a pinned eel takes x2 and may be driven down to the NEXT threshold; cables go out by themselves; phase 1 now has single head slams.
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public sealed class DeckPlayer
    {
        public float PressAt = -99f; public int Presses;      // the parry key (deck clock): the last press, and presses not yet counted by a jaw-hold (EelArena feeds them)
        public int Id; public float X, Y, Hp = 100f; public float StunUntil, SafeUntil, UnderUntil; public bool Dead, Dragged, Leaps, Flies; public float DragToX, DragToY, FlyX, FlyY;      // Dragged/UnderUntil: bitten, pulled to the water, held under, then thrown back
        public DeckPlayer(int id, float x, float y) { Id = id; X = x; Y = y; }
        public bool OnCore => X >= 0f && Y >= 0f && X < EelFightSpec.CoreW && Y < EelFightSpec.CoreH;
    }

    public sealed partial class EelDeck
    {
        // damage (guesses)
        public const float HeadDmg = 35f, TailDmg = 25f, BiteDmg = 40f, RingDps = 12f, RingStun = 0.6f, HazardDps = 10f, ThrownSafe = 1.0f, DragSeconds = 1.6f, PinSeconds = 5f, PinBonus = 2f;
        public static readonly float[] Thresholds = { 0.75f, 0.50f, 0.25f };

        public sealed class Ev { public string Kind; public int Who = -1; public float Dmg, X, Y, X2, Y2, Dur; public Ev(string k) { Kind = k; } }
        public sealed class Tell { public string Kind; public float X, Y, Centre, SerpPhase; public int Side, Pole = -1, Who = -1; public float Start, Hit; public int Hits = 1, Done; public bool Second; }

        public readonly Random R; public readonly int MaxHp; public int Hp;
        public int Phase = 1; public bool Started, Dead, Held, Pinned; public bool Shielded => Held && !Pinned; public float Now, PinUntil, NextAttack; public int PoleUsed, PinnedPole = -1;
        public readonly List<(int x, int y)> Poles = new List<(int, int)>(EelFightSpec.Poles);       // poles still standing (a used one is torn off)
        public readonly List<(int x, int y, float until, bool cable)> Hazards = new List<(int, int, float, bool)>();     // juveniles (timed) and sparking cables (timed too: they go out by themselves)
        public Func<DeckPlayer, bool> InGrid;          // the game: is this player on the electrified grating or the gantry? (default: anywhere off the core)
        public const float PoleRange = 2.0f;
        public const float BiteTell = 1.6f, ParryWindow = 0.6f, BiteReach = 1.8f, GripTime = 4.5f, GripPerPress = 0.085f, GripDecay = 0.2f, SlamToPole = 0.5f, BiteAimLock = 0.9f;   // the aim locks 0.9 s before the lunge (the old pool bite's 0.8 s): reaction 0.3 s plus time to step out of BiteReach
        public int HomeSide = -1;       // which side of the deck it rests on (-1 west, +1 east): the side nearer to what it last went for
        // 2026-12-08 (Yan: "the eel doesn't slide around, it stretches then goes back to the original point"): the resting point SLIDES. It moves at SlideSpeed toward (the side's water, the row of the next slam); to change sides it goes round the south, never across the deck.
        public float HomeX = -EelFightSpec.HomeOut, HomeYNow = EelFightSpec.HomeY, HomeGoalY = EelFightSpec.HomeY; public const float SlideSpeed = 5.5f;
        public static float SouthLane => EelFightSpec.CoreH + 4.5f;
        public void Homing(int side, float y) { HomeSide = side; HomeGoalY = Math.Max(2f, Math.Min(EelFightSpec.CoreH - 2f, y)); }
        void Slide(float dt)
        {
            float gx = HomeSide > 0 ? EelFightSpec.CoreW + EelFightSpec.HomeOut : -EelFightSpec.HomeOut, tx = gx, ty = HomeGoalY;
            bool onSide = HomeSide > 0 ? HomeX > EelFightSpec.CoreW + 1.5f : HomeX < -1.5f;
            if (!onSide) { ty = SouthLane; tx = HomeYNow >= SouthLane - 0.2f ? gx : HomeX; }       // on the other side of the deck: down to the south lane first, then along it, then up the new side
            float dx = tx - HomeX, dy = ty - HomeYNow, d = (float)Math.Sqrt(dx * dx + dy * dy), step = SlideSpeed * dt;
            if (d <= step || d < 1e-4f) { HomeX = tx; HomeYNow = ty; } else { HomeX += dx / d * step; HomeYNow += dy / d * step; }
        }
        public const float ShieldMax = 25f; float _heldAt = -1f;      // 2026-12-19 (review): a shield nobody grounds drops by itself after 25 s: the eel tears the nearest pole off in its thrash
        public float LastSlamAt = -99f, LastSlamX, LastSlamY, DeadAt = -99f; public int LastSlamKind;      // for the view: when and where the last head (1) or tail (2) slam landed, when it died
        /// <summary>A client's mirror (NetWorld.ApplyEel): the serpentine run state the host sent.</summary>
        public void NetRun(bool on, float x, float centre, float phase) { running = on; runX = x; runCentre = centre; runPhase = phase; }
        public bool IsRunning => running; public float RunXNow => runX; public float RunCentreNow => runCentre; public float RunPhaseNow => runPhase;
        public Tell Cur; public readonly List<Ev> Events = new List<Ev>();
        // serpentine run state
        float runX; bool running; float runCentre, runPhase; readonly HashSet<int> bitten = new HashSet<int>(); int serpRunsLeft;

        public EelDeck(int maxHp = 20000, int seed = 1) { MaxHp = maxHp; Hp = maxHp; R = new Random(seed); }

        public int PhaseOfHp() => Hp > MaxHp * 0.75 ? 1 : Hp > MaxHp * 0.5 ? 2 : Hp > MaxHp * 0.25 ? 3 : 4;
        public bool Electrified => Started && !Dead;
        public ISet<(int, int)> HazardSet(float now) { var s = new HashSet<(int, int)>(); foreach (var h in Hazards) if (h.until > now) s.Add((h.x, h.y)); return s; }
        int Juveniles => Hazards.Count(h => !h.cable);
        public bool PoleBlocked(int x, int y) => Poles.Any(p => p.x == x && p.y == y);

        public void Start(float now) { if (Started) return; Started = true; NextAttack = now + 3f; Events.Add(new Ev("electrify")); }

        /// <summary>The live eel stands there and draws back for a blow: as good a target as when he lies (2026-12-31, Yan: "a longer build-up and thrash give players more time to shoot").</summary>
        public bool Rears(float now) => Live && Cur != null && !Pinned && now < Cur.Hit && now - Cur.Start > 0.4f && Cur.Kind != "grab";
        /// <summary>How much of a hit counts right now: nothing while the shield is up, x2 pinned, full while the head or tail lies on the deck (exposed), SubmergedMult while it is in the water.</summary>
        public float Mult(float now) => Shielded ? 0f : Pinned ? PinBonus : Whole ? 0.5f : Exposed(now) || Rears(now) ? 1f : EelFightSpec.SubmergedMult;
        public bool HeadUp(float now) => (LastSlamKind == 1 || LastSlamKind == 5) && !(Cur != null && Cur.Done > 0) && now - LastSlamAt < Lies && !(Cur != null && Cur.Kind == "head");       // lying on the deck (it rises again for the next slam of a combo)
        public bool TailUp(float now) => LastSlamKind == 2 && now - LastSlamAt < EelFightSpec.Expose && !(Cur != null && Cur.Kind == "tail");
        public bool Exposed(float now) => Started && !Dead && (Pinned || HeadUp(now) || TailUp(now) || Whole || Lane(now, out _, out _));

        /// <summary>Where the hit target is (core tiles): the pole it is pinned against, the spot its head lies on after a slam, the tail's tip, the head running its band, else resting in the water beside the deck. Kind: 0 water, 1 head down, 2 tail down, 3 pinned, 4 running.</summary>
        public (float x, float y, int kind) HitPos(float now)
        {
            if (Whole) { var (wx, wy) = OnWay(Math.Max(0f, 0.5f)); return (wx, wy, 1); }
            if (Live && Lane(now, out float lx, out float ly))
            {   // his neck lies across the deck: he is hit where it is nearest to somebody
                OffLane(_nearX, _nearY, HomeX, HomeYNow, lx, ly, out float a); float len = Far(HomeX, HomeYNow, lx, ly), k = Math.Max(0.25f, Math.Min(1f, a / Math.Max(0.1f, len))); return (HomeX + (lx - HomeX) * k, HomeYNow + (ly - HomeYNow) * k, 1);
            }
            if (Live && Pinned && PinnedPole >= 0) { var q = EelFightSpec.Poles[PinnedPole]; return (q.x + 0.5f + (HomeX < EelFightSpec.CoreW / 2f ? -1.2f : 1.2f), q.y + 0.6f, 3); }
            if (Pinned && PinnedPole >= 0) { var pole = EelFightSpec.Poles[PinnedPole]; float toward = pole.x > EelFightSpec.CoreW / 2 ? -1.4f : 1.4f; return (pole.x + 0.5f + toward, pole.y + 0.9f, 3); }
            if (running) return (runX, EelFightSpec.SerpY(runX, runCentre, runPhase), 4);
            if (HeadUp(now)) return (LastSlamX, LastSlamY, 1);
            if (TailUp(now)) return (LastSlamX, LastSlamY, 2);
            float hx = HomeX, hy = HomeYNow;
            if (Cur != null && Cur.Kind == "head")
            {   // the head rising toward the outline (the view's curve: it leaves the water, arcs over and crashes down at the end); in the air it is not a target yet
                float k = Math.Min(1f, Math.Max(0f, (now - Cur.Start) / Math.Max(0.05f, Cur.Hit - Cur.Start))), u = Math.Min(1f, k / 0.8f); u = u * u * (3f - 2f * u);
                return (hx + (Cur.X - hx) * u, hy + (Cur.Y - hy) * u, 0);
            }
            return (hx, hy, 0);
        }

        /// <summary>A player's shot / blade lands: <paramref name="dmg"/> is scaled by Mult, then taken off; the HP never goes below the next threshold until the eel is pinned (Held), and a pinned eel may be driven down to the NEXT threshold.</summary>
        public void Damage(int dmg, float now)
        {
            if (Dead || !Started || dmg <= 0) return; dmg = (int)(dmg * Mult(now)); if (dmg <= 0) return;
            int floor = (int)Math.Ceiling(MaxHp * EelFightSpec.Floors[Math.Min(3, PoleUsed + (Pinned ? 1 : 0))]);
            if (PoleUsed >= 3) floor = Pinned ? 1 : 0;
            Hp = Math.Max(floor, Hp - dmg);
            if (Hp == floor && PoleUsed < 3 && !Held && !Pinned) { Held = true; Events.Add(new Ev("shield")); }       // at the threshold the eel throws up an electric SHIELD (Yan): shots do nothing; a pole grounds it
            if (PoleUsed == 3 && Hp <= 0 && !Pinned) { Hp = 1; Held = true; }                                     // the last pole finishes it, not the guns
        }

        /// <summary>The nearest standing pole within PoleRange of the player (index into EelFightSpec.Poles), or -1.</summary>
        public int PoleNear(DeckPlayer p)
        {
            for (int i = 0; i < EelFightSpec.Poles.Length; i++) if (Poles.Contains(EelFightSpec.Poles[i]) && Math.Abs(p.X - (EelFightSpec.Poles[i].x + 0.5f)) < PoleRange && Math.Abs(p.Y - (EelFightSpec.Poles[i].y + 0.5f)) < PoleRange) return i;
            return -1;
        }

        /// <summary>The parry-and-slam beside pole <paramref name="pole"/> (index into EelFightSpec.Poles): only when the eel is Held. Returns false if it is not possible.</summary>
        public bool Pin(int pole, float now)
        {
            if (Dead || !Started || Pinned || !Held) return false; if (!Poles.Contains(EelFightSpec.Poles[pole])) return false;
            Pinned = true; Held = false; PinnedPole = pole; PinUntil = now + PinSeconds; Cur = null; running = false; Events.Add(new Ev("grounded") { X = EelFightSpec.Poles[pole].x, Y = EelFightSpec.Poles[pole].y });
            return true;
        }

        void Die(float now) { Dead = true; DeadAt = now; Cur = null; running = false; Hazards.Clear(); Air.Clear(); Events.Add(new Ev("die")); }

        void Hurt(DeckPlayer p, float d, string kind, float now)
        {
            if (p.Dead || p.Dragged || now < p.SafeUntil) return; p.Hp -= d; Events.Add(new Ev(kind) { Who = p.Id, Dmg = d, X = p.X, Y = p.Y }); if (p.Hp <= 0) { p.Dead = true; Events.Add(new Ev("down") { Who = p.Id }); }
        }

        /// <summary>Bitten: the head drags the player to the water at the deck's nearest edge (like the tail grab), holds them under, and the tail throws them back on the nearest free cement tile with a short no-hit window (Tick finishes it).</summary>
        void Drag(DeckPlayer p, float now)
        {
            p.Dragged = true; p.DragToX = Math.Min(Math.Max(p.X, -0.5f), EelFightSpec.CoreW + 0.5f); p.DragToY = Math.Min(Math.Max(p.Y, -0.5f), EelFightSpec.CoreH + 0.5f);
            float l = p.X, r = EelFightSpec.CoreW - p.X, t = p.Y, b = EelFightSpec.CoreH - p.Y, m = Math.Min(Math.Min(l, r), Math.Min(t, b));
            if (m == l) p.DragToX = -0.5f; else if (m == r) p.DragToX = EelFightSpec.CoreW + 0.5f; else if (m == t) p.DragToY = -0.5f; else p.DragToY = EelFightSpec.CoreH + 0.5f;
            p.UnderUntil = now + DragSeconds; p.SafeUntil = p.UnderUntil + ThrownSafe; Events.Add(new Ev("dragged") { Who = p.Id, X = p.DragToX, Y = p.DragToY });
        }

        void Throw(DeckPlayer p, float now, bool land = true)
        {
            var hz = HazardSet(now); (int, int)? best = null; float bd = float.MaxValue;
            for (int x = 0; x < EelFightSpec.CoreW; x++) for (int y = 0; y < EelFightSpec.CoreH; y++)
            {
                if (PoleBlocked(x, y) || EelFightSpec.Middle.Any(q => q.x == x && q.y == y) || hz.Contains((x, y))) continue;
                float d = (x - 10f) * (x - 10f) + (y - 6f) * (y - 6f); if (d < bd) { bd = d; best = (x, y); }
            }
            var t = best ?? (10, 5); if (land) { p.X = t.Item1 + 0.5f; p.Y = t.Item2 + 0.5f; } else { p.DragToX = t.Item1 + 0.5f; p.DragToY = t.Item2 + 0.5f; return; } p.Dragged = p.Flies = false; Events.Add(new Ev("thrown") { Who = p.Id, X = p.X, Y = p.Y });
        }

        /// <summary>A juvenile in the air (Yan: "the little eels need to fly out of the water and land in the area, not just appear there, and it needs to flail around a bit"): launched from the water at the deck's nearest edge,
        /// it flies FlightSeconds along an arc (the view draws the arc and a shadow growing at the landing tile as the warning), and only LANDS, becoming a live hazard, at the end of it; then it flails on its tile until it dies.</summary>
        public sealed class Flying { public float X0, Y0, X1, Y1, T0, Land; public int Tx, Ty; }
        public readonly List<Flying> Air = new List<Flying>();
        public const float FlightSeconds = 0.9f, LandClear = 1.5f;

        void Splash(IList<DeckPlayer> ps, float now)       // a tail slam flings a juvenile out of the water: one tile, apart from the others, the poles, the middle and (so it never lands on someone) the players
        {
            Hazards.RemoveAll(h => h.until <= now);
            if (Juveniles + Air.Count >= EelFightSpec.MaxHazards) return;
            for (int tries = 0; tries < 80; tries++)
            {
                int x = R.Next(EelFightSpec.CoreW), y = R.Next(EelFightSpec.CoreH); if (EelFightSpec.Blocked(x, y) && !EelFightSpec.Poles.Any(q => q.x == x && q.y == y)) continue;
                if (EelFightSpec.Poles.Any(q => (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y) < 4)) continue;
                if (Hazards.Any(h => (h.x - x) * (h.x - x) + (h.y - y) * (h.y - y) < EelFightSpec.HazardApart * EelFightSpec.HazardApart)) continue;
                if (Air.Any(f => (f.Tx - x) * (f.Tx - x) + (f.Ty - y) * (f.Ty - y) < EelFightSpec.HazardApart * EelFightSpec.HazardApart)) continue;
                if (ps.Any(p => !p.Dead && Dist(p.X, p.Y, x + 0.5f, y + 0.5f) < LandClear)) continue;
                // out of the water at the nearest edge of the deck (just past the ring), toward the landing tile
                float l = x + 0.5f, r = EelFightSpec.CoreW - x - 0.5f, t = y + 0.5f, b = EelFightSpec.CoreH - y - 0.5f, m = Math.Min(Math.Min(l, r), Math.Min(t, b)); float x0 = x + 0.5f, y0 = y + 0.5f;
                if (m == l) x0 = -3.5f; else if (m == r) x0 = EelFightSpec.CoreW + 3.5f; else if (m == t) y0 = -3.5f; else y0 = EelFightSpec.CoreH + 3.5f;
                Air.Add(new Flying { X0 = x0, Y0 = y0, X1 = x + 0.5f, Y1 = y + 0.5f, T0 = now, Land = now + FlightSeconds, Tx = x, Ty = y });
                Events.Add(new Ev("juvenile_launch") { X = x0, Y = y0, X2 = x + 0.5f, Y2 = y + 0.5f, Dur = FlightSeconds }); return;
            }
        }

        void Land(float now)
        {
            for (int i = Air.Count - 1; i >= 0; i--)
            {
                var f = Air[i]; if (now < f.Land) continue; Air.RemoveAt(i);
                Hazards.Add((f.Tx, f.Ty, now + EelFightSpec.HazardLife, false)); Events.Add(new Ev("juvenile_land") { X = f.X1, Y = f.Y1 });
            }
        }

        DeckPlayer Target(IList<DeckPlayer> ps) => ps.Where(p => !p.Dead && p.OnCore).OrderBy(p => p.Id).Skip(R.Next(Math.Max(1, ps.Count(q => !q.Dead && q.OnCore)))).FirstOrDefault() ?? ps.FirstOrDefault(p => !p.Dead);

        /// <summary>One step of the fight. Players' positions are read from the DeckPlayers; hits and ring damage go onto them and into Events.</summary>
        public void Tick(float dt, IList<DeckPlayer> ps)
        {
            if (!Started || Dead) return; Now += dt; float now = Now; if (!Live) Slide(dt); else { float nd = 1e9f; foreach (var p in ps) { if (!Stands(p) || !Lane(now, out float lx, out float ly)) continue; float d = OffLane(p.X, p.Y, HomeX, HomeYNow, lx, ly, out _); if (d < nd) { nd = d; _nearX = p.X; _nearY = p.Y; } } }
            // the ring and the gantry: damage a second plus a short stun; hazards: damage a second
            Land(now); Hazards.RemoveAll(h => h.until <= now);      // juveniles and cables go out by themselves
            foreach (var p in ps)
            {
                if (p.Dead) continue;
                if (p.Dragged && Live && now >= p.UnderUntil - 0.55f && now < p.UnderUntil)
                {   // flung back: he flies the last half second
                    if (!p.Flies) { p.Flies = true; p.FlyX = p.X; p.FlyY = p.Y; Throw(p, now, false); } float k = Math.Min(1f, 1f - (p.UnderUntil - now) / 0.55f); p.X = p.FlyX + (p.DragToX - p.FlyX) * k; p.Y = p.FlyY + (p.DragToY - p.FlyY) * k; continue;
                }
                if (p.Dragged && Live && now < p.UnderUntil && Cur != null && Cur.Kind == "grab")
                {   // dragged over the deck by the tail, not whisked off
                    float dx = p.DragToX - p.X, dy = p.DragToY - p.Y, d = Math.Max(0.01f, Dist(dx, dy, 0f, 0f)), step = Math.Min(d, DragSpeed * dt * Math.Min(1f, Math.Max(0f, (now - Cur.Start - 0.25f) * 4f))); p.X += dx / d * step; p.Y += dy / d * step; continue;
                }
                if (p.Dragged) { p.X += (p.DragToX - p.X) * Math.Min(1f, 4f * dt); p.Y += (p.DragToY - p.Y) * Math.Min(1f, 4f * dt); if (now >= p.UnderUntil) Throw(p, now); continue; }
                if (InGrid != null ? InGrid(p) : !p.OnCore) { Hurt(p, RingDps * dt, "ring", now); if (p.StunUntil < now - 1f) p.StunUntil = now + RingStun; }
                else foreach (var h in Hazards) if (h.until > now && (int)p.X == h.x && (int)p.Y == h.y) Hurt(p, HazardDps * dt, "hazard", now);
            }
            if (Shielded) { if (_heldAt < 0f) _heldAt = now; else if (now - _heldAt >= (Live ? 40f : ShieldMax) && Poles.Count > 0) { Pinned = true; Held = false; PinnedPole = Array.IndexOf(EelFightSpec.Poles, Poles[0]); PinUntil = now; Cur = null; running = false; Events.Add(new Ev("shield_timeout")); } }
            else _heldAt = -1f;
            if (Pinned)
            {
                if (now < PinUntil) return;
                Pinned = false; var pole = EelFightSpec.Poles[PinnedPole]; Poles.Remove(pole); PoleUsed++; Hazards.Add((pole.x, pole.y, now + EelFightSpec.CableLife, true)); Events.Add(new Ev("torn") { X = pole.x, Y = pole.y });
                if (PoleUsed >= 4) { Die(now); return; }
                Phase = PoleUsed + 1; NextAttack = now + EelFightSpec.AttackGap(Phase); PinnedPole = -1;
                Held = false; if (Live) { _plan = null; Cur = new Tell { Kind = "hurl", Pole = Array.IndexOf(EelFightSpec.Poles, pole), SerpPhase = Array.IndexOf(EelFightSpec.Poles, pole), Start = now, Hit = now + 2.7f, X = pole.x, Y = pole.y }; Events.Add(new Ev("tell:hurl")); }          // the pole goes with him
                return;
            }
            if (Hp <= MaxHp * Thresholds[Math.Min(PoleUsed, 2)] && PoleUsed < 3 && !Held) { Held = true; }
            Phase = Math.Max(Phase, Math.Min(4, PoleUsed + 1 + (Held ? 1 : 0)));        // held at a threshold = it already fights as the next phase (the shield is up, the parry chance comes from its head slams)
            if (Live) { running = false; LiveTick(dt, ps, now); return; }
            if (Cur == null && !running)
            {
                if (now < NextAttack) return; Begin(ps, now); return;
            }
            if (running) { Run(dt, ps, now); return; }
            if (Cur.Kind == "bite") { BiteTick(dt, ps, now); return; }
            if (now < Cur.Hit) return;
            Resolve(ps, now);
        }

        /// <summary>Option 2: attacks land on fixed positions (EelFightSpec.SlamSpots / TailRows / TailCols), the nearest to where the player stands.</summary>
        static void Snap(Tell c, string kind)
        {
            if (kind == "head") { var s = EelFightSpec.SnapSlam(c.X, c.Y); c.X = s.x; c.Y = s.y; }
            else if (kind == "tail") { if (c.Side < 2) c.Y = EelFightSpec.SnapTo(c.Y, EelFightSpec.TailRows); else c.X = EelFightSpec.SnapTo(c.X, EelFightSpec.TailCols); }
        }

        void Begin(IList<DeckPlayer> ps, float now)
        {
            var t = Target(ps); if (t == null) { NextAttack = now + 1f; return; }
            var kinds = new List<string> { "head", "tail" }; if (Phase < 2) { kinds.Clear(); kinds.Add("head"); }       // phase 1: single head slams only (a blade has something to reach; no tail, no juveniles yet)
            else if (Shielded) { kinds.Clear(); kinds.AddRange(new[] { "head", "tail", "bite", "bite" }); if (Phase >= 3) kinds.Add("serp"); }       // shield up: half the time it bites, the parry chance (the only way to pin it)
            else if (Phase >= 3) { kinds.Add("serp"); kinds.Add("serp"); } if (Phase >= 4) kinds.Add("serp2");
            string k = kinds[R.Next(kinds.Count)];
            Cur = new Tell { Kind = k, Start = now, X = t.X, Y = t.Y }; Snap(Cur, k);
            switch (k)
            {
                case "head":
                    Cur.Hits = Phase < 2 ? 1 : EelFightSpec.HeadHits(R); Cur.Hit = now + EelFightSpec.HeadTelegraph(Phase);
                    Homing(Cur.X > EelFightSpec.CoreW / 2f ? 1 : -1, Cur.Y); break;
                case "bite": Cur.Who = t.Id; Cur.Hit = now + BiteTell; Homing(Cur.X > EelFightSpec.CoreW / 2f ? 1 : -1, Cur.Y); break;
                case "tail": Cur.Side = R.Next(4); Snap(Cur, "tail"); Cur.Hits = 2; Cur.Hit = now + EelFightSpec.TailTelegraph(Phase); Homing(Cur.Side == 1 ? 1 : -1, Cur.Y); break;
                default:
                    Cur.Side = HomeX > EelFightSpec.CoreW / 2f ? 1 : 0; Homing(Cur.Side == 1 ? 1 : -1, HomeYNow);
                    Cur.Centre = EelFightSpec.SerpCentres[R.Next(EelFightSpec.SerpCentres.Length)]; Cur.SerpPhase = EelFightSpec.SerpPhases[R.Next(EelFightSpec.SerpPhases.Length)];
                    Cur.Hit = now + EelFightSpec.SerpTelegraph(Phase); serpRunsLeft = k == "serp2" ? 2 : 1; break;
            }
            Events.Add(new Ev("tell:" + k) { X = Cur.X, Y = Cur.Y });
        }

        void Resolve(IList<DeckPlayer> ps, float now)
        {
            var c = Cur;
            if (c.Kind == "head")
            {
                foreach (var p in ps)
                {
                    if (p.Dead || p.Dragged || Dist(p.X, p.Y, c.X, c.Y) >= EelFightSpec.HeadRadius + EelFightSpec.PlayerRadius) continue;
                    Hurt(p, HeadDmg, "head", now);
                }
                Events.Add(new Ev("slam") { X = c.X, Y = c.Y }); LastSlamAt = now; LastSlamX = c.X; LastSlamY = c.Y; LastSlamKind = 1;
                if (++c.Done < c.Hits) { var t = Target(ps); if (t != null) { c.X = t.X; c.Y = t.Y; Snap(c, "head"); Homing(c.X > EelFightSpec.CoreW / 2f ? 1 : -1, c.Y); } c.Start = now; c.Hit = now + EelFightSpec.HeadTelegraph(Phase); Events.Add(new Ev("tell:head") { X = c.X, Y = c.Y }); return; }      // the next slam is aimed where the player is when ITS telegraph starts
            }
            else if (c.Kind == "tail")
            {
                bool horiz = c.Side < 2;
                foreach (var p in ps)
                {
                    if (p.Dead || p.Dragged) continue; float perp = horiz ? Math.Abs(p.Y - c.Y) : Math.Abs(p.X - c.X); if (perp >= EelFightSpec.TailHalfWidth + EelFightSpec.PlayerRadius) continue;
                    float along = horiz ? (c.Side == 0 ? p.X : EelFightSpec.CoreW - p.X) : (c.Side == 2 ? p.Y : EelFightSpec.CoreH - p.Y);
                    if (along <= EelFightSpec.TailLength + EelFightSpec.PlayerRadius) Hurt(p, TailDmg, "tail", now);
                }
                Events.Add(new Ev("slam") { X = c.X, Y = c.Y }); Splash(ps, now); LastSlamAt = now; LastSlamKind = 2; LastSlamX = c.Side == 0 ? EelFightSpec.TailLength * 0.95f : c.Side == 1 ? EelFightSpec.CoreW - EelFightSpec.TailLength * 0.95f : c.X; LastSlamY = c.Side == 2 ? EelFightSpec.TailLength * 0.95f : c.Side == 3 ? EelFightSpec.CoreH - EelFightSpec.TailLength * 0.95f : c.Y;
                if (++c.Done < c.Hits) { var t = Target(ps); if (t != null) { c.X = t.X; c.Y = t.Y; } c.Side = R.Next(4); Snap(c, "tail"); Homing(c.Side == 1 ? 1 : -1, c.Y); c.Start = now; c.Hit = now + EelFightSpec.TailTelegraph(Phase); Events.Add(new Ev("tell:tail") { X = c.X, Y = c.Y }); return; }
            }
            else
            {   // serpentine (or the double): the telegraph is over, the head runs the band west to east
                running = true; runX = RunFrom(c.Side); runCentre = c.Centre; runPhase = c.SerpPhase; bitten.Clear(); Events.Add(new Ev("run")); return;
            }
            Cur = null; NextAttack = now + EelFightSpec.AttackGap(Phase);
        }

        /// <summary>The bite (Side 0: it rears back, then lunges; 2: a player holds its jaws, mashing; 3: his slam drives the head into the pole `Pole`). Centre = the grip (0..1) for the view.</summary>
        void BiteTick(float dt, IList<DeckPlayer> ps, float now)
        {
            var c = Cur; DeckPlayer who = null; foreach (var p in ps) if (p.Id == c.Who) who = p;
            if (c.Side == 0)
            {
                if (who != null && !who.Dead && !who.Dragged && now < c.Hit - BiteAimLock) { c.X = who.X; c.Y = who.Y; }   // it follows its mark until just before it springs
                if (now >= c.Hit - BiteAimLock && c.Done == 0) { c.Done = 1; Events.Add(new Ev("tell:bite") { X = c.X, Y = c.Y }); }   // locked: the marker goes down where it will strike
                if (now < c.Hit) return;
                if (Live) Along(ps, HomeX, HomeYNow, c.X, c.Y, LaneHalf, BiteReach, BodyDmg, "crush", now);          // his neck goes over whoever stands between
                DeckPlayer par = null;
                foreach (var p in ps) if (!p.Dead && !p.Dragged && Dist(p.X, p.Y, c.X, c.Y) < BiteReach && p.PressAt >= c.Hit - ParryWindow && p.PressAt <= now) { par = p; break; }
                if (par != null && Shielded && PoleFor(c.X, c.Y) >= 0) { c.Side = 2; c.Who = par.Id; c.Centre = 0f; c.Start = now; c.Hit = now + GripTime; par.Presses = 0; Events.Add(new Ev("parry") { Who = par.Id, X = c.X, Y = c.Y }); return; }
                BiteLands(ps, c, now); return;
            }
            if (c.Side == 2)
            {
                if (who == null || who.Dead) { Cur = null; NextAttack = now + EelFightSpec.AttackGap(Phase); return; }
                c.Centre = Math.Max(0f, c.Centre - GripDecay * dt) + who.Presses * GripPerPress; who.Presses = 0;
                if (c.Centre >= 1f) { c.Centre = 1f; c.Side = 3; c.Pole = PoleFor(c.X, c.Y); c.SerpPhase = c.Pole; c.Start = now; c.Hit = now + SlamToPole; Events.Add(new Ev("jawshut") { Who = who.Id, X = c.X, Y = c.Y }); return; }
                if (now >= c.Hit) BiteLands(new List<DeckPlayer> { who }, c, now);   // too slow: the jaws spring open and it bites him
                return;
            }
            if (now < c.Hit) return;
            int pi = c.Pole >= 0 && Poles.Contains(EelFightSpec.Poles[c.Pole]) ? c.Pole : PoleFor(c.X, c.Y);
            float sx = pi >= 0 ? EelFightSpec.Poles[pi].x + 0.5f : c.X, sy = pi >= 0 ? EelFightSpec.Poles[pi].y + 0.5f : c.Y;
            Events.Add(new Ev("slam") { X = sx, Y = sy }); LastSlamAt = now; LastSlamX = sx; LastSlamY = sy; LastSlamKind = 1;
            if (pi < 0 || !Pin(pi, now)) { Cur = null; NextAttack = now + EelFightSpec.AttackGap(Phase); }
        }
        void BiteLands(IList<DeckPlayer> ps, Tell c, float now)
        {
            foreach (var p in ps) if (!p.Dead && !p.Dragged && Dist(p.X, p.Y, c.X, c.Y) < BiteReach) { Hurt(p, BiteDmg, "bite", now); if (!p.Dead) Drag(p, now); }
            Events.Add(new Ev("slam") { X = c.X, Y = c.Y }); LastSlamAt = now; LastSlamX = c.X; LastSlamY = c.Y; LastSlamKind = 1;
            Cur = null; NextAttack = now + EelFightSpec.AttackGap(Phase);
        }
        /// <summary>The standing pole nearest to (x, y), or -1 when every pole is gone.</summary>
        public int NearestPole(float x, float y)
        {
            int best = -1; float bd = float.MaxValue;
            for (int i = 0; i < EelFightSpec.Poles.Length; i++) { if (!Poles.Contains(EelFightSpec.Poles[i])) continue; float d = Dist(x, y, EelFightSpec.Poles[i].x + 0.5f, EelFightSpec.Poles[i].y + 0.5f); if (d < bd) { bd = d; best = i; } }
            return best;
        }

        /// <summary>2026-12-31: a run starts in the water on the side where the eel is (Tell.Side: 0 from the west, 1 from the east) and ends on the other, where it then rests: the body has gone where the head went.</summary>
        public static float RunFrom(int side) => side == 1 ? EelFightSpec.CoreW + 3f : -3f;
        void Run(float dt, IList<DeckPlayer> ps, float now)
        {
            float way = Cur != null && Cur.Side == 1 ? -1f : 1f, nx = runX + way * EelFightSpec.HeadSpeed * dt, lo = Math.Min(runX, nx), hi = Math.Max(runX, nx);
            foreach (var p in ps)
            {
                if (p.Dead || p.Dragged || bitten.Contains(p.Id) || !p.OnCore) continue;
                if (p.X >= lo - 0.5f && p.X <= hi + 0.5f && EelFightSpec.DistToSerp(p.X, p.Y, runCentre, runPhase) < EelFightSpec.BandHalf + EelFightSpec.PlayerRadius)
                { bitten.Add(p.Id); Hurt(p, BiteDmg, "bite", now); if (!p.Dead) Drag(p, now); }
            }
            runX = nx;
            if (way > 0f ? runX < EelFightSpec.CoreW + 3f : runX > -3f) return;
            running = false; serpRunsLeft--; HomeX = runX; HomeYNow = Math.Max(1f, Math.Min(EelFightSpec.CoreH - 1f, EelFightSpec.SerpY(runX, runCentre, runPhase))); Homing(way > 0f ? 1 : -1, HomeYNow);
            if (serpRunsLeft > 0)
            {   // the second band appears once the first head has left the deck
                var c = Cur; c.Second = true; c.Side = 1 - c.Side; c.Centre = EelFightSpec.SerpCentres[R.Next(EelFightSpec.SerpCentres.Length)]; c.SerpPhase = EelFightSpec.SerpPhases[R.Next(EelFightSpec.SerpPhases.Length)];
                c.Hit = now + EelFightSpec.SerpTelegraph2; Events.Add(new Ev("tell:serp2")); return;
            }
            Cur = null; NextAttack = now + EelFightSpec.AttackGap(Phase);
        }

        static float Dist(float ax, float ay, float bx, float by) => (float)Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
    }
}
