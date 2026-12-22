// 2026-12-18 (Yan, ACTION_DESIGN.md "The hound"): the evolved hound, first slice. Yan's picks: "Evolved hound first" (taken from the Testing Ground, any of the 16 forms),
// "One per player" in co-op, "Yes, both at once" with a hired Wanderer or Pavel, and a downed hound is away "60s for now", then trots back.
// A form is slot1_slot2 (pallid / maw / veil / dread): slot 1 gives the body, slot 2 the accents (the art, ArtSource/hound/export_game.py -> GameData.HoundArt).
// It lives in EncounterState.Enemies like the human partner (Companion.Is covers it: never your target, never spotting you) but runs its own frame here (Rt.WorldTick):
// it follows its owner and fights by its owner's squad order (Squad.cs: a pinged enemy first; Attack on sight / Defend only / Ignore combat; 60 tiles max) and bites with its strip, the damage
// on the contact frame. Host-side; a client sees it as a mirror (NetWorld "hound" table) that walks but does not play the bite.
// NOT built yet: the pup and the mutated stage, feeding meat into the slots, each form's role (range, dodge, tank and heal, the bladed tails' parry), holding a boss.
using System.Collections.Generic;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Hound
    {
        public const float AwaySeconds = 60f;                // Yan: "60s for now"
        public const float BiteSeconds = 0.9f, BiteRest = 1.1f, WalkFrame = 0.1f, RunFrame = 0.07f, IdleFrame = 0.1f, HoldWalk = 0.35f, PickEvery = 0.3f;
        public const int PixelsPerTile = 48;   // feet half a tile up, as the HD mutants. Yan, 2026-12-19: at 48, then 64 px a tile the hounds looked "gigantic", then "way more detailed" than the Dread Prowler beside them; halved (32) they "lost a bit too much detail", and he picked "middle 3/4": the art is shrunk to 3/4 (export_game.py SCALE) and drawn at 48 px a tile, same size on screen
        public const int FollowStart = 3, FollowStop = 1;   // Yan, 2026-12-19: "their walk also moves them tile by tile": it sets off when you are 3 tiles away and keeps going until it is beside you, at your pace
        public const int FollowDistance = 2, RunDistance = 5, GuardRange = 8, LeashRange = Squad.MaxRange;   // Yan, 2026-12-18: "make it 60 tiles range max"
        public const float HurtMemory = 5f, HurtReach = 8f;   // Defend: for a few seconds after it is hurt, it answers hostiles this close to it

        public class Unit : Mutant
        {
            public readonly Player Owner; public readonly string Form;
            public Unit(Player owner, string form, int x, int y) : base(DefOf(form).Name, x, y, DefOf(form)) { Owner = owner; Form = form; }
            public override string Faction => "Wanderers";   // like the hired partner: mutants and gangs that hate Wanderers go for it
        }

        class State { public string Form; public Unit U; public ICombatant BitWho; public float BitAt = -99f; public float AwayUntil = -1f, NextStep, NextBite, NextPick, BiteStart = -1f, LastSlide = -99f, HurtAt = -99f, Pace = 4f; public int LastHp; public bool Following; public bool BiteHit, FaceLeft, Running, Free; public float OwnX, OwnY, OwnDx, OwnDy; public ICombatant Foe; }
        static readonly Dictionary<Player, State> States = new Dictionary<Player, State>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { States.Clear(); _seen.Clear(); _biteAt.Clear(); _anim.Clear(); }

        // ---- the 16 forms as mutant bodies: slot 1 counts 60 %, slot 2 40 % (ponytail: stats only; the roles are not built) ----
        static readonly Dictionary<string, (string title, float hp, float dmg, float dr, int mp, bool toxic, float bleed)> LineStats = new Dictionary<string, (string, float, float, float, int, bool, float)>
        {
            ["pallid"] = ("Pallid", 1.0f, 0.9f, 0f, 8, true, 0f),
            ["maw"] = ("Maw", 1.4f, 0.85f, 0.1f, 8, false, 0.1f),
            ["veil"] = ("Veil", 0.85f, 1.0f, 0f, 9, false, 0.15f),
            ["dread"] = ("Dread", 1.15f, 1.35f, 0.05f, 8, false, 0f),
        };
        public const int BaseHp = 2400, BaseDamage = 160;

        // ---- roles (Yan, 2026-12-17: dodging / tanking / parrying; 2026-12-20: "lets not add specials for now, lets try focusing on the dodge/tank/parry mechanics"):
        // dodge = a hit (bite or round) misses and it sidesteps (Veil most, Pallid some); parry = a blow (not a round) is turned by the bladed tail and the attacker
        // staggers (Dread); guard = less damage taken, leech = heals a share of the damage its bites deal (Maw). Slot 1 counts 60 %, slot 2 40 %, as the stats.
        static readonly Dictionary<string, (float dodge, float parry, float guard, float leech)> RoleStats = new Dictionary<string, (float, float, float, float)>
        {
            ["pallid"] = (0.15f, 0f, 0f, 0f),
            ["maw"] = (0f, 0f, 0.25f, 0.35f),
            ["veil"] = (0.35f, 0f, 0f, 0f),
            ["dread"] = (0.05f, 0.45f, 0.05f, 0f),
        };
        public static (float dodge, float parry, float guard, float leech) RoleOf(string form)
        {
            if (form == null) return default; var parts = form.Split('_'); if (parts.Length != 2 || !RoleStats.ContainsKey(parts[0]) || !RoleStats.ContainsKey(parts[1])) return default;
            var a = RoleStats[parts[0]]; var b = RoleStats[parts[1]];
            return (0.6f * a.dodge + 0.4f * b.dodge, 0.6f * a.parry + 0.4f * b.parry, 0.6f * a.guard + 0.4f * b.guard, 0.6f * a.leech + 0.4f * b.leech);
        }
        static string FormOfUnit(ICombatant c) { if (!(c is Mutant m) || !Is(c)) return null; Build(); return _formOfName.TryGetValue(m.Db.Name, out var f) ? f : null; }
        public static System.Func<float> Roll = () => Random.value;   // (the harness pins it)

        /// <summary>Mutant.Attack, before damage: a hound turns the blow (parry: the attacker staggers) or slips it (dodge). True = nothing lands.</summary>
        public static bool Defends(ICombatant attacker, ICombatant target)
        {
            var r = RoleOf(FormOfUnit(target)); if (r.parry <= 0f && r.dodge <= 0f) return false;
            if (r.parry > 0f && Roll() < r.parry)
            {
                var fx = CombatFx.Push("parry", target, attacker, null); fx.Now = true; fx.Hit = false;
                if (attacker is Mutant am) { MutantAttack.Interrupt(am); CombatFx.Push("stagger", am, null, null).Now = true; }
                return true;
            }
            return Slips(attacker, target, r.dodge);
        }
        /// <summary>Gunplay.Resolve, a round about to land on a hound: only a dodge helps (a blade does not turn a round).</summary>
        public static bool DodgesShot(ICombatant shooter, ICombatant target) => Is(target) && Slips(shooter, target, RoleOf(FormOfUnit(target)).dodge);
        static bool Slips(ICombatant attacker, ICombatant target, float chance)
        {
            if (chance <= 0f || Roll() >= chance) return false;
            CombatFx.Push("dodge", target, attacker, null).Now = true;
            if (target is Mutant hr && attacker == null) { float an = Roll() * 6.2832f; Rt.WalkFree(hr, Mathf.Cos(an), Mathf.Sin(an), 0.6f); }   // (a hazard: any way out)
            if (target is Mutant hm && attacker != null) { var (ax, ay) = Rt.Centre(attacker); var (hx, hy) = Rt.Centre(hm); float dx = hx - ax, dy = hy - ay, l = Mathf.Sqrt(dx * dx + dy * dy); if (l > 0.01f) { float sg = Roll() < 0.5f ? 1f : -1f; Rt.WalkFree(hm, -dy / l * sg, dx / l * sg, 0.6f); } }   // a quick sidestep off the line
            return true;
        }
        /// <summary>A boss hazard caught a hound (Hazards.Tick, 2026-12-20: hounds take part in boss fights): a blow from the boss's own body (Hazard.Sight) can be parried,
        /// any can be dodged, the rest lands after its guard. Returns the damage dealt.</summary>
        public static int TakeBlow(Mutant u, int damage, bool blow)
        {
            if (u == null || !u.IsAlive() || damage <= 0) return 0;
            var r = RoleOf(FormOfUnit(u));
            if (blow && r.parry > 0f && Roll() < r.parry) { var fx = CombatFx.Push("parry", u, null, null); fx.Now = true; fx.Hit = false; return 0; }
            if (Slips(null, u, r.dodge)) return 0;
            int dealt = CombatRules.PhysicalDamage(Guarded(u, damage), "Standard", u.PhysDR); u.Hp = Mathf.Max(0, u.Hp - dealt);
            CombatFx.Push("stagger", u, null, null).Now = true; HurtBy(u);
            if (!u.IsAlive()) OnKilled(u);
            return dealt;
        }
        /// <summary>BossAggro: this hound bit `who` within the last `seconds`.</summary>
        public static bool Harrying(ICombatant hound, ICombatant who, float seconds) { foreach (var s in States.Values) if (s.U == hound) return s.BitWho == who && Time.time - s.BitAt <= seconds; return false; }
        /// <summary>The same for a boss hazard that hits with the boss's own weapon (Hazard.Hit = a blow, Damage 0: most of them): the swing lands on the hound (Melee.HitUnit), its guard gives part back.</summary>
        public static void TakeWeaponBlow(Mutant u, HumanEnemy boss, bool blow)
        {
            if (u == null || !u.IsAlive() || boss?.EquippedWeapon == null) return;
            var r = RoleOf(FormOfUnit(u));
            if (blow && r.parry > 0f && Roll() < r.parry) { var fx = CombatFx.Push("parry", u, boss, null); fx.Now = true; fx.Hit = false; return; }
            if (Slips(boss, u, r.dodge)) return;
            int before = u.Hp; Parry.Unparryable = true; try { Melee.HitUnit(boss, boss.EquippedWeapon, u, 1f); } finally { Parry.Unparryable = false; }
            int lost = before - u.Hp; if (lost > 0 && r.guard > 0f && u.IsAlive()) u.Hp = Mathf.Min(u.MaxHp, u.Hp + Mathf.RoundToInt(lost * r.guard));
            HurtBy(u); if (!u.IsAlive()) OnKilled(u);
        }
        static void HurtBy(Mutant u) { foreach (var s in States.Values) if (s.U == u) s.HurtAt = Time.time; }

        /// <summary>Mutant.Attack, the damage a hound takes after its guard (Maw: thick hide).</summary>
        public static int Guarded(ICombatant target, int damage) { var g = RoleOf(FormOfUnit(target)).guard; return g > 0f ? Mathf.Max(1, Mathf.RoundToInt(damage * (1f - g))) : damage; }
        /// <summary>Mutant.Attack, after a hound's bite landed: Maw lines heal a share of it.</summary>
        public static void Leech(ICombatant attacker, int dealt) { var l = RoleOf(FormOfUnit(attacker)).leech; if (l > 0f && dealt > 0 && attacker is Mutant m && m.IsAlive()) m.Hp = Mathf.Min(m.MaxHp, m.Hp + Mathf.Max(1, Mathf.RoundToInt(dealt * l))); }
        static Dictionary<string, MutantDef> _defs; static Dictionary<string, string> _formOfName; static HashSet<MutantDef> _all;
        public static Dictionary<string, MutantDef> Defs { get { Build(); return _defs; } }
        static void Build()
        {
            if (_defs != null) return;
            _defs = new Dictionary<string, MutantDef>(); _formOfName = new Dictionary<string, string>(); _all = new HashSet<MutantDef>();
            foreach (var form in HoundArt.Table.Keys)
            {
                var parts = form.Split('_'); var a = LineStats[parts[0]]; var b = LineStats[parts[1]];
                var d = new MutantDef
                {
                    Name = $"Hound ({a.title} / {b.title})", Tier = 2, Hp = Mathf.RoundToInt(BaseHp * (0.6f * a.hp + 0.4f * b.hp)), AttackDamage = Mathf.RoundToInt(BaseDamage * (0.6f * a.dmg + 0.4f * b.dmg)),
                    PhysDR = 0.6f * a.dr + 0.4f * b.dr, AnomDR = 0.15f, Ap = 4, Mp = Mathf.RoundToInt(0.6f * a.mp + 0.4f * b.mp), Ac = 12, AgilityMod = 1, Behavior = "pack",
                    ToxicBite = a.toxic || b.toxic, ThroatLacerationChance = 0.6f * a.bleed + 0.4f * b.bleed, PanicThreshold = 0f,   // (in no tier table: no random pool ever rolls it)
                };
                _defs[form] = d; _formOfName[d.Name] = form; _all.Add(d);
            }
        }
        public static MutantDef DefOf(string form) => form != null && Defs.TryGetValue(form, out var d) ? d : null;
        public static bool IsDef(MutantDef d) { Build(); return d != null && _all.Contains(d); }
        public static bool Is(ICombatant c) => c is Mutant m && !(c is HumanEnemy) && IsDef(m.Db);
        public static string Title(string form) { var d = DefOf(form); return d == null ? form : d.Name.Substring(7, d.Name.Length - 8); }   // "Pallid / Veil"

        // ---- per player ----
        public static string FormOf(Player p) => p != null && States.TryGetValue(p, out var s) ? s.Form : null;
        public static Unit UnitOf(Player p) => p != null && States.TryGetValue(p, out var s) ? s.U : null;
        static readonly List<Unit> _units = new List<Unit>();
        /// <summary>The hounds on this map now (a reused list: read it, don't keep it).</summary>
        public static List<Unit> Units() { _units.Clear(); foreach (var s in States.Values) if (s.U != null && s.U.IsAlive()) _units.Add(s.U); return _units; }

        /// <summary>The Testing Ground: this player's hound becomes `form` (one per player; any old one goes home).</summary>
        public static void Give(Player p, string form)
        {
            if (p == null || DefOf(form) == null) return;
            Dismiss(p, false);
            var s = States[p] = new State { Form = form };
            Spawn(p, s, false);
            GameLog.Write($"A hound ({Title(form)}) pads up beside you.");
        }

        /// <summary>Z tapped (Yan, 2026-12-20: "Z uses it on command"): the hound's special. shortcut: the specials are not built yet (animations being made), so it only says so.</summary>
        public static void OrderSpecial(Player p)
        {
            var u = UnitOf(p); if (u == null || p != Player.Current) return;
            GameLog.Write(u.IsAlive() ? "Your hound has no special move yet." : "Your hound is away.");
        }

        public static void Dismiss(Player p, bool say = true)
        {
            if (p == null || !States.TryGetValue(p, out var s)) return;
            if (s.U != null) EncounterState.Enemies.Remove(s.U);
            States.Remove(p);
            if (say) GameLog.Write("Your hound lopes off to camp.");
        }

        static void Spawn(Player p, State s, bool back)
        {
            s.U = new Unit(p, s.Form, p.X + 1, p.Y) { IsAggroed = false };
            Rt.SetOffset(s.U, 0f, 0f);
            EncounterState.Enemies.Add(s.U);
            s.AwayUntil = -1f; s.BiteStart = -1f; s.Foe = null;
            if (back) GameLog.Write("Your hound trots back, licking its wounds.");
        }

        /// <summary>Weapon.OnTargetKilled: it is not dead, it limps off and comes back AwaySeconds later. True if `dead` was a hound.</summary>
        public static bool OnKilled(ICombatant dead)
        {
            if (!Is(dead)) return false;
            foreach (var s in States.Values) if (s.U == dead) { Downed(s); break; }
            return true;
        }
        static void Downed(State s)
        {
            if (s.U == null) return;
            EncounterState.Enemies.Remove(s.U); s.U = null; s.Foe = null; s.BiteStart = -1f;
            s.AwayUntil = Time.time + AwaySeconds;
            GameLog.Write($"[ALERT] Your hound is down and limps away. It'll be back in about {AwaySeconds:0} seconds.");
        }

        /// <summary>A new map (ZoneTravel): every hound arrives beside its owner.</summary>
        public static void OnEnterZone()
        {
            foreach (var kv in States)
            {
                var s = kv.Value; if (s.U == null) continue;
                var (x, y) = TerrainMap.FindNearestEnterable(kv.Key.X + 1, kv.Key.Y);
                s.U.X = x; s.U.Y = y; Rt.SetOffset(s.U, 0f, 0f); s.Foe = null; s.BiteStart = -1f;
                if (!EncounterState.Enemies.Contains(s.U)) EncounterState.Enemies.Add(s.U);
            }
        }

        // ---- save / load (the character file: Player.SaveLoad) ----
        public static void Restore(Player p, string form)
        {
            if (p == null) return;
            if (States.TryGetValue(p, out var old) && old.U != null) EncounterState.Enemies.Remove(old.U);
            States.Remove(p);
            if (DefOf(form) != null) States[p] = new State { Form = form, AwayUntil = 0f };   // arrives on the first frame (TickAll)
        }

        // ---- the frame (Rt.WorldTick) ----
        /// <summary>Once a frame: hounds that were away come back; a hound left off the map's list (a cleared range, a reload) is put back next to its owner.</summary>
        public static void TickAll()
        {
            float now = Time.time;
            foreach (var kv in States)
            {
                var s = kv.Value; var p = kv.Key;
                if (s.U == null) { if (s.AwayUntil >= 0f && now >= s.AwayUntil && p.IsAlive()) Spawn(p, s, s.AwayUntil > 0f); continue; }
                if (s.U.IsAlive() && !EncounterState.Enemies.Contains(s.U)) { var (x, y) = TerrainMap.FindNearestEnterable(p.X + 1, p.Y); s.U.X = x; s.U.Y = y; Rt.SetOffset(s.U, 0f, 0f); EncounterState.Enemies.Add(s.U); }
            }
        }

        /// <summary>One frame of one hound (Rt.WorldTick runs it in place of the enemy AI).</summary>
        public static void Tick(Mutant m)
        {
            var u = m as Unit;
            State s = u != null && States.TryGetValue(u.Owner, out var st) && st.U == u ? st : null;
            if (s == null) { EncounterState.Enemies.Remove(m); return; }      // an orphan (its owner left or took another): gone
            if (!u.IsAlive()) { Downed(s); return; }
            u.IsAggroed = false;                                              // (your stray shot set it: it never turns on you)
            var p = u.Owner; float now = Time.time;
            if (u.Hp < s.LastHp) s.HurtAt = now; s.LastHp = u.Hp;
            if (Rt.Sliding(u)) s.LastSlide = now;
            if (s.BiteStart >= 0f)
            {
                var b = HoundArt.Table[s.Form]["bite"];
                if (!s.BiteHit && now >= s.BiteStart + BiteSeconds * b.Contact / b.Frames)
                {
                    s.BiteHit = true; var f = s.Foe;
                    if (f != null && f.IsAlive() && CombatantUtil.IsAdjacent(u, f)) { s.BitWho = f; s.BitAt = Time.time; u.Attack(f); if (!f.IsAlive() && !(f is HumanEnemy)) Weapon.OnTargetKilled(u, f); }   // (Mutant.Attack only reports human kills itself)
                }
                if (now < s.BiteStart + BiteSeconds) return;
                s.BiteStart = -1f;
            }
            if (u.StatusEffects.Prone) return;
            int dOwner = CombatantUtil.Distance(u, p);
            if (dOwner > LeashRange) { var (x, y) = TerrainMap.FindNearestEnterable(p.X + 1, p.Y); u.X = x; u.Y = y; Rt.SetOffset(u, 0f, 0f); return; }   // lost: it finds you
            if (now >= s.NextPick) { s.NextPick = now + PickEvery; s.Foe = PickFoe(u, p, s, s.Foe); }
            var foe = s.Foe;
            bool sprinting = Rt.Of(p).Moving == 2;   // Yan, 2026-12-19: they "don't run with the player": it runs (art and pace) whenever you sprint
            s.Running = foe != null || dOwner > RunDistance || sprinting && dOwner >= FollowStop;
            if (foe != null)
            {
                if (foe.X != u.X) s.FaceLeft = foe.X < u.X;
                if (CombatantUtil.IsAdjacent(u, foe)) { if (now >= s.NextBite) { s.BiteStart = now; s.BiteHit = false; s.NextBite = now + BiteSeconds + BiteRest * Random.Range(0.85f, 1.2f); } return; }
                Step(u, s, now, foe); return;
            }
            { var (cx, cy) = Centre(p); float mx = cx - s.OwnX, my = cy - s.OwnY; s.OwnX = cx; s.OwnY = cy; if (mx * mx + my * my > 1e-6f && mx * mx + my * my < 1f) { s.OwnDx = mx; s.OwnDy = my; } }
            if (Rt.Of(p).Moving > 0 && GiveWay(u, s, p)) return;
            bool youMove = Rt.Of(p).Moving > 0;   // Yan, 2026-12-19 (2nd video, "still stutters ... especially up and down"): it stood until you were 3 tiles off, rushed back, stopped beside you, again and again; now it keeps trotting 2 behind while you move
            if (dOwner >= FollowStart || youMove && dOwner >= FollowDistance) s.Following = true; else if (dOwner <= FollowStop || !youMove && dOwner <= FollowDistance) s.Following = false;
            if (s.Following) Step(u, s, now, p);
        }

        /// <summary>Yan, 2026-12-19: "can't they move 'freely' like human npcs?" - with a clear line to you or its foe it walks there in a straight line at its pace, anywhere
        /// inside the tiles like a player (Rt.Offset), not tile to tile; only round walls and cover does it fall back to the tile route (ChaseToward + the eased glide).</summary>
        static void Step(Unit u, State s, float now, ICombatant t)
        {
            bool owner = t == u.Owner;
            int d = CombatantUtil.Distance(u, u.Owner);   // with you: your pace, walking or sprinting (a touch faster so it catches up); at a foe: its own speed, never slower than a sprint
            float yours = Rt.Of(u.Owner).Moving == 2 ? Rt.Sprint : Rt.Walk;
            s.Pace = (owner ? (d > RunDistance ? Mathf.Max(yours * 1.3f, Rt.Sprint * 1.05f) : yours * (d > FollowStart ? 1.3f : d > FollowDistance ? 1.12f : 1f)) : Mathf.Max(RtAi.Speed(u), Rt.Sprint * 1.05f)) / (u.StatusEffects.Wound == "Leg" ? 1.7f : 1f);
            var (ux, uy) = Centre(u); var (gx, gy) = Centre(t);
            float dx = gx - ux, dy = gy - uy, dist = Mathf.Sqrt(dx * dx + dy * dy), stop = owner ? FreeStop : 0.9f;
            if (dist <= stop && s.Free) return;
            var grid = GameServices.Grid;
            if (dist > stop && grid != null && grid.CheckLineOfSight(u.X, u.Y, t.X, t.Y) && FreeMove(u, dx / dist, dy / dist, Mathf.Min(s.Pace * Time.deltaTime, dist - stop)))
            {
                s.Free = true; s.LastSlide = now; if (Mathf.Abs(dx) > 0.05f) s.FaceLeft = dx < 0f; s.NextStep = now + 0.5f / s.Pace; return;
            }
            if (s.Free) { s.Free = false; Rt.ReleaseSlide(u); }
            if (now < s.NextStep) return;
            s.NextStep = now + 1f / s.Pace;
            int ox = u.X;
            u.ChaseToward(t.X, t.Y);
            if (u.X != ox) s.FaceLeft = u.X < ox;
        }
        /// <summary>You walk at it: it steps aside (it stands on tiles you cannot walk through), off your line on the side it already leans to.</summary>
        static bool GiveWay(Unit u, State s, Player p)
        {
            float hl = Mathf.Sqrt(s.OwnDx * s.OwnDx + s.OwnDy * s.OwnDy); if (hl < 1e-4f) return false;
            float hx = s.OwnDx / hl, hy = s.OwnDy / hl;
            var (ux, uy) = Centre(u); var (px, py) = Centre(p); float rx = ux - px, ry = uy - py, along = rx * hx + ry * hy, side = rx * -hy + ry * hx;
            if (along <= 0f || along > 2.6f || Mathf.Abs(side) > 1.1f) return false;
            float sg = side >= 0f ? 1f : -1f, step = Mathf.Max(Rt.Of(p).Moving == 2 ? Rt.Sprint : Rt.Walk, 2.6f) * 1.2f * Time.deltaTime;
            bool moved = FreeMove(u, -hy * sg, hx * sg, step) || FreeMove(u, hy * sg, -hx * sg, step);   // that side, else the other
            if (moved) { s.Free = true; s.LastSlide = Time.time; if (Mathf.Abs(hy) > 0.05f) s.FaceLeft = -hy * sg < 0f; }
            return moved;
        }
        public const float FreeStop = 1.4f;   // it stops this far from your middle (tiles)
        static (float x, float y) Centre(ICombatant c) => Rt.Centre(c);
        static bool FreeMove(Unit u, float nx, float ny, float len) => Rt.WalkFree(u, nx, ny, len);

        /// <summary>What it goes for, by its owner's squad order (Squad.cs): a pinged enemy first, whatever the order; then Attack = any hostile it can see within Squad.MaxRange of its owner
        /// (and Testing Ground dummies), Defend = whoever is fighting its owner within GuardRange of him, or hostiles close to it for HurtMemory s after it was hurt, Ignore = nothing. Sticks to a foe it has.</summary>
        static ICombatant PickFoe(Unit u, Player p, State s, ICombatant keep)
        {
            var focus = Squad.FocusOf(p);
            if (focus != null) return focus;
            byte mode = Squad.ModeOf(p);
            if (mode == Squad.Ignore) return null;
            var grid = GameServices.Grid; bool hurt = Time.time - s.HurtAt < HurtMemory;
            if (keep != null && Valid(u, p, keep, grid, mode, hurt)) return keep;
            ICombatant best = null; int bd = int.MaxValue;
            var list = EncounterState.Enemies;
            for (int i = 0; i < list.Count; i++)
            {
                var e = list[i];
                if (!Valid(u, p, e, grid, mode, hurt)) continue;
                int d = CombatantUtil.Distance(u, e); if (d < bd) { bd = d; best = e; }
            }
            return best;
        }
        static bool Valid(Unit u, Player p, ICombatant c, IGridService grid, byte mode, bool hurt)
        {
            if (!(c is Mutant e) || e == u || !e.IsAlive() || Companion.Is(e) || (e is HumanEnemy h && (EnemyAI.IsOut(h) || EnemyAI.FriendlyToPlayer(e, p)))) return false;
            if (CombatantUtil.Distance(p, e) > Squad.MaxRange) return false;
            bool dummy = TestingGround.IsDummy(e), hostile = !dummy && FactionDatabase.AreHostile(e.Faction, u.Faction);
            if (mode == Squad.Attack) { if (!dummy && !hostile && !e.IsAggroed) return false; }
            else
            {
                bool fightingOwner = e.IsAggroed && EncounterState.IsActive(e) && CombatantUtil.Distance(p, e) <= GuardRange;
                bool atThroat = hostile && CombatantUtil.Distance(u, e) <= (hurt ? HurtReach : 2);
                if (!fightingOwner && !atThroat) return false;
            }
            return grid == null || grid.CheckLineOfSight(u.X, u.Y, e.X, e.Y);
        }

        // ---- the art: the still is UnitSprites.HD (so the view mirrors and tints it like any HD mutant); the walk, run and bite strips come from Frame ----
        static readonly Dictionary<string, Sprite> _stills = new Dictionary<string, Sprite>();
        static readonly Dictionary<string, Sprite[]> _strips = new Dictionary<string, Sprite[]>();
        static readonly Dictionary<Mutant, float> _seen = new Dictionary<Mutant, float>();   // a mirror's last slide (a client has no State)

        public static Sprite StillByName(string name)
        {
            if (name == null || !name.StartsWith("Hound (")) return null;
            Build(); if (!_formOfName.TryGetValue(name, out var form)) return null;
            if (_stills.TryGetValue(form, out var hit)) return hit;
            Sprite sp = null; var tex = Load("Sprites/Hounds/" + form + "_still");
            if (tex != null) sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, PixelsPerTile * 0.5f / tex.height), PixelsPerTile, 0, SpriteMeshType.FullRect);
            return _stills[form] = sp;
        }
        static Sprite[] StripOf(string form, string kind)
        {
            string key = form + "_" + kind;
            if (_strips.TryGetValue(key, out var hit)) return hit;
            Sprite[] list = null; var tex = Load("Sprites/Hounds/" + key);
            if (tex != null && HoundArt.Table.TryGetValue(form, out var t) && t.TryGetValue(kind, out var a) && tex.width == a.W * a.Frames)
            {
                list = new Sprite[a.Frames];
                for (int i = 0; i < a.Frames; i++) list[i] = Sprite.Create(tex, new Rect(i * a.W, 0, a.W, tex.height), new Vector2(0.5f, PixelsPerTile * 0.5f / tex.height), PixelsPerTile, 0, SpriteMeshType.FullRect);
            }
            return _strips[key] = list;
        }
        static Texture2D Load(string path)
        {
            var ta = Resources.Load<TextAsset>(path);
            if (ta == null) return null;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(ta.bytes)) return null;
            tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp; return tex;
        }

        /// <summary>The picture for this hound now: its bite, its run or walk while it moves, else null (the still).</summary>
        public static Sprite Frame(Mutant m, float now)
        {
            if (!Rt.On || m == null || !m.IsAlive() || !Is(m)) return null;
            Build(); if (!_formOfName.TryGetValue(m.Db.Name, out var form)) return null;
            State s = m is Unit u && States.TryGetValue(u.Owner, out var st) && st.U == u ? st : null;
            float biteAt = s != null ? s.BiteStart : _biteAt.TryGetValue(m, out var ba) && now - ba < BiteSeconds ? ba : -1f;   // (a mirror: the start the host sent)
            if (biteAt >= 0f)
            {
                var bite = StripOf(form, "bite");
                if (bite != null) { int bi = Mathf.Clamp((int)((now - biteAt) / BiteSeconds * bite.Length), 0, bite.Length - 1); Showing(m, "bite", bi, now, 0f); return bite[bi]; }
            }
            float last;
            if (s != null) last = s.LastSlide;
            else { if (Rt.Sliding(m)) _seen[m] = now; last = _seen.TryGetValue(m, out var l) ? l : -99f; }
            string clip = now - last > HoldWalk ? "idle" : s != null && s.Running ? "run" : "walk";   // standing: its idle loop (Yan, 2026-12-19: "they have no idle animation so it just snaps to the attack one")
            var fr = StripOf(form, clip);
            if (fr == null) return null;
            float dur = clip == "idle" ? IdleFrame : clip == "run" ? RunFrame : WalkFrame;
            var a = Of(m);
            if (a.Clip != clip)   // Yan, 2026-12-20: "attacking and stuff snaps them": a new strip picks up at its frame most like the one on screen (HoundArt From, export_game.py pose_diff), not where the clock says
            {
                int start = 0;
                if (a.Clip != null && GameData.HoundArt.Table.TryGetValue(form, out var tab) && tab.TryGetValue(clip, out var hs) && hs.From != null && hs.From.TryGetValue(a.Clip, out var map) && map.Length > 0)
                    start = Mathf.Clamp(map[Mathf.Clamp(a.Shown, 0, map.Length - 1)], 0, fr.Length - 1);
                a.Clip = clip; a.T0 = now - start * dur;
            }
            a.Shown = Mathf.FloorToInt((now - a.T0) / dur) % fr.Length;   // idle, walk and run loop forward (export_game.py cut each where it closes best)
            return fr[a.Shown];
        }
        sealed class Anim { public string Clip; public float T0; public int Shown; }
        static readonly Dictionary<Mutant, Anim> _anim = new Dictionary<Mutant, Anim>();
        static Anim Of(Mutant m) { if (!_anim.TryGetValue(m, out var a)) _anim[m] = a = new Anim(); return a; }
        static void Showing(Mutant m, string clip, int frame, float now, float dur) { var a = Of(m); a.Clip = clip; a.Shown = frame; a.T0 = now; }   // (a bite: only for what comes after it)

        // ---- co-op: code 1 = biting and how long ago it began in 1/20 s, in the snapshot's pose slot (NetWorld.Pose); the client plays the bite strip from it ----
        static readonly Dictionary<Mutant, float> _biteAt = new Dictionary<Mutant, float>();
        public static (byte code, byte t20) NetPose(Mutant m)
        {
            if (!(m is Unit u) || !States.TryGetValue(u.Owner, out var s) || s.U != u || s.BiteStart < 0f) return (0, 0);
            return (1, (byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - s.BiteStart) * 20f), 0, 255));
        }
        public static void Mirror(Mutant m, int code, float age)
        {
            if (!Is(m)) return;
            if (code == 0) { _biteAt.Remove(m); return; }
            float at = Time.time - age; if (!_biteAt.TryGetValue(m, out var old) || System.Math.Abs(old - at) > 0.15f) _biteAt[m] = at;
        }
        /// <summary>Is this mirror (or hound) mid-bite right now? (the harness's round trip reads it)</summary>
        public static bool Biting(Mutant m) => _biteAt.TryGetValue(m, out var at) && Time.time - at < BiteSeconds;

        /// <summary>Rt.Glide: the speed this hound's slide between tiles runs at (its stepping pace, so it never waits on the next tile), 0 = not a hound.</summary>
        public static float PaceOf(Mutant m) => m is Unit u && States.TryGetValue(u.Owner, out var s) && s.U == u ? s.Pace : 0f;

        /// <summary>UnitSprites.Flipped: it faces its foe in a fight and where it walks otherwise (host; a mirror falls back to the default).</summary>
        public static bool FaceOverride(Mutant m, out bool left)
        {
            left = false;
            if (!(m is Unit u) || !States.TryGetValue(u.Owner, out var s) || s.U != u) return false;
            left = s.FaceLeft; return true;
        }
    }
}
