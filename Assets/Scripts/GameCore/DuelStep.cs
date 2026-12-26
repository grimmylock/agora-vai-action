// 2026-12-26 (Yan: "they lack movement in their attacks"; then "Visor for now"): the Visor's feet. Before each blow of a string he springs back off the spot he stands on, and comes in again as the knife goes in, a little to one
// side and then the other. It is where he IS (Rt.SetStep, part of Rt.Offset): rounds, your blade and his picture agree, and at every hit he is back on his spot, so his reach is what it was before.
// Never through a wall or another body. The host runs it; a friend gets it in the boss block (DuelNet). Units: sprite pixels, 16 a tile.
using UnityEngine;

namespace GameCore
{
    public class DuelStep
    {
        public const float FarBack = 12f;                 // the previews went up to 20 on the first blow; 12 (three quarters of a tile) keeps him in reach of a blade while he winds up
        Boss.Move _m; int _i; float _t0, _sl0, _sd0, _sl, _sd;

        /// <summary>Boss.Tick, before anything else this frame.</summary>
        public void Tick(Boss.Fight f, Player p, float now, float dt)
        {
            if (f.Def != Boss.Visor || !f.NewMoves) return; var m = f.Doing;
            if (m == null || m.Effects != null || p == null || f.Broken || f.Finished || now < f.StaggerUntil)
            {
                _m = null; float k = Mathf.Exp(-dt / 0.08f); _sl *= k; _sd *= k; if (Mathf.Abs(_sl) + Mathf.Abs(_sd) < 0.05f) _sl = _sd = 0f;
            }
            else
            {
                int i = m.Hits - f.HitsLeft; if (m != _m || i != _i) { _m = m; _i = i; _t0 = now; _sl0 = _sl; _sd0 = _sd; }
                int pose = PoseOf(m, i); var tr = DuelPose.TravelOf(pose); float back = i == 0 ? tr.back - tr.hit : -(8f - 0.4f * tr.back + tr.hit - DuelPose.TravelOf(PoseOf(m, i - 1)).hit); back = Mathf.Clamp(back, -FarBack, 0f);
                float h = f.StrikeAt, go = Mathf.Max(_t0 + 0.1f, h - DuelPose.StrikeSeconds(pose)), side = i < m.Hits - 1 ? (i % 2 == 1 ? tr.side : -tr.side) : 0f;
                if (now >= go) { float k = Mathf.Clamp01((now - go) / Mathf.Max(0.02f, h - go)); _sl = back * (1f - Mathf.Pow(k, 1.2f)); _sd = side * k; }
                else
                {
                    float t = now - _t0, len = Mathf.Min(0.26f, go - _t0), k = Mathf.SmoothStep(0f, 1f, t / Mathf.Max(0.02f, len)); _sl = _sl0 + (back - _sl0) * k; _sd = _sd0 * (1f - k);
                    if (t > len) _sd += 1.4f * Mathf.Sin((t - len) * 13f);      // never quite still
                }
            }
            if (_sl == 0f && _sd == 0f || p == null) { Rt.SetStep(f.Unit, 0f, 0f, dt); return; }
            var (sx, sy) = Rt.Step(f.Unit); var (hx, hy) = Ballistics.Pos(f.Unit); var (px, py) = Ballistics.Pos(p); hx -= sx; hy -= sy; float dx = px - hx, dy = py - hy, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f) { dx = 1f; dy = 0f; } else { dx /= l; dy /= l; }
            float x = (dx * _sl + dy * _sd) / 16f, y = (dy * _sl - dx * _sd) / 16f, room = Room(f.Unit, hx, hy, x, y); Rt.SetStep(f.Unit, x * room, y * room, dt);
        }
        static int PoseOf(Boss.Move m, int i) => m.Poses[i % m.Poses.Length];
        /// <summary>How much of the way is free (a wall, cover or another body stops him short of it).</summary>
        static float Room(HumanEnemy u, float x, float y, float dx, float dy)
        {
            float l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f) return 1f; float pad = Rt.Radius / l;
            for (float k = 0.1f; k <= 1.001f; k += 0.1f)
            {
                int tx = Mathf.FloorToInt(x + dx * (k + pad)), ty = Mathf.FloorToInt(y + dy * (k + pad)); if (tx == u.X && ty == u.Y || tx == Mathf.FloorToInt(x) && ty == Mathf.FloorToInt(y)) continue;
                if (!TerrainMap.CanEnterTile(tx, ty) || TerrainMap.UnitAt(tx, ty, u) != null) return k - 0.1f;
            }
            return 1f;
        }
        /// <summary>He is moving fast enough to leave ghosts of himself behind (the view; a friend's copy too).</summary>
        public static bool Dashing(ICombatant u) => Rt.StepSpeed(u) > 2.8f && u.IsAlive();
    }
}
