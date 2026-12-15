// 2026-11-21: the creature bosses' drawing (Yan: "use [the Pixel Lab credits] to create the new bosses after you finish the concepts"; BOSS_CONCEPTS_V3.md).
// A boss whose Def has an Art key is drawn from Pixel Lab clips instead of a body + held weapon: the clip a move plays (timed so its hit frame lands on the strike, like the
// Verger's parked beast), else the walk loop while it moves, else the idle loop; "hurt" when a hit lands and nothing else plays; at the break the "death" clip, held on its
// last frame. Strips: Sprites/Mutants/anim/boss_<key>_<clip>.bytes, written with the table below by ArtSource/export_boss_clips.py (32 px a tile, feet 6 px above each cell's bottom).
// Pure drawing: the fight itself is Boss.cs. Co-op: host-side like every boss (the snapshot does not carry boss clips yet).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class BossArt
    {
        public class Art { public string Key, Facing = "left"; public int W, H; public float Scale = 1f; public Dictionary<string, VergerBoss.Clip> Clips; }

        public static readonly Dictionary<string, Art> Table = new Dictionary<string, Art>
        {
            // clips begin
            ["choir"] = new Art { Key = "choir", W = 256, H = 152, Facing = "left", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["death"] = new VergerBoss.Clip { Name = "boss_choir_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["grasp"] = new VergerBoss.Clip { Name = "boss_choir_grasp", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_choir_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_choir_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["note"] = new VergerBoss.Clip { Name = "boss_choir_note", Frames = 13, Ms = new float[] { 110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173 }, Hit = 4 },
                ["scream"] = new VergerBoss.Clip { Name = "boss_choir_scream", Frames = 13, Ms = new float[] { 110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173 }, Hit = 4 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_choir_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["ferryman"] = new Art { Key = "ferryman", W = 256, H = 176, Facing = "left", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["bite"] = new VergerBoss.Clip { Name = "boss_ferryman_bite", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["claw"] = new VergerBoss.Clip { Name = "boss_ferryman_claw", Frames = 13, Ms = new float[] { 110, 125, 140, 155, 170, 185, 200, 80, 130, 140, 150, 160, 170 }, Hit = 7 },
                ["death"] = new VergerBoss.Clip { Name = "boss_ferryman_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_ferryman_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_ferryman_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["lure"] = new VergerBoss.Clip { Name = "boss_ferryman_lure", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_ferryman_walk", Frames = 12, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["grinder"] = new Art { Key = "grinder", W = 224, H = 136, Facing = "left", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["bite"] = new VergerBoss.Clip { Name = "boss_grinder_bite", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["death"] = new VergerBoss.Clip { Name = "boss_grinder_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_grinder_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_grinder_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["slam"] = new VergerBoss.Clip { Name = "boss_grinder_slam", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["spit"] = new VergerBoss.Clip { Name = "boss_grinder_spit", Frames = 13, Ms = new float[] { 110, 132, 155, 177, 200, 80, 127, 135, 142, 150, 157, 165, 172 }, Hit = 5 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_grinder_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["mother_hollow"] = new Art { Key = "mother_hollow", W = 232, H = 112, Facing = "left", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["bite"] = new VergerBoss.Clip { Name = "boss_mother_hollow_bite", Frames = 13, Ms = new float[] { 110, 132, 155, 177, 200, 80, 127, 135, 142, 150, 157, 165, 172 }, Hit = 5 },
                ["death"] = new VergerBoss.Clip { Name = "boss_mother_hollow_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["howl"] = new VergerBoss.Clip { Name = "boss_mother_hollow_howl", Frames = 13, Ms = new float[] { 110, 155, 200, 80, 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = 3 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_mother_hollow_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_mother_hollow_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["pounce"] = new VergerBoss.Clip { Name = "boss_mother_hollow_pounce", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["spit"] = new VergerBoss.Clip { Name = "boss_mother_hollow_spit", Frames = 9, Ms = new float[] { 110, 132, 155, 177, 200, 80, 135, 150, 165 }, Hit = 5 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_mother_hollow_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["orderly"] = new Art { Key = "orderly", W = 276, H = 178, Facing = "left", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["chop"] = new VergerBoss.Clip { Name = "boss_orderly_chop", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["chop_b"] = new VergerBoss.Clip { Name = "boss_orderly_chop_b", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["death"] = new VergerBoss.Clip { Name = "boss_orderly_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["death_b"] = new VergerBoss.Clip { Name = "boss_orderly_death_b", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["drip"] = new VergerBoss.Clip { Name = "boss_orderly_drip", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["drip_b"] = new VergerBoss.Clip { Name = "boss_orderly_drip_b", Frames = 13, Ms = new float[] { 110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171 }, Hit = 6 },
                ["grab"] = new VergerBoss.Clip { Name = "boss_orderly_grab", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["grab_b"] = new VergerBoss.Clip { Name = "boss_orderly_grab_b", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_orderly_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["hurt_b"] = new VergerBoss.Clip { Name = "boss_orderly_hurt_b", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_orderly_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["idle_b"] = new VergerBoss.Clip { Name = "boss_orderly_idle_b", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["lamp_tear"] = new VergerBoss.Clip { Name = "boss_orderly_lamp_tear", Frames = 8, Ms = new float[] { 110, 140, 170, 200, 80, 135, 150, 165 }, Hit = 4 },
                ["lamp_tear_b"] = new VergerBoss.Clip { Name = "boss_orderly_lamp_tear_b", Frames = 8, Ms = new float[] { 110, 140, 170, 200, 80, 135, 150, 165 }, Hit = 4 },
                ["saw"] = new VergerBoss.Clip { Name = "boss_orderly_saw", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["saw_b"] = new VergerBoss.Clip { Name = "boss_orderly_saw_b", Frames = 13, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, Hit = 8 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_orderly_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
                ["run"] = new VergerBoss.Clip { Name = "boss_orderly_walk", Frames = 8, Ms = new float[] { 62, 62, 62, 62, 62, 62, 62, 62 }, Hit = -1, Loop = true },
                ["walk_b"] = new VergerBoss.Clip { Name = "boss_orderly_walk_b", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["pallid_elder"] = new Art { Key = "pallid_elder", W = 160, H = 145, Facing = "right", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["beam"] = new VergerBoss.Clip { Name = "boss_pallid_elder_beam", Frames = 10, Ms = new float[] { 110, 90, 80, 300, 300, 300, 300, 120, 120, 150 }, Hit = 3 },
                ["death"] = new VergerBoss.Clip { Name = "boss_pallid_elder_death", Frames = 5, Ms = new float[] { 120, 700, 100, 100, 900 }, Hit = -1 },
                ["howl"] = new VergerBoss.Clip { Name = "boss_pallid_elder_howl", Frames = 10, Ms = new float[] { 110, 100, 110, 140, 200, 200, 200, 140, 100, 120 }, Hit = 4 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_pallid_elder_hurt", Frames = 3, Ms = new float[] { 60, 110, 140 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_pallid_elder_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["walk"] = new VergerBoss.Clip { Name = "boss_pallid_elder_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },
            ["specimen_eye"] = new Art { Key = "specimen_eye", W = 60, H = 68, Facing = "front", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["charge"] = new VergerBoss.Clip { Name = "boss_specimen_eye_charge", Frames = 9, Ms = new float[] { 110, 122, 135, 148, 161, 174, 187, 200, 80 }, Hit = 8 },
                ["death"] = new VergerBoss.Clip { Name = "boss_specimen_eye_death", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_specimen_eye_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
            } },
            ["specimen_v2"] = new Art { Key = "specimen_v2", W = 152, H = 152, Facing = "front", Clips = new Dictionary<string, VergerBoss.Clip> {
                ["death"] = new VergerBoss.Clip { Name = "boss_specimen_v2_death", Frames = 13, Ms = new float[] { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 }, Hit = -1 },
                ["hurt"] = new VergerBoss.Clip { Name = "boss_specimen_v2_hurt", Frames = 9, Ms = new float[] { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, Hit = -1 },
                ["idle"] = new VergerBoss.Clip { Name = "boss_specimen_v2_idle", Frames = 8, Ms = new float[] { 150, 150, 150, 150, 150, 150, 150, 150 }, Hit = -1, Loop = true },
                ["laser"] = new VergerBoss.Clip { Name = "boss_specimen_v2_laser", Frames = 13, Ms = new float[] { 110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173 }, Hit = 4 },
                ["mind"] = new VergerBoss.Clip { Name = "boss_specimen_v2_mind", Frames = 9, Ms = new float[] { 110, 140, 170, 200, 80, 132, 144, 156, 168 }, Hit = 4 },
                ["orbs"] = new VergerBoss.Clip { Name = "boss_specimen_v2_orbs", Frames = 13, Ms = new float[] { 110, 125, 140, 155, 170, 185, 200, 80, 130, 140, 150, 160, 170 }, Hit = 7 },
                ["walk"] = new VergerBoss.Clip { Name = "boss_specimen_v2_walk", Frames = 8, Ms = new float[] { 110, 110, 110, 110, 110, 110, 110, 110 }, Hit = -1, Loop = true },
            } },            // clips end
        };

        /// <summary>How big each boss is drawn (x its strip's 32 px a tile), set apart from the generated table above.</summary>
        static readonly Dictionary<string, float> Scales = new Dictionary<string, float> { ["mother_hollow"] = 0.75f, ["singer"] = 1f, ["ferryman"] = 0.75f, ["specimen"] = 0.7f, ["excavator"] = 1f, ["grinder"] = 1.7f, ["choir"] = 0.75f, ["orderly"] = 0.85f, ["specimen_v2"] = 0.75f, ["singer_wall"] = 2f, ["specimen_eye"] = 1f, ["pallid_elder"] = 0.8f };
        /// <summary>2026-12-03 (Yan: "make sure the movement matches the walk"): a walk clip drawn by DISTANCE, not by time. `Strides[art]` = tiles of ground one cycle of the strip covers at scale 1 (the Pallid Elder's skeleton poses were written for 48 px = 1.5 tiles a cycle): the frame is
        /// where the boss has got to in the cycle, so a paw that is down stays on the ground at any speed (slow, fast, stopped and started again), and the strip needs no speed of its own.</summary>
        static readonly Dictionary<string, float> Strides = new Dictionary<string, float> { ["pallid_elder"] = 1.5f };
        public static int WalkIndex(float groundTiles, float strideTiles, int frames) { float u = groundTiles / Mathf.Max(0.01f, strideTiles); u -= Mathf.Floor(u); return Mathf.Clamp((int)(u * frames), 0, frames - 1); }
        static readonly Dictionary<HumanEnemy, float> _walked = new Dictionary<HumanEnemy, float>();
        public static Art Of(string key) => key != null && Table.TryGetValue(key, out var a) ? a : null;
        public static float ScaleOf(string key) => key != null && Scales.TryGetValue(key, out var s) ? s : 1f;

        static Art ArtOf(ICombatant u) => Boss.Of(u) is Boss.Fight f ? Of(f.Def.Art) : null;
        /// <summary>A boss's invisible target (the deck eel's hit box, the Choir's lamps, the Grinder's crew): the view draws its own picture, never this unit's stand-in mutant sprite.</summary>
        public static bool Hitbox(ICombatant u) => u is Mutant && !(u is HumanEnemy) && (u.Name == EelArena.Name || u.Name == "Choir Lamp" || u.Name == GrinderBody.ProxyName)
            || (u is HumanEnemy && GrinderBody.Active && Boss.Of(u) is Boss.Fight gf && gf.Def == ExcavatorBoss.Def);   // 2026-12-10: the Grinder is drawn as its body (CombatFxView.GrinderBody.cs), not its old clips   // by name, so a co-op client's mirror of it is hidden too
        /// <summary>Is this unit drawn from boss clips (a creature boss, or the Verger's parked beast)?</summary>
        public static bool Drawn(ICombatant u) => VergerBoss.IsBeast(u) || (u is HumanEnemy && ArtOf(u) != null && Frames(ArtOf(u), "idle") != null);
        public static float Scale(ICombatant u) => VergerBoss.IsBeast(u) ? VergerBoss.BeastScale : Boss.Of(u) is Boss.Fight f && f.Def.Art != null ? ScaleOf(f.Def.Art) : 1f;
        /// <summary>Mirror it? The strips face where the stand faced; side-on bosses turn toward the nearest player, the ones facing the camera never flip.</summary>
        public static bool Flip(ICombatant u)
        {
            if (VergerBoss.IsBeast(u)) return VergerBoss.FacesLeft(u);
            var a = ArtOf(u); if (a == null || a.Facing == "front") return false;
            if (Boss.Of(u) is Boss.Fight bf)
            {   // 2026-12-11 (Yan's playtest: the Pallid Elder "fires the beam and turns around leaving the fire effect behind"): from the moment a beam's aim locks until it has played out,
                // he faces down the beam, not toward the nearest player (who may run round behind him meanwhile)
                float now = Time.time;
                for (int i = 0; i < Hazards.All.Count; i++) { var z = Hazards.All[i]; if (z.Owner != bf || z.Kind != "beam" || now < z.TautAt - Hazards.AimLock || now > z.SlackAt + 0.45f) continue; bool bl = z.Bx < z.Ax; return a.Facing == "left" ? !bl : bl; }
            }
            Player p = null; int bd = int.MaxValue; foreach (var q in Player.All) { if (!q.IsAlive()) continue; int d = CombatantUtil.Distance(u, q); if (d < bd) { bd = d; p = q; } } if (p == null) return false;
            bool targetLeft = p.X < u.X; return a.Facing == "left" ? !targetLeft : targetLeft;
        }
        public static Vector3 Lunge(ICombatant u) => VergerBoss.LungeOffset(u);
        /// <summary>2026-11-21: the hit profile key of a creature boss (GameData.HitProfiles "boss:&lt;art&gt;", made by ArtSource/make_hit_profiles.py from its idle clip at its drawn size), null for anyone else.</summary>
        /// <summary>Tiles from a creature boss's tile middle down to its drawn feet (the pivot is the lowest ink row; the grown Specimen's eye floats EyeLift above its tile).</summary>
        public static float FeetOf(string hitKey) => hitKey == "boss:specimen_eye" ? -SpecimenGrown.EyeLift : 0f;
        public static string HitKey(HumanEnemy h) => Boss.Of(h) is Boss.Fight f && f.Def.Art != null && GameData.HitProfiles.All.ContainsKey("boss:" + f.Def.Art) ? "boss:" + f.Def.Art : null;

        public static Sprite[] Frames(Art a, string clip) => a != null && a.Clips != null && a.Clips.TryGetValue(clip, out var c) ? UnitSprites.HDFx(c.Name, c.Frames, new Vector2(0.5f, a.Key == "specimen_eye" ? -(SpecimenGrown.EyeLift * 32f - 6f) / a.H : 6f / a.H)) : null;   // (the grown Specimen's eye floats EyeLift tiles over its tile)

        /// <summary>Starts a move's clip so its hit frame lands at `hitAt` (Boss.Begin). False when this boss has no such clip (the Verger's beast then gets its own).</summary>
        public static bool Start(Boss.Fight f, string clip, float hitAt, float scale)
        {
            var a = Of(f.Def.Art); if (a == null || clip == null || !a.Clips.TryGetValue(clip, out var c)) return false;
            // 2026-12-07 (boss audit part 2): 17 of 33 moves had a clip whose lead-up to the hit was LONGER than the move's wind-up (Ferryman bite 1.24 s in a 0.80 s wind-up, Orderly catch 1.24 in 0.70...),
            // so the clip had to start in the past and joined mid-swing, skipping its first frames (a pop at the telegraph). Now the whole clip is played faster, just enough for its lead-up to fit the wind-up
            // (never below x0.55), so it always starts at its first frame.
            float wind = hitAt - Time.time, pre = c.PreHitSeconds;
            if (wind > 0.05f && pre > 0.05f && pre * scale > wind + 0.02f) scale = Mathf.Max(0.55f, wind / pre);
            f.Clip = clip; f.ClipScale = scale; f.ClipT0 = hitAt - pre * scale; return true;
        }
        /// <summary>2026-11-22 (Yan: "do the same for the bosses' attacks"): the attack clip this boss is drawing right now (not a loop, not hurt or death), or null: his hit outline gains that clip's (HitProfiles.AttackRuns).</summary>
        public static string AttackNow(Boss.Fight f)
        {
            if (f == null || f.Clip == null || f.Finished || f.Broken) return null;
            var a = Of(f.Def.Art); if (a == null || !a.Clips.TryGetValue(f.Clip, out var c) || c.Loop || f.Clip == "hurt" || f.Clip == "death" || f.Clip == "idle") return null;
            return c.IndexAt((Time.time - f.ClipT0) / f.ClipScale) >= 0 ? f.Clip : null;
        }
        /// <summary>A clip that is not a blow (hurt, death, a call): from now, at its own pace.</summary>
        public static void Play(Boss.Fight f, string clip) { var a = Of(f.Def.Art); if (a != null && a.Clips.ContainsKey(clip)) { f.Clip = clip; f.ClipScale = 1f; f.ClipT0 = Time.time; } }
        /// <summary>0..1: how strongly the marker is warmed while this boss's x2 damage window (Boss.Fight.ExposedFrom/Until) is open; 0 otherwise. A slow pulse so a long window does not read as a flat tint.</summary>
        public static float WindowGlow(ICombatant u) { if (!(Boss.Of(u) is Boss.Fight f) || !f.Def.Hazard || f.Finished || f.Broken || Time.time < f.ExposedFrom || Time.time >= f.ExposedUntil) return 0f; return 0.7f + 0.3f * Mathf.Sin(Time.time * 6f); }
        /// <summary>Moves that are a run: the walk strip plays faster during them (2026-12-07; the stalker's "run" did this already, now the Grinder's Burrow Rush and the Elder's Den Rush too).</summary>
        static bool Rushing(Boss.Fight f) => f.Doing?.Effects != null && (System.Array.IndexOf(f.Doing.Effects, "grrush") >= 0 || System.Array.IndexOf(f.Doing.Effects, "dash") >= 0);
        /// <summary>A hit landed on it: the hurt clip, unless a move's clip is playing (a blow is not interrupted by the drawing).</summary>
        public static void Hurt(Boss.Fight f) { if (f.Def.Art != null && f.Doing == null && (f.Clip == null || f.Clip == "idle" || f.Clip == "walk" || f.Clip == "drive")) Play(f, "hurt"); }

        /// <summary>2026-12-06 (Yan: the PNG-strip bosses "bug a lot between their animations"): a boss steps tile by tile and Rt.Glide slides it over, finishing a hair before the next step, so its position stopped changing for a few frames every step and the
        /// walk flipped to the idle strip and back, each time. Moving now holds this long after the last movement (as MutantWalk does), and is worked out once a frame however many times the sprite is asked for.</summary>
        public const float MoveHoldSeconds = 0.3f;
        public static bool StillMoving(float now, float lastMoved) => lastMoved > 0f && now - lastMoved < MoveHoldSeconds;
        static readonly Dictionary<HumanEnemy, (float x, float y)> _last = new Dictionary<HumanEnemy, (float, float)>();
        static readonly Dictionary<HumanEnemy, (int frame, float lastMoved, float walkStart)> _gait = new Dictionary<HumanEnemy, (int, float, float)>();
        /// <summary>2026-11-22: the strip a clip is drawn from: the Orderly's burst-bag copy (`<clip>_b`, ArtSource/mutants_anim/bosses_v3/make_burst_bag.py) once his IV bag has burst.</summary>
        static string V(Boss.Fight f, Art a, string clip) => f != null && a.Key == "orderly" && OrderlyBoss.BagBurst(f) && a.Clips.ContainsKey(clip + "_b") ? clip + "_b" : clip;
        /// <summary>Its picture this frame.</summary>
        public static Sprite Frame(HumanEnemy h)
        {
            if (VergerBoss.IsBeast(h)) return VergerBoss.BeastFrame(h);
            var f = Boss.Of(h); var a = f != null ? Of(f.Def.Art) : null; if (a == null) return null; float now = Time.time;
            _gait.TryGetValue(h, out var gait); bool moving;
            if (gait.frame == Time.frameCount && gait.frame != 0) moving = StillMoving(now, gait.lastMoved);          // (asked again in the same frame: the same answer, not "no movement since a moment ago")
            else
            {
                var (x, y) = Ballistics.Pos(h); float d = _last.TryGetValue(h, out var l) ? Mathf.Sqrt((l.x - x) * (l.x - x) + (l.y - y) * (l.y - y)) : 0f; _last[h] = (x, y);
                if (d > 0.002f) { if (!StillMoving(now, gait.lastMoved)) gait.walkStart = now; gait.lastMoved = now; _walked[h] = (_walked.TryGetValue(h, out var wd) ? wd : 0f) + d; }
                _look.TryGetValue(h, out var lk); float spd = d / Mathf.Max(0.001f, Time.deltaTime);   // boss brief task 3 (view only, client too: built from the drawn position)
                if (d > 2f) lk.arrived = now;                                                          // a blink or a burrow: it appears somewhere else, so it fades in there
                lk.lean = Mathf.MoveTowards(lk.lean, d <= 2f && spd > RushSpeed ? RushLean : 0f, 60f * Time.deltaTime); _look[h] = lk;
                gait.frame = Time.frameCount; _gait[h] = gait; moving = StillMoving(now, gait.lastMoved);
            }
            if ((f.Broken || f.Finished) && a.Clips.TryGetValue("death", out var dc))
            {
                if (f.Clip != "death") Play(f, "death");
                int di = dc.IndexAt(now - f.ClipT0); var ds = Frames(a, V(f, a, "death")); if (ds != null) { int dj = di < 0 ? ds.Length - 1 : Mathf.Min(di, ds.Length - 1); _pose[h] = ("death", dj); return ds[dj]; }
            }
            if (f.Clip != null && a.Clips.TryGetValue(f.Clip, out var c) && !c.Loop)
            {
                int i = c.IndexAt((now - f.ClipT0) / f.ClipScale);
                if (i >= 0) { var cs = Frames(a, V(f, a, f.Clip)); if (cs != null && i < cs.Length) { _pose[h] = (f.Clip, i); return cs[i]; } }
                else if (i == -2) { var idle0 = Frames(a, V(f, a, "idle")); if (idle0 != null) { _pose[h] = ("idle", 0); return idle0[0]; } }     // a long wind-up: the stand until the clip begins
                else f.Clip = null;
            }
            if (!moving && f.Def.Hazard && now >= f.ExposedFrom && now < f.ExposedUntil && a.Clips.ContainsKey("hurt"))   // winded / open: the hurt drawing held, two middle frames breathing (the x2 window, synced as a flag)
            { var hs = Frames(a, V(f, a, "hurt")); if (hs != null && hs.Length > 0) { int hi = Mathf.Clamp(hs.Length / 2 + ((int)(now * 2.5f) & 1), 0, hs.Length - 1); _pose[h] = ("hurt", hi); return hs[hi]; } }
            string loop = moving ? (a.Clips.ContainsKey("walk") ? "walk" : a.Clips.ContainsKey("drive") ? "drive" : "idle") : "idle";
            if (moving && f.Stalking && h.IsAggroed && a.Clips.ContainsKey("run")) loop = "run";                          // 2026-11-22: a hunting stalker runs (the walk strip played faster)
            var ls = Frames(a, V(f, a, loop)); if (ls == null) return null;
            var lc = a.Clips[loop]; int li = loop == "walk" && Strides.TryGetValue(a.Key, out var stride) ? WalkIndex(_walked.TryGetValue(h, out var ww) ? ww : 0f, stride * ScaleOf(a.Key), ls.Length) : lc.IndexAt(loop == "walk" || loop == "run" ? (now - gait.walkStart) * (Rushing(f) ? 2.2f : 1f) : now + (h.GetHashCode() & 7) * 0.13f); li = Mathf.Clamp(li, 0, ls.Length - 1); _pose[h] = (loop, li); return ls[li];
        }

        // 2026-12-07 (boss art audit, free batch): where a part of the drawing is, per frame. ArtSource/make_boss_anchors.py reads Data/boss_anchors.json off the strips by colour (the Ferryman's lantern, the Pallid Elder's mouth):
        // a cone, a blob or a window target then follows the drawing instead of a fixed offset. The clip and frame `Frame` last chose for a boss are kept here.
        // 2026-12-10 (boss brief task 3, code-only animation): a run leans forward (Den Rush, Burrow Rush: anything faster than RushSpeed tiles/s), and a boss that appears somewhere else (Blink, Burrow) fades in.
        public const float RushSpeed = 6f, RushLean = 9f, ArriveFade = 0.35f;
        static readonly Dictionary<HumanEnemy, (float lean, float arrived)> _look = new Dictionary<HumanEnemy, (float, float)>();
        /// <summary>Degrees to lean forward now (0 standing or walking).</summary>
        public static float Lean(HumanEnemy h) => _look.TryGetValue(h, out var l) ? l.lean : 0f;
        /// <summary>Alpha: 0 -> 1 over ArriveFade s after a jump of more than 2 tiles, else 1.</summary>
        public static float Fade(HumanEnemy h) => _look.TryGetValue(h, out var l) && l.arrived > 0f ? Mathf.Clamp01((Time.time - l.arrived) / ArriveFade) : 1f;
        static readonly Dictionary<HumanEnemy, (string clip, int idx)> _pose = new Dictionary<HumanEnemy, (string, int)>();
        static Dictionary<string, object> _anchors; static bool _anchorsTried;
        internal static void TestPose(HumanEnemy h, string clip, int idx) => _pose[h] = (clip, idx);
        public static void SetAnchors(string json) { _anchorsTried = true; _anchors = MiniJson.Parse(json) as Dictionary<string, object>; }
        /// <summary>The anchor `name` of this boss's drawing now, as a tile offset from its feet: (dx to the right, up above the feet), already scaled and mirrored like the sprite. False when the boss has no such anchor (or no frame yet): use the old fixed offset.</summary>
        public static bool Anchor(Boss.Fight f, string name, out float dx, out float up)
        {
            dx = up = 0f; var a = f?.Def.Art != null ? Of(f.Def.Art) : null; if (a == null || !(f.Unit is HumanEnemy h) || !_pose.TryGetValue(h, out var ps)) return false;
            if (!_anchorsTried) { _anchorsTried = true; var ta = Resources.Load<TextAsset>("Data/boss_anchors"); if (ta != null) SetAnchors(ta.text); }
            if (_anchors == null || !_anchors.TryGetValue(a.Key, out var bo) || !(bo is Dictionary<string, object> bd) || !bd.TryGetValue(name, out var an) || !(an is Dictionary<string, object> cd)) return false;
            string clip = ps.clip; if (!cd.ContainsKey(clip)) { if (!cd.ContainsKey("idle")) return false; clip = "idle"; }
            if (!(cd[clip] is List<object> row) || ps.idx < 0 || ps.idx >= row.Count || !(row[ps.idx] is List<object> pt) || pt.Count < 2) return false;
            float sc = ScaleOf(a.Key); dx = ((float)(double)pt[0] - a.W / 2f) / 32f * sc; up = ((a.H - (float)(double)pt[1]) - 6f) / 32f * sc; if (Flip(h)) dx = -dx; return true;
        }

    }
}
