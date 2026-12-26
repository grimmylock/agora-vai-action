# Auto check report

Console errors: 0 | freezes: 38

## Freezes
- [startup] [PERF] HITCH 3026 ms frame. In sections: TacticalGridView.Update 4741,7 ms; TacticalGridView.Rebuild(menu) 4054,8 ms; Rebuild.standing 537,1 ms; Rebuild.roofs 33,9 ms; Rebuild.ground 28,2 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,0 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +225/225/225, heap 1597 MB
- [startup] [PERF] HITCH 5308 ms frame. In sections: TacticalGridView.Update 4741,7 ms; TacticalGridView.Rebuild(menu) 4054,8 ms; Rebuild.standing 537,1 ms; Rebuild.roofs 33,9 ms; Rebuild.ground 28,2 ms; HudView.Update 6,5 ms; SunShadowView.Build 5,5 ms; Atmo.seen 0,4 ms; | about 566 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1600 MB
- [startup] [PERF] HITCH 4457 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4457 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1625 MB
- [startup] [PERF] HITCH 848 ms frame. In sections: HudView.Update 154,4 ms; Light2DRig.Casters 44,0 ms; Light2DRig.Casters.build 35,6 ms; Light2DRig.Lit scan 30,8 ms; Hud.Prompts 13,0 ms; Hud.Boss 7,0 ms; Light2DRig.Points 6,8 ms; Hud.RE4 4,3 ms; | about 694 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1634 MB
- [startup] [PERF] HITCH 113 ms frame. In sections: TacticalGridView.Update 38,0 ms; TacticalGridView.Rebuild 38,0 ms; Rebuild.ground 30,8 ms; Light2DRig.Casters 1,6 ms; Light2DRig.Casters.build 1,6 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 75 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1661 MB
- [boss visor_new] [PERF] HITCH 1461 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,1 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; TacticalGridView.Update 0,0 ms; Hud.Boss 0,0 ms; Hud.Target 0,0 ms; Hud.RE4 0,0 ms; | about 1460 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1727 MB
- [boss visor_new] [PERF] HITCH 111 ms frame. In sections: HudView.Update 3,6 ms; Light2DRig.Casters 3,3 ms; TacticalGridView.Update 3,1 ms; TacticalGridView.Rebuild 3,1 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,1 ms; Hud.Target 0,5 ms; Hud.RE4 0,5 ms; | about 107 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1733 MB
- [boss visor_new] [PERF] HITCH 202 ms frame. In sections: TacticalGridView.Update 152,5 ms; PlayerController.Update 43,4 ms; Rt.WorldTick 38,2 ms; CombatFxView.Tick 35,8 ms; TacticalGridView.Rebuild 24,2 ms; DuelWarm 23,5 ms; rt.enemies 9,4 ms; Rt.PlayerTick 4,7 ms; | about 49 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1742 MB
- boss visor_new: load froze the game 1445 ms
- [suit] [PERF] HITCH 575 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; Atmosphere view 0,0 ms; CombatFxView.Tick 0,0 ms; | about 574 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1614 MB
- [suit] [PERF] HITCH 113 ms frame. In sections: Light2DRig.Casters 5,2 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,2 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; Light2DRig.Points 0,1 ms; | about 108 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1620 MB
- [suit] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,5 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1709 MB
- [suit] [PERF] HITCH 203 ms frame. In sections: TacticalGridView.Update 0,8 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; HudView.Update 0,2 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 202 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1779 MB
- [suit] [PERF] HITCH 214 ms frame. In sections: TacticalGridView.Update 0,8 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 213 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1653 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1723 MB
- [suit] [PERF] HITCH 177 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 176 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1793 MB
- [suit] [PERF] HITCH 206 ms frame. In sections: TacticalGridView.Update 1,7 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,0 ms; CombatFxView.Tick 0,0 ms; | about 205 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1653 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 181 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1723 MB
- [suit] [PERF] HITCH 174 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,6 ms; Atmosphere view 0,3 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; | about 173 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1793 MB
- [suit] [PERF] HITCH 197 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; HudView.Update 0,2 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Atmo.upload 0,1 ms; | about 196 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1652 MB
- [suit] [PERF] HITCH 170 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; CombatFxView.Tick 0,0 ms; | about 169 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1722 MB
- [suit] [PERF] HITCH 176 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; HudView.Update 0,3 ms; Atmosphere view 0,3 ms; Hud.Prompts 0,1 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 175 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1792 MB
- [suit] [PERF] HITCH 198 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 197 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1652 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 10,1 ms; Vision.Update 0,5 ms; PlayerController.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,2 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 169 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1722 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1799 MB
- [suit] [PERF] HITCH 208 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 207 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1667 MB
- [suit] [PERF] HITCH 182 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 182 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1744 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1821 MB
- [suit] [PERF] HITCH 209 ms frame. In sections: TacticalGridView.Update 1,5 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 207 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1690 MB
- [suit] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,0 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1767 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; HudView.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 203 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1630 MB
- [suit] [PERF] HITCH 179 ms frame. In sections: TacticalGridView.Update 1,1 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 178 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1707 MB
- [suit] [PERF] HITCH 180 ms frame. In sections: TacticalGridView.Update 1,0 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 179 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1785 MB
- [suit] [PERF] HITCH 205 ms frame. In sections: TacticalGridView.Update 1,2 ms; PlayerController.Update 0,4 ms; Vision.Update 0,4 ms; TickAwareness 0,3 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; | about 204 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1653 MB
- [suit] [PERF] HITCH 176 ms frame. In sections: TacticalGridView.Update 1,2 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 175 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1729 MB
- [suit] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 0,9 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 180 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1807 MB
- [suit] [PERF] HITCH 215 ms frame. In sections: TacticalGridView.Update 2,8 ms; Vision.Update 0,4 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; | about 212 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1675 MB
- [suit] [PERF] HITCH 371 ms frame. In sections: TacticalGridView.Update 1,2 ms; LocHook.Scan 0,2 ms; Atmosphere view 0,2 ms; HudView.Update 0,2 ms; PlayerController.Update 0,2 ms; Hud.Target 0,1 ms; TickAwareness 0,1 ms; Rt.WorldTick 0,1 ms; | about 370 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1821 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 10191 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4932 ms between two frames: profiler frame 0, cpu 5390 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 4002 | 4744 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 413 | 413 | 0 | EditorLoop |
| 159 | 202 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 120 | 200 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 74 | 74 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 69 | 69 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 65 | 66 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 38 | 88 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 32 | 32 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 23 | 23 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 22 | 23 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 57 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 20 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1566 ms between two frames: profiler frame 0, cpu 1461 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1458 | 1458 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

### suit: 654 ms between two frames: profiler frame 0, cpu 1461 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1458 | 1458 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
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
| boss | visor_new | 1445 | 1694 | 202 | yes |  |
