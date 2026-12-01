---
name: background-video-handling
description: How to add a looping background video in this Unity URP project (VP8 transcode + CameraFarPlane)
metadata: 
  node_type: memory
  type: feedback
  originSessionId: b962d368-3816-4f4b-8c20-e988827deb13
  modified: 2026-07-21T17:42:31.946Z
---

在這個專案(Unity 6000.3 URP)加背景影片,一律照這流程做 —— 使用者明確要求「以後的影片這樣處理」。

**Why:** 原始 mp4 常是非 baseline H.264、時間戳異常 → Unity 播放會頓。用 Unity 匯入器轉碼成 **H.264 會讓 Windows Media Foundation 卡死**(`Color primaries 0 unsupported` → `isPrepared` 卡在 false → 整個遊戲凍住、不能操作)。轉碼成 **VP8** 由 Unity 自己的解碼器處理、繞過 WMF,才會順(實測 1080p30 影格以 ~30fps 即時推進)。

**How to apply:**
- VideoClip 匯入器:`importer.defaultTargetSettings` → `enableTranscoding=true`, `codec=VideoCodec.VP8`, `bitrateMode=High`, `spatialQuality=High`, `resizeMode=OriginalSize`,然後 `SaveAndReimport()`。(平台名稱用 `defaultTargetSettings`,不是 `GetTargetSettings("Default")` —— "Default" 不是合法 build target 名。)
- 顯示:相機掛 VideoPlayer,`renderMode=CameraFarPlane`(URP 這版可用、實測有顯示),`isLooping+playOnAwake` 原生循環,不需自訂腳本。RenderTexture+RawImage 也可,但別為此加跨場景 preloader(過度設計)。
- 一定要開 `PlayerSettings.runInBackground=true`,否則編輯器/視窗失焦時影片(整個遊戲)會暫停。
- 影片檔用 Git LFS(`*.mp4`,112MB 超過 GitHub 100MB 上限)。

驗證心法:用 unity-skills REST 自動化時編輯器無焦點,VideoPlayer 常 `isPrepared=false`/`frame=-1`(暫停假象);要讀 `frame` 是否隨時間推進才算真的在播。相關痛點見 [[unity-skills-rest-automation]]。
