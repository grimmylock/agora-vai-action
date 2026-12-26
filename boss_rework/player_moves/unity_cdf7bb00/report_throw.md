# Auto check report

Console errors: 0 | freezes: 10

## Freezes
- [startup] [PERF] HITCH 2810 ms frame. In sections: TacticalGridView.Update 4632,6 ms; TacticalGridView.Rebuild(menu) 4006,4 ms; Rebuild.standing 550,3 ms; Rebuild.roofs 35,6 ms; FxWarm 34,1 ms; Rebuild.ground 26,3 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +230/230/230, heap 1609 MB
- [startup] [PERF] HITCH 5220 ms frame. In sections: TacticalGridView.Update 4632,6 ms; TacticalGridView.Rebuild(menu) 4006,4 ms; Rebuild.standing 550,3 ms; Rebuild.roofs 35,6 ms; FxWarm 34,1 ms; Rebuild.ground 26,3 ms; HudView.Update 6,6 ms; SunShadowView.Build 5,7 ms; | about 588 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1612 MB
- [startup] [PERF] HITCH 4441 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4441 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1634 MB
- [startup] [PERF] HITCH 854 ms frame. In sections: HudView.Update 158,2 ms; Light2DRig.Casters 44,8 ms; Light2DRig.Casters.build 36,4 ms; Light2DRig.Lit scan 32,7 ms; Hud.Prompts 14,0 ms; Hud.Boss 7,6 ms; Light2DRig.Points 7,6 ms; Hud.RE4 4,1 ms; | about 696 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1642 MB
- [startup] [PERF] HITCH 111 ms frame. In sections: TacticalGridView.Update 39,4 ms; TacticalGridView.Rebuild 39,4 ms; Rebuild.ground 32,1 ms; Light2DRig.Casters 2,0 ms; Light2DRig.Casters.build 2,0 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 72 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1670 MB
- [actperf] [PERF] HITCH 1324 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,1 ms; LocHook.Scan 0,3 ms; HudView.Update 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; Hud.RE4 0,0 ms; | about 1322 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1737 MB
- [actperf] [PERF] HITCH 447 ms frame. In sections: Light2DRig.Casters 3,5 ms; TacticalGridView.Update 1,5 ms; TacticalGridView.Rebuild 1,5 ms; Light2DRig.Casters.build 1,1 ms; HudView.Update 0,5 ms; Rebuild.ground 0,4 ms; LocHook.Scan 0,3 ms; Hud.Prompts 0,2 ms; | about 444 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1741 MB
- [actperf] [PERF] HITCH 164 ms frame. In sections: TacticalGridView.Update 122,3 ms; PlayerController.Update 36,8 ms; CombatFxView.Tick 35,5 ms; Rt.WorldTick 31,4 ms; Rt.PlayerTick 3,7 ms; Light2DRig.Casters 1,7 ms; CombatFxView.Grinder 1,4 ms; Atmosphere view 1,3 ms; | about 42 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1745 MB
- [actperf] [PERF] HITCH 602 ms frame. In sections: PlayerController.Update 524,2 ms; TickAwareness 524,2 ms; SquadManager.TickHour 523,9 ms; hour.resolve 510,1 ms; hour.migr 9,3 ms; hour.deck 0,9 ms; hour.refill 0,8 ms; TacticalGridView.Update 0,7 ms; | about 78 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1745 MB
- [actperf] [PERF] HITCH 123 ms frame. In sections: PlayerController.Update 120,4 ms; TickAwareness 120,3 ms; SquadManager.TickHour 119,9 ms; hour.resolve 73,0 ms; hour.migr 46,2 ms; TacticalGridView.Update 0,5 ms; hour.deck 0,3 ms; SunShadowView.Build 0,1 ms; | about 3 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1749 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8577 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4924 ms between two frames: profiler frame 0, cpu 5304 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3879 | 4635 | 150435 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 441 | 441 | 0 | EditorLoop |
| 166 | 207 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 114 | 178 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 71 | 71 | 83619 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 68 | 70 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 53 | 53 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 38 | 89 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 22 | 22 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 21 | 22 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 56 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 19 | 19 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### actperf: 1401 ms between two frames: profiler frame 0, cpu 5304 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3879 | 4635 | 150435 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 441 | 441 | 0 | EditorLoop |
| 166 | 207 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 114 | 178 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 71 | 71 | 83619 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 68 | 70 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 53 | 53 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 38 | 89 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 22 | 22 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 21 | 22 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 56 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 19 | 19 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

### actperf: 527 ms between two frames: profiler frame 9597, cpu 3 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1 | 1 | 17 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 5 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 0 | 0 | 15 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | EditorLoop |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP.GenerateText/TMP GenerateText - Phase I |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 5 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::PlayerController.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 1 | 30 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP.GenerateText/TMP GenerateText - Phase III |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/TMP.SetArraySizes |
| 0 | 3 | 46 | PlayerLoop/UpdateScene |

actperf throw new=False: done 10/10, frames 10001 median 1,3 p99 2,7 max 602,1 ms, over33 1, over100 1
actperf throw new=True: done 10/10, frames 9837 median 1,4 p99 2,8 max 122,8 ms, over33 1, over100 1
actperf throw new=False: done 10/10, frames 9968 median 1,4 p99 2,7 max 49,8 ms, over33 1, over100 0
actperf throw new=True: done 10/10, frames 9816 median 1,4 p99 2,7 max 31,7 ms, over33 0, over100 0

## Every case
| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |
|-|-|-|-|-|-|-|

