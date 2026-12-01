using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;

    [Header("Invulnerability Settings")]
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Respawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float fallDeathY = -10f;
    [SerializeField] private float respawnDelay = 1f;

    private int currentHealth;
    private bool isInvulnerable;
    private bool isDead;
    private Rigidbody2D playerRigidbody;
    private Vector3 initialSpawnPosition;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public event Action<int, int> HealthChanged;

    private void Awake()
    {
        CacheReferences();
        SetInitialHealth();
        SetInitialSpawnPosition();
    }

    private void Start()
    {
        NotifyHealthChanged();
    }

    private void Update()
    {
        CheckFallDeath();
    }

    private void CacheReferences()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    private void SetInitialHealth()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    private void SetInitialSpawnPosition()
    {
        initialSpawnPosition = spawnPoint != null
            ? spawnPoint.position
            : transform.position;
    }

    private void CheckFallDeath()
    {
        if (!isDead && transform.position.y < fallDeathY)
            Die();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || isDead || isInvulnerable)
            return;

        ReduceHealth(damage);
        NotifyHealthChanged();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvulnerabilityCoroutine());
    }

    private void ReduceHealth(int damage)
    {
        currentHealth = Mathf.Max(currentHealth - damage, 0);
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        float elapsedTime = 0f;
        const float blinkInterval = 0.1f;

        while (elapsedTime < invulnerabilityDuration)
        {
            SetPlayerVisibility(!spriteRenderer.enabled);
            yield return new WaitForSeconds(blinkInterval);
            elapsedTime += blinkInterval;
        }

        SetPlayerVisibility(true);
        isInvulnerable = false;
    }

    private void SetPlayerVisibility(bool isVisible)
    {
        if (spriteRenderer != null)
            spriteRenderer.enabled = isVisible;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        StopAllCoroutines();
        SetPlayerVisibility(true);
        isInvulnerable = false;

        playerRigidbody.linearVelocity = Vector2.zero;
        playerRigidbody.simulated = false;

        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        MoveToSpawnPosition();
        RestorePlayer();
    }

    private void MoveToSpawnPosition()
    {
        transform.position = initialSpawnPosition;
    }

    private void RestorePlayer()
    {
        playerRigidbody.simulated = true;
        playerRigidbody.linearVelocity = Vector2.zero;

        currentHealth = maxHealth;
        NotifyHealthChanged();

        isDead = false;
    }

    private void NotifyHealthChanged()
    {
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
