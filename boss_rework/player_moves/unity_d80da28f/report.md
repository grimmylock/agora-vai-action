# Auto check report

Console errors: 0 | freezes: 83

## Freezes
- [startup] [PERF] HITCH 2861 ms frame. In sections: TacticalGridView.Update 4661,1 ms; TacticalGridView.Rebuild(menu) 4019,6 ms; Rebuild.standing 516,5 ms; Rebuild.roofs 42,2 ms; Rebuild.ground 26,1 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,1 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +227/227/227, heap 1590 MB
- [startup] [PERF] HITCH 5246 ms frame. In sections: TacticalGridView.Update 4661,1 ms; TacticalGridView.Rebuild(menu) 4019,6 ms; Rebuild.standing 516,5 ms; Rebuild.roofs 42,2 ms; Rebuild.ground 26,1 ms; HudView.Update 6,8 ms; SunShadowView.Build 5,8 ms; Atmo.seen 0,4 ms; | about 585 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1594 MB
- [startup] [PERF] HITCH 4408 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4408 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1616 MB
- [startup] [PERF] HITCH 853 ms frame. In sections: HudView.Update 155,2 ms; Light2DRig.Casters 43,9 ms; Light2DRig.Casters.build 35,6 ms; Light2DRig.Lit scan 32,6 ms; Hud.Prompts 14,3 ms; Hud.Boss 7,1 ms; Light2DRig.Points 6,3 ms; Hud.RE4 4,1 ms; | about 698 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1625 MB
- [startup] [PERF] HITCH 109 ms frame. In sections: TacticalGridView.Update 37,6 ms; TacticalGridView.Rebuild 37,6 ms; Rebuild.ground 30,4 ms; Light2DRig.Casters 1,7 ms; Light2DRig.Casters.build 1,7 ms; HudView.Update 0,6 ms; Hud.Prompts 0,2 ms; Hud.RE4 0,1 ms; | about 71 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1652 MB
- [boss visor_new] [PERF] HITCH 1400 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,1 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; TacticalGridView.Update 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; Hud.RE4 0,0 ms; | about 1399 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1719 MB
- [boss visor_new] [PERF] HITCH 201 ms frame. In sections: TacticalGridView.Update 151,2 ms; PlayerController.Update 43,6 ms; Rt.WorldTick 38,5 ms; CombatFxView.Tick 35,7 ms; TacticalGridView.Rebuild 24,8 ms; DuelWarm 24,1 ms; rt.enemies 9,2 ms; Rt.PlayerTick 4,5 ms; | about 50 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1733 MB
- boss visor_new: load froze the game 1385 ms
- [suit] [PERF] HITCH 538 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.Target 0,0 ms; Rt.WorldTick 0,0 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 538 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1772 MB
- [suit] [PERF] HITCH 145 ms frame. In sections: Light2DRig.Casters 39,8 ms; Light2DRig.Casters.build 1,5 ms; HudView.Update 1,1 ms; Light2DRig.Flashlight 0,4 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,2 ms; Light2DRig.Casters.scan 0,2 ms; Hud.Target 0,1 ms; | about 105 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1611 MB
- [suit] [PERF] HITCH 188 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 186 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1698 MB
- [suit] [PERF] HITCH 178 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1768 MB
- [suit] [PERF] HITCH 204 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; | about 203 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1636 MB
- [suit] [PERF] HITCH 178 ms frame. In sections: TacticalGridView.Update 0,9 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1706 MB
- [suit] [PERF] HITCH 172 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 171 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1776 MB
- [suit] [PERF] HITCH 203 ms frame. In sections: TacticalGridView.Update 1,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 201 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1636 MB
- [suit] [PERF] HITCH 170 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 170 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1706 MB
- [suit] [PERF] HITCH 168 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.Prompts 0,0 ms; | about 167 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1776 MB
- [suit] [PERF] HITCH 203 ms frame. In sections: TacticalGridView.Update 10,3 ms; Vision.Update 0,4 ms; HudView.Update 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; Hud.RE4 0,0 ms; | about 193 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1635 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1713 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1790 MB
- [suit] [PERF] HITCH 211 ms frame. In sections: TacticalGridView.Update 2,2 ms; Vision.Update 0,6 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 209 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1659 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; CombatFxView.Tick 0,0 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1736 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1813 MB
- [suit] [PERF] HITCH 210 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 209 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1682 MB
- [suit] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1759 MB
- [suit] [PERF] HITCH 194 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 192 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1836 MB
- [suit] [PERF] HITCH 184 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 182 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1699 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1770 MB
- [suit] [PERF] HITCH 226 ms frame. In sections: TacticalGridView.Update 1,6 ms; Vision.Update 0,6 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; | about 225 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1631 MB
- [suit] [PERF] HITCH 183 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 182 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1701 MB
- [suit] [PERF] HITCH 207 ms frame. In sections: TacticalGridView.Update 1,6 ms; Vision.Update 0,6 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 206 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1771 MB
- [suit] [PERF] HITCH 210 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 209 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1631 MB
- [suit] [PERF] HITCH 184 ms frame. In sections: TacticalGridView.Update 7,7 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1701 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 1,6 ms; Vision.Update 0,6 ms; PlayerController.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; Atmo.upload 0,2 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1772 MB
- [suit] [PERF] HITCH 248 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 247 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1632 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,5 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1702 MB
- [suit] [PERF] HITCH 187 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 186 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1773 MB
- [suit] [PERF] HITCH 212 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; | about 211 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1633 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 19,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 165 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1703 MB
- [suit] [PERF] HITCH 170 ms frame. In sections: TacticalGridView.Update 2,1 ms; ground band upload 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 168 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1780 MB
- [suit] [PERF] HITCH 199 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 198 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1645 MB
- [suit] [PERF] HITCH 175 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; | about 174 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1721 MB
- [suit] [PERF] HITCH 171 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 170 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1797 MB
- [suit] [PERF] HITCH 199 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; HudView.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Hud.Prompts 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 197 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1663 MB
- [suit] [PERF] HITCH 173 ms frame. In sections: TacticalGridView.Update 2,6 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.RE4 0,1 ms; | about 171 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1738 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1820 MB
- [suit] [PERF] HITCH 214 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 213 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1693 MB
- [suit] [PERF] HITCH 185 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1774 MB
- [suit] [PERF] HITCH 207 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,3 ms; Atmo.upload 0,1 ms; CombatFxView.Tick 0,1 ms; | about 206 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1641 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1722 MB
- [suit] [PERF] HITCH 186 ms frame. In sections: TacticalGridView.Update 2,5 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1804 MB
- [suit] [PERF] HITCH 245 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 244 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1692 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 204 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1788 MB
- [suit] [PERF] HITCH 248 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,6 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; | about 247 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1671 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 1,7 ms; Vision.Update 0,6 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 203 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1767 MB
- [suit] [PERF] HITCH 234 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 233 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1650 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 20,8 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; LocHook.Scan 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; Atmo.upload 0,1 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1745 MB
- [suit] [PERF] HITCH 340 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; SunShadowView.Build 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 339 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1853 MB
- [suit] [PERF] HITCH 246 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; | about 245 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1444 MB
- [suit] [PERF] HITCH 268 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; | about 267 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1357 MB
- [suit] [PERF] HITCH 241 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; | about 240 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1464 MB
- [suit] [PERF] HITCH 273 ms frame. In sections: TacticalGridView.Update 1,0 ms; HudView.Update 0,4 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; SunShadowView.Build 0,1 ms; Atmo.upload 0,1 ms; | about 272 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1379 MB
- [suit] [PERF] HITCH 242 ms frame. In sections: TacticalGridView.Update 3,6 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; | about 239 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1487 MB
- [suit] [PERF] HITCH 190 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 189 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1367 MB
- [suit] [PERF] HITCH 162 ms frame. In sections: TacticalGridView.Update 1,7 ms; Vision.Update 0,6 ms; Atmosphere view 0,4 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 160 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1441 MB
- [suit] [PERF] HITCH 165 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; LocHook.Scan 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 164 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1515 MB
- [suit] [PERF] HITCH 191 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 189 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1398 MB
- [suit] [PERF] HITCH 164 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; Atmosphere view 0,3 ms; TickAwareness 0,3 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; | about 163 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1472 MB
- [suit] [PERF] HITCH 189 ms frame. In sections: TacticalGridView.Update 5,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 184 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1349 MB
- [suit] [PERF] HITCH 184 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1430 MB
- [suit] [PERF] HITCH 184 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1510 MB
- [suit] [PERF] HITCH 213 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 212 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1399 MB
- [suit] [PERF] HITCH 192 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 191 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1479 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 204 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1364 MB
- [suit] [PERF] HITCH 188 ms frame. In sections: TacticalGridView.Update 4,6 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 183 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1444 MB
- [suit] [PERF] HITCH 189 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 188 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1528 MB
- [suit] [PERF] HITCH 225 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; SunShadowView.Build 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 224 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1423 MB
- [suit] [PERF] HITCH 189 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 188 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1507 MB
- [suit] [PERF] HITCH 216 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; | about 215 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1395 MB
- [suit] [PERF] HITCH 189 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; HudView.Update 0,1 ms; | about 188 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1479 MB
- [suit] [PERF] HITCH 219 ms frame. In sections: TacticalGridView.Update 3,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 216 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1368 MB
- [suit] [PERF] HITCH 352 ms frame. In sections: TacticalGridView.Update 1,4 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,0 ms; | about 351 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1514 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8668 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4884 ms between two frames: profiler frame 0, cpu 5336 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3958 | 4664 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 442 | 442 | 0 | EditorLoop |
| 153 | 194 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 110 | 174 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 73 | 73 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 64 | 66 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 53 | 53 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 35 | 84 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 24 | 24 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 20 | 20 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |
| 20 | 56 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 20 | 20 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1494 ms between two frames: profiler frame 0, cpu 1400 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1396 | 1396 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 3 | 51 | PlayerLoop/UpdateScene |

### suit: 652 ms between two frames: profiler frame 0, cpu 1400 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1396 | 1396 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 3 | 51 | PlayerLoop/UpdateScene |

suit: suit_Sledgehammer_0, 145 frames, new moves True, weapon Sledgehammer
suit: suit_Sledgehammer_315, 145 frames, new moves True, weapon Sledgehammer
suit: suit_Sledgehammer_270, 145 frames, new moves True, weapon Sledgehammer
suit: suit_Sledgehammer_45, 145 frames, new moves True, weapon Sledgehammer
suit: suit_Sledgehammer_90, 145 frames, new moves True, weapon Sledgehammer
suit: suit_Sledgehammer_180, 145 frames, new moves True, weapon Sledgehammer
suit: suit_old_Sledgehammer_0, 145 frames, new moves False, weapon Sledgehammer
suit: suit_old_Sledgehammer_270, 145 frames, new moves False, weapon Sledgehammer
suit: suit_sneak_Sledgehammer_0, 145 frames, new moves True, weapon Sledgehammer
suit: suit_VK74_0, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_315, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_270, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_45, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_90, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_180, 160 frames, new moves True, weapon VK-74
suit: suit_old_VK74_0, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_270, 160 frames, new moves False, weapon VK-74
suit: suit_sneak_VK74_0, 160 frames, new moves True, weapon VK-74
suit: suit_WoodenBaseballBat_0, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_WoodenBaseballBat_315, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_WoodenBaseballBat_270, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_WoodenBaseballBat_45, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_WoodenBaseballBat_90, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_WoodenBaseballBat_180, 145 frames, new moves True, weapon Wooden Baseball Bat
suit: suit_ObeliskRitualBlade_0, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_ObeliskRitualBlade_315, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_ObeliskRitualBlade_270, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_ObeliskRitualBlade_45, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_ObeliskRitualBlade_90, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_ObeliskRitualBlade_180, 145 frames, new moves True, weapon Obelisk Ritual Blade
suit: suit_Obrez66_0, 157 frames, new moves True, weapon Obrez-66
suit: suit_Obrez66_315, 157 frames, new moves True, weapon Obrez-66
suit: suit_Obrez66_270, 157 frames, new moves True, weapon Obrez-66
suit: suit_Obrez66_45, 157 frames, new moves True, weapon Obrez-66
suit: suit_Obrez66_90, 157 frames, new moves True, weapon Obrez-66
suit: suit_Obrez66_180, 157 frames, new moves True, weapon Obrez-66
suit: suit_Karusel5_0, 169 frames, new moves True, weapon Karusel-5
suit: suit_Karusel5_315, 169 frames, new moves True, weapon Karusel-5
suit: suit_Karusel5_270, 169 frames, new moves True, weapon Karusel-5
suit: suit_Karusel5_45, 169 frames, new moves True, weapon Karusel-5
suit: suit_Karusel5_90, 169 frames, new moves True, weapon Karusel-5
suit: suit_Karusel5_180, 169 frames, new moves True, weapon Karusel-5
suit: suit_M91Trekhlineyka_0, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_M91Trekhlineyka_315, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_M91Trekhlineyka_270, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_M91Trekhlineyka_45, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_M91Trekhlineyka_90, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_M91Trekhlineyka_180, 199 frames, new moves True, weapon M91 Trekhlineyka
suit: suit_RL44_0, 223 frames, new moves True, weapon RL-44
suit: suit_RL44_315, 223 frames, new moves True, weapon RL-44
suit: suit_RL44_270, 223 frames, new moves True, weapon RL-44
suit: suit_RL44_45, 223 frames, new moves True, weapon RL-44
suit: suit_RL44_90, 223 frames, new moves True, weapon RL-44
suit: suit_RL44_180, 223 frames, new moves True, weapon RL-44
suit: suit_SperlingS96_0, 154 frames, new moves True, weapon Sperling S-96
suit: suit_SperlingS96_315, 154 frames, new moves True, weapon Sperling S-96
suit: suit_SperlingS96_270, 154 frames, new moves True, weapon Sperling S-96
suit: suit_SperlingS96_45, 154 frames, new moves True, weapon Sperling S-96
suit: suit_SperlingS96_90, 154 frames, new moves True, weapon Sperling S-96
suit: suit_SperlingS96_180, 154 frames, new moves True, weapon Sperling S-96
suit: suit_CorvanBullpup_0, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_CorvanBullpup_315, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_CorvanBullpup_270, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_CorvanBullpup_45, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_CorvanBullpup_90, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_CorvanBullpup_180, 166 frames, new moves True, weapon Corvan Bullpup
suit: suit_PPZZubr_0, 175 frames, new moves True, weapon PPZ Zubr
suit: suit_PPZZubr_315, 175 frames, new moves True, weapon PPZ Zubr
suit: suit_PPZZubr_270, 175 frames, new moves True, weapon PPZ Zubr
suit: suit_PPZZubr_45, 175 frames, new moves True, weapon PPZ Zubr
suit: suit_PPZZubr_90, 175 frames, new moves True, weapon PPZ Zubr
suit: suit_PPZZubr_180, 175 frames, new moves True, weapon PPZ Zubr

## Every case
| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |
|-|-|-|-|-|-|-|
| boss | visor_new | 1385 | 1611 | 201 | yes |  |
