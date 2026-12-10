using System;
using System.Collections.Generic;
using UnityEngine;

// ponytail: 雛型用程式合成的音效，正式音效從 GAssets 音效庫挑來替換
public static class ProcAudio
{
    const int Rate = 22050;
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    static readonly System.Random rng = new System.Random(7);
    static float lowpass;

    public static AudioClip Buzz => Get("buzz", 1f, t =>
        0.25f * (Sin(90, t) + 0.5f * Sin(180, t) + 0.25f * Sin(270, t)) * (0.6f + 0.4f * Sin(23, t)));
    public static AudioClip GeneratorHum => Get("hum", 1f, t =>
        0.3f * (Sin(50, t) + 0.6f * Sin(100, t) + 0.3f * Sin(150, t)) + 0.05f * White());
    public static AudioClip Thump => Get("thump", 0.6f, t =>
        0.9f * (Sin(55, t) * Env(t, 0f, 14f) + 0.7f * Sin(48, t) * Env(t, 0.25f, 16f)));
    public static AudioClip Knock => Get("knock", 0.45f, t =>
        0.8f * (Sin(210, t) + 0.6f * White()) * (Env(t, 0f, 45f) + Env(t, 0.22f, 45f)));
    public static AudioClip Step => Get("step", 0.12f, t => 0.7f * Low(0.3f) * Env(t, 0f, 35f));
    public static AudioClip Breath => Get("breath", 1.8f, t => 0.5f * Low(0.15f) * Mathf.Sin(Mathf.PI * t / 1.8f));
    public static AudioClip Pant => Get("pant", 0.5f, t => 0.4f * Low(0.2f) * Mathf.Sin(Mathf.PI * t / 0.5f));
    public static AudioClip Click => Get("click", 0.03f, t => White() * Env(t, 0f, 200f));
    public static AudioClip Radio => Get("radio", 3f, t =>
        0.5f * White() * (0.7f + 0.3f * Sin(3, t)) + 0.2f * Sin(800, t) * (Sin(2, t) > 0f ? 1f : 0f));
    public static AudioClip Slide => Get("slide", 0.6f, t => 0.5f * Low(0.1f) * Mathf.Sin(Mathf.PI * t / 0.6f));
    public static AudioClip Deny => Get("deny", 0.3f, t => 0.3f * Mathf.Sign(Sin(t < 0.15f ? 420 : 300, t)));
    public static AudioClip Rattle => Get("rattle", 0.4f, t =>
        0.6f * White() * (Env(t, 0f, 80f) + Env(t, 0.12f, 80f) + Env(t, 0.25f, 80f)));
    public static AudioClip Clunk => Get("clunk", 0.5f, t => 0.9f * (Sin(70, t) + 0.5f * White()) * Env(t, 0f, 12f));

    public static void PlayAt(AudioClip clip, Vector3 position, float volume)
    {
        var go = new GameObject("sfx");
        go.transform.position = position;
        var s = go.AddComponent<AudioSource>();
        s.clip = clip;
        s.volume = volume;
        s.spatialBlend = 1f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.minDistance = 1f;
        s.maxDistance = 30f;
        s.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
        s.Play();
        UnityEngine.Object.Destroy(go, clip.length / s.pitch + 0.1f);
    }

    static AudioClip Get(string name, float seconds, Func<float, float> f)
    {
        // 換場景時 Unity 可能卸載沒人引用的 clip，所以要檢查還活著
        if (cache.TryGetValue(name, out var clip) && clip) return clip;
        int n = Mathf.CeilToInt(seconds * Rate);
        var data = new float[n];
        for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(f(i / (float)Rate), -1f, 1f);
        clip = AudioClip.Create(name, n, 1, Rate, false);
        clip.SetData(data, 0);
        return cache[name] = clip;
    }

    static float Sin(float freq, float t) => Mathf.Sin(2f * Mathf.PI * freq * t);
    static float Env(float t, float start, float decay) => t < start ? 0f : Mathf.Exp(-(t - start) * decay);
    static float White() => (float)(rng.NextDouble() * 2.0 - 1.0);

    static float Low(float alpha)
    {
        lowpass += alpha * (White() - lowpass);
        return lowpass / Mathf.Sqrt(alpha);
    }
}
