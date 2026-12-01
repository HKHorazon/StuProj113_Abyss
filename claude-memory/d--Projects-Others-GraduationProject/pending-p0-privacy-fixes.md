---
name: pending-p0-privacy-fixes
description: 正式站（公開、真實學生資料）的個資／權限漏洞清單 — 2026-08-28 已修大半，剩三項未做
metadata:
  node_type: memory
  type: project
  originSessionId: 915b6eee-87ff-4e42-ba94-95eab284c3a6
  modified: 2026-08-28T16:00:19.763Z
---

正式站是**公開在網路上、放真實學生資料**。2026-08-10 議定的清單，2026-08-28 已隨
「分組 × 頁面三階存取權」一起 ship（commit 67e02b7、764792f）。

**已修（2026-08-28）**
1. ~~審查分數未登入可讀~~ → `/reviews`、`/reviews/{id}/scores` 走 `require_view("reviews")`，guest 預設 none（實測 403）。
2. ~~`GET /teachers` 無 auth~~ → 公開＋遮蔽，跟著「組別列表」的權限走（未登入看到「張O明」）。
3. ~~權限表只有前端在看~~ → `backend/app/pageperm.py` 是唯一授權來源，`require_edit / require_view / require_admin`，沒有 row 就是 none（fail-closed）。姓名遮蔽也跟著權限走（`hides_names`），不再只看有沒有登入。
4. 遷移地雷（已修但要記住）：0008 把舊的 `page_permissions.viewer` 欄套到 guest，一度讓正式站的異動紀錄／文件輸出變成未登入可讀；0009 把 guest 除 students/groups 外全部歸零。**動權限預設值的遷移，一定要 deploy 後直接 curl 線上 API 檢查 guest 看得到什麼。**

**已修（2026-08-29，commit db75f98 / 9dfa086）**
5. 管理員帳號不可刪除：`DELETE /accounts` 遇到分組 `is_admin` 的帳號回 400（要刪先改分組），帳號管理列表也不顯示刪除鈕。
6. CORS 拿掉 `allow_credentials=True`。

**使用者裁示：不修**
- **學號不遮**：未登入時姓名遮成「蔡O勳」但 `student_id`（U1125104）原樣回傳。2026-08-29 使用者明確說「沒關係」——不要再提報這一項，除非他自己問起。

7. 管理員不能自我降級／自我停用（commit 9dfa086）：`PATCH /accounts` 對「操作者＝被改的帳號」擋停用與移出管理員分組。別的管理員仍可調整你，所以系統永遠留得住至少一個管理員。清單至此全部結案。

**How to apply:** 改完走 `/ship`（見 [[railway-deploy-cli-not-webhook]]）才會上線；動到權限預設值的遷移，部署後直接 curl 線上 API 檢查 guest 看得到什麼。
