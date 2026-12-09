using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Alert,
        Investigate,
        Chase,
        Attack
    }

    [Header("References")]
    [Tooltip("Drag the player character's Transform here.")]
    public Transform player;

    [Tooltip("Player health ScriptableObject asset.")]
    public HealthSO playerHealth;

    [Tooltip("Drag a few empty GameObjects here, placed around the scene as patrol points.")]
    public Transform[] waypoints;

    [Tooltip("Mesh or body renderer whose color changes with state. Defaults to child/self Renderer.")]
    public Renderer targetRenderer;

    [Header("Vision Cone")]
    [Tooltip("How far this AI can see.")]
    public float visionRange = 10f;

    [Tooltip("The full width of the vision cone, in degrees.")]
    public float fieldOfView = 60f;

    [Tooltip("Height offset above ground pivot for eyes and player target.")]
    public float eyeHeight = 1.0f;

    [Header("State Timings & Ranges")]
    [Tooltip("How long the guard pauses in Alert before committing to Chase or Investigate.")]
    public float alertDuration = 0.6f;

    [Tooltip("How long the guard searches around the last known spot before returning to Patrol.")]
    public float investigateDuration = 3.5f;

    [Tooltip("How many seconds the guard keeps chasing after losing sight before investigating.")]
    public float chaseMemoryDuration = 2.5f;

    [Tooltip("Distance at which the guard enters Attack state.")]
    public float attackRange = 1.8f;

    [Header("Attack & Damage")]
    [Tooltip("Health subtracted when attacking or touching the player.")]
    public float contactDamage = 15f;

    [Tooltip("Minimum seconds between damage ticks.")]
    public float attackCooldown = 1.0f;

    [Header("State Colors")]
    public Color patrolColor = Color.white;
    public Color alertColor = Color.yellow;
    public Color investigateColor = new Color(1f, 0.5f, 0f);
    public Color chaseColor = Color.red;
    public Color attackColor = new Color(0.55f, 0f, 0.25f);

    private AIState state = AIState.Patrol;
    private NavMeshAgent agent;
    private int waypointIndex;
    private float stateTimer;
    private float loseSightTimer;
    private float attackTimer;
    private bool hasReachedInvestigateSpot;
    private Vector3 lastKnownPlayerPosition;

    private MaterialPropertyBlock propBlock;
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        propBlock = new MaterialPropertyBlock();

        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        EnterState(AIState.Patrol);
    }

    private void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        bool seesPlayer = CanSeePlayer();
        if (seesPlayer && player != null)
        {
            lastKnownPlayerPosition = player.position;
            loseSightTimer = chaseMemoryDuration;
        }
        else if (loseSightTimer > 0f)
        {
            loseSightTimer -= Time.deltaTime;
        }

        switch (state)
        {
            case AIState.Patrol:
                UpdatePatrol(seesPlayer);
                break;
            case AIState.Alert:
                UpdateAlert(seesPlayer);
                break;
            case AIState.Investigate:
                UpdateInvestigate(seesPlayer);
                break;
            case AIState.Chase:
                UpdateChase(seesPlayer);
                break;
            case AIState.Attack:
                UpdateAttack(seesPlayer);
                break;
        }
    }

    private void EnterState(AIState nextState)
    {
        state = nextState;
        ApplyStateColor(state);

        switch (state)
        {
            case AIState.Patrol:
                agent.isStopped = false;
                MoveToCurrentWaypoint();
                break;

            case AIState.Alert:
                agent.isStopped = true;
                stateTimer = alertDuration;
                break;

            case AIState.Investigate:
                agent.isStopped = false;
                hasReachedInvestigateSpot = false;
                stateTimer = investigateDuration;
                agent.SetDestination(lastKnownPlayerPosition);
                break;

            case AIState.Chase:
                agent.isStopped = false;
                break;

            case AIState.Attack:
                agent.isStopped = true;
                break;
        }
    }

    private void UpdatePatrol(bool seesPlayer)
    {
        if (seesPlayer)
        {
            EnterState(AIState.Alert);
            return;
        }

        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[waypointIndex];
        if (target == null) return;

        agent.SetDestination(target.position);

        if (!agent.pathPending && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.5f))
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            MoveToCurrentWaypoint();
        }
    }

    private void MoveToCurrentWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[waypointIndex];
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }

    private void UpdateAlert(bool seesPlayer)
    {
        FacePosition(lastKnownPlayerPosition);
        stateTimer -= Time.deltaTime;

        if (seesPlayer && stateTimer <= 0f)
        {
            EnterState(AIState.Chase);
        }
        else if (!seesPlayer && stateTimer <= 0f)
        {
            EnterState(AIState.Investigate);
        }
    }

    private void UpdateInvestigate(bool seesPlayer)
    {
        if (seesPlayer)
        {
            EnterState(AIState.Chase);
            return;
        }

        if (!hasReachedInvestigateSpot && !agent.pathPending &&
            agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.5f))
        {
            hasReachedInvestigateSpot = true;
            agent.isStopped = true;
        }

        if (hasReachedInvestigateSpot)
        {
            // Scan left and right while waiting at the last seen spot
            transform.Rotate(0f, 90f * Time.deltaTime, 0f);
            stateTimer -= Time.deltaTime;

            if (stateTimer <= 0f)
            {
                EnterState(AIState.Patrol);
            }
        }
    }

    private void UpdateChase(bool seesPlayer)
    {
        if (player == null)
        {
            EnterState(AIState.Patrol);
            return;
        }

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (seesPlayer && distToPlayer <= attackRange)
        {
            EnterState(AIState.Attack);
            return;
        }

        if (!seesPlayer && loseSightTimer <= 0f)
        {
            EnterState(AIState.Investigate);
            return;
        }

        agent.SetDestination(seesPlayer ? player.position : lastKnownPlayerPosition);
    }

    private void UpdateAttack(bool seesPlayer)
    {
        if (player == null)
        {
            EnterState(AIState.Patrol);
            return;
        }

        FacePosition(player.position);

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (distToPlayer > attackRange * 1.15f)
        {
            EnterState(seesPlayer || loseSightTimer > 0f ? AIState.Chase : AIState.Investigate);
            return;
        }

        TryDealDamage();
    }

    private void FacePosition(Vector3 targetPos)
    {
        Vector3 flatDir = targetPos - transform.position;
        flatDir.y = 0f;
        if (flatDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 12f * Time.deltaTime);
        }
    }

    private void TryDealDamage()
    {
        if (attackTimer > 0f || playerHealth == null) return;

        playerHealth.Subtract(contactDamage);
        attackTimer = attackCooldown;
    }

    private bool IsPlayerObject(Collider other)
    {
        if (player != null && (other.transform == player || other.transform.IsChildOf(player)))
        {
            return true;
        }

        return other.CompareTag("Player");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerObject(other)) return;
        if (player != null) lastKnownPlayerPosition = player.position;
        EnterState(AIState.Attack);
        TryDealDamage();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!IsPlayerObject(other)) return;
        TryDealDamage();
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!IsPlayerObject(collision.collider)) return;
        TryDealDamage();
    }

    private void ApplyStateColor(AIState currentState)
    {
        if (targetRenderer == null) return;

        Color c = currentState switch
        {
            AIState.Patrol => patrolColor,
            AIState.Alert => alertColor,
            AIState.Investigate => investigateColor,
            AIState.Chase => chaseColor,
            AIState.Attack => attackColor,
            _ => patrolColor
        };

        targetRenderer.GetPropertyBlock(propBlock);

        if (targetRenderer.sharedMaterial != null && targetRenderer.sharedMaterial.HasProperty(BaseColorId))
        {
            propBlock.SetColor(BaseColorId, c);
        }
        else
        {
            propBlock.SetColor(ColorId, c);
        }

        targetRenderer.SetPropertyBlock(propBlock);
    }

    private bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;
        Vector3 playerTarget = player.position + Vector3.up * eyeHeight;

        float distance = Vector3.Distance(eyeOrigin, playerTarget);
        if (distance > visionRange) return false;

        Vector3 directionToPlayer = (playerTarget - eyeOrigin).normalized;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (angle > fieldOfView / 2f) return false;

        if (Physics.Raycast(eyeOrigin, directionToPlayer, out RaycastHit hit, visionRange))
        {
            bool isPlayer = (player != null && (hit.transform == player || hit.transform.IsChildOf(player)))
                || hit.transform.CompareTag("Player");

            if (!isPlayer) return false;
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}