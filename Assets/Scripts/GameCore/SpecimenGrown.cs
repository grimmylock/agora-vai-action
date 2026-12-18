// Boss: the Specimen, grown: the rematch with the brain that escaped Secret Lab Alpha (BrainBoss.Escaped), in SECRET LAB GAMMA's Signal Room.
// 2026-12-15 REMAKE (Yan: all mutant bosses but the brain are bad; Enter the Gungeon / Binding of Isaac; "specimen" as the pilot): it is no longer a Boss.cs duel with floor zones. It runs on the
// BOSS FRAME + BULLET KIT (BossFrame.cs, BulletKit.cs: the vat brain's own loop made reusable): it never walks, the sprite is the tell (eyes shut = winding up, the clip's release frame = it fires), what it
// fires travels (rings, fans, spirals, snaking streams, orbs that circle and are thrown, a closing ring, rain, a sweeping beam), cover wears away at each crack, and it can be shot the whole fight.
//  - the BRAIN: a Mutant (BrainDef; mirrored in co-op from the database like any other: NetWorld "special" entry), drawn from the clips of BossArt "specimen_v2". It moves only by the HOP between four authored
//    anchors of the Signal Room: it gathers (fades), vanishes, lands (BossFrame.Hop). Moves, by crack (BagByPhase): 0 ring, fan, wave, SPORES, hop | 1 + CURTAIN, gapring | 2 + spiral, split, laser | 3 + close, rain, orbit. In CAPITALS: its signature moves (new kit patterns Spores, Curtain, Curl).
//  - the EYE (a Mutant of its own, EyeDef, BossArt "specimen_eye"): tied by a cord (CombatFxView), it circles the brain and every EyeEvery s charges (its clip glows) and fires a fan at where its target stood
//    (fan, then the WEEPING arcs of tears, then a fan or, in the last quarter, a beam) from ITS spot. It can be shot: when it bursts the cord goes slack and it stops for the rest of the fight (a tool for the player, CLAUDE.md rule 6).
//  - the END: at 1 HP it holds (Drained), its death clip plays (DeathFor), then it is gone: story flag, Ru, the tissue, a cache.
// Co-op: the frame and the bullets ride the snapshot as events (NetWorld.WriteBullets); the brain is a database mirror; the eye rides the props block. Removed from the old fight: the Pulse, Pull, Blink (now the hop),
// Mind-Lash (a debuff, not a pattern), the eye's hazard beam and the exposed windows (it is always hittable).
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class SpecimenGrown
    {
        static readonly List<Player> _standBuf = new List<Player>();
        public const string Lair = "Signal Room", Zone = "secret_lab_gamma", Done = "specimen_grown_done", Trophy = "Specimen Tissue", Name = "The Grown Specimen", EyeName = "The Specimen's Eye", ArtKey = "specimen_v2"; public const byte Flesh = 1;   // BulletKit Look 1: its own blood-and-flesh skin (CombatFxView.DrawBullets)
        public const float WakeRange = 12f, BeamReach = 14f, CordLength = 3.2f, EyeOrbit = 45f, EyeLift = 1.1f, EyeCharge = 1.0f, EyeEvery = 5f, EyeEvery2 = 3.4f, BrainLift = 1.0f, DeathFor = 2.2f, WindFor = 0.62f, EyeGuard = 0.4f, HpPerExtra = 0.6f;   // EyeGuard: while the eye lives the brain takes this share of a blow; HpPerExtra: +60 % HP per extra living player (as the Elder)
        public const string HabitCover = "specimen_habit_cover", HabitRange = "specimen_habit_range";   // what the Lab Alpha fight taught it (story flags, saved with the world)
        public const int MaxHp = 91900, EyeHp = 27550, DeathRu = 1500;

        public static readonly MutantDef BrainDef = new MutantDef { Name = Name, Tier = 5, Hp = MaxHp, PhysDR = 0.0f, AnomDR = 0.5f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PsiBlast = true, PanicThreshold = 0f };
        public static readonly MutantDef EyeDef = new MutantDef { Name = EyeName, Tier = 5, Hp = EyeHp, PhysDR = 0.05f, AnomDR = 0.3f, Ap = 0, Mp = 0, Ac = 12, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        static SpecimenGrown()   // the brain is hit on its own drawn outline (HitProfiles are keyed by the art; a Mutant is keyed by its def's name)
        {
            foreach (var kv in new[] { (Name, "boss:" + ArtKey) }) { var (to, from) = kv; var P = GameData.HitProfiles.All; if (P.ContainsKey(from)) P[to] = P[from]; if (GameData.HitProfiles.Centre.ContainsKey(from)) GameData.HitProfiles.Centre[to] = GameData.HitProfiles.Centre[from]; if (GameData.HitProfiles.Runs.ContainsKey(from)) GameData.HitProfiles.Runs[to] = GameData.HitProfiles.Runs[from]; }
        }

        static readonly Dictionary<string, Pat> Pats = new Dictionary<string, Pat> { ["ring"] = Pat.Ring, ["fan"] = Pat.Fan, ["wave"] = Pat.Wave, ["spiral"] = Pat.Spiral, ["gapring"] = Pat.GapRing, ["orbit"] = Pat.Orbit, ["split"] = Pat.Split, ["laser"] = Pat.Laser, ["close"] = Pat.Close, ["rain"] = Pat.Rain, ["spores"] = Pat.Spores, ["curtain"] = Pat.Curtain };
        public static readonly string[][] Bag = { new[] { "ring", "fan", "wave", "spores", "hop" }, new[] { "curtain", "gapring" }, new[] { "spiral", "split", "laser" }, new[] { "close", "rain", "orbit" } };
        static readonly (int dx, int dy)[] AnchorAt = { (0, 0), (-8, -3), (8, -3), (0, 4) };   // from the Signal Room's mark

        /// <summary>Wind-up by move: the laser and the curtain are read for longer, the closing ring a little (the sprite holds its last wind-up frame, BrainSprite).</summary>
        public static float WindOf(string k) => k == "laser" ? 1.4f : k == "curtain" ? 1.15f : k == "close" ? 0.9f : WindFor;
        /// <summary>The share of a blow the brain takes: EyeGuard while its eye lives, so the eye is a real target (and a job to split in co-op); 1 for anything else.</summary>
        public static float Guard(ICombatant u) { var f = Current; return f != null && u == f.Unit && EyeAlive ? EyeGuard : 1f; }
        static int LivingPlayers() { int n = 0; for (int i = 0; i < Player.All.Count; i++) if (Player.All[i].IsAlive()) n++; return System.Math.Max(1, n); }

        // "IT REMEMBERS YOU": while the vat brain's fight runs (BrainBoss.Current, untouched) every 0.5 s each living player is sampled: next to cover, or far (> 9 tiles) from the vat. The bigger habit (>= 40 % of the samples, >= 20 samples) is kept as a story flag; here it is punished.
        static float _habitAt; static int _hN, _hCover, _hRange;
        static void Habit()
        {
            var b = BrainBoss.Current; bool on = b != null && b.Started && !b.Drained && !b.Gone && !Net.Client;
            if (!on)
            {
                if (_hN >= 20) { if (_hCover >= _hRange && _hCover * 10 >= _hN * 4) Story.Set(HabitCover); else if (_hRange * 10 >= _hN * 4) Story.Set(HabitRange); }
                _hN = _hCover = _hRange = 0; return;
            }
            if (Time.time < _habitAt) return; _habitAt = Time.time + 0.5f;
            for (int i = 0; i < Player.All.Count; i++)
            {
                var p = Player.All[i]; if (!p.IsAlive()) continue; _hN++;
                if (CombatantUtil.Distance(p, b.Unit) > 9f) _hRange++;
                bool cov = false; for (int dy = -1; dy <= 1 && !cov; dy++) for (int dx = -1; dx <= 1 && !cov; dx++) { var t = TerrainMap.GetTile(p.X + dx, p.Y + dy); cov = t != null && BrainBoss.CoverHp(t.Look) > 0; }
                if (cov) _hCover++;
            }
        }

        public static Mutant Eye; static float _eyeAngle, _eyeNext = -1f, _eyeFireAt = -1f, _eyeAimX, _eyeAimY, _dyingAt = -1f; static int _shots;
        public static BossFrame Current { get { var f = BossFrame.Current; return f != null && !f.IsMirror && f.Unit?.Db == BrainDef ? f : null; } }
        /// <summary>The frame the view draws: on a client the mirror too.</summary>
        public static BossFrame Shown { get { var f = BossFrame.Current; return f != null && f.Unit?.Db == BrainDef ? f : null; } }
        public static bool Active => Shown != null;
        public static bool IsEye(ICombatant u) => u != null && u == Eye;
        public static bool EyeAlive => Eye != null && Eye.IsAlive() && Eye.Hp > 0;
        public static bool EyeCharging => EyeAlive && _eyeFireAt >= 0f;
        public static float EyeChargeT => _eyeFireAt < 0f ? 0f : Mathf.Clamp01(1f - (_eyeFireAt - Time.time) / EyeCharge);
        public static float EyeDiedAt = -99f;
        /// <summary>On a client (NetWorld.ApplyProps): the eye's charge (0 = none) and death time as the host reports them.</summary>
        public static void NetEye(bool alive, float charge) { _eyeFireAt = alive && charge > 0f ? Time.time + (1f - charge) * EyeCharge : -1f; if (alive) EyeDiedAt = -99f; else if (EyeDiedAt < 0f) EyeDiedAt = Time.time; }
        /// <summary>Where the brain's cord leaves it and where the eye hangs (tile space, y down: the drawing height already taken off).</summary>
        public static (float x, float y) BrainCord(BossFrame f) { var (x, y) = Ballistics.Pos(f.Unit); return (x + 0.3f, y - BrainLift); }
        public static (float x, float y) EyeAt() { if (Eye == null) return (0f, 0f); var (x, y) = Ballistics.Pos(Eye); return (x, y - EyeLift); }

        static bool _spawnedHere;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Eye = null; _eyeFireAt = -1f; _dyingAt = -1f; }

        public static void Tick(float dt)
        {
            Habit();
            var cur = Current;
            if (cur != null)
            {
                if (!cur.Drained) TickEye(cur, Hazards.Standing(_standBuf), dt); else TickEnd(cur);
            }
            else if (Shown == null && Eye != null && !Net.Client) { EncounterState.Enemies.Remove(Eye); Eye = null; }      // (a client's eye comes and goes with the host's props block)
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || !Story.Has(BrainBoss.Escaped) || Player.Current == null) return;
            if (_spawnedHere || BossFrame.Current != null) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static BossFrame Spawn(int x, int y, bool intro)
        {
            var u = new Mutant(Name, x, y, BrainDef) { Hp = MaxHp, MaxHp = MaxHp }; EncounterState.Enemies.Add(u); Rt.SetOffset(u, 0f, 0f);
            var f = BossFrame.Begin(u, MaxHp); f.WakeReach = WakeRange; f.EmitDy = -BrainLift; f.Look = Flesh; f.GapBase = 2.0f; f.GapStep = 0.42f; f.TwinFrom = 1; f.Heavy = k => k == "laser" || k == "hop" || k == "curtain"; f.BagByPhase = Bag; f.Wind = WindOf; f.RotateTargets = true; f.Swivel = false;
            var anchors = new List<(int x, int y)>(); foreach (var (dx, dy) in AnchorAt) { var a = TerrainMap.FindNearestEnterable(x + dx, y + dy); if (!anchors.Contains(a)) anchors.Add(a); }
            f.Anchors = anchors.ToArray(); f.At = 0; f.HomeX = f.Anchors[0].x; f.HomeY = f.Anchors[0].y; u.X = f.HomeX; u.Y = f.HomeY;
            f.Act = (fr, m, t, now) => { fr.Emit(Pats[m.Kind], t); Sfx.Play("psi", TacticalGridView.GridToWorld(fr.Unit.X, fr.Unit.Y), 0.8f, 0.05f, 1.2f); fr.Done(m, now); };
            if (Story.Has(HabitCover)) f.CoverWear = 6;                                                          // you hid behind the furniture in Lab Alpha: it wears twice as fast
            else if (Story.Has(HabitRange)) f.PickAnchor = fr => { Player t = null; float bd = 1e9f; foreach (var q in Player.All) { if (!q.IsAlive()) continue; float d = CombatantUtil.Distance(q, fr.Unit); if (d < bd) { bd = d; t = q; } } int best = -1; float bb = 1e9f; for (int i = 0; i < fr.Anchors.Length; i++) { if (i == fr.At || t == null) continue; float d = (fr.Anchors[i].x - t.X) * (fr.Anchors[i].x - t.X) + (fr.Anchors[i].y - t.Y) * (fr.Anchors[i].y - t.Y); if (d < bb) { bb = d; best = i; } } return best < 0 ? (fr.At + 1) % fr.Anchors.Length : best; };   // you kited it from afar in Lab Alpha: it hops to the anchor nearest you
            f.OnStart = fr => { int n = LivingPlayers(); if (n > 1) fr.Unit.Hp = fr.Unit.MaxHp = fr.MaxHp = Mathf.RoundToInt(MaxHp * (1f + HpPerExtra * (n - 1))); if (Story.Has(HabitCover)) GameLog.Event("It remembers how you hid behind the furniture. The cover will not last."); else if (Story.Has(HabitRange)) GameLog.Event("It remembers how you kept your distance. It will come to you."); GameLog.Write("While the eye lives the brain shrugs off most of what you do: break the eye first."); Boss.SplashTitle = Name.ToUpperInvariant(); Boss.SplashSub = "IT REMEMBERS YOU"; Boss.SplashAt = Time.unscaledTime; };
            f.OnDrained = fr => { _dyingAt = Time.time; Hazards.Reset(); _eyeFireAt = -1f; GameLog.Event("Its eyes go dark one by one. The cord goes slack, and it hangs there, shaking."); };
            var (ex, ey) = TerrainMap.FindNearestEnterable(x + 2, y - 2);
            Eye = new Mutant(EyeName, ex, ey, EyeDef) { Hp = EyeHp, MaxHp = EyeHp, IsAggroed = true }; EncounterState.Enemies.Add(Eye); _eyeAngle = -45f; _eyeNext = Time.time + 3f; _eyeFireAt = -1f; EyeDiedAt = -99f; _dyingAt = -1f; _shots = 0;
            if (intro)
            {
                GameLog.Event("Among the dead consoles something hangs in the air: the brain from Lab Alpha's vat, grown, its violet eyes open. On a cord of nerve beside it floats the giant eye, and it turns to look at you. It remembers you.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.2f);
            }
            return f;
        }

        /// <summary>The eye: it circles the brain at the cord's length (floating: walls and furniture do not stop it), charges, fires a pattern from its own spot; its death is the cord going slack.</summary>
        static void TickEye(BossFrame f, List<Player> players, float dt)
        {
            if (Eye == null) return;
            if (!EyeAlive) { if (EyeDiedAt < 0f) { EyeDiedAt = Time.time; _eyeFireAt = -1f; GameLog.Event("The eye bursts on its cord. The cord goes slack, and the brain shrieks without a sound."); EncounterState.Enemies.Remove(Eye); } return; }
            float now = Time.time; var (bx, by) = Ballistics.Pos(f.Unit);
            if (_eyeFireAt < 0f) _eyeAngle += EyeOrbit * (f.Phase >= 2 ? 1.5f : 1f) * dt;                  // it holds still while it charges
            float r = _eyeAngle * Mathf.Deg2Rad, tx = bx + Mathf.Cos(r) * CordLength, ty = by + Mathf.Sin(r) * CordLength * 0.8f;
            int ix = Mathf.Clamp(Mathf.FloorToInt(tx), 1, TerrainMap.Width - 2), iy = Mathf.Clamp(Mathf.FloorToInt(ty), 1, TerrainMap.Height - 2);
            Eye.X = ix; Eye.Y = iy; Rt.SetOffset(Eye, tx - ix - 0.5f, ty - iy - 0.5f);
            Player brainT = f.Moves.Count > 0 ? f.Moves[0].Target : null; Player target = null; float bd = float.MaxValue; foreach (var p in players) { if (p == brainT && players.Count > 1) continue; float d = CombatantUtil.Distance(Eye, p); if (d < bd) { bd = d; target = p; } } if (target == null) return;      // (not the one the brain is on: co-op splits the room)
            if (_eyeFireAt < 0f && now >= _eyeNext && bd <= BeamReach)
            {
                _eyeFireAt = now + EyeCharge; var (px, py) = Ballistics.Pos(target); _eyeAimX = px; _eyeAimY = py;      // where you stood when it began: move
                Sfx.Play("psi", TacticalGridView.GridToWorld(Eye.X, Eye.Y), 0.7f, 0.04f, 1.4f);
            }
            if (_eyeFireAt >= 0f && now >= _eyeFireAt)
            {
                _eyeFireAt = -1f; _eyeNext = now + (f.Phase >= 2 ? EyeEvery2 : EyeEvery) * Random.Range(0.85f, 1.15f);
                var (ex, ey) = EyeAt(); int shot = _shots++ % 3; Pat pat = shot == 1 ? Pat.Curl : shot == 2 && f.Phase >= 3 ? Pat.Laser : Pat.Fan;      // fan, weeping (arcing tears), and in the last quarter a beam
                BulletKit.Emit(pat, ex, ey, Mathf.Atan2(_eyeAimY - ey, _eyeAimX - ex) * Mathf.Rad2Deg + (pat == Pat.Laser ? 90f : 0f), _eyeAimX, _eyeAimY, f.Phase, f.Look);
                Sfx.Play("lantern_flare", TacticalGridView.GridToWorld(Eye.X, Eye.Y), 0.8f, 0.03f, 0.8f);
            }
        }

        /// <summary>The end: held at 1 HP while the death clip plays, then it is gone for good.</summary>
        static void TickEnd(BossFrame f)
        {
            if (_dyingAt < 0f) _dyingAt = Time.time;
            if (Eye != null && Eye.IsAlive()) { Eye.Hp = 0; EncounterState.Enemies.Remove(Eye); if (EyeDiedAt < 0f) EyeDiedAt = Time.time; }
            if (Time.time - _dyingAt < DeathFor) return;
            EncounterState.Enemies.Remove(f.Unit); BossFrame.Reset(); BulletKit.Reset(); Story.Set(Done);
            foreach (var p in Player.All)
            {
                p.Ru += DeathRu; Rt.AddFocus(p, Rt.FocusMax);
                p.AddItem(new InventoryItem { Id = "specimen_tissue", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 1.5f, Price = 3200 });
            }
            var (cx, cy) = TerrainMap.FindNearestEnterable(f.HomeX, f.HomeY + 2); Stashes.Hoard(cx, cy, "The Specimen's Cache", 5, "What the lab fed it, and what it took from the people who came to end it.");
            Story.Journal("The Specimen: the brain that fled Secret Lab Alpha turned up again in Secret Lab Gamma, with its eye on a cord. It is dead. A piece of it is worth a great deal to a lab.");
            GameLog.Event("The cord falls, the eye with it, and the brain drops onto the floor of the Signal Room and lies still.");
            TurnLoop.CheckCombatEnd();
        }

        // ---------------- the picture (UnitSprites.For) ----------------

        static float _windFrom = -99f, _windEnd = -99f, _deadAt = -1f; static bool _wasWinding; static string _clip = "mind";
        /// <summary>The brain's picture this frame: the clip of what it is about to fire plays from the moment the wind-up begins (eyes shut, then the release frame as the bullets leave), the death clip when it is drained, else its idle loop.</summary>
        public static Sprite BrainSprite()
        {
            var a = BossArt.Of(ArtKey); var f = Shown; if (a == null || f == null) return null; float now = Time.time;
            if (f.Drained)
            {
                if (_deadAt < 0f) _deadAt = now; var ds = BossArt.Frames(a, "death"); if (ds == null) return null;
                int di = a.Clips["death"].IndexAt(now - _deadAt); return ds[di < 0 ? ds.Length - 1 : Mathf.Min(di, ds.Length - 1)];
            }
            _deadAt = -1f; bool w = f.Winding;
            if (!w && _wasWinding) _windEnd = now; if (w && !_wasWinding) { _windFrom = now; string d = f.Doing; _clip = d == "laser" ? "laser" : d == "ring" || d == "fan" || d == "wave" || d == "spiral" || d == "gapring" || d == "split" || d == "rain" ? "orbs" : "mind"; }
            _wasWinding = w;
            float ct = w ? Mathf.Min(now - _windFrom, WindFor - 0.02f) : WindFor - 0.02f + (now - _windEnd);   // a long wind-up holds the last wind-up frame, the release plays when it fires
            if (a.Clips.TryGetValue(_clip, out var c) && c.IndexAt(ct) is int ci && ci >= 0) { var cs = BossArt.Frames(a, _clip); if (cs != null) return cs[Mathf.Min(ci, cs.Length - 1)]; }
            var ids = BossArt.Frames(a, "idle"); if (ids == null) return null; return ids[Mathf.Clamp(a.Clips["idle"].IndexAt(now), 0, ids.Length - 1)];
        }
        /// <summary>1 while it stands; low while it gathers to hop (it flickers) and rising as it lands (TacticalGridView).</summary>
        public static float HopAlpha(ICombatant u) { var f = Shown; if (f == null || f.Unit != u) return 1f; return f.HoppingOut ? 0.25f + 0.2f * Mathf.Sin(Time.time * 40f) : f.Landing ? 0.7f : 1f; }

        /// <summary>The eye's picture this frame: dead (its death clip, held), charging (the charge clip over the charge time), else its idle loop.</summary>
        public static Sprite EyeSprite()
        {
            var a = BossArt.Of("specimen_eye"); if (a == null) return null; float now = Time.time;
            if (!EyeAlive && a.Clips.TryGetValue("death", out var dc)) { var ds = BossArt.Frames(a, "death"); if (ds == null) return null; int i = dc.IndexAt(now - EyeDiedAt); return ds[i < 0 ? ds.Length - 1 : Mathf.Min(i, ds.Length - 1)]; }
            if (EyeCharging) { var cs = BossArt.Frames(a, "charge"); if (cs != null) return cs[Mathf.Clamp((int)(EyeChargeT * cs.Length), 0, cs.Length - 1)]; }
            var ids = BossArt.Frames(a, "idle"); if (ids == null) return null; var ic = a.Clips["idle"]; return ids[Mathf.Clamp(ic.IndexAt(now), 0, ids.Length - 1)];
        }
    }
}
