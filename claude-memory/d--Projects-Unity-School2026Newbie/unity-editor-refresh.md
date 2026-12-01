---
name: unity-editor-refresh
description: 改完檔案要透過 unity-skills REST 呼叫 asset_refresh + scene_load，Unity 不會自己抓到磁碟改動
metadata: 
  node_type: memory
  type: feedback
  originSessionId: db9f1517-6d20-4128-80f3-b5cdca4ada0d
  modified: 2026-08-02T09:26:58.892Z
---

Unity Editor 常駐開著時不會自動 refresh：直接改磁碟上的 `.cs` 不會編譯，改 `.unity` 也看不到（編輯器記憶體是舊的），改 `.meta` 還會被 Unity 覆寫回去。

**Why:** 使用者回報「沒看到有改」兩次，兩次都是這個原因，不是程式錯。

**How to apply:** 動完檔案就用 unity-skills（port 8090）跑
`asset_refresh` → 輪詢 `debug_check_compilation` → 改過場景就 `scene_load` 重載 → `editor_execute_menu` 跑 `Tools/Flow Tour/跑完整流程並驗證` → `console_get_logs` 確認 0 error（見 [[verify-without-screenshots]]）。
不要靠改 `.meta` 調貼圖匯入設定，改用 Editor 腳本的 `TextureImporter`，或乾脆選不吃匯入型別的做法（如 RawImage + Texture2D）。
