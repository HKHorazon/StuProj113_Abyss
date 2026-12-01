---
name: excel-native-chart
description: Excel 匯出原生圖表機制、已知坑、待調整（IPA 散點圖外觀下一波修）
metadata: 
  node_type: memory
  type: project
  originSessionId: 3a7b93b2-0a51-4498-92ea-e9b226f9ef8e
  modified: 2026-07-25T10:36:22.142Z
---

匯出 Excel 的原生圖表（Excel 自己重繪、非圖片）機制在 `frontend/src/utils/exporter.js`：ExcelJS 產資料/meta 頁 → JSZip 手寫注入 OOXML chart XML。第一頁固定 meta「說明」頁。圖表在 IPA 匯出彈窗以獨立「圖表」勾選群組控制（每種圖表一個 checkbox item，可選要不要產出），build 回 `{ sheets, charts, meta }`。

**兩個踩過的致命坑（勿重蹈）：**
1. chart XML 不能含 Excel 不接受的非標準元素（散點 `dLbls` showSerName、`numCache/strCache`、`autoTitleDeleted`、`smooth`、`varyColors`）否則 Excel 判「損毀/需修復」。做法：拿 openpyxl 產同款圖逐元素對齊當藍本（openpyxl 產出必為 Excel 合法）。
2. JSZip `generateAsync` 必須用 `type:'uint8array'`（二進位），不可用 `type:'array'`（普通數字陣列）——瀏覽器 `new Blob([array])` 會字串化毀掉整個 zip，Excel 判「檔案格式或副檔名無效」。node 的 `Buffer.from(array)` 讀得回所以 node 自我檢查抓不到，只有瀏覽器會壞。`saveBuffer` 已加防呆轉 Uint8Array。

**狀態（2026-07-25）**：IPA 四象限散點圖已在真 Excel 確認能開、有畫出。**Horazon 說圖片外觀不滿意，下一波再修改**（顏色/標籤/象限視覺等）。bar/col 產生器已就緒但尚未接任何頁。驗證用 scratchpad `check.mjs`（含迴歸鎖定斷言）。
