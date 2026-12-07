"""Blight Brute death on Yan's own dead pose (2026-12-06), same recipe as make_prowler_death_pair.py: zero credits, nothing redrawn.
His image (ArtSource/refs/brute/yan_dead_pose_gemini.jpg, 2048x2048, white background) is a 100x100 grid (20.48 px a block, origin 0, measured), snapped to the stand sprite's colours.
Four cells: the stand sprite; hit and buckling; his pose 3 px up and tipped 7 degrees, no ground blood; his pose. Writes anim/blight_brute_fall.bytes and anim/blight_brute_corpse.bytes."""
import os, sys
import numpy as np
from PIL import Image
sys.path.insert(0, os.path.dirname(__file__))
import make_prowler_death_pair as pdp
pdp.SRC = np.asarray(Image.open(os.path.join(pdp.ROOT, 'ArtSource/refs/brute/yan_dead_pose_gemini.jpg')).convert('RGB')).astype(float)
pdp.JOBS['blight_brute'] = ((0, 2048), 20.48, 0.0, 0.0)
os.makedirs(pdp.V2, exist_ok=True)
EYES = [(74, 37), (74, 38), (75, 38), (77, 43), (77, 44), (77, 45)]
_snap = pdp.snap_pose
def snap_clean(key, stand):                      # white pockets between spikes / under a foot are background the edge flood could not reach
    pose, own = _snap(key, stand); px = pose.load()
    for y in range(pose.height):
        for x in range(pose.width):
            r, g, b, a = px[x, y]
            if a and min(r, g, b) > 235: px[x, y] = (0, 0, 0, 0)
    for x, y in EYES: px[x, y] = (7, 6, 4, 255)     # Yan, 2026-12-06: "edit its eyes in the death pose, color them black like the initial sprite" (the only redrawn pixels)
    return pose, [o for o in own if min(o) <= 235]
pdp.snap_pose = snap_clean
pdp.build('blight_brute')
