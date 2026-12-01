---
name: feedback-web-means-local-pages
description: 使用者說「網頁」時指的是本機的資料編輯器或企劃文件網站，不是要我做新頁面
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 3ed7bcf1-a3c8-429b-b620-f698f750896a
  modified: 2026-08-20T18:17:14.760Z
---

使用者在 ProjectChronos 專案裡說「網頁」時，指的是**既有的兩個本機頁面**之一，不是要我新做一個頁面或 Artifact：

1. **編輯器** — `tools/GameDataEditor.html`（瀏覽器編輯 `GameData.xlsx`）
2. **企劃網頁** — `企劃文件HTML/index.html`（企劃文件的 HTML 版）

兩個都由 `tools/serve.py` 從專案根目錄服務，啟動指令 `tools\GameDataEditor.cmd`，預設 port 8777：
- http://127.0.0.1:8777/tools/GameDataEditor.html
- http://127.0.0.1:8777/企劃文件HTML/index.html

**Why:** 我曾把「能用網頁讓我看新角色嗎」理解成要產出新的 Artifact 頁面，但他要的是打開既有工具看資料。

**How to apply:** 聽到「網頁」先給這兩個網址；分不出是哪一個就**兩個都給**（使用者明講過「你不清楚就都給我」）。真的要新做頁面時他會明說。相關：[[project-dev-standards]]
