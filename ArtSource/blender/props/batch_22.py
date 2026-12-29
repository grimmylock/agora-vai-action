"""Batch 22, drawn outside the atlas: the bonfire, six frames (Resources/Sprites/bonfire_strip.png, 16 x 24 map px a frame, foot at 7.5, 1). The sparks stay the game's own pixels."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
STRIP = np.array(Image.open(f'{REPO}/Assets/Resources/Sprites/bonfire_strip.png').convert('RGBA')); _today = today
def today(n): return STRIP[:, int(n[-1]) * 16:int(n[-1]) * 16 + 16] if n.startswith('p_bonfire_') else _today(n)
META.update({f'p_bonfire_{k}': [0, 0, 16, 24, 7, 22, 0, 0, 0, 0, 0, 1] for k in range(6)})
def bonfire(x0, x1, y, hi, v):
    m = SIDEW + 7.5; cy = y + 3.4; g = random.Random(3); part(); lathe(m, cy, 0, [(6, 0), (0, .3)], hx('2a2522'), 16, .6)      # stones and logs are the same in every frame; only the fire moves
    for k in range(10): a = math.tau * k / 10; part(); rnd.seed(k); chunk(m + math.cos(a) * 6, cy + math.sin(a) * 3.4, 0, 3.2, 2.4, 2.2, rgb('7d7c74', '6f6e67', '8a897f'))
    for a in (.3, 1.3, 2.2, 2.9): part(); rnd.seed(int(a * 10)); rod((m - 4.6 * math.cos(a), cy - 2.6 * math.sin(a), .8), (m + 1.2 * math.cos(a), cy + .8 * math.sin(a), 6), .9, rgb('3a2c24', '4a3424', '241c18'), 7)
    ph = math.tau * v / 6
    for a, b, r, h, c, q in ((0, 1.4, 3.6, 14, 'b83c12', 0), (-2.2, .9, 2.2, 9, 'c84a16', 2.1), (2.3, .9, 2, 8.2, 'c84a16', 4), (.2, -.6, 2.7, 10.4, 'f0781e', 1), (-.2, -2.2, 1.9, 7.4, 'ffc840', 3), (0, -3.4, 1.1, 4.2, 'fff0b8', 5)):
        hh = h * (1 + .16 * math.sin(ph + q)); sway = .9 * math.sin(ph * 1 + q + 1); part(True); lathe(m + a, cy + b, 1.2, [(0, 0), (r, hh * .16), (r * .92, hh * .34), (r * .5, hh * .66), (0, hh)], lambda i, k, c=c: hx(c), 9, .7, abs(sway) * .16, 0 if sway > 0 else math.pi, False)
SPEC = dict(bonfire=bonfire)
if __name__ == '__main__': batch(22, 'Bonfire, six frames', SPEC, verdicts(22), zoom=5)
