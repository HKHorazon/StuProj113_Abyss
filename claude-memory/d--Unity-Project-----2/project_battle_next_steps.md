---
name: 戰鬥系統下一步規劃
description: 方案A完成後，下一步是方案B（BattleStateMachine完整重構）
type: project
originSessionId: b5419e87-750e-40d2-a8be-5452aa42e760
---
方案A（當前）：修 Bug + 補完戰鬥邏輯，讓一局戰鬥能完整跑完
方案B（下一步）：BattleStateMachine 完整重構，將狀態管理搬進狀態機，每個狀態負責自己的流程控制與輸入 lock

**Why:** 使用者明確指定順序，B需等A可playtest後再動

**How to apply:** 方案A完成後，主動提醒方案B是下一個里程碑
