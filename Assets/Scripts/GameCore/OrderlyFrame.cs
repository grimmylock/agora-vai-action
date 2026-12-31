// Boss: the ORDERLY, THE FINALE (Tier 6, the Autopsy Theatre). REMADE 2026-12-16 (Yan: "can we do the orderly next?", the remake finale "with blood and slash attacks", then "i dont like the idea of him being rooted the whole fight").
// The morgue STALKER is untouched (OrderlyBoss.cs: patrol, hide, chase corridor). When you reach the theatre, OrderlyBoss.EndStalk swaps the stalker for this: a Mutant on the BOSS FRAME + BULLET KIT (BossFrame.cs, BulletKit.cs).
// Unlike the Elder and the Specimen he WALKS: BossFrame.Roam. In the gaps between moves he closes in on you (a walk, a run from the second crack), stops where he can attack, and stands still from the wind-up to the release:
// the sprite is the tell (the saw / chop / grab / drip strips he already has, stretched to the wind-up), what he throws travels, he can be shot the whole fight, and his hit outline is the drawn one at wherever he stands.
// His own (BulletKit Look Blood: red slashes that make you bleed; red pools):
//  - CROSS-CUT (Pat.Cross): two sheets of slashes sweep in from either side and cross on you, each with a gap; from the second crack a third comes straight down the middle
//  - BLOOD DRAW (Pat.Slick, blood look): the IV pole's blood is lobbed over everything; each blob lands as a red pool that makes you bleed and eats the cover under it
//  - RAIL SAW (Pat.Rake): a lane is marked on the floor, he drags a blade down it in one rush and slashes fly off both sides of the line as he passes; he ends at the far end of the lane
// The room: from the second crack (50 %) he tears the lamp rail out of the ceiling and the theatre goes dark (the flashlight shows the telegraphs). The IV bag stays a target (Ballistics "Bag" part, x2.5, OrderlyFrame.BagHit):
// shoot it open and he stops mending (DRIP: he squeezes the bag and mends 6 % of his health, up to 3 times, unless you hurt him 3 % while he does it) and he bleeds.
// Moves by crack (BagByPhase): 0 fan, cross, draw, rake | 1 + rain, drip | 2 + curtain, rake (a second helping: he hunts, he runs) | 3 + spiral.
// Co-op: a database mirror (NetWorld "special" orderly); the frame flags carry "walking" (bit 64), so his legs move on every screen; the bullets ride the event stream; his position rides the enemy block. Host-decided hits.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class OrderlyFrame
    {
        public const string Name = "The Orderly", ArtKey = "orderly";
        public const int MaxHp = 130000;
        public const float DeathFor = 2.6f, BagMult = 2.5f, BagIntegrity = 38500f, DripHeal = 0.06f, DripBreak = 0.03f, WalkSpeed = 3.0f, RunSpeed = 4.2f, RakeLen = 11f, RakeWidth = 1.4f, GiveUp = 6f; public const int DripMax = 3;

        public static readonly MutantDef Def = new MutantDef { Name = Name, Tier = 6, Hp = MaxHp, PhysDR = 0.0f, AnomDR = 0.0f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        static OrderlyFrame()   // he is hit on his drawn outline (HitProfiles are keyed by the art; a Mutant is keyed by its def's name)
        {
            string from = "boss:" + ArtKey; var P = HitProfiles.All;
            if (P.ContainsKey(from)) P[Name] = P[from]; if (HitProfiles.Centre.ContainsKey(from)) HitProfiles.Centre[Name] = HitProfiles.Centre[from]; if (HitProfiles.Runs.ContainsKey(from)) HitProfiles.Runs[Name] = HitProfiles.Runs[from];
        }

        static readonly Dictionary<string, Pat> Pats = new Dictionary<string, Pat> { ["fan"] = Pat.Fan, ["cross"] = Pat.Cross, ["draw"] = Pat.Slick, ["rain"] = Pat.Rain, ["curtain"] = Pat.Curtain, ["spiral"] = Pat.Spiral };
        public static readonly string[][] Bag = { new[] { "fan", "cross", "draw", "rake" }, new[] { "rain", "drip" }, new[] { "curtain", "rake" }, new[] { "spiral" } };
        static readonly Dictionary<string, string> Clips = new Dictionary<string, string> { ["fan"] = "saw", ["cross"] = "chop", ["draw"] = "drip", ["rake"] = "saw", ["rain"] = "grab", ["curtain"] = "chop", ["spiral"] = "saw", ["drip"] = "drip" };
        public static float WindOf(string k) => k == "drip" ? 1.4f : k == "rake" ? 1.05f : k == "cross" || k == "curtain" ? 0.95f : k == "draw" || k == "spiral" ? 0.85f : 0.7f;

        public static BossFrame Current { get { var f = BossFrame.Current; return f != null && !f.IsMirror && f.Unit?.Db == Def ? f : null; } }
        public static BossFrame Shown { get { var f = BossFrame.Current; return f != null && f.Unit?.Db == Def ? f : null; } }
        public static bool Active => Shown != null;
        public static bool Is(ICombatant u) => u is Mutant m && m.Db == Def && BossFrame.Is(u);

        // bag and mending (host)
        static float _bagLeft = BagIntegrity; static bool _burst; static int _drips, _dripHp, _stage; static float _drop = -1f, _dyingAt = -1f, _roamSince = -1f, _nextStep; static Hazard _lane;
        public static bool BagBurst => _burst;

        public static BossFrame Spawn(int x, int y, bool intro)
        {
            var u = new Mutant(Name, x, y, Def) { Hp = MaxHp, MaxHp = MaxHp }; EncounterState.Enemies.Add(u); Rt.SetOffset(u, 0f, 0f);
            _bagLeft = BagIntegrity; _burst = false; _drips = 0; _dripHp = 0; _stage = 0; _dyingAt = -1f; _roamSince = -1f; _nextStep = 0f; _lane = null; _drop = -1f;
            var f = BossFrame.Begin(u, MaxHp); BulletKit.Tint = "pale"; BulletKit.Shelter = true; f.CoverWear = 2;          // (2026-12-31: his wave breaks on the tables; a table stands up to three of them)
            f.WakeReach = 40f; f.Look = BulletKit.Blood; f.FaceTarget = true; f.EmitDy = -1.2f; f.GapBase = 2.4f; f.GapStep = 0.35f; f.TwinFrom = 2; f.FaceLeft = true;
            f.Heavy = k => k == "cross" || k == "draw" || k == "rake" || k == "curtain" || k == "spiral"; f.BagByPhase = Bag; f.Wind = WindOf;
            f.Solo = k => k == "rake"; f.Telegraph = Telegraph; f.Act = Act; f.Roam = Roam;
            f.OnDrained = fr => { _dyingAt = Time.time; Hazards.Reset(); GameLog.Event("Its legs fold one by one. The IV pole tips over and rings on the tiles, and the face on its belly goes on screaming without a sound."); };
            if (intro) { f.WakeReach = 0f; _drop = Time.time + 2.2f; Story.Cutscene(x + 0.5f, y + 0.5f, 2.0f); Sfx.Play("saw_scrape", TacticalGridView.GridToWorld(x, y), 1f, 0f); }
            return f;
        }

        static List<Player> Targets(BossFrame f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();

        /// <summary>Walk at the target (a step every WalkStep s, RunStep from the second crack) until in range with a clear line; true = in position. After GiveUp s of trying (a table in the way) he attacks from where he is.</summary>
        static bool Roam(BossFrame f, Player t, float now)
        {
            if (LiveOrderly.On) return false;          // the live one gets about by himself (OrderlyRoach.cs) and has his own blows (OrderlySaws.cs)
            var u = f.Unit; int d = CombatantUtil.Distance(u, t); int want = f.Phase >= 2 ? 4 : f.Phase == 1 ? 5 : 6;
            bool seen = d <= 2 || GameServices.Grid != null && GameServices.Grid.CheckLineOfSight(u.X, u.Y, t.X, t.Y);
            if (d <= want && seen || _roamSince >= 0f && now - _roamSince > GiveUp) { _roamSince = -1f; return true; }
            if (_roamSince < 0f) _roamSince = now;
            f.FaceLeft = t.X < u.X;
            if (now >= _nextStep) { _nextStep = now + 1f / (f.Phase >= 2 ? RunSpeed : WalkSpeed); u.MoveToward(t.X, t.Y); }   // a tile every 1/speed s: the slide (Rt.Glide) keeps pace, so he walks smoothly and never lags then snaps
            return false;
        }

        /// <summary>A move begins winding up: the rail saw marks its lane (tracks you until just before the release), the drip notes his health.</summary>
        static void Telegraph(BossFrame f, BossFrame.Move m, Player t0)
        {
            if (m.Kind == "drip") { _dripHp = f.Unit.Hp; return; }
            if (m.Kind != "rake") return;
            float now = Time.time, tele = m.WindUntil - now; float ang = 0f;
            var z = _lane = Hazards.Add(HazardShape.Line, "lane", LiveOrderly.On ? "bone" : "pale", now, tele, 0f, 0, f); z.Width = RakeWidth;
            z.Upd = (th, n) =>
            {
                var (x0, y0) = Ballistics.Pos(f.Unit); if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = Ballistics.Pos(t0); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; }
                float len = WeaverBoss.WallLen(x0, y0, ang, RakeLen), r = ang * Mathf.Deg2Rad; th.Ax = x0; th.Ay = y0; th.Bx = x0 + Mathf.Cos(r) * len; th.By = y0 + Mathf.Sin(r) * len;
            };
            z.Upd(z, now);
        }

        static void Act(BossFrame f, BossFrame.Move m, Player t, float now)
        {
            var h = f.Unit; var pos = TacticalGridView.GridToWorld(h.X, h.Y);
            if (m.Kind == "drip") { Drip(f); f.Done(m, now); return; }
            if (m.Kind == "rake") { Rake(f); f.Done(m, now); return; }
            float dy = f.EmitDy; if (LiveOrderly.Hands(f.Unit, m.Kind, out float hx, out float hy)) { var (ux, uy) = Ballistics.Pos(f.Unit); f.EmitDx = (hx - ux) * (f.FaceLeft ? -1f : 1f); f.EmitDy = hy - uy; }          // 2026-12-31: the live body: off his blades, out of his bag
            f.Emit(Pats[m.Kind], t); f.EmitDx = 0f; f.EmitDy = dy; Sfx.Play("saw_scrape", pos, 0.8f, 0.05f, m.Kind == "draw" ? 0.7f : 1.1f); f.Done(m, now);
        }

        /// <summary>The rail saw: slashes along the lane and he rushes down it to its far end (a free tile on the lane).</summary>
        static void Rake(BossFrame f)
        {
            var h = f.Unit; var z = _lane; var (x0, y0) = Ballistics.Pos(h); float ex = z != null ? z.Bx : x0, ey = z != null ? z.By : y0;
            float dx = ex - x0, dy = ey - y0, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 1.5f) return;
            for (float back = 0f; back < len - 1f; back += 0.5f)
            {
                float lx = ex - dx / len * back, ly = ey - dy / len * back; int tx = Mathf.FloorToInt(lx), ty = Mathf.FloorToInt(ly);
                if (TerrainMap.CanEnterTile(tx, ty) && TerrainMap.UnitAt(tx, ty, h) == null) { ex = lx; ey = ly; break; }
            }
            BulletKit.Emit(Pat.Rake, x0, y0 - 1.2f, 0f, ex, ey - 1.2f, f.Phase, f.Look);
            int nx = Mathf.FloorToInt(ex), ny = Mathf.FloorToInt(ey); if (TerrainMap.CanEnterTile(nx, ny) && TerrainMap.UnitAt(nx, ny, h) == null) { h.X = nx; h.Y = ny; f.HomeX = nx; f.HomeY = ny; Rt.SetOffset(h, ex - nx - 0.5f, ey - ny - 0.5f); }
            Sfx.Play("saw_scrape", TacticalGridView.GridToWorld(nx, ny), 1f, 0.03f, 0.8f);
        }

        /// <summary>The drip: he squeezes the bag and mends DripHeal of his health, unless the bag is burst, he has done it DripMax times, or you hurt him DripBreak of it while he squeezed (the bag bursts).</summary>
        static void Drip(BossFrame f)
        {
            var h = f.Unit;
            if (_burst || _drips >= DripMax) { GameLog.Write("It squeezes the bag. Nothing comes out of it."); return; }
            if (_dripHp - h.Hp >= MaxHp * DripBreak) { Burst(f, "The IV bag bursts. Black fluid sprays over the tiles, and it bleeds."); return; }
            Sfx.Play("drip_squeeze", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.05f); _drips++;
            h.Hp = Mathf.Min(h.MaxHp, h.Hp + Mathf.RoundToInt(MaxHp * DripHeal)); GameLog.Write("It squeezes the bag on its pole. Dark fluid runs down the tube into it, and it straightens.");
        }

        // the live one drinks on the wall (OrderlySaws.cs)
        internal static bool MayDrip => !_burst && _drips < DripMax && Current != null && !Current.Drained;
        internal static void DripBegins() { var f = Current; if (f == null) return; _dripHp = f.Unit.Hp; Sfx.Play("drip_squeeze", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.05f); GameLog.Write("It hangs from the wall and squeezes the bag on its pole. Shoot the bag!"); }
        internal static bool DripBroken => Current != null && _dripHp - Current.Unit.Hp >= MaxHp * DripBreak;
        internal static void DripEnds() { if (!_burst && Current != null) Drip(Current); }
        /// <summary>A round in the IV bag (Ballistics: the crosshair on the upper back): x2.5 damage; the bag only holds BagIntegrity of it, then it bursts: no more mending, he bleeds, and he is stunned for 2.5 s.</summary>
        public static float BagHit(float raw)
        {
            var f = Current; if (f == null || f.Drained || _burst) return raw;
            _bagLeft -= raw; if (_bagLeft <= 0f) Burst(f, "Your round tears the IV bag open. Black fluid sprays across the tiles and it screams.");
            return raw * BagMult;
        }
        static void Burst(BossFrame f, string line)
        {
            _burst = true; f.Unit.StatusEffects.Bleeding = true; f.Next = Mathf.Max(f.Next, Time.time + 2.5f); f.Moves.Clear(); OrderlyRoach.Fell();
            Sfx.Play("hit_hard", null, 1f, 0.03f, 0.7f); CombatFx.PxAt("ord_bag", f.Unit.X, f.Unit.Y); GameLog.Event(line);
        }

        // ---------------- the fight ----------------
        public static void Tick(float dt)
        {
            var s = Shown; if (s == null) { _lamps = false; return; } if (s.Phase < 2) _lamps = false; else if (!_lamps) { _lamps = true; LampTear(); }          // (every machine: a friend's theatre goes dark too)
            if (OrderlyRoach.On && Net.Client && !s.Drained) { Rt.HoldSlide(s.Unit); OrderlyRoach.Put(s.Unit, Time.time); }
            var f = Current; if (f == null || Net.Client) return; if (_drop > 0f && Time.time > _drop) { _drop = -1f; f.WakeReach = 40f; }
            if (f.Drained) { OrderlyRoach.End(); TickEnd(f); return; }
            if (LiveOrderly.On && f.Started && _drop < 0f) { float t = Time.time; if (!OrderlyRoach.On) OrderlyRoach.Begin(f.Unit); if (f.Moves.Count > 0 || f.PulseAt >= 0f) OrderlyRoach.Rest(f.Unit, t); else { var near = f.Unit; Player p = null; float bd = 1e9f; for (int i = 0; i < Player.All.Count; i++) { var q = Player.All[i]; if (!q.IsAlive() || Body.Down(q)) continue; float d = CombatantUtil.Distance(q, near); if (d < bd) { bd = d; p = q; } } OrderlyRoach.Tick(f.Unit, p, t); } }
            if (f.Phase > _stage) { _stage = f.Phase; var l = Targets(f); if (l.Count > 0 && !LiveOrderly.On) { var (bx, by) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(l[0]); BulletKit.Emit(Pat.Fall, bx, by, 0f, tx, ty, f.Phase, f.Look); } }          // 2026-12-31: at every crack he tears at the ceiling: marked pieces come down, hurt, and stay as cover
        }

        /// <summary>The second crack: he hooks the lamp rail with a blade and tears it out of the ceiling; every placed light in the theatre goes out.</summary>
        static void LampTear()
        {
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == OrderlyBoss.Lair); if (l == null) return;
            if (!Net.Client) for (int k = 0; k < 2; k++) CombatFx.PxAt("ord_lamp", l.X + (k * 2 - 1) * 2, l.Y - 1);
            for (int y = l.Y - 2; y <= l.Y + 2; y++) for (int x = l.X - 2; x <= l.X + 2; x++) { var t = TerrainMap.GetTile(x, y); if (t?.Look != "lamprig") continue; TerrainMap.SetTileType(x, y, t.Type, "lamprig_down"); LiveOrderly.PieceDown(x + 0.5f, y + 0.5f, true); }          // (the big lamp comes down, on every machine)
            LightMap.Snuff(l.X - 17, l.Y - 15, l.X + 17, l.Y + 15); if (Net.Client) return; Boss.Splash("PHASE 3", "It is running now."); Sfx.Play("saw_scrape", null, 1f, 0f, 0.8f);
            GameLog.Event("It hooks the lamp rail with a saw blade and tears it out of the ceiling. The light goes with it, and the sawing comes faster.");
        }

        static bool _lamps;
        /// <summary>A piece of the ceiling is down (BulletKit.Drops, every machine).</summary>
        internal static void Fallen(float x, float y, bool stays) { if (!LiveOrderly.On) CombatFx.PxAt("gaunt_rock", Mathf.FloorToInt(x), Mathf.FloorToInt(y)); LiveOrderly.PieceDown(x, y, stays); }

        static void TickEnd(BossFrame f)
        {
            if (_dyingAt < 0f) _dyingAt = Time.time; if (Time.time - _dyingAt < DeathFor) return;
            EncounterState.Enemies.Remove(f.Unit); BossFrame.Reset(); BulletKit.Reset(); Story.Set(OrderlyBoss.Done);
            foreach (var p in Player.All) p.AddItem(new InventoryItem { Id = "orderly_tag", Name = OrderlyBoss.Trophy, Type = "misc", Qty = 1, WeightKg = 0.1f, Price = 4200 });
            Story.Journal("The Orderly: something that had been a patient and had become an insect kept the Hospital Morgue. It is down. Its ward name tag reads a name nobody has said in years.");
            TurnLoop.CheckCombatEnd();
        }

        // ---------------- the picture (UnitSprites.For) ----------------
        static float _windFrom = -99f, _deadAt = -1f, _windLen = 0.6f; static bool _wasWinding; static string _clip = "saw";
        static string V(string clip, Dictionary<string, VergerBoss.Clip> cs) => _burst && cs.ContainsKey(clip + "_b") ? clip + "_b" : clip;
        /// <summary>His picture this frame: the death clip once drained; the walk (the run from the second crack) while he closes in; while winding up the clip of what he is about to do, its lead-up stretched to the wind-up so the
        /// release lands on its hit frame; else the idle loop. The burst-bag copies once the bag is gone.</summary>
        static float _walked, _lx, _ly; static bool _lok;
        public static Sprite Sprite()
        {
            var a = BossArt.Of(ArtKey); var f = Shown; if (a == null || f == null) return null; float now = Time.time; var cs = a.Clips;
            if (f.Drained)
            {
                if (_deadAt < 0f) _deadAt = now; string dn = V("death", cs); var ds = BossArt.Frames(a, dn); if (ds == null) return null;
                int di = cs[dn].IndexAt(now - _deadAt); return ds[di < 0 ? ds.Length - 1 : Mathf.Min(di, ds.Length - 1)];
            }
            _deadAt = -1f;
            var (wx, wy) = Ballistics.Pos(f.Unit); float wd = Mathf.Sqrt((wx - _lx) * (wx - _lx) + (wy - _ly) * (wy - _ly)); if (_lok && wd < 3f) _walked += wd; _lx = wx; _ly = wy; _lok = true;   // (distance walked, so a step up or down the screen moves the feet as much as one sideways)
            if (f.MovingNow) { string wn = V(f.Phase >= 2 ? "run" : "walk", cs); var ws = BossArt.Frames(a, wn); if (ws != null) return ws[BossArt.WalkIndex(_walked, (f.Phase >= 2 ? 2.4f : 1.6f) * BossArt.ScaleOf(ArtKey), ws.Length)]; }   // shortcut: stride lengths are guesses (1.6 / 2.4 tiles at full size), tune if the feet skate
            bool w = f.Winding;
            if (w && !_wasWinding) { _windFrom = now; string d = f.Doing; _windLen = d == "" ? f.PulseWind : WindOf(d); _clip = d != "" && Clips.TryGetValue(d, out var cn) ? cn : "hurt"; }
            _wasWinding = w;
            string cl = V(_clip, cs);
            if (cs.TryGetValue(cl, out var c))
            {
                float t = now - _windFrom, pre = Mathf.Max(0.05f, c.PreHitSeconds); t = t < _windLen ? t * pre / _windLen : pre + (t - _windLen);
                int ci = c.IndexAt(t); if (ci >= 0) { var css = BossArt.Frames(a, cl); if (css != null) return css[Mathf.Min(ci, css.Length - 1)]; }
            }
            string idn = V("idle", cs); var ids = BossArt.Frames(a, idn); if (ids == null) return null; return ids[Mathf.Clamp(cs[idn].IndexAt(now), 0, ids.Length - 1)];
        }
    }
}
