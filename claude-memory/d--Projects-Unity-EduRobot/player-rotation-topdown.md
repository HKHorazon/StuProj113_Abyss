---
name: player-rotation-topdown
description: "EduRobot 主角在俯視鏡頭下的正確角度是 Euler (90,0,0)，別重設成 identity"
metadata: 
  node_type: memory
  type: project
  originSessionId: 03c6f8f3-0863-4ca0-a96b-32731b1b3606
  modified: 2026-07-24T14:11:22.651Z
---

EduRobot 是「XY 平面畫 top-down 地圖 + 3D 主角」。相機正射、看 +Z（XY 平面正面）。主角要呈現**俯視看到頭頂**：Transform rotation = **Euler(90, 0, 0)**（繞 X 轉 90°，讓 3D 主角沿相機視線軸躺平，從上方看到頭頂）。scale 0.7、位置在關卡出生格。

**Why:** 使用者 2026-07-24 明確定案「這樣才對」，推翻先前 identity（站著、頭朝 +Y）的擺法。identity 是錯的。

**How to apply:** 任何生成/重建主角的程式（如 `Assets/Editor/PlayableCrossBuilder.cs` 的 `PlayerRotation` 常數）都要用 Euler(90,0,0)，不要 reset 成 identity，否則會把使用者調好的角度打回去。相關：[[cross-level-playable]]。
