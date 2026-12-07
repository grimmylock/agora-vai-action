#!/usr/bin/env python3
"""PreToolUse hook (.claude/settings.json): any tool call that spends generation credits (Pixel Lab or SpriteCook MCP generation tools, addprop.py, the pixellab_*.py scripts, direct calls to the
generation endpoints) makes Claude Code ASK Yan first, with the reminder of the rules (Tools/guard/credit_guard.py). Everything else passes untouched."""
import sys, json, re
try: d = json.load(sys.stdin)
except Exception: sys.exit(0)
name = d.get("tool_name", ""); inp = d.get("tool_input", {}) or {}
SPEND_MCP = re.compile(r"^mcp__(pixellab__(create_|animate_|edit_|inpaint_|image_to_|transfer_|expand_|vfx_|pixelart_|rotate_|unzoom_|correct_|reduce_|remove_background|cut_out|improve_|make_music|write_music)|spritecook__(generate_|animate_|reskin_|rotate_|make_rotation|remove_background|create_ui|extract_ui|finalize_ui|import_|auto_slice))")
spend = bool(SPEND_MCP.match(name))
if name == "Bash":
    cmd = str(inp.get("command", ""))
    spend = bool(re.search(r"addprop\.py|pixellab_[a-z_]*\.py|spritecook_[a-z_]*\.py|api\.pixellab\.ai/v2/(create|animate|edit|inpaint|image)|api\.spritecook\.ai", cmd)) and "credit_guard.py status" not in cmd
if spend:
    print(json.dumps({"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "ask",
        "permissionDecisionReason": "This spends art-generation credits (limited, paid). Rules (CLAUDE.md hard rule 10): people are NEVER generated (units wear armour: HumanEnemy + ArmorDatabase); say the cost first; no experiments; check the existing pattern before generating. Approve only if Yan asked for this exact art."}}))
