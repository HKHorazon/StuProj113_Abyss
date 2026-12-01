---
name: git-push-means-commit-and-push-main
description: 使用者說「git push」＝自己把全部改動 commit 並直接推 main，不要開分支也不要先問
metadata:
  node_type: memory
  type: feedback
  originSessionId: 76b22711-9f65-4c96-b1d3-7b2a46576201
  modified: 2026-09-26T05:19:57.126Z
---

在這個 repo，使用者只會丟一句「git push」。那句話包含 commit：把當下所有改動
`git add -A`、寫好 commit message、直接推 `origin main`。

**Why:** 這是他一個人的工具專案，整條歷史都在 main 上，開分支只會多一次合併。
他丟那句話的時候已經看過結果了，不是要我再確認一次。

**How to apply:** 收到「git push」就做完整套：`git add -A` → commit（訊息用繁中，
條列這輪改了什麼、為什麼）→ `git push origin main`，最後回報 `舊SHA..新SHA`。
一輪動到好幾件事就寫在同一個 commit 裡並講清楚，除非拆得開。

相關：[[tronclass-endpoint-discovery-playbook]]
