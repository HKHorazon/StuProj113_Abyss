---
name: unity-playtest-tips
description: 透過 UnitySkills REST 試玩/截圖這個 Unity 專案時的坑與工具（autoPlay、預覽選單、背景不更新）
metadata:
  node_type: memory
  type: reference
  originSessionId: 6f52b784-104f-4d55-a232-cca4db1eeee3
  modified: 2026-11-03T06:54:22.634Z
---

- RhythmManager 有 `autoPlay` 欄位（Play 中用 component_set_property 設在 GameManager 上）可自動打完整首。
- GameScene Play 中可執行選單 `Tools/預覽結算畫面（Play 中）/SSS|SS|S|A|B` 直接叫出結算畫面。
- Unity 視窗在背景時 Play Mode 常常不前進、scene_screenshot 不寫檔：先 editor_playmode_step（frames 100）推進，再截圖並 step 3 幀才會寫出 Assets/Screenshots/*.png；截完要刪掉。
- 專案 runInBackground 是關的，Unity 不在前景時遊戲不會前進；step 也推不動音樂（暫停時音樂不走、SongBeat 為 0），所以要看音符飛行或長按，得請使用者把 Unity 切到前景。
- 編輯模式截圖拍不到 Screen Space Overlay UI，要進 Play Mode。
- curl 傳中文選單路徑要用 UTF-8 檔案 `--data-binary @file`，直接 -d 會亂碼。
- 使用者可能同時在用編輯器：動場景前先 scene_get_info 看 isDirty，做完切回原本場景。

相關：[[project-overview]]
