using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMelee : MonoBehaviour
{
    [Header("Melee Settings")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("Attack Indicator")]
    [SerializeField] private SpriteRenderer indicatorRenderer;
    [SerializeField] private float indicatorDuration = 0.15f;

    private float nextAttackTime;
    private Coroutine indicatorCoroutine;

    private void Update()
    {
        CheckAttackInput();
    }

    private void CheckAttackInput()
    {
        if (Keyboard.current == null || !Keyboard.current.fKey.wasPressedThisFrame)
            return;

        TryAttack();
    }

    private void TryAttack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        DamageNearbyEnemies();
        ShowAttackIndicator();
    }

    private void DamageNearbyEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null)
                continue;

            Vector2 knockbackDirection =
                ((Vector2)enemyHealth.transform.position - (Vector2)transform.position).normalized;

            enemyHealth.TakeDamage(attackDamage, knockbackDirection);
        }
    }

    private void ShowAttackIndicator()
    {
        if (indicatorRenderer == null)
            return;

        if (indicatorCoroutine != null)
            StopCoroutine(indicatorCoroutine);

        indicatorCoroutine = StartCoroutine(AnimateIndicator());
    }

    private IEnumerator AnimateIndicator()
    {
        Transform indicatorTransform = indicatorRenderer.transform;
        Color originalColor = indicatorRenderer.color;

        float elapsedTime = 0f;
        indicatorRenderer.enabled = true;

        while (elapsedTime < indicatorDuration)
        {
            float progress = elapsedTime / indicatorDuration;

            float scale = Mathf.Lerp(1f, 1.3f, progress);
            indicatorTransform.localScale = Vector3.one * scale;

            Color currentColor = originalColor;
            currentColor.a = Mathf.Lerp(0.7f, 0f, progress);
            indicatorRenderer.color = currentColor;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        indicatorRenderer.enabled = false;
        indicatorRenderer.color = originalColor;
        indicatorTransform.localScale = Vector3.one;
        indicatorCoroutine = null;
    }
}
