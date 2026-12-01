# Memory Index

- [Survey question metadata](survey-question-metadata.md) — 每單題要記 所屬/題目序號/完整題目/簡寫題目
- [Completion definition](completion-definition.md) — 完成需過四關，不可隨意標完成
- [Survey spec structure](survey-spec-structure.md) — 問卷49題組成/反向題35,36,38/風險分級兩套標準；規格藍本在 Doc_MD
- [Spec open discrepancies](spec-open-discrepancies.md) — 規格三處不一致待 Horazon 確認
- [Intent seed pre-aligned](intent-seed-prealigned.md) — intent 全面改存留任方向（高＝想留），唯一反轉點 survey.py {35,36,38}，下游不可再套 6−x
- [Ship before proceeding](ship-before-proceeding.md) — commit 完要先 /ship 推上 GitHub 再進下一階段（雙機同步）
- [Backend function comments](backend-function-comments.md) — 每個 backend 函式上方加一行中文註解說明是哪項計算，規範在 CLAUDE.md
- [Subagent spend limit](subagent-spend-limit.md) — subagent-driven-development 大型 plan 全套三階段審查會撞帳號月額度，可精簡或改主對話直接驗證
- [Excel native chart](excel-native-chart.md) — 匯出原生圖表機制/兩個致命坑/IPA 散點圖外觀下一波修
- [Multi-survey decisions](multi-survey-open-question.md) — 多份問卷規則已拍板：問卷做成篩選維度、序號字母前綴，spec 已寫
- [Migrations unverified on real DB](migrations-unverified-on-real-db.md) — 開發機可實跑 migration：免安裝 PostgreSQL 開 5433；001–016 已於 2026-09-14 驗過，017 隨 2026-09-26 Railway 部署跑過
- [Export live verification](export-live-verification.md) — 匯出功能上線後要用瀏覽器實際下載 .xlsx 回本機檢查，單元測試不算驗過
- [Backup mechanism unverified](backup-mechanism-unverified.md) — 備份已改原生 pg_dump + OS 排程（院內不用 Docker），仍未實跑：缺裝了 PostgreSQL 的機器
- [CI gaps deferred](ci-gaps-deferred.md) — CI 只跑 frontend 測試、backend pytest 與 CodeQL 未進 CI；GitHub Pages 展示站已移除（repo private，對外 404）
- [Delivery bundle pending](delivery-bundle-pending.md) — 交付壓縮檔現況；待決：附免安裝 Python（A 方案）與 pack.sh 自動產 .sha256，Horazon 說之後再弄
