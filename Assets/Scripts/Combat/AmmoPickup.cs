using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private int ammoAmount = 3;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollectAmmo(other);
    }

    private void TryCollectAmmo(Collider2D other)
    {
        PlayerAmmo playerAmmo = other.GetComponentInParent<PlayerAmmo>();

        if (playerAmmo == null)
            return;

        playerAmmo.AddAmmo(ammoAmount);
        Destroy(gameObject);
    }
}
