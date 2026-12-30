"""The approved Pallid Prowler (body.py, paint.py) made ready to be posed live: the same corners and paint; only the back third is named `hind`, so the spine can bend at the loin, and the points it turns about are written down.
python3 bend.py <painted.npz> <out.npz>      then: python3 ../export_prowler.py <out.npz> pallid_skin.png pallid_prowler"""
import sys
import numpy as np
z = dict(np.load(sys.argv[1])); x = z['v'][:, 0]; t = z['part'] == 'trunk'; z['part'] = z['part'].astype('U8'); z['part'][t & (x < -6.5)] = 'hind'; z['hinge'] = z['hinge'] | (t & (np.abs(x + 5.6) < .05))
z.update(k=1., moves=z['part'] == 'jaw', J_spine=np.array([(-1., 0, 16.4), (9.6, 0, 14.2), (-5.6, 0, 18.6)]), J_tail=np.array([(-13.0, 0, 16.8), (-15.5, 0, 14.8), (-17.2, 0, 11.4), (-18.7, 0, 7.8)])); np.savez(sys.argv[2], **z)
