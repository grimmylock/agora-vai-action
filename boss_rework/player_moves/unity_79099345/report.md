# Auto check report

Console errors: 0 | freezes: 19

## Freezes
- [startup] [PERF] HITCH 2778 ms frame. In sections: TacticalGridView.Update 4642,9 ms; TacticalGridView.Rebuild(menu) 3992,6 ms; Rebuild.standing 537,9 ms; Rebuild.roofs 34,8 ms; Rebuild.ground 27,9 ms; Atmo.seen 0,5 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,0 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +228/228/228, heap 1591 MB
- [startup] [PERF] HITCH 5240 ms frame. In sections: TacticalGridView.Update 4642,9 ms; TacticalGridView.Rebuild(menu) 3992,6 ms; Rebuild.standing 537,9 ms; Rebuild.roofs 34,8 ms; Rebuild.ground 27,9 ms; HudView.Update 9,3 ms; SunShadowView.Build 5,6 ms; Atmo.seen 0,5 ms; | about 597 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1594 MB
- [startup] [PERF] HITCH 4446 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4446 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1616 MB
- [startup] [PERF] HITCH 841 ms frame. In sections: HudView.Update 153,2 ms; Light2DRig.Casters 44,0 ms; Light2DRig.Casters.build 35,6 ms; Light2DRig.Lit scan 30,9 ms; Hud.Prompts 13,6 ms; Hud.Boss 7,6 ms; Light2DRig.Points 6,7 ms; Hud.RE4 4,0 ms; | about 688 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1625 MB
- [startup] [PERF] HITCH 107 ms frame. In sections: TacticalGridView.Update 38,6 ms; TacticalGridView.Rebuild 38,5 ms; Rebuild.ground 31,3 ms; Light2DRig.Casters 1,6 ms; Light2DRig.Casters.build 1,6 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 69 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1652 MB
- [boss visor_new] [PERF] HITCH 1467 ms frame. In sections: Light2DRig.Casters 1,3 ms; Light2DRig.Casters.build 1,2 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; Hud.Boss 0,0 ms; Hud.Target 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.RE4 0,0 ms; | about 1466 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1721 MB
- [boss visor_new] [PERF] HITCH 113 ms frame. In sections: Light2DRig.Casters 4,2 ms; HudView.Update 3,7 ms; TacticalGridView.Update 3,1 ms; TacticalGridView.Rebuild 3,1 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,4 ms; Hud.Target 0,6 ms; Hud.RE4 0,5 ms; | about 109 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1727 MB
- [boss visor_new] [PERF] HITCH 207 ms frame. In sections: TacticalGridView.Update 156,6 ms; PlayerController.Update 44,2 ms; Rt.WorldTick 39,0 ms; CombatFxView.Tick 36,3 ms; TacticalGridView.Rebuild 24,9 ms; DuelWarm 24,2 ms; rt.enemies 9,5 ms; Rt.PlayerTick 4,7 ms; | about 50 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1736 MB
- boss visor_new: load froze the game 1453 ms
- [suit] [PERF] HITCH 592 ms frame. In sections: TacticalGridView.Update 0,3 ms; HudView.Update 0,1 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 592 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1609 MB
- [suit] [PERF] HITCH 115 ms frame. In sections: Light2DRig.Casters 5,4 ms; Light2DRig.Casters.build 1,5 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,3 ms; Hud.RE4 0,1 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; Light2DRig.Flashlight 0,1 ms; | about 109 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1615 MB
- [suit] [PERF] HITCH 145 ms frame. In sections: TacticalGridView.Update 2,8 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; Rt.PlayerTick 0,0 ms; | about 142 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1627 MB
- [suit] [PERF] HITCH 103 ms frame. In sections: TacticalGridView.Update 1,1 ms; Atmosphere view 0,3 ms; Atmo.upload 0,2 ms; CombatFxView.Tick 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; Rt.PlayerTick 0,0 ms; | about 102 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1667 MB
- [suit] [PERF] HITCH 102 ms frame. In sections: TacticalGridView.Update 0,7 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.PlayerTick 0,0 ms; | about 101 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1640 MB
- [suit] [PERF] HITCH 272 ms frame. In sections: TacticalGridView.Update 2,1 ms; DrawFriends 1,2 ms; HudView.Update 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; Hud.RE4 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; | about 270 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1708 MB
- [suit] [PERF] HITCH 118 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; CombatFxView.Tick 0,1 ms; | about 118 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1766 MB
- [suit] [PERF] HITCH 119 ms frame. In sections: TacticalGridView.Update 1,3 ms; DrawFriends 0,3 ms; Atmosphere view 0,3 ms; CombatFxView.Tick 0,1 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; | about 117 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1823 MB
- [suit] [PERF] HITCH 161 ms frame. In sections: TacticalGridView.Update 1,2 ms; Atmosphere view 0,3 ms; LocHook.Scan 0,3 ms; Atmo.upload 0,2 ms; HudView.Update 0,2 ms; CombatFxView.Tick 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; | about 159 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1670 MB
- [suit] [PERF] HITCH 109 ms frame. In sections: TacticalGridView.Update 1,5 ms; Vision.Update 0,4 ms; Atmosphere view 0,3 ms; HudView.Update 0,2 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Hud.Target 0,1 ms; Rt.WorldTick 0,1 ms; | about 107 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1630 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8569 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4920 ms between two frames: profiler frame 0, cpu 5327 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3919 | 4645 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 448 | 448 | 0 | EditorLoop |
| 160 | 204 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 111 | 185 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 72 | 72 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 67 | 69 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 61 | 62 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 37 | 85 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 33 | 33 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 27 | 27 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 20 | 56 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 20 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 19 | 19 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1574 ms between two frames: profiler frame 0, cpu 1467 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1464 | 1464 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |

### suit: 674 ms between two frames: profiler frame 0, cpu 1467 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1464 | 1464 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |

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
| boss | visor_new | 1453 | 1703 | 207 | yes |  |
