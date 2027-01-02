// Co-op: the rest of the world for a joined friend (Yan, 2026-11-08: "sync ordinary enemies to clients; damage numbers and log lines; bullet-time and hit-stop and the shot tracers"). The host runs everything; a client runs no world, so
// every snapshot (Net.EncodeSnapshot, after the players and the eel) also carries, in this order and each within what is left of the packet (an unreliable message must stay under about 1300 bytes):
//   - the clock: bullet time on or off and the hit-stop left (the client sets its own time scale to match)
//   - log lines: the last few of GameLog (what the host would read in the corner), numbered, resent for 1.5 s so a lost packet loses nothing
//   - damage numbers (the Testing Ground's), numbered the same way
//   - effects: shots (muzzle flash, tracer, impact, the cover's reaction is left out), melee, strikes, reloads and the ready-made strips (CombatFx.PxAt), numbered, resent for 0.3 s
//   - enemies: the nearest ones first, 16 bytes each: an id, what it is as INDICES into the databases (the same build has the same databases: mutant = tier+key, human = faction, rank, weapon, armor), where, hit points and whether it is awake.
// The client keeps a mirror of each: a real Mutant / HumanEnemy built from those indices, moved every snapshot, never ticked (a client runs no world). Carried too: the "!" (how far it has noticed you, whether it just spotted you) and the radio call; the aim is the view's (it turns toward the nearest player). Not carried: whether it is mid-reload (the reload effect is, as an event),
// the boss's own units (the eel has its own block, the brain boss none yet), loot on the dead, anything an enemy carries besides its first weapon and its suit.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class NetWorld
    {
        public const int Packet = 1280;                    // the most one snapshot may hold
        // ------------------------------------------------------------------ the tables (indices into the databases)
        static List<(string tier, string key)> _mut; static Dictionary<MutantDef, int> _mutIdx;
        static List<(string cat, string key)> _wep; static Dictionary<WeaponDef, int> _wepIdx;
        static List<(string tier, string key)> _arm; static Dictionary<ArmorDef, int> _armIdx;
        static List<string> _fac;
        static void Tables()
        {
            if (_mut != null) return;
            _mut = new List<(string, string)>(); _mutIdx = new Dictionary<MutantDef, int>();
            foreach (var t in MutantDatabase.Tiers) foreach (var m in t.Value) { _mutIdx[m.Value] = _mut.Count; _mut.Add((t.Key, m.Key)); }
            _mutIdx[Gaunt.ElderDef] = _mut.Count; _mut.Add(("special", "elder"));
            _mutIdx[SpecimenGrown.BrainDef] = _mut.Count; _mut.Add(("special", "specimen"));      // 2026-12-15: the grown Specimen is a frame boss: a database body, so a client builds its mirror like any mutant (BossFrame mirror: WriteBullets)                // the Elder Gaunt is in no tier table: mirrors of it are built from this entry
            _mutIdx[MotherHollow.Def] = _mut.Count; _mut.Add(("special", "pallid_elder"));
            foreach (var wd in MutantDatabase.Wards) { _mutIdx[wd.Value] = _mut.Count; _mut.Add(("ward", wd.Key)); }      // 2026-12-16: the placed mutants (the morgue's Wards, the Ferryman, the Choir) were in no table, so a client never saw them (appended)      // 2026-12-15: the Pallid Elder is a frame boss too (appended: indices that ride the snapshot keep their meaning)
            _mutIdx[OrderlyFrame.Def] = _mut.Count; _mut.Add(("special", "orderly"));
            foreach (var hd in Hound.Defs) { _mutIdx[hd.Value] = _mut.Count; _mut.Add(("hound", hd.Key)); }      // 2026-12-18: the players' hounds (appended)      // 2026-12-16: the Orderly's finale is a frame boss too (appended)
            _wep = new List<(string, string)>(); _wepIdx = new Dictionary<WeaponDef, int>();
            foreach (var c in WeaponDatabase.Categories) foreach (var w in c.Value) { _wepIdx[w.Value] = _wep.Count; _wep.Add((c.Key, w.Key)); }
            _arm = new List<(string, string)>(); _armIdx = new Dictionary<ArmorDef, int>();
            foreach (var t in ArmorDatabase.Tiers) foreach (var a in t.Value) { _armIdx[a.Value] = _arm.Count; _arm.Add((t.Key, a.Key)); }
            _fac = FactionDatabase.Factions.Keys.ToList();
        }
        /// <summary>2026-12-26: a player's gun (or second pistol) for the friends; `had` is kept while it is the same one.</summary>
        public static (string cat, string key)? WeaponKey(int i) { Tables(); return i >= 0 && i < _wep.Count ? _wep[i] : ((string, string)?)null; }
        public static ushort WeaponWire(Weapon w) { Tables(); return (ushort)Idx(_wepIdx, w?.Db); }
        public static Weapon WeaponFromWire(Player p, int i, Weapon had) { Tables(); if (i >= _wep.Count) return null; var (cat, key) = _wep[i]; return had?.Db != null && had.Db == WeaponDatabase.Get(cat, key) ? had : p.MakeWeapon(cat, key); }
        const int LeftHand = 0x8000;      // an effect's weapon is its player's second pistol
        public static ushort ArmorWire(ArmorDef a) { Tables(); int i = Idx(_armIdx, a); return (ushort)(i == 0xFFFF ? 0 : i + 1); }
        public static ArmorDef ArmorFromWire(int w) { Tables(); return w > 0 && w <= _arm.Count ? ArmorDatabase.Tiers[_arm[w - 1].tier][_arm[w - 1].key] : null; }
        static int Idx<T>(Dictionary<T, int> d, T k) => k != null && d.TryGetValue(k, out var i) ? i : 0xFFFF;

        // ------------------------------------------------------------------ host: ids and taps
        static readonly Dictionary<ICombatant, int> Ids = new Dictionary<ICombatant, int>(); static int _nextId = 1;
        static int IdOf(ICombatant u) { if (!Ids.TryGetValue(u, out var i)) Ids[u] = i = _nextId++ & 0xFFFF; return i; }
        /// <summary>A number of its own for each enemy that is the same on the host and at every friend's (the snapshot's id): which of its looks it wears goes by it, so nothing more is sent.</summary>
        public static int LookOf(Mutant m, int looks)
        {
            if (looks < 2) return 0; int id = 0; if (Net.Mode == Net.Role.Client) { foreach (var kv in Mirror) if (kv.Value == m) { id = kv.Key; break; } } else { if (Net.Mode == Net.Role.Off && Ids.Count > 400) foreach (var gone in Ids.Keys.Where(k => !k.IsAlive()).ToList()) Ids.Remove(gone); id = IdOf(m); }
            uint h = (uint)id * 2654435761u; h ^= h >> 15; return (int)(h % (uint)looks);
        }
        public static void ResetHost() { Ids.Clear(); _nextId = 1; Logs.Clear(); Nums.Clear(); Barks.Clear(); Fx.Clear(); _seq = 0; DoorAnim.ResetHost(); }

        static int _seq;
        class Tapped<T> { public int Seq; public float At; public T V; }
        static readonly List<Tapped<string>> Logs = new List<Tapped<string>>();
        static readonly List<Tapped<(ICombatant who, string text, int kind)>> Nums = new List<Tapped<(ICombatant, string, int)>>();
        static readonly List<Tapped<FxEvent>> Fx = new List<Tapped<FxEvent>>();
        static bool Hosting => Net.Mode == Net.Role.Host;
        /// <summary>GameLog.Write (the host's lines go to the friends too).</summary>
        public static void TapLog(string line) { if (!Hosting || string.IsNullOrEmpty(line)) return; Logs.Add(new Tapped<string> { Seq = ++_seq, At = Time.time, V = line.Length > 180 ? line.Substring(0, 180) : line }); if (Logs.Count > 20) Logs.RemoveAt(0); }
        /// <summary>TestingGround's damage numbers.</summary>
        public static void TapNumber(ICombatant who, string text, int kind) { if (!Hosting) return; Nums.Add(new Tapped<(ICombatant, string, int)> { Seq = ++_seq, At = Time.time, V = (who, text, kind) }); if (Nums.Count > 20) Nums.RemoveAt(0); }
        static readonly List<Tapped<(Mutant who, string text, int kind, float delay)>> Barks = new List<Tapped<(Mutant, string, int, float)>>();
        /// <summary>Banter.Say: a line over a head (the story's soldiers shouting, the banter) goes to the friends as a bark of their own.</summary>
        public static void TapBark(Mutant who, string text, int kind, float delay) { if (!Hosting || who == null) return; Barks.Add(new Tapped<(Mutant, string, int, float)> { Seq = ++_seq, At = Time.time, V = (who, text.Length > 70 ? text.Substring(0, 70) : text, kind, delay) }); if (Barks.Count > 10) Barks.RemoveAt(0); }
        /// <summary>CombatFx.Push / Add: the event itself (its fields are filled in after it is pushed, so it is only read when the snapshot is made).</summary>
        public static void TapFx(FxEvent e) { if (!Hosting || e == null) return; Fx.Add(new Tapped<FxEvent> { Seq = ++_seq, At = Time.time, V = e }); if (Fx.Count > 40) Fx.RemoveAt(0); }

        // ------------------------------------------------------------------ the wire
        const int Shot = 1, Melee = 2, Strike = 3, Reload = 4, Impact = 5, Px = 6, Camshake = 7, Finisher = 8, Glint = 9, Parry = 10, Stagger = 11, Aura = 12, Dodge = 13, HookChain = 14, VergerHat = 15, PsiHit = 16;   // 2026-12-24: the duel bosses' tells and effects never reached a friend (append only)
        static int KindCode(string k) => k == "shot" ? Shot : k == "melee" ? Melee : k == "strike" ? Strike : k == "reload" ? Reload : k == "impact" ? Impact : k == "px" ? Px : k == "camshake" ? Camshake : k == "finisher" ? Finisher : k == "glint" ? Glint : k == "parry" ? Parry : k == "stagger" ? Stagger : k == "aura" ? Aura : k == "dodge" ? Dodge : k == "hookchain" ? HookChain : k == "vergerhat" ? VergerHat : k == "psihit" ? PsiHit : 0;
        static string KindName(int c) => c == Shot ? "shot" : c == Melee ? "melee" : c == Strike ? "strike" : c == Reload ? "reload" : c == Impact ? "impact" : c == Px ? "px" : c == Camshake ? "camshake" : c == Finisher ? "finisher" : c == Glint ? "glint" : c == Parry ? "parry" : c == Stagger ? "stagger" : c == Aura ? "aura" : c == Dodge ? "dodge" : c == HookChain ? "hookchain" : c == VergerHat ? "vergerhat" : c == PsiHit ? "psihit" : null;
        static void WriteRef(BinaryWriter w, ICombatant u)
        {
            if (u is Player p) { w.Write((byte)1); w.Write(Net.OwnerOf(p)); }
            else if (u != null && Ids.ContainsKey(u)) { w.Write((byte)2); w.Write((ulong)Ids[u]); }
            else { w.Write((byte)0); w.Write(0UL); }
        }

        /// <summary>The host's part of a snapshot. `used` = bytes already written (the players and the eel).</summary>
        static bool Lifted(string kind, bool landed) => kind == "deflect" || kind == "shot" && landed;   // these have no round count: its byte carries the landing height
        public static void Write(BinaryWriter w, int used)
        {
            Tables(); float now = Time.time; w.Flush();
            var near = Enemies().ToList(); foreach (var e in near) IdOf(e);                           // every enemy has an id before anything names one
            w.Write(Rt.SlowMo); w.Write(Boss.StopLeft);
            // log lines, numbers: the last second and a half, at most 3 and 4
            int Room() { w.Flush(); return Packet - (int)w.BaseStream.Length - 6; }                         // what is left; each section takes only what its share allows, the enemies get the rest
            int nLog = Room() > 700 ? 3 : Room() > 450 ? 1 : 0;
            var logs = Logs.Where(l => now - l.At < 1.5f).ToList(); if (logs.Count > nLog) logs = logs.Skip(logs.Count - nLog).ToList();
            { int logBudget = nLog * 95, logUsed = 0, keep = 0; for (int i = logs.Count - 1; i >= 0; i--) { int sz = logs[i].V.Length + 6; if (keep > 0 && logUsed + sz > logBudget) break; logUsed += sz; keep++; } if (keep < logs.Count) logs = logs.Skip(logs.Count - keep).ToList(); }   // 2026-12-10 (review B3): lines may be 180 long now (pt-BR needs the whole line); the block keeps its old byte share, so a long line goes alone and the rest follow in the next snapshots (resent for 1.5 s)
            w.Write((byte)logs.Count);
            foreach (var l in logs) { w.Write(l.Seq); w.Write(l.V); }
            int nNum = Room() > 500 ? 4 : Room() > 300 ? 2 : 0;
            var nums = Nums.Where(n => now - n.At < 1.5f && n.V.who != null).ToList(); if (nums.Count > nNum) nums = nums.Skip(nums.Count - nNum).ToList(); w.Write((byte)nums.Count);
            foreach (var n in nums) { w.Write(n.Seq); WriteRef(w, n.V.who); w.Write((byte)n.V.kind); w.Write(n.V.text.Length > 24 ? n.V.text.Substring(0, 24) : n.V.text); }
            // the enemies come first in id terms (an effect may name one): give every enemy in the list an id before the effects are written
            Fx.RemoveAll(f => now - f.At > 0.6f);
            var fx = Fx.Where(f => now - f.At < 0.3f && KindCode(f.V.Kind) > 0 && !(f.V.Kind != "px" && f.V.Kind != "psihit" && f.V.Kind != "stagger" && f.V.Actor == null)).ToList(); int nFx = System.Math.Max(0, System.Math.Min(8, (Room() - 150) / 42)); if (fx.Count > nFx) fx = fx.Skip(fx.Count - nFx).ToList();
            w.Write((byte)fx.Count);
            foreach (var f in fx)
            {
                var e = f.V; w.Write(f.Seq); w.Write((byte)KindCode(e.Kind)); WriteRef(w, e.Actor); WriteRef(w, e.Target);
                var wd = e.Weapon?.Db ?? (e.Actor as HumanEnemy)?.EquippedWeapon?.Db ?? (e.Actor as Player)?.EquippedWeapon?.Db; w.Write((ushort)(Idx(_wepIdx, wd) | (e.Weapon != null && e.Actor is Player two && e.Weapon == two.OffhandWeapon ? LeftHand : 0)));
                int fl = (e.Hit ? 1 : 0) | (e.Jammed ? 2 : 0) | (e.NoLos ? 4 : 0) | (e.Psi ? 8 : 0) | (e.Killed ? 16 : 0) | (e.Pellet ? 32 : 0) | (e.Flying ? 64 : 0) | (e.Landed ? 128 : 0); w.Write((byte)fl);
                w.Write((byte)(e.Kind == "finisher" && e.HeadOff ? 99 : Lifted(e.Kind, e.Landed) ? Mathf.Clamp(Mathf.RoundToInt(e.Lift * 16f) + 128, 0, 255) : e.Rounds)); w.Write((short)e.FromX); w.Write((short)e.FromY); w.Write((short)e.ToX); w.Write((short)e.ToY); w.Write(e.EndX); w.Write(e.EndY); w.Write((short)System.Math.Min(e.Overkill, 30000)); w.Write(e.Seconds);
                if (e.Kind == "px") w.Write(e.Px ?? "");
            }
            // the enemies, nearest first, as many as fit
            w.Flush(); var execs = Execution.NetList().Take(2).ToList(); int budget = Packet - (int)w.BaseStream.Length - 38 - 30 * execs.Count - TalkBox.NetReserve() - DoorAnim.NetReserve() - GauntMarks() - Growths.NetReserve() - Stalagmites.NetReserve(); int cap = System.Math.Max(0, System.Math.Min(60, budget / 17)); var send = near.Take(cap).ToList();
            while (send.Count > 0 && send.Count * 17 + 4 * send.Count(x => MutantAttack.NetState(x, now).code != 0) > budget) send.RemoveAt(send.Count - 1);      // an attacking canine carries 4 more bytes (the attack animation), the others none
            w.Write((byte)send.Count);
            foreach (var e in send)
            {
                bool human = e is HumanEnemy; var h = e as HumanEnemy; int a = human ? Idx(_wepIdx, h.EquippedWeapon?.Db) : Idx(_mutIdx, e.Db), b = human ? Idx(_armIdx, h.EquippedArmor) : 0xFFFF;
                int fr = human ? ((System.Math.Max(0, _fac.IndexOf(h.FactionName)) << 3) | System.Math.Max(0, CombatRules.RankIndex(h.Rank))) : 0;
                var (ox, oy) = Rt.Offset(e); var (stx, sty) = Rt.Step(e); ox -= stx; oy -= sty;      /* a duel boss's footwork goes in his own block (DuelNet) */ bool alive = e.IsAlive() && e.Hp > 0;
                bool spotted = now - e.SpottedAt < 2.5f, calling = EncounterState.Caller == e && EncounterState.CallAt >= 0f;      // the "!" over its head (yellow while it notices you, red when it spots you) and the radio icon
                w.Write((ushort)IdOf(e)); w.Write((byte)((human ? 1 : 0) | (alive ? 2 : 0) | (e.IsAggroed ? 4 : 0) | (spotted ? 8 : 0) | (calling ? 16 : 0) | (e.IsCloaked ? 32 : 0) | (MutantAttack.NetState(e, now).code != 0 ? 64 : 0) | (Pose(e).code != 0 ? 128 : 0))); w.Write((ushort)a); w.Write((ushort)b); w.Write((byte)fr);
                w.Write((short)e.X); w.Write((short)e.Y); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(ox * 127f), -127, 127)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(oy * 127f), -127, 127)); w.Write((ushort)(!human && e.Db != null && e.Db.Hp > 20000 ? Mathf.Clamp((int)(e.Hp * 65535L / System.Math.Max(e.MaxHp, e.Db.Hp)), 0, 65535) : BigBoss(Boss.Of(e)) ? Mathf.Clamp((int)((e.Hp * 65535L + e.MaxHp - 1) / System.Math.Max(1, e.MaxHp)), 0, 65535) : Mathf.Clamp(e.Hp, 0, 65535))); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(e.Alert * 100f), 0, 100));
                var at = MutantAttack.NetState(e, now); if (at.code != 0) { w.Write(at.code); w.Write(at.t20); w.Write(at.d1); w.Write(at.d2); }      // 2026-11-12: the canines' attack animation, only while one plays
                var gp = Pose(e); if (gp.code != 0) { w.Write(gp.code); w.Write(gp.t20); }                                                 // 2026-11-16: the Gaunt's scream / point (1 / 2) and how long ago it began
            }
            WriteBosses(w, send);
            WriteBrain(w);
            WriteWeaver(w);
            WriteProps(w); Growths.Write(w);
            WriteHazards(w);
            WriteBullets(w);
            WriteSwarm(w);
            WriteEel(w); WriteRoach(w);
            WriteExecs(w, execs);
            Cine.Write(w);                                                                      // 2026-12-07: which cutscene plays and how far in (3 bytes)
            WriteScene(w);
            TalkBox.Write(w);                                                                   // 2026-12-07: a joined friend's open talk box
            DoorAnim.Write(w);                                                                  // 2026-12-14: door tiles that changed in the last 1.5 s (seq, x, y, type, look)
            { byte pb = Preacher.NetBits(); w.Write(pb); if ((pb & 1) != 0) { var (px, py) = Preacher.NetPos(); w.Write(px); w.Write(py); } }   // 2026-12-19: the Preacher's bar (bits) and his tile
            w.Write(Tier5Story.NetBits());                                                      // 2026-12-14: the Tier 5 hangar door is blown (1 byte)
            w.Write(LabLocks.Mask());                                                           // 2026-12-08: the dungeon keys held (levers, gates, drains and the rest are keys), 2 bytes
            WriteThrown(w);                                                                     // thrown and stuck weapons: last, in whatever room is left, so it pushes nothing else out
            // forget the ids of enemies that are gone
            foreach (var gone in Ids.Keys.Where(k => !(k is Player) && !EncounterState.Enemies.Contains(k as Mutant)).ToList()) Ids.Remove(gone);
        }
        /// <summary>The pose slot of an enemy record: the Gaunt's scream / point, the Ferryman's phase (Lurker), the Choir's song (2026-12-16); (0, 0) = none.</summary>
        const byte GaveUp = 200;      // a human's slot: he has surrendered
        static (byte code, byte t20) Pose(Mutant e) => e is HumanEnemy he ? (he.Morale == "Surrendered" ? GaveUp : (byte)0, (byte)0) : Hound.Is(e) ? Hound.NetPose(e) : Gaunt.Is(e) ? Gaunt.NetPose(e) : Lurker.Is(e) ? Lurker.NetPose(e) : Growths.Is(e) ? Growths.NetPose(e) : ChoirSong.NetPose(e);
        // ------------------------------------------------------------------ 2026-11-21: the duel bosses (Boss.cs) among the enemies just sent: which boss, the clip it plays (a creature boss's drawing, BossArt) and how far into it, its state.
        // So a client draws Mother Hollow as Mother Hollow (not a plain body) and its boss bar works. The fight itself stays the host's.
        // ------------------------------------------------------------------ 2026-12-07: the story's barks (a line over a head) and the host's locked camera (Story.CamLock: the Gaunt's scene, the Annex, any later scene that is not a Cine one) with the spotlight on a unit.
        // Barks: seq, who, kind, delay (10 ms), text (<= 70); at most 2 per snapshot, none when the packet is nearly full. Camera: flags (1 lock, 2 bars, 4 spot), x y (x10), half and rate (x10), the spot's x y and unit.
        static void WriteScene(BinaryWriter w)
        {
            float now = Time.time; w.Flush(); int room = Packet - (int)w.BaseStream.Length - 34;
            WriteRef(w, Cine.Active ? Cine.Actor : null);                                                // the scene's actor (a player), 9 bytes
            var bs = room > 220 ? Barks.Where(b => now - b.At < 2.5f && Ids.ContainsKey(b.V.who)).Reverse().Take(2).Reverse().ToList() : new List<Tapped<(Mutant who, string text, int kind, float delay)>>();
            w.Write((byte)bs.Count); foreach (var b in bs) { w.Write(b.Seq); WriteRef(w, b.V.who); w.Write((byte)b.V.kind); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(b.V.delay * 10f), 0, 255)); w.Write(b.V.text); }
            var lk = Story.CamLock; var sp = Vision.Spotlight != null && Vision.SpotAt.HasValue && Ids.ContainsKey(Vision.Spotlight) ? Vision.SpotAt : null;
            w.Write((byte)((lk.HasValue ? 1 : 0) | (Story.Letterbox ? 2 : 0) | (sp.HasValue ? 4 : 0)));
            if (lk.HasValue) { w.Write((short)Mathf.RoundToInt(lk.Value.x * 10f)); w.Write((short)Mathf.RoundToInt(lk.Value.y * 10f)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(Story.CamHalf * 10f), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(Story.CamRate * 10f), 0, 255)); }
            if (sp.HasValue) { w.Write((short)Mathf.RoundToInt(sp.Value.x * 10f)); w.Write((short)Mathf.RoundToInt(sp.Value.y * 10f)); WriteRef(w, Vision.Spotlight); }
        }
        public class SceneIn { public byte ActorT; public ulong ActorWho; public List<(int seq, byte t, ulong who, int kind, float delay, string text)> Barks = new List<(int, byte, ulong, int, float, string)>(); public bool Lock, Bars, Spot; public float X, Y, Half, Rate, SX, SY; public byte SpotT; public ulong SpotWho; }
        static SceneIn ReadScene(BinaryReader r)
        {
            var o = new SceneIn { ActorT = r.ReadByte(), ActorWho = r.ReadUInt64() }; int n = r.ReadByte();
            for (int i = 0; i < n; i++) { int seq = r.ReadInt32(); byte t = r.ReadByte(); ulong who = r.ReadUInt64(); int kind = r.ReadByte(); float d = r.ReadByte() / 10f; o.Barks.Add((seq, t, who, kind, d, r.ReadString())); }
            int f = r.ReadByte(); o.Lock = (f & 1) != 0; o.Bars = (f & 2) != 0; o.Spot = (f & 4) != 0;
            if (o.Lock) { o.X = r.ReadInt16() / 10f; o.Y = r.ReadInt16() / 10f; o.Half = r.ReadByte() / 10f; o.Rate = r.ReadByte() / 10f; }
            if (o.Spot) { o.SX = r.ReadInt16() / 10f; o.SY = r.ReadInt16() / 10f; o.SpotT = r.ReadByte(); o.SpotWho = r.ReadUInt64(); }
            return o;
        }
        /// <summary>Client: the barks play over the mirrored units; the host's camera lock and spotlight are followed unless a Cine scene (which runs its own) is playing.</summary>
        static void ApplyScene(SceneIn o)
        {
            if (o == null) return;
            if (GameCore.Cine.Active) GameCore.Cine.Actor = Resolve(o.ActorT, o.ActorWho) as Player;
            foreach (var b in o.Barks) if (b.seq > _seenBark) { _seenBark = b.seq; if (Resolve(b.t, b.who) is Mutant m) Banter.Say(m, b.text, b.kind, b.delay); }
            if (GameCore.Cine.Active) return;
            if (o.Lock) { _hostCam = true; Story.CamLock = (o.X, o.Y); Story.CamHalf = o.Half; Story.CamRate = o.Rate; Story.Letterbox = o.Bars; Story.CutsceneUntil = Time.time + 0.5f; }
            else if (_hostCam) { _hostCam = false; Story.CineEnd(); }
            if (o.Spot && Resolve(o.SpotT, o.SpotWho) is Mutant sm) { Vision.Spotlight = sm; Vision.SpotAt = (o.SX, o.SY); } else if (_hostSpot) { Vision.Spotlight = null; }
            _hostSpot = o.Spot;
        }
        static bool _hostSpot;
        // ------------------------------------------------------------------ 2026-12-03: the scripted executions (Execution.NetList): kind index, executor, victim, age in ms, the facing of the victim (sbyte x 127). 30 bytes each at most.
        static void WriteExecs(BinaryWriter w, List<(Player p, HumanEnemy v, string kind, float age, float fx, float fy)> l)
        {
            var kinds = Execution.NetKinds(); var ok = l.Where(x => kinds.Contains(x.kind) && Ids.ContainsKey(x.v)).ToList(); w.Write((byte)ok.Count);
            foreach (var x in ok) { w.Write((byte)kinds.IndexOf(x.kind)); WriteRef(w, x.p); WriteRef(w, x.v); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt(x.age * 1000f), 0, 65535)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(x.fx * 127f), -127, 127)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(x.fy * 127f), -127, 127)); }
        }
        public class ExecIn { public int Kind; public byte ActorT, VictimT; public ulong Actor, Victim; public float Age, Fx, Fy; }
        static List<ExecIn> ReadExecs(BinaryReader r) { var l = new List<ExecIn>(); int n = r.ReadByte(); for (int i = 0; i < n; i++) l.Add(new ExecIn { Kind = r.ReadByte(), ActorT = r.ReadByte(), Actor = r.ReadUInt64(), VictimT = r.ReadByte(), Victim = r.ReadUInt64(), Age = r.ReadUInt16() / 1000f, Fx = r.ReadSByte() / 127f, Fy = r.ReadSByte() / 127f }); return l; }
        static void WriteBosses(BinaryWriter w, List<Mutant> sent)
        {
            w.Flush(); int room = Packet - (int)w.BaseStream.Length - 120;            // the brain's block comes after
            var fs = Boss.Fights.Where(f => !f.Gone && !f.Mirror && sent.Contains(f.Unit)).Take(System.Math.Max(0, System.Math.Min(3, room / 56))).ToList(); w.Write((byte)fs.Count); float now = Time.time;
            foreach (var f in fs)
            {
                w.Write((ushort)IdOf(f.Unit)); w.Write((byte)System.Math.Max(0, System.Array.IndexOf(Boss.Registry, f.Def)));
                string clip = f.Clip ?? ""; if (clip.Length > 12) clip = clip.Substring(0, 12); w.Write(clip); w.Write(f.Clip != null ? (now - f.ClipT0) / Mathf.Max(0.01f, f.ClipScale) : 0f);
                w.Write((byte)((f.Broken ? 1 : 0) | (f.Finished ? 2 : 0) | (f.Beast ? 4 : 0) | (f.Phase == 2 ? 8 : 0) | (now < f.OpenUntil ? 16 : 0) | (now >= f.ExposedFrom && now < f.ExposedUntil ? 32 : 0) | (f.Stalking ? 64 : 0) | (now < f.BreatherUntil ? 128 : 0))); w.Write((byte)(Mathf.Clamp(Mathf.RoundToInt((f.BreatherUntil - now) * 10f), 0, 127) | (now < f.GuardUntil ? 128 : 0))); w.Write((ushort)(ArrayCommander.NetExtra(f) | FerrymanBoss.NetExtra(f) | KingHammer.NetExtra(f) | CalmArena.NetExtra(f) | VergerPhase2.NetExtra(f)));   // 2026-12-11: how long the breather has left, so a mirror can time the inhale
                DuelNet.Write(w, f);
            }
        }
        public class BossIn { public int Id, Def, Flags, Breath; public ushort Extra; public string Clip; public float T; public DuelNet.In Duel; }
        static List<BossIn> ReadBosses(BinaryReader r) { var l = new List<BossIn>(); int n = r.ReadByte(); for (int i = 0; i < n; i++) l.Add(new BossIn { Id = r.ReadUInt16(), Def = r.ReadByte(), Clip = r.ReadString(), T = r.ReadSingle(), Flags = r.ReadByte(), Breath = r.ReadByte(), Extra = r.ReadUInt16(), Duel = DuelNet.Read(r) }); return l; }
        /// <summary>A human boss with more health than the 16 bits of an enemy record: its record carries the share of MaxHp instead (both sides know from the Def).</summary>
        static bool BigBoss(Boss.Fight f) => f != null && f.Def.Hp > 65535;
        /// <summary>On a client: a mirror Fight for each boss the host sent (never ticked: Boss.Tick skips mirrors), carrying the clip and the state the drawing and the HUD read.</summary>
        static void ApplyBosses(List<BossIn> bs)
        {
            float now = Time.time; var keep = new HashSet<Boss.Fight>();
            foreach (var b in bs ?? new List<BossIn>())
            {
                if (!Mirror.TryGetValue(b.Id, out var m) || !(m is HumanEnemy h) || b.Def >= Boss.Registry.Length) continue;
                var f = Boss.Fights.FirstOrDefault(x => x.Mirror && x.Unit == h);
                if (f == null) { f = new Boss.Fight { Def = Boss.Registry[b.Def], Unit = h, Started = now, Mirror = true }; Boss.Fights.Add(f); h.MaxHp = System.Math.Max(h.MaxHp, f.Def.Hp); h.Unkillable = true; }
                if (BigBoss(f)) h.Hp = (int)(h.Hp * (long)h.MaxHp / 65535);                          // (the record just wrote the share into Hp: ApplyBosses runs after the enemies)
                ArrayCommander.FromNet(f, b.Extra); FerrymanBoss.FromNet(f, b.Extra); KingHammer.FromNet(f, b.Extra); CalmArena.FromNet(f, b.Extra); f.Clip = b.Clip.Length > 0 ? b.Clip : null; f.ClipT0 = now - b.T; f.ClipScale = 1f;
                f.Broken = (b.Flags & 1) != 0; f.Finished = (b.Flags & 2) != 0; f.Beast = (b.Flags & 4) != 0; f.Phase = (b.Flags & 8) != 0 ? 2 : 1; f.OpenUntil = (b.Flags & 16) != 0 ? now + 0.2f : -1f;
                bool ex = (b.Flags & 32) != 0; f.ExposedFrom = ex ? now - 0.01f : -1f; f.ExposedUntil = ex ? now + 0.4f : -1f; f.Stalking = (b.Flags & 64) != 0; f.BreatherUntil = (b.Flags & 128) != 0 ? now + System.Math.Max(0.15f, (b.Breath & 127) / 10f) : -1f; { bool gd = (b.Breath & 128) != 0; if (gd && now >= f.GuardUntil) GameCore.Melee.ChargeOf(h).GuardAt = GameCore.Melee.T; f.GuardUntil = gd ? now + 0.2f : -1f; } keep.Add(f); DuelNet.Apply(f, b.Duel); VergerPhase2.FromNet(f, b.Extra);      // the x2 window (glow) and the Orderly's roaming run

            }
            foreach (var f in Boss.Fights) if (f.Mirror && !keep.Contains(f)) VergerScythe.FromNet(f, false, 0f, 0f, 0f);
            Boss.Fights.RemoveAll(f => f.Mirror && !keep.Contains(f));
        }

        // ------------------------------------------------------------------ the brain boss (Boss 2): its vat's state and every effect the view draws
        static void WriteBrain(BinaryWriter w)
        {
            var f = BrainBoss.Current; w.Flush(); bool has = f != null; w.Write(has); if (!has) return;
            float now = Time.time; float wind = f.Moves.Count == 0 ? 0f : Mathf.Max(0f, f.Moves.Max(m => m.WindUntil) - now);
            w.Write((byte)((f.Started ? 1 : 0) | (f.Drained ? 2 : 0) | (f.Gone ? 4 : 0) | (BrainBoss.Pulse != null ? 8 : 0) | (f.PulseAt >= 0f ? 16 : 0))); w.Write((byte)f.Phase); w.Write(f.Stage ?? ""); w.Write(now - f.StageAt); w.Write(f.Unit.Hp);
            w.Write(f.Doing ?? ""); w.Write(wind); w.Write(BrainBoss.Pulse?.R ?? 0f);
            var beams = BrainBoss.Beams.Take(4).ToList(); w.Write((byte)beams.Count); foreach (var b in beams) { w.Write(b.Angle); w.Write(b.Length); }
            w.Write(f.ScanAt < 0f ? -1f : now - f.ScanAt); w.Write(f.Moves.Count > 0 ? f.Moves[0].A : 0f); w.Write(f.PullUntil - now); var cones = BrainBoss.Cones.Take(2).ToList(); w.Write((byte)cones.Count); foreach (var c in cones) { w.Write(c.Angle); w.Write(c.Length); }          // 2027-01-01: the eye's scan and the pull (a friend saw neither)
            var marks = BrainBoss.Bursts.Take(4).ToList(); w.Write((byte)marks.Count); foreach (var m in marks) { w.Write(m.X); w.Write(m.Y); w.Write(m.FiredAt < 0f ? m.At - now : m.FiredAt - now - 0.0001f); } w.Flush();
            BrainGear.Write(w); w.Flush();          // (before what only fills the room that is left: never cut)
            int room = Packet - (int)w.BaseStream.Length - 4; int nOrb = System.Math.Max(0, System.Math.Min(24, room / 14)); var orbs = BrainBoss.Orbs.Take(nOrb).ToList(); w.Write((byte)orbs.Count);
            foreach (var o in orbs) { w.Write(o.X); w.Write(o.Y); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(o.Dx * 100f), -100, 100)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(o.Dy * 100f), -100, 100)); w.Write((byte)(o.Kind == "bolt" ? 1 : o.Kind == "void" ? 2 : o.Kind == "shard" ? 3 : o.Look == "spiral" ? 4 : o.Look == "orbit" ? 5 : o.Look == "close" ? 6 : 0)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(o.Age * 50f), 0, 255)); }
            w.Flush(); room = Packet - (int)w.BaseStream.Length - 2; var throws = BrainBoss.Throws.Take(System.Math.Max(0, System.Math.Min(6, room / 24))).ToList(); w.Write((byte)throws.Count);
            foreach (var t in throws) { w.Write(t.Look ?? ""); w.Write(t.X); w.Write(t.Y); w.Write(t.Flying); w.Write(now - t.Born); }
        }
        public class BrainIn { public bool Has, Started, Drained, Gone, Pulse, PulseAt; public int Phase, Hp; public List<BrainGear.In> Gear; public string Stage, Doing; public float StageAge, Wind, PulseR, ScanAge, Aim, Pull; public List<(float a, float l)> Cones = new List<(float, float)>(); public List<(float x, float y, float at)> Marks = new List<(float, float, float)>(); public List<(float a, float l)> Beams = new List<(float, float)>(); public List<(float x, float y, float dx, float dy, int kind, float age)> Orbs = new List<(float, float, float, float, int, float)>(); public List<(string look, float x, float y, bool flying, float age)> Throws = new List<(string, float, float, bool, float)>(); }
        public static BrainIn ReadBrain(BinaryReader r)
        {
            var b = new BrainIn { Has = r.ReadBoolean() }; if (!b.Has) return b;
            int fl = r.ReadByte(); b.Started = (fl & 1) != 0; b.Drained = (fl & 2) != 0; b.Gone = (fl & 4) != 0; b.Pulse = (fl & 8) != 0; b.PulseAt = (fl & 16) != 0; b.Phase = r.ReadByte(); b.Stage = r.ReadString(); b.StageAge = r.ReadSingle(); b.Hp = r.ReadInt32();
            b.Doing = r.ReadString(); b.Wind = r.ReadSingle(); b.PulseR = r.ReadSingle();
            int n = r.ReadByte(); for (int i = 0; i < n; i++) b.Beams.Add((r.ReadSingle(), r.ReadSingle()));
            b.ScanAge = r.ReadSingle(); b.Aim = r.ReadSingle(); b.Pull = r.ReadSingle(); n = r.ReadByte(); for (int i = 0; i < n; i++) b.Cones.Add((r.ReadSingle(), r.ReadSingle())); n = r.ReadByte(); for (int i = 0; i < n; i++) b.Marks.Add((r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); b.Gear = BrainGear.Read(r);
            n = r.ReadByte(); for (int i = 0; i < n; i++) { float x = r.ReadSingle(), y = r.ReadSingle(); float dx = r.ReadSByte() / 100f, dy = r.ReadSByte() / 100f; int kind = r.ReadByte(); b.Orbs.Add((x, y, dx, dy, kind, r.ReadByte() / 50f)); }
            n = r.ReadByte(); for (int i = 0; i < n; i++) b.Throws.Add((r.ReadString(), r.ReadSingle(), r.ReadSingle(), r.ReadBoolean(), r.ReadSingle()));
            return b;
        }
        /// <summary>On a client: the dormant brain fight (spawned when the client entered the map) is made to look like the host's; the view reads these same statics.</summary>
        public static void ApplyBrain(BrainIn b)
        {
            var f = BrainBoss.Current; if (b != null && !b.Has && f != null && !f.Gone) { f.Gone = true; EncounterState.Enemies.Remove(f.Unit); return; }       // the host has none (it escaped, or it is not here): the client's dormant copy goes
            if (b == null || !b.Has || f == null) return; float now = Time.time;
            f.Started = b.Started; f.Drained = b.Drained; f.Phase = b.Phase; f.Stage = string.IsNullOrEmpty(b.Stage) ? null : b.Stage; f.StageAt = now - b.StageAge; f.Unit.Hp = b.Hp; f.Unit.IsAggroed = b.Started;
            if (b.Gone && !f.Gone) { f.Gone = true; EncounterState.Enemies.Remove(f.Unit); }
            f.Moves.Clear(); if (!string.IsNullOrEmpty(b.Doing)) f.Moves.Add(new BrainBoss.Move { Kind = b.Doing, WindUntil = now + b.Wind, A = b.Aim }); f.ScanAt = b.ScanAge < 0f ? -1f : now - b.ScanAge; f.PullUntil = now + b.Pull; BrainGear.Apply(b.Gear);
            BrainBoss.Cones.Clear(); foreach (var (a, l) in b.Cones) BrainBoss.Cones.Add(new BrainBoss.Cone { Angle = a, Length = l, Until = now + 1f }); BrainBoss.Bursts.Clear(); foreach (var (x, y, at) in b.Marks) BrainBoss.Bursts.Add(new BrainBoss.Burst { X = x, Y = y, At = now + at, FiredAt = at < 0f ? now + at : -1f });
            f.PulseAt = b.PulseAt ? now : -1f;
            BrainBoss.Pulse = b.Pulse ? (BrainBoss.Pulse ?? new BrainBoss.Wave()) : null; if (BrainBoss.Pulse != null) BrainBoss.Pulse.R = b.PulseR;
            BrainBoss.Beams.Clear(); foreach (var (a, l) in b.Beams) BrainBoss.Beams.Add(new BrainBoss.Beam { Angle = a, Length = l, Until = now + 1f });
            BrainBoss.Orbs.Clear(); foreach (var o in b.Orbs) BrainBoss.Orbs.Add(new BrainBoss.Orb { X = o.x, Y = o.y, Dx = o.dx, Dy = o.dy, Kind = o.kind == 1 ? "bolt" : o.kind == 2 ? "void" : o.kind == 3 ? "shard" : "ring", Look = o.kind == 3 ? "crate" : o.kind == 4 ? "spiral" : o.kind == 5 ? "orbit" : o.kind == 6 ? "close" : null, Age = o.age });
            BrainBoss.Throws.Clear(); foreach (var t in b.Throws) BrainBoss.Throws.Add(new BrainBoss.Thrown { Look = t.look, X = t.x, Y = t.y, Flying = t.flying, Born = now - t.age });
        }
        // ------------------------------------------------------------------ 2026-12-07: the Mind Weaver (boss audit: she was left out of the snapshot, so a joined friend saw an empty hall)
        // Her threads and her pose: per thread a kind, both ends (1/16 tile), its age, and when it goes taut / slack (1/100 s). The client's copy of the fight is dormant, like the brain's: it only draws.
        // the widths WeaverBoss gives each kind (not sent): the client's warning band is as wide as the host's hit
        static float WeaverWidth(string k) => k == "loom" ? 0.2f : k == "snare" ? 0.18f : k == "residue" ? 0.15f : k == "web" || k == "heart" ? 0.14f : k == "pull" || k == "cord" ? 0.12f : 0.22f;
        static readonly string[] WeaverKinds = { "lash", "fan", "sweep", "cradle", "loom", "snare", "pull", "cord", "ghost", "residue", "web", "heart" };
        public static void WriteWeaver(BinaryWriter w)
        {
            var f = WeaverBoss.Current; w.Flush(); bool has = f != null && !f.Gone; w.Write(has); if (!has) return;
            float now = Time.time;
            w.Write((byte)((f.Started ? 1 : 0) | (f.Drained ? 2 : 0) | (f.DyingAt >= 0f ? 4 : 0) | (LiveWeaver.On ? 8 : 0))); { var (wx, wy) = Ballistics.Pos(f.Unit); w.Write(Q16(wx)); w.Write(Q16(wy)); } w.Write((byte)f.Phase); w.Write((byte)WeaverBoss.ArtFrame); w.Write((sbyte)(f.Side < 0f ? -1 : 1)); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((f.OpenUntil - now) * 100f), 0, 65535)); w.Write(f.Unit.Hp);
            w.Flush(); int room = Packet - (int)w.BaseStream.Length - 1 - 110;                                              // (the executions block follows: keep it room)
            var ts = WeaverBoss.Threads.Where(t => t.Kind != "ghost" || t.StateAt(now) == "telegraph").OrderBy(t => WeaverSendRank(t, now)).Take(System.Math.Max(0, System.Math.Min(40, room / 15))).ToList(); w.Write((byte)ts.Count);
            foreach (var t in ts)
            {
                w.Write((byte)System.Math.Max(0, System.Array.IndexOf(WeaverKinds, t.Kind)));
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(t.Ax * 16f), -32000, 32000)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt(t.Ay * 16f), -32000, 32000)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt(t.Bx * 16f), -32000, 32000)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt(t.By * 16f), -32000, 32000));
                w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((now - t.Born) * 100f), 0, 65535)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt((t.TautAt - now) * 100f), -32000, 32000)); w.Write((ushort)(t.SlackAt > now + 600f ? 65535 : Mathf.Clamp(Mathf.RoundToInt((t.SlackAt - now) * 100f), 0, 65534)));
            }
        }
        /// <summary>Rough spot W2: when more threads are up than the packet holds, the ones that can hurt you NOW go first (attack threads in warning or taut), then cords and hearts, then the web, slack ones and residue last. OrderBy is stable: same rank keeps list order.</summary>
        public static int WeaverSendRank(WeaverBoss.Thread t, float now)
        {
            string st = t.StateAt(now);
            if (t.Kind == "residue") return 4; if (st == "slack") return 5;
            if (t.Kind == "web") return 3; if (t.Kind == "cord" || t.Kind == "heart") return 2;
            return st == "taut" ? 0 : 1;
        }
        public class WeaverIn { public bool Has, Started, Drained, Dying, Live; public float X, Y; public int Phase, Art, Side, Hp; public float Open; public List<(int kind, float ax, float ay, float bx, float by, float age, float taut, float slack)> Threads = new List<(int, float, float, float, float, float, float, float)>(); }
        public static WeaverIn ReadWeaver(BinaryReader r)
        {
            var o = new WeaverIn { Has = r.ReadBoolean() }; if (!o.Has) return o;
            int fl = r.ReadByte(); o.Started = (fl & 1) != 0; o.Drained = (fl & 2) != 0; o.Dying = (fl & 4) != 0; o.Live = (fl & 8) != 0; o.X = r.ReadInt16() / 16f; o.Y = r.ReadInt16() / 16f; o.Phase = r.ReadByte(); o.Art = r.ReadByte(); o.Side = r.ReadSByte(); o.Open = r.ReadUInt16() / 100f; o.Hp = r.ReadInt32();
            int n = r.ReadByte(); for (int i = 0; i < n; i++) { int k = r.ReadByte(); float ax = r.ReadInt16() / 16f, ay = r.ReadInt16() / 16f, bx = r.ReadInt16() / 16f, by = r.ReadInt16() / 16f; float age = r.ReadUInt16() / 100f, taut = r.ReadInt16() / 100f; int sl = r.ReadUInt16(); o.Threads.Add((k, ax, ay, bx, by, age, taut, sl == 65535 ? float.MaxValue : sl / 100f)); }
            return o;
        }
        /// <summary>On a client: the dormant Weaver (made here when the host has one) takes the host's pose and threads; WeaverBoss.Tick does nothing on a client, the view draws what is here.</summary>
        public static void ApplyWeaver(WeaverIn o)
        {
            var f = WeaverBoss.Current;
            if (o == null || !o.Has) { if (f != null && !f.Gone) { f.Gone = true; EncounterState.Enemies.Remove(f.Unit); WeaverBoss.Threads.Clear(); } return; }
            if (f == null || f.Gone) { f = WeaverBoss.Spawn(WeaverBoss.HomeX, WeaverBoss.HomeY); if (!o.Started) Story.Cutscene(WeaverBoss.HomeX + 0.5f, WeaverBoss.HomeY - 1.5f, 2.4f); }   // the intro hold, on the friend's camera too
            LiveWeaver.On = o.Live; WeaverBoss.Put(f, o.X, o.Y);
            if (o.Started && !f.Started) Boss.NameCard(WeaverBoss.Title, "Cut what holds you");
            if (o.Dying && f.DyingAt < 0f) Story.Cutscene(f.Unit.X + 0.5f, f.Unit.Y - 2f, WeaverBoss.DeathFor + 0.4f);
            float now = Time.time; f.Started = o.Started; f.Drained = o.Drained; if (!o.Dying) f.DyingAt = -1f; else if (f.DyingAt < 0f) f.DyingAt = now; f.Phase = o.Phase; f.Side = o.Side; if (o.Phase >= 2 && o.Open > 1.5f && f.OpenUntil < now) f.HeartCool = now - (WeaverBoss.HeartWindow - o.Open) + WeaverBoss.HeartCooldown;   // W4: a heart window just opened (a pull cut opens only 0.8 s): the client rebuilds the hearts' cooldown, no bytes added
            f.OpenUntil = now + o.Open; f.Unit.Hp = o.Hp; f.Unit.IsAggroed = o.Started; WeaverBoss.NetArt = o.Art;
            WeaverBoss.Threads.Clear();
            foreach (var t in o.Threads) WeaverBoss.Threads.Add(new WeaverBoss.Thread { Kind = WeaverKinds[System.Math.Min(WeaverKinds.Length - 1, t.kind)], Ax = t.ax, Ay = t.ay, Bx = t.bx, By = t.by, Born = now - t.age, TautAt = now + t.taut, SlackAt = t.slack == float.MaxValue ? float.MaxValue : now + t.slack,
                GoneAt = t.slack == float.MaxValue ? float.MaxValue : now + t.slack + 0.8f, Snapped = true, Width = WeaverWidth(WeaverKinds[System.Math.Min(WeaverKinds.Length - 1, t.kind)]) });
        }
        // ------------------------------------------------------------------ 2026-12-07: the deck eel (EelDeck): state, the attack it is in, where its head / tail last slammed, the juveniles and cables, with every time as "seconds ago / from now"
        // (1/100 s) so a client's mirror, on its own clock, plays the same view. At most ~170 bytes. The client's deck is dormant (never ticked); the telegraphs ride the hazard block.
        static short Q16(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 16f), -32000, 32000); static ushort Cs(float t) => (ushort)Mathf.Clamp(Mathf.RoundToInt(t * 100f), 0, 65535);
        // 2026-12-31: the live Orderly's way about (OrderlyRoach.cs): the leg he is on, 20 bytes; 1 when he is not there. Where he is follows from it.
        public static void WriteRoach(BinaryWriter w)
        {
            bool on = OrderlyRoach.On && !Net.Client; w.Write(on); if (!on) return; var l = OrderlyRoach.Now; float now = Time.time; w.Write((byte)((int)l.Kind | l.Side << 4)); w.Write(l.Hole); w.Write(Q16(l.Ax)); w.Write(Q16(l.Ay)); w.Write(Q16(l.Az)); w.Write(Q16(l.Bx)); w.Write(Q16(l.By)); w.Write(Q16(l.Bz)); w.Write(Cs(now - l.Born)); w.Write(Cs(l.Long));
        }
        public static (bool on, OrderlyRoach.Leg leg) ReadRoach(BinaryReader r)
        {
            if (!r.ReadBoolean()) return (false, default); int k = r.ReadByte(); var l = new OrderlyRoach.Leg { Kind = (OrderlyRoach.Way)(k & 15), Side = (byte)(k >> 4), Hole = r.ReadByte() }; l.Ax = r.ReadInt16() / 16f; l.Ay = r.ReadInt16() / 16f; l.Az = r.ReadInt16() / 16f; l.Bx = r.ReadInt16() / 16f; l.By = r.ReadInt16() / 16f; l.Bz = r.ReadInt16() / 16f; l.Born = -r.ReadUInt16() / 100f; l.Long = r.ReadUInt16() / 100f; return (true, l);
        }
        public static void ApplyRoach((bool on, OrderlyRoach.Leg leg) o) { var l = o.leg; l.Born += Time.time; OrderlyRoach.Set(l, o.on); }
        public static void WriteEel(BinaryWriter w)
        {
            var d = EelArena.Deck; bool has = d != null && d.Started && !Net.Client; w.Write(has); if (!has) return; float now = d.Now;
            w.Write((byte)((d.Dead ? 1 : 0) | (d.Held ? 2 : 0) | (d.Pinned ? 4 : 0) | (d.IsRunning ? 8 : 0))); w.Write((byte)d.Phase);
            int mask = 0; for (int i = 0; i < EelFightSpec.Poles.Length; i++) if (d.Poles.Contains(EelFightSpec.Poles[i])) mask |= 1 << i; w.Write((byte)mask);
            w.Write((sbyte)d.PinnedPole); w.Write((sbyte)d.HomeSide); w.Write(Q16(d.HomeX)); w.Write(Q16(d.HomeYNow)); w.Write((byte)Mathf.Clamp(EelArena.LastPole, 0, 3)); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt(d.Hp * 65535f / EelArena.MaxHp), 0, 65535));
            w.Write(Cs(now - d.LastSlamAt)); w.Write((byte)d.LastSlamKind); w.Write(Q16(d.LastSlamX)); w.Write(Q16(d.LastSlamY)); w.Write(Cs(now - d.DeadAt));
            var c = d.Cur; w.Write((byte)(c == null ? 0 : c.Kind == "head" ? 1 : c.Kind == "tail" ? 2 : c.Kind == "serp" ? 3 : c.Kind == "bite" ? 5 : c.Kind == "fall" ? 6 : c.Kind == "sweep" ? 7 : c.Kind == "grab" ? 8 : c.Kind == "hurl" ? 9 : c.Kind == "whole" ? 10 : c.Kind == "strike" ? 11 : c.Kind == "hunt" ? 12 : c.Kind == "coil" ? 13 : c.Kind == "pipes" ? 14 : c.Kind == "whip" ? 15 : 4));   // (5 = the bite: its stage rides Side, the grip rides Centre; no bytes added)
            if (c != null) { w.Write(Q16(c.X)); w.Write(Q16(c.Y)); w.Write((byte)(c.Side | Mathf.Min(c.Done, 15) << 4)); w.Write(Q16(c.Centre)); w.Write(Q16(c.SerpPhase)); w.Write(Cs(now - c.Start)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt((c.Hit - now) * 100f), -32000, 32000)); }
            var o = d.Also; w.Write((byte)(o == null ? 255 : o.Side)); if (o != null) { w.Write(Q16(o.Centre)); w.Write(Q16(o.X)); w.Write(Q16(o.Y)); w.Write(Cs(now - o.Start)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt((o.Hit - now) * 100f), -32000, 32000)); }          // the tail's blow beside the head's
            if (d.IsRunning) w.Write(Q16(d.RunXNow));
            int na = System.Math.Min(6, d.Air.Count); w.Write((byte)na); for (int i = 0; i < na; i++) { var f = d.Air[i]; w.Write(Q16(f.X0)); w.Write(Q16(f.Y0)); w.Write(Q16(f.X1)); w.Write(Q16(f.Y1)); w.Write(Cs(now - f.T0)); }
            int nh = System.Math.Min(10, d.Hazards.Count); w.Write((byte)nh); for (int i = 0; i < nh; i++) { var h = d.Hazards[i]; w.Write((byte)h.x); w.Write((byte)h.y); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((h.until - now) * 10f), 0, 255)); w.Write(h.cable); }
        }
        public class EelIn
        {
            public EelDeck.Tell Also;          // (its times count from the moment it was sent)
            public bool Has, Dead, Held, Pinned, Run; public int Phase, Mask, PinnedPole, Side, LastPole, SlamKind, CurKind, CurSide, CurDone; public float HomeX, HomeY, Hp, SlamAgo, SlamX, SlamY, DeadAgo, CurX, CurY, CurCentre, CurPhase, CurAge, CurToHit, RunX;
            public List<(float x0, float y0, float x1, float y1, float age)> Air = new List<(float, float, float, float, float)>(); public List<(int x, int y, float left, bool cable)> Haz = new List<(int, int, float, bool)>();
        }
        public static EelIn ReadEel(BinaryReader r)
        {
            var o = new EelIn { Has = r.ReadBoolean() }; if (!o.Has) return o;
            int fl = r.ReadByte(); o.Dead = (fl & 1) != 0; o.Held = (fl & 2) != 0; o.Pinned = (fl & 4) != 0; o.Run = (fl & 8) != 0; o.Phase = r.ReadByte(); o.Mask = r.ReadByte(); o.PinnedPole = r.ReadSByte(); o.Side = r.ReadSByte(); o.HomeX = r.ReadInt16() / 16f; o.HomeY = r.ReadInt16() / 16f; o.LastPole = r.ReadByte(); o.Hp = r.ReadUInt16() / 65535f;
            o.SlamAgo = r.ReadUInt16() / 100f; o.SlamKind = r.ReadByte(); o.SlamX = r.ReadInt16() / 16f; o.SlamY = r.ReadInt16() / 16f; o.DeadAgo = r.ReadUInt16() / 100f;
            o.CurKind = r.ReadByte(); if (o.CurKind != 0) { o.CurX = r.ReadInt16() / 16f; o.CurY = r.ReadInt16() / 16f; { int sd = r.ReadByte(); o.CurSide = sd & 15; o.CurDone = sd >> 4; } o.CurCentre = r.ReadInt16() / 16f; o.CurPhase = r.ReadInt16() / 16f; o.CurAge = r.ReadUInt16() / 100f; o.CurToHit = r.ReadInt16() / 100f; }
            int also = r.ReadByte(); if (also < 4) { o.Also = new EelDeck.Tell { Kind = "slap", Side = also, Centre = r.ReadInt16() / 16f, X = r.ReadInt16() / 16f, Y = r.ReadInt16() / 16f, Start = -r.ReadUInt16() / 100f, Hit = r.ReadInt16() / 100f }; }
            if (o.Run) o.RunX = r.ReadInt16() / 16f;
            int na = r.ReadByte(); for (int i = 0; i < na; i++) o.Air.Add((r.ReadInt16() / 16f, r.ReadInt16() / 16f, r.ReadInt16() / 16f, r.ReadInt16() / 16f, r.ReadUInt16() / 100f));
            int nh = r.ReadByte(); for (int i = 0; i < nh; i++) o.Haz.Add((r.ReadByte(), r.ReadByte(), r.ReadByte() / 10f, r.ReadBoolean()));
            return o;
        }
        /// <summary>On a client: the dormant deck (made by EelArena.OnEnterZone when the client loads the level) takes the host's state; the view draws it on the client's own clock (Time.time).</summary>
        public static void ApplyEel(EelIn o)
        {
            if (o == null || !o.Has) return;
            if (EelArena.Deck == null && TerrainMap.ZoneId == LabLocks.Depths3) EelArena.OnEnterZone(LabLocks.Depths3); var d = EelArena.Deck; if (d == null) return;
            float now = Time.time; d.Now = now; d.Started = true; d.Dead = o.Dead; d.Held = o.Held; d.Pinned = o.Pinned; d.Phase = o.Phase; d.PinnedPole = o.PinnedPole; d.HomeSide = o.Side; d.HomeX = o.HomeX; d.HomeYNow = o.HomeY; EelArena.LastPole = o.LastPole; d.Hp = Mathf.RoundToInt(o.Hp * EelArena.MaxHp);
            d.Poles.Clear(); for (int i = 0; i < EelFightSpec.Poles.Length; i++) if ((o.Mask & (1 << i)) != 0) d.Poles.Add(EelFightSpec.Poles[i]); else EelArena.Fell(EelFightSpec.Poles[i].x, EelFightSpec.Poles[i].y); if (EelDeck.Live && o.Pinned && o.PinnedPole >= 0) EelArena.Fell(EelFightSpec.Poles[o.PinnedPole].x, EelFightSpec.Poles[o.PinnedPole].y);
            d.LastSlamAt = now - o.SlamAgo; d.LastSlamKind = o.SlamKind; d.LastSlamX = o.SlamX; d.LastSlamY = o.SlamY; d.DeadAt = o.Dead ? now - o.DeadAgo : -99f;
            d.Cur = o.CurKind == 0 ? null : new EelDeck.Tell { Kind = o.CurKind == 1 ? "head" : o.CurKind == 2 ? "tail" : o.CurKind == 3 ? "serp" : o.CurKind == 5 ? "bite" : o.CurKind == 6 ? "fall" : o.CurKind == 7 ? "sweep" : o.CurKind == 8 ? "grab" : o.CurKind == 9 ? "hurl" : o.CurKind == 10 ? "whole" : o.CurKind == 11 ? "strike" : o.CurKind == 12 ? "hunt" : o.CurKind == 13 ? "coil" : o.CurKind == 14 ? "pipes" : o.CurKind == 15 ? "whip" : "serp2", X = o.CurX, Y = o.CurY, Side = o.CurSide, Done = o.CurDone, Centre = o.CurCentre, SerpPhase = o.CurPhase, Start = now - o.CurAge, Hit = now + o.CurToHit };
            d.Also = o.Also == null ? null : new EelDeck.Tell { Kind = "slap", Side = o.Also.Side, Centre = o.Also.Centre, X = o.Also.X, Y = o.Also.Y, Start = now + o.Also.Start, Hit = now + o.Also.Hit };
            d.Follow(now);
            d.NetRun(o.Run, o.RunX, o.CurCentre, o.CurPhase);
            d.Air.Clear(); foreach (var f in o.Air) d.Air.Add(new EelDeck.Flying { X0 = f.x0, Y0 = f.y0, X1 = f.x1, Y1 = f.y1, T0 = now - f.age, Land = now - f.age + EelDeck.FlightSeconds, Tx = Mathf.FloorToInt(f.x1), Ty = Mathf.FloorToInt(f.y1) });
            d.Hazards.Clear(); foreach (var h in o.Haz) d.Hazards.Add((h.x, h.y, now + h.left, h.cable));
        }


        // ------------------------------------------------------------------ 2026-12-07: what the hazard bosses carry besides hazards (every one a Mutant the host ticks, so a client had nothing): the Choir's three lamps, the Grinder's three crew and its rubble mounds,
        // the Specimen's eye and its cord charge (its shots are BulletKit events now). Units: kind (1 lamp, 2 crew, 3 eye), index, up (lit / alive), position 1/16 tile; eye: + charge byte. Mounds: tile x, y (16 bit: maps pass 255 tiles), tenths of a second left.
        // The client builds real Mutants for the units (so the unit view and the lists the views read work as on the host); at most ~100 bytes.
        public class PropsIn { public GrinderBody.NetIn Grinder; public byte[] Stones; public List<(int kind, int idx, bool up, float x, float y, int charge)> Units = new List<(int, int, bool, float, float, int)>(); public List<(int x, int y, float left)> Mounds = new List<(int, int, float)>(); public List<(float x, float y, float dx, float dy, int kind, float age)> Orbs = new List<(float, float, float, float, int, float)>(); }
        public static void WriteProps(BinaryWriter w)
        {
            float now = Time.time; var us = new List<(int kind, int idx, bool up, float x, float y, int charge)>();
            for (int i = 0; i < SingerBoss.Lamps.Count; i++) { var l = SingerBoss.Lamps[i]; if (l.U == null) continue; var (x, y) = Ballistics.Pos(l.U); us.Add((1, i, !l.Down, x, y, 0)); }
            if (SpecimenGrown.Eye != null) { var (x, y) = Ballistics.Pos(SpecimenGrown.Eye); us.Add((3, 0, SpecimenGrown.EyeAlive, x, y, Mathf.RoundToInt(SpecimenGrown.EyeChargeT * 255f))); }
            w.Write((byte)us.Count); foreach (var u in us) { w.Write((byte)u.kind); w.Write((byte)u.idx); w.Write(u.up); w.Write(Q16(u.x)); w.Write(Q16(u.y)); if (u.kind == 3) w.Write((byte)u.charge); }
            var ms = ExcavatorBoss.Mounds; w.Write((byte)ms.Count); foreach (var m in ms) { w.Write((ushort)m.X); w.Write((ushort)m.Y); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((m.Until - now) * 10f), 0, 255)); }
            // the Specimen's storm orbs (the vat's own ride in the brain block)
            Stalagmites.Write(w); GrinderBody.Write(w);      // 2026-12-10: the Grinder's body (1 byte, 17 while it is out; Yan OK'd the bytes)
            var os = BrainBoss.Current == null ? BrainBoss.Orbs.Take(20).ToList() : new List<BrainBoss.Orb>(); w.Write((byte)os.Count);
            foreach (var o in os) { w.Write(Q16(o.X)); w.Write(Q16(o.Y)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(o.Dx * 100f), -100, 100)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(o.Dy * 100f), -100, 100)); w.Write((byte)(o.Kind == "bolt" ? 1 : o.Kind == "void" ? 2 : o.Kind == "shard" ? 3 : 0)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(o.Age * 50f), 0, 255)); }
        }
        public static PropsIn ReadProps(BinaryReader r)
        {
            var o = new PropsIn(); int n = r.ReadByte();
            for (int i = 0; i < n; i++) { int k = r.ReadByte(), ix = r.ReadByte(); bool up = r.ReadBoolean(); float x = r.ReadInt16() / 16f, y = r.ReadInt16() / 16f; o.Units.Add((k, ix, up, x, y, k == 3 ? r.ReadByte() : 0)); }
            n = r.ReadByte(); for (int i = 0; i < n; i++) o.Mounds.Add((r.ReadUInt16(), r.ReadUInt16(), r.ReadByte() / 10f));
            o.Stones = Stalagmites.Read(r); o.Grinder = GrinderBody.Read(r);
            n = r.ReadByte(); for (int i = 0; i < n; i++) o.Orbs.Add((r.ReadInt16() / 16f, r.ReadInt16() / 16f, r.ReadSByte() / 100f, r.ReadSByte() / 100f, r.ReadByte(), r.ReadByte() / 50f));
            return o;
        }
        static readonly Dictionary<(int, int), Mutant> _props = new Dictionary<(int, int), Mutant>();
        /// <summary>On a client: the units, mounds and beams are the host's. An empty PropsIn clears them all.</summary>
        public static void ApplyProps(PropsIn o)
        {
            if (o == null) return; float now = Time.time; var seen = new HashSet<(int, int)>();
            foreach (var u in o.Units)
            {
                var key = (u.kind, u.idx); seen.Add(key);
                if (!_props.TryGetValue(key, out var m))
                {
                    var (name, def, hp) = u.kind == 1 ? ("Choir Lamp", SingerBoss.LampDef, SingerBoss.LampHp) : (SpecimenGrown.EyeName, SpecimenGrown.EyeDef, SpecimenGrown.EyeHp);
                    m = new Mutant(name, 0, 0, def) { Hp = hp, MaxHp = hp, IsAggroed = true }; _props[key] = m;
                }
                int tx = Mathf.FloorToInt(u.x), ty = Mathf.FloorToInt(u.y); m.X = tx; m.Y = ty; Rt.SetOffset(m, u.x - tx - 0.5f, u.y - ty - 0.5f); m.Hp = u.up ? m.MaxHp : 0;
                bool inList = EncounterState.Enemies.Contains(m); if (u.up && !inList) EncounterState.Enemies.Add(m); else if (!u.up && inList) EncounterState.Enemies.Remove(m);
            }
            foreach (var key in _props.Keys.Where(k => !seen.Contains(k)).ToList()) { EncounterState.Enemies.Remove(_props[key]); _props.Remove(key); }
            SingerBoss.Lamps.Clear();
            foreach (var u in o.Units.OrderBy(q => q.idx))
            {
                var m = _props[(u.kind, u.idx)];
                if (u.kind == 1) SingerBoss.Lamps.Add(new SingerBoss.Lamp { U = m, DownUntil = u.up ? -1f : now + 1f });
                else { if (SpecimenGrown.Eye != m) SpecimenGrown.Eye = m; SpecimenGrown.NetEye(u.up, u.charge / 255f); }
            }
            if (!seen.Any(k => k.Item1 == 3)) SpecimenGrown.Eye = null;
            ExcavatorBoss.NetMounds(o.Mounds); Stalagmites.Apply(o.Stones); GrinderBody.Apply(o.Grinder ?? new GrinderBody.NetIn());
            if (BrainBoss.Current == null) { BrainBoss.Orbs.Clear(); foreach (var q in o.Orbs) BrainBoss.Orbs.Add(new BrainBoss.Orb { X = q.x, Y = q.y, Dx = q.dx, Dy = q.dy, Kind = q.kind == 1 ? "bolt" : q.kind == 2 ? "void" : q.kind == 3 ? "shard" : "ring", Look = q.kind == 3 ? "crate" : null, Age = q.age }); }
        }

        // ------------------------------------------------------------------ 2026-12-07: the hazard kit (Hazards.cs): every boss's telegraphs and dangers in one block. Per hazard 17 bytes: shape (low 2 bits) and the kind (index in HazardKinds) in one byte, the tint in its own (2026-12-10),
        // A and B as 1/16 tiles (DISC: R in B.x; RING: R in B.x; CONE: reach in B.x and angle in B.y), width or span as a byte (x20 / half degrees), age, time to bright and time to grey (1/100 s). The client's copy only draws.
        public static readonly string[] HazardKinds = { "", "beam", "disc", "lane", "rush", "ring", "cone", "spin", "stick", "erupt", "rake", "charge", "echo", "burrow" };
        /// <summary>2026-12-22: the Elder Gaunt's marks go before the far end of his horde. The enemy list fills the packet, so with 30 mutants on the map a friend saw no marks at all; during his fight (no eel, no executions there) the enemies leave room for them.</summary>
        static int GauntMarks() => GauntBoss.Current == null ? 0 : 17 * System.Math.Min(Hazards.NetCap, Hazards.All.Count);
        public static void WriteHazards(BinaryWriter w)
        {
            w.Flush(); int room = Packet - (int)w.BaseStream.Length - 1 - (GauntBoss.Current != null ? 30 + TalkBox.NetReserve() + DoorAnim.NetReserve() : 110 + 180 + 90); float now = Time.time;      // (the eel's block (<= 170 bytes) and the executions follow)
            var hs = Hazards.All.Where(h => now < h.GoneAt).Take(System.Math.Max(0, System.Math.Min(Hazards.NetCap, room / 17))).ToList(); w.Write((byte)hs.Count);
            short Q(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 16f), -32000, 32000);
            foreach (var h in hs)
            {
                w.Write((byte)((int)h.Shape | (System.Math.Max(0, System.Array.IndexOf(HazardKinds, h.Kind)) << 2))); w.Write((byte)System.Math.Max(0, System.Array.IndexOf(Hazards.Tints, h.Tint)));   // 2026-12-10 (review B5): the tint has its own byte (the 3-bit field was full at 8 tints; a 9th would have corrupted the kind)
                bool line = h.Shape == HazardShape.Line; w.Write(Q(h.Ax)); w.Write(Q(h.Ay));
                if (line) { w.Write(Q(h.Bx)); w.Write(Q(h.By)); } else { w.Write(Q(h.R)); w.Write(Q(h.Shape == HazardShape.Cone ? h.Angle / 16f : 0f)); }
                w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((h.Shape == HazardShape.Cone ? h.Span * 0.5f : h.Width * 20f)), 0, 255));
                w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((now - h.Born) * 100f), 0, 65535)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt((h.TautAt - now) * 100f), -32000, 32000)); w.Write((short)Mathf.Clamp(Mathf.RoundToInt((h.SlackAt - now) * 100f), -32000, 32000));
            }
        }

        // ------------------------------------------------------------------ 2026-12-15: the bullet kit (BulletKit.cs) and a frame boss (BossFrame.cs). The frame: has, the unit's id, phase, flags (started 1, drained 2, winding 4,
        // hopping out 8, landing 16), the move. Then the pattern events of the last BulletKit.ResendFor s, the newest that fit, oldest first: seq, pattern, age (ms), and 18 bytes of origin, angle, target, seed,
        // phase, look (a Pop: the bullet id). Clients expand the events themselves (BulletKit.Apply) and fast-forward by the age; they never hurt anyone (the host does and sends Pops).
        public class BulletsIn { public bool Has; public int Id, Phase, Flags; public string Doing = ""; public List<PatternEvent> Events = new List<PatternEvent>(), Pulses = new List<PatternEvent>(); }
        // ---- 2026-12-17: the swarm prototype (Swarm.cs). Start (source, count, seed, epoch) + the flame cones of the last 0.15 s; the client runs the same cheap sim for the look.
        public class SwarmIn { public List<FirePools.Pool> Pools; public bool On, Run; public byte Epoch; public int FuelWho = -1, Fuel, Holding = -1; public float X, Y, HoldLeft; public ushort Target; public int Seed; public List<Swarm.Flame> Flames = new List<Swarm.Flame>(); }
        public static void WriteSwarm(BinaryWriter w)
        {
            int np = Mathf.Min(FirePools.NetMax, FirePools.All.Count); w.Write((byte)((Swarm.On ? 1 : 0) | (Swarm.Run ? 2 : 0) | (np > 0 ? 4 : 0)));
            if (np > 0) { w.Write((byte)np); float tn = Time.time; for (int i = FirePools.All.Count - np; i < FirePools.All.Count; i++) { var fp = FirePools.All[i]; w.Write(fp.X); w.Write(fp.Y); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((fp.Until - tn) * 10f), 1, 255)); } }   // 2026-12-18: the molotov pools (x, y, tenths of a second left), also with no swarm
            if (!Swarm.On) return;
            w.Write((byte)Swarm.Epoch); w.Write(Swarm.OX); w.Write(Swarm.OY); w.Write((ushort)Swarm.Target); w.Write(Swarm.Seed);
            float now = Time.time; var fl = Swarm.Flames; int n = 0; for (int i = fl.Count - 1; i >= 0 && n < 4; i--) if (now - fl[i].T <= Swarm.FlameLife) n++;
            w.Write((byte)n); for (int i = fl.Count - 1, k = 0; i >= 0 && k < n; i--) if (now - fl[i].T <= Swarm.FlameLife) { var c = fl[i]; w.Write(c.X); w.Write(c.Y); w.Write(c.DX); w.Write(c.DY); k++; }
            int who = -1; for (int i = 0; i < Player.All.Count && who < 0; i++) if (Swarm.Fuel.ContainsKey(Player.All[i])) who = i; w.Write((sbyte)who); if (who >= 0) w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(Swarm.Fuel[Player.All[who]]), 0, 255));
            w.Write((sbyte)Swarm.Holding); if (Swarm.Holding >= 0) w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(Swarm.HoldLeft * 8f), 0, 255));   // the hold room's door: which, and eighths of a second to go   // the one flamethrower's carrier (index in Player.All) and its fuel
        }
        public static SwarmIn ReadSwarm(BinaryReader r)
        {
            int sf = r.ReadByte(); var o = new SwarmIn { On = (sf & 1) != 0, Run = (sf & 2) != 0 };
            if ((sf & 4) != 0) { o.Pools = new List<FirePools.Pool>(); int np = r.ReadByte(); for (int i = 0; i < np; i++) o.Pools.Add(new FirePools.Pool { X = r.ReadSingle(), Y = r.ReadSingle(), Until = Time.time + r.ReadByte() / 10f }); }
            if (!o.On) return o;
            o.Epoch = r.ReadByte(); o.X = r.ReadSingle(); o.Y = r.ReadSingle(); o.Target = r.ReadUInt16(); o.Seed = r.ReadInt32(); int n = r.ReadByte();
            for (int i = 0; i < n; i++) o.Flames.Add(new Swarm.Flame { X = r.ReadSingle(), Y = r.ReadSingle(), DX = r.ReadSingle(), DY = r.ReadSingle(), T = Time.time });
            o.FuelWho = r.ReadSByte(); if (o.FuelWho >= 0) o.Fuel = r.ReadByte();
            o.Holding = r.ReadSByte(); if (o.Holding >= 0) o.HoldLeft = r.ReadByte() / 8f;
            return o;
        }
        public static void ApplySwarm(SwarmIn o)
        {
            FirePools.ApplyNet(o?.Pools);
            if (o == null || !o.On) { if (Swarm.On) Swarm.Stop(); return; }
            if (!Swarm.On || Swarm.Epoch != o.Epoch) Swarm.Start(o.X, o.Y, o.Target, o.Seed, o.Epoch, o.Run);
            Swarm.Target = o.Target; Swarm.Run = o.Run; Swarm.Holding = o.Holding; Swarm.HoldLeft = o.HoldLeft; Swarm.NetFlames.Clear(); Swarm.NetFlames.AddRange(o.Flames);
            Swarm.Fuel.Clear(); if (o.FuelWho >= 0 && o.FuelWho < Player.All.Count) Swarm.Fuel[Player.All[o.FuelWho]] = o.Fuel;
        }
        public static void WriteBullets(BinaryWriter w)
        {
            float now = Time.time; var f = BossFrame.Current; bool has = f != null && !f.IsMirror && f.Unit != null && EncounterState.Enemies.Contains(f.Unit); w.Write(has);
            if (has) { w.Write((ushort)IdOf(f.Unit)); w.Write((byte)f.Phase); w.Write((byte)((f.Started ? 1 : 0) | (f.Drained ? 2 : 0) | (f.Winding ? 4 : 0) | (f.HoppingOut ? 8 : 0) | (f.Landing ? 16 : 0) | (f.FaceLeft ? 32 : 0) | (f.Moving ? 64 : 0))); w.Write(f.Doing ?? ""); }
            w.Flush(); int room = Packet - (int)w.BaseStream.Length - 1 - 110 - 180 - 90;                 // (the swarm block (<= 85 bytes), the eel's block and the executions follow, as for the hazards)
            var s = BulletKit.Sent; int n = 0, used = 0;
            for (int i = s.Count - 1; i >= 0 && n < BulletKit.NetCap; i--) { int sz = s[i].Pattern == Pat.Pop ? 11 : 29; if (used + sz > room) break; used += sz; n++; }   // shortcut: the newest win when the packet is full; an older event the client never got is lost (it can't be resent past ResendFor)
            w.Write((byte)n);
            for (int i = s.Count - n; i < s.Count; i++)
            {
                var e = s[i]; w.Write(e.Seq); w.Write((byte)e.Pattern); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((now - e.Start) * 1000f), 0, 65535));
                if (e.Pattern == Pat.Pop) { w.Write(e.PopId); continue; }
                w.Write(e.Ox); w.Write(e.Oy); w.Write(e.Angle); w.Write(e.Tx); w.Write(e.Ty); w.Write(e.Seed); w.Write(e.Phase); w.Write(e.Look);
            }
            int np = System.Math.Min(8, BulletKit.Pulses.Count); w.Write((byte)np);                 // every pulse so far (3 cracks a fight), 15 bytes each: a client that missed one still breaks the same cover
            for (int i = BulletKit.Pulses.Count - np; i < BulletKit.Pulses.Count; i++) { var e = BulletKit.Pulses[i]; w.Write(e.Seq); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((now - e.Start) * 1000f), 0, 65535)); w.Write(e.Ox); w.Write(e.Oy); w.Write(e.Phase); }
        }
        public static BulletsIn ReadBullets(BinaryReader r)
        {
            var o = new BulletsIn { Has = r.ReadBoolean() };
            if (o.Has) { o.Id = r.ReadUInt16(); o.Phase = r.ReadByte(); o.Flags = r.ReadByte(); o.Doing = r.ReadString(); }
            int n = r.ReadByte();
            for (int i = 0; i < n; i++)
            {
                var e = new PatternEvent { Seq = r.ReadInt32(), Pattern = (Pat)r.ReadByte(), Start = r.ReadUInt16() / 1000f };   // Start holds the age until Apply
                if (e.Pattern == Pat.Pop) e.PopId = r.ReadInt32();
                else { e.Ox = r.ReadSingle(); e.Oy = r.ReadSingle(); e.Angle = r.ReadSingle(); e.Tx = r.ReadSingle(); e.Ty = r.ReadSingle(); e.Seed = r.ReadUInt16(); e.Phase = r.ReadByte(); e.Look = r.ReadByte(); }
                o.Events.Add(e);
            }
            n = r.ReadByte(); for (int i = 0; i < n; i++) o.Pulses.Add(new PatternEvent { Seq = r.ReadInt32(), Pattern = Pat.Pulse, Start = r.ReadUInt16() / 1000f, Ox = r.ReadSingle(), Oy = r.ReadSingle(), Phase = r.ReadByte() });
            return o;
        }
        public static void ApplyBullets(BulletsIn o)
        {
            if (o == null) return; float now = Time.time;
            if (o.Has && Mirror.TryGetValue(o.Id, out var m))
            {
                var f = BossFrame.Current; if (f == null || !f.IsMirror) BossFrame.Current = f = new BossFrame { IsMirror = true };
                f.Unit = m; f.Phase = o.Phase; f.Started = (o.Flags & 1) != 0; f.Drained = (o.Flags & 2) != 0; f.MWinding = (o.Flags & 4) != 0; f.HopUntil = (o.Flags & 8) != 0 ? now : -1f; f.LandUntil = (o.Flags & 16) != 0 ? now : -1f; f.FaceLeft = (o.Flags & 32) != 0; f.MMoving = (o.Flags & 64) != 0; f.MDoing = o.Doing;
            }
            else if (!o.Has && BossFrame.Current?.IsMirror == true) BossFrame.Reset();
            if (!o.Has || (o.Flags & 2) != 0) { BulletKit.Count = 0; BulletKit.Waves.Clear(); }      // the host wipes the air when the boss drains or goes: so does the friend
            foreach (var e in o.Events) { var x = e; x.Start = now - e.Start; BulletKit.Apply(x); }
            foreach (var e in o.Pulses) { var x = e; x.Start = now - e.Start; BulletKit.ApplyPulse(x); }
        }
        public class HazardIn { public int Shape, Tint, Kind; public float Ax, Ay, Bx, By, R, Angle, Param, Age, Taut, Slack; }
        public static List<HazardIn> ReadHazards(BinaryReader r)
        {
            var l = new List<HazardIn>(); int n = r.ReadByte();
            for (int i = 0; i < n; i++)
            {
                int b0 = r.ReadByte(); var o = new HazardIn { Shape = b0 & 3, Kind = b0 >> 2, Tint = r.ReadByte() }; o.Ax = r.ReadInt16() / 16f; o.Ay = r.ReadInt16() / 16f; float c = r.ReadInt16() / 16f, d = r.ReadInt16() / 16f;
                if (o.Shape == (int)HazardShape.Line) { o.Bx = c; o.By = d; } else { o.R = c; o.Angle = d * 16f; }
                o.Param = r.ReadByte(); o.Age = r.ReadUInt16() / 100f; o.Taut = r.ReadInt16() / 100f; o.Slack = r.ReadInt16() / 100f; l.Add(o);
            }
            return l;
        }
        /// <summary>On a client: the hazard list is the host's (rebuilt each snapshot; the friend's frame runs Hazards.Tick, which only expires them there).</summary>
        public static void ApplyHazards(List<HazardIn> l)
        {
            if (l == null) return; Hazards.All.Clear(); float now = Time.time;
            foreach (var o in l)
            {
                var z = new Hazard { Shape = (HazardShape)o.Shape, Tint = Hazards.Tints[System.Math.Min(Hazards.Tints.Length - 1, o.Tint)], Kind = HazardKinds[System.Math.Min(HazardKinds.Length - 1, o.Kind)], Ax = o.Ax, Ay = o.Ay, Bx = o.Bx, By = o.By, R = o.R, Angle = o.Angle,
                    Born = now - o.Age, TautAt = now + o.Taut, SlackAt = now + o.Slack, GoneAt = now + o.Slack + Hazards.Recovery, Snapped = true };
                if (z.Shape == HazardShape.Cone) z.Span = o.Param * 2f; else z.Width = o.Param / 20f; Hazards.All.Add(z);
            }
        }
        static IEnumerable<Mutant> Enemies()
        {
            Tables(); var ps = Player.All.Where(p => p.IsAlive()).ToList(); if (ps.Count == 0) ps = Player.All.ToList();
            return EncounterState.Enemies.Where(e => e != null && !BrainBoss.Is(e) && !WeaverBoss.Is(e) && !EelArena.Is(e) && (e is HumanEnemy || e.Db != null && _mutIdx.ContainsKey(e.Db)))
                .OrderBy(e => ps.Count == 0 ? 0 : ps.Min(p => (p.X - e.X) * (p.X - e.X) + (p.Y - e.Y) * (p.Y - e.Y)));
        }

        // ------------------------------------------------------------------ the client
        public class Entry { public int Id, A, B, Fr, X, Y, Hp, Alert, Atk, AtkT, D1, D2, GPose, GT; public bool Human, Alive, Aggro, Spotted, Calling, Cloaked; public float Ox, Oy; }
        public class FxIn { public int Seq, Kind, Weapon, Rounds, FromX, FromY, ToX, ToY, Overkill; public byte ActorT, TargetT; public ulong Actor, Target; public int Flags; public float EndX, EndY, Seconds; public string Px; }
        public class WorldIn { public Growths.In Knot; public (bool on, OrderlyRoach.Leg leg) Roach; public List<ThrownIn> Thrown; public SwarmIn Swarm; public List<DoorAnim.In> Doors; public byte T5, PrB; public short PrX, PrY; public ushort Keys; public Cine.NetIn Cine; public SceneIn Scene; public List<TalkBox.PageIn> Talk; public List<ExecIn> Execs; public List<BossIn> Bosses; public BrainIn Brain; public WeaverIn Weaver; public List<HazardIn> Hazards; public BulletsIn Bullets; public PropsIn Props; public EelIn Eel; public bool Slow; public float Stop; public List<(int seq, string text)> Logs = new List<(int, string)>(); public List<(int seq, byte t, ulong who, int kind, string text)> Nums = new List<(int, byte, ulong, int, string)>(); public List<FxIn> Fx = new List<FxIn>(); public List<Entry> Enemies = new List<Entry>(); }
        public static WorldIn Read(BinaryReader r)
        {
            var o = new WorldIn { Slow = r.ReadBoolean(), Stop = r.ReadSingle() };
            int n = r.ReadByte(); for (int i = 0; i < n; i++) o.Logs.Add((r.ReadInt32(), r.ReadString()));
            n = r.ReadByte(); for (int i = 0; i < n; i++) { int seq = r.ReadInt32(); byte t = r.ReadByte(); ulong who = r.ReadUInt64(); int kind = r.ReadByte(); o.Nums.Add((seq, t, who, kind, r.ReadString())); }
            n = r.ReadByte();
            for (int i = 0; i < n; i++)
            {
                var f = new FxIn { Seq = r.ReadInt32(), Kind = r.ReadByte(), ActorT = r.ReadByte(), Actor = r.ReadUInt64(), TargetT = r.ReadByte(), Target = r.ReadUInt64(), Weapon = r.ReadUInt16(), Flags = r.ReadByte(), Rounds = r.ReadByte() };
                f.FromX = r.ReadInt16(); f.FromY = r.ReadInt16(); f.ToX = r.ReadInt16(); f.ToY = r.ReadInt16(); f.EndX = r.ReadSingle(); f.EndY = r.ReadSingle(); f.Overkill = r.ReadInt16(); f.Seconds = r.ReadSingle();
                if (f.Kind == Px) f.Px = r.ReadString(); o.Fx.Add(f);
            }
            n = r.ReadByte();
            for (int i = 0; i < n; i++)
            {
                var e = new Entry { Id = r.ReadUInt16() }; int fl = r.ReadByte(); e.Human = (fl & 1) != 0; e.Alive = (fl & 2) != 0; e.Aggro = (fl & 4) != 0; e.Spotted = (fl & 8) != 0; e.Calling = (fl & 16) != 0; e.Cloaked = (fl & 32) != 0; e.A = r.ReadUInt16(); e.B = r.ReadUInt16(); e.Fr = r.ReadByte();
                e.X = r.ReadInt16(); e.Y = r.ReadInt16(); e.Ox = r.ReadSByte() / 127f; e.Oy = r.ReadSByte() / 127f; e.Hp = r.ReadUInt16(); e.Alert = r.ReadByte(); if ((fl & 64) != 0) { e.Atk = r.ReadByte(); e.AtkT = r.ReadByte(); e.D1 = r.ReadSByte(); e.D2 = r.ReadSByte(); } if ((fl & 128) != 0) { e.GPose = r.ReadByte(); e.GT = r.ReadByte(); } o.Enemies.Add(e);
            }
            o.Bosses = ReadBosses(r);
            o.Brain = ReadBrain(r);
            o.Weaver = ReadWeaver(r);
            o.Props = ReadProps(r); o.Knot = Growths.Read(r);
            o.Hazards = ReadHazards(r);
            o.Bullets = ReadBullets(r);
            o.Swarm = ReadSwarm(r);
            o.Eel = ReadEel(r); o.Roach = ReadRoach(r);
            o.Execs = ReadExecs(r); o.Cine = Cine.Read(r); o.Scene = ReadScene(r); o.Talk = TalkBox.Read(r); o.Doors = DoorAnim.Read(r); o.PrB = r.ReadByte(); if ((o.PrB & 1) != 0) { o.PrX = r.ReadInt16(); o.PrY = r.ReadInt16(); } o.T5 = r.ReadByte(); o.Keys = r.ReadUInt16(); o.Thrown = ReadThrown(r);
            return o;
        }

        static readonly Dictionary<int, Mutant> Mirror = new Dictionary<int, Mutant>(); static int _seenLog, _seenNum, _seenFx, _seenBark; static bool _hostCam;
        // ------------------------------------------------------------------ 2026-12-27: thrown weapons (in the air, stuck in a body or in cover, lying where they fell). Melee.cs runs them on the host; a friend only draws.
        // Per entry: id, kind, weapon index, then: air = x, y, spin angle, heading, speed, height (15 bytes in all); cover = tile, point, angle (15); body = the enemy, angle, side + pulling (10); floor = point, angle (11).
        public class ThrownIn { public int Id, Kind, Wep, Unit, Tx, Ty, Flags; public float X, Y, Deg, Dir, Speed, H; }
        public const int ThrownMax = 16, ThrownBytes = 15;
        class Tag { public ushort Id; }
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, Tag> ThrownTags = new System.Runtime.CompilerServices.ConditionalWeakTable<object, Tag>(); static ushort _nextThrown;
        static readonly Dictionary<int, object> ThrownById = new Dictionary<int, object>();   // client: the object drawn for each id (the view keeps its sprite by object)
        static readonly List<(object o, int kind, InventoryItem item)> _thrown = new List<(object, int, InventoryItem)>();
        static bool NearFriend(float x, float y) { for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p != Player.Current && System.Math.Abs(p.X - x) <= 20f && System.Math.Abs(p.Y - y) <= 14f) return true; } return false; }
        static readonly System.Comparison<(object o, int kind, InventoryItem item)> ByFriend = (a, b) => FriendDist(a.o).CompareTo(FriendDist(b.o));
        static float FriendDist(object o)
        {
            float x, y;
            if (o is GameCore.Melee.Flying f) { x = f.X; y = f.Y; } else if (o is GameCore.Melee.Lodged l) { x = l.Wx; y = l.Wy; } else if (o is GameCore.Melee.Stuck s) { x = s.In.X; y = s.In.Y; } else { var g = (GameCore.Melee.Lying)o; x = g.Wx; y = g.Wy; }
            float best = 1e9f; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p != Player.Current) best = System.Math.Min(best, (p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y)); }
            return best;
        }
        static void WriteThrown(BinaryWriter w)
        {
            _thrown.Clear();
            for (int i = 0; i < GameCore.Melee.Air.Count; i++) if (!GameCore.Melee.Air[i].Owned) _thrown.Add((GameCore.Melee.Air[i], 0, GameCore.Melee.Air[i].Item));   // (an owned one is the Verger's scythe: it travels with him)
            for (int i = 0; i < GameCore.Melee.InBodies.Count; i++) _thrown.Add((GameCore.Melee.InBodies[i], 2, GameCore.Melee.InBodies[i].Item));
            for (int i = 0; i < GameCore.Melee.InCover.Count; i++) if (NearFriend(GameCore.Melee.InCover[i].X, GameCore.Melee.InCover[i].Y)) _thrown.Add((GameCore.Melee.InCover[i], 1, GameCore.Melee.InCover[i].Item));
            for (int i = GameCore.Melee.OnFloor.Count - 1; i >= 0; i--) if (TerrainMap.GroundItems.Contains(GameCore.Melee.OnFloor[i].G) && NearFriend(GameCore.Melee.OnFloor[i].Wx, GameCore.Melee.OnFloor[i].Wy)) _thrown.Add((GameCore.Melee.OnFloor[i], 3, GameCore.Melee.OnFloor[i].G.Item));
            _thrown.Sort(ByFriend);                                                             // the nearest to a friend first: they are what a full packet keeps
            w.Flush(); int n = System.Math.Max(0, System.Math.Min(System.Math.Min(ThrownMax, _thrown.Count), (Packet - (int)w.BaseStream.Length - 1) / ThrownBytes));
            w.Write((byte)n);
            short Q(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 16f), -32000, 32000);
            for (int i = 0; i < n; i++)
            {
                var (o, kind, item) = _thrown[i];
                if (!ThrownTags.TryGetValue(o, out var tag)) { tag = new Tag { Id = ++_nextThrown }; ThrownTags.Add(o, tag); }
                w.Write(tag.Id); w.Write((byte)kind); w.Write((ushort)Idx(_wepIdx, WeaponDatabase.Get(item.Category ?? "melee", item.Key)));
                if (o is GameCore.Melee.Flying f) { w.Write(Q(f.X)); w.Write(Q(f.Y)); w.Write((short)Mathf.RoundToInt(Mathf.Repeat(f.Deg, 360f))); w.Write((short)Mathf.RoundToInt(Mathf.Atan2(f.Dy, f.Dx) * Mathf.Rad2Deg)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(f.Speed * 4f), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(f.H * 100f), 0, 255)); }
                else if (o is GameCore.Melee.Lodged l) { w.Write((short)l.X); w.Write((short)l.Y); w.Write(Q(l.Wx)); w.Write(Q(l.Wy)); w.Write((short)Mathf.RoundToInt(l.Deg)); }
                else if (o is GameCore.Melee.Stuck s) { w.Write((ushort)IdOf(s.In)); w.Write((short)Mathf.RoundToInt(s.Deg)); w.Write((byte)((s.Side >= 0f ? 1 : 0) | (s.Pulling ? 2 : 0))); }
                else { var g = (GameCore.Melee.Lying)o; w.Write(Q(g.Wx)); w.Write(Q(g.Wy)); w.Write((short)Mathf.RoundToInt(g.Deg)); }
            }
        }
        static List<ThrownIn> ReadThrown(BinaryReader r)
        {
            int n = r.ReadByte(); var l = new List<ThrownIn>(n); float P() => r.ReadInt16() / 16f;
            for (int i = 0; i < n; i++)
            {
                var t = new ThrownIn { Id = r.ReadUInt16(), Kind = r.ReadByte(), Wep = r.ReadUInt16() };
                if (t.Kind == 0) { t.X = P(); t.Y = P(); t.Deg = r.ReadInt16(); t.Dir = r.ReadInt16(); t.Speed = r.ReadByte() / 4f; t.H = r.ReadByte() / 100f; }
                else if (t.Kind == 1) { t.Tx = r.ReadInt16(); t.Ty = r.ReadInt16(); t.X = P(); t.Y = P(); t.Deg = r.ReadInt16(); }
                else if (t.Kind == 2) { t.Unit = r.ReadUInt16(); t.Deg = r.ReadInt16(); t.Flags = r.ReadByte(); }
                else { t.X = P(); t.Y = P(); t.Deg = r.ReadInt16(); }
                l.Add(t);
            }
            return l;
        }
        /// <summary>On a client: Melee's lists are the host's, rebuilt each snapshot (the objects kept by id). The Verger's scythe in Air is left alone.</summary>
        static void ApplyThrown(List<ThrownIn> l)
        {
            GameCore.Melee.Air.RemoveAll(f => !f.Owned); GameCore.Melee.InBodies.Clear(); GameCore.Melee.InCover.Clear(); GameCore.Melee.OnFloor.Clear();
            if (l == null) return; Tables();
            foreach (var t in l)
            {
                if (t.Wep >= _wep.Count) continue;
                var (cat, key) = _wep[t.Wep]; ThrownById.TryGetValue(t.Id, out var had);
                InventoryItem Item() => new InventoryItem { Id = $"weapon_{cat}_{key}", Name = WeaponDatabase.Get(cat, key).Name, Type = "weapon", Category = cat, Key = key, Qty = 1 };
                if (t.Kind == 0) { var f = had as GameCore.Melee.Flying ?? new GameCore.Melee.Flying { Item = Item() }; float a = t.Dir * Mathf.Deg2Rad; f.X = t.X; f.Y = t.Y; f.Dx = Mathf.Cos(a); f.Dy = Mathf.Sin(a); f.Deg = t.Deg; f.Spin = f.Dx >= 0f ? -900f : 900f; f.Speed = t.Speed; f.H = t.H; GameCore.Melee.Air.Add(f); ThrownById[t.Id] = f; }
                else if (t.Kind == 1) { var c = had as GameCore.Melee.Lodged ?? new GameCore.Melee.Lodged { Item = Item() }; c.X = t.Tx; c.Y = t.Ty; c.Wx = t.X; c.Wy = t.Y; c.Deg = t.Deg; GameCore.Melee.InCover.Add(c); ThrownById[t.Id] = c; }
                else if (t.Kind == 2) { if (!Mirror.TryGetValue(t.Unit, out var m)) continue; var s = had as GameCore.Melee.Stuck ?? new GameCore.Melee.Stuck { Item = Item() }; s.In = m; s.Deg = t.Deg; s.Side = (t.Flags & 1) != 0 ? 1f : -1f; s.Pulling = (t.Flags & 2) != 0; GameCore.Melee.InBodies.Add(s); ThrownById[t.Id] = s; }
                else { var g = had as GameCore.Melee.Lying ?? new GameCore.Melee.Lying { G = new GroundItem { Item = Item() } }; g.G.X = Mathf.FloorToInt(t.X); g.G.Y = Mathf.FloorToInt(t.Y); g.Wx = t.X; g.Wy = t.Y; g.Deg = t.Deg; GameCore.Melee.OnFloor.Add(g); ThrownById[t.Id] = g; }
            }
        }

        public static void ResetClient() { Boss.Fights.RemoveAll(f => f.Mirror); ApplyThrown(null); ThrownById.Clear(); Mirror.Clear(); ApplyProps(new PropsIn()); _seenLog = _seenNum = _seenFx = _seenBark = 0; _hostCam = false; DoorAnim.ResetClient(); Execution.Reset(); BulletKit.Reset(); VergerScythe.Reset(); VergerPhase2.Reset(); if (BossFrame.Current?.IsMirror == true) BossFrame.Reset(); }
        static ICombatant Resolve(byte t, ulong id) => t == 1 ? Net.PlayerOf(id) : t == 2 && Mirror.TryGetValue((int)id, out var m) ? m : null;

        /// <summary>On a client: the clock, the lines, the numbers, the effects and the enemies of the host's snapshot.</summary>
        public static void Apply(WorldIn o)
        {
            if (o == null) return; Tables();
            if (o.Slow != Rt.SlowMo) Rt.SetSlow(o.Slow);                                              // the host's bullet time is everyone's
            if (o.Stop > 0.02f) Boss.HitStop(o.Stop);
            // the enemies first, so that effects and numbers can name them
            var seen = new HashSet<int>();
            foreach (var e in o.Enemies)
            {
                seen.Add(e.Id);
                if (!Mirror.TryGetValue(e.Id, out var m))
                {
                    if (e.Human)
                    {
                        var wd = e.A < _wep.Count ? WeaponDatabase.Categories[_wep[e.A].cat][_wep[e.A].key] : null; var ad = e.B < _arm.Count ? ArmorDatabase.Tiers[_arm[e.B].tier][_arm[e.B].key] : null;
                        string fac = _fac[System.Math.Min(_fac.Count - 1, e.Fr >> 3)], rank = CombatRules.RankOrder[System.Math.Min(CombatRules.RankOrder.Length - 1, e.Fr & 7)];
                        m = new HumanEnemy(fac == "Raiders" ? "Raider" : fac, e.X, e.Y, fac, rank, wd, ad);
                    }
                    else { if (e.A >= _mut.Count) continue; var (tier, key) = _mut[e.A]; m = tier == "special" ? (key == "specimen" ? new Mutant(SpecimenGrown.Name, e.X, e.Y, SpecimenGrown.BrainDef) : key == "pallid_elder" ? new Mutant(MotherHollow.Name, e.X, e.Y, MotherHollow.Def) : key == "orderly" ? new Mutant(OrderlyFrame.Name, e.X, e.Y, OrderlyFrame.Def) : new Mutant(Gaunt.ElderName, e.X, e.Y, Gaunt.ElderDef)) : tier == "hound" ? new Mutant(Hound.DefOf(key).Name, e.X, e.Y, Hound.DefOf(key)) : tier == "ward" ? new Mutant(MutantDatabase.Wards[key].Name, e.X, e.Y, MutantDatabase.Wards[key]) : new Mutant(key, e.X, e.Y, MutantDatabase.Get(tier, key)); }
                    Mirror[e.Id] = m; EncounterState.Enemies.Add(m);
                }
                m.X = e.X; m.Y = e.Y; Rt.SetOffset(m, e.Ox, e.Oy); m.Hp = e.Alive ? System.Math.Max(1, !(m is HumanEnemy) && m.Db != null && m.Db.Hp > 20000 ? (int)(e.Hp * (long)m.Db.Hp / 65535) : e.Hp) : 0; m.IsAggroed = e.Aggro; if (m is HumanEnemy hs && (e.GPose == GaveUp) != (hs.Morale == "Surrendered")) { hs.Morale = e.GPose == GaveUp ? "Surrendered" : "Steady"; if (e.GPose == GaveUp) hs.EquippedWeapon = null; } if (m.ActiveCamouflage) m.IsCloaked = e.Cloaked; MutantAttack.Mirror(m, e.Atk, e.AtkT * 0.02f, e.D1, e.D2, Time.time); Gaunt.Mirror(m, e.GPose, e.GT * 0.05f); Lurker.Mirror(m, e.GPose, e.GT * 0.05f); if (Growths.Is(m)) Growths.Mirror(m, e.GPose, e.GT * 0.05f); ChoirSong.Mirror(m, e.GPose, e.GT * 0.05f); Hound.Mirror(m, e.GPose, e.GT * 0.05f); m.Alert = e.Alert / 100f; m.SpottedAt = e.Spotted ? Time.time - 0.2f : -99f;
                if (e.Calling && m is HumanEnemy hcall) { EncounterState.Caller = hcall; if (EncounterState.CallAt < 0f) EncounterState.CallAt = Time.time; } else if (EncounterState.Caller == m) { EncounterState.Caller = null; EncounterState.CallAt = -1f; }
            }
            foreach (var id in Mirror.Keys.Where(k => !seen.Contains(k)).ToList()) { EncounterState.Enemies.Remove(Mirror[id]); Mirror.Remove(id); }
            if (GauntBoss.Shown != null) foreach (var g in Mirror.Values) if (g.Name == Gaunt.Name) g.MaxHp = GauntBoss.MiniHp;   // during his fight every small Gaunt is a mini: its bar is out of 1000
            GameCore.Cine.Mirror(o.Cine); ApplyScene(o.Scene); TalkBox.Apply(o.Talk);
            ApplyBosses(o.Bosses);
            ApplyBrain(o.Brain);
            ApplyRoach(o.Roach); ApplyWeaver(o.Weaver); ApplyProps(o.Props); Growths.Apply(o.Knot); LabLocks.ApplyMask(o.Keys); ApplyThrown(o.Thrown); DoorAnim.Apply(o.Doors); Tier5Story.ApplyNet(o.T5); Preacher.ApplyNet(o.PrB, o.PrX, o.PrY); ApplyHazards(o.Hazards); ApplySwarm(o.Swarm); ApplySwarm(o.Swarm); ApplyBullets(o.Bullets); ApplyEel(o.Eel);
            { var kinds = Execution.NetKinds(); foreach (var x in o.Execs ?? new List<ExecIn>()) if (x.Kind < kinds.Count && Resolve(x.ActorT, x.Actor) is Player xp && Resolve(x.VictimT, x.Victim) is HumanEnemy xv) Execution.NetMirror(xp, xv, kinds[x.Kind], x.Age, x.Fx, x.Fy); Execution.NetTick(); }   // 2026-12-03: executions the host is playing
            foreach (var (seq, text) in o.Logs) if (seq > _seenLog) { _seenLog = seq; GameLog.Write(text); }
            foreach (var n in o.Nums)
                if (n.seq > _seenNum) { _seenNum = n.seq; var who = Resolve(n.t, n.who); if (who != null) TestingGround.Numbers.Add(new TestingGround.Number { Who = who, Text = n.text, Kind = n.kind, At = Time.time }); }
            foreach (var f in o.Fx.OrderBy(x => x.Seq))
            {
                if (f.Seq <= _seenFx) continue; _seenFx = f.Seq;
                var actor = Resolve(f.ActorT, f.Actor); if (f.Kind != Px && f.Kind != PsiHit && f.Kind != Stagger && actor == null) continue;
                if (f.Kind == Px && f.Px.StartsWith("card:")) { var c = f.Px.Substring(5).Split('\n'); Boss.NameCard(c[0], c.Length > 1 ? c[1] : ""); continue; }   // a boss name card (Boss.Splash)
                bool lifted = Lifted(KindName(f.Kind), (f.Flags & 128) != 0);
                var ev = new FxEvent { Kind = KindName(f.Kind), Actor = actor, Target = Resolve(f.TargetT, f.Target), Rounds = lifted || f.Kind == Finisher && f.Rounds == 99 ? 1 : f.Rounds, Lift = lifted ? (f.Rounds - 128) / 16f : 0f, HeadOff = f.Kind == Finisher && f.Rounds == 99, Hit = (f.Flags & 1) != 0, Jammed = (f.Flags & 2) != 0, NoLos = (f.Flags & 4) != 0, Psi = (f.Flags & 8) != 0, Killed = (f.Flags & 16) != 0,
                    Pellet = (f.Flags & 32) != 0, Flying = (f.Flags & 64) != 0, Landed = (f.Flags & 128) != 0, FromX = f.FromX, FromY = f.FromY, ToX = f.ToX, ToY = f.ToY, EndX = f.EndX, EndY = f.EndY, Overkill = f.Overkill, Seconds = f.Seconds, Px = f.Px, Now = true };
                int wi = f.Weapon == 0xFFFF ? 0xFFFF : f.Weapon & ~LeftHand; if (wi < _wep.Count && Player.Current != null) ev.Weapon = WeaponFromWire(Player.Current, wi, actor is Player his ? wi != f.Weapon ? his.OffhandWeapon : his.EquippedWeapon : null);      // his own one, so the hand that holds it kicks
                if (f.Kind == Melee) GameCore.Melee.NetSwing(actor, f.Rounds);
                if (f.Kind == Shot && ev.Flying) Gunplay.Ghost(ev);                                   // the host flies the round; this machine draws its own copy
                CombatFx.Pending.Add(ev);
            }
        }
    }
}
