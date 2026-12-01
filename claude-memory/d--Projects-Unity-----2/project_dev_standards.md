---
name: project-dev-standards
description: ProjectChronos 開發規範所在位置、測試方式、程式碼索引工具
metadata: 
  node_type: memory
  type: project
  originSessionId: 381fb203-fbcc-45c8-8cef-0c5832330f77
  modified: 2026-08-07T09:59:11.909Z
---

規範集中在專案 `d:\Projects_Unity\個人專案2\CLAUDE.md`；測試走 `/utest` skill。

程式碼索引：2026-08-07 起移除 graphify，改用 CodeGraph（`.codegraph/`，已 gitignore）。查架構優先用 `codegraph_explore` MCP 工具或 `codegraph explore "<query>"`，改完程式跑 `codegraph sync`（DoD 第 3 步）。

**Why:** 使用者要求全面改用 codegraph，graphify 產物與 PreToolUse hook 皆已刪除。
**How to apply:** 不要再提 graphify / graphify-out / GRAPH_REPORT.md。

相關：[[feedback-git-auto]]
