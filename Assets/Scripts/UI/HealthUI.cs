using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image healthImage;

    [Header("Health Sprites")]
    [SerializeField] private Sprite[] healthStates;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged += UpdateHealthDisplay;
    }

    private void Start()
    {
        if (playerHealth != null)
        {
            UpdateHealthDisplay(
                playerHealth.CurrentHealth,
                playerHealth.MaxHealth
            );
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHealthDisplay;
    }

    private void UpdateHealthDisplay(int currentHealth, int maxHealth)
    {
        if (healthImage == null || healthStates == null)
            return;

        int index = Mathf.Clamp(currentHealth, 0, healthStates.Length - 1);
        healthImage.sprite = healthStates[index];
    }
}
