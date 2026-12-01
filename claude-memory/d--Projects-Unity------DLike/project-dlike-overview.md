---
name: project-dlike-overview
description: MetaMorph（資料夾 DLike）是 Diablo/PoE 類單機商業 ARPG，Unity 2D，核心是 build 極度多變，逐模組開發，保留連線可能
metadata: 
  node_type: memory
  type: project
  originSessionId: ea608271-5575-4d0b-af87-e11e110335db
  modified: 2026-09-19T08:13:07.946Z
---

專案代稱 **MetaMorph**（資料夾名 DLike）：Diablo / Path of Exile 類單機商業 ARPG，Unity 2D。Unity 專案在 `D:\Projects_Unity\個人專案_DLike\MetaMorph\`，企劃在 `D:\Projects_Unity\個人專案_DLike\企劃文件\00_總覽.md`（已決定/待決定/模組進度都以那份為準）。Claude 透過 UnitySkills（Unity 套件 2.8.3 + 全域 skill 2.8.3）操作 Unity 編輯器，使用者需在 `Window > UnitySkills` 開 server；沒開時只能讀 `%LOCALAPPDATA%\Unity\Editor\Editor.log` 檢查編譯。模組進度看各模組企劃文件的「進度」段。project skills 裝在 `D:\Projects_Unity\個人專案_DLike\.claude\skills\`（只裝 Claude Code，不裝 Codex）。

設計核心：build 要非常多變。代稱 MetaMorph 只是作者的自我期許，不是變身玩法，不要把變身當成設計方向提出來。

**Why:** 使用者要求一個 module 一個 module 製作；build 多變是他們指定的核心賣點；他們要求保留一點連線的可能性（2026-09-19）。
**How to apply:** 一次只做一個模組，做完可玩可測才進下一個。不寫網路程式碼，但遵守總覽裡的「連線預留原則」（穩定 ID、輸入轉指令、玩家非單例、可 seed 的 RNG、結算集中、狀態與表現分開）。多人合作是「保留彈性」，不是承諾要做；若做是開房制（非 MMO），排在拍賣場之後（模組 16）。屬性、物品、技能、天賦的資料設計要讓各來源的修正可以互相組合（這是核心需求，不算過度設計）。
