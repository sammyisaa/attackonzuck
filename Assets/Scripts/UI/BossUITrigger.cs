using UnityEngine;

public class BossUITrigger : MonoBehaviour
{
    [SerializeField] private BossHealthBarUI bossUI;
    [SerializeField] private string bossName = "THE ZUCK";

    private bool hasActivated;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        EnemyHealth bossHealth = GetComponentInParent<EnemyHealth>();

        if (bossHealth == null || bossUI == null)
            return;

        hasActivated = true;
        bossUI.ShowBoss(bossHealth, bossName);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasActivated)
            bossUI.HideBoss();
    }
}