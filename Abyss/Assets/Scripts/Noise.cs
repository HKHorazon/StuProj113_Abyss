using System;
using UnityEngine;
using UnityEngine.AI;

public struct NoiseEvent
{
    public Vector3 position;
    public float range;
    public bool isPlayer;
}

// 實作規格 §5：聲音事件與有效距離
public static class Noise
{
    public static event Action<NoiseEvent> Emitted;

    static float recentPlayerRange, recentPlayerTime = -99f;
    // 聲波計指針 1：最近 0.3 秒玩家發出的最大聲音
    public static float RecentPlayerRange => Time.time - recentPlayerTime <= 0.3f ? recentPlayerRange : 0f;

    public static void Emit(Vector3 position, float range, bool isPlayer)
    {
        if (isPlayer)
        {
            recentPlayerRange = Mathf.Max(range, RecentPlayerRange);
            recentPlayerTime = Time.time;
        }
        Emitted?.Invoke(new NoiseEvent { position = position, range = range, isPlayer = isPlayer });
    }

    static NavMeshPath path;

    // 有效距離 = NavMesh 路徑長（門當成可通過）× 關門倍率^路徑上關著的門數；到不了回傳無限大
    public static float EffectiveDistance(Vector3 from, Vector3 to)
    {
        path ??= new NavMeshPath();
        if (!NavMesh.SamplePosition(from, out var a, 1.5f, NavMesh.AllAreas) ||
            !NavMesh.SamplePosition(to, out var b, 1.5f, NavMesh.AllAreas) ||
            !NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) ||
            path.status != NavMeshPathStatus.PathComplete)
            return float.PositiveInfinity;

        var c = path.corners;
        float length = 0f;
        int doors = 0;
        for (int i = 1; i < c.Length; i++)
        {
            length += Vector3.Distance(c[i - 1], c[i]);
            doors += Door.ClosedDoorsOnSegment(c[i - 1], c[i]);
        }
        return Attenuate(length, doors, Tuning.I.closedDoorMultiplier);
    }

    public static float Attenuate(float pathLength, int closedDoors, float multiplier) =>
        pathLength * Mathf.Pow(multiplier, closedDoors);
}
