---
name: ci-gaps-deferred
description: CI 只跑 frontend 測試、backend pytest 與 CodeQL 都還沒進 CI — Horazon 決定先跳過
metadata:
  node_type: memory
  type: project
  modified: 2026-09-15
---

2026-09-04 提出、Horazon 回「先跳過 記著」的 CI 缺口，尚未處理：

1. `.github/workflows/ci.yml` **只跑 `npm run test`＋build（frontend）**，backend 的 112 個
   pytest 從未在 CI 跑過。
2. CI 不碰任何部署目標：正式站（Railway）由 push 自行觸發建置，交付目標是院內離線原生安裝。
3. `.github/workflows/` 沒有 CodeQL，但「源碼掃瞄與弱點掃瞄無中高風險報告書」是合約交付項
   目第 12 項（見 `/doc-check` skill）。

**Why:** 不是不知道，是排序後決定晚點做——現階段瓶頸在 Horazon 逐頁確認功能（Status.vue 有
25 頁卡在「後端完成待確認」），不在 CI。

**2026-09-15 更新：** 原本的 `deploy.yml` 會把前端部署到 GitHub Pages 當展示站，但 repo 是
private、Pages 對外 404（等於死站），已改名 `ci.yml` 並刪掉所有 Pages 步驟，只留測試與 build。
要給人看系統一律給 Railway 前端網址（文件站 `/#/docs` 免登入）。

**How to apply:** 之後要補時從 backend pytest 開始（成本最低、擋得住最多退化）。相關但獨立的
驗證缺口見 [[migrations-unverified-on-real-db]]、[[backup-mechanism-unverified]]、
[[export-live-verification]]。
