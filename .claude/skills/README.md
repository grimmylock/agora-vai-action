# Project skills (2026-12-05)

Yan, 2026-12-05: "add all skills to the project", so a fresh cloud container or his PC gets them from the repo. This reverses the old rule "account level only, never into this repo". Claude Code loads everything in `.claude/skills/<name>/SKILL.md`.

| Skill | Source | Licence | Notes |
|-|-|-|-|
| `pixelfx` | https://github.com/patch-gg/pixelfx (skill only; the library checkout is `ArtSource/fx/pixelfx`) | see that repo's LICENSE (in the checkout) | effects; renders strips for the game (`ArtSource/fx/export_strips.py`) |
| `agora-vai-pixel-art` | Yan's own | his | the old locked pixel style; the style is no longer locked (CLAUDE.md rule 2), kept as a reference |
| `level-design` | https://github.com/Scouten2/LevelDesignSkill | MIT (SKILL.md frontmatter) | scripts are plain Python (graph_check.py, grid_lint.py ...); read before running |
| `game-developer` | https://github.com/Jeffallan | MIT (SKILL.md frontmatter) | text only |
| `ponytail`, `ponytail-audit`, `-debt`, `-gain`, `-help`, `-review` | https://github.com/dietrichgebert/ponytail | MIT (ponytail's frontmatter) | text only |
| `codixel` | https://github.com/mankidev/codixel | MIT (LICENSE kept) | `core/pixel.js` only; the demo `images/` (23 MB) were left out. Tested on 2026-12-04: its `pixel_look` made our Pixel Lab sprites worse; useful for its effects section |
| `handoff` | source not recorded (it was in the account-level skills folder) | not stated | text only |
| `blender-director`, `creature-artist`, `sculpting`, `retopology`, `rigging`, `animation`, `body-horror-style`, `horror-style`, `pixel-art-style` + the shared `references/` | https://github.com/arjun988/blender-skills (commit 7738b6a) | MIT (`references/LICENSE-blender-skills`) | text only. **For creatures only** (mutants, mutant bosses; CLAUDE.md rule 11): props, furniture, doors, walls, buildings, vehicles and guns are built from exact shapes in code. The pack's other 86 skills were taken out on 2026-12-29 (Yan) so they don't load in every session; `blender-director` still names some of them |
| `find-skills` | https://github.com/vercel-labs/skills (installed 2026-12-31 with `npx skills add`, version in `skills-lock.json`) | see the source repository | text only: how to search for more skills |
| `game-bosses`, `design-action-combat` | https://github.com/mengto/skills (2026-12-31, Yan: "Install the three") | see the source repository | written for web games: use the method, not the code; small example scripts that only calculate (read) |
| `multiview-fit-loop` | https://github.com/roble3/cc-blender-skill (2026-12-31) | see the source repository | one Python script comparing silhouettes, needs `opencv-python-headless` (`pip install --target <scratch>`); it points to a `text-to-blender` skill that is not installed and not needed here |
| `systematic-debugging` | https://github.com/obra/superpowers (522986d) | MIT (LICENSE kept) | added 2026-12-31, Yan: "Install the four"; read before adding. `find-polluter.sh` runs `npm test`: not for this project |
| `analyzing-dotnet-performance` | https://github.com/dotnet/skills (33c0c74) | MIT (LICENSE kept) | same day; text only. This project's own performance rules (CLAUDE.md) come first; Unity's C# lacks some of the newer .NET calls it suggests |
| `unity-pipeline`, `analyze-profiler-captures` | https://github.com/Unity-Technologies/skills (e1193de) | Unity Companion License (LICENSE.md kept) | same day; text only. **Only on a PC with the Unity Editor open**, never in a cloud session. They need the `unity` command-line tool and the package `com.unity.pipeline` (changes `Packages/manifest.json`: ask Yan first) and run C# in the Editor: on a copy or a branch Yan agreed to. The companion `unity-cli` skill was left out: it fails two of three audits on skills.sh |
| `session-start-hook` | the Claude Code environment's own skill | not stated | text only |

**Left out on purpose:** `sprite-gen` (178 MB), the `agent-sprite-forge` plugin (113 MB, synced from claude.ai, needs a provider key and nothing in it is useful for us now), and `spritecook`/`watch` (plugins, not skills). Skills run instructions and sometimes code: skim a skill before adding a new one here, and never give one Pixel Lab / SpriteCook tools (CLAUDE.md rule 10).
