using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D bulletRigidbody;

    private void Awake()
    {
        CacheReferences();
    }

    private void CacheReferences()
    {
        bulletRigidbody = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction)
    {
        bulletRigidbody.linearVelocity = direction.normalized * speed;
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
            enemyHealth.TakeDamage(damage);
    }
}
