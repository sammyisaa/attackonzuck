using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform patrolPointA;
    [SerializeField] private Transform patrolPointB;
    [SerializeField] private float moveSpeed = 2f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackSpeed = 5f;
    [SerializeField] private float knockbackDuration = 0.15f;

    private Rigidbody2D enemyRigidbody;
    private Transform currentTarget;
    private Vector2 knockbackDirection;
    private float knockbackTimer;

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        currentTarget = patrolPointB;
    }

    private void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            ApplyKnockbackMovement();
            return;
        }

        if (!HasPatrolPoints())
            return;

        MoveTowardsTarget();
        CheckIfTargetReached();
    }

    public void ApplyKnockback(Vector2 direction)
    {
        knockbackDirection = direction.normalized;
        knockbackTimer = knockbackDuration;
    }

    private void ApplyKnockbackMovement()
    {
        Vector2 newPosition = enemyRigidbody.position +
            knockbackDirection * knockbackSpeed * Time.fixedDeltaTime;

        enemyRigidbody.MovePosition(newPosition);
        knockbackTimer -= Time.fixedDeltaTime;
    }

    private bool HasPatrolPoints()
    {
        return patrolPointA != null &&
               patrolPointB != null &&
               currentTarget != null;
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
