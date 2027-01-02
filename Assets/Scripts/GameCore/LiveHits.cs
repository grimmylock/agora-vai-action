// 2026-12-31 (Yan: "fix the bullet hits"): the live bosses that are hit where they are drawn (the eel piece by piece, LiveEel.Hits.cs; the Orderly and the Specimen on the very mesh, LiveOrderly.Hits.cs, LiveSpecimen.Hits.cs). Asked by Ballistics (rounds), Rt (the crosshair) and Melee.
namespace GameCore
{
    public static class LiveHits
    {
        public static bool Of(ICombatant u) => LiveEel.Hits(u) || LiveOrderly.Hits(u) || LiveSpecimen.Hits(u) || LiveGrowths.Hits(u) || LiveGrinder.Hits(u) || LiveWeaver.Hits(u);
        /// <summary>The crosshair at (ax, ay): is it on him, and on the floor under which part of him?</summary>
        public static bool Aimed(ICombatant u, float ax, float ay, out float fx, out float fy, out float high) => LiveEel.Hits(u) ? LiveEel.Aimed(ax, ay, out fx, out fy, out high) : LiveSpecimen.Hits(u) ? LiveSpecimen.Aimed(u, ax, ay, out fx, out fy, out high) : LiveGrowths.Hits(u) ? LiveGrowths.Aimed(u, ax, ay, out fx, out fy, out high) : LiveGrinder.Hits(u) ? LiveGrinder.Aimed(u, ax, ay, out fx, out fy, out high) : LiveWeaver.Hits(u) ? LiveWeaver.Aimed(ax, ay, out fx, out fy, out high) : LiveOrderly.Aimed(ax, ay, out fx, out fy, out high);
        /// <summary>A round from (x0, y0) along (dx, dy) at height h: where it first meets him, and in what.</summary>
        public static bool Struck(ICombatant u, float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side, out string part) { part = "Body"; return LiveEel.Hits(u) ? LiveEel.Struck(x0, y0, dx, dy, range, h, behind, pad, out at, out side) : LiveSpecimen.Hits(u) ? LiveSpecimen.Struck(u, x0, y0, dx, dy, range, h, behind, pad, out at, out side, out part) : LiveGrowths.Hits(u) ? LiveGrowths.Struck(u, x0, y0, dx, dy, range, h, behind, pad, out at, out side, out part) : LiveGrinder.Hits(u) ? LiveGrinder.Struck(u, x0, y0, dx, dy, range, h, behind, pad, out at, out side, out part) : LiveWeaver.Hits(u) ? LiveWeaver.Struck(x0, y0, dx, dy, range, h, behind, pad, out at, out side, out part) : LiveOrderly.Struck(x0, y0, dx, dy, range, h, behind, pad, out at, out side, out part); }
        /// <summary>The nearest place of him a blade can reach from (px, py).</summary>
        public static (float x, float y) Near(ICombatant u, float px, float py) => LiveEel.Hits(u) ? LiveEel.Near(px, py) : LiveSpecimen.Hits(u) ? LiveSpecimen.Near(u, px, py) : LiveGrowths.Hits(u) ? LiveGrowths.Near(u, px, py) : LiveGrinder.Hits(u) ? LiveGrinder.Near(u, px, py) : LiveWeaver.Hits(u) ? LiveWeaver.Near(px, py) : LiveOrderly.Near(px, py);
    }
}
