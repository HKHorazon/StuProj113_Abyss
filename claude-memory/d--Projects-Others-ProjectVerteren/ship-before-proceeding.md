---
name: ship-before-proceeding
description: commit 完（spec/plan/功能）要立刻 /ship 推上 GitHub，不要累積本地 commit 才繼續下一階段
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 18f032e4-851f-4fb5-9000-b49282ed9c54
---

Horazon 指示（2026-07-02）：commit 之後要**先 /ship（push）再繼續下一階段**，例如設計文件、實作計畫 commit 完就先 ship，才開始實作。

**Why:** 本專案雙機開發靠 GitHub 同步（見 CLAUDE.md Multi-Machine Workflow），本地未推的 commit 會讓另一台機器拿不到最新狀態。

**How to apply:** brainstorm 的 spec、writing-plans 的 plan、或任何 commit 落地後，主動跑 `/ship` 推送，不等使用者提醒；再進入下一步（實作、審查等）。
