using UnityEngine;

// 門禁卡：拿到就算本層任務完成（雛型照 B2 的目標）
public class Keycard : MonoBehaviour, IInteractable
{
    public void Interact(PlayerTools player)
    {
        GameFlow.TaskComplete = true;
        ProcAudio.PlayAt(ProcAudio.Click, transform.position, 0.8f);
        Destroy(gameObject);
    }
}
