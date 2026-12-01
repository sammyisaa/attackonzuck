using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text bossNameText;

    private EnemyHealth bossHealth;

    private void OnEnable()
    {
        if (bossHealth != null)
            bossHealth.HealthChanged += UpdateHealthBar;
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.HealthChanged -= UpdateHealthBar;
    }

    public void ShowBoss(EnemyHealth boss, string bossName)
    {
        if (bossHealth != null)
            bossHealth.HealthChanged -= UpdateHealthBar;

        bossHealth = boss;

        if (bossHealth == null)
            return;

        bossHealth.HealthChanged += UpdateHealthBar;

        bossNameText.text = bossName;
        UpdateHealthBar(bossHealth.CurrentHealth, bossHealth.MaxHealth);

        gameObject.SetActive(true);
    }

    public void HideBoss()
    {
        gameObject.SetActive(false);
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (fillImage == null || maxHealth <= 0)
            return;

        fillImage.fillAmount = (float)currentHealth / maxHealth;

        if (currentHealth <= 0)
            gameObject.SetActive(false);
    }
}
