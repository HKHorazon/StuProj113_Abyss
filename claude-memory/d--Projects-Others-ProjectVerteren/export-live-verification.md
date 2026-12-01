---
name: export-live-verification
description: 匯出 Excel 功能上線後要用瀏覽器實際下載檔案回本機驗收，不能只靠單元測試
metadata: 
  node_type: memory
  type: project
  originSessionId: a3f25861-e83c-4efa-8452-8b75fa12abef
  modified: 2026-08-14T09:36:34.029Z
---

2026-08-14 起：Horazon 要求匯出 Excel 功能**上線後**，要用 browser-use／webapp-testing 技能實際開瀏覽器登入後台、按各頁的「匯出 Excel」把 .xlsx 下載回專案資料夾，再逐一檢查內容與原生圖表，才算驗過。

**Why:** 單元測試（`frontend/src/utils/exporter.spec.js`、`frontend/src/views/admin/export-build.spec.js`）只驗到 OOXML 字串與 build() 不炸；圖表是手插進 zip 的原生 OOXML，寫壞時 Excel 只會說「檔案損毀」，唯一可靠的驗收是拿真檔案開來看。這也符合 [[completion-definition]] 的四關（Horazon 確認功能正確那一關）。

**2026-08-14 已做過一輪**：8 頁全下載並檢查完，檔案在 `D:\Projects_Others\ProjectVerteren\Verify\export-20260814\`（`Verify/` 已進 .gitignore）。抓到兩個單元測試看不到的 bug：換頁後匯出按鈕消失（`useExport` 卸載時序）、說明頁把問卷印成 `surveyId`／`default-v1` 原始鍵。兩者已修但**尚未重新部署驗證**。另留一件未修：`filterLabel` 在 9 個頁面各寫一份、都把問卷顯示成內部 id，應收成 store 共用 getter。

**尚未查完（下次接手點）**：實測到換頁會「卡住」——網址與標題換了、側欄兩個項目同時亮，但主內容還停在上一頁（截圖見證：標題「留任意願分析」配 IPA 的缺口圖與象限卡）。從乾淨重載連點 5 頁不會發生，連點更多頁後出現。懷疑是 `AdminShell.vue` 的 `<transition name="page" mode="out-in">` 在 transitionend 沒觸發時卡住 leave，永遠不換內容。與匯出無關、非本輪改壞，但會讓任何換頁測試的結果不可信，量測前務必先確認主內容真的換了（比對 `<h1>` 與內容關鍵字，不能只看 `location.hash`）。

**驅動瀏覽器的兩個坑**（下次照做）：(1) Brave 若已在跑就接不上 CDP，改用 Edge 配獨立 `--user-data-dir` 最省事；(2) **必須等資料載完再按匯出**——匯出按鈕在 mount 當下就出現，但那時 `computable` 還是 false，會匯出「樣本不足」的空檔。要輪詢到頁面沒有「載入中」且內容夠長才點。

**How to apply:** 需要兩樣東西才能執行——(1) 改動已 push 且 Railway 部署完成、(2) 部署網址。**帳密不要跟 Horazon 要，也不要自己填登入表單**：開好瀏覽器後停下來請他手動登入，他登入完再繼續操作匯出。下載目錄放專案內並記得加進 `.gitignore`（實際匯出檔含醫院資料，不可進版控）。要檢查的重點：各分頁是否齊全、圖表分頁在 Excel 裡是否真的畫得出來（散點／折線 ROC／堆疊長條／圓餅四種）、數值精度是否為全精度而非二次進位。
