---
name: spec-open-discrepancies
description: 規格藍本三處不一致，待 Horazon 確認
metadata: 
  node_type: memory
  type: project
  originSessionId: 42b9aa12-591c-47af-822b-f812e6a0905e
---

[Doc/Doc_MD/問卷結構、統計名詞及用法.md](Doc/Doc_MD/問卷結構、統計名詞及用法.md) 內三處不一致，Horazon 確認結果：

1. **基本資料**：✅ 確認為 **9 項**（性別、年齡、院所層級、職類、總年資、現職年資、月薪、婚姻、子女數），文件寫「10 題」為誤。
2. **多元迴歸自變數**：✅ 確認為 **8 構面**（含主管支持），「7 構面」為漏字。
3. **個人風險分析（刪除線段）**：⏳ 尚未確認，先擱置——個人層級是否保留待定。

**Why:** 這是大部分開發目標的來源規格（見 [[survey-spec-structure]]），不一致會影響資料庫欄位與分析頁面實作。
**How to apply:** 實作對應頁面前先確認；確認後更新本記憶與規格 MD。
