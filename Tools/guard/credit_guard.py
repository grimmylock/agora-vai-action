#!/usr/bin/env python3
"""Credit guard for generated art (Yan, 2026-11-30: "create some sort of fail-safe for sprite creating using credits ... wasting them on stuff like that is problematic").
Pixel Lab / SpriteCook generations are limited and paid for. Rules enforced here (used by Tools/props/addprop.py; the PreToolUse hook in .claude/settings.json asks Yan before any MCP generation call
or any command that spends):
  1. PEOPLE ARE NEVER GENERATED. Humans in this game are the unit sprites wearing armour (HumanEnemy + ArmorDatabase: a dead scientist is a HumanEnemy with Hp 0 in a Lab Coat, like the drowned crewman on the
     eel's slab). A description that mentions a person, body, corpse, soldier, scientist, crew, etc. is refused.
  2. At most PER_CALL_MAX generations in one call, SESSION_CAP in the ledger's last 12 hours, and never below RESERVE generations left in the account.
  3. Every spend is appended to ArtSource/credit_ledger.jsonl (what, how many, when).
Overrides exist (environment CREDIT_OVERRIDE=1 / CREDIT_ALLOW_HUMAN=1) for Yan to name; Claude must not set them on its own.
CLI: python3 Tools/guard/credit_guard.py status"""
import os, re, sys, json, time
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
LEDGER = os.path.join(ROOT, "ArtSource", "credit_ledger.jsonl")
PER_CALL_MAX, SESSION_CAP, RESERVE, WINDOW_H = 10.0, 40.0, 500.0, 12
HUMAN = re.compile(r"\b(scientists?|researchers?|technicians?|doctors?|nurses?|soldiers?|guards?|raiders?|stalkers?|survivors?|people|person|human|man|men|woman|women|boy|girl|child|npc|character|crew(man|men)?|worker|body|bodies|corpse|cadaver|dead (man|woman|body)|lab ?coat|armou?r(ed)?|zombie|husk)\b", re.I)
def spent_recently():
    if not os.path.exists(LEDGER): return 0.0
    cut = time.time() - WINDOW_H * 3600; t = 0.0
    for ln in open(LEDGER, encoding="utf8"):
        try: e = json.loads(ln)
        except Exception: continue
        if e.get("t", 0) >= cut: t += float(e.get("generations", 0))
    return t
def balance():
    try:
        sys.path.insert(0, os.path.join(ROOT, "ArtSource")); import pixellab_auth, urllib.request
        req = urllib.request.Request("https://api.pixellab.ai/v2/balance", headers=pixellab_auth.HEADERS)
        return float(json.load(urllib.request.urlopen(req, timeout=20))["subscription"]["generations"])
    except Exception: return None
def check(service, purpose, description, estimate):
    """Raises SystemExit with the reason if the spend must not happen."""
    if HUMAN.search(purpose + " " + description) and not os.environ.get("CREDIT_ALLOW_HUMAN"):
        m = HUMAN.search(purpose + " " + description).group(0)
        raise SystemExit(f"CREDIT GUARD: refused ('{m}'). People are not generated: use the unit sprites wearing armour (HumanEnemy + ArmorDatabase; a dead scientist is a HumanEnemy with Hp 0 in a Lab Coat). Nothing was spent.")
    if os.environ.get("CREDIT_OVERRIDE"): return
    if estimate > PER_CALL_MAX: raise SystemExit(f"CREDIT GUARD: refused: {estimate:.0f} generations in one call (limit {PER_CALL_MAX:.0f}). Ask Yan, then CREDIT_OVERRIDE=1.")
    sp = spent_recently()
    if sp + estimate > SESSION_CAP: raise SystemExit(f"CREDIT GUARD: refused: {sp:.0f} generations already spent in the last {WINDOW_H} h (cap {SESSION_CAP:.0f}); this call adds {estimate:.0f}. Ask Yan.")
    b = balance()
    if b is not None and b - estimate < RESERVE: raise SystemExit(f"CREDIT GUARD: refused: {b:.0f} generations left, the reserve is {RESERVE:.0f}. Ask Yan.")
def record(service, purpose, description, generations):
    os.makedirs(os.path.dirname(LEDGER), exist_ok=True)
    with open(LEDGER, "a", encoding="utf8") as f: f.write(json.dumps({"t": time.time(), "when": time.strftime("%Y-%m-%d %H:%M"), "service": service, "purpose": purpose, "description": description[:200], "generations": generations}) + "\n")
if __name__ == "__main__":
    if sys.argv[1:] == ["status"]:
        b = balance(); print(f"balance: {b}; spent in the last {WINDOW_H} h: {spent_recently():.0f}/{SESSION_CAP:.0f}; per call max {PER_CALL_MAX:.0f}; reserve {RESERVE:.0f}")
