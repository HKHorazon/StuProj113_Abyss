using UnityEngine;

// 實作規格 §3 參數表的唯一來源：程式裡的數值都從這裡讀，試玩時在 Inspector 調。
// ponytail: 只放雛型用到的參數，其他功能做到時再照 §3 補。
public class Tuning : MonoBehaviour
{
    static Tuning instance;
    public static Tuning I
    {
        get
        {
            if (!instance) instance = FindAnyObjectByType<Tuning>();
            if (!instance) instance = new GameObject("Tuning").AddComponent<Tuning>();
            return instance;
        }
    }

    [Header("聲音可聽距離（公尺）")]
    public float crouchWalkRange = 1.5f;
    public float walkRange = 8f;
    public float sprintRange = 15f;
    public float pantRange = 5f;
    public float doorRange = 8f;
    public float lockerDoorRange = 4f;
    public float flashlightClickRange = 1f;
    public float sceneSourceRange = 25f;
    [Tooltip("每扇關著的門讓有效距離乘上")]
    public float closedDoorMultiplier = 3f;

    [Header("宿主")]
    public float hearingMultNormal = 1f;
    public float hearingMultPowered = 1.5f;
    public float patrolSpeed = 1.5f;
    public float investigateSpeed = 2f;
    public float chaseSpeed = 4f;
    public float vibrationRange = 1.5f;
    public float catchRange = 1f;
    public float chaseLoseTime = 3f;
    [Tooltip("⚠️暫定 U7：玩家聲音在此距離內直接追逐")]
    public float chaseTriggerRange = 6f;
    public float investigateRadius = 5f;
    public int investigatePoints = 3;
    public float investigateStopTime = 3f;

    [Header("櫃子")]
    public float breathHoldMax = 8f;
    public float exhaleDuration = 2f;

    [Header("發電機與心跳")]
    public float powerDuration = 180f;
    public float warningLightTime = 30f;
    public float heartbeatBase = 42f;
    public float heartbeatPoweredPeak = 70f;
    public float heartbeatRecoverTime = 15f;

    // 企劃規定跟蹲走、走路相同的距離
    public float LockerDetectRange => crouchWalkRange;
    public float ExhaleRange => walkRange;
    public float HearingMult => Generator.Powered ? hearingMultPowered : hearingMultNormal;
}
