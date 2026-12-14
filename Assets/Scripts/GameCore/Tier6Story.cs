// Story 10 (2026-12-14): Tier 6 - The Siege Ward (mission "ward", steps 1-7; designs in returns/agora_vai_dev_session/1c-1e, STORY_DIALOGUE.md). Starts when Tier 5 is done (tier5_done).
//  1 the fallback (Osei at the Sub-Station House: Rask gone, Hale's drawer) -> 2 through the City (gravity echo at the Clock Tower) -> 3 the Ward Bridge (T6BridgeScene, a Garrison patrol, Sergeant Oles surrenders)
//  -> 4 the Ward Gate (the Trenches; the Mortar Pit throws a 250 disc at whoever it sees) -> 5 the Marshal in the Admissions Hall (MarshalBoss.cs; execute or spare) -> 6 the Portal Room (T6PortalScene, then a
//  three-answer talk: A shoot the console / B shoot Rask / C push through) -> 7 the barricade (A, B: 8 s with "those" pounding the door, then the reveal; C: T6BetweenScene, then the reveal by radio) -> Done, tier6_done.
// Writer's picks taken (1c "Decisions"): all three portal answers; the Marshal can be spared; the insider is Rask (A) or Tamsin (B); Hale's drawer is a real choice; the Mind's husk speaks in the Morgue's Records Cage.
// Co-op: all state is the host's (Story flags); the units, hazards and the boss reach clients as they always do, the scenes through Cine (ids appended after Tier 5's), the talks through TalkBox. No wire byte of its own.
// ponytail (NOT built): the new zones `ward_sublevel` and `the_between` (the Portal Room is a room of the Armoury Compound, the Between is a white-fade scene in place, so no zone exit and nobody is moved), the Gallery Door key,
// the Ambulance Gate as a real gate (the landmark only marks where Oles waits), Oles's dog tag and the T6-5 bark, the Garrison pass as an item (a flag), Lev's box and `lev_steady`, Rask behind glass at the Sub-Station
// (rask_caught only a flag), the aim-shoot prompt (a talk with three answers), the Liberator forward team at the Clock Tower (a radio line), Tamsin and Varga's sprites (talk and radio), the unique marksman rifle,
// pt-BR lines, and every number is a guess.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Tier6Story
    {
        public const string M = "ward", Bridge = "Ward Bridge", Gate = "Ward Gate", AmbGate = "Ambulance Gate", Hall = MarshalBoss.Lair, Mortar = "Mortar Pit", Clock = "Clock Tower", GalleryDoor = "Gallery Door", PortalRoom = "Portal Room",
            Cage = "Records Cage", House = Tier3Story.House;
        public const int FinalPay = 3500, MortarDamage = 250, PoundDamage = 120; public const float BarricadeSeconds = 8f, PoundEvery = 3f, MortarEvery = 14f, MortarRange = 24f;
        public static string ZoneOverride;
        static string Map6 => MacroMapDatabase.MapOf("abandoned_city");
        static bool OnTier6 => (ZoneOverride ?? TerrainMap.ZoneId) == Map6;

        static float _barricadeEnd = -1f, _nextPound, _nextMortar;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { _barricadeEnd = -1f; _nextPound = _nextMortar = 0f; }

        static LandmarkInstance Lm(string name) => TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == name);
        static (float x, float y) At(string name) { var l = Lm(name); return l == null ? (0f, 0f) : (l.X + 0.5f, l.Y + 0.5f); }

        // ---------------- the four Cine scenes (appended to Cine.Known after Tier 5's, in this order) ----------------
        public static readonly Cine.Scene BridgeScene = new Cine.Scene { Id = "t6_bridge", Length = 5f };
        public static readonly Cine.Scene MarshalScene = new Cine.Scene { Id = "t6_marshal", Length = 6f, End = () => { if (Story.Step(M) == 5) SpawnMarshal(); } };
        public static readonly Cine.Scene PortalScene = new Cine.Scene { Id = "t6_portal", Length = 12f, End = AskPortal };
        public static readonly Cine.Scene BetweenScene = new Cine.Scene { Id = "t6_between", Length = 14f, End = () => { Story.Fade(Color.white, 0f, 1.2f); Finish(true); } };
        static Tier6Story()
        {
            BridgeScene.Add(0f, () => { var (x, y) = At(Bridge); Cine.Cam(x, y - 3f, 6f); }, () => GameLog.Event("A Garrison patrol is crossing from the hospital side. They have not seen you yet."));
            MarshalScene.Add(0f, () => { var (x, y) = At(Hall); Cine.Cam(x, y, 5f); }, () => GameLog.Event("Behind the reception desk barricade, a man in a clean greatcoat stands up. His rifle line settles round him."));
            PortalScene.Add(0f, () => { var (x, y) = At(PortalRoom); Cine.Cam(x, y, 6f); }, () => GameLog.Event("Through the glass: a ring of machines, robed figures, a shimmering rip in the air. Rask is among them."))
                .Add(5f, () => { }, () => Story.Radio("Emil Rask", "Stabilising. Thirty seconds. The first team goes through on my mark."));
            BetweenScene.Add(0f, () => { Story.Fade(Color.white, 1f, 1.5f); var (x, y) = At(PortalRoom); Cine.Cam(x, y, 4f); }, () => GameLog.Event("The wall is not a wall. It is tissue, laced with wiring, and it pulses on a slow beat."))
                .Add(5f, () => { }, () => Story.Radio("The Mind", "You came in through the door. Everyone else knocks."))
                .Add(8f, () => { }, () => { if (Story.Has("mind_heard_morgue")) Story.Radio("The Mind", "I said later. This is later."); })
                .Add(11f, () => Story.Fade(Color.white, 1f, 0.6f), () => GameLog.Event("The rip folds shut behind you like a lid."));
        }
        public static void Register(List<Cine.Scene> known) { known.Add(BridgeScene); known.Add(MarshalScene); known.Add(PortalScene); known.Add(BetweenScene); }

        // ---------------- the mission, every game minute (TurnLoop) ----------------
        public static void Tick()
        {
            if (Player.Current == null || Net.Mode == Net.Role.Client) return;
            int st = Story.Step(M);
            if (st == 0 && Story.Has("tier5_done")) { Begin(); return; }
            if (!OnTier6 || st == 0 || st >= Story.Done || Cine.Active) return;
            if (st == 2 && !Story.Has("ward_echo") && Story.AnyNear(Clock, 14)) { Story.Set("ward_echo"); Echo(); }
            if (st == 2 && Story.AnyNear(Bridge, 10)) StartBridge();
            if (st == 3) BridgeState();
            if (st == 4 && Story.AnyNear(Gate, 6)) { Story.SetStep(M, 5); Story.SetObjective(M, "Take the Admissions Hall", Hall); Escort(); Story.Journal("The Siege Ward: the Garrison hold the hospital's front yard. The Marshal is in the Admissions Hall."); }
            if (st == 5 && !Story.Has("marshal_scene") && Story.AnyNear(Hall, 8)) { Story.Set("marshal_scene"); Cine.Play(MarshalScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Hall, 8))); }
            if (st == 5 && Story.Has(MarshalBoss.Done)) { Story.SetStep(M, 6); Story.SetObjective(M, "Open the Gallery Door", GalleryDoor); Story.Journal("The Siege Ward: the Marshal is done. Behind his desk a stair goes down to a gallery with a very quiet door."); }
        }

        static void Begin()
        {
            Story.SetStep(M, 1); Story.SetObjective(M, "Go to Osei at the Sub-Station House", House);
            Story.Radio("Osei", "Come to the House. Rask's room is empty and his terminal was wiped this morning.");
            Story.Journal("The Fallback: Rask is gone with the array's decrypted logs. Osei wants everyone at the Sub-Station.");
        }

        // ---------------- E ----------------
        public static bool TryInteract(Player p)
        {
            int st = Story.Step(M);
            if (st == 0 || st >= Story.Done) return false;
            if (st >= 2 && !Story.Has("mind_heard_morgue") && Story.Near(p, Cage, 5)) { Story.Set("mind_heard_morgue"); TalkCage(); return true; }
            if (st == 1 && Story.Near(p, House, 6)) { TalkFallback(); return true; }
            if (st == 3 && Oles() is HumanEnemy o && Story.Has("oles_surrendered") && !Story.Has("oles_talked") && CombatantUtil.Distance(p, o) <= 3) { Story.Set("oles_talked"); TalkOles(o); return true; }
            if (st == 6 && OnTier6 && Story.Near(p, GalleryDoor, 3) && !Story.Has("portal_seen")) { Story.Set("portal_seen"); Cine.Play(PortalScene, p); return true; }
            if (st == 7 && OnTier6 && (Story.Has("portal_shut") || Story.Has("rask_dead")) && Story.Near(p, GalleryDoor, 3)) { Barricade(); return true; }
            return false;
        }

        // ---------------- 1 the fallback ----------------
        static void TalkFallback() => Story.Talk("Osei", new[] { "Rask is gone. His room's empty. His terminal was wiped this morning." + (Story.Has("rask_talked") ? " He sat with you. He poured you coffee. ...He poured all of us coffee." : ""),
                (Story.Has("hale_cleared") ? "Konrad was cleared. I'll say it before he does: his radio is a supply racket and a sister in the Hub. " : "") + "But there is that radio, in the drawer. Konrad - tell them." },
            new[] { "We believe you, Konrad.", "(Open the drawer anyway.)" }, FallbackChoice);
        public static void FallbackChoice(int i)
            {
                if (i == 0) { Story.Set("hale_trusted"); Story.Talk("Konrad Hale", new[] { "...Well. That's a first. I told everyone. Nobody listens to the supply man." }); }
                else { Story.Set("hale_searched"); Story.Talk("Konrad Hale", new[] { "(Letters. All to the same name. All ending \"still alive, don't worry\".) Satisfied? Good. Close it. Please." }); }
                Story.Talk("Lev Marchuk", new[] { "Rask took the decrypted array logs. Whatever they do next, they'll do it knowing what we know. They'll go where they feel safe: the hospital. The Garrison sit on it like dogs on a porch. They guard it for \"those\" and they've never once asked who pays them." });
                Story.SetStep(M, 2); Story.SetObjective(M, "Cross the Abandoned City to the Ward Bridge", Bridge); Story.Journal("The Fallback: Rask is at the Siege Ward Hospital, guarded by a Garrison who never ask who pays them.");
            }

        // ---------------- 2 the city ----------------
        static void Echo()
        {
            if (Story.Has("gravity_to_liberators")) Story.Radio("Liberator", "We've got your back from the clock tower. Courtesy of the gravity thing. Go.");
            else if (Story.Has("gravity_destroyed")) Story.Radio("Liberator", "We're watching from the clock tower. Just watching. Principles, hm?");
        }

        // ---------------- 3 the bridge ----------------
        static HumanEnemy Oles() => EncounterState.Enemies.OfType<HumanEnemy>().FirstOrDefault(e => e.IsAlive() && e.Name == "Sergeant Oles");
        static bool Cleared(string tag) { var qs = MacroState.Current.OfflineSquads.Where(q => q.QuestId == "story:" + tag).ToList(); return qs.Count > 0 && !qs.SelectMany(q => q.Members).Any(m => m.IsAlive()); }

        static void StartBridge()
        {
            if (Story.Has("bridge_placed")) return; Story.Set("bridge_placed"); Story.SetStep(M, 3); Story.SetObjective(M, "Stop the patrol on the Ward Bridge", Bridge);
            var l = Lm(Bridge); if (l == null) return; var list = new List<Mutant>();
            for (int i = 0; i < 5; i++) { var (w, a) = EncounterGeneration.PickFactionLoadout("Garrison", "Experienced", 6, i == 0); list.Add(new HumanEnemy(i == 0 ? "Garrison Officer" : i == 1 ? "Sergeant Oles" : "Garrison Soldier", 0, 0, "Garrison", i == 0 ? "Professional" : "Experienced", w, a)); }
            var sq = SquadManager.PlaceQuestSquad(TerrainMap.RegionAt(l.X, l.Y) ?? "hospital", "Garrison", list, "story:ward_bridge"); int k = 0;
            foreach (var m in list) { var (fx, fy) = TerrainMap.FindNearestEnterable(l.X + k % 3 * 2 - 2, l.Y - 3 - k / 3 * 2, 8); m.X = fx; m.Y = fy; m.IsAggroed = true; k++; }
            Cine.Play(BridgeScene, Player.All.FirstOrDefault(p => p.IsAlive() && Story.Near(p, Bridge, 10)));
        }

        static void BridgeState()
        {
            if (!Story.Has("bridge_placed")) { StartBridge(); return; }
            var o = Oles(); var others = MacroState.Current.OfflineSquads.Where(q => q.QuestId == "story:ward_bridge").SelectMany(q => q.Members).Where(m => m.IsAlive() && m != o).Any();
            if (o != null && !others && !Story.Has("oles_surrendered")) { Story.Set("oles_surrendered"); o.IsAggroed = false; RtAi.Hold(o, 900f); Banter.Say(o, "Don't - don't shoot! I'll talk!", 3); GameLog.Event("The last soldier throws his rifle down and his hands up."); }
            if (o == null && Cleared("ward_bridge")) { Story.SetStep(M, 4); Story.SetObjective(M, "Reach the Ward Gate", Gate); Story.Journal("The Ward Bridge: the patrol is down. A note on the sergeant's body: twenty inside, the eggheads in the basement, \"a door to somewhere that isn't here\"."); }
        }

        static void TalkOles(HumanEnemy o) => Story.Talk("Sergeant Oles", new[] { "There's twenty in there, maybe more. And the eggheads. The grey eggheads. They don't eat with us. They don't talk to us. They build things in the basement. The sergeant calls it a door.",
                "A door to somewhere that isn't here." + (Story.Has("pavel_taken") ? " And they've got a new one down there - thin, keeps saying sorry." : "") },
            new[] { "Go. Don't come back.", "(Shoot him.)", "You're coming with us." }, i => OlesChoice(o, i), o);
        public static void OlesChoice(HumanEnemy o, int i)
            {
                if (i == 0) { Story.Set("prisoner_freed"); var l = Lm(AmbGate); if (l != null) { var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y, 6); o.X = x; o.Y = y; } RtAi.Hold(o, 99999f); Story.Talk("Sergeant Oles", new[] { "There's a side gate by the ambulances. I'll leave it open. That's all I've got. That's all I am." }); }
                else if (i == 1) { Story.Set("prisoner_shot"); o.Hp = 0; GameLog.Event("The sergeant goes down. On his collar, a dog tag: OLES."); }
                else { Story.Set("prisoner_escort"); var l = Lm(Gate); if (l != null) { var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y, 6); o.X = x; o.Y = y; } RtAi.Hold(o, 99999f); }
                Story.SetStep(M, 4); Story.SetObjective(M, "Reach the Ward Gate", Gate); Story.Journal("The Ward Bridge: the sergeant told you what is inside the hospital.");
            }

        /// <summary>The escorted prisoner runs at the first shot of the yard: freed only if he is still alive when you reach the gate.</summary>
        static void Escort() { if (!Story.Has("prisoner_escort")) return; var o = Oles(); if (o == null) return; Story.Set("prisoner_freed"); EncounterState.Enemies.Remove(o); GameLog.Event("The sergeant bolts for the ambulances the moment the first shot cracks."); }

        // ---------------- 4 the Mortar Pit, 6 the Records Cage's husk ----------------
        static void TalkCage() => Story.Talk("Husk on a gurney", new[] { "(Shipping lists: patients, \"transferred north\", every one stamped by the same office.)", "You walk so loud. We hear all of you. ...Come closer. Not yet. Later." });

        // ---------------- 5 the Marshal ----------------
        static void SpawnMarshal()
        {
            var l = Lm(Hall); if (l == null) return; var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); MarshalBoss.Spawn(x, y);
        }

        // ---------------- 6 the portal ----------------
        static void AskPortal() => Story.Talk("Emil Rask", new[] { "(Through the glass.) Stabilising. Thirty seconds. The first team goes through on my mark." },
            new[] { "[A] Wait for the first one, then shoot the console.", "[B] Shoot Rask now.", "[C] Push through!" }, Portal);
        public static void Portal(int i)
            {
                bool pt = Story.Has("pavel_taken");
                if (i == 0) { Story.Set("portal_shut"); Story.Set("rask_caught"); if (pt) Story.Set("pavel_rescued"); GameLog.Event("The first robe steps in and the console bursts. The rip swallows half the room and slams shut. The survivors run for the only door: yours."); Story.Radio("You", "Barricade it! Everything you can push!"); }
                else if (i == 1) { Story.Set("rask_dead"); if (pt) Story.Set("pavel_rescued"); GameLog.Event("Rask drops. Someone keys the portal early. The rip flares and too many get through. A young tech is left behind."); }
                else { Story.Set("portal_crossed"); if (pt) Story.Set("pavel_through"); Story.Radio("You", "Go, go - through it, before it settles!"); }
                Story.SetStep(M, 7);
                if (i == 2) { Story.SetObjective(M, "Cross", PortalRoom); Cine.Play(BetweenScene, Player.Current); }
                else Story.SetObjective(M, "Barricade the Gallery Door", GalleryDoor);
            }

        // ---------------- 7 the barricade (A, B) ----------------
        static void Barricade()
        {
            if (_barricadeEnd > 0f) { GameLog.Event("The barricade is going up. Hold the door."); return; }
            _barricadeEnd = Time.time + BarricadeSeconds; _nextPound = Time.time + 1f; GameLog.Event("You drag everything that moves against the door. Something heavy hits the far side.");
        }

        public static void TickRt(float dt)
        {
            if (Net.Mode == Net.Role.Client) return;
            float now = Time.time; int st = Story.Step(M);
            if (_barricadeEnd > 0f && st == 7)
            {
                if (now >= _nextPound) { _nextPound = now + PoundEvery; Pound(now); }
                if (now >= _barricadeEnd) { _barricadeEnd = -1f; Reveal(); }
            }
            if (st == 4 && OnTier6 && now >= _nextMortar) Mortars(now);
        }

        static void Pound(float now)
        {
            var (x, y) = At(GalleryDoor); var z = Hazards.Add(HazardShape.Line, "line", "ember", now, 0.9f, 0.2f, PoundDamage, "pound"); z.Ax = x; z.Ay = y - 1.5f; z.Bx = x; z.By = y + 1.5f; z.Width = 1.2f; z.Once = true; z.Say = "The door bursts at you";
        }

        static void Mortars(float now)
        {
            var l = Lm(Mortar); if (l == null) return; Player t = null; float bd = MortarRange;
            foreach (var q in Player.All) if (q.IsAlive() && !Body.Down(q)) { float d = Mathf.Max(Mathf.Abs(q.X - l.X), Mathf.Abs(q.Y - l.Y)); if (d < bd) { bd = d; t = q; } }
            if (t == null) return; _nextMortar = now + MortarEvery; var (tx, ty) = Ballistics.Pos(t);
            var z = Hazards.Add(HazardShape.Disc, "disc", "ember", now, 1.6f, 0.3f, MortarDamage, "mortar"); z.R = 2.5f; z.Ax = tx; z.Ay = ty; z.Once = true; z.Say = "A mortar shell takes you";
            GameLog.Event("A mortar coughs behind the trenches.");
        }

        static void Reveal()
        {
            bool rask = Story.Has("rask_caught");
            Story.Talk(rask ? "Emil Rask" : "Tamsin", rask
                ? new[] { "(Through the door.) You don't understand. You never did. The Zone kills everyone. We were going to make it stop.", "You think we built a weapon? We built a leash. Something down there woke up, and we were the only ones who noticed." }
                : new[] { "(Through the door, shaking.) It's not a weapon. It was never a weapon. He said it's a leash. He said someone has to hold it, or it holds us." },
                rask && Story.Has("lev_confessed") ? new[] { "(Lev, quietly:) Let him go.", "No. He answers for it." } : null, i =>
                {
                    if (rask && Story.Has("lev_confessed")) { Story.Set("lev_faced"); if (i == 0) Story.Set("rask_let_go"); }
                    if (Story.Has(MarshalBoss.Spared)) Story.Radio("Varga", "A leash. And I was the post they tied it to.");
                    Finish(false);
                });
        }

        static void Finish(bool crossed)
        {
            if (Story.Step(M) != 7) return;
            Story.Set("tier6_reveal");
            if (crossed) Story.Radio("Osei", "Rask's terminal. Fragments. \"Not a weapon. A leash. The crates go north by spring.\"");
            Story.Radio("Lev", "The Reactor's under that hospital. There's a way down nobody watches. I know because I came up it.");
            if (Story.Has(MarshalBoss.Spared)) { Story.Set("garrison_pass"); GameLog.Event("Varga's pass: the city checkpoints will let you through."); }
            Story.Journal("The Siege Ward: \"those\" were never building a weapon. They were building a leash for something that woke up under the Reactor. The transmitters are crated and ready to ship.");
            Story.Set("tier6_done"); Story.Finish(M); Tier1Story.Pay(FinalPay, "the Siege Ward");
        }
    }
}
