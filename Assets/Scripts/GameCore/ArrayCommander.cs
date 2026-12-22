// Boss (Tier 5, the Antenna Grid's Control Bunker): the Array Commander (STORY.md "The Array Commander fight (Yan)", STORY_DIALOGUE.md, BOSS_ROSTER.md #7; 2026-12-12). A man in grey, veined violet, who works the array.
// The fight is a human duel on Boss.cs (white glint = parry, red = dive) with Yan's rules on top, all in this file:
//  - SHIELD: he is immune (rounds are swatted, his health cannot drop) while his adds live. Kill them all and Tolik bursts in and TACKLES him: the shield drops and he is down (staggered, hittable) for TackleSeconds.
//    When he is back up he calls the next wave (at 66 % and 33 % of his health); kill those, the next tackle. Three waves, three tackles. Tolik is a story beat here, he comes whether or not he travels with you.
//  - BROADCAST: a 3-minute clock from the first blow of the fight. When it runs out the song PEAKS (OnPeak): see there. Breaking the Commander (his health at 0) ends it at once: the song cuts out.
//  - his own blows: Strike (white), Overhead (red), Gravity sphere (a black sphere that drifts toward you: stay out of it), Shockwave (a ring round him that throws you). The sphere and the ring are Hazards-kit shapes ("psy" tint),
//    so they ride the hazard block of the snapshot to every co-op client; the shield, the clock and the wave number ride the boss block (NetExtra / FromNet).
// Co-op: the fight and all damage are host-side (Boss.Tick, Hazards.Tick); the adds scale by AddsPerExtra per extra player; clients see a mirror Fight, the hazards, and the caption from NetExtra.
// NOT built (ponytail): the console and the final-20-seconds thermite (Pavel's burn / fade routes need the P5-1 page, STORY_PAVEL_ARC.md), the "quiet after" (every mutant turns to the centre), Tolik as a unit (he is log lines,
// a radio voice, a shake and a stagger: no sprite), art for the shield (a placeholder pixelfx shell and a blue bar), the reward is a key item only (no riot-shield item yet), the HP and damage numbers are guesses.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class ArrayCommander
    {
        public const string Lair = "Control Bunker", Done = "array_done", PeakFlag = "array_peak", KeyId = "story_broadcast_key";
        public const float Broadcast = 180f, HallWake = 7f, TackleSeconds = 3f, SphereR = 2.2f, SphereSeconds = 2.4f, SphereDrift = 1.4f, ShieldTimeout = 10f, ShieldHardCap = 60f, RingR = 4.6f, RingBand = 1.8f;
        public const int AddsPerWave = 6, AddsPerExtra = 3;
        static readonly float[] WaveAt = { 1.01f, 0.66f, 0.33f };       // share of his health at which each wave is called (the first at once)

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Array Commander", Title = "THREE MINUTES", Weapon = "ObeliskRitualBlade", Armor = "ArrayPlate", Hp = 70000, Faction = "Obelisk", Rank = "Legend", DoneFlag = Done, Vanishes = false,
            StepSeconds = 0.4f, Recover = 1.0f, Breathers = false, Phase2Line = "The black sphere between his hands is the size of a car.",
            Moves = new[]
            {
                new Boss.Move { Name = "Strike", Wind = 0.9f, Mult = 0.9f, Weight = 3, Poses = new[] { 0 }, Open = 1.6f },
                new Boss.Move { Name = "Overhead", Wind = 1.1f, Danger = true, Mult = 1.4f, Weight = 2, Poses = new[] { 0 }, Open = 2.0f },
                new Boss.Move { Name = "Gravity sphere", Wind = 1.2f, Danger = true, MinDist = 3f, MaxDist = 14f, Effects = new[] { "gsphere" }, Mult = 1.0f, Weight = 3, Cooldown = 5f, Poses = new[] { 0 }, Open = 1.8f, NoCounter = true },
                new Boss.Move { Name = "Shockwave", Wind = 1.1f, Danger = true, MinDist = 0f, MaxDist = 5f, Effects = new[] { "gring" }, Mult = 1.1f, Weight = 2, Cooldown = 6f, Poses = new[] { 0 }, Open = 2.0f, NoCounter = true },
            },
        };
        static ArrayCommander() { Def.Defeated = Defeated; }

        public static Boss.Fight Current; static int _wave; static float _startAt, _tackleUntil = -1f, _nextPeakSphere, _timeoutAt = -1f, _shieldSince; static bool _shield, _peaked, _asking, _ended; static int _shieldHp;
        static readonly List<HumanEnemy> Adds = new List<HumanEnemy>();
        // a client's copy (NetExtra -> FromNet)
        static bool _netShield, _netPeak; static float _netLeftAt = -1f; static int _netGuards;

        public static void Reset() { Current = null; _wave = 0; _startAt = 0f; _tackleUntil = -1f; _timeoutAt = -1f; _shield = _peaked = _asking = _ended = false; _shieldHp = 0; Adds.Clear(); _netShield = _netPeak = false; _netLeftAt = -1f; _netGuards = 0; }
        public static bool Is(string fx) => fx == "gsphere" || fx == "gring";
        public static bool Shielded(ICombatant u) => u != null && Current != null && ReferenceEquals(u, Current.Unit) && _shield;
        public static int Wave => _wave;
        /// <summary>Seconds of broadcast left (host: the clock; client: what the snapshot said); 0 once it has peaked or the song is cut.</summary>
        public static float Left(Boss.Fight f) { if (f == null || f.Def != Def) return 0f; if (f.Mirror) return _netLeftAt < 0f ? 0f : Mathf.Max(0f, _netLeftAt - Time.time); return Current == f && !_ended ? Mathf.Max(0f, _startAt + Broadcast - Time.time) : 0f; }
        public static bool ShieldUp(Boss.Fight f) => f != null && f.Def == Def && (f.Mirror ? _netShield : _shield);
        /// <summary>Guards still alive (host: the list; client: the snapshot).</summary>
        public static int Guards(Boss.Fight f) => f == null || f.Def != Def ? 0 : f.Mirror ? _netGuards : Adds.Count;
        public static bool Peaked(Boss.Fight f) => f != null && f.Def == Def && (f.Mirror ? _netPeak : _peaked);
        /// <summary>The line under the boss bar: the clock and what is up.</summary>
        public static string Caption(Boss.Fight f)
        {
            if (f == null || f.Def != Def || f.Broken || f.Finished) return ""; float l = Left(f); int s = Mathf.CeilToInt(l);
            string clock = Peaked(f) ? "<color=#c070ff>THE SONG PEAKS</color>" : $"BROADCAST {s / 60}:{s % 60:00}";
            return clock + (ShieldUp(f) ? $"   <color=#6aa8ff>SHIELD: KILL HIS GUARDS   GUARDS {Guards(f)}</color>" : "");
        }

        // ---------------- the wire (NetWorld.WriteBosses / ApplyBosses) ----------------
        /// <summary>One ushort per boss: bit 15 shield, bit 14 peaked, bits 8-13 the guards alive, the low 8 bits the seconds of broadcast left (max 180) (0 for any other boss).</summary>
        public static ushort NetExtra(Boss.Fight f) => f == null || f.Def != Def ? (ushort)0 : (ushort)((_shield ? 0x8000 : 0) | (_peaked ? 0x4000 : 0) | (Mathf.Clamp(Adds.Count, 0, 63) << 8 & 0x3F00) | Mathf.Clamp(Mathf.CeilToInt(Left(f)), 0, 0xFF));
        public static void FromNet(Boss.Fight f, ushort x) { if (f == null || f.Def != Def) return; _netShield = (x & 0x8000) != 0; _netPeak = (x & 0x4000) != 0; _netLeftAt = Time.time + (x & 0xFF); _netGuards = (x >> 8) & 0x3F; }

        // ---------------- the fight ----------------
        /// <summary>Rt.WorldTick: wake him when someone reaches the bunker, then run the shield, the waves, the clock.</summary>
        public static void Tick(float dt)
        {
            if (Net.Mode == Net.Role.Client) return;
            if (Current != null && (Current.Gone || !Boss.Fights.Contains(Current))) Reset();
            if (Current == null) { Wake(); return; }
            var f = Current; var h = f.Unit; float now = Time.time;
            if ((f.Broken || f.Finished) && !_ended) { End(f); return; }
            if (_ended) return;
            Adds.RemoveAll(a => a == null || !a.IsAlive());
            if (_shield)
            {
                if (h.Hp < _shieldHp) h.Hp = _shieldHp;                                              // nothing gets through while his guards live
                if (Adds.Count <= 2 && _timeoutAt < 0f) _timeoutAt = now + ShieldTimeout;      // Yan 2026-12-19: a straggler cannot stall the fight
                if (Adds.Count == 0 || now >= _timeoutAt && _timeoutAt >= 0f || now >= _shieldSince + ShieldHardCap) Tackle(f, now);
            }
            else if (now >= _tackleUntil && _wave < WaveAt.Length && h.Hp <= h.MaxHp * WaveAt[_wave]) CallWave(f, now);
            if (!_peaked && now >= _startAt + Broadcast) OnPeak(f, now);
            else if (_peaked && now >= _nextPeakSphere && !f.Broken) { _nextPeakSphere = now + 6f; var t = Nearest(f); if (t != null) Sphere(f, now, 1.0f, t); }
        }

        static void Wake()
        {
            if (_asking || Story.Has(Done) || Player.Current == null || Story.Step("array") < 7) return;   // the story wakes him (Tier5Story): thermite in hand, the hall reached
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Tier5Story.Hall); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= HallWake)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y + 1); Intro(x, y);
        }

        /// <summary>The control hall scene (STORY_DIALOGUE.md "The Array Commander"), then the fight. Used by the story trigger and the Testing Ground.</summary>
        public static void Intro(int x, int y)
        {
            _asking = true; Story.Cutscene(x + 0.5f, y + 0.5f, 2.0f);
            GameLog.Event("A control hall. The array hums so loud it shakes dust from the ceiling. A man in grey, his skin veined violet, a black sphere growing between his hands.");
            Story.Talk("The Array Commander", new[] { "You carried our engineer across three regions. Do you know what you have cost us? Nothing. We have time. We are very patient.", "Three minutes, and the song reaches every mind from here to the Reactor. Kneel, and you will still be yourself. A quieter self." },
                new[] { "(Fight.)", "Lev Marchuk says hello." }, i =>
                {
                    _asking = false; if (i == 1) Story.Talk("The Array Commander", new[] { "...Marchuk. Still alive. Still drinking, I would guess. Still doing nothing." }, null, null, null);
                    Spawn(x, y);
                }, null);
        }

        public static Boss.Fight Spawn(int x, int y)
        {
            Reset(); var f = Boss.Spawn(Def, x, y); Current = f; Rt.SetOffset(f.Unit, 0f, 0f);
            _startAt = Time.time; f.NextMoveAt = Time.time + 2.2f; _nextPeakSphere = 0f;
            GameLog.Event("The broadcast has started. Three minutes.");
            CallWave(f, Time.time);
            return f;
        }

        static void CallWave(Boss.Fight f, float now)
        {
            var h = f.Unit; int n = AddsPerWave + AddsPerExtra * Mathf.Max(0, Player.All.Count - 1) + 2 * _wave; string rank = _wave == 0 ? "Professional" : "Expert"; var t = Nearest(f);
            for (int i = 0; i < n; i++)
            {
                var (w, _) = EncounterGeneration.PickFactionLoadout("Obelisk", rank, 5, i == 0); var a = ArmorDatabase.Get("tier5", "ArraySuit"); var m = new HumanEnemy("Fanatic", 0, 0, "Obelisk", rank, w, a) { IsAggroed = true };
                double ang = (i + 0.5) / n * System.Math.PI * 2, r = 5 + (i % 2) * 2; var (px, py) = TerrainMap.FindNearestEnterable(h.X + Mathf.RoundToInt((float)(System.Math.Cos(ang) * r)), h.Y + Mathf.RoundToInt((float)(System.Math.Sin(ang) * r)), 8);
                m.X = px; m.Y = py; EncounterState.Enemies.Add(m); Adds.Add(m);
            }
            _wave++; _shield = true; _shieldHp = h.Hp; _tackleUntil = -1f; _timeoutAt = -1f; _shieldSince = now;
            CombatFx.PxAt("preach_shell", h.X, h.Y); Sfx.Play("boss_sting", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0f);       // a placeholder shell: no art of its own yet
            GameLog.Event(_wave == 1 ? "A shimmering shield closes in front of him. His guards come out of the dark. Nothing touches him while they live." : "He lifts a hand. More of them, and the shield is back.");
            Banter.Say(h, _wave == 1 ? "Kneel." : "More.", 2);
        }

        static void Tackle(Boss.Fight f, float now)
        {
            var h = f.Unit; _shield = false; _timeoutAt = -1f; _tackleUntil = now + TackleSeconds; f.Doing = null; f.StaggerUntil = now + TackleSeconds; f.OpenUntil = -1f; f.NextMoveAt = f.StaggerUntil + 0.6f;
            Hazards.ClearOwner(f); Boss.HitStop(0.3f); Sfx.Play("hit_hard", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.03f, 0.5f); CombatFx.Push("stagger", h, null, null).Now = true;
            if (_wave < WaveAt.Length) Story.Radio("Tolik", "Gertrude! Full power! (a crash) Hello! Sorry I'm late! I followed the screaming!");
            else Story.Radio("Tolik", "Gotcha! Hold him - hold him - NOW!");
            GameLog.Event("Tolik slams into the commander. The shield flickers out. He is down: hit him.");
        }

        /// <summary>The clock ran out (Yan's call, 2026-12-12: the song peaks and the fight goes on): every mutant and fanatic on the map is alerted to the players, and he throws a sphere every 6 s on top of his own. No instant fail.</summary>
        static void OnPeak(Boss.Fight f, float now)
        {
            _peaked = true; _nextPeakSphere = now + 2f; Story.Set(PeakFlag); int n = 0;
            foreach (var m in EncounterState.Enemies.Where(m => m.IsAlive() && m != f.Unit)) { m.IsAggroed = true; n++; }
            Boss.Splash("THE SONG PEAKS", "every mind from here to the Reactor"); Sfx.Play("boss_sting", null, 1f, 0f, 0.7f); Boss.HitStop(0.3f);
            GameLog.Event("The array screams. Something far off answers, and then everything near you does.");
        }

        static void End(Boss.Fight f)
        {
            _ended = true; _shield = false; Hazards.ClearOwner(f);
            foreach (var a in Adds) if (a != null && a.IsAlive()) { a.IsAggroed = false; RtAi.Hold(a, 3f); } Adds.Clear();
            GameLog.Event("The song cuts out. Silence. Dust settling.");
            Story.Radio("Tolik", "...Is it supposed to be that quiet?");
        }

        /// <summary>His execution: the array is dead; the broadcast key is in his coat.</summary>
        public static void Defeated(Player p, HumanEnemy h)
        {
            Story.Set(Done); if (Story.Has("core_sold_garrison") && !h.Inventory.Items.Any(i => i.Id == "story_core")) { h.Inventory.Items.Add(new InventoryItem { Id = "story_core", Name = "Preacher's Core", Type = "key", Qty = 1, WeightKg = 1f, Price = 0 }); Story.Set("core_recovered"); }
            if (!h.Inventory.Items.Any(i => i.Id == KeyId)) h.Inventory.Items.Add(new InventoryItem { Id = KeyId, Name = "Broadcast Key", Type = "key", Qty = 1, WeightKg = 0.1f, Price = 0 });
            Story.Journal("The Array: the array is dead. The converted Obelisk stay converted - but \"those\" have lost their leash.");
            GameLog.Event("On the commander's collar, a small brass key: the broadcast key.");
        }

        // ---------------- his own blows (Boss.Begin -> Telegraph; Boss.Land -> Land) ----------------
        static Player Nearest(Boss.Fight f) { Player b = null; int bd = int.MaxValue; foreach (var q in Player.All) { if (!q.IsAlive() || Body.Down(q)) continue; int d = CombatantUtil.Distance(f.Unit, q); if (d < bd) { bd = d; b = q; } } return b; }
        static System.Action<Hazard, Player> Blow(Boss.Fight f, float mult, float knock) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
            Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (knock > 0f) Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? knock * 0.5f : knock);
        };

        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; float tele = Mathf.Max(Hazards.MinTele, f.StrikeAt - now);
            if (m.Effects[0] == "gring")
            {
                var z = Hazards.Add(HazardShape.Ring, "ring", "psy", now, tele, 0.3f, 0, f); z.R = RingR; z.Width = RingBand; z.Sight = true; z.Hit = Blow(f, Boss.MultOf(m, 0), 0.8f);
                z.Upd = (th, n) => { var (x, y) = Ballistics.Pos(f.Unit); th.Ax = x; th.Ay = y; };
            }
            else { var t = Nearest(f); if (t != null) Sphere(f, now, tele, t, Boss.MultOf(m, 0)); }
        }
        public static void Land(Boss.Fight f, string fx) { if (fx == "gring") { Boss.HitStop(0.06f); Sfx.Play("hit_hard", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.03f, 0.5f); } }

        /// <summary>A black sphere appears where `t` stands (it stops tracking AimLock before it goes bright), then drifts toward the nearest player while it hurts.</summary>
        static void Sphere(Boss.Fight f, float now, float tele, Player t, float mult = 1f)
        {
            var (tx, ty) = Ballistics.Pos(t); var z = Hazards.Add(HazardShape.Disc, "disc", "psy", now, tele, SphereSeconds, 0, f); z.R = SphereR; z.Once = true; z.Ax = tx; z.Ay = ty; z.Hit = Blow(f, mult, 0.5f);
            float last = -1f;
            z.Upd = (th, n) =>
            {
                if (n < th.TautAt - Hazards.AimLock && t.IsAlive()) { var (ax, ay) = Ballistics.Pos(t); th.Ax = ax; th.Ay = ay; }
                else if (n >= th.TautAt)
                {
                    if (last < 0f) last = n; float dt = n - last; last = n;
                    var q = Nearest(f); if (q != null && dt > 0f) { var (qx, qy) = Ballistics.Pos(q); float dx = qx - th.Ax, dy = qy - th.Ay, l = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); th.Ax += dx / l * SphereDrift * dt; th.Ay += dy / l * SphereDrift * dt; }
                }
            };
            z.Upd(z, now);
        }
    }
}
