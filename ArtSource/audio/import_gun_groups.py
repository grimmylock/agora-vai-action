"""Per-caliber gunfire and more reload takes (Yan, 2026-12-23: gunshots and reloads "didn't help much"): every gun class used to share 2 clips per
category (rifle, pistol...). Now each caliber group has 3-6 shots, cut from the same CC0 "Free Firearm Sound Library" (Ben Jaszczak et al., OpenGameArt)
and from the CC0 reload packs. Reuses the cutter and reverb of import_guns.py.
    python3 ArtSource/audio/import_gun_groups.py <library dir ("Prepared SFX Library")> <reload dir>
The cuts are kept in ArtSource/audio/cc0/guns2 so the game's files can be rebuilt without the library (rerun with no args).
Which group a weapon uses: Sfx.ShotGroup (Sfx.cs). Levels: each group is matched to the mean loudness of the old clip of its class."""
import os, sys, glob, subprocess
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import import_guns as G
from import_cc0 import rms_db
KEEP = os.path.join(HERE, "cc0", "guns2"); OUT = G.OUT; SR = G.SR

# group -> (class whose level it matches, speed, [(gun folder, take, shot index (99 = most room, else 0..), keep s)])
GROUPS = {
    "shot_9mm":    ("shot_pistol", 1.0, [("Walther PPQ", 0, 99, 1.6), ("Walther PPQ", 1, 99, 1.6), ("Bersa", 0, 99, 1.6), ("Bersa", 1, 99, 1.6), ("Walther PPQ", 0, 0, 1.6)]),
    "shot_45":     ("shot_pistol", 1.0, [("1911", 0, 99, 1.8), ("1911", 1, 99, 1.8), ("1911", 0, 0, 1.8), ("1917", 0, 99, 1.8)]),
    "shot_magnum": ("shot_heavy", 1.0, [("1917", 1, 99, 2.2), ("CD", 0, 99, 2.2), ("CD", 1, 99, 2.2), ("Smith & Wesson 642", 0, 99, 2.0), ("Ruger Single Six", 1, 99, 2.0)]),
    "shot_smg9":   ("shot_smg", 1.0, [("Carl Gustav M45", 0, 99, 1.1), ("Carl Gustav M45", 2, 99, 1.1), ("Carl Gustav M45", 4, 99, 1.1), ("Carl Gustav M45", 1, 0, 1.1)]),
    "shot_smg_big": ("shot_smg", 1.0, [("PPSh", 0, 99, 1.2), ("PPSh", 2, 99, 1.2), ("PPSh", 4, 99, 1.2), ("PPSh", 3, 0, 1.2)]),
    "shot_556":    ("shot_rifle", 1.0, [("AR-15", 0, 99, 2.0), ("AR-15", 1, 99, 2.0), ("AR-15", 0, 0, 2.0), ("AR-15", 1, 0, 2.0)]),
    "shot_545":    ("shot_rifle", 1.12, [("AK-47", 3, 99, 2.0), ("AK-47", 4, 99, 2.0), ("AK-47", 5, 99, 2.0), ("AR-15", 1, 0, 2.0)]),
    "shot_762":    ("shot_rifle", 1.0, [("AK-47", 0, 99, 2.0), ("AK-47", 1, 99, 2.0), ("AK-47", 2, 99, 2.0), ("AK-47", 0, 0, 2.0)]),
    "shot_sks":    ("shot_rifle", 0.95, [("SKS", 0, 99, 2.2), ("SKS", 1, 99, 2.2), ("SKS", 0, 0, 2.2)]),
    "shot_battle": ("shot_rifle", 0.88, [("Savage 10 .300 Blackout", 0, 99, 2.4), ("Savage 10 .300 Blackout", 1, 99, 2.4), ("AK-47", 3, 99, 2.4)]),
    "shot_lmg":    ("shot_rifle", 0.88, [("AK-47", 1, 99, 2.2), ("AK-47", 4, 99, 2.2), ("AR-15", 1, 99, 2.2), ("PPSh", 5, 99, 2.2)]),
    "shot_lever":  ("shot_sniper", 1.0, [("Model 1894", 0, 99, 2.4), ("Model 1894", 1, 99, 2.4), ("Marlin 336", 0, 99, 2.4), ("Marlin 336", 1, 99, 2.4)]),
    "shot_bolt":   ("shot_sniper", 1.0, [("Mosin Nagant", 0, 99, 3.0), ("Mosin Nagant", 1, 99, 3.0), ("Tikka", 0, 99, 3.0), ("Tikka", 1, 99, 3.0), ("Arisaka", 0, 99, 3.0), ("Arisaka", 1, 99, 3.0)]),
    "shot_50":     ("shot_sniper", 0.7, [("Savage 10 .300 Blackout", 1, 99, 3.6), ("Marlin 336", 0, 99, 3.6), ("Mosin Nagant", 1, 99, 3.6)]),
    "shot_shotgun": ("shot_shotgun", 1.0, [("Model 12", 0, 99, 2.4), ("Model 12", 1, 99, 2.4), ("Mossberg", 0, 99, 2.4), ("Mossberg", 1, 99, 2.4), ("Nova", 0, 99, 2.4), ("Nova", 1, 99, 2.4)]),
}
# reload takes: more variants of the old three (reload_mag / reload_shell / reload_cylinder keep their file; these are _0.._n beside it): (target, source, seconds)
RELOADS = {
    "reload_mag_0": ("gunreload1.wav", 1.6), "reload_mag_1": ("reload.wav", 1.6),
    "reload_shell_0": ("First Shell.mp3", 0.9), "reload_shell_1": ("5 Shell Reload.mp3", 2.2), "reload_shell_2": ("4 Shell Reload.mp3", 1.9),
    "reload_cylinder_0": ("clipload1.wav", 0.3), "reload_cylinder_1": ("clipload2.wav", 0.3),
    "rack_shotgun": ("Rack.mp3", 1.1), "rack_pistol": ("shotguncock_0.wav", 0.5),
}

def level(path):
    return G._vol  # (unused: kept simple, see below)

def target_db(cls):
    fs = sorted(glob.glob(os.path.join(OUT, cls + "_*.wav"))) or [os.path.join(OUT, cls + ".wav")]
    return float(np.mean([rms_db(f) for f in fs]))

def main():
    os.makedirs(KEEP, exist_ok=True)
    lib, rl = (sys.argv[1], sys.argv[2]) if len(sys.argv) > 2 else (None, None)
    for g, (cls, spd, picks) in GROUPS.items():
        want = target_db(cls); n = 0
        for i, (folder, take, idx, keep) in enumerate(picks):
            kp = os.path.join(KEEP, f"{g}_{i}.wav")
            if lib:
                takes = sorted(glob.glob(os.path.join(lib, folder, "*.wav")))
                if not takes: print("missing", folder); continue
                x = G.shot(G.load(takes[min(take, len(takes) - 1)]), idx, keep, 0.05 if "smg" in g or g in ("shot_lmg",) else 0.3)
                G.save(G.resample(x, spd), kp)
            if not os.path.exists(kp): continue
            x = G.add_reverb(G.load(kp), G.REVERB[0]); nz = np.nonzero(np.abs(x) > 0.02 * (np.abs(x).max() + 1e-9))[0]
            if len(nz): x = x[max(0, nz[0] - int(0.003 * SR)):]
            tmp = os.path.join(OUT, f"{g}_{i}.tmp.wav"); G.save(x, tmp); dst = os.path.join(OUT, f"{g}_{i}.wav")
            have = rms_db(tmp); gain = max(-20.0, min(20.0, want - have)) if have is not None else 0.0
            subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", tmp, "-af", f"volume={gain}dB,alimiter=limit=0.95", "-ac", "1", "-ar", str(SR), "-c:a", "pcm_s16le", dst], check=True); os.remove(tmp); n += 1
        print(g, n, "clips, matched to", cls, f"{want:.1f} dB")
    if rl:
        for t, (name, secs) in RELOADS.items():
            hits = [p for p in glob.glob(os.path.join(rl, "**", name), recursive=True) if "__MACOSX" not in p]
            if not hits: print("missing", name); continue
            kp = os.path.join(KEEP, t + ".wav"); G.save(G.load(hits[0])[:int(secs * SR)], kp)
    for t in RELOADS:
        kp = os.path.join(KEEP, t + ".wav")
        if not os.path.exists(kp): continue
        x = G.load(kp); nz = np.nonzero(np.abs(x) > 0.02 * (np.abs(x).max() + 1e-9))[0]
        if len(nz): x = x[max(0, nz[0] - int(0.003 * SR)):]
        x = x * (0.8 / max(1e-6, np.abs(x).max())); f = min(len(x), int(0.04 * SR)); x[-f:] *= np.linspace(1, 0, f)
        tmp = os.path.join(OUT, t + ".tmp.wav"); G.save(x, tmp); dst = os.path.join(OUT, t + ".wav")
        cls = "reload_" + t.split("_")[1] if t.startswith("reload") else "reload_shell"; ref = os.path.join(OUT, cls + ".wav")
        gain = max(-20.0, min(20.0, rms_db(ref) - rms_db(tmp))) if os.path.exists(ref) and rms_db(tmp) is not None else 0.0
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", tmp, "-af", f"volume={gain}dB,alimiter=limit=0.95", "-ac", "1", "-ar", str(SR), "-c:a", "pcm_s16le", dst], check=True); os.remove(tmp)
    print("done")

if __name__ == "__main__": main()
