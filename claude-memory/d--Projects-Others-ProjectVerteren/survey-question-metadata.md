---
name: survey-question-metadata
description: Per-question metadata fields to track for each survey single-question (所屬/題目序號/完整題目/簡寫題目)
metadata: 
  node_type: memory
  type: project
  originSessionId: 2ca2bc7d-29d3-4e92-9a4b-1327e5e83381
---

每一「單題」需記住的四個欄位：

- **所屬**：題目歸屬，三類之一 — `基本`（人口/背景變項）、`構面N`（八大留任構面之一，如 構面1）、`留任`（留任意願題）。
- **題目序號**：
  - 若 所屬=`基本` → 記住語意化代號，如 `工作`、`性別`、`年資` 等。
  - 若 所屬=`構面` 或 `留任` → 記住 `Q3` 這類題號。
- **完整題目**：題目全文。
- **簡寫題目**：約 10 字的精簡標籤，用於圖表/表格顯示。

對應 mock 資料：`frontend/src/mock/surveys/survey-default.json` 內各 section 的 `questions[]`（demographics 為基本題，構面題在各構面 section）。八大構面見 [[CLAUDE.md]] 列表。
