// Boss (Tier 6, the Siege Ward Hospital's Admissions Hall): Marshal Varga, "HE NEVER ASKED" (returns/1c_story_T6.md, 2026-12-14). A Garrison career soldier: a Boss.cs human duel (white glint = parry, red = dodge) with Yan's frame on top:
//  - at 66 % of his health his rifle line comes out of the side doors (3 + 1 per extra player, max 6), again at 33 %; from 66 % he throws three sticks of dynamite round the nearest player every 9 s; between strings he also breaks off to a cover tile and shoots his revolver from behind it (see Gun) (Hazards kit, so it rides the snapshot).
//  - at the break E offers the choice (Boss.TryFinish -> Offer): execute (the usual finisher) or ask who is "up the line" (spare: marshal_spared + marshal_done).
// Co-op: the fight, the line, the dynamite and the revolver are host-side; clients see the mirror Fight (Boss.Registry index), the units and the hazards. No extra wire data.
// ponytail (NOT built): the unique marksman rifle (reward is Ru + the cache is a log line), the sub-level key (the Gallery Door is open), the three "phases" as separate move sets (the duel moves unlock at 33 % via Phase2), Varga's sprite
// after the spare (he is removed from the map, like Spool), grenadier art; every number is a guess.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class MarshalBoss
    {
        public const string Lair = "Admissions Hall", Done = "marshal_done", Spared = "marshal_spared";
        public const float WakeRange = 9f, DynamiteEvery = 9f; public const int DynamiteDamage = 150, Line = 3, LinePerExtra = 1, LineMax = 6;
        static readonly float[] LineAt = { 0.66f, 0.33f };

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "Marshal Varga", Title = "HE NEVER ASKED", Weapon = "SerratedTrenchKnife", Armor = "MarshalVarga", Hp = 60000, Faction = "Garrison", Rank = "Legend", DoneFlag = Done, Vanishes = false, Phase2At = 0.33f,
            StepSeconds = 0.35f, Recover = 1.0f, Pursues = true, Phase2Line = "Hold the line. Up the line knows what it's doing.",
            Moves = new[]
            {
                new Boss.Move { Name = "Thrust", Wind = 0.7f, Mult = 1.0f, Weight = 3, Poses = new[] { 3 }, Open = 1.4f },
                new Boss.Move { Name = "Butt stroke", Wind = 0.8f, Mult = 0.8f, Shove = 2f, Weight = 2, Poses = new[] { 0 }, Open = 1.5f },
                new Boss.Move { Name = "Bayonet lunge", Wind = 0.8f, Danger = true, Lunge = 4f, Mult = 1.4f, Weight = 2, Poses = new[] { 3 }, Open = 2.0f, Phase2Only = true },
                new Boss.Move { Name = "Flurry", Wind = 0.6f, Hits = 3, Gap = 0.4f, Mult = 0.7f, Weight = 2, Poses = new[] { 6, 7, 1 }, Open = 1.6f },
            },
        };
        static MarshalBoss() { Def.Defeated = Defeated; }

        public static Boss.Fight Current; static int _line; static float _nextDynamite; static bool _asked;
        public static void Reset() { Current = null; _line = 0; _nextDynamite = 0f; _asked = false; _mode = 0; _aim = null; _shotAt = -1f; _burst = 0; _fanT0 = -1f; _fanZ = null; _nextFan = 0f; _shots = 0; }

        /// <summary>Puts him at his desk and starts the fight (Tier6Story after the scene, and the harness).</summary>
        public static Boss.Fight Spawn(int x, int y)
        {
            Reset(); var f = Boss.Spawn(Def, x, y); Current = f; Rt.SetOffset(f.Unit, 0f, 0f); f.NextMoveAt = Time.time + 2.2f; _nextCover = Time.time + 6f;
            Banter.Say(f.Unit, "Scavengers. In my hospital. Hold the line.", 2); if (Story.Has("prisoner_shot")) Banter.Say(f.Unit, "Oles was a good soldier. You shot him.", 2, 3f);
            return f;
        }

        /// <summary>Rt.WorldTick: the rifle line and the grenades.</summary>
        public static void Tick(float dt)
        {
            if (Net.Mode == Net.Role.Client || Current == null) return;
            if (Current.Gone || !Boss.Fights.Contains(Current)) { Reset(); return; }
            var f = Current; if (f.Broken || f.Finished) { Holster(f); Hazards.ClearOwner(f); return; }
            var h = f.Unit; float now = Time.time;
            if (_line < LineAt.Length && h.Hp <= h.MaxHp * LineAt[_line]) CallLine(f);
            if (_line >= 1 && now >= _nextDynamite) { _nextDynamite = now + DynamiteEvery; Dynamite(f, now); }
        }

        static void CallLine(Boss.Fight f)
        {
            int n = Mathf.Min(LineMax, Line + LinePerExtra * Mathf.Max(0, Player.All.Count - 1)); _line++; var h = f.Unit;
            for (int i = 0; i < n; i++)
            {
                var (w, a) = EncounterGeneration.PickFactionLoadout("Garrison", "Experienced", 6, i == 0); var m = new HumanEnemy(i == 0 ? "Grenadier" : "Garrison Rifleman", 0, 0, "Garrison", "Experienced", w, a) { IsAggroed = true };
                var (px, py) = TerrainMap.FindNearestEnterable(h.X + (i % 2 == 0 ? -3 : 3), h.Y + 2 + i / 2, 8); m.X = px; m.Y = py; EncounterState.Enemies.Add(m);
            }
            Banter.Say(h, _line == 1 ? "Rifles up!" : "Second line, forward!", 2); GameLog.Event(_line == 1 ? "Soldiers pour in through the side doors and the pillars turn into cover for them." : "More of them. He has not stopped giving orders.");
        }

        /// <summary>2026-12-14 (Yan: "his grenade should be dynamites"): three sticks land round the nearest player, one on them and two 2.4 tiles off, fuses 1.5 / 1.8 / 2.1 s (a disc fills for each, then it blows).</summary>
        static void Dynamite(Boss.Fight f, float now)
        {
            var t = BossAggro.Pick(f.Unit);   // 2026-12-20: nearest player or hound (a hound biting him pulls the sticks onto itself)
            if (t == null) return; var (tx, ty) = Ballistics.Pos(t); float a0 = Random.value * 6.2832f;
            for (int k = 0; k < 3; k++)
            {
                float a = a0 + k * 2.0944f, off = k == 0 ? 0f : 2.4f;
                var z = Hazards.Add(HazardShape.Disc, "stick", "ember", now, 1.5f + 0.3f * k, 0.25f, DynamiteDamage, f); z.R = 1.8f; z.Ax = tx + Mathf.Cos(a) * off; z.Ay = ty + Mathf.Sin(a) * off; z.Once = true; z.Say = "A stick of dynamite takes you"; z.Hit = (hz, q) => Hazards.HurtPhys(q, hz.Damage, hz.Say);   // a blast is physical: armor counts (it used to go through BrainBoss.Hurt = anomaly DR only)
            }
            Banter.Say(f.Unit, "Light it up.", 1);
        }

        // ---------------- 2026-12-14 (Yan: "a revolver, weaves in and out, goes to cover and shoots from behind it") ----------------
        // Every CoverEvery s between his strings he breaks off the duel, walks to a cover tile with the cover between him and the nearest player, draws the revolver and shoots from there for CoverStay s: each shot is a
        // dashed line from him that tracks you until Hazards.AimLock before the shot, then the round flies along the locked line (a real round: cover and a dive stop it); two rounds in the last third. Then he sheathes the
        // knife-hand again and comes back in. Host-side; the revolver is his held weapon while he is out, so co-op mirrors draw it; the line rides the hazard block.
        public const float CoverEvery = 11f, CoverEvery2 = 7f, CoverStay = 7f, ShotTell = 0.9f, ShotGap = 1.7f, CoverReach = 9f;
        static int _mode; static float _modeUntil, _nextCover, _nextStep, _nextShot, _shotAt = -1f; static (int x, int y) _spot; static Weapon _gun, _knife; static Hazard _aim; static float _ang;
        static Weapon Gun()
        {
            if (_gun != null) return _gun;
            // 2026-12-14: final art = weapon key "VargaRevolver" (Pixel Lab, Sprites/Weapons/weapon_VargaRevolver_hd.png); until it is in the weapon table the Halden service revolver stands in
            var db = GameData.WeaponDatabase.Categories.Values.Select(c => c.TryGetValue("VargaRevolver", out var d) ? d : null).FirstOrDefault(d => d != null)
                  ?? GameData.WeaponDatabase.Categories.Values.Select(c => c.TryGetValue("HaldenServiceRevolver", out var d) ? d : null).FirstOrDefault(d => d != null);
            return _gun = db == null ? null : new HumanEnemy("gun", 0, 0, "Garrison", "Legend", db, null).EquippedWeapon;
        }
        static void Holster(Boss.Fight f) { _fanT0 = -1f; _fanZ = null; if (_mode == 0) return; if (_knife != null) f.Unit.EquippedWeapon = _knife; _mode = 0; _aim = null; _shotAt = -1f; }

        /// <summary>True while he is off on a cover trip (Boss.Tick then does nothing else for him).</summary>
        public static bool Gun(Boss.Fight f, Player p, float now)
        {
            var h = f.Unit;
            if (_fanT0 >= 0f) return Fan(f, p, now);
            if (_mode == 0 && p != null && now >= _nextFan && now >= f.OpenUntil && now >= f.NextMoveAt && Gun() != null)      // 2026-12-14 (Yan): quickdraw, then he fans the hammer at anyone close
            {
                int dd = CombatantUtil.Distance(h, p); if (dd >= 2 && dd <= 7) { _knife = h.EquippedWeapon; h.EquippedWeapon = Gun(); _mode = 3; _nextFan = now + (f.Phase == 2 ? 9f : 14f); StartFan(f, p, now); return true; }
            }
            if (_mode == 0)
            {
                if (now < _nextCover || now < f.OpenUntil || now < f.NextMoveAt || Gun() == null) return false;
                var s = FindSpot(h, p); _nextCover = now + (f.Phase == 2 ? CoverEvery2 : CoverEvery);
                if (s.x < 0) return false;
                _spot = s; _mode = 1; _modeUntil = now + 4f; _knife = h.EquippedWeapon; _nextStep = 0f;
                Banter.Say(h, "Cover!", 1); return true;
            }
            if (_mode == 1)
            {
                if ((h.X, h.Y) == _spot || now >= _modeUntil) { _mode = 2; _modeUntil = now + CoverStay; _nextShot = now + 0.5f; h.EquippedWeapon = Gun(); return true; }
                if (now >= _nextStep) { _nextStep = now + f.Def.StepSeconds * 0.7f; h.MoveToward(_spot.x, _spot.y); }
                return true;
            }
            // mode 2: shoot from behind the cover
            if (_shotAt >= 0f)
            {
                if (now >= _shotAt) { _shotAt = -1f; _aim = null; Fire(f, p); int more = f.Phase == 2 && _burst++ < 1 ? 1 : 0; if (more == 1) { _nextShot = now + 0.3f; } else { _burst = 0; _nextShot = now + ShotGap; } }
                return true;
            }
            if (now >= _modeUntil || p == null) { Holster(f); _nextCover = now + (f.Phase == 2 ? CoverEvery2 : CoverEvery); f.NextMoveAt = now + 0.4f; return false; }
            if (now >= _nextShot) { if (++_shots % 3 == 0) StartFan(f, p, now); else AimShot(f, p, now); }
            return true;
        }
        static int _burst, _shots;
        // ---- 2026-12-14 (Yan: "quickdraw + six quickshots ... he fans the hammer as an attack"): the draw (0.25 s), a 40 degree cone marker that tracks you until AimLock, then six real rounds
        // sweep across it 0.17 s apart (cover and a dive stop each one). The body/hand pose is read by StageOf from the revolver in his hand and the cone hazard (both already synced), so co-op clients animate it too.
        public const float DrawTime = 0.25f, FanTell = 0.9f, FanSpan = 40f, FanReach = 9f, FanShotGap = 0.17f; public const int FanShots = 6;
        static float _fanT0 = -1f, _nextFan, _fanAng; static int _fanDone; static Hazard _fanZ;
        static void StartFan(Boss.Fight f, Player p, float now)
        {
            var h = f.Unit; _fanT0 = now; _fanDone = 0; _aim = null; _shotAt = -1f; var z = Hazards.Add(HazardShape.Cone, "cone", "amber", now, FanTell, FanShots * FanShotGap + 0.1f, 0, f); z.Span = FanSpan; z.R = FanReach; _fanZ = z;
            z.Upd = (th, n) => { var (ex, ey) = Ballistics.Pos(h); th.Ax = ex; th.Ay = ey; if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = Ballistics.Pos(p); _fanAng = Mathf.Atan2(ty - ey, tx - ex); } th.Angle = _fanAng * Mathf.Rad2Deg; };
            z.Upd(z, now); Banter.Say(h, "Fan!", 1);
        }
        static bool Fan(Boss.Fight f, Player p, float now)
        {
            var z = _fanZ; if (z == null || p == null || f.Broken || f.Finished) { EndFan(f, now); return false; }
            while (_fanDone < FanShots && now >= z.TautAt + _fanDone * FanShotGap) { Fire(f, p, _fanAng + Mathf.Deg2Rad * FanSpan * (_fanDone / (float)(FanShots - 1) - 0.5f)); _fanDone++; }
            if (_fanDone >= FanShots && now >= z.TautAt + FanShots * FanShotGap + 0.15f) { EndFan(f, now); return _mode != 0; }
            return true;
        }
        static void EndFan(Boss.Fight f, float now) { _fanT0 = -1f; _fanZ = null; if (_mode == 3) { Holster(f); f.NextMoveAt = now + 0.5f; } else _nextShot = now + ShotGap; }
        /// <summary>The revolver is in his hand, so the knife is not there to swat rounds (Boss.Deflects). Read from the held weapon, which a client mirrors.</summary>
        public static bool Drawn(HumanEnemy h) => h.EquippedWeapon != null && Gun() != null && h.EquippedWeapon.Name == Gun().Name;
        /// <summary>The pose the unit's hands and body should show: 0 none, 1 gunslinger stance (gun out: leaning back), 2 the quickdraw (t = seconds in), 3 fanning (t = seconds in).</summary>
        public static int StageOf(HumanEnemy h, out float t)
        {
            t = 0f; if (!(Boss.Of(h) is Boss.Fight f) || f.Def != Def || f.Finished || f.Broken || !Drawn(h)) return 0;
            float now = Time.time; foreach (var z in Hazards.All)
            {
                if (z.Shape != HazardShape.Cone || z.Kind != "cone" || z.Tint != "amber" || (z.Owner != null && z.Owner != f)) continue;
                if (now < z.Born + DrawTime) { t = now - z.Born; return 2; }
                if (now >= z.TautAt && now < z.TautAt + FanShots * FanShotGap + 0.15f) { t = now - z.TautAt; return 3; }
            }
            return 1;
        }
        static void AimShot(Boss.Fight f, Player p, float now)
        {
            var h = f.Unit; var z = Hazards.Add(HazardShape.Line, "lane", "amber", now, ShotTell, 0.1f, 0, f); z.Width = 0.5f; _aim = z; _shotAt = z.TautAt;
            z.Upd = (th, n) =>
            {
                var (ex, ey) = Ballistics.Pos(h); if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = Ballistics.Pos(p); _ang = Mathf.Atan2(ty - ey, tx - ex); }
                th.Ax = ex; th.Ay = ey; th.Bx = ex + Mathf.Cos(_ang) * 16f; th.By = ey + Mathf.Sin(_ang) * 16f;
            };
            z.Upd(z, now);
        }
        static void Fire(Boss.Fight f, Player p) => Fire(f, p, _ang);
        public static int Fired;      // rounds he has fired (the harness counts the fan)
        static void Fire(Boss.Fight f, Player p, float ang)
        {
            var h = f.Unit; var g = Gun(); if (g == null || f.Broken || f.Finished) return; g.CurrentMagazine = g.MagCapacity; Fired++;
            var (hh, spread) = Gunplay.NpcAim(h, g, p); Gunplay.Shoot(h, g, Mathf.Cos(ang), Mathf.Sin(ang), hh, spread * 0.5f, false);
        }
        /// <summary>A stand tile beside a cover tile within CoverReach of him, with the cover between it and the player, at least 4 tiles from the player; the nearest to him wins; (-1,-1) = none.</summary>
        static (int x, int y) FindSpot(HumanEnemy h, Player p)
        {
            (int x, int y) best = (-1, -1); int bd = int.MaxValue;
            for (int cy = h.Y - (int)CoverReach; cy <= h.Y + (int)CoverReach; cy++) for (int cx = h.X - (int)CoverReach; cx <= h.X + (int)CoverReach; cx++)
            {
                if (TerrainMap.CoverAcAt(cx, cy) <= 0) continue;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int sx = cx + dx, sy = cy + dy; if ((dx == 0 && dy == 0) || !TerrainMap.CanEnterTile(sx, sy) || (TerrainMap.UnitAt(sx, sy, h) != null && (sx != h.X || sy != h.Y))) continue;
                    if (CombatantUtil.Distance(p, sx, sy) < 4 || ((cx - sx) * (p.X - sx) + (cy - sy) * (p.Y - sy)) < 0.7f * Mathf.Sqrt(((cx - sx) * (cx - sx) + (cy - sy) * (cy - sy)) * ((p.X - sx) * (p.X - sx) + (p.Y - sy) * (p.Y - sy)))) continue;     // the cover must lie on the line to the player (within about 45 degrees)
                    int d = System.Math.Max(System.Math.Abs(sx - h.X), System.Math.Abs(sy - h.Y)); if (d < bd) { bd = d; best = (sx, sy); }
                }
            }
            return best;
        }

        /// <summary>At the break (Boss.TryFinish): execute, or ask who is up the line.</summary>
        public static void Offer(Player p, Boss.Fight f)
        {
            if (_asked) return; _asked = true;
            Story.Talk("Marshal Varga", new[] { "(On one knee, the rifle line gone quiet around him.) Finish it. I won't beg a scavenger." }, new[] { "(Execute.)", "Who's \"up the line\", Marshal?" }, i => { _asked = false; if (i == 0) Boss.FinishNow(p, f); else Spare(p, f); }, f.Unit);
        }

        internal static void Spare(Player p, Boss.Fight f)
        {
            f.Finished = true; f.Gone = true; EncounterState.Enemies.Remove(f.Unit); Hazards.ClearOwner(f);
            Story.Set(Spared); Story.Set(Done);
            Story.Talk("Marshal Varga", new[] { "Command. Orders come, supplies come, pay comes. ...I never saw a face. Twelve years. I never saw a face.", "Go down. The stair is behind the desk. Whatever the eggheads built down there, my men were guarding it and nobody told us what for." });
            Story.Journal("The Marshal: Varga was never told who he guarded the hospital for. You let him live.");
            Story.Radio("Osei", "You spared him? ...Good. A Garrison that learns it was used is worth more than one more dead Marshal.");
        }

        /// <summary>His execution: his cache, and the end of the line.</summary>
        public static void Defeated(Player p, HumanEnemy h)
        {
            Tier1Story.Pay(1500, "the Admissions Hall cache"); GameLog.Event("Behind the desk: the Admissions Hall cache, and a stair going down.");
            Story.Journal("The Marshal: Varga is dead. The stair behind his desk leads down.");
        }
    }
}
