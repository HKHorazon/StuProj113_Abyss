---
name: feedback-prefab-first
description: MetaMorph 的遊戲內容大部分要做成 Prefab，數值改在 Prefab 本體，場景只擺實例
metadata: 
  node_type: memory
  type: feedback
  originSessionId: ea608271-5575-4d0b-af87-e11e110335db
  modified: 2026-09-19T07:10:55.665Z
---

MetaMorph 的大部分內容（角色、敵人、相機、投射物、特效、UI 元件、場景物件）都要做成 Prefab，同類東西的不同版本用 Prefab Variant。場景只負責擺實例，不在場景裡覆寫數值。

**Why:** 使用者要能直接在 Unity 裡改 Prefab，不用改程式也不用逐個場景找。
**How to apply:** 實作任何模組時，先定出這個模組的 Prefab 清單再寫程式；可調參數用 SerializeField 放在 Prefab 上。物件之間的引用在 Prefab 內部接好，跨 Prefab 的引用在執行時才建立（例如 Player 把 CameraTarget 交給 CameraRig），不要依賴場景層級的拖拉。相關：[[project-dlike-overview]]
