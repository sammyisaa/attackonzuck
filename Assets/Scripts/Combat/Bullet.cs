using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D bulletRigidbody;
    private Vector2 travelDirection;

    private void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction)
    {
        travelDirection = direction.normalized;
        bulletRigidbody.linearVelocity = travelDirection * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DamageEnemy(other);
        Destroy(gameObject);
    }

    private void DamageEnemy(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
            enemyHealth.TakeDamage(damage, travelDirection);
    }
}
