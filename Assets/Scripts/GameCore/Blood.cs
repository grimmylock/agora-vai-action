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
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Blood
    {
        public const float SprayCone = 0.38f;                  // the whole fan of a spray, radians (+-0.19 = 11 degrees)
        public const float Gravity = 11f, Share = 0.5f, CoverHeight = 0.7f;    // tiles / s^2; the share of health below which a human bleeds; how high a piece of cover catches a droplet (tiles)
        public const int MaxDrops = 220, MaxStains = 110, MaxBleeders = 6, MaxOnWall = 6;
        public const float RunGap = 0.22f, MergeGap = 0.09f;     // 2026-12-02 (Yan: the runs "bunch up and form rectangles"): one run per stretch of wall this wide, and a droplet this close to a stain only widens it
        public class Drop { public float X, Y, Z, Vx, Vy, Vz, Size, Age; public string Map; public ICombatant Source; public bool Drip; }
        /// <summary>A splat where a droplet came down. Wall: it hit the face of the wall/cover tile (TileX, TileY) from the side (Nx, Ny: the way that face looks, tile space); else the floor.</summary>
        public class Stain { public float X, Y, Z, Size, Born, RunScale = 1f; public bool Wall, Fresh = true, Run; public int TileX, TileY, Nx, Ny; public string Map; }
        /// <summary>2026-12-02 (Yan: "an npc behind another npc that's being shot, does the blood stick to him? ... everything needs to interact between themselves"): a droplet that meets a body in flight stains THAT body: Lat is how far
        /// across him (tiles, + = screen right) and Z how high on him; it stays on him, follows him and is drawn on his sprite.</summary>
        public class BodyStain { public float Lat, Z, Size, Born; public bool Fresh = true; public bool South; public int Side; public bool? Flip; }   // South: it struck the side toward the camera; Side (0 not yet known, 1 chest, 2 back) and Flip are the view's
        public class Bleeder { public ICombatant U; public float Z, NextAt, Until; }

        public static readonly List<Drop> Drops = new List<Drop>();
        public static readonly List<Stain> Stains = new List<Stain>();
        public static readonly List<Bleeder> Bleeders = new List<Bleeder>();
        public static readonly Dictionary<ICombatant, List<BodyStain>> OnBody = new Dictionary<ICombatant, List<BodyStain>>();
        static readonly Dictionary<(int, int), int> OnWall = new Dictionary<(int, int), int>();
        public const int MaxOnBody = 12;
        public static void Reset() { Drops.Clear(); Stains.Clear(); Bleeders.Clear(); OnWall.Clear(); OnBody.Clear(); }
        /// <summary>Body size for a droplet's collision: (half-width, height) in tiles. A man standing: 0.28 x 1; a mutant or a creature boss: bigger; anything lying (dead): a low wide shape.</summary>
        static (float r, float h) BodyOf(ICombatant u) => !u.IsAlive() ? (0.45f, 0.25f) : u is Player || (u is HumanEnemy he && !(Boss.Of(he) is Boss.Fight bf && bf.Def.Creature)) ? (0.28f, Ballistics.BodyTiles) : (0.5f, 0.85f);
        // 2026-12-02 (Yan: the jittery movement is back): the bodies a droplet can meet are listed ONCE a tick (no iterator or Boss.Of lookup per droplet per step: with 200 droplets that was thousands of allocations and
        // lookups a frame, the garbage-collector hitch the stutter hunt had been removing)
        struct Body { public ICombatant U; public float X, Y, R, H; }
        static readonly List<Body> _bodies = new List<Body>();
        static void RefreshBodies()
        {
            _bodies.Clear();
            var en = EncounterState.Enemies; for (int i = 0; i < en.Count; i++) AddBody(en[i]);
            var pl = Player.All; for (int i = 0; i < pl.Count; i++) AddBody(pl[i]);
        }
        static void AddBody(ICombatant u) { if (u == null) return; var (r, h) = BodyOf(u); var (x, y) = Ballistics.Pos(u); _bodies.Add(new Body { U = u, X = x, Y = y, R = r, H = h }); }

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
        public static int Wound(ICombatant u, float dx, float dy, int damage, bool killed, Weapon w = null, string part = null)
        {
            if (u == null || !IsHuman(u)) return 0;
            if (Random.value >= ChanceFor(u)) return 1;
            var (x, y) = Ballistics.Pos(u); Hit(u, x, y, dx, dy, damage, killed, HeightOf(part), w, part); return 2;
        }

        /// <summary>2026-12-02 (Yan: "build the per-weapon spray"): how a spray is shaped by what made the wound. Cone: the whole fan (radians); JetShare: the share that are thin fast jets down the middle; Jet/Spray: speed ranges (tiles/s);
        /// Count and Size scale the number and thickness of droplets; Vz: the vertical toss (a blunt blow throws it up); Mist: the chance of a faint mist back toward the weapon.</summary>
        public struct Profile { public float Cone, JetShare, JetLo, JetHi, Lo, Hi, Count, Size, VzLo, VzHi, Mist; }
        static Profile P(float cone, float jetShare, float jetLo, float jetHi, float lo, float hi, float count, float size, float vzLo = -0.3f, float vzHi = 1f, float mist = 0.35f)
            => new Profile { Cone = cone, JetShare = jetShare, JetLo = jetLo, JetHi = jetHi, Lo = lo, Hi = hi, Count = count, Size = size, VzLo = vzLo, VzHi = vzHi, Mist = mist };
        /// <summary>Sidearm: the baseline. SMG: more, smaller, a little wider. Assault and heavy: a tighter, faster spray. Sniper and a shotgun slug: a narrow, fast blast of big droplets. Shotgun shot: one wide, short, plentiful spray (all the pellets
        /// in one). A blade: a wide, slow fling of big drops; a blunt weapon: wider and slower still, heavy drops thrown up by the blow. Hollow points open up (more, wider, thicker); armour-piercing and darts pass through (fewer, narrower, faster, no mist).</summary>
        public static Profile ProfileOf(Weapon w, string ammoOverride = null)
        {
            if (w?.Db == null) return P(SprayCone, 0.25f, 6f, 9f, 2f, 5.5f, 1f, 1f);
            if (CombatRules.IsMelee(w)) return Melee.Blunt.Contains(w.Db.Name) ? P(1.3f, 0f, 0f, 0f, 1f, 3f, 0.55f, 1.9f, 1f, 2.8f, 0.5f) : P(1.0f, 0f, 0f, 0f, 1.5f, 4f, 0.65f, 1.6f, 0f, 1.2f, 0.6f);
            string cat = CombatRules.Category(w.Db), ammo = ammoOverride ?? w.CurrentAmmoType; Profile p;
            if (cat == "shotgun") p = ammo == "Slug" ? P(0.2f, 0.4f, 7f, 10f, 3f, 6.5f, 1f, 1.4f) : P(0.55f, 0.15f, 5f, 8f, 2f, 5f, 1.3f, 1.1f);
            else if (cat == "sniper") p = P(0.14f, 0.5f, 9f, 13f, 4f, 8f, 0.8f, 1.5f);
            else if (cat == "assault") p = P(0.26f, 0.35f, 7f, 10.5f, 2.5f, 6.5f, 1.15f, 1f);
            else if (cat == "heavy") p = P(0.30f, 0.35f, 7f, 10.5f, 2.5f, 6.5f, 1.3f, 1f);
            else if (cat == "smg") p = P(0.42f, 0.2f, 5f, 8f, 2f, 5f, 0.9f, 0.9f);
            else p = P(SprayCone, 0.25f, 6f, 9f, 2f, 5.5f, 1f, 1f);
            var load = ammo != null ? AmmoDatabase.Load(w.Db, ammo) : null;
            if (load != null && load.Hollow) { p.Count *= 1.35f; p.Cone *= 1.25f; p.Size *= 1.1f; }
            else if (load != null && (load.Kind == "ArmorPiercing" || load.Kind == "Dart")) { p.Count *= 0.7f; p.Cone *= 0.8f; p.JetHi *= 1.15f; p.Hi *= 1.15f; p.Mist = 0f; }
            return p;
        }
        /// <summary>Where on a standing man a hit starts the spray (tiles above his feet): the head high, the legs low.</summary>
        public static float HeightOf(string part) => part == "Head" ? Random.Range(0.8f, 0.95f) : part == "Legs" ? Random.Range(0.15f, 0.35f) : part == "Arm" ? Random.Range(0.5f, 0.65f) : part == "Torso" ? Random.Range(0.45f, 0.7f) : -1f;

        /// <summary>A hit lands on `u` standing at tile-space (x, y), travelling (dx, dy) (unit vector, tile space), for `damage`: sprays the wound and starts it dripping. No-op for anyone who is not bleeding.</summary>
        public static void Hit(ICombatant u, float x, float y, float dx, float dy, int damage, bool killed, float height = -1f, Weapon w = null, string part = null)
        {
            if (!GameConstants.Gore || u == null || !Bleeding(u)) return;
            float z = height > 0f ? height : Random.Range(0.45f, 0.75f) * Ballistics.BodyTiles;
            // 2026-12-02 (Yan: the blood leaving the man "is being thrown in random directions instead of taking into account the angle of the shot, also it's too big like red confetti, actual blood coming out of shot
            // wounds is like a spray"): a spray. Many fine droplets (0.035-0.07 tile: Yan asked for them a bit thicker) in a narrow fan along the line of the shot (+-11 degrees, the two randoms averaged so most sit near the middle
            // of it), a quarter of them thin fast jets (6-9 tiles/s) down the middle, the rest slower (2-5.5); they leave nearly level (a small up or down) so gravity, not a toss, brings them down. A shot that goes out the
            // far side is the spray; the entry gives only a faint mist back toward the gun, now and then.
            var pr = ProfileOf(w);
            int n = Mathf.Max(5, Mathf.RoundToInt((16 + (killed ? 10 : 0) + Mathf.Min(8, damage / 60)) * pr.Count));
            float ang = Mathf.Atan2(dy, dx); int jets = Mathf.RoundToInt(n * pr.JetShare);
            for (int k = 0; k < n && Drops.Count < MaxDrops; k++)
            {
                bool jet = k < jets; float spread = (Random.Range(-1f, 1f) + Random.Range(-1f, 1f)) * 0.5f * 0.5f * (jet ? pr.Cone * 0.35f : pr.Cone);   // (the whole fan is Cone wide: half each side)
                float a = ang + spread, sp = jet ? Random.Range(pr.JetLo, pr.JetHi) : Random.Range(pr.Lo, pr.Hi);
                Drops.Add(new Drop { X = x, Y = y, Z = z + Random.Range(-0.08f, 0.08f), Vx = Mathf.Cos(a) * sp, Vy = Mathf.Sin(a) * sp, Vz = Random.Range(pr.VzLo, pr.VzHi), Size = (jet ? Random.Range(0.045f, 0.065f) : Random.Range(0.035f, 0.07f)) * pr.Size, Map = TerrainMap.ZoneId, Source = u });
            }
            if (Random.value < pr.Mist)
                for (int k = 0; k < 2 && Drops.Count < MaxDrops; k++)
                { float a = ang + Mathf.PI + Random.Range(-0.5f, 0.5f), sp = Random.Range(0.5f, 1.2f); Drops.Add(new Drop { X = x, Y = y, Z = z, Vx = Mathf.Cos(a) * sp, Vy = Mathf.Sin(a) * sp, Vz = Random.Range(0f, 0.5f), Size = Random.Range(0.03f, 0.045f), Map = TerrainMap.ZoneId, Source = u }); }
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
            float now = Time.time; if (Drops.Count > 0 || Bleeders.Count > 0) RefreshBodies();
            for (int i = Bleeders.Count - 1; i >= 0; i--)
            {
                var b = Bleeders[i]; int mx = MaxOf(b.U);
                if (b.U == null || !b.U.IsAlive() || now >= b.Until || mx <= 0 || b.U.Hp > mx * Share) { Bleeders.RemoveAt(i); continue; }
                if (now < b.NextAt) continue;
                float frac = Mathf.Clamp01(b.U.Hp / (mx * Share));                         // the nearer death, the faster it drips
                b.NextAt = now + Mathf.Lerp(0.3f, 0.9f, frac) * Random.Range(0.8f, 1.2f);
                if (Drops.Count >= MaxDrops) continue;
                var (px, py) = Ballistics.Pos(b.U);
                Drops.Add(new Drop { X = px + Random.Range(-0.12f, 0.12f), Y = py + Random.Range(-0.1f, 0.1f), Z = b.Z, Vx = Random.Range(-0.3f, 0.3f), Vy = Random.Range(-0.3f, 0.3f), Vz = Random.Range(0f, 0.4f), Size = Random.Range(0.04f, 0.065f), Map = TerrainMap.ZoneId, Source = b.U, Drip = true });
            }
            for (int i = Drops.Count - 1; i >= 0; i--)
            {
                var d = Drops[i];
                if (d.Map != TerrainMap.ZoneId) { Drops.RemoveAt(i); continue; }
                d.Age += dt;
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
                    else if (HitBody(d, nx, ny, nz)) done = true;
                    else if (nz <= 0f) { d.X = nx; d.Y = ny; Floor(d); done = true; }
                    else { d.X = nx; d.Y = ny; d.Z = nz; }
                }
                if (done) Drops.RemoveAt(i);
                else if (Mathf.Abs(d.X) > 4000f) Drops.RemoveAt(i);
            }
        }

        /// <summary>The droplet met the wall/cover tile (tx, ty) at (cx, cy, z) on the boundary, on the face that looks (nx, ny). A face turned away from the camera (looking up the screen: ny = -1) is hidden behind the wall
        /// in this 3/4 view, so the blood runs down it and pools on the floor at its foot instead.</summary>
        /// <summary>A droplet at (x, y, z) inside someone's footprint and below his crown stains him (never the man it left: his own wound stains him through UnitMotionView.Bleed).</summary>
        static bool HitBody(Drop d, float x, float y, float z)
        {
            for (int bi = 0; bi < _bodies.Count; bi++)
            {
                var bd = _bodies[bi]; var u = bd.U; if (u == d.Source) continue;                // (a man's own wound already stains him: UnitMotionView.Bleed)
                float r = bd.R, h = bd.H; if (z > h || z < 0f) continue;
                float dx = x - bd.X, dy = (y - bd.Y) * 1.4f;                                      // (the footprint is a little flat: 3/4 view)
                if (dx * dx + dy * dy > r * r) continue;
                if (!OnBody.TryGetValue(u, out var list)) OnBody[u] = list = new List<BodyStain>();
                if (list.Count >= MaxOnBody) list.RemoveAt(0);
                list.Add(new BodyStain { Lat = Mathf.Clamp(dx, -r, r), Z = Mathf.Clamp(z, 0.02f, h), Size = d.Size * Random.Range(2.1f, 3.6f), Born = Time.time, South = d.Vy <= 0f });
                if (OnBody.Count > 40) foreach (var k in new List<ICombatant>(OnBody.Keys)) if (!k.IsAlive() && !(k is Mutant km && EncounterState.Enemies.Contains(km))) OnBody.Remove(k);
                return true;
            }
            return false;
        }

        static void Wall(Drop d, int tx, int ty, int nx, int ny, float cx, float cy, float z)
        {
            if (nx == 0 && ny == 0) ny = 1;
            if (ny < 0) { Add(new Stain { X = cx, Y = cy - 0.05f, Z = 0f, Size = d.Size * Random.Range(3.2f, 5.6f), Born = Time.time, TileX = tx, TileY = ty, Map = d.Map }); return; }
            OnWall.TryGetValue((tx, ty), out int c);
            if (c >= MaxOnWall) { for (int k = Stains.Count - 1; k >= 0; k--) if (Stains[k].Wall && Stains[k].TileX == tx && Stains[k].TileY == ty) { Stains[k].Size = Mathf.Min(0.6f, Stains[k].Size + d.Size * 0.5f); break; } return; }
            // a droplet that lands on top of a stain already there (along the face and in height) only widens it; a stain gets a run only if no run starts within RunGap of it along the face, so a spray makes a few
            // separate streaks of different lengths and not one solid block
            float along = nx != 0 ? cy : cx; bool run = true;
            foreach (var o in Stains)
            {
                if (!o.Wall || o.TileX != tx || o.TileY != ty || o.Nx != nx) continue;
                float oa = nx != 0 ? o.Y : o.X;
                if (Mathf.Abs(oa - along) < MergeGap && Mathf.Abs(o.Z - z) < MergeGap * 1.6f) { o.Size = Mathf.Min(0.3f, o.Size + d.Size * 0.8f); return; }
                if (o.Run && Mathf.Abs(oa - along) < RunGap) run = false;
            }
            OnWall[(tx, ty)] = c + 1;
            Add(new Stain { X = cx, Y = cy, Z = Mathf.Max(0.05f, z), Size = d.Size * Random.Range(3.2f, 5f), Born = Time.time, Wall = true, TileX = tx, TileY = ty, Nx = nx, Ny = ny, Map = d.Map, Run = run, RunScale = Random.Range(0.5f, 1.1f) });
        }

        static void Floor(Drop d)
        {
            var t = TerrainMap.GetTile(Mathf.FloorToInt(d.X), Mathf.FloorToInt(d.Y)); if (t == null || t.Type == TileType.Solid) return;
            Add(new Stain { X = d.X, Y = d.Y, Z = 0f, Size = d.Size * Random.Range(2.5f, 4.3f), Born = Time.time, Map = d.Map });
        }

        static void Add(Stain s)
        {
            Stains.Add(s);
            while (Stains.Count > MaxStains) { var old = Stains[0]; Stains.RemoveAt(0); if (old.Wall && OnWall.TryGetValue((old.TileX, old.TileY), out int c)) OnWall[(old.TileX, old.TileY)] = System.Math.Max(0, c - 1); }
        }
    }
}
