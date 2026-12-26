# Auto check report

Console errors: 0 | freezes: 38

## Freezes
- [startup] [PERF] HITCH 2787 ms frame. In sections: TacticalGridView.Update 4677,1 ms; TacticalGridView.Rebuild(menu) 4018,6 ms; Rebuild.standing 529,1 ms; Rebuild.roofs 44,5 ms; Rebuild.ground 31,3 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,1 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +227/227/227, heap 1601 MB
- [startup] [PERF] HITCH 5254 ms frame. In sections: TacticalGridView.Update 4677,1 ms; TacticalGridView.Rebuild(menu) 4018,6 ms; Rebuild.standing 529,1 ms; Rebuild.roofs 44,5 ms; Rebuild.ground 31,3 ms; HudView.Update 7,8 ms; SunShadowView.Build 7,0 ms; Atmo.seen 0,4 ms; | about 577 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1605 MB
- [startup] [PERF] HITCH 4479 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4479 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1633 MB
- [startup] [PERF] HITCH 840 ms frame. In sections: HudView.Update 154,1 ms; Light2DRig.Casters 43,8 ms; Light2DRig.Casters.build 35,6 ms; Light2DRig.Lit scan 32,3 ms; Hud.Prompts 13,8 ms; Hud.Boss 7,0 ms; Light2DRig.Points 6,0 ms; Hud.RE4 3,8 ms; | about 686 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1642 MB
- [startup] [PERF] HITCH 111 ms frame. In sections: TacticalGridView.Update 36,8 ms; TacticalGridView.Rebuild 36,7 ms; Rebuild.ground 29,5 ms; Light2DRig.Casters 1,7 ms; Light2DRig.Casters.build 1,6 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 74 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1670 MB
- [boss visor_new] [PERF] HITCH 1420 ms frame. In sections: Light2DRig.Casters 1,4 ms; Light2DRig.Casters.build 1,3 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; Hud.Target 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.Boss 0,0 ms; Hud.RE4 0,0 ms; | about 1419 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1739 MB
- [boss visor_new] [PERF] HITCH 101 ms frame. In sections: Light2DRig.Casters 3,5 ms; HudView.Update 3,5 ms; TacticalGridView.Update 3,2 ms; TacticalGridView.Rebuild 3,2 ms; Rebuild.ground 2,1 ms; Light2DRig.Casters.build 1,3 ms; Hud.Target 0,6 ms; Hud.Boss 0,5 ms; | about 98 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1745 MB
- [boss visor_new] [PERF] HITCH 212 ms frame. In sections: TacticalGridView.Update 162,0 ms; PlayerController.Update 44,2 ms; CombatFxView.Tick 40,2 ms; Rt.WorldTick 39,0 ms; TacticalGridView.Rebuild 23,9 ms; DuelWarm 23,3 ms; rt.enemies 9,8 ms; Rt.PlayerTick 4,7 ms; | about 50 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1754 MB
- boss visor_new: load froze the game 1406 ms
- [suit] [PERF] HITCH 571 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 570 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1621 MB
- [suit] [PERF] HITCH 112 ms frame. In sections: Light2DRig.Casters 5,5 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,2 ms; Light2DRig.Points 0,1 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; | about 106 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1627 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1716 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1787 MB
- [suit] [PERF] HITCH 212 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 211 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1662 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.Boss 0,0 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1732 MB
- [suit] [PERF] HITCH 175 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 174 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1802 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 204 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1662 MB
- [suit] [PERF] HITCH 172 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; HudView.Update 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; Hud.RE4 0,0 ms; | about 172 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1732 MB
- [suit] [PERF] HITCH 169 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 167 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1802 MB
- [suit] [PERF] HITCH 194 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 194 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1661 MB
- [suit] [PERF] HITCH 168 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 167 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1731 MB
- [suit] [PERF] HITCH 166 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 164 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1801 MB
- [suit] [PERF] HITCH 197 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 195 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1660 MB
- [suit] [PERF] HITCH 197 ms frame. In sections: TacticalGridView.Update 11,2 ms; Vision.Update 0,6 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 186 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1730 MB
- [suit] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1808 MB
- [suit] [PERF] HITCH 210 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,5 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 209 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1675 MB
- [suit] [PERF] HITCH 187 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 186 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1753 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1830 MB
- [suit] [PERF] HITCH 207 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 206 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1698 MB
- [suit] [PERF] HITCH 196 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; | about 195 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1775 MB
- [suit] [PERF] HITCH 206 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 205 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1638 MB
- [suit] [PERF] HITCH 193 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 192 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1715 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1793 MB
- [suit] [PERF] HITCH 204 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,5 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 203 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1661 MB
- [suit] [PERF] HITCH 178 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 177 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1738 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1815 MB
- [suit] [PERF] HITCH 213 ms frame. In sections: TacticalGridView.Update 3,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 209 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1683 MB
- [suit] [PERF] HITCH 371 ms frame. In sections: TacticalGridView.Update 1,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 370 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1829 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8586 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4949 ms between two frames: profiler frame 0, cpu 5346 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3958 | 4680 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 434 | 434 | 0 | EditorLoop |
| 158 | 201 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 113 | 185 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 74 | 74 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 65 | 67 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 62 | 62 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 36 | 85 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 31 | 31 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 22 | 22 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 21 | 22 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 57 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 18 | 19 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1516 ms between two frames: profiler frame 0, cpu 1420 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1417 | 1417 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

### suit: 649 ms between two frames: profiler frame 0, cpu 1420 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1417 | 1417 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

suit: suit_FireAxe_0, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_315, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_270, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_45, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_90, 145 frames, new moves True, weapon Fire Axe
suit: suit_FireAxe_180, 145 frames, new moves True, weapon Fire Axe
suit: suit_old_FireAxe_0, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_315, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_270, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_45, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_90, 145 frames, new moves False, weapon Fire Axe
suit: suit_old_FireAxe_180, 145 frames, new moves False, weapon Fire Axe
suit: suit_sneak_FireAxe_0, 145 frames, new moves True, weapon Fire Axe
suit: suit_VK74_0, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_315, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_270, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_45, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_90, 160 frames, new moves True, weapon VK-74
suit: suit_VK74_180, 160 frames, new moves True, weapon VK-74
suit: suit_old_VK74_0, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_315, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_270, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_45, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_90, 160 frames, new moves False, weapon VK-74
suit: suit_old_VK74_180, 160 frames, new moves False, weapon VK-74
suit: suit_sneak_VK74_0, 160 frames, new moves True, weapon VK-74

## Every case
| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |
|-|-|-|-|-|-|-|
| boss | visor_new | 1406 | 1642 | 212 | yes |  |
