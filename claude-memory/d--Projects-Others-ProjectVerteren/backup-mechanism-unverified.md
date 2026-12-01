---
name: backup-mechanism-unverified
description: 備份機制已改原生 pg_dump + OS 排程（不用 Docker），仍從未實跑過，缺一台裝了 PostgreSQL 的機器
metadata: 
  node_type: memory
  type: project
  modified: 2026-09-12T12:25:21.200Z
  originSessionId: dd2203bc-afbf-45ab-b82b-f38142def2b5
---

2026-09-12 Horazon 決定**院內不用 Docker 交付**，改原生安裝（PostgreSQL 安裝檔 + Python venv/uvicorn
+ 前端 dist + nginx）。備份機制跟著改：`scripts/backup-db.sh` 拿掉自帶的 while+sleep 排程迴圈，
改成**跑一次就結束**，排程交給 OS（Linux crontab／Windows 工作排程器配 Git Bash）；
`restore-db.sh` 拿掉所有 `docker compose` 指令、改直接 `pg_restore`，停後端那步改要操作者自己確認。
`docker-compose.yml` 的 `db-backup` 服務已刪（跑一次就退出的腳本配 `restart: unless-stopped`
會無限重啟）。連線資訊兩支腳本一律走標準 `PG*` 環境變數。步驟寫在 `DEPLOY.md` §5（安裝）／§6（備份）。

**整套仍從未實跑過。** 只驗到 `bash -n` 語法。阻礙從「沒有 Docker」變成「**開發機沒有 PostgreSQL**」
（連 `psycopg2` 都沒裝，跟 [[migrations-unverified-on-real-db]] 同一個根因）。依
[[completion-definition]] 四關，這項只能停在「後端完成待確認」，`Status.vue` 已照實標，不可標完成。

**Why:** 改原生安裝後驗證門檻其實降低了——只要有一台裝了 PostgreSQL 16（含 Command Line Tools）
的機器就能跑 `bash scripts/backup-db.sh`，不必再裝 Docker Desktop 或 WSL2。

**How to apply:** 驗收要跑的四件事寫在 `Deliver/系統測試報告書.md` 5.4 第 5 項：
①院內機器安裝完成後跑一次 `bash scripts/backup-db.sh`，確認 `backups/` 產出 dump、
`backup_status.txt` 是 `OK` ②設排程（cron／工作排程器）③隔日複查 `backup_status.txt`
④做一次還原演練並記日期。**不要自己挑時機去做，等 Horazon 說。**

院內機器的**作業系統 2026-09-12 時仍未確定**，所以 DEPLOY.md 凡有差異的步驟（服務常駐、排程、路徑）
都 Windows 與 Linux 兩套並列。確定之後可以把另一套刪掉收斂文件。

相關：[[export-live-verification]]（同樣是「寫完了但要實機驗收才算數」的待辦）
