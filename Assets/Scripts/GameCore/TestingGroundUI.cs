// The Testing Ground's panel (TestingGround.cs): the armory pages (weapons, armor, supplies: take or equip, free) and the
// spawner pages (humans by faction, rank and count; mutants by kind), with ammo, heal and clear on every page. Built at
// runtime under the Canvas like CorpseLootUI. ponytail: pages of rows instead of a ScrollRect, like the shop.
using System.Collections.Generic;
using System.Linq;
using GameData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore
{
    public class TestingGroundUI : MonoBehaviour
    {
        const int Rows = 14;
        static readonly string[] Tabs = { "Weapons", "Armor", "Supplies", "Humans", "Mutants" };
        static readonly int[] Counts = { 1, 3, 5, 8 };

        static TestingGroundUI _instance;
        GameObject _panel;
        Transform _body;
        int _tab, _page, _faction, _rank, _count = 1;
        bool _aware = true, _near;

        void Awake() => _instance = this;

        public static void Open(bool spawner) { if (_instance == null) return; _instance._tab = spawner ? 3 : 0; _instance._page = 0; _instance.Show(); }

        void Show()
        {
            if (_panel == null)
            {
                var canvas = FindAnyObjectByType<Canvas>();
                if (canvas == null) return;
                _panel = UIBuildUtil.CreatePanel(canvas.transform, "TestingGroundPanel", new Vector2(0.18f, 0.08f), new Vector2(0.82f, 0.92f), new Color(0.06f, 0.065f, 0.07f, 0.96f));
                _body = UIBuildUtil.CreatePanel(_panel.transform, "Body", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0)).transform;
            }
            GameState.Current.ModalOpen = true;
            _panel.SetActive(true);
            Rebuild();
        }

        void Close() { GameState.Current.ModalOpen = false; if (_panel != null) _panel.SetActive(false); }

        static string[] Factions => FactionDatabase.Factions.Keys.Where(f => f != "Mutant").ToArray();

        /// <summary>Everything on one page as (label, buttons): rebuilt from scratch on every click.</summary>
        List<(string label, (string text, System.Action act)[] buttons)> Entries()
        {
            var p = Player.Current;
            var list = new List<(string, (string, System.Action)[])>();
            if (_tab <= 2)
            {
                IEnumerable<ShopItemDef> items = ShopDatabase.Items.Where(d => _tab == 0 ? d.Type == "weapon" : _tab == 1 ? d.Type == "armor" : d.Type != "weapon" && d.Type != "armor")
                    .OrderBy(d => d.Category).ThenBy(d => d.Tier ?? 0).ThenBy(d => d.Name).ToList();
                if (_tab < 2) items = items.Concat(TestingGround.BossItems(_tab == 0)).ToList();   // + the bosses' own (Verger's scythe, boss suits)
                foreach (var d in items)
                {
                    string label = _tab == 2 ? d.Name : $"{d.Name}   <color=#8a8f94>{d.Category} - tier {d.Tier}</color>";
                    list.Add((label, _tab == 2 ? new (string, System.Action)[] { ("Take 5", () => TestingGround.Take(p, d, false)) }
                        : new (string, System.Action)[] { ("Take", () => TestingGround.Take(p, d, false)), ("Equip", () => TestingGround.Take(p, d, true)) }));
                }
            }
            else if (_tab == 3)
            {
                list.Add(("<color=#7fd4ff>DEBUG</color> Hitbox and frame view (F12): hit volumes, feet anchors, blow frames; , . step, [ ] clip, / free", new (string, System.Action)[] { (FrameDebug.On ? "Turn off" : "Turn on", FrameDebug.Toggle) }));
                list.Add(("<color=#ffb04a>NEW</color> MOVES of you and the ordinary soldiers (melee swings, aiming, firing and reloading like the new Scrap King): " + (SuitPose.On ? "NEW" : "TODAY'S"), new (string, System.Action)[] { (SuitPose.On ? "Turn off" : "Turn on", () => SuitPose.On = !SuitPose.On) }));   // 2026-12-26
                list.Add(("<color=#ffb04a>NEW</color> GUN MODELS (every gun and blunt weapon, every angle and reload; from above when you aim straight up or down): " + (SuitPose.TopGuns ? "NEW" : "TODAY'S"), new (string, System.Action)[] { (SuitPose.TopGuns ? "Turn off" : "Turn on", () => SuitPose.TopGuns = !SuitPose.TopGuns) }));   // 2026-12-27
                list.Add(("<color=#ffb04a>TEST</color> LIVE 3D WEAPONS (every gun and melee weapon): " + (LiveGun.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveGun.On ? "Turn off" : "Turn on", () => LiveGun.On = !LiveGun.On) }));   // 2026-12-28
                list.Add(("<color=#ffb04a>EXECUTION TEST</color> a man at 15 % health (SPACE or E next to him)", TestingGround.WoundedClasses.Select(c => (c, (System.Action)(() => TestingGround.SpawnWounded(p, c)))).ToArray()));
                list.Add(("<color=#ffb04a>EXECUTION TEST</color> they are " + (TestingGround.WoundedAwake ? "AWAKE and fight back" : "ASLEEP and stand still"), new (string, System.Action)[] { ("Switch", () => TestingGround.WoundedAwake = !TestingGround.WoundedAwake) }));
                list.Add(("<color=#ff5a3a>BOSS</color> The Scrap King - sledgehammer duel (goes to his Nest in the Scrapyard)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.KingDuel(p); }) }));   // Boss 5
                list.Add(("<color=#ffb04a>NEW</color> The Scrap King - TEST WITH NEW MOVES (same fight, new animations)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.KingDuelNew(p); }) }));   // 2026-12-26
                list.Add(("<color=#ff5a3a>BOSS</color> The Array Commander - Tier 5 Control Bunker (shield while his guards live, Tolik tackles, 3-minute broadcast)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.ArrayDuel(p); }) }));
                list.Add(("<color=#ffb04a>JOB</color> The cathedral job - bell, Husk waves, then the Verger (short contract: 8 Husks)", new (string, System.Action)[] { ("Go", () => TestingGround.CathedralJobTest(p)) }));
                list.Add(("<color=#ff5a3a>BOSS</color> The Orderly - the Hospital Morgue (Corridor: the stalker is loose, hide in the rooms; Theatre: the hive, then he comes down; Him: the hives already burnt)", new (string, System.Action)[] { ("Corridor", () => { Close(); TestingGround.OrderlyFight(p); }), ("Theatre", () => { Close(); WorldArt.Blender = LiveOrderly.On; TestingGround.OrderlyFight(p, true); }), ("Him: today", () => { Close(); LiveOrderly.On = false; WorldArt.Blender = false; TestingGround.OrderlyAlone(p); }), ("Him: NEW, live", () => { Close(); LiveOrderly.On = LiveMutants.On = true; WorldArt.Blender = true; TestingGround.OrderlyAlone(p); }) }));   // 2026-11-21
                list.Add(("<color=#ffb04a>PROTOTYPE</color> The Orderly swarm - the real run from the Morgue Landing (run east, fetch the torch from the control room, reach the hive door)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.OrderlySwarm(p); }) }));   // 2026-12-17
                list.Add(("<color=#ff5a3a>BOSS</color> The Grinder - the worm (goes to the Quarry Basin pit; dive the bite and the rush, step out of the slam and the gravel)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LiveGrinder.On || WorldArt.Wish; TestingGround.ExcavatorFight(p); }), ("NEW: live", () => { Close(); LiveGrinder.On = WorldArt.Blender = true; TestingGround.ExcavatorFight(p); }) }));   // 2026-11-21
                list.Add(("<color=#ff5a3a>BOSS</color> The Specimen, grown - the rematch (goes to Lab Gamma's Signal Room: break the eye on its cord, then the brain)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LiveSpecimen.On || WorldArt.Wish; TestingGround.SpecimenGrownFight(p); }), ("NEW: live", () => { Close(); LiveSpecimen.On = WorldArt.Blender = true; TestingGround.SpecimenGrownFight(p); }) }));   // 2026-11-21
                list.Add(("<color=#ff5a3a>BOSS</color> The Ferryman - the anglerfish (goes to the Stranded Ferry; parry the bite, dive the hands, look away from the lure, don't get reeled in)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.FerrymanFight(p); }) }));   // 2026-11-21
                list.Add(("<color=#ff5a3a>BOSS</color> The Gallery Choir - the miners (goes to Miners' Rest; get behind cover from the note, dive the grasp, parry the crush)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.SingerFight(p); }) }));   // 2026-11-21
                list.Add(("<color=#ff5a3a>BOSS</color> Pallid Elder - tall, rooted, spits acid (goes to the Mutant Den; weave the jet, the pools eat cover, the den answers)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LivePallidElder.On; TestingGround.MotherHollowFight(p); }), ("NEW: live", () => { Close(); LivePallidElder.On = LiveMutants.On = WorldArt.Blender = true; TestingGround.MotherHollowFight(p); }) }));   // 2026-11-21
                list.Add(("<color=#ff5a3a>BOSS</color> The Verger - the scythe duel (goes to the cathedral; F parries)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.VergerDuel(p); }) }));   // Boss 6
                list.Add(("<color=#ffb04a>NEW</color> The Verger - TEST WITH NEW MOVES (new animations, shorter scythe reach)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.VergerDuelNew(p); }) }));   // 2026-12-26
                list.Add(("<color=#ff5a3a>BOSS</color> Spool - barbed wire bat duel (goes to the Dog Kennels; F parries)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.SpoolDuel(p); }) }));   // Boss 4
                list.Add(("<color=#ff5a3a>BOSS</color> The Visor - hatchet duel (goes to Lab Beta's hidden wing; F parries)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.VisorDuel(p); }) }));   // Boss 1
                list.Add(("<color=#ffb04a>NEW</color> The Visor - TEST WITH NEW MOVES (new animations, he springs back and in)", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.VisorDuelNew(p); }) }));   // 2026-12-26
                list.Add(("<color=#ff5a3a>BOSS</color> The Mind Weaver - threads, the Coil Hall", new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.WeaverFight(p); }), ("NEW: live", () => { Close(); LiveWeaver.On = WorldArt.Blender = true; TestingGround.WeaverFight(p); }) }));   // Tier 5
                list.Add(("<color=#ffb04a>NEW</color> What grows in Lab Gamma: the NERVELINGS (they leap at your head: step aside, or mash the parry key) and the NERVE KNOT over the Signal Room's door (its arms can be shot off)", new (string, System.Action)[] { ("The corridor", () => { Close(); WorldArt.Blender = true; TestingGround.GrowthCorridor(p); }), ("One here", () => { Close(); TestingGround.Nervelings(p, 1); }), ("Four here", () => { Close(); TestingGround.Nervelings(p, 4); }) }));   // 2027-01-01
                list.Add(("<color=#ff5a3a>BOSS</color> The Specimen - brain in the vat (goes to its lab)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LiveSpecimen.On || WorldArt.Wish; TestingGround.BrainFight(p); }), ("NEW: live", () => { Close(); LiveSpecimen.On = WorldArt.Blender = true; TestingGround.BrainFight(p); }), ("Equipment", () => { Close(); LiveSpecimen.On = WorldArt.Blender = BrainGear.On = true; TestingGround.BrainFight(p); }) }));   // Boss 2; Equipment: step 2 of the thrown equipment (the ring and the return, 16 pieces)
                list.Add(("<color=#ff5a3a>BOSS</color> The Drowner, platform form - Depths levels 1 and 2", new (string, System.Action)[] { ("Level 1", () => { Close(); TestingGround.EelPlatformFight(p, 1); }), ("Level 2", () => { Close(); TestingGround.EelPlatformFight(p, 2); }) }));
                list.Add(("<color=#ff5a3a>BOSS</color> The Drowner - the eel in the Sump (goes to its arena)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LiveEel.On || WorldArt.Wish; TestingGround.EelFight(p); }), ("NEW: live", () => { Close(); LiveEel.On = WorldArt.Blender = true; TestingGround.EelFight(p); }), ("From 75%", () => { Close(); WorldArt.Blender = LiveEel.On || WorldArt.Wish; TestingGround.EelFight(p, 0.74f); }), ("From 50%", () => { Close(); WorldArt.Blender = LiveEel.On || WorldArt.Wish; TestingGround.EelFight(p, 0.49f); }) }));   // Boss 3: start at a phase to test it
                list.Add(("<color=#ff5a3a>BOSS</color> The Elder Gaunt - the cavern arena (goes to the Hatch Tunnels)", new (string, System.Action)[] { ("Go", () => { Close(); WorldArt.Blender = LiveElder.On || WorldArt.Wish; Tier3Annex.StartBossTest(); }), ("NEW: live", () => { Close(); LiveElder.On = LiveGaunt.On = LiveGaunt.Climbs = WorldArt.Blender = true; Tier3Annex.StartBossTest(); }), ("From 75%", () => { Close(); WorldArt.Blender = LiveElder.On || WorldArt.Wish; Tier3Annex.StartBossTest(0.74f); }), ("From 40%", () => { Close(); WorldArt.Blender = LiveElder.On || WorldArt.Wish; Tier3Annex.StartBossTest(0.39f); }) }));
                list.Add(("<color=#ffcf5a>STORY</color> Tier 3: The Door Under the Dock - tunnels, the door scene, the Elder (goes to the Hatch Tunnels)", new (string, System.Action)[] { ("Tunnels", () => { Close(); WorldArt.Blender = WorldArt.Wish; Tier3Annex.StartForTest(0); }), ("Door scene", () => { Close(); WorldArt.Blender = WorldArt.Wish; Tier3Annex.StartForTest(1); }), ("Cavern", () => { Close(); WorldArt.Blender = WorldArt.Wish; Tier3Annex.StartForTest(2); }), ("The Annex", () => { Close(); WorldArt.Blender = WorldArt.Wish; Tier3Annex.StartForTest(3); }) }));   // Tier 3 beat 4
            list.Add(("<color=#ffcf5a>STORY</color> Tier 4: Barrier defense - the dawn siege, 90 fanatics, the machine-gun squad, the Preacher (goes to the Vanguard Barracks)", new (string, System.Action)[] { ("Start", () => { Close(); Tier4Story.StartForTest(); }) }));   // Tier 4 beat 1
            list.Add(("<color=#ffcf5a>STORY</color> Tier 2: Taken - the kidnapping, the interrogation, the tunnels, the horde (goes to the Scrapyard)", new (string, System.Action)[] { ("Start", () => { Close(); WorldArt.Blender = WorldArt.Wish; TestingGround.TakenMission(p); }) }));   // Tier 2 beat 1
            list.Add(("<color=#ffb04a>NEW</color> Taken - BLENDER VERSION (same dungeon, new look)", new (string, System.Action)[] { ("Full mission", () => { Close(); WorldArt.Blender = true; TestingGround.TakenMission(p); }), ("Tunnels", () => { Close(); WorldArt.Blender = true; TestingGround.TakenTunnels(p); }) }));   // 2026-12-28
            list.Add(("<color=#ffb04a>NEW</color> Bonfire Village - BLENDER VERSION (its houses, wall, ground and the Medic's House)", new (string, System.Action)[] { ("New look", () => { Close(); TestingGround.MedicsHouse(true); }), ("Today's", () => { Close(); TestingGround.MedicsHouse(false); }) }));   // 2026-12-28
            foreach (var zone in WorldArt.ConvertedMaps) { string z = zone, title = GameData.MacroMapDatabase.Find(zone)?.Name ?? zone; list.Add(("<color=#ffb04a>NEW LOOK</color> " + title, new (string, System.Action)[] { ("Go", () => { Close(); TestingGround.BlenderMap(z, true); }) })); }   // 2027-01-01: every dungeon converted (WorldArt.Room.cs)
            list.Add(("<color=#ffb04a>NEW</color> BLENDER PROPS ON EVERY MAP: " + (WorldArt.Blender ? "ON" : "OFF"), new (string, System.Action)[] { (WorldArt.Blender ? "Turn off" : "Turn on", () => WorldArt.Blender = !WorldArt.Blender) }));   // 2026-12-29: until a new game or a load
                list.Add(("Target dummy, no armor", new (string, System.Action)[] { ("Dummy", () => TestingGround.SpawnDummy(p, null, null, _near)) }));
                foreach (var f in Factions)   // "Dummy": kitted as this faction at the chosen rank, but it never moves or fights
                    list.Add(($"{f}", new (string, System.Action)[] { ("Dummy", () => TestingGround.SpawnDummy(p, f, CombatRules.RankOrder[_rank], _near)),
                        ("Spawn", () => TestingGround.SpawnHumans(p, f, CombatRules.RankOrder[_rank], _count, _near, _aware)) }));
            }
            else
            {
                list.Add(("<color=#ffb04a>TEST</color> NEW MODELS of the Pallid Prowler (live) and the Gaunt (pictures): " + (LiveMutants.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveMutants.On ? "Turn off" : "Turn on", () => LiveMutants.On = !LiveMutants.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE GAUNT (posed every frame instead of playing pictures): " + (LiveGaunt.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveGaunt.On ? "Turn off" : "Turn on", () => LiveGaunt.On = LiveGaunt.Climbs = !LiveGaunt.On) }));
                if (LiveGaunt.On) list.Add(("<color=#ffb04a>TEST</color> THE LIVE GAUNT CLIMBS over low cover (slowly, no attacks up there): " + (LiveGaunt.Climbs ? "ON" : "OFF"), new (string, System.Action)[] { (LiveGaunt.Climbs ? "Turn off" : "Turn on", () => LiveGaunt.Climbs = !LiveGaunt.Climbs) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE BLIND MAW (posed every frame instead of playing pictures): " + (LiveMaw.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveMaw.On ? "Turn off" : "Turn on", () => LiveMaw.On = !LiveMaw.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE VEIL PROWLER (posed every frame instead of playing pictures): " + (LiveProwler.Veil ? "ON" : "OFF"), new (string, System.Action)[] { (LiveProwler.Veil ? "Turn off" : "Turn on", () => LiveProwler.Veil = !LiveProwler.Veil) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE DREAD PROWLER (posed every frame instead of playing pictures): " + (LiveProwler.Dread ? "ON" : "OFF"), new (string, System.Action)[] { (LiveProwler.Dread ? "Turn off" : "Turn on", () => LiveProwler.Dread = !LiveProwler.Dread) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE ELDER GAUNT (new body, the ground breaks under his blows): " + (LiveElder.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveElder.On ? "Turn off" : "Turn on", () => LiveElder.On = !LiveElder.On) }));          // his arena's button takes the Blender version of the cavern while this is on: the broken ground is made of its dirt
                list.Add(("<color=#ffb04a>TEST</color> LIVE PALLID ELDER (new body, acid that eats the floor): " + (LivePallidElder.On ? "ON" : "OFF"), new (string, System.Action)[] { (LivePallidElder.On ? "Turn off" : "Turn on", () => LivePallidElder.On = !LivePallidElder.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE GRINDER (the worm as a model, today's fight): " + (LiveGrinder.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveGrinder.On ? "Turn off" : "Turn on", () => LiveGrinder.On = !LiveGrinder.On) }));   // 2027-01-01
                list.Add(("<color=#ffb04a>TEST</color> LIVE MIND WEAVER (the seer as a model, she moves and claws): " + (LiveWeaver.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveWeaver.On ? "Turn off" : "Turn on", () => LiveWeaver.On = !LiveWeaver.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE EEL (new body, water and a deck that breaks): " + (LiveEel.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveEel.On ? "Turn off" : "Turn on", () => LiveEel.On = !LiveEel.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE ORDERLY (new body, blood that stays on the floor): " + (LiveOrderly.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveOrderly.On ? "Turn off" : "Turn on", () => LiveOrderly.On = !LiveOrderly.On) }));
                list.Add(("<color=#ffb04a>TEST</color> LIVE SPECIMEN (the brain in the vat and the rematch): " + (LiveSpecimen.On ? "ON" : "OFF"), new (string, System.Action)[] { (LiveSpecimen.On ? "Turn off" : "Turn on", () => LiveSpecimen.On = !LiveSpecimen.On) }));
                if (LiveMutants.On) list.Add(("<color=#ffb04a>TEST</color> The Prowler's chase: " + (LiveMutants.Gallop ? "B, the gallop" : "A, the stalking trot"), new (string, System.Action)[] { (LiveMutants.Gallop ? "Trot" : "Gallop", () => LiveMutants.Gallop = !LiveMutants.Gallop) }));   // 2026-12-29: until a new game or a load
                foreach (var form in HoundArt.Table.Keys)   // 2026-12-18: your hound, any of the 16 forms (slot 1 / slot 2)
                {
                    string f = form; bool mine = Hound.FormOf(p) == f;
                    list.Add(($"<color=#9ad36a>HOUND</color> {Hound.Title(f)}   <color=#8a8f94>slot 1 / slot 2{(mine ? " - yours" : "")}</color>", new (string, System.Action)[] { mine ? ("Send home", () => Hound.Dismiss(p)) : ("Take", (System.Action)(() => Hound.Give(p, f))) }));
                }
                foreach (var m in TestingGround.AllMutants())
                    list.Add(($"{m.Name}   <color=#8a8f94>tier {m.Tier}</color>", new (string, System.Action)[] { ("Spawn", () => TestingGround.SpawnMutants(p, m, _count, _near, _aware)) }));
            }
            return list;
        }

        void Rebuild()
        {
            foreach (Transform ch in _body) Destroy(ch.gameObject);
            var p = Player.Current;
            UIBuildUtil.CreateText(_body, "Title", new Vector2(0.02f, 0.93f), new Vector2(0.7f, 0.99f), "TESTING GROUND", 22, HudView.Yellow, TextAlignmentOptions.Left);
            Btn(new Vector2(0.84f, 0.93f), new Vector2(0.98f, 0.99f), "Close", Close);
            // 2026-11-16: fit a sight and a laser on the gun in your hands (Optics.cs; only what that gun takes: sidearms red dot + laser, SMGs red dot, old rifles PU 2x, assault ACOG 4x, modern snipers ACOG or 8x)
            var held = p?.EquippedWeapon;
            Btn(new Vector2(0.27f, 0.93f), new Vector2(0.5f, 0.99f), "Sight: " + (Optics.OpticOf(held)?.Name ?? (Optics.AllowedFor(held).Length == 0 ? "-" : "none")), () => Optics.CycleOptic(held));
            Btn(new Vector2(0.51f, 0.93f), new Vector2(0.7f, 0.99f), "Laser: " + (Optics.UnderOf(held) != null ? "on" : System.Array.IndexOf(Optics.AllowedFor(held), "laser") >= 0 ? "off" : "-"), () => Optics.ToggleUnder(held));
            for (int i = 0; i < Tabs.Length; i++)
            {
                int t = i;
                var b = Btn(new Vector2(0.02f + i * 0.192f, 0.86f), new Vector2(0.2f + i * 0.192f, 0.92f), Tabs[i], () => { _tab = t; _page = 0; });
                if (i == _tab) b.GetComponent<Image>().color = new Color(0.45f, 0.38f, 0.12f, 1f);
            }
            // options for the spawner pages
            if (_tab >= 3)
            {
                float x = 0.02f;
                void Opt(float w, string text, System.Action act) { Btn(new Vector2(x, 0.79f), new Vector2(x + w, 0.85f), text, act); x += w + 0.01f; }
                if (_tab == 3) Opt(0.2f, "Rank: " + CombatRules.RankOrder[_rank], () => _rank = (_rank + 1) % CombatRules.RankOrder.Length);
                Opt(0.14f, "Count: " + _count, () => _count = Counts[(System.Array.IndexOf(Counts, _count) + 1) % Counts.Length]);
                Opt(0.2f, _aware ? "Aware of you" : "Unaware", () => _aware = !_aware);
                Opt(0.22f, _near ? "Near you" : "On the pad", () => _near = !_near);
            }
            // the rows
            var all = Entries();
            int pages = System.Math.Max(1, (all.Count + Rows - 1) / Rows);
            _page = System.Math.Min(_page, pages - 1);
            float top = _tab >= 3 ? 0.77f : 0.84f, rowH = (top - 0.1f) / Rows;
            for (int r = 0; r < Rows && _page * Rows + r < all.Count; r++)
            {
                var (label, buttons) = all[_page * Rows + r];
                float y1 = top - r * rowH, y0 = y1 - rowH + 0.004f;
                UIBuildUtil.CreatePanel(_body, "Row", new Vector2(0.02f, y0), new Vector2(0.98f, y1), new Color(1f, 1f, 1f, r % 2 == 0 ? 0.04f : 0.02f));
                UIBuildUtil.CreateText(_body, "Label", new Vector2(0.03f, y0), new Vector2(0.7f, y1), label, 15, HudView.Cream, TextAlignmentOptions.Left);
                for (int k = 0; k < buttons.Length; k++)
                {
                    var (text, act) = buttons[buttons.Length - 1 - k];
                    Btn(new Vector2(0.86f - k * 0.13f, y0 + 0.003f), new Vector2(0.98f - k * 0.13f, y1 - 0.003f), text, act);
                }
            }
            // footer: pages, and the always-there helpers
            Btn(new Vector2(0.02f, 0.02f), new Vector2(0.1f, 0.08f), "<", () => _page = (_page + pages - 1) % pages);
            UIBuildUtil.CreateText(_body, "Page", new Vector2(0.1f, 0.02f), new Vector2(0.2f, 0.08f), $"{_page + 1} / {pages}", 15, HudView.Cream, TextAlignmentOptions.Center);
            Btn(new Vector2(0.2f, 0.02f), new Vector2(0.28f, 0.08f), ">", () => _page = (_page + 1) % pages);
            Btn(new Vector2(0.29f, 0.02f), new Vector2(0.39f, 0.08f), "2 pistols", () => TestingGround.GunslingerKit(p));   // RT 7z-c
            Btn(new Vector2(0.4f, 0.02f), new Vector2(0.58f, 0.08f), "Refill ammo", () => TestingGround.RefillAmmo(p));
            Btn(new Vector2(0.6f, 0.02f), new Vector2(0.76f, 0.08f), "Heal", () => TestingGround.Heal(p));
            Btn(new Vector2(0.78f, 0.02f), new Vector2(0.98f, 0.08f), "Clear range", TestingGround.Clear);
        }

        /// <summary>A button that redraws the panel after it acts (so counts, pages and toggles show at once).</summary>
        Button Btn(Vector2 a, Vector2 b, string text, System.Action act) =>
            UIBuildUtil.CreateButton(_body, text + "Button", a, b, text, () => { act(); if (_panel.activeSelf) Rebuild(); });
    }
}
