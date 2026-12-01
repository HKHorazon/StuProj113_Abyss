---
name: dev-report-location
description: ProjectChronos 開發報告固定放在 企劃文件/_progress/開發報告_YYYY-MM-DD.html
metadata: 
  node_type: memory
  type: feedback
  originSessionId: dc3b07ea-57ea-4bd8-8383-4516b6eb9865
  modified: 2026-08-17T05:02:17.500Z
---

ProjectChronos 的開發報告一律放 `企劃文件/_progress/開發報告_YYYY-MM-DD.html`，不要放專案根目錄。單檔獨立 HTML（自帶 style，非 fragment），不走 `/design-html` 產生流程。圖片用相對路徑（`../UI_Mockup/實機截圖/xxx.png`）。

**Why:** 使用者 2026-08-17 明確指示；報告屬於進度追蹤產物，跟 checklist / patch-list 同一個資料夾才好找。

**How to apply:** 每次要寫開發報告時直接建在該資料夾，沿用既有報告的 CSS 樣板（深紫暗色系 + stat-row + commits 卡片 + note/danger 區塊）。相關：[[project-dev-standards]]
