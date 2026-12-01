---
name: completion-definition
description: 「完成」的定義與四道關卡，不可隨意標記完成
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 1117ebad-b873-4073-8f2d-6d99af1c6994
---

不可隨意把功能標記為「完成」。完成必須依序通過四關，缺一不可：
前端 mock → 改成後端 → 由 Horazon（使用者）確認功能正確 → 測試通過。

**Why:** 之前在專案文件站把一堆只到 mock 或剛接後端的頁面標成「完成」，與實際進度不符。

**How to apply:** 文件站專案概況（`frontend/src/views/docs/Status.vue`）用階段制狀態
（mock / backend=待確認 / confirm=待測試 / done=完成 / hidden），只有四關全過才標 done。
報告進度時同樣別宣稱完成，除非使用者已確認且測試通過。
