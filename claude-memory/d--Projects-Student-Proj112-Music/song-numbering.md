---
name: song-numbering
description: 遊戲歌曲已改用編號 1–4（Songs/N.ogg + Charts/N.mc），歌與關卡對應之後再做
metadata:
  node_type: memory
  type: project
  originSessionId: e46fe7ce-b667-4043-be51-21d32a9f8ddd
  modified: 2026-10-30T06:37:00.672Z
---

2026-10-30 使用者要求把歌改成編號：1＝Open Playground Loop、2＝new1、3＝new2（目前分別在關1/2/3），4＝Arcade Groove（新完成，尚未放進關卡）。對照表寫在 README.md「歌曲編號」。同日改成關3 用歌4，歌3 暫不使用。

**Why:** 使用者說「到時候再做歌與關卡的對應」——之後會要求重新分配歌到關卡。
**How to apply:** 改關卡對應時，在 GameScene 的 RhythmManager.levels 換 chart/music（同編號成對），並更新 README 表格的「目前用在」欄。相關：[[project-overview]]
