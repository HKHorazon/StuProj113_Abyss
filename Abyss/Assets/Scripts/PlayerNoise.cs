using UnityEngine;

// 玩家移動發出的聲音事件（實作規格 §4）
[RequireComponent(typeof(FirstPersonController))]
public class PlayerNoise : MonoBehaviour
{
    public float crouchStepInterval = 0.8f;
    public float walkStepInterval = 0.5f;
    public float sprintStepInterval = 0.32f;
    public float pantInterval = 1.2f;

    FirstPersonController fpc;
    CharacterController cc;
    float stepTimer, pantTimer;

    void Awake()
    {
        fpc = GetComponent<FirstPersonController>();
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (!fpc.enabled || GameFlow.Busy) return;  // 躲在櫃子裡不會發出移動聲
        var T = Tuning.I;

        Vector3 v = cc.velocity;
        v.y = 0f;
        if (v.sqrMagnitude > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                bool crouch = fpc.IsCrouching, sprint = fpc.IsSprinting;
                stepTimer = crouch ? crouchStepInterval : sprint ? sprintStepInterval : walkStepInterval;
                ProcAudio.PlayAt(ProcAudio.Step, transform.position, crouch ? 0.15f : sprint ? 0.9f : 0.5f);
                Noise.Emit(transform.position, crouch ? T.crouchWalkRange : sprint ? T.sprintRange : T.walkRange, true);
            }
        }
        else stepTimer = 0f;

        if (!fpc.IsPanting) return;
        pantTimer -= Time.deltaTime;
        if (pantTimer > 0f) return;
        pantTimer = pantInterval;
        ProcAudio.PlayAt(ProcAudio.Pant, transform.position, 0.5f);
        Noise.Emit(transform.position, T.pantRange, true);
    }
}
