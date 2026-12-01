---
name: obsidian-llm-wiki-setup
description: _obsidian vault 的 Karpathy LLM Wiki 外掛安裝進度，卡在「Obsidian 從沒開過這個 vault」
metadata:
  node_type: memory
  type: project
  originSessionId: 8c6ea91b-7763-4cfc-8e3f-4416e4697dbd
  modified: 2026-09-25T05:11:42.568Z
---

2026-09-25 暫停，下次接手用。

**已完成（都已 commit 並 push）**

- 外掛檔案已放進 `D:\Projects_Others\Document\_obsidian\.obsidian\plugins\karpathywiki\`
  （`main.js` / `manifest.json` / `styles.css`，版本 1.27.2，抓自 GitHub release `GD4AI/obsidian-llm-wiki`）
- `_obsidian\.obsidian\community-plugins.json` 已寫入 `["karpathywiki"]`
- `.gitignore` 加了 `_obsidian/.obsidian/plugins/`（main.js 4.1 MB）
- Obsidian 本體已升到 1.13.7，在 `D:\Users\user\AppData\Local\Programs\Obsidian\Obsidian.exe`
  （注意：使用者的 AppData 在 **D:**，不在 C:）
- `D:\Users\user\AppData\Roaming\obsidian\obsidian.json` 已手動寫入 vault 註冊

**卡在哪**

使用者在 Obsidian 設定裡找不到 Karpathy LLM Wiki。原因是
`_obsidian\.obsidian\` 底下只有手動放的 `app.json` 與 `community-plugins.json`，
缺 `workspace.json` / `appearance.json` / `core-plugins.json` ——
這些是 Obsidian 開啟 vault 時必然生成的，代表**這個 vault 從來沒被 Obsidian 實際開過**，
外掛因此沒載入。手寫 `obsidian.json` 註冊是否真的生效未經驗證。

**下次的第一步**

確認使用者有沒有真的啟動 Obsidian.exe 並看到 `_obsidian` vault。
沒有的話改走手動：Obsidian → Open folder as vault → 指到
`D:\Projects_Others\Document\_obsidian`，第一次開會跳「Trust author and enable plugins」。
開完再回頭看 `.obsidian\` 有沒有長出那幾個檔來驗證。

**最後一哩路我做不到**：API key 存在系統 SecretStorage，沒有檔案可寫，只能由使用者在 GUI 填。

**課表已經不需要外掛**：115-1 的 19 份 PDF 已用 `course-parse-pdf` 抽成 193 筆，
我直接手動生成了 14 個班級 entity 頁與 `concepts/115-1開課一覽.md`（commit `392ae4d`）。
外掛真要 ingest 的話，對象是 `notes\結案\` 那三份還沒進圖譜的定稿。
相關：[[push-student-pii-private-repo]]
