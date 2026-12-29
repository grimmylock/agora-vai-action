"""Wider than he was built: legs, shoulder blades and hips moved apart sideways, their thickness kept; the neck and head left alone."""
import numpy as np
APART = 1.4
def spread(p):
    p = np.array(p, float); one = p.ndim == 1; p = np.atleast_2d(p).copy(); y = np.abs(p[:, 1]); s = np.clip((y - 1.0) / 2.4, 0, 1); s = s * s * (3 - 2 * s); f = np.where(p[:, 2] < 8, 1, 1 - np.clip((p[:, 0] - 8.6) / 2.6, 0, 1)) * np.clip((p[:, 0] + 19) / 4, 0, 1); p[:, 1] += np.sign(p[:, 1]) * APART * s * f; return p[0] if one else p
