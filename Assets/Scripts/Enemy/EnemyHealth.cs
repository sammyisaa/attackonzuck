using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;

    [Header("Ammo Drop Settings")]
    [SerializeField, Range(0f, 1f)] private float ammoDropChance = 0.25f;
    [SerializeField] private GameObject ammoPickupPrefab;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, int> HealthChanged;

    private void Awake()
    {
        InitializeHealth();
    }

    private void InitializeHealth()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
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

    private void ReduceHealth(int damage)
    {
        currentHealth = Mathf.Max(currentHealth - damage, 0);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        DropAmmo();
        Destroy(gameObject);
    }

    private void DropAmmo()
    {
        if (ammoPickupPrefab == null || UnityEngine.Random.value > ammoDropChance)
            return;

        Instantiate(ammoPickupPrefab, transform.position, Quaternion.identity);
    }
}
