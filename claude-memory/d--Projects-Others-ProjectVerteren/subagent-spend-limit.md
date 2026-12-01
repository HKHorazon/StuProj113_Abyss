---
name: subagent-spend-limit
description: 執行 subagent-driven-development（每 task 派實作+2 審查 subagent）曾在中途撞到帳號月度花費上限
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 7d8a1165-1a20-4a27-9eea-6442dce0054b
---

在這個帳號上執行 subagent-driven-development 流程（每個 plan task 都派 implementer + spec-reviewer + code-quality-reviewer 三個 subagent）時，跑到第 3 個 task 的第 3 個 subagent 就撞到「monthly spend limit」而 API 錯誤中斷。

**Why:** 大型 plan（例如本次 7-task 的敘述統計頁功能）若每個 task 都堅持三個 subagent 全套跑，總 subagent 呼叫量很快超過帳號額度；當下改為直接由主對話（我自己）用 Read/Edit/Bash 執行剩餘 task，跳過 spec/quality reviewer 的 agent 派工，改成自己直接讀 diff 驗證。

**How to apply:** 之後若再用 subagent-driven-development 執行多 task 的 plan，先評估 task 數與預期 subagent 總量；若 plan 較大（5+ task），可考慮：(a) 先詢問使用者是否要全套三階段審查、還是接受精簡（例如只在關鍵/風險較高的 task 派 reviewer，其餘由主對話直接驗證），或 (b) 一撞到 spend limit 就順勢切換成主對話直接執行＋自行驗證，不需要每次都重新嘗試 Agent 呼叫。這不影響工作品質太多，因為主對話仍可用 Bash 跑測試/build、用 git diff 逐行核對程式碼是否符合規格。
