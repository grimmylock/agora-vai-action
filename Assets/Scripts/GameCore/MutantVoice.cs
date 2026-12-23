// Mutant voices and boss-move sounds (2026-12-23, Yan: "mutant growls ... slams for the eel, analyze each boss"). Real CC0 recordings built by ArtSource/audio/import_creatures.py.
// Both classes are only called from the VIEW code (CombatFxView / TacticalGridView), which a co-op client runs too on the host's mirrored enemies, fx events and hazards,
// so a friend's game plays the same sounds with no packet of its own. A body's voice drops with its size (HP): the big ones growl lower.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class MutantVoice
    {
        public enum Say { Alert = 0, Attack = 1, Hurt = 2, Die = 3 }
        static readonly string[] Suffix = { "alert", "attack", "hurt", "die" };
        static readonly float[] Gap = { 8f, 0.6f, 0.45f, 99f };                 // least seconds between two of one kind from one mutant
        static readonly Dictionary<Mutant, float>[] _last = { new Dictionary<Mutant, float>(), new Dictionary<Mutant, float>(), new Dictionary<Mutant, float>(), new Dictionary<Mutant, float>() };

        /// <summary>canine (prowlers, the Maw), brute (the big bodies), weaver (the psychic ones), bug (swarm, Orderly), humanoid (everything else).</summary>
        public static string Family(string name)
        {
            if (name == null) return "humanoid";
            string n = name.ToLowerInvariant();
            if (n.Contains("prowler") || n.Contains("maw") || n.Contains("hound")) return "canine";
            if (n.Contains("brute") || n.Contains("hulk") || n.Contains("grinder") || n.Contains("excavator")) return "brute";
            if (n.Contains("weaver") || n.Contains("specimen")) return "weaver";
            if (n.Contains("swarm") || n.Contains("orderly") || n.Contains("hatchery")) return "bug";
            return "humanoid";
        }

        /// <summary>The clip base name (before _0, _1 ...) for one mutant and one kind of sound.</summary>
        public static string Clip(string name, Say what) => "mv_" + Family(name) + "_" + Suffix[(int)what];

        /// <summary>Bigger = lower: ~0.98 for a 1000 HP body down to 0.7 at 16000+ HP.</summary>
        public static float Pitch(Mutant m) => Mathf.Max(0.7f, 1f - Mathf.Clamp01((m.Db != null ? m.Db.Hp : 1000) / 16000f) * 0.3f);

        public static void Voice(Mutant m, Say what, bool seen = true)
        {
            if (m == null || !seen || m is HumanEnemy || Companion.Is(m)) return;
            if (what == Say.Alert && m.Name == "Gaunt") return;                  // he has his own scream (gaunt_scream)
            if (what == Say.Hurt && Random.value > 0.7f) return;                 // not every hit: a burst of fire would be one long yelp
            float now = Time.time; var d = _last[(int)what];
            if (d.TryGetValue(m, out var t) && now - t < Gap[(int)what]) return;
            if (d.Count > 200) d.Clear();
            d[m] = now;
            Sfx.Play(Clip(m.Name, what), TacticalGridView.GridToWorld(m.X, m.Y), what == Say.Die ? 1f : 0.8f, 0.05f, Pitch(m));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { foreach (var d in _last) d.Clear(); }
    }

    /// <summary>What a boss move sounds like the moment its hazard turns dangerous (every hazard boss: Hazards.cs). Kind x tint -> a clip base name; the same on a client, which gets the same kinds over the wire (NetWorld.HazardKinds).</summary>
    public static class HazardSfx
    {
        public static string Name(HazardShape shape, string kind, string tint)
        {
            switch (kind)
            {
                case "disc":
                    switch (tint)
                    {
                        case "ember": return "hz_slam_heavy";                    // the eel's head on the deck, the hammer
                        case "amber": return "hz_slam_rock";                     // the Grinder, the Choir's stamp
                        case "web": case "acid": return "hz_squelch";
                        case "tide": case "lantern": case "flood": return "hz_splash";
                        case "psy": return "psi";
                        default: return "hz_slam_dull";
                    }
                case "lane": case "line": return tint == "tide" || tint == "flood" ? "hz_water_rush" : "hz_lash";
                case "ring": return tint == "psy" ? "psi" : "hz_boom";
                case "cone": return "hz_breath";
                case "spin": return "hz_whoosh_heavy";
                case "rush": return tint == "lantern" || tint == "tide" ? "hz_water_rush" : "hz_charge";
                case "erupt": return "hz_burst";
                case "gas": return "hz_hiss";
                case "beam": return "psi";
                case "stick": return null;                                      // the dynamite has its own explosion
            }
            return shape == HazardShape.Disc ? "hz_slam_dull" : shape == HazardShape.Ring ? "hz_boom" : shape == HazardShape.Cone ? "hz_breath" : "hz_lash";
        }

        static readonly Dictionary<int, float> _done = new Dictionary<int, float>();
        static readonly Dictionary<string, float> _lastName = new Dictionary<string, float>();

        static int Key(Hazard h) => (((((int)h.Shape * 31 + h.Kind.GetHashCode()) * 31 + h.Tint.GetHashCode()) * 31 + Mathf.RoundToInt(h.Ax * 2f)) * 31 + Mathf.RoundToInt(h.Ay * 2f)) * 31 + Mathf.RoundToInt((h.Bx + h.By) * 2f);

        /// <summary>Called every frame for each hazard by the view: plays once as it goes dangerous. A client's hazards are rebuilt each snapshot, so "already played" is kept by shape and place, not by object.</summary>
        public static void Onset(Hazard h, float now)
        {
            if (now < h.TautAt || now - h.TautAt > 0.25f || now >= h.SlackAt) return;
            int k = Key(h);
            if (_done.TryGetValue(k, out var until) && now < until) return;
            if (_done.Count > 96) _done.Clear();
            _done[k] = now + 1.5f;
            string name = Name(h.Shape, h.Kind, h.Tint); if (name == null) return;
            if (_lastName.TryGetValue(name, out var t) && now - t < 0.4f) return;   // a chain of lane pieces (the eel's band) is one rush, not ten
            _lastName[name] = now;
            float big = h.Shape == HazardShape.Disc || h.Shape == HazardShape.Ring ? Mathf.Clamp(0.55f + h.R * 0.12f, 0.6f, 1f) : 0.8f;
            Sfx.Play(name, new Vector3(h.Shape == HazardShape.Line ? (h.Ax + h.Bx) * 0.5f : h.Ax, -(h.Shape == HazardShape.Line ? (h.Ay + h.By) * 0.5f : h.Ay), 0f), big, 0.05f);
        }

        /// <summary>A bullet-kit shot leaves a boss (Specimen, Elder, Brain, Orderly): one sound per volley (0.18 s apart per sound), by skin. Seen from the view, so a client hears the host's volleys too.</summary>
        public static void Launch(byte look, byte kind, float x, float y, float now)
        {
            string name = kind == BulletKit.Puddle ? "hz_squelch" : look == MotherHollow.Acid ? "acid_spit" : look == BulletKit.Blood ? "hz_lash" : look == 1 ? "hz_squelch" : "psi";
            if (_lastName.TryGetValue(name, out var t) && now - t < 0.18f) return;
            _lastName[name] = now; Sfx.Play(name, new Vector3(x, -y, 0f), 0.55f, 0.1f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { _done.Clear(); _lastName.Clear(); }
    }
}
