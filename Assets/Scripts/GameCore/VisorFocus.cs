// 2026-12-11 (Yan, on the Visor in co-op: "he chooses one player to focus every 10 to 15 seconds, if other players shoot him during that time he disappears in a puff of smoke, re-appears behind the player that shot him
// and 'snaps their neck' ... leaves that player on the ground stunned for 5 s, does 500 damage"). With two or more players standing, the Visor hunts one chosen player (Rt.TargetOf asks VisorFocus.Of); a round from
// anyone else (a round swatted or landed, or a melee blow) makes him vanish in a puff of smoke, reappear behind the shooter and, after a telegraphed beat (the hazard kit's 0.6 s: a dive gets you out of it), snap their neck: 500 damage
// through Player.TakeDamage (so the down / bleed-out rules apply, no instant death) and 5 s on the ground. Alone nothing changes (no other shooter). Co-op: the host decides; the disc is a hazard (it rides the snapshot),
// the puffs are px effects, the stun is the player's own prone state. Not built: a bespoke two-body neck-snap animation (he plays his execution pose; the victim just drops) - Yan decides if he wants it.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class VisorFocus
    {
        public const float MinS = 10f, MaxS = 15f, Cooldown = 6f, Telegraph = 0.7f, StunSeconds = 5f; public const int Damage = 500;

        static bool Standing(Player q) => q != null && q.IsAlive() && !Body.Down(q);
        static int StandingCount() { int n = 0; foreach (var q in Player.All) if (Standing(q)) n++; return n; }

        /// <summary>Rt.TargetOf: the player the Visor hunts, or null (alone, or not the Visor): then the nearest one as ever.</summary>
        public static Player Of(ICombatant u)
        {
            if (!(Boss.Of(u) is Boss.Fight f) || f.Def != Boss.Visor || f.Mirror || f.Finished || f.Broken || StandingCount() < 2) return null;
            float now = Time.time;
            if (!Standing(f.Focus) || now >= f.FocusUntil)
            {
                var pool = Player.All.Where(Standing).Where(q => q != f.Focus).ToList(); if (pool.Count == 0) return null;
                f.Focus = pool[Random.Range(0, pool.Count)]; f.FocusUntil = now + Random.Range(MinS, MaxS);
            }
            return f.Focus;
        }

        /// <summary>Gunplay and Melee.Strike: a round (landed or swatted) or a blow meets the Visor from `shooter`.</summary>
        public static void Shot(ICombatant target, ICombatant shooter)
        {
            if (!(Boss.Of(target) is Boss.Fight f) || f.Def != Boss.Visor || f.Mirror || Net.Client || !(shooter is Player sp) || f.Focus == null || sp == f.Focus || !Standing(sp) || StandingCount() < 2) return;
            float now = Time.time; if (now < f.SnapCool || f.Finished || f.Broken || now < f.StaggerUntil) return;
            f.SnapCool = now + Cooldown; Snap(f, sp);
        }

        static void Snap(Boss.Fight f, Player victim)
        {
            var h = f.Unit; CombatFx.PxAt("smoke_bomb", h.X, h.Y);
            int dx = System.Math.Sign(victim.X - h.X), dy = System.Math.Sign(victim.Y - h.Y); if (dx == 0 && dy == 0) dx = 1;
            var (bx, by) = TerrainMap.FindNearestEnterable(victim.X + dx, victim.Y + dy);        // behind them: on the far side from where he was
            if (TerrainMap.UnitAt(bx, by, h) != null) (bx, by) = TerrainMap.FindNearestEnterable(victim.X - dy, victim.Y + dx);
            Rt.Teleport(h, bx, by); CombatFx.PxAt("smoke_bomb", bx, by);
            f.Doing = null; f.OpenUntil = -1f; f.NextMoveAt = Time.time + Telegraph + 1.6f; f.GlintDue = -1f;
            var mc = Melee.ChargeOf(h); mc.PoseKey = f.Def.PoseKey; mc.Move = 5; mc.From = -1f; mc.SwingFrom = Melee.T;      // his execution pose winds up behind them; it lets go with the hit
            var z = Hazards.Add(HazardShape.Disc, "disc", "pale", Time.time, Telegraph, 0.15f, 0, f); z.Ax = victim.X + 0.5f; z.Ay = victim.Y + 0.5f; z.R = 1.3f; z.Once = true;
            z.Hit = (zz, q) =>
            {
                if (q != victim || f.Finished || f.Broken) return;
                mc.SwingFrom = -1f; mc.SwungAt = Melee.T; var fx = CombatFx.Push("finisher", h, q, null); if (fx != null) fx.Now = true; Boss.HitStop(0.12f);
                q.TakeDamage(Damage); Rt.Knockdown(q, StunSeconds); GameLog.Write("He is behind you. Your neck cracks.");
            };
            Sfx.Play("swing", TacticalGridView.GridToWorld(bx, by), 0.9f, 0.03f, 0.5f);
        }
    }
}
