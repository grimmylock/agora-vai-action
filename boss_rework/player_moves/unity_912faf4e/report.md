# Auto check report

Console errors: 0 | freezes: 18

## Freezes
- [startup] [PERF] HITCH 2839 ms frame. In sections: TacticalGridView.Update 4700,5 ms; TacticalGridView.Rebuild(menu) 4055,3 ms; Rebuild.standing 528,5 ms; Rebuild.roofs 33,5 ms; Rebuild.ground 25,6 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,0 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +192/192/192, heap 1594 MB
- [startup] [PERF] HITCH 5267 ms frame. In sections: TacticalGridView.Update 4700,5 ms; TacticalGridView.Rebuild(menu) 4055,3 ms; Rebuild.standing 528,5 ms; Rebuild.roofs 33,5 ms; Rebuild.ground 25,6 ms; HudView.Update 6,7 ms; SunShadowView.Build 5,8 ms; Atmo.seen 0,4 ms; | about 566 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1597 MB
- [startup] [PERF] HITCH 4449 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4449 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1619 MB
- [startup] [PERF] HITCH 919 ms frame. In sections: HudView.Update 201,4 ms; Light2DRig.Casters 47,9 ms; Light2DRig.Casters.build 39,3 ms; Light2DRig.Lit scan 33,1 ms; Hud.Prompts 14,7 ms; Hud.Boss 10,8 ms; Light2DRig.Points 6,7 ms; Hud.RE4 3,9 ms; | about 718 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1628 MB
- [startup] [PERF] HITCH 115 ms frame. In sections: TacticalGridView.Update 39,8 ms; TacticalGridView.Rebuild 39,8 ms; Rebuild.ground 32,7 ms; Light2DRig.Casters 1,7 ms; Light2DRig.Casters.build 1,7 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 75 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1655 MB
- [boss visor_new] [PERF] HITCH 1387 ms frame. In sections: Light2DRig.Casters 1,3 ms; Light2DRig.Casters.build 1,2 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; TacticalGridView.Update 0,0 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; Light2DRig.Beacons 0,0 ms; | about 1385 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1726 MB
- [boss visor_new] [PERF] HITCH 101 ms frame. In sections: HudView.Update 3,8 ms; Light2DRig.Casters 3,3 ms; TacticalGridView.Update 3,1 ms; TacticalGridView.Rebuild 3,1 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,2 ms; Hud.Target 0,6 ms; Hud.RE4 0,5 ms; | about 97 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1732 MB
- [boss visor_new] [PERF] HITCH 206 ms frame. In sections: TacticalGridView.Update 155,1 ms; PlayerController.Update 44,4 ms; Rt.WorldTick 39,2 ms; CombatFxView.Tick 37,3 ms; TacticalGridView.Rebuild 24,2 ms; DuelWarm 23,5 ms; rt.enemies 9,9 ms; Rt.PlayerTick 4,7 ms; | about 51 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1740 MB
- boss visor_new: load froze the game 1372 ms
- [suit] [PERF] HITCH 578 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.Target 0,1 ms; Rt.WorldTick 0,0 ms; Hud.Boss 0,0 ms; CombatFxView.Tick 0,0 ms; Atmosphere view 0,0 ms; | about 578 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1611 MB
- [suit] [PERF] HITCH 113 ms frame. In sections: Light2DRig.Casters 5,3 ms; Light2DRig.Casters.build 1,3 ms; HudView.Update 0,8 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,2 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; Light2DRig.Flashlight 0,1 ms; | about 108 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1617 MB
- [suit] [PERF] HITCH 619 ms frame. In sections: PlayerController.Update 534,3 ms; TickAwareness 534,2 ms; SquadManager.TickHour 533,9 ms; hour.resolve 517,6 ms; hour.migr 11,8 ms; hour.deck 0,9 ms; hour.refill 0,8 ms; hour.depart 0,6 ms; | about 85 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1764 MB
- [suit] [PERF] HITCH 130 ms frame. In sections: TacticalGridView.Update 2,8 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; Rt.PlayerTick 0,0 ms; | about 127 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1641 MB
- [suit] [PERF] HITCH 102 ms frame. In sections: TacticalGridView.Update 1,8 ms; Vision.Update 0,4 ms; PlayerController.Update 0,3 ms; Atmosphere view 0,3 ms; TickAwareness 0,2 ms; Atmo.upload 0,1 ms; SunShadowView.Build 0,1 ms; Rt.WorldTick 0,1 ms; | about 100 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1624 MB
- [suit] [PERF] HITCH 280 ms frame. In sections: TacticalGridView.Update 2,0 ms; DrawFriends 1,2 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 278 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1728 MB
- [suit] [PERF] HITCH 129 ms frame. In sections: TacticalGridView.Update 1,3 ms; Atmosphere view 0,4 ms; HudView.Update 0,3 ms; Atmo.upload 0,2 ms; Hud.RE4 0,1 ms; PlayerController.Update 0,1 ms; DrawFriends 0,1 ms; Rt.WorldTick 0,1 ms; | about 128 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1786 MB
- [suit] [PERF] HITCH 156 ms frame. In sections: TacticalGridView.Update 1,3 ms; DrawFriends 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; CombatFxView.Tick 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; | about 154 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1628 MB
- [suit] [PERF] HITCH 138 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; HudView.Update 0,1 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; DrawFriends 0,1 ms; Rt.WorldTick 0,1 ms; | about 137 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1687 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8650 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4993 ms between two frames: profiler frame 0, cpu 5355 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3979 | 4703 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 425 | 425 | 0 | EditorLoop |
| 157 | 200 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 110 | 190 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 69 | 69 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 68 | 68 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 67 | 68 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 36 | 84 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 32 | 32 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 21 | 21 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 21 | 21 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 20 | 57 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |
| 18 | 18 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1482 ms between two frames: profiler frame 0, cpu 1387 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1383 | 1383 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 3 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

### suit: 657 ms between two frames: profiler frame 0, cpu 1387 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1383 | 1383 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 3 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |

suit: suit_act_throw_VK74_fragGrenade_0, 60 frames
suit: suit_act_throw_VK74_fragGrenade_315, 60 frames
suit: suit_act_throw_VK74_fragGrenade_270, 60 frames
suit: suit_act_throw_VK74_fragGrenade_45, 60 frames
### suit: 538 ms between two frames: profiler frame 279, cpu 78 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 75 | 75 | 0 | EditorLoop |
| 0 | 1 | 5 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 7 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 0 | 0 | 0 | EditorLoop/GfxDeviceD3D12.ExecuteCommandList |
| 0 | 0 | 5 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::PlayerController.Update() [Invoke] |
| 0 | 1 | 16 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate/GfxDeviceD3D12.ExecuteCommandList |
| 0 | 2 | 23 | PlayerLoop/UpdateScene |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.BatchModeUpdate |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::MainMenuUI.Update() [Invoke] |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |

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
| boss | visor_new | 1372 | 1602 | 205 | yes |  |
