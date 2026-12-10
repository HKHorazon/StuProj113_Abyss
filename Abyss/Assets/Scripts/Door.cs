using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// 門：E 開關。關著時擋住宿主（carve），聲音穿過時有效距離乘上關門倍率（實作規格 §5、§7）
// 門口有一條 NavArea 區域的 NavMeshLink：聲音的路徑可以走，宿主的 areaMask 排除它。
public class Door : MonoBehaviour, IInteractable
{
    public const int NavArea = 3;
    static readonly List<Door> all = new List<Door>();

    public Transform panel;
    public bool electronic;            // 電子鎖：外側要供電中才打得開
    public Vector3 insideDirection;    // 電子鎖內側（世界方向），從內側永遠打得開
    public float slideDistance = 2f;   // 門板滑進旁邊的牆

    public bool IsOpen { get; private set; }
    NavMeshObstacle obstacle;
    Bounds closedBounds;
    Vector3 panelClosedPos;

    void Awake()
    {
        obstacle = GetComponent<NavMeshObstacle>();
        panelClosedPos = panel.localPosition;
        closedBounds = panel.GetComponent<Renderer>().bounds;
    }

    void OnEnable()
    {
        all.Add(this);
        Generator.PowerChanged += OnPowerChanged;
    }

    void OnDisable()
    {
        all.Remove(this);
        Generator.PowerChanged -= OnPowerChanged;
    }

    void Update()
    {
        Vector3 target = panelClosedPos + (IsOpen ? Vector3.right * slideDistance : Vector3.zero);
        panel.localPosition = Vector3.MoveTowards(panel.localPosition, target, 4f * Time.deltaTime);
    }

    public void Interact(PlayerTools player)
    {
        if (!IsOpen && electronic && !CanOpenElectronic(player.transform.position))
        {
            ProcAudio.PlayAt(ProcAudio.Deny, transform.position, 0.6f);
            return;
        }
        SetOpen(!IsOpen, true);
    }

    bool CanOpenElectronic(Vector3 from) =>
        Generator.Powered || GameFlow.TaskComplete || Vector3.Dot(from - transform.position, insideDirection) > 0f;

    void OnPowerChanged(bool powered)
    {
        // 斷電時任務沒做完：電子鎖重新上鎖（實作規格 §9）
        if (!powered && electronic && !GameFlow.TaskComplete && IsOpen) SetOpen(false, false);
    }

    public void SetOpen(bool open, bool byPlayer)
    {
        IsOpen = open;
        obstacle.enabled = !open;
        ProcAudio.PlayAt(ProcAudio.Slide, transform.position, 0.8f);
        Noise.Emit(transform.position, Tuning.I.doorRange, byPlayer);
    }

    public static int ClosedDoorsOnSegment(Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float length = d.magnitude;
        if (length < 1e-4f) return 0;
        var ray = new Ray(a + Vector3.up * 0.5f, d / length);
        int n = 0;
        foreach (var door in all)
            if (!door.IsOpen && door.closedBounds.IntersectRay(ray, out float t) && t <= length) n++;
        return n;
    }
}
