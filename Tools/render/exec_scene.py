"""2026-12-02: the three executions drawn from the harness's real pose numbers (`dotnet /tmp/test.dll execframes exec.json`: ExecPose + HeldPoseMath.MeleeFrame), with the game's own sprites
(armour atlas, the pose sprites, the weapons, the gloves) the way HeldWeaponView draws them. A Python RE-DRAW - not Unity: it shows the poses and the timing, not the real draw order, sorting or lighting.
Usage: python3 Tools/render/exec_scene.py exec.json out_dir  -> exec_<kind>.gif, exec_<kind>_sheet.png, exec_all.gif"""
import json, math, os, sys, random
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from melee_scene import hexc, big_glove, glove, paste

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SPR = os.path.join(ROOT, "Assets/Resources/Sprites")
S = 8; BG = (58, 54, 42, 255); W, H = 40, 24            # character px
NAMES = {"slash": "1  BLADE: the neck slash (perfect parry, target under 50% HP)", "crush": "2  BLUNT: the knee, then the head (perfect parry, target under 50% HP)",
         "steal_blade": "3  UNARMED: catch the arm, take the blade, into the chest", "steal_blunt": "3  UNARMED: catch the arm, take the weapon, over the head"}

def main(src, out):
    d = json.load(open(src)); os.makedirs(out, exist_ok=True)
    atlas = Image.open(os.path.join(SPR, "armor_atlas.png")).convert("RGBA")
    ai, acuff, aglove, ri, rcuff, rglove = d["armor"]
    poses = {}
    def cell(sheet, i): return sheet.crop(((i % 16) * 16, (i // 16) * 16, (i % 16) * 16 + 16, (i // 16) * 16 + 16))
    def body(idx, key):
        if key in (None, "", "null"): return cell(atlas, idx)
        if key not in poses:
            fp = os.path.join(SPR, f"armor_pose_{key}.png")
            poses[key] = Image.open(fp).convert("RGBA") if os.path.exists(fp) else None
        return cell(poses[key], idx) if poses[key] is not None else cell(atlas, idx)
    wimg = lambda k: Image.open(os.path.join(SPR, f"Weapons/weapon_{k}.png")).convert("RGBA")
    font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 15); small = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 12)
    gy, gp = (acuff, aglove), (rcuff, rglove)
    rnd = random.Random(7)
    sheets = []; all_frames = []
    for kind, c in d.items():
        if kind == "armor": continue
        cut, death, total = c["timing"]; wE, wV = wimg(c["exec"]), wimg(c["vic"]); gE, gV = tuple(c["grip"]), tuple(c["gripv"])
        ex, vx = 9.0, 9.0 + 13.6                                  # char px: the executor's cell left edge, the victim's (0.85 tiles apart)
        frames = []; drops = []
        for fr in c["frames"]:
            t = fr["t"]; img = Image.new("RGBA", (W * S, H * S), BG)
            def unit(cellx, f, idx, cl, wimg_, grip, show_w, left_override=None, split=False, shove=0.0, dead=False, blade=None):
                gx, gyy, gdeg, hx, hy, sx, sy, hdeg, lean, left, key, sup, hide, length = f
                left = bool(left)
                b = body(idx, key if key != "None" else None)
                if left and (key in (None, "", "None")): b = b.transpose(Image.FLIP_LEFT_RIGHT)
                u = Image.new("RGBA", (16 * S * 3, 16 * S * 3)); ub = 16 * S
                bs = b.resize((16 * S, 16 * S), Image.NEAREST)
                if split:                                         # the head (rows 0-6) shoved back and up, the body (rows 7+), the blade between them
                    head = bs.crop((0, 0, 16 * S, 7 * S)); low = bs.crop((0, 7 * S, 16 * S, 16 * S))
                    u.alpha_composite(low, (ub, ub + 7 * S))
                    if show_w and not hide: paste(u, wimg_, grip, (ub + gx * S, ub + gyy * S), gdeg, flip=left)
                    if blade is not None: bw, bgrip, bf = blade; paste(u, bw, bgrip, (ub + (bf[0] + (ex - vx)) * S, ub + bf[1] * S), bf[2], flip=bool(bf[9]))   # the executor's blade, drawn BETWEEN the body and the head (the game draws a copy of it inside the victim's sorting group)
                    sgn = 1 if not left else -1
                    u.alpha_composite(head, (ub + round(-sgn * shove * 0.7 * S), ub - round(shove * 0.5 * S)))
                else:
                    u.alpha_composite(bs, (ub, ub))
                    if show_w and not hide: paste(u, wimg_, grip, (ub + gx * S, ub + gyy * S), gdeg, flip=left)
                gl = big_glove(*cl); gl = gl.transpose(Image.FLIP_LEFT_RIGHT) if left else gl
                u.alpha_composite(gl.resize((5 * S, 4 * S), Image.NEAREST), (round(ub + hx * S - 2.5 * S), round(ub + hy * S - 2 * S)))
                if sup:
                    g2 = glove(*cl).resize((4 * S, 3 * S), Image.NEAREST); u.alpha_composite(g2, (round(ub + sx * S - 2 * S), round(ub + sy * S - 1.5 * S)))
                u = u.rotate(lean, center=(ub + 8 * S, ub + 8 * S), resample=Image.NEAREST)
                return u, ub
            alive = t < death
            wex = fr["wex"] == 1
            split_now = alive and bool(fr["split"])
            ue, ube = unit(ex, fr["e"], ai, gy, wE, gE, not split_now, split=False)
            if alive:
                show_vw = not (kind.startswith("steal") and wex)
                uv, ubv = unit(vx, fr["v"], ri, gp, wV, gV, show_vw, split=bool(fr["split"]), shove=fr["shove"], blade=(wE, gE, fr["e"]) if fr["split"] and not fr["e"][12] else None)
                vpos = (vx, 4.0)
            else:                                                    # lying where he fell (the real game plays the ragdoll here)
                fall = min(1.0, (t - death) / 0.25); lb = body(ri, None).transpose(Image.FLIP_LEFT_RIGHT).rotate(90 * fall, expand=True, resample=Image.NEAREST)
                uv = None; vpos = (vx, 4.0)
            img.alpha_composite(ue, (round(ex * S - ube), round(4.0 * S - ube)))
            if uv is not None: img.alpha_composite(uv, (round(vpos[0] * S - ubv), round(4.0 * S - ubv)))
            else:
                lb2 = lb.resize((lb.width * S, lb.height * S), Image.NEAREST); img.alpha_composite(lb2, (round(vx * S + 2 * S), round(4.0 * S + (16 - lb.height) * S + 0 * S)))
            # blood: a gush down the front for the slash, a puff at each blow (crush: knee, then head; steal: the chest/head), drops that fall
            def burst(x, y, n, spread=10, vy=(-8, 3)):
                for _ in range(n): drops.append([t, x + rnd.uniform(-1, 1), y, rnd.uniform(-spread, spread) * 0.25, rnd.uniform(*vy)])
            if fr["gush"] and int(round(t * 60)) % 4 == 0: burst(vx + 7, 4 + 6.5, 3, 6, (0, 4))
            if kind == "crush" and abs(t - cut) < 0.009: burst(vx + 6, 4 + 13, 6)
            if abs(t - death) < 0.009: burst(vx + 7, 4 + (4 if kind in ("crush", "steal_blunt") else 8), 14)
            dr = ImageDraw.Draw(img)
            for dpt in drops:
                age = t - dpt[0]
                if 0 <= age < 0.9:
                    px = dpt[1] + dpt[3] * age; py = dpt[2] + dpt[4] * age + 30 * age * age
                    if py < 4 + 16.5: dr.rectangle([px * S, py * S, px * S + S - 1, py * S + S - 1], fill=(150, 18, 24, 255))
            ph = "wind-up" if t < cut - 0.05 else "the blow" if t < death else "he is down" if t < total else "recover"
            dr.text((8, 6), NAMES[kind], font=font, fill=(235, 235, 235)); dr.text((8, H * S - 22), f"{t:4.2f} s   {ph}   HALF SPEED   (Python re-draw of the real pose numbers - not Unity)", font=small, fill=(200, 200, 190))
            frames.append(img)
        durs = [900] + [33] * (len(frames) - 2) + [1200]          # 60 fps frames shown 33 ms each = half speed; a pause on the first and last
        frames[0].save(os.path.join(out, f"exec_{kind}.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0, disposal=2)
        ts = [fr["t"] for fr in c["frames"]]; near = lambda x: frames[min(range(len(ts)), key=lambda j: abs(ts[j] - x))]
        n = len(frames); picks = [near(x) for x in ([0.0, cut * 0.6, cut - 0.03, cut + 0.03, cut + 0.14, death - 0.02, death + 0.12, total])]
        w, h = picks[0].size; sw, sh = w // 2, h // 2; sheet = Image.new("RGBA", (4 * sw + 50, 2 * sh + 30), (27, 29, 31, 255))
        for k, fr in enumerate(picks): sheet.alpha_composite(fr.resize((sw, sh), Image.NEAREST), (10 + (k % 4) * (sw + 10), 10 + (k // 4) * (sh + 10)))
        sheet.convert("RGB").save(os.path.join(out, f"exec_{kind}_sheet.png")); sheets.append(kind); all_frames += frames
    all_frames[0].save(os.path.join(out, "exec_all.gif"), save_all=True, append_images=all_frames[1:], duration=33, loop=0, disposal=2) if len(all_frames) < 900 else None
    print("execution scenes ->", out, sheets)

if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
