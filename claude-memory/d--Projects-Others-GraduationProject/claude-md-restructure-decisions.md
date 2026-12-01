---
name: claude-md-restructure-decisions
description: 2026-08-10 使用者對 CLAUDE.md 與 conventions skill 的兩項裁示（Railway 唯一、規則留 CLAUDE.md）
metadata: 
  node_type: memory
  type: project
  originSessionId: 915b6eee-87ff-4e42-ba94-95eab284c3a6
  modified: 2026-08-09T19:03:38.080Z
---

2026-08-10 省思 CLAUDE.md 後，使用者做了兩項決定，尚未實作：

1. **Railway 是唯一現實。** CLAUDE.md 的 Tech Stack 仍寫 Hosting = DigitalOcean/Vultr，並宣稱「Portability is the guiding constraint / docker compose up」，與實際 `railway up` 部署矛盾。要改成以 Railway 為主，`docker-compose.yml` 降級為「未來自架的備案」，不再宣稱可攜性是首要約束。
2. **規則留在 CLAUDE.md，skill 瘦身。** `backend-conventions` / `frontend-conventions` 兩個 project skill 與 CLAUDE.md 的 rules 內容重複、需手動同步。裁示：敘述性規則以 CLAUDE.md 為唯一來源，skill 只保留程式碼模板。

同時待辦的 CLAUDE.md 過時項（皆已核對過原始碼）：
- `PAGES` 實際 10 頁（`frontend/src/stores/permissions.js`），CLAUDE.md 只列 8，漏 `group-order` 組別排序與 `reviews` 審查評分。
- 結構圖漏 `app/audit.py`、`app/privacy.py`，以及 `routers/audit.py`、`routers/permissions.py`、`routers/reviews.py`。
- Auth 表格寫「editor vs. viewer」，實際是三角色 + 每頁權限表。
- Design docs 清單漏 `docs/審查評分設計規劃.md`、`docs/異動紀錄修復紀錄.md`、`docs/專題製作評分辦法.md`。
- `TODO.md` 整份已完成（Dark Tech 統一已成為 CLAUDE.md 規範），應刪除。

**Why:** 文件與程式碼分岔會讓後續任何模型照著錯的規則寫出錯的東西；「Read endpoints take no auth」那條就是這樣變成真實漏洞的（見 [[pending-p0-privacy-fixes]]）。

**How to apply:** 下次處理文件時一次做完，不要只補單點。
