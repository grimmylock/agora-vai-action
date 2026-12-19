// Tier 4 boss-ish: "The Preacher" (STORY.md, STORY_DIALOGUE.md "The Siege", Yan 2026-10-29: "sends waves of purple energy out round him (an area attack); dodge them with the dive or stay out of range").
// A tall Obelisk figure in white with a glowing violet psi-core on his back. Unarmed: his only weapon is the pulse - every 7 s (every 4.5 s under half health) he raises his arms
// (a 1.4 s tell: the line "Be still. Be quiet. Be one." and the void-pull effect), then a violet wave rolls out 9 tiles: everyone in it takes 35 damage (less with anomaly resistance) unless
// they are mid-dive (Rt.Untouchable). He is tough (2,500 HP) and walks slowly at you (RtAi). Rule: do NOT break the core - an explosion that touches him cracks it (`Exploded`); he drops
// the core as an item on death (intact: "Tuned Psi-Core" `story_core`; cracked: "Cracked Psi-Core" `story_core_cracked`). Hooks: `Explosions.Blast` (OnBlast), `Rt.WorldTick` (Tick).
// 2026-12-19 (game-designer review, Yan: apply all): Osei says "keep the core whole" when the fight starts and when a player arms a frag grenade; the boss bar shows CORE: INTACT / CRACKED (one byte + his tile in the snapshot,
// NetBits/ApplyNet); his sprite pulses violet while the core is whole and flickers once cracked (a whole-body tint, no separate core sprite); a blast on him plays a crack sound.
// ponytail: the pulse has no art of its own (pixelfx in white-lilac, 2026-12-10: a casting circle at the tell, a ring at the wave, a globe for the shell); no vision-swim screen effect yet; the core isn't a separate target.
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Preacher
    {
        public const string Name = "The Preacher";
        public const int Hp = 1000, Damage = 35, Radius = 9;   // 2026-11-23 (Yan: "normal HP human but forcefield"): a human's health, the field does the rest
        public const float ShieldSeconds = 15f;                 // the force field: up for 15 s, every third of his health lost (at 67% and at 34%), and it calls another wave
        public const int ExtraWaveBatches = 3;
        public const float Gap = 7f, GapHurt = 4.5f, Tell = 1.4f;
        public static HumanEnemy Current; public static bool Exploded, Dead;
        static float _nextAt, _waveAt = -1f, _shieldUntil = -1f; static int _shieldHp, _shields; static bool _dropped, _radioed, _started; static float _warnAt;
        /// <summary>The force field is up: nothing touches him (rounds are deflected, blows and blasts take nothing off).</summary>
        public static bool Shielded(ICombatant u) => Is(u) && Time.time < _shieldUntil;
        public static bool Is(ICombatant u) => Current != null && ReferenceEquals(u, Current);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { if (Current != null) Hazards.ClearOwner(Current); Current = null; Exploded = Dead = _dropped = _radioed = _started = false; _warnAt = 0f; _netBits = 0; _nx = _ny = 0; _nextAt = 0f; _waveAt = -1f; _shieldUntil = -1f; _shields = 0; _shieldHp = 0; }

        public static HumanEnemy Spawn(int x, int y)
        {
            Reset();
            var armor = StoryNpcs.Fixed("Obelisk Exoskeleton") ?? StoryNpcs.Fixed("Obelisk Scientific");
            var h = new HumanEnemy(Name, x, y, "Obelisk", "Master", null, armor) { IsAggroed = true };
            h.MaxHp = h.Hp = Hp; h.Morale = "Steady";
            EncounterState.Enemies.Add(h); Current = h; _nextAt = Time.time + 4f;
            return h;
        }

        /// <summary>Explosions.Blast: a blast on the Preacher cracks the core.</summary>
        public static void OnBlast(ICombatant v)
        {
            if (!Is(v) || Shielded(v) || Exploded) return;
            Exploded = true; Sfx.Play("hit_hard", TacticalGridView.GridToWorld(v.X, v.Y), 1f, 0.05f, 0.6f); CombatFx.PxAt("preach_tell", v.X, v.Y); GameLog.Event("The blast cracks the violet sphere on his back.");
        }

        // ---- the bar and the wire: one byte (bit 0 on, 1 cracked, 2 shield up, 3-7 health in 1/31) + his tile, only while on
        static byte _netBits; static int _nx, _ny;
        static bool Near() { foreach (var q in Player.All) if (q.IsAlive() && CombatantUtil.Distance(Current, q) <= 30) return true; return false; }
        public static bool BarOn(out float hp, out bool cracked, out bool shield)
        {
            if (Net.Mode == Net.Role.Client) { hp = (_netBits >> 3) / 31f; cracked = (_netBits & 2) != 0; shield = (_netBits & 4) != 0; return (_netBits & 1) != 0; }
            hp = Current == null ? 0f : Mathf.Clamp01(Current.Hp / (float)Current.MaxHp); cracked = Exploded; shield = Current != null && Shielded(Current); return Current != null && Current.IsAlive() && Near();
        }
        /// <summary>The unit carrying the core: the host's Preacher, or the mirror standing on his reported tile.</summary>
        public static bool IsCore(ICombatant u) => u is HumanEnemy && (Is(u) || Net.Mode == Net.Role.Client && (_netBits & 1) != 0 && System.Math.Abs(u.X - _nx) <= 1 && System.Math.Abs(u.Y - _ny) <= 1);
        public static byte NetBits() => (byte)(BarOn(out float hp, out bool c, out bool s) ? 1 | (c ? 2 : 0) | (s ? 4 : 0) | (Mathf.RoundToInt(hp * 31f) << 3) : 0);
        public static (short x, short y) NetPos() => ((short)(Current?.X ?? 0), (short)(Current?.Y ?? 0));
        public static void ApplyNet(byte b, short x, short y) { _netBits = b; _nx = x; _ny = y; }
        /// <summary>The violet pulse on his sprite: steady while the core is whole, a stutter once it is cracked.</summary>
        public static bool Cracked => Net.Mode == Net.Role.Client ? (_netBits & 2) != 0 : Exploded;
        public static float Glow(bool cracked) => cracked ? (Mathf.Sin(Time.time * 23f) > 0.3f ? 0.5f : 0f) : 0.25f + 0.2f * Mathf.Sin(Time.time * 3f);

        public static void Tick(float dt)
        {
            if (Current == null) return;
            float now = Time.time;
            if (!Current.IsAlive())
            {
                if (!_dropped)
                {
                    _dropped = true; Dead = true; Hazards.ClearOwner(Current);
                    Player p = null; foreach (var q in Player.All) if (q.IsAlive() && (p == null || CombatantUtil.Distance(Current, q) < CombatantUtil.Distance(Current, p))) p = q;   // co-op: the player nearest the body gets the one core (was Player.Current = the host)
                    if (p != null)
                    {
                        string id = Exploded ? "story_core_cracked" : "story_core";
                        p.AddItem(new InventoryItem { Id = id, Name = Exploded ? "Cracked Psi-Core" : "Tuned Psi-Core", Type = "key", Qty = 1, WeightKg = 3f, Price = 0 });
                        GameLog.Event(Exploded ? "The violet sphere is cracked, flickering, half dead." : "The violet sphere is warm, humming, intact.");
                    }
                }
                return;
            }
            if (Net.Mode == Net.Role.Client) return;
            if (!_started) { _started = true; Story.Radio("Osei", "Keep the core whole. Don't blow him up."); }
            if (now >= _warnAt && Player.All.Any(q => q.IsAlive() && q.ArmedThrowable == "fragGrenade")) { _warnAt = now + 40f; if (!Exploded) Story.Radio("Osei", "Not the grenades! Keep the core whole!"); }
            // 2026-11-23 (Yan: "forcefield 15 second cooldown, activates every 33% HP lost, spawns more waves"): the field
            if (now < _shieldUntil) { Current.Hp = System.Math.Max(Current.Hp, _shieldHp); }
            else if (_shieldUntil > 0f) { _shieldUntil = -1f; GameLog.Event("The violet shell round the Preacher gutters out."); }
            float frac = Current.Hp / (float)Current.MaxHp; int crossed = (frac <= 0.67f ? 1 : 0) + (frac <= 0.34f ? 1 : 0);
            if (crossed > _shields && Current.IsAlive())
            {
                _shields = crossed; _shieldUntil = now + ShieldSeconds; _shieldHp = Current.Hp;
                var sh = Hazards.Add(HazardShape.Disc, "disc", "pale", now, ShieldSeconds, 0.3f, 0, Current); sh.R = 1.8f;   // harmless: fills for 15 s and flashes when the shell drops
                sh.Upd = (h, n) => { var (ex, ey) = Ballistics.Pos(Current); h.Ax = ex; h.Ay = ey; };
                CombatFx.PxAt("preach_shell", Current.X, Current.Y); Sfx.Play("boss_sting", TacticalGridView.GridToWorld(Current.X, Current.Y), 1f, 0f);
                GameLog.Event("A violet shell closes round the Preacher. Nothing gets through it, and more of them are coming out of the woods.");
                Banter.Say(Current, "Be one.", 2); Tier4Story.ExtraWave(ExtraWaveBatches);
            }
            bool hurt = Current.Hp * 2 < Current.MaxHp;
            if (_waveAt < 0f && now >= _nextAt)
            {
                _waveAt = now + Tell;
                Banter.Say(Current, "Be still. Be quiet. Be one.", 2);
                CombatFx.PxAt("preach_tell", Current.X, Current.Y);
                // 2026-12-14 (Yan: fix fairness + co-op): the pulse is a Hazards-kit disc now (round, the marker IS the hit area, dive-immune, synced to clients); it was a 9-tile square with no floor marker.
                var z = Hazards.Add(HazardShape.Disc, "disc", "psy", now, Tell, 0.3f, 0, Current); z.R = Radius; z.Once = true;
                z.Upd = (h, n) => { var (ex, ey) = Ballistics.Pos(Current); h.Ax = ex; h.Ay = ey; };
                z.Hit = (h, p) =>
                {
                    int dealt = Mathf.RoundToInt(Damage * (1f - Mathf.Min(0.75f, p.AnomDR)));
                    p.Hp = System.Math.Max(0, p.Hp - dealt);
                    if (p.IsAlive()) Body.Hit(p, "Torso", 0f, dealt, "Psi");
                    GameLog.Write($"The wave hits you for {dealt}.");
                    if (p.Hp <= 0) TurnLoop.CheckCombatEnd();
                };
                z.Upd(z, now);
                if (!_radioed) { _radioed = true; Story.Radio("Osei", "That's it - the core on his back! That's what we need! Don't hit the sphere! Whatever you do, don't break it!"); }   // once (it repeated on every pulse)
            }
            if (_waveAt >= 0f && now >= _waveAt)
            {
                _waveAt = -1f; _nextAt = now + (hurt ? GapHurt : Gap);
                CombatFx.PxAt("preach_wave", Current.X, Current.Y);
                GameLog.Write("A wave of violet light rolls out from him. Your vision swims.");
            }
        }
    }
}
