# Auto check report

Console errors: 0 | freezes: 16

## Freezes
- [startup] [PERF] HITCH 2758 ms frame. In sections: TacticalGridView.Update 4769,1 ms; TacticalGridView.Rebuild(menu) 4104,6 ms; Rebuild.standing 537,3 ms; Rebuild.roofs 66,9 ms; FxWarm 33,4 ms; Rebuild.ground 26,8 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +227/227/227, heap 1624 MB
- [startup] [PERF] HITCH 5368 ms frame. In sections: TacticalGridView.Update 4769,1 ms; TacticalGridView.Rebuild(menu) 4104,6 ms; Rebuild.standing 537,3 ms; Rebuild.roofs 66,9 ms; FxWarm 33,4 ms; Rebuild.ground 26,8 ms; HudView.Update 6,7 ms; SunShadowView.Build 5,9 ms; | about 599 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1627 MB
- [startup] [PERF] HITCH 4449 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4449 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1636 MB
- [startup] [PERF] HITCH 856 ms frame. In sections: HudView.Update 156,9 ms; Light2DRig.Casters 44,1 ms; Light2DRig.Casters.build 35,7 ms; Light2DRig.Lit scan 32,5 ms; Hud.Prompts 13,5 ms; Light2DRig.Points 7,5 ms; Hud.Boss 6,9 ms; Hud.RE4 4,3 ms; | about 699 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1644 MB
- [startup] [PERF] HITCH 108 ms frame. In sections: TacticalGridView.Update 39,3 ms; TacticalGridView.Rebuild 39,3 ms; Rebuild.ground 32,5 ms; Light2DRig.Casters 1,6 ms; Light2DRig.Casters.build 1,6 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 69 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1672 MB
- [boss visor_new] [PERF] HITCH 1417 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,0 ms; LocHook.Scan 0,3 ms; HudView.Update 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; Light2DRig.Beacons 0,0 ms; | about 1416 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1741 MB
- [boss visor_new] [PERF] HITCH 113 ms frame. In sections: HudView.Update 4,1 ms; Light2DRig.Casters 3,6 ms; TacticalGridView.Update 3,0 ms; TacticalGridView.Rebuild 3,0 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,2 ms; Hud.Target 0,6 ms; Hud.RE4 0,6 ms; | about 109 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1747 MB
- [boss visor_new] [PERF] HITCH 199 ms frame. In sections: TacticalGridView.Update 143,2 ms; PlayerController.Update 49,7 ms; Rt.WorldTick 44,2 ms; CombatFxView.Tick 38,3 ms; rt.enemies 10,0 ms; Rt.PlayerTick 4,7 ms; astar 3,9 ms; BossBeats.Tick 2,4 ms; | about 55 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1755 MB
- boss visor_new: load froze the game 1403 ms
- [suit] [PERF] HITCH 522 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 522 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1795 MB
- [suit] [PERF] HITCH 111 ms frame. In sections: Light2DRig.Casters 5,3 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,2 ms; Light2DRig.Points 0,2 ms; Hud.RE4 0,1 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; | about 105 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1802 MB
- [suit] [PERF] HITCH 127 ms frame. In sections: TacticalGridView.Update 0,9 ms; HudView.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 126 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1663 MB
- [suit] [PERF] HITCH 269 ms frame. In sections: TacticalGridView.Update 1,9 ms; DrawFriends 1,1 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 267 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1684 MB
- [suit] [PERF] HITCH 119 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 118 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1742 MB
- [suit] [PERF] HITCH 120 ms frame. In sections: TacticalGridView.Update 1,2 ms; DrawFriends 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 119 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1799 MB
- [suit] [PERF] HITCH 121 ms frame. In sections: TacticalGridView.Update 1,0 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; DrawFriends 0,1 ms; Rt.WorldTick 0,1 ms; | about 120 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1857 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 9323 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4933 ms between two frames: profiler frame 0, cpu 5458 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 4007 | 4771 | 150435 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 419 | 419 | 0 | EditorLoop |
| 160 | 200 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 110 | 185 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 74 | 74 | 83619 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 67 | 68 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 65 | 65 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 38 | 87 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 32 | 32 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 27 | 28 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 23 | 66 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 9 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1524 ms between two frames: profiler frame 0, cpu 1417 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1414 | 1414 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | Profiler.CollectEditorStats/Profiler.CollectUIStats |

### suit: 601 ms between two frames: profiler frame 0, cpu 1417 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1414 | 1414 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | Profiler.CollectEditorStats/Profiler.CollectUIStats |

suit: suit_act_throw_VK74_fragGrenade_0, 60 frames
suit: suit_act_throw_VK74_fragGrenade_315, 60 frames
suit: suit_act_throw_VK74_fragGrenade_270, 60 frames
suit: suit_act_throw_VK74_fragGrenade_45, 60 frames
suit: suit_act_throw_VK74_fragGrenade_90, 60 frames
suit: suit_act_throw_VK74_fragGrenade_180, 84 frames
suit: suit_act_throw_WaldenP9_molotov_0, 84 frames
suit: suit_act_throw_WaldenP9_molotov_270, 60 frames
suit: suit_act_throw_WaldenP9_molotov_90, 60 frames
suit: suit_act_throw_FireAxe_smokeGrenade_0, 60 frames
suit: suit_act_throw_FireAxe_smokeGrenade_270, 60 frames
suit: suit_act_throw_FireAxe_smokeGrenade_90, 60 frames
suit: suit_act_throw_HuntingKnife_flashbang_0, 60 frames
suit: suit_act_search_VK74_0, 36 frames
suit: suit_act_search_VK74_270, 36 frames
suit: suit_act_search_VK74_90, 36 frames
suit: suit_act_search_WaldenP9_0, 36 frames
suit: suit_act_search_WaldenP9_270, 36 frames
suit: suit_act_search_WaldenP9_90, 36 frames
suit: suit_act_search_FireAxe_0, 36 frames
suit: suit_act_search_FireAxe_270, 36 frames
suit: suit_act_search_FireAxe_90, 36 frames
suit: suit_act_crawl, 230 frames
suit: suit_act_revive_0, 120 frames
suit: suit_act_revive_270, 120 frames
suit: suit_act_revive_90, 120 frames
suit: suit_act_vault_VK74_0, 40 frames
suit: suit_act_vault_FireAxe_0, 40 frames
suit: suit_act_climb_0, 60 frames
suit: suit_act_vault_VK74_270, 40 frames
suit: suit_act_climb_270, 60 frames
suit: suit_act_vault_VK74_90, 40 frames
suit: suit_act_climb_90, 60 frames
suit: suit_act_toss_0, 60 frames
suit: suit_act_surrender_0, 60 frames
suit: suit_act_toss_270, 60 frames
suit: suit_act_surrender_270, 60 frames
suit: suit_act_toss_90, 60 frames
suit: suit_act_surrender_90, 60 frames

## Every case
| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |
|-|-|-|-|-|-|-|
| boss | visor_new | 1403 | 1681 | 198 | yes |  |
