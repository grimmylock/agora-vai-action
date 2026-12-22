// Story 11 (2026-12-14): Tier 7 - The Descent (mission "descent", steps 1-7; designs in returns/agora_vai_dev_session/1d_story_T7.md, 1e_story_flags_T5_T7.md, STORY_DIALOGUE.md). Starts when Tier 6 is done (tier6_done).
//  1 the guide (Yarka at the Service Door; Hale's crate: gas hoods with hale_trusted) -> 2 the freight lift (every living player in the cage; T7LiftScene; Lev or Osei on the radio; the party drops to the Reactor Core)
//  -> 3 the Cooling Tunnels (gas vents; the wire across the Airlock: E cuts it = wire_cut, walking into it = wire_tripped, an alarm squad and the Gas Bend's extra vents) -> 4 the race (two Obelisk squads and 1-3 robed squads walk to The Last Gate;
//  first there = race_won / race_lost) -> 5 The Last Gate (T7GateScene, the Calm Voice talk: LISTEN = nobody fires for 11 s, calm_voice_listened; FIGHT = CalmVoiceBoss, calm_voice_done) -> 6 the Containment Hall crates (T7CratesScene, crates_seen)
//  -> 7 THE BOTTOM: A STAND-IN. The Mind and the three endings are undecided by Yan: E at the Coolant Sump says what is coming, sets `tier7_ending_pending` and shows "to be continued". The mission stays at step 7 (never Done, no tier7_done).
// Writer's picks taken (1d "Decisions"): reuse the Reactor Core landmarks, the Calm Voice can be listened to, the race is a real squad race, the wire is a choice with a result, gas is a kit hazard that skips toxic-proof armour or a hood.
// Co-op: all state is the host's (Story flags); units, hazards and the boss reach clients as they always do, the scenes through Cine (ids appended after Tier 6's), talks through TalkBox. The lift needs every living player in the cage,
// "listen" needs every living player to hold fire (Rt.State.FiredAt). No wire byte of its own.
// ponytail (NOT built): the zone `reactor_bottom`, the Mind and its arena (stand-in at step 7), Yarka and the Garrison soldier as units (talks), the wire as a prop and the 3 s hold (E cuts at once), Hale's note and extra medicine,
// Lev riding in the cage and answering the Calm Voice (radio lines only), the Control Room 1:30 hold, the Calm Voice's blade and the Leash Rack, the race squads joining the gate fight (the talk waits until the yard is clear),
// the lift going up again, pt-BR lines, every number is a guess. The legacy StorySystem "Last Gate" (sponsor) is untouched and independent.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Tier7Story
    {
        public const string M = "descent", Door = "Service Door", LiftTop = "Freight Lift Top", LiftBottom = "Freight Lift Bottom", Airlock = "Airlock", GasBend = "Gas Bend", Tunnels = "Cooling Tunnels",
            Control = "Control Room", Gate = "The Last Gate", Hall = "Containment Hall", Bottom = "Coolant Sump", Gallery = "Fuel Rod Gallery", Zone = "reactor_core", Hood = "story_gas_hood", Pending = "tier7_ending_pending";
        public const int GasDamage = 40; public const float GasEvery = 9f, GasRange = 18f, ListenSeconds = 11f, TripRange = 2.5f, CageRange = 8f;
        public static string ZoneOverride;
        static string Map6 => MacroMapDatabase.MapOf("abandoned_city");
        static bool OnTier6 => (ZoneOverride ?? TerrainMap.ZoneId) == Map6;
        public static bool OnReactor => (ZoneOverride ?? TerrainMap.ZoneId) == Zone;

        static float _next, _listenFrom, _listenUntil; static bool _listening; static readonly float[] _ventAt = new float[8];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { _next = 0f; _listening = false; _listenFrom = _listenUntil = 0f; System.Array.Clear(_ventAt, 0, _ventAt.Length); }

        static LandmarkInstance Lm(string name) => TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == name);
        static (float x, float y) At(string name) { var l = Lm(name); return l == null ? (0f, 0f) : (l.X + 0.5f, l.Y + 0.5f); }

        // ---------------- the four Cine scenes (appended to Cine.Known after Tier 6's, in this order) ----------------
        public static readonly Cine.Scene LiftScene = new Cine.Scene { Id = "t7_lift", Length = 12f, End = Drop };
        public static readonly Cine.Scene GateScene = new Cine.Scene { Id = "t7_gate", Length = 8f, End = AskGate };
        public static readonly Cine.Scene CalmScene = new Cine.Scene { Id = "t7_calm", Length = 6f, End = CalmEnd };
        public static readonly Cine.Scene CratesScene = new Cine.Scene { Id = "t7_crates", Length = 10f, End = CratesEnd };
        static Tier7Story()
        {
            LiftScene.Add(0f, () => { var (x, y) = At(LiftTop); Cine.Cam(x, y, 5f); }, () => GameLog.Event("The cage drops. Green fog climbs the bars. The lights flicker and water drips through the roof."))
                .Add(5f, () => Story.Fade(Color.black, 0.8f, 3f), LiftRadio)
                .Add(10f, () => { }, () => GameLog.Event("The shaft ends. Nobody speaks. This lift will not go back up."));
            GateScene.Add(0f, () => { var (x, y) = At(Gate); Cine.Cam(x - 3f, y, 5f); }, () => GameLog.Event("A robed figure sits on the gate's step, a long blade across his knees. He has been waiting."));
            CalmScene.Add(0f, () => { var (x, y) = At(Gate); Cine.Cam(x - 3f, y, 5f); }, () => GameLog.Event("He rises, sheathes the blade and steps aside. The gate grinds open."));
            CratesScene.Add(0f, () => { var (x, y) = At(Hall); Cine.Cam(x - 8f, y, 6f); }, () => GameLog.Event("Rows of crated transmitters, stencilled for shipping. A loading crane. Lamps blink in a slow rhythm."))
                .Add(5f, () => { var (x, y) = At(Hall); Cine.Cam(x + 8f, y, 6f, 1.5f); }, () => GameLog.Event("Stencils: SCAVENGER'S HUB. NORTH CORRIDOR. EXPORT."));
        }
        public static void Register(List<Cine.Scene> known) { known.Add(LiftScene); known.Add(GateScene); known.Add(CalmScene); known.Add(CratesScene); }

        // ---------------- the mission, every game minute (TurnLoop) ----------------
        public static void Tick()
        {
            if (Player.Current == null || Net.Mode == Net.Role.Client) return;
            int st = Story.Step(M);
            if (st == 0 && Story.Has("tier6_done")) { Begin(); return; }
            if (st == 1 && OnTier6 && !Story.Has("yard_placed") && Story.AnyNear(Door, 40)) PlaceYard();
        }

        static void Begin()
        {
            Story.SetStep(M, 1); Story.SetObjective(M, "Find the guide at the Service Door", Door);
            Story.Radio("Lev", "The Reactor's under that hospital. Look for a steel door in the north wall. Somebody will be waiting.");
            Story.Journal("The Descent: Rask's logs and the portal agree. Under the Siege Ward is the Reactor, and something at the bottom of it.");
        }

        static void PlaceYard()
        {
            Story.Set("yard_placed"); if (Story.Has(MarshalBoss.Spared)) { GameLog.Event("The Garrison at the yard see you coming. One of them waves you through."); return; }
            Place("Garrison", "t7_yard", "Experienced", 4, Door, 0, 6, true);
        }

        // ---------------- E ----------------
        public static bool TryInteract(Player p)
        {
            int st = Story.Step(M);
            if (st == 0 || st >= Story.Done) return false;
            if (st == 1 && OnTier6 && Story.Near(p, Door, 4)) { TalkGuide(); return true; }
            if (st == 2 && OnTier6 && Story.Near(p, LiftTop, 5)) { Lever(p); return true; }
            if (st == 3 && OnReactor && !Story.Has("wire_cut") && !Story.Has("wire_tripped") && Story.Near(p, Airlock, 4)) { CutWire(); return true; }
            if (st == 7 && OnReactor && Story.Near(p, Bottom, 6)) { Stub(p); return true; }
            return false;
        }

        // ---------------- 1 the guide ----------------
        static void TalkGuide()
        {
            if (Story.Has(MarshalBoss.Spared)) Story.Talk("Garrison soldier", new[] { "Marshal says you're expected. ...He says good luck. He's never said that to anyone." });
            Story.Talk("Yarka", new[] { "There's a way under the city. Old service tunnels, flooded, full of gas. Nobody uses them because nobody comes back.", "That's why they're not watched. I'll take you to the lift. Not one step further." }, null, _ => Crate());
        }
        static void Crate()
        {
            if (Story.Step(M) != 1) return;
            if (Story.Has("hale_trusted"))
            {
                foreach (var q in Player.All) q.AddItem(new InventoryItem { Id = Hood, Name = "Gas Hood", Type = "key", Qty = 1, WeightKg = 0.4f, Price = 0 });
                GameLog.Event("Hale's crate at the door: gas hoods, one each. A note: \"Come back. I'll have coffee. Better than Emil's.\"");
            }
            else GameLog.Event("Hale's crate at the door: bandages, a flask, nothing else.");
            Story.SetStep(M, 2); Story.SetObjective(M, "Ride the freight lift down", LiftTop); Story.Journal("The Descent: a freight lift under the hospital goes down to the Reactor. It only goes down.");
        }

        // ---------------- 2 the lift ----------------
        static void Lever(Player p)
        {
            if (Cine.Active) return;
            if (Player.All.Any(q => q.IsAlive() && !Story.Near(q, LiftTop, (int)CageRange))) { GameLog.Event("The cage takes everyone or no one. Get them all inside."); return; }
            Story.Set("lift_dropped"); Cine.Play(LiftScene, p);
        }
        static void LiftRadio()
        {
            if (Story.Has("lev_confessed")) { Story.Radio("Lev", "This is where I walked out. Nine years ago. Up this shaft. I swore I'd never come back down. ...Funny what you'll swear when you're scared."); if (Story.Has("lev_ditch")) Story.Radio("Lev", "You took my ditch on the array road, didn't you. Nine years, and it was still there. Some things wait."); }
            else Story.Radio("Osei", "Lev said he came up a shaft like this once. He never said which. I think he meant this one.");
        }
        static void Drop()
        {
            if (Story.Step(M) != 2) return;
            MacroState.Current.CurrentZoneId = Zone; ZoneTravel.EnterZone(Zone, "hospital");
            var l = Lm(LiftBottom); int k = 0;
            if (l != null) foreach (var pl in Player.All) { var (x, y) = TerrainMap.FindNearestEnterable(l.X + k % 3 - 1, l.Y + 1 + k / 3, 6); pl.X = x; pl.Y = y; Rt.SetOffset(pl, 0f, 0f); k++; }
            Story.Fade(Color.black, 0f, 1.5f); Story.CineEnd();
            Story.SetStep(M, 3); Story.SetObjective(M, "Cross the Cooling Tunnels", Airlock);
            GameLog.Event("A wire across the airlock, at ankle height. Somebody wanted visitors. (E cuts it. Walking into it does not end well.)");
            Story.Journal("The Descent: the lift is gone. The Cooling Tunnels are fog and gas, and the airlock is wired.");
        }

        // ---------------- 3 the tunnels ----------------
        static void CutWire()
        {
            Story.Set("wire_cut"); GameLog.Event("You hold your breath and cut the wire. The airlock stays open: the short way."); Story.Radio("You", "Hoods on. Don't breathe the green."); BeginRace();
        }
        static void TripWire()
        {
            Story.Set("wire_tripped"); GameLog.Event("A bell rings somewhere ahead. The airlock slams shut. The only way left smells of rotten eggs.");
            Place("Obelisk", "t7_alarm", "Experienced", 3, Airlock, 6, -3, true); BeginRace();
        }
        public static bool Gasproof(Player p) => p.EquippedArmor != null && (p.EquippedArmor.ImmuneToToxic || p.EquippedArmor.Note == "Gas Hood") || p.Inventory.Items.Any(i => i != null && i.Id == Hood && i.Qty > 0);
        // vents round the Cooling Tunnels and the Airlock, then (after a tripped wire) round the Gas Bend: landmark and offset in tiles
        static readonly (string lm, float dx, float dy)[] Vents = { (Tunnels, -6, 3), (Tunnels, 7, 2), (Airlock, -8, 2), (Airlock, -3, -5) }, BendVents = { (GasBend, -4, 0), (GasBend, 4, -3), (GasBend, 0, 5), (Airlock, 6, 6) };

        /// <summary>A telegraphed acid disc (1.5 s warning, 4 s of gas) that hurts anyone without a hood or toxic-proof armour, again every 0.6 s while they stand in it.</summary>
        static void Gas(float now)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1 && !Story.Has("wire_tripped")) continue; var vs = pass == 0 ? Vents : BendVents;
                for (int i = 0; i < vs.Length; i++)
                {
                    var o = Lm(vs[i].lm); if (o == null) continue; int k = pass * 4 + i; float vx = o.X + vs[i].dx, vy = o.Y + vs[i].dy;
                    if (now < _ventAt[k] || !Player.All.Any(q => q.IsAlive() && Mathf.Max(Mathf.Abs(q.X - vx), Mathf.Abs(q.Y - vy)) < GasRange)) continue;
                    _ventAt[k] = now + GasEvery; var z = Hazards.Add(HazardShape.Disc, "gas", "acid", now, 1.5f, 4f, GasDamage); z.R = 2.5f; z.Ax = vx; z.Ay = vy; z.Say = "The gas burns your lungs";
                    z.Hit = (h, q) => { if (!Gasproof(q)) BrainBoss.Hurt(q, h.Damage, h.Say); };
                }
            }
        }

        /// <summary>A quest squad of `n` standing round a landmark (+dx,+dy tiles); "Those" are the unkillable robes.</summary>
        static void Place(string faction, string tag, string rank, int n, string lm, int dx, int dy, bool aggro)
        {
            var l = Lm(lm); if (l == null) return; var list = new List<Mutant>();
            for (int i = 0; i < n; i++)
            {
                if (faction == GreyRobes.Faction) { list.Add(new HumanEnemy("Robed One", 0, 0, faction, rank, null, GreyRobes.RobeSuit) { Unkillable = true }); continue; }
                var (w, a) = EncounterGeneration.PickFactionLoadout(faction, rank, 7, i == 0); list.Add(new HumanEnemy(i == 0 ? "Obelisk Deacon" : faction == "Garrison" ? "Garrison Soldier" : "Fanatic", 0, 0, faction, rank, w, a));
            }
            SquadManager.PlaceQuestSquad(TerrainMap.RegionAt(l.X, l.Y) ?? Zone, faction, list, "story:" + tag); int k = 0;
            foreach (var m in list) { var (x, y) = TerrainMap.FindNearestEnterable(l.X + dx + k % 3 * 2 - 2, l.Y + dy + k / 3 * 2, 8); m.X = x; m.Y = y; m.IsAggroed = aggro && faction != GreyRobes.Faction; k++; }
        }

        // ---------------- 4 the race ----------------
        static void BeginRace()
        {
            if (Story.Step(M) != 3) return;
            Story.SetStep(M, 4); Story.SetObjective(M, "Reach The Last Gate before they do", Gate);
            Place("Obelisk", "t7_race_a", "Veteran", 3, Gallery, -4, 2, false); Place("Obelisk", "t7_race_b", "Veteran", 3, Gallery, 4, 2, false);
            int robes = Story.Has("portal_crossed") ? 3 : Story.Has("rask_dead") ? 2 : 1;
            for (int i = 0; i < robes; i++) Place(GreyRobes.Faction, "t7_race_r" + i, "Legend", 3, Gallery, -6 + i * 6, 5, false);
            Story.Radio("Osei", "Movement on the plant's north side. Obelisk, and a lot of grey. They're heading for the gate. So are you.");
            GameLog.Event("The song is still singing below. Somebody else is hurrying toward it.");
        }
        static IEnumerable<Mutant> Racers() => MacroState.Current.OfflineSquads.Where(q => q.QuestId != null && q.QuestId.StartsWith("story:t7_race")).SelectMany(q => q.Members).Where(m => m.IsAlive());
        static bool HostileNear(string lm, int r) { var l = Lm(lm); return l != null && Racers().Any(m => m.Faction != GreyRobes.Faction && CombatantUtil.Distance(m, l.X, l.Y) <= r); }

        static void Race()
        {
            var g = Lm(Gate); if (g == null) return;
            foreach (var m in Racers()) if (!m.IsAggroed) RtAi.GoTo(m, (g.X, g.Y + 1));
            if (Story.AnyNear(Gate, 10)) Story.Set("race_won");
            else if (Racers().Any(m => CombatantUtil.Distance(m, g.X, g.Y) <= 10)) { Story.Set("race_lost"); GameLog.Event("Fanatics at the gate. They got here first, and they're not leaving."); }
            else return;
            Story.SetStep(M, 5); Story.SetObjective(M, "Meet the one at The Last Gate", Gate);
        }

        // ---------------- 5 the gate ----------------
        static void GateStep(float now)
        {
            if (_listening) { Listen(now); return; }
            if (Story.Has("calm_voice_listened") || Story.Has(CalmVoiceBoss.Done)) { ToCrates(); return; }
            if (CalmVoiceBoss.Current != null || Story.Has("gate_scene") || Cine.Active || !Story.AnyNear(Gate, 9) || HostileNear(Gate, 16)) return;
            Story.Set("gate_scene"); Cine.Play(GateScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Gate, 9)));
        }
        static void AskGate() => Story.Talk("The Calm Voice", new[] { "Sit with me. One beat. Then do what you came to do.",
                "You think we were your enemy. We were only the first to hear it. Someone had to hold the leash, or it would hold us.",
                "Marchuk walked out. Rask lost his nerve. You came down. That is more than anyone else ever did.", "Listen. Do you hear it? That is not a weapon breathing." },
            new[] { "(Lower your weapon and wait.)", "(Fight.)" }, i => { if (i == 0) StartListen(); else Fight(); });
        static void StartListen()
        {
            _listening = true; _listenFrom = Time.time + 0.5f; _listenUntil = Time.time + ListenSeconds;
            GameLog.Event("Lower your weapons. All of you. Hold fire for one full beat.");
        }
        static void Listen(float now)
        {
            if (Player.All.Any(p => p.IsAlive() && Rt.Of(p).FiredAt >= _listenFrom)) { _listening = false; Fight(); return; }
            if (now < _listenUntil) return;
            _listening = false; Story.Set("calm_voice_listened"); Story.Talk("The Calm Voice", new[] { "...Thank you. Go on, then. The gate is open. The rack on the right is ours. It can be yours." }, null, _ => Cine.Play(CalmScene, Player.Current));
        }
        static void Fight()
        {
            var l = Lm(CalmArena.Centre) ?? Lm(Gate); if (l == null) return; var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); CalmVoiceBoss.Spawn(x, y);
            Story.Talk("The Calm Voice", new[] { "You chose. So did I." });
        }
        static void CalmEnd() { if (Story.Step(M) == 5) ToCrates(); }

        // ---------------- 6 the crates ----------------
        static void ToCrates()
        {
            if (Story.Step(M) != 5) return;
            Story.SetStep(M, 6); Story.SetObjective(M, "Look inside the Containment Hall", Hall); Story.Journal("The Last Gate: the gate is open. Beyond it, the Containment Hall.");
        }
        static void CratesStep()
        {
            if (!Story.Has("crates_scene") && !Cine.Active && Story.AnyNear(Hall, 10)) { Story.Set("crates_scene"); Cine.Play(CratesScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Hall, 10))); }
        }
        static void CratesEnd()
        {
            if (Story.Step(M) != 6) return;
            Story.Set("crates_seen"); GameLog.Event("Inside each crate, a transmitter. Ready to ship. Ready to switch a city off like a lamp.");
            if (Story.Has("obelisk_mercy")) GameLog.Event("A prayer card pinned to a crate. The same prayer as Teodor's.");
            Story.Journal("The Descent: the transmitters are crated for the world outside the Zone. The leash was never for the Zone alone.");
            Story.SetStep(M, 7); Story.SetObjective(M, "Go down to the bottom (STAND-IN)", Bottom);
        }

        // ---------------- 7 THE BOTTOM: STAND-IN ----------------
        static void Stub(Player p)
        {
            if (Story.Has("core_recovered") || Story.Has("gravity_to_osei")) Story.Radio("Osei", "The countermeasure is live. If you're going to do it, do it now.");
            else Story.Radio("Osei", "No countermeasure. But their own transmitters can carry a cut. I'll talk you through it.");
            if (Story.Has("pavel_awake")) Story.Radio("Pavel", "It's the beat. It's so loud here. Don't be afraid of it. I'm not. I'm not.");
            if (Story.Has("calm_voice_listened")) Story.Radio("The Calm Voice", "If you want it, it is yours. I only ever held it for someone.");
            if (Story.Has(Pending)) { GameLog.Event("[TO BE CONTINUED] The Mind and the ending are not built yet."); return; }
            Story.Set(Pending); Story.Journal("The Bottom: the Mind is down here. TO BE CONTINUED.");
            Story.Talk("TO BE CONTINUED", new[] { "(Stand-in.) Under the sump the beat is the only sound. The Mind, the Stillness and the three holds are not built yet: Yan has not decided how it ends.", "To be continued." });
        }

        public static void TickRt(float dt)
        {
            if (Net.Mode == Net.Role.Client) return;
            float now = Time.time; int st = Story.Step(M);
            if (st < 3 || st >= Story.Done || !OnReactor || now < _next) return;
            _next = now + 0.5f;
            if (st <= 4) Gas(now);
            if (st == 3)
            {
                var a = Lm(Airlock); if (a == null || Story.Has("wire_cut") || Story.Has("wire_tripped")) return;
                if (Player.All.Any(q => q.IsAlive() && Mathf.Max(Mathf.Abs(q.X - a.X), Mathf.Abs(q.Y - a.Y)) <= TripRange)) TripWire();
            }
            else if (st == 4) Race();
            else if (st == 5) GateStep(now);
            else if (st == 6) CratesStep();
        }
    }
}
