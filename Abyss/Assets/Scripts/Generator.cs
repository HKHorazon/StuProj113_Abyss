using System;
using UnityEngine;

// 發電機與燃油（實作規格 §9）
public class Generator : MonoBehaviour, IInteractable
{
    public static Generator Instance { get; private set; }
    public static bool Powered => Instance && Instance.powered;
    public static event Action<bool> PowerChanged;

    public int fuel = 2;  // ⚠️暫定 U2：每層需要 1 份 + 1 份備用
    public TextMesh panel;
    public Light[] emergencyLights;

    bool powered;
    AudioSource hum;
    public float Remaining { get; private set; }
    public float Progress => powered ? 1f - Remaining / Tuning.I.powerDuration : 0f;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        hum = gameObject.AddComponent<AudioSource>();
        hum.clip = ProcAudio.GeneratorHum;
        hum.loop = true;
        hum.spatialBlend = 1f;
        hum.rolloffMode = AudioRolloffMode.Linear;
        hum.maxDistance = 30f;
        hum.volume = 0.7f;
        SetLights(false);
        RefreshPanel();
    }

    public void Interact(PlayerTools player)
    {
        if (powered)
        {
            SetPower(false);  // 隨時可以手動關閘，用掉的燃油不退
            return;
        }
        if (fuel < 1)
        {
            ProcAudio.PlayAt(ProcAudio.Deny, transform.position, 0.6f);
            return;
        }
        // ponytail: 雛型沒有重試點（死亡 = 重載場景），正式版在這裡建立重試點
        fuel--;
        Remaining = Tuning.I.powerDuration;
        SetPower(true);
    }

    void Update()
    {
        if (!powered) return;
        Remaining -= Time.deltaTime;
        if (Remaining <= 0f) SetPower(false);
    }

    void SetPower(bool on)
    {
        powered = on;
        if (!on)
        {
            Remaining = 0f;
            fuel = FuelAfterPowerEnd(fuel, GameFlow.TaskComplete);
        }
        if (on) hum.Play();
        else hum.Stop();
        ProcAudio.PlayAt(ProcAudio.Clunk, transform.position, 1f);
        SetLights(on);
        RefreshPanel();
        PowerChanged?.Invoke(on);
    }

    // 燃油保底：任務沒完成又沒燃油時補到 1 份，不提示（實作規格 §9）
    public static int FuelAfterPowerEnd(int fuel, bool taskComplete) => !taskComplete && fuel == 0 ? 1 : fuel;

    void SetLights(bool on)
    {
        foreach (var l in emergencyLights) l.enabled = on;
    }

    void RefreshPanel() => panel.text = $"燃油：{fuel}";
}
