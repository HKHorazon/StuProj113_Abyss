using UnityEngine;
using UnityEngine.InputSystem;

// WASD 移動、滑鼠視角、Shift 衝刺（有體力）、按住 Ctrl 蹲、Esc 解鎖游標、左鍵重新鎖定
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public Transform cameraPivot;

    [Header("速度")]
    public float walkSpeed = 3f;
    public float sprintSpeed = 5.5f;
    public float crouchSpeed = 1.5f;

    [Header("體力")]
    public float maxStamina = 5f;           // 可連續衝刺秒數
    public float staminaRegen = 1f;         // 每秒回復量
    public float sprintResumeRatio = 0.3f;  // 用光後要回到這個比例才能再衝
    public float pantingRatio = 0.5f;       // 沒在衝刺且體力低於這個比例 = 喘氣

    [Header("蹲")]
    public float standHeight = 1.8f;
    public float crouchHeight = 1.1f;
    public float crouchTransitionSpeed = 4f; // 公尺/秒
    public float eyeOffset = 0.2f;           // 眼睛到頭頂的距離

    [Header("視角")]
    public float mouseSensitivity = 0.1f;
    public float maxPitch = 85f;

    public float gravity = -20f;

    // 給之後的噪音系統讀
    public bool IsCrouching { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsPanting => !IsSprinting && Stamina < maxStamina * pantingRatio;
    public float Stamina { get; private set; }
    public bool MoveLocked;  // 舉著聲波計時不能移動，可以轉視角

    CharacterController cc;
    float pitch;
    float verticalVelocity;
    bool exhausted;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (!cameraPivot) cameraPivot = GetComponentInChildren<Camera>().transform;
        Stamina = maxStamina;
    }

    // 別的腳本（櫃子動畫）停用期間動過攝影機，重新啟用時從攝影機現況接手，視角才不會跳
    void OnEnable() => pitch = Mathf.DeltaAngle(0f, cameraPivot.localEulerAngles.x);

    void Start() => SetCursorLocked(true);

    // ponytail: 直接讀 Keyboard/Mouse，要改鍵位或支援手把再換成 InputSystem_Actions
    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        if (kb.escapeKey.wasPressedThisFrame) SetCursorLocked(false);
        else if (mouse.leftButton.wasPressedThisFrame) SetCursorLocked(true);

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // 蹲：放開 Ctrl 時頭上有東西就維持蹲姿
        if (kb.leftCtrlKey.isPressed) IsCrouching = true;
        else if (IsCrouching && CanStand()) IsCrouching = false;

        cc.height = Mathf.MoveTowards(cc.height, IsCrouching ? crouchHeight : standHeight, crouchTransitionSpeed * Time.deltaTime);
        cc.center = new Vector3(0f, cc.height * 0.5f, 0f);
        var eye = cameraPivot.localPosition;
        eye.y = cc.height - eyeOffset;
        cameraPivot.localPosition = eye;

        Vector2 input = new Vector2(
            (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0),
            (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
        input = MoveLocked ? Vector2.zero : Vector2.ClampMagnitude(input, 1f);

        // 衝刺與體力：用光後要回到 sprintResumeRatio 才能再衝，避免一頓一頓
        if (Stamina <= 0f) exhausted = true;
        else if (exhausted && Stamina >= maxStamina * sprintResumeRatio) exhausted = false;

        IsSprinting = kb.leftShiftKey.isPressed && input.sqrMagnitude > 0.01f && !IsCrouching && !exhausted;
        Stamina = IsSprinting
            ? Mathf.Max(0f, Stamina - Time.deltaTime)
            : Mathf.Min(maxStamina, Stamina + staminaRegen * Time.deltaTime);

        float speed = IsCrouching ? crouchSpeed : IsSprinting ? sprintSpeed : walkSpeed;
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * speed;

        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        cc.Move(move * Time.deltaTime);
    }

    bool CanStand()
    {
        // SphereCast 不會打到起點就重疊的自身碰撞體
        Vector3 origin = transform.position + Vector3.up * (cc.height - cc.radius);
        return !Physics.SphereCast(origin, cc.radius * 0.95f, Vector3.up, out _,
            standHeight - cc.height, ~0, QueryTriggerInteraction.Ignore);
    }

    static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
