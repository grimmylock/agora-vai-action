# Simulated co-op: two copies of the game on one PC

One copy hosts, one joins over Netcode on 127.0.0.1; a script plays the friend and compares both sides after each step.
Skips Unity's relay / join code. Films show the world only (batch mode has no HUD).

1. Two throwaway checkouts, `~/coop-sim/h` and `~/coop-sim/c` (`git worktree add --detach`), each with a copy of `Library/`.
2. `python setup.py <checkout> <its own save folder, Windows path> AutoCheckCoop.cs` (never point it at the real saves).
3. `mkdir -p ~/coop-sim/comm; bash run.sh <name> 7777` (clean), or start `python lag.py 80 30 5` and `bash run.sh <name> 7778`.
4. `python film.py <host shots> <friend shots> out.mp4 "label"`. Logs: `~/coop-sim/out/<name>/client.log`.
