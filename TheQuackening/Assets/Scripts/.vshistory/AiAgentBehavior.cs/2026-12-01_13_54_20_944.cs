using UnityEngine;

public class AiAgentBehavior : MonoBehaviour
{
    enum BehaviorState
    {
        Wander, // randomly goes to waypoints
        Seek, // go to specified target
    }
    enum PatrolType
    {
        Random,
        Path,
        Chaser
    }

    // data containers for behavior
    public class WanderData
    {
        public float minUpdateTime = 10.0f;
        public float maxUpdateTime = 20.0f;
        public float moveRange = 30.0f;

        //update data
        public Waypoint currentWaypoint = null;
        public float updateTime = 0.0f;
        public Vector3 centerPoint = Vector3.zero;
        public Vector3 currentTarget = Vector3.zero;
    }

    // data for seek
    public class SeekData
    {
        public float maxSearchTime = 5.0f;
        // update data
        public float searchTime = 0.0f;
        public Vector3 targetPosition = Vector3.zero;
    }

    [SerializeField]
    private PatrolType patrolType = PatrolType.Random;

    private AiAgent aiAgent = null;
    private AiAgentPerception aiPerception = null;
    private BehaviorState state = BehaviorState.Wander;
    private WanderData wanderData = new WanderData();
    private SeekData seekData = new SeekData();

    private void Awake()
    {
        aiAgent = GetComponent<AiAgent>();
        aiPerception = GetComponent<AiAgentPerception>();
    }

    private void Start()
    {
        StartWanderState();

    }

    // Update is called once per frame
    void Update()
    {
        if (patrolType == PatrolType.Chaser)
        {
            state = BehaviorState.Seek;
        }

        switch (state)
        {
            case BehaviorState.Wander:
                {
                    UpdateWanderState();
                    break;
                }
            case BehaviorState.Seek:
                {
                    UpdateSeekState();
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    private void StartWanderState()
    {
        Waypoint waypoint = null;
        if (patrolType == PatrolType.Random || wanderData.currentWaypoint == null)
        {
            waypoint = WaypointManager.Instance.GetRandomWaypoint();
        }
        else
        {
            //Patrol
            waypoint = wanderData.currentWaypoint.GetNonRepeatingWaypoint(aiAgent.transform.forward);
            if (waypoint == null)
            {
                waypoint = WaypointManager.Instance.GetRandomWaypoint();
            }
        }
        // can start current waypoint next
        wanderData.currentWaypoint = waypoint;
        wanderData.currentTarget = waypoint.transform.position;
        wanderData.updateTime = Random.Range(wanderData.minUpdateTime, wanderData.maxUpdateTime);
        aiAgent.SetDestination(wanderData.currentTarget);
        state = BehaviorState.Wander;
    }
    private void UpdateWanderState()
    {
        if (aiPerception.CanSeeTarget())
        {
            wanderData.currentWaypoint = null;
            StartSeekState();
            return;
        }
        wanderData.updateTime -= Time.deltaTime;
        if (patrolType != PatrolType.Path && wanderData.updateTime <= 0.0f || Vector3.SqrMagnitude(transform.position - wanderData.currentTarget) < 3.0f)
        {
            StartWanderState();
        }
    }

    // seek behavior
    private void StartSeekState()
    {
        seekData.targetPosition = aiPerception.GetTargetPosition();
        Debug.Log("seekdata.targetposition");
        seekData.searchTime = seekData.maxSearchTime;
        aiAgent.SetDestination(seekData.targetPosition);
        state = BehaviorState.Seek;
    }

    private void UpdateSeekState()
    {
        if (!aiPerception.CanSeeTarget())
        {
            seekData.searchTime -= Time.deltaTime;
            if (seekData.searchTime <= 0.0f)
            {
                StartWanderState();
                return;
            }
        }
        else
        {
            seekData.searchTime = seekData.maxSearchTime;
            seekData.targetPosition = aiPerception.GetTargetPosition();
        }
        aiAgent.SetDestination(seekData.targetPosition);
    }
}
