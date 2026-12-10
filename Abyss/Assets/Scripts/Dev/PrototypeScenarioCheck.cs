using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

// 雛型情境檢查：Play 模式中由選單「Abyss/雛型情境檢查（Play 模式）」啟動，
// Console 出現 SCENARIO PASS 才算過。最後一步會故意被抓，場景會重新載入。
public class PrototypeScenarioCheck : MonoBehaviour
{
    int fails;

    void Check(bool ok, string what)
    {
        if (ok) Debug.Log("SCENARIO ok: " + what);
        else
        {
            fails++;
            Debug.LogError("SCENARIO FAIL: " + what);
        }
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        var player = FindAnyObjectByType<PlayerTools>();
        var a = GameObject.Find("Host_A").GetComponent<HostAI>();
        var b = GameObject.Find("Host_B").GetComponent<HostAI>();
        var gen = Generator.Instance;
        var doors = FindObjectsByType<Door>(FindObjectsSortMode.None);
        var elock = doors.First(d => d.electronic);
        var dutyDoor = doors.OrderBy(d => Vector3.Distance(d.transform.position, new Vector3(8f, 0f, -4f))).First();

        Check(a.state == HostAI.State.Patrol && b.state == HostAI.State.Patrol, "開場兩隻宿主都在巡邏");

        int fuel = gen.fuel;
        gen.Interact(player);
        yield return null;
        Check(Generator.Powered && gen.fuel == fuel - 1, "拉閘扣 1 份燃油並供電");
        Check(gen.emergencyLights.All(l => l.enabled), "供電時紅色緊急照明亮起");
        Check(a.state == HostAI.State.ToGenerator && b.state == HostAI.State.ToGenerator, "供電中宿主往發電機房");
        Check(Mathf.Approximately(Tuning.I.HearingMult, Tuning.I.hearingMultPowered), "供電中聽覺倍率放大");

        gen.Interact(player);
        yield return null;
        Check(!Generator.Powered && gen.fuel == fuel - 1, "手動關閘，燃油不退");
        Check(a.state == HostAI.State.Patrol && b.state == HostAI.State.Patrol, "斷電瞬間宿主回巡邏");

        gen.Interact(player);
        gen.Interact(player);
        Check(gen.fuel == 1, "燃油用完、任務沒完成 → 斷電後補到 1");

        elock.Interact(player);
        Check(!elock.IsOpen, "沒供電時電子鎖從外側打不開");
        gen.Interact(player);
        elock.Interact(player);
        Check(elock.IsOpen, "供電中電子鎖打得開");
        gen.Interact(player);
        Check(!elock.IsOpen && gen.fuel == 1, "斷電時任務沒做完 → 電子鎖重新上鎖、燃油補到 1");

        Vector3 room = new Vector3(2f, 0f, -4f), hall = new Vector3(12f, 0f, -4f);
        float closed = Noise.EffectiveDistance(room, hall);
        dutyDoor.SetOpen(true, false);
        yield return new WaitForSeconds(0.5f);  // 等 carve 更新
        float open = Noise.EffectiveDistance(room, hall);
        Check(Mathf.Abs(closed / open - Tuning.I.closedDoorMultiplier) < 0.3f, $"關門讓有效距離乘上倍率（開 {open:F1} m、關 {closed:F1} m）");

        Noise.Emit(b.transform.position, Tuning.I.walkRange, false);
        Check(b.state == HostAI.State.Investigate, "聽到非玩家的聲音 → 調查");
        Noise.Emit(b.transform.position, Tuning.I.walkRange, true);
        Check(b.state == HostAI.State.Chase, "玩家的聲音在追逐距離內 → 追逐");
        yield return new WaitForSeconds(Tuning.I.chaseLoseTime + 0.5f);
        Check(b.state == HostAI.State.Investigate, "斷聲超過丟失時間 → 轉回調查");

        var aAgent = a.GetComponent<NavMeshAgent>();
        aAgent.Warp(player.transform.position + player.transform.forward * 1.3f);
        yield return null;
        Check(a.state == HostAI.State.Chase, "玩家在震動感知距離內 → 追逐");

        var locker = FindObjectsByType<Locker>(FindObjectsSortMode.None)
            .OrderBy(l => Vector3.Distance(l.transform.position, player.transform.position)).First();
        a.enabled = b.enabled = false;  // 先停住宿主，單看進出櫃動畫
        locker.Interact(player);
        Check(Locker.Hidden == locker, "按 E 當下就算躲進櫃子");
        yield return new WaitUntil(() => !Locker.Animating);
        Check(Vector3.Distance(player.transform.position, locker.hidePoint.position) < 0.01f
              && locker.door.localRotation == Quaternion.identity, "進櫃動畫結束：人在櫃內、門關上");
        locker.Interact(player);
        yield return new WaitUntil(() => !Locker.Animating);
        Check(Locker.Hidden == null && player.GetComponent<FirstPersonController>().enabled
              && Vector3.ProjectOnPlane(player.transform.position - locker.exitPoint.position, Vector3.up).magnitude < 0.05f  // 能動之後重力會讓位置微動
              && locker.door.localRotation == Quaternion.identity,
              "出櫃動畫結束：人在櫃前、能移動、門關上");

        locker.Interact(player);
        Check(Locker.Hidden == locker, "進入置物櫃");
        a.enabled = b.enabled = true;
        aAgent.Warp(locker.exitPoint.position);
        yield return new WaitForSeconds(0.2f);
        Check(GameFlow.Busy, "宿主在櫃子旁、玩家沒屏息 → 破櫃死亡");

        if (fails == 0) Debug.Log("SCENARIO PASS");
        else Debug.LogError($"SCENARIO FAILED: {fails} 項");
    }
}
