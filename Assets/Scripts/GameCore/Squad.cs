// 2026-12-18 (Yan: "Add a 'squad control' wheel by pressing and holding some key (maybe Z if not already used by something)" - Attack enemies (attacks on sight) / Defend only (only attacks if it or
// player being attacked) / Ignore combat; "pressing the mouse middle button pings a place, and if an enemy is pinged the squad/dog focuses it"; "make it 60 tiles range max").
// Per player (co-op): the order and the ping ride the Input packet (Rt.Input.Order / Ping, Net.EncodeInput), the host applies them here (PlayerController -> Apply). Your squad = your hound
// (Hound.cs) and, for the host, the hired Wanderer / Pavel (Companion.Act). Z: a tap still rests (out of combat), held SquadWheel.HoldSeconds it opens the wheel (HudView.Squad.cs);
// letting go picks the option the mouse moved toward. A ping shows to everyone as a "px" event ("ping" / "ping_focus", CombatFxView.Ping.cs).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameCore
{
    public static class Squad
    {
        public const byte Attack = 1, Defend = 2, Ignore = 3;   // the wire values (Rt.Input.Order)
        public const int MaxRange = 60;                          // Yan: "make it 60 tiles range max": how far from you your squad goes for anything
        public const float PingPick = 1.6f;                      // tiles from the ping to an enemy's drawn body that still counts as pinging it
        public static readonly string[] Names = { "", "Attack on sight", "Defend only", "Ignore combat" };

        static readonly Dictionary<Player, byte> Modes = new Dictionary<Player, byte>();
        static readonly Dictionary<Player, Mutant> Focus = new Dictionary<Player, Mutant>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { Modes.Clear(); Focus.Clear(); }

        public static byte ModeOf(Player p) => p != null && Modes.TryGetValue(p, out var m) ? m : Defend;   // Defend: what the hound did before the wheel
        /// <summary>The enemy this player pinged, while it lives and is within MaxRange of them.</summary>
        public static Mutant FocusOf(Player p)
        {
            if (p == null || !Focus.TryGetValue(p, out var f)) return null;
            if (f == null || !f.IsAlive() || !EncounterState.Enemies.Contains(f) || CombatantUtil.Distance(p, f) > MaxRange) { Focus.Remove(p); return null; }
            return f;
        }

        /// <summary>Host: this player's order and ping for the frame (the local player's devices or a joined player's packet).</summary>
        public static void Apply(Player p, Rt.Input i)
        {
            if (p == null) return;
            if (i.Order >= Attack && i.Order <= Ignore && ModeOf(p) != i.Order) { Modes[p] = i.Order; Say(p, "Squad: " + Names[i.Order].ToLowerInvariant() + "."); }
            if (i.Order == SquadWheel.Special) Hound.OrderSpecial(p);
            if (i.Ping && i.Mouse.HasValue) Ping(p, i.Mouse.Value.x, i.Mouse.Value.y);
        }

        /// <summary>A ping at (x, y) in tile space: an enemy there becomes the squad's focus, otherwise it marks the spot (and drops the focus).</summary>
        public static void Ping(Player p, float x, float y)
        {
            Mutant best = null; float bd = PingPick * PingPick;
            foreach (var e in EncounterState.Enemies)
            {
                if (!e.IsAlive() || Companion.Is(e) || EnemyAI.FriendlyToPlayer(e, p) || !Vision.Shows(e) && Net.Mode == Net.Role.Off) continue;   // (solo: only what you can see; the host can't judge a friend's sight)
                var (ex, ey) = Ballistics.Pos(e); float d = (ex - x) * (ex - x) + (ey - y) * (ey - y);
                if (d < bd) { bd = d; best = e; }
            }
            int tx = Mathf.FloorToInt(x), ty = Mathf.FloorToInt(y);
            if (best != null && CombatantUtil.Distance(p, best) <= MaxRange)
            {
                Focus[p] = best; var fx = CombatFx.Push("px", best, null); fx.Px = "ping_focus"; fx.Now = true;   // (on the enemy: the mark rides it)
                Say(p, $"Squad: on the {best.Name}!");
            }
            else { Focus.Remove(p); CombatFx.PxAt("ping", tx, ty); }
        }

        static void Say(Player p, string line) { if (p == Player.Current) GameLog.Write(line); }   // ponytail: the line shows on the host's log only (the ping itself shows to everyone)
    }

    /// <summary>The Z key on this machine: a tap (rest) or a hold (the wheel), and the option picked on release. Read by Rt.Read (Order) and drawn by HudView.Squad.cs.</summary>
    public static class SquadWheel
    {
        public const float HoldSeconds = 0.22f, DeadZone = 30f;   // pixels the mouse must move from where the wheel opened before an option lights
        public const byte Special = 9;   // the order a tap of Z sends (Rt.Input.Order, so a joined player's tap reaches the host too)
        public static bool Open, Tapped; public static byte Hover; public static Vector2 Center;
        static bool _down; static float _at; static byte _pending;

        public static void Tick(Keyboard k, Mouse m)
        {
            Tapped = false;
            bool z = k != null && k.zKey != null && k.zKey.isPressed; Vector2 mp = m != null && m.position != null ? m.position.ReadValue() : Vector2.zero;
            if (z && !_down) { _down = true; _at = Time.unscaledTime; Center = mp; Hover = 0; }
            if (_down && z && !Open && Time.unscaledTime - _at >= HoldSeconds) { Open = true; Center = mp; }
            if (Open) Hover = Sector(mp - Center);
            if (_down && !z) { _down = false; if (Open) { _pending = Hover; Open = false; } else { Tapped = true; _pending = Special; } }   // Yan, 2026-12-20: "unbind rest from Z, Z uses it on command": a tap orders the hound's special
        }
        /// <summary>Up = Attack, lower left = Defend, lower right = Ignore (the wheel's layout); 0 inside the dead zone.</summary>
        public static byte Sector(Vector2 d)
        {
            if (d.x * d.x + d.y * d.y < DeadZone * DeadZone) return 0;
            float a = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;     // screen space: y up
            return a >= 30f && a < 150f ? Squad.Attack : (a >= 150f || a < -90f) ? Squad.Defend : Squad.Ignore;
        }
        public static byte TakeOrder() { var o = _pending; _pending = 0; return o; }
        public static void Close() { Open = false; _down = false; Hover = 0; }
    }
}
