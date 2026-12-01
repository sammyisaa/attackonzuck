using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;

    [Header("Ammo Drop Settings")]
    [SerializeField, Range(0f, 1f)] private float ammoDropChance = 0.25f;
    [SerializeField] private GameObject ammoPickupPrefab;

    [Header("Death Effect")]
    [SerializeField] private GameObject deathEffectPrefab;

    [Header("Blood Splatter")]
    [SerializeField] private float bloodSplatterRange = 5f;

    private int currentHealth;
    private bool isDead;
    private EnemyPatrol enemyPatrol;
    private Transform player;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, int> HealthChanged;

    private void Awake()
    {
        enemyPatrol = GetComponent<EnemyPatrol>();
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || isDead)
            return;

        ReduceHealth(damage);
        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
            Die();
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (damage <= 0 || isDead)
            return;

        enemyPatrol?.ApplyKnockback(knockbackDirection);
        TakeDamage(damage);
    }

    private void ReduceHealth(int damage)
    {
        currentHealth = Mathf.Max(currentHealth - damage, 0);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        SpawnDeathEffect();
        ShowBloodSplatter();
        DropAmmo();
        Destroy(gameObject);
    }

    private void SpawnDeathEffect()
    {
        if (deathEffectPrefab != null)
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
    }

    private void ShowBloodSplatter()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= bloodSplatterRange && BloodSplatterUI.Instance != null)
            BloodSplatterUI.Instance.ShowSplatter();
    }

    private void DropAmmo()
    {
        if (ammoPickupPrefab == null || UnityEngine.Random.value > ammoDropChance)
            return;

        Instantiate(ammoPickupPrefab, transform.position, Quaternion.identity);
    }
}