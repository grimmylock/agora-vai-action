# Auto check report

Console errors: 0 | freezes: 18

## Freezes
- [startup] [PERF] HITCH 2784 ms frame. In sections: TacticalGridView.Update 4673,7 ms; TacticalGridView.Rebuild(menu) 4041,2 ms; Rebuild.standing 526,6 ms; FxWarm 33,5 ms; Rebuild.ground 31,9 ms; Rebuild.roofs 31,5 ms; Atmo.reveal 0,4 ms; Atmo.seen 0,4 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +227/227/227, heap 1598 MB
- [startup] [PERF] HITCH 5247 ms frame. In sections: TacticalGridView.Update 4673,7 ms; TacticalGridView.Rebuild(menu) 4041,2 ms; Rebuild.standing 526,6 ms; FxWarm 33,5 ms; Rebuild.ground 31,9 ms; Rebuild.roofs 31,5 ms; HudView.Update 8,2 ms; SunShadowView.Build 5,5 ms; | about 574 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1601 MB
- [startup] [PERF] HITCH 4470 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4470 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1629 MB
- [startup] [PERF] HITCH 864 ms frame. In sections: HudView.Update 154,7 ms; Light2DRig.Casters 45,1 ms; Light2DRig.Casters.build 36,2 ms; Light2DRig.Lit scan 31,7 ms; Hud.Prompts 13,6 ms; Light2DRig.Points 7,0 ms; Hud.Boss 7,0 ms; Hud.RE4 3,9 ms; | about 709 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1637 MB
- [startup] [PERF] HITCH 113 ms frame. In sections: TacticalGridView.Update 39,6 ms; TacticalGridView.Rebuild 39,6 ms; Rebuild.ground 32,0 ms; Light2DRig.Casters 1,6 ms; Light2DRig.Casters.build 1,6 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 73 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1665 MB
- [boss visor_new] [PERF] HITCH 1406 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,1 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; TacticalGridView.Update 0,0 ms; Hud.Boss 0,0 ms; Hud.Target 0,0 ms; Hud.RE4 0,0 ms; | about 1405 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1735 MB
- [boss visor_new] [PERF] HITCH 101 ms frame. In sections: HudView.Update 3,6 ms; Light2DRig.Casters 3,3 ms; TacticalGridView.Update 3,0 ms; TacticalGridView.Rebuild 2,9 ms; Rebuild.ground 1,8 ms; Light2DRig.Casters.build 1,1 ms; Hud.Target 0,6 ms; Hud.Boss 0,6 ms; | about 98 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1741 MB
- [boss visor_new] [PERF] HITCH 181 ms frame. In sections: TacticalGridView.Update 131,5 ms; PlayerController.Update 43,8 ms; Rt.WorldTick 38,7 ms; CombatFxView.Tick 36,6 ms; rt.enemies 9,4 ms; Rt.PlayerTick 4,6 ms; astar 3,8 ms; BossBeats.Tick 2,4 ms; | about 49 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1749 MB
- boss visor_new: load froze the game 1391 ms
- [suit] [PERF] HITCH 566 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.Target 0,1 ms; Rt.WorldTick 0,1 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 566 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1617 MB
- [suit] [PERF] HITCH 110 ms frame. In sections: Light2DRig.Casters 5,2 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,1 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; Light2DRig.Flashlight 0,1 ms; | about 105 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1622 MB
- [suit] [PERF] HITCH 133 ms frame. In sections: TacticalGridView.Update 2,7 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; Rt.PlayerTick 0,0 ms; | about 131 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1636 MB
- [suit] [PERF] HITCH 103 ms frame. In sections: TacticalGridView.Update 1,0 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; PlayerController.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; Rt.PlayerTick 0,0 ms; | about 102 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1676 MB
- [suit] [PERF] HITCH 274 ms frame. In sections: TacticalGridView.Update 2,1 ms; DrawFriends 1,2 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 272 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1718 MB
- [suit] [PERF] HITCH 118 ms frame. In sections: TacticalGridView.Update 0,8 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; CombatFxView.Tick 0,1 ms; | about 117 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1776 MB
- [suit] [PERF] HITCH 120 ms frame. In sections: TacticalGridView.Update 1,2 ms; DrawFriends 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 119 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1833 MB
- [suit] [PERF] HITCH 147 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; DrawFriends 0,1 ms; Rt.WorldTick 0,1 ms; | about 146 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1680 MB
- [suit] [PERF] HITCH 103 ms frame. In sections: TacticalGridView.Update 1,3 ms; Vision.Update 0,3 ms; Atmosphere view 0,3 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 101 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1640 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8606 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4945 ms between two frames: profiler frame 0, cpu 5332 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3921 | 4676 | 150435 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 426 | 426 | 0 | EditorLoop |
| 157 | 197 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 116 | 183 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 71 | 71 | 83619 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 66 | 67 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 56 | 57 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 38 | 87 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 29 | 29 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 25 | 25 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 20 | 21 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 55 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 18 | 18 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1501 ms between two frames: profiler frame 0, cpu 1406 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1403 | 1403 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |

### suit: 643 ms between two frames: profiler frame 0, cpu 1406 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1403 | 1403 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |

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
| boss | visor_new | 1391 | 1656 | 181 | yes |  |
