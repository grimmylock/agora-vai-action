// Batch 30: sound. Clips are Resources/Audio/<name>.wav or <name>_0.._9 variants (one picked at
// random), all synthesized by ArtSource/audio/sfx.py. 2D audio: a sound placed in the world is
// panned left/right from the camera and fades with distance. One looping ambient bed per zone, and one music
// channel (Music/StopMusic: a track from Resources/Audio, fading in and out, ducking the ambient bed).
// No clips = silent, nothing breaks.
using System.Collections.Generic;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Sfx
    {
        public static float Volume = 0.8f, AmbientVolume = 0.5f, MusicVolume = 0.55f, AmbientDuck = 0.7f;   // the music is mastered hot (about -11 LUFS): 0.55 keeps the gunfire on top; the ambient bed drops by AmbientDuck while it plays
        const int Voices = 48;   // Yan: "the sounds cut off before the echoes are done" - real gunshots ring for 1-3 s, a burst needs room
        static GameObject _go;
        static AudioSource[] _pool;
        static AudioSource _amb, _mus;
        static float _ambGain = 1f;
        static string _musName; static float _musLevel, _musTarget, _musRate = 1f, _musGrace; static bool _musPaused;
        static int _next;
        static readonly Dictionary<string, AudioClip[]> _clips = new Dictionary<string, AudioClip[]>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCaches() { _go = null; _pool = null; _amb = null; _mus = null; _musName = null; _musLevel = _musTarget = _musGrace = 0f; _musPaused = false; _clips.Clear(); }

        static bool Ensure()
        {
            if (_go != null) return true;
            _go = new GameObject("Sfx");
            Object.DontDestroyOnLoad(_go);
            _pool = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++) { _pool[i] = _go.AddComponent<AudioSource>(); _pool[i].playOnAwake = false; }
            _amb = _go.AddComponent<AudioSource>(); _amb.loop = true; _amb.playOnAwake = false;
            _mus = _go.AddComponent<AudioSource>(); _mus.playOnAwake = false; _mus.priority = 0;   // 0 = the engine's highest: a busy fight must never steal the music's voice
            _go.AddComponent<MusicDriver>();
            return true;
        }

        static AudioClip[] Clips(string name)
        {
            if (_clips.TryGetValue(name, out var c)) return c;
            var list = new List<AudioClip>();
            var one = Resources.Load<AudioClip>("Audio/" + name);
            if (one != null) list.Add(one);
            for (int i = 0; i < 10; i++) { var v = Resources.Load<AudioClip>($"Audio/{name}_{i}"); if (v == null) break; list.Add(v); }
            return _clips[name] = list.ToArray();
        }

        /// <summary>at = world position (panned + distance-faded from the camera), or null for UI/own sounds.</summary>
        public static void Play(string name, Vector3? at = null, float vol = 1f, float pitchJitter = 0.06f, float pitch = 1f)
        {
            if (name == null) return;
            var clips = Clips(name);
            if (clips.Length == 0 || !Ensure()) return;
            float v = vol * Volume, pan = 0f;
            if (at.HasValue && Camera.main != null)
            {
                var c = Camera.main.transform.position;
                float dx = at.Value.x - c.x, dy = at.Value.y - c.y, d = Mathf.Sqrt(dx * dx + dy * dy);
                v *= Mathf.Clamp01(1.25f - d / 24f);
                pan = Mathf.Clamp(dx / 14f, -0.75f, 0.75f);
            }
            if (v < 0.01f) return;
            AudioSource src = null;
            for (int i = 0; i < Voices && src == null; i++) { var s = _pool[(_next + i) % Voices]; if (!s.isPlaying) src = s; }
            if (src == null) src = _pool[_next];                  // all busy: steal the oldest slot
            _next = (_next + 1) % Voices;
            src.clip = clips[Random.Range(0, clips.Length)];
            src.volume = v; src.panStereo = pan;
            src.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
            src.Play();
        }

        public static void Ambient(string name, float gain = 1f)
        {
            var clips = name == null ? null : Clips(name);
            if (clips == null || clips.Length == 0 || !Ensure()) { if (_amb != null) _amb.Stop(); return; }
            bool same = _amb.clip == clips[0] && _amb.isPlaying;
            if (same && _ambGain == gain) return;
            _ambGain = gain; _amb.volume = AmbientVolume * Volume * _ambGain;
            if (same) return;
            _amb.clip = clips[0]; _amb.Play();
        }

        public static void StopAmbient() { if (_amb != null) _amb.Stop(); }

        // ---- music (RT sound 4, 2026-11-17: the escape in Tier 2 "Taken" has its own song)

        /// <summary>What the game last asked the music channel to play (null when nothing, or when it ended or was stopped). Set even when the clip is missing, so the harness can check it.</summary>
        public static string MusicName => _musName;

        /// <summary>Background music: Resources/Audio/<name> (an .mp3 or .wav), on its own channel, one track at a time. It fades in over `fadeIn` seconds, the ambient bed ducks while it is up, it pauses
        /// with the game's pause (ESC), and it ends by itself at the end of the track unless `loop`. Asking for the track that is already playing does nothing. No clip = silent.</summary>
        public static void Music(string name, float fadeIn = 1f, bool loop = false)
        {
            if (name == null) { StopMusic(); return; }
            if (_musName == name && _mus != null && (_mus.isPlaying || _musPaused)) return;
            _musName = name;
            var clips = Clips(name);
            if (clips.Length == 0 || !Ensure()) return;
            _mus.clip = clips[0]; _mus.loop = loop; _mus.volume = 0f; _musLevel = 0f; _musTarget = 1f; _musRate = 1f / Mathf.Max(0.05f, fadeIn); _musPaused = false; _musGrace = 0.75f;
            _mus.Play();
        }

        /// <summary>Fade the music out over `fadeOut` seconds (0 = cut it now).</summary>
        public static void StopMusic(float fadeOut = 1.5f)
        {
            _musName = null;
            if (_mus == null) return;
            if (fadeOut <= 0f || !_mus.isPlaying) { _mus.Stop(); _mus.clip = null; _musLevel = _musTarget = 0f; _musPaused = false; return; }
            _musTarget = 0f; _musRate = 1f / fadeOut;
        }

        /// <summary>Load a clip's samples ahead of time, so its first Play does not hitch (a compressed music track is read from disk on first use).</summary>
        public static void Preload(string name) { foreach (var c in Clips(name)) c.LoadAudioData(); }

        sealed class MusicDriver : MonoBehaviour { void Update() { TickMusic(Time.unscaledDeltaTime); } }

        static void TickMusic(float dt)
        {
            if (_mus == null) return;
            if (_mus.clip != null)
            {
                bool paused = Time.timeScale <= 0f;                                       // ESC pauses the game: the song waits with it
                if (paused && _mus.isPlaying) { _mus.Pause(); _musPaused = true; }
                else if (!paused && _musPaused) { _mus.UnPause(); _musPaused = false; }
                _musLevel = Mathf.MoveTowards(_musLevel, _musTarget, dt * _musRate);
                _mus.volume = MusicVolume * Volume * _musLevel;
                if (_musGrace > 0f) _musGrace -= dt;                                      // a clip that is still loading reads as "not playing" for a moment
                bool ended = _musGrace <= 0f && !_mus.isPlaying && !_musPaused;
                if (ended || (_musTarget <= 0f && _musLevel <= 0f)) { _mus.Stop(); _mus.clip = null; _musLevel = _musTarget = 0f; _musPaused = false; if (ended) _musName = null; }
            }
            if (_amb != null) _amb.volume = AmbientVolume * Volume * _ambGain * (1f - AmbientDuck * _musLevel);
        }

        // ---- what plays for what
        public static string Shot(WeaponDef db, WeaponFeel feel)
        {
            string g = ShotGroup(db, feel);
            return Clips(g).Length > 0 ? g : ShotClass(db, feel);        // a missing caliber set falls back to the old per-class clips
        }

        static string ShotClass(WeaponDef db, WeaponFeel feel)
        {
            if (feel != null && feel.Rail) return "shot_rail";
            switch (CombatRules.Category(db))
            {
                case "sidearm": return "shot_pistol";
                case "smg": return "shot_smg";
                case "shotgun": return "shot_shotgun";
                case "sniper": return "shot_sniper";
                case "heavy": return "shot_heavy";
                default: return "shot_rifle";
            }
        }

        /// <summary>2026-12-23 (Yan: the gunshots "didn't help much"): the sound set by caliber and class, 3-6 real shots each (ArtSource/audio/import_gun_groups.py), instead of two per class.</summary>
        public static string ShotGroup(WeaponDef db, WeaponFeel feel)
        {
            if (feel != null && feel.Rail) return "shot_rail";
            string cat = CombatRules.Category(db), a = db?.AmmoType ?? "";
            switch (cat)
            {
                case "shotgun": return "shot_shotgun";
                case "sidearm":
                    return a == ".45 ACP" ? "shot_45" : a == ".357 Mag" || a == ".44 Mag" ? "shot_magnum" : a == "12.7x55mm" ? "shot_heavy" : "shot_9mm";
                case "smg": return a == ".45 ACP" || a == ".32 ACP" ? "shot_smg_big" : "shot_smg9";
                case "assault":
                    return a == "5.56x45mm" ? "shot_556" : a == "5.45x39mm" ? "shot_545" : a == "7.62x39mm" ? "shot_762" : a == "7.62x51mm" ? "shot_battle" : "shot_smg9";   // 9x39: the subsonic carbines sound like a heavy SMG
                case "sniper":
                    return a == ".50 BMG" || a == "12.7x55mm" ? "shot_50" : a == ".44 Mag" || a == ".45-70 Govt" ? "shot_lever" : a == "7.62x39mm" ? "shot_sks" : a == "9x39mm" ? "shot_battle" : "shot_bolt";
                case "heavy": return "shot_lmg";
                default: return "shot_rifle";
            }
        }

        public static string Reload(WeaponFeel feel) =>
            feel == null ? null : feel.Reload == "tube" ? "reload_shell" : feel.Reload == "cylinder" || feel.Reload == "break" ? "reload_cylinder"
            : feel.Reload == "none" ? null : "reload_mag";

        public static string Step(GroundType g)
        {
            switch (g)
            {
                case GroundType.Grass: case GroundType.DarkGrass: return "step_grass";
                case GroundType.Dirt: case GroundType.Mud: case GroundType.Sand: case GroundType.Gravel: return "step_dirt";
                case GroundType.Floor: return "step_wood";
                case GroundType.Water: return "step_water";
                default: return "step_hard";
            }
        }

        public static string AmbientFor(string zoneId)
        {
            if (zoneId == null) return "amb_wind";
            if (zoneId == "marshes") return "amb_marsh";
            var theme = ZoneThemes.For(zoneId);
            // Yan (2026-11-17): "and this to the cave ambience" - the haunted-mine loop (ArtSource/audio/make_mine_ambience.py) is the cave bed; the old synthesized one stays as the fallback while the new file is
            // missing. The Hatch Tunnels (Tier 2 "Taken") are a concrete-themed dungeon but a cavern to walk through, so they get it too.
            if (Tier2Story.AlarmOn || Tier3Annex.AlarmOn) return "amb_alarm";
            string cave = Clips("amb_mine").Length > 0 ? "amb_mine" : "amb_cave";
            if (zoneId == Tier2Story.Maze) return cave;
            if (theme.Mass == "cliff" && ZoneLayoutRecipes.IsInterior(zoneId)) return cave;
            if (ZoneLayoutRecipes.IsInterior(zoneId) || zoneId == "reactor_core") return "amb_hum";
            return "amb_wind";
        }
    }
}
