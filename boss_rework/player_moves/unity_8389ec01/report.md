# Auto check report

Console errors: 0 | freezes: 79

## Freezes
- [startup] [PERF] HITCH 2749 ms frame. In sections: TacticalGridView.Update 4679,2 ms; TacticalGridView.Rebuild(menu) 4004,3 ms; Rebuild.standing 517,5 ms; Rebuild.roofs 58,5 ms; Rebuild.ground 25,6 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,1 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +226/226/226, heap 1592 MB
- [startup] [PERF] HITCH 5258 ms frame. In sections: TacticalGridView.Update 4679,2 ms; TacticalGridView.Rebuild(menu) 4004,3 ms; Rebuild.standing 517,5 ms; Rebuild.roofs 58,5 ms; Rebuild.ground 25,6 ms; HudView.Update 6,7 ms; SunShadowView.Build 5,8 ms; Atmo.seen 0,4 ms; | about 579 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1595 MB
- [startup] [PERF] HITCH 4429 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4429 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1625 MB
- [startup] [PERF] HITCH 854 ms frame. In sections: HudView.Update 157,2 ms; Light2DRig.Casters 45,2 ms; Light2DRig.Casters.build 36,4 ms; Light2DRig.Lit scan 32,8 ms; Hud.Prompts 14,1 ms; Hud.Boss 7,3 ms; Light2DRig.Points 6,4 ms; Hud.RE4 3,9 ms; | about 697 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1633 MB
- [startup] [PERF] HITCH 112 ms frame. In sections: TacticalGridView.Update 37,7 ms; TacticalGridView.Rebuild 37,7 ms; Rebuild.ground 30,5 ms; Light2DRig.Casters 1,7 ms; Light2DRig.Casters.build 1,7 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 74 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1661 MB
- [boss visor_new] [PERF] HITCH 1449 ms frame. In sections: Light2DRig.Casters 1,3 ms; Light2DRig.Casters.build 1,3 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; Hud.Target 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.Boss 0,0 ms; Light2DRig.Beacons 0,0 ms; | about 1447 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1730 MB
- [boss visor_new] [PERF] HITCH 101 ms frame. In sections: HudView.Update 3,8 ms; Light2DRig.Casters 3,6 ms; TacticalGridView.Update 3,2 ms; TacticalGridView.Rebuild 3,2 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,3 ms; Hud.Target 0,6 ms; Hud.RE4 0,5 ms; | about 97 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1736 MB
- [boss visor_new] [PERF] HITCH 197 ms frame. In sections: TacticalGridView.Update 149,3 ms; PlayerController.Update 42,7 ms; Rt.WorldTick 37,7 ms; CombatFxView.Tick 35,3 ms; TacticalGridView.Rebuild 23,6 ms; DuelWarm 23,0 ms; rt.enemies 9,3 ms; Rt.PlayerTick 4,4 ms; | about 48 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1744 MB
- boss visor_new: load froze the game 1431 ms
- [suit] [PERF] HITCH 569 ms frame. In sections: TacticalGridView.Update 0,3 ms; HudView.Update 0,2 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.Boss 0,0 ms; Atmosphere view 0,0 ms; CombatFxView.Tick 0,0 ms; | about 569 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1614 MB
- [suit] [PERF] HITCH 108 ms frame. In sections: Light2DRig.Casters 5,2 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,3 ms; Hud.RE4 0,1 ms; Hud.Target 0,1 ms; Light2DRig.Casters.scan 0,1 ms; Light2DRig.Flashlight 0,1 ms; | about 103 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1619 MB
- [suit] [PERF] HITCH 186 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1708 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,1 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1778 MB
- [suit] [PERF] HITCH 213 ms frame. In sections: TacticalGridView.Update 1,0 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 212 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1648 MB
- [suit] [PERF] HITCH 186 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; Atmo.upload 0,2 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1719 MB
- [suit] [PERF] HITCH 176 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 175 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1789 MB
- [suit] [PERF] HITCH 234 ms frame. In sections: TacticalGridView.Update 1,8 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 232 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1647 MB
- [suit] [PERF] HITCH 169 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 168 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1717 MB
- [suit] [PERF] HITCH 170 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.RE4 0,0 ms; | about 169 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1787 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 10,3 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; CombatFxView.Tick 0,0 ms; | about 194 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1646 MB
- [suit] [PERF] HITCH 177 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 176 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1724 MB
- [suit] [PERF] HITCH 178 ms frame. In sections: TacticalGridView.Update 0,9 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1801 MB
- [suit] [PERF] HITCH 217 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 215 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1669 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,4 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1746 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1823 MB
- [suit] [PERF] HITCH 212 ms frame. In sections: TacticalGridView.Update 1,4 ms; Vision.Update 0,5 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 210 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1691 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1768 MB
- [suit] [PERF] HITCH 202 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 201 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1631 MB
- [suit] [PERF] HITCH 184 ms frame. In sections: TacticalGridView.Update 1,7 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 182 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1708 MB
- [suit] [PERF] HITCH 183 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,3 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 182 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1779 MB
- [suit] [PERF] HITCH 215 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 215 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1639 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 0,8 ms; Vision.Update 0,3 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1709 MB
- [suit] [PERF] HITCH 188 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; | about 187 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1779 MB
- [suit] [PERF] HITCH 211 ms frame. In sections: TacticalGridView.Update 1,3 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 210 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1638 MB
- [suit] [PERF] HITCH 189 ms frame. In sections: TacticalGridView.Update 1,5 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; CombatFxView.Tick 0,1 ms; | about 187 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1708 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,1 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1779 MB
- [suit] [PERF] HITCH 215 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 214 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1638 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1708 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1779 MB
- [suit] [PERF] HITCH 215 ms frame. In sections: TacticalGridView.Update 1,8 ms; Vision.Update 0,5 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,2 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 213 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1638 MB
- [suit] [PERF] HITCH 183 ms frame. In sections: TacticalGridView.Update 2,6 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1708 MB
- [suit] [PERF] HITCH 214 ms frame. In sections: TacticalGridView.Update 1,6 ms; Vision.Update 0,5 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 212 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1798 MB
- [suit] [PERF] HITCH 223 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 222 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1679 MB
- [suit] [PERF] HITCH 197 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 196 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1768 MB
- [suit] [PERF] HITCH 231 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; LocHook.Scan 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 230 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1645 MB
- [suit] [PERF] HITCH 194 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 193 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1735 MB
- [suit] [PERF] HITCH 200 ms frame. In sections: TacticalGridView.Update 2,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 198 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1825 MB
- [suit] [PERF] HITCH 222 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 220 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1701 MB
- [suit] [PERF] HITCH 190 ms frame. In sections: TacticalGridView.Update 0,8 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; | about 190 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1785 MB
- [suit] [PERF] HITCH 232 ms frame. In sections: TacticalGridView.Update 1,4 ms; Vision.Update 0,5 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 231 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1655 MB
- [suit] [PERF] HITCH 192 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 190 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1739 MB
- [suit] [PERF] HITCH 192 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,5 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 191 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1824 MB
- [suit] [PERF] HITCH 220 ms frame. In sections: TacticalGridView.Update 4,6 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 216 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1699 MB
- [suit] [PERF] HITCH 164 ms frame. In sections: TacticalGridView.Update 1,1 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 163 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1768 MB
- [suit] [PERF] HITCH 153 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 152 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1836 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1694 MB
- [suit] [PERF] HITCH 154 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 152 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1762 MB
- [suit] [PERF] HITCH 153 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 152 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1830 MB
- [suit] [PERF] HITCH 193 ms frame. In sections: TacticalGridView.Update 3,7 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 189 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1687 MB
- [suit] [PERF] HITCH 247 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,3 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 246 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1799 MB
- [suit] [PERF] HITCH 714 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 713 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1350 MB
- [suit] [PERF] HITCH 115 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; | about 113 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1350 MB
- [suit] [PERF] HITCH 248 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 247 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1461 MB
- [suit] [PERF] HITCH 278 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 277 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1381 MB
- [suit] [PERF] HITCH 254 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 253 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1493 MB
- [suit] [PERF] HITCH 321 ms frame. In sections: TacticalGridView.Update 6,3 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 315 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1412 MB
- [suit] [PERF] HITCH 193 ms frame. In sections: TacticalGridView.Update 1,3 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; Atmo.upload 0,2 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 192 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1502 MB
- [suit] [PERF] HITCH 220 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 219 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1398 MB
- [suit] [PERF] HITCH 198 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 197 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1487 MB
- [suit] [PERF] HITCH 225 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 224 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1382 MB
- [suit] [PERF] HITCH 195 ms frame. In sections: TacticalGridView.Update 1,1 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; HudView.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Hud.Prompts 0,1 ms; | about 194 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1472 MB
- [suit] [PERF] HITCH 226 ms frame. In sections: TacticalGridView.Update 3,0 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 223 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1367 MB
- [suit] [PERF] HITCH 176 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 174 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1436 MB
- [suit] [PERF] HITCH 162 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,2 ms; Rt.WorldTick 0,1 ms; | about 160 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1506 MB
- [suit] [PERF] HITCH 190 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 189 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1384 MB
- [suit] [PERF] HITCH 161 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 160 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1453 MB
- [suit] [PERF] HITCH 163 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,3 ms; Atmosphere view 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 162 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1523 MB
- [suit] [PERF] HITCH 192 ms frame. In sections: TacticalGridView.Update 2,9 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 190 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1400 MB
- [suit] [PERF] HITCH 356 ms frame. In sections: TacticalGridView.Update 2,0 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; HudView.Update 0,2 ms; PlayerController.Update 0,2 ms; Atmo.upload 0,1 ms; Hud.Target 0,1 ms; Rt.WorldTick 0,1 ms; | about 354 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1546 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8600 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4910 ms between two frames: profiler frame 0, cpu 5345 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3959 | 4682 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 427 | 427 | 0 | EditorLoop |
| 154 | 194 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 110 | 179 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 76 | 76 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 63 | 65 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 58 | 58 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 36 | 85 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 24 | 66 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 22 | 23 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 21 | 21 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 19 | 19 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1543 ms between two frames: profiler frame 0, cpu 1449 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1445 | 1445 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 3 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

### suit: 645 ms between two frames: profiler frame 0, cpu 1449 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1445 | 1445 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 3 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

suit: suit_FireAxe_0, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_315, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_270, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_45, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_90, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_180, 145 frames, new moves True, weapon Fire Axe
suit: suit_old_FireAxe_0, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_270, 145 frames, new moves False, weapon Fire Axe
suit: suit_sneak_FireAxe_0, 145 frames, new moves True, weapon Fire Axe
suit: suit_VK74_0, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_315, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_270, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_45, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_90, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_180, 160 frames, new moves True, weapon VK-74
suit: suit_old_VK74_0, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_270, 160 frames, new moves False, weapon VK-74
suit: suit_sneak_VK74_0, 160 frames, new moves True, weapon VK-74
suit: suit_SteppeMachete_0, 145 frames, new moves True, weapon Steppe Machete
suit: suit_SteppeMachete_315, 145 frames, new moves True, weapon Steppe Machete
suit: suit_SteppeMachete_270, 145 frames, new moves True, weapon Steppe Machete
suit: suit_SteppeMachete_45, 145 frames, new moves True, weapon Steppe Machete
suit: suit_SteppeMachete_90, 145 frames, new moves True, weapon Steppe Machete
suit: suit_SteppeMachete_180, 145 frames, new moves True, weapon Steppe Machete
suit: suit_HuntingKnife_0, 145 frames, new moves True, weapon Hunting Knife
suit: suit_HuntingKnife_315, 145 frames, new moves True, weapon Hunting Knife
suit: suit_HuntingKnife_270, 145 frames, new moves True, weapon Hunting Knife
suit: suit_HuntingKnife_45, 145 frames, new moves True, weapon Hunting Knife
suit: suit_HuntingKnife_90, 145 frames, new moves True, weapon Hunting Knife
suit: suit_HuntingKnife_180, 145 frames, new moves True, weapon Hunting Knife
suit: suit_BayouPump_0, 187 frames, new moves True, weapon Bayou Pump
suit: suit_BayouPump_315, 187 frames, new moves True, weapon Bayou Pump
suit: suit_BayouPump_270, 187 frames, new moves True, weapon Bayou Pump
suit: suit_BayouPump_45, 187 frames, new moves True, weapon Bayou Pump
suit: suit_BayouPump_90, 187 frames, new moves True, weapon Bayou Pump
suit: suit_BayouPump_180, 187 frames, new moves True, weapon Bayou Pump
suit: suit_SV2Strela_0, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_SV2Strela_315, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_SV2Strela_270, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_SV2Strela_45, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_SV2Strela_90, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_SV2Strela_180, 175 frames, new moves True, weapon SV-2 Strela
suit: suit_VosaVz62_0, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_VosaVz62_315, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_VosaVz62_270, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_VosaVz62_45, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_VosaVz62_90, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_VosaVz62_180, 142 frames, new moves True, weapon Vosa vz. 62
suit: suit_PL74_0, 232 frames, new moves True, weapon PL-74
suit: suit_PL74_315, 232 frames, new moves True, weapon PL-74
### suit: 744 ms between two frames: profiler frame 9140, cpu 714 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 711 | 711 | 0 | EditorLoop |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 42 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::PlayerController.Update() [Invoke] |
| 0 | 0 | 6 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 0 | 0 | 0 | EditorLoop/GfxDeviceD3D12.ExecuteCommandList |
| 0 | 0 | 6 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 1 | 55 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 2 | 60 | PlayerLoop/UpdateScene |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::MainMenuUI.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |

suit: suit_PL74_270, 232 frames, new moves True, weapon PL-74
suit: suit_PL74_45, 232 frames, new moves True, weapon PL-74
suit: suit_PL74_90, 232 frames, new moves True, weapon PL-74
suit: suit_PL74_180, 232 frames, new moves True, weapon PL-74
suit: suit_RK12Kuvalda_0, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_RK12Kuvalda_315, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_RK12Kuvalda_270, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_RK12Kuvalda_45, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_RK12Kuvalda_90, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_RK12Kuvalda_180, 187 frames, new moves True, weapon RK-12 Kuvalda
suit: suit_WaldenP9_0, 145 frames, new moves True, weapon Walden P9
suit: suit_WaldenP9_315, 145 frames, new moves True, weapon Walden P9
suit: suit_WaldenP9_270, 145 frames, new moves True, weapon Walden P9
suit: suit_WaldenP9_45, 145 frames, new moves True, weapon Walden P9
suit: suit_WaldenP9_90, 145 frames, new moves True, weapon Walden P9
suit: suit_WaldenP9_180, 145 frames, new moves True, weapon Walden P9

## Every case
| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |
|-|-|-|-|-|-|-|
| boss | visor_new | 1431 | 1658 | 197 | yes |  |
