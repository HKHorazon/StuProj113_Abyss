using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 雛型流程：進場烘 NavMesh、死亡、通關（實作規格 §13）
[DefaultExecutionOrder(-1000)]
public class GameFlow : MonoBehaviour
{
    public const int VentArea = 4;

    static GameFlow instance;
    public static bool TaskComplete { get; set; }  // 本層任務（雛型 = 拿到門禁卡）
    public static bool Busy => instance && (instance.dying || instance.won);

    bool dying, won;
    Texture2D noiseTex;

    void Awake()
    {
        instance = this;
        TaskComplete = false;
        Locker.ResetStatics();
        // ponytail: 每次進場景在執行期烘 NavMesh，關卡變大、載入變慢再改成編輯器預烘
        FindAnyObjectByType<NavMeshSurface>().BuildNavMesh();
        foreach (var link in FindObjectsByType<NavMeshLink>(FindObjectsSortMode.None)) link.UpdateLink();
        NavMesh.SetAreaCost(VentArea, 3f);
        noiseTex = new Texture2D(160, 90) { filterMode = FilterMode.Point };
    }

    public static void Die()
    {
        if (instance && !Busy) instance.StartCoroutine(instance.DieRoutine());
    }

    public static void Win()
    {
        if (instance && !Busy) instance.won = true;
    }

    // ponytail: 雛型的重試點 = 重新載入場景；重試點和存檔要存什麼是 🚫問 U5，做正式版前先問
    // 死亡演出也先只有 VHS 雜訊，蟲體撲臉動畫等美術
    IEnumerator DieRoutine()
    {
        dying = true;
        ProcAudio.PlayAt(ProcAudio.Radio, Camera.main.transform.position, 1f);
        yield return new WaitForSeconds(1.5f);
        Reload();
    }

    static void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    void Update()
    {
        if (won && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) Reload();
    }

    void OnGUI()
    {
        var screen = new Rect(0f, 0f, Screen.width, Screen.height);
        if (dying)
        {
            if (Event.current.type == EventType.Repaint)
            {
                var px = noiseTex.GetPixels32();
                for (int i = 0; i < px.Length; i++)
                {
                    byte v = (byte)Random.Range(0, 256);
                    px[i] = new Color32(v, v, v, 255);
                }
                noiseTex.SetPixels32(px);
                noiseTex.Apply();
            }
            GUI.DrawTexture(screen, noiseTex);
        }
        else if (won)
        {
            GUI.color = Color.black;
            GUI.DrawTexture(screen, Texture2D.whiteTexture);
            GUI.color = Color.white;
            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 32 };
            GUI.Label(screen, "雛型通關\n按 R 重來", style);
        }
    }
}
