// Co-op looting (2026-12-26, plan step 2). The friend's PC owns their pack; the world (bodies, the ground) is the host's.
// Host: a friend's E opens a body or takes what lies at their feet; what they get goes into a queue the snapshot repeats until
// their Input acks it. Client: the same loot screen as solo, on a stand-in body; every take, put and drop is a command in the
// Input packet (which is reliable).
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GameCore
{
    public static partial class Net
    {
        const byte CmdTake = 1, CmdTakeAll = 2, CmdTakeRu = 3, CmdTakeAmmo = 4, CmdPut = 5, CmdDrop = 6, CmdClose = 7, CmdRu = 8, CmdStock = 9, CmdAmmo = 10, CmdLog = 11, CmdSearch = 12, CmdWorld = 13, CmdPack = 14, CmdHire = 15, CmdDismiss = 16;
        const byte GiftItem = 1, GiftAmmo = 2, GiftRu = 3, GiftXp = 4, GiftKill = 5, GiftQuest = 6, GiftRep = 7, GiftThrown = 8, GiftText = 9, GiftWear = 10, GiftWipe = 11, GiftRemove = 12;
        const byte TextJobs = 0, TextWorld = 1;
        static string _text = "";                        // client: the host's log or world page, arriving in pieces
        const int ItemBytes = 420;                       // what one snapshot spends on gifts, loot lists and ground items, split between the friends

        class Gift { public int Seq; public byte[] Data; }

        static int _granted;                             // client: the last gift taken
        static int _ru;                                  // client: the money the host already knows about; what differs from it goes up as a change
        static readonly List<byte> _cmds = new List<byte>();
        public static HumanEnemy LootView;               // client: the body whose things are on your screen

        static void ResetLoot() { _granted = 0; _ru = 0; _text = ""; _cmds.Clear(); LootView = null; }

        // ---------------- one item on the wire ----------------

        static void WriteItem(BinaryWriter w, InventoryItem i)
        {
            w.Write(i.Id ?? ""); w.Write(i.Name ?? ""); w.Write(i.WeightKg); w.Write((ushort)System.Math.Max(0, System.Math.Min(65535, i.Qty))); w.Write(i.Type ?? ""); w.Write(i.Price ?? 0);
            w.Write(i.Category ?? ""); w.Write(i.Key ?? ""); w.Write(i.Condition ?? ""); w.Write(i.Upgrades ?? ""); w.Write(i.Optic ?? ""); w.Write(i.Under ?? "");
        }

        static InventoryItem ReadItem(BinaryReader r)
        {
            string Text() { var t = r.ReadString(); return t.Length == 0 ? null : t; }
            var i = new InventoryItem { Id = Text(), Name = Text(), WeightKg = r.ReadSingle(), Qty = r.ReadUInt16(), Type = Text() };
            int price = r.ReadInt32(); i.Price = price > 0 ? price : (int?)null;
            i.Category = Text(); i.Key = Text(); i.Condition = Text(); i.Upgrades = Text(); i.Optic = Text(); i.Under = Text();
            return i;
        }

        static byte[] Bytes(System.Action<BinaryWriter> write) { using var ms = new MemoryStream(); using var w = new BinaryWriter(ms); write(w); w.Flush(); return ms.ToArray(); }

        // ---------------- host ----------------

        /// <summary>A friend pressed E: a body next to them, else what lies on their tile. True = the press is used.</summary>
        public static bool FriendLoot(Player p)
        {
            if (!Kits.TryGetValue(p, out var c) || Body.Down(p)) return false;
            var corpse = EncounterState.Enemies.OfType<HumanEnemy>().FirstOrDefault(e => !e.IsAlive() && CombatantUtil.Distance(p, e) <= 1);
            if (corpse != null) { Rt.Reach(p, corpse.X, corpse.Y); if (!Boss.TryWake(p, corpse)) { Boss.Looted(corpse); c.Looting = corpse; } return true; }
            var ground = TerrainMap.GetGroundItemsAt(p.X, p.Y);
            if (ground.Count == 0) return false;
            Rt.Reach(p, p.X, p.Y);
            foreach (var g in ground.ToList()) { p.AddItem(g.Item.Clone()); TerrainMap.GroundItems.Remove(g); }
            Sfx.Play("pickup");
            return true;
        }

        /// <summary>A friend's own character on the host: what it earns is kept on their machine.</summary>
        public static bool Guest(Player p) => Mode == Role.Host && Kits.ContainsKey(p);

        /// <summary>Player.AddItem for a friend. Consumables go on their body here (and come back with the next snapshot); true = the
        /// item is theirs to keep, on their own machine (rounds the host is counting are added here too).</summary>
        public static bool GuestItem(Player p, InventoryItem it)
        {
            if (!Guest(p) || it.Type == "consumable") return false;
            var c = Kits[p];
            if (Mirrored(it)) { Queue(c, w => { w.Write(GiftItem); WriteItem(w, it); }); return false; }   // on both: the host's doors and jobs look for it on their body
            if (it.Type == "ammo") { GiveAmmo(p, c, Ammo.Normalize(p, string.IsNullOrEmpty(it.Key) ? "Standard" : it.Key), System.Math.Max(1, it.Qty)); return true; }
            Queue(c, w => { w.Write(GiftItem); WriteItem(w, it); });
            GameLog.Write($"{p.CharacterName} picked up {it.Name}.");
            return true;
        }

        /// <summary>Keys and oddments (job things, trophies): the friend owns them, and the host's copy of their body carries them too,
        /// because doors and turn-ins look there. Their sheet says which they have; the host says when it takes one.</summary>
        public static bool Mirrored(InventoryItem it) => it.Type == "key" || it.Type == "misc";
        public static void GuestRemove(Player p, string id, int qty) => Queue(Kits[p], w => { w.Write(GiftRemove); w.Write(id); w.Write(qty); });

        public static void GuestXp(Player p, int xp) => Queue(Kits[p], w => { w.Write(GiftXp); w.Write(xp); });

        /// <summary>A friend's kill: the things their rank milestones count (the XP is shared out apart).</summary>
        public static void GuestKill(Player p, ICombatant target)
        {
            int rank = target is HumanEnemy h ? CombatRules.RankIndex(h.Rank) : 0, tier = target is Mutant m && m.Db != null ? m.Db.Tier : 0; bool named = target is Mutant n && n.Named;
            Queue(Kits[p], w => { w.Write(GiftKill); w.Write((byte)System.Math.Max(0, rank)); w.Write((byte)tier); w.Write(named); });
        }

        /// <summary>A job done, for a friend: their count, their XP.</summary>
        public static void GuestQuest(Player p, bool arcDone) => Queue(Kits[p], w => { w.Write(GiftQuest); w.Write(arcDone); });
        public static void GuestRep(Player p, string faction, int delta) => Queue(Kits[p], w => { w.Write(GiftRep); w.Write(faction); w.Write(delta); });
        /// <summary>Their weapon left their hand in the host's world: it has to leave it on their machine too.</summary>
        public static void GuestThrew(Player p, Weapon gun) { var wire = NetWorld.WeaponWire(gun); Queue(Kits[p], w => { w.Write(GiftThrown); w.Write(wire); }); }

        /// <summary>Jobs are shared and live on the host, so its log is what a friend reads.</summary>
        static string QuestText()
        {
            var lines = Story.Objectives.Select(o => "> " + o.text).ToList();
            foreach (var a in Player.Current.ActiveQuests) lines.Add((GameData.QuestDatabase.Find(a.QuestId)?.Hook ?? a.QuestId) + ": " + string.Join(", ", a.DisplayText));
            return lines.Count == 0 ? "No active quests." : string.Join("\n", lines);
        }

        /// <summary>A page too long for one snapshot, in pieces; the gift queue keeps them whole and in order.</summary>
        static void SendText(Carried c, byte which, string text)
        {
            for (int i = 0; i < text.Length; i += 300) { var chunk = text.Substring(i, System.Math.Min(300, text.Length - i)); bool last = i + 300 >= text.Length; Queue(c, w => { w.Write(GiftText); w.Write(which); w.Write(last); w.Write(chunk); }); }
        }

        /// <summary>A friend died: one of their equipped things wears, on their machine.</summary>
        public static void GuestWear(Player p) => Queue(Kits[p], w => w.Write(GiftWear));
        /// <summary>The squad wiped: their armor wears and half their pack falls where they stood - they pick the half, the pack is theirs.</summary>
        public static void GuestWipe(Player p) { int x = p.X, y = p.Y; var zone = TerrainMap.ZoneId; Queue(Kits[p], w => { w.Write(GiftWipe); w.Write(x); w.Write(y); w.Write(zone); }); }

        static void GiveAmmo(Player p, Carried c, string pool, int n)
        {
            if (p.Inventory.AmmoReserve.ContainsKey(pool)) Ammo.Add(p.Inventory, pool, n);
            Queue(c, w => { w.Write(GiftAmmo); w.Write(pool); w.Write(n); });
        }

        static void Queue(Carried c, System.Action<BinaryWriter> write) => c.Gifts.Add(new Gift { Seq = ++c.Seq, Data = Bytes(write) });

        static void RunCommands(Player p, byte[] data)
        {
            if (!Kits.TryGetValue(p, out var c)) return;
            using var r = new BinaryReader(new MemoryStream(data));
            while (r.BaseStream.Position < r.BaseStream.Length)
            {
                byte cmd = r.ReadByte();
                string id = cmd == CmdTake || cmd == CmdTakeAmmo ? r.ReadString() : null;
                var item = cmd == CmdPut || cmd == CmdDrop ? ReadItem(r) : null;
                var body = c.Looting;
                if (cmd == CmdClose) c.Looting = null;
                else if (cmd == CmdLog) SendText(c, TextJobs, QuestText());
                else if (cmd == CmdHire) Companion.Hire(p);
                else if (cmd == CmdDismiss) { if (Companion.Owner == p) Companion.Dismiss(); }
                else if (cmd == CmdWorld) SendText(c, TextWorld, WorldUI.Describe());
                else if (cmd == CmdPack)
                {
                    int x = r.ReadInt32(), y = r.ReadInt32(); var zone = r.ReadString(); var items = new List<InventoryItem>();
                    for (int n = r.ReadByte(); n > 0; n--) items.Add(ReadItem(r));
                    foreach (var it in items) if (it.Type == "consumable") p.RemoveItem(it.Id, System.Math.Max(1, it.Qty));
                    Death.DropPackAt(x, y, zone, items);
                }
                else if (cmd == CmdSearch) { if (!Body.Down(p)) { Rt.Reach(p, p.X, p.Y); if (!AnomalyEngine.TrySearchAnomaly(p)) { ZoneTravel.SearchArea(p); QuestSystem.TryInvestigate(p); } } }
                else if (cmd == CmdRu) { int d = r.ReadInt32(); p.Ru += d; c.Ru += d; }                        // spent or earned on their machine
                else if (cmd == CmdStock) { byte w = r.ReadByte(); var kind = ItemId(w); int d = r.ReadInt32(); if (kind == null) continue; c.Stocked.Add(w); if (d > 0) p.AddItem(Consumable(kind, d)); else p.RemoveItem(kind, -d); }   // bought or sold
                else if (cmd == CmdAmmo) { var pool = r.ReadString(); int d = r.ReadInt32(); if (p.Inventory.AmmoReserve.TryGetValue(pool, out var had)) p.Inventory.AmmoReserve[pool] = System.Math.Max(0, had + d); }
                else if (cmd == CmdDrop) { TakeFromBody(p, item); TerrainMap.DropItem(p.X, p.Y, item); }
                else if (body == null) { if (cmd == CmdPut) { TakeFromBody(p, item); TerrainMap.DropItem(p.X, p.Y, item); } }   // the body is gone: what they put down lies at their feet
                else if (cmd == CmdPut) { TakeFromBody(p, item); item.GridX = -1; body.Inventory.Items.Add(item); Pack.LayOut(body.Inventory.Items, Pack.BodyRows(body.Inventory.Items)); }
                else
                {
                    // first come, first served: only what is still there is given
                    if (cmd == CmdTake && body.Inventory.Items.FirstOrDefault(i => i.Id == id) is InventoryItem it) { body.Inventory.Items.Remove(it); p.AddItem(it); }
                    if (cmd == CmdTakeAll) { foreach (var i in body.Inventory.Items.ToList()) p.AddItem(i); body.Inventory.Items.Clear(); }
                    if (cmd == CmdTakeAll || cmd == CmdTakeAmmo)
                        foreach (var kv in body.Inventory.AmmoReserve.Where(kv => kv.Value > 0 && (cmd == CmdTakeAll || kv.Key == id)).ToList()) { GiveAmmo(p, c, Ammo.Normalize(p, kv.Key), kv.Value); body.Inventory.AmmoReserve.Remove(kv.Key); }
                    if ((cmd == CmdTakeAll || cmd == CmdTakeRu) && body.Ru > 0) { p.Ru += body.Ru; body.Ru = 0; }
                }
            }
        }

        static void TakeFromBody(Player p, InventoryItem item) { if (item?.Type == "consumable") p.RemoveItem(item.Id, System.Math.Max(1, item.Qty)); }

        /// <summary>This friend's gifts still unacked, the body they have open, and what lies near them - as much as fits.</summary>
        static void WriteLoot(BinaryWriter w, Player p, Carried c)
        {
            int room = ItemBytes / System.Math.Max(1, Kits.Count);
            if (p.Ru != c.Ru) { int d = p.Ru - c.Ru; c.Ru = p.Ru; Queue(c, w => { w.Write(GiftRu); w.Write(d); }); }   // money moved on the host: loot, pay, a medic's fee
            var gifts = new List<Gift>(); foreach (var g in c.Gifts) { if (gifts.Count > 0 && g.Data.Length > room) break; gifts.Add(g); room -= g.Data.Length; if (gifts.Count >= 8) break; }
            w.Write((byte)gifts.Count); foreach (var g in gifts) { w.Write(g.Seq); w.Write((ushort)g.Data.Length); w.Write(g.Data); }

            var body = c.Looting;
            if (body != null && (CombatantUtil.Distance(p, body) > 2 || !EncounterState.Enemies.Contains(body) || Body.Down(p))) body = c.Looting = null;
            w.Write(body != null);
            if (body != null)
            {
                w.Write(body.Name ?? ""); w.Write(body.Ru);
                var ammo = body.Inventory.AmmoReserve.Where(kv => kv.Value > 0).Take(4).ToList(); w.Write((byte)ammo.Count); foreach (var kv in ammo) { w.Write(kv.Key); w.Write(kv.Value); }
                var list = new List<byte[]>(); foreach (var it in body.Inventory.Items) { var b = Bytes(x => WriteItem(x, it)); if (b.Length > room && list.Count > 0) break; list.Add(b); room -= b.Length; }   // shortcut: a crowded body shows its first things; the rest appear as these are taken
                w.Write((byte)list.Count); foreach (var b in list) w.Write(b);
            }

            var near = new List<(GroundItem g, byte[] b)>();
            foreach (var g in TerrainMap.GroundItems.Where(g => System.Math.Abs(g.X - p.X) <= 14 && System.Math.Abs(g.Y - p.Y) <= 10).OrderBy(g => System.Math.Abs(g.X - p.X) + System.Math.Abs(g.Y - p.Y)))
            { var b = Bytes(x => { x.Write((short)g.X); x.Write((short)g.Y); WriteItem(x, g.Item); }); if (b.Length > room || near.Count >= 8) break; near.Add((g, b)); room -= b.Length; }
            w.Write((byte)near.Count); foreach (var n in near) w.Write(n.b);
        }

        // ---------------- client ----------------

        public class LootIn
        {
            public List<(int seq, byte[] data)> Gifts = new List<(int, byte[])>();
            public bool Open; public string Name; public int Ru; public List<(string pool, int n)> Ammo = new List<(string, int)>(); public List<InventoryItem> Items = new List<InventoryItem>();
            public List<GroundItem> Ground = new List<GroundItem>();
        }

        static LootIn ReadLoot(BinaryReader r)
        {
            var o = new LootIn();
            for (int n = r.ReadByte(); n > 0; n--) { int seq = r.ReadInt32(); o.Gifts.Add((seq, r.ReadBytes(r.ReadUInt16()))); }
            if (o.Open = r.ReadBoolean())
            {
                o.Name = r.ReadString(); o.Ru = r.ReadInt32();
                for (int n = r.ReadByte(); n > 0; n--) { var pool = r.ReadString(); o.Ammo.Add((pool, r.ReadInt32())); }
                for (int n = r.ReadByte(); n > 0; n--) o.Items.Add(ReadItem(r));
            }
            for (int n = r.ReadByte(); n > 0; n--) { int x = r.ReadInt16(), y = r.ReadInt16(); o.Ground.Add(new GroundItem { X = x, Y = y, Item = ReadItem(r) }); }
            return o;
        }

        static void ApplyLoot(Player p, LootIn o)
        {
            foreach (var (seq, data) in o.Gifts)
            {
                if (seq <= _granted) continue;
                _granted = seq;
                using var r = new BinaryReader(new MemoryStream(data));
                byte kind = r.ReadByte();
                if (kind == GiftItem) { var it = ReadItem(r); p.AddItem(it); Melee.EquipIfEmptyHanded(p, it); }
                else if (kind == GiftQuest) { p.QuestsCompleted++; if (r.ReadBoolean()) p.ArcsFinished++; p.GainXp(Player.QuestXp, "job done"); continue; }
                else if (kind == GiftRep) { var faction = r.ReadString(); p.AdjustReputation(faction, r.ReadInt32()); continue; }
                else if (kind == GiftText)
                {
                    byte which = r.ReadByte(); bool last = r.ReadBoolean(); _text += r.ReadString();
                    if (last) { if (which == TextWorld) WorldUI.Show(_text); else ChoiceUI.Show("QUESTS", _text, new List<string> { "Close" }, _ => { }); _text = ""; }
                    continue;
                }
                else if (kind == GiftRemove) { var id = r.ReadString(); p.RemoveItem(id, r.ReadInt32()); continue; }
                else if (kind == GiftWear) { Death.WearOne(p); p.ApplyArmorModsForPlayer(); continue; }
                else if (kind == GiftWipe) { int x = r.ReadInt32(), y = r.ReadInt32(); DropHalf(p, x, y, r.ReadString()); continue; }
                else if (kind == GiftThrown) { if (NetWorld.WeaponWire(p.EquippedWeapon) == r.ReadUInt16()) { p.EquippedWeapon = null; p.EquippedWeaponCategory = null; p.EquippedWeaponKey = null; } continue; }
                else if (kind == GiftAmmo) { var pool = r.ReadString(); Ammo.Add(p.Inventory, pool, r.ReadInt32()); }
                else if (kind == GiftRu) { int d = r.ReadInt32(); p.Ru += d; _ru += d; }
                else if (kind == GiftXp) { int xp = r.ReadInt32(); if (xp > 0) p.GainXp(xp); else p.LoseXp(-xp); continue; }
                else if (kind == GiftKill)
                {
                    p.MaxNpcRankKilled = System.Math.Max(p.MaxNpcRankKilled, r.ReadByte()); p.MaxMutantTierKilled = System.Math.Max(p.MaxMutantTierKilled, r.ReadByte()); if (r.ReadBoolean()) p.NamedKilled++;
                    p.CheckRankUp(); continue;
                }
                Sfx.Play("pickup");
            }

            TerrainMap.GroundItems.Clear(); TerrainMap.GroundItems.AddRange(o.Ground);   // the host's ground is the only one

            if (!o.Open) { if (LootView != null) { LootView = null; CorpseLootUI.CloseIfOpen(); } return; }
            bool fresh = LootView == null || LootView.Name != o.Name;
            if (fresh) { LootView = new HumanEnemy(o.Name, p.X, p.Y, "Raiders", "Rookie", null, null); LootView.Hp = 0; }
            var had = LootView.Inventory.Items.ToList(); LootView.Inventory.Items.Clear();
            foreach (var it in o.Items) { var was = had.FirstOrDefault(h => h.Id == it.Id); if (was != null) { it.GridX = was.GridX; it.GridY = was.GridY; it.Rot = was.Rot; had.Remove(was); } else it.GridX = -1; LootView.Inventory.Items.Add(it); }
            Pack.LayOut(LootView.Inventory.Items, Pack.BodyRows(LootView.Inventory.Items));
            LootView.Inventory.AmmoReserve.Clear(); foreach (var (pool, n) in o.Ammo) LootView.Inventory.AmmoReserve[pool] = n;
            LootView.Ru = o.Ru;
            if (fresh) CorpseLootUI.Open(LootView);
        }

        static void Command(byte cmd, string id = null, InventoryItem item = null) => _cmds.AddRange(Bytes(w => { w.Write(cmd); if (id != null) w.Write(id); if (item != null) WriteItem(w, item); }));
        static byte[] DrainCommands() { if (_cmds.Count == 0) return null; var a = _cmds.ToArray(); _cmds.Clear(); return a; }

        public static void TakeItem(string id) => Command(CmdTake, id);
        public static void TakeAll() => Command(CmdTakeAll);
        public static void TakeRu() => Command(CmdTakeRu);
        public static void TakeAmmo(string pool) => Command(CmdTakeAmmo, pool);
        public static void PutOnBody(InventoryItem it) => Command(CmdPut, item: it);
        public static void DropOnGround(InventoryItem it) => Command(CmdDrop, item: it);
        public static void CloseLoot() => Command(CmdClose);
        public static void AskQuests() => Command(CmdLog);
        public static void AskWorld() => Command(CmdWorld);
        public static void HireHelp() => Command(CmdHire);
        public static void DismissHelp() => Command(CmdDismiss);
        public static string Partner; public static int PartnerHp; public static bool PartnerMine;   // client: the squad's hired hand, for the shop's Hire tab

        /// <summary>Client, after a wipe: the host's rule, on your own things.</summary>
        static void DropHalf(Player p, int x, int y, string zone)
        {
            if (p.EquippedArmor != null && !ItemCondition.IsBroken(p.EquippedArmorCondition)) { p.EquippedArmorCondition = ItemCondition.Worse(p.EquippedArmorCondition); p.ApplyArmorModsForPlayer(); }
            var lost = p.Inventory.Items.OrderBy(_ => UnityEngine.Random.value).Take(System.Math.Min(255, p.Inventory.Items.Count / 2)).ToList();
            if (lost.Count == 0) return;
            foreach (var it in lost) p.Inventory.Items.Remove(it);
            p.ApplyCarryEffects();
            _cmds.AddRange(Bytes(w => { w.Write(CmdPack); w.Write(x); w.Write(y); w.Write(zone); w.Write((byte)lost.Count); foreach (var it in lost) WriteItem(w, it); }));
        }
        public static void Search() => Command(CmdSearch);

        /// <summary>Client, each tick: money spent or earned here since the last one.</summary>
        static void ReportMoney(Player me) { int d = me.Ru - _ru; if (d == 0) return; _ru = me.Ru; _cmds.AddRange(Bytes(w => { w.Write(CmdRu); w.Write(d); })); }
        /// <summary>Client: a consumable or rounds bought (+) or sold (-); the host counts those for you.</summary>
        public static void Traded(string consumableId, int d) { if (Client && ItemWire(consumableId) is var k && k > 0) _cmds.AddRange(Bytes(w => { w.Write(CmdStock); w.Write(k); w.Write(d); })); }
        public static void TradedRounds(string pool, int d) { if (Client) _cmds.AddRange(Bytes(w => { w.Write(CmdAmmo); w.Write(pool); w.Write(d); })); }
    }
}
