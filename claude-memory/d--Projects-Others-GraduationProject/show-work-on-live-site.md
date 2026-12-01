---
name: show-work-on-live-site
description: 使用者無法從截圖／示意圖判斷 UI，要直接部署到線上看；本機 :5173 也不方便
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 69a02376-0578-49b9-b337-0e11207ccccc
  modified: 2026-08-10T18:42:32.671Z
---

2026-08-11 使用者兩次明講：**「本機不好用」**、**「你的示意圖其實我都看不清楚」**。
Artifact 裡嵌入的縮圖、`/ship-local` 的 http://localhost:5173 對他都無效。

**How to apply:** 前端改動要給他看時，直接走 `/ship`（commit → push → `railway up --service frontend --ci`）
把改動推到 https://graduate-project.up.railway.app，再叫他自己開來看；
不要只丟截圖或本機網址。部署後用 curl 抓線上 CSS/bundle 驗證確實換新
（見 [[railway-deploy-cli-not-webhook]]）。

要做 A/B 配色比較時，寧可**依序部署候選讓他切著看**，或把圖做成一張一個區塊、原尺寸不縮，
不要在一頁裡塞多張縮圖。

**Why:** 用他看不到的媒介討論視覺，等於白做一輪。
