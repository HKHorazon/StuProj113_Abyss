---
name: backend-function-comments
description: 每個 backend 函式定義正上方都要加一行中文註解，說明是在做哪一項計算/操作
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 7d8a1165-1a20-4a27-9eea-6442dce0054b
---

`backend/` 下每一個函式（`def`/`async def`，含 routers、analysis、core、services、main、scripts；models/schemas 因無函式不適用）的定義正上方（decorator 之上）都要補一行繁體中文 `#` 註解，說明這個函式在計算或處理哪一項邏輯。

**Why:** Horazon 明確要求「所有 backend function 應該加上中文註解，說明這是計算哪一個，不需要解釋內部內容」——只要點出這是哪一項計算/操作，不要逐行解釋實作細節。範圍確認為整個 backend（不只 analysis 統計計算函式）。

**How to apply:** 新增或修改 backend 函式時，比照補上一行 `#` 註解（放在任何 decorator 之上，讓它像是整個宣告的說明）。規範已寫入專案 `CLAUDE.md`（新增「Backend 函式註解規範」段落），可直接參考該處的範例格式。2026-07-10 已對全 backend 現有函式（約 113 個，分 analysis/routers/core+services+main+scripts 三組並行處理）補齊一輪。
