---
name: Relic系統實作狀態與待辦
description: Relic系統本輪完成項目、已知Bug、下一步優先順序
type: project
originSessionId: ee120421-aeb8-42ba-b382-cc3e5e4065ab
---
## 本輪已完成

- `RelicInstanceData`：新增 `List<int> counters`，支援跨戰鬥計數器
- `RelicEffect`：新增 `InitState`、`GetCounter`/`SetCounter`、`ParseTrigger`、`OnStateLoaded`
- `RelicEffectParser`：支援 `trigger(param):action(amount)` DSL 格式
- `RunData`：`relicIds: List<string>` → `relics: List<RelicInstanceData>`，新增 `GetRelicInstance`
- `RelicManager`：新增 `InitFromIds`（測試用），`Init` 改吃 `List<RelicInstanceData>`
- `CardCountRelicEffect`（新）：DSL `card_count(5):gain_block(3)`，跨戰鬥計數
- `TurnEndRelicEffect`（新）：DSL `turn_end:...`
- `BattleStartRelicEffect`（新）：DSL `battle_start:...`
- `OnPlayerDamageTakenEvent`（新）：玩家受傷事件，區別於敵人受傷
- `DamageTakenRelicEffect`：改訂閱 `OnPlayerDamageTakenEvent`
- `BattleModel`：實作 `IRelicActionContext`、`GainEnergy`、`OnCardPlayedEvent` publish、Turn 事件 publish
- `PlayerModel`/`EnemyModel`：實作 `IBuffHolder`（含 reflection-based ApplyBuff）
- `BattleSceneBootstrapper`：接入 RelicManager、BuffEventHandler

## 未解決的 Bug / 缺漏

1. **格擋永不重置**（Critical）：`Player.ClearBlock()` 存在但從未呼叫。應在 `BattleModel.HandleEnemyPhase()` 敵人回合開始前呼叫，並 publish `OnPlayerBlockChangedEvent`
2. **CardCountRelicEffect 計全部牌**：目前計所有出牌，尚未支援只計攻擊牌。需 `CardType` enum + `OnCardPlayedEvent` 帶 cardType
3. **dotnet build 失敗**：`RelicInstanceData.cs`、`IRelicActionContext.cs`、`RelicEffect.cs`、`RelicEffects/`、`RelicEnums.cs` 均為 Unity Editor 外建立的新檔案，Unity 尚未重新產生 `.csproj`。**在 Unity Editor 中開啟一次即可修復，無需改程式碼**

## 下一步優先順序

1. 開 Unity Editor（修復 .csproj）→ 重跑 /ship 確認編譯通過
2. 修格擋重置 bug（BattleModel.HandleEnemyPhase 呼叫 ClearBlock）
3. 戰鬥結束流程（BattleEndState UI + 回地圖）
4. 地圖 → 戰鬥 → 地圖完整接線（RunData 傳遞）
5. UI 系統：選角 & 難度選擇畫面（使用者本輪提到，尚未實作）

**Why:** 使用者要求記住繼續，下次對話從「開 Unity Editor 修 .csproj，再修格擋 bug」開始

**How to apply:** 下次對話開始直接報告這份待辦，不需重新分析現況
