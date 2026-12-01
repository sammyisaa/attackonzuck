using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D platformRigidbody;
    private Vector2 currentTarget;

    private void Awake()
    {
        platformRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (pointA == null || pointB == null)
            return;

        currentTarget = pointB.position;
    }

    private void FixedUpdate()
    {
        if (pointA == null || pointB == null)
            return;

        MovePlatform();
    }

    private void MovePlatform()
    {
        Vector2 newPosition = Vector2.MoveTowards(
            platformRigidbody.position,
            currentTarget,
            moveSpeed * Time.fixedDeltaTime
        );

        platformRigidbody.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, currentTarget) < 0.05f)
            SwitchTarget();
    }

    private void SwitchTarget()
    {
        currentTarget = currentTarget == (Vector2)pointA.position
            ? pointB.position
            : pointA.position;
    }
}
