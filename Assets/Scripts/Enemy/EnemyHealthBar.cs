using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.HealthChanged += UpdateHealthBar;
    }

    private void Start()
    {
        RefreshHealthBar();
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.HealthChanged -= UpdateHealthBar;
    }

    private void RefreshHealthBar()
    {
        if (enemyHealth == null)
            return;

        UpdateHealthBar(enemyHealth.CurrentHealth, enemyHealth.MaxHealth);
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (fillImage == null || maxHealth <= 0)
            return;

        fillImage.fillAmount = (float)currentHealth / maxHealth;
    }
}
