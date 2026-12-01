---
name: verify-without-screenshots
description: "改完要實際驗證(跑起來/看 console),但不需要產出截圖給使用者看"
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 832974a3-af3f-439f-a911-1de61c5c9583
  modified: 2026-07-29T18:11:24.986Z
---

改動後仍要實際驗證(進 Play mode 跑流程、確認無 console error),但**不要再截圖**。

**Why:** 使用者 2026-07-30 說「之後不需要截圖了 但你驗證還是要做」——截圖只是當時確認畫面用的一次性需求,驗證本身才是要求。

**How to apply:** 用 `Assets/Editor/FlowTour.cs`(選單 Tools ▸ Flow Tour)自動跑完 Scene0→Scene1→Scene2→ending 的流程,靠 console log/error 判斷成敗,不必回報或附上 PNG。相關:[[background-video-handling]]
