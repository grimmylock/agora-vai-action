// Story 9 (2026-12-14): Tier 5 - The Array (mission "array", steps 1-10; designs in returns/agora_vai_dev_session/1a-1b-1e, STORY_DIALOGUE.md). Starts when the Summit (Tier 4) is done.
//  1 briefed (Osei by radio: the countermeasure only exists with core_kept; Tolik's choice at the Barrier) -> 2 the North Rim (T5RimScene) -> 3 Bosch's job (Captain's Row: do it / pay / take) -> 4 the charges
//  -> 5 the Bunker Apron (T5ApronScene; the front is suicide) -> 6 the Hangar Door is blown (5 s ember disc, 600) -> 7 the Hangar's guards and the Grey Heavy are down, thermite in hand, the crippled Obelisk's mercy
//  -> 8 the Array Commander is broken (ArrayCommander.cs) -> 9 the console: countermeasure (10 s, fails by design) then thermite (T5SilenceScene) -> 10 the quiet after (T5QuietScene), the gravity choice -> Done, tier5_done.
// The bunker is a real walled building now (TierMaps.Tier5Old): a Hangar (west) and the Control Hall (east) behind one wall with a gap; the only way in is the Hangar Door, which is steel until the charges blow it.
// Co-op: all state is the host's (Story flags); clients get the units and hazards as mirrors, the scenes through Cine, and the one thing no other channel carries - the blown door - as NetBits (1 byte at the end of the snapshot).
// ponytail (NOT built): the Hale crate and helmets (log only), the main door's machine gun (a log line; the front wall is just solid), Bosch's Locker (Bosch is a talk, not a unit, so he can't die), a real Hold E for the
// countermeasure (a 10 s timer started by E), the Heavy's art (a human with a heavy gun), the Commander's own "those" faction, the converted-Obelisk -> Husks switch, mutants turning to face north, the Hall/Tackle scenes
// (ArrayCommander.cs already has its own intro and tackle), the gravity device as an item, and every number is a guess.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Tier5Story
    {
        public const string M = "array", Rim = "North Rim", Lower = "Lower Switchback", Bend = "Second Bend", Ditch = "Drainage Ditch", Upper = "Upper Switchback", Apron = "Bunker Apron", DoorLm = "Hangar Door",
            Hangar = "Hangar", Hall = "Control Hall", ConsoleLm = "Console", Row = "Captain's Row", Pump = "Dock Pump House", Sluice = "Sluice Chamber", Bone = "Bone Circle";
        public const int PayPrice = 2500, FinalPay = 3000, BreachDamage = 600; public const float BreachR = 3f, BreachTele = 5f, CmSeconds = 10f;
        public static string ZoneOverride;
        static string Map5 => MacroMapDatabase.MapOf("quarry_basin");
        static bool OnTier5 => (ZoneOverride ?? TerrainMap.ZoneId) == Map5;

        static float _breachAt = -1f, _cmEnd = -1f, _nextGrenade; static Hazard _breach;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { _breachAt = _cmEnd = -1f; _nextGrenade = 0f; _breach = null; _netOpen = false; }

        static LandmarkInstance Lm(string name) => TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == name);
        static (float x, float y) At(string name) { var l = Lm(name); return l == null ? (0f, 0f) : (l.X + 0.5f, l.Y + 0.5f); }

        // ---------------- the wire: 1 byte (bit 0: the hangar door is blown) ----------------
        static bool _netOpen;
        public static byte NetBits() => (byte)(Story.Has("hangar_open") ? 1 : 0);
        public static void ApplyNet(byte b) { if ((b & 1) != 0 && !_netOpen && OnTier5) { _netOpen = true; OpenDoor(); } }

        // ---------------- the three Cine scenes (each appended to Cine.Known, in this order) ----------------
        public static readonly Cine.Scene RimScene = new Cine.Scene { Id = "t5_rim", Length = 8f, End = () => { if (Story.Step(M) == 1) { Story.SetStep(M, 2); AskBosch(); } } };
        public static readonly Cine.Scene ApronScene = new Cine.Scene { Id = "t5_apron", Length = 6f, End = () => { if (Story.Step(M) == 4) { Story.SetStep(M, 5); Story.SetObjective(M, "Blow the Hangar Door on the bunker's side", DoorLm); Story.Journal("The Bunker Door: a machine gun holds the front corridor. The hangar door on the side wall is steel, but charges will open it."); } } };
        public static readonly Cine.Scene SilenceScene = new Cine.Scene { Id = "t5_silence", Length = 6f, End = () => { Story.Radio("Tolik", "...Is it supposed to be that quiet?"); Story.Journal("The Array: the console is burning. The song has stopped."); Story.SetObjective(M, "Leave the bunker", Apron); } };
        public static readonly Cine.Scene QuietScene = new Cine.Scene { Id = "t5_quiet", Length = 10f, End = AskGravity };
        static Tier5Story()
        {
            RimScene.Add(0f, () => { var (x, y) = At(Rim); Cine.Cam(x, y, 6f); }).Add(3f, () => { var (x, y) = At(Upper); Cine.Cam(x, y, 7f, 1.5f); }).Add(6f, () => { var (x, y) = At("The Array"); Cine.Cam(x, y, 9f, 1.2f); }, () => Story.Radio("Lev", "That's the sound. Nine years and it's still the same sound."));
            ApronScene.Add(0f, () => { var (x, y) = At(Apron); Cine.Cam(x, y, 6f); }).Add(3f, () => { var (x, y) = At(Hall); Cine.Cam(x, y, 7f, 2f); }, () => GameLog.Event("A machine gun holds the front corridor. Nothing gets past the corner. We need another way in - that hangar door on the side."));
            SilenceScene.Add(0f, () => { var (x, y) = At(ConsoleLm); Cine.Cam(x, y, 5f); }, () => GameLog.Event("The array screams, then goes silent. Dust settles. Above, the chanting has stopped."));
            QuietScene.Add(0f, () => { var (x, y) = At(Apron); Cine.Cam(x, y - 8f, 10f, 1.5f); }, () => QuietHost());
        }
        public static void Register(List<Cine.Scene> known) { known.Add(RimScene); known.Add(ApronScene); known.Add(SilenceScene); known.Add(QuietScene); }

        // ---------------- the mission, every game minute (TurnLoop) ----------------
        public static void Tick()
        {
            if (Player.Current == null || Net.Mode == Net.Role.Client) return;
            int st = Story.Step(M);
            if (st == 0 && Story.IsDone("summit")) { Begin(); return; }
            if (st >= 6 && Story.Has("hangar_open") && OnTier5) OpenDoor();            // a loaded save, a rebuilt map: the door stays blown
            if (!OnTier5 || st == 0 || st >= Story.Done) return;
            if (st == 1 && Story.AnyNear(Rim, 8) && !Cine.Active) Cine.Play(RimScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Rim, 8)));
            if (st == 3 && Story.Has("charges_taken") && Cleared("array_crew")) Charges("Bosch's crew is down. The charges were in a locker under the cabin: oilcloth, a tag, BOSCH.");
            if (st >= 4 && st < 6) Road();
            if (st == 4 && Story.AnyNear(Apron, 8) && !Cine.Active) Cine.Play(ApronScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Apron, 8)));
            if (st == 6 && !Story.Has("hangar_placed") && Story.AnyNear(Hangar, 16)) PlaceHangar();
            if (st == 6 && Story.Has("hangar_placed") && Cleared("array_hangar")) { Story.SetStep(M, 7); Story.SetObjective(M, "Reach the Control Hall", Hall); Story.Journal("The Hangar: the guards are down. The Grey Heavy carried thermite."); GameLog.Event("The Grey Heavy goes down. A thermite charge, still clipped to his belt."); }
            if (st == 7 && ((ArrayCommander.Current?.Broken ?? false) || Story.Has(ArrayCommander.Done))) { Story.SetStep(M, 8); Story.SetObjective(M, "Burn the console", ConsoleLm); Story.Journal("The Array Commander is down. His projector no longer covers the console: a six-inch gap glows."); }
            if (st == 9 && Story.AnyNear(Apron, 6) && !Story.Has("quiet_played") && !Cine.Active) { Story.Set("quiet_played"); Cine.Play(QuietScene, Player.Current); }
            if (st == 3 && Story.Has("charges_job") && !Story.Has("array_job_found") && TerrainMap.ZoneId == "drydock_tunnels" && Story.AnyNear(Sluice, 5)) { Story.Set("array_job_found"); GameLog.Event("What the fitters sealed: a crate and a dock plan. Take them up to Bosch."); }
        }

        static void Begin()
        {
            Story.SetStep(M, 1); Story.SetObjective(M, "Cross the Quarry Basin to the North Rim", Rim);
            if (Story.Has("core_kept")) { Story.Set("countermeasure_ready"); Story.Radio("Osei", "The countermeasure's built round the Preacher's core. Plug it into their console and it should cancel the array from inside. If it fails - thermite. Always bring thermite."); }
            else if (Story.Has("core_sold_garrison")) Story.Radio("Osei", "The Garrison have the core. Which means someone else has it by now. Burn the console. And if you see a violet sphere in there - be careful what you shoot.");
            else Story.Radio("Osei", "Without the core there's no countermeasure. So we do it the old way: get in, burn the console, get out. I hate the old way.");
            if (Story.Has("pavel_taken")) Story.Radio("Osei", "He would have said he's sorry he can't come. He always says that.");
            else if (Story.Has("pavel_sedated")) Story.Radio("Pavel", "...I'm sorry I can't come. ...Sorry.");
            else Story.Radio("Pavel", "I'm sorry I can't come. I'd only slow you down. I'll be on the radio. I'll be... very present.");
            Story.Journal("Before the Push: the array sits past the Quarry Basin. Get into the Control Bunker and kill the broadcast.");
        }

        // ---------------- E ----------------
        public static bool TryInteract(Player p)
        {
            int st = Story.Step(M);
            if (st == 1 && !Story.Has("tolik_asked") && Story.Near(p, Tier4Story.BarrierName, 5) && Lm(Tier4Story.BarrierName) != null) { Story.Set("tolik_asked"); TalkTolik(); return true; }
            if (!OnTier5) return false;
            if ((st == 2 || st == 3) && Story.Near(p, Row, 9)) { TalkBosch(p, st); return true; }
            if (st >= 4 && st < 6 && Story.Near(p, DoorLm, 3)) { Plant(); return true; }
            if (st < 4 && Story.Near(p, DoorLm, 3)) { GameLog.Event("Blast-rated steel. You'd need charges."); return true; }
            if (st == 7 && Story.Has("hangar_placed") && !Story.Has("obelisk_mercy") && !Story.Has("obelisk_left") && Story.Near(p, Hangar, 6)) { Mercy(); return true; }
            if (st == 8 && Story.Near(p, ConsoleLm, 4)) { Console(); return true; }
            if (st == 9 && Story.Has("quiet_played") && !HasGravity() && Story.Near(p, Apron, 8)) { AskGravity(); return true; }
            return false;
        }

        static void TalkTolik() => Story.Talk("Tolik Brodsky", new[] { "You're going north? Up the road with the dishes? Gertrude wants to come. I also want to come. Mostly Gertrude." },
            new[] { "Come with us.", "Hold the Barrier. Miro needs you more." }, i =>
            {
                if (i == 1) { Story.Set("tolik_held_barrier"); Story.Talk("Tolik Brodsky", new[] { "...Fair. Somebody has to be very large in the middle. But if you scream, I'm coming. I'm warning you now." }); }
                else Story.Talk("Tolik Brodsky", new[] { "Ha! Go ahead, I'll catch up. Miro needs me to carry three things first. Big things." });
            });

        // ---------------- Bosch: do his job / pay / take ----------------
        static void AskBosch() { Story.SetObjective(M, "Ask Bosch at Captain's Row for breach charges", Row); Story.Radio("Osei", "The bunker is blast-rated. We need charges, and the salvage crew in the Ship Graveyard cut hulls for a living."); Story.Journal("The Dug Basin: the road winds up in switchbacks with sandbags at every turn. Charges first - Bosch's crew, Captain's Row."); }

        static void TalkBosch(Player p, int st)
        {
            if (st == 3 && Story.Has("array_job_found")) { Story.Talk("Bosch", new[] { "A strongbox and the dock plan. My grandfather worked that dock. Charges are on the crate. Don't stand close when they go - I mean it." }); Story.Set("charges_earned"); Charges("Bosch's crew stays and sells Tier 5 stock."); return; }
            Story.Talk("Bosch", new[] { "Charges? We cut hulls, not bunkers. ...But a charge doesn't care what it opens.", "Under the dry dock there's a room the fitters sealed when the sea came in. Whatever they hid, I want it. Bring it up and the charges are yours." },
                new[] { "Deal.", $"We'll pay instead. ({PayPrice} Ru)", "We're taking them." }, i =>
                {
                    if (i == 0) { Story.Set("charges_job"); Story.SetStep(M, 3); Story.SetObjective(M, "Bring up what the fitters sealed in the Sluice Chamber", Pump); Story.Journal("The Charges: Bosch wants what the fitters sealed under the dry dock."); Story.Talk("Bosch", new[] { "Take lamps. The tunnels flood when you least want them to." }); }
                    else if (i == 1)
                    {
                        if (p.Ru < PayPrice) { Story.Talk("Bosch", new[] { "Then pay like it's your bunker. Because it is. (You need " + PayPrice + " Ru.)" }); return; }
                        p.Ru -= PayPrice; Story.Set("charges_paid"); Story.Talk("Bosch", new[] { "Then pay like it's your bunker. Because it is." }); Charges("Paid. The crew stays, at full price.");
                    }
                    else
                    {
                        Story.Set("charges_taken"); Story.SetStep(M, 3); Story.SetObjective(M, "Take the charges from Bosch's crew", Row);
                        foreach (var q in Player.All) q.AdjustReputation("Wanderers", -Player.RepPoint * 2);
                        Story.Talk("Bosch", new[] { "...Then you'll take them over my crew. Boys! Up!" }, null, null);
                        var crew = new List<Mutant>(); for (int k = 0; k < 4; k++) { var (w, a) = EncounterGeneration.PickFactionLoadout("Wanderers", "Experienced", 5, k == 0); crew.Add(new HumanEnemy("Salvager", 0, 0, "Wanderers", "Experienced", w, a)); }
                        var l = Lm(Row); if (l != null) Place("array_crew", l.X, l.Y, "Wanderers", crew, true);
                    }
                });
        }

        static void Charges(string line)
        {
            Story.SetStep(M, 4); Story.SetObjective(M, "Climb the road to the Bunker Apron", Apron);
            Story.Journal("The Charges: the group has breach charges. " + line); Story.Radio("Osei", "Good. Now the road - quiet if you can.");
        }

        // ---------------- squads ----------------
        static bool Cleared(string tag) { var qs = MacroState.Current.OfflineSquads.Where(q => q.QuestId == "story:" + tag).ToList(); return qs.Count > 0 && !qs.SelectMany(q => q.Members).Any(m => m.IsAlive()); }

        static void Place(string tag, int x, int y, string faction, List<Mutant> members, bool aggro = false)
        {
            var sq = SquadManager.PlaceQuestSquad(TerrainMap.RegionAt(x, y) ?? "quarry_basin", faction, members, "story:" + tag);
            int k = 0;
            foreach (var m in members) { var (fx, fy) = TerrainMap.FindNearestEnterable(x + (k % 3) * 2 - 2, y + (k / 3) * 2, 8); m.X = fx; m.Y = fy; m.IsAggroed = aggro; k++; }
            if (!aggro && sq != null) sq.Job = "hold";
        }
        static List<Mutant> Obelisk(int n, string rank, string name = "Fanatic") { var l = new List<Mutant>(); for (int i = 0; i < n; i++) { var (w, a) = EncounterGeneration.PickFactionLoadout("Obelisk", rank, 5, i == 0); l.Add(new HumanEnemy(name, 0, 0, "Obelisk", rank, w, a)); } return l; }

        // ---------------- the serpentine road ----------------
        static void Road()
        {
            if (!Story.Has("road_placed"))
            {
                string[] posts = { Lower, Bend, Upper }; var pts = posts.Select(Lm).ToList();
                if (pts.Any(l => l == null) || Player.All.Any(q => pts.Any(l => System.Math.Max(System.Math.Abs(q.X - l.X), System.Math.Abs(q.Y - l.Y)) < 26))) return;   // never in front of you (rule 7)
                Story.Set("road_placed");
                for (int i = 0; i < 3; i++) Place("array_road", pts[i].X, pts[i].Y, "Obelisk", Obelisk(i == 2 ? 4 : 3, i == 2 ? "Professional" : "Experienced"));
                var cul = TerrainMap.FindNearestEnterable(pts[2].X - 3, pts[2].Y + 3, 6); var packs = new List<Mutant>(); for (int i = 0; i < 3; i++) { var d = EncounterGeneration.PickRandomMutantByTier(5, 5) ?? EncounterGeneration.PickRandomMutantByTier(4, 5); if (d != null) packs.Add(EncounterGeneration.CreateMutantFromDb(d, 0, 0)); }
                if (packs.Count > 0) Place("array_culvert", cul.Item1, cul.Item2, "Mutant", packs);   // the culvert ambush, loud or quiet
            }
            if (!Story.Has("lev_ditch") && Story.AnyNear(Ditch, 3)) { Story.Set("lev_ditch"); Story.Radio(Story.Has("lev_confessed") ? "Lev" : "Tolik", Story.Has("lev_confessed") ? "This is the road I walked out on. I know every ditch. I hid in most of them." : "The ditch at the second bend - nobody watches a ditch."); }
            if (!Story.Has("road_decided") && Story.AnyNear(Upper, 12))
            {
                Story.Set("road_decided");
                var roadMen = MacroState.Current.OfflineSquads.Where(q => q.QuestId == "story:array_road").SelectMany(q => q.Members).Where(m => m.IsAlive()).ToList();
                if (!roadMen.Any(m => m.IsAggroed)) { Story.Set("road_quiet"); GameLog.Event("Overheard: \"Tell your deacon the song goes out at full strength tonight. The whole valley will hear it.\" - \"And they will be still?\" - \"They will listen. That is what we need from them.\""); GameLog.Event("One of them. Giving the Obelisk orders."); Story.Journal("The Serpentine Road: a grey figure gave the Obelisk orders. The deacon went into the bunker."); }
                else
                {
                    var l = Lm(Upper); var hesk = Obelisk(3, "Professional"); hesk.Insert(0, new HumanEnemy("Deacon Hesk", 0, 0, "Obelisk", "Expert", null, null)); if (l != null) Place("array_hesk", l.X, l.Y, "Obelisk", hesk, true);
                    Banter.Say(hesk[0], "Be still, strangers. Be quiet. The song is almost finished.", 2);
                }
            }
            if (Story.Step(M) == 4 && Story.Has("road_decided") && (Story.Has("road_quiet") || Cleared("array_hesk")) && !Story.Has("array_road_done")) Story.Set("array_road_done");
        }

        // ---------------- the Hangar Door and the breach ----------------
        static List<(int x, int y)> DoorTiles()
        {
            var l = Lm(DoorLm); var r = new List<(int, int)>(); if (l == null) return r;
            for (int dy = -1; dy <= 1; dy++) for (int dx = 1; dx <= 4; dx++) { int x = l.X + dx, y = l.Y + dy; if (TerrainMap.GetTile(x, y).Type == TileType.Solid) r.Add((x, y)); }
            return r;
        }
        static void OpenDoor() { foreach (var (x, y) in DoorTiles()) TerrainMap.SetTileType(x, y, TileType.DoorOpen, "broken"); }

        static void Plant()
        {
            if (_breachAt > 0f) { GameLog.Event("The charges are already set."); return; }
            if (Story.Has("hangar_open")) return;
            if (Story.Step(M) == 4) Story.SetStep(M, 5);
            var (x, y) = At(DoorLm); float now = Time.time;
            _breach = Hazards.Add(HazardShape.Disc, "disc", "ember", now, BreachTele, 0.3f, BreachDamage, "breach"); _breach.R = BreachR; _breach.Ax = x + 1f; _breach.Ay = y; _breach.Once = true; _breach.Say = "The charges take you";
            _breachAt = _breach.TautAt; GameLog.Event("Charges set on the Hangar Door. Five seconds. Get clear.");
        }

        public static void TickRt(float dt)
        {
            if (Net.Mode == Net.Role.Client) return;
            float now = Time.time;
            if (_breachAt > 0f && now >= _breachAt) { _breachAt = -1f; Blow(); }
            if (_cmEnd > 0f && now >= _cmEnd) { _cmEnd = -1f; Story.Radio("Pavel", "Green... green... no. It's not taking it. The handshake is wrong - it was always wrong. I don't understand, I checked it - Rask checked it -"); GameLog.Event("The console rejects it. The array's pitch climbs. The gap! Burn it!"); Story.Set("cm_failed"); }
            if (Story.Step(M) == 6 && Story.Has("hangar_placed")) Grenade(now);
        }

        static void Blow()
        {
            Story.Set("hangar_open"); _netOpen = true; OpenDoor(); Story.SetStep(M, 6); Story.SetObjective(M, "Clear the Hangar", Hangar);
            Sfx.Play("door_break", TacticalGridView.GridToWorld(Lm(DoorLm)?.X ?? 0, Lm(DoorLm)?.Y ?? 0), 1f, 0f); Boss.HitStop(0.2f);
            Story.Journal("The Bunker Door: the hangar door is open. Crates stencilled GARRISON SUPPLY. Nobody here wears Garrison colours.");
            GameLog.Event("The door goes. Crates in the hangar, stencilled GARRISON SUPPLY. Nobody here wears Garrison colours.");
        }

        // ---------------- the Hangar: guards and the Grey Heavy ----------------
        static void PlaceHangar()
        {
            Story.Set("hangar_placed"); var l = Lm(Hangar); if (l == null) return;
            var gs = Obelisk(3, "Experienced");
            var heavy = WeaponDatabase.Categories.ContainsKey("heavy") ? WeaponDatabase.Categories["heavy"].Values.FirstOrDefault() : null;
            var (hw, ha) = EncounterGeneration.PickFactionLoadout("Obelisk", "Expert", 5, true); gs.Insert(0, new HumanEnemy("Grey Heavy", 0, 0, "Obelisk", "Expert", heavy ?? hw, ha) { Frags = 2 });
            if (Story.Has("road_quiet")) gs.Add(new HumanEnemy("Deacon Hesk", 0, 0, "Obelisk", "Expert", hw, ha));
            Place("array_hangar", l.X, l.Y, "Obelisk", gs, true);
            GameLog.Event("The hangar. A big grey figure unclips a silver cylinder. The air around it bends.");
        }

        /// <summary>The Heavy's gravity grenade: a pull disc (no damage; it drags players to the centre while it charges) and, inside it, the fold snapping shut (300).</summary>
        static void Grenade(float now)
        {
            if (now < _nextGrenade) return;
            var heavy = EncounterState.Enemies.OfType<HumanEnemy>().FirstOrDefault(e => e.IsAlive() && e.Name == "Grey Heavy"); if (heavy == null) return;
            Player t = null; int bd = 18; foreach (var q in Player.All) if (q.IsAlive() && !Body.Down(q)) { int d = CombatantUtil.Distance(heavy, q); if (d < bd) { bd = d; t = q; } }
            if (t == null) return; _nextGrenade = now + 11f;
            var (tx, ty) = Ballistics.Pos(t);
            var pull = Hazards.Add(HazardShape.Disc, "disc", "web", now, 1.4f, 0.5f, 0, heavy); pull.R = 3.5f; pull.Ax = tx; pull.Ay = ty;
            pull.Upd = (th, n) => { if (n >= th.SlackAt) return; foreach (var q in Player.All) { if (!q.IsAlive() || Rt.Untouchable(q)) continue; var (qx, qy) = Ballistics.Pos(q); float dx = th.Ax - qx, dy = th.Ay - qy, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); if (d < th.R && d > 0.4f) Rt.MoveBy(q, dx / d * 1.2f * Time.deltaTime, dy / d * 1.2f * Time.deltaTime); } };
            var fold = Hazards.Add(HazardShape.Disc, "disc", "web", now, 1.9f, 0.3f, 300, heavy); fold.R = 1.5f; fold.Ax = tx; fold.Ay = ty; fold.Once = true; fold.Say = "The air folds shut on you";
            GameLog.Event("The air folds. Everything loose slides toward a point in the middle of the room.");
        }

        static void Mercy() => Story.Talk("Crippled Obelisk", new[] { "...the song... where did the song go..." }, new[] { "End it.", "Leave him." }, i =>
        {
            if (i == 0) { Story.Set("obelisk_mercy"); Tier1Story.Give("obelisk_prayer_card", "Obelisk Prayer Card"); GameLog.Event("A card in his pocket: a prayer, and under it, in pencil, \"Teodor. Back by spring.\""); }
            else Story.Set("obelisk_left");
        });

        // ---------------- the console ----------------
        static void Console()
        {
            if (_cmEnd > 0f) { GameLog.Event("The countermeasure is still uploading."); return; }
            if (Story.Has("countermeasure_ready") && !Story.Has("cm_tried")) { Story.Set("cm_tried"); _cmEnd = Time.time + CmSeconds; Story.Radio("Pavel", "Plug it in. Hold it steady. Ten seconds. I'm watching the handshake."); GameLog.Event("You plug the countermeasure into the console."); return; }
            Story.Set("array_dead"); Story.SetStep(M, 9); Story.Journal("The Array: thermite through the gap. The array is dead.");
            Cine.Play(SilenceScene, Player.Current);
        }

        // ---------------- the quiet after ----------------
        static void QuietHost()
        {
            int n = 0; foreach (var m in EncounterState.Enemies.Where(m => m.IsAlive() && !(m is HumanEnemy) && m.Faction == "Mutant")) { RtAi.Hold(m, 60f); RtAi.Pin(m, 60f); m.IsAggroed = false; n++; }
            if (Story.Has("obelisk_left")) { var l = Lm(Bone); var h = Husk.Pack(4, 1); if (l != null && h.Count > 0) Place("array_teodor", l.X, l.Y, Husk.Faction, h); GameLog.Event("Among the slow, wrong figures on the Bone Circle: a man who keeps saying \"back by spring\"."); }
            GameLog.Event(n > 0 ? "Every mutant in view has stopped. They are not lost. They are listening for something that isn't us." : "Nothing stirs. The whole field is listening.");
            Story.Radio(Story.Has("pavel_faced_north") || Story.Has("pavel_awake") ? "Osei" : "Pavel", Story.Has("pavel_awake") ? "He got up. He's standing at the window. He's facing north." : "They're not facing you. They're all facing north. They're listening for something that isn't us.");
            if (Story.Has("pavel_awake")) Story.Set("pavel_faced_north");
            GameLog.Event("Where did the song go? Who will tell us to be still? - a deacon, somewhere, weeping.");
        }

        static bool HasGravity() => Story.Has("gravity_to_liberators") || Story.Has("gravity_to_osei") || Story.Has("gravity_destroyed");
        static void AskGravity()
        {
            if (Story.Step(M) != 9 || HasGravity()) return;
            Story.Talk("Miro and Osei", new[] { "Miro: Bring that gravity thing to us. Something like that holds a barrier forever.", "Osei: Bring it to me. If I can learn how they built it, I can learn how to undo what it does." },
                new[] { "It goes to the Liberators.", "It goes to Osei.", "Nobody gets one of these. (Destroy it)" }, i =>
                {
                    Story.Set(i == 0 ? "gravity_to_liberators" : i == 1 ? "gravity_to_osei" : "gravity_destroyed");
                    if (i == 0) foreach (var q in Player.All) q.AdjustReputation("Liberators", Player.RepPoint);
                    Finish();
                });
        }

        static void Finish()
        {
            Story.SetStep(M, 10); Story.Radio("Osei", "The array's logs are coming through. I'll be up all night with them. Go and sleep. You've earned one quiet night.");
            Story.Set("tier5_done"); Story.Finish(M); Tier1Story.Pay(FinalPay, "the Array"); Story.Journal("The Array is dead. Tier 6 is open.");
        }
    }
}
