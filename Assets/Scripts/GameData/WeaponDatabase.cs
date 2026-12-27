// Ported from database.js: WEAPON_DB
// Original JS objects were irregular per category (a shotgun has cylinderCapacity, a rifle
// has magCapacity, only some weapons have ignorePhysDRPercent, etc). Rather than forcing
// separate classes per category (which would fight the data's natural variance), all optional
// fields live on one WeaponDef with nullable types, mirroring what "irregular JS object" means
// in a statically typed language. Category keys and per-weapon keys match the JS exactly.
using System.Collections.Generic;

namespace GameData
{
    public class WeaponDef
    {
        public string Name;
        public int BaseDamage;
        public string Range;           // e.g. "Adjacent", "15cm", "80cm"
        public float? WeightKg;        // only set for melee weapons in the source data
        public int Tier;
        public string AmmoType;        // null for melee
        public int? MagCapacity;
        public int? CylinderCapacity;
        public float? IgnorePhysDRPercent;
        public bool HighRecoil;
        public bool BurstCapable;
        public string ActionType;      // e.g. "Break" for break-action shotguns
        public int? ReloadExtra;
        public bool MagFed;
        public bool InnateSuppressor;
        public string[] PreAttached;
        public bool ImmuneToBurstJams;
    }

    public static class WeaponDatabase
    {
        // Keyed exactly like WEAPON_DB in the JS: Categories["sidearm"]["PSh18Pchela"]
        /// <summary>2026-11-20: a boss's own weapons: in no shop and no random loadout (the Verger's scythe and claws).</summary>
        public static readonly System.Collections.Generic.HashSet<string> Unique = new System.Collections.Generic.HashSet<string> { "VergerScythe", "VergerClaws", "MotherJaws", "SingerHands", "FerrymanHook", "SpecimenLegs", "ExcavatorBucket", "OrderlySaw" };
        public static readonly Dictionary<string, Dictionary<string, WeaponDef>> Categories =
            new Dictionary<string, Dictionary<string, WeaponDef>>
        {
            ["melee"] = new Dictionary<string, WeaponDef>
            {
                ["HuntingKnife"] = new WeaponDef { Name = "Hunting Knife", BaseDamage = 200, Range = "Adjacent", WeightKg = 0.5f, Tier = 1 },
                ["SpetsnazSwitchblade"] = new WeaponDef { Name = "Spetsnaz Switchblade", BaseDamage = 250, Range = "Adjacent", WeightKg = 0.5f, Tier = 2 },
                ["SteppeMachete"] = new WeaponDef { Name = "Steppe Machete", BaseDamage = 300, Range = "Adjacent", WeightKg = 0.8f, Tier = 3, IgnorePhysDRPercent = 0.1f },
                ["SerratedTrenchKnife"] = new WeaponDef { Name = "Serrated Trench Knife", BaseDamage = 360, Range = "Adjacent", WeightKg = 0.6f, Tier = 4 },
                ["ObeliskRitualBlade"] = new WeaponDef { Name = "Obelisk Ritual Blade", BaseDamage = 450, Range = "Adjacent", WeightKg = 0.7f, Tier = 5, IgnorePhysDRPercent = 0.2f },
                // RT 7v (Yan: "bigger = swings/throws slower but does more damage, no blade = concussive and doesn't stick"):
                // the weight sets the speed (Melee.For); blunt ones are listed in Melee.Blunt
                ["Hatchet"] = new WeaponDef { Name = "Hatchet", BaseDamage = 300, Range = "Adjacent", WeightKg = 0.9f, Tier = 2 },
                ["WoodenBaseballBat"] = new WeaponDef { Name = "Wooden Baseball Bat", BaseDamage = 310, Range = "Adjacent", WeightKg = 1.0f, Tier = 2 },
                ["Hammer"] = new WeaponDef { Name = "Hammer", BaseDamage = 330, Range = "Adjacent", WeightKg = 0.7f, Tier = 3 },
                ["FireAxe"] = new WeaponDef { Name = "Fire Axe", BaseDamage = 450, Range = "Adjacent", WeightKg = 2.0f, Tier = 3, IgnorePhysDRPercent = 0.1f },
                ["Sledgehammer"] = new WeaponDef { Name = "Sledgehammer", BaseDamage = 650, Range = "Adjacent", WeightKg = 4.0f, Tier = 4, IgnorePhysDRPercent = 0.2f },
                ["ExcavatorBucket"] = new WeaponDef { Name = "The Grinder's Maw", BaseDamage = 450, Range = "Adjacent", WeightKg = 8.0f, Tier = 5 },   // 2026-11-21: the rig's boom and bucket (ExcavatorBoss.cs); never loot
                ["OrderlySaw"] = new WeaponDef { Name = "The Orderly's Saw", BaseDamage = 520, Range = "Adjacent", WeightKg = 4.0f, Tier = 6 },   // 2026-11-21: the Orderly's long saw-blade (OrderlyBoss.cs); never loot
                ["SpecimenLegs"] = new WeaponDef { Name = "The Specimen's Legs", BaseDamage = 380, Range = "Adjacent", WeightKg = 2.0f, Tier = 4 },   // 2026-11-21: the grown Specimen's lashing legs (SpecimenGrown.cs); never loot
                ["FerrymanHook"] = new WeaponDef { Name = "The Ferryman's Hook", BaseDamage = 320, Range = "Adjacent", WeightKg = 3.0f, Tier = 3 },   // 2026-11-21: the Ferryman's claws (FerrymanBoss.cs); never loot
                ["SingerHands"] = new WeaponDef { Name = "The Choir's Hands", BaseDamage = 240, Range = "Adjacent", WeightKg = 2.0f, Tier = 2 },   // 2026-11-21: the Singer's grasp and crush (SingerBoss.cs); never loot
                ["MotherJaws"] = new WeaponDef { Name = "Mother's Jaws", BaseDamage = 220, Range = "Adjacent", WeightKg = 2.0f, Tier = 1 },   // 2026-11-21: Mother Hollow's bite (MotherHollow.cs); a creature's, never loot
                ["VergerClaws"] = new WeaponDef { Name = "Beast Claws", BaseDamage = 600, Range = "Adjacent", WeightKg = 2.0f, Tier = 6 },   // 2026-11-20: the Verger's second form (BOSS_DESIGNS.md); not a pick-up, never in a loot table
                ["VergerScythe"] = new WeaponDef { Name = "Verger's Scythe", BaseDamage = 560, Range = "Adjacent", WeightKg = 3.4f, Tier = 6, IgnorePhysDRPercent = 0.2f },   // 2026-11-20: the Verger's own (BOSS_ROSTER #14): a long war scythe, two-handed; drops with him, in no loot table
                ["BarbedWireBat"] = new WeaponDef { Name = "Barbed Wire Bat", BaseDamage = 360, Range = "Adjacent", WeightKg = 1.2f, Tier = 4 },   // 2026-11-19 (Yan): a Tier 4 reward, a little better than the plain bat (310) and it bleeds; melee is not strong early because armour wins late
                ["TacticalHatchet"] = new WeaponDef { Name = "Tactical Hatchet", BaseDamage = 420, Range = "Adjacent", WeightKg = 0.9f, Tier = 5, IgnorePhysDRPercent = 0.15f },   // RT 7a: one of a kind (a lab's secret room)
            },
            ["sidearm"] = new Dictionary<string, WeaponDef>
            {
                ["PSh18Pchela"] = new WeaponDef { Name = "PSh-18 Pchela", BaseDamage = 144, AmmoType = "9x18mm", MagCapacity = 8, Range = "20cm", WeightKg = 0.7f, Tier = 1 },
                ["WaldenP9"] = new WeaponDef { Name = "Walden P9", BaseDamage = 180, AmmoType = "9x19mm", MagCapacity = 16, Range = "25cm", WeightKg = 0.8f, Tier = 2 },
                ["Halden45Service"] = new WeaponDef { Name = "Halden .45 Service", BaseDamage = 192, AmmoType = ".45 ACP", MagCapacity = 7, Range = "20cm", WeightKg = 1.1f, Tier = 2 },
                ["VargaRevolver"] = new WeaponDef { Name = "Varga's Frontier Revolver", BaseDamage = 216, AmmoType = ".45 ACP", CylinderCapacity = 6, Range = "25cm", WeightKg = 1.2f, Tier = 1 },   // 2026-12-14: the Marshal's single-action (boss-only: Unique)
                ["HaldenServiceRevolver"] = new WeaponDef { Name = "Halden Service Revolver", BaseDamage = 216, AmmoType = ".45 ACP", CylinderCapacity = 6, Range = "25cm", WeightKg = 1.1f, Tier = 1 },
                ["SR21Gadyuka"] = new WeaponDef { Name = "SR-21 Gadyuka", BaseDamage = 216, AmmoType = "9x21mm", MagCapacity = 18, Range = "25cm", WeightKg = 1f, Tier = 3, IgnorePhysDRPercent = 0.1f },
                ["BlackHarrier"] = new WeaponDef { Name = "Black Harrier", BaseDamage = 264, AmmoType = ".357 Mag", MagCapacity = 9, Range = "25cm", WeightKg = 1.2f, Tier = 3, HighRecoil = true },
                ["Corvan57"] = new WeaponDef { Name = "Corvan 5.7", BaseDamage = 204, AmmoType = "5.7x28mm", MagCapacity = 20, Range = "30cm", WeightKg = 0.7f, Tier = 4, IgnorePhysDRPercent = 0.1f },
                ["SperlingS96"] = new WeaponDef { Name = "Sperling S-96", BaseDamage = 228, AmmoType = "9x19mm", MagCapacity = 10, Range = "30cm", WeightKg = 1.2f, Tier = 4 },   // 2026-11-13 (Yan: sidearm, tier 4, balanced between fire rate and damage): a long-barrelled 10-round semi-auto, 9x19 like the Walden P9; damage between the Corvan 5.7 (170) and the Rinaldi (200), 330 rpm (about 1045 damage a second, level with the other tier 4 sidearms), slow clip reload
                ["RinaldiR6"] = new WeaponDef { Name = "Rinaldi R6", BaseDamage = 240, AmmoType = ".357 Mag", CylinderCapacity = 6, Range = "30cm", WeightKg = 0.9f, Tier = 4, BurstCapable = true },
                ["SteppeEagle"] = new WeaponDef { Name = "Steppe Eagle", BaseDamage = 300, AmmoType = ".44 Mag", MagCapacity = 8, Range = "25cm", WeightKg = 2f, Tier = 4, HighRecoil = true },
                ["RK12Kuvalda"] = new WeaponDef { Name = "RK-12 Kuvalda", BaseDamage = 340, AmmoType = "12.7x55mm", CylinderCapacity = 5, Range = "30cm", WeightKg = 2.2f, Tier = 5, IgnorePhysDRPercent = 0.2f },
            },
            ["smg"] = new Dictionary<string, WeaponDef>
            {
                ["VosaVz62"] = new WeaponDef { Name = "Vosa vz. 62", BaseDamage = 120, AmmoType = ".32 ACP", MagCapacity = 20, Range = "20cm", WeightKg = 1.3f, Tier = 1 },
                ["PPZZubr"] = new WeaponDef { Name = "PPZ Zubr", BaseDamage = 130, AmmoType = "9x18mm", MagCapacity = 64, Range = "25cm", WeightKg = 2.5f, Tier = 2 },
                ["CorvanWasp9"] = new WeaponDef { Name = "Corvan Wasp-9", BaseDamage = 150, AmmoType = "9x19mm", MagCapacity = 30, Range = "30cm", WeightKg = 2.5f, Tier = 3 },
                ["CorvanHornet45"] = new WeaponDef { Name = "Corvan Hornet .45", BaseDamage = 160, AmmoType = ".45 ACP", MagCapacity = 25, Range = "25cm", WeightKg = 2.3f, Tier = 3 },
                ["CorvanGnatPDW"] = new WeaponDef { Name = "Corvan Gnat PDW", BaseDamage = 140, AmmoType = "4.6x30mm", MagCapacity = 40, Range = "30cm", WeightKg = 1.9f, Tier = 4, IgnorePhysDRPercent = 0.1f },
            },
            ["shotgun"] = new Dictionary<string, WeaponDef>
            {
                ["Obrez66"] = new WeaponDef { Name = "Obrez-66", BaseDamage = 300, AmmoType = "12g", MagCapacity = 2, Range = "15cm", WeightKg = 2f, Tier = 1, ActionType = "Break" },
                ["HaldenLeverShotgun"] = new WeaponDef { Name = "Halden Lever Shotgun", BaseDamage = 310, AmmoType = "12g", MagCapacity = 8, Range = "15cm", WeightKg = 3.6f, Tier = 2 },
                ["Hound13"] = new WeaponDef { Name = "Hound 13", BaseDamage = 300, AmmoType = "12g", MagCapacity = 6, Range = "15cm", WeightKg = 3.2f, Tier = 2 },
                ["TrintaEDoze"] = new WeaponDef { Name = "Trinta e Doze", BaseDamage = 340, AmmoType = "12g", CylinderCapacity = 5, Range = "15cm", WeightKg = 2.6f, Tier = 2 },   // 2026-12-27 (Yan, joke weapon): a homemade revolver that fires shotgun shells, with a foregrip; hits and kicks hard, wide pattern (art: ArtSource/weapons/trinta/draw.py)
                ["RangerP8"] = new WeaponDef { Name = "Ranger P8", BaseDamage = 300, AmmoType = "12g", MagCapacity = 7, Range = "15cm", WeightKg = 3.6f, Tier = 2 },
                ["Karusel5"] = new WeaponDef { Name = "Karusel-5", BaseDamage = 290, AmmoType = "12g", CylinderCapacity = 5, Range = "15cm", WeightKg = 3.1f, Tier = 3 },   // 2026-11-15 (Yan: "new one, shotgun revolver"): a carbine with a five-shot cylinder - quicker than a pump between shots, slower to reload (round by round, the revolver way), a little less damage per trigger pull
                ["MorgueTorch"] = new WeaponDef { Name = "Morgue Torch", BaseDamage = 1500, AmmoType = "12g", MagCapacity = 1, Range = "15cm", WeightKg = 4.2f, Tier = 5 },   // 2026-12-17 (the Orderly swarm prototype): the hospital's body-incineration torch; the real fire is Swarm.PlayerTick (the trigger is the flame's while Swarm.Fuel holds the player); art by Gemini from Yan's reference (ArtSource/external/SOURCES.md)
                ["BayouPump"] = new WeaponDef { Name = "Bayou Pump", BaseDamage = 320, AmmoType = "12g", MagCapacity = 8, Range = "15cm", WeightKg = 3.4f, Tier = 3 },
                ["Sever34"] = new WeaponDef { Name = "Sever-34 O/U", BaseDamage = 340, AmmoType = "12g", MagCapacity = 2, Range = "20cm", WeightKg = 3.2f, Tier = 3, ActionType = "Break" },
                ["Tambour12"] = new WeaponDef { Name = "Tambour-12", BaseDamage = 320, AmmoType = "12g", CylinderCapacity = 12, Range = "15cm", WeightKg = 4.2f, Tier = 4, ReloadExtra = 2 },
                ["SP14Warden"] = new WeaponDef { Name = "SP-14 Warden", BaseDamage = 330, AmmoType = "12g", MagCapacity = 8, Range = "15cm", WeightKg = 4.4f, Tier = 4, BurstCapable = true },
                ["Sayan12"] = new WeaponDef { Name = "Sayan-12", BaseDamage = 320, AmmoType = "12g", MagCapacity = 10, Range = "15cm", WeightKg = 3.6f, Tier = 4, MagFed = true },
                ["Kaban12"] = new WeaponDef { Name = "Kaban-12", BaseDamage = 330, AmmoType = "12g", MagCapacity = 10, Range = "20cm", WeightKg = 4.5f, Tier = 4, MagFed = true },
            },
            ["assault"] = new Dictionary<string, WeaponDef>
            {
                ["VKS74U"] = new WeaponDef { Name = "VKS-74U", BaseDamage = 180, AmmoType = "5.45x39mm", MagCapacity = 30, Range = "30cm", WeightKg = 2.7f, Tier = 1 },
                ["Smerch3"] = new WeaponDef { Name = "Smerch-3", BaseDamage = 260, AmmoType = "9x39mm", MagCapacity = 30, Range = "25cm", WeightKg = 2f, Tier = 2, IgnorePhysDRPercent = 0.1f },
                ["VK74"] = new WeaponDef { Name = "VK-74", BaseDamage = 220, AmmoType = "5.45x39mm", MagCapacity = 30, Range = "40cm", WeightKg = 3.3f, Tier = 2 },
                ["VKM"] = new WeaponDef { Name = "VKM", BaseDamage = 250, AmmoType = "7.62x39mm", MagCapacity = 30, Range = "40cm", WeightKg = 3.5f, Tier = 2 },
                ["TS9Tishina"] = new WeaponDef { Name = "TS-9 Tishina", BaseDamage = 280, AmmoType = "9x39mm", MagCapacity = 20, Range = "35cm", WeightKg = 2.6f, Tier = 3, IgnorePhysDRPercent = 0.1f, InnateSuppressor = true },
                ["TR30"] = new WeaponDef { Name = "TR-30", BaseDamage = 240, AmmoType = "5.56x45mm", MagCapacity = 30, Range = "45cm", WeightKg = 3.4f, Tier = 3 },
                ["HaldenHR36K"] = new WeaponDef { Name = "Halden HR36K", BaseDamage = 240, AmmoType = "5.56x45mm", MagCapacity = 30, Range = "45cm", WeightKg = 3f, Tier = 3 },
                ["VK103"] = new WeaponDef { Name = "VK-103", BaseDamage = 260, AmmoType = "7.62x39mm", MagCapacity = 30, Range = "45cm", WeightKg = 3.6f, Tier = 3 },
                ["BR86Bulldog"] = new WeaponDef { Name = "BR-86 Bulldog", BaseDamage = 270, AmmoType = "5.56x45mm", MagCapacity = 30, Range = "45cm", WeightKg = 4.4f, Tier = 4 },
                ["VK74Obelisk"] = new WeaponDef { Name = "VK-74 Obelisk", BaseDamage = 250, AmmoType = "5.45x39mm", MagCapacity = 30, Range = "45cm", WeightKg = 3.6f, Tier = 4, PreAttached = new[] { "Laser", "Red Dot" } },
                ["NA94Yenisei"] = new WeaponDef { Name = "NA-94 Yenisei", BaseDamage = 220, AmmoType = "5.45x39mm", MagCapacity = 30, Range = "45cm", WeightKg = 3.9f, Tier = 4 },
                ["CorvanBullpup"] = new WeaponDef { Name = "Corvan Bullpup", BaseDamage = 330, AmmoType = "5.56x45mm", MagCapacity = 30, Range = "50cm", WeightKg = 3.6f, Tier = 5 },
                ["CorvanBattleRifle"] = new WeaponDef { Name = "Corvan Battle Rifle", BaseDamage = 300, AmmoType = "7.62x51mm", MagCapacity = 20, Range = "50cm", WeightKg = 4.4f, Tier = 4 },
            },
            ["sniper"] = new Dictionary<string, WeaponDef>
            {
                ["SKNKarabin"] = new WeaponDef { Name = "SKN Karabin", BaseDamage = 300, AmmoType = "7.62x39mm", MagCapacity = 10, Range = "55cm", WeightKg = 3.9f, Tier = 2 },
                ["FrontierLeverRifle"] = new WeaponDef { Name = "Frontier Lever Rifle", BaseDamage = 320, AmmoType = ".44 Mag", MagCapacity = 8, Range = "45cm", WeightKg = 3.2f, Tier = 3 },
                ["VSNShepot"] = new WeaponDef { Name = "VSN Shepot", BaseDamage = 350, AmmoType = "9x39mm", MagCapacity = 10, Range = "45cm", WeightKg = 2.6f, Tier = 3, InnateSuppressor = true },
                ["M91Trekhlineyka"] = new WeaponDef { Name = "M91 Trekhlineyka", BaseDamage = 400, AmmoType = "7.62x54mmR", MagCapacity = 5, Range = "65cm", WeightKg = 4f, Tier = 3 },
                ["Nightwalker4570"] = new WeaponDef { Name = "Nightwalker .45-70", BaseDamage = 380, AmmoType = ".45-70 Govt", MagCapacity = 6, Range = "45cm", WeightKg = 3.4f, Tier = 4, IgnorePhysDRPercent = 0.1f },
                ["CorvanMarksman"] = new WeaponDef { Name = "Corvan Marksman", BaseDamage = 380, AmmoType = "7.62x51mm", MagCapacity = 20, Range = "60cm", WeightKg = 4.9f, Tier = 4 },
                ["SV2Strela"] = new WeaponDef { Name = "SV-2 Strela", BaseDamage = 450, AmmoType = "7.62x54mmR", MagCapacity = 10, Range = "70cm", WeightKg = 4.5f, Tier = 4 },
                ["Sever98"] = new WeaponDef { Name = "Sever-98", BaseDamage = 450, AmmoType = "7.62x54mmR", MagCapacity = 10, Range = "70cm", WeightKg = 5.8f, Tier = 4 },
                ["VK127Grom"] = new WeaponDef { Name = "VK-127 Grom", BaseDamage = 550, AmmoType = "12.7x55mm", MagCapacity = 5, Range = "70cm", WeightKg = 6.5f, Tier = 5, IgnorePhysDRPercent = 0.3f, InnateSuppressor = true },
                ["HaldenAM50Sledge"] = new WeaponDef { Name = "Halden AM-50 Sledge", BaseDamage = 600, AmmoType = ".50 BMG", MagCapacity = 10, Range = "80cm", WeightKg = 13f, Tier = 5, IgnorePhysDRPercent = 0.5f },
                ["G7RailPrototype"] = new WeaponDef { Name = "G-7 Rail Prototype", BaseDamage = 800, AmmoType = "2mm Battery", MagCapacity = 10, Range = "80cm", WeightKg = 9f, Tier = 5, IgnorePhysDRPercent = 0.8f },
            },
            ["heavy"] = new Dictionary<string, WeaponDef>
            {
                ["PL62Kobza"] = new WeaponDef { Name = "PL-62 Kobza", BaseDamage = 200, AmmoType = "7.62x39mm", MagCapacity = 75, Range = "40cm", WeightKg = 6.5f, Tier = 2 },   // Batch 79: the Tier 2 light machine gun
                ["CorvanLMG"] = new WeaponDef { Name = "Corvan LMG", BaseDamage = 240, AmmoType = "5.56x45mm", MagCapacity = 200, Range = "40cm", WeightKg = 7.5f, Tier = 3 },
                ["RL44"] = new WeaponDef { Name = "RL-44", BaseDamage = 240, AmmoType = "7.62x39mm", MagCapacity = 100, Range = "40cm", WeightKg = 7.4f, Tier = 3 },
                ["PL74"] = new WeaponDef { Name = "PL-74", BaseDamage = 280, AmmoType = "7.62x54mmR", MagCapacity = 100, Range = "45cm", WeightKg = 8f, Tier = 4 },
                ["PL74PPolovets"] = new WeaponDef { Name = "PL-74P Polovets", BaseDamage = 280, AmmoType = "7.62x54mmR", MagCapacity = 100, Range = "50cm", WeightKg = 8.5f, Tier = 4, ImmuneToBurstJams = true },
                ["PL74PPolovetsZulu"] = new WeaponDef { Name = "PL-74P Polovets Zulu", BaseDamage = 280, AmmoType = "7.62x54mmR", MagCapacity = 100, Range = "50cm", WeightKg = 9f, Tier = 5, PreAttached = new[] { "4x Scope", "Laser" } },
            },
        };

        /// <summary>Mirrors JS's WEAPON_DB[category][key] lookup pattern. Returns null if not found.</summary>
        public static WeaponDef Get(string category, string key)
        {
            if (Categories.TryGetValue(category, out var group) && group.TryGetValue(key, out var weapon))
                return weapon;
            return null;
        }
    }
}
