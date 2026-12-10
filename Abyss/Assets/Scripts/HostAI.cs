using UnityEngine;
using UnityEngine.AI;

// 宿主 AI（實作規格 §7）：巡邏 → 調查 → 追逐，供電中往發電機房
[RequireComponent(typeof(NavMeshAgent))]
public class HostAI : MonoBehaviour
{
    public enum State { Patrol, ToGenerator, Investigate, Chase }

    public Vector3[] route;
    public State state;  // 公開方便在 Inspector 觀察

    NavMeshAgent agent;
    AudioSource hum;
    Transform player;
    int routeIndex, pointsLeft;
    Vector3 investigateCenter, lastHeard;
    float stopTimer, sinceHeard, knockTimer, wanderTimer;
    bool stopping, toSource;

    static Tuning T => Tuning.I;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = true;  // NavMesh 在 GameFlow.Awake 才烘好，所以場景裡先關著
        agent.areaMask = NavMesh.AllAreas & ~(1 << Door.NavArea);
        player = FindAnyObjectByType<PlayerTools>().transform;

        hum = gameObject.AddComponent<AudioSource>();
        hum.clip = ProcAudio.Buzz;
        hum.loop = true;
        hum.spatialBlend = 1f;
        hum.rolloffMode = AudioRolloffMode.Linear;
        hum.minDistance = 1f;
        hum.maxDistance = 25f;
        hum.Play();

        Noise.Emitted += OnNoise;
        Generator.PowerChanged += OnPowerChanged;
        EnterPatrol();
    }

    void OnDestroy()
    {
        Noise.Emitted -= OnNoise;
        Generator.PowerChanged -= OnPowerChanged;
    }

    void OnNoise(NoiseEvent e)
    {
        if (!agent || !agent.isOnNavMesh) return;
        float d = Noise.EffectiveDistance(e.position, transform.position);
        if (d > e.range * T.HearingMult) return;
        // ⚠️暫定 U7：玩家的聲音夠近就追；⚠️暫定 U6：追逐 > 調查，新的聲音蓋掉正在調查的
        if (e.isPlayer && (state == State.Chase || d <= T.chaseTriggerRange)) EnterChase(e.position);
        else if (state != State.Chase) EnterInvestigate(e.position);
    }

    void OnPowerChanged(bool powered)
    {
        // 警戒只分兩級：供電中往發電機房，斷電瞬間回巡邏；調查、追逐做完再回去
        if (state != State.Patrol && state != State.ToGenerator) return;
        if (powered) EnterToGenerator();
        else EnterPatrol();
    }

    void Update()
    {
        if (!agent.isOnNavMesh || GameFlow.Busy) return;
        if (CheckPlayerContact()) return;

        switch (state)
        {
            case State.Patrol:
                if (Arrived())
                {
                    routeIndex = (routeIndex + 1) % route.Length;
                    agent.SetDestination(route[routeIndex]);
                }
                break;
            case State.ToGenerator:
                // ⚠️暫定 U6：到了發電機房在 4 m 內走動待命
                wanderTimer -= Time.deltaTime;
                if (Arrived() && wanderTimer <= 0f)
                {
                    agent.SetDestination(RandomPointNear(Generator.Instance.transform.position, 4f));
                    wanderTimer = 3f;
                }
                break;
            case State.Investigate:
                UpdateInvestigate();
                break;
            case State.Chase:
                sinceHeard += Time.deltaTime;
                if (sinceHeard >= T.chaseLoseTime) EnterInvestigate(lastHeard);  // 斷聲就丟失
                break;
        }
    }

    bool CheckPlayerContact()
    {
        if (Locker.Hidden != null)
        {
            // 櫃子 1～2 m 內聽得到正常呼吸和換氣：破櫃
            if (!Locker.Holding && FlatDistance(Locker.Hidden.transform.position) <= T.LockerDetectRange)
            {
                GameFlow.Die();
                return true;
            }
            return false;
        }
        float d = FlatDistance(player.position);
        if (d <= T.catchRange)
        {
            GameFlow.Die();
            return true;
        }
        if (d <= T.vibrationRange) EnterChase(player.position);  // 極近距離震動感知
        return false;
    }

    void UpdateInvestigate()
    {
        knockTimer -= Time.deltaTime;
        if (knockTimer <= 0f)
        {
            ProcAudio.PlayAt(ProcAudio.Knock, transform.position, 0.9f);
            knockTimer = 1.2f;
        }

        if (stopping)
        {
            stopTimer -= Time.deltaTime;
            if (stopTimer > 0f) return;
            stopping = false;
            if (pointsLeft == 0) ReturnToRoutine();
            else NextInvestigatePoint();
            return;
        }
        if (!Arrived()) return;
        if (toSource)
        {
            toSource = false;
            NextInvestigatePoint();
            return;
        }
        stopping = true;
        stopTimer = T.investigateStopTime;
    }

    void NextInvestigatePoint()
    {
        pointsLeft--;
        agent.SetDestination(RandomPointNear(investigateCenter, T.investigateRadius));
    }

    void ReturnToRoutine()
    {
        if (Generator.Powered) EnterToGenerator();
        else EnterPatrol();
    }

    void EnterPatrol()
    {
        SetState(State.Patrol, T.patrolSpeed);
        routeIndex = NearestRouteIndex();
        agent.SetDestination(route[routeIndex]);
    }

    void EnterToGenerator()
    {
        SetState(State.ToGenerator, T.investigateSpeed);
        agent.SetDestination(Generator.Instance.transform.position);
        wanderTimer = 0f;
    }

    // 走到聲源，再到周圍 investigateRadius 內的 investigatePoints 個點，每點停 investigateStopTime 秒
    void EnterInvestigate(Vector3 at)
    {
        SetState(State.Investigate, T.investigateSpeed);
        investigateCenter = at;
        pointsLeft = T.investigatePoints;
        stopping = false;
        toSource = true;
        knockTimer = 0f;
        agent.SetDestination(at);
    }

    void EnterChase(Vector3 at)
    {
        if (state != State.Chase) SetState(State.Chase, T.chaseSpeed);
        lastHeard = at;
        sinceHeard = 0f;
        agent.SetDestination(at);
    }

    void SetState(State s, float speed)
    {
        state = s;
        agent.speed = speed;
        hum.pitch = s == State.Chase ? 1.7f : 1f;
        hum.volume = s == State.Chase ? 1f : s == State.Investigate ? 0.35f : 0.5f;
    }

    bool Arrived() =>
        !agent.pathPending &&
        (agent.remainingDistance <= 0.5f || agent.pathStatus == NavMeshPathStatus.PathInvalid);

    Vector3 RandomPointNear(Vector3 center, float radius)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 r = Random.insideUnitCircle * radius;
            if (NavMesh.SamplePosition(center + new Vector3(r.x, 0f, r.y), out var hit, 1.5f, agent.areaMask))
                return hit.position;
        }
        return center;
    }

    int NearestRouteIndex()
    {
        int best = 0;
        for (int i = 1; i < route.Length; i++)
            if (FlatDistance(route[i]) < FlatDistance(route[best])) best = i;
        return best;
    }

    float FlatDistance(Vector3 p)
    {
        Vector3 d = p - transform.position;
        d.y = 0f;
        return d.magnitude;
    }
}
