# Auto check report

Console errors: 0 | freezes: 17

## Freezes
- [startup] [PERF] HITCH 2785 ms frame. In sections: TacticalGridView.Update 4687,6 ms; TacticalGridView.Rebuild(menu) 4032,0 ms; Rebuild.standing 527,8 ms; Rebuild.roofs 61,3 ms; Rebuild.ground 27,6 ms; Atmo.seen 0,4 ms; Atmo.reveal 0,3 ms; Atmo.upload 0,0 ms; | about 0 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +227/227/227, heap 1596 MB
- [startup] [PERF] HITCH 5271 ms frame. In sections: TacticalGridView.Update 4687,6 ms; TacticalGridView.Rebuild(menu) 4032,0 ms; Rebuild.standing 527,8 ms; Rebuild.roofs 61,3 ms; Rebuild.ground 27,6 ms; HudView.Update 6,5 ms; SunShadowView.Build 5,5 ms; Atmo.seen 0,4 ms; | about 583 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1599 MB
- [startup] [PERF] HITCH 4476 ms frame. In sections: TacticalGridView.Update 0,1 ms; HudView.Update 0,0 ms; Atmo.reveal 0,0 ms; PlayerController.Update 0,0 ms; | about 4476 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +2/2/2, heap 1619 MB
- [startup] [PERF] HITCH 912 ms frame. In sections: HudView.Update 152,8 ms; Light2DRig.Casters 44,7 ms; Light2DRig.Casters.build 36,2 ms; Light2DRig.Lit scan 33,1 ms; Hud.Prompts 13,3 ms; Light2DRig.Points 7,1 ms; Hud.Boss 6,8 ms; Hud.RE4 3,9 ms; | about 760 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1628 MB
- [startup] [PERF] HITCH 122 ms frame. In sections: TacticalGridView.Update 44,1 ms; TacticalGridView.Rebuild 44,0 ms; Rebuild.ground 36,7 ms; Light2DRig.Casters 1,9 ms; Light2DRig.Casters.build 1,8 ms; HudView.Update 0,6 ms; Hud.Prompts 0,3 ms; Hud.RE4 0,1 ms; | about 78 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1655 MB
- [boss visor_new] [PERF] HITCH 1419 ms frame. In sections: Light2DRig.Casters 1,1 ms; Light2DRig.Casters.build 1,1 ms; LocHook.Scan 0,3 ms; HudView.Update 0,1 ms; Hud.Target 0,0 ms; Hud.Boss 0,0 ms; TacticalGridView.Update 0,0 ms; Hud.RE4 0,0 ms; | about 1418 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1723 MB
- [boss visor_new] [PERF] HITCH 100 ms frame. In sections: HudView.Update 3,7 ms; Light2DRig.Casters 3,6 ms; TacticalGridView.Update 3,0 ms; TacticalGridView.Rebuild 3,0 ms; Rebuild.ground 1,9 ms; Light2DRig.Casters.build 1,2 ms; Hud.RE4 0,6 ms; Hud.Target 0,6 ms; | about 96 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1729 MB
- [boss visor_new] [PERF] HITCH 206 ms frame. In sections: TacticalGridView.Update 155,8 ms; PlayerController.Update 44,6 ms; Rt.WorldTick 39,6 ms; CombatFxView.Tick 37,3 ms; TacticalGridView.Rebuild 23,6 ms; DuelWarm 22,9 ms; rt.enemies 9,4 ms; Rt.PlayerTick 4,5 ms; | about 50 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1737 MB
- boss visor_new: load froze the game 1405 ms
- [suit] [PERF] HITCH 570 ms frame. In sections: TacticalGridView.Update 0,2 ms; HudView.Update 0,1 ms; Hud.Target 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,0 ms; CombatFxView.Tick 0,0 ms; Hud.Boss 0,0 ms; Atmosphere view 0,0 ms; | about 570 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1778 MB
- [suit] [PERF] HITCH 133 ms frame. In sections: Light2DRig.Casters 24,0 ms; Light2DRig.Casters.build 1,4 ms; HudView.Update 1,1 ms; Light2DRig.Flashlight 0,3 ms; TacticalGridView.Update 0,2 ms; Hud.RE4 0,2 ms; Light2DRig.Casters.scan 0,1 ms; Hud.Target 0,1 ms; | about 109 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1618 MB
- [suit] [PERF] HITCH 131 ms frame. In sections: TacticalGridView.Update 2,7 ms; Atmosphere view 0,2 ms; PlayerController.Update 0,1 ms; Atmo.upload 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,0 ms; Rt.PlayerTick 0,0 ms; | about 129 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1624 MB
- [suit] [PERF] HITCH 101 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; PlayerController.Update 0,1 ms; Rt.WorldTick 0,1 ms; HudView.Update 0,1 ms; CombatFxView.Tick 0,1 ms; Rt.PlayerTick 0,0 ms; | about 100 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1637 MB
- [suit] [PERF] HITCH 271 ms frame. In sections: TacticalGridView.Update 1,8 ms; DrawFriends 1,0 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 269 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1706 MB
- [suit] [PERF] HITCH 118 ms frame. In sections: TacticalGridView.Update 0,9 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; DrawFriends 0,1 ms; | about 117 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1763 MB
- [suit] [PERF] HITCH 119 ms frame. In sections: TacticalGridView.Update 1,2 ms; DrawFriends 0,3 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; Rt.WorldTick 0,1 ms; | about 118 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +0/0/0, heap 1821 MB
- [suit] [PERF] HITCH 146 ms frame. In sections: TacticalGridView.Update 1,0 ms; Atmosphere view 0,3 ms; Atmo.upload 0,1 ms; HudView.Update 0,1 ms; PlayerController.Update 0,1 ms; Hud.RE4 0,1 ms; DrawFriends 0,1 ms; Rt.WorldTick 0,1 ms; | about 145 ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +1/1/1, heap 1666 MB

## Console errors (grouped)

## Profiler: the slow frames
startup: 8592 ms between two frames: no profiler frame
view info: Screen 640x480, Camera.main.aspect 1,333333
### startup: 4957 ms between two frames: profiler frame 0, cpu 5357 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 3956 | 4690 | 150429 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke] |
| 419 | 420 | 0 | EditorLoop |
| 159 | 200 | 2 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent |
| 113 | 187 | 1201 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT |
| 74 | 74 | 83614 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GC.Alloc |
| 65 | 67 | 14 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 62 | 62 | 915 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Mono.JIT/Mono.JIT |
| 36 | 85 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/TransformHandle.SetParent |
| 30 | 30 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/GameObject.AddComponent/UnityEngine.CoreModule.dll!UnityEngine.Rendering::GraphicsSettings.GetDefaultMaterial() [Invoke] |
| 28 | 28 | 2 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/TMP Parse Text/Mono.JIT |
| 25 | 26 | 11 | PlayerLoop/UpdateScene/PreUpdate.NewInputUpdate/UnityEngine.InputModule.dll!UnityEngineInternal.Input::NativeInputSystem.NotifyUpdate() [Invoke]/InputUpdate/Mono.JIT |
| 22 | 61 | 1217 | PlayerLoop/UpdateScene/EarlyUpdate.ScriptRunDelayedStartupFrame/CoroutinesDelayedCalls/Assembly-CSharp.dll!GameCore::HudView.Start() [Invoke] |
| 19 | 20 | 5 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/UnityEngine.UIModule.dll!UnityEngine::Canvas.SendWillRenderCanvases() [Invoke]/Render/CanvasUpdate.PreRender/Mono.JIT |
| 19 | 19 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::TacticalGridView.Update() [Invoke]/Texture.AwakeFromLoad/Gfx.UploadTextureData/Gfx.Reserve/D3D12UploadBuffer.Wait |

sun step on hospital_morgue: GpuSun True, BakeKey 0 -> -2, hour now 7,0
sun step on secret_lab_gamma: GpuSun True, BakeKey 0 -> -2, hour now 7,0
### boss visor_new: 1514 ms between two frames: profiler frame 0, cpu 1419 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1416 | 1416 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::MainMenuUI.Update() [Invoke] |

### suit: 668 ms between two frames: profiler frame 0, cpu 1419 ms, gpu 0 ms
| self ms | total ms | GC KB | path |
|-|-|-|-|
| 1416 | 1416 | 0 | EditorLoop |
| 1 | 1 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke] |
| 1 | 1 | 41 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/GameObject.AddComponent |
| 0 | 0 | 0 | Profiler.FlushCounters/Profiler.FlushMemoryCounters |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Unity.RenderPipelines.Universal.2D.Runtime.dll!UnityEngine.Rendering.Universal::ShadowCaster2D.Update() [Invoke]/UnsafeUtility.Free |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::HudView.Update() [Invoke] |
| 0 | 0 | 4 | PlayerLoop/UpdateScene/PreLateUpdate.ScriptRunBehaviourLateUpdate/LateBehaviourUpdate/Assembly-CSharp.dll!GameCore::LocHook.LateUpdate() [Invoke] |
| 0 | 2 | 46 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/SpriteRenderer.OnChangeSprite |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/PostLateUpdate.PlayerUpdateCanvases/UIEvents.WillRenderCanvases/UGUI.Rendering.UpdateBatches/Canvas.BuildBatch/BufferD3D12.InitializeResource/BufferD3D12.CreateBufferResource/CreateResourceWithTag |
| 0 | 0 | 0 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::Light2DRig.Update() [Invoke]/UnsafeUtility.Malloc |
| 0 | 0 | 1 | PlayerLoop/UpdateScene/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Assembly-CSharp.dll!GameCore::MainMenuUI.Update() [Invoke] |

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
| boss | visor_new | 1405 | 1643 | 206 | yes |  |
