using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    void Interact(PlayerTools player);
}

// 玩家的 E 互動、F 手電筒、Tab 聲波計與準星（實作規格 §2、§4、§10）
public class PlayerTools : MonoBehaviour
{
    public Camera cam;
    public Light flashlight;
    public float reach = 2.5f;

    FirstPersonController fpc;
    IInteractable focus;
    bool meterRaised;
    Texture2D dot, ring, lamp;

    void Awake()
    {
        fpc = GetComponent<FirstPersonController>();
        dot = Circle(6, false);
        ring = Circle(18, true);
        lamp = Circle(22, false);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || GameFlow.Busy) return;

        focus = null;
        if (Locker.Hidden == null &&
            Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
            focus = hit.collider.GetComponentInParent<IInteractable>();

        if (kb.eKey.wasPressedThisFrame)
        {
            if (Locker.Hidden != null) Locker.Hidden.Interact(this);
            else focus?.Interact(this);
        }

        if (kb.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
            ProcAudio.PlayAt(ProcAudio.Click, cam.transform.position, 0.5f);
            Noise.Emit(transform.position, Tuning.I.flashlightClickRange, true);
        }

        meterRaised = kb.tabKey.isPressed;
        fpc.MoveLocked = meterRaised;  // 舉著聲波計不能移動，可以轉視角
    }

    void OnGUI()
    {
        if (GameFlow.Busy) return;
        var tex = focus != null ? ring : dot;
        GUI.color = new Color(1f, 1f, 1f, 0.35f);
        GUI.DrawTexture(new Rect((Screen.width - tex.width) / 2f, (Screen.height - tex.height) / 2f, tex.width, tex.height), tex);
        GUI.color = Color.white;
        if (meterRaised) DrawMeter();
    }

    // ponytail: 聲波計先用畫面上的面板代替，正式版換成舉到眼前的手持 3D 儀器
    void DrawMeter()
    {
        var T = Tuning.I;
        var box = new Rect(Screen.width / 2f - 160f, Screen.height - 190f, 320f, 150f);
        GUI.color = new Color(0.08f, 0.1f, 0.08f, 0.92f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        Bar(box.x + 20f, box.y + 25f, "噪音", Noise.RecentPlayerRange / T.sprintRange);
        Bar(box.x + 20f, box.y + 65f, "14Hz", 0f);  // SAN 還沒做

        var g = Generator.Instance;
        bool warn = Generator.Powered && g.Remaining <= T.warningLightTime && Mathf.Repeat(Time.time, 0.6f) < 0.3f;
        GUI.color = warn ? Color.red : new Color(0.25f, 0.05f, 0.05f);
        GUI.DrawTexture(new Rect(box.xMax - 42f, box.y + 108f, lamp.width, lamp.height), lamp);
        GUI.color = Color.white;
    }

    static void Bar(float x, float y, string label, float value)
    {
        GUI.Label(new Rect(x, y, 60f, 24f), label);
        GUI.color = new Color(0.2f, 0.2f, 0.2f);
        GUI.DrawTexture(new Rect(x + 60f, y + 4f, 200f, 14f), Texture2D.whiteTexture);
        GUI.color = new Color(0.4f, 1f, 0.4f);
        GUI.DrawTexture(new Rect(x + 60f, y + 4f, 200f * Mathf.Clamp01(value), 14f), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    static Texture2D Circle(int size, bool ringOnly)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
            bool on = ringOnly ? d <= r && d >= r - 2f : d <= r;
            t.SetPixel(x, y, on ? Color.white : Color.clear);
        }
        t.Apply();
        return t;
    }
}
