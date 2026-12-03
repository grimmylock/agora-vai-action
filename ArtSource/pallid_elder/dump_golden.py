import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import rig as R, make_walk as W
cases = []
for i in range(40):
    prm = W.pose(i / 40.0); M = R.fk(prm)
    cases.append(dict(params={k: list(v) for k, v in prm.items()}, matrices={n: [float(M[n][0, 0]), float(M[n][0, 1]), float(M[n][0, 2]), float(M[n][1, 0]), float(M[n][1, 1]), float(M[n][1, 2])] for n in R.ORDER}))
json.dump(dict(rig=os.path.join(R.HERE, 'rig', 'pallid_elder.rig.json'), cases=cases), open(sys.argv[1], 'w'))
