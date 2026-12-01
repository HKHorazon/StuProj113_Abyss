---
name: dialogue-canvas-prefab-layout
description: 對話 UI 版面以 Assets/Prefabs/DialogueCanvas.prefab 為準，使用者已手調過，別回頭改 builder 裡的預設數值
metadata: 
  node_type: memory
  type: project
  originSessionId: 04f3254d-c78b-402d-92bf-99bfe2512958
  modified: 2026-07-31T14:42:38.038Z
---

EduRobot 的對話 UI 版面**以 `Assets/Prefabs/DialogueCanvas.prefab` 為準**，2026-07-31 由使用者在 Editor 裡手動調到定位。`GameBuilder.CreateDialogueCanvas()` 只是「prefab 不存在時的初始長相」，Build Game 看到 prefab 就照用、只重接欄位。

當時的位置（要比對有沒有被誰改掉時參考）：

- `Panel/Portrait`：anchor 點狀 (0.02, 0.02)、anchoredPosition (241.5, 0)、pivot (0.5, 0)＝腳底、sizeDelta (480, 480)、preserveAspect、sprite = `Assets/Sprites/Character/front.png`（立繪圖是 1675×1675 的正方形，rect 的長寬比要 1:1，壓扁會整個看不見）
- `Panel/TextBox`：anchor (0.05, 0.03)–(0.95, 0.26)
- `Panel/TextBox/SpeakerText`：anchor (0.30, 0.72)–(0.98, 0.98)、fontSize 44
- `Panel/TextBox/BodyText`：anchor (0.30, 0.06)–(0.98, 0.70)、fontSize 38
- 立繪在階層上排在 TextBox 之後＝畫在對話框上面，文字左邊界推到 0.30 讓開立繪

**Why:** 版面是使用者自己拖的，程式再去「修正」數值等於把他的成果洗掉。
**How to apply:** 要動對話版面就改 prefab，不要改 `CreateDialogueCanvas()`；那支只有在 prefab 被刪掉時才會跑。接線靠物件名字（`Panel` / `Panel/Portrait` / `Panel/TextBox/SpeakerText` / `Panel/TextBox/BodyText`），改名會讓 `WireDialogueUi` 報錯。
