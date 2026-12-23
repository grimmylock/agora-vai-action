"""Mutant voices and boss/hazard impact sounds from real CC0 recordings (Yan, 2026-12-23: "mutant growls ... slams for the eel, analyze each
boss for what sound it would make"). Sources are kept in ArtSource/audio/cc0/creatures (all OpenGameArt, CC0, see CREDITS_AUDIO.md), so this
reruns without the packs:   python3 ArtSource/audio/import_creatures.py
Output: Assets/Resources/Audio/<name>_<n>.wav (16-bit mono 44.1 kHz, peak -3 dB; Sfx.Play picks a variant at random).
  mv_<family>_<alert|attack|hurt|die>   the mutant voices (MutantVoice.cs): canine, brute, humanoid, weaver, bug
  hz_<name>                              what a boss move sounds like the moment it turns dangerous (HazardSfx.cs)
Nothing here was auditioned by Claude: picks follow what each pack says a file is, plus pitch (a bigger body = lower) and layering.
"""
import os, subprocess, wave
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "cc0", "creatures")
OUT = os.path.join(HERE, "..", "..", "Assets", "Resources", "Audio")
SR = 44100


def load(name):
    r = subprocess.run(["ffmpeg", "-v", "error", "-i", os.path.join(SRC, name), "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"], capture_output=True).stdout
    return np.frombuffer(r, dtype=np.float32).copy()


def speed(x, s):
    """s < 1 = slower and lower (a bigger body)."""
    if s == 1.0: return x
    idx = np.arange(0, len(x) - 1, s); i = idx.astype(int)
    return (x[i] * (1 - (idx - i)) + x[np.minimum(i + 1, len(x) - 1)] * (idx - i)).astype(np.float32)


def lowpass(x, k):
    """A cheap moving-average low-pass: k samples wide (k=8 is about 2.7 kHz at 44.1k)."""
    return np.convolve(x, np.ones(k, np.float32) / k, mode="same") if k > 1 else x


def segments(x, gap=0.12, floor=0.08, lo=0.18, hi=2.2):
    """Split a long take into its separate sounds: stretches above floor x peak, joined across gaps shorter than `gap` s."""
    env = np.convolve(np.abs(x), np.ones(441, np.float32) / 441, mode="same"); on = env > floor * env.max()
    out, i, n = [], 0, len(x)
    while i < n:
        if not on[i]: i += 1; continue
        j = i
        while j < n and (on[j] or (j + int(gap * SR) < n and on[j:j + int(gap * SR)].any())): j += 1
        a, b = max(0, i - int(0.02 * SR)), min(n, j + int(0.05 * SR))
        if lo <= (b - a) / SR: out.append(x[a:min(b, a + int(hi * SR))])
        i = j + 1
    return out


def mix(layers, length):
    """layers: (samples, gain, delay s)."""
    out = np.zeros(int(length * SR), np.float32)
    for x, g, d in layers:
        a = int(d * SR); b = min(len(out), a + len(x))
        if b > a: out[a:b] += x[:b - a] * g
    return out


def save(name, x, tail=0.04):
    x = x.astype(np.float32); nz = np.nonzero(np.abs(x) > 0.004)[0]
    if len(nz): x = x[nz[0]:nz[-1] + 1]
    x = x * (0.708 / max(1e-6, np.abs(x).max()))                       # peak -3 dB; the volume is set in code
    f = min(len(x), int(tail * SR)); x[-f:] *= np.linspace(1, 0, f); x[:48] *= np.linspace(0, 1, 48)
    os.makedirs(OUT, exist_ok=True)
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(x, -1, 1) * 32767).astype(np.int16).tobytes())


def put(base, clips):
    """Remove the old variants of `base`, then write base_0.. (the game picks one at random)."""
    for fn in os.listdir(OUT):
        if fn.startswith(base + "_") and fn[len(base) + 1:].split(".")[0].isdigit(): os.remove(os.path.join(OUT, fn))
    for i, c in enumerate(clips): save(f"{base}_{i}", c)
    print(f"{base}: {len(clips)} variants")


def seg(name, k=None, **kw):
    s = segments(load(name), **kw)
    return s if k is None else [s[i] for i in k if i < len(s)]


L = load
sp = speed

# ---------------------------------------------------------------- mutant voices
# canine = the prowlers and the Maw (snarls, a bark, a yelp); brute = big bodies (troll roars, low growls, heavy grunts); humanoid = the wretches, Gaunt, the elder
# (grunts, hisses, a howl); weaver = the psychic ones (alien and weird sounds); bug = the swarm and the Orderly's roaches (chitters).
canine_alert = seg("monster-snarls.ogg", hi=1.6)[:3] + seg("monster-snarls-2.ogg", hi=1.4)[:2] + [L("silent_beast_growl_2.mp3"), L("silent_beast_growl_3.mp3")]
canine_attack = seg("monster-snarl-attack.ogg", hi=0.9)[:3] + [L("p1_barking_01.ogg"), L("p1_barking_02.ogg"), L("p2_attack_02.ogg")]
canine_hurt = [sp(L("p1_hurt_03.ogg"), 0.9), L("p1_hurt_04.ogg"), L("p1_hurt_05.ogg"), sp(L("p1_barking_01.ogg"), 0.8)]
canine_die = [sp(L("p2_die_03.ogg"), 0.85), sp(L("p1_hurt_04.ogg"), 0.75), sp(L("p2_die_01.ogg"), 0.8), seg("monster-snarls-2.ogg", hi=1.4)[-1:][0] if segments(L("monster-snarls-2.ogg")) else L("p1_hurt_04.ogg")]
put("mv_canine_alert", canine_alert); put("mv_canine_attack", canine_attack); put("mv_canine_hurt", canine_hurt); put("mv_canine_die", canine_die)

brute_alert = seg("troll-roars.ogg", hi=2.2)[:4] + [sp(L("p2_roar_05.ogg"), 0.85), sp(L("p1_roar_02.ogg"), 0.8), L("silent_beast_growl.mp3")]
brute_attack = [L("p2_grunt_07.ogg"), L("p2_grunt_08.ogg"), L("p2_grunt_09.ogg"), sp(L("p1_roar_01.ogg"), 0.8), sp(L("p1_troll_03.ogg"), 0.8)]
brute_hurt = [L("p1_troll_01.ogg"), L("p1_grunt_02.ogg"), sp(L("p1_monster_04.ogg"), 0.9), sp(L("p1_troll_02.ogg"), 0.8)]
brute_die = [sp(L("p1_monster_07.ogg"), 0.8), sp(L("p2_roar_06.ogg"), 0.7), sp(L("p1_monster_04.ogg"), 0.7), sp(L("p2_roar_04.ogg"), 0.75)]
put("mv_brute_alert", brute_alert); put("mv_brute_attack", brute_attack); put("mv_brute_hurt", brute_hurt); put("mv_brute_die", brute_die)

human_alert = [L("p1_grunt_03.ogg"), L("p1_monster_06.ogg"), L("p1_howl.ogg"), L("p1_monster_03.ogg"), L("p2_grunt_06.ogg")] + seg("monsters-snarls-3.ogg", hi=1.5)[:2]
human_attack = [L("p1_grunt_04.ogg"), L("p1_grunt_05.ogg"), L("p2_monster_08.ogg"), L("p2_monster_10.ogg"), L("p1_roar_03.ogg"), L("p2_attack_01.ogg")]
human_hurt = [L("p1_hurt_01.ogg"), L("p1_hurt_02.ogg"), sp(L("p1_hurt_03.ogg"), 1.0), L("p1_hurt_05.ogg")]
human_die = [L("p2_die_01.ogg"), L("p2_die_02.ogg"), L("p2_die_04.ogg"), L("p2_die_03.ogg")]
put("mv_humanoid_alert", human_alert); put("mv_humanoid_attack", human_attack); put("mv_humanoid_hurt", human_hurt); put("mv_humanoid_die", human_die)

weaver_alert = [L("p1_alien_01.ogg"), L("p1_alien_02.ogg"), L("p1_alien_03.ogg"), L("p1_ooh.ogg"), L("p1_weird_01.ogg")]
weaver_attack = [L("p1_alien_04.ogg"), L("p1_weird_02.ogg"), L("p1_alien_06.ogg"), L("p2_alien_07.ogg")]
weaver_hurt = [L("p1_alien_05.ogg"), L("p1_weird_03.ogg"), L("p2_alien_08.ogg"), L("p2_alien_09.ogg")]
weaver_die = [sp(L("p2_alien_10.ogg"), 0.9), sp(L("p2_alien_11.ogg"), 0.85), sp(L("p2_alien_12.ogg"), 0.85), sp(L("p1_weird_04.ogg"), 1.0)]
put("mv_weaver_alert", weaver_alert); put("mv_weaver_attack", weaver_attack); put("mv_weaver_hurt", weaver_hurt); put("mv_weaver_die", weaver_die)

bug_alert = [L("p1_bug_01.ogg"), L("p1_bug_02.ogg"), L("p2_bug_05.ogg"), L("p2_bug_06.ogg")]
bug_attack = [L("p1_bug_03.ogg"), L("p1_bug_04.ogg"), L("p2_bug_07.ogg"), L("p2_bug_08.ogg")]
bug_hurt = [L("p2_bug_09.ogg"), L("p2_bug_10.ogg"), L("p2_bug_11.ogg")]
bug_die = [L("p2_bug_12.ogg"), L("p2_bug_13.ogg"), L("w_slime_04.ogg"), L("p2_slime_02.ogg")]
put("mv_bug_alert", bug_alert); put("mv_bug_attack", bug_attack); put("mv_bug_hurt", bug_hurt); put("mv_bug_die", bug_die)

# ---------------------------------------------------------------- boss moves (the moment a hazard turns dangerous)
stomp = L("p2_stomp_01.ogg"); mech = L("stomp.ogg")
def hit(n): return L(f"bfh1_hit_{n:02d}.ogg")
def rk(n): return L(f"bfh1_rock_{n}.ogg")
def sw(n): return L(f"swish-{n}.wav")

# a heavy body hits wet ground: the eel's head slamming the deck, the hammer coming down. Low thud under a crack, then water thrown up.
put("hz_slam_heavy", [mix([(sp(stomp, 0.8), 1.0, 0), (sp(hit(h), 0.6), 0.8, 0.0), (lowpass(sp(L(f"w_splash_{s}.ogg"), 0.85), 4), 0.55, 0.05)], 1.4) for h, s in ((3, "04"), (5, "07"), (8, "11"))])
# rock: the Grinder's body, a falling slab. Rubble over a deep thump.
put("hz_slam_rock", [mix([(sp(stomp, 0.7), 1.0, 0), (sp(rk(f"falling_0{a}"), 0.8), 0.7, 0.04), (sp(rk("breaking_01"), 0.9), 0.4, 0.1)], 1.5) for a in (1, 3, 8)])
# dull: bone and flesh landing on the ground (Gaunt's bursts, the Preacher's pulse).
put("hz_slam_dull", [mix([(sp(mech, 0.85), 1.0, 0), (sp(hit(h), 0.7), 0.7, 0.0)], 0.9) for h in (3, 8, 11)])
# a wet burst: the Orderly's web, slime splitting.
put("hz_squelch", [mix([(L("w_slime_03.ogg"), 1.0, 0), (L("p2_slime_01.ogg"), 0.6, 0.03)], 0.8), mix([(L("w_slime_04.ogg"), 1.0, 0), (L("p2_slime_04.ogg"), 0.6, 0.03)], 0.8), mix([(L("p2_slime_05.ogg"), 1.0, 0)], 0.7)])
# a big splash: the Ferryman, the deep pools.
put("hz_splash", [sp(L(f"w_splash_{s}.ogg"), 0.8) for s in ("04", "05", "07", "11")])
# a lash or a swipe, the long thin shapes: tail, scythe line, hammer swing. Whoosh with weight.
put("hz_lash", [mix([(sp(sw(n), 0.85), 1.0, 0), (lowpass(sp(sw(n), 0.5), 6), 0.5, 0.0)], 0.8) for n in (3, 8, 11)])
# a body rushing through water: the eel's serpentine band, the Ferryman's tide.
put("hz_water_rush", [mix([(lowpass(sp(L("w_splash_05.ogg"), 0.8), 3), 1.0, 0), (sp(sw(12), 0.6), 0.5, 0.05)], 1.4), mix([(lowpass(sp(L("w_splash_11.ogg"), 0.75), 3), 1.0, 0), (sp(sw(13), 0.6), 0.5, 0.05)], 1.4)])
# a shockwave ring: a deep boom and falling dust.
put("hz_boom", [mix([(lowpass(sp(stomp, 0.55), 5), 1.0, 0), (lowpass(sp(rk("breaking_03"), 0.55), 5), 0.7, 0.02), (sp(rk("falling_01"), 0.8), 0.35, 0.12)], 1.8), mix([(lowpass(sp(mech, 0.5), 5), 1.0, 0), (lowpass(sp(rk("breaking_02"), 0.5), 5), 0.7, 0.02)], 1.8)])
# a cone: breath, spit, a spray.
put("hz_breath", [mix([(lowpass(sp(sw(5), 0.7), 3), 0.8, 0), (L("p1_breath.ogg"), 0.6, 0)], 1.0), mix([(L("p1_spit_01.ogg"), 1.0, 0), (lowpass(sp(sw(6), 0.8), 4), 0.5, 0)], 0.9), mix([(L("p1_spit_02.ogg"), 1.0, 0), (lowpass(sp(sw(6), 0.7), 4), 0.5, 0)], 0.9)])
# a spin: a heavy whoosh that sweeps.
put("hz_whoosh_heavy", [mix([(sp(sw(12), 0.6), 1.0, 0), (lowpass(sp(sw(13), 0.45), 6), 0.6, 0.0)], 1.2), mix([(sp(sw(13), 0.6), 1.0, 0), (lowpass(sp(sw(11), 0.45), 6), 0.6, 0.0)], 1.2)])
# a charge: three heavy footfalls running at you.
put("hz_charge", [mix([(sp(stomp, 0.9), 1.0, 0.0), (sp(stomp, 0.85), 0.9, 0.16), (sp(stomp, 0.8), 0.8, 0.32), (sp(L("p1_roar_02.ogg"), 0.8), 0.5, 0.0)], 1.2)])
# an eruption out of the ground: rock breaking, earth falling.
put("hz_burst", [mix([(sp(rk("breaking_01"), 0.8), 1.0, 0), (sp(rk("falling_08"), 0.8), 0.6, 0.08), (lowpass(sp(stomp, 0.7), 5), 0.7, 0)], 1.6), mix([(sp(rk("breaking_02"), 0.8), 1.0, 0), (sp(rk("falling_03"), 0.8), 0.6, 0.08), (lowpass(sp(stomp, 0.7), 5), 0.7, 0)], 1.6)])
# gas venting.
put("hz_hiss", [mix([(lowpass(sp(sw(5), 0.6), 3), 0.9, 0), (L("p1_breath.ogg"), 0.5, 0.0)], 1.2)])
