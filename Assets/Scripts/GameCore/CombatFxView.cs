// New (Batch 22): plays CombatFx events back on the tactical view - muzzle flash, tracer, recoil,
// ejected casings, hit flash + knockback, mutant lunges, reload animations, camera shake.
// The rules have already resolved by the time anything here runs (see CombatFx.cs); events are
// spaced a beat apart so a whole enemy turn reads as a sequence instead of one frame of noise.
// Art: Sprites/Fx/fx_*.png (ArtSource/make_fx.py); missing art falls back to flat coloured quads.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        private class Particle
        {
            public SpriteRenderer Sr;
            public float Born, Life, Gravity, Alpha = 1f;
            public Vector3 Vel;
            public Sprite[] Frames;
            public bool Fade; public float FadeFrom;                  // Fade: alpha falls to 0 over the life, starting at FadeFrom (0..1) of it
            public float Friction;   // top-down slide that slows down (gibs)
            public bool Stick;       // stays on the ground as a decal when its life ends (blood, gibs)
            public bool FaceVel;     // 2026-12-04 (Pallid Elder): the sprite turns to where it is going (the lobbed acid blob)
        }

        /// <summary>Batch 24: called when a killing blow lands visually (direction, gib?). The grid view
        /// starts the ragdoll there; until then the victim keeps standing.</summary>
        public System.Action<ICombatant, float, float, int> OnKill;
        /// <summary>Batch 24: an event whose actor is still walking waits until it arrives.</summary>
        public System.Func<ICombatant, bool> IsMoving;
        /// <summary>Batch 26: a physical hit landed on this unit (leaves a stain on its body).</summary>
        public System.Action<ICombatant, float> OnWound;
        public System.Func<ICombatant, Blood.BodyStain, Vector3, Vector3?> BodySpot;   // where on the drawn body a splat sits now (null: not to be seen)
        private readonly HashSet<ICombatant> _dying = new HashSet<ICombatant>();
        private readonly Queue<SpriteRenderer> _decals = new Queue<SpriteRenderer>();
        private const int MaxDecals = 120;

        /// <summary>True while the unit's killing blow is still waiting to be played.</summary>
        public bool DeathPending(ICombatant u) => _dying.Contains(u);

        /// <summary>Direction of the last blow this unit took (world, y up), or (0, 0).</summary>
        public (float, float) LastHitDir(ICombatant u) => u != null && _hurt.TryGetValue(u, out var h) ? (h.dx, h.dy) : (0f, 0f);

        private readonly Transform _root;
        private readonly System.Func<ICombatant, SpriteRenderer> _markerOf;
        private readonly System.Func<SpriteRenderer, HeldWeaponView> _heldOf;
        private readonly List<(float at, System.Action act)> _timers = new List<(float, System.Action)>();
        private readonly List<Particle> _live = new List<Particle>();

        // RT 6j: loose magazines - they fall out of the gun, bounce, and lie on the floor with the blood (MaxDecals)
        // RT 6k: spent brass and shells too - they land at the shooter's feet and stay (their own queue, so automatics don't wipe the blood)
        private class LooseMag { public SpriteRenderer Sr; public float X, Y, Vx, Vy, Deg, Spin, Floor; public bool Brass; }
        private const int MaxBrass = 160;
        private readonly Queue<SpriteRenderer> _brass = new Queue<SpriteRenderer>();
        /// <summary>One spent casing (brass) or shotgun shell (red) thrown from `at` with velocity (vx, vy), landing on `floor`.</summary>
        private void DropBrass(Vector3 at, string kind, float vx, float vy, float floor, int order)
        {
            var sr = NewSprite(kind == "shell12" ? "Shell" : "Casing", AmmoSprite(kind, false), Color.white, _root, order);
            _mags.Add(new LooseMag { Sr = sr, X = at.x, Y = at.y, Vx = vx, Vy = vy, Deg = Random.Range(0f, 360f), Spin = Random.Range(-720f, 720f), Floor = floor, Brass = true });
        }
        // 2026-11-15 (Yan: "the casings are a colored pixel"): a drawn brass case (5x2 px: rim, body, dark mouth) and a shotgun shell (7x3 px: brass base, red hull), at the weapon pictures' scale
        private static readonly Dictionary<bool, Sprite> _caseSprites = new Dictionary<bool, Sprite>();
        static readonly Dictionary<string, Sprite> _ammoSprites = new Dictionary<string, Sprite>();
        /// <summary>2026-11-16 (Yan: "actual sprites for the ammo"): the drawn spent case or live round of this ammunition class (ArtSource/ammo/ammo.py, drawn at 8 texture px to a world pixel (half the first size)); the old 5x2 / 7x3 pixel stand-ins only when a picture is missing.</summary>
        internal static Sprite AmmoSprite(string kind, bool live)
        {
            string key = (live ? "round_" : "case_") + (kind ?? "pistol");
            if (_ammoSprites.TryGetValue(key, out var hit) && hit != null) return hit;
            var tex = Resources.Load<Texture2D>("Sprites/Ammo/ammo_" + key);
            if (tex == null) return CaseSprite(kind == "shell12");
            tex.filterMode = FilterMode.Bilinear;
            return _ammoSprites[key] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), WeaponArt.PixelsPerUnit * 8f, 0, SpriteMeshType.FullRect);   // 8 texture px to a world pixel: half the size of the first version (Yan: "reduce the size by about 50%")
        }
        static Sprite _clipSprite;
        /// <summary>A stripper clip of ten rounds, side view (Sperling S-96: loaded from the top with the bolt open).</summary>
        internal static Sprite ClipSprite()
        {
            if (_clipSprite != null) return _clipSprite;
            var yan = Resources.Load<Texture2D>("Sprites/Weapons/clip_stripper");                          // Yan's own picture (ArtSource/weapons/hand/clip_stripper.py), mirrored so the bullets point right; drawn 7 sprite px tall
            if (yan != null) { yan.filterMode = FilterMode.Bilinear; return _clipSprite = Sprite.Create(yan, new Rect(0, 0, yan.width, yan.height), new Vector2(0.5f, 0.5f), WeaponArt.PixelsPerUnit * yan.height / 7f, 0, SpriteMeshType.FullRect); }
            // Yan's references (a Mauser C96's stripper clip): ten rounds stacked one above the other, bullet tips forward (right), a flat steel strip down the rear; shown upright, as carried
            string[] rows = { "cccccLL", "cBBBBLl", "cbbbbLL", "cBBBBLl", "cbbbbLL", "cBBBBLl", "cbbbbLL", "cBBBBLl", "cbbbbLL", "cBBBBLl", "cccccLL" };
            var pal = new Dictionary<char, Color32> { ['c'] = new Color32(150, 154, 164, 255), ['B'] = new Color32(222, 184, 74, 255), ['b'] = new Color32(178, 138, 48, 255), ['L'] = new Color32(172, 112, 64, 255), ['l'] = new Color32(132, 84, 48, 255) };
            int w = rows[0].Length, h = rows.Length; var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c32 = pal[rows[y][x]]; tex.SetPixel(x, h - 1 - y, new Color(c32.r / 255f, c32.g / 255f, c32.b / 255f, 1f)); }
            tex.Apply(); return _clipSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), WeaponArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
        internal static Sprite CaseSprite(bool shell)
        {
            if (_caseSprites.TryGetValue(shell, out var hit) && hit != null) return hit;
            string[] rows = shell ? new[] { "ABBRRRD", "ABBRrRD", "aBbRrdD" } : new[] { "ABBBD", "abbbd" };
            var pal = new Dictionary<char, Color32>
            {
                ['A'] = new Color32(250, 226, 128, 255), ['B'] = new Color32(222, 184, 74, 255), ['b'] = new Color32(176, 136, 46, 255), ['a'] = new Color32(190, 150, 50, 255), ['D'] = new Color32(96, 70, 26, 255), ['d'] = new Color32(70, 40, 24, 255),
                ['R'] = new Color32(200, 48, 44, 255), ['r'] = new Color32(150, 30, 30, 255),
            };
            int w = rows[0].Length, h = rows.Length; var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c32 = pal[rows[y][x]]; tex.SetPixel(x, h - 1 - y, new Color(c32.r / 255f, c32.g / 255f, c32.b / 255f, 1f)); }
            tex.Apply(); return _caseSprites[shell] = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), WeaponArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
        /// <summary>A spent case or shell leaves the gun's ejection port, thrown out and up to the gun's left (up the screen when it aims right), then falls and lies on the floor.</summary>
        private void Eject(HeldWeaponView held, WeaponFeel feel)
        {
            if (held == null || !held.Visible) return;
            float a = held.Angle * Mathf.Deg2Rad, k = Random.Range(0.7f, 1.2f);
            DropBrass(held.EjectWorld(), feel.CaseKind, (-Mathf.Sin(a) * 0.7f - Mathf.Cos(a) * 0.25f) * k, Random.Range(1.0f, 1.7f) + Mathf.Cos(a) * 0.2f, FloorOf(held), 7);
        }
        /// <summary>The floor under a held gun's owner (its feet), for things it drops.</summary>
        private static float FloorOf(HeldWeaponView held) => held.Gun.parent != null ? held.Gun.parent.position.y - 0.42f : held.Gun.position.y - 0.4f;
        private readonly List<LooseMag> _mags = new List<LooseMag>();
        private void DropMag(Sprite s, Vector3 at, float deg, bool flip, float floor, int order)
        {
            if (s == null) return;
            var sr = NewSprite("Magazine", s, Color.white, _root, order);
            sr.flipY = flip;
            float side = flip ? -1f : 1f;
            _mags.Add(new LooseMag { Sr = sr, X = at.x, Y = at.y, Vx = side * Random.Range(0.2f, 0.6f), Vy = Random.Range(0.3f, 0.8f),
                Deg = deg, Spin = -side * Random.Range(150f, 400f), Floor = floor });
        }
        private readonly Dictionary<ICombatant, (float at, float dx, float dy, bool psi)> _hurt = new Dictionary<ICombatant, (float, float, float, bool)>();
        private readonly Dictionary<ICombatant, (float at, float dx, float dy)> _lunge = new Dictionary<ICombatant, (float, float, float)>();
        private float _nextFree, _shakeAt = -99f, _shakeAmp;
        private static Sprite _white;
        private static readonly Dictionary<string, Sprite[]> Strips = new Dictionary<string, Sprite[]>();
        // Batch 29: the project enters Play mode without a domain reload, so statics survive between
        // runs while the sprites/textures they point at are destroyed - clear the caches each run.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCaches() { Strips.Clear(); _white = null; _pxCut.Clear(); }   // (review A11: _pxCut kept cut copies of destroyed frames)


        private const float HurtTime = 0.15f, LungeTime = 0.18f, ShakeTime = 0.15f;
        private static readonly Color TracerColor = new Color(1f, 0.93f, 0.6f, 1f), RailColor = new Color(0.62f, 0.9f, 1f, 1f);

        public CombatFxView(Transform root, System.Func<ICombatant, SpriteRenderer> markerOf, System.Func<SpriteRenderer, HeldWeaponView> heldOf)
        {
            _root = root; _markerOf = markerOf; _heldOf = heldOf;
            HeldWeaponView.MagDropped = DropMag;
            CombatFx.Pending.Clear();   // whatever happened before this view existed (previous zone, load) is stale
        }

        public Vector3 ShakeOffset { get; private set; }

        // RT 7a: melee weapons out of your hands - spinning in the air, stuck in cover or a body, lying on the floor
        private readonly Dictionary<object, SpriteRenderer> _melee = new Dictionary<object, SpriteRenderer>();
        private readonly Dictionary<string, Sprite> _meleeSprites = new Dictionary<string, Sprite>();
        private Sprite MeleeSprite(InventoryItem item)
        {
            if (item?.Key == null) return null;
            string id = SuitPose.TopGuns ? item.Key + " v2" : item.Key;
            if (_meleeSprites.TryGetValue(id, out var hit)) return hit;
            var s = WeaponArt.For(item.Category ?? "melee", item.Key).sprite;            // turned round its middle, not its grip
            return _meleeSprites[id] = s == null ? null : Sprite.Create(s.texture, s.rect, new Vector2(0.5f, 0.5f), WeaponArt.PixelsPerUnit * WeaponArt.Density(item.Key) / WeaponArt.Scale(item.Key), 0, SpriteMeshType.FullRect);   // 2026-11-23: the weapon's own pixels per unit (the big inventory picture shrunk to in-hand size), not the small-sprite constant - a thrown knife lay on the floor 5x too big
        }
        private readonly Dictionary<string, Sprite> _stuckSprites = new Dictionary<string, Sprite>();
        private Sprite MeleeStuckSprite(InventoryItem item)
        {
            if (item?.Key == null) return null;
            if (_stuckSprites.TryGetValue(item.Key, out var hit)) return hit;
            var stats = Melee.Table.TryGetValue(item.Name ?? "", out var s) ? s : null;
            var tex = Resources.Load<Texture2D>("Sprites/Weapons/weapon_" + item.Key + "_stuck");
            if (tex == null || stats == null || float.IsNaN(stats.StuckX)) return _stuckSprites[item.Key] = null;
            tex.filterMode = FilterMode.Point;
            return _stuckSprites[item.Key] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(stats.StuckX / tex.width, 1f - stats.StuckY / tex.height), WeaponArt.PixelsPerUnit / WeaponArt.Scale(item.Key), 0, SpriteMeshType.FullRect);
        }

        private void TickMelee()
        {
            var live = new HashSet<object>();
            void Show(object k, InventoryItem item, float x, float worldY, float deg, int order)
            {
                live.Add(k);
                if (!_melee.TryGetValue(k, out var sr) || sr == null)
                {
                    var spr = MeleeSprite(item);
                    if (spr == null) return;
                    _melee[k] = sr = NewSprite("MeleeItem", spr, Color.white, _root, order);
                }
                sr.sortingOrder = order;
                sr.transform.position = new Vector3(x, worldY, 0f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, deg);
            }
            foreach (var f in Melee.Air) Show(f, f.Item, f.X, -f.Y + f.H * Ballistics.BodyTiles - 0.4f, f.Deg, TacticalGridView.SortAt(-f.Y) + 20);   // at the height it flies
            if (KingHammer.Spinning())        // 2026-12-11: the Scrap King's hammer spun out and back: drawn on the bright "spin" hazard, so a client sees it too
                for (int zi = 0; zi < Hazards.All.Count; zi++)
                {
                    var z = Hazards.All[zi]; if (z.Kind != "spin" || Time.time < z.TautAt || Time.time >= z.SlackAt) continue;
                    for (int fi = 0; fi < Boss.Fights.Count; fi++)      // 2026-12-16: Spool's bat orbits him like a thrown hammer (hammer-throw), the bright disc is on him
                    {
                        var orbF = Boss.Fights[fi]; if (orbF.Def != Boss.Spool || orbF.Unit.EquippedWeapon == null) continue; var (orbUx, orbUy) = Ballistics.Pos(orbF.Unit); if (Mathf.Abs(orbUx - z.Ax) + Mathf.Abs(orbUy - z.Ay) > 1.5f) continue;
                        float orbTh = Time.time * KingHammer.OrbitDps * Mathf.Deg2Rad, orbC = Mathf.Cos(orbTh), orbS = Mathf.Sin(orbTh);
                        Show(z, Melee.ItemOf(orbF.Unit.EquippedWeapon), z.Ax + KingHammer.OrbitR * orbC, -z.Ay + 0.45f * Ballistics.BodyTiles - 0.4f + KingHammer.OrbitR * 0.65f * orbS, orbTh * Mathf.Rad2Deg, TacticalGridView.SortAt(-z.Ay) + (orbS < 0f ? 8 : -8));
                    }
                    for (int fi = 0; fi < Boss.Fights.Count; fi++) { var kf = Boss.Fights[fi]; if (kf.Def != Boss.King || kf.Unit.EquippedWeapon == null) continue; Show(z, Melee.ItemOf(kf.Unit.EquippedWeapon), z.Ax, -z.Ay + 0.45f * Ballistics.BodyTiles - 0.4f, (Time.time * 1100f) % 360f, TacticalGridView.SortAt(-z.Ay) + 20); break; }
                }
            for (int fi = 0; fi < Boss.Fights.Count; fi++)      // 2026-12-16: the Visor's and the Verger's weapon follows the line he dashes down (KingHammer.DashAim)
            {
                var df = Boss.Fights[fi]; if (df.Unit == null || !KingHammer.DashAim(df, out var dpt)) continue;
                var dm = _markerOf(df.Unit); if (dm != null) _heldOf(dm)?.Use(df.Unit.EquippedWeapon)?.AimAt(dpt, Time.time + 0.1f);
            }
            foreach (var l in Melee.InCover) Show(l, l.Item, l.Wx, -l.Wy + 0.1f, l.Deg, TacticalGridView.SortAt(-l.Wy) + 6);
            foreach (var b in Melee.InBodies)
            {
                var m = _markerOf(b.In);
                if (m == null) continue;
                var p = m.transform.position;
                // RT 7d: in the body - the buried half cut off (weapon_<Key>_stuck), the cut line on the chest, handle up toward the thrower
                var (deg, flipX, ox, oy) = Melee.StuckPose(b.Side);
                var st = MeleeStuckSprite(b.Item);
                Show(b, b.Item, p.x + ox / 16f, p.y - oy / 16f, deg + (b.Pulling ? 12f * Mathf.Sin(Time.time * 18f) : 0f), m.sortingOrder + 5);   // pulling: it wrenches back and forth
                if (_melee.TryGetValue(b, out var sr) && sr != null && st != null) { sr.sprite = st; sr.flipX = flipX; }
            }
            foreach (var g in Melee.OnFloor) Show(g, g.G.Item, g.Wx, -g.Wy - 0.3f, g.Deg, 2);
            foreach (var k in _melee.Keys.Where(k => !live.Contains(k)).ToList()) { if (_melee[k] != null) Object.Destroy(_melee[k].gameObject); _melee.Remove(k); }
        }

        // RT 8: every round in the air is a short streak along its path, at the height it flies
        private readonly Dictionary<Gunplay.Round, SpriteRenderer> _rounds = new Dictionary<Gunplay.Round, SpriteRenderer>();
        private readonly Dictionary<Gunplay.Round, (Vector3 off, float gone)> _roundFrom = new Dictionary<Gunplay.Round, (Vector3, float)>();   // where the drawn round started relative to its real line
        const float RampTiles = 1.5f;   // the length over which a round settles onto its real line (at the start for NPC shots, at the end for a player's shot at a body)
        private void TickRounds()
        {
            foreach (var r in Gunplay.Flying)
            {
                if (r.Wait > 0f) continue;
                var feel = WeaponFeel.For(r.W?.Db);
                if (!_rounds.TryGetValue(r, out var sr) || sr == null)
                {
                    var col = feel.Rail ? RailColor : TracerColor; col.a = Mathf.Max(0.6f, feel.Tracer);
                    _rounds[r] = sr = NewSprite("Round", White(), col, _root, 8);
                }
                float y = -(r.Y + Ballistics.FeetBelow + r.FeetAdj) + Gunplay.DrawH(r) * Ballistics.BodyTiles;
                // Yan, 2026-11-13: "the bullets are coming from the character's head, around the eye area". The round flies at the crosshair's height from the shooter's feet position, so aiming up the screen
                // starts it at head height. VISUAL ONLY (the hit maths is untouched): it is drawn leaving the gun's muzzle and eases onto its real line over the first RampTiles of flight.
                if (!_roundFrom.TryGetValue(r, out var st))
                {
                    var mk = r.Shooter != null ? _markerOf(r.Shooter) : null; var hv = mk != null ? _heldOf(mk)?.Use(r.W) : null;
                    _roundFrom[r] = st = hv != null && hv.Visible ? (hv.Muzzle() - new Vector3(r.X, y, 0f), r.Gone) : (Vector3.zero, r.Gone);
                }
                float len = Mathf.Clamp(r.Speed * 0.012f, 0.25f, 1.2f), back = Mathf.Min(len, r.Gone - (st.off.x == 0f && st.off.y == 0f ? 0f : st.gone));   // never behind the muzzle (it was drawn across the gun: the head starts AT the muzzle)
                float lift = Gunplay.DrawH(r) * Ballistics.BodyTiles - Ballistics.FeetBelow - r.FeetAdj;
                float ease = Gunplay.DrawEase(r, st.gone, r.AimDist > 0f && lift > 0.5f ? Mathf.Max(RampTiles, r.AimDist) : RampTiles);   // high on a tall body: climb the whole way, not along the floor to its feet and then up
                float ox = st.off.x * ease, oy = st.off.y * ease;
                sr.transform.position = new Vector3(r.X - r.Dx * back * 0.5f + ox, y + r.Dy * back * 0.5f + oy, 0f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-r.Dy, r.Dx) * Mathf.Rad2Deg);
                sr.transform.localScale = new Vector3(back, (feel.Rail ? 2f : 1f) / WeaponArt.PixelsPerUnit, 1f);
                sr.sortingOrder = TacticalGridView.SortAt(-r.Y) + 20;
            }
            foreach (var k in _rounds.Keys.Where(k => !Gunplay.Flying.Contains(k)).ToList()) { if (_rounds[k] != null) Object.Destroy(_rounds[k].gameObject); _rounds.Remove(k); _roundFrom.Remove(k); }
        }

        // Yan, 2026-11-13: "show me the actual hitboxes on the enemies". F6 (dev). Every live enemy's boxes straight from Ballistics.Boxes (the numbers a round is tested against): red = head, yellow = torso (the thin
        // inner one is the torso proper, the wider is the arm zone), green = legs, orange = a mutant's body; the eel's samples out of the water are columns from their footing up to the height they are drawn at
        // (magenta = head zone, cyan = body). A round hits when its line passes inside a box's half-width at its own height; the eel ignores height inside its column.
        private readonly List<SpriteRenderer> _boxPool = new List<SpriteRenderer>(); private int _boxUsed;
        private void BoxLine(float x0, float y0, float x1, float y1, Color c)
        {
            if (_boxUsed >= _boxPool.Count) { var n = NewSprite("HitBox", White(), c, _root, 12); _boxPool.Add(n); }
            var sr = _boxPool[_boxUsed++]; sr.gameObject.SetActive(true); sr.color = c; sr.sortingOrder = WorldArt.SortTop + 40;
            float w = Mathf.Max(Mathf.Abs(x1 - x0), 0.03f), h = Mathf.Max(Mathf.Abs(y1 - y0), 0.03f);
            sr.transform.position = new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f); sr.transform.localScale = new Vector3(w, h, 1f);
        }
        private void BoxRect(float xc, float yLow, float half, float yHigh, Color c)
        {
            float l = xc - half, r = xc + half;
            BoxLine(l, yLow, r, yLow, c); BoxLine(l, yHigh, r, yHigh, c); BoxLine(l, yLow, l, yHigh, c); BoxLine(r, yLow, r, yHigh, c);
        }
        private void TickBoxes()
        {
            _boxUsed = 0;
            if (Ballistics.ShowBoxes)
            {
                foreach (var u in EncounterState.Enemies)
                {
                    if (u == null || !u.IsAlive()) continue;
                    var (ux, uy) = Ballistics.Pos(u); float feet = -(uy + Ballistics.Feet(u));
                    foreach (var (lo, hi, half, part, bcx) in Ballistics.BoxesC(u))
                    {
                        var col = part == "Head" ? new Color(1f, 0.15f, 0.15f, 0.45f) : part == "Legs" ? new Color(0.2f, 1f, 0.3f, 0.45f) : part == "Body" ? new Color(1f, 0.55f, 0.1f, 0.45f) : new Color(1f, 0.9f, 0.2f, 0.45f);
                        BoxLine(ux + bcx - half, feet + lo * Ballistics.BodyTiles, ux + bcx + half, feet + hi * Ballistics.BodyTiles, col);   // one filled band per 2 pixel rows: together, the silhouette the round sees
                    }
                }
            }
            if (FrameDebug.On) TickFrameDebug();
            for (int i = _boxUsed; i < _boxPool.Count; i++) if (_boxPool[i] != null && _boxPool[i].gameObject.activeSelf) _boxPool[i].gameObject.SetActive(false);
        }

        public void Tick()
        {
            DrawBlood();
            TickMelee();
            TickAura();
            TickRounds();
            TickBoxes();
            float now = Time.time;
            foreach (var e in CombatFx.Pending)
            {
                if (e.Killed && e.Target != null) _dying.Add(e.Target);
                if (e.Now) { var rt = e; At(now + e.Delay, () => Play(rt)); continue; }   // real-time fork: no queue, no waiting for walkers
                float start = Mathf.Max(now, _nextFree);
                float gap = e.Kind == "shot" ? 0.14f + 0.07f * (e.Rounds - 1) : e.Kind == "reload" ? 0.15f : 0.22f;
                if (_nextFree - now > 1.2f) gap *= 0.4f;            // a big enemy turn: catch up instead of lagging
                _nextFree = start + gap;
                var ev = e;
                At(start, () => PlayWhenReady(ev, 0));
            }
            CombatFx.Pending.Clear();

            for (int i = 0; i < _timers.Count; i++)
            {
                if (_timers[i].at > now) continue;
                var act = _timers[i].act;
                _timers.RemoveAt(i--);
                act();
            }

            float dt = Time.deltaTime;
            for (int i = 0; i < _mags.Count; i++)
            {
                var m = _mags[i];
                if (m.Sr == null) { _mags.RemoveAt(i--); continue; }
                bool rest = HeldPoseMath.Fall(ref m.X, ref m.Y, ref m.Vx, ref m.Vy, ref m.Deg, ref m.Spin, m.Floor, dt, m.Brass || m.Sr.sprite.bounds.size.x > 0.5f ? 0f : 90f);      // (a gun he let go of lies flat too)
                m.Sr.transform.position = new Vector3(m.X, m.Y, 0f);
                m.Sr.transform.localRotation = Quaternion.Euler(0f, 0f, m.Deg);
                if (!rest) continue;
                m.Sr.sortingOrder = 2;                                                 // on the floor, under everyone
                if (m.Brass) { _brass.Enqueue(m.Sr); while (_brass.Count > MaxBrass) { var old = _brass.Dequeue(); if (old != null) Object.Destroy(old.gameObject); } }
                else Decal(m.Sr);
                _mags.RemoveAt(i--);
            }
            for (int i = 0; i < _live.Count; i++)
            {
                var p = _live[i];
                float t = now - p.Born;
                if (p.Sr == null || t >= p.Life)
                {
                    if (p.Sr != null && p.Stick) Decal(p.Sr);
                    else if (p.Sr != null) Object.Destroy(p.Sr.gameObject);
                    _live.RemoveAt(i--);
                    continue;
                }
                if (p.Frames != null) p.Sr.sprite = p.Frames[Mathf.Min(p.Frames.Length - 1, (int)(t / p.Life * p.Frames.Length))];
                p.Vel.y -= p.Gravity * dt;
                if (p.Friction > 0f) p.Vel *= Mathf.Exp(-p.Friction * dt);
                p.Sr.transform.position += p.Vel * dt;
                if (p.FaceVel && p.Vel.x * p.Vel.x + p.Vel.y * p.Vel.y > 1e-4f) p.Sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(p.Vel.y, p.Vel.x) * Mathf.Rad2Deg);
                if (p.Fade) { var c = p.Sr.color; c.a = p.Alpha * (1f - Mathf.Clamp01((t / p.Life - p.FadeFrom) / Mathf.Max(0.01f, 1f - p.FadeFrom))); p.Sr.color = c; }
            }

            FxLights.Frame.Clear(); FxLights.Scene.Clear(); DrawOrbs(); DrawBullets(); DrawSwarm(); DrawJet(); SpecimenCord(); DrawThreads(); DrawHazards();   // the views refill the steady glows every frame (FxLights.Frame)
            DrawRing();
            DrawPings(); DrawLobs();                                                           // 2026-12-18: squad pings
            DrawDeckFx();
            DrawEelBody();
            using (Perf.Sec("CombatFxView.Grinder")) DrawGrinder();                // 2026-12-10: the Grinder's body (CombatFxView.GrinderBody.cs)
            DrawAcid();

            float st = now - _shakeAt;
            float amp = st < ShakeTime && !Execution.Active(Player.Current) ? _shakeAmp * (1f - st / ShakeTime) : 0f;
            ShakeOffset = amp > 0f ? new Vector3(Random.Range(-amp, amp), Random.Range(-amp, amp), 0f) : Vector3.zero;
        }

        /// <summary>Hit flash (red, or violet for psi) and a 1-pixel knockback, and a mutant's lunge.
        /// Call after the marker's position and colour are set for the frame.</summary>
        public void ApplyTo(ICombatant unit, SpriteRenderer marker)
        {
            float now = Time.time;
            var pos = marker.transform.position;
            if (_hurt.TryGetValue(unit, out var h) && now - h.at < HurtTime)
            {
                float k = 1f - (now - h.at) / HurtTime;
                var c = h.psi ? new Color(0.8f, 0.5f, 1f, marker.color.a) : new Color(1f, 0.5f, 0.45f, marker.color.a);
                marker.color = c;
                pos.x += h.dx * k / 16f; pos.y += h.dy * k / 16f;
            }
            if (_lunge.TryGetValue(unit, out var l) && now - l.at < LungeTime)
            {
                float s = Mathf.Sin((now - l.at) / LungeTime * Mathf.PI) * 0.25f;
                pos.x += l.dx * s; pos.y += l.dy * s;
            }
            marker.transform.position = pos;
        }

        private void At(float t, System.Action act) => _timers.Add((t, act));

        private void PlayWhenReady(FxEvent e, int waited)
        {
            if (waited < 60 && e.Actor != null && IsMoving != null && IsMoving(e.Actor))   // max ~3 s
            {
                At(Time.time + 0.05f, () => PlayWhenReady(e, waited + 1));
                _nextFree = Mathf.Max(_nextFree, Time.time + 0.1f);
                return;
            }
            Play(e);
        }

        private void Play(FxEvent e)
        {
            float now = Time.time;
            var marker = e.Actor != null ? _markerOf(e.Actor) : null;
            var held = marker != null && e.Kind != "strike" ? _heldOf(marker)?.Use(e.Weapon) : null;   // RT 7z-c: which of two guns
            if (held != null && !held.Visible) held = null;
            Vector3 from = marker != null ? marker.transform.position : TacticalGridView.GridToWorld(e.FromX, e.FromY);
            var targetMarker = e.Target != null ? _markerOf(e.Target) : null;
            Vector3 to = targetMarker != null ? targetMarker.transform.position : TacticalGridView.GridToWorld(e.ToX, e.ToY);
            if (e.EndX >= 0f || e.Flying || e.Landed) to = new Vector3(e.EndX, -e.EndY + e.Lift, 0f);   // real-time fork: where the round really stopped (2026-12-26: past the map's west edge too: the gun jumped to point at tile 0,0)
            var (dx, dy) = Dir(from, to);
            var feel = WeaponFeel.For(e.Weapon?.Db);

            if (e.Kind == "camshake") { if (e.Actor == Player.Current) Shake(e.Seconds); return; }   // an execution's screen shake (Execution.FireEvents): only on the executor's own screen
            if (TakePing(e, from)) return;                                                             // 2026-12-18: a squad ping (CombatFxView.Ping.cs)
            if (TakeLob(e, from, to)) return;
            if (e.Kind == "px") { if (LiveGrinder.Owns && e.Px != null && e.Px.StartsWith("grind_", System.StringComparison.Ordinal)) return; PxAimed(e, from); return; }                                          // RT fx 4: a ready-made strip at a tile (2026-12-04: aimed, or flying, when the event carries an aim point)
            if (e.Kind == "glint" || e.Kind == "parry" || e.Kind == "stagger" || e.Kind == "aura" || e.Kind == "finisher" || e.Kind == "smoke" || e.Kind == "deflect" || e.Kind == "dodge" || e.Kind == "hookchain" || e.Kind == "tubelash" || e.Kind == "glassburst" || e.Kind == "beastslash" || e.Kind == "howlwave" || e.Kind == "vergerhat" || e.Kind == "scytheember")
            {
                if (e.Kind == "deflect" && e.Target != null && targetMarker != null && e.Lift < 0.5f) to = targetMarker.transform.position;
                BossFx(e, from, to);
                return;
            }
            switch (e.Kind)
            {
                case "shot":
                    if (e.Landed)                                // RT 8: a flying round came down - the impact only
                    {
                        float lx = to.x - from.x, ly = to.y - from.y, ll = Mathf.Max(0.01f, Mathf.Sqrt(lx * lx + ly * ly));
                        if (e.CoverHit || e.Through) CoverImpact(e, lx / ll, ly / ll);
                        if (e.Hit && e.Target != null) Wound(e, to, lx / ll, ly / ll, false);
                        break;
                    }
                    if (!e.AtEel && !(e.Flying && e.Actor is Player)) held?.AimAt(to, now + 0.35f + 0.07f * e.Rounds);
                    if (e.Jammed) { At(now + 0.03f, () => held?.Twitch()); Sfx.Play("dryfire", from); return; }
                    float wait = held != null && held.ScriptBeat.HasValue ? 0f : 0.03f;   // an execution's gun is already on him: a wait here ran into the hit-stop, so the flash came after the freeze with the barrel already kicked up
                    for (int i = 0; i < e.Rounds; i++)
                    {
                        int n = i;
                        At(now + wait + 0.07f * i, () => SubShot(e, feel, held, from, to, n));
                    }
                    break;
                case "melee":
                    held?.AimAt(to, now + HeldPoseMath.SwingLength);
                    held?.Swing();
                    Sfx.Play("swing", from);
                    if (e.Hit) At(now + 0.1f, () => Wound(e, to, dx, dy, false));
                    if (e.Hit && e.Weapon?.Db != null && Melee.Blunt.Contains(e.Weapon.Db.Name))           // RT fx 4: the bat, the hammer, the sledge land with a dust-coloured thump
                        At(now + 0.1f, () => PxFx("blunt_hit", to + new Vector3(0f, 0.35f, 0f), 0f, 0f, PxHalf));
                    break;
                case "impact":                                  // RT 7a: a thrown weapon lands in a body
                    if (e.Hit) Wound(e, to, dx, dy, false);
                    break;
                case "strike":
                    if (e.Actor != null) _lunge[e.Actor] = (now, dx, dy);
                    Sfx.Play(e.Psi ? "psi" : "claw", from); MutantVoice.Voice(e.Actor as Mutant, MutantVoice.Say.Attack, Vision.Shows(e.Actor));
                    if (e.Psi) Puff("fx_hit_psi", from, 0.25f);
                    if (e.Hit) At(now + 0.09f, () => Wound(e, to, dx, dy, e.Psi));
                    break;
                case "kill":                                    // blown up: outward from the blast centre
                    var (bx, by) = Dir(TacticalGridView.GridToWorld(e.FromX, e.FromY), to);
                    Wound(e, to, bx, by, false);
                    break;
                case "charge":                                  // Boss 2: its eyes shut, it gathers itself
                    if (e.Actor == MotherHollow.Shown?.Unit) Sfx.Play("hz_breath", from, 0.6f, 0.05f, 0.8f); else Sfx.Play("psi", from, 0.5f, 0.05f, 0.7f);      // (the Elder is a beast: no psychic sounds or violet flashes)
                    break;
                case "release":                                 // Boss 2: the eyes snap open - a flash at the brain
                    if (e.Actor == MotherHollow.Shown?.Unit) break;      // (his mouth and the spit's own sound say it: DrawElder)
                    if (!LiveSpecimen.Owns) Puff("fx_hit_spark", from + new Vector3(0f, 1.3f, 0f), 0.22f, 0f, new Color(0.85f, 0.6f, 1f), 3.5f);
                    Sfx.Play("psi", from, 0.8f, 0.05f, 1.2f);
                    break;
                case "pulse":                                   // Boss 2: the wave of force at a crack
                    if (e.Actor == MotherHollow.Shown?.Unit) { Sfx.Play("hz_burst", from, 1f, 0.02f, 0.7f); Shake(0.35f); break; }      // (its ring is drawn acid green: DrawElder)
                    if (!LiveSpecimen.Owns) Puff("fx_hit_spark", from + new Vector3(0f, 1.3f, 0f), 0.4f, 0f, new Color(0.85f, 0.6f, 1f), 6f);
                    Sfx.Play("psi", from, 1f, 0.02f, 0.35f); Shake(0.35f);
                    break;
                case "psihit":                                  // Boss 2: one of its attacks lands on someone
                    if (e.Target != null) Wound(e, to, 0f, 0f, true);
                    break;
                case "void":                                    // Boss 2: the void pull opens over the vat
                    if (!LiveSpecimen.Owns) PxFx("void_pull", from + new Vector3(0f, 0.6f, 0f), 0f, 0f, PxFull);
                    Sfx.Play("psi", from, 1f, 0.05f, 0.6f);
                    break;
                case "escape":                                  // Boss 2: the full-size void swallows it
                    if (!LiveSpecimen.Owns) PxFx("void_escape", from + new Vector3(0f, 0.6f, 0f), 0f, 0f, PxFull);
                    Sfx.Play("psi", from, 1f, 0.05f, 0.4f); Shake(0.3f);
                    break;
                case "zap":                                     // RT fx 3: a Livewire anomaly discharges into someone
                    PxFx("zap_hit", to + new Vector3(0f, 0.4f, 0f), 0f, 0f, PxFull);
                    break;
                case "reload":
                    if (held == null) break;
                    if (e.Jammed)                               // RT 6f: clearing a jam - slap the magazine, rack the action
                    {
                        float jl = e.Seconds > 0f ? e.Seconds : 0.8f;
                        held.StartClear(jl);
                        At(now + 0.2f * jl, () => Sfx.Play("hit_hard", from, 0.35f));
                        At(now + 0.6f * jl, () => Sfx.Play("reload_mag", from, 0.6f));   // ponytail: no rack sound of its own yet
                        break;
                    }
                    if (e.Seconds < 0f) { held.StopReload(); break; }   // RT 6h: cut short
                    float len = e.Seconds > 0f ? e.Seconds : feel.ReloadTime;
                    held.StartReload(feel, e.Weapon.MagCapacity, len, e.Rounds > 1 ? e.Rounds : 0);
                    Sfx.Play(Sfx.Reload(feel), from, 0.8f);
                    At(now + (feel.Reload == "cylinder" ? Mathf.Min(0.3f, 0.2f * len) : feel.Reload == "break" ? 0.17f * len : 0.2f * len), () =>   // RT 6k: when it's open
                    {
                        if (held == null || !held.Visible) return;
                        var at = held.Gun.position;
                        if (feel.Reload == "mag" && WeaponArt.Mag(WeaponArt.Identify(e.Weapon.Db).cat, WeaponArt.Identify(e.Weapon.Db).key).mag == null) Bit(at, new Color(0.2f, 0.22f, 0.23f), 2, 3, new Vector3(0f, -0.2f, 0f), 4f, 0.45f, 4);
                        else if (feel.Reload == "cylinder" || feel.Reload == "break")
                        {
                            // RT 6k (Yan): opening the cylinder or the breech dumps the spent ones - as many as were fired
                            int spent = e.Seconds > 0f ? e.Rounds : Mathf.Min(e.Weapon.MagCapacity, 6);
                            for (int i = 0; i < spent; i++)
                                DropBrass(at, feel.CaseKind, Random.Range(-0.4f, 0.4f), Random.Range(0.1f, 0.6f), FloorOf(held), 7);
                        }
                    });
                    break;
            }
        }

        private void SubShot(FxEvent e, WeaponFeel feel, HeldWeaponView held, Vector3 from, Vector3 to, int i)
        {
            held = held?.Use(e.Weapon);                                         // RT 7z-c: the pistols alternate between these delayed calls
            if (held != null && !held.Visible) held = null;
            Vector3 muzzle = held != null ? held.Muzzle() : from;
            bool last = i == e.Rounds - 1;
            if (e.Now)
            {
                // real-time fork: one real round. Flash, sound and casing once a trigger pull; the tracer to where it stopped.
                if (!e.Pellet)
                {
                    held?.Recoil(feel, 1f);
                    Sfx.Play(Sfx.Shot(e.Weapon?.Db, feel), muzzle, feel.Flash == 0 ? 0.35f : 1f, 0.07f, feel.Flash == 0 ? 1.35f : 1f);
                    if (feel.Rail) Flash(held, "fx_muzzle_rail", 0.1f, muzzle);
                    else if (feel.Flash == 0) Puff("fx_muzzle_puff", muzzle, 0.3f, 0.3f);
                    else Muzzle(e, feel, held, muzzle, to);
                    if (feel.Casing != null && held != null)                      // 2026-11-15: the real-time branch threw no case at all; now from the gun's ejection port, a pump when its fore-end is back
                    {
                        float wait = held.EjectDelay; var h = held; var fe = feel;
                        if (wait <= 0f) Eject(h, fe); else At(Time.time + wait, () => Eject(h, fe));
                    }
                    if (e.Actor is Player && feel.Shake > 0f) { _shakeAt = Time.time; _shakeAmp = feel.Shake; }
                }
                if (e.Flying) return;                                          // RT 8: the round itself is drawn while it flies (TickRounds)
                Tracer(muzzle, e.Hit && held != null && held.ScriptBeat.HasValue ? muzzle + Along(held) * Vector3.Distance(muzzle, to) : to, feel);   // (an execution's hit: straight out of the barrel, not down to his middle)
                float rx = to.x - muzzle.x, ry = to.y - muzzle.y, rl = Mathf.Max(0.01f, Mathf.Sqrt(rx * rx + ry * ry));
                if (e.CoverHit || e.Through) CoverImpact(e, rx / rl, ry / rl);
                if (e.Hit && e.Target != null) Wound(e, to, rx / rl, ry / rl, false);
                return;
            }
            held?.Recoil(feel, i == 0 ? 1f : 0.7f);

            Sfx.Play(Sfx.Shot(e.Weapon?.Db, feel), muzzle, feel.Flash == 0 ? 0.35f : 1f, 0.07f, feel.Flash == 0 ? 1.35f : 1f);   // suppressed: quieter, thinner
            if (feel.Rail) Flash(held, "fx_muzzle_rail", 0.1f, muzzle);
            else if (feel.Flash == 0) Puff("fx_muzzle_puff", muzzle, 0.3f, 0.3f);
            else Muzzle(e, feel, held, muzzle, to);

            var end = to;
            float mx = to.x - muzzle.x, my = to.y - muzzle.y, len = Mathf.Max(0.01f, Mathf.Sqrt(mx * mx + my * my));
            float nx = mx / len, ny = my / len;
            if (e.NoLos) { end.x = muzzle.x + mx * 0.55f; end.y = muzzle.y + my * 0.55f; }
            else if (e.CoverHit && last) { var c = TacticalGridView.GridToWorld(e.CoverX, e.CoverY); end.x = c.x + Random.Range(-0.25f, 0.25f); end.y = c.y + Random.Range(-0.1f, 0.3f); }   // Batch 105: into the cover
            else if (!e.Hit) { float s = Random.Range(-0.45f, 0.45f); end.x = to.x + nx * 1.5f - ny * s; end.y = to.y + ny * 1.5f + nx * s; }
            else if (i > 0) { float s = Random.Range(-0.15f, 0.15f); end.x += -ny * s; end.y += nx * s; }
            Tracer(muzzle, end, feel);

            if (feel.Casing != null && held != null)
            {
                float side = held.AimLeft ? -1f : 1f;
                DropBrass(held.Gun.position, feel.CaseKind, -side * Random.Range(0.4f, 0.9f), Random.Range(1.2f, 1.8f), FloorOf(held), 7);   // RT 6k: it lands
            }
            if (e.Actor is Player && feel.Shake > 0f) { _shakeAt = Time.time; _shakeAmp = feel.Shake; }

            if (!last) return;
            bool landSeen = e.EndX < 0f || Vision.Sees(Mathf.RoundToInt(e.EndX), Mathf.RoundToInt(e.EndY)) || e.Actor is Player;   // an impact in the dark is not drawn or heard
            if ((e.CoverHit || e.Through) && (landSeen || Vision.Sees(e.CoverX, e.CoverY))) CoverImpact(e, nx, ny);
            if (e.Hit && e.Target != null) Wound(e, to, nx, ny, false);
            else if ((e.Hit || e.NoLos) && !e.CoverHit && landSeen) { if (!PxFx("hit_spark", end, -nx, -ny, PxHalf)) Puff("fx_hit_spark", end, 0.18f); Sfx.Play("hit_hard", end, 0.6f, 0.15f); }     // a door, a barrel, a wall
        }

        /// <summary>A blow lands on a unit: flash, knockback, blood puff, a splatter on the ground behind
        /// it, and the death fall if this was the killing blow.</summary>
        private void Wound(FxEvent e, Vector3 at, float dx, float dy, bool psi)
        {
            Hurt(e.Target, dx, dy, psi);
            bool seen = e.Target is Player || Vision.Shows(e.Target);   // 2026-12-07 (Yan: hit effects and hurt sounds "in the air" with nobody there): a hit on a unit you cannot see made its puff and cry anyway
            if (seen) Sfx.Play(e.Target is Player ? "hurt" : "hit_flesh", at, 0.9f, 0.1f);
            if (seen && e.Target is Mutant mv) MutantVoice.Voice(mv, e.Killed ? MutantVoice.Say.Die : MutantVoice.Say.Hurt);
            // 2026-12-02 (Yan: blood should be physical, and "only hits on a human target below 50% create the blood effect and the trickle"): a human above half health shows a spark and the flinch, no blood
            // (the armour did something); at or below half the wound throws droplets that fly, hit walls and floor and stain them (Blood.cs, DrawBlood); mutants and creature bosses keep the puff and splat
            int kind = psi || e.Target == null || !GameConstants.Gore ? 0 : Blood.Wound(e.Target, dx, -dy, e.Overkill + 100, e.Killed, e.Weapon, e.Part);   // 0 = the old puff and splat, 1 = a spark only, 2 = physical blood (a human boss bleeds on a share of the hits from 50 %, on all from 20 %)
            if (!seen) { }
            else if (kind == 1) Puff("fx_hit_spark", at, 0.14f);
            else Puff(psi ? "fx_hit_psi" : "fx_hit_blood", at, 0.2f);
            if (kind == 0 && !psi && GameConstants.Gore) Splat(at, dx, dy);
            if (!psi && GameConstants.Gore && e.Target != null && kind != 1) OnWound?.Invoke(e.Target, dy);
            if (e.Killed && e.Target != null && _dying.Remove(e.Target)) OnKill?.Invoke(e.Target, dx, dy, e.HeadOff ? 3 : e.Overkill >= GibOverkill * 3 ? 2 : e.Overkill >= GibOverkill ? 1 : 0);
        }
        public const int GibOverkill = 150;

        /// <summary>Batch 105: a round hits a piece of cover. What flies off and the sound follow its material: splinters off
        /// wood, dust and chips off concrete, sparks off metal, earth off sandbags, leaves off brush.</summary>
        private void CoverImpact(FxEvent e, float dx, float dy)
        {
            var at = TacticalGridView.GridToWorld(e.CoverX, e.CoverY);
            at.y += 0.25f;
            var m = e.CoverMat;
            var (r, g, b) = Materials.Chip(m);
            if (Materials.Sparks(m)) { if (!PxFx("ricochet", at, -dx, -dy, PxHalf)) Puff("fx_hit_spark", at, 0.18f); }   // RT fx 3: metal rings off
            else if (!e.Through) PxFx("bullet_impact", at, dx, dy, PxHalf);                                                // concrete, wood, earth: a puff of grit
            for (int k = 0; k < (e.Through ? 6 : 4); k++)   // chips fly back toward the shooter, or out the far side when it goes through
            {
                float side = e.Through ? 1f : -1f, sp = Random.Range(0.6f, 1.6f);
                var col = new Color(r * Random.Range(0.8f, 1.1f), g * Random.Range(0.8f, 1.1f), b * Random.Range(0.8f, 1.1f));
                Bit(at, col, 1, 1, new Vector3(side * dx * sp + Random.Range(-0.4f, 0.4f), side * dy * sp + Random.Range(0.4f, 1.2f), 0f), 5f, 0.45f, 6);
            }
            Sfx.Play(Materials.Sound(m), at, 0.6f, 0.15f);
        }

        private void Hurt(ICombatant unit, float dx, float dy, bool psi)
        {
            if (unit != null) _hurt[unit] = (Time.time, dx, dy, psi);
        }

        private static (float, float) Dir(Vector3 a, Vector3 b)
        {
            float x = b.x - a.x, y = b.y - a.y, l = Mathf.Sqrt(x * x + y * y);
            return l < 0.001f ? (1f, 0f) : (x / l, y / l);
        }

        // ---- spawners ----

        private void Flash(HeldWeaponView held, string strip, float life, Vector3 muzzle)
        {
            var frames = Strip("Sprites/Fx/" + strip, 2, WeaponArt.PixelsPerUnit, new Vector2(0f, 0.5f));
            var sr = NewSprite("MuzzleFlash", frames?[0], new Color(1f, 0.8f, 0.3f, 1f), held != null ? held.Gun : _root, 9);
            if (held != null)
            {
                sr.transform.localPosition = held.MuzzleLocal();
                sr.flipY = held.AimLeft;
            }
            else sr.transform.position = muzzle;
            if (frames == null) sr.transform.localScale = Vector3.one * 0.15f;
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = life, Frames = frames });
        }

        // ---- Boss 2: the brain's attacks, drawn from BrainBoss's state every frame (pooled sprites) ----
        //      orbs by kind (pale ring orbs, dark void orbs, aimed bolts with a trail), the sweeping beams, the pulse's wave front,
        //      ripped cover hanging and flying, the glow gathering while its eyes are shut
        readonly List<SpriteRenderer> _orbs = new List<SpriteRenderer>(), _beams = new List<SpriteRenderer>(), _throws = new List<SpriteRenderer>();
        SpriteRenderer _wave, _glow;
        SpriteRenderer Pooled(List<SpriteRenderer> pool, int i, string name, int order)
        {
            while (pool.Count <= i) pool.Add(NewSprite(name, null, Color.white, _root, order));
            var sr = pool[i];
            if (sr != null && !sr.gameObject.activeSelf) sr.gameObject.SetActive(true);
            return sr;
        }
        static void HideFrom(List<SpriteRenderer> pool, int n) { for (int i = n; i < pool.Count; i++) if (pool[i] != null && pool[i].gameObject.activeSelf) pool[i].gameObject.SetActive(false); }
        static Vector3 W(float x, float y, float up = 0f) => new Vector3(x, -y + up, 0f);   // tile space (y down) -> world

        /// <summary>2026-11-21: the cord from the grown Specimen's brain to its eye (a sagging chain of flesh-coloured bits, slack once the eye is dead). Its shots are BulletKit bullets now (DrawBullets).</summary>
        void SpecimenCord()
        {
            var sf = SpecimenGrown.Shown; int nc = 0;
            if (sf != null && !LiveSpecimen.Owns && SpecimenGrown.Eye != null && (SpecimenGrown.EyeAlive || Time.time - SpecimenGrown.EyeDiedAt < 2f))
            {
                var (ax, ay) = SpecimenGrown.BrainCord(sf); var (ex, ey) = SpecimenGrown.EyeAt(); bool slack = !SpecimenGrown.EyeAlive;
                float len = Mathf.Sqrt((ex - ax) * (ex - ax) + (ey - ay) * (ey - ay)); int n = Mathf.Max(6, Mathf.CeilToInt(len * 6f));
                for (int k = 0; k <= n; k++)
                {
                    float t = k / (float)n, sag = (slack ? 1.2f : 0.35f) * 4f * t * (1f - t), wave = 0.08f * Mathf.Sin(Time.time * 6f + t * 9f) * (slack ? 0f : 1f);
                    var c = Pooled(_cord, nc++, "Cord", 8); if (c == null) continue;
                    c.sprite = White(); c.color = Color.Lerp(new Color(0.42f, 0.2f, 0.26f), new Color(0.62f, 0.34f, 0.38f), 0.5f + 0.5f * Mathf.Sin(t * 20f));
                    c.transform.position = W(Mathf.Lerp(ax, ex, t) + wave, Mathf.Lerp(ay, ey, t) + sag, 0.3f); c.transform.rotation = Quaternion.identity; c.transform.localScale = Vector3.one * (3f / 32f);
                }
            }
            HideFrom(_cord, nc);
        }
        readonly List<SpriteRenderer> _cord = new List<SpriteRenderer>();

        // ---------------- 2026-12-15: the bullet kit (BulletKit.cs) as the brain's own sprites: orbs, bolts, shards, marked landing spots and the cover pulse's ring. The skin follows the frame's wound phase (the strips of the vat's four phases).
        readonly List<SpriteRenderer> _kit = new List<SpriteRenderer>(); static readonly Color FleshTint = new Color(1f, 0.55f, 0.6f); static Sprite _spore;
        /// <summary>The Specimen's spore (drawn in code, 24 px at 20 a tile): a dark red core in a ring of wet flesh with four stubby growths.</summary>
        static Sprite SporeSprite()
        {
            if (_spore != null) return _spore; const int N = 24; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = x + 0.5f - N / 2f, dy = y + 0.5f - N / 2f, d = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), nub = 1.8f * Mathf.Max(0f, Mathf.Cos(a * 4f)) , R = 8.5f + nub;
                px[y * N + x] = d < 3.2f ? new Color32(112, 16, 34, 255) : d < 5.8f ? new Color32(176, 52, 72, 255) : d < R ? new Color32(226, 118, 128, 255) : d < R + 1f ? new Color32(120, 30, 48, 255) : new Color32(0, 0, 0, 0);
            }
            tex.SetPixels32(px); tex.Apply(); return _spore = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 20f);
        }
        static Sprite _acidBlob, _puddle;
        /// <summary>The Pallid Elder's acid blob (drawn in code, 24 px at 20 a tile): a dark green core, a lime body, a bright highlight and a small drip nub underneath.</summary>
        static Sprite _slash;
        /// <summary>2026-12-17 (Yan: "are the orderly's attacks supposed to look like red rectangles?"): a blade's slash, drawn in code (no art): a crescent 22 x 16 px at 20 a tile, its bright edge leading to the right, dark blood-red body fading to two thin tips behind. Rotated by its heading.</summary>
        static Sprite SlashSprite()
        {
            if (_slash != null) return _slash; const int W = 22, H = 16; var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[W * H];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float ox = x + 0.5f - 7f, oy = y + 0.5f - H / 2f, od = Mathf.Sqrt(ox * ox + oy * oy);       // the outer disc (r 14, centred a little left)
                float ix = x + 0.5f - 2f, iy = oy, id = Mathf.Sqrt(ix * ix + iy * iy);                       // the bite taken out of it (r 12.5): what is left is a crescent
                Color32 c = new Color32(0, 0, 0, 0);
                if (od <= 14f && id > 12.5f) { float edge = 14f - od; c = edge < 1.2f ? new Color32(255, 225, 215, 255) : edge < 2.4f ? new Color32(235, 60, 60, 255) : new Color32(150, 14, 26, 255); }
                px[y * W + x] = c;
            }
            tex.SetPixels32(px); tex.Apply(); return _slash = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 20f);
        }
        static Sprite AcidSprite()
        {
            if (_acidBlob != null) return _acidBlob; const int N = 24; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = x + 0.5f - N / 2f, dy = y + 0.5f - N / 2f, d = Mathf.Sqrt(dx * dx + dy * dy), drip = (dy < -4f && Mathf.Abs(dx) < 1.6f) ? (dy + 11f) * -0.3f : 0f, R = 8f + drip, hl = Mathf.Sqrt((dx + 2.6f) * (dx + 2.6f) + (dy - 2.8f) * (dy - 2.8f));
                px[y * N + x] = d >= R + 1f ? new Color32(0, 0, 0, 0) : d >= R ? new Color32(34, 78, 18, 255) : hl < 1.8f ? new Color32(232, 255, 170, 255) : d < 3.5f ? new Color32(62, 120, 22, 255) : d < 6f ? new Color32(120, 200, 40, 255) : new Color32(160, 232, 70, 255);
            }
            tex.SetPixels32(px); tex.Apply(); return _acidBlob = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 20f);
        }
        /// <summary>A puddle of acid (48 px at 20 a tile, a wobbly edge, a darker middle, four bubbles).</summary>
        static Sprite PoolSprite()
        {
            if (_puddle != null) return _puddle; const int N = 48; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = x + 0.5f - N / 2f, dy = y + 0.5f - N / 2f, d = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), R = 20f + 2.2f * Mathf.Sin(a * 5f) + 1.4f * Mathf.Sin(a * 9f + 1f);
                bool bub = false; for (int k = 0; k < 4; k++) { float bx = 9f * Mathf.Cos(k * 1.7f + 0.4f), by = 8f * Mathf.Sin(k * 1.7f + 0.4f); bub |= Mathf.Abs(Mathf.Sqrt((dx - bx) * (dx - bx) + (dy - by) * (dy - by)) - 2.4f) < 0.7f; }
                px[y * N + x] = d >= R + 1f ? new Color32(0, 0, 0, 0) : d >= R ? new Color32(40, 92, 20, 200) : bub ? new Color32(214, 255, 130, 255) : d < R * 0.55f ? new Color32(70, 140, 26, 210) : new Color32(120, 200, 44, 190);
            }
            tex.SetPixels32(px); tex.Apply(); return _puddle = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 20f);
        }
        static readonly Color AcidTint = new Color(0.62f, 1f, 0.36f);
        /// <summary>The Pallid Elder's burrow mouths glow while a howl or a crossfire winds up (the lanes themselves are hazard markers).</summary>
        void ElderGlows(ref int n)
        {
            var f = MotherHollow.Shown; if (LivePallidElder.OwnAcid || f == null || f.Drained || !f.Winding || (f.Doing != "crossfire" && f.Doing != "brood")) return;
            var l = TerrainMap.Landmarks?.Find(m => m.Name == MotherHollow.Lair); if (l == null) return; float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 12f);
            foreach (var (dx, dy) in new[] { (-13, 5), (-8, 8), (14, 5) })
            {
                var sr = Pooled(_kit, n++, "Glow", 8); if (sr == null) continue; sr.sprite = AcidSprite(); sr.color = new Color(AcidTint.r, AcidTint.g, AcidTint.b, 0.35f + 0.35f * pulse);
                sr.transform.position = W(l.X + dx + 0.5f, l.Y + dy + 0.5f, 0.2f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * (1.6f + 0.5f * pulse);
            }
        }
        static Sprite[] KitPx(string n, float ppu) { var f = Strip("Sprites/Fx/px_" + n, 0, ppu, new Vector2(0.5f, 0.5f)); return f != null && f.Length > 0 ? f : null; }
        /// <summary>A pixelfx strip as a looping skin at 15 fps; lo..hi picks the frames that loop (a one-shot's body).</summary>
        static Sprite KitFrame(Sprite[] f, float t, int lo = 0, int hi = -1) { if (hi < 0 || hi >= f.Length) hi = f.Length - 1; lo = Mathf.Min(lo, hi); return f[lo + (int)(Mathf.Max(0f, t) * PxFps) % (hi - lo + 1)]; }
        // 2026-12-17 (the swarm prototype, Swarm.cs): each bug is one small Orderly walk frame (the real sprite, scaled down, turned the way it crawls) (its wings flutter inside the baked strip).
        // Only bugs near the local player are drawn (a cap of Swarm.Max renderers is too many in the Editor). Burning bugs tint and flicker.
        readonly List<SpriteRenderer> _bugs = new List<SpriteRenderer>(), _wings = new List<SpriteRenderer>(), _fuel = new List<SpriteRenderer>(); public const float BugScale = 0.136f;   // 0.136 x the 188 px body = 0.8 tile (the real attacking Orderlies would be about 2 tiles, little-Gaunt size = scale 0.34)
        // 2026-12-18 (Yan: the flame "leaves sprites of fire instead of being a steam that shoots out and stops gradually and follows the aim"): a particle jet drawn from the flame cones. Each cone (Swarm.Flames
        // on the host, NetFlames on a client) puffs a few particles out along ITS aim; a puff slows down (drag), grows, and goes white-yellow -> orange -> grey smoke, so the jet stops gradually when you let go and bends
        // with the aim. View only (UnityEngine.Random is fine here); the damage cone is still Swarm's.
        struct JetPuff { public float X, Y, VX, VY, Age, Life, Size; }
        readonly List<JetPuff> _puffs = new List<JetPuff>(); readonly List<SpriteRenderer> _puffSr = new List<SpriteRenderer>(); float _puffSeen = -1f;
        void DrawJet()
        {
            float now = Time.time, dt = Time.deltaTime; var src = Net.Client ? Swarm.NetFlames : Swarm.Flames; float newest = _puffSeen;
            for (int k = 0; k < src.Count; k++)
            {
                var c = src[k]; if (c.T <= _puffSeen) continue; newest = Mathf.Max(newest, c.T);
                for (int j = 0; j < 4 && _puffs.Count < 500; j++)
                {
                    float a = Mathf.Atan2(c.DY, c.DX) + (UnityEngine.Random.value - 0.5f) * 0.34f, sp = 8.5f + UnityEngine.Random.value * 3f;
                    _puffs.Add(new JetPuff { X = c.X + c.DX * 0.9f, Y = c.Y + c.DY * 0.9f, VX = Mathf.Cos(a) * sp, VY = Mathf.Sin(a) * sp, Age = 0f, Life = 0.55f + UnityEngine.Random.value * 0.25f, Size = 0.3f });
                }
            }
            for (int q = 0; q < FirePools.All.Count && _puffs.Count < 500; q++)                      // a molotov pool: licks of flame rising from inside it, a few a frame
            {
                var fp = FirePools.All[q]; for (int j = 0; j < 2; j++)
                {
                    float a = UnityEngine.Random.value * 6.2832f, rr = Mathf.Sqrt(UnityEngine.Random.value) * FirePools.Radius;
                    _puffs.Add(new JetPuff { X = fp.X + Mathf.Cos(a) * rr, Y = fp.Y + Mathf.Sin(a) * rr, VX = 0f, VY = -1.4f - UnityEngine.Random.value, Age = 0f, Life = 0.4f + UnityEngine.Random.value * 0.3f, Size = 0.35f });
                }
            }
            _puffSeen = newest; int n = 0;
            for (int i = _puffs.Count - 1; i >= 0; i--)
            {
                var p = _puffs[i]; p.Age += dt; if (p.Age >= p.Life) { _puffs.RemoveAt(i); continue; }
                float drag = Mathf.Max(0f, 1f - 2.4f * dt); p.VX *= drag; p.VY *= drag; p.X += p.VX * dt; p.Y += p.VY * dt; _puffs[i] = p;
            }
            for (int i = 0; i < _puffs.Count; i++)
            {
                var p = _puffs[i]; float u = p.Age / p.Life; var sr = Pooled(_puffSr, n++, "Puff", 9); if (sr == null) continue; sr.sprite = White();
                sr.color = u < 0.25f ? new Color(1f, 0.95f - u * 0.6f, 0.55f - u * 1.4f, 0.95f) : u < 0.6f ? new Color(1f, 0.62f - (u - 0.25f) * 0.9f, 0.08f, 0.85f - (u - 0.25f) * 0.4f) : new Color(0.28f, 0.2f, 0.17f, 0.55f * (1f - u) / 0.4f);
                sr.transform.position = W(p.X, p.Y, 0.5f); sr.transform.rotation = Quaternion.Euler(0f, 0f, p.Age * 220f + i * 37f); sr.transform.localScale = Vector3.one * (p.Size + u * 0.95f);
            }
            HideFrom(_puffSr, n);
        }
        void DrawSwarm()
        {
            int n = 0, nw = 0; var baked = Swarm.On ? KitPx("roach", 45f) : null;   // 2026-12-18 (Yan): small mutated cockroaches seen from above (ArtSource/make_roach.py), not mini-Orderlies
             var a = BossArt.Of("orderly"); var fr = baked ?? (Swarm.On && a != null ? BossArt.Frames(a, "walk") : null); float bsc = baked != null ? 1f : BugScale;   // (ArtSource/make_orderly_bug.py: the walk frames area-averaged to 48 px cells, 0.8 tile; the point-sampled big sprite is the fallback)
            if (fr != null && fr.Length > 0 && Player.Current != null)
            {
                var (cx, cy) = Ballistics.Pos(Player.Current); float now = Time.time;
                for (int i = 0; i < Swarm.Max; i++)
                {
                    if (!Swarm.Live[i]) continue; float x = Swarm.X[i], y = Swarm.Y[i]; if (Mathf.Abs(x - cx) > 16f || Mathf.Abs(y - cy) > 11f) continue;
                    if (GameServices.Grid != null && !GameServices.Grid.CheckLineOfSight(Player.Current.X, Player.Current.Y, (int)x, (int)y)) continue;   // 2026-12-18 (Yan: "the swarm also goes over walls"): a bug behind a wall is not drawn
                    var sr = Pooled(_bugs, n++, "Bug", 8); if (sr == null) continue; bool burn = Swarm.Fire[i] > 0f;
                    sr.sprite = fr[((int)(Swarm.Ph[i] * 0.8f) % fr.Length + fr.Length) % fr.Length]; sr.color = burn ? new Color(1f, 0.45f + 0.3f * Mathf.Sin(now * 40f + i), 0.1f) : Color.white;
                    sr.flipX = false; sr.transform.position = W(x, y, 0.3f); sr.transform.rotation = Quaternion.Euler(0f, 0f, -Swarm.Hd[i] * Mathf.Rad2Deg - 90f);   // top-down art faces UP; the heading is in tile space (y down), the world flips y
                    sr.transform.localScale = Vector3.one * bsc * (burn ? 0.6f + Swarm.Fire[i] : 1f);
                    // (the wing flutter is in the strip itself now: the dark wings on his back are cut out and swing up and down, ArtSource/make_orderly_bug.py)
                }
            }
            int nb = 0;                                                                                  // the flamethrower carrier's fuel: a small bar over their head
            if (Swarm.On) foreach (var kv in Swarm.Fuel)
            {
                if (kv.Key == null || !kv.Key.IsAlive()) continue; var (bx, by) = Ballistics.Pos(kv.Key); float fr0 = Mathf.Clamp01(kv.Value / Swarm.FuelMax);
                var back = Pooled(_fuel, nb++, "FuelBack", 40); var fill = Pooled(_fuel, nb++, "FuelFill", 41); if (back == null || fill == null) continue;
                back.sprite = White(); back.color = new Color(0.05f, 0.05f, 0.05f, 0.8f); back.transform.position = W(bx, by, 1.45f); back.transform.rotation = Quaternion.identity; back.transform.localScale = new Vector3(0.9f, 0.14f, 1f);
                fill.sprite = White(); fill.color = fr0 > 0.25f ? new Color(1f, 0.6f, 0.15f) : new Color(1f, 0.2f, 0.1f); fill.transform.position = W(bx - 0.43f * (1f - fr0), by, 1.45f); fill.transform.rotation = Quaternion.identity; fill.transform.localScale = new Vector3(0.86f * fr0, 0.1f, 1f);
            }
            if (Swarm.On && Swarm.Holding >= 0)                                                          // a hold room's door winding: a bar over it
            {
                var h = Swarm.Holds[Swarm.Holding]; float bx = h.x + h.w * 0.5f, by = h.y + h.h * 0.5f, done = Mathf.Clamp01(1f - Swarm.HoldLeft / h.secs);
                var back = Pooled(_fuel, nb++, "FuelBack", 40); var fill = Pooled(_fuel, nb++, "FuelFill", 41);
                if (back != null && fill != null)
                {
                    back.sprite = White(); back.color = new Color(0.05f, 0.05f, 0.05f, 0.85f); back.transform.position = W(bx, by, 1.6f); back.transform.rotation = Quaternion.identity; back.transform.localScale = new Vector3(2.4f, 0.26f, 1f);
                    fill.sprite = White(); fill.color = new Color(0.55f, 0.85f, 0.45f); fill.transform.position = W(bx - 1.15f * (1f - done), by, 1.6f); fill.transform.rotation = Quaternion.identity; fill.transform.localScale = new Vector3(2.3f * done, 0.18f, 1f);
                }
            }
            HideFrom(_fuel, nb);
            HideFrom(_bugs, n); HideFrom(_wings, nw);
        }
        void DrawBullets()
        {
            int n = 0; float now = Time.time; ElderGlows(ref n);
            if (BulletKit.Count > 0 || BulletKit.Waves.Count > 0)
            {
                int ph = Mathf.Clamp(BossFrame.Current?.Phase ?? 0, 0, 3); string pn = "_p" + ph;
                var orbF = Strip("Sprites/Fx/boss_brain_orbs" + pn, 8, 20f, new Vector2(0.5f, 0.5f)); var boltF = Strip("Sprites/Fx/boss_brain_bolt" + pn, 4, PxFull, new Vector2(0.75f, 0.5f));
                var ringF = Strip("Sprites/Fx/boss_brain_ring" + pn, 4, 32f, new Vector2(0.5f, 0.5f)); int anim = (int)(now * 12f) % 4;
                var reapF = KitPx("ord_slash", 38f); var blobF = KitPx("elder_blob", 40f); var pOrb = KitPx("brain_orb", 64f); var pShot = KitPx("brain_shot", 40f); var pBolt = KitPx("brain_bolt", 40f); var pDisc = KitPx("brain_disc", 64f);   // 2026-12-17 pixelfx skins (Yan: the code-drawn bullets looked bad); each falls back to the old sprite if its strip is missing
                for (int i = 0; i < BulletKit.Count; i++)
                {
                    ref var b = ref BulletKit.Pool[i]; float t = now - b.Born; if (b.Dead || !BulletKit.Pos(b, t, out var x, out var y)) continue;
                    if (t >= 0f && t < 0.06f) HazardSfx.Launch(b.Look, b.Kind, x, y, now);   // 2026-12-23: the bullet-hell bosses' shots were silent
                    if (b.Look == BulletKit.Blood && LiveOrderly.OwnBlood || b.Look == SpecimenGrown.Flesh && LiveSpecimen.Owns) continue;
                    if (b.Look == MotherHollow.Acid && (LivePallidElder.OwnAcid || b.Kind == BulletKit.Drop || b.Kind == BulletKit.Puddle && b.Acc < 0f && t >= -b.Speed / b.Acc)) continue;      // (his marks and pools are all DrawElder's)
                    var sr = Pooled(_kit, n++, "Bullet", 9); if (sr == null) continue; bool held = t <= b.Hold; bool ac = b.Look == MotherHollow.Acid, bl = b.Look == BulletKit.Blood; var BloodTint = new Color(0.78f, 0.06f, 0.1f);   // (blood: the Orderly's stand-in look: red slashes and pools drawn from the acid/white sprites, until it has art)
                    if (b.Kind == BulletKit.Puddle)                                                  // the Elder's lob: an arcing blob and a ring where it will land; then a puddle that bubbles and thins out
                    {
                        float flight = b.Acc < 0f ? -b.Speed / b.Acc : 0f;
                        if (t < flight)
                        {
                            BulletKit.Pos(b, flight, out var lx, out var ly); float k = t / Mathf.Max(0.01f, flight); var ring = ac ? null : Pooled(_kit, n++, "Mark", 8);      // (the Elder's acid draws a rim at its real radius: DrawElder)
                            if (ring != null) { ring.sprite = ringF != null ? ringF[anim] : White(); ring.color = new Color(AcidTint.r, AcidTint.g, AcidTint.b, 0.3f + 0.5f * k); ring.transform.position = W(lx, ly, 0f); ring.transform.rotation = Quaternion.identity; ring.transform.localScale = new Vector3(1f, 0.75f, 1f) * (b.Radius * (1.4f - 0.4f * k)); }
                            BulletKit.Pos(b, t + 0.03f, out var bx2, out var by2); sr.sprite = !bl && blobF != null ? KitFrame(blobF, t) : AcidSprite(); sr.color = bl ? BloodTint : Color.white; sr.transform.position = W(x, y, 0.35f + 2.6f * Mathf.Sin(Mathf.PI * k)); sr.transform.rotation = !bl && blobF != null ? Quaternion.Euler(0f, 0f, Mathf.Atan2(-(by2 - y), bx2 - x) * Mathf.Rad2Deg) : Quaternion.identity; sr.transform.localScale = Vector3.one * (!bl && blobF != null ? 1f : 1.2f); continue;
                        }
                        float age = t - flight, left = b.Life - t, wob = 1f + 0.04f * Mathf.Sin(now * 5f + i);
                        sr.sprite = PoolSprite(); sr.color = new Color(bl ? BloodTint.r : 1f, bl ? BloodTint.g : 1f, bl ? BloodTint.b : 1f, Mathf.Clamp01(left / 1.2f) * 0.9f); sr.transform.position = W(x, y, 0f); sr.transform.rotation = Quaternion.identity;
                        sr.transform.localScale = Vector3.one * b.Radius * wob * Mathf.Min(1f, 0.5f + age * 4f); continue;      // (the sprite is 2 tiles across at scale 1: drawn as big as what burns)
                    }
                    if (b.Kind == BulletKit.Drop || b.Kind == BulletKit.Stone)                                                  // a marked landing spot: a ring that fills in, then a flash where it lands
                    {
                        float k = Mathf.Clamp01(t / Mathf.Max(0.01f, b.Hold)); sr.sprite = ringF != null ? ringF[anim] : White(); sr.color = ac ? new Color(AcidTint.r, AcidTint.g, AcidTint.b, t > b.Hold ? 1f : 0f) : new Color(1f, 0.85f + 0.15f * k, 1f, t > b.Hold ? 1f : 0.35f + 0.5f * k);
                        sr.transform.position = W(x, y, 0f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = new Vector3(1f, 0.75f, 1f) * (t > b.Hold ? b.Radius * 1.4f : b.Radius * (0.6f + 0.4f * k)); continue;
                    }
                    bool fl = b.Look == SpecimenGrown.Flesh;                                      // the grown Specimen's own skin: blood and flesh, not the vat's violet
                    if (b.Kind == BulletKit.Spore)                                                 // a spore: it swells and flashes as it nears its burst
                    {
                        float k = Mathf.Clamp01(t / Mathf.Max(0.01f, b.Life)), pulse = 1f + 0.12f * Mathf.Sin(now * (8f + 14f * k));
                        sr.sprite = SporeSprite(); sr.color = t > b.Life - 0.45f && (int)(now * 16f) % 2 == 0 ? new Color(1f, 0.85f, 0.8f) : Color.white; sr.transform.position = W(x, y, 0.3f); sr.transform.rotation = Quaternion.Euler(0f, 0f, now * 40f + i * 17f);
                        sr.transform.localScale = Vector3.one * (0.8f + 0.7f * k) * pulse * (b.Radius / 0.4f); continue;
                    }
                    if (b.Kind == BulletKit.Shard && pDisc != null && !ac && !fl) { sr.sprite = KitFrame(pDisc, t + i * 0.07f); sr.color = Color.white; sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * 0.7f; continue; }   // (the disc spins itself)
                    if (b.Kind == BulletKit.Shard) { sr.sprite = White(); sr.color = ac ? AcidTint : fl ? new Color(0.85f, 0.3f, 0.35f) : new Color(0.8f, 0.55f, 1f); sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.Euler(0f, 0f, now * 720f + i * 47f); sr.transform.localScale = new Vector3(0.3f, 0.16f, 1f); continue; }
                    if (b.Kind == BulletKit.Bolt && !held)
                    {
                        BulletKit.Pos(b, t + 0.03f, out var x2, out var y2); float ang = Mathf.Atan2(-(y2 - y), x2 - x) * Mathf.Rad2Deg, bs = Mathf.Max(0.5f, b.Radius / 0.3f);
                        if (bl && reapF != null) { sr.sprite = KitFrame(reapF, t, 1, 2); sr.color = Color.white; sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.Euler(0f, 0f, ang + 21f); sr.transform.localScale = Vector3.one * Mathf.Min(bs, 0.8f); continue; }   // (38 px a tile like his body, 2026-12-17; 0.8 keeps the blade about 2.4 tiles) Yan picked direction B (blood-first): the red blade sliver of ord_slash frames 1-2 (it points 21 deg below +x in the strip, head at the lower right)
                        if (ac && blobF != null) { sr.sprite = KitFrame(blobF, t); sr.color = Color.white; sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.Euler(0f, 0f, ang); sr.transform.localScale = Vector3.one * bs; continue; }
                        if (!bl && !ac && pBolt != null) { sr.sprite = KitFrame(pBolt, t); sr.color = fl ? FleshTint : Color.white; sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.Euler(0f, 0f, ang); sr.transform.localScale = Vector3.one; continue; }
                        sr.sprite = bl ? SlashSprite() : ac ? AcidSprite() : boltF?[anim] ?? White(); sr.color = fl ? FleshTint : Color.white; sr.transform.position = W(x, y, 0.35f);
                        sr.transform.rotation = Quaternion.Euler(0f, 0f, ang); sr.transform.localScale = bl ? new Vector3(1.4f, 1.4f, 1f) : ac ? new Vector3(1.5f, 0.8f, 1f) : Vector3.one; continue;
                    }
                    if (ac && blobF != null || !ac && !bl && (b.Aimed ? pShot : pOrb) != null)    // acid: the blob flying; violet/flesh: the arcane orb, or the plasma shot when it is thrown at you
                    {
                        BulletKit.Pos(b, t + 0.03f, out var ox2, out var oy2); bool fly = !held && b.Speed > 0f && (ox2 != x || oy2 != y); float oa = Mathf.Atan2(-(oy2 - y), ox2 - x) * Mathf.Rad2Deg;
                        sr.sprite = ac ? KitFrame(blobF, t) : fly && b.Aimed ? KitFrame(pShot, t) : KitFrame(pOrb, t + i * 0.13f); sr.color = fl ? new Color(FleshTint.r, FleshTint.g, FleshTint.b, held ? 0.75f : 1f) : new Color(1f, 1f, 1f, held ? 0.75f : 1f);
                        sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = (ac || fly && b.Aimed) ? Quaternion.Euler(0f, 0f, oa) : Quaternion.identity; sr.transform.localScale = Vector3.one * Mathf.Max(0.5f, Mathf.Min(b.Radius / 0.3f, Mathf.Min(1f, 0.4f + t * 3f))); continue;
                    }
                    sr.sprite = ac ? AcidSprite() : orbF?[(b.Aimed || b.Kind == BulletKit.Orb && b.Hold > 0f ? 4 : 0) + (anim + i) % 4]; sr.color = fl ? new Color(FleshTint.r, FleshTint.g, FleshTint.b, held ? 0.75f : 1f) : new Color(1f, 1f, 1f, held ? 0.75f : 1f);   // the ones that hang and are thrown wear the void skin
                    sr.transform.position = W(x, y, 0.35f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * Mathf.Min(b.Radius / 0.3f, Mathf.Min(1f, 0.4f + t * 3f));
                }
                for (int i = 0; i < BulletKit.Waves.Count && !MotherHollow.Active && !(SpecimenGrown.Active && LiveSpecimen.Owns); i++)         // the cover pulse: a ring rolling out and fading (the Elder draws his own, acid green and fine: DrawElder)
                {
                    var w = BulletKit.Waves[i]; float r = Mathf.Min(BulletKit.PulseReach, (now - w.Start) * BulletKit.PulseSpeed); var sr = Pooled(_kit, n++, "Wave", 8); if (sr == null) continue;
                    sr.sprite = ringF != null ? ringF[(int)(now * 10f) % 4] : White(); sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1.2f - r / BulletKit.PulseReach));
                    sr.transform.position = W(w.X, w.Y, 0f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = new Vector3(1f, 0.75f, 1f) * r;
                }
            }
            HideFrom(_kit, n);
        }

        void DrawOrbs()
        {
            LiveSpecimen.Update_(); LiveGrowths.Update_(); var f = BrainBoss.Current; bool live = f != null && LiveSpecimen.Owns;          // 2027-01-01: the live Specimen draws his own (LiveSpecimen.Fx.cs); only the torn-up furniture stays here
            // Yan, 2026-11-08: the attack effects are hand-drawn, animated and come in four variations, one per wound phase (ArtSource/bosses/make_brain_fx.py): violet, violet and flesh-pink, magenta and vein red, blood-hot
            int ph = Mathf.Clamp(f?.Phase ?? 0, 0, 3); string pn = "_p" + ph;
            var orbF = Strip("Sprites/Fx/boss_brain_orbs" + pn, 8, 20f, new Vector2(0.5f, 0.5f));
            var boltF = Strip("Sprites/Fx/boss_brain_bolt" + pn, 4, PxFull, new Vector2(0.75f, 0.5f));
            int n = 0, anim = (int)(Time.time * 12f) % 4;
            foreach (var o in BrainBoss.Orbs)
            {
                if (live) break;
                if (o.Kind == "shard")                           // 2026-12-02: a splinter of the burst cover, drawn in code (a small spinning chip in the material's colour)
                {
                    var sh = Pooled(_orbs, n++, "Shard", 9); if (sh == null) continue;
                    sh.sprite = White(); sh.color = o.Look == "cabinet" ? new Color(0.62f, 0.66f, 0.7f) : o.Look == "crate" ? new Color(0.62f, 0.45f, 0.26f) : o.Look == "papers" ? new Color(0.92f, 0.9f, 0.82f) : new Color(0.5f, 0.56f, 0.62f);
                    sh.transform.position = W(o.X, o.Y, 0.35f); sh.transform.rotation = Quaternion.Euler(0f, 0f, Time.time * 720f + n * 47f); sh.transform.localScale = new Vector3(0.3f, 0.16f, 1f);
                    continue;
                }
                if (o.Kind == "bolt")
                {
                    float deg = Mathf.Atan2(-o.Dy, o.Dx) * Mathf.Rad2Deg;
                    for (int k = 0; k < 3; k++)                  // the bolt and two fading copies behind it: a trail
                    {
                        var b = Pooled(_orbs, n++, "Bolt", 9); if (b == null) continue;
                        b.sprite = boltF?[(anim + k) % 4]; b.color = new Color(1f, 1f, 1f, 1f - 0.35f * k);
                        b.transform.position = W(o.X - o.Dx * 0.35f * k, o.Y - o.Dy * 0.35f * k, 0.35f);
                        b.transform.rotation = Quaternion.Euler(0f, 0f, deg); b.transform.localScale = Vector3.one * (1f - 0.15f * k);
                    }
                    continue;
                }
                var sr = Pooled(_orbs, n++, "Orb", 9); if (sr == null) continue;
                sr.sprite = orbF?[(o.Kind == "void" ? 4 : 0) + (anim + n) % 4]; sr.color = Color.white;
                sr.transform.position = W(o.X, o.Y, 0.35f); sr.transform.rotation = Quaternion.identity;
                sr.transform.localScale = Vector3.one * Mathf.Min(1f, 0.4f + o.Age * 3f);   // they swell out of the brain
            }
            HideFrom(_orbs, n);
            if (f == null || f.Gone) { HideFrom(_beams, 0); HideFrom(_throws, 0); if (_wave != null) _wave.gameObject.SetActive(false); if (_glow != null) _glow.gameObject.SetActive(false); return; }
            var (cx, cy) = BrainBoss.Center(f);
            // the beams: a wide faint glow and a thin white core from the brain to the wall; while it winds up, a hairline where it will start
            int nb = 0;
            void Line(float deg, float len, float width, Color col)
            {
                var sr = Pooled(_beams, nb++, "Beam", 9); if (sr == null) return;
                sr.sprite = White(); sr.color = col;
                float r = deg * Mathf.Deg2Rad;
                sr.transform.position = W(cx + Mathf.Cos(r) * len / 2f, cy + Mathf.Sin(r) * len / 2f, 0.35f);
                sr.transform.rotation = Quaternion.Euler(0f, 0f, -deg);
                sr.transform.localScale = new Vector3(len, width, 1f);   // White() is one world unit (= one tile) square
            }
            var beamF = Strip("Sprites/Fx/boss_brain_beam" + pn, 4, 32f, new Vector2(0.5f, 0.5f)); var capF = Strip("Sprites/Fx/boss_brain_beamcap" + pn, 4, 32f, new Vector2(0.5f, 0.5f));
            foreach (var b in BrainBoss.Beams)
            {
                if (live) break;
                float flick = 0.85f + 0.15f * Mathf.Sin(Time.time * 60f);
                Line(b.Angle, b.Length, 0.5f, new Color(0.75f, 0.42f, 1f, 0.18f * flick));                                      // a faint wide bloom under the drawn beam
                if (beamF != null)
                {
                    float r = b.Angle * Mathf.Deg2Rad; int segs = Mathf.CeilToInt(b.Length);
                    for (int k = 0; k < segs; k++)                                                                              // the beam is drawn a tile at a time, each tile on its own frame, so it crackles along its length
                    {
                        var sg = Pooled(_beams, nb++, "Beam", 9); if (sg == null) continue; float mid = k + 0.5f, wlen = Mathf.Min(1f, b.Length - k);
                        sg.sprite = beamF[(k + (int)(Time.time * 14f)) % 4]; sg.color = new Color(1f, 1f, 1f, flick);
                        sg.transform.position = W(cx + Mathf.Cos(r) * mid, cy + Mathf.Sin(r) * mid, 0.35f); sg.transform.rotation = Quaternion.Euler(0f, 0f, -b.Angle); sg.transform.localScale = new Vector3(wlen, 1.15f, 1f);
                    }
                    var cp = Pooled(_beams, nb++, "BeamCap", 10); if (cp != null && capF != null) { cp.sprite = capF[(int)(Time.time * 14f) % 4]; cp.color = Color.white; cp.transform.position = W(cx, cy, 0.35f); cp.transform.rotation = Quaternion.Euler(0f, 0f, -b.Angle); cp.transform.localScale = Vector3.one * 1.6f; }
                }
                else Line(b.Angle, b.Length, 0.12f, new Color(1f, 0.95f, 1f, flick));                                           // (the old plain beam if the strips are missing)
            }
            // 2026-12-02: the eye scan's cone (a faint fan of rays with bright edges), a hairline where it will start, and the marked spots (a ring that fills in the second before it goes off, then a flash)
            void Seg(float x, float y, float deg, float len, float width, Color col)
            {
                var sr = Pooled(_beams, nb++, "Beam", 9); if (sr == null) return;
                sr.sprite = White(); sr.color = col; sr.transform.position = W(x, y, 0.1f); sr.transform.rotation = Quaternion.Euler(0f, 0f, -deg); sr.transform.localScale = new Vector3(len, width, 1f);
            }
            foreach (var c in BrainBoss.Cones)
            {
                if (live) break;
                for (int j = 0; j <= 8; j++) { float e = (j / 8f * 2f - 1f) * BrainBoss.ScanHalf; Line(c.Angle + e, c.Length, 0.9f, new Color(0.85f, 0.7f, 1f, 0.07f)); }
                Line(c.Angle - BrainBoss.ScanHalf, c.Length, 0.07f, new Color(0.95f, 0.85f, 1f, 0.7f)); Line(c.Angle + BrainBoss.ScanHalf, c.Length, 0.07f, new Color(0.95f, 0.85f, 1f, 0.7f));
            }
            foreach (var m in f.Moves) if (!live && m.Kind == "scan" && Time.time < m.WindUntil) Line(m.A, 14f, 0.05f, new Color(0.9f, 0.7f, 1f, 0.45f + 0.35f * Mathf.Sin(Time.time * 18f)));
            foreach (var bu in BrainBoss.Bursts)
            {
                if (live) break;
                float R = BrainBoss.BurstR;
                if (bu.FiredAt < 0f)
                {
                    float k = Mathf.Clamp01(1f - (bu.At - Time.time) / BrainBoss.BurstDelay), pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * (10f + 14f * k));
                    for (int j = 0; j < 20; j++) { float a = j * 18f; float rr = a * Mathf.Deg2Rad; Seg(bu.X + Mathf.Cos(rr) * R, bu.Y + Mathf.Sin(rr) * R, a + 90f, 0.62f, 0.09f, new Color(1f, 0.55f + 0.3f * pulse, 0.9f, 0.5f + 0.4f * k)); }
                    for (int j = 0; j < 6; j++) Seg(bu.X, bu.Y, j * 30f, R * 2f - 0.2f, 0.5f, new Color(0.9f, 0.4f, 0.8f, 0.05f + 0.15f * k));
                }
                else
                {
                    float a = 1f - (Time.time - bu.FiredAt) / 0.3f;
                    for (int j = 0; j < 8; j++) Seg(bu.X, bu.Y, j * 22.5f, R * 2f, 0.6f, new Color(1f, 0.95f, 1f, 0.8f * Mathf.Clamp01(a)));
                }
            }
            if (!live && f.Doing == "laser" && BrainBoss.Winding(f) && Player.Current != null)
            {
                var (px, py) = Ballistics.Pos(Player.Current);
                Line(Mathf.Atan2(py - cy, px - cx) * Mathf.Rad2Deg + 90f, 14f, 0.04f, new Color(0.9f, 0.6f, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * 20f)));
            }
            HideFrom(_beams, nb);
            // the pulse's wave front, fading as it spreads
            if (BrainBoss.Pulse != null && !live)
            {
                var ringF = Strip("Sprites/Fx/boss_brain_ring" + pn, 4, 32f, new Vector2(0.5f, 0.5f));
                if (_wave == null) _wave = NewSprite("Wave", ringF?[0], Color.white, _root, 8);
                _wave.gameObject.SetActive(true); if (ringF != null) _wave.sprite = ringF[(int)(Time.time * 10f) % 4];
                _wave.transform.position = W(cx, cy, 0f);
                _wave.transform.localScale = new Vector3(1f, 0.75f, 1f) * BrainBoss.Pulse.R;   // 64 px at 32 ppu = 2 tiles across: scale = radius
                _wave.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1.2f - BrainBoss.Pulse.R / BrainBoss.PulseReach));      // (the colour is drawn into the strip now)
            }
            else if (_wave != null) _wave.gameObject.SetActive(false);
            // ripped cover: it hangs and turns, then flies
            int nt = 0;
            foreach (var t in BrainBoss.Throws)
            {
                var sr = Pooled(_throws, nt++, "Thrown", 9); if (sr == null) continue;
                var spr = WorldArt.Get("p_" + t.Look + "_0") ?? WorldArt.Get("p_" + t.Look) ?? WorldArt.Get("d_" + t.Look + "_0") ?? WorldArt.Get("p_debris_0");   // 2026-12-11: never nothing (the shards must come out of something you can see)
                sr.sprite = WorldArt.SpriteOf(spr); sr.color = new Color(0.92f, 0.85f, 1f);
                float age = Time.time - t.Born, up = Mathf.Min(1f, age / 0.25f) * (0.6f + 0.08f * Mathf.Sin(age * 14f));
                sr.transform.position = W(t.X, t.Y, up);
                sr.transform.rotation = Quaternion.Euler(0f, 0f, t.Flying ? age * 540f : Mathf.Sin(age * 18f) * 8f);
            }
            HideFrom(_throws, nt);
            // the glow gathering at the brain while it concentrates
            bool wind = !live && BrainBoss.Winding(f);
            if (wind)
            {
                var glowF = Strip("Sprites/Fx/boss_brain_glow" + pn, 4, 20f, new Vector2(0.5f, 0.5f));
                if (_glow == null) _glow = NewSprite("Glow", glowF?[0] ?? orbF?[0], Color.white, _root, 9);
                _glow.gameObject.SetActive(true); if (glowF != null) _glow.sprite = glowF[(int)(Time.time * 10f) % 4];
                float k = Mathf.Abs(Time.time * 3f % 2f - 1f);
                _glow.transform.position = W(cx, cy, 0.4f);
                _glow.transform.localScale = Vector3.one * (1.5f + 1.5f * k + (f.PulseAt >= 0f ? 1.5f : 0f)) * 0.5f;      // (the strip is 1.6 tiles across, the old orb was 0.75)
                _glow.color = new Color(1f, 1f, 1f, 0.35f + 0.3f * k);
            }
            else if (_glow != null) _glow.gameObject.SetActive(false);
        }

        // ---- RT fx 3: pixelfx strips (ArtSource/fx/export_strips.py): square frames centred on the effect's origin, facing right,
        //      15 fps, played once. Yan, 2026-11-03: "full size for electric, half for guns" - guns at half-pixels (ppu 32, like the
        //      HD mutants), electric at the map's own pixels (ppu 16). False when the strip is missing (the old sprite plays instead).
        public const float PxFps = 15f, PxHalf = 32f, PxFull = 16f;
        // Yan, 2026-11-07: "when shooting, weapons leave a lingering effect of the vfx, we need to shorten the shot vfx". The ready-made muzzle and impact strips are a flash (the first 2-4 frames) and then a
        // long smoke / dust tail (the pistol's lasted 1.9 s, the shotgun's 3.3 s, a bullet impact 1.5 s, a ricochet 1.1 s at 15 fps). Shots now play only the first `keep` frames, faster, fading out over the second half.
        static readonly Dictionary<string, (int keep, float fps)> PxShort = new Dictionary<string, (int, float)>
        { ["spec_spark"] = (12, 20f), ["muzzle_pistol"] = (7, 30f), ["muzzle_smg"] = (4, 30f), ["muzzle_shotgun"] = (9, 30f), ["bullet_impact"] = (8, 30f), ["ricochet"] = (7, 30f), ["hit_spark"] = (8, 24f) };
        static readonly Dictionary<string, Sprite[]> _pxCut = new Dictionary<string, Sprite[]>();
        static readonly Dictionary<string, float> PxSpeed = new Dictionary<string, float> { ["blunt_hit"] = 1.5f, ["zap_hit"] = 1.5f, ["preach_tell"] = 2.5f, ["ord_bag"] = 1.5f, ["ferry_lure"] = 2f };      // (preach_tell: 4 s cut to his 1.4 s tell + the wave; ord_bag: a quicker spurt) hit effects that play a little faster (the other, longer ones play as made)
        // 2026-12-04 (the Pallid Elder): a px event that carries an aim point (EndX/EndY, tile space; the net already sends them) is drawn from the caster's MOUTH:
        //  - a stream strip ("elder_stream") turns to point at the aim, at full pixels (PxFull: its jet reaches about 6.5 tiles);
        //  - a projectile ("elder_blob") flies there on an arc in PxFly seconds, with a ring on the ground where it will land (the splash itself is the game's own px event, at the landing).
        static readonly Dictionary<string, (float secs, float arc)> PxFly = new Dictionary<string, (float, float)> { ["elder_blob"] = (MotherHollow.LobSeconds, 3f) };
        static readonly HashSet<string> PxMouth = new HashSet<string> { "elder_stream", "elder_blob" };
        static Sprite _ringSprite;
        static Sprite RingSprite()
        {
            if (_ringSprite != null) return _ringSprite;
            const int S = 64; var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[S * S];
            for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float d = Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f)); bool ring = d >= 28f && d <= 31.5f, dash = ((int)(Mathf.Atan2(y - 31.5f, x - 31.5f) * 6f / Mathf.PI) & 1) == 0; px[y * S + x] = ring && dash ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0); }
            tex.SetPixels32(px); tex.Apply(); return _ringSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
        }
        // 2026-12-10 (Yan: "check all the effects ... and make them match the hitboxes"): a boss strip is drawn at the size of what it stands for (maps/renders/boss_fx_reach.png).
        // 2026-12-21: the finer strips (elder_slam, prowler_bite, weaver_*, spec_spark, grind_*, ferry_hands/land) were shrunk to the 32 px a tile grid by export_strips.py (SHRINK) at the same on-screen size, so their entry is 32.
        // PxPpu: pixels per tile, = the strip's measured reach in px / the move's reach in tiles (plain strips are 32 px a tile, aimed ones 16). Kept within 2x either way (more and the pixels swim). Drawn as a transform scale of the cached strip.
        // PxStretch: aimed strips whose length (px) is laid from the caster to the aim point, so a swing or a lash ends where it really ends. Only px EVENTS use these, not other callers of PxFx.
        static readonly Dictionary<string, float> PxPpu = new Dictionary<string, float>
        {
            ["gaunt_pound"] = 32f, ["gaunt_rock"] = 32f,                                                                  // the Elder Gaunt (2026-12-22): marks of a landing, not the hit area (the rings are drawn by the hazard kit)
            ["preach_wave"] = 117f / Preacher.Radius,                   // the wave's ring 9 tiles (117 px); the shriek's blast 14 tiles (161 px)
            ["elder_slam"] = 32f, ["prowler_bite"] = 32f,                                                                 // no blow at the dash's end: half size (1.9 tiles); the bite 1.5 tiles, aimed at whom it bites
            ["weaver_snap2"] = 32f, ["weaver_hit2"] = 32f, ["weaver_cut"] = 32f,                                         // the loop shuts small; a hit/cut is a mark of 1.5 tiles, not an area
            ["spec_spark"] = 32f,   // the pulse 6 tiles; the beam's end 1 tile; the blink's landing 1.8
            ["grind_erupt"] = 32f, ["grind_dive"] = 32f, ["grind_rocks"] = 32f,   // the burrow 2.4; the dive half size; each rock 1.2
            ["zap_hit"] = 64f, ["ord_slash"] = 64f, ["ferry_hands"] = 32f, ["ferry_land"] = 32f,                          // the hands come up where you stand (1.5 tiles); the landing wave 2 tiles each way                                                                       // a landed juvenile is one tile; the grab's slash 1.75 tiles on you
        };
        static readonly Dictionary<string, float> PxStretch = new Dictionary<string, float> { ["ord_saw"] = 69f, ["ord_chop"] = 102f, ["ord_lash"] = 155f, ["ferry_bite"] = 139f, ["ferry_claw"] = 84f, ["ferry_reel"] = 157f };
        public static readonly string[] BlastFx = { "small_explosion", "smoke_bomb" };      // loaded with the map (TacticalGridView.RebuildSteps)
        void PxAimed(FxEvent e, Vector3 from)
        {
            if (e.Px.StartsWith("sfx:")) { Sfx.Play(e.Px.Substring(4), from, e.Seconds, 0.05f, e.EndY); return; }   // CombatFx.SoundAt
            if (LiveEel.Owns && (e.Px == "splash" || e.Px.StartsWith("eel_"))) return;
            if (LiveWeaver.Owns && e.Px.StartsWith("weaver_", System.StringComparison.Ordinal)) { if (e.Px == "weaver_cut" || e.Px == "weaver_hit2") LiveWeaver.Torn(from.x - 0.5f, -from.y - 0.5f, e.Px); return; }
            if (e.Px == "ord_bag") LiveOrderly.BagGone(); if (LiveOrderly.OwnBlood && (e.Px.StartsWith("ord_") || e.Px == "gaunt_rock")) return;
            if (LivePallidElder.OwnAcid && (e.Px == "acid_splash" || e.Px.StartsWith("elder_") || e.Px == "gaunt_rock")) return;          // 2026-12-31: the live Pallid Elder draws his own (LivePallidElder.Fx.cs)
            if (LiveElder.OwnGround && (e.Px == "gaunt_pound" || e.Px == "gaunt_rock")) return;          // 2026-12-31: the live Elder breaks the ground himself (LiveElder.Ground.cs); the white flash is today's sprite's
            if (e.EndX < 0f) { if (PxFx(e.Px, from, 0f, 0f, PxHalf, PxPpu.TryGetValue(e.Px, out var pp0) ? pp0 : PxHalf) && e.Px == "smoke_bomb" && e.Rounds > 0) _live[_live.Count - 1].Born -= e.Rounds / PxFps; return; }      // the strip's first 10 frames are a bomb flying in: skipped when the can itself was seen in the air (Lob)
            var to = new Vector3(e.EndX, -e.EndY, 0f);
            if (PxMouth.Contains(e.Px)) from += e.Px == "elder_blob" ? new Vector3(Mathf.Sign(to.x - from.x) * MotherHollow.LobDX, MotherHollow.LobDY, 0f) : new Vector3(Mathf.Sign(to.x - from.x) * MotherHollow.MouthDX, MotherHollow.MouthDY, 0f);      // from his feet to his mouth (the mortar: the mouth thrown up, MotherHollow.LobMouth)
            if (e.Px == "flame_stream") { float ddx = to.x - from.x, ddy = to.y - from.y, dl = Mathf.Sqrt(ddx * ddx + ddy * ddy); if (dl > 0.1f) from += new Vector3(ddx / dl * 0.95f, ddy / dl * 0.95f, 0f); }   // 2026-12-17: the jet starts at the Morgue Torch's nozzle, about a tile out along the aim (the origin tile is the player's)
            if (PxFly.TryGetValue(e.Px, out var fly))
            {
                var frames = Strip("Sprites/Fx/px_" + e.Px, 0, PxHalf, new Vector2(0.5f, 0.5f)); if (frames == null) return;
                float T = fly.secs, g = 8f * fly.arc / (T * T); var sr = NewSprite("px_" + e.Px, frames[0], Color.white, _root, 9); sr.transform.position = new Vector3(from.x, from.y, 0f);
                _live.Add(new Particle { Sr = sr, Born = Time.time, Life = T, Frames = frames, FaceVel = true, Gravity = g, Vel = new Vector3((to.x - from.x) / T, (to.y - from.y) / T + 0.5f * g * T, 0f) });
                if (e.Px == "elder_blob") { float t0 = Time.time; FxLights.Add(from.x, from.y, 2.2f, 0.9f, 0.55f, 0.95f, 0.2f, t0, t0 + T - 0.03f, 0.25f, false, sr.transform); FxLights.Add(to.x, to.y, 4f, 1.6f, 0.55f, 0.95f, 0.2f, t0 + T, t0 + T + 0.45f, 0f, true); }   // carried, then a flare where it lands
                // (the landing ring is a Hazard now: Hazards.cs / CombatFxView.Hazards.cs draws it, on the host and on a client)
                return;
            }
            var (dx, dy) = Dir(from, to); float ppu = PxPpu.TryGetValue(e.Px, out var pp1) ? pp1 : PxFull;
            if (PxStretch.TryGetValue(e.Px, out var lenPx)) ppu = lenPx / Mathf.Max(0.6f, Vector3.Distance(from, to));
            if (PxFx(e.Px, from, dx, dy, PxFull, ppu) && e.Px == "elder_stream") ElderStreamLights(from, dx, dy, Vector3.Distance(from, to), Strip("Sprites/Fx/px_" + e.Px, 0, PxFull, new Vector2(0.5f, 0.5f)).Length / PxFps);
        }
        // The acid jet lights the ground along it (FxLights -> Light2DRig): three flickering green points from his mouth out to the aim, at most the jet's ~6.5 tiles, for as long as the strip plays.
        static void ElderStreamLights(Vector3 from, float dx, float dy, float dist, float life)
        {
            float l = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), reach = Mathf.Min(6.5f, dist), t0 = Time.time;
            for (int k = 0; k < 3; k++) { float d = reach * (0.25f + 0.35f * k); FxLights.Add(from.x + dx / l * d, from.y + dy / l * d, 2.6f, 1.1f, 0.55f, 0.95f, 0.2f, t0, t0 + life, 0.4f); }
        }

        bool PxFx(string name, Vector3 at, float dx, float dy, float ppu, float wantPpu = 0f)   // wantPpu: draw at this size; Strip() caches a strip at its FIRST ppu, so the size is a transform scale off the real one
        {
            var frames = Strip("Sprites/Fx/px_" + name, 0, ppu, new Vector2(0.5f, 0.5f));
            if (frames == null) return false;
            float fps = PxFps * (PxSpeed.TryGetValue(name, out var spd) ? spd : 1f); bool shorten = PxShort.TryGetValue(name, out var cut);
            if (shorten && frames.Length > cut.keep) { string key = name + ppu; if (!_pxCut.TryGetValue(key, out var kept)) _pxCut[key] = kept = frames.Take(cut.keep).ToArray(); frames = kept; }
            if (shorten) fps = cut.fps;
            var sr = NewSprite("px_" + name, frames[0], Color.white, _root, name == "ripples" || name == "whirlpool" ? 3 : 9);   // Yan 2026-12-07: water effects lie on the ground, under people (order < 8 stays in the y-sorted world)
            sr.transform.position = new Vector3(at.x, at.y, 0f); if (wantPpu > 0f) { float sc = frames[0].pixelsPerUnit / wantPpu; sr.transform.localScale = new Vector3(sc, sc, 1f); }
            if (dx != 0f || dy != 0f) { sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg); sr.flipY = dx < 0f; }
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = frames.Length / fps, Frames = frames, Fade = shorten, FadeFrom = 0.5f, Alpha = 1f });
            return true;
        }

        /// <summary>One unit along the barrel as drawn. Not grip to muzzle: the muzzle sits above the grip, on a pistol that line is 30 degrees off.</summary>
        static Vector3 Along(HeldWeaponView held) => held.Gun.TransformDirection(new Vector3(1f, 0f, 0f));

        /// <summary>The muzzle: pixelfx flash and smoke by gun class; the old flash sprite if the strip isn't there.</summary>
        void Muzzle(FxEvent e, WeaponFeel feel, HeldWeaponView held, Vector3 muzzle, Vector3 to)
        {
            string cat = CombatRules.Category(e.Weapon?.Db);
            string px = cat == "shotgun" ? "muzzle_shotgun" : cat == "sidearm" ? "muzzle_pistol" : "muzzle_smg";
            // Yan, 2026-11-13: "it's coming basically from the hand". The ready-made strips are drawn round the frame's centre and the smoke and sparks trail BACK from it (the smg's reach a tile behind the
            // centre), so centred on a muzzle half a tile from the glove they cover the hand. Pushed forward along the aim so the burst starts at the barrel tip (tiles; my numbers, tune here).
            bool script = held != null && held.ScriptBeat.HasValue; if (script) to = muzzle + Along(held);   // an execution, muzzle on the body: the line to his middle runs down past the barrel's end, so the burst follows the barrel
            float ox = to.x - muzzle.x, oy = to.y - muzzle.y, ol = Mathf.Max(0.01f, Mathf.Sqrt(ox * ox + oy * oy)), fwd = cat == "shotgun" ? 0.15f : cat == "sidearm" ? 0.25f : script ? 0.28f : 0.5f;   // 0.28: the back of the smg strip's flame (9 px of 32) is on the barrel's end; an execution stops the frame there, so a gap shows
            var at = new Vector3(muzzle.x + ox / ol * fwd, muzzle.y + oy / ol * fwd, muzzle.z);
            if (!PxFx(px, at, ox, oy, PxHalf)) Flash(held, "fx_muzzle_" + feel.Flash, 0.06f, muzzle);
        }

        private void Puff(string strip, Vector3 at, float life, float rise = 0f, Color? tint = null, float scale = 1f)
        {
            var frames = Strip("Sprites/Fx/" + strip, 3, strip == "fx_muzzle_puff" ? WeaponArt.PixelsPerUnit : 16, new Vector2(0.5f, 0.5f));
            var sr = NewSprite(strip, frames?[0], tint ?? (strip.Contains("blood") ? new Color(0.7f, 0.13f, 0.16f) : strip.Contains("psi") ? new Color(0.75f, 0.42f, 1f) : new Color(1f, 0.8f, 0.3f)), _root, 9);
            sr.transform.position = new Vector3(at.x + Random.Range(-0.06f, 0.06f), at.y + Random.Range(-0.06f, 0.06f), 0f);
            sr.transform.localScale = Vector3.one * (frames == null ? 0.2f : scale);
            if (tint.HasValue) sr.color = tint.Value;      // NewSprite paints a loaded strip white: an asked-for tint was lost (the Verger's red phase-2 motes showed purple)
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = life, Frames = frames, Vel = new Vector3(0f, rise, 0f), Fade = rise > 0f, Alpha = (tint ?? Color.white).a });
        }

        // ---- Boss 1: the hype (glints, parries, staggers, the aura, the finisher, the smoke) ----

        const float ChainScale = 16f / WeaponArt.PixelsPerUnit;       // 2026-11-20 (Yan: "too big, reduce the size only, not the drawing ... like we do the weapons"): the size is the sprites' pixels-per-unit, as for the weapons (32: half-size pixels next to the 16 px characters), so the drawing is untouched and the pixels stay square; the hook and links are half their old size
        static readonly Color ChainSteel = new Color(0.62f, 0.68f, 0.74f), ChainDark = new Color(0.16f, 0.18f, 0.2f);
        static readonly Color GlintWhite = new Color(1f, 1f, 0.92f), GlintRed = new Color(1f, 0.18f, 0.14f), Steel = new Color(1f, 0.93f, 0.7f);

        /// <summary>Sparks or chips flying out of a point in every direction.</summary>
        void Burst(Vector3 at, Color col, int n, float speed, float life, int size = 1)
        {
            for (int k = 0; k < n; k++)
            {
                float a = Random.value * Mathf.PI * 2f, sp = speed * Random.Range(0.5f, 1.2f);
                Bit(at, col, size, size, new Vector3(Mathf.Cos(a) * sp, Mathf.Sin(a) * sp + 0.6f, 0f), 6f, life * Random.Range(0.7f, 1.2f), 10);
            }
        }

        const float HowlConeRad = 0.87f;      // half the howl cone (50 degrees) in radians
        /// <summary>A shake on this machine only, asked for by a view (the live Elder's steps and blows: every machine works them out for itself).</summary>
        public static void ShakeHere(float amp) { if (amp > _asked) _asked = amp; }
        static float _asked;
        void Shake(float amp) { if (amp >= _shakeAmp || Time.time - _shakeAt > ShakeTime) { _shakeAt = Time.time; _shakeAmp = amp; } }

        void BossFx(FxEvent e, Vector3 from, Vector3 to)
        {
            var head = from + new Vector3(0f, 0.75f, 0f);
            switch (e.Kind)
            {
                case "glint":      // the tell: white = parry it, red = get out of the way
                    Puff("fx_hit_spark", head, 0.32f, 0f, e.Psi ? GlintRed : GlintWhite, 2.2f);
                    Burst(head, e.Psi ? GlintRed : GlintWhite, 6, 1.2f, 0.25f);
                    Sfx.Play(e.Psi ? "glint_danger" : "glint", from, e.Psi ? 0.9f : 0.7f, 0.02f);
                    break;
                case "parry":      // blade on blade between the two of you
                    var mid = Vector3.Lerp(from, to, 0.45f) + new Vector3(0f, 0.45f, 0f);
                    if (!(e.Hit && PxFx("parry", mid, 0f, 0f, PxHalf)))                                 // RT fx 4: the perfect parry's gold star and sparks
                        Puff("fx_hit_spark", mid, e.Hit ? 0.3f : 0.15f, 0f, Steel, e.Hit ? 3f : 1.6f);
                    Burst(mid, Steel, e.Hit ? 22 : 8, e.Hit ? 3.2f : 1.8f, e.Hit ? 0.5f : 0.3f);
                    if (e.Hit) Burst(mid, Color.white, 10, 4.5f, 0.35f, 2);
                    Sfx.Play(e.Hit ? "parry_perfect" : "parry", mid, 1f, e.Hit ? 0f : 0.08f);
                    Shake(e.Hit ? 0.22f : 0.07f);
                    break;
                case "hookchain":  // 2026-11-20 (the Verger's Hook): an iron gaff hook on a chain of interlocking links (ArtSource/make_hook_fx.py: Fx/fx_hook_head.png, Fx/fx_hook_links.png), laid along the line from his hands to you, turned to the line with the hook's curl always below; a sag that goes slack when it misses and taut when it catches; everything slides back toward his hands over half a second
                {
                    var a = head - new Vector3(0f, 0.25f, 0f); var b = to + new Vector3(0f, 0.45f, 0f);
                    float len = Vector3.Distance(a, b); float sag = (e.Hit ? 0.06f : 0.24f) * Mathf.Min(1f, len / 2f);
                    var linkArt = Strip("Sprites/Fx/fx_hook_links", 2, WeaponArt.PixelsPerUnit, new Vector2(0.5f, 0.5f)); var hookArt = Strip("Sprites/Fx/fx_hook_head", 1, WeaponArt.PixelsPerUnit, new Vector2(0.5f, 0.5f));
                    float ang = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg, flip = b.x < a.x ? -1f : 1f;
                    float hookLen = 0.75f * ChainScale; var tip = b; var eye = b - new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad), 0f) * hookLen;   // the hook's eye, one hook-length back along the line from where it bites
                    int n = Mathf.Max(3, Mathf.RoundToInt(Vector3.Distance(a, eye) / (0.3125f * ChainScale)));                                                                                                            // one link every 5 px (they interlock: a face-on one is 6 px long, an edge-on one 4)
                    for (int k = 1; k <= n; k++)
                    {
                        float u = k / (float)n; var pos = Vector3.Lerp(a, eye, u) + new Vector3(0f, -sag * 4f * u * (1f - u), 0f);
                        float la = Mathf.Atan2((eye.y - a.y) - sag * 4f * (1f - 2f * u), eye.x - a.x) * Mathf.Rad2Deg;                    // each link follows the sagging line
                        if (linkArt != null) ChainPiece(linkArt[k % 2], pos, la, 1f, (a - pos) / 0.5f, 0.5f, k % 2 == 0 ? 12 : 13);
                        else { bool flat = k % 2 == 0; Bit(pos, flat ? ChainSteel : ChainDark, flat ? 3 : 2, flat ? 2 : 3, (a - pos) / 0.5f, 0f, 0.5f, 12); }
                    }
                    var hc = (eye + tip) * 0.5f;
                    if (hookArt != null) ChainPiece(hookArt[0], hc, ang, flip, (a - hc) / 0.5f, 0.5f, 14);                         // the hook, point first, the curl below the line
                    else { Bit(tip, ChainSteel, 5, 2, (a - tip) / 0.5f, 0f, 0.5f, 13); Bit(tip + new Vector3(0.125f, -0.125f, 0f), ChainSteel, 2, 3, (a - tip) / 0.5f, 0f, 0.5f, 13); }
                    if (e.Hit) { Burst(b, Steel, 14, 2.6f, 0.35f); Burst(b, Color.white, 6, 3.6f, 0.25f, 2); Shake(0.12f); Sfx.Play("hook_catch", to, 1f, 0.03f); Sfx.Play("chain_drag", Vector3.Lerp(a, b, 0.5f), 0.8f, 0.03f); }
                    else Sfx.Play("hook_throw", from, 0.9f, 0.04f);
                    break;
                }
                case "tubelash": // 2026-11-22 (the Orderly's Tube Lash; replaces the iron hook): three dark-red IV tubes whip out from his body bag along the line to you, each a wavy run of short pieces, the ends frayed and dripping; the line pulls back toward him as it fades
                {
                    var a = from + new Vector3(0.35f, 0.9f, 0f); var b = to + new Vector3(0f, 0.45f, 0f); var dv = b - a; float len = Mathf.Max(0.5f, Mathf.Sqrt(dv.x * dv.x + dv.y * dv.y)); var dn = dv / len; var nrm = new Vector3(-dn.y, dn.x, 0f);
                    var tube = new[] { new Color(0.32f, 0.04f, 0.06f), new Color(0.46f, 0.07f, 0.09f), new Color(0.2f, 0.03f, 0.05f) };
                    int n = Mathf.Max(6, Mathf.RoundToInt(len / 0.22f));
                    for (int t = 0; t < 3; t++)
                    {
                        float phase = t * 2.1f, amp = (e.Hit ? 0.06f : 0.18f) + t * 0.03f, reach = t == 1 ? 1f : (t == 0 ? 0.93f : 0.86f);        // the three do not end at the same place
                        for (int k = 0; k <= n; k++)
                        {
                            float u = k / (float)n * reach; float wob = Mathf.Sin(u * 11f + phase) * amp * Mathf.Sin(Mathf.PI * Mathf.Min(1f, u * 1.2f));
                            var pos = a + dn * (len * u) + nrm * wob + new Vector3(0f, (t - 1) * 0.07f, 0f);
                            Bit(pos, k % 5 == 4 ? tube[(t + 1) % 3] : tube[t], 3, 2, (a - pos) / 0.4f, 0f, 0.4f, 12 + (t == 1 ? 1 : 0));
                        }
                        var tip = a + dn * (len * reach) + nrm * 0.02f * t;                                        // the ragged end: three frayed bits, one wet
                        for (int r = 0; r < 3; r++) Bit(tip + new Vector3(Random.Range(-0.12f, 0.12f), Random.Range(-0.1f, 0.1f), 0f), r == 0 ? new Color(0.7f, 0.1f, 0.12f) : tube[t], 2, 1 + (r % 2), (a - tip) / 0.4f, 0f, 0.4f, 14);
                        if (e.Hit) Bit(tip, new Color(0.7f, 0.1f, 0.12f), 1, 3, new Vector3(0f, -1.5f, 0f), 6f, 0.5f, 14);
                    }
                    if (e.Hit) { Burst(b, new Color(0.55f, 0.05f, 0.08f), 14, 2.6f, 0.35f); Burst(b, Color.white, 4, 3.2f, 0.2f, 2); Shake(0.12f); Sfx.Play("hit_hard", to, 0.8f, 0.05f, 0.8f); Sfx.Play("chain_drag", Vector3.Lerp(a, b, 0.5f), 0.6f, 0.05f, 0.7f); }
                    else Sfx.Play("drip_squeeze", from, 0.9f, 0.05f, 0.6f);
                    break;
                }
                case "vergerhat": // 2026-11-23 (the Verger's phase-2 rite; Yan: "use the sprite"): his own hat (Fx/fx_verger_hat.png, cut from his coat art by ArtSource/make_verger_hat.py) leaves his head (Rounds 1: a short arc, spinning) and lies on the flagstones (Rounds 2) for the rest of the fight
                {
                    var hatArt = Strip("Sprites/Fx/fx_verger_hat", 1, WeaponArt.PixelsPerUnit, new Vector2(0.5f, 0.5f)); var land = new Vector3(e.EndX, -e.EndY, 0f);
                    if (e.Rounds <= 1) { var a = head + new Vector3(0f, 0.2f, 0f); var sr = NewSprite("VergerHat", hatArt?[0], new Color(0.12f, 0.12f, 0.14f), _root, 14); sr.transform.position = a; sr.transform.localScale = Vector3.one * (hatArt == null ? 0.6f : 1f);
                        _live.Add(new Particle { Sr = sr, Born = Time.time, Life = 0.7f, Vel = (land - a) / 0.7f + new Vector3(0f, 0.9f, 0f), Gravity = 2.6f }); }
                    else { var sr = NewSprite("VergerHatLying", hatArt?[0], new Color(0.12f, 0.12f, 0.14f), _root, 9); sr.transform.position = land; sr.transform.rotation = Quaternion.Euler(0f, 0f, 9f); sr.transform.localScale = Vector3.one * (hatArt == null ? 0.6f : 1f);
                        _live.Add(new Particle { Sr = sr, Born = Time.time, Life = 240f, Fade = true, FadeFrom = 0.95f }); Burst(land, new Color(0.5f, 0.48f, 0.44f), 5, 0.8f, 0.3f); }
                    break;
                }
                case "scytheember": // 2026-11-23: red embers rising off the scythe (Rounds = how many sets): the rite, the swings of phase 2, the flash
                {
                    int n = Mathf.Clamp(e.Rounds, 1, 4);
                    var mkr = e.Actor != null ? _markerOf(e.Actor) : null; var hv = mkr != null ? _heldOf(mkr) : null; bool onBlade = hv != null && hv.Visible && hv.GunSprite != null;   // 2026-11-23 (Yan: "the effects on the scythe"): the embers leave the blade itself, wherever the pose has it
                    for (int k = 0; k < n * 2; k++)
                    {
                        var at = from + new Vector3(Random.Range(-0.7f, 0.7f), Random.Range(0.1f, 0.9f), 0f);
                        if (onBlade) { var bb = hv.GunSprite.bounds; at = hv.Gun.TransformPoint(new Vector3(Random.Range(bb.min.x, bb.max.x), Random.Range(bb.min.y, bb.max.y), 0f)); at.z = 0f; } var col = Random.value < 0.35f ? new Color(1f, 0.75f, 0.35f) : new Color(1f, 0.18f + Random.value * 0.15f, 0.1f);
                        Bit(at, col, 1, 1, new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(0.5f, 1.3f), 0f), -0.4f, Random.Range(0.4f, 0.9f), 12);
                    }
                    if (e.Rounds >= 4) { Burst(onBlade ? hv.Gun.position : from + new Vector3(0f, 0.5f, 0f), new Color(1f, 0.25f, 0.15f), 26, 3.4f, 0.55f, 2); Shake(0.3f); }
                    break;
                }
                case "howlwave": // 2026-11-21 (Yan: the howl "doesn't feel like an attack"): the sound is drawn: bright arcs leave his muzzle across the cone toward the target (a wall of rings, fanned 100 degrees, fast, thinning out), dust blown off the floor, a hard shake
                {
                    var dirv = to - from; float dl = Mathf.Sqrt(dirv.x * dirv.x + dirv.y * dirv.y); var dn = dl > 0.01f ? dirv / dl : Vector3.right; float baseA = Mathf.Atan2(dn.y, dn.x);
                    var mouth = from + new Vector3(dn.x * 0.9f, 1.6f + dn.y * 0.3f, 0f);
                    for (int ring = 0; ring < 4; ring++)
                        for (int k = -9; k <= 9; k++)
                        {
                            float a = baseA + k * (HowlConeRad / 9f), sp = 11f - ring * 1.1f; var v = new Vector3(Mathf.Cos(a), Mathf.Sin(a) * 0.8f, 0f);
                            var col = ring == 0 ? new Color(1f, 0.95f, 0.85f) : ring == 1 ? new Color(0.95f, 0.7f, 0.55f) : new Color(0.75f, 0.35f, 0.3f);
                            Bit(mouth + v * (0.4f + ring * 0.55f), col, 3, 1 + (ring < 2 ? 1 : 0), v * sp, 0f, 0.5f - ring * 0.04f, 15);
                        }
                    Burst(from, new Color(0.7f, 0.65f, 0.6f), 26, 5f, 0.6f, 2);
                    Shake(0.35f); Sfx.Play("boss_sting", from, 0.7f, 0f);
                    break;
                }
                case "beastslash": // 2026-11-21 (the Verger's beast): three claw marks tear through the air in front of him toward the target (ArtSource/make_beast_slash_fx.py: Fx/fx_beast_slash.png, 4 frames), turned toward the target, with a shake and the claws' sound; a landed blow throws blood
                {
                    var frames = Strip("Sprites/Fx/fx_beast_slash", 4, WeaponArt.PixelsPerUnit, new Vector2(0.5f, 0.5f));
                    var dirv = to - from; float ang = Mathf.Atan2(dirv.y, dirv.x) * Mathf.Rad2Deg, flip = dirv.x < 0f ? -1f : 1f; float dl = Mathf.Sqrt(dirv.x * dirv.x + dirv.y * dirv.y); var dn = dl > 0.01f ? dirv / dl : Vector3.right;
                    var at = Vector3.Lerp(from + new Vector3(0f, 1.1f, 0f), to + new Vector3(0f, 0.55f, 0f), 0.7f);      // 2026-11-21 (Yan: his swipes "target below him, not in front"): the marks land where the claws meet the target (chest height of whoever is in front of him), not at his own knees
                    if (frames != null)
                    {
                        var sr = NewSprite("BeastSlash", frames[0], Color.white, _root, 14); sr.transform.position = at; sr.transform.rotation = Quaternion.Euler(0f, 0f, ang + (flip < 0f ? 180f : 0f)); sr.transform.localScale = new Vector3(1f, flip < 0f ? -1f : 1f, 1f) * 0.55f;
                        _live.Add(new Particle { Sr = sr, Born = Time.time, Life = 0.24f, Frames = frames });
                    }
                    Burst(at, new Color(0.9f, 0.8f, 0.7f), 8, 2.2f, 0.3f);
                    Sfx.Play(Random.value < 0.5f ? "claw_0" : "claw_1", from, 1f, 0.05f); MutantVoice.Voice(e.Actor as Mutant, MutantVoice.Say.Attack, Vision.Shows(e.Actor));
                    if (e.Hit) { for (int k = 0; k < 4; k++) Puff("fx_hit_blood", to + new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(0.2f, 0.8f), 0f), 0.4f, 0.3f, null, 1.6f); Burst(to + new Vector3(0f, 0.5f, 0f), new Color(0.6f, 0.06f, 0.08f), 14, 3f, 0.5f, 2); Shake(0.18f); Sfx.Play("hit_hard", to, 0.8f); }
                    else Shake(0.06f);
                    break;
                }
                case "glassburst": // 2026-11-20 (the cathedral job): a stained-glass window bursts inward as the Husks climb in: coloured shards (ruby, amber, blue, green and plain glass) thrown into the nave, falling, and the crash
                {
                    var cols = new[] { new Color(0.72f, 0.1f, 0.16f), new Color(0.92f, 0.62f, 0.16f), new Color(0.2f, 0.36f, 0.78f), new Color(0.2f, 0.56f, 0.36f), new Color(0.86f, 0.92f, 1f) };
                    for (int k = 0; k < 22; k++)
                    {
                        float a2 = Random.Range(-0.35f, 0.35f) + (Random.value < 0.5f ? 1.57f : -1.57f), sp = Random.Range(0.8f, 3.2f);
                        Bit(from + new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(-0.1f, 0.5f), 0f), cols[Random.Range(0, cols.Length)], Random.Range(1, 3), Random.Range(1, 4), new Vector3(Mathf.Cos(a2) * sp * 0.5f, Mathf.Abs(Mathf.Sin(a2)) * sp + 0.8f, 0f), 7f, Random.Range(0.6f, 1.1f), 10);
                    }
                    Burst(from, new Color(0.86f, 0.92f, 1f), 10, 2.4f, 0.4f);
                    Sfx.Play("door_break", from, 0.7f, 0.1f); Shake(0.06f);
                    break;
                }
                case "stagger":    // reeling: a ring of sparks, a dull clank
                    Burst(head, Steel, 12, 2.2f, 0.4f);
                    Sfx.Play("hit_hard", from, 0.9f);
                    Shake(0.1f);
                    break;
                case "aura":       // phase 2: the aura bursts out of him
                    for (int k = 0; k < 10; k++) Puff("fx_hit_psi", from + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0f, 0.9f), 0f), 0.6f, 1.4f, GlintRed, 1.6f);
                    Burst(from + new Vector3(0f, 0.4f, 0f), GlintRed, 26, 4f, 0.6f, 2);
                    Shake(0.3f);
                    break;
                case "finisher":   // the deathblow
                    for (int k = 0; k < 5; k++) Puff("fx_hit_blood", to + new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.1f, 0.7f), 0f), 0.45f, 0.4f, null, 1.8f);
                    Burst(to + new Vector3(0f, 0.5f, 0f), new Color(0.6f, 0.06f, 0.08f), 30, 3.5f, 0.7f, 2);
                    Sfx.Play("finisher", to, 1f, 0f);
                    Shake(0.35f);
                    var (fx, fy) = Dir(from, to);
                    if (e.Target != null) Wound(e, to, fx, fy, false);
                    break;
                case "smoke":      // the smoke grenade: he's gone
                    if (PxFx("smoke_bomb", from + new Vector3(0f, 0.2f, 0f), 0f, 0f, PxHalf)) { Sfx.Play("smoke", from, 0.9f); break; }   // RT fx 4
                    for (int k = 0; k < 14; k++)
                        Puff("fx_muzzle_puff", from + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(-0.2f, 0.8f), 0f), Random.Range(1.4f, 2.4f), Random.Range(0.2f, 0.6f), new Color(0.72f, 0.74f, 0.72f, 0.9f), Random.Range(3f, 5f));
                    Sfx.Play("smoke", from, 0.9f);
                    break;
                case "deflect":    // a round swatted away
                    Puff("fx_hit_spark", to + new Vector3(0f, 0.5f, 0f), 0.12f, 0f, Steel, 1.3f);
                    Burst(to + new Vector3(0f, 0.5f, 0f), Steel, 5, 2.5f, 0.2f);
                    Sfx.Play("hit_tin", to, 0.7f, 0.15f);
                    break;
                case "dodge":
                    Puff("fx_muzzle_puff", from, 0.4f, 0.3f, new Color(0.6f, 0.55f, 0.45f, 0.7f), 2f);
                    break;
            }
        }

        float _auraAt;
        /// <summary>Phase 2: embers keep rising off him.</summary>
        void TickAura()
        {
            if (Time.time - _auraAt < 0.09f) return;
            _auraAt = Time.time;
            foreach (var f in Boss.Fights)
            {
                if (f.Phase < 2 || f.Broken || f.Finished || f.Gone) continue;
                var m = _markerOf(f.Unit);
                if (m == null) continue;
                Puff("fx_hit_psi", m.transform.position + new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(-0.1f, 0.6f), 0f), 0.55f, 1.1f, new Color(1f, 0.2f, 0.12f, 0.75f), 1.1f);
            }
        }

        private void Tracer(Vector3 a, Vector3 b, WeaponFeel feel)
        {
            float x = b.x - a.x, y = b.y - a.y, len = Mathf.Sqrt(x * x + y * y);
            if (len < 0.05f) return;
            var col = feel.Rail ? RailColor : TracerColor;
            col.a = feel.Tracer;
            var sr = NewSprite("Tracer", White(), col, _root, 8);
            sr.transform.position = new Vector3((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, 0f);
            sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(y, x) * Mathf.Rad2Deg);
            sr.transform.localScale = new Vector3(len, (feel.Rail ? 2f : 1f) / WeaponArt.PixelsPerUnit, 1f);
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = feel.Rail ? 0.3f : 0.06f, Fade = true, Alpha = col.a });
        }

        /// <summary>A small solid chunk (casing, shell, dropped magazine) in weapon pixels that flies and falls.</summary>
        /// <summary>2026-11-20: a sprite piece of the hook's chain, turned to `deg` (flipY -1 keeps a curl below the line when it points left), sliding at `vel` and fading over `life`.</summary>
        private void ChainPiece(Sprite spr, Vector3 at, float deg, float flipY, Vector3 vel, float life, int order)
        {
            var sr = NewSprite("Chain", spr, Color.white, _root, order);
            sr.transform.position = at; sr.transform.rotation = Quaternion.Euler(0f, 0f, deg); sr.transform.localScale = new Vector3(1f, flipY, 1f);
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = life, Vel = vel, Gravity = 0f, Fade = true });
        }

        private void Bit(Vector3 at, Color col, int w, int h, Vector3 vel, float gravity, float life, int order)
        {
            var sr = NewSprite("Bit", White(), col, _root, order);
            sr.transform.position = at;
            sr.transform.localScale = new Vector3(w / (float)WeaponArt.PixelsPerUnit, h / (float)WeaponArt.PixelsPerUnit, 1f);
            _live.Add(new Particle { Sr = sr, Born = Time.time, Life = life, Vel = vel, Gravity = gravity, Fade = true });
        }

        // ---- 2026-12-02: physical blood (Blood.cs) ----
        readonly List<SpriteRenderer> _bdrops = new List<SpriteRenderer>();
        readonly Dictionary<Blood.Stain, (SpriteRenderer sr, SpriteRenderer run)> _stains = new Dictionary<Blood.Stain, (SpriteRenderer, SpriteRenderer)>();
        readonly HashSet<Blood.Stain> _dried = new HashSet<Blood.Stain>();
        readonly List<Blood.Stain> _running = new List<Blood.Stain>();
        readonly Dictionary<Blood.BodyStain, SpriteRenderer> _bodyStains = new Dictionary<Blood.BodyStain, SpriteRenderer>();
        static readonly Color BloodCol = new Color(0.3f, 0.03f, 0.045f, 1f);       // 2026-12-02 (Yan: "blood is a bit darker")

        /// <summary>Steps the droplets and draws them: each a short streak along its flight (height drawn as a lift), and a splat for every stain that has just landed: on the floor flat, on a wall or cover face
        /// where it hit, with a run that slides down it for a second and a half.</summary>
        void DrawBlood()
        {
            Blood.Tick(Mathf.Min(Time.deltaTime, 0.05f));
            int n = 0;
            foreach (var d in Blood.Drops)
            {
                var sr = Pooled(_bdrops, n++, "BloodDrop", 8); if (sr == null) continue;
                sr.sprite = White(); sr.color = BloodCol;
                float vx = d.Vx, vy = -d.Vy + d.Vz, len = Mathf.Clamp(Mathf.Sqrt(vx * vx + vy * vy) * 0.022f, 0.035f, 0.17f), wd = Mathf.Max(0.045f, d.Size);      // a fine short streak along the flight
                sr.transform.position = W(d.X, d.Y, d.Z); sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vy, vx) * Mathf.Rad2Deg); sr.transform.localScale = new Vector3(len, wd, 1f);
            }
            HideFrom(_bdrops, n);
            var frames = Strip("Sprites/Fx/fx_blood_splat", 4, 16, new Vector2(0f, 0.5f));
            foreach (var st in Blood.Stains)
            {
                if (!st.Fresh) continue;
                st.Fresh = false;
                var sr = NewSprite("BloodStain", frames?[Random.Range(0, 4)], new Color(0.34f, 0.04f, 0.06f, st.Wall ? 0.95f : 0.88f), _root, st.Wall ? 6 : 1);
                float sc = Mathf.Clamp(st.Size * 2.2f, 0.12f, 0.6f); SpriteRenderer run = null;                                // (the splat strip is a tile across at scale 1: a stain is a fraction of one)
                if (st.Wall)
                {
                    // on the wall: a south face is seen head on (a wide splat at the height it hit); an east or west face is seen edge on (a narrow sliver); both pressed INTO the wall by half their width so they sit on the
                    // surface, with a few satellite drops round the main splat and a run below. Sorted with the wall's own row (WorldArt.SortBase + the foot row), just above it, under anyone standing in front.
                    bool side = st.Nx != 0; float wdt = side ? sc * 0.4f : sc, push = wdt * 0.35f;
                    float px = st.X - st.Nx * push, py = st.Y;
                    int sort = TacticalGridView.SortAt(-(st.TileY + 1f)) + 3;
                    sr.transform.position = W(px, py, st.Z); sr.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f)); sr.transform.localScale = new Vector3(wdt, sc * (side ? 1f : 0.85f), 1f); sr.sortingOrder = sort;
                    for (int k = 0; k < 4; k++)
                    {
                        var dot = NewSprite("BloodDot", White(), BloodCol, sr.transform, 6); dot.sortingOrder = sort;
                        float along = Random.Range(-0.8f, 0.8f) * sc, up = Random.Range(-0.5f, 0.7f) * sc, ds = st.Size * Random.Range(0.12f, 0.3f);
                        dot.transform.position = W(px + (side ? 0f : along), py + (side ? along * 0.4f : 0f), st.Z + up); dot.transform.localScale = new Vector3(ds * (side ? 0.5f : 1f), ds, 1f); dot.transform.SetParent(sr.transform, true);
                    }
                    if (st.Run) { run = NewSprite("BloodRun", White(), BloodCol, _root, 6); run.sortingOrder = sort; run.transform.position = W(px, py, st.Z); run.transform.localScale = new Vector3(0.04f, 0.01f, 1f); }
                }
                else { sr.transform.position = W(st.X, st.Y, 0f); sr.transform.localRotation = Quaternion.Euler(0f, 0f, Random.value * 360f); sr.transform.localScale = new Vector3(sc, sc, 1f); }
                _stains[st] = (sr, run); if (run != null) _running.Add(st); Decal(sr);
            }
            // 2026-12-02: blood that landed on a body rides on that body (Blood.OnBody): small splats on his sprite at the height and side it hit, sorted just over him
            foreach (var kv in Blood.OnBody)
            {
                var u = kv.Key; bool here = u != null && (u is Player up ? Player.All.Contains(up) : u is Mutant um && EncounterState.Enemies.Contains(um)); var (ux, uy) = here ? Ballistics.Pos(u) : (0f, 0f);
                foreach (var bs in kv.Value)
                {
                    if (!_bodyStains.TryGetValue(bs, out var sr) || sr == null)
                    {
                        if (!here) continue;
                        sr = NewSprite("BloodOnBody", frames?[Random.Range(0, 4)], new Color(0.3f, 0.03f, 0.05f, 0.92f), _root, 6); _bodyStains[bs] = sr; sr.transform.localRotation = Quaternion.Euler(0f, 0f, Random.value * 360f);
                    }
                    if (!here) { if (sr != null) sr.gameObject.SetActive(false); continue; }
                    sr.gameObject.SetActive(true); float sc = Mathf.Clamp(bs.Size * 1.6f, 0.08f, 0.3f); sr.transform.localScale = new Vector3(sc, sc, 1f);
                    var at = W(ux + bs.Lat, uy, bs.Z); if (BodySpot != null) { var spot = BodySpot(u, bs, at); if (spot == null) { sr.gameObject.SetActive(false); continue; } at = spot.Value; }
                    sr.transform.position = at; sr.sortingOrder = TacticalGridView.SortAt(-uy) + 2;
                }
            }
            if (_bodyStains.Count > 600) foreach (var k in _bodyStains.Keys.Where(k => !Blood.OnBody.Values.Any(v => v.Contains(k))).ToList()) { if (_bodyStains[k] != null) Object.Destroy(_bodyStains[k].gameObject); _bodyStains.Remove(k); }
            for (int ri = _running.Count - 1; ri >= 0; ri--)                                                       // only the runs still sliding (no per-frame copy of every stain)
            {
                var st = _running[ri]; if (!_stains.TryGetValue(st, out var pair)) { _running.RemoveAt(ri); continue; } var (sr, run) = pair;
                if (sr == null) { if (run != null) Object.Destroy(run.gameObject); _stains.Remove(st); _dried.Remove(st); _running.RemoveAt(ri); continue; }       // the oldest decal went (Decal)
                if (run == null || _dried.Contains(st)) { _running.RemoveAt(ri); continue; }
                float age = Time.time - st.Born, grow = Mathf.Clamp01(age / 1.5f), length = grow * Mathf.Min(0.3f, st.Z + 0.1f) * st.RunScale;
                run.transform.localScale = new Vector3(0.035f + st.Size * 0.1f, Mathf.Max(0.01f, length), 1f); run.transform.position = W(st.X - st.Nx * 0.03f, st.Y, st.Z - length * 0.5f);
                if (grow >= 1f) { _dried.Add(st); _running.RemoveAt(ri); }                                         // the run has dried: it stays as it is, no longer updated
            }
        }

        // ---- gore (Batch 24) ----

        /// <summary>Blood sprayed on the ground behind a hit, pointing the way the shot travelled.</summary>
        public void Splat(Vector3 at, float dx, float dy)
        {
            var frames = Strip("Sprites/Fx/fx_blood_splat", 4, 16, new Vector2(0f, 0.5f));
            var sr = NewSprite("Splat", frames?[Random.Range(0, 4)], new Color(0.55f, 0.08f, 0.1f, 0.9f), _root, 1);
            float d = Random.Range(0.15f, 0.4f);
            sr.transform.position = new Vector3(at.x + dx * d, at.y + dy * d, 0f);
            sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
            if (frames == null) sr.transform.localScale = new Vector3(0.4f, 0.12f, 1f);
            Decal(sr);
        }

        /// <summary>A pool spreading under a body over a second, then left on the ground.</summary>
        public void Pool(Vector3 at, float delay)
        {
            At(Time.time + delay, () =>
            {
                var f = Strip("Sprites/Fx/fx_blood_pool", 5, 16, new Vector2(0.5f, 0.5f));
                var sr = NewSprite("BloodPool", f?[0], new Color(0.43f, 0.07f, 0.09f, 0.9f), _root, 1);
                sr.transform.position = new Vector3(at.x, at.y - 0.1f, 0f);
                if (f == null) sr.transform.localScale = new Vector3(0.6f, 0.35f, 1f);
                _live.Add(new Particle { Sr = sr, Born = Time.time, Life = 1.2f, Frames = f, Stick = true });
            });
        }

        /// <summary>Chunks thrown along the blow, each leaving a smear where it lands.</summary>
        public void Gibs(Vector3 at, float dx, float dy, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float sp = Random.Range(2f, 4.5f), sx = Random.Range(-0.8f, 0.8f);
                var vel = new Vector3((dx - dy * sx) * sp, (dy + dx * sx) * sp, 0f);
                var col = i % 3 == 0 ? new Color(0.43f, 0.07f, 0.09f) : i % 3 == 1 ? new Color(0.7f, 0.13f, 0.16f) : new Color(0.55f, 0.42f, 0.38f);
                var sr = NewSprite("Gib", White(), col, _root, 2);
                sr.transform.position = at;
                sr.transform.localScale = Vector3.one * ((Random.value < 0.5f ? 1f : 2f) / 16f);
                _live.Add(new Particle { Sr = sr, Born = Time.time, Life = 0.6f, Vel = vel, Friction = 4f, Stick = true });
                At(Time.time + 0.25f, () => Splat(new Vector3(at.x + vel.x * 0.2f, at.y + vel.y * 0.2f, 0f), dx, dy));
            }
        }

        private void Decal(SpriteRenderer sr)
        {
            _decals.Enqueue(sr);
            while (_decals.Count > MaxDecals) { var old = _decals.Dequeue(); if (old != null) Object.Destroy(old.gameObject); }   // ponytail: oldest blood goes first
        }

        private static SpriteRenderer NewSprite(string name, Sprite sprite, Color fallback, Transform parent, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite != null ? sprite : White();
            sr.color = sprite != null && sprite != _white ? Color.white : fallback;
            sr.sortingOrder = order >= 8 ? WorldArt.SortTop + order : order;   // tracers, flashes, impacts over the y-sorted world
            return sr;
        }

        /// <summary>A horizontal strip of `count` frames from Resources (cached), or null if the art is missing.</summary>
        public static Sprite[] Strip(string path, int count, float ppu, Vector2 pivot)
        {
            if (Strips.TryGetValue(path, out var hit)) return hit;
            var tex = Resources.Load<Texture2D>(path);
            Sprite[] frames = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                if (count <= 0) count = Mathf.Max(1, tex.width / tex.height);   // RT fx 3: square frames, as many as fit
                int w = tex.width / count;
                frames = new Sprite[count];
                for (int i = 0; i < count; i++) frames[i] = Sprite.Create(tex, new Rect(i * w, 0, w, tex.height), pivot, ppu, 0, SpriteMeshType.FullRect);
            }
            return Strips[path] = frames;
        }

        private static Sprite White()
        {
            if (_white != null) return _white;
            var tex = new Texture2D(1, 1) { filterMode = FilterMode.Point };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return _white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect);
        }
    }
}
