---
name: local-preview-editable
description: 本地預覽投影片一律用可編輯的 edit_server.py；ship/ship-local 已統一改成只用這支，不再有唯讀 http.server 選項
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 93feeeea-7dbe-46bb-a22d-81c6a5f01b7c
---

使用者要求：本地預覽 Slides2026 課程投影片時，一律要能「就地編輯文字」，不要用唯讀的 `python -m http.server`。

**Why:** ship-local skill 原本預設起 `python -m http.server`（純靜態、唯讀），使用者打開後無法改字；後來 `ship` skill 的步驟 3 也各自起了一次唯讀 server，造成「同一專案兩種本地連結、一種能編一種不能」的混亂。2026-07-06 已把兩個 skill（`ship`、`ship-local`）的本地伺服器步驟都改成同一支 `scripts/edit_server.py`，不再有唯讀分支。

**How to apply:** 背景執行 `python scripts/edit_server.py`（不要用 `http.server`）。現況（2026-07-06 之後）：
- serve **整個專案根目錄**（不是只有 `display/`），所以網址含 `/display/` 前綴，例如 `http://localhost:<port>/display/GameEngine/L01.html`；`_misc/` 等 `display/` 外的資料夾也能開。
- 自動挑 **8080–8099** 中第一個空 port（背景啟動、不阻塞對話）。
- 對含 `data-t` 的 deck 頁自動注入 `__edit_client.js`（工具列右側 ✏️ 編輯）；沒有 `data-t` 的頁面（index、`_misc/主題試色` 等）原樣顯示，不掛編輯器。
- 存檔（POST /save）**直接寫進 HTML 的 `[data-t]` 槽**，不再經過 `work/<Course>/L0X.md`——中繼檔已改成 on-demand，日常編輯完全不需要它，也不用事先跑 `html_to_content.py`。見 [[md-middle-file-on-demand]]。
