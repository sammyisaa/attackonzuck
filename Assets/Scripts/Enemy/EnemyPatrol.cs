using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform patrolPointA;
    [SerializeField] private Transform patrolPointB;
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D enemyRigidbody;
    private Transform currentTarget;

    private void Awake()
    {
        CacheReferences();
    }

    private void Start()
    {
        SetInitialTarget();
    }

    private void FixedUpdate()
    {
        if (!HasPatrolPoints())
            return;

        MoveTowardsTarget();
        CheckIfTargetReached();
    }

    private void CacheReferences()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
    }

    private void SetInitialTarget()
    {
        currentTarget = patrolPointB;
    }

    private bool HasPatrolPoints()
    {
        return patrolPointA != null && patrolPointB != null && currentTarget != null;
    }

    private void MoveTowardsTarget()
    {
        Vector2 targetPosition = currentTarget.position;

        Vector2 newPosition = Vector2.MoveTowards(
            enemyRigidbody.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        enemyRigidbody.MovePosition(newPosition);
    }

    private void CheckIfTargetReached()
    {
        if (Vector2.Distance(enemyRigidbody.position, currentTarget.position) < 0.05f)
            SwitchTarget();
    }

    private void SwitchTarget()
    {
        currentTarget = currentTarget == patrolPointA
            ? patrolPointB
            : patrolPointA;
    }
}
