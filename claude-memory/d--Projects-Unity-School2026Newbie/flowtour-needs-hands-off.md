---
name: flowtour-needs-hands-off
description: FlowTour 跑的時候使用者若動到滑鼠/鍵盤,會被當成推進操作而產生假 FAIL
metadata:
  type: project
---

FlowTour 是用真實輸入路徑推進流程的,跑的期間人若點了滑鼠或按了鍵,會被當成「玩家操作」提前推進,
於是產生假 FAIL —— 典型症狀是「前影片播放中長條圖是藏的」「前影片播放中還沒進到長條圖」
「轉輪停下顯示英文」「答案下方有英文」這類等固定秒數的時間點檢查同時掛掉。

**Why:** 2026-08-26 有一次 FAIL (4) 是使用者在旁邊操作造成的,不是程式問題;
我當時誤判成 domain reload 後的卡頓。

**How to apply:** 看到這幾項 FAIL 先問是不是有人動到,或直接原封不動重跑一次再判斷,
不要開始改程式。驗證方式見 [[verify-without-screenshots]]。
