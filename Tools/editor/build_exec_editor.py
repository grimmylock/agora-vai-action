#!/usr/bin/env python3
"""Builds Tools/editor/exec_editor.html: the execution viewer / editor (a single file: open it in a browser, no server, no install).
  python3 Tools/editor/build_exec_editor.py
It embeds Assets/Resources/Data/executions.json (the poses the game plays), exec_eval.js (the port of the pose maths, tested against the game by test_exec_eval.js), the real armour atlas, the body-pose
sheets and the weapon sprites. Re-run it after the data or the sprites change."""
import base64, glob, io, json, os, re
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
SPR = os.path.join(ROOT, "Assets/Resources/Sprites")
b64 = lambda path: base64.b64encode(open(path, "rb").read()).decode()
sprites = {"atlas": b64(os.path.join(SPR, "armor_atlas.png")), "poses": {}, "weapons": {}}
for p in sorted(glob.glob(os.path.join(SPR, "armor_pose_*.png"))):
    name = os.path.basename(p)[len("armor_pose_"):-4]
    if name.endswith("_x2"): continue
    sprites["poses"][name] = b64(p)
WEAPONS = {"HuntingKnife": {"style": "knife", "grip": [5.5, 4.5]}, "TacticalHatchet": {"style": "chop", "grip": [10, 7]}, "WoodenBaseballBat": {"style": "heavy", "grip": [5, 7.5]}}   # grips: WeaponArt.GripOf, styles: HeldPoseMath.StyleOf
for k, v in WEAPONS.items(): sprites["weapons"][k] = dict(v, img=b64(os.path.join(SPR, "Weapons", f"weapon_{k}.png")))
idx = open(os.path.join(ROOT, "Assets/Scripts/GameData/SpriteAtlasIndex.cs"), encoding="utf8").read()
arr = lambda n: re.findall(r'"([^"]*)"', re.search(r"public static readonly string\[\] " + n + r"\s*=\s*\{(.*?)\};", idx, re.S).group(1))
names, cuffs, gloves = arr("Armor"), arr("ArmorCuff"), arr("ArmorGlove")
armors = [{"name": n, "i": i, "cuff": c, "glove": g} for i, (n, c, g) in enumerate(zip(names, cuffs, gloves))]
data = open(os.path.join(ROOT, "Assets/Resources/Data/executions.json"), encoding="utf8").read()
evalj = open(os.path.join(ROOT, "Tools/editor/exec_eval.js"), encoding="utf8").read()
tpl = open(os.path.join(ROOT, "Tools/editor/exec_editor.template.html"), encoding="utf8").read()
html = tpl.replace("__EXEC_EVAL__", evalj).replace("__EXEC_DATA__", data).replace("__SPRITES__", json.dumps(sprites)).replace("__ARMORS__", json.dumps(armors))
open(os.path.join(ROOT, "Tools/editor/exec_editor.html"), "w", encoding="utf8").write(html)
print("exec_editor.html:", len(html) // 1024, "KB,", len(sprites["poses"]), "pose sheets,", len(armors), "armours")
