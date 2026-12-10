using UnityEditor;
using UnityEngine;

// 雛型純邏輯的自我檢查：跑選單，Console 出現 SELF-CHECK PASS 才算過
public static class PrototypeSelfCheck
{
    [MenuItem("Abyss/雛型邏輯自我檢查")]
    public static void Run()
    {
        int fails = 0;
        void Check(bool ok, string what)
        {
            if (ok) return;
            fails++;
            Debug.LogError("SELF-CHECK FAIL: " + what);
        }

        Check(Mathf.Approximately(Noise.Attenuate(4f, 0, 3f), 4f), "沒關門時有效距離 = 路徑長");
        Check(Mathf.Approximately(Noise.Attenuate(4f, 2, 3f), 36f), "兩扇關著的門 = 路徑長 × 9");

        Check(Generator.FuelAfterPowerEnd(0, false) == 1, "任務沒完成、燃油 0 → 補到 1");
        Check(Generator.FuelAfterPowerEnd(0, true) == 0, "任務完成就不補");
        Check(Generator.FuelAfterPowerEnd(1, false) == 1, "還有燃油就不動");

        var s = Locker.Breath.Normal;
        float t = 0f;
        Locker.StepBreath(ref s, ref t, true, 0.1f, 8f, 2f);
        Check(s == Locker.Breath.Holding, "按住右鍵開始屏息");
        bool exhaled = false;
        for (int i = 0; i < 81 && !exhaled; i++) exhaled = Locker.StepBreath(ref s, ref t, true, 0.1f, 8f, 2f);
        Check(exhaled && s == Locker.Breath.Exhaling, "屏息 8 秒後強制換氣");
        Locker.StepBreath(ref s, ref t, true, 1f, 8f, 2f);
        Check(s == Locker.Breath.Exhaling, "換氣 2 秒內按住也不能再屏息");
        Locker.StepBreath(ref s, ref t, true, 1.1f, 8f, 2f);
        Check(s == Locker.Breath.Normal, "換氣結束回到正常");
        s = Locker.Breath.Holding;
        t = 0f;
        Check(Locker.StepBreath(ref s, ref t, false, 0.1f, 8f, 2f), "提早放開也會換氣");

        Check(Mathf.Approximately(Heartbeat.Bpm(true, 0f, 42f, 0f, 42f, 70f, 15f), 42f), "剛供電 42");
        Check(Mathf.Approximately(Heartbeat.Bpm(true, 1f, 42f, 0f, 42f, 70f, 15f), 70f), "供電結束時 70");
        Check(Mathf.Approximately(Heartbeat.Bpm(false, 0f, 70f, 15f, 42f, 70f, 15f), 42f), "斷電 15 秒後回到 42");

        if (fails == 0) Debug.Log("SELF-CHECK PASS");
    }

    [MenuItem("Abyss/雛型情境檢查（Play 模式）")]
    public static void RunScenario() => new GameObject("ScenarioCheck").AddComponent<PrototypeScenarioCheck>();

    [MenuItem("Abyss/雛型情境檢查（Play 模式）", true)]
    static bool CanRunScenario() => EditorApplication.isPlaying;
}
