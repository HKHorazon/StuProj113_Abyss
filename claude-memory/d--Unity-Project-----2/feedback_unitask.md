---
name: 使用 UniTask 進行非同步開發
description: ProjectChronos 專案要使用 UniTask 處理所有 async/await，不用原生 Task
type: feedback
originSessionId: cdf4f9c1-f6b6-4478-bf90-635f5c8933b9
---
凡涉及非同步操作（動畫等待、資源載入、戰鬥流程延遲等），一律使用 UniTask，不使用 C# 原生 `Task`。

**Why:** 使用者明確要求安裝 UniTask，並表示開發時要在應該用的地方使用它。UniTask 在 Unity 中零 GC Alloc，比原生 Task 更適合遊戲環境。

**How to apply:**
- `async UniTask` 取代 `async Task`
- `await UniTask.Delay(...)` 取代 `await Task.Delay(...)`
- `await UniTask.Yield()` 取代 `await Task.Yield()`
- 載入資源（Addressables）時使用 UniTask 擴充方法
- 需要 `using Cysharp.Threading.Tasks;`
