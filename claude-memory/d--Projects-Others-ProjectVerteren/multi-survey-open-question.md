---
name: multi-survey-open-question
description: 多份問卷的處理規則已於 2026-08-10 拍板（問卷做成篩選器維度、序號字母前綴），spec 已寫
metadata: 
  node_type: memory
  type: project
  originSessionId: 0ad50011-a5f4-47b5-b849-0301372b8ae7
  modified: 2026-08-10T14:36:44.758Z
---

2026-08-10 Horazon 拍板多份問卷的處理規則，spec 在 `docs/superpowers/specs/2026-08-10-multi-survey-design.md`。取代先前「待規劃」狀態。

**決定：**
- 新增問卷**只能複製**現有問卷內容；調整題目、刪除問卷、開放填答控管都**不在這輪**
- 用途是「不同年度／梯次重複施測」＋「測試試填」→ 作答必須依問卷分開
- 作法：`responses` 加 `survey_id`，**「問卷」做成 `demoFilter` 的一個維度**（第一欄、折疊時顯示 問卷+職類、顯示用 `shortName`），預設選現有那份而非全部
- 序號改字母前綴 `A0001`／`B0001`；舊 `R0002`–`R2247` 純換前綴成 `A0002`–`A2247`，15 個舊缺號保留不補，A 下一號接 `A2248`；新問卷從 0001 起**永遠連續無洞**
- `default-v1` fallback 全面移除，`survey_id` 一律必帶

**Why:** 12 個分析頁全部走 `demoFilter`／`demoFilteredIds` 共用管線，把問卷做成篩選維度可讓那 12 頁零改動；另做 Topbar 切換器則要動 12 頁＋6 支端點且違反 CLAUDE.md 的共用篩選器規則。

**How to apply:** 動到問卷／序號／篩選器前先讀那份 spec。相關：[[survey-spec-structure]]、[[completion-definition]]
