# A boss's breather (2026-12-11, Yan: show it, don't caption it): a heavy rasping wheeze as he sinks (two laboured breaths out, a catch between), and a sharp rising inhale for 0.45 s before he moves again.
# Synthesised: filtered noise through a chest/throat resonance with a rough flutter. -> Assets/Resources/Audio/boss_wheeze.wav, boss_inhale.wav.   python3 ArtSource/audio/boss_breath.py
import numpy as np, wave, os
from scipy import signal
SR = 44100
def bp(x, lo, hi, o=2): b, a = signal.butter(o, [lo / (SR / 2), min(hi / (SR / 2), .99)], "band"); return signal.lfilter(b, a, x)
def lp(x, f, o=2): b, a = signal.butter(o, min(f / (SR / 2), .99), "low"); return signal.lfilter(b, a, x)
def breath(rs, dur, lo, hi, rasp):
    n = int(SR * dur); t = np.arange(n) / SR; u = t / dur; nz = rs.randn(n)
    body = bp(nz, lo, hi) + 0.5 * bp(nz, 180, 420) * 0.6                              # air plus a chesty low band
    flutter = 1 + rasp * np.sin(2 * np.pi * (38 + 10 * u) * t + 3 * lp(rs.randn(n), 30, 1))   # the rattle of a wet airway
    return body * flutter, u
def wheeze(seed=5):
    rs = np.random.RandomState(seed); parts = []
    for d, g in ((1.25, 1.0), (0.2, 0.0), (1.0, 0.8)):
        if g == 0: parts.append(np.zeros(int(SR * d))); continue
        y, u = breath(rs, d, 500, 2600, 0.5); env = np.sin(np.pi * u) ** 1.6 * (1 - 0.35 * u); parts.append(np.tanh(2.2 * y / np.abs(y).max() * env) * g)
    y = np.concatenate(parts); y = lp(y, 5200); return y / np.abs(y).max() * 0.8
def inhale(seed=9):
    rs = np.random.RandomState(seed); n = int(SR * 0.45); t = np.arange(n) / SR; u = t / 0.45; nz = rs.randn(n)
    y = np.zeros(n); k = 6                                                            # a rising whistle-hiss: the pass band climbs as the throat narrows
    for i in range(k):
        a, b = int(n * i / k), int(n * (i + 1) / k); c = 700 + 2600 * (i / k) ** 1.4; y[a:b] = bp(nz[a:b], c * 0.7, c * 1.5)
    y = np.tanh(1.8 * y / np.abs(y).max() * (u ** 1.3) * np.clip((1 - u) * 14, 0, 1)); return y / np.abs(y).max() * 0.85
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Audio')
for name, y in (("boss_wheeze", wheeze()), ("boss_inhale", inhale())):
    with wave.open(os.path.join(out, name + '.wav'), 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((y * 32767).astype('<i2').tobytes())
    print(name, round(len(y) / SR, 2), 's')
