---
name: 企劃文件 vs Unity 程式碼的工作規則
description: 使用者明確說企劃時只改 .md，描述模糊時要詢問
type: feedback
originSessionId: 7aef6ea7-3204-4538-a3b1-239dc36af8b1
---
使用者明確說「企劃」、「文件」、「設計」時，所有修改只針對 `企劃文件/` 內的 `.md` 檔案，不動 Unity 程式碼。

**Why:** 使用者希望企劃討論和程式實作保持明確分離，避免誤改錯誤層次的東西。

**How to apply:**
- 明確提到企劃/文件/設計 → 只改 `企劃文件/*.md`
- 明確提到程式/腳本/系統實作 → 才動 `ProjectChronos/Assets/` 程式碼
- 描述模糊 → 主動詢問：「請問要處理企劃文件，還是 Unity 程式碼？」
