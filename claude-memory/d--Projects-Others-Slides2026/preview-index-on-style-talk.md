---
name: preview-index-on-style-talk
description: 建新 skill／新課程時只要談到「風格/主題」，先開 _misc/主題試色/index.html 給使用者看，並討論要不要新增風格
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 55852ae9-26dd-4564-9084-08dcce790a2b
  modified: 2026-09-26T05:18:13.320Z
---

在 Slides2026，建立新 skill 或新課程的過程中，只要話題碰到「風格 / 主題 / theme / 配色」，不要直接自己挑一個開始做：先用 `ship-local`（`scripts/edit_server.py`）開 `D:\Projects_Others\Slides2026\_misc\主題試色\index.html` 給使用者看現有風格清單，再跟他討論夠不夠用、需不需要做一個新的。

**Why:** `_misc/主題試色/`（原 `_preview/`）是所有既有主題的實際樣張（aurora / binary / editorial / ember / excalidraw / kraft / nebula / obsidian / porcelain / sakura / sakura-dark / slate / unreal），使用者要用看的決定（show, don't tell），不是聽描述決定。自己猜風格會白做。

討論後決定要做的新風格，樣張也一律放進 `_misc/主題試色/`（新增 `_misc/主題試色/<name>.html` 並在 `_misc/主題試色/index.html` 的清單加一張卡），讓藝廊永遠是全部風格的唯一總表。

**How to apply:** 給連結時遵守 [[local-preview-editable]]（edit_server、每次新 port），URL 單獨一行不加任何 markdown 或標點。
