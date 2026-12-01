using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMelee : MonoBehaviour
{
    [Header("Melee Settings")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.5f;

    private float nextAttackTime;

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
    }

    private void DamageNearbyEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D hit in hits)
            DamageEnemy(hit);
    }

    private void DamageEnemy(Collider2D hit)
    {
        EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
            enemyHealth.TakeDamage(attackDamage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
