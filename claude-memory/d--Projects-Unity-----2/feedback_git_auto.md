---
name: feedback_git_auto
description: git 操作偏好：低風險指令自動執行，不需逐步確認
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 8489617f-541c-4f7e-9362-16f165a5f46b
---

低風險 git 指令（status、add、commit、log、diff）直接執行，不詢問確認。

**Why:** 使用者覺得每個步驟都問一次確認很繁瑣。

**How to apply:** hcommit 流程中，staging、commit、amend 等標準操作直接執行。只在真正破壞性操作（force push、reset --hard、刪分支）前才停下確認。
