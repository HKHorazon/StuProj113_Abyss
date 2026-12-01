---
name: intent-seed-prealigned
description: intent（q35–39）全面改存留任方向（高分＝想留任），唯一反轉點在 survey.py，DB 有一次性翻向 migration
metadata: 
  node_type: memory
  type: project
  originSessionId: da90729d-20d9-4762-aa4f-51ef4af842ba
---

2026-07-02 起（Horazon 拍板「方向以留任為正向」），`intent`（q35–q39）**全系統統一存為留任方向（高分＝想留任）**：seed `backend/app/seed/responses_2232.json` 已全題 6−x 翻向、新作答入庫時反轉。

**Why:** 對齊 [[survey-spec-structure]] 的留任意願框架（反向題 35/36/38 自動反向計分）與風險分級標準（平均 ≤2.5 高風險 / >3.5 低風險，直接可用）。翻向前 seed 為離職方向、survey.py 反轉 {37,39}，兩套慣例已廢除。

**How to apply:**
- ★唯一反轉點★＝`backend/app/routers/survey.py` 的 `INTENT_REVERSED_QNOS = {35, 36, 38}`（離職方向題入庫前 6−x）；下游（原始資料、信效度、回歸、顯示）一律直接讀，**不可再套 6−x**。
- 舊 DB（Railway／兩台本機）由 `main.py` 的 `migrate_intent_retention` 於啟動時一次性全翻（旗標 `intent_retention_done`；新 seed 灌入時同時立旗標避免重翻）。
- `regression.retention_y` 已改為直接平均（不再 6−x），回歸/信效度數值不變（α=0.874），只有 Item-Total 的 smd 均值翻向。
- 風險名單頁分級可直接用 intent 平均（高＝想留＝低風險），不需再翻向。
- 舊的孤兒檔 `backend/app/seed/intent.json`、`frontend/src/mock/intent.json`（R001–R100 舊 mock）已刪除。

關聯：[[survey-spec-structure]]、[[spec-open-discrepancies]]。
