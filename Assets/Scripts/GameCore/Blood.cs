// 2026-12-02 (Yan: "the game feels like a video ... hitting someone paints a blood spatter into the ground instead of spilling out of the person ... shooting someone should spill blood onto the wall behind him but not like
// *pop* now it's the bloody wall sprite, more like the wall is an actual physical thing and the blood is as well"; and: "only hits on a human target below 50% create the blood effect and the trickle effect, that way it
// feels like the armor did something at the start of the fight"): blood as a small simulation instead of a stamped picture.
//  - A hit on a bleeding human (a player, a human enemy, a husk; NOT a creature boss or a mutant) throws droplets out of the wound along the way the round was going: each has a position, a height above the floor
//    (the view is 3/4, so height is a drawn lift), a velocity and gravity. They fly through the same tile grid the bullets use: a wall or a tall piece of cover catches them and is STAINED at the spot they hit it
//    (a stain on that wall face, with a run down it); the floor catches the rest and they spot the ground. Nothing is drawn all at once: it travels and lands.
//  - A bleeding human (below half health) drips: a wound is an emitter on the body that drops a bead every half second or so from where he is NOW, so a man who walks away leaves a trail.
//  - "Bleeding" = a human at or below half of his maximum health after the hit. Above it a hit draws no blood at all (a spark and the flinch only): the armour did something. Mutants and creature bosses keep the
//    old puff-and-splat. Cosmetic only: every machine simulates its own droplets from the same hit events (CombatFxView.Wound), nothing is networked, saved or part of the rules.
// The view (CombatFxView.DrawBlood) draws Drops as streaks and Stains as splats; this file is pure logic and runs in the harness.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Blood
    {
        public const float Gravity = 11f, Share = 0.5f, CoverHeight = 0.7f;    // tiles / s^2; the share of health below which a human bleeds; how high a piece of cover catches a droplet (tiles)
        public const int MaxDrops = 140, MaxStains = 110, MaxBleeders = 6, MaxOnWall = 8;
        public class Drop { public float X, Y, Z, Vx, Vy, Vz, Size; public string Map; }
        /// <summary>A splat where a droplet came down. Wall: it hit the face of the wall/cover tile (TileX, TileY) from the side (Nx, Ny: the way that face looks, tile space); else the floor.</summary>
        public class Stain { public float X, Y, Z, Size, Born; public bool Wall, Fresh = true; public int TileX, TileY, Nx, Ny; public string Map; }
        public class Bleeder { public ICombatant U; public float Z, NextAt, Until; }

        public static readonly List<Drop> Drops = new List<Drop>();
        public static readonly List<Stain> Stains = new List<Stain>();
        public static readonly List<Bleeder> Bleeders = new List<Bleeder>();
        static readonly Dictionary<(int, int), int> OnWall = new Dictionary<(int, int), int>();
        public static void Reset() { Drops.Clear(); Stains.Clear(); Bleeders.Clear(); OnWall.Clear(); }

        /// <summary>A human: you, a human enemy, a husk. Not a mutant, not a creature boss (a mutant's blood is its own; the bosses are pictures for now).</summary>
        public static bool IsHuman(ICombatant u) => u is Player || (u is HumanEnemy h && !(Boss.Of(h) is Boss.Fight f && f.Def.Creature));
        static int MaxOf(ICombatant u) => u is Player p ? p.MaxHp : u is Mutant m ? m.MaxHp : 0;
        /// <summary>True for a human at or below half health: his wounds draw blood (and his armour stopped doing the work).</summary>
        public static bool Bleeding(ICombatant u) { int mx = MaxOf(u); return IsHuman(u) && mx > 0 && u.Hp <= mx * Share; }

        /// <summary>2026-12-02 (Yan: "human bosses start bleeding from 50% but not on all hits, 20% and below all hits"): the chance that THIS hit draws blood. A human below half health: every hit. A human BOSS (one on Boss.cs that is not a creature):
        /// none above 50 %, a quarter of the hits at 50 %, rising evenly to every hit at 20 % and below (so the bar of a long fight shows the wounds coming on). Anyone else, or above half: none.</summary>
        public static float ChanceFor(ICombatant u)
        {
            int mx = MaxOf(u); if (!IsHuman(u) || mx <= 0) return 0f;
            float share = u.Hp / (float)mx; if (share > Share) return 0f;
            if (!(u is HumanEnemy h) || Boss.Of(h) == null) return 1f;
            return share <= BossAll ? 1f : Mathf.Lerp(1f, BossFirst, (share - BossAll) / (Share - BossAll));
        }
        public const float BossAll = 0.2f, BossFirst = 0.25f;

        /// <summary>The view's one call for a hit on `u` (travelling dx, dy in tile space): 0 = not a human (the old puff and splat), 1 = a human whose hit draws no blood (a spark and the flinch), 2 = blood (droplets, the drip).</summary>
        public static int Wound(ICombatant u, float dx, float dy, int damage, bool killed)
        {
            if (u == null || !IsHuman(u)) return 0;
            if (Random.value >= ChanceFor(u)) return 1;
            var (x, y) = Ballistics.Pos(u); Hit(u, x, y, dx, dy, damage, killed); return 2;
        }

        /// <summary>A hit lands on `u` standing at tile-space (x, y), travelling (dx, dy) (unit vector, tile space), for `damage`: sprays the wound and starts it dripping. No-op for anyone who is not bleeding.</summary>
        public static void Hit(ICombatant u, float x, float y, float dx, float dy, int damage, bool killed, float height = -1f)
        {
            if (!GameConstants.Gore || u == null || !Bleeding(u)) return;
            float z = height > 0f ? height : Random.Range(0.45f, 0.75f) * Ballistics.BodyTiles;
            int n = 6 + (killed ? 8 : 0) + Mathf.Min(6, damage / 80);
            float ang = Mathf.Atan2(dy, dx);
            for (int k = 0; k < n && Drops.Count < MaxDrops; k++)
            {
                bool back = k < 2;                                                        // a little mist back toward the shooter, the rest leaves with the round
                float a = ang + (back ? Mathf.PI : 0f) + Random.Range(-0.6f, 0.6f), sp = (back ? 0.25f : 1f) * Random.Range(2.5f, 6.5f);
                Drops.Add(new Drop { X = x, Y = y, Z = z + Random.Range(-0.1f, 0.1f), Vx = Mathf.Cos(a) * sp, Vy = Mathf.Sin(a) * sp, Vz = Random.Range(0.6f, 3.2f), Size = Random.Range(0.05f, 0.11f), Map = TerrainMap.ZoneId });
            }
            if (!killed) Bleed(u, z);
        }

        /// <summary>The wound keeps dripping from the body until he is dead, patched up above half health, or it has run 45 s.</summary>
        static void Bleed(ICombatant u, float z)
        {
            foreach (var b in Bleeders) if (b.U == u) { b.Until = Time.time + 45f; return; }
            if (Bleeders.Count >= MaxBleeders) Bleeders.RemoveAt(0);
            Bleeders.Add(new Bleeder { U = u, Z = z * 0.9f, NextAt = Time.time + 0.2f, Until = Time.time + 45f });
        }

        static bool Catches(TerrainTile t, float z) => t.Type == TileType.Solid || t.Type == TileType.Door || ((t.Type == TileType.HardCover || t.Type == TileType.ScatterCover || t.Type == TileType.Barrel) && z < CoverHeight);

        public static void Tick(float dt)
        {
            float now = Time.time;
            for (int i = Bleeders.Count - 1; i >= 0; i--)
            {
                var b = Bleeders[i]; int mx = MaxOf(b.U);
                if (b.U == null || !b.U.IsAlive() || now >= b.Until || mx <= 0 || b.U.Hp > mx * Share) { Bleeders.RemoveAt(i); continue; }
                if (now < b.NextAt) continue;
                float frac = Mathf.Clamp01(b.U.Hp / (mx * Share));                         // the nearer death, the faster it drips
                b.NextAt = now + Mathf.Lerp(0.3f, 0.9f, frac) * Random.Range(0.8f, 1.2f);
                if (Drops.Count >= MaxDrops) continue;
                var (px, py) = Ballistics.Pos(b.U);
                Drops.Add(new Drop { X = px + Random.Range(-0.12f, 0.12f), Y = py + Random.Range(-0.1f, 0.1f), Z = b.Z, Vx = Random.Range(-0.3f, 0.3f), Vy = Random.Range(-0.3f, 0.3f), Vz = Random.Range(0f, 0.4f), Size = Random.Range(0.045f, 0.08f), Map = TerrainMap.ZoneId });
            }
            for (int i = Drops.Count - 1; i >= 0; i--)
            {
                var d = Drops[i];
                if (d.Map != TerrainMap.ZoneId) { Drops.RemoveAt(i); continue; }
                float speed = Mathf.Sqrt(d.Vx * d.Vx + d.Vy * d.Vy), steps = Mathf.Max(1f, Mathf.Ceil(speed * dt / 0.2f)), h = dt / steps; bool done = false;
                for (int s = 0; s < (int)steps && !done; s++)
                {
                    d.Vz -= Gravity * h; float nx = d.X + d.Vx * h, ny = d.Y + d.Vy * h, nz = d.Z + d.Vz * h;
                    int tx = Mathf.FloorToInt(nx), ty = Mathf.FloorToInt(ny); var t = TerrainMap.GetTile(tx, ty);
                    if (t != null && Catches(t, nz) && (tx != Mathf.FloorToInt(d.X) || ty != Mathf.FloorToInt(d.Y)))
                    {
                        // 2026-12-02 (Yan: the wall stain "just made a red square and floated a bit away from the wall instead of being on it"): the stain goes exactly where the droplet crossed into the wall (the boundary of
                        // the tile, at the height and along the face it had there), not where the last step happened to leave it
                        int fx = Mathf.FloorToInt(d.X), fy = Mathf.FloorToInt(d.Y); bool xc = tx != fx, yc = ty != fy, viaX;
                        if (xc && yc) { var alt = TerrainMap.GetTile(tx, fy); viaX = alt != null && Catches(alt, nz); } else viaX = xc;      // across a corner: it entered through whichever side the wall is on
                        float f, cx, cy;
                        if (viaX) { float xb = d.Vx > 0f ? tx : tx + 1; f = Mathf.Clamp01(Mathf.Abs(nx - d.X) < 1e-5f ? 0f : (xb - d.X) / (nx - d.X)); cx = xb; cy = d.Y + (ny - d.Y) * f; }
                        else { float yb = d.Vy > 0f ? ty : ty + 1; f = Mathf.Clamp01(Mathf.Abs(ny - d.Y) < 1e-5f ? 0f : (yb - d.Y) / (ny - d.Y)); cy = yb; cx = d.X + (nx - d.X) * f; }
                        float cz = d.Z + (nz - d.Z) * f;
                        Wall(d, tx, ty, viaX ? System.Math.Sign(fx - tx) : 0, viaX ? 0 : System.Math.Sign(fy - ty), cx, cy, cz); done = true;
                    }
                    else if (nz <= 0f) { d.X = nx; d.Y = ny; Floor(d); done = true; }
                    else { d.X = nx; d.Y = ny; d.Z = nz; }
                }
                if (done) Drops.RemoveAt(i);
                else if (Mathf.Abs(d.X) > 4000f) Drops.RemoveAt(i);
            }
        }

        /// <summary>The droplet met the wall/cover tile (tx, ty) at (cx, cy, z) on the boundary, on the face that looks (nx, ny). A face turned away from the camera (looking up the screen: ny = -1) is hidden behind the wall
        /// in this 3/4 view, so the blood runs down it and pools on the floor at its foot instead.</summary>
        static void Wall(Drop d, int tx, int ty, int nx, int ny, float cx, float cy, float z)
        {
            if (nx == 0 && ny == 0) ny = 1;
            if (ny < 0) { Add(new Stain { X = cx, Y = cy - 0.05f, Z = 0f, Size = d.Size * Random.Range(2.6f, 4.5f), Born = Time.time, TileX = tx, TileY = ty, Map = d.Map }); return; }
            OnWall.TryGetValue((tx, ty), out int c);
            if (c >= MaxOnWall) { for (int k = Stains.Count - 1; k >= 0; k--) if (Stains[k].Wall && Stains[k].TileX == tx && Stains[k].TileY == ty) { Stains[k].Size = Mathf.Min(0.6f, Stains[k].Size + d.Size * 0.5f); break; } return; }
            OnWall[(tx, ty)] = c + 1;
            Add(new Stain { X = cx, Y = cy, Z = Mathf.Max(0.05f, z), Size = d.Size * Random.Range(2.5f, 4f), Born = Time.time, Wall = true, TileX = tx, TileY = ty, Nx = nx, Ny = ny, Map = d.Map });
        }

        static void Floor(Drop d)
        {
            var t = TerrainMap.GetTile(Mathf.FloorToInt(d.X), Mathf.FloorToInt(d.Y)); if (t == null || t.Type == TileType.Solid) return;
            Add(new Stain { X = d.X, Y = d.Y, Z = 0f, Size = d.Size * Random.Range(2f, 3.5f), Born = Time.time, Map = d.Map });
        }

        static void Add(Stain s)
        {
            Stains.Add(s);
            while (Stains.Count > MaxStains) { var old = Stains[0]; Stains.RemoveAt(0); if (old.Wall && OnWall.TryGetValue((old.TileX, old.TileY), out int c)) OnWall[(old.TileX, old.TileY)] = System.Math.Max(0, c - 1); }
        }
    }
}
