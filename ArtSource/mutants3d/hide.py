"""What the painters of the four-legged ones share, on top of texels.py: where each texel is (at the size the body was drawn), flat tones with hard edges, raw patches, teeth, mud."""
from texels import *
K = float(z['k']) if 'k' in z else 1.; p = p / K; P = part[f[T]]; x, y, h = p.T; n1, n2, n3, n4 = lumps(p, 5.), lumps(p + 40, 2.1), lumps(p + 9, 1.05), lumps(p + 70, .6)
LEGS = ('FL', 'FR', 'HL', 'HR'); head = np.isin(P, ('head', 'jaw')).all(1); leg = np.array([all(q[:2] in LEGS for q in a) for a in P]); front = leg & np.array([a[0][0] == 'F' for a in P]); tail = np.char.startswith(P, 'tail').any(1); trunk = ~(head | leg | tail); jaw = (P == 'jaw').sum(1) > 1
has = lambda key: (w * z[key][f[T]]).sum(1); mix = lambda a, b, k: a * (1 - np.reshape(k, (-1, 1))) + np.asarray(b, float) * np.reshape(k, (-1, 1)); edge = lambda a, w_: np.clip(1 - np.abs(a) / w_, 0, 1); step3 = lambda q, ramp, at: np.array(ramp, float)[np.searchsorted(at, q)]
HO, HA, JO, OPEN = z['head'][:3] / K, z['head'][3], z['head'][4:6] / K, z['head'][6]; e = p - HO; hx_ = e[:, 0] * math.cos(HA) + e[:, 2] * math.sin(HA); hh = -e[:, 0] * math.sin(HA) + e[:, 2] * math.cos(HA); jx, jh = hx_ - JO[0], hh - JO[1]; jx, jh = jx * math.cos(OPEN) + jh * math.sin(OPEN) + JO[0], -jx * math.sin(OPEN) + jh * math.cos(OPEN) + JO[1]          # along the head and up from the mouth line; the same for the jaw
def patch(c, r, side):
    """How far a texel is from a raw patch (below 1: in it): middle (x, h), its two radii, on which side of him."""
    return np.where((np.sign(y) == side) & ~head, np.sqrt(((x - c[0]) / r[0]) ** 2 + ((h - c[1]) / r[1]) ** 2) + .24 * n1 + .20 * n2, 9)
def flesh(C, places, rim, deep, wet):
    """Skin gone: a black torn rim, dark meat, and lighter wet strings in it."""
    raw = np.minimum.reduce([patch(*a) for a in spots(places)]) + .26 * n3 + .10 * n4; q = raw < 1.08; C[q] = rim; q = raw < .90; C[q] = deep; q = (raw < .74) & (lumps(p * (1.4, 1, .55) + 60, 1.7) > .10); C[q] = wet; return raw
def mouth(C, lip0, lip1, up_h, lo_h, gum, tooth, throat, tongue, size=.92):
    """Gums and teeth along both lips from lip0 to lip1, a dark throat, a tongue. up_h, lo_h: (from, to) heights of the two bands off the mouth line."""
    inn = has('inner'); inside = z['inner'][f[T]].any(1); far = np.linalg.norm(p - z['throat'] / K, axis=1); al = np.where(jaw, jx, hx_); t = np.where(jaw, jh, hh); up = head & ~jaw & (hx_ > lip0) & (hx_ < lip1) & (hh < up_h[1]) & (hh > up_h[0]); lo = head & jaw & (jx > lip0) & (jx < lip1) & (jh > lo_h[0]) & (jh < lo_h[1]); row = (up | lo) & ~inside; rim_ = inside & (inn < .34); point = np.clip(np.where(jaw, (jh - lo_h[0]) / (lo_h[1] - lo_h[0]), (up_h[1] - hh) / (up_h[1] - up_h[0])), 0, 1)
    C[inside] = np.array(throat, float) * (.35 + .65 * np.clip((far - 1.) / 4, 0, 1))[inside, None]; q = inside & jaw & (np.abs(y) < 1.1) & (far > 1.4); C[q] = tongue; q = row | rim_; C[q] = gum; cell = al / size + np.where(jaw, .5, 0); at = np.abs(cell % 1 - .5); q = (row & (at < .42 * (1 - .60 * point))) | (rim_ & (at < .34)); C[q] = tooth; return row | inside
def mud(C, top, tone, on, k=.8): m = np.clip((top + 1.1 * n2 + .8 * n3 - h) / (top * .7), 0, 1) * k * on; return mix(C, np.array(tone, float) * (.72 + .22 * n2 + .08 * n3)[:, None] * (.5 + .5 * ao[:, None]), m)
def claws(C, colour, dark, reach):
    """Claws at the front of each foot, with a dark cleft between two toes. reach: how far ahead of the paw's middle they begin."""
    foot = np.array([all(q[2:] == '3' for q in a) for a in P]) & leg; c = {k: z['J_' + k][3] / K for k in LEGS}; at = np.array([c[a[0][:2]] if a[0][:2] in c else (0, 0, 0) for a in P]); fx, fy = x - at[:, 0], np.abs(y - at[:, 1]); q = foot & (fx > .2) & (np.minimum(fy, np.abs(fy - reach * .58)) < .24); C[q] = dark; q = foot & (fx > reach) & (h < reach * .55) & (np.minimum(fy, np.abs(fy - reach * .58)) >= .24); C[q] = colour
