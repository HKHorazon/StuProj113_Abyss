---
name: export-pdf-script
description: 課程 deck 出 PDF 用 scripts/export_pdf.py（逐頁截圖），別用瀏覽器 window.print（會跑版）
metadata: 
  node_type: memory
  type: project
  originSessionId: f7d53048-0030-46a9-976e-9aef4d246c65
---

課程投影片 deck 產 PDF 用 `python scripts/export_pdf.py <Course>/<Lxx>`（如 `GameEngine/L02`）→ 輸出到專案根目錄 `Lxx.pdf`；給整個課程名（`GameEngine`）則每課都印。

**做法：逐頁「向量列印」。** 對每張 slide：`goTo(i)` 設為 active → `page.emulate_media('screen')`（關鍵！用螢幕 CSS 而非列印 CSS）→ `page.pdf(width='13.333in',height='7.5in',print_background=True,page_ranges='1')` 印出**單頁向量** PDF → fitz `insert_pdf` 合併成一份。文字是真向量（可選取、放大不糊）、每頁合身不裁切。960×540pt(16:9)，20 頁約 18MB（deck 內嵌的截圖 png 資產占多數）。用 file:// 載入、不需 server。依賴 playwright + PyMuPDF(fitz)（皆已裝）。

**兩個必要的收尾（少了就出事）：**
- **合併存檔要 `garbage=4, clean=True, deflate=True`**：20 份 Chromium 單頁各帶一份 CJK 字型＋背景圖，不去重會臃腫到 18MB、嚴格閱讀器打不開；去重後約 8–9MB。
- **匯出時關發光/陰影/模糊**（`FLATTEN_CSS`：`text-shadow/box-shadow/filter/backdrop-filter:none`）：否則 Chromium 把光暈轉成「柔邊透明遮罩 SMask」圖層，PDF 閱讀器逐頁混色會**超慢超卡**。關掉後每頁 0 SMask、開檔飛快；文字/漸層都還在，只少光暈。

**踩過的雷（別再走）：**
- `window.print` / 一次 `page.pdf()` 印整份：走 `@media print`+`100vh` 分頁，Chromium 對 vh／分頁有累積位移，把垂直置中內容上下切掉（標題頂端、圖片底端）；瀏覽器工具列那顆還會轉直向、一張切兩頁。
- 逐頁「截圖」拼 PDF（screenshot→insert_image）：不跑版但整頁變**點陣**，文字糊、暗底有雜邊，使用者嫌「很髒」。→ 改成上面的向量列印才乾淨。
- **關鍵是 `emulate_media('screen')` + 一次只印一張 active slide + `page_ranges='1'`**：既拿到向量、又繞開多頁分頁位移。

**工具列「產出 PDF」按鈕（2026-07-05 起全面不走 window.print）：**
- **線上（GitHub Pages）**：deck HTML 的 `#tbPdf` 改成 HEAD 檢查後下載旁邊的靜態 `L0X.pdf`；拿不到就 alert 提示（絕不退回會跑版的 window.print）。這些 PDF 由 `.github/workflows/pages.yml` 部署時用同一支 `scripts/export_pdf.py` 逐課產生（setup-python + playwright chromium + pymupdf + fonts-noto-cjk），只進 Pages artifact，不進 repo（.gitignore 有 `display/*/L*.pdf` 和 `/L*.pdf`）。
- **本地 edit_server 預覽**：edit_client.js 覆蓋 `#tbPdf.onclick` → `POST /pdf`（export_pdf.render_bytes）即時產生下載。
- **本地命令列**：`python scripts/export_pdf.py <Course>/<Lxx>` 照舊。
相關：[[local-preview-editable]]
