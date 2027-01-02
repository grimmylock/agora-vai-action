"""Her proportions, after Yan's frames (2027-01-02: "looks like a toy": the first head was as wide as her chest). The clay is worked at a handy size; this draws it out to hers: a long narrow skull, thin arms with long forearms. On clay units, both ways."""
import numpy as np
def warp(what, v, back=False):
    v = np.array(v, float)
    if what == 'head':
        o, s = np.array((-.25, 0, 15.6)), np.array((.80, .68, .94)); return (v - o) / s + o if back else (v - o) * s + o
    if what == 'arm':
        X, Y = (-5, 2.3, 5.5, 20), (-5, 2.5, 6.6, 21.1); x = np.interp(v[:, 0], Y if back else X, X if back else Y); raw = x if back else v[:, 0]; s = np.interp(raw, (0, 5.0, 5.9), (.74, .74, 1)); v[:, 0] = x; v[:, 1:] = v[:, 1:] / s[:, None] if back else v[:, 1:] * s[:, None]
    return v
