---
name: project_card_system_status
description: "CardDisplay Unity project — current implementation status, known bugs, and what was tried"
metadata: 
  node_type: memory
  type: project
  originSessionId: cbe17f0b-eea0-4afd-97a6-dd1ae092a12f
---

## 已完成

- `Assets/CardSystem/Scripts/CardTextSnapshotManager.cs` — Singleton, off-screen camera, RenderTexture (ARGB32, depth=16 for Unity 6 URP), TMP text → Texture2D bake
- `Assets/CardSystem/Scripts/CardController.cs` — Update-based RaycastAll hover (replaces broken OnMouseEnter/Over/Exit), DOTween flip + dissolve, Static/Dynamic state machine
- `Assets/CardSystem/Shaders/CardParallaxDissolve.shader` — URP Unlit, `#pragma multi_compile _ PARALLAX_ON`, 4-layer parallax blend, sweep, dissolve+burn edge
- `Assets/CardSystem/Editor/NoiseTextureGenerator.cs` — MenuItem "CardSystem/Generate Default Noise Texture"
- `Assets/CardSystem/Editor/CardShaderTestSetup.cs` — MenuItem "CardSystem/Setup Test Textures", saves PNGs then assigns to material
- `Assets/CardSystem/Editor/CardDiagnostic.cs` — MenuItem "CardSystem/Run Diagnostic" + "CardSystem/Set Test Card Data"
- `Assets/CardSystem/Materials/CardParallaxDissolve_Example.mat`
- `Assets/CardSystem/Prefabs/Card_Example.prefab` — Quad, scale 3×4×1 (test scale), BoxCollider, CardController
- `ProjectSettings/ProjectSettings.asset` — `activeInputHandler: 2` (Both)

## 兩個已確認失敗的功能（使用者親自確認）

### 問題 1：視差傾斜沒有效果
- 診斷：BoxCollider enabled，RaycastAll 能打到卡牌，Physics layer 正常
- 懷疑：Update 中 `Input.mousePosition` 在 Game View 沒有焦點時不更新（Editor Play Mode 限制）
- 已嘗試：`Mouse.current.position.ReadValue()`（New Input System）→ 在 Play Mode 不更新；回退到 `Input.mousePosition`
- 已嘗試：BoxCollider Z=0 → 改為 `box.size = new Vector3(1f, 1f, 0.1f)` 在 Awake 設定
- 已嘗試：修復 exit tween 未計入 `_activeTweens`，導致 `TryExitDynamic` 在 re-hover 時錯誤關閉 PARALLAX_ON
- 真正原因還未確認——需要在 Game View 有焦點的情況下親自移動滑鼠測試

### 問題 2：文字沒有顯示在卡牌上
- Snapshot 機制本身可運作（CardTextSnapshotManager 正常初始化）
- Inspector 欄位 cardName/description/cost/attack/health 預設空白 → ApplyCardData 烘焙空白文字
- 已加 MenuItem "CardSystem/Set Test Card Data" → 在 Play Mode 呼叫 SetCardData("Fire Dragon", ...)
- 未確認文字是否實際出現在 Game View

## 技術筆記

- `DOLocalRotateY` 不存在於 DOTween Pro 1.0.410，必須用 `DOLocalRotate(new Vector3(x, y, z), dur)`
- Unity 6 URP Render Graph 要求 RenderTexture 有 depth buffer：`new RenderTextureDescriptor(..., 16)`
- `OnMouseEnter/Over/Exit` 在 Unity 6 New Input System 下不觸發，必須用 Update + RaycastAll
- `_exitTween` 需要在 re-hover 時 Kill，否則 0.3s 後會呼叫 TryExitDynamic 關掉 PARALLAX_ON
- 場景：`Assets/TCG_Card_Design/TCG_Card_Design.unity`

## 下次繼續的正確做法

**不要再靠 skill 遠端驗證畫面效果。** 請使用者親自在 Game View 確認，再根據結果改 code。

### 視差傾斜調試方向
- 先在 Update 加 `Debug.Log($"hit={hit} hovering={_isHovering}")` 確認 raycast 有沒有打到
- 確認 PARALLAX_ON keyword 有沒有在 shader variant 中被 build（Project Settings → Graphics → Shader stripping）
- 確認 shader 本身在 static 情況下也應該有基本效果（先不靠 keyword，移除 `#if PARALLAX_ON` 條件測試）

### 文字調試方向
- CardTextSnapshotManager 需要在場景中有 GameObject，且 Awake 必須在 CardController.Start 之前跑
- 確認 snapshotCamera.cullingMask 有包含 UI layer（LayerMask.NameToLayer("UI") 必須存在）
- 確認 TMP 文字實際有 render 到 RenderTexture（snapshotCamera.enabled=false 時靠 manual Render() 呼叫）
- _TextTex 是否正確注入 material（material instance vs shared material）
