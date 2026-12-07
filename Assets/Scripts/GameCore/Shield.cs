// Riot shield (Yan, 2026-12-07): carried in the pack (item Type "shield"); right mouse (aim) raises it when the gun in hand is a pistol or SMG
// (or you have the Shield Wall perk). Raised: the trigger is dead (shield up, gun down), movement is slower, no sprint (aiming already bars it).
// It is a flat plate in front of the bearer (toward the crosshair): any round that crosses it, from either side, from any friend or foe, stops
// there and wears it down - so a friend standing behind is covered, and nobody shoots through it either way. Flanks and back are open.
// Bosses' own rounds ignore it (Boss.Is(shooter)), melee and explosions ignore it, shotgun pellets hit it 1.5x. Durability: Rt.State.ShieldHp.
// Co-op: one byte per player in the snapshot (Net.cs): 0 none, 1+pct durability, +128 while raised.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class Shield
    {
        public const float MaxHp = 400f, Dist = 0.55f, Half = 0.5f, Top = 0.85f, Slow = 0.8f, ShotgunMul = 1.5f;   // durability and numbers are guesses (TO_TEST)

        public static bool Carries(Player p) => p != null && p.Inventory.Items.Any(i => i.Type == "shield");
        public static float Hp(Player p) { var s = Rt.Of(p); return s.ShieldHp < 0f ? MaxHp : s.ShieldHp; }
        public static bool Broken(Player p) => Hp(p) <= 0f;
        /// <summary>Can the gun in hand go with the shield? Pistols and SMGs always; any other gun with the Shield Wall perk; melee never (right mouse throws).</summary>
        public static bool Compatible(Player p)
        {
            var w = p.EquippedWeapon; if (w == null) return true; if (CombatRules.IsMelee(w)) return false;
            string c = CombatRules.Category(w.Db); return c == "sidearm" || c == "smg" || CombatantUtil.HasPerk(p, "ShieldWall");
        }
        /// <summary>Called by Rt.PlayerTick each frame, after Aiming is set.</summary>
        public static void Tick(Player p, Rt.State s, bool down)
        {
            s.ShieldCarry = Carries(p);
            s.Shielded = s.ShieldCarry && s.Aiming && !down && !p.Gunslinging && !Broken(p) && Compatible(p);
        }
        public static byte Wire(Player p) { var s = Rt.Of(p); return (byte)(s.ShieldCarry ? 1 + Mathf.RoundToInt(100f * Hp(p) / MaxHp) + (s.Shielded ? 128 : 0) : 0); }
        public static void FromWire(Rt.State s, byte b) { s.ShieldCarry = b != 0; s.Shielded = b >= 128; if (b != 0) s.ShieldHp = ((b & 127) - 1) * MaxHp / 100f; }
        public static void Absorb(Player p, float dmg)
        {
            var s = Rt.Of(p); bool was = !Broken(p); s.ShieldHp = Mathf.Max(0f, Hp(p) - dmg);
            if (was && s.ShieldHp <= 0f) { s.Shielded = false; if (p == Player.Current) GameLog.Write("Your riot shield breaks!"); }
        }

        /// <summary>Where a round along (dx, dy) from (x0, y0) first crosses a raised shield: distance along it, the bearer; false if none within `range`.</summary>
        public static bool Cross(ICombatant shooter, float x0, float y0, float dx, float dy, float range, float h, out float t, out Player who)
        {
            t = float.MaxValue; who = null;
            if (h > Top || Boss.Is(shooter)) return false;
            foreach (var p in Player.All)
            {
                var s = Rt.Of(p); if (!s.Shielded || !s.AimAt.HasValue || !p.IsAlive()) continue;
                var (bx, by) = Ballistics.Pos(p); float fx = s.AimAt.Value.x - bx, fy = s.AimAt.Value.y - by, fl = Mathf.Sqrt(fx * fx + fy * fy); if (fl < 0.01f) continue;
                fx /= fl; fy /= fl; float cx = bx + fx * Dist, cy = by + fy * Dist;       // the plate's centre; its line runs along (-fy, fx)
                float den = dx * fx + dy * fy; if (Mathf.Abs(den) < 0.001f) continue;       // a round running along the plate
                float tt = ((cx - x0) * fx + (cy - y0) * fy) / den;                        // where the round meets the plate's line
                if (tt <= 0.05f || tt > range || tt >= t) continue;
                float u = (x0 + dx * tt - cx) * -fy + (y0 + dy * tt - cy) * fx;            // how far from the centre along the plate
                if (Mathf.Abs(u) <= Half) { t = tt; who = p; }
            }
            return who != null;
        }
    }
}
