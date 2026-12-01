---
name: tronclass-export-has-scores
description: TronClass 匯出 xlsx 的「作業批改」分頁已含分數/評語/網址，已批改者直接沿用、跳過
metadata: 
  node_type: memory
  type: project
  originSessionId: 7f6b487a-9218-4fb3-83e9-4a1d81085b18
---

TronClass 匯出的「個人作業_作業N_作業資料_*.xlsx」有 `作業批改` 分頁，欄位含 帳號／姓名／狀態／最後一次作業版本內容（學生交的網址）／最終成績／評語。

**Why:** 老師常已在 TronClass 給過部分學生分數，這些人不必重批，分數與評語可直接沿用到 名單成績.md，省掉重複工作。

**How to apply:** /init-hw 或批改前先讀該 xlsx 的 `作業批改` 分頁。有「最終成績」者 → 已批改，標記並把分數+評語填進 名單成績.md，跳過。只批「補繳／有提交但無分數」者。學生網址優先從該分頁「最後一次作業版本內容」取；若該欄是文字或缺漏，再用 PyMuPDF(fitz) 從學生 PDF 的 link annotation URI 抽取。相關：[[inithw-discuss-grading-first]]
