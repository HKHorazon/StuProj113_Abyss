using UnityEngine;

// 古神心跳（實作規格 §11）：平常 42，供電中加速，斷電後慢慢回到 42
public class Heartbeat : MonoBehaviour
{
    public float CurrentBpm { get; private set; }

    AudioSource source;
    float timer, bpmAtOff, sinceOff = 999f;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = ProcAudio.Thump;
        source.spatialBlend = 0f;
        bpmAtOff = Tuning.I.heartbeatBase;
        Generator.PowerChanged += OnPower;
    }

    void OnDestroy() => Generator.PowerChanged -= OnPower;

    void OnPower(bool on)
    {
        if (on) return;
        bpmAtOff = CurrentBpm;
        sinceOff = 0f;
    }

    void Update()
    {
        var T = Tuning.I;
        var g = Generator.Instance;
        sinceOff += Time.deltaTime;
        CurrentBpm = Bpm(Generator.Powered, g ? g.Progress : 0f, bpmAtOff, sinceOff,
            T.heartbeatBase, T.heartbeatPoweredPeak, T.heartbeatRecoverTime);
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        source.Play();
        timer += 60f / CurrentBpm;
    }

    public static float Bpm(bool powered, float progress, float bpmAtOff, float sinceOff,
        float baseBpm, float peak, float recoverTime) =>
        powered ? Mathf.Lerp(baseBpm, peak, progress) : Mathf.Lerp(bpmAtOff, baseBpm, sinceOff / recoverTime);
}
