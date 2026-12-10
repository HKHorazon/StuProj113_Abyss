using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// 置物櫃與屏息（實作規格 §6）。宿主那邊的判定在 HostAI.CheckPlayerContact。
public class Locker : MonoBehaviour, IInteractable
{
    public enum Breath { Normal, Holding, Exhaling }

    public static Locker Hidden { get; private set; }   // 玩家躲在哪個櫃子；沒躲 = null
    public static Breath State { get; private set; }
    public static bool Holding => State == Breath.Holding;
    public static bool Animating { get; private set; }  // 進出櫃動畫中，不接受 E
    static float breathTimer;

    public Transform hidePoint;  // 櫃內，朝外
    public Transform exitPoint;  // 櫃前、避開門的迴轉範圍，朝外
    public Transform door;       // 模型的門，原點在鉸鏈
    public float doorOpenAngle = 100f;  // 正負決定往哪邊開
    public float doorTime = 0.3f, stepTime = 0.4f, turnTime = 0.4f, approachSpeed = 3f;

    public static void ResetStatics()
    {
        Hidden = null;
        State = Breath.Normal;
        breathTimer = 0f;
        Animating = false;
    }

    public void Interact(PlayerTools player)
    {
        if (Animating) return;
        var fpc = player.GetComponent<FirstPersonController>();
        player.GetComponent<CharacterController>().enabled = false;
        fpc.enabled = false;
        // ponytail: 躲進／離開的判定在按 E 當下就切換，動畫只是表現（動畫中不會被當成在櫃外）
        bool enter = Hidden == null;
        Hidden = enter ? this : null;
        State = Breath.Normal;
        breathTimer = 0f;
        StartCoroutine(enter ? Enter(player.transform, fpc) : Exit(player.transform, fpc));
        ProcAudio.PlayAt(ProcAudio.Slide, transform.position, 0.4f);
        Noise.Emit(transform.position, Tuning.I.lockerDoorRange, true);
    }

    IEnumerator Enter(Transform p, FirstPersonController fpc)
    {
        Animating = true;
        var cc = p.GetComponent<CharacterController>();
        cc.height = fpc.standHeight;  // 蹲著進來也用站姿躲，眼睛對準上排百葉
        cc.center = new Vector3(0f, cc.height / 2f, 0f);
        var cam = fpc.cameraPivot;
        Vector3 p0 = p.position, c0 = cam.localPosition, eye = new Vector3(0f, fpc.standHeight - fpc.eyeOffset, 0f);
        Quaternion r0 = p.rotation, cr0 = cam.localRotation;
        var faceIn = exitPoint.rotation * Quaternion.Euler(0f, 180f, 0f);
        float approach = Mathf.Max(doorTime, Vector3.Distance(p0, exitPoint.position) / approachSpeed);

        yield return Tween(approach, k =>  // 開門，同時走到櫃前、面向櫃子
        {
            SetDoor(k);
            p.SetPositionAndRotation(Vector3.Lerp(p0, exitPoint.position, k), Quaternion.Slerp(r0, faceIn, k));
            cam.localPosition = Vector3.Lerp(c0, eye, k);
            cam.localRotation = Quaternion.Slerp(cr0, Quaternion.identity, k);
        });
        yield return Tween(stepTime, k => p.position = Vector3.Lerp(exitPoint.position, hidePoint.position, k));  // 跨進去
        yield return Tween(turnTime, k => p.rotation = Quaternion.Slerp(faceIn, hidePoint.rotation, k));         // 轉身朝外
        yield return Tween(doorTime, k => SetDoor(1f - k));                                                      // 關門
        ProcAudio.PlayAt(ProcAudio.Clunk, transform.position, 0.3f);
        Animating = false;
    }

    IEnumerator Exit(Transform p, FirstPersonController fpc)
    {
        Animating = true;
        yield return Tween(doorTime, SetDoor);
        yield return Tween(stepTime, k => p.position = Vector3.Lerp(hidePoint.position, exitPoint.position, k));
        p.rotation = exitPoint.rotation;
        p.GetComponent<CharacterController>().enabled = true;
        fpc.enabled = true;  // 走出來就能動，門在背後關上
        yield return Tween(doorTime, k => SetDoor(1f - k));
        ProcAudio.PlayAt(ProcAudio.Clunk, transform.position, 0.3f);
        Animating = false;
    }

    void SetDoor(float k)
    {
        if (door != null) door.localRotation = Quaternion.Euler(0f, k * doorOpenAngle, 0f);
    }

    static IEnumerator Tween(float duration, Action<float> f)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            f(Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        f(1f);
    }

    void Update()
    {
        if (Hidden != this) return;
        var T = Tuning.I;
        bool held = Mouse.current != null && Mouse.current.rightButton.isPressed;
        var s = State;
        bool exhaled = StepBreath(ref s, ref breathTimer, held, Time.deltaTime, T.breathHoldMax, T.exhaleDuration);
        State = s;
        if (exhaled)
        {
            ProcAudio.PlayAt(ProcAudio.Breath, transform.position, 1f);
            Noise.Emit(transform.position, T.ExhaleRange, true);
        }
    }

    // 回傳 true = 這一幀開始換氣
    public static bool StepBreath(ref Breath s, ref float t, bool held, float dt, float holdMax, float exhaleTime)
    {
        t += dt;
        switch (s)
        {
            case Breath.Normal:
                if (held) { s = Breath.Holding; t = 0f; }
                return false;
            case Breath.Holding:
                if (!held || t >= holdMax) { s = Breath.Exhaling; t = 0f; return true; }
                return false;
            default:  // 換氣期間不能再屏息
                if (t >= exhaleTime) { s = Breath.Normal; t = 0f; }
                return false;
        }
    }
}
