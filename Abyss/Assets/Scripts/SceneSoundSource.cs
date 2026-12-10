using UnityEngine;

// 場景聲源：E 觸發一次，把宿主引過去（實作規格 §15）
public class SceneSoundSource : MonoBehaviour, IInteractable
{
    bool used;

    public void Interact(PlayerTools player)
    {
        if (used) return;
        used = true;
        ProcAudio.PlayAt(ProcAudio.Radio, transform.position, 1f);
        Noise.Emit(transform.position, Tuning.I.sceneSourceRange, false);
    }
}
