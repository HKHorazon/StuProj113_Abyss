---
name: tronclass-activity-types-and-payload
description: TronClass 建立活動的型別對照與 payload 來源——中文名抄自站台 bundle，payload 已實機驗證
metadata: 
  node_type: memory
  type: project
  originSessionId: 193ca232-8f08-4606-8f98-bde69aa42af6
  modified: 2026-09-01T18:38:45.744Z
---

2026-09-02：`tron/api.py` 的 `create_activity()` 支援 `web_link` / `page` /
`material` / `homework`，所有型別都吃 `start_time` / `end_time`。
**payload 已由另一個 session 在課程 264639 實機 POST 驗證過**（測試資料已刪）。
關鍵：`material` 走 `other_resources: [{name, link}]` 就能建，不必先上傳檔案；
`homework` 的 `rubric_id` 是必填，少送會 400。

活動型別的中文名（「參考檔案」而不是「教材」等 58 個）**原封抄自站台 JS bundle 的
`activityType`**，放在 `api.TYPE_LABEL`，由 `GET /data/types` 供給前端。

**Why:** 這兩件事都不是能猜的 —— 型別中文名猜錯會跟老師在 TronClass 上看到的對不起來；
payload 的必填欄位是靠 400 訊息一個個問出來的。重新實作時照抄，不要自己翻譯或推測。

**How to apply:** 改動 `ACTIVITY_KINDS` / `HOMEWORK_DEFAULTS` 之後，
用 `python -m tron.api --probe 273720`（0 名學生的課）重跑驗證；它會建完再刪。
`endpoints.md` 的「✅ 建立活動的 payload 已實機驗證」一節有完整必填清單。

相關：[[tronclass-write-endpoints-overwrite]]
