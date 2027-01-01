// RT 7y: the networking test's game side (ACTION_DESIGN "Co-op": the host runs the world, the others send inputs). Everything
// here is plain C# the offline harness checks; the Unity side (sessions, the relay, Netcode messages) is Net/NgoLink.cs, which
// plugs itself in as Net.Link when the packages are installed.
// - Host: a friend who connects gets a Player beside the host (Player.Join, a starting pistol); their Input packets land in
//   Rt.Remote and PlayerController ticks them like the local player; ~20 times a second every client gets a snapshot.
// - Client: sends its Input every frame, runs no world of its own (no clock, no AI, no squads), and puts every player where the
//   host's snapshot says - itself included.
// ponytail: players, and the Sump's eel and its cutscene (EelSump.WriteNet). Other enemies, shots and effects, items, quests, characters travelling with their owner,
// the "everyone at the exit" vote and the host saving everyone's character are the next steps (WORK_LOG RT 7y).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    /// <summary>What the Unity transport does for the game. Net/NgoLink.cs is the real one; the harness uses a fake.</summary>
    public interface INetLink
    {
        void Host(System.Action<string> onCode, System.Action<string> onError);   // gives the join code
        void Join(string code, System.Action onJoined, System.Action<string> onError);
        void Stop();
        ulong LocalId { get; }
        void SendToHost(byte[] data);
        void SendToClients(byte[] data);
    }

    public static partial class Net
    {
        public enum Role { Off, Host, Client }
        public static Role Mode = Role.Off;
        public static INetLink Link;               // null until the Netcode packages are in the project
        public static string Code = "";            // the join code while hosting
        public static string Status = "";          // one line for the co-op panel and the corner of the screen

        public const float SnapshotHz = 20f;
        static float _nextSnapshot;
        static readonly Dictionary<ulong, Player> ByOwner = new Dictionary<ulong, Player>();   // host: who each connection drives; client: mirrors

        public static bool Client => Mode == Role.Client;

        public static void Reset() { Mode = Role.Off; Code = ""; Status = ""; ByOwner.Clear(); Kits.Clear(); ResetLoot(); Partner = null; Clicks.Clear(); UseSent.Clear(); UseGiven.Clear(); Tapped.Clear(); Moves.Clear(); _clientNow = _lastPlaced = 0f; _want = null; GuestId = null; HostCharacter = 0; _sheet = null; _sheetAt = _sheetAgain = _saveAt = 0f; _backedUp = false; _nextSnapshot = 0f; NetWorld.ResetHost(); NetWorld.ResetClient(); TalkBox.Reset(); }

        // ---------------- starting and stopping ----------------

        /// <summary>Host the game you're in: a join code for friends.</summary>
        public static void Host()
        {
            if (Link == null) { Status = "Networking isn't installed (Unity packages missing)."; return; }
            if (Player.Current == null) { Status = "Start or load a game first."; return; }
            Status = "Opening a session...";
            Link.Host(code => { Mode = Role.Host; Code = code; Status = $"Hosting - join code {code}"; GameLog.Write($"Co-op: hosting. Join code: {code}"); },
                      err => { Mode = Role.Off; Status = "Couldn't host: " + err; });
        }

        /// <summary>Join a friend's game by its code. `start` begins a local game for the client to stand in (no saving, no world).</summary>
        public static void Join(string code, System.Action start)
        {
            if (Link == null) { Status = "Networking isn't installed (Unity packages missing)."; return; }
            code = (code ?? "").Trim().ToUpperInvariant();
            if (code.Length == 0) { Status = "Type the host's join code."; return; }
            Status = "Joining " + code + "...";
            Link.Join(code, () => { start?.Invoke(); BecomeClient(); Status = "Joined " + code; GameLog.Write("Co-op: joined the host's game."); },
                      err => { Mode = Role.Off; Status = "Couldn't join: " + err; });
        }

        /// <summary>The client's own game goes quiet: the host's world is the only one.</summary>
        public static void BecomeClient()
        {
            Mode = Role.Client; ByOwner.Clear();
            SaveSystem.CharacterId = SaveSystem.WorldId = null;          // a client never saves the host's world
            EncounterState.Enemies.Clear();
        }

        public static void Leave()
        {
            SaveGuest();
            foreach (var p in ByOwner.Values.ToList()) TalkBox.Drop(p);   // an unanswered turn-in still pays
            Link?.Stop();
            foreach (var p in ByOwner.Values) { Player.All.Remove(p); Rt.Remote.Remove(p); }
            Reset();
        }

        // ---------------- host ----------------

        /// <summary>A friend connected: a body for them next to the host, with a starting pistol.</summary>
        public static Player OnJoin(ulong owner)
        {
            if (Mode != Role.Host || ByOwner.ContainsKey(owner)) return ByOwner.TryGetValue(owner, out var had) ? had : null;
            var host = Player.Current;
            var p = Player.Join();
            var spot = TerrainMap.FindNearestEnterable(host.X + 1, host.Y);
            p.X = spot.x; p.Y = spot.y;
            p.EquipWeapon("sidearm", "PSh18Pchela");
            if (p.EquippedWeapon != null) Ammo.Add(p.Inventory, Ammo.Key(p.EquippedWeapon.Db, "Standard"), 30);
            ByOwner[owner] = p;
            GameLog.Write("Co-op: a friend joined.");
            return p;
        }

        public static void OnLeave(ulong owner)
        {
            if (!ByOwner.TryGetValue(owner, out var p)) return;
            TalkBox.Drop(p); ByOwner.Remove(owner); Player.All.Remove(p); Rt.Remote.Remove(p); Kits.Remove(p); Clicks.Remove(p); UseSent.Remove(p); UseGiven.Remove(p); Tapped.Remove(p);
            GameLog.Write("Co-op: a friend left.");
        }

        /// <summary>An Input packet arrived. Held keys and the stick take the newest; a press (fire, jump, reload) is kept until a
        /// tick has used it, so a press between two host frames is never lost.</summary>
        public const float LoadingGrace = 10f;
        public static void OnInput(ulong owner, byte[] data)
        {
            if (Mode != Role.Host || !ByOwner.TryGetValue(owner, out var p)) return;
            var i = DecodeInput(data);
            if (i.FireDown) { if (!Clicks.TryGetValue(p, out var q)) Clicks[p] = q = new List<(float, (float x, float y)?)>(); q.Add((Time.time, i.Mouse)); }
            if (i.Use) { if (UseSent.Add(p)) Tapped.Add(p); } else UseSent.Remove(p);   // E is sent as held: a short press can be overtaken by its release before the host's next frame
            if (Rt.Remote.TryGetValue(p, out var prev)) { i.FireDown |= prev.FireDown; i.Fire2Down |= prev.Fire2Down; i.Parry |= prev.Parry; i.Throw |= prev.Throw; i.Jump |= prev.Jump; i.Reload |= prev.Reload; i.Ping |= prev.Ping; i.BulletTime |= prev.BulletTime; i.Mode |= prev.Mode; if (i.Quick == 0) i.Quick = prev.Quick; if (i.Item == 0) i.Item = prev.Item; if (i.Order == 0) i.Order = prev.Order; if (i.Pick1 == 0) { i.Pick1 = prev.Pick1; i.PickSeq = prev.PickSeq; } }
            if (i.Kit != null) { if (i.Sheet != null) ApplySheet(p, i.Sheet); ApplyKit(p, i.Kit); p.FlashlightOn = !i.Dark; Kits[p].Gifts.RemoveAll(g => g.Seq <= i.Ack); if (i.Cmds != null) RunCommands(p, i.Cmds); ApplyStock(p, i.Stock); }   // commands first: a kind just bought must not be seeded from the stock too
            Rt.Remote[p] = i; Rt.Of(p).LoadingUntil = i.Loading ? Time.time + LoadingGrace : -1f;   // 2026-12-22: a friend building a map sends this every frame, but one blocking step (the ground paint) can run seconds on a slow PC: if they vanish, it lapses after LoadingGrace
            p.EquippedArmor = NetWorld.ArmorFromWire(i.ArmorIx); p.PhysDR = i.Phys / 200f; p.AnomDR = i.Anom / 200f;   // 2026-12-15: the host's body of a friend wears the friend's armor (head gear by its name, DR as the friend computes it with mods and condition)
        }

        // host: what each friend last said they carry, and the guns made for them (kept, so switching back is never a free reload)
        class Carried { public int Ru; public HumanEnemy Looting; public readonly List<Gift> Gifts = new List<Gift>(); public int Seq; public readonly HashSet<byte> Stocked = new HashSet<byte>(); public Rt.KitGun?[] Said = new Rt.KitGun?[3]; public readonly Dictionary<(bool off, WeaponDef db), Weapon> Guns = new Dictionary<(bool, WeaponDef), Weapon>(); }
        static readonly Dictionary<Player, Carried> Kits = new Dictionary<Player, Carried>();

        /// <summary>A friend's weapons, put on the host's body of them - only when what they report changes, so a thrown blade or a
        /// mounted gun on the host isn't undone by the next packet.
        /// shortcut: upgrades, wear and a throw don't travel back and forth; send them when characters travel with their owner.</summary>
        static void ApplyKit(Player p, Rt.KitGun[] kit)
        {
            if (!Kits.TryGetValue(p, out var c)) { Kits[p] = c = new Carried(); p.EquippedWeapon = p.OffhandWeapon = p.MeleeWeapon = null; p.Inventory.AmmoReserve.Clear(); p.Ru = 0; }   // the join stand-in pistol goes: from here it is their own gear and rounds
            for (int slot = 0; slot < 3; slot++)
            {
                var k = kit[slot]; var said = c.Said[slot];
                if (said is Rt.KitGun o && o.Gun == k.Gun && o.Load == k.Load && o.Fit == k.Fit && o.Cond == k.Cond && o.Ups == k.Ups) continue;
                if (slot == 0 && Emplacement.IsMounted(p)) continue;
                c.Said[slot] = k;
                var have = slot == 0 ? p.EquippedWeapon : slot == 1 ? p.OffhandWeapon : p.MeleeWeapon;
                if (have?.Db != null) c.Guns[(slot == 1, have.Db)] = have;
                var id = NetWorld.WeaponKey(k.Gun);
                var db = id is (string cat0, string key0) ? WeaponDatabase.Get(cat0, key0) : null;
                Weapon w = null;
                if (db != null)
                {
                    bool fresh = !c.Guns.TryGetValue((slot == 1, db), out w);
                    if (fresh) c.Guns[(slot == 1, db)] = w = p.MakeWeapon(id.Value.cat, id.Value.key);
                    w.Condition = Conditions[Mathf.Min(k.Cond, Conditions.Length - 1)]; w.Upgrades = UpsFrom(k.Ups); w.ApplyUpgrades();
                    var loads = Ammo.Kinds(db);
                    string load = k.Load < loads.Count ? loads[k.Load] : "Standard";
                    bool gun = !CombatRules.IsMelee(w);
                    string pool = Ammo.Key(db, load);
                    if (gun && !p.Inventory.AmmoReserve.ContainsKey(pool)) p.Inventory.AmmoReserve[pool] = k.Reserve;   // first time only: the host counts their rounds from here
                    if (fresh) { w.CurrentAmmoType = load; w.CurrentMagazine = gun ? Mathf.Min(k.Mag, w.MagCapacity) : 1; }
                    else if (gun && load != w.CurrentAmmoType) { Ammo.Add(p.Inventory, Ammo.Key(db, w.CurrentAmmoType), w.CurrentMagazine); w.CurrentMagazine = 0; w.CurrentAmmoType = load; w.Reload(); }   // Q, as Player.CycleAmmoType
                    w.Optic = Optics.FromWire(Optics.WireOptic(k.Fit)); w.Under = Optics.FromWire(Optics.WireUnder(k.Fit));
                }
                if (slot == 0) { p.EquippedWeapon = w; p.EquippedWeaponCategory = w == null ? null : id.Value.cat; p.EquippedWeaponKey = w == null ? null : id.Value.key; }
                else if (slot == 1) { p.OffhandWeapon = w; p.OffhandKey = w == null ? null : id.Value.key; }
                else { p.MeleeWeapon = w; p.MeleeKey = w == null ? null : id.Value.key; }
                p.ApplyCarryEffects();
            }
        }

        static readonly string[] Conditions = { ItemCondition.Working, ItemCondition.Dirty, ItemCondition.Damaged, ItemCondition.Broken };
        static byte UpsWire(Weapon w) { int bits = 0, i = 0; foreach (var k in Upgrades.Weapon.Keys) { if (w?.Upgrades != null && w.Upgrades.Contains(k)) bits |= 1 << i; i++; } return (byte)bits; }
        static List<string> UpsFrom(byte bits) => Upgrades.Weapon.Keys.Where((k, i) => (bits & 1 << i) != 0).ToList();

        /// <summary>Client: what you carry, for the host.</summary>
        public static Rt.KitGun[] KitOf(Player p)
        {
            Rt.KitGun One(Weapon w) => new Rt.KitGun
            {
                Gun = NetWorld.WeaponWire(w), Fit = Optics.WireFit(w), Cond = (byte)Mathf.Max(0, System.Array.IndexOf(Conditions, w?.Condition)), Ups = UpsWire(w), Mag = (ushort)Mathf.Clamp(w?.CurrentMagazine ?? 0, 0, 65535),
                Load = (byte)Mathf.Max(0, w?.Db == null ? 0 : Ammo.Kinds(w.Db).IndexOf(w.CurrentAmmoType)),
                Reserve = (ushort)Mathf.Clamp(w?.Db == null ? 0 : Ammo.Get(p.Inventory, Ammo.Key(w.Db, w.CurrentAmmoType)), 0, 65535),
            };
            return new[] { One(p.EquippedWeapon), One(p.Gunslinging ? p.OffhandWeapon : null), One(p.MeleeWeapon) };
        }

        // ---------------- consumables and what only the owner sees ----------------

        static string[] _items;
        static string[] Items => _items ??= ConsumableDatabase.All.Keys.OrderBy(k => k, System.StringComparer.Ordinal).ToArray();
        public static byte ItemWire(string id) => id == null ? (byte)0 : (byte)(System.Array.IndexOf(Items, id) + 1);
        public static string ItemId(int w) => w > 0 && w <= Items.Length ? Items[w - 1] : null;
        static string _want;
        public static void WantUse(string id) => _want = id;

        static byte[] StockOf(Player p)
        {
            var l = new List<byte>();
            foreach (var g in p.Inventory.Items.Where(x => x.Type == "consumable").GroupBy(x => x.Id))
                if (ItemWire(g.Key) is var w && w > 0) { l.Add(w); l.Add((byte)Mathf.Min(255, g.Sum(x => x.Qty))); }
            return l.ToArray();
        }

        static InventoryItem Consumable(string id, int qty)
        {
            var d = ShopDatabase.Items.FirstOrDefault(i => i.Type == "consumable" && i.Id == id);
            return new InventoryItem { Id = id, Name = d?.Name ?? ConsumableDatabase.All[id].Name, WeightKg = d?.WeightKg ?? 0.2f, Qty = qty, Type = "consumable", Price = d?.Price };
        }

        /// <summary>Host: a friend's consumables, taken once per kind; from then on the host counts them.</summary>
        static void ApplyStock(Player p, byte[] stock)
        {
            var c = Kits[p];
            for (int i = 0; stock != null && i + 1 < stock.Length; i += 2)
                if (ItemId(stock[i]) is string id && c.Stocked.Add(stock[i]) && !p.Inventory.Items.Any(x => x.Id == id)) p.AddItem(Consumable(id, stock[i + 1]));
        }

        /// <summary>What the host keeps for a friend and only that friend's screen needs: rounds, stamina, what's in the hand, wounds, consumables.</summary>
        public class Own { public string Partner; public ushort PartnerHp; public bool PartnerMine; public ushort Mag, Reserve, Mag2; public byte Load, Flags, Stamina, Focus, Armed, Broken, Fractured; public byte[] Parts, Stock; public LootIn Loot; }

        static void WriteOwn(BinaryWriter w, Player p)
        {
            var st = Rt.Of(p); var g = p.EquippedWeapon; var off = p.Gunslinging ? p.OffhandWeapon : null; var bs = Body.Of(p);
            bool gun = g?.Db != null && !CombatRules.IsMelee(g);
            w.Write((ushort)Mathf.Clamp(g?.CurrentMagazine ?? 0, 0, 65535));
            w.Write((ushort)Mathf.Clamp(gun ? Ammo.Get(p.Inventory, Ammo.Key(g.Db, g.CurrentAmmoType)) : 0, 0, 65535));
            w.Write((ushort)Mathf.Clamp(off?.CurrentMagazine ?? 0, 0, 65535));
            w.Write((byte)Mathf.Max(0, gun ? Ammo.Kinds(g.Db).IndexOf(g.CurrentAmmoType) : 0));
            w.Write((byte)((g != null && g.IsJammed ? 1 : 0) | (off != null && off.IsJammed ? 2 : 0) | st.FireMode << 2));
            w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(st.Stamina / Rt.StaminaMax * 255f), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(st.Focus / Rt.FocusMax * 255f), 0, 255));
            w.Write(ItemWire(p.ArmedThrowable));
            int broken = 0, fract = 0;
            for (int i = 0; i < Body.Parts.Length; i++) { if (bs.Broken.Contains(Body.Parts[i])) broken |= 1 << i; if (bs.Fractured.Contains(Body.Parts[i])) fract |= 1 << i; }
            w.Write((byte)broken); w.Write((byte)fract);
            foreach (var part in Body.Parts) w.Write((byte)Mathf.Clamp(Mathf.CeilToInt(Body.Pct(p, part) * 255f), 0, 255));
            var stock = StockOf(p); w.Write((byte)stock.Length); w.Write(stock);
            w.Write(Companion.Alive ? Companion.Current.Name : ""); w.Write((ushort)(Companion.Alive ? Mathf.Clamp(Companion.Current.Hp, 0, 65535) : 0)); w.Write(Companion.Owner == p);
            WriteLoot(w, p, Kits[p]);
        }

        static Own ReadOwn(BinaryReader r) => new Own { Mag = r.ReadUInt16(), Reserve = r.ReadUInt16(), Mag2 = r.ReadUInt16(), Load = r.ReadByte(), Flags = r.ReadByte(), Stamina = r.ReadByte(), Focus = r.ReadByte(),
            Armed = r.ReadByte(), Broken = r.ReadByte(), Fractured = r.ReadByte(), Parts = r.ReadBytes(6), Stock = r.ReadBytes(r.ReadByte()), Partner = r.ReadString(), PartnerHp = r.ReadUInt16(), PartnerMine = r.ReadBoolean(), Loot = ReadLoot(r) };

        /// <summary>Client: put it on yourself. Rounds only when the host is talking about the gun and load in your hand.</summary>
        static void ApplyOwn(Player p, PlayerEntry e)
        {
            var o = e.Own; Partner = o.Partner.Length == 0 ? null : o.Partner; PartnerHp = o.PartnerHp; PartnerMine = o.PartnerMine;
            ApplyLoot(p, o.Loot);   // gifts first: the host's counts below include them
            var st = Rt.Of(p); var g = p.EquippedWeapon; var off = p.OffhandWeapon;
            if (g?.Db != null && !CombatRules.IsMelee(g) && e.Gun == NetWorld.WeaponWire(g) && Mathf.Max(0, Ammo.Kinds(g.Db).IndexOf(g.CurrentAmmoType)) == o.Load)
            { g.CurrentMagazine = o.Mag; p.Inventory.AmmoReserve[Ammo.Key(g.Db, g.CurrentAmmoType)] = o.Reserve; g.IsJammed = (o.Flags & 1) != 0; }
            if (off != null && e.Gun2 == NetWorld.WeaponWire(off)) { off.CurrentMagazine = o.Mag2; off.IsJammed = (o.Flags & 2) != 0; }
            st.FireMode = o.Flags >> 2; st.Stamina = o.Stamina / 255f * Rt.StaminaMax; st.Focus = o.Focus / 255f * Rt.FocusMax;
            p.ArmedThrowable = ItemId(o.Armed);
            var bs = Body.Of(p); bs.Broken.Clear(); bs.Fractured.Clear();
            for (int i = 0; i < Body.Parts.Length; i++)
            {
                if ((o.Broken & 1 << i) != 0) bs.Broken.Add(Body.Parts[i]); if ((o.Fractured & 1 << i) != 0) bs.Fractured.Add(Body.Parts[i]);
                bs.Hp[Body.Parts[i]] = o.Parts[i] / 255f * Body.PartMax(p, Body.Parts[i]);
            }
            var have = new Dictionary<string, int>(); for (int i = 0; i + 1 < o.Stock.Length; i += 2) if (ItemId(o.Stock[i]) is string id) have[id] = o.Stock[i + 1];
            foreach (var it in p.Inventory.Items.Where(x => x.Type == "consumable").ToList())
                if (have.TryGetValue(it.Id, out var n) && n > 0) { it.Qty = n; have[it.Id] = 0; } else p.Inventory.Items.Remove(it);   // (two stacks of a kind become one)
            foreach (var kv in have) if (kv.Value > 0) p.Inventory.Items.Add(Consumable(kv.Key, kv.Value));
        }

        // ---------------- whose character: the friend's own, from and to their own machine (ACTION_DESIGN co-op rules) ----------------

        public const float SaveEvery = 60f;
        public static string GuestId;                  // client: the character file on this machine that the body in the host's game is
        public static uint HostCharacter;              // client: a mark of the host's own character (two windows on one PC share the saves)
        static byte[] _sheet; static float _sheetAt, _sheetAgain, _saveAt; static bool _backedUp;

        /// <summary>Client, right after the join: your last played character. None yet = the new game just started is one.
        /// ponytail: no list to pick from yet (asked Yan).</summary>
        public static void TakeCharacter(System.Action<bool> newGame)
        {
            var last = SaveSystem.Slots().FirstOrDefault();
            var had = last == null ? null : SaveSystem.ReadCharacter(last.CharacterId);
            newGame(had?.Player == null);                                       // saved (a fresh character) only when there is none
            if (had?.Player == null) { GuestId = SaveSystem.CharacterId; return; }
            var spot = Player.Current;
            var d = had.Player; d.Companion = null; d.HoundForm = null; d.X = spot?.X ?? d.X; d.Y = spot?.Y ?? d.Y;   // (they stay in your own game)
            new Player(); Player.Current.ApplyLoadedData(d); Player.Current.CharacterName = had.Name;
            GuestId = had.Id;
        }

        public static void SaveGuest()
        {
            if (Mode != Role.Client || GuestId == null) return;
            var me = Player.Current; bool drawn = me != null && me.MeleeDrawn; if (drawn) me.UndrawMelee();   // the file holds gun and blade each in its own slot
            if (SaveSystem.SaveGuest(GuestId, me, !_backedUp)) _backedUp = true;
            if (drawn) me.DrawMelee();
        }

        public static uint Mark(string id) { if (id == null) return 0; uint h = 2166136261; foreach (var ch in id) h = (h ^ ch) * 16777619; return h; }

        /// <summary>What the host needs to know about the character beyond what is in their hands.</summary>
        public static byte[] SheetOf(Player p)
        {
            using var ms = new MemoryStream(); using var w = new BinaryWriter(ms);
            w.Write(p.CharacterName ?? ""); w.Write(p.Stats.S); w.Write(p.Stats.P); w.Write(p.Stats.A); w.Write(p.Stats.I);
            w.Write(p.Past ?? ""); w.Write(p.Rank ?? ""); w.Write(p.BonusMaxHp);
            w.Write((byte)p.ActivePerks.Count); foreach (var k in p.ActivePerks) w.Write(k);
            w.Write(p.Inventory.Backpack ?? ""); w.Write(p.ArmorMods.SlotA ?? ""); w.Write(p.ArmorMods.SlotB ?? "");
            w.Write((byte)p.ArtifactSlots.Length); foreach (var a in p.ArtifactSlots) w.Write(a ?? "");
            w.Write(Upgrades.Join(p.EquippedArmorUpgrades) ?? "");
            var kept = p.Inventory.Items.Where(Mirrored).Take(40).ToList(); w.Write((byte)kept.Count); foreach (var it in kept) WriteItem(w, it);
            w.Flush(); return ms.ToArray();
        }

        static void ApplySheet(Player p, byte[] data)
        {
            using var r = new BinaryReader(new MemoryStream(data));
            string Text() { var t = r.ReadString(); return t.Length == 0 ? null : t; }
            bool full = p.PermHP >= p.MaxHp;
            p.CharacterName = SaveSystem.CleanName(r.ReadString()); p.Stats.S = r.ReadInt32(); p.Stats.P = r.ReadInt32(); p.Stats.A = r.ReadInt32(); p.Stats.I = r.ReadInt32();
            p.Past = Backgrounds.Valid(Text()); p.Rank = Text() ?? "Rookie"; p.BonusMaxHp = r.ReadInt32();
            p.ActivePerks.Clear(); for (int i = r.ReadByte(); i > 0; i--) p.ActivePerks.Add(r.ReadString());
            p.Inventory.Backpack = Text(); p.ArmorMods.SlotA = Text(); p.ArmorMods.SlotB = Text();
            int n = r.ReadByte(); for (int i = 0; i < n; i++) { var a = Text(); if (i < p.ArtifactSlots.Length) p.ArtifactSlots[i] = a; }
            p.EquippedArmorUpgrades = Upgrades.Parse(Text());
            p.Inventory.Items.RemoveAll(Mirrored); for (int i = r.ReadByte(); i > 0; i--) p.Inventory.Items.Add(ReadItem(r));
            p.ApplyArtifactStatBonuses(); p.ApplyCarryEffects();
            if (full) p.PermHP = p.MaxHp; else p.PermHP = System.Math.Min(p.PermHP, p.MaxHp);
        }

        /// <summary>The sheet, when there is news in it (looked at once a second, and repeated every ten in case the host was not ready).</summary>
        static byte[] SheetDue(Player p, float now)
        {
            if (now < _sheetAt) return null;
            _sheetAt = now + 1f;
            var s = SheetOf(p);
            if (_sheet != null && now < _sheetAgain && _sheet.SequenceEqual(s)) return null;
            _sheet = s; _sheetAgain = now + 10f;
            return s;
        }

        /// <summary>The input a joined player's tick uses; its presses are spent.</summary>
        public static Rt.Input TakeInput(Player p)
        {
            if (!Rt.Remote.TryGetValue(p, out var i)) return default;
            var held = i; held.FireDown = held.Fire2Down = held.Parry = held.Throw = held.BulletTime = held.Jump = held.Reload = held.Ping = held.Mode = false; held.Quick = 0; held.Item = 0; held.Pick1 = 0; held.Order = 0;
            Rt.Remote[p] = held;
            Trigger(p, ref i);
            if (Tapped.Contains(p))
            {
                if (UseGiven.Contains(p)) i.Use = false;              // let go and pressed again since the last frame: one frame up, so the new press is seen
                else { i.Use = true; Tapped.Remove(p); }
            }
            if (i.Use) UseGiven.Add(p); else UseGiven.Remove(p);
            return i;
        }

        /// <summary>Host: clicks sent apart can arrive together, and the gun takes one a shot. Each waits (up to ClickWait) for the gun,
        /// aimed where it was clicked.</summary>
        static readonly HashSet<Player> UseSent = new HashSet<Player>(), UseGiven = new HashSet<Player>(), Tapped = new HashSet<Player>();   // E: down in the last packet / in the last frame's input / pressed and not yet given
        static readonly Dictionary<Player, List<(float at, (float x, float y)? mouse)>> Clicks = new Dictionary<Player, List<(float, (float x, float y)?)>>();
        const float ClickWait = 0.4f;
        static void Trigger(Player p, ref Rt.Input i)
        {
            if (!Clicks.TryGetValue(p, out var q)) return;
            var w = p.EquippedWeapon;
            if (w == null || CombatRules.IsMelee(w) || p.ArmedThrowable != null) { q.Clear(); return; }   // a blade or a grenade: the press as it came
            q.RemoveAll(c => Time.time - c.at > ClickWait);
            i.FireDown = false;
            var aim = Gunplay.AimOf(p);
            if (q.Count == 0 || Time.time < aim.NextShot || aim.ReloadUntil >= 0f && aim.Loading <= 0) return;
            i.FireDown = true; i.Mouse = q[0].mouse ?? i.Mouse; q.RemoveAt(0);
        }

        /// <summary>Client: the player a connection id stands for (you, or a mirror of someone else); null when unknown.</summary>
        public static Player PlayerOf(ulong owner) { if (owner == (Link?.LocalId ?? ulong.MaxValue)) return Player.Current; return ByOwner.TryGetValue(owner, out var p) ? p : null; }
        public static ulong OwnerOf(Player p) => p == Player.Current ? 0UL : ByOwner.FirstOrDefault(kv => kv.Value == p).Key;

        // ---------------- every frame (PlayerController) ----------------

        public static void Tick(float now, Rt.Input mine)
        {
            if (Link == null) return;
            if (Mode == Role.Client) { Glide(now); var pk = TalkBox.ClientPick(); mine.PickSeq = (byte)pk.seq; mine.Pick1 = (byte)pk.pick1; var me = Player.Current; if (me != null) { if (mine.Quick > 0) { _want ??= me.QuickId(mine.Quick - 1); mine.Quick = 0; } mine.Item = ItemWire(_want); _want = null; mine.Stock = StockOf(me); mine.Dark = !me.FlashlightOn; mine.Kit = KitOf(me); mine.Ack = _granted; ReportMoney(me); mine.Cmds = DrainCommands(); mine.Sheet = SheetDue(me, now); if (now >= _saveAt) { if (_saveAt > 0f) SaveGuest(); _saveAt = now + SaveEvery; } mine.ArmorIx = NetWorld.ArmorWire(me.EquippedArmor); mine.Phys = (byte)Mathf.Clamp(me.PhysDR * 200f, 0, 255); mine.Anom = (byte)Mathf.Clamp(me.AnomDR * 200f, 0, 255); } Link.SendToHost(EncodeInput(mine)); }
            else if (Mode == Role.Host && now >= _nextSnapshot) { _nextSnapshot = now + 1f / SnapshotHz; Link.SendToClients(EncodeSnapshot()); }
        }

        // ---------------- client: smooth between snapshots ----------------

        class Move { public float Fx, Fy, Tx, Ty, At, Over; }
        static readonly Dictionary<Player, Move> Moves = new Dictionary<Player, Move>();
        static float _clientNow, _lastPlaced;

        /// <summary>A snapshot's place for a player: the tile is the host's at once (the rules read it), the picture walks there
        /// over the time the next snapshot takes. shortcut: this smooths, it does not predict - your own body still answers
        /// a key only after the round trip; prediction if that feels heavy on a real connection.</summary>
        static void Place(Player p, PlayerEntry e)
        {
            var (ox, oy) = Rt.Offset(p); float fx = p.X + ox, fy = p.Y + oy, tx = e.X + e.Ox, ty = e.Y + e.Oy;
            p.X = e.X; p.Y = e.Y;
            if (!Moves.TryGetValue(p, out var m) || Mathf.Abs(tx - fx) + Mathf.Abs(ty - fy) > 2f) { Moves[p] = new Move { Fx = tx, Fy = ty, Tx = tx, Ty = ty }; Rt.SetOffset(p, e.Ox, e.Oy); return; }   // new, or moved too far to walk: there at once
            m.Fx = fx; m.Fy = fy; m.Tx = tx; m.Ty = ty; m.At = _clientNow; m.Over = Mathf.Clamp(_clientNow - _lastPlaced, 1f / SnapshotHz, 0.2f);
            Rt.SetOffset(p, fx - e.X, fy - e.Y);
        }

        /// <summary>Client, every frame.</summary>
        static void Glide(float now)
        {
            _clientNow = now;
            foreach (var kv in Moves)
            {
                var m = kv.Value; if (m.Over <= 0f) continue;
                float t = Mathf.Clamp01((now - m.At) / m.Over);
                Rt.SetOffset(kv.Key, Mathf.Lerp(m.Fx, m.Tx, t) - kv.Key.X, Mathf.Lerp(m.Fy, m.Ty, t) - kv.Key.Y);
            }
        }

        // ---------------- client ----------------

        /// <summary>Put every player where the host says. New friends get a mirror; ones who left go.</summary>
        public static void OnSnapshot(byte[] data)
        {
            if (Mode != Role.Client || Player.Current == null) return;
            var s = DecodeSnapshot(data);
            bool skin = s.Blender != WorldArt.Blender; WorldArt.Blender = s.Blender; LiveMutants.On = s.Live; LiveMutants.Gallop = s.Gallop; LiveGaunt.On = s.Posed; LiveGaunt.Climbs = s.Climbs; LiveMaw.On = s.Maw; LiveProwler.Veil = s.Veil; LiveProwler.Dread = s.Dread; LiveElder.On = s.Elder; LivePallidElder.On = s.PallidElder; LiveEel.On = s.Eel; LiveOrderly.On = s.Orderly; LiveSpecimen.On = s.Specimen;   // the host's look: a friend sees the same version
            MacroState.Current.Day = s.Day;   // before the map is built: its scattered containers are rolled by map and week (Stashes.Roll), so a friend on another day stood among other ones
            if (!string.IsNullOrEmpty(s.Map) && (s.Map != TerrainMap.ZoneId || skin)) { ZoneTravel.EnterZone(s.Map); EncounterState.Enemies.Clear(); NetWorld.ResetClient(); BrainBoss.NetRestore(); }
            HostCharacter = s.Host;
            if (GuestId != null && Mark(GuestId) == s.Host) { GuestId = null; GameLog.Write("Co-op: that character is the host's own, so nothing is saved here."); }
            MacroState.Current.Hour = s.Hour; Atmosphere.Current = (Weather)s.Weather;   // 2026-12-10 (review B2): the host's weather (fog/storm/rain change the light, the flashlight and sight)
            var seen = new HashSet<ulong>();
            ulong me = Link?.LocalId ?? ulong.MaxValue;
            foreach (var e in s.Players)
            {
                Player p;
                if (e.Owner == me) p = Player.Current;
                else if (!ByOwner.TryGetValue(e.Owner, out p)) ByOwner[e.Owner] = p = Player.Join();
                seen.Add(e.Owner);
                Place(p, e);
                p.Hp = e.Hp;
                { var bs = Body.Of(p); bs.Down = e.Down; bs.BleedOut = e.BleedOut; bs.ConcussedUntil = e.Concuss > 0 ? Time.time + e.Concuss / 10f : -1f; }   // 2026-12-10 (review B1/B6): downed, the bleed-out left and a concussion, for the drawing and the HUD (the host decides them)
                var st = Rt.Of(p); float now = Time.time;
                { var act = (Rt.Act)e.Act; st.WireAct = act; st.WireActT = e.ActT / 255f; st.WireActDeg = e.ActDeg == 0 ? float.NaN : (e.ActDeg - 1) * 360f / 255f; st.WireActAt = now; p.Sneaking = e.Sneak; if (act != Rt.Act.Vault) st.VaultFrom = -1f; else if (!st.Vaulting) { st.VaultLen = Rt.VaultTime; st.VaultFrom = now - st.WireActT * Rt.VaultTime; } }      // 2026-12-26: friends use items, throw, search, revive and vault (with the hop) for everyone to see
                SuitPose.Apply(p, e.Swing, e.SwingMove, e.SwingAge);                       // 2026-12-26: everybody's swings (the host runs them)
                st.Aiming = e.Aiming; GameCore.Shield.FromWire(st, e.Shield); if (p != Player.Current) p.FlashlightOn = e.Flash;   // yours is yours (U); friends' come with the snapshot
                if (e.HasAim && p != Player.Current) st.AimAt = (e.AimX, e.AimY);   // your own gun follows your own mouse
                st.DiveUntil = e.DiveT >= 0f ? now + Rt.DiveTime - e.DiveT : -1f;
                st.ProneUntil = now + e.ProneLeft; st.RollUntil = e.RollLeft > 0f ? now + e.RollLeft : -1f; st.DiveX = e.DiveX; st.DiveY = e.DiveY;
                if (p != Player.Current) { p.EquippedWeapon = NetWorld.WeaponFromWire(p, e.Gun, p.EquippedWeapon); p.OffhandWeapon = NetWorld.WeaponFromWire(p, e.Gun2, p.OffhandWeapon); p.EquippedArmor = NetWorld.ArmorFromWire(e.Armor); }
                if (p == Player.Current && e.Own != null) ApplyOwn(p, e);
                if (p != Player.Current && p.EquippedWeapon != null) { p.EquippedWeapon.Optic = Optics.FromWire(Optics.WireOptic(e.Fit)); p.EquippedWeapon.Under = Optics.FromWire(Optics.WireUnder(e.Fit)); }   // their scope and laser show on their gun
            }
            _lastPlaced = _clientNow;
            foreach (var gone in ByOwner.Keys.Where(k => !seen.Contains(k)).ToList()) { Moves.Remove(ByOwner[gone]); Player.All.Remove(ByOwner[gone]); ByOwner.Remove(gone); }
            NetWorld.Apply(s.World);                                                       // the clock, lines, numbers, effects and the other enemies
        }

        // ---------------- the wire format ----------------

        public static byte[] EncodeInput(Rt.Input i)
        {
            using var ms = new MemoryStream(); using var w = new BinaryWriter(ms);
            w.Write(i.X); w.Write(i.Y);
            int bits = (i.Sneak ? 1 : 0) | (i.Sprint ? 2 : 0) | (i.Aim ? 4 : 0) | (i.Fire ? 8 : 0) | (i.FireDown ? 16 : 0) | (i.Jump ? 32 : 0)
                     | (i.Reload ? 64 : 0) | (i.Use ? 128 : 0) | (i.Mouse.HasValue ? 256 : 0) | (i.Fire2Down ? 512 : 0) | (i.Parry ? 1024 : 0) | (i.BulletTime ? 2048 : 0) | (i.Mode ? 4096 : 0) | (i.Throw ? 8192 : 0) | (i.Skip ? 16384 : 0) | (i.Ping ? 32768 : 0);
            w.Write(unchecked((short)bits));
            if (i.Mouse.HasValue) { w.Write(i.Mouse.Value.x); w.Write(i.Mouse.Value.y); }
            w.Write(i.PickSeq); w.Write(i.Pick1); w.Write(i.ArmorIx); w.Write(i.Phys); w.Write(i.Anom); w.Write(i.Order); w.Write((byte)i.Quick); w.Write((byte)(i.Loading ? 1 : 0));
            if (i.Kit != null) foreach (var g in i.Kit) { w.Write(g.Gun); w.Write(g.Load); w.Write(g.Fit); w.Write(g.Cond); w.Write(g.Ups); w.Write(g.Mag); w.Write(g.Reserve); }
            if (i.Kit != null) { w.Write(i.Dark); w.Write(i.Item); w.Write((byte)(i.Stock?.Length ?? 0)); if (i.Stock != null) w.Write(i.Stock); w.Write((ushort)(i.Sheet?.Length ?? 0)); if (i.Sheet != null) w.Write(i.Sheet); w.Write(i.Ack); w.Write((ushort)(i.Cmds?.Length ?? 0)); if (i.Cmds != null) w.Write(i.Cmds); }
            return ms.ToArray();
        }

        public static Rt.Input DecodeInput(byte[] data)
        {
            using var r = new BinaryReader(new MemoryStream(data));
            var i = new Rt.Input { X = r.ReadSingle(), Y = r.ReadSingle() };
            int b = r.ReadInt16();
            i.Sneak = (b & 1) != 0; i.Sprint = (b & 2) != 0; i.Aim = (b & 4) != 0; i.Fire = (b & 8) != 0; i.FireDown = (b & 16) != 0;
            i.Jump = (b & 32) != 0; i.Reload = (b & 64) != 0; i.Use = (b & 128) != 0; i.Fire2Down = (b & 512) != 0; i.Parry = (b & 1024) != 0; i.BulletTime = (b & 2048) != 0; i.Mode = (b & 4096) != 0; i.Throw = (b & 8192) != 0; i.Skip = (b & 16384) != 0; i.Ping = (b & 32768) != 0;
            if ((b & 256) != 0) i.Mouse = (r.ReadSingle(), r.ReadSingle());
            i.PickSeq = r.ReadByte(); i.Pick1 = r.ReadByte(); i.ArmorIx = r.ReadUInt16(); i.Phys = r.ReadByte(); i.Anom = r.ReadByte();
            if (r.BaseStream.Position < r.BaseStream.Length) i.Order = r.ReadByte();   // 2026-12-18: the squad wheel's pick
            if (r.BaseStream.Position < r.BaseStream.Length) i.Quick = r.ReadByte();
            if (r.BaseStream.Position < r.BaseStream.Length) i.Loading = r.ReadByte() != 0;
            if (r.BaseStream.Position < r.BaseStream.Length) { i.Kit = new Rt.KitGun[3]; for (int k = 0; k < 3; k++) i.Kit[k] = new Rt.KitGun { Gun = r.ReadUInt16(), Load = r.ReadByte(), Fit = r.ReadByte(), Cond = r.ReadByte(), Ups = r.ReadByte(), Mag = r.ReadUInt16(), Reserve = r.ReadUInt16() }; i.Dark = r.ReadBoolean(); i.Item = r.ReadByte(); i.Stock = r.ReadBytes(r.ReadByte()); int sheet = r.ReadUInt16(); if (sheet > 0) i.Sheet = r.ReadBytes(sheet); i.Ack = r.ReadInt32(); int cmds = r.ReadUInt16(); if (cmds > 0) i.Cmds = r.ReadBytes(cmds); }
            return i;
        }

        public class PlayerEntry { public ulong Owner; public ushort Armor; public int X, Y, Hp; public float Ox, Oy; public bool Aiming; public bool Flash = true; public byte Shield; public bool Down; public byte BleedOut, Concuss; public byte Swing, SwingMove, SwingAge;   // SuitPose.Write   // Down/BleedOut (whole s)/Concuss (0.1 s): 2026-12-10, review B1/B6   // Flash: their flashlight is on (Light2DRig lights it for everyone). Shield.cs: 0 none carried, 1+durability %, +128 raised
            public ushort Gun = 0xFFFF, Gun2 = 0xFFFF;   // 2026-12-26 NetWorld.WeaponWire: what is in their hands, and the second pistol
            public byte Fit = 255;   // Optics.WireFit: the sight (low half) and laser (high half) on their gun, 15 = none
            public byte Act, ActT, ActDeg; public bool Sneak;   // Rt.ActOf: what the hands do, how far (/255), which way (0 = where he aims, else 1.4 degree steps); crouched
            public bool HasAim; public float AimX, AimY, DiveT = -1f, ProneLeft, RollLeft, DiveX, DiveY; public Own Own; }   // RT 7z: where they aim, the dive's moment
        public class Snapshot { public string Map; public float Hour; public int Day; public byte Weather; public bool Blender, Live, Gallop, Posed, Climbs, Maw, Veil, Dread, Elder, PallidElder, Eel, Orderly, Specimen; public uint Host; public List<PlayerEntry> Players = new List<PlayerEntry>(); public NetWorld.WorldIn World; }     // Eel: the Sump's boss and its cutscene (EelSump.WriteNet)

        public static byte[] EncodeSnapshot()
        {
            using var ms = new MemoryStream(); using var w = new BinaryWriter(ms);
            w.Write(TerrainMap.ZoneId ?? ""); w.Write((MacroState.Current?.Day ?? 1) * 24f + (MacroState.Current?.Hour ?? 12f));   // day and hour in one number: the packet is full
             w.Write((byte)((int)(MacroState.Current != null ? Atmosphere.Current : Weather.Overcast) | (LiveElder.On ? 128 : 0) | (LivePallidElder.On ? 64 : 0) | (LiveEel.On ? 32 : 0) | (LiveOrderly.On ? 16 : 0) | (LiveSpecimen.On ? 8 : 0)));   // (the looks byte is full: the live Elder rides on the weather)
            w.Write((byte)((WorldArt.Blender ? 1 : 0) | (LiveMutants.On ? 2 : 0) | (LiveMutants.Gallop ? 4 : 0) | (LiveGaunt.On ? 8 : 0) | (LiveGaunt.Climbs ? 16 : 0) | (LiveMaw.On ? 32 : 0) | (LiveProwler.Veil ? 64 : 0) | (LiveProwler.Dread ? 128 : 0)));   // the host's looks, a bit each
            w.Write(Mark(SaveSystem.CharacterId)); w.Write((byte)Player.All.Count);
            foreach (var p in Player.All)
            {
                var (ox, oy) = Rt.Offset(p);
                var st = Rt.Of(p); float now = Time.time;
                w.Write(OwnerOf(p)); w.Write(p.X); w.Write(p.Y); w.Write(ox); w.Write(oy); w.Write(p.Hp); w.Write(st.Aiming);
                w.Write(st.AimAt.HasValue); w.Write(st.AimAt?.x ?? 0f); w.Write(st.AimAt?.y ?? 0f);
                w.Write(st.Diving ? Rt.DiveTime - (st.DiveUntil - now) : -1f); w.Write(Mathf.Max(0f, st.ProneUntil - now)); w.Write(Mathf.Max(0f, st.RollUntil - now)); w.Write(st.DiveX); w.Write(st.DiveY);
                w.Write(NetWorld.WeaponWire(p.EquippedWeapon)); w.Write(NetWorld.WeaponWire(p.Gunslinging ? p.OffhandWeapon : null)); w.Write(NetWorld.ArmorWire(p.EquippedArmor)); w.Write(Optics.WireFit(p.EquippedWeapon)); w.Write(Shield.Wire(p)); w.Write(p.FlashlightOn);
                { var bs = Body.Of(p); w.Write(bs.Down); w.Write((byte)Mathf.Clamp(Mathf.CeilToInt(bs.BleedOut), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.CeilToInt((bs.ConcussedUntil - now) * 10f), 0, 255)); }
                { var (act, at, deg) = Rt.ActOf(p); w.Write((byte)act); w.Write((byte)Mathf.RoundToInt(at * 255f)); w.Write((byte)(float.IsNaN(deg) ? 0 : 1 + Mathf.RoundToInt(Mathf.Repeat(deg, 360f) * 255f / 360f) % 255)); w.Write(p.Sneaking); }
                SuitPose.Write(w, p);
                bool own = p != Player.Current && Kits.ContainsKey(p); w.Write(own); if (own) WriteOwn(w, p);   // only a friend who has told us what they carry
            }
            w.Flush();
            NetWorld.Write(w, (int)ms.Length);                                                        // the clock, log lines, numbers, effects and enemies, in what is left of the packet
            return ms.ToArray();
        }

        public static Snapshot DecodeSnapshot(byte[] data)
        {
            using var r = new BinaryReader(new MemoryStream(data));
            string map = r.ReadString(); float clock = r.ReadSingle(); int day = (int)(clock / 24f); var s = new Snapshot { Map = map, Day = day, Hour = clock - day * 24f, Weather = r.ReadByte() };
            { byte looks = r.ReadByte(); s.Blender = (looks & 1) != 0; s.Live = (looks & 2) != 0; s.Gallop = (looks & 4) != 0; s.Posed = (looks & 8) != 0; s.Climbs = (looks & 16) != 0; s.Maw = (looks & 32) != 0; s.Veil = (looks & 64) != 0; s.Dread = (looks & 128) != 0; s.Elder = (s.Weather & 128) != 0; s.PallidElder = (s.Weather & 64) != 0; s.Eel = (s.Weather & 32) != 0; s.Orderly = (s.Weather & 16) != 0; s.Specimen = (s.Weather & 8) != 0; s.Weather &= 7; } s.Host = r.ReadUInt32();
            int n = r.ReadByte();
            for (int k = 0; k < n; k++)
            {
                s.Players.Add(new PlayerEntry { Owner = r.ReadUInt64(), X = r.ReadInt32(), Y = r.ReadInt32(), Ox = r.ReadSingle(), Oy = r.ReadSingle(), Hp = r.ReadInt32(), Aiming = r.ReadBoolean(),
                    HasAim = r.ReadBoolean(), AimX = r.ReadSingle(), AimY = r.ReadSingle(), DiveT = r.ReadSingle(), ProneLeft = r.ReadSingle(), RollLeft = r.ReadSingle(), DiveX = r.ReadSingle(), DiveY = r.ReadSingle(), Gun = r.ReadUInt16(), Gun2 = r.ReadUInt16(), Armor = r.ReadUInt16(), Fit = r.ReadByte(), Shield = r.ReadByte(), Flash = r.ReadBoolean(), Down = r.ReadBoolean(), BleedOut = r.ReadByte(), Concuss = r.ReadByte(), Act = r.ReadByte(), ActT = r.ReadByte(), ActDeg = r.ReadByte(), Sneak = r.ReadBoolean(), Swing = r.ReadByte(), SwingMove = r.ReadByte(), SwingAge = r.ReadByte() });
                if (r.ReadBoolean()) s.Players[k].Own = ReadOwn(r);
            }
            s.World = NetWorld.Read(r);
            return s;
        }
    }
}
