using UnityEngine;

// 出口：有門禁卡就通關（企劃是走到門前自動使用，雛型用 E 觸發）
public class ExitDoor : MonoBehaviour, IInteractable
{
    public void Interact(PlayerTools player)
    {
        if (GameFlow.TaskComplete) GameFlow.Win();
        else ProcAudio.PlayAt(ProcAudio.Rattle, transform.position, 0.7f);
    }
}
