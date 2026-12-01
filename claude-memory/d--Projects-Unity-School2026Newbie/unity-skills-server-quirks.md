---
name: unity-skills-server-quirks
description: 本機 UnitySkills REST 是 2.0.8 版,沒有 /events、/compile/status、/skills/batch;中文選單路徑要用 ascii-escaped JSON 送
metadata:
  type: reference
---

本機 UnitySkills server 在 `http://127.0.0.1:8090`(2026-08 實測版本 2.0.8),比 skill 文件描述的舊:

- **沒有** `/events`、`/compile/status`、`/skills/batch` — 會回 `NOT_FOUND`。要逐一 `POST /skill/<name>`。
- 編譯結果用 `script_get_compile_feedback`(參數 `scriptPath`),`console_get_logs` 的參數是 `limit` / `filter` / `type`,不是 `count`。
- 測試:`test_run_by_name`(`testName`,`testMode`)拿 jobId,再 `test_get_result`;要等 10 秒以上才會從 running 變 completed。
- **中文選單路徑**(例如 `Tools/Flow Tour/跑完整流程並驗證`)直接用 `curl -d` 會被當成亂碼而 `SKILL_ERROR`。要先用 python 把 JSON 寫成 `ensure_ascii=True` 的檔,再 `curl --data-binary @file`。
- Build 用 `editor_execute_menu` 跑 `Tools/Build/Windows x64`,呼叫會立刻回 success,實際完成要輪詢 console log 裡的 `[Build] OK`。

驗證流程見 [[verify-without-screenshots]] 與 [[unity-editor-refresh]]。
