---
name: git-push-auth
description: GitHub push 靠 Git Credential Manager 存的 HKHorazon 帳號；push 失敗要使用者自己跑 git credential-manager github login
metadata:
  node_type: memory
  type: reference
  originSessionId: d05ad25e-006c-49a2-b818-4a3cf026d3f6
  modified: 2026-11-17T05:38:49.131Z
---

2026-11-10 使用者跑過 `git credential-manager github login`，之後 Claude 這邊 commit / push 都正常（Claude 的環境 GCM_INTERACTIVE=never、GIT_TERMINAL_PROMPT=0，不能跳登入視窗）。Windows 憑證裡 Sourcetree / GitHub for Visual Studio 的舊紀錄 GCM 讀不到。目前開發在 `main`（`result-faces-hold-style` 已快轉合併進 main）。

**How to apply:** 再出現「could not read Username… terminal prompts disabled」就請使用者在 VS Code 終端機重跑那行 login，不要嘗試繞過認證。相關：[[project-overview]]
