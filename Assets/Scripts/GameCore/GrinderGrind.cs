// 2027-01-01 (Yan: "make it so you can parry his dash attack and theres a struggle, similar to the eel' bite parry, if you win the button mash he's stunned for a few seconds", "While parried it continuosly spins and the character holds his melee weapon against it, sparks fly off too"):
// the Grinder's dashes (Bite, Double Bite, the run across the room) can be caught on a melee weapon. The parry key down in the last ParryWindow seconds before his mouth reaches you: he stops on your blade, still turning, and you mash the key
// (the eel's own numbers, EelDeck). Full: he is stunned StunSeconds and takes double. Too slow: he goes through you. The host decides; a friend's machine gets it with the body (GrinderBody.Write). Drawn by LiveGrinder.Live.cs.
using UnityEngine;

namespace GameCore
{
    public static class GrinderGrind
    {
        public const float StunSeconds = 4f, ArmsLength = 1.1f;
        static Boss.Fight _f; static float _mult, _until, _pressAt, _x, _y; static Player _who; public static float Grip;
        public static void Reset() { _f = null; _who = null; Grip = 0f; GrinderBody.Held = false; }

        /// <summary>His mouth is on q (the lane's blow, host): caught on the blade? In a struggle already, nobody else in the lane is hurt.</summary>
        public static bool Catches(Boss.Fight f, Hazard z, Player q, float mult)
        {
            if (_who != null) return true; float now = Time.time; var s = Rt.Of(q); if (s.GrabAt < now - EelDeck.ParryWindow || !Parry.CanParry(q)) return false;
            if (Parry.Guarding(q) == null) { GameLog.Write("Nothing in your hands can stop that. You need a melee weapon."); return false; }
            (_x, _y) = Ballistics.Pos(q); if (!ExcavatorBoss.Stopped(f, z, _x, _y)) return false;
            _f = f; _who = q; _mult = mult; _until = now + EelDeck.GripTime; _pressAt = s.GrabAt; Grip = 0f; GrinderBody.Held = true; f.Doing = null;
            var fx = CombatFx.Push("parry", q, f.Unit, Parry.Guarding(q)); fx.Now = true; fx.Hit = true; Boss.HitStopPublic(0.12f); GameLog.Event("You hold the Grinder on your blade! Mash the parry key!"); return true;
        }

        public static void Tick(Boss.Fight f, float dt)
        {
            if (_who == null) return; float now = Time.time; var p = _who; var s = Rt.Of(p); if (f != _f || !p.IsAlive() || Body.Down(p) || !Player.All.Contains(p)) { Reset(); return; }
            f.Doing = null; f.StaggerUntil = now + 0.1f; f.NextMoveAt = now + 1f; int tx = Mathf.FloorToInt(_x), ty = Mathf.FloorToInt(_y); p.X = tx; p.Y = ty; Rt.SetOffset(p, _x - tx - 0.5f, _y - ty - 0.5f); Guard(p);
            Grip = Mathf.Max(0f, Grip - EelDeck.GripDecay * dt); if (s.GrabAt > _pressAt) { _pressAt = s.GrabAt; Grip += EelDeck.GripPerPress; } if (Grip < 1f && now < _until) return;
            bool won = Grip >= 1f; Reset(); if (won)
            {
                GrinderBody.Stun(StunSeconds); f.StaggerUntil = now + StunSeconds; f.NextMoveAt = now + StunSeconds + 0.6f; f.ExposedFrom = now; f.ExposedUntil = now + StunSeconds; Rt.AddFocus(p, Parry.PerfectFocus); Boss.ParryMoment();
                CombatFx.Push("stagger", f.Unit, null, null).Now = true; GameLog.Event("You wrench his jaws aside. The Grinder drops, stunned!"); return;
            }
            f.StaggerUntil = -1f; GameLog.Write("Your arms give. He goes through you."); Parry.Unparryable = true; try { Melee.HitUnit(f.Unit, f.Unit.EquippedWeapon, p, _mult); } finally { Parry.Unparryable = false; } Rt.Knockdown(p, 0.8f);
        }

        /// <summary>Who holds him, on any machine (a friend's: whoever stands at his mouth).</summary>
        public static Player Holder()
        {
            if (!GrinderBody.Held) return null; if (!Net.Client) return _who; var h = GrinderBody.Head; Player best = null; float bd = 9f; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p == null || !p.IsAlive()) continue; var (x, y) = Ballistics.Pos(p); float d = (x - h.x) * (x - h.x) + (y - h.y) * (y - h.y); if (d < bd) { bd = d; best = p; } } return best;
        }
        public static bool HoldsNow(Player p, out float free) { free = Mathf.Clamp01(Grip); return p != null && Holder() == p; }
        /// <summary>The blade stays up between him and the mouth (kept at the middle of the guard pose).</summary>
        internal static void Guard(Player p) { var s = Rt.Of(p); var w = Parry.Guarding(p); s.ParryWeapon = w != p.EquippedWeapon ? w : null; s.ParryAt = Time.time - 0.1f; Melee.ChargeOf(p).GuardAt = Melee.T - 0.15f; }
    }
}
