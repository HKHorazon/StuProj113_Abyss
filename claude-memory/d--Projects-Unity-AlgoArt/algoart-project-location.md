---
name: algoart-project-location
description: AlgoArt 工作目錄是空的，真正的 Unity 專案在 D:\Projects_Unity\AlgorithmArt
metadata: 
  node_type: memory
  type: project
  originSessionId: 4b1d2570-4f15-458b-9554-21d115cfa968
---

工作目錄 `d:\Projects_Unity\AlgoArt` 是空資料夾；實際專案是 `D:\Projects_Unity\AlgorithmArt`（Unity 6000.3.14f1，URP 17.3，Input System），程式碼在 `Assets/AlgoArt/`（Core / Artworks / Resources / Shaders / Editor），場景 `Assets/Scenes/AlgoArt.unity`。`Assets/AlgorithmArt/` 是舊版遺留，別動。

2026-07-09 起改為場景元件架構（原 ArtGallery 已拆掉）：OrbitCamera（相機）、EffectSwitcher（←→切特效）、AutomationChannel（Temp/algoart_cmd.txt 指令：shot/show/dump）、各特效掛在 Effects 子物件上，參數全部 Inspector 可調。編輯器選單「AlgoArt → 建立場景物件」可重建階層；批次模式：`Unity.exe -batchmode -quit -projectPath <專案> -executeMethod AlgoArt.EditorTools.AlgoArtSceneBuilder.BuildAndSave`。

注意：PowerShell 的 `&` 不會等 Unity.exe（GUI 程式）結束，exit 0 只代表啟動成功——要用 log 尾行「Exiting batchmode successfully」確認完成。專案裝有 unity-skills REST bridge（port 8090-8100，`/health` 探測），編輯器開著時才可用。

unity-skills REST 用法（實測 2.0.9）：一律 `POST /skill/{name}`（GET 會 404）；body 含中文要用 UTF-8 bytes + `charset=utf-8`，否則變 ??；好用 skills：`editor_execute_menu`（menuPath）、`scene_save`、`editor_play`/`editor_stop`/`editor_get_state`、`component_set_serialized_property`（參數名是 path/componentType/propertyPath/value）、`console_get_logs`（type/limit）、`asset_refresh`。Play mode 視覺驗證流程：editor_play → 寫 Temp/algoart_cmd.txt（show n / shot 絕對路徑.png）→ 讀圖。所有作品顏色改用 Gradient（基底類每幀烘 64 點上傳 `_Gradient`，`colorCycleSpeed` 控制變色循環）。目前 5 個作品：Lorenz、Curl、IFS、Swirl（Rankine 渦）、MathSwirl（維基「螺旋函數」S=sin(k·cos r − n·θ)，粒子沿等值線流動；平面圓盤，OrbitCamera pitch 要調高約 60 才看得到花瓣圖樣，預設 pitch 12 近側視）。
