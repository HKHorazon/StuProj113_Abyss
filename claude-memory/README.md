# Claude 記憶備份

來源：C:\Users\user\.claude\projects\<專案>\memory\，原樣複製（2026-12-01）。

## d--Projects-Others-Document

- [推含學生個資的 commit](./d--Projects-Others-Document/push-student-pii-private-repo.md) — private repo，說推就推，被擋直接重試，別停下來問
- [Obsidian LLM Wiki 安裝進度](./d--Projects-Others-Document/obsidian-llm-wiki-setup.md) — 外掛檔案就位，卡在 vault 從沒被 Obsidian 開過

## d--Projects-Others-GraduationProject

- [Railway deploy is CLI, not webhook](./d--Projects-Others-GraduationProject/railway-deploy-cli-not-webhook.md) — `git push` doesn't deploy; run `railway up --service <svc> --ci`
- [正式站個資／權限漏洞清單](./d--Projects-Others-GraduationProject/pending-p0-privacy-fixes.md) — 2026-08 全部結案；學號不遮是裁示不修，別再提
- [CLAUDE.md 重整裁示](./d--Projects-Others-GraduationProject/claude-md-restructure-decisions.md) — Railway 為唯一部署現實；規則留 CLAUDE.md、conventions skill 瘦身
- [要看成果就部署到線上](./d--Projects-Others-GraduationProject/show-work-on-live-site.md) — 截圖與本機 :5173 他都看不清／不方便，前端改動直接 `/ship` 給他看

## d--Projects-Others-HK-homework

- [init-hw 先討論批改方式](./d--Projects-Others-HK-homework/inithw-discuss-grading-first.md) — 執行 /init-hw 時先和用戶討論測試如何批改
- [TronClass 匯出已含分數](./d--Projects-Others-HK-homework/tronclass-export-has-scores.md) — 作業xlsx 的「作業批改」分頁有最終成績/評語/網址，已批改者沿用跳過

## d--Projects-Others-Project114AR

- [期中報告書填寫進度](./d--Projects-Others-Project114AR/midterm-report-progress.md) — output/期中報告書.docx 已填完（甘特圖除外）；老師張仕明、地點教室等已確認內容

## d--Projects-Others-Project114Web

- [Poster Spec](./d--Projects-Others-Project114Web/poster-spec.md) — 海報輸出規格：高120cm×寬90cm、300dpi（14173×10630px）

## d--Projects-Others-ProjectVerteren

# Memory Index

- [Survey question metadata](./d--Projects-Others-ProjectVerteren/survey-question-metadata.md) — 每單題要記 所屬/題目序號/完整題目/簡寫題目
- [Completion definition](./d--Projects-Others-ProjectVerteren/completion-definition.md) — 完成需過四關，不可隨意標完成
- [Survey spec structure](./d--Projects-Others-ProjectVerteren/survey-spec-structure.md) — 問卷49題組成/反向題35,36,38/風險分級兩套標準；規格藍本在 Doc_MD
- [Spec open discrepancies](./d--Projects-Others-ProjectVerteren/spec-open-discrepancies.md) — 規格三處不一致待 Horazon 確認
- [Intent seed pre-aligned](./d--Projects-Others-ProjectVerteren/intent-seed-prealigned.md) — intent 全面改存留任方向（高＝想留），唯一反轉點 survey.py {35,36,38}，下游不可再套 6−x
- [Ship before proceeding](./d--Projects-Others-ProjectVerteren/ship-before-proceeding.md) — commit 完要先 /ship 推上 GitHub 再進下一階段（雙機同步）
- [Backend function comments](./d--Projects-Others-ProjectVerteren/backend-function-comments.md) — 每個 backend 函式上方加一行中文註解說明是哪項計算，規範在 CLAUDE.md
- [Subagent spend limit](./d--Projects-Others-ProjectVerteren/subagent-spend-limit.md) — subagent-driven-development 大型 plan 全套三階段審查會撞帳號月額度，可精簡或改主對話直接驗證
- [Excel native chart](./d--Projects-Others-ProjectVerteren/excel-native-chart.md) — 匯出原生圖表機制/兩個致命坑/IPA 散點圖外觀下一波修
- [Multi-survey decisions](./d--Projects-Others-ProjectVerteren/multi-survey-open-question.md) — 多份問卷規則已拍板：問卷做成篩選維度、序號字母前綴，spec 已寫
- [Migrations unverified on real DB](./d--Projects-Others-ProjectVerteren/migrations-unverified-on-real-db.md) — 開發機可實跑 migration：免安裝 PostgreSQL 開 5433；001–016 已於 2026-09-14 驗過，017 隨 2026-09-26 Railway 部署跑過
- [Export live verification](./d--Projects-Others-ProjectVerteren/export-live-verification.md) — 匯出功能上線後要用瀏覽器實際下載 .xlsx 回本機檢查，單元測試不算驗過
- [Backup mechanism unverified](./d--Projects-Others-ProjectVerteren/backup-mechanism-unverified.md) — 備份已改原生 pg_dump + OS 排程（院內不用 Docker），仍未實跑：缺裝了 PostgreSQL 的機器
- [CI gaps deferred](./d--Projects-Others-ProjectVerteren/ci-gaps-deferred.md) — CI 只跑 frontend 測試、backend pytest 與 CodeQL 未進 CI；GitHub Pages 展示站已移除（repo private，對外 404）
- [Delivery bundle pending](./d--Projects-Others-ProjectVerteren/delivery-bundle-pending.md) — 交付壓縮檔現況；待決：附免安裝 Python（A 方案）與 pack.sh 自動產 .sha256，Horazon 說之後再弄

## d--Projects-Others-Slides2026

- [Local preview editable](./d--Projects-Others-Slides2026/local-preview-editable.md) — ship/ship-local 統一用 edit_server.py（可改字，serve 整個專案根目錄），別用唯讀 http.server
- [Export PDF script](./d--Projects-Others-Slides2026/export-pdf-script.md) — 出 PDF 用 scripts/export_pdf.py，別用 Microsoft Print to PDF（壞檔）
- [md middle-file on-demand](./d--Projects-Others-Slides2026/md-middle-file-on-demand.md) — work/<Course>/L0X.md 不再常駐，HTML 是唯一正本，只在批量校稿時臨時產生
- [No CSS-uppercase identifiers](./d--Projects-Others-Slides2026/no-css-uppercase-identifiers.md) — 課程 style.css 的 title/name 類 class 不可 text-transform:uppercase，會把 class 名稱大寫弄錯
- [Preview index on style talk](./d--Projects-Others-Slides2026/preview-index-on-style-talk.md) — 建新 skill／課程談到風格，先開 _misc/主題試色/index.html 給使用者看，再討論要不要新風格
- [Frame term unified](./d--Projects-Others-Slides2026/frame-term-unified.md) — frame 一律寫「幀」，每門課第一次提到要順帶講 FPS
- [Case example rules](./d--Projects-Others-Slides2026/case-examples-rules.md) — 案例頁：圖不自己畫、不寫「課堂引用」、不爆雷

## d--Projects-Others-UnityDictionary

- [影片不強調快捷鍵](./d--Projects-Others-UnityDictionary/video-shortcut-emphasis.md) — 操作以按鈕／滑鼠為主，快捷鍵最多帶一句

## d--Projects-Others-suitability-check

- [No invented content rule](./d--Projects-Others-suitability-check/feedback_no_invented_content.md) — 適性檢核產出必須有來源資料或使用者確認，禁止自行補寫
- [Title strict match](./d--Projects-Others-suitability-check/feedback_title_strict_match.md) — 5-2 業界經歷職稱欄必須等於證明書「工作職稱」欄，不可拿「工作內容描述」中的角色當職稱

## d--Projects-Others-use-tronclass

- [活動型別中文名與建立 payload](./d--Projects-Others-use-tronclass/tronclass-activity-types-and-payload.md) — 58 個型別名抄自站台 bundle；material 用 other_resources 免上傳，homework 的 rubric_id 必填
- [挖 TronClass 端點的路數](./d--Projects-Others-use-tronclass/tronclass-endpoint-discovery-playbook.md) — 方法在 endpoints.md；章節 CRUD 翻 bundle 找不到，回 200 不等於寫進去
- [「git push」的意思](./d--Projects-Others-use-tronclass/git-push-means-commit-and-push-main.md) — 自己 commit 全部改動並直接推 main，不開分支不先問
- [這台怎麼啟動 web](./d--Projects-Others-use-tronclass/run-on-this-machine.md) — 沒有 uv，直接用 C:\Python314\python.exe web.py

## d--Projects-Student-Proj112-Horror

- [Reply in Chinese](./d--Projects-Student-Proj112-Horror/reply-in-chinese.md) — 回覆一律用繁體中文
- [音效庫位置](./d--Projects-Student-Proj112-Horror/sfx-library.md) — 找音效去 D:\Projects_Unity\GAssets\My project

## d--Projects-Student-Proj112-Music

- [Project overview](./d--Projects-Student-Proj112-Music/project-overview.md) — 夢中課室節奏遊戲，資料夾結構與最新 Unity 版本位置
- [歌曲編號](./d--Projects-Student-Proj112-Music/song-numbering.md) — 歌 1–4 對照，歌與關卡對應待定
- [Unity 試玩技巧](./d--Projects-Student-Proj112-Music/unity-playtest-tips.md) — autoPlay、結算預覽選單、背景不更新時用 playmode_step 截圖
- [git push 認證](./d--Projects-Student-Proj112-Music/git-push-auth.md) — GCM 已存 HKHorazon，push 可直接做；失敗時請使用者重跑 github login

## d--Projects-Student-Proj113-Yesterday

﻿- [Git LFS for large files](./d--Projects-Student-Proj113-Yesterday/git-lfs-large-files.md) — binaries must go through LFS

## d--Projects-Unity------DLike

- [MetaMorph 專案概要](./d--Projects-Unity------DLike/project-dlike-overview.md) — ARPG 單機商業、Unity 2D、build 極度多變、逐模組開發、保留連線可能、路徑與企劃位置
- [Prefab 優先](./d--Projects-Unity------DLike/feedback-prefab-first.md) — 內容大多做成 Prefab/Variant，數值改在 Prefab，場景只擺實例

## d--Projects-Unity-----2

# Memory Index

- [feedback_git_auto.md](./d--Projects-Unity-----2/feedback_git_auto.md) — git 低風險指令自動執行，不需逐步確認
- [project-dev-standards](./d--Projects-Unity-----2/project_dev_standards.md) — 規範集中在專案 CLAUDE.md；/utest 自動測試；專案路徑 d:\Projects_Unity\個人專案2
- [dev-report-location](./d--Projects-Unity-----2/dev_report_location.md) — 開發報告放 企劃文件/_progress/開發報告_YYYY-MM-DD.html
- [new-machine-setup](./d--Projects-Unity-----2/reference_new_machine.md) — 換電腦清單在 docs/新電腦設定.md
- [使用者說「網頁」的意思](./d--Projects-Unity-----2/feedback_web_means_local_pages.md) — 指本機的資料編輯器或企劃文件網站，不清楚就兩個都給

## d--Projects-Unity-AlgoArt

# Memory Index

- [AlgoArt 專案位置與架構](./d--Projects-Unity-AlgoArt/algoart-project-location.md) — 真專案在 AlgorithmArt；場景元件架構、批次建置與 Unity.exe 不等待陷阱

## d--Projects-Unity-CardDisplay

# Memory Index

- [Use Unity skills without asking](./d--Projects-Unity-CardDisplay/feedback_use_skills_without_asking.md) — Always execute Unity REST skills autonomously, never ask for permission first
- [Card System Status](./d--Projects-Unity-CardDisplay/project_card_system_status.md) — 實作進度、兩個未解決問題（視差傾斜、文字顯示）、技術筆記

## d--Projects-Unity-EduRobot

# Memory Index

- [Player rotation (top-down)](./d--Projects-Unity-EduRobot/player-rotation-topdown.md) — 主角俯視角度定案 Euler(90,0,0)，別重設 identity
- [Dialogue canvas prefab layout](./d--Projects-Unity-EduRobot/dialogue-canvas-prefab-layout.md) — 對話 UI 版面以 DialogueCanvas.prefab 為準，使用者手調過，別動 builder 預設值

## d--Projects-Unity-School2026Newbie

- [Background video handling](./d--Projects-Unity-School2026Newbie/background-video-handling.md) — VP8 transcode + CameraFarPlane + runInBackground; H.264 transcode freezes via WMF
- [驗證要做但不用截圖](./d--Projects-Unity-School2026Newbie/verify-without-screenshots.md) — 跑 FlowTour 確認無 error 即可,不再產出 PNG
- [Unity 不會自動 refresh](./d--Projects-Unity-School2026Newbie/unity-editor-refresh.md) — 改完檔案要用 unity-skills 跑 asset_refresh / scene_load,否則使用者「沒看到有改」
- [UnitySkills server 版本差異](./d--Projects-Unity-School2026Newbie/unity-skills-server-quirks.md) — 2.0.8 沒有 /events 等新端點,中文選單路徑要 ascii-escaped
- [FlowTour 跑的時候不要碰](./d--Projects-Unity-School2026Newbie/flowtour-needs-hands-off.md) — 人為操作會產生假 FAIL,先重跑再判斷
- [等美術素材再改畫面/影片](./d--Projects-Unity-School2026Newbie/waiting-on-art-assets.md) — Build/Windows 的 exe 刻意落後 source,不用一直提醒重 build
- [heredoc 會吃掉反斜線](./d--Projects-Unity-School2026Newbie/bash-heredoc-eats-backslashes.md) — 寫 C# \n / YAML \uXXXX 前先用 chr(92) 或 Write 工具

## d--Unity-Project-----2

# Memory Index

- [ProjectChronos 專案概覽](./d--Unity-Project-----2/project_chronos.md) — Unity 6 Roguelike Deck-builder，Slay the Spire 類型，單機，視覺自理
- [企劃文件 vs 程式碼工作規則](./d--Unity-Project-----2/feedback_planning_vs_code.md) — 明確說企劃才改 .md；描述模糊時主動詢問
- [使用 UniTask 進行非同步開發](./d--Unity-Project-----2/feedback_unitask.md) — 所有 async/await 一律用 UniTask，不用原生 Task
- [回應風格規範](./d--Unity-Project-----2/feedback_response_style.md) — 直接給結果、不前言不總結、工具後只報結果、程式碼完整其他簡短
- [戰鬥系統下一步規劃](./d--Unity-Project-----2/project_battle_next_steps.md) — 方案A完成後下一步是方案B（BattleStateMachine完整重構）
- [BattleTestConfigSO 未來擴充項目](./d--Unity-Project-----2/project_battle_test_config_so.md) — 未來補：神器、狀態效果初始值、玩家/敵人當前血量

## d--UnityDictionary

# Memory Index

- [專案術語：篩選區](./d--UnityDictionary/feedback_terminology.md) — 搜尋/難度/主題 統稱「篩選區」

## d--VibePage

# Memory Index

- [User Role](./d--VibePage/user_role.md) — 大學教授，開發 VibeWeb 靜態網頁工具輔助日常學術工作

